namespace VGame.YIUI.Common
{
	public sealed class Item_StrategyCard_2 : Item_StrategyCard_2Base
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

		public void SetData(EAgainstTag type)
		{
			Image[] array = default;
			int num2 = default;
						goto __obf_state_1285_default;
			__obf_state_1285_default:
				{
					CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)type));
					((TMP_Text)(((Item_StrategyCard_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_StrategyCard_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_StrategyCard_2Base)(this)).u_ComBg_CoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					Image[] array2 = new Image[3];
					array2[ExprUtility.Multiply((-1691519837), (0))] = ((Item_StrategyCard_2Base)(this)).u_ComBondTag1Image;
					array2[1] = ((Item_StrategyCard_2Base)(this)).u_ComBondTag2Image;
					array2[2] = ((Item_StrategyCard_2Base)(this)).u_ComBondTag3Image;
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				}
			__obf_state_1285_1:
				if (num2 < array.Length)
				{
					goto __obf_state_1285_0;
				}
				return;
			__obf_state_1285_0:
				{
					((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0145;
				}
			IL_0145:
				goto __obf_state_1285_1;


		}
	}
}
