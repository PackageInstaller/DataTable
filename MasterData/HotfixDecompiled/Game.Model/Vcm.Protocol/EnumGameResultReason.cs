namespace Vcm.Protocol
{
	public enum EnumGameResultReason
	{
		[OriginalName("E_GAME_RESULT_REASON_NORMAL")]
		EGameResultReasonNormal,
		[OriginalName("E_GAME_RESULT_REASON_ONE_LOSE")]
		EGameResultReasonOneLose,
		[OriginalName("E_GAME_RESULT_REASON_ALL_LOST")]
		EGameResultReasonAllLost,
		[OriginalName("E_GAME_RESULT_REASON_ABNORMAL_EXIT")]
		EGameResultReasonAbnormalExit,
		[OriginalName("E_GAME_RESULT_REASON_ONE_FLAG_TIMEOUT")]
		EGameResultReasonOneFlagTimeout,
		[OriginalName("E_GAME_RESULT_REASON_ABNORMAL_LOAD")]
		EGameResultReasonAbnormalLoad,
		[OriginalName("E_GAME_RESULT_REASON_ABNORMAL_DATA")]
		EGameResultReasonAbnormalData,
		[OriginalName("E_GAME_RESULT_REASON_ABNORMAL_ENDLESS_LOOP")]
		EGameResultReasonAbnormalEndlessLoop,
		[OriginalName("E_GAME_RESULT_REASON_CHEAT")]
		EGameResultReasonCheat,
		[OriginalName("E_GAME_RESULT_REASON_GAME_TIMEOUT")]
		EGameResultReasonGameTimeout
	}
}
