namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_Cultivation_Head_Speciality : Item_Cultivation_Head_SpecialityBase
	{
		private PooledUIElementCollection<Item_SpecialityValue_1> _specialityValues;

		protected override void Initialize()
		{
			_specialityValues = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SpecialityValue_1>((UIBase)(this), (4));
		}

		public void SetSpecialityValue(List<Item_SpecialityValue_1Data> datas)
		{
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_SpecialityValue_1Data>)(datas), (PooledUIElementCollection<Item_SpecialityValue_1>)(_specialityValues), (Action<Item_SpecialityValue_1Data, Item_SpecialityValue_1, int>)(new Action<Item_SpecialityValue_1Data, Item_SpecialityValue_1, int>(SetDataAction)), (RectTransform)(((Item_Cultivation_Head_SpecialityBase)(this)).u_ComSlot_SpecialityValueYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void SetDataAction(Item_SpecialityValue_1Data data, Item_SpecialityValue_1 item, int index)
		{
			((Item_SpecialityValue_1)(item)).Update((Item_SpecialityValue_1Data)(data));
		}
	}
}
