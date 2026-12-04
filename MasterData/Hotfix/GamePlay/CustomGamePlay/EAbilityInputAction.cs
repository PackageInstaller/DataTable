namespace CustomGamePlay;

public enum EAbilityInputAction : byte
{
	None = 0,
	ReleaseSkill = 1,
	EnterPrepare = ReleaseSkill,
	ExitPrepare = 2,
	Cancel = 3,
	ClientPhaseConfirm = 14,
	OtherInvoke = 15
}
