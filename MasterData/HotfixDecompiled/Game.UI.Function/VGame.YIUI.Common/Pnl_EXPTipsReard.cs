namespace VGame.YIUI.Common
{
	public sealed class Pnl_EXPTipsReard : Pnl_EXPTipsReardBase
	{
		protected override void Initialize()
		{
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

		public unsafe void Show(RectTransform itemRect, string name, string desc)
		{
						goto __obf_state_1311_default;
			__obf_state_1311_default:
				if ((UnityEngine.Object)(itemRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1311_2;
			__obf_state_1311_2:
				if ((UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1311_0;
			__obf_state_1311_0:
				{
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Pnl_EXPTipsReardBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI)).text = (string)(name);
					((TMP_Text)(((Pnl_EXPTipsReardBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI)).text = (string)(desc);
					((GameObject)(((UnityEngine.Component)(((Pnl_EXPTipsReardBase)(this)).u_ComExtraContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((Transform)(OwnerRectTransform)).SetAsLastSibling();
					Rect rect = ((RectTransform)(itemRect)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->xMax;
					Vector3 vector = ((Transform)(itemRect)).TransformPoint((new Vector3(ExprUtility.Add((num2), (-649406715)), 1095921998, 1913848805)));
					((Transform)(OwnerRectTransform)).position = (vector);
					return;
				}


		}

		public void Hide()
		{
			((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}
	}
}
