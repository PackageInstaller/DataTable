namespace VGame.YIUI.DungeonPrep
{
	public sealed class Group_RecordText : Group_RecordTextBase
	{
		private PooledUIElementCollection<Item_Reward_Text> _upItems;

		private PooledUIElementCollection<Item_Reward_Text> _downItems;

		protected override void Initialize()
		{
			_upItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Reward_Text>((UIBase)(this));
			_downItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Reward_Text>((UIBase)(this));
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

		public void SetData(List<RewardTextData> leftList, List<RewardTextData> rightList)
		{
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<RewardTextData>)(leftList), (PooledUIElementCollection<Item_Reward_Text>)(_upItems), (Action<RewardTextData, Item_Reward_Text, int>)(new Action<RewardTextData, Item_Reward_Text, int>(SetItemData)), (RectTransform)(((Group_RecordTextBase)(this)).u_ComList_Text_1YIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<RewardTextData>)(rightList), (PooledUIElementCollection<Item_Reward_Text>)(_downItems), (Action<RewardTextData, Item_Reward_Text, int>)(new Action<RewardTextData, Item_Reward_Text, int>(SetItemData)), (RectTransform)(((Group_RecordTextBase)(this)).u_ComList_Text_2YIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void SetItemData(RewardTextData data, Item_Reward_Text item, int index)
		{
			((Item_Reward_Text)(item)).SetData((string)(data.Title), (string)(data.Value), (Item_Reward_TextBase.ETextColot)((int)data.State));
		}
	}
}
