namespace VGame.YIUI.BattleStatistics
{
	public sealed class BattleStatisticsBuffTokenGroup : BattleStatisticsBuffTokenGroupBase
	{
		private List<BattleStatisticsBuffTokenItem> BattleStatisticsBuffTokenItems = new List<BattleStatisticsBuffTokenItem>();

		protected override void Initialize()
		{
			BattleStatisticsBuffTokenItems.Add(((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem);
			BattleStatisticsBuffTokenItems.Add(((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_1);
			BattleStatisticsBuffTokenItems.Add(((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_2);
			BattleStatisticsBuffTokenItems.Add(((BattleStatisticsBuffTokenGroupBase)(this)).u_UIBattleStatisticsBuffTokenItem_3);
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

		public void SetData(List<VGame.ModelView.BuffTokenCountInfo> buffTokenCountInfos)
		{
			YIUIMatchUIElementHelper.MatchUIElement((List<VGame.ModelView.BuffTokenCountInfo>)(buffTokenCountInfos), (List<BattleStatisticsBuffTokenItem>)(BattleStatisticsBuffTokenItems), (Func<int, BattleStatisticsBuffTokenItem>)(new Func<int, BattleStatisticsBuffTokenItem>(Create)), (Action<VGame.ModelView.BuffTokenCountInfo, BattleStatisticsBuffTokenItem, int>)(new Action<VGame.ModelView.BuffTokenCountInfo, BattleStatisticsBuffTokenItem, int>(SetEleData)), (RectTransform)(null));
		}

		private BattleStatisticsBuffTokenItem Create(int idx)
		{
			return YIUIFactory.Instantiate<BattleStatisticsBuffTokenItem>((RectTransform)(((BattleStatisticsBuffTokenGroupBase)(this)).u_ComBattleStatisticsBuffTokenGroupRectTransform));
		}

		private void SetEleData(VGame.ModelView.BuffTokenCountInfo info, BattleStatisticsBuffTokenItem item, int idx)
		{
			((BattleStatisticsBuffTokenItem)(item)).SetData((info.BuffId), (info.Count));
		}
	}
}
