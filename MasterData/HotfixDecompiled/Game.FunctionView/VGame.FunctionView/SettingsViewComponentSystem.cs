namespace VGame.FunctionView
{
	[FriendOf(typeof(SettingsComponent))]
	public static class SettingsViewComponentSystem
	{
		public static SettingsComponent LoadSettingsData(this SettingsComponent self)
		{
			int num = 10;
			Dictionary<string, CClientSetting> dictionary = default;
			SettingsData settingsData3 = default;
			int num3 = default;
			SettingsComponent settingsComponent2 = default;
			object obj3 = default;
			SettingsData settingsData2 = default;
			SettingsComponent settingsComponent = default;
			Scene scene = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				SettingsComponent settingsComponent3;
				object obj4;
				SettingsData settingsData;
				int num2;
				switch (num)
				{
				case 13:
					DeviceProfileManager.SetQualityProfileStore((IQualityProfileStore)(new SettingsQualityProfileStore(self)));
					((SettingsComponent)(self)).ApplySettingsData();
					break;
				case 3:
					Log.Info((string)("【设置】无数据，新建并进行存储"));
					((SettingsComponent)(self)).SettingsData = (SettingsData)(new SettingsData());
					dictionary = ((TbClientSetting)(((Tables)(CfgManager.tables)).TbClientSetting)).DataMap;
					if (dictionary != null)
					{
						num = 11;
						continue;
					}
					goto IL_02ab;
				case 4:
					((SettingsData)(settingsData3)).AutoJumpReadPlot = (((byte)num3)) != 0;
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).MainVolume = (((CClientSetting)(dictionary["master_vol"])).Default);
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).MusicVolume = (-1148162845);
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).VoiceVolume = (-1148162845);
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).UIVolume = (-1148162845);
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).SoundEffectVolume = (-1148162845);
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).StrangeScreenAdp = (((CClientSetting)(dictionary["irregular_screen_UI"])).Default);
					goto IL_02ab;
				case 9:
					((SettingsComponent)(settingsComponent2)).SettingsData = (SettingsData)(obj3);
					if (((SettingsComponent)(self)).SettingsData == null)
					{
						num = 3;
						continue;
					}
					goto IL_0284;
				case 11:
				{
					SettingsData settingsData4 = ((SettingsComponent)(self)).SettingsData;
					if (((CClientSetting)(dictionary["auto_skip_read_story"])).Default != 0)
					{
						settingsData2 = settingsData4;
						num = 5;
					}
					else
					{
						settingsData2 = settingsData4;
						num = 2;
					}
					continue;
				}
				case 1:
					obj = null;
					goto IL_02ce;
				case 12:
					((SettingsComponent)(self)).SaveSettingsData();
					goto IL_0284;
				case 6:
					settingsComponent3 = settingsComponent;
					obj4 = null;
					goto IL_02f5;
				case 0:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 8;
					}
					continue;
				}
				case 14:
					settingsComponent3 = settingsComponent;
					obj4 = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<SettingsData>((string)("Settings_Player_Data"), (((byte)(0))) != 0);
					goto IL_02f5;
				default:
					if (((SettingsComponent)(self)).SettingsData == null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent == null)
					{
						settingsComponent = self;
						num = 6;
					}
					else
					{
						settingsComponent = self;
						num = 14;
					}
					continue;
				case 5:
					settingsData = settingsData2;
					num2 = 1;
					goto IL_031e;
				case 8:
					obj = ((Entity)(scene)).LocalStorageComp();
					goto IL_02ce;
				case 2:
					{
						settingsData = settingsData2;
						num2 = 0;
						goto IL_031e;
					}
					IL_031e:
					num3 = num2;
					settingsData3 = settingsData;
					num = 4;
					continue;
					IL_02ab:
					num = 12;
					continue;
					IL_0284:
					num = 13;
					continue;
					IL_02f5:
					obj3 = obj4;
					settingsComponent2 = settingsComponent3;
					num = 9;
					continue;
					IL_02ce:
					obj2 = obj;
					num = 7;
					continue;
				}
				break;
			}
			return self;
		}

		public static void SetStrangeScreenAdp(this SettingsComponent self, float value, bool save)
		{
			int num;
			if (save)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Evt_UI_StrangeScreenChanged evt_UI_StrangeScreenChanged = new Evt_UI_StrangeScreenChanged
				{
					Value = value
				};
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_UI_StrangeScreenChanged));
				Log.Info((string)(ZString.Concat((string)("【设置】异形屏幕适配改变："), (value))));
				return;
			}
			}
			SettingsViewComponentSystem.SetSliderValueChanged((SettingsComponent)(self));
			((SettingsData)(((SettingsComponent)(self)).SettingsData)).StrangeScreenAdp = (value);
			goto IL_003b;
		}

		public static void SetAutoJumpReadPlot(this SettingsComponent self, bool value, bool save)
		{
			int num;
			if (save)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				Log.Info((string)(ZString.Concat((string)("【设置】自动跳过已读剧情改变："), ((((SettingsData)(((SettingsComponent)(self)).SettingsData)).AutoJumpReadPlot ? ((byte)1) : ((byte)0))) != 0)));
				return;
			}
			((SettingsData)(((SettingsComponent)(self)).SettingsData)).AutoJumpReadPlot = ((value ? ((byte)1) : ((byte)0))) != 0;
			((SettingsComponent)(self)).SaveSettingsData();
			goto IL_0025;
		}

		public static void SetVolume(this SettingsComponent self, VolumeType volumeType, float value, bool save)
		{
			int num;
			if (save)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00ce;
			IL_00ce:
			num = 5;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 6:
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).MainVolume = (value);
					break;
				case 3:
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).VoiceVolume = (value);
					break;
				case 0:
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).MusicVolume = (value);
					break;
				case 2:
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).SoundEffectVolume = (value);
					break;
				default:
					SettingsViewComponentSystem.SetSliderValueChanged((SettingsComponent)(self));
					switch (volumeType)
					{
					case VolumeType.Dialog:
						num = 3;
						continue;
					case VolumeType.Music:
						num = 0;
						continue;
					case VolumeType.Main:
						num = 6;
						continue;
					case VolumeType.Sound:
						num = 2;
						continue;
					case VolumeType.UI:
						num = 4;
						continue;
					}
					break;
				case 4:
					((SettingsData)(((SettingsComponent)(self)).SettingsData)).UIVolume = (value);
					break;
				case 5:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetRtpc((VolumeType)((int)volumeType), (value));
					Log.Info((string)(ZString.Concat((string)("【设置】设置音量"), (VolumeType)((int)volumeType), (string)("为："), (value))));
					return;
				}
				break;
			}
			goto IL_00ce;
		}

		private static void SetSliderValueChanged(this SettingsComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SettingsComponent)(self)).SliderValueChanged = (((byte)(1))) != 0;
					return;
				}
				if (!((SettingsComponent)(self)).SliderValueChanged)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void SaveSliderValue(this SettingsComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((SettingsComponent)(self)).SliderValueChanged)
					{
						break;
					}
					return;
				case 1:
					((SettingsComponent)(self)).SaveSettingsData();
					((SettingsComponent)(self)).SliderValueChanged = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
				num = 1;
			}
		}

		public static void ApplySettingsData(this SettingsComponent self)
		{
			((SettingsComponent)(self)).SetVolume((VolumeType)(1), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).MainVolume), (((byte)(0))) != 0);
			((SettingsComponent)(self)).SetVolume((VolumeType)(3), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).SoundEffectVolume), (((byte)(0))) != 0);
			((SettingsComponent)(self)).SetVolume((VolumeType)(2), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).MusicVolume), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((SettingsComponent)(self)).SetVolume((VolumeType)(0), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).VoiceVolume), (((byte)(0))) != 0);
			((SettingsComponent)(self)).SetVolume((VolumeType)(4), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).UIVolume), (((byte)(0))) != 0);
			((DeviceProfileManager)(DeviceProfileManager.Instance)).OnDeviceGradeChange((-1));
			((SettingsComponent)(self)).SetStrangeScreenAdp((((SettingsData)(((SettingsComponent)(self)).SettingsData)).StrangeScreenAdp), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			Log.Info((string)("【设置】已应用设置数据"));
		}

		public static void SaveSettingsData(this SettingsComponent self)
		{
			int num = 2;
			Scene scene = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_009a;
				case 5:
					num = 6;
					break;
				default:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 4;
					}
					break;
				}
				case 3:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 5;
					}
					else
					{
						obj = obj3;
						num = 0;
					}
					break;
				}
				case 4:
					obj2 = ((Entity)(scene)).LocalStorageComp();
					goto IL_009a;
				case 0:
					((LocalStorageComponent)(obj)).SaveAccountFile((SettingsData)(((SettingsComponent)(self)).SettingsData), (string)("Settings_Player_Data"));
					goto case 5;
				case 6:
					{
						SettingsViewComponentSystem.ReportAllSettings((SettingsComponent)(self));
						Log.Info((string)("【设置】已保存数据"));
						return;
					}
					IL_009a:
					obj4 = obj2;
					num = 3;
					break;
				}
			}
		}

		private static void ReportAllSettings(this SettingsComponent self)
		{
			int num = 3;
			ReportSDKModule reportSDKModule5 = default;
			ReportSDKModule reportSDKModule7 = default;
			object obj4 = default;
			object obj6 = default;
			ReportSDKModule reportSDKModule2 = default;
			ReportSDKModule reportSDKModule3 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				ReportSDKModule reportSDKModule4;
				ReportSDKModule reportSDKModule6;
				object obj3;
				object obj5;
				int num3;
				switch (num)
				{
				case 2:
					reportSDKModule4 = reportSDKModule5;
					reportSDKModule6 = reportSDKModule7;
					obj3 = obj4;
					obj5 = obj6;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0101;
				case 1:
					reportSDKModule4 = reportSDKModule5;
					reportSDKModule6 = reportSDKModule7;
					obj3 = obj4;
					obj5 = obj6;
					num3 = 0;
					goto IL_0101;
				case 0:
					{
						ReportSDKModule reportSDKModule = reportSDKModule2;
						((ReportSDKModule)(reportSDKModule3)).SetReportValue((string)(obj), (string)(obj2), (num2));
						((ReportSDKModule)(reportSDKModule)).SetReportValue((string)("CustomInfo"), (string)("TotalVolume"), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).MainVolume));
						((ReportSDKModule)(reportSDKModule)).SetReportValue((string)("CustomInfo"), (string)("SoundEffectVolume"), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).SoundEffectVolume));
						((ReportSDKModule)(reportSDKModule)).SetReportValue((string)("CustomInfo"), (string)("MusicVolume"), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).MusicVolume));
						((ReportSDKModule)(reportSDKModule)).SetReportValue((string)("CustomInfo"), (string)("ChrVoiceVolume"), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).VoiceVolume));
						((ReportSDKModule)(reportSDKModule)).SetReportValue((string)("CustomInfo"), (string)("UIVolume"), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).UIVolume));
						return;
					}
					IL_0101:
					num2 = num3;
					obj2 = obj5;
					obj = obj3;
					reportSDKModule3 = reportSDKModule6;
					reportSDKModule2 = reportSDKModule4;
					num = 0;
					continue;
				}
				ReportSDKModule reportSDKModule8 = ((SDKManager)(SDKManager.Instance)).GetModule<ReportSDKModule>();
				((ReportSDKModule)(reportSDKModule8)).SetReportValue((string)("CustomInfo"), (string)("GraphicLevel"), ((int)((DeviceProfileManager)(DeviceProfileManager.Instance)).SelectedGrade));
				((ReportSDKModule)(reportSDKModule8)).SetReportValue((string)("CustomInfo"), (string)("UIAdap"), (((SettingsData)(((SettingsComponent)(self)).SettingsData)).StrangeScreenAdp));
				if (!((SettingsData)(((SettingsComponent)(self)).SettingsData)).AutoJumpReadPlot)
				{
					obj6 = "AutoJumpReadPlot";
					obj4 = "CustomInfo";
					reportSDKModule7 = reportSDKModule8;
					reportSDKModule5 = reportSDKModule8;
					num = 1;
				}
				else
				{
					obj6 = "AutoJumpReadPlot";
					obj4 = "CustomInfo";
					reportSDKModule7 = reportSDKModule8;
					reportSDKModule5 = reportSDKModule8;
					num = 2;
				}
			}
		}
	}
}
