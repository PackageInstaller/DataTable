namespace VGame.FunctionView
{
	public static class BattleVoiceCheckHandlerManager
	{
		public static BattleVoiceCheckHandler battleVoiceCheckHandler;

		public static void InitConditionHandlerQue()
		{
			battleVoiceCheckHandler = new BattleVoiceCheckCountHandler();
			BattleVoiceCheckProbabilityHandler battleVoiceCheckProbabilityHandler = new BattleVoiceCheckProbabilityHandler();
			((BattleVoiceCheckHandler)(battleVoiceCheckHandler)).SetNextHandler((BattleVoiceCheckHandler)(battleVoiceCheckProbabilityHandler));
			BattleVoiceCheckQueueUpHandler battleVoiceCheckQueueUpHandler = new BattleVoiceCheckQueueUpHandler();
			((BattleVoiceCheckHandler)(battleVoiceCheckProbabilityHandler)).SetNextHandler((BattleVoiceCheckHandler)(battleVoiceCheckQueueUpHandler));
			BattleVoiceCheckTriggerCoolingHandler battleVoiceCheckTriggerCoolingHandler = new BattleVoiceCheckTriggerCoolingHandler();
			((BattleVoiceCheckHandler)(battleVoiceCheckQueueUpHandler)).SetNextHandler((BattleVoiceCheckHandler)(battleVoiceCheckTriggerCoolingHandler));
			BattleVoiceCheckForcedInsertHandler battleVoiceCheckForcedInsertHandler = new BattleVoiceCheckForcedInsertHandler();
			((BattleVoiceCheckHandler)(battleVoiceCheckTriggerCoolingHandler)).SetNextHandler((BattleVoiceCheckHandler)(battleVoiceCheckForcedInsertHandler));
		}

		public static void HandleSound(BattleVoiceControlComponent comp, VVoiceBattleData data)
		{
			((BattleVoiceCheckHandler)(battleVoiceCheckHandler)).HandleCheck((BattleVoiceControlComponent)(comp), (VVoiceBattleData)(data));
		}
	}
}
