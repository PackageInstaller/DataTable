namespace VGame.Model
{
	public class PVPBattlePrepareComponent : Entity, IAwake, IDestroy, IUpdate
	{
		public const int RoomStartSec = 10;

		public const int WaitFightDataGraceMs = 5000;

		public bool RoomStartRunning { get; set; }

		public long RoomStartEndTime { get; set; }

		public bool WaitForFightData { get; set; }

		public long WaitFightDataDeadline { get; set; }
	}
}
