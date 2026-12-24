namespace VGame.Mono
{
	public class RedDotMonoView : MonoBehaviour
	{
		[HideInInspector]
		public bool isRedDotActive;

		private GameObject redDotGameObject;

		private Text redDotCountLabel;

		public bool isRedDotFromPool;

		public Vector3 RedDotScale = Vector3.one;

		public Vector2 PositionOffset = Vector2.zero;

		public void SetTarget(GameObject go)
		{
			redDotGameObject = go;
		}

		public void Show(GameObject redDotGameObject, bool fromPool)
		{
			isRedDotFromPool = fromPool;
			isRedDotActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			this.redDotGameObject = redDotGameObject;
			((Transform)(((GameObject)(redDotGameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
			((Transform)(((GameObject)(redDotGameObject)).transform)).localScale = (RedDotScale);
			((RectTransform)(((UnityEngine.Component)(((GameObject)(redDotGameObject)).transform)).GetComponent<RectTransform>())).anchoredPosition = (PositionOffset);
			redDotCountLabel = ((GameObject)(redDotGameObject)).GetComponentInChildren<Text>();
			((GameObject)(redDotGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void Show()
		{
						goto __obf_state_146_default;
			__obf_state_146_default:
				isRedDotFromPool = (byte)(0) != 0;
				if ((UnityEngine.Object)(redDotGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_146_1;
				}
				goto IL_0063;
			__obf_state_146_1:
				redDotGameObject = ((UnityEngine.Component)(this)).gameObject;
				goto IL_0063;
			__obf_state_146_0:
				{
					isRedDotActive = (byte)(1) != 0;
					redDotCountLabel = ((GameObject)(redDotGameObject)).GetComponentInChildren<Text>();
					((GameObject)(redDotGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_0063:
				goto __obf_state_146_0;


		}

		public void RefreshRedDotCount(int count, bool refreshCount)
		{
			int num = 4;
			Text text2 = default;
			Text text4 = default;
			object obj = default;
			while (true)
			{
				Text text;
				string text3;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(null) == (UnityEngine.Object)(redDotGameObject))
					{
						return;
					}
					num = 3;
					break;
				case 5:
				{
					Text text5 = redDotCountLabel;
					if (count > 0)
					{
						text2 = text5;
						num = 1;
					}
					else
					{
						text2 = text5;
						num = 2;
					}
					break;
				}
				case 0:
					((Text)(text4)).text = (string)(obj);
					goto IL_0073;
				case 1:
					text = text2;
					text3 = count.ToString();
					goto IL_00d6;
				case 3:
					((Transform)(((GameObject)(redDotGameObject)).transform)).localScale = (RedDotScale);
					if (refreshCount)
					{
						num = 5;
						break;
					}
					goto IL_0073;
				case 2:
					text = text2;
					text3 = string.Empty;
					goto IL_00d6;
				case 6:
					{
						((GameObject)(redDotGameObject)).SetActive((((count > 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00d6:
					obj = text3;
					text4 = text;
					num = 0;
					break;
					IL_0073:
					num = 6;
					break;
				}
			}
		}

		public GameObject Recovery()
		{
			int num = 5;
			GameObject result = default;
			GameObject gameObject2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Text)(redDotCountLabel)).text = (string)("");
					goto IL_004d;
				case 0:
					num = 3;
					break;
				case 3:
					result = redDotGameObject;
					num = (isRedDotFromPool ? 6 : 4);
					break;
				case 7:
					((GameObject)(gameObject2)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 0;
				default:
					if ((UnityEngine.Object)(redDotCountLabel) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_004d;
				case 4:
					isRedDotFromPool = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return null;
				case 1:
				{
					isRedDotActive = (byte)(0) != 0;
					redDotCountLabel = null;
					GameObject gameObject = redDotGameObject;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						num = 0;
					}
					else
					{
						gameObject2 = gameObject;
						num = 7;
					}
					break;
				}
				case 6:
					{
						redDotGameObject = null;
						isRedDotFromPool = (byte)(0) != 0;
						return result;
					}
					IL_004d:
					num = 1;
					break;
				}
			}
		}
	}
}
