internal class MNEIPHFNLLI : NFHDGADJMHE
{
	public override KPBFDANOODK EOKMEBKMKNC(uint BKKFAHBKMGN)
	{
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
		if (!uint.TryParse(dataById.AMAJBINKHEM, out var result))
		{
			EMKPGLBFOED.JBPHMFJGDDE($"TimingParam1解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		if (!uint.TryParse(dataById.ILAJAHACPGP, out var result2))
		{
			EMKPGLBFOED.JBPHMFJGDDE($"TimingParam2解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		if (!float.TryParse(dataById.KKPDICHONCN, out var result3))
		{
			EMKPGLBFOED.JBPHMFJGDDE($"TimingParam3解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		return new HGHNKEBMBBB(dataById.IHCHOJFOAAJ, result, result2, result3, dataById.GBJLGEMMPIN);
	}
}
