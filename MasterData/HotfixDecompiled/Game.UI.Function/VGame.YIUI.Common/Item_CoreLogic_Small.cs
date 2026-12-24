namespace VGame.YIUI.Common
{
	public sealed class Item_CoreLogic_Small : Item_CoreLogic_SmallBase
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

		public unsafe void SetData(int id)
		{
			CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((id));
			((ETTask)(((Image)(((Item_CoreLogic_SmallBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((CFeature)(cFeature)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
			Color color = default;
			UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)((CFeature)(cFeature)).Rarity)))).Color), out color);
			((Graphic)(((Item_CoreLogic_SmallBase)(this)).u_ComImg_ItemRankImage)).color = (color);
		}
	}
}
