using System;
using CommonFrameWork;
using GF2.Message;

public class NNKOFPFBJIP : Singleton<NNKOFPFBJIP>
{
	public void GIDEHOJLNNB<T>(T PAPJDGEPNMB, object KLEKEKBHFIK, object FCMKJABEDAA = null, params object[] LIBPBOIFNBL) where T : Enum
	{
		Singleton<MessageSystemEx>.Instance.SendMessage((uint)PAPJDGEPNMB.GetHashCode(), KLEKEKBHFIK, FCMKJABEDAA, LIBPBOIFNBL);
	}

	public void BKLNOBHICGJ(uint EBIKBKEKOHI, AADMMJGCHJK IAAGNCCAAII)
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(EBIKBKEKOHI, IAAGNCCAAII);
	}

	public void MODICEEOPPK<T>(T PAPJDGEPNMB, AADMMJGCHJK IAAGNCCAAII) where T : Enum
	{
		int hashCode = PAPJDGEPNMB.GetHashCode();
		Singleton<MessageSystemEx>.Instance.RemoveListener((uint)hashCode, IAAGNCCAAII);
	}

	public void BKLNOBHICGJ<T>(T PAPJDGEPNMB, AADMMJGCHJK IAAGNCCAAII) where T : Enum
	{
		int hashCode = PAPJDGEPNMB.GetHashCode();
		BKLNOBHICGJ((uint)hashCode, IAAGNCCAAII);
	}

	public void MODICEEOPPK(uint EBIKBKEKOHI, AADMMJGCHJK IAAGNCCAAII)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(EBIKBKEKOHI, IAAGNCCAAII);
	}
}
