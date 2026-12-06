using Google.Protobuf.Reflection;

public enum CKKFCMOLEHN
{
	[OriginalName("DarkZoneState_BeforeBirth")]
	BeforeBirth = 0,
	[OriginalName("DarkZoneState_Die")]
	Die = 1,
	[OriginalName("DarkZoneState_Idle")]
	Idle = 2,
	[OriginalName("DarkZoneState_Moving")]
	Moving = 4,
	[OriginalName("DarkZoneState_Retreated")]
	Retreated = 8,
	[OriginalName("DarkZoneState_Aiming")]
	Aiming = 0x10,
	[OriginalName("DarkZoneState_Battling")]
	Battling = 0x20,
	[OriginalName("DarkZoneState_Ladder")]
	Ladder = 0x40,
	[OriginalName("DarkZoneState_Undercover")]
	Undercover = 0x80,
	[OriginalName("DarkZoneState_Interact")]
	Interact = 0x100,
	[OriginalName("DarkZoneState_End")]
	End = 0x200
}
