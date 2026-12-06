using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBIDLMILKFJ
{
	public class IEIBIMEIDIO
	{
		private EIMCGCHFEJM HDCLJLBAOCH;

		private Image HOFCDIINLMJ;

		private JGBCBIELGPC GEBKOBIFELG;

		private GFButton LGIJLGKEHGO;

		private Action<int> PMMLMLDAFPC;

		private Action<EIMCGCHFEJM, int> PFMGPCMOEKJ;

		private Transform DMHDAIHFELF;

		private Transform HCNCHJDCNMK;

		private Transform OIEMMFKGIAN;

		private Transform MHMNKEILLNB;

		private Transform INGAMMHFCMH;

		private Transform EELPNJPALBI;

		private Text HEKKHOILICA;

		private Image CPHLKMMBPAK;

		private Transform NGDDLIIHPIJ;

		private Text GOIIIDMLKJF;

		private Image GGLPKOJELDF;

		private Image LIKNLJKGPBP;

		private int NENFHKLDFLL;

		private Transform EANLGNOHIBE;

		private ScrollListChild GFDHHKJNIFA;

		private List<GameObject> NKAHJDBMBCN = new List<GameObject>();

		private List<GameObject> FMMAFAMDNHO = new List<GameObject>();

		private Image JDEIHLCCMBF;

		private TextImgColorList AADKJELBFHP;

		private Text KDEDNMHEKIJ;

		private TextImgColorList OBLIDFLCGEM;

		private ScrollListChild CDMPHHGOADG;

		private List<int> POICAPMDLCP;

		private GFButton KMAKPBDLEDJ;

		private CanvasGroup HKNCDJGBHOI;

		private Text OCNNDLIPLNK;

		private ALFOOBAFOFO IBFHIFHJIBE;

		private Animator KDCDCHKBIPJ;

		private bool PNMGBBKGMLN;

		private Transform EPMNFFJHIFE;

		public int DMNFLGOJGPC => NENFHKLDFLL;

		public void JDNEABLJOJE(bool LHAKAMMMCHM)
		{
			LGIJLGKEHGO.interactable = !LHAKAMMMCHM;
		}

		private void PDAHMELGECF()
		{
			GBKBIPFDMCD dataById = LKPKEOCIFAI.FJCLMBEBJCD.GetDataById(NENFHKLDFLL);
			if (!PNMGBBKGMLN && dataById != null)
			{
				string empty = string.Empty;
				empty = ((dataById.DOOMPPCCIDO <= LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820013), dataById.DOOMPPCCIDO) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(823062)));
				PDOCNHDPILG.DLPJCGHFIBL(empty);
			}
			else
			{
				PFMGPCMOEKJ?.Invoke(HDCLJLBAOCH, NENFHKLDFLL);
			}
		}

		public IEIBIMEIDIO(Transform PPJGFEAOAKE, Action<int> FAPMMFAGJFE = null, Action<EIMCGCHFEJM, int> CBEBFKGGJMP = null)
		{
			EANLGNOHIBE = PPJGFEAOAKE;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			HOFCDIINLMJ = component.GMBACJEEACH<Image>("mIcon");
			LGIJLGKEHGO = component.GMBACJEEACH<GFButton>("mBtn");
			KDCDCHKBIPJ = LGIJLGKEHGO.GetComponent<Animator>();
			KMAKPBDLEDJ = component.GMBACJEEACH<GFButton>("mBtnAmmo");
			DMHDAIHFELF = component.GMBACJEEACH<Transform>("mTransInfo");
			OIEMMFKGIAN = component.GMBACJEEACH<Transform>("mTransLock");
			HCNCHJDCNMK = component.GMBACJEEACH<Transform>("mTransEmpty");
			MHMNKEILLNB = component.GMBACJEEACH<Transform>("mTransAmmoEmpty");
			INGAMMHFCMH = component.GMBACJEEACH<Transform>("mTransAmmoLock");
			EELPNJPALBI = component.GMBACJEEACH<Transform>("mTransAmmoInfo");
			HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
			CPHLKMMBPAK = component.GMBACJEEACH<Image>("mImgAmmoIcon");
			GOIIIDMLKJF = component.GMBACJEEACH<Text>("mTextAmmoNum");
			GGLPKOJELDF = component.GMBACJEEACH<Image>("mImgQu1");
			LIKNLJKGPBP = component.GMBACJEEACH<Image>("mImgQu2");
			GFDHHKJNIFA = component.GMBACJEEACH<ScrollListChild>("mGrpAttribute");
			JDEIHLCCMBF = component.GMBACJEEACH<Image>("mImgType");
			AADKJELBFHP = JDEIHLCCMBF.GetComponent<TextImgColorList>();
			KDEDNMHEKIJ = component.GMBACJEEACH<Text>("mTextType");
			OBLIDFLCGEM = KDEDNMHEKIJ.GetComponent<TextImgColorList>();
			CDMPHHGOADG = component.GMBACJEEACH<ScrollListChild>("mGrpWeak");
			KMAKPBDLEDJ = component.GMBACJEEACH<GFButton>("mBtnAmmo");
			PMMLMLDAFPC = FAPMMFAGJFE;
			PFMGPCMOEKJ = CBEBFKGGJMP;
			HKNCDJGBHOI = component.GMBACJEEACH<CanvasGroup>("mCanvasHL");
			OCNNDLIPLNK = component.GMBACJEEACH<Text>("mTextPower");
			EPMNFFJHIFE = component.GMBACJEEACH<Transform>("mTransEffect");
			NGDDLIIHPIJ = component.GMBACJEEACH<Transform>("mTransAmmoAuto");
			LGIJLGKEHGO.OFGHPEHAJFA(LFOBCGNGCPB);
			KMAKPBDLEDJ.OFGHPEHAJFA(PDAHMELGECF);
		}

		public void OOBMAFNFHCM()
		{
			GBKBIPFDMCD dataById = LKPKEOCIFAI.FJCLMBEBJCD.GetDataById(NENFHKLDFLL);
			PNMGBBKGMLN = false;
			if (dataById != null)
			{
				PNMGBBKGMLN = dataById.DOOMPPCCIDO <= Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
			}
			GEBKOBIFELG = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(HDCLJLBAOCH.HMLOCELPAKD, ignoreEmpty: true);
			DMHDAIHFELF.KJKHOEOBEPE(GEBKOBIFELG != null);
			EPMNFFJHIFE.KJKHOEOBEPE(GEBKOBIFELG != null);
			HCNCHJDCNMK.KJKHOEOBEPE(GEBKOBIFELG == null && PNMGBBKGMLN);
			OIEMMFKGIAN.KJKHOEOBEPE(GEBKOBIFELG == null && !PNMGBBKGMLN);
			uint num = HDCLJLBAOCH.AGICJADEOFP();
			if (GEBKOBIFELG == null)
			{
				num = 0u;
			}
			EELPNJPALBI.KJKHOEOBEPE(num != 0);
			INGAMMHFCMH.KJKHOEOBEPE(num == 0 && !PNMGBBKGMLN);
			MHMNKEILLNB.KJKHOEOBEPE(num == 0 && PNMGBBKGMLN);
			GEBKOBIFELG = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(HDCLJLBAOCH.HMLOCELPAKD, ignoreEmpty: true);
			if (GEBKOBIFELG != null)
			{
				DEPAMJHFGHO();
			}
			if (num != 0)
			{
				HMCOKJHDKDM((int)num);
			}
			switch (NENFHKLDFLL)
			{
			case 1:
				AADKJELBFHP.JPMGGLICMPB(0);
				OBLIDFLCGEM.PNEEPLALPDA(0);
				KDEDNMHEKIJ.text = LKPKEOCIFAI.FJHELPGOLFH(6065).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			case 2:
				AADKJELBFHP.JPMGGLICMPB(1);
				OBLIDFLCGEM.PNEEPLALPDA(1);
				KDEDNMHEKIJ.text = LKPKEOCIFAI.FJHELPGOLFH(6066).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			case 3:
				AADKJELBFHP.JPMGGLICMPB(1);
				OBLIDFLCGEM.PNEEPLALPDA(1);
				KDEDNMHEKIJ.text = LKPKEOCIFAI.FJHELPGOLFH(6067).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			}
		}

		public void GCOIBHGFMOC()
		{
			if (EANLGNOHIBE != null)
			{
				UnityEngine.Object.Destroy(EANLGNOHIBE.gameObject);
			}
			foreach (GameObject item in FMMAFAMDNHO)
			{
				UnityEngine.Object.Destroy(item);
			}
			foreach (GameObject item2 in NKAHJDBMBCN)
			{
				UnityEngine.Object.Destroy(item2);
			}
		}

		private void DEPAMJHFGHO()
		{
			HOFCDIINLMJ.sprite = APCFNMEIDEM.JAPCCMLLBPK(GEBKOBIFELG.BJHIGAPDGBP);
			HEKKHOILICA.text = GEBKOBIFELG.DJALINLLLHN.EFBNCCHMFCE;
			GFDHHKJNIFA.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int i = 0; i < GEBKOBIFELG.OLPILAKGFEE.Count; i++)
			{
				LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(GEBKOBIFELG.OLPILAKGFEE[i]);
				Transform transform = null;
				if (NKAHJDBMBCN.Count > i)
				{
					transform = NKAHJDBMBCN.get_Item(i).transform;
				}
				else
				{
					transform = GFDHHKJNIFA.GHHMGPGKEBD(GFDHHKJNIFA.transform);
					NKAHJDBMBCN.Add(transform.gameObject);
				}
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				transform.Find("Img_Icon").GetComponent<Image>().sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById.HJANMMINPGN);
			}
			OCNNDLIPLNK.text = IBFHIFHJIBE.IIHAMKCMNFB(NENFHKLDFLL).ToString();
			bool flag = POICAPMDLCP != null && POICAPMDLCP.Count > 0;
			CDMPHHGOADG.KJKHOEOBEPE(flag);
			if (!flag)
			{
				return;
			}
			CDMPHHGOADG.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int j = 0; j < POICAPMDLCP.Count; j++)
			{
				if (LKPKEOCIFAI.NOOIBMODHPA.GetDataById(POICAPMDLCP.get_Item(j)) != null)
				{
					Transform transform2 = null;
					if (FMMAFAMDNHO.Count > j)
					{
						transform2 = FMMAFAMDNHO.get_Item(j).transform;
					}
					else
					{
						transform2 = CDMPHHGOADG.GHHMGPGKEBD(CDMPHHGOADG.transform);
						FMMAFAMDNHO.Add(transform2.gameObject);
					}
					transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
					LuaBindingNew component = transform2.GetComponent<LuaBindingNew>();
					Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mNone");
					Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mStrong");
					Transform aAKDAINNPBB3 = component.GMBACJEEACH<Transform>("mWeak");
					int num = FOPLKIKKCGG.MCGDCHDFKCB(GEBKOBIFELG.AGOJPOMBPDK, POICAPMDLCP);
					aAKDAINNPBB.KJKHOEOBEPE(num == 0);
					aAKDAINNPBB2.KJKHOEOBEPE(num == 2);
					aAKDAINNPBB3.KJKHOEOBEPE(num == 1);
				}
			}
		}

		public void FPNPPHIPMGF(bool LHAKAMMMCHM)
		{
			EANLGNOHIBE.KJKHOEOBEPE(LHAKAMMMCHM);
		}

		public void LPGHBBNLIFA(ALFOOBAFOFO GBHGCBDFLID, EIMCGCHFEJM MGGHCCAMMGM, int LIIAEDJDEMG, List<int> DMNNJOHAJNA = null)
		{
			IBFHIFHJIBE = GBHGCBDFLID;
			POICAPMDLCP = DMNNJOHAJNA;
			NENFHKLDFLL = LIIAEDJDEMG;
			HDCLJLBAOCH = MGGHCCAMMGM;
			OOBMAFNFHCM();
		}

		private void LFOBCGNGCPB()
		{
			GBKBIPFDMCD dataById = LKPKEOCIFAI.FJCLMBEBJCD.GetDataById(NENFHKLDFLL);
			if (!PNMGBBKGMLN && dataById != null)
			{
				string empty = string.Empty;
				empty = ((dataById.DOOMPPCCIDO <= LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(820013), dataById.DOOMPPCCIDO) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(823062)));
				PDOCNHDPILG.DLPJCGHFIBL(empty);
			}
			else
			{
				PMMLMLDAFPC?.Invoke(NENFHKLDFLL);
			}
		}

		private void HMCOKJHDKDM(int CMNBDGFPNIB)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CMNBDGFPNIB);
			GNJINIOPIKE dataById2 = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(CMNBDGFPNIB);
			if (dataById != null)
			{
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK((uint)CMNBDGFPNIB, 0L);
				CPHLKMMBPAK.sprite = APCFNMEIDEM.NKNPPPJIJLH((uint)CMNBDGFPNIB);
				GOIIIDMLKJF.text = ((dataById2.JGAEACFOCNA == 0) ? "∞" : Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK((uint)CMNBDGFPNIB, 0L).ToString());
				GGLPKOJELDF.color = APCFNMEIDEM.ONJGAEDNGAH(dataById.LLHOLOLDGHL);
				LIKNLJKGPBP.color = APCFNMEIDEM.ONJGAEDNGAH(dataById.LLHOLOLDGHL);
				NGDDLIIHPIJ.KJKHOEOBEPE(dataById2.JGAEACFOCNA != 0 && num <= 0);
			}
		}
	}

	private ScrollListChild AKOLDENHPKI;

	private ScrollListChild GJBMJAAGMIN;

	private Text HEKKHOILICA;

	private KLFLJLFKEHA IBFHIFHJIBE;

	private List<IEIBIMEIDIO> LNIPBLGBDEE;

	private CanvasGroup PACCLLAKFBP;

	private CanvasGroup OLDBOEMPGAA;

	public Action<int> MCEHGOBJDIK;

	private GFButton FHAMHJLOFPI;

	private int LEBLNKIAIOG;

	private Text AGJPLNGDACD;

	private Transform IJCALAKJPCK;

	private Transform ILGPKNJMHEC;

	private List<int> POICAPMDLCP;

	private List<BAMOOJFIEEF.HMAFIOMEOKP> OHPHAOKLPBJ = new List<BAMOOJFIEEF.HMAFIOMEOKP>();

	public KBIDLMILKFJ(Transform PPJGFEAOAKE)
	{
		LNIPBLGBDEE = new List<IEIBIMEIDIO>();
		LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
		AKOLDENHPKI = component.GMBACJEEACH<ScrollListChild>("mGrpTeamList");
		GJBMJAAGMIN = component.GMBACJEEACH<ScrollListChild>("mGrpChipList");
		HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
		PACCLLAKFBP = component.GMBACJEEACH<CanvasGroup>("mGrpHL");
		OLDBOEMPGAA = component.GMBACJEEACH<CanvasGroup>("mGrpSel");
		AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
		IJCALAKJPCK = component.GMBACJEEACH<Transform>("mTransPre");
		ILGPKNJMHEC = component.GMBACJEEACH<Transform>("mTransNormal");
		FHAMHJLOFPI = PPJGFEAOAKE.GetComponent<GFButton>();
		FHAMHJLOFPI.OFGHPEHAJFA(LFOBCGNGCPB);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FHAMHJLOFPI.interactable = !GFDABLKFBKG;
	}

	public void ELBJIDEIINJ(bool GFDABLKFBKG)
	{
	}

	public void PKBKGFGNFBL(KLFLJLFKEHA GBHGCBDFLID, int JFDBEBMJNEE, List<int> DMNNJOHAJNA = null)
	{
		POICAPMDLCP = DMNNJOHAJNA;
		IJCALAKJPCK.KJKHOEOBEPE(GBHGCBDFLID.LBPJFICJPJO != CAJHINBCBEJ.None);
		ILGPKNJMHEC.KJKHOEOBEPE(GBHGCBDFLID.LBPJFICJPJO == CAJHINBCBEJ.None);
		LEBLNKIAIOG = JFDBEBMJNEE;
		IBFHIFHJIBE = GBHGCBDFLID;
		for (int i = 0; i < KLFLJLFKEHA.GOMKKBPMFPA; i++)
		{
			EIMCGCHFEJM mGGHCCAMMGM = GBHGCBDFLID.FNIIHBAGMKJ.GBAGPFHFPKB(i + 1);
			if (LNIPBLGBDEE.Count > i)
			{
				LNIPBLGBDEE.get_Item(i).LPGHBBNLIFA(GBHGCBDFLID.FNIIHBAGMKJ, mGGHCCAMMGM, i + 1, POICAPMDLCP);
				continue;
			}
			IEIBIMEIDIO iEIBIMEIDIO = new IEIBIMEIDIO(AKOLDENHPKI.GHHMGPGKEBD(AKOLDENHPKI.transform));
			LNIPBLGBDEE.Add(iEIBIMEIDIO);
			iEIBIMEIDIO.LPGHBBNLIFA(GBHGCBDFLID.FNIIHBAGMKJ, mGGHCCAMMGM, i + 1, POICAPMDLCP);
		}
		HEKKHOILICA.text = GBHGCBDFLID.FNIIHBAGMKJ.NFOHNMBCPAM(GBHGCBDFLID.IMPMINEBNEM);
		AGJPLNGDACD.text = GBHGCBDFLID.IMPMINEBNEM.ToString();
		uint num = CHBCOICEBKF.JBCNKNKJOKK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		for (int j = 0; j < 3; j++)
		{
			bool nICMJKNHLGO = j < num;
			PGGOGJLNCOD dataById = LKPKEOCIFAI.BBMLAIOMPGN.GetDataById(j + 1);
			if (dataById == null || dataById.KJBIJECCEMK == 0)
			{
				continue;
			}
			BAMOOJFIEEF.HMAFIOMEOKP hMAFIOMEOKP = null;
			if (OHPHAOKLPBJ.Count <= j)
			{
				Transform transform = GJBMJAAGMIN.GHHMGPGKEBD(GJBMJAAGMIN.transform);
				if (transform != null)
				{
					hMAFIOMEOKP = new BAMOOJFIEEF.HMAFIOMEOKP(transform);
					OHPHAOKLPBJ.Add(hMAFIOMEOKP);
				}
			}
			else
			{
				hMAFIOMEOKP = OHPHAOKLPBJ.get_Item(j);
			}
			if (GBHGCBDFLID.FNIIHBAGMKJ.FIIBMIKDFLK.Count > j)
			{
				hMAFIOMEOKP?.PKBKGFGNFBL(GBHGCBDFLID.FNIIHBAGMKJ.FIIBMIKDFLK[j], nICMJKNHLGO);
			}
			else
			{
				hMAFIOMEOKP?.PKBKGFGNFBL(0u, nICMJKNHLGO);
			}
		}
	}

	private void LFOBCGNGCPB()
	{
		MCEHGOBJDIK?.Invoke(LEBLNKIAIOG);
	}
}
