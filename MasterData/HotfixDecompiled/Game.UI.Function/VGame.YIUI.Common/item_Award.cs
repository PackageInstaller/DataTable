namespace VGame.YIUI.Common
{
	public sealed class item_Award : item_AwardBase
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

		public void SetData(Item_AwardData data, bool isBg = true)
		{
						goto __obf_state_1223_default;
			__obf_state_1223_default:
				((TMP_Text)(((item_AwardBase)(this)).u_ComNameTextMeshProUGUI)).SetText((string)(data.Name), (((byte)(1))) != 0);
				if (isBg)
				{
					goto __obf_state_1223_2;
				}
				goto IL_0097;
			__obf_state_1223_2:
				((ETTask)(((Image)(((item_AwardBase)(this)).u_ComBgImage)).SetImageSpriteByIconStr((string)(data.BG.ToString()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
				goto IL_0097;
			__obf_state_1223_1:
				{
					((ETTask)(((Image)(((item_AwardBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			IL_0097:
				goto __obf_state_1223_1;


		}

		public void SetAwardName(string dataName)
		{
			((TMP_Text)(((item_AwardBase)(this)).u_ComNameTextMeshProUGUI)).SetText((string)(dataName), (((byte)(1))) != 0);
		}
	}
}
