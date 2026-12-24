namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationSettlementComponent : Entity, IAwake, IReset
	{
		public bool FinalSuccess;

		public int TeamID;

		public int ResultName;

		public List<ItemData> RewardList;

		public CultivationCycleSettleData CycleSettleData;

		public int ScriptResultID;
	}
}
