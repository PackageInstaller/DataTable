using CommonFrameWork;

public static class DMBCMMJNHDO
{
	public static bool PIOBOGADHPF(this OOEDOMCFFAM OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return false;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), OHOBGIGFMNL.IHCHOJFOAAJ) > 0)
		{
			return true;
		}
		switch (OHOBGIGFMNL.DJKLINDEHIN)
		{
		case 1u:
			return true;
		case 0u:
		{
			bool result = false;
			uint eONGALBBLOO = OHOBGIGFMNL.ICEADEAOIJM;
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(eONGALBBLOO);
			if (lDLDDKKCPLH != null)
			{
				result = lDLDDKKCPLH.NHNONCOPGKP;
			}
			return result;
		}
		case 2u:
			return Singleton<AFAFONNFOPA>.Instance.BFLCOJIICLO() >= OHOBGIGFMNL.IFNPDCOLLDA;
		default:
			return false;
		}
	}
}
