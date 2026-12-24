namespace VGame.YIUI.PlotRecap
{
	public class TMP_Dropdown_WithLocker : TMP_Dropdown
	{
		private Func<int, bool> _unlockedGetter;

		private int _createCursor;

		public void SetUnlockedGetter(Func<int, bool> getter)
		{
			_unlockedGetter = null;
			_unlockedGetter = getter;
		}

		protected override GameObject CreateDropdownList(GameObject template)
		{
			_createCursor = 0;
			return ((TMP_Dropdown)(this)).CreateDropdownList((GameObject)(template));
		}

		protected override DropdownItem CreateItem(DropdownItem itemTemplate)
		{
			int num = 11;
			int num2 = default;
			int num4 = default;
			DropdownItem dropdownItem = default;
			UIStateBinder uIStateBinder = default;
			Item_DropdownMenuBase.EItemdifferentstatus eItemdifferentstatus = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					num = ((_unlockedGetter != null) ? 8 : 10);
					continue;
				case 3:
					num = ((num2 == ((TMP_Dropdown)(this)).value) ? 0 : 2);
					continue;
				case 8:
					num3 = (_unlockedGetter(num2) ? 1 : 0);
					goto IL_01ac;
				case 7:
					num = ((num4 != 0) ? 3 : 6);
					continue;
				case 9:
					UnityEngine.Debug.LogError(("[TMP_Dropdown_WithLocker] 选项行 Item 上未找到 UIStateBinder，请检查下拉模板。"));
					return dropdownItem;
				case 10:
					num3 = 1;
					goto IL_01ac;
				case 4:
					uIStateBinder = ((UnityEngine.Component)(dropdownItem)).GetComponent<UIStateBinder>();
					num = ((UnityEngine.Object)(uIStateBinder) == (UnityEngine.Object)(null) ? 9 : 5);
					continue;
				case 6:
					eItemdifferentstatus = (Item_DropdownMenuBase.EItemdifferentstatus)2;
					goto IL_0131;
				case 2:
					eItemdifferentstatus = (Item_DropdownMenuBase.EItemdifferentstatus)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0131;
				case 0:
					eItemdifferentstatus = (Item_DropdownMenuBase.EItemdifferentstatus)(1);
					goto IL_0131;
				case 1:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState(((int)eItemdifferentstatus));
						return dropdownItem;
					}
					IL_0131:
					num = 1;
					continue;
					IL_01ac:
					num4 = num3;
					num = 7;
					continue;
				}
				dropdownItem = ((TMP_Dropdown)(this)).CreateItem((TMP_Dropdown.DropdownItem)(itemTemplate));
				int createCursor = _createCursor;
				_createCursor = createCursor + (1);
				num2 = createCursor;
				if ((UnityEngine.Object)(dropdownItem) == (UnityEngine.Object)(null))
				{
					return dropdownItem;
				}
				num = 4;
			}
		}
	}
}
