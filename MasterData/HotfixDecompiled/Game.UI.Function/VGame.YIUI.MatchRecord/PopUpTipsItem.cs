namespace VGame.YIUI.MatchRecord
{
	public sealed class PopUpTipsItem : PopUpTipsItemBase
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

		public void SetData(MemoryCardBriefData data)
		{
			cfg.MemoryCard.CMemoryCard cMemoryCard = ((IEnumerable<cfg.MemoryCard.CMemoryCard>)(((cfg.MemoryCard.TbMemoryCard)(((Tables)(CfgManager.tables)).TbMemoryCard)).DataList)).FirstOrDefault((Func<cfg.MemoryCard.CMemoryCard, bool>)((Func<cfg.MemoryCard.CMemoryCard, bool>)((cfg.MemoryCard.CMemoryCard x) => ((cfg.MemoryCard.CMemoryCard)(x)).Evaluation == (cfg.Cultivation.EMemoryCardGradeType)((MemoryCardBriefData)(data)).Rating.Level)));
			((TMP_Text)(((DropDetailItemBase)(((PopUpTipsItemBase)(this)).u_UIDropDetailItem)).u_ComTxt_DataTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (((cfg.MemoryCard.CMemoryCard)(cMemoryCard)).RecycleReward)));
			long num = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetDurabilityCount();
			((TMP_Text)(((PopUpTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}{1}{2}"), (string)(Lang.GetText((300882), (((byte)(0))) != 0)), (num), (string)(Lang.GetText((1265066551 ^ 0x4B63F563), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))));
		}
	}
}
