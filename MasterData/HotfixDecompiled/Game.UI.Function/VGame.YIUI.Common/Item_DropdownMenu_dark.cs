namespace VGame.YIUI.Common
{
	public sealed class Item_DropdownMenu_dark : Item_DropdownMenu_darkBase
	{
		private static readonly List<Item_DropdownMenu_dark> s_overallMenus = new List<Item_DropdownMenu_dark>();

		private static readonly List<Item_DropdownMenu_dark> s_advancedMenus = new List<Item_DropdownMenu_dark>();

		private static bool s_refreshingMenu;

		private CClientSetting settingData;

		private List<PerformanceLevel> _detailLevels;

		private bool initOver;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Item_DropdownMenu_dark)(this)).RegisterMenu();
		}

		protected override void OnDisable()
		{
			((Item_DropdownMenu_dark)(this)).UnregisterMenu();
		}

		protected override void OnDestroy()
		{
			((Item_DropdownMenu_dark)(this)).UnregisterMenu();
		}

		protected override void OnEventGraphicsLevelDropdownAction(int p1)
		{
			if (s_refreshingMenu)
			{
				return;
			}
			int num = 3;
			List<GradeChoice> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DeviceProfileManager)(DeviceProfileManager.Instance)).SelectedGrade = (EGMGrade)((int)list[p1].grade);
					Item_DropdownMenu_dark.RefreshOverallMenus();
					Item_DropdownMenu_dark.RefreshAdvancedMenus();
					Item_DropdownMenu_dark.NotifyQualityChanged();
					return;
				case 2:
					if (!((DeviceProfileManager)(DeviceProfileManager.Instance)).IsCustomGrade)
					{
						num = 4;
						break;
					}
					goto IL_0111;
				case 8:
					num = (((Item_DropdownMenu_dark)(this)).IsOverallGradeMenu() ? 5 : 0);
					break;
				case 0:
					num = ((!((Item_DropdownMenu_dark)(this)).IsAdvancedMenu()) ? 6 : 2);
					break;
				default:
					if (settingData != null)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					PerformanceManager.ApplyCustomSetting((PerformanceType)((int)((CClientSetting)(settingData)).PerformanceType), (PerformanceLevel)((int)((Item_DropdownMenu_dark)(this)).DetailLevelAt((p1))));
					Item_DropdownMenu_dark.RefreshOverallMenus();
					Item_DropdownMenu_dark.NotifyQualityChanged();
					return;
				case 4:
					((DeviceProfileManager)(DeviceProfileManager.Instance)).SelectedGrade = (EGMGrade)(6);
					goto IL_0111;
				case 5:
					list = Item_DropdownMenu_dark.AllGradeChoices();
					if ((uint)p1 < (uint)list.Count)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					{
						PerformanceManager.ApplyCustomSetting((PerformanceType)((int)((CClientSetting)(settingData)).PerformanceType), (PerformanceLevel)((int)((Item_DropdownMenu_dark)(this)).DetailLevelAt((p1))));
						Item_DropdownMenu_dark.NotifyQualityChanged();
						return;
					}
					IL_0111:
					num = 7;
					break;
				}
			}
		}

		private static void NotifyQualityChanged()
		{
			int num = 0;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					break;
				}
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			}
		}

		public void SetData(CClientSetting data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_DropdownMenu_dark)(this)).FillOverallGrade();
					goto IL_00aa;
				case 4:
					((Item_DropdownMenu_dark)(this)).FillDetailOptions();
					goto IL_00aa;
				case 0:
					((Behaviour)(((Item_DropdownMenu_darkBase)(this)).u_ComImg_OutLineImage)).enabled = (((byte)(0))) != 0;
					num = ((!((Item_DropdownMenu_dark)(this)).IsOverallGradeMenu()) ? 4 : 1);
					continue;
				case 2:
					{
						TMP_Dropdown_WithBorder tMP_Dropdown_WithBorder = ((Item_DropdownMenu_darkBase)(this)).u_ComItem_DropdownMenu_darkTMP_Dropdown_WithBorder;
						tMP_Dropdown_WithBorder.onDropdownExpanded = ShowOutLineImage;
						tMP_Dropdown_WithBorder.onDropdownCollapsed = HideOutLineImage;
						((Item_DropdownMenu_dark)(this)).RegisterMenu();
						return;
					}
					IL_00aa:
					num = 2;
					continue;
				}
				settingData = data;
				_detailLevels = null;
				((Item_DropdownMenu_dark)(this)).UnregisterMenu();
				if (settingData != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void FillOverallGrade()
		{
			int num = 2;
			List<TMP_Dropdown.OptionData> list2 = default;
			List<GradeChoice> list = default;
			int num2 = default;
			GradeChoice gradeChoice = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
					list2.Add(new TMP_Dropdown.OptionData("暂时不可用"));
					goto IL_00df;
				case 7:
					((Item_DropdownMenu_dark)(this)).SelectOverall((List<GradeChoice>)(list));
					return;
				case 8:
					((Item_DropdownMenu_dark)(this)).BindOptions((List<TMP_Dropdown.OptionData>)(list2));
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					return;
				case 4:
					if (num2 >= list.Count)
					{
						goto IL_00df;
					}
					num = 1;
					break;
				case 1:
					gradeChoice = list[num2];
					if (!string.IsNullOrEmpty(gradeChoice.cnName))
					{
						num = 0;
						break;
					}
					text = gradeChoice.showName;
					goto IL_017d;
				case 6:
				{
					string text2 = (string)obj;
					list2.Add(new TMP_Dropdown.OptionData(text2));
					num2 += 1;
					goto IL_00c7;
				}
				default:
					list = Item_DropdownMenu_dark.AllGradeChoices();
					list2 = new List<TMP_Dropdown.OptionData>();
					num = ((list.Count <= 0) ? 3 : 5);
					break;
				case 0:
					text = gradeChoice.cnName;
					goto IL_017d;
				case 5:
					{
						num2 = 0;
						goto IL_00c7;
					}
					IL_00c7:
					num = 4;
					break;
					IL_00df:
					num = 8;
					break;
					IL_017d:
					obj = text;
					num = 6;
					break;
				}
			}
		}

		private void FillDetailOptions()
		{
			int num = 6;
			List<TMP_Dropdown.OptionData> list = default;
			PerformanceLevelChoices performanceLevelChoices = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Item_DropdownMenu_dark)(this)).BindOptions((List<TMP_Dropdown.OptionData>)(list));
					if (performanceLevelChoices.hasCurrent)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					num = ((num2 >= performanceLevelChoices.options.Count) ? 3 : 5);
					continue;
				case 5:
					_detailLevels.Add(performanceLevelChoices.options[num2].level);
					list.Add(new TMP_Dropdown.OptionData(performanceLevelChoices.options[num2].desc));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					performanceLevelChoices = PerformanceManager.GetAvailableLevels((PerformanceType)((int)((CClientSetting)(settingData)).PerformanceType));
					list = new List<TMP_Dropdown.OptionData>();
					num = ((performanceLevelChoices.options.Count > 0) ? 4 : 0);
					continue;
				case 0:
					list.Add(new TMP_Dropdown.OptionData("暂时不可用"));
					((Item_DropdownMenu_dark)(this)).BindOptions((List<TMP_Dropdown.OptionData>)(list));
					return;
				case 2:
					((Item_DropdownMenu_dark)(this)).SelectDetail((PerformanceLevel)((int)performanceLevelChoices.currentLevel));
					return;
				case 4:
					_detailLevels = new List<PerformanceLevel>(performanceLevelChoices.options.Count);
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		private bool IsOverallGradeMenu()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CClientSetting)(settingData)).PerformanceType == (EPerformanceType)999;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((settingData != null) ? 0 : 1);
			}
		}

		private bool IsAdvancedMenu()
		{
						goto __obf_state_1247_default;
			__obf_state_1247_1:
				return (((Item_DropdownMenu_dark)(this)).IsOverallGradeMenu() ? 1 : 0) == 0;
			__obf_state_1247_default:
				if (settingData != null)
				{
					goto __obf_state_1247_2;
				}
				goto IL_001e;
			__obf_state_1247_2:
				if (((CClientSetting)(settingData)).MinorType == (EMinorType)2)
				{
					goto __obf_state_1247_1;
				}
				goto IL_001e;
			__obf_state_1247_0:
				{
					return (byte)(0) != 0;
				}
			IL_001e:
				goto __obf_state_1247_0;


		}

		private static List<GradeChoice> AllGradeChoices()
		{
			DeviceProfileManager deviceProfileManager = DeviceProfileManager.Instance;
			return CustomSettingMetaConfig.GetSelectableGradeChoices((CustomSettingMetaConfig)(PerformanceManager.GetMetaConfig()), (ETCPlatform)((int)((DeviceProfileManager)(deviceProfileManager)).GetCurrentPlatform()), (EGMGrade)((int)((DeviceProfileManager)(deviceProfileManager)).SelectedGrade));
		}

		private static void RefreshOverallMenus()
		{
			int num = 0;
			int num2 = default;
			Item_DropdownMenu_dark item_DropdownMenu_dark = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0043;
				case 2:
					if (num2 >= s_overallMenus.Count)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					Item_DropdownMenu_dark item_DropdownMenu_dark2 = s_overallMenus[num2];
					if (item_DropdownMenu_dark2 == null)
					{
						item_DropdownMenu_dark = item_DropdownMenu_dark2;
						num = 3;
					}
					else
					{
						item_DropdownMenu_dark = item_DropdownMenu_dark2;
						num = 5;
					}
					break;
				}
				case 3:
					num = 4;
					break;
				case 5:
					((Item_DropdownMenu_dark)(item_DropdownMenu_dark)).FillOverallGrade();
					goto case 3;
				case 4:
					{
						num2 += 1;
						goto IL_0043;
					}
					IL_0043:
					num = 2;
					break;
				}
			}
		}

		private static void RefreshAdvancedMenus()
		{
			int num = 1;
			int num2 = default;
			Item_DropdownMenu_dark item_DropdownMenu_dark2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0026;
				case 5:
					num = 3;
					break;
				case 2:
					((Item_DropdownMenu_dark)(item_DropdownMenu_dark2)).SelectDetailFromCurrent();
					goto case 5;
				case 0:
					if (num2 < s_advancedMenus.Count)
					{
						num = 4;
						break;
					}
					return;
				case 4:
				{
					Item_DropdownMenu_dark item_DropdownMenu_dark = s_advancedMenus[num2];
					if (item_DropdownMenu_dark == null)
					{
						item_DropdownMenu_dark2 = item_DropdownMenu_dark;
						num = 5;
					}
					else
					{
						item_DropdownMenu_dark2 = item_DropdownMenu_dark;
						num = 2;
					}
					break;
				}
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0026;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		private void SelectOverall(List<GradeChoice> choices)
		{
			if (choices == null)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			int num3 = default;
			EGMGrade eGMGrade = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = num3;
					goto IL_0086;
				case 0:
					num = ((choices[num3].grade == eGMGrade) ? 5 : 2);
					break;
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_004d;
				case 4:
					if (num3 >= choices.Count)
					{
						goto IL_0086;
					}
					num = 0;
					break;
				default:
					eGMGrade = ((DeviceProfileManager)(DeviceProfileManager.Instance)).SelectedGrade;
					num2 = 0;
					num3 = 0;
					goto IL_004d;
				case 3:
					{
						((Item_DropdownMenu_dark)(this)).SetDropdownIndex((num2));
						return;
					}
					IL_0086:
					num = 3;
					break;
					IL_004d:
					num = 4;
					break;
				}
			}
		}

		private void SelectDetailFromCurrent()
		{
			PerformanceLevelChoices performanceLevelChoices = default;
						goto __obf_state_1248_default;
			__obf_state_1248_1:
				((Item_DropdownMenu_dark)(this)).SelectDetail((PerformanceLevel)((int)performanceLevelChoices.currentLevel));
				return;
			__obf_state_1248_2:
				performanceLevelChoices = PerformanceManager.GetAvailableLevels((PerformanceType)((int)((CClientSetting)(settingData)).PerformanceType));
				if (performanceLevelChoices.hasCurrent)
				{
					goto __obf_state_1248_1;
				}
				return;
			__obf_state_1248_default:
				if (settingData != null)
				{
					goto __obf_state_1248_2;
				}
				return;


		}

		private void SelectDetail(PerformanceLevel level)
		{
			int num = 6;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0053;
				case 5:
					num2 = num3;
					goto IL_00c2;
				default:
					level = PerformanceManager.ResolveSelectableLevel((PerformanceType)((int)((CClientSetting)(settingData)).PerformanceType), (PerformanceLevel)((int)level));
					num2 = (int)level;
					if (_detailLevels != null)
					{
						num = 0;
						break;
					}
					goto IL_00c2;
				case 3:
					if (num3 < _detailLevels.Count)
					{
						num = 2;
						break;
					}
					goto IL_00c2;
				case 2:
					num = ((_detailLevels[num3] != level) ? 1 : 5);
					break;
				case 0:
					num2 = 0;
					num3 = 0;
					goto IL_0053;
				case 4:
					{
						((Item_DropdownMenu_dark)(this)).SetDropdownIndex((num2));
						return;
					}
					IL_00c2:
					num = 4;
					break;
					IL_0053:
					num = 3;
					break;
				}
			}
		}

		private PerformanceLevel DetailLevelAt(int index)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _detailLevels[index];
				case 0:
					if (index < _detailLevels.Count)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (_detailLevels != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return (PerformanceLevel)index;
		}

		private void BindOptions(List<TMP_Dropdown.OptionData> options)
		{
			TMP_Dropdown_WithBorder tMP_Dropdown_WithBorder = ((Item_DropdownMenu_darkBase)(this)).u_ComItem_DropdownMenu_darkTMP_Dropdown_WithBorder;
			((TMP_Dropdown)(tMP_Dropdown_WithBorder)).ClearOptions();
			((TMP_Dropdown)(tMP_Dropdown_WithBorder)).AddOptions((List<TMP_Dropdown.OptionData>)(options));
		}

		private void RegisterMenu()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					s_advancedMenus.Add(this);
					return;
				case 3:
					s_overallMenus.Add(this);
					return;
				default:
					((Item_DropdownMenu_dark)(this)).UnregisterMenu();
					num = ((!((Item_DropdownMenu_dark)(this)).IsOverallGradeMenu()) ? 0 : 3);
					break;
				case 0:
					if (((Item_DropdownMenu_dark)(this)).IsAdvancedMenu())
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		private void UnregisterMenu()
		{
			s_overallMenus.Remove(this);
			s_advancedMenus.Remove(this);
		}

		private void SetDropdownIndex(int index)
		{
			int num = 4;
			TMP_Dropdown_WithBorder tMP_Dropdown_WithBorder = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					index = Mathf.Clamp((index), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Subtract((((TMP_Dropdown)(tMP_Dropdown_WithBorder)).options.Count), (1))));
					num = ((((TMP_Dropdown)(tMP_Dropdown_WithBorder)).value == index) ? 2 : 0);
					continue;
				case 3:
					if (((TMP_Dropdown)(tMP_Dropdown_WithBorder)).options != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (((TMP_Dropdown)(tMP_Dropdown_WithBorder)).options.Count == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					((TMP_Dropdown)(tMP_Dropdown_WithBorder)).RefreshShownValue();
					return;
				case 0:
					s_refreshingMenu = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((TMP_Dropdown)(tMP_Dropdown_WithBorder)).value = (index);
					s_refreshingMenu = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				tMP_Dropdown_WithBorder = ((Item_DropdownMenu_darkBase)(this)).u_ComItem_DropdownMenu_darkTMP_Dropdown_WithBorder;
				if (!(UnityEngine.Object)(tMP_Dropdown_WithBorder) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void ShowOutLineImage()
		{
			((Behaviour)(((Item_DropdownMenu_darkBase)(this)).u_ComImg_OutLineImage)).enabled = (((byte)(1))) != 0;
		}

		private void HideOutLineImage()
		{
			((Behaviour)(((Item_DropdownMenu_darkBase)(this)).u_ComImg_OutLineImage)).enabled = (((byte)(0))) != 0;
		}
	}
}
