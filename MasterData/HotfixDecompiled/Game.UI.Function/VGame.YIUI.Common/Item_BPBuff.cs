namespace VGame.YIUI.Common
{
	public sealed class Item_BPBuff : Item_BPBuffBase
	{
		private int _num;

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

		public void SetNum(int num)
		{
			bool flag = default;
						goto __obf_state_1224_default;
			__obf_state_1224_default:
				flag = num > ExprUtility.Multiply((-1691519837), (0));
				if (((GameObject)(((UnityEngine.Component)(((Item_BPBuffBase)(this)).u_ComLayersRectTransform)).gameObject)).activeSelf != flag)
				{
					goto __obf_state_1224_2;
				}
				goto IL_005a;
			__obf_state_1224_0:
				if (_num != num)
				{
					goto __obf_state_1224_1;
				}
				return;
			__obf_state_1224_2:
				((GameObject)(((UnityEngine.Component)(((Item_BPBuffBase)(this)).u_ComLayersRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_005a;
			__obf_state_1224_1:
				{
					((TMP_Text)(((Item_BPBuffBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(num.ToString());
					_num = num;
					return;
				}
			IL_005a:
				goto __obf_state_1224_0;


		}

		public void SetIcon(string icon)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrWhiteSpace(icon))
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((Image)(((Item_BPBuffBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}
	}
}
