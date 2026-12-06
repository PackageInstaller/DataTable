using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLMAFHJHILL
{
	[CompilerGenerated]
	private sealed class IFIJAGINNOP
	{
		public PLMAFHJHILL _003C_003E4__this;

		public uint maxWill;

		public uint showWill;

		internal void KJBPJONDKLC()
		{
			_003C_003E4__this.JOJJAJFPCHJ = null;
			_003C_003E4__this.HAJDINEGGCE = showWill;
			AGAKLCLLJEN.JCDBOJLIDBB(_003C_003E4__this.KOELJPNCPBC, _003C_003E4__this.KPMKGBABCNF[_003C_003E4__this.IFBIGBJPJNO]);
		}

		public IFIJAGINNOP()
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

		internal void FABEDAMCHAM(float value)
		{
			_003C_003E4__this.HAJDINEGGCE = (uint)value;
			AGAKLCLLJEN.MEGBENKDIPG(_003C_003E4__this.HBLDJDGDGGC, $"{_003C_003E4__this.HAJDINEGGCE}/{maxWill}");
			_003C_003E4__this.FAEGNJLJEFO.fillAmount = value;
		}

		internal float BFIDHJJHGLM()
		{
			return _003C_003E4__this.HAJDINEGGCE;
		}
	}

	private float AHHDLCGAEEC;

	private uint HAJDINEGGCE;

	private float LFIPBMCNMCM;

	private int IFBIGBJPJNO;

	private Sprite[] KPMKGBABCNF = new Sprite[3];

	private JFDMGCFOLLO JPCDKDEOKMG;

	private PDKADAFHJJK NENGOOHEDMN;

	private int HOHLCFJLBCE;

	private Tweener FKHBCFFIIAC;

	private Tweener JOJJAJFPCHJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HFOCFJEAMHG;

	private RectTransform IAGBODMMMEP;

	private ScrollListChild BHDCGNFGHBI;

	private Text DCLHIBHKHKB;

	private Image FAEGNJLJEFO;

	private Text HBLDJDGDGGC;

	private RectTransform KPDHEMCIADG;

	private RectTransform KPOKHGBOABL;

	private RectTransform EJDFKLKOOIK;

	private GFButton FEMLMBNDBHM;

	private GFButton PBHKPOKFFJI;

	private GFButton HMJKNKNPDEI;

	private Text MIOECJCKNBM;

	private Image KOELJPNCPBC;

	private Animator IIELBLPBLKC;

	public void LFBLPAHKHEM(uint GLMHFKJLMDP)
	{
		if (JPCDKDEOKMG.OMPKIALFHKL == GLMHFKJLMDP)
		{
			FJGCDIOEIKB(FHAKCNKPOKF: true);
		}
	}

	private void IKNMIMMMHGI(bool FHAKCNKPOKF)
	{
		IFIJAGINNOP CS_0024_003C_003E8__locals22 = new IFIJAGINNOP();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.showWill = JPCDKDEOKMG.BDILEKECPDO;
		if (CS_0024_003C_003E8__locals22.showWill == HAJDINEGGCE)
		{
			return;
		}
		CS_0024_003C_003E8__locals22.maxWill = JPCDKDEOKMG.HEGGJMMGBPG;
		int iFBIGBJPJNO = 1;
		if (CS_0024_003C_003E8__locals22.showWill == 0)
		{
			iFBIGBJPJNO = 0;
		}
		else if (CS_0024_003C_003E8__locals22.showWill == CS_0024_003C_003E8__locals22.maxWill)
		{
			iFBIGBJPJNO = 2;
		}
		IFBIGBJPJNO = iFBIGBJPJNO;
		if (!FHAKCNKPOKF)
		{
			HAJDINEGGCE = CS_0024_003C_003E8__locals22.showWill;
			AGAKLCLLJEN.MEGBENKDIPG(HBLDJDGDGGC, $"{HAJDINEGGCE}/{CS_0024_003C_003E8__locals22.maxWill}");
			AGAKLCLLJEN.JCDBOJLIDBB(KOELJPNCPBC, KPMKGBABCNF[IFBIGBJPJNO]);
			return;
		}
		if (JOJJAJFPCHJ != null)
		{
			FLDPHCBCHLC.ANGLPNEHDMB(JOJJAJFPCHJ);
			JOJJAJFPCHJ = null;
		}
		JOJJAJFPCHJ = FLDPHCBCHLC.HDHFAJCHJHK(() => CS_0024_003C_003E8__locals22._003C_003E4__this.HAJDINEGGCE, (float value) =>
		{
			CS_0024_003C_003E8__locals22._003C_003E4__this.HAJDINEGGCE = (uint)value;
			AGAKLCLLJEN.MEGBENKDIPG(CS_0024_003C_003E8__locals22._003C_003E4__this.HBLDJDGDGGC, $"{CS_0024_003C_003E8__locals22._003C_003E4__this.HAJDINEGGCE}/{CS_0024_003C_003E8__locals22.maxWill}");
			CS_0024_003C_003E8__locals22._003C_003E4__this.FAEGNJLJEFO.fillAmount = value;
		}, CS_0024_003C_003E8__locals22.showWill, 0.7f, () =>
		{
			CS_0024_003C_003E8__locals22._003C_003E4__this.JOJJAJFPCHJ = null;
			CS_0024_003C_003E8__locals22._003C_003E4__this.HAJDINEGGCE = CS_0024_003C_003E8__locals22.showWill;
			AGAKLCLLJEN.JCDBOJLIDBB(CS_0024_003C_003E8__locals22._003C_003E4__this.KOELJPNCPBC, CS_0024_003C_003E8__locals22._003C_003E4__this.KPMKGBABCNF[CS_0024_003C_003E8__locals22._003C_003E4__this.IFBIGBJPJNO]);
		});
	}

	public PLMAFHJHILL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void JHONENPAHPF()
	{
		if (!(Time.time - LFIPBMCNMCM < 1f))
		{
			LFIPBMCNMCM = Time.time;
			NENGOOHEDMN.PGPEMDNPABO(JPCDKDEOKMG.OMPKIALFHKL, 0, () =>
			{
				AGAKLCLLJEN.AJCJJBBPHFH(IIELBLPBLKC, "Switch", 1);
			});
		}
	}

	internal void HEIOIBOCHLK()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFOCFJEAMHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_RepairBg");
		IAGBODMMMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_HealBg");
		BHDCGNFGHBI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_AvatarRoot");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FAEGNJLJEFO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HpFill");
		HBLDJDGDGGC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WillFill");
		KPDHEMCIADG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Lock");
		KPOKHGBOABL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Die");
		EJDFKLKOOIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Healthy");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Save");
		PBHKPOKFFJI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Repair");
		HMJKNKNPDEI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Heal");
		MIOECJCKNBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Healthy");
		KOELJPNCPBC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WillIcon");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	internal void PKBKGFGNFBL(JFDMGCFOLLO AIJGINJBKJK, int HOHLCFJLBCE, PDKADAFHJJK OGDDMJPKEHD)
	{
		AHHDLCGAEEC = 0f;
		HAJDINEGGCE = 0u;
		LFIPBMCNMCM = 0f;
		IFBIGBJPJNO = 0;
		this.HOHLCFJLBCE = HOHLCFJLBCE;
		JPCDKDEOKMG = AIJGINJBKJK;
		NENGOOHEDMN = OGDDMJPKEHD;
		Sprite sprite = APCFNMEIDEM.GAAKIGODILO("Attribute/Icon_Steady_2");
		KPMKGBABCNF[2] = sprite;
		Sprite sprite2 = APCFNMEIDEM.GAAKIGODILO("Attribute/Icon_Steady_1");
		KPMKGBABCNF[1] = sprite2;
		Sprite sprite3 = APCFNMEIDEM.GAAKIGODILO("Attribute/Icon_Steady_0");
		KPMKGBABCNF[0] = sprite3;
		AGAKLCLLJEN.JCDBOJLIDBB(KOELJPNCPBC, KPMKGBABCNF[IFBIGBJPJNO]);
		bool eCACABAAFDJ = false;
		bool eCACABAAFDJ2 = false;
		switch (HOHLCFJLBCE)
		{
		case 0:
			eCACABAAFDJ = false;
			eCACABAAFDJ2 = true;
			break;
		case 1:
			eCACABAAFDJ = true;
			eCACABAAFDJ2 = false;
			break;
		}
		AGAKLCLLJEN.FPNPPHIPMGF(HFOCFJEAMHG, eCACABAAFDJ);
		AGAKLCLLJEN.FPNPPHIPMGF(IAGBODMMMEP, eCACABAAFDJ2);
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, AIJGINJBKJK.DLIOGPHHGBC.LOFOELMBDBM.EFBNCCHMFCE);
		AGAKLCLLJEN.ACOPPHBBEJO(FAEGNJLJEFO, AHHDLCGAEEC);
		AGAKLCLLJEN.MEGBENKDIPG(HBLDJDGDGGC, HAJDINEGGCE.ToString());
		FJGCDIOEIKB(FHAKCNKPOKF: false);
		new MFGDPCEMNDN(BHDCGNFGHBI.JBJILGPFMHJ()).EKKLLDPKDGM(JPCDKDEOKMG.GOIGHHDIENL);
		FPBFKNMHPJF.HJDOGMMOIGF.DIALLPLKAPJ.BKLNOBHICGJ(LFBLPAHKHEM);
		AGAKLCLLJEN.IBMAIAPBOFM(FEMLMBNDBHM, DOHNCDMGJIK);
		AGAKLCLLJEN.IBMAIAPBOFM(PBHKPOKFFJI, JHONENPAHPF);
		AGAKLCLLJEN.IBMAIAPBOFM(HMJKNKNPDEI, JHONENPAHPF);
	}

	[CompilerGenerated]
	private float BNCHKLOPOHI()
	{
		return FAEGNJLJEFO.fillAmount;
	}

	[CompilerGenerated]
	private void PCKCHFPGJNO()
	{
		FKHBCFFIIAC = null;
	}

	private void FJGCDIOEIKB(bool FHAKCNKPOKF)
	{
		HPGFOIMBOID(FHAKCNKPOKF);
		IKNMIMMMHGI(FHAKCNKPOKF);
		int jOHOINAILDC = JPCDKDEOKMG.FJGAJKBDPIN();
		(bool, bool, bool, bool, bool, bool) tuple = (false, false, false, false, false, false);
		if (HOHLCFJLBCE == 0)
		{
			tuple = FLIHEEKLNDA(jOHOINAILDC);
		}
		else if (HOHLCFJLBCE == 1)
		{
			tuple = NHNKNPEABPL(jOHOINAILDC);
		}
		var (eCACABAAFDJ, eCACABAAFDJ2, eCACABAAFDJ3, eCACABAAFDJ4, eCACABAAFDJ5, eCACABAAFDJ6) = tuple;
		AGAKLCLLJEN.FPNPPHIPMGF(KPDHEMCIADG, eCACABAAFDJ);
		AGAKLCLLJEN.FPNPPHIPMGF(KPOKHGBOABL, eCACABAAFDJ2);
		AGAKLCLLJEN.FPNPPHIPMGF(EJDFKLKOOIK, eCACABAAFDJ3);
		AGAKLCLLJEN.FPNPPHIPMGF(FEMLMBNDBHM.transform.parent, eCACABAAFDJ4);
		AGAKLCLLJEN.FPNPPHIPMGF(PBHKPOKFFJI.transform.parent, eCACABAAFDJ5);
		AGAKLCLLJEN.FPNPPHIPMGF(HMJKNKNPDEI.transform.parent, eCACABAAFDJ6);
	}

	[CompilerGenerated]
	private void FGBADAOKAJD()
	{
		AGAKLCLLJEN.AJCJJBBPHFH(IIELBLPBLKC, "Switch", 1);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DOHNCDMGJIK()
	{
		if (!(Time.time - LFIPBMCNMCM < 1f))
		{
			LFIPBMCNMCM = Time.time;
			NENGOOHEDMN.PGPEMDNPABO(JPCDKDEOKMG.OMPKIALFHKL, 1, () =>
			{
				AGAKLCLLJEN.AJCJJBBPHFH(IIELBLPBLKC, "Switch", 2);
			});
		}
	}

	private void HPGFOIMBOID(bool FHAKCNKPOKF)
	{
		float num = JPCDKDEOKMG.DHOGGEHKEDC();
		if (num == AHHDLCGAEEC)
		{
			return;
		}
		AHHDLCGAEEC = num;
		if (!FHAKCNKPOKF)
		{
			AGAKLCLLJEN.ACOPPHBBEJO(FAEGNJLJEFO, AHHDLCGAEEC);
			return;
		}
		if (FKHBCFFIIAC != null)
		{
			FLDPHCBCHLC.ANGLPNEHDMB(FKHBCFFIIAC);
			FKHBCFFIIAC = null;
		}
		FKHBCFFIIAC = FLDPHCBCHLC.HDHFAJCHJHK(() => FAEGNJLJEFO.fillAmount, (float IMBDBDFDNLH) =>
		{
			FAEGNJLJEFO.fillAmount = IMBDBDFDNLH;
		}, num, 0.7f, () =>
		{
			FKHBCFFIIAC = null;
		});
	}

	[CompilerGenerated]
	private void NLDPKLJOJMN(float IMBDBDFDNLH)
	{
		FAEGNJLJEFO.fillAmount = IMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void HCOLNKDKDPO()
	{
		AGAKLCLLJEN.AJCJJBBPHFH(IIELBLPBLKC, "Switch", 2);
	}

	private (bool, bool, bool, bool, bool, bool) NHNKNPEABPL(int JOHOINAILDC)
	{
		bool item = false;
		bool item2 = false;
		bool item3 = false;
		bool item4 = false;
		bool item5 = false;
		bool item6 = false;
		switch (JOHOINAILDC)
		{
		case 1:
			item = false;
			item2 = false;
			item3 = true;
			item4 = false;
			item5 = false;
			item6 = false;
			break;
		case 2:
			item = false;
			item2 = false;
			item3 = false;
			item4 = false;
			item5 = true;
			item6 = false;
			break;
		case 3:
			item = true;
			item2 = false;
			item3 = false;
			item4 = true;
			item5 = false;
			item6 = false;
			break;
		}
		int iPHIGCPAMGO = 903575;
		AGAKLCLLJEN.MEGBENKDIPG(MIOECJCKNBM, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO));
		return (item, item2, item3, item4, item5, item6);
	}

	private (bool, bool, bool, bool, bool, bool) FLIHEEKLNDA(int JOHOINAILDC)
	{
		bool item = false;
		bool item2 = false;
		bool item3 = false;
		bool item4 = false;
		bool item5 = false;
		bool item6 = false;
		switch (JOHOINAILDC)
		{
		case 1:
			item = false;
			item2 = false;
			item3 = true;
			item4 = false;
			item5 = false;
			item6 = false;
			break;
		case 2:
			item = false;
			item2 = false;
			item3 = false;
			item4 = false;
			item5 = false;
			item6 = true;
			break;
		case 3:
			item = true;
			item2 = true;
			item3 = false;
			item4 = false;
			item5 = false;
			item6 = false;
			break;
		}
		AGAKLCLLJEN.MEGBENKDIPG(MIOECJCKNBM, HOMJKCMHFCE.OEFJKLGKDEC(903575));
		return (item, item2, item3, item4, item5, item6);
	}

	public void MHEEICBDOEE()
	{
		if (FKHBCFFIIAC != null)
		{
			FLDPHCBCHLC.ANGLPNEHDMB(FKHBCFFIIAC);
			FKHBCFFIIAC = null;
		}
		if (JOJJAJFPCHJ != null)
		{
			FLDPHCBCHLC.ANGLPNEHDMB(JOJJAJFPCHJ);
			JOJJAJFPCHJ = null;
		}
		for (int i = 0; i < KPMKGBABCNF.Length; i++)
		{
			Singleton<AHLDGDCHIPA>.Instance.IBEOOELGBFM(KPMKGBABCNF[i]);
		}
		BHDCGNFGHBI.PNIJEOPHBEE();
		FPBFKNMHPJF.HJDOGMMOIGF.DIALLPLKAPJ.MODICEEOPPK(LFBLPAHKHEM);
		AGAKLCLLJEN.IHDPIKDLLLP(FEMLMBNDBHM, DOHNCDMGJIK);
		AGAKLCLLJEN.IHDPIKDLLLP(PBHKPOKFFJI, JHONENPAHPF);
		AGAKLCLLJEN.IHDPIKDLLLP(HMJKNKNPDEI, JHONENPAHPF);
		JPCDKDEOKMG = null;
		NENGOOHEDMN = null;
	}
}
