namespace VGame.YIUI.DormStory
{
	public sealed class TabItem : TabItemBase
	{
		private Action<EDormStoryTabType> _onValueChanged;

		private DormStoryTabConfig _config;

		public unsafe void Setup(DormStoryTabConfig data, ToggleGroup group, Action<EDormStoryTabType> onSwitchView)
		{
			_config = data;
			_onValueChanged = onSwitchView;
			((TMP_Text)(((TabItemBase)(this)).u_ComTitleTextMeshProUGUI)).text = (string)(data.Title);
			((Toggle)(((TabItemBase)(this)).u_ComTabItemToggle)).group = (ToggleGroup)(group);
			Toggle toggle = ((TabItemBase)(this)).u_ComTabItemToggle;
			Navigation navigation = default;
			((Navigation*)((nint)(&navigation)))->mode = (Navigation.Mode)(ExprUtility.Multiply((-1691519837), (0)));
			((Selectable)(toggle)).navigation = (navigation);
		}

		protected override void OnDestroy()
		{
			_onValueChanged = null;
		}

		protected override void OnEventToggleAction(bool isOn)
		{
			int num = 4;
			Action<EDormStoryTabType> action = default;
			TabItem tabItem2 = default;
			TabItem tabItem3 = default;
			int num3 = default;
			while (true)
			{
				TabItem tabItem;
				int num2;
				switch (num)
				{
				case 2:
					action(_config.TabType);
					return;
				case 0:
					tabItem = tabItem2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b4;
				case 3:
				{
					Action<EDormStoryTabType> onValueChanged = _onValueChanged;
					if (onValueChanged == null)
					{
						action = onValueChanged;
						num = 5;
					}
					else
					{
						action = onValueChanged;
						num = 2;
					}
					break;
				}
				case 5:
					return;
				default:
					if (!isOn)
					{
						tabItem2 = this;
						num = 1;
					}
					else
					{
						tabItem2 = this;
						num = 0;
					}
					break;
				case 6:
					((TabItemBase)(tabItem3)).ApplyStatestatue((TabItemBase.Estatue)(num3));
					if (isOn)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					{
						tabItem = tabItem2;
						num2 = 1;
						goto IL_00b4;
					}
					IL_00b4:
					num3 = num2;
					tabItem3 = tabItem;
					num = 6;
					break;
				}
			}
		}

		public void SetIsOn(bool isOn)
		{
			((Toggle)(((TabItemBase)(this)).u_ComTabItemToggle)).isOn = ((isOn ? ((byte)1) : ((byte)0))) != 0;
		}

		public void SetIsOnWithoutNotify(bool isOn)
		{
			int num = 1;
			TabItem tabItem3 = default;
			TabItem tabItem = default;
			int num2 = default;
			while (true)
			{
				TabItem tabItem2;
				int num3;
				switch (num)
				{
				case 2:
					tabItem2 = tabItem3;
					num3 = 1;
					goto IL_0070;
				case 0:
					tabItem2 = tabItem3;
					num3 = 0;
					goto IL_0070;
				case 3:
					{
						((TabItemBase)(tabItem)).ApplyStatestatue((TabItemBase.Estatue)(num2));
						return;
					}
					IL_0070:
					num2 = num3;
					tabItem = tabItem2;
					num = 3;
					continue;
				}
				((Toggle)(((TabItemBase)(this)).u_ComTabItemToggle)).SetIsOnWithoutNotify(((isOn ? ((byte)1) : ((byte)0))) != 0);
				if (!isOn)
				{
					tabItem3 = this;
					num = 2;
				}
				else
				{
					tabItem3 = this;
					num = 0;
				}
			}
		}

		public void SelectWithoutNotify()
		{
			((TabItem)(this)).SetIsOnWithoutNotify((((byte)(1))) != 0);
		}
	}
}
