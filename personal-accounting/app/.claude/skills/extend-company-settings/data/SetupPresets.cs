// --- {Config}.Application/Seeding/{Config}SetupPresets.cs ---------------------------------------------------------------
// One wizard step with two choices. Each writes constants; nothing in the program knows which card was picked afterwards.
// Needs the constants it names (HomeCurrency and DefaultPaymentDays are examples: create-constant) and the resx keys below.
using System.Text.Json;
using Kandra.Application.Abstractions.Services;
using PersonalAccounting.Application.Constants;

namespace PersonalAccounting.Application.Seeding;

internal sealed class PersonalAccountingSetupPresets : ISetupPresetProvider
{
    private static readonly IReadOnlyList<SetupPresetGroup> Groups =
    [
        new SetupPresetGroup(
            Key: "BusinessKind",                                   // unattended: Kandra:Setup:Presets:BusinessKind=Shop
            CaptionKey: "Setup_BusinessKind",
            HintKey: "Setup_BusinessKindHint",
            Presets:
            [
                new SetupPreset(
                    Code: "Shop",
                    CaptionKey: "Setup_BusinessKind_Shop",
                    DescriptionKey: "Setup_BusinessKind_ShopDescription",
                    Values: new Dictionary<string, JsonElement>
                    {
                        // The bare value of the constant, not its stored {"Value": ...} envelope.
                        [HomeCurrencyConstant.Name] = JsonSerializer.SerializeToElement("UAH"),
                        [DefaultPaymentDaysConstant.Name] = JsonSerializer.SerializeToElement(0),
                    }),
                new SetupPreset(
                    Code: "Custom",                                // writes nothing: "I will set it up myself"
                    CaptionKey: "Setup_BusinessKind_Custom",
                    DescriptionKey: null,
                    Values: new Dictionary<string, JsonElement>(),
                    FinishHintKey: "Setup_BusinessKind_CustomFinishHint"),
            ],
            EditRoute: "/dataprocessor/companySettings",           // where the values are changed later
            IsOptional: false),                                    // Next stays disabled until a card is picked
    ];

    public IReadOnlyList<SetupPresetGroup> GetPresetGroups() => Groups;
}

// --- {Config}.Application/ConfigureServices.cs, next to the ISetupConstantsProvider line ----------------------------------
services.AddSingleton<ISetupPresetProvider, PersonalAccountingSetupPresets>();
