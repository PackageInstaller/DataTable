using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public abstract class AHAAAPDFHHJ<T> : LMPDNCOICKN
{
	private enum EOFNDCALNDF
	{
		Ready,
		LoadStage,
		ApplyModifiedData,
		Execute
	}

	[CompilerGenerated]
	private bool MNAOLIGBJOH__BackingField;

	[CompilerGenerated]
	private COGIONIMADL CCCAFEELIEA__BackingField;

	protected readonly StageSide PMPEMCDFAAC;

	protected GAPFLBNHGHO MBMFANKHLOG;

	[CompilerGenerated]
	private T NLJHBOPLBEM__BackingField;

	[CompilerGenerated]
	private MLGCBFDMNPA FCFGOENMHAC__BackingField;

	private int FBNLKEHKOAA;

	private JPCGGCLDJHL KDBPJHNLHOH;

	private EOFNDCALNDF AMDENPJBNDF;

	[CompilerGenerated]
	private bool LKIMBCBIFID__BackingField;

	public bool PNPKGJGDIMB
	{
		[CompilerGenerated]
		get
		{
			return MNAOLIGBJOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MNAOLIGBJOH__BackingField = value;
		}
	}

	public virtual bool AOLPBGFBADG => true;

	protected COGIONIMADL DKHLGGKBGMA
	{
		[CompilerGenerated]
		get
		{
			return CCCAFEELIEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCCAFEELIEA__BackingField = value;
		}
	}

	public uint CNMNOFMOAHG => DKHLGGKBGMA.CNMNOFMOAHG;

	public int MHBILKBFIJM => DKHLGGKBGMA.MHBILKBFIJM;

	protected T IAMNDCLKDIB
	{
		[CompilerGenerated]
		get
		{
			return NLJHBOPLBEM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLJHBOPLBEM__BackingField = value;
		}
	}

	protected MLGCBFDMNPA PEIMNEINELE
	{
		[CompilerGenerated]
		get
		{
			return FCFGOENMHAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FCFGOENMHAC__BackingField = value;
		}
	}

	public int DEPMGPKCBIE => FBNLKEHKOAA;

	protected virtual bool EBNEIDFOEPF
	{
		[CompilerGenerated]
		get
		{
			return LKIMBCBIFID__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LKIMBCBIFID__BackingField = value;
		}
	}

	protected virtual void JBOIJIJMKMO()
	{
	}

	public void DGFCIHCNDKP()
	{
		if (AMDENPJBNDF == EOFNDCALNDF.Ready)
		{
			bool flag = false;
			int num = DKHLGGKBGMA.BNFMIPDHKBK;
			int OAFONDNILCF;
			if (EBNEIDFOEPF && DKHLGGKBGMA.BNFMIPDHKBK == 0 && PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG != 0)
			{
				flag = true;
			}
			else if (DKHLGGKBGMA.BMNIEEOHEIA == COGIONIMADL.BDFOENPGMKI.EventRoleUseSkill && DKHLGGKBGMA.BNFMIPDHKBK != PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG)
			{
				NKHLABCOKNA nKHLABCOKNA = MBMFANKHLOG.NLOHPJAKHBI(DKHLGGKBGMA);
				bool flag2 = IKLOPGBMBPM.CICLMKMPGBJ(nKHLABCOKNA);
				bool flag3 = IKLOPGBMBPM.BNKKDAPOLKP(nKHLABCOKNA, DKHLGGKBGMA.CMGGLHPABHK.GGCNAAFDMME);
				if (!flag2 && !flag3)
				{
					flag = true;
				}
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI != JEDDCELOEPH.JEEDBIGHHOM.Auto && JBNKNOFENBF(out OAFONDNILCF) && DKHLGGKBGMA.CCCILKMGBBF.BNFMIPDHKBK != PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG)
			{
				flag = true;
				num = (int)DKHLGGKBGMA.CCCILKMGBBF.BNFMIPDHKBK;
			}
			if (flag)
			{
				int num2 = num;
				if (!PEIMNEINELE.EDFGGBOLIEP.CEGLHPJPGDC)
				{
					AMDENPJBNDF = EOFNDCALNDF.LoadStage;
					if (num2 == 0)
					{
						PEIMNEINELE.EDFGGBOLIEP.PKNFHEFCEIC(EOGKACAJDCG);
					}
					else
					{
						PEIMNEINELE.EDFGGBOLIEP.CBGIOMPMLIF(num2 - 1, EOGKACAJDCG);
					}
				}
				else if (PEIMNEINELE.EDFGGBOLIEP.BBCLMNNOGEC == num2)
				{
					AMDENPJBNDF = EOFNDCALNDF.LoadStage;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("切换副战场错误");
					FNIOKFFFLFH();
				}
			}
			else
			{
				FNIOKFFFLFH();
			}
		}
		if (AMDENPJBNDF == EOFNDCALNDF.LoadStage && (PEIMNEINELE.EDFGGBOLIEP == null || !PEIMNEINELE.EDFGGBOLIEP.CEGLHPJPGDC))
		{
			FNIOKFFFLFH();
		}
		if (AMDENPJBNDF == EOFNDCALNDF.ApplyModifiedData && (KDBPJHNLHOH == null || KDBPJHNLHOH.Update()))
		{
			KDBPJHNLHOH = null;
			AMDENPJBNDF = EOFNDCALNDF.Execute;
		}
		if (AMDENPJBNDF == EOFNDCALNDF.Execute)
		{
			HPEMFOAJBLD();
		}
	}

	protected AHAAAPDFHHJ(MLGCBFDMNPA LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		PMPEMCDFAAC = LBAGFFMFJLC.LEADNIFHFPD.PLPMIMIMGCB;
	}

	public Type CHHGPAADHMN()
	{
		/*Error: Unknown opcode: 0xE1*/;
	}

	protected void KIKIGOOBEJP()
	{
		PNPKGJGDIMB = true;
		JBOIJIJMKMO();
	}

	public virtual void GCOIBHGFMOC()
	{
		PNPKGJGDIMB = false;
		MBMFANKHLOG = null;
		FBNLKEHKOAA = 0;
	}

	private void FNIOKFFFLFH()
	{
		if (DKHLGGKBGMA.DGHIFOILNPO == null || DKHLGGKBGMA.DGHIFOILNPO.Count == 0)
		{
			AMDENPJBNDF = EOFNDCALNDF.Execute;
			return;
		}
		KDBPJHNLHOH = new JPCGGCLDJHL(PEIMNEINELE, DKHLGGKBGMA.DGHIFOILNPO);
		AMDENPJBNDF = EOFNDCALNDF.ApplyModifiedData;
	}

	public override string ToString()
	{
		return IAMNDCLKDIB.ToString();
	}

	protected abstract void HPEMFOAJBLD();

	public void Update()
	{
		if (PNPKGJGDIMB)
		{
			return;
		}
		FBNLKEHKOAA++;
		if (AMDENPJBNDF == EOFNDCALNDF.LoadStage)
		{
			if (PEIMNEINELE.EDFGGBOLIEP == null || !PEIMNEINELE.EDFGGBOLIEP.CEGLHPJPGDC)
			{
				FNIOKFFFLFH();
				if (AMDENPJBNDF == EOFNDCALNDF.Execute)
				{
					HPEMFOAJBLD();
				}
			}
		}
		else if (KDBPJHNLHOH == null)
		{
			LKOLLIOIEBI();
		}
		else if (KDBPJHNLHOH.Update())
		{
			KDBPJHNLHOH = null;
			HPEMFOAJBLD();
		}
	}

	protected virtual void EOGKACAJDCG()
	{
	}

	protected virtual void LKOLLIOIEBI()
	{
	}

	public virtual void LPGHBBNLIFA(COGIONIMADL HNOBBGPDBPK, T IHIJNGMLPPK, GAPFLBNHGHO PADGDNLDBBF)
	{
		DKHLGGKBGMA = HNOBBGPDBPK;
		MBMFANKHLOG = PADGDNLDBBF;
		FBNLKEHKOAA = 0;
		IAMNDCLKDIB = IHIJNGMLPPK;
		AMDENPJBNDF = EOFNDCALNDF.Ready;
	}

	protected bool JBNKNOFENBF(out int OAFONDNILCF)
	{
		OAFONDNILCF = 0;
		IILOCCNPMOA NCHPOKPHCOG;
		if (DKHLGGKBGMA.BBAGJIDGKCG(out EAJJJJPAIGA _))
		{
			IBNMKMMAJFP.INNIMLJKNEI iNNIMLJKNEI = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(DKHLGGKBGMA.CCCILKMGBBF.FDGBMNHFJAL).AIIECEKEIKB;
			OAFONDNILCF = (int)iNNIMLJKNEI.PEAEDOEIBJF;
		}
		else if (DKHLGGKBGMA.BBAGJIDGKCG(out NCHPOKPHCOG))
		{
			GCNIGLLEJKM gCNIGLLEJKM = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(DKHLGGKBGMA.CCCILKMGBBF.FDGBMNHFJAL).GOGAFNOKFPC;
			OAFONDNILCF = (int)gCNIGLLEJKM.PEAEDOEIBJF;
		}
		return OAFONDNILCF != 0;
	}
}
