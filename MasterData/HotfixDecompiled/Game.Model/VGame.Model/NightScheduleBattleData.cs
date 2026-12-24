namespace VGame.Model
{
	public class NightScheduleBattleData : INightScheduleDetailData
	{
		public int Star;

		public EnumZoneCultivateNightBattleState State;

		public int InstanceID;

		public int DungeonID;

		public int ShowTitleID;

		public int ShowTextID;

		public ENightScheduleType ScheduleType => (ENightScheduleType)2;

		public ENightScheduleCategory ScheduleCategory => (ENightScheduleCategory)ExprUtility.Xor((-2097817526), (-2097817525));

		public int ID => InstanceID;
	}
}
