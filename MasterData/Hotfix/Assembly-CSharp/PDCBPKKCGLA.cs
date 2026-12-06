using Google.Protobuf;

public static class PDCBPKKCGLA
{
	public static (bool, T) OCONCENEJLA<T>(this StcTableDataMap<T> HIPAKCLPNOK, long IHCHOJFOAAJ, bool GCKPICGHAPN = false) where T : FNJFJGIKAEC, IMessage<T>
	{
		T dataById = HIPAKCLPNOK.GetDataById(IHCHOJFOAAJ, GCKPICGHAPN);
		if (dataById == null)
		{
			return (false, null);
		}
		return (true, dataById);
	}

	public static long EFEEKGFGNAF(this FIIHKPPPKLA KNPGPGKIGOM)
	{
		if (KNPGPGKIGOM.GBFJGFJLHEG > 0)
		{
			return KNPGPGKIGOM.GBFJGFJLHEG;
		}
		return KNPGPGKIGOM.PJGLDKEOBNI;
	}

	public static long COCEFBFAFOA(this FIIHKPPPKLA KNPGPGKIGOM)
	{
		if (KNPGPGKIGOM.ACBLKCMNIKN > 0)
		{
			return KNPGPGKIGOM.ACBLKCMNIKN;
		}
		return KNPGPGKIGOM.DPNEGCDHJHI;
	}
}
