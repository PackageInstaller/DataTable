namespace VGame.YIUI.CultivationSettlement
{
	public class YIUI_CultivationSettlementComponent : Entity, IAwake, IDestroy
	{
		public CommandSequence Sequence { get; set; }

		public MemoryCardDetailData DetailData { get; set; }

		public Func<ETTask> BgShowAction { get; set; }

		public bool BgShowPending { get; set; }

		public Func<ETTask> SwitchOutAction { get; set; }

		public bool SwitchOutPending { get; set; }

		public Func<ETTask> BtnHideAction { get; set; }

		public bool BtnHidePending { get; set; }
	}
}
