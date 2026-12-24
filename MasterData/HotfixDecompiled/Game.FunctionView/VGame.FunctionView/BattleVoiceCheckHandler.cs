namespace VGame.FunctionView
{
	public abstract class BattleVoiceCheckHandler
	{
		protected BattleVoiceCheckHandler nextHandler;

		public void SetNextHandler(BattleVoiceCheckHandler handler)
		{
			nextHandler = handler;
		}

		public abstract void HandleCheck(BattleVoiceControlComponent comp, VVoiceBattleData data);
	}
}
