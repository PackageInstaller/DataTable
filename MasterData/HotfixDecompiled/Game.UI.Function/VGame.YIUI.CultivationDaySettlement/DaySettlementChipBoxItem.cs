namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlementChipBoxItem : DaySettlementChipBoxItemBase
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

		public void UpdateData(CNumericSkill conf, int willpower)
		{
			((Item_ChipBoxLogic)(((DaySettlementChipBoxItemBase)(this)).u_UIItem_ChipBoxLogic)).SetData((CNumericSkill)(conf), (willpower), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
		}
	}
}
