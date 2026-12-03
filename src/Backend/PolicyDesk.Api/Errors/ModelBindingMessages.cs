using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using PolicyDesk.Communication.Enums;
using PolicyDesk.Exception;

namespace PolicyDesk.Api.Errors;

public static class ModelBindingMessages
{
    public static void UseLocalizedModelBindingMessages(this MvcOptions options)
    {
        SetInvalidValueMessage(options.ModelBindingMessageProvider, () => ResourcesMessageException.INVALID_REQUEST);

        var messages = options.ModelBindingMessageProvider;
        messages.SetMissingBindRequiredValueAccessor(_ => ResourcesMessageException.INVALID_REQUEST);
        messages.SetMissingKeyOrValueAccessor(() => ResourcesMessageException.INVALID_REQUEST);
        messages.SetMissingRequestBodyRequiredValueAccessor(() => ResourcesMessageException.INVALID_REQUEST);
        messages.SetValueMustNotBeNullAccessor(_ => ResourcesMessageException.INVALID_REQUEST);
        messages.SetValueMustBeANumberAccessor(_ => ResourcesMessageException.INVALID_REQUEST);
        messages.SetNonPropertyValueMustBeANumberAccessor(() => ResourcesMessageException.INVALID_REQUEST);

        options.ModelMetadataDetailsProviders.Add(new PolicyStatusBindingMetadataProvider());
    }

    private static void SetInvalidValueMessage(DefaultModelBindingMessageProvider messages, Func<string> message)
    {
        messages.SetAttemptedValueIsInvalidAccessor((_, _) => message());
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => message());
        messages.SetUnknownValueIsInvalidAccessor(_ => message());
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(message);
        messages.SetValueIsInvalidAccessor(_ => message());
    }

    private sealed class PolicyStatusBindingMetadataProvider : IBindingMetadataProvider
    {
        public void CreateBindingMetadata(BindingMetadataProviderContext context)
        {
            var modelType = Nullable.GetUnderlyingType(context.Key.ModelType) ?? context.Key.ModelType;
            if (modelType != typeof(StatusApolice) || context.BindingMetadata.ModelBindingMessageProvider is not DefaultModelBindingMessageProvider current)
                return;

            var messages = new DefaultModelBindingMessageProvider(current);
            SetInvalidValueMessage(messages, () => ResourcesMessageException.INVALID_POLICY_STATUS);
            context.BindingMetadata.ModelBindingMessageProvider = messages;
        }
    }
}
