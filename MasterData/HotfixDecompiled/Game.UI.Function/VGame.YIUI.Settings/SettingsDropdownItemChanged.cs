namespace VGame.YIUI.Settings
{
	public class SettingsDropdownItemChanged : MonoBehaviour
	{
		private enum DropdownSelectState
		{
			Select,
			UnSelect
		}

		private void Start()
		{
			int num = 4;
			UIStateBinder[] array = default;
			int num4 = default;
			int num5 = default;
			UIStateBinder uIStateBinder2 = default;
			TMP_Dropdown tMP_Dropdown = default;
			UIStateBinder uIStateBinder3 = default;
			int num3 = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				switch (num)
				{
				case 6:
				{
					UIStateBinder obj = array[num4];
					if (num4 != num5)
					{
						uIStateBinder2 = obj;
						num = 2;
					}
					else
					{
						uIStateBinder2 = obj;
						num = 5;
					}
					continue;
				}
				case 8:
					num5 = ((TMP_Dropdown)(tMP_Dropdown)).value;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0038;
				case 2:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					break;
				case 0:
					if (num4 >= array.Length)
					{
						return;
					}
					num = 6;
					continue;
				default:
					array = ((UnityEngine.Component)(this)).GetComponentsInChildren<UIStateBinder>();
					tMP_Dropdown = ((UnityEngine.Component)(this)).GetComponentInParent<TMP_Dropdown>();
					if ((UnityEngine.Object)(tMP_Dropdown) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					if (array != null)
					{
						num = 9;
						continue;
					}
					goto IL_00c1;
				case 9:
					if (array.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00c1;
				case 7:
					UnityEngine.Debug.LogWarning(("[SettingsDropdownItemChanged] 未找到父级 TMP_Dropdown"));
					return;
				case 3:
					((UIStateBinder)(uIStateBinder3)).ApplyState((num3));
					num4 += 1;
					goto IL_0038;
				case 5:
					uIStateBinder = uIStateBinder2;
					num2 = 0;
					break;
				case 1:
					{
						UnityEngine.Debug.LogWarning(("[SettingsDropdownItemChanged] 未找到 UIStateBinder 组件"));
						return;
					}
					IL_0038:
					num = 0;
					continue;
					IL_00c1:
					num = 1;
					continue;
				}
				num3 = num2;
				uIStateBinder3 = uIStateBinder;
				num = 3;
			}
		}
	}
}
