using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMEBMLBDILB
{
	[CompilerGenerated]
	private sealed class KAEGODNEJHE
	{
		public float hpReduceValue;

		public FMEBMLBDILB _003C_003E4__this;

		public bool isDeath;

		internal void LGCHHNBCNJG()
		{
			_003C_003E4__this.FKHBCFFIIAC = null;
			_003C_003E4__this.GCMJIICMOOP(_003C_003E4__this.BMAEJOMMFNK, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Normal));
			if (isDeath)
			{
				AGAKLCLLJEN.MNEKCHKEIJP(_003C_003E4__this.JLAOPHIJGLJ, DMAIBPDOCDD.DGPBMBGGENB.PFKNFHBABOH);
			}
		}

		internal float AMPHPBCLFAP()
		{
			return hpReduceValue;
		}

		public KAEGODNEJHE()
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
	}

	private Transform IIHMKDNGOAA;

	private MGFEAPDMIPN NPPBBNDJFMD;

	private Material BMAEJOMMFNK;

	private GFButton DDEOABANBJP;

	private Image JLAOPHIJGLJ;

	private RectTransform OBNJDIDJPNM;

	private Material JJFDADIIMMC;

	private Animator EMKBOPMCDNB;

	private JFDMGCFOLLO AIJGINJBKJK;

	private Tweener FKHBCFFIIAC;

	private float AHHDLCGAEEC;

	private MHFMELJNKHH EDDOGNGGCNG;

	public void OMGJIIPIJOC()
	{
		if (EDDOGNGGCNG != MHFMELJNKHH.None)
		{
			global::LEPKPCNLOJE<int> cHLOOJCBMLD = PEGOCOLKMEK.CPHAJOBJLKL((int)EDDOGNGGCNG);
			NPPBBNDJFMD.AKANACKJKBI().NBEFGIJIHBB(6, cHLOOJCBMLD);
			EDDOGNGGCNG = MHFMELJNKHH.None;
		}
	}

	public void GCMJIICMOOP(Material GBHHJDCNCLH, string EILIAMBKMKE)
	{
		JCDJGMKHCPD.HDKIFICMIKD(GBHHJDCNCLH, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Normal));
		JCDJGMKHCPD.HDKIFICMIKD(GBHHJDCNCLH, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Light));
		JCDJGMKHCPD.HDKIFICMIKD(GBHHJDCNCLH, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Result));
		JCDJGMKHCPD.NJKFMGEGGHO(GBHHJDCNCLH, EILIAMBKMKE);
	}

	public void GKELJHHJBNI(uint DKAMKHHDOLB)
	{
		bool flag = DKAMKHHDOLB != AIJGINJBKJK.OMPKIALFHKL;
		AGAKLCLLJEN.GHFBIPNAGJM(DDEOABANBJP, flag);
		if (OBNJDIDJPNM != null)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(OBNJDIDJPNM, flag);
		}
	}

	private void PBKCNCPGCGP(bool DBMEIAMKKKC)
	{
		KAEGODNEJHE CS_0024_003C_003E8__locals11 = new KAEGODNEJHE();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.isDeath = DBMEIAMKKKC;
		float num = AIJGINJBKJK.BOLNHJPCGLC;
		float num2 = 0f;
		if (num != 0f)
		{
			num2 = AHHDLCGAEEC / num;
		}
		int bCNALAIMBDC = JCDJGMKHCPD.GNIHDIHGNPK.get_Item(FOJGNLDHLAA.Normal);
		int bCNALAIMBDC2 = JCDJGMKHCPD.GNIHDIHGNPK.get_Item(FOJGNLDHLAA.Result);
		float num3 = DPHOJAAHEJL(BMAEJOMMFNK, bCNALAIMBDC);
		float num4 = DPHOJAAHEJL(BMAEJOMMFNK, bCNALAIMBDC2);
		CS_0024_003C_003E8__locals11.hpReduceValue = 0f - (num3 - num2) + num4;
		CAGNOKPFPAH(BMAEJOMMFNK, bCNALAIMBDC, num2);
		if (FKHBCFFIIAC != null)
		{
			FKHBCFFIIAC.Kill();
			FKHBCFFIIAC = null;
		}
		GCMJIICMOOP(BMAEJOMMFNK, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Result));
		float duration = Mathf.Clamp(Mathf.Abs(CS_0024_003C_003E8__locals11.hpReduceValue) * 2f, 0.4f, 0.8f);
		FKHBCFFIIAC = DOTween.To(() => CS_0024_003C_003E8__locals11.hpReduceValue, MKOKNMCJKCC, 0f, duration).SetEase(Ease.Linear).OnComplete(() =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.FKHBCFFIIAC = null;
			CS_0024_003C_003E8__locals11._003C_003E4__this.GCMJIICMOOP(CS_0024_003C_003E8__locals11._003C_003E4__this.BMAEJOMMFNK, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Normal));
			if (CS_0024_003C_003E8__locals11.isDeath)
			{
				AGAKLCLLJEN.MNEKCHKEIJP(CS_0024_003C_003E8__locals11._003C_003E4__this.JLAOPHIJGLJ, DMAIBPDOCDD.DGPBMBGGENB.PFKNFHBABOH);
			}
		})
			.Play();
		if (!CS_0024_003C_003E8__locals11.isDeath)
		{
			AGAKLCLLJEN.MNEKCHKEIJP(JLAOPHIJGLJ, JJFDADIIMMC);
		}
	}

	public void ACKGHGKFJDJ()
	{
		AGAKLCLLJEN.ACKGHGKFJDJ(IIHMKDNGOAA);
	}

	public float DPHOJAAHEJL(Material GBHHJDCNCLH, int BCNALAIMBDC)
	{
		float num = JCDJGMKHCPD.BHPDELIDIOP(GBHHJDCNCLH, BCNALAIMBDC);
		if (float.IsNaN(num))
		{
			num = 0f;
		}
		return num;
	}

	internal void PKBKGFGNFBL(JFDMGCFOLLO AIJGINJBKJK, uint DKAMKHHDOLB, int JFDBEBMJNEE)
	{
		this.AIJGINJBKJK = AIJGINJBKJK;
		GKELJHHJBNI(DKAMKHHDOLB);
		AGAKLCLLJEN.JCDBOJLIDBB(JLAOPHIJGLJ, APCFNMEIDEM.ICELCMNAENC(AIJGINJBKJK.BFBADFOJAOI));
		AGAKLCLLJEN.IBMAIAPBOFM(DDEOABANBJP, OKGMJMEAHMA);
		PFCMEJCNCJO(JFDBEBMJNEE);
		OOBMAFNFHCM(LAPECPONGPF: true);
	}

	public void OOBMAFNFHCM(bool LAPECPONGPF = false)
	{
		float aHHDLCGAEEC = AHHDLCGAEEC;
		AHHDLCGAEEC = AIJGINJBKJK.NDLCNIDOGAJ;
		if (LAPECPONGPF || aHHDLCGAEEC != AHHDLCGAEEC)
		{
			bool dBMEIAMKKKC = AHHDLCGAEEC <= 0f;
			PBKCNCPGCGP(dBMEIAMKKKC);
		}
	}

	private void OKGMJMEAHMA()
	{
		CFLBLKFNEDD cFLBLKFNEDD = NPPBBNDJFMD.AKANACKJKBI();
		if (!cFLBLKFNEDD.KGCFOODLHMC)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"Panel:{cFLBLKFNEDD.EMJFPDEDCPB} InputAvailable is false");
		}
		else if (BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.MMFOJPGINHO(9u, AIJGINJBKJK))
		{
			cFLBLKFNEDD.NBEFGIJIHBB(3);
		}
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		MHFMELJNKHH mHFMELJNKHH = MHFMELJNKHH.None;
		int iPHIGCPAMGO = 0;
		switch (JFDBEBMJNEE)
		{
		case 0:
			mHFMELJNKHH = MHFMELJNKHH.ChangeLeader1;
			iPHIGCPAMGO = 903298;
			break;
		case 1:
			mHFMELJNKHH = MHFMELJNKHH.ChangeLeader2;
			iPHIGCPAMGO = 903299;
			break;
		case 2:
			mHFMELJNKHH = MHFMELJNKHH.ChangeLeader3;
			iPHIGCPAMGO = 903300;
			break;
		case 3:
			mHFMELJNKHH = MHFMELJNKHH.ChangeLeader4;
			iPHIGCPAMGO = 903301;
			break;
		case 4:
			mHFMELJNKHH = MHFMELJNKHH.ChangeLeader5;
			iPHIGCPAMGO = 540032;
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("没有处理按键事件，index:{0}", JFDBEBMJNEE);
			break;
		}
		if (OBNJDIDJPNM != null)
		{
			AGAKLCLLJEN.MEGBENKDIPG(MHCKECCEIAH.HHLHDJKKDAG(OBNJDIDJPNM), HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO));
		}
		EDDOGNGGCNG = mHFMELJNKHH;
		global::CGHNCGPINDG<int, int, object> cHLOOJCBMLD = PEGOCOLKMEK.CPHAJOBJLKL((int)mHFMELJNKHH, 4, (object)DDEOABANBJP);
		NPPBBNDJFMD.AKANACKJKBI().NBEFGIJIHBB(5, cHLOOJCBMLD);
	}

	public void GDCNKNLNPAN(MGFEAPDMIPN NPPBBNDJFMD, LuaBindingNew JFECKPKINIC)
	{
		IIHMKDNGOAA = JFECKPKINIC.transform;
		this.NPPBBNDJFMD = NPPBBNDJFMD;
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Change", out DDEOABANBJP);
		JFECKPKINIC.DEEGNNPPAOH<Image>("mImg_Avatar", out JLAOPHIJGLJ);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mHint_Id", out OBNJDIDJPNM, GFNKLLBLKLK: false);
		JFECKPKINIC.DEEGNNPPAOH<Animator>("mAnim_Switch", out EMKBOPMCDNB);
		if (JFECKPKINIC.DEEGNNPPAOH<Component>("mImg_HP", out var LFMBGFBHEBI))
		{
			Graphic component = LFMBGFBHEBI.gameObject.GetComponent<Graphic>();
			Material material = component.material;
			BMAEJOMMFNK = AGAKLCLLJEN.KELFAFLJCMA(material);
			component.material = BMAEJOMMFNK;
			GCMJIICMOOP(BMAEJOMMFNK, JCDJGMKHCPD.MADAFNMEMIF.get_Item(FOJGNLDHLAA.Normal));
			CAGNOKPFPAH(BMAEJOMMFNK, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(FOJGNLDHLAA.Normal), 0f);
		}
		JJFDADIIMMC = AGAKLCLLJEN.IJHPDJCCLJE(JLAOPHIJGLJ);
	}

	public void CAGNOKPFPAH(Material GBHHJDCNCLH, int BCNALAIMBDC, float IMBDBDFDNLH)
	{
		JCDJGMKHCPD.LCADCPBFPPK(GBHHJDCNCLH, BCNALAIMBDC, IMBDBDFDNLH);
	}

	public FMEBMLBDILB()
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

	private void MKOKNMCJKCC(float IMBDBDFDNLH)
	{
		CAGNOKPFPAH(BMAEJOMMFNK, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(FOJGNLDHLAA.Result), IMBDBDFDNLH);
	}
}
