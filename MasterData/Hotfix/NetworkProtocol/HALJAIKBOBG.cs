using Google.Protobuf.Reflection;

public enum HALJAIKBOBG
{
	[OriginalName("DarkZoneActionState_None")]
	None = 0,
	[OriginalName("DarkZoneActionState_NotMoving")]
	NotMoving = 1,
	[OriginalName("DarkZoneActionState_NotAiming")]
	NotAiming = 2,
	[OriginalName("DarkZoneActionState_NotUndercover")]
	NotUndercover = 4,
	[OriginalName("DarkZoneActionState_NotHeal")]
	NotHeal = 8,
	[OriginalName("DarkZoneActionState_NotHide")]
	NotHide = 0x10,
	[OriginalName("DarkZoneActionState_Hide")]
	Hide = 0x20,
	[OriginalName("DarkZoneActionState_StealthMode")]
	StealthMode = 0x40,
	[OriginalName("DarkZoneActionState_Max")]
	Max = 0x80
}
