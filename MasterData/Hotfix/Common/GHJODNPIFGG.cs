using System.Collections.Generic;

internal class GHJODNPIFGG : NBHGBMOLMBH, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public IReadOnlyList<uint> IBAAMOLIOGD;

	public IReadOnlyList<int> GIJJHFENFML;

	public IReadOnlyList<ulong> AFKHHOFGAEI;

	public bool GHFNAJCOONA;

	protected override void FJMPDHPGCLH()
	{
		IBAAMOLIOGD = null;
		GIJJHFENFML = null;
		AFKHHOFGAEI = null;
		GHFNAJCOONA = false;
	}

	public override string ToString()
	{
		string text = string.Empty;
		foreach (uint item in IBAAMOLIOGD)
		{
			text = text + item + ",";
		}
		text = text.TrimStart(',');
		text = text.TrimEnd(',');
		string text2 = string.Empty;
		foreach (int item2 in GIJJHFENFML)
		{
			text2 = text2 + item2 + ",";
		}
		text2 = text2.TrimStart(',');
		text2 = text2.TrimEnd(',');
		string text3 = string.Empty;
		foreach (ulong item3 in AFKHHOFGAEI)
		{
			text3 = text3 + item3 + ",";
		}
		text3 = text3.TrimStart(',');
		text3 = text3.TrimEnd(',');
		return $"{base.ToString()} 禁用技能类型: {text2}, 技能tag: {text3}, 标签与操作: {GHFNAJCOONA}, 禁用技能id（配置）: {text}";
	}

	public override void PMHDLOEHEGI(JHIPCCLDIPC JGKAHBPHPFO, KKDJMKEEDOE CHBEHMCJIID, global::CBJBMMNFNCJ<GBEAMCMPDGF> FPJCMIPHMCC)
	{
		GBEAMCMPDGF gBEAMCMPDGF = FPJCMIPHMCC.KIOMHMGBHLJ();
		gBEAMCMPDGF.PKKMIJGHMLA = NLCEOGLCJCH.ToString();
		gBEAMCMPDGF.OMLJOLDNBOE = CNCNIMPHOAM.AOGICOKKCMM(NLCEOGLCJCH);
		string text = $"【Buff持续效果】 技能禁用\r\n{CFGCCPGLHAP.LDNPLPOANHG(this)} \r\n标签与操作: {GHFNAJCOONA}\r\n【Type串】：";
		foreach (int item in GIJJHFENFML)
		{
			text = $"{text}{item}/";
		}
		text += ",【tag串】";
		foreach (ulong item2 in AFKHHOFGAEI)
		{
			text = $"{text}{item2}/";
		}
		text += ",【配置id串】";
		foreach (uint item3 in IBAAMOLIOGD)
		{
			text = $"{text}{item3}/";
		}
		gBEAMCMPDGF.NGKDJOAJPGD = text;
		CHBEHMCJIID.OGLPMIIJJDI(gBEAMCMPDGF);
	}

	protected void KDDHKNKGMEJ(in LDAGDBFOPFJ ENMHEIKEJLN, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in ENMHEIKEJLN.NDLNINNCHLP, MLJAAIOBKGA);
		GHFNAJCOONA = ENMHEIKEJLN.GHFNAJCOONA;
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<LDAGDBFOPFJ>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public LDAGDBFOPFJ BKBNONOJFPK(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new LDAGDBFOPFJ
		{
			NDLNINNCHLP = LBMDIGEHIGH(MLJAAIOBKGA),
			GHFNAJCOONA = GHFNAJCOONA
		};
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BKBNONOJFPK(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected override PJMGLJMCBAL AAEKKHJGJPG()
	{
		return PJMGLJMCBAL.Forbidden;
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		GHFNAJCOONA = false;
	}
}
