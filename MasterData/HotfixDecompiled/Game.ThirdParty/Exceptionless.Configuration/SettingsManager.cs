namespace Exceptionless.Configuration
{
	public static class SettingsManager
	{
		private static bool _isUpdatingSettings;

		public static void ApplySavedServerSettings(ExceptionlessConfiguration config)
		{
			if (config != null)
			{
				if (string.IsNullOrEmpty(config.ApiKey) || string.Equals(config.ApiKey, "API_KEY_HERE", StringComparison.OrdinalIgnoreCase))
				{
					config.Resolver.GetLog().Error(typeof(SettingsManager), "Unable to apply saved server settings: ApiKey is not set.");
					return;
				}
				SettingsDictionary savedServerSettings = GetSavedServerSettings(config);
				config.Settings.Apply(savedServerSettings);
			}
		}

		private static SettingsDictionary GetSavedServerSettings(ExceptionlessConfiguration config)
		{
			if (config == null)
			{
				return new SettingsDictionary();
			}
			string configPath = GetConfigPath(config);
			if (string.IsNullOrEmpty(configPath))
			{
				return new SettingsDictionary();
			}
			try
			{
				IObjectStorage fileStorage = config.Resolver.GetFileStorage();
				if (!fileStorage.Exists(configPath))
				{
					return new SettingsDictionary();
				}
				return fileStorage.GetObject<SettingsDictionary>(configPath);
			}
			catch (Exception ex)
			{
				config.Resolver.GetLog().FormattedError(typeof(SettingsManager), ex, "Unable to read and apply saved server settings: {0}", ex.Message);
			}
			return new SettingsDictionary();
		}

		public static int GetVersion(ExceptionlessConfiguration config)
		{
			if (config == null)
			{
				return 0;
			}
			if (string.IsNullOrEmpty(config.ApiKey) || string.Equals(config.ApiKey, "API_KEY_HERE", StringComparison.OrdinalIgnoreCase))
			{
				config.Resolver.GetLog().Error(typeof(SettingsManager), "Unable to get version: ApiKey is not set.");
				return 0;
			}
			try
			{
				return config.Resolver.Resolve<PersistedDictionary>().GetInt32(config.GetQueueName() + "-ServerConfigVersion", 0);
			}
			catch (Exception exception)
			{
				config.Resolver.GetLog().Error(typeof(SettingsManager), exception, "Error occurred getting settings version.");
				return 0;
			}
		}

		public static Task CheckVersionAsync(int version, ExceptionlessConfiguration config)
		{
			int version2 = GetVersion(config);
			if (version <= version2)
			{
				return Task.CompletedTask;
			}
			return UpdateSettingsAsync(config, version2);
		}

		public static async Task UpdateSettingsAsync(ExceptionlessConfiguration config, int? version = null)
		{
			if (config == null || !config.IsValid || !config.Enabled || _isUpdatingSettings)
			{
				return;
			}
			try
			{
				_isUpdatingSettings = true;
				if (!version.HasValue || version < 0)
				{
					version = GetVersion(config);
				}
				IJsonSerializer jsonSerializer = config.Resolver.GetJsonSerializer();
				SettingsResponse settingsResponse = await config.Resolver.GetSubmissionClient().GetSettingsAsync(config, version.Value, jsonSerializer).ConfigureAwait(continueOnCapturedContext: false);
				if (!settingsResponse.Success || settingsResponse.Settings == null)
				{
					return;
				}
				SettingsDictionary savedServerSettings = GetSavedServerSettings(config);
				config.Settings.Apply(settingsResponse.Settings);
				foreach (string item in savedServerSettings.Keys.Except(settingsResponse.Settings.Keys))
				{
					config.Settings.Remove(item);
				}
				config.Resolver.Resolve<PersistedDictionary>()[config.GetQueueName() + "-ServerConfigVersion"] = settingsResponse.SettingsVersion.ToString();
				config.Resolver.GetFileStorage().SaveObject(GetConfigPath(config), settingsResponse.Settings);
			}
			catch (Exception exception)
			{
				config.Resolver.GetLog().Error(typeof(SettingsManager), exception, "Error occurred updating settings.");
			}
			finally
			{
				_isUpdatingSettings = false;
			}
		}

		private static string GetConfigPath(ExceptionlessConfiguration config)
		{
			return Path.Combine(((config != null) ? config.GetQueueName() : string.Empty) ?? string.Empty, "server-settings.json");
		}
	}
}
