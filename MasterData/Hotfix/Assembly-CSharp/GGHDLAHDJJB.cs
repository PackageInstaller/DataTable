internal class GGHDLAHDJJB : NFHDGADJMHE
{
	public override KPBFDANOODK EOKMEBKMKNC(uint BKKFAHBKMGN)
	{
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
		if (!uint.TryParse(dataById.AMAJBINKHEM, out var result))
		{
			EMKPGLBFOED.JBPHMFJGDDE($"TimingParam1解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		if (!float.TryParse(dataById.ILAJAHACPGP, out var result2))
		{
			EMKPGLBFOED.JBPHMFJGDDE($"TimingParam2解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		return new NLBMHEMGANE(dataById.IHCHOJFOAAJ, result, result2, dataById.GBJLGEMMPIN);
	}
}
