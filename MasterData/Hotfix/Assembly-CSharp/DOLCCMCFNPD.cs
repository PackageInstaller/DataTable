using LogEngine;

internal class DOLCCMCFNPD : NFHDGADJMHE
{
	public override KPBFDANOODK EOKMEBKMKNC(uint BKKFAHBKMGN)
	{
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
		if (!uint.TryParse(dataById.AMAJBINKHEM, out var result))
		{
			LoggerHelper.Error($"[Tutorial] TimingParam解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		if (!uint.TryParse(dataById.ILAJAHACPGP, out var result2))
		{
			LoggerHelper.Error($"[Tutorial] TimingParam解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		return new NPAMGNIPCMH(dataById.IHCHOJFOAAJ, result, result2, dataById.GBJLGEMMPIN);
	}
}
