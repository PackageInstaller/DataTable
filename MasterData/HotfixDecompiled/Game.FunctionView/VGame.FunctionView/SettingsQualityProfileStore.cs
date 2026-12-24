namespace VGame.FunctionView
{
	public sealed class SettingsQualityProfileStore : IQualityProfileStore
	{
		private readonly SettingsComponent _settings;

		private SettingsData Data
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_settings != null)
						{
							break;
						}
						return null;
					case 1:
						return ((SettingsComponent)(_settings)).SettingsData;
					}
					num = 1;
				}
			}
		}

		public SettingsQualityProfileStore(SettingsComponent settings)
		{
			_settings = settings;
		}

		public int GetGrade()
		{
			int num = 0;
			SettingsData settingsData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (int)((SettingsData)(settingsData)).GraphicsLevel;
				case 1:
					return 0;
				}
				settingsData = ((SettingsQualityProfileStore)(this)).Data;
				num = ((settingsData != null) ? 2 : 1);
			}
		}

		public void SetGrade(int grade)
		{
			int num = 0;
			SettingsData settingsData = default;
			while (true)
			{
				switch (num)
				{
				default:
					settingsData = ((SettingsQualityProfileStore)(this)).Data;
					if (settingsData == null)
					{
						return;
					}
					break;
				case 1:
					((SettingsData)(settingsData)).GraphicsLevel = (GraphicsLevel)(grade);
					return;
				}
				num = 1;
			}
		}

		public bool HasAnyDetail()
		{
			int num = 0;
			SettingsData settingsData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((SettingsData)(settingsData)).HasAnyQualityDetail();
				case 1:
					return (byte)(0) != 0;
				}
				settingsData = ((SettingsQualityProfileStore)(this)).Data;
				num = ((settingsData == null) ? 1 : 2);
			}
		}

		public unsafe bool TryGetDetail(string name, out int level, out string configJson)
		{
			int num = 1;
			SettingsData settingsData = default;
			QualityDetailRecord qualityDetailRecord = default;
			object obj = default;
			ref string reference = default;
			while (true)
			{
				ref string reference2;
				string text;
				switch (num)
				{
				default:
					level = 0;
					configJson = string.Empty;
					settingsData = ((SettingsQualityProfileStore)(this)).Data;
					if (settingsData != null)
					{
						num = 4;
						break;
					}
					goto IL_00a5;
				case 3:
					level = ((QualityDetailRecord)(qualityDetailRecord)).Level;
					reference2 = ref configJson;
					text = ((QualityDetailRecord)(qualityDetailRecord)).ConfigJson;
					if (text == null)
					{
						obj = text;
						reference = ref reference2;
						num = 5;
						break;
					}
					goto IL_00d4;
				case 2:
					return (byte)(0) != 0;
				case 4:
					if (!((SettingsData)(settingsData)).TryGetQualityDetail((string)(name), out *(QualityDetailRecord*)((UIntPtr)(&qualityDetailRecord))) || qualityDetailRecord == null)
					{
						goto IL_00a5;
					}
					num = 3;
					break;
				case 5:
					reference2 = ref reference;
					text = string.Empty;
					goto IL_00d4;
				case 0:
					{
						reference = (string)obj;
						return (byte)(1) != 0;
					}
					IL_00d4:
					obj = text;
					reference = ref reference2;
					num = 0;
					break;
					IL_00a5:
					num = 2;
					break;
				}
			}
		}

		public void SetDetailLevel(string name, int level)
		{
			int num = 1;
			SettingsData settingsData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(name))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((QualityDetailRecord)(((SettingsData)(settingsData)).GetOrAddQualityDetail((string)(name)))).Level = (level);
					return;
				}
				settingsData = ((SettingsQualityProfileStore)(this)).Data;
				if (settingsData == null)
				{
					return;
				}
				num = 2;
			}
		}

		public void SetDetailConfig(string name, string configJson)
		{
			int num = 0;
			SettingsData settingsData = default;
			object obj = default;
			QualityDetailRecord qualityDetailRecord = default;
			while (true)
			{
				QualityDetailRecord qualityDetailRecord2;
				string text;
				switch (num)
				{
				case 4:
					if (string.IsNullOrEmpty(name))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					qualityDetailRecord2 = ((SettingsData)(settingsData)).GetOrAddQualityDetail((string)(name));
					text = configJson;
					if (text == null)
					{
						obj = text;
						qualityDetailRecord = qualityDetailRecord2;
						num = 2;
						break;
					}
					goto IL_007c;
				case 2:
					qualityDetailRecord2 = qualityDetailRecord;
					text = string.Empty;
					goto IL_007c;
				default:
					settingsData = ((SettingsQualityProfileStore)(this)).Data;
					if (settingsData != null)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					{
						((QualityDetailRecord)(qualityDetailRecord)).ConfigJson = (string)(obj);
						return;
					}
					IL_007c:
					obj = text;
					qualityDetailRecord = qualityDetailRecord2;
					num = 1;
					break;
				}
			}
		}

		public void ClearDetailConfig(string name)
		{
			int num = 0;
			SettingsData settingsData = default;
			while (true)
			{
				switch (num)
				{
				default:
					settingsData = ((SettingsQualityProfileStore)(this)).Data;
					if (settingsData == null)
					{
						return;
					}
					break;
				case 1:
					((SettingsData)(settingsData)).ClearQualityDetailConfig((string)(name));
					return;
				}
				num = 1;
			}
		}

		public void Save()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_settings == null)
					{
						return;
					}
					break;
				case 0:
					((SettingsComponent)(_settings)).SaveSettingsData();
					return;
				}
				num = 0;
			}
		}
	}
}
