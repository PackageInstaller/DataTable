namespace VGame.YIUI.Common
{
	public sealed class Tog_BattleTab : Tog_BattleTabBase
	{
		private Action<int> _onSelectionChanged;

		protected override void Initialize()
		{
			((VGameToggleGroup)(((Tog_BattleTabBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnGroupSelectionChanged)));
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
			_onSelectionChanged = null;
		}

		public void Init(int initialIndex, Action<int> onSelectionChanged)
		{
			_onSelectionChanged = onSelectionChanged;
			((Tog_BattleTab)(this)).SetSelectedIndex((initialIndex));
		}

		public void SetSelectedIndex(int index)
		{
			((Tog_BattleTab)(this)).ApplyTabVisual((index));
			((VGameToggleGroup)(((Tog_BattleTabBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup)).SetSelectedIndex((index));
		}

		private void OnGroupSelectionChanged(int idx)
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(idx);
					return;
				}
				((Tog_BattleTab)(this)).ApplyTabVisual((idx));
				Action<int> onSelectionChanged = _onSelectionChanged;
				if (onSelectionChanged == null)
				{
					action = onSelectionChanged;
					num = 0;
				}
				else
				{
					action = onSelectionChanged;
					num = 2;
				}
			}
		}

		private void ApplyTabVisual(int index)
		{
			int num = 5;
			Tog_BattleTab tog_BattleTab3 = default;
			Tog_BattleTab tog_BattleTab6 = default;
			Tog_BattleTab tog_BattleTab2 = default;
			int num3 = default;
			Tog_BattleTab tog_BattleTab = default;
			int num2 = default;
			while (true)
			{
				Tog_BattleTab tog_BattleTab5;
				int num5;
				Tog_BattleTab tog_BattleTab4;
				int num4;
				switch (num)
				{
				case 2:
					tog_BattleTab5 = tog_BattleTab3;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00da;
				case 0:
					tog_BattleTab5 = tog_BattleTab3;
					num5 = 0;
					goto IL_00da;
				case 3:
					tog_BattleTab4 = tog_BattleTab6;
					num4 = 0;
					goto IL_00b3;
				case 4:
					tog_BattleTab4 = tog_BattleTab6;
					num4 = 1;
					goto IL_00b3;
				default:
					if (index != 0)
					{
						tog_BattleTab6 = this;
						num = 4;
					}
					else
					{
						tog_BattleTab6 = this;
						num = 3;
					}
					break;
				case 6:
					((Tog_BattleTabBase)(tog_BattleTab2)).ApplyStateFeature((Tog_BattleTabBase.EFeature)(num3));
					if (index != (1))
					{
						tog_BattleTab3 = this;
						num = 2;
					}
					else
					{
						tog_BattleTab3 = this;
						num = 0;
					}
					break;
				case 1:
					{
						((Tog_BattleTabBase)(tog_BattleTab)).ApplyStateCharater((Tog_BattleTabBase.ECharater)(num2));
						return;
					}
					IL_00b3:
					num3 = num4;
					tog_BattleTab2 = tog_BattleTab4;
					num = 6;
					break;
					IL_00da:
					num2 = num5;
					tog_BattleTab = tog_BattleTab5;
					num = 1;
					break;
				}
			}
		}
	}
}
