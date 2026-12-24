namespace VGame.YIUI.Settings
{
	public sealed class SwitchControlTypeWidget : SwitchControlTypeWidgetBase
	{
		private SettingsSliderItem sliderItem;

		private SettingsDropdownItem dropDownItem;

		private SettingsStwitchItem switchItem;

		private SettingsViewItem viewItem;

		private LogintBtnItem loginBtnItem;

		protected override void Initialize()
		{
		}

		public void UpdateData(CClientSetting data)
		{
			if (data != null)
			{
				switch (0)
				{
				}
				((SwitchControlTypeWidget)(this)).SetState((CClientSetting)(data));
			}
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

		private LogintBtnItem CreateLoginBtnItem()
		{
			int num = 0;
			LogintBtnItem logintBtnItem = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					logintBtnItem = YIUIFactory.Instantiate<LogintBtnItem>((RectTransform)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_LoginYIUIPrefabSlot.rectTransform));
					if (logintBtnItem != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					((RectTransform)(logintBtnItem.OwnerRectTransform)).anchoredPosition = (Vector2.zero);
					break;
				default:
					if (!(UnityEngine.Object)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_LoginYIUIPrefabSlot) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return null;
				}
				break;
			}
			return logintBtnItem;
		}

		protected void SetState(CClientSetting data)
		{
			if (data == null)
			{
				return;
			}
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 7:
					((SettingsViewItem)(viewItem)).SetData((CClientSetting)(data));
					return;
				case 16:
					((SettingsDropdownItem)(dropDownItem)).SetData((CClientSetting)(data));
					return;
				case 26:
					((SettingsStwitchItem)(switchItem)).SetData((CClientSetting)(data));
					return;
				case 10:
					num = ((UnityEngine.Object)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_LoginYIUIPrefabSlot) == (UnityEngine.Object)(null) ? 9 : 21);
					break;
				case 6:
					((UIStateBinder)(((SwitchControlTypeWidgetBase)(this)).u_ComCompoenttypeswitch)).ApplyState((0));
					if (sliderItem == null)
					{
						num = 17;
						break;
					}
					goto IL_03ea;
				case 13:
					((LogintBtnItem)(loginBtnItem)).SetData((CClientSetting)(data));
					return;
				case 24:
					((SettingsSliderItem)(sliderItem)).SetData((CClientSetting)(data));
					return;
				case 0:
					((UIStateBinder)(((SwitchControlTypeWidgetBase)(this)).u_ComCompoenttypeswitch)).ApplyState((3));
					if (viewItem == null)
					{
						num = 2;
						break;
					}
					goto IL_025f;
				case 11:
					num = ((UnityEngine.Object)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_Switch_1YIUIPrefabSlot) == (UnityEngine.Object)(null) ? 18 : 0);
					break;
				case 8:
					num = ((!(UnityEngine.Object)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_DropDownYIUIPrefabSlot) == (UnityEngine.Object)(null)) ? 23 : 5);
					break;
				case 9:
					Log.Error((string)("[Settings] 退出登录槽位缺失 param=" + ((CClientSetting)(data)).SettingParam));
					return;
				case 2:
					viewItem = YIUIFactory.Instantiate<SettingsViewItem>((RectTransform)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_Switch_1YIUIPrefabSlot.rectTransform));
					goto IL_025f;
				case 5:
					Log.Error((string)("[Settings] 下拉槽位缺失 param=" + ((CClientSetting)(data)).SettingParam));
					return;
				case 19:
					Log.Error((string)("[Settings] 滑条槽位缺失 param=" + ((CClientSetting)(data)).SettingParam));
					return;
				case 21:
					((UIStateBinder)(((SwitchControlTypeWidgetBase)(this)).u_ComCompoenttypeswitch)).ApplyState((4));
					if (loginBtnItem == null)
					{
						num = 3;
						break;
					}
					goto IL_00bc;
				case 23:
					((UIStateBinder)(((SwitchControlTypeWidgetBase)(this)).u_ComCompoenttypeswitch)).ApplyState((1));
					if (dropDownItem == null)
					{
						num = 25;
						break;
					}
					goto IL_03f5;
				case 20:
					((UIStateBinder)(((SwitchControlTypeWidgetBase)(this)).u_ComCompoenttypeswitch)).ApplyState((2));
					if (switchItem == null)
					{
						num = 1;
						break;
					}
					goto IL_03a9;
				default:
				{
					EOptionType eOptionType = ((CClientSetting)(data)).OptionType;
					num = (eOptionType - (1)) switch
					{
						EOptionType.BANNER => 8, 
						EOptionType.SLIDER => 14, 
						EOptionType.DROPDOWN => 12, 
						EOptionType.LOGOUT => 11, 
						EOptionType.SWITCH => 10, 
						_ => 15, 
					};
					break;
				}
				case 14:
					num = ((UnityEngine.Object)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_SwitchYIUIPrefabSlot) == (UnityEngine.Object)(null) ? 22 : 20);
					break;
				case 22:
					Log.Error((string)("[Settings] 开关槽位缺失 param=" + ((CClientSetting)(data)).SettingParam));
					return;
				case 3:
					loginBtnItem = ((SwitchControlTypeWidget)(this)).CreateLoginBtnItem();
					goto IL_00bc;
				case 12:
					num = ((UnityEngine.Object)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_SliderYIUIPrefabSlot) == (UnityEngine.Object)(null) ? 19 : 6);
					break;
				case 18:
					Log.Error((string)("[Settings] 外链槽位缺失 param=" + ((CClientSetting)(data)).SettingParam));
					return;
				case 25:
					dropDownItem = YIUIFactory.Instantiate<SettingsDropdownItem>((RectTransform)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_DropDownYIUIPrefabSlot.rectTransform));
					goto IL_03f5;
				case 17:
					sliderItem = YIUIFactory.Instantiate<SettingsSliderItem>((RectTransform)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_SliderYIUIPrefabSlot.rectTransform));
					goto IL_03ea;
				case 1:
					switchItem = YIUIFactory.Instantiate<SettingsStwitchItem>((RectTransform)(((SwitchControlTypeWidgetBase)(this)).u_ComSlot_SwitchYIUIPrefabSlot.rectTransform));
					goto IL_03a9;
				case 15:
					{
						Log.Error((string)($"[Settings] 未实现的选项类型 {((CClientSetting)(data)).OptionType} param={((CClientSetting)(data)).SettingParam}"));
						return;
					}
					IL_025f:
					num = 7;
					break;
					IL_03a9:
					num = 26;
					break;
					IL_03f5:
					num = 16;
					break;
					IL_00bc:
					num = 13;
					break;
					IL_03ea:
					num = 24;
					break;
				}
			}
		}
	}
}
