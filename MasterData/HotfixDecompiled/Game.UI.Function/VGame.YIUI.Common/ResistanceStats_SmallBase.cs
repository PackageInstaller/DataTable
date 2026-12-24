namespace VGame.YIUI.Common
{
	public abstract class ResistanceStats_SmallBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "ResistanceStats_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/ResistanceStats_Small.prefab";

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComResistCardRectTransformRectTransform { get; private set; }

		public Item_ResistCard u_UIPnl_AttriHit { get; private set; }

		public Item_ResistCard u_UIPnl_AttriDefeat { get; private set; }

		public Item_ResistCard u_UIPnl_AttriAvoid { get; private set; }

		public Item_ResistCard u_UIPnl_AttriBlock { get; private set; }

		public List<Item_ResistCard> Item_ResistCardList { get; private set; }

		protected sealed override void UIBind()
		{
			((ResistanceStats_SmallBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((ResistanceStats_SmallBase)(this)).u_ComResistCardRectTransformRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComResistCardRectTransformRectTransform")));
			((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriHit = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriHit")));
			((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriDefeat = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriDefeat")));
			((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriAvoid = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriAvoid")));
			((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriBlock = (Item_ResistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ResistCard>((string)("pnl_AttriBlock")));
			((ResistanceStats_SmallBase)(this)).Item_ResistCardList = (List<Item_ResistCard>)(new List<Item_ResistCard>(4)
			{
				((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriHit,
				((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriDefeat,
				((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriAvoid,
				((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriBlock
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
