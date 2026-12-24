namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailHeadGroupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailHeadGroup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailHeadGroup.prefab";

		public RectTransform u_ComNode_head_1RectTransform { get; private set; }

		public RectTransform u_ComNode_head_2RectTransform { get; private set; }

		public RectTransform u_ComNode_head_3RectTransform { get; private set; }

		public Animator u_ComBattleDetailHeadGroupAnimator { get; private set; }

		public Item_CharaHead u_UIItem_CharaHead { get; private set; }

		public Item_CharaHead u_UIItem_CharaHead_1 { get; private set; }

		public Item_CharaHead u_UIItem_CharaHead_2 { get; private set; }

		public List<Item_CharaHead> Item_CharaHeadList { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailHeadGroupBase)(this)).u_ComNode_head_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_head_1RectTransform")));
			((BattleDetailHeadGroupBase)(this)).u_ComNode_head_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_head_2RectTransform")));
			((BattleDetailHeadGroupBase)(this)).u_ComNode_head_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_head_3RectTransform")));
			((BattleDetailHeadGroupBase)(this)).u_ComBattleDetailHeadGroupAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleDetailHeadGroupAnimator")));
			((BattleDetailHeadGroupBase)(this)).u_UIItem_CharaHead = (Item_CharaHead)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead>((string)("item_CharaHead")));
			((BattleDetailHeadGroupBase)(this)).u_UIItem_CharaHead_1 = (Item_CharaHead)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead>((string)("item_CharaHead_1")));
			((BattleDetailHeadGroupBase)(this)).u_UIItem_CharaHead_2 = (Item_CharaHead)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead>((string)("item_CharaHead_2")));
			((BattleDetailHeadGroupBase)(this)).Item_CharaHeadList = (List<Item_CharaHead>)(new List<Item_CharaHead>(3)
			{
				((BattleDetailHeadGroupBase)(this)).u_UIItem_CharaHead,
				((BattleDetailHeadGroupBase)(this)).u_UIItem_CharaHead_1,
				((BattleDetailHeadGroupBase)(this)).u_UIItem_CharaHead_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
