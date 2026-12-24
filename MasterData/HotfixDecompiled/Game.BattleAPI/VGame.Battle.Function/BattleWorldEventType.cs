namespace VGame.Battle.Function
{
	internal static class BattleWorldEventType<T> where T : struct
	{
		public static readonly int Id = BattleWorldChannel.AllocateEventBufferIndex();
	}
}
