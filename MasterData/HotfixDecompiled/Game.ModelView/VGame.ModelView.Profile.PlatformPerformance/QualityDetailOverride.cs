namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class QualityDetailOverride
	{
		private static readonly Dictionary<string, string> _originalJson = new Dictionary<string, string>();

		private static readonly HashSet<string> _overridden = new HashSet<string>();

		private static bool IsPlayMode()
		{
			return (byte)(1) != 0;
		}

		public static bool HasOverride()
		{
			return ((HashSet<string>)(_overridden)).Count > 0;
		}

		public static void RememberOriginal(CustomSetting setting)
		{
						goto __obf_state_1176_default;
			__obf_state_1176_4:
				if (!_originalJson.ContainsKey(((CustomSetting)(setting)).showName))
				{
					goto __obf_state_1176_2;
				}
				return;
			__obf_state_1176_1:
				if (!string.IsNullOrEmpty(((CustomSetting)(setting)).showName))
				{
					goto __obf_state_1176_4;
				}
				return;
			__obf_state_1176_default:
				if (QualityDetailOverride.IsPlayMode())
				{
					goto __obf_state_1176_3;
				}
				return;
			__obf_state_1176_3:
				if (!(UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1176_1;
				}
				return;
			__obf_state_1176_2:
				_originalJson[((CustomSetting)(setting)).showName] = JsonUtility.ToJson((setting));
				return;


		}

		public static void SaveOverride(CustomSetting setting)
		{
						goto __obf_state_1177_default;
			__obf_state_1177_0:
				QualityDetailOverride.RememberOriginal((CustomSetting)(setting));
				((HashSet<string>)(_overridden)).Add((string)(((CustomSetting)(setting)).showName));
				if (!((DeviceProfileManager)(DeviceProfileManager.Instance)).IsCustomGrade)
				{
					return;
				}
				goto __obf_state_1177_4;
			__obf_state_1177_default:
				if (QualityDetailOverride.IsPlayMode())
				{
					goto __obf_state_1177_3;
				}
				return;
			__obf_state_1177_1:
				if (!string.IsNullOrEmpty(((CustomSetting)(setting)).showName))
				{
					goto __obf_state_1177_0;
				}
				return;
			__obf_state_1177_3:
				if (!(UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1177_1;
				}
				return;
			__obf_state_1177_4:
				((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).SetDetailConfig((string)(((CustomSetting)(setting)).showName), (string)(JsonUtility.ToJson((setting))));
				((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).Save();
				Log.LogInfo((string)(ZString.Format((string)("[QualityGrade] 保存细项数据 {0} level={1}"), (string)(((CustomSetting)(setting)).showName), (PerformanceLevel)((int)((CustomSetting)(setting)).level))));
				return;


		}

		public static bool RestoreOriginalDetail(CustomSetting setting)
		{
						goto __obf_state_1178_default;
			__obf_state_1178_default:
				if (QualityDetailOverride.IsPlayMode())
				{
					goto __obf_state_1178_3;
				}
				goto IL_0044;
			__obf_state_1178_5:
				if (!((HashSet<string>)(_overridden)).Contains((string)(((CustomSetting)(setting)).showName)))
				{
					goto IL_0044;
				}
				goto __obf_state_1178_1;
			__obf_state_1178_4:
				if (!string.IsNullOrEmpty(((CustomSetting)(setting)).showName))
				{
					goto __obf_state_1178_5;
				}
				goto IL_0044;
			__obf_state_1178_2:
				return (byte)(0) != 0;
			__obf_state_1178_3:
				if (!(UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1178_4;
				}
				goto IL_0044;
			__obf_state_1178_1:
				{
					((HashSet<string>)(_overridden)).Remove((string)(((CustomSetting)(setting)).showName));
					return QualityDetailOverride.Revert((CustomSetting)(setting));
				}
			IL_0044:
				goto __obf_state_1178_2;


		}

		private static bool Revert(CustomSetting setting)
		{
			int num = 1;
			string value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!QualityDetailOverride.Overwrite((CustomSetting)(setting), (string)(value))) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					if (_originalJson.TryGetValue(((CustomSetting)(setting)).showName, out value))
					{
						num = 6;
						break;
					}
					goto IL_007e;
				case 6:
					if (!string.IsNullOrEmpty(value))
					{
						num = 0;
						break;
					}
					goto IL_007e;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (!(UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_007e;
				case 4:
					{
						((CustomSetting)(setting)).ClearDetailCache();
						return (byte)(1) != 0;
					}
					IL_007e:
					num = 3;
					break;
				}
			}
		}

		private static bool Overwrite(CustomSetting setting, string json)
		{
			try
			{
				switch (0)
				{
				default:
					JsonUtility.FromJsonOverwrite((string)(json), (setting));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.LogError((string)(ZString.Format((string)("[QualityGrade] 细项数据读写失败 {0} {1}"), (string)(((CustomSetting)(setting)).showName), (string)(ex2.Message))));
					return (byte)(0) != 0;
				}
				}
			}
		}

		public unsafe static bool TryApplySavedConfig(CustomSetting setting)
		{
			int num = 0;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!(UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00ba;
				case 2:
					return (byte)(0) != 0;
				case 6:
					if (((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).TryGetDetail((string)(((CustomSetting)(setting)).showName), out *(int*)((UIntPtr)(&num2)), out *(string*)((UIntPtr)(&text))))
					{
						num = 1;
						break;
					}
					goto IL_0050;
				case 5:
					if (!string.IsNullOrEmpty(((CustomSetting)(setting)).showName))
					{
						num = 10;
						break;
					}
					goto IL_00ba;
				case 7:
					return ((HashSet<string>)(_overridden)).Contains((string)(((CustomSetting)(setting)).showName));
				default:
					if (QualityDetailOverride.IsPlayMode())
					{
						num = 3;
						break;
					}
					goto IL_00ba;
				case 1:
					if (!string.IsNullOrEmpty(text))
					{
						num = 8;
						break;
					}
					goto IL_0050;
				case 10:
					if (!((HashSet<string>)(_overridden)).Contains((string)(((CustomSetting)(setting)).showName)))
					{
						num = 6;
						break;
					}
					goto IL_00ba;
				case 8:
					QualityDetailOverride.RememberOriginal((CustomSetting)(setting));
					num = ((!QualityDetailOverride.Overwrite((CustomSetting)(setting), (string)(text))) ? 9 : 4);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					{
						((HashSet<string>)(_overridden)).Add((string)(((CustomSetting)(setting)).showName));
						((CustomSetting)(setting)).ClearDetailCache();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00ba:
					num = 7;
					break;
					IL_0050:
					num = 2;
					break;
				}
			}
		}
	}
}
