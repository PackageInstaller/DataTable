namespace CustomGamePlay.MessageService;

public enum InteractEvent
{
	DestroyInteractEntity = 30000,
	InteractHandleStateChange = 30001,
	InteractBoundaryTeamChange = 30002,
	InteractHealthValueChange = 30003,
	InteractOccupiedTeamChange = 30004,
	PayloadTargetHandleSucceed = 30005,
	PayloadCheckPointHandleSucceed = 30006,
	PayloadResetPointHandleSucceed = 30007,
	Interact_BoundaryNumChange = 31001,
	Interact_HandleEvent = 31002,
	Interact_RescueTeammate = 31003,
	Interact_PlayerTriggerShowUI = 31004,
	Interact_SwitchHandleSuccessUI = 31005,
	Interact_ClearKCCMoverController = 31006,
	Interact_StrongHoldStateChange = 31007,
	Interact_PlayerTeamTriggerUIDataRefresh = 31008,
	Interact_Open3DUI = Interact_PlayerTeamTriggerUIDataRefresh,
	Interact_Close3DUI = 31009,
	Interact_ShowTip = 31010,
	DriftPlatform_ArriveRoadTarget = 32000,
	DriftPlatform_SelectRoadTarget = 32001,
	ARAMChestBuffTips = 32002
}
