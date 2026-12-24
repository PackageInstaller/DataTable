namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_Buff_Strategy : Item_Buff_StrategyBase, IUIElement<Item_BuffData>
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
			((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)type));
		}

		public unsafe void SetData(Item_BuffData data, int idx)
		{
			((UIStateBinder)(((Item_Buff_StrategyBase)(this)).u_ComItem_Buff_StrategyUIStateBinder)).ApplyState((ExprUtility.Add((2018297415), (-2018297411))));
			((ETTask)(((Image)(((Item_Buff_StrategyBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((Item_Buff_StrategyBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
			int featureId = data.FeatureId;
			CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((featureId));
			Color color = default;
			UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)((CFeature)(cFeature)).Rarity)))).Color), out color);
			((Graphic)(((Item_Buff_StrategyBase)(this)).u_ComImg_RarityProceduralImage)).color = (color);
		}
	}
}
