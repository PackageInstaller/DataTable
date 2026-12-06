using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMLMGLPLHEM
{
	[CompilerGenerated]
	private sealed class MKFFJBGMGDE
	{
		public HOOKCBGHHLC skill;

		public MKFFJBGMGDE()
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

		internal bool FHJDGBNFNPK(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			return item.PJOFGPJCPND.IFJABGMAMOB(skill.BJHIGAPDGBP);
		}
	}

	[CompilerGenerated]
	private sealed class IENEKPKKCHF
	{
		public uint skillId;

		internal bool PKBKABPAGPA(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB0*/;
		}

		public IENEKPKKCHF()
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

		internal bool IEDFJKNGGLG(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB0*/;
		}
	}

	private GameObject HKHNLOMKDMN;

	private Transform NLHHIIAEBDJ;

	private Image OBHCELMDBLN;

	private Transform CJJJGOOKPJE;

	private ScrollListChild FLBKPHGLIJN;

	private GFButton NIALENCKBPJ;

	private Animator GIPKBFKCNHN;

	private Animation OAKKMJLCGOH;

	private List<uint> DLCJEOEHIME = new List<uint>();

	private bool MLJMEPCODME;

	private bool HOOPAPCGPKH;

	private List<MMAGDKMKLKC.ENINPFPBIKA> HCENADJNAOF;

	private List<KOCKFBMCMIJ> DNOMAGANFOF = new List<KOCKFBMCMIJ>();

	private List<KOCKFBMCMIJ> EDHPGNFKCIJ = new List<KOCKFBMCMIJ>();

	private int AJOBMOOPKJC;

	private FFLOGEICGNF BBKFNEADOHE;

	private HCMEGELGGDA CBIJMMCFJHF;

	private MMAGDKMKLKC MAMAPFHEDNP;

	private void DOGFLFEJJOL()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101182u, CBIJMMCFJHF);
	}

	public void LPGHBBNLIFA()
	{
		NIALENCKBPJ.onClick.AddListener(DOGFLFEJJOL);
	}

	public void BKDJKDFBCPO()
	{
		if (CBIJMMCFJHF != null)
		{
			AJOBMOOPKJC = BBKFNEADOHE.FAALJHLMFBP(CBIJMMCFJHF.HPMLIOLJFFH).PNMJLDNDKMG;
			MLJMEPCODME = true;
			AKPAGPLMFJM();
			DLCJEOEHIME.Clear();
		}
	}

	public void CBNHIAGIGNK()
	{
	}

	private void BGLNFHMPBAA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOOKCBGHHLC hOOKCBGHHLC = IHIJNGMLPPK.NGKDJOAJPGD as HOOKCBGHHLC;
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			int num = ((hOOKCBGHHLC != null) ? JGEMBOCMGPN(hOOKCBGHHLC.BJHIGAPDGBP) : (-1));
			if (num >= 0)
			{
				item.OJMJFDIHBOD(item.LEBLNKIAIOG == num);
			}
		}
	}

	public GMLMGLPLHEM(Transform PNGFJOHJAFP, Transform NMMILDIJDLE, uint GPKMKFNDNIH = 1u)
	{
		BBKFNEADOHE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<FFLOGEICGNF>();
		HKHNLOMKDMN = Object.Instantiate(PNGFJOHJAFP.gameObject, NMMILDIJDLE, worldPositionStays: false);
		LuaBindingNew component = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
		NLHHIIAEBDJ = component.GMBACJEEACH<Transform>("mTransRoot");
		OBHCELMDBLN = component.GMBACJEEACH<Image>("mImgAvatar");
		CJJJGOOKPJE = component.GMBACJEEACH<Transform>("mTransSkillCon");
		FLBKPHGLIJN = component.GMBACJEEACH<ScrollListChild>("mScrollListChildSkillCon");
		NIALENCKBPJ = component.GMBACJEEACH<GFButton>("mBtnRoot");
		GIPKBFKCNHN = component.GMBACJEEACH<Animator>("mAnimatorRoot");
		OAKKMJLCGOH = component.GMBACJEEACH<Animation>("mAnimationArrow");
		Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mPSBind1");
		Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mPSBind2");
		aAKDAINNPBB.KJKHOEOBEPE(GPKMKFNDNIH == 1);
		aAKDAINNPBB2.KJKHOEOBEPE(GPKMKFNDNIH == 2);
		LPGHBBNLIFA();
	}

	public void MLCBIPNBJLE(HCMEGELGGDA MJCGECFOFLP)
	{
		CBIJMMCFJHF = MJCGECFOFLP;
		Update();
		FPNPPHIPMGF(IMBDBDFDNLH: true);
		AKPAGPLMFJM();
	}

	public void LKBLNBOGICP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null && (StageSide)IHIJNGMLPPK.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			AJOBMOOPKJC++;
			HOOPAPCGPKH = false;
			HCENADJNAOF = null;
			MLJMEPCODME = true;
			AKPAGPLMFJM();
			DLCJEOEHIME.Clear();
		}
	}

	public void FPNPPHIPMGF(bool IMBDBDFDNLH)
	{
		NLHHIIAEBDJ.gameObject.SetActive(IMBDBDFDNLH);
		if (IMBDBDFDNLH)
		{
			GIPKBFKCNHN.ResetTrigger("FadeOut");
			GIPKBFKCNHN.ResetTrigger("FadeIn");
		}
		else
		{
			GIPKBFKCNHN.ResetTrigger("FadeOut");
			GIPKBFKCNHN.ResetTrigger("FadeIn");
			GIPKBFKCNHN.SetTrigger("FadeOut");
		}
	}

	public void LACIKEFPEMN(HOOKCBGHHLC PAICNDDONKG)
	{
		MKFFJBGMGDE CS_0024_003C_003E8__locals5 = new MKFFJBGMGDE();
		CS_0024_003C_003E8__locals5.skill = PAICNDDONKG;
		bool flag = CBIJMMCFJHF != null && CBIJMMCFJHF.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
		int num = ((CS_0024_003C_003E8__locals5.skill != null) ? JGEMBOCMGPN(CS_0024_003C_003E8__locals5.skill.BJHIGAPDGBP) : (-1));
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			if (num >= 0)
			{
				bool flag2 = item.LEBLNKIAIOG == num;
				if (flag2)
				{
					item.OJMJFDIHBOD(AJNJHLJLDPI: false);
					item.HGEAEKIEAMJ(flag2 & flag);
					DLCJEOEHIME.Add(CS_0024_003C_003E8__locals5.skill.BJHIGAPDGBP);
				}
			}
		}
		foreach (KOCKFBMCMIJ item2 in EDHPGNFKCIJ)
		{
			if (num >= 0)
			{
				bool flag3 = item2.LEBLNKIAIOG == num;
				if (flag3)
				{
					item2.OJMJFDIHBOD(AJNJHLJLDPI: false);
					item2.HGEAEKIEAMJ(flag3 & flag);
				}
			}
		}
		if (((HCENADJNAOF == null) ? (-1) : HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) => item.PJOFGPJCPND.IFJABGMAMOB(CS_0024_003C_003E8__locals5.skill.BJHIGAPDGBP))) >= 0)
		{
			HOOPAPCGPKH = true;
		}
	}

	public void ECKGHIPLOKK()
	{
		FDCHPMPNOCK fDCHPMPNOCK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.FGCKOIFMBFB.HNJLGJEHPDF(CBIJMMCFJHF.GPNEDNDNELJ);
		string cLPIBAHMDDP = "";
		bool hPHEEBFEICL = false;
		if (fDCHPMPNOCK != null && !MFOJJCADFLK.FNGCCMMKDEK(fDCHPMPNOCK.IHBDJHHONPI))
		{
			cLPIBAHMDDP = fDCHPMPNOCK.IHBDJHHONPI;
		}
		else if (CBIJMMCFJHF is MJDGGFCLNLM mJDGGFCLNLM)
		{
			cLPIBAHMDDP = mJDGGFCLNLM.LCJGEJKPIFD.NBAJHIOHHID;
			hPHEEBFEICL = mJDGGFCLNLM.LCJGEJKPIFD.OMBMBNHHFID();
		}
		else if (CBIJMMCFJHF is JLHMKBPLDGB jLHMKBPLDGB)
		{
			cLPIBAHMDDP = jLHMKBPLDGB.HLHFOFNDINC.NBAJHIOHHID;
		}
		OBHCELMDBLN.sprite = APCFNMEIDEM.HNDNEMKGFFC(cLPIBAHMDDP, hPHEEBFEICL);
	}

	private KOCKFBMCMIJ BOAAHLMEKDO(int JFDBEBMJNEE)
	{
		KOCKFBMCMIJ kOCKFBMCMIJ = null;
		if (DNOMAGANFOF.Count > JFDBEBMJNEE)
		{
			kOCKFBMCMIJ = DNOMAGANFOF.get_Item(JFDBEBMJNEE);
		}
		else
		{
			kOCKFBMCMIJ = new KOCKFBMCMIJ(CJJJGOOKPJE, FLBKPHGLIJN.childItem);
			DNOMAGANFOF.Add(kOCKFBMCMIJ);
		}
		return kOCKFBMCMIJ;
	}

	public void OLODFDAJOEN()
	{
		OAKKMJLCGOH.enabled = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == CBIJMMCFJHF.HPMLIOLJFFH;
	}

	private KOCKFBMCMIJ GKDHFNEPMIB(int JFDBEBMJNEE)
	{
		KOCKFBMCMIJ kOCKFBMCMIJ = null;
		if (EDHPGNFKCIJ.Count > JFDBEBMJNEE)
		{
			kOCKFBMCMIJ = EDHPGNFKCIJ.get_Item(JFDBEBMJNEE);
		}
		else
		{
			kOCKFBMCMIJ = new KOCKFBMCMIJ(CJJJGOOKPJE, FLBKPHGLIJN.childItem);
			EDHPGNFKCIJ.Add(kOCKFBMCMIJ);
		}
		return kOCKFBMCMIJ;
	}

	private void FNBKFAHNIFK(long IHCHOJFOAAJ, MMAGDKMKLKC DFOIKGJPEJL, NPONIEFCCHK ILCIOEJGPBM, uint GOJDGFHEBBB)
	{
		if (DFOIKGJPEJL == null)
		{
			return;
		}
		int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			item.GHFBIPNAGJM(LIGNLLAANKI: true);
			item.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		foreach (KOCKFBMCMIJ item2 in EDHPGNFKCIJ)
		{
			item2.GHFBIPNAGJM(LIGNLLAANKI: true);
			item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		if (MAMAPFHEDNP != null && MAMAPFHEDNP.BJHIGAPDGBP == DFOIKGJPEJL.BJHIGAPDGBP && !MLJMEPCODME)
		{
			return;
		}
		if (MAMAPFHEDNP == null || MAMAPFHEDNP.BJHIGAPDGBP != DFOIKGJPEJL.BJHIGAPDGBP)
		{
			AJOBMOOPKJC = ILCIOEJGPBM.KJAMNHNJCMJ;
		}
		if (MAMAPFHEDNP != null && MAMAPFHEDNP.BJHIGAPDGBP != DFOIKGJPEJL.BJHIGAPDGBP)
		{
			HCENADJNAOF = null;
			DLCJEOEHIME.Clear();
		}
		MLJMEPCODME = false;
		MAMAPFHEDNP = DFOIKGJPEJL;
		_ = AJOBMOOPKJC;
		long num = (GOJDGFHEBBB - 1) % DFOIKGJPEJL.EINICLIIEID.Count;
		if (!DFOIKGJPEJL.EINICLIIEID.TryGetValue((uint)num, out var value))
		{
			return;
		}
		foreach (KOCKFBMCMIJ item3 in DNOMAGANFOF)
		{
			item3.FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
		}
		foreach (KOCKFBMCMIJ item4 in EDHPGNFKCIJ)
		{
			item4.FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		HCENADJNAOF = value;
		foreach (MMAGDKMKLKC.ENINPFPBIKA item5 in value)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item5.PJOFGPJCPND[0]);
			if (dataById != null)
			{
				if (item5.HCPMOEEGGLN == MMAGDKMKLKC.ENINPFPBIKA.KPGOMPEMLKK.Move)
				{
					KOCKFBMCMIJ kOCKFBMCMIJ = GKDHFNEPMIB(num3);
					kOCKFBMCMIJ.PKBKGFGNFBL(dataById, num2, BBBHHFHPGEK: true);
					kOCKFBMCMIJ.EHINKEJEODJ.transform.SetSiblingIndex(num2 + num3);
					num3++;
					num4++;
				}
				KOCKFBMCMIJ kOCKFBMCMIJ2 = BOAAHLMEKDO(num2);
				kOCKFBMCMIJ2.PKBKGFGNFBL(dataById, num2);
				if (!string.IsNullOrEmpty(dataById.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0))))
				{
					kOCKFBMCMIJ2.EHINKEJEODJ.transform.SetSiblingIndex(num2 + num3);
					num2++;
					num4++;
				}
				else
				{
					kOCKFBMCMIJ2.FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
				}
			}
		}
		if (num4 < 6)
		{
			for (int i = num4; i < 6; i++)
			{
				BOAAHLMEKDO(i).CDKPFJILDNC();
			}
		}
	}

	private int JGEMBOCMGPN(uint CMIJCFHPPEM)
	{
		IENEKPKKCHF CS_0024_003C_003E8__locals4 = new IENEKPKKCHF();
		CS_0024_003C_003E8__locals4.skillId = CMIJCFHPPEM;
		int num = -1;
		num = ((HCENADJNAOF == null) ? (-1) : HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB0*/;
		}));
		if (HCENADJNAOF != null)
		{
			if (DLCJEOEHIME.Contains(CS_0024_003C_003E8__locals4.skillId))
			{
				int num2 = -1;
				for (int num3 = 0; num3 < DLCJEOEHIME.Count; num3++)
				{
					if (DLCJEOEHIME.get_Item(num3) == CS_0024_003C_003E8__locals4.skillId)
					{
						num2 = num3;
					}
				}
				for (int num4 = 0; num4 < HCENADJNAOF.Count; num4++)
				{
					if (num4 > num2 && HCENADJNAOF.get_Item(num4).PJOFGPJCPND.IFJABGMAMOB(CS_0024_003C_003E8__locals4.skillId))
					{
						num = num4;
						break;
					}
				}
			}
			else
			{
				num = HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xB0*/;
				});
			}
		}
		return num;
	}

	public void Update()
	{
		ECKGHIPLOKK();
		PLDEKPHBOJM();
	}

	public void ABDJHMBFMBN(bool IMBDBDFDNLH)
	{
		NIALENCKBPJ.interactable = IMBDBDFDNLH;
	}

	public void AKPAGPLMFJM()
	{
		FDCHPMPNOCK fDCHPMPNOCK = BBKFNEADOHE.HNJLGJEHPDF(CBIJMMCFJHF.GPNEDNDNELJ);
		BBKFNEADOHE.PPMKFMPLEDF(CBIJMMCFJHF.GPNEDNDNELJ, out var POKJMPINDGN);
		if (POKJMPINDGN == null)
		{
			return;
		}
		List<NPONIEFCCHK> list = global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.BPNNBLKPKGL();
		POKJMPINDGN.LNLHPBEFKOK(list);
		if (list.Count <= 0)
		{
			global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.ReleaseGlobal(list);
			return;
		}
		NPONIEFCCHK iLCIOEJGPBM = default;
		foreach (NPONIEFCCHK item in list)
		{
			bool flag = false;
			HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
			if (hNOIJIAPLAD.GMJKMJDHHDI != null && hNOIJIAPLAD.GMJKMJDHHDI.Length > 0 && hNOIJIAPLAD.GMJKMJDHHDI[0] == 2)
			{
				flag = true;
			}
			if (flag && Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player2)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH > item.KJAMNHNJCMJ)
				{
					iLCIOEJGPBM = item;
				}
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH >= item.KJAMNHNJCMJ)
			{
				iLCIOEJGPBM = item;
			}
		}
		uint num = iLCIOEJGPBM.HDAJEMGBPII;
		MMAGDKMKLKC mMAGDKMKLKC = null;
		if (iLCIOEJGPBM.CGMJBLFMMIP == 0)
		{
			if (fDCHPMPNOCK != null)
			{
				mMAGDKMKLKC = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(fDCHPMPNOCK.CEHDLIFIBBH);
			}
		}
		else
		{
			mMAGDKMKLKC = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(iLCIOEJGPBM.CGMJBLFMMIP, ignoreEmpty: true);
		}
		if (mMAGDKMKLKC != null)
		{
			if (CBIJMMCFJHF is MJDGGFCLNLM kGOAIELLKCJ)
			{
				num += Singleton<FOPICDHHOMJ>.Instance.ANHBHNFCFDG(kGOAIELLKCJ, mMAGDKMKLKC);
			}
			FNBKFAHNIFK(CBIJMMCFJHF.GPNEDNDNELJ, mMAGDKMKLKC, iLCIOEJGPBM, num);
			global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.ReleaseGlobal(list);
		}
	}

	public void PLDEKPHBOJM()
	{
		OLODFDAJOEN();
		Singleton<MessageSystemEx>.Instance.SendMessage(101187u, null);
	}

	public void BCFPBHNMAOC()
	{
	}

	public void MHEEICBDOEE()
	{
		HCENADJNAOF?.Clear();
		HCENADJNAOF = null;
		DLCJEOEHIME.Clear();
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			item.MHEEICBDOEE();
		}
		DNOMAGANFOF.Clear();
		DNOMAGANFOF = null;
		foreach (KOCKFBMCMIJ item2 in EDHPGNFKCIJ)
		{
			item2.MHEEICBDOEE();
		}
		EDHPGNFKCIJ.Clear();
		EDHPGNFKCIJ = null;
		if (HKHNLOMKDMN != null)
		{
			Object.Destroy(HKHNLOMKDMN);
		}
		HKHNLOMKDMN = null;
	}

	public void OHFINPJHGHO()
	{
		GIPKBFKCNHN.Rebind();
	}

	public void EKLCHAELLFL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = (long)IHIJNGMLPPK.PGLIFEADPLM;
		BGLNFHMPBAA(IHIJNGMLPPK);
	}
}
