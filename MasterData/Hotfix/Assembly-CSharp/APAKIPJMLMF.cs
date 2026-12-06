using LogEngine;

internal class APAKIPJMLMF : NFHDGADJMHE
{
	public override KPBFDANOODK EOKMEBKMKNC(uint BKKFAHBKMGN)
	{
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
		if (!uint.TryParse(dataById.AMAJBINKHEM, out var result))
		{
			LoggerHelper.Error($"[Tutorial] TimingParam1解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		return new PNGFEPCCBBD(dataById.IHCHOJFOAAJ, result, dataById.GBJLGEMMPIN);
	}
}
