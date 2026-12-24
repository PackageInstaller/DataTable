namespace VGame.YIUI.Common
{
	public sealed class Item_StrategyCard : Item_StrategyCardBase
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

		public void SetData(string name, string logIcon)
		{
			((TMP_Text)(((Item_StrategyCardBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(name), (((byte)(1))) != 0);
			((ETTask)(((Image)(((Item_StrategyCardBase)(this)).u_ComPic_LogoImage)).SetImageSpriteByIconStr((string)(logIcon), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
		}

		public void SetData(EAgainstTag type, int idx)
		{
			((GameObject)(((UnityEngine.Component)(((Item_StrategyCardBase)(this)).u_ComNormalRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategyCardBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)type));
			string text = ZString.Format((string)("CardNum{0}"), (idx));
			((ETTask)(((Image)(((Item_StrategyCardBase)(this)).u_ComImg_NumImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((TMP_Text)(((Item_StrategyCardBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((ETTask)(((Image)(((Item_StrategyCardBase)(this)).u_ComPic_LogoImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((Item_StrategyCardBase)(this)).u_ComBg_CoverRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}
	}
}
