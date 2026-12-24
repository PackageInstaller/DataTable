namespace VGame.Model
{
	[ComponentOf(typeof(PVPArenaComponent))]
	public class PVPInviteComponent : Entity, IAwake, IDestroy
	{
		public RoomSvrRoomInfo CurrentRoom { get; set; }

		public ulong RoomId { get; set; }

		public bool IsOwner { get; set; }

		public int InviteCode { get; set; }

		public bool RoomErrorShown { get; set; }
	}
}
