namespace VGame.YIUI.Settings
{
	public sealed class SettingsSliderItem : SettingsSliderItemBase
	{
		private CClientSetting settingData;

		private SettingsComponent settingsComponent;

		private bool initOver;

		private bool applying;

		protected override void Initialize()
		{
			settingsComponent = ((Entity)(YIUIComponent.ClientScene)).SettingsComp();
			((UnityEvent<float>)(((UnityEngine.UI.Slider)(((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(OnSliderValueChanged)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(CClientSetting data)
		{
			settingData = data;
			applying = (byte)(1) != 0;
			((SettingsSliderItem)(this)).UpdateSlider((((byte)(1))) != 0, (1913848805));
			applying = (byte)(0) != 0;
			initOver = (byte)(1) != 0;
			((TMP_Text)(((SettingsSliderItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(((CClientSetting)(settingData)).SettingName);
		}

		private void OnSliderValueChanged(float value)
		{
						goto __obf_state_246_default;
			__obf_state_246_1:
				if (initOver)
				{
					goto __obf_state_246_0;
				}
				return;
			__obf_state_246_default:
				if (!applying)
				{
					goto __obf_state_246_1;
				}
				return;
			__obf_state_246_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				((SettingsSliderItem)(this)).UpdateSlider((((byte)(0))) != 0, (value));
				return;


		}

		private void UpdateSlider(bool isInit, float value)
		{
			int num = 33;
			UnityEngine.UI.Slider slider21 = default;
			float num13 = default;
			VolumeType volumeType = default;
			UnityEngine.UI.Slider slider16 = default;
			UnityEngine.UI.Slider slider5 = default;
			UnityEngine.UI.Slider slider17 = default;
			float num10 = default;
			UnityEngine.UI.Slider slider12 = default;
			float num6 = default;
			UnityEngine.UI.Slider slider11 = default;
			UnityEngine.UI.Slider slider7 = default;
			UnityEngine.UI.Slider slider2 = default;
			UnityEngine.UI.Slider slider19 = default;
			float num12 = default;
			string text = default;
			UnityEngine.UI.Slider slider9 = default;
			UnityEngine.UI.Slider slider18 = default;
			float num11 = default;
			UnityEngine.UI.Slider slider14 = default;
			float num8 = default;
			while (true)
			{
				UnityEngine.UI.Slider slider15;
				float num9;
				UnityEngine.UI.Slider slider10;
				float num5;
				UnityEngine.UI.Slider slider6;
				float num3;
				UnityEngine.UI.Slider slider8;
				float num4;
				UnityEngine.UI.Slider slider13;
				float num7;
				UnityEngine.UI.Slider slider;
				float num2;
				switch (num)
				{
				case 16:
					((UnityEngine.UI.Slider)(slider21)).value = (num13);
					goto IL_010e;
				case 8:
				{
					volumeType = (VolumeType)ExprUtility.Add((2018297415), (-2018297411));
					UnityEngine.UI.Slider slider23 = ((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider;
					if (!isInit)
					{
						slider16 = slider23;
						num = 6;
					}
					else
					{
						slider16 = slider23;
						num = 12;
					}
					break;
				}
				case 21:
				{
					volumeType = (VolumeType)ExprUtility.Multiply((-1691519837), (0));
					UnityEngine.UI.Slider slider4 = ((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider;
					if (!isInit)
					{
						slider5 = slider4;
						num = 10;
					}
					else
					{
						slider5 = slider4;
						num = 24;
					}
					break;
				}
				case 19:
					if (((CClientSetting)(settingData)).SettingParam == "irregular_screen_UI")
					{
						num = 32;
						break;
					}
					goto IL_044d;
				case 12:
					slider15 = slider16;
					num9 = (int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).UIVolume;
					goto IL_05bd;
				case 3:
					((UnityEngine.UI.Slider)(slider17)).value = (num10);
					goto IL_010e;
				default:
					num = ((((CClientSetting)(settingData)).MajorType != (EMajorType)(1)) ? 2 : 19);
					break;
				case 20:
					((UnityEngine.UI.Slider)(slider12)).value = (num6);
					goto IL_010e;
				case 27:
					slider10 = slider11;
					num5 = (int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).SoundEffectVolume;
					goto IL_0542;
				case 9:
					slider6 = slider7;
					num3 = value;
					goto IL_0519;
				case 6:
					slider15 = slider16;
					num9 = value;
					goto IL_05bd;
				case 29:
				{
					volumeType = (VolumeType)2;
					UnityEngine.UI.Slider slider3 = ((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider;
					if (!isInit)
					{
						slider2 = slider3;
						num = 17;
					}
					else
					{
						slider2 = slider3;
						num = 15;
					}
					break;
				}
				case 13:
					((UnityEngine.UI.Slider)(slider19)).value = (num12);
					if (!isInit)
					{
						num = 34;
						break;
					}
					goto IL_044d;
				case 14:
					num = ((!(text == "dialog_vol")) ? 11 : 21);
					break;
				case 1:
				{
					volumeType = (VolumeType)(1);
					UnityEngine.UI.Slider slider24 = ((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider;
					if (!isInit)
					{
						slider7 = slider24;
						num = 9;
					}
					else
					{
						slider7 = slider24;
						num = 23;
					}
					break;
				}
				case 26:
					volumeType = (VolumeType)ExprUtility.Xor((-2097817526), (-2097817525));
					text = ((CClientSetting)(settingData)).SettingParam;
					num = ((!(text == "master_vol")) ? 5 : 1);
					break;
				case 31:
				{
					volumeType = (VolumeType)3;
					UnityEngine.UI.Slider slider22 = ((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider;
					if (!isInit)
					{
						slider11 = slider22;
						num = 22;
					}
					else
					{
						slider11 = slider22;
						num = 27;
					}
					break;
				}
				case 4:
					num = ((text == "music_vol") ? 29 : 14);
					break;
				case 32:
				{
					UnityEngine.UI.Slider slider20 = ((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider;
					if (!isInit)
					{
						slider9 = slider20;
						num = 0;
					}
					else
					{
						slider9 = slider20;
						num = 28;
					}
					break;
				}
				case 28:
					slider8 = slider9;
					num4 = (int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).StrangeScreenAdp;
					goto IL_04f0;
				case 25:
					((UnityEngine.UI.Slider)(slider18)).value = (num11);
					goto IL_010e;
				case 24:
					slider13 = slider5;
					num7 = (int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).VoiceVolume;
					goto IL_0594;
				case 11:
					if (!(text == "ui_vol"))
					{
						goto IL_010e;
					}
					num = 8;
					break;
				case 30:
					((UnityEngine.UI.Slider)(slider14)).value = (num8);
					goto IL_010e;
				case 10:
					slider13 = slider5;
					num7 = value;
					goto IL_0594;
				case 17:
					slider = slider2;
					num2 = value;
					goto IL_056b;
				case 22:
					slider10 = slider11;
					num5 = value;
					goto IL_0542;
				case 0:
					slider8 = slider9;
					num4 = value;
					goto IL_04f0;
				case 23:
					slider6 = slider7;
					num3 = (int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).MainVolume;
					goto IL_0519;
				case 34:
					((SettingsComponent)(settingsComponent)).SetStrangeScreenAdp((value), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_044d;
				case 2:
					if (((CClientSetting)(settingData)).MajorType == (EMajorType)2)
					{
						num = 26;
						break;
					}
					goto IL_044d;
				case 18:
					((SettingsComponent)(settingsComponent)).SetVolume((VolumeType)((int)volumeType), (value), (((byte)(1))) != 0);
					goto IL_044d;
				case 5:
					num = ((text == "sound_vol") ? 31 : 4);
					break;
				case 15:
					slider = slider2;
					num2 = (int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).MusicVolume;
					goto IL_056b;
				case 7:
					{
						((TMP_Text)(((SettingsSliderItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(((int)((UnityEngine.UI.Slider)(((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider)).value).ToString());
						return;
					}
					IL_044d:
					num = 7;
					break;
					IL_056b:
					num6 = num2;
					slider12 = slider;
					num = 20;
					break;
					IL_0594:
					num10 = num7;
					slider17 = slider13;
					num = 3;
					break;
					IL_04f0:
					num12 = num4;
					slider19 = slider8;
					num = 13;
					break;
					IL_0519:
					num8 = num3;
					slider14 = slider6;
					num = 30;
					break;
					IL_0542:
					num13 = num5;
					slider21 = slider10;
					num = 16;
					break;
					IL_05bd:
					num11 = num9;
					slider18 = slider15;
					num = 25;
					break;
					IL_010e:
					if (!isInit)
					{
						num = 18;
						break;
					}
					goto IL_044d;
				}
			}
		}
	}
}
