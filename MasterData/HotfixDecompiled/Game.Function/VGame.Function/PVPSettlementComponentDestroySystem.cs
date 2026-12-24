namespace VGame.Function
{
	[FriendOf(typeof(PVPSettlementComponent))]
	public class PVPSettlementComponentDestroySystem : DestroySystem<PVPSettlementComponent>
	{
		protected override void Destroy(PVPSettlementComponent self)
		{
			((PVPSettlementComponent)(self)).PVPSettlementData = (PVPSettlementData)(null);
		}
	}
}
