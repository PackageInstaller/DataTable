using System.Runtime.CompilerServices;
using CommonFrameWork;

public class KEBBBMKHDNP : ENDBHLPHEKC
{
	[CompilerGenerated]
	private BECIJEEFCEB IBEDIIEABII__BackingField;

	public override BECIJEEFCEB OLHHOHBGCGP
	{
		[CompilerGenerated]
		get
		{
			return IBEDIIEABII__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IBEDIIEABII__BackingField = value;
		}
	}

	public override void MADIPFCCMIB()
	{
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<LKCNFFOLLLD>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<CLMKMAFBKGD>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<HKGFIKHPODN>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<AIIFFBFGNGO>((uint)IHCHOJFOAAJ, (uint)IHCHOJFOAAJ);
		if (!Singleton<EALCOLPADAD>.Instance.JLLACHMMKKI && !Singleton<EALCOLPADAD>.Instance.LMJMOJEPOHC && !CEJCGMAEDGF.MGGKCHOAANE<EABDBMMOALC>())
		{
			FMEEDAMGMOH(JMIBAFKJDJF: true);
		}
		LKHLAEGBKBI(JMIBAFKJDJF: true);
	}

	protected override void LDDLGCPBFMJ()
	{
		if (!Singleton<EALCOLPADAD>.Instance.LMJMOJEPOHC)
		{
			Singleton<HAPJHGJPHMA>.Instance.MCGOKAAOOGO((uint)IHCHOJFOAAJ)?.HEBKNOICEHN.MADIPFCCMIB(KNEIEALBCIK.CJDDKPOPEKM.Selected);
		}
	}

	private void LKHLAEGBKBI(bool JMIBAFKJDJF)
	{
		EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC((uint)IHCHOJFOAAJ);
		if (eKKKHKMDFCI == null)
		{
			return;
		}
		uint num = 0u;
		num = ((eKKKHKMDFCI.AADCAMIDAFA != KNEIEALBCIK.LMHBIGFEIHG.PassTransmit && eKKKHKMDFCI.AADCAMIDAFA != KNEIEALBCIK.LMHBIGFEIHG.StayTransmit) ? Singleton<KMLMIFNHHKP>.Instance.DDIJJOIFFOI((uint)IHCHOJFOAAJ) : eKKKHKMDFCI.JEEGDEKJANE);
		if (num != 0)
		{
			if (JMIBAFKJDJF)
			{
				Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<CLMKMAFBKGD>(num);
			}
			else
			{
				Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<CLMKMAFBKGD>(num);
			}
		}
	}

	public unsafe KEBBBMKHDNP()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FMEEDAMGMOH(bool JMIBAFKJDJF)
	{
		EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC((uint)IHCHOJFOAAJ);
		if (eKKKHKMDFCI == null || eKKKHKMDFCI.CPOALNHNLDA == null || eKKKHKMDFCI.CPOALNHNLDA.Count == 0)
		{
			return;
		}
		foreach (uint item in eKKKHKMDFCI.CPOALNHNLDA)
		{
			if (Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(item) == null)
			{
				JPEAOPCAEDK.MLMGJKIELBH("找不到地格：" + item);
			}
			else
			{
				if (Singleton<KMLMIFNHHKP>.Instance.BHABIDDLHHO<CLMKMAFBKGD>(item) != null || Singleton<KMLMIFNHHKP>.Instance.BHABIDDLHHO<LKCNFFOLLLD>(item) != null || Singleton<KMLMIFNHHKP>.Instance.BHABIDDLHHO<AIIFFBFGNGO>(item) != null)
				{
					continue;
				}
				HKGFIKHPODN hKGFIKHPODN = Singleton<KMLMIFNHHKP>.Instance.BHABIDDLHHO<HKGFIKHPODN>(item);
				if (hKGFIKHPODN != null && hKGFIKHPODN.PJDHOFMHCJM() != 9011)
				{
					continue;
				}
				if (!JMIBAFKJDJF)
				{
					if (hKGFIKHPODN != null)
					{
						Singleton<KMLMIFNHHKP>.Instance.LDOOFNLNCDJ(item, hKGFIKHPODN);
					}
					continue;
				}
				if (hKGFIKHPODN == null)
				{
					hKGFIKHPODN = Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<HKGFIKHPODN>(item, 9011u);
				}
				hKGFIKHPODN?.MMEIPDNHDAF(eKKKHKMDFCI.PKGABAEELAA);
			}
		}
	}

	protected override void GJDKIDGLNPM(bool NHGJFIGOIGG = false)
	{
		if (!Singleton<EALCOLPADAD>.Instance.LMJMOJEPOHC)
		{
			Singleton<HAPJHGJPHMA>.Instance.MCGOKAAOOGO((uint)IHCHOJFOAAJ)?.HEBKNOICEHN.MHPLJOKMBAP();
		}
	}

	public override void IBKBJFNKMKD()
	{
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<LKCNFFOLLLD>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<AIIFFBFGNGO>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<HKGFIKHPODN>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<CLMKMAFBKGD>((uint)IHCHOJFOAAJ);
		FMEEDAMGMOH(JMIBAFKJDJF: false);
	}

	public override void IFDOLALENLD()
	{
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<AIIFFBFGNGO>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<LKCNFFOLLLD>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<CLMKMAFBKGD>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<HKGFIKHPODN>((uint)IHCHOJFOAAJ);
		FMEEDAMGMOH(JMIBAFKJDJF: false);
		LKHLAEGBKBI(JMIBAFKJDJF: false);
		GJDKIDGLNPM();
	}

	protected override void EANFJGHKCNK()
	{
	}

	public override void CMLNJFAEFHI()
	{
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<AIIFFBFGNGO>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<CLMKMAFBKGD>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<HKGFIKHPODN>((uint)IHCHOJFOAAJ);
		Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<LKCNFFOLLLD>((uint)IHCHOJFOAAJ);
		FMEEDAMGMOH(JMIBAFKJDJF: false);
	}

	public override void OAIIEPEECLI()
	{
		Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.NALMLFBHNBK(this);
	}

	public override bool AKNNIFMCAHJ()
	{
		return Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC((uint)IHCHOJFOAAJ)?.GENHMNKEKID() ?? false;
	}
}
