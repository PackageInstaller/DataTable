namespace VGame.YIUI.BattleStatistics
{
	public abstract class BattleStatisticsBuffTokenGroupBase : BaseComponent
	{
		public const string PkgName = "BattleStatistics";

		public const string ResName = "BattleStatisticsBuffTokenGroup";

		public const string ResLoadPath = "VGameUI/BattleStatistics/Prefabs/BattleStatisticsBuffTokenGroup.prefab";

		public RectTransform u_ComBattleStatisticsBuffTokenGroupRectTransform { get; private set; }

		public BattleStatisticsBuffTokenItem u_UIBattleStatisticsBuffTokenItem { get; private set; }

		public BattleStatisticsBuffTokenItem u_UIBattleStatisticsBuffTokenItem_1 { get; private set; }

		public BattleStatisticsBuffTokenItem u_UIBattleStatisticsBuffTokenItem_2 { get; private set; }

		public BattleStatisticsBuffTokenItem u_UIBattleStatisticsBuffTokenItem_3 { get; private set; }

		public List<BattleStatisticsBuffTokenItem> BattleStatisticsBuffTokenItemList { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleStatisticsBuffTokenGroupBase)(this)).u_ComBattleStatisticsBuffTokenGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBattleStatisticsBuffTokenGroupRectTransform")));
			((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem = (BattleStatisticsBuffTokenItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsBuffTokenItem>((string)("BattleStatisticsBuffTokenItem")));
			((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_1 = (BattleStatisticsBuffTokenItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsBuffTokenItem>((string)("BattleStatisticsBuffTokenItem_1")));
			((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_2 = (BattleStatisticsBuffTokenItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsBuffTokenItem>((string)("BattleStatisticsBuffTokenItem_2")));
			((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_3 = (BattleStatisticsBuffTokenItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsBuffTokenItem>((string)("BattleStatisticsBuffTokenItem_3")));
			((BattleStatisticsBuffTokenGroupBase)(this)).BattleStatisticsBuffTokenItemList = (List<BattleStatisticsBuffTokenItem>)(new List<BattleStatisticsBuffTokenItem>(4)
			{
				((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem,
				((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_1,
				((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_2,
				((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
