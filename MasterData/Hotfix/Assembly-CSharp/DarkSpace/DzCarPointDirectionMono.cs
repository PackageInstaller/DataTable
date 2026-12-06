using UnityEngine;

namespace DarkSpace;

public class DzCarPointDirectionMono : AbsDarkSyncMono
{
	[SerializeField]
	private GameObject forwardSpriteOff;

	[SerializeField]
	private GameObject backwardSpriteOff;

	[SerializeField]
	private GameObject forwardSpriteOn;

	[SerializeField]
	private GameObject backwardSpriteOn;

	private void KAJCNPHGLDB(bool ECACABAAFDJ)
	{
		backwardSpriteOff.SetActive(!ECACABAAFDJ);
		backwardSpriteOn.SetActive(ECACABAAFDJ);
	}

	public void IKADOLEBHCJ(NAPKFPOOGCH BLGFFPHEEOP)
	{
		switch (BLGFFPHEEOP.LNHHOGOKAGA)
		{
		case ODDNKIGFOIL.Forward:
			LAGCBGDOPLD(ECACABAAFDJ: true);
			break;
		case ODDNKIGFOIL.Backward:
			LAGCBGDOPLD(ECACABAAFDJ: true);
			break;
		case ODDNKIGFOIL.Disable:
			LAGCBGDOPLD(ECACABAAFDJ: false);
			break;
		}
		switch (BLGFFPHEEOP.ALJOHLEBOEC)
		{
		case ODDNKIGFOIL.Forward:
			KAJCNPHGLDB(ECACABAAFDJ: true);
			break;
		case ODDNKIGFOIL.Backward:
			KAJCNPHGLDB(ECACABAAFDJ: true);
			break;
		case ODDNKIGFOIL.Disable:
			KAJCNPHGLDB(ECACABAAFDJ: false);
			break;
		}
	}

	private void LAGCBGDOPLD(bool ECACABAAFDJ)
	{
		forwardSpriteOff.SetActive(!ECACABAAFDJ);
		forwardSpriteOn.SetActive(ECACABAAFDJ);
	}

	public unsafe DzCarPointDirectionMono()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEC*/;
	}
}
