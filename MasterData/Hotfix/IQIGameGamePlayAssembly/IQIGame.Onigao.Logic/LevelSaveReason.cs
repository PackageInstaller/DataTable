namespace IQIGame.Onigao.Logic;

public enum LevelSaveReason
{
	None,
	ExecSave,
	DataSync,
	EnterRegion,
	ExecLeaveLevel,
	KickOutPlayer,
	PlayerRequestLeaveLevel
}
