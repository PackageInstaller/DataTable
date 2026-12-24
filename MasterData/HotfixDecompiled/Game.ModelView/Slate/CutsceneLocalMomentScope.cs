namespace Slate
{
	public readonly struct CutsceneLocalMomentScope(EScheduleMomentType moment) : IDisposable
	{
		private static bool s_active = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private static EScheduleMomentType s_moment = moment;

		private readonly bool prevActive = s_active;

		private readonly EScheduleMomentType prevMoment = s_moment;

		public void Dispose()
		{
			s_active = prevActive;
			s_moment = prevMoment;
		}

		public static bool TryGet(out EScheduleMomentType moment)
		{
			moment = s_moment;
			return s_active;
		}
	}
}
