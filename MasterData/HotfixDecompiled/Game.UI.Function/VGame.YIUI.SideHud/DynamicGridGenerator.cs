namespace VGame.YIUI.SideHud
{
	[RequireComponent(typeof(RectTransform))]
	public class DynamicGridGenerator : MonoBehaviour
	{
		private int maxGridCount = 9;

		private float totalLength = 821842591;

		private GameObject gridCellPrefab;

		private RectTransform _parentRect;

		private List<RectTransform> childs = new List<RectTransform>();

		private bool isInit;

		private void Init()
		{
			Transform transform = default;
						goto __obf_state_228_default;
			__obf_state_228_default:
				transform = ((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((ExprUtility.Multiply((-1691519837), (0))));
				if ((UnityEngine.Object)(transform))
				{
					goto __obf_state_228_2;
				}
				goto IL_0066;
			__obf_state_228_2:
				gridCellPrefab = ((UnityEngine.Component)(transform)).gameObject;
				goto IL_0066;
			__obf_state_228_1:
				{
					_parentRect = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
					totalLength = ((RectTransform)(_parentRect)).sizeDelta.x;
					isInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			IL_0066:
				goto __obf_state_228_1;


		}

		private void GenerateGridCells()
		{
			int num = 8;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			float x = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num5 >= num3)
					{
						goto IL_02d2;
					}
					num = 10;
					break;
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(childs[num2])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					float y = ((RectTransform)(childs[num2])).sizeDelta.y;
					((RectTransform)(childs[num2])).sizeDelta = (new Vector2(x, y));
					num2 += 1;
					goto IL_0138;
				}
				case 6:
					((GameObject)(((UnityEngine.Component)(childs[num4])).gameObject)).SetActive((((byte)(0))) != 0);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0162;
				case 0:
					if (num2 >= maxGridCount)
					{
						return;
					}
					num = 1;
					break;
				case 10:
				{
					RectTransform rectTransform = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(gridCellPrefab), (Transform)(((UnityEngine.Component)(this)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetComponent<RectTransform>();
					childs.Add(rectTransform);
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(x, ((RectTransform)(rectTransform)).sizeDelta.y));
					num5 += 1;
					goto IL_004c;
				}
				default:
					if (!isInit)
					{
						num = 7;
						break;
					}
					goto IL_012c;
				case 11:
					num = ((num4 < childs.Count) ? 6 : 2);
					break;
				case 5:
					num5 = 0;
					goto IL_004c;
				case 9:
					num4 = 0;
					goto IL_0162;
				case 3:
					((DynamicGridGenerator)(this)).UpdateChilds();
					((RectTransform)(_parentRect)).sizeDelta = (new Vector2(totalLength, ((RectTransform)(_parentRect)).sizeDelta.y));
					x = totalLength / (float)maxGridCount;
					num3 = maxGridCount - childs.Count;
					if (num3 > 0)
					{
						num = 5;
						break;
					}
					goto IL_02d2;
				case 2:
					num2 = 0;
					goto IL_0138;
				case 7:
					{
						((DynamicGridGenerator)(this)).Init();
						goto IL_012c;
					}
					IL_0162:
					num = 11;
					break;
					IL_0138:
					num = 0;
					break;
					IL_012c:
					num = 3;
					break;
					IL_004c:
					num = 4;
					break;
					IL_02d2:
					num = 9;
					break;
				}
			}
		}

		private void UpdateChilds()
		{
			int num2 = default;
						goto __obf_state_229_default;
			__obf_state_229_1:
				childs.Add(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num2)))).GetComponent<RectTransform>());
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_009c;
			__obf_state_229_2:
				if (num2 >= ((Transform)(((UnityEngine.Component)(this)).transform)).childCount)
				{
					return;
				}
				goto __obf_state_229_1;
			__obf_state_229_default:
				{
					childs.Clear();
					num2 = 0;
					goto IL_009c;
				}
			IL_009c:
				goto __obf_state_229_2;


		}

		public void UpdateMaxGridCount(int newMaxCount)
		{
			maxGridCount = newMaxCount;
			((DynamicGridGenerator)(this)).GenerateGridCells();
		}
	}
}
