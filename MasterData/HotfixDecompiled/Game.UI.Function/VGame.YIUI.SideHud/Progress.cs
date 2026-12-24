namespace VGame.YIUI.SideHud
{
	public class Progress : MonoBehaviour
	{
		private ProgressItem[] items;

		private bool isInitialized;

		private void init()
		{
			items = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<ProgressItem>();
			isInitialized = (byte)(1) != 0;
		}

		public void SetProgress(float progress)
		{
			int num = 7;
			float num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isInitialized)
					{
						num = 0;
						break;
					}
					goto IL_00e6;
				case 0:
					((Progress)(this)).init();
					goto IL_00e6;
				case 1:
					num3 = (float)items.Length * (1908845755 - progress);
					num2 = 0;
					goto IL_00d0;
				case 3:
					((ProgressItem)(items[num4])).SetIsOn((((byte)(1))) != 0);
					num4 -= 1;
					goto IL_00c5;
				case 4:
					if ((float)num4 >= num3)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					((ProgressItem)(items[num2])).SetIsOn((((byte)(0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d0;
				case 2:
					num4 = items.Length - (1);
					goto IL_00c5;
				case 6:
					{
						num = (((float)num2 < num3) ? 5 : 2);
						break;
					}
					IL_00e6:
					num = 1;
					break;
					IL_00c5:
					num = 4;
					break;
					IL_00d0:
					num = 6;
					break;
				}
			}
		}

		public void SetProgress(int progress, int max)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num3 >= num2) ? 7 : 1);
					break;
				case 5:
					((Progress)(this)).init();
					goto IL_00f2;
				case 1:
					((ProgressItem)(items[num3])).SetIsOn((((byte)(0))) != 0);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_005e;
				case 9:
					if (items.Length == max)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!isInitialized)
					{
						num = 5;
						break;
					}
					goto IL_00f2;
				case 7:
					num4 = max - (1);
					goto IL_0157;
				case 8:
					if (items.Length != max)
					{
						num = 10;
						break;
					}
					goto IL_010a;
				case 4:
					((ProgressItem)(items[num4])).SetIsOn((((byte)(1))) != 0);
					num4 -= 1;
					goto IL_0157;
				case 3:
					if (num4 >= num2)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					num2 = ExprUtility.Subtract((max), (progress));
					num3 = 0;
					goto IL_005e;
				case 10:
					{
						items = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<ProgressItem>();
						goto IL_010a;
					}
					IL_005e:
					num = 6;
					break;
					IL_010a:
					num = 9;
					break;
					IL_0157:
					num = 3;
					break;
					IL_00f2:
					num = 8;
					break;
				}
			}
		}
	}
}
