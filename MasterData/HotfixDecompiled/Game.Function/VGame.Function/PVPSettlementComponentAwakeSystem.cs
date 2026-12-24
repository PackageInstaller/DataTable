namespace VGame.Function
{
	[FriendOf(typeof(PVPSettlementComponent))]
	public class PVPSettlementComponentAwakeSystem : AwakeSystem<PVPSettlementComponent>
	{
		protected override void Awake(PVPSettlementComponent self)
		{
			((PVPSettlementComponent)(self)).PVPSettlementData = (PVPSettlementData)(new PVPSettlementData());
		}
	}
}
