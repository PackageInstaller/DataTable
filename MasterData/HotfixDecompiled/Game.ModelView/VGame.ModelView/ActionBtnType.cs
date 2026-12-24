namespace VGame.ModelView
{
	public enum ActionBtnType : uint
	{
		TapA = 1u,
		TapB = 2u,
		TapC = 4u,
		TapD = 8u,
		HoldA = 0x10u,
		HoldB = 0x20u,
		HoldC = 0x40u,
		HoldD = 0x80u,
		HoldAEnd = 0x100u,
		HoldBEnd = 0x200u,
		HoldCEnd = 0x400u,
		HoldDEnd = 0x800u,
		Left = 0x1000u,
		Right = 0x2000u,
		Up = 0x4000u,
		Down = 0x8000u,
		L1 = 0x10000u,
		R1 = 0x20000u,
		HoldingA = 0x40000u,
		HoldingB = 0x80000u,
		HoldingC = 0x100000u,
		HoldingD = 0x200000u,
		Tap1 = 0x400000u,
		Tap2 = 0x800000u,
		Tap3 = 0x1000000u,
		Hold1 = 0x2000000u,
		Hold2 = 0x4000000u,
		Hold3 = 0x8000000u,
		Hold1End = 0x10000000u,
		Hold2End = 0x20000000u,
		Hold3End = 0x40000000u
	}
}
