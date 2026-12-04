using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PolicyDesk.Communication.Responses;
using PolicyDesk.Communication.Enums;
using PolicyDesk.Exception;
using Shouldly;

namespace PolicyDesk.Api.IntegrationTests.Policies.Listing;

public class ListPoliciesTests(PolicyDeskApplicationFactory factory) : PoliciesTestBase(factory)
{
    [Fact(DisplayName = nameof(Deve_ListarApolicesDoSegurado_Quando_FiltrarPorSegurado))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_ListarApolicesDoSegurado_Quando_FiltrarPorSegurado()
    {
        var holder = await RegisterPolicyholder();
        var otherHolder = await RegisterPolicyholder();
        var expected = await RegisterPolicyForHolder(holder);
        await RegisterPolicyForHolder(otherHolder);

        var response = await Get($"/api/apolices?seguradoId={holder.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<ResponsePagedJson<ResponsePolicyJson>>(TestJson.Options);
        items.ShouldNotBeNull();
        items.Itens.Select(item => item.Id).ShouldBe([expected.Id]);
    }

    [Fact(DisplayName = nameof(Deve_FiltrarApolicesPorStatus_Quando_StatusForInformado))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_FiltrarApolicesPorStatus_Quando_StatusForInformado()
    {
        var holder = await RegisterPolicyholder();
        var active = await RegisterPolicyForHolder(holder);
        var cancelled = await RegisterPolicyForHolder(holder);
        (await Post($"/api/apolices/{cancelled.Id}/cancelamento", new { }))
            .StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var response = await Get($"/api/apolices?seguradoId={holder.Id}&status=Cancelada");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<ResponsePagedJson<ResponsePolicyJson>>(TestJson.Options);
        items.ShouldNotBeNull();
        items.Itens.Select(item => item.Id).ShouldBe([cancelled.Id]);
        items.Itens.Select(item => item.Id).ShouldNotContain(active.Id);
    }

    [Fact(DisplayName = nameof(Deve_RetornarApolice_Quando_BuscarPorId))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_RetornarApolice_Quando_BuscarPorId()
    {
        var policy = await RegisterPolicyForNewHolder();

        var response = await Get($"/api/apolices/{policy.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var item = await response.Content.ReadFromJsonAsync<ResponsePolicyJson>(TestJson.Options);
        item.ShouldNotBeNull();
        item.Id.ShouldBe(policy.Id);
        item.SeguradoId.ShouldBe(policy.PolicyholderId);
        item.ValorCobertura.ShouldBe(policy.CoverageAmount);
    }

    [Fact(DisplayName = nameof(Deve_PaginarNaOrdemDeCadastro_Quando_InformarPaginaETamanho))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_PaginarNaOrdemDeCadastro_Quando_InformarPaginaETamanho()
    {
        var holder = await RegisterPolicyholder();
        var first = await RegisterPolicyForHolder(holder);
        var second = await RegisterPolicyForHolder(holder);
        var third = await RegisterPolicyForHolder(holder);

        var firstPage = await ReadPage($"/api/apolices?seguradoId={holder.Id}&pagina=1&tamanhoPagina=2");
        var secondPage = await ReadPage($"/api/apolices?seguradoId={holder.Id}&pagina=2&tamanhoPagina=2");

        firstPage.Itens.Select(item => item.Id).ShouldBe([first.Id, second.Id]);
        secondPage.Itens.Select(item => item.Id).ShouldBe([third.Id]);
        secondPage.Pagina.ShouldBe(2);
        secondPage.TamanhoPagina.ShouldBe(2);
        secondPage.TotalItens.ShouldBe(3);
        secondPage.TotalPaginas.ShouldBe(2);
    }

    [Theory(DisplayName = nameof(Deve_RetornarBadRequest_Quando_PaginacaoForInvalida))]
    [Trait("Integration", "Policies - Listagem")]
    [InlineData("pagina=0")]
    [InlineData("tamanhoPagina=0")]
    [InlineData("tamanhoPagina=101")]
    public async Task Deve_RetornarBadRequest_Quando_PaginacaoForInvalida(string query)
    {
        var response = await Get($"/api/apolices?{query}");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory(DisplayName = nameof(Deve_RetornarStatusInvalido_Quando_StatusNaoExistir))]
    [Trait("Integration", "Policies - Listagem")]
    [InlineData("Foo")]
    [InlineData("99")]
    public async Task Deve_RetornarStatusInvalido_Quando_StatusNaoExistir(string status)
    {
        var response = await Get($"/api/apolices?status={status}");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ReadErrors(response)).ShouldBe([ResourcesMessageException.INVALID_POLICY_STATUS]);
    }

    [Fact(DisplayName = nameof(Deve_RetornarRequisicaoInvalida_Quando_PaginaNaoForNumero))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_RetornarRequisicaoInvalida_Quando_PaginaNaoForNumero()
    {
        var response = await Get("/api/apolices?pagina=abc");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ReadErrors(response)).ShouldBe([ResourcesMessageException.INVALID_REQUEST]);
    }

    [Fact(DisplayName = nameof(Deve_SerializarStatusComoTexto_Quando_BuscarPorId))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_SerializarStatusComoTexto_Quando_BuscarPorId()
    {
        var policy = await RegisterPolicyForNewHolder();
        await Post($"/api/apolices/{policy.Id}/cancelamento", new { });

        var response = await Get($"/api/apolices/{policy.Id}");

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        json.RootElement.GetProperty("status").GetString().ShouldBe(nameof(StatusApolice.Cancelada));
        json.RootElement.TryGetProperty("valorCobertura", out _).ShouldBeTrue();
        json.RootElement.TryGetProperty("criadoEm", out _).ShouldBeTrue();
    }

    [Fact(DisplayName = nameof(Deve_RetornarNotFound_Quando_BuscarApoliceInexistente))]
    [Trait("Integration", "Policies - Listagem")]
    public async Task Deve_RetornarNotFound_Quando_BuscarApoliceInexistente()
    {
        var response = await Get($"/api/apolices/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private static async Task<List<string>> ReadErrors(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("errors").EnumerateArray().Select(error => error.GetString()!).ToList();
    }

    private async Task<ResponsePagedJson<ResponsePolicyJson>> ReadPage(string requestUri)
    {
        var response = await Get(requestUri);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var page = await response.Content.ReadFromJsonAsync<ResponsePagedJson<ResponsePolicyJson>>(TestJson.Options);
        page.ShouldNotBeNull();
        return page;
    }
}
