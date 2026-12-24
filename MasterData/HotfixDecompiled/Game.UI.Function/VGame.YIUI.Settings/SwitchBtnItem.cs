namespace VGame.YIUI.Settings
{
	public sealed class SwitchBtnItem : SwitchBtnItemBase
	{
		private CClientSetting settingData;

		private SettingsComponent settingsComponent;

		protected override void Initialize()
		{
			settingsComponent = ((Entity)(YIUIComponent.ClientScene)).SettingsComp();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (settingData != null)
					{
						break;
					}
					return;
				case 0:
					((SwitchBtnItem)(this)).SetComponentsValue();
					return;
				}
				num = 0;
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventClickJumpReadPlotBtnActionAction()
		{
			int num = 3;
			Animator animator3 = default;
			Animator animator = default;
			object obj = default;
			bool flag = default;
			while (true)
			{
				Animator animator2;
				string text;
				switch (num)
				{
				case 1:
					animator2 = animator3;
					text = "UI_SwitchBtnItem_Show";
					goto IL_0080;
				case 2:
					animator2 = animator3;
					text = "UI_SwitchBtnItem_Close";
					goto IL_0080;
				case 0:
					{
						((Animator)(animator)).Play((string)(obj));
						((SettingsComponent)(settingsComponent)).SetAutoJumpReadPlot(((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0080:
					obj = text;
					animator = animator2;
					num = 0;
					continue;
				}
				flag = (((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).AutoJumpReadPlot ? 1 : 0) == 0;
				Animator animator4 = ((SwitchBtnItemBase)(this)).u_ComSwitchBtnItemAnimator;
				if (!flag)
				{
					animator3 = animator4;
					num = 2;
				}
				else
				{
					animator3 = animator4;
					num = 1;
				}
			}
		}

		public void SetData(CClientSetting data)
		{
			settingData = data;
			((SwitchBtnItem)(this)).SetComponentsValue();
		}

		private void SetComponentsValue()
		{
			int num = 4;
			CClientSetting cClientSetting4 = default;
			object obj3 = default;
			Animator animator3 = default;
			object obj8 = default;
			object obj7 = default;
			object obj9 = default;
			CClientSetting cClientSetting2 = default;
			object obj5 = default;
			object obj6 = default;
			Animator animator = default;
			object obj = default;
			while (true)
			{
				Animator animator2;
				string text;
				object obj2;
				object obj4;
				object obj10;
				object obj11;
				switch (num)
				{
				case 9:
				{
					CClientSetting cClientSetting3 = settingData;
					if (cClientSetting3 == null)
					{
						cClientSetting4 = cClientSetting3;
						obj3 = "[Settings] 开关按钮 Animator 缺失 param=";
						num = 8;
					}
					else
					{
						cClientSetting4 = cClientSetting3;
						obj3 = "[Settings] 开关按钮 Animator 缺失 param=";
						num = 14;
					}
					break;
				}
				case 11:
				{
					Animator animator4 = ((SwitchBtnItemBase)(this)).u_ComSwitchBtnItemAnimator;
					if (!((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).AutoJumpReadPlot)
					{
						animator3 = animator4;
						num = 3;
					}
					else
					{
						animator3 = animator4;
						num = 10;
					}
					break;
				}
				case 10:
					animator2 = animator3;
					text = "UI_SwitchBtnItem_Default_Open";
					goto IL_0205;
				case 6:
					Log.Error((string)((string)obj8 + (string)obj7));
					return;
				case 14:
					obj2 = obj3;
					obj4 = ((CClientSetting)(cClientSetting4)).SettingParam;
					goto IL_01b0;
				case 7:
					obj10 = obj9;
					obj11 = ((CClientSetting)(cClientSetting2)).SettingParam;
					goto IL_01dc;
				case 13:
					obj10 = obj9;
					obj11 = null;
					goto IL_01dc;
				case 1:
				{
					CClientSetting cClientSetting = settingData;
					if (cClientSetting == null)
					{
						cClientSetting2 = cClientSetting;
						obj9 = "[Settings] 设置数据未就绪 param=";
						num = 13;
					}
					else
					{
						cClientSetting2 = cClientSetting;
						obj9 = "[Settings] 设置数据未就绪 param=";
						num = 7;
					}
					break;
				}
				case 0:
					if (settingsComponent != null)
					{
						num = 5;
						break;
					}
					goto IL_018b;
				default:
					num = ((!(UnityEngine.Object)(((SwitchBtnItemBase)(this)).u_ComSwitchBtnItemAnimator) == (UnityEngine.Object)(null)) ? 0 : 9);
					break;
				case 5:
					if (((SettingsComponent)(settingsComponent)).SettingsData == null)
					{
						goto IL_018b;
					}
					num = 11;
					break;
				case 12:
					Log.Error((string)((string)obj5 + (string)obj6));
					return;
				case 8:
					obj2 = obj3;
					obj4 = null;
					goto IL_01b0;
				case 3:
					animator2 = animator3;
					text = "UI_SwitchBtnItem_Default_Close";
					goto IL_0205;
				case 2:
					{
						((Animator)(animator)).Play((string)(obj));
						return;
					}
					IL_01b0:
					obj7 = obj4;
					obj8 = obj2;
					num = 6;
					break;
					IL_0205:
					obj = text;
					animator = animator2;
					num = 2;
					break;
					IL_018b:
					num = 1;
					break;
					IL_01dc:
					obj6 = obj11;
					obj5 = obj10;
					num = 12;
					break;
				}
			}
		}
	}
}
