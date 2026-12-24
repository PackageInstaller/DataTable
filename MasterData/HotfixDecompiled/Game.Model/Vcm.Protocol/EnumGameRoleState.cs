namespace Vcm.Protocol
{
	public enum EnumGameRoleState
	{
		[OriginalName("E_GAME_ROLE_STATE_NORMAL")]
		EGameRoleStateNormal,
		[OriginalName("E_GAME_ROLE_STATE_LOSE")]
		EGameRoleStateLose,
		[OriginalName("E_GAME_ROLE_STATE_ABNORMAL_LOAD")]
		EGameRoleStateAbnormalLoad,
		[OriginalName("E_GAME_ROLE_STATE_ABNORMAL_DATA")]
		EGameRoleStateAbnormalData,
		[OriginalName("E_GAME_ROLE_STATE_CHEAT")]
		EGameRoleStateCheat,
		[OriginalName("E_GAME_ROLE_STATE_ABNORMAL_ENDLESS_LOOP")]
		EGameRoleStateAbnormalEndlessLoop,
		[OriginalName("E_GAME_ROLE_STATE_UNSYNC")]
		EGameRoleStateUnsync
	}
}
