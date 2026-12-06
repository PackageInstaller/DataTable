using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class LHAAEBOPGNA
{
	public JBCOIKLKMMC KOBAFKGJBGG(PAFBAFAIPLO HKKJIKFDMGA)
	{
		return new JBCOIKLKMMC
		{
			LMGLGGLMFDE = JNMFOKPFGNO(HKKJIKFDMGA),
			FFFJLFFBILD = KAJLDHPBJCI(HKKJIKFDMGA),
			MAJDAHLLILL = BHDDBEBLHLC(HKKJIKFDMGA),
			LCFHPEEJJCH = HDEPBADKNAK(HKKJIKFDMGA)
		};
	}

	public void GIIEGPAAPGD(JBCOIKLKMMC LHKIBIICEFP)
	{
		LHKIBIICEFP.LMGLGGLMFDE?.GCOIBHGFMOC();
		LHKIBIICEFP.FFFJLFFBILD?.GCOIBHGFMOC();
		LHKIBIICEFP.MAJDAHLLILL?.GCOIBHGFMOC();
	}

	public GOGNNJFBEEA HDEPBADKNAK(PAFBAFAIPLO HKKJIKFDMGA)
	{
		GOGNNJFBEEA result = default;
		if (!string.IsNullOrEmpty(HKKJIKFDMGA.FJFJHNBDGDA) || !string.IsNullOrEmpty(HKKJIKFDMGA.FOBAMNDJMAL))
		{
			result.JBMLOHCAGOH = true;
			result.NKIPMOMJEGE = HKKJIKFDMGA.LOFOELMBDBM.EFBNCCHMFCE;
			switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
			{
			case CKAPHICAFCE.Male:
				result.CFGNCMMFBCD = HKKJIKFDMGA.AFMGAJCPLGL;
				result.NHGBPNBDHJF = HKKJIKFDMGA.EFAOABPGIJN.EFBNCCHMFCE;
				break;
			case CKAPHICAFCE.Female:
				result.CFGNCMMFBCD = HKKJIKFDMGA.BFLKPIDPGFC;
				result.NHGBPNBDHJF = HKKJIKFDMGA.OOCDACDOOPE.EFBNCCHMFCE;
				break;
			}
			string[] array = HKKJIKFDMGA.JINKPGKGOIF.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 3)
			{
				result.CFPBIPGMBJN = 0;
				result.MKEMAJFGGCH = Vector2.zero;
			}
			else
			{
				if (int.TryParse(array[0], out var result2))
				{
					result.CFPBIPGMBJN = result2;
				}
				if (float.TryParse(array[1], out var result3) && float.TryParse(array[2], out var result4))
				{
					result.MKEMAJFGGCH = new Vector2(result3, result4);
				}
			}
		}
		return result;
	}

	public KBIKLGAGKAA JNMFOKPFGNO(PAFBAFAIPLO HKKJIKFDMGA)
	{
		switch ((BAJNONDJOIB)HKKJIKFDMGA.FFGEAHACJOF)
		{
		case BAJNONDJOIB.Empty:
		case BAJNONDJOIB.DialogOnly:
			return new NKHPFLEBCII();
		case BAJNONDJOIB.ClickUI:
		{
			FEFFJEOPHFI fEFFJEOPHFI = new FEFFJEOPHFI();
			fEFFJEOPHFI.LEFEMHFPPKA(new FICGBKCOBFC
			{
				BPOIHLKMCHD = HKKJIKFDMGA.JCOBENPOIGL,
				KKKBJJBNMAK = HKKJIKFDMGA.JLABFNHJJGM,
				FHCIFCELEKA = ((HKKJIKFDMGA.LLADCEENELE != 0) ? ((float)HKKJIKFDMGA.LLADCEENELE / 100f) : 1f)
			});
			return fEFFJEOPHFI;
		}
		case BAJNONDJOIB.SelectMapNode:
		case BAJNONDJOIB.GroupMove:
		{
			ECIAPIHNHJD eCIAPIHNHJD = new ECIAPIHNHJD();
			eCIAPIHNHJD.APHJPBIEBFJ(HKKJIKFDMGA.JLABFNHJJGM, (HKKJIKFDMGA.LLADCEENELE != 0) ? ((float)HKKJIKFDMGA.LLADCEENELE / 100f) : 1f);
			eCIAPIHNHJD.LCOENBNFJBE = HKKJIKFDMGA.DEFLDLGEJPI;
			return eCIAPIHNHJD;
		}
		case BAJNONDJOIB.AutoSelectGroup:
			return new ECJLLLMCLBG();
		case BAJNONDJOIB.GroupInteraction:
		{
			PNHCJGNFAOB pNHCJGNFAOB = new PNHCJGNFAOB();
			pNHCJGNFAOB.APHJPBIEBFJ(HKKJIKFDMGA.JLABFNHJJGM, (HKKJIKFDMGA.LLADCEENELE != 0) ? ((float)HKKJIKFDMGA.LLADCEENELE / 100f) : 1f);
			pNHCJGNFAOB.BKIAMAADJPE = (int)(HKKJIKFDMGA.DEFLDLGEJPI - 1);
			return pNHCJGNFAOB;
		}
		default:
			LoggerHelper.Error($"[GuildWar Tutorial]没有实现引导类型是{HKKJIKFDMGA.FFGEAHACJOF}的操作，将跳过该条引导：{HKKJIKFDMGA.IHCHOJFOAAJ}");
			return null;
		}
	}

	public void GCOIBHGFMOC()
	{
	}

	public LHAAEBOPGNA()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public NLNMAPFGILF BHDDBEBLHLC(PAFBAFAIPLO HKKJIKFDMGA)
	{
		return ((DCFMIFDDIEB)HKKJIKFDMGA.AKKGGLHGDMD) switch
		{
			DCFMIFDDIEB.TargetUIOpen => (NLNMAPFGILF)new DOBOEAHDJGB
			{
				NEJIDECLNML = HKKJIKFDMGA.BEMFCAKFEIO,
				NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default
			}, 
			DCFMIFDDIEB.GuildWarSurveyTaskFinish => new GECBKCPNEPK(), 
			_ => null, 
		};
	}

	public NLNMAPFGILF KAJLDHPBJCI(PAFBAFAIPLO HKKJIKFDMGA)
	{
		switch ((BAJNONDJOIB)HKKJIKFDMGA.FFGEAHACJOF)
		{
		case BAJNONDJOIB.ClickUI:
			return new DOBOEAHDJGB
			{
				NEJIDECLNML = HKKJIKFDMGA.DEFLDLGEJPI,
				NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default
			};
		case BAJNONDJOIB.SelectMapNode:
		case BAJNONDJOIB.GroupMove:
		case BAJNONDJOIB.GroupInteraction:
			return new GECBKCPNEPK();
		default:
			return null;
		}
	}
}
