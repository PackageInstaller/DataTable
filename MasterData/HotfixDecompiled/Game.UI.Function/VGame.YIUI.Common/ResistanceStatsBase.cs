namespace VGame.YIUI.Common
{
	public abstract class ResistanceStatsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "ResistanceStats";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/ResistanceStats.prefab";

		public RectTransform u_ComResistCardRectTransformRectTransform { get; private set; }

		public Item_ResistCard u_UIPnl_AttriHit { get; private set; }

		public Item_ResistCard u_UIPnl_AttriAvoid { get; private set; }

		public Item_ResistCard u_UIPnl_AttriDefeat { get; private set; }

		public Item_ResistCard u_UIPnl_AttriBlock { get; private set; }

		public List<Item_ResistCard> Item_ResistCardList { get; private set; }

		protected sealed override void UIBind()
		{
			((ResistanceStatsBase)(this)).u_ComResistCardRectTransformRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComResistCardRectTransformRectTransform")));
			((ResistanceStatsBase)(this)).u_UIPnl_AttriHit = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriHit")));
			((ResistanceStatsBase)(this)).u_UIPnl_AttriAvoid = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriAvoid")));
			((ResistanceStatsBase)(this)).u_UIPnl_AttriDefeat = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriDefeat")));
			((ResistanceStatsBase)(this)).u_UIPnl_AttriBlock = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriBlock")));
			((ResistanceStatsBase)(this)).Item_ResistCardList = (List<Item_ResistCard>)(new List<Item_ResistCard>(4)
			{
				((ResistanceStatsBase)(this)).u_UIPnl_AttriHit,
				((ResistanceStatsBase)(this)).u_UIPnl_AttriAvoid,
				((ResistanceStatsBase)(this)).u_UIPnl_AttriDefeat,
				((ResistanceStatsBase)(this)).u_UIPnl_AttriBlock
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
