using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

internal class KLAMDHJEEBM : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private Dictionary<DPAFJKMGHOM, int> LHPDCIAOLJG;

	[CompilerGenerated]
	private int? OOFLEDDANBO__BackingField;

	[CompilerGenerated]
	private List<NNIKMFOMKFC> MDINLKPAMMH__BackingField;

	[CompilerGenerated]
	private List<uint> FJNJFOLJDDJ__BackingField = new List<uint>();

	public int EIGJFNBNEOJ;

	public int? OENGDAINOHJ
	{
		[CompilerGenerated]
		get
		{
			return OOFLEDDANBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOFLEDDANBO__BackingField = value;
		}
	}

	public List<NNIKMFOMKFC> HBIMIOOGKMF
	{
		[CompilerGenerated]
		get
		{
			return MDINLKPAMMH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDINLKPAMMH__BackingField = value;
		}
	}

	public List<uint> EJDJJAOGPIC
	{
		[CompilerGenerated]
		get
		{
			return FJNJFOLJDDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FJNJFOLJDDJ__BackingField = value;
		}
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GGLAFPLAHON(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<CIGHAMHMGKP>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public bool LDEKIMMNCJD(DPAFJKMGHOM JOAGHNNAEOK, out int AANCOLACKNB)
	{
		if (LHPDCIAOLJG != null && LHPDCIAOLJG.TryGetValue(JOAGHNNAEOK, out AANCOLACKNB))
		{
			return true;
		}
		AANCOLACKNB = 0;
		return false;
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<DPAFJKMGHOM, int>, DPAFJKMGHOM, int>(LHPDCIAOLJG);
		LHPDCIAOLJG = null;
		OENGDAINOHJ = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<NNIKMFOMKFC>, NNIKMFOMKFC>(HBIMIOOGKMF);
		HBIMIOOGKMF = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(EJDJJAOGPIC);
		EJDJJAOGPIC = null;
		EIGJFNBNEOJ = 0;
	}

	public NNIKMFOMKFC AJDFAJCNBBD(uint CMIJCFHPPEM)
	{
		foreach (NNIKMFOMKFC item in HBIMIOOGKMF)
		{
			if (item.GIDBOIJPHIM.CIELNHAOMNP == CMIJCFHPPEM)
			{
				return item;
			}
			RepeatedField<uint> repeatedField = item.GIDBOIJPHIM.FJKAKCDAFBC;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i] == CMIJCFHPPEM)
				{
					return item;
				}
			}
		}
		return null;
	}

	protected void KDDHKNKGMEJ(in CIGHAMHMGKP CHDJPCFGIDD, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in CHDJPCFGIDD.NDLNINNCHLP, MLJAAIOBKGA);
		Dictionary<DPAFJKMGHOM, int> lHPDCIAOLJG = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<DPAFJKMGHOM, int>, DPAFJKMGHOM, int>(CHDJPCFGIDD.LHPDCIAOLJG);
		LHPDCIAOLJG = lHPDCIAOLJG;
		OENGDAINOHJ = CHDJPCFGIDD.OENGDAINOHJ;
		List<NNIKMFOMKFC> iMBDBDFDNLH = MLJAAIOBKGA.HMAHCAJJIFG<List<NNIKMFOMKFC>, NNIKMFOMKFC>(CHDJPCFGIDD.HBIMIOOGKMF);
		HBIMIOOGKMF = iMBDBDFDNLH;
		List<uint> iMBDBDFDNLH2 = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(CHDJPCFGIDD.EJDJJAOGPIC);
		EJDJJAOGPIC = iMBDBDFDNLH2;
		EIGJFNBNEOJ = CHDJPCFGIDD.EIGJFNBNEOJ;
	}

	public uint LOGEOMGBOOE()
	{
		foreach (NNIKMFOMKFC item in HBIMIOOGKMF)
		{
			if (item.JJAHBJMFAGF.MHKODMDMAPH == 1)
			{
				return item.BJHIGAPDGBP;
			}
		}
		return 0u;
	}

	public uint IKKIMBMIBJE()
	{
		foreach (NNIKMFOMKFC item in HBIMIOOGKMF)
		{
			if (item.JJAHBJMFAGF.MHKODMDMAPH == 1)
			{
				return item.CIELNHAOMNP;
			}
		}
		return 0u;
	}

	public bool GFGGGEAIMHE(DPAFJKMGHOM JOAGHNNAEOK, out int AANCOLACKNB)
	{
		if (OENGDAINOHJ.HasValue)
		{
			AANCOLACKNB = OENGDAINOHJ.Value;
			AANCOLACKNB += EIGJFNBNEOJ;
			return true;
		}
		if (LHPDCIAOLJG != null && LHPDCIAOLJG.TryGetValue(JOAGHNNAEOK, out var value))
		{
			AANCOLACKNB = value;
			AANCOLACKNB += EIGJFNBNEOJ;
			return true;
		}
		AANCOLACKNB = 0;
		return false;
	}

	public CIGHAMHMGKP GGLAFPLAHON(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new CIGHAMHMGKP
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			LHPDCIAOLJG = MLJAAIOBKGA.LCFLIKEAFNJ(LHPDCIAOLJG),
			OENGDAINOHJ = OENGDAINOHJ,
			HBIMIOOGKMF = MLJAAIOBKGA.JFMHLCOKBOA(HBIMIOOGKMF),
			EJDJJAOGPIC = MLJAAIOBKGA.JFMHLCOKBOA(EJDJJAOGPIC),
			EIGJFNBNEOJ = EIGJFNBNEOJ
		};
	}

	public void GHLGOHAFBLD(NNNBNDDAHDL OHOBGIGFMNL)
	{
		LHPDCIAOLJG = OHOBGIGFMNL.LHPDCIAOLJG;
		OENGDAINOHJ = OHOBGIGFMNL.OENGDAINOHJ;
		HBIMIOOGKMF = OHOBGIGFMNL.HBIMIOOGKMF;
		EJDJJAOGPIC.AddRange(OHOBGIGFMNL.HGCFJCOPOND);
	}

	public override void GCOIBHGFMOC()
	{
		Clear();
		base.GCOIBHGFMOC();
	}

	public override void Clear()
	{
		LHPDCIAOLJG?.Clear();
		HBIMIOOGKMF?.Clear();
		EJDJJAOGPIC?.Clear();
		OENGDAINOHJ = null;
		LHPDCIAOLJG = null;
		HBIMIOOGKMF = null;
	}
}
