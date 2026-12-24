namespace VGame.Function
{
	[FriendOf(typeof(PVPBattlePrepareComponent))]
	public class PVPBattlePrepareComponentDestroySystem : DestroySystem<PVPBattlePrepareComponent>
	{
		protected override void Destroy(PVPBattlePrepareComponent self)
		{
			((PVPBattlePrepareComponent)(self)).RoomStartRunning = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((PVPBattlePrepareComponent)(self)).WaitForFightData = (((byte)(0))) != 0;
			((PVPBattlePrepareComponent)(self)).WaitFightDataDeadline = (0);
		}
	}
}
