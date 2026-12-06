using System;
using GF2.Data;

internal sealed class EBLMJPLMHBF : HKEDLGFAKOA
{
	public override ADBGGKDAPEN MMLBKJCAOIJ(uint PIFMPJDAIEN)
	{
		DCHCJCDFFBN dataById = LKPKEOCIFAI.LMEOOKKFJLL.GetDataById(PIFMPJDAIEN);
		if (dataById == null)
		{
			return null;
		}
		if (!Enum.TryParse<DevelopProperty>(dataById.EIJHCFIFEOE, out var result))
		{
			return null;
		}
		if (!Enum.TryParse<DevelopProperty>(dataById.MOMDNMIEKKE, out var result2))
		{
			return null;
		}
		if (!uint.TryParse(dataById.PNKOHEKIGCP, out var result3))
		{
			return null;
		}
		if (!uint.TryParse(dataById.ICEANNMBOCO, out var result4))
		{
			return null;
		}
		return new PIKGOCEBFDJ(result, result2, (EMPGCJBCODH)result3, result4);
	}
}
