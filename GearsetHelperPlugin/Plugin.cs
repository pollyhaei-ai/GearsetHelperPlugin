// Ignore Spelling: Plugin

using System.IO;

using Dalamud;
using Dalamud.Game;
using Dalamud.IoC;
using Dalamud.Plugin;

using Dalamud.Plugin.Services;

namespace GearsetHelperPlugin;

public sealed class Plugin : IDalamudPlugin {
	internal static Plugin INSTANCE { get; private set; } = null!;

	internal const string PluginName = "Gearset Helper";
	public string Name => PluginName;

	[PluginService]
	internal IDalamudPluginInterface Interface { get; init; }

	[PluginService]
	internal IChatGui ChatGui { get; init; }

	[PluginService]
	internal IPartyList PartyList { get; init; }

	[PluginService]
	internal IClientState ClientState { get; init; }

	[PluginService]
	internal ICommandManager CommandManager { get; init; }

	[PluginService]
	internal IDataManager DataManager { get; init; }

	[PluginService]
	internal INotificationManager NotificationManager { get; init; }

	[PluginService]
	internal IFramework Framework { get; init; }

	[PluginService]
	internal IGameGui GameGui { get; init; }

	[PluginService]
	internal ITextureProvider TextureProvider { get; init; }

	[PluginService]
	internal IObjectTable ObjectTable { get; init; }

	[PluginService]
	internal IPluginLog Logger { get; init; }

	internal Localization Localization { get; }

	internal Configuration Config { get; }
	internal PluginUI Ui { get; }
	internal Exporter Exporter { get; }

#pragma warning disable 8618
	public Plugin() {
		INSTANCE = this;

		string i18n_path = Path.Join(
			Path.GetDirectoryName(Interface!.AssemblyLocation.FullName),
			"i18n"
		);

		Localization = new Localization(i18n_path);
		ApplyLanguage(Interface.UiLanguage);
		Interface.LanguageChanged += ApplyLanguage;

		Config = Interface!.GetPluginConfig() as Configuration ?? new Configuration();
		Config.Initialize(Interface);

		Data.FoodMinIlvl = Config.FoodMinIlvl;
		Data.FoodMinIlvlDoHL = Config.FoodMinIlvlDoHL;
		Data.FoodHQOnly = Config.FoodHQOnly;
		Data.LoadSheets(DataManager!.Excel);
		Data.LoadFoodAsync();

		Exporter = new Exporter(this);
		Ui = new PluginUI(this);

	}
#pragma warning restore 8618

	public void Dispose() {
		Interface.LanguageChanged -= ApplyLanguage;
		Ui.Dispose();
		Exporter.Dispose();
	}

	private void ApplyLanguage(string langCode) {
		if (string.IsNullOrEmpty(langCode))
			Localization.SetupWithUiCulture();
		// Dalamud may report Traditional Chinese as "zh" (or zh-TW/zh-HK)
		// instead of "tw"; this build only ships a Traditional Chinese
		// translation, so map every zh variant onto it.
		else if (langCode.StartsWith("zh", System.StringComparison.OrdinalIgnoreCase))
			Localization.SetupWithLangCode("tw");
		else
			Localization.SetupWithLangCode(langCode);
	}

}
