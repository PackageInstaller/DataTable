using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHFHDFMEGLC : NNAPBEDHDPI
{
	[CompilerGenerated]
	private sealed class KPCIBBFKJLL
	{
		public KLPCHEMNJHA furnitureData;

		internal void NDKFBMGMMOL(GameObject go)
		{
			CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
			{
				JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH,
				HDMALLJCHOM = furnitureData.HGDCIDANMCL
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA);
		}

		public KPCIBBFKJLL()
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

	[CompilerGenerated]
	private sealed class BCGHBLIGELM
	{
		public GHFHDFMEGLC _003C_003E4__this;

		public LDLDDKKCPLH storeData;

		public uint storeId;

		public uint themeId;

		internal void HMKLIEGLHFA(GameObject go)
		{
			_003C_003E4__this.LHCKNFDBEMK(storeData, KAAOJHDMIDH: false);
		}

		internal void CPEIODDHFDI(GameObject go)
		{
			DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(storeId, _003C_003E4__this.BAGGKFHJPBG ? storeData.LCHJEDDDPLP : storeData.OLMPICICJNA, (themeId != 0) ? LGKMAACCKOO.LobbyFurnitureSuit : LGKMAACCKOO.LobbyFurniture);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
		}

		public BCGHBLIGELM()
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

		internal void MAPGHLBHFJP(GameObject go)
		{
			_003C_003E4__this.LHCKNFDBEMK(storeData, KAAOJHDMIDH: true);
		}
	}

	[CompilerGenerated]
	private sealed class HKDJBNAPEFI
	{
		public GHFHDFMEGLC _003C_003E4__this;

		public Action action;

		public HKDJBNAPEFI()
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

		internal void LBBKNBCOABI(object obj)
		{
			_003C_003E4__this.BECNPANMANE(_003C_003E4__this.PPFEMAOACNE);
			action?.Invoke();
		}
	}

	private List<KLPCHEMNJHA> KOIBEICHIFN = new List<KLPCHEMNJHA>();

	private int AHLDJHECJDA;

	private int HBJICCIFJLL = -1;

	private KLPCHEMNJHA PPFEMAOACNE;

	private PCNPPKINBJC NLAIIEPMNNH;

	private uint LBNGEGOMEMM;

	private uint AJNABBFMNGF;

	private List<uint> CGJJLBBDPBK = new List<uint>();

	private int KMPHJHEDHIO;

	private List<uint> HCGGPMOOEBH = new List<uint>();

	private OIHBFLBCKLK PELDEFFDBJP;

	private OIHBFLBCKLK APIHIKNCIOA;

	private List<LBNLMEEKMBK> MNNJCNHEMKL = new List<LBNLMEEKMBK>();

	private KOALNCOOKKG DIMAGDMNPDF;

	private ComScreenItemV2 LMMAHFOCJKI;

	private int LGNHNDGNDGN;

	private bool BAGGKFHJPBG = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private RectTransform ABDALNLHEPI;

	private RectTransform GNMDEMAPHGN;

	private RectTransform FIKFAJNENJN;

	private RectTransform HCLKAEMHKOC;

	private RectTransform JNPAMFPAPFB;

	private GFButton PLBJEPNIECL;

	private Text OHNPNPGEJAH;

	private GFButton HNCECJCGPHD;

	private Image LMOJAIEHJMC;

	private Text OFHLAAHNBDO;

	private GFButton GHDMDAPFCCB;

	private Image EDHJLBNGGBG;

	private Text NECEGBGMNMF;

	private Text MBKFGBHFBAO;

	private Button HLHIDGAOMKO;

	private Button NDJEPKAHFBG;

	private RectTransform NGAHDLCHJLE;

	private SuperGridScrollerController FHMKJFDLDBP;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform DDKJEHBNIIB;

	private Text EMEGNPKPFKL;

	private RectTransform PLANLEMDGMC;

	private RectTransform HFGHFMJGDEH;

	private Button HKFLKOGAOMD;

	private RectTransform MKHIDAGGAKH;

	private RectTransform CMKLGAFEKJI;

	private Image EAOPPNEGODN;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		GLJGNBHOECC gLJGNBHOECC = GMMPPHLJNMG(AJNABBFMNGF);
		if (gLJGNBHOECC == GLJGNBHOECC.HaveGot || gLJGNBHOECC == GLJGNBHOECC.NewGot)
		{
			PELDEFFDBJP.AKNJKOFMJOE = gLJGNBHOECC;
			PELDEFFDBJP.ILJIHGAPCHC(OOCIJJKLLCI: true);
			PELDEFFDBJP.JPCDKDEOKMG.CLOGBPAPLBC = gLJGNBHOECC;
			GINFGBELFOH(PELDEFFDBJP);
		}
	}

	public override bool KKHFEJIEAJB(Action EKKHGACDHMG = null)
	{
		HKDJBNAPEFI CS_0024_003C_003E8__locals5 = new HKDJBNAPEFI();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.action = EKKHGACDHMG;
		if (GMMPPHLJNMG(AJNABBFMNGF) == GLJGNBHOECC.Locked)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(810145), null, (object obj) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.BECNPANMANE(CS_0024_003C_003E8__locals5._003C_003E4__this.PPFEMAOACNE);
				CS_0024_003C_003E8__locals5.action?.Invoke();
			});
			return false;
		}
		return true;
	}

	public override void FJCKNDEFDKB()
	{
		IIOABMACGMK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void MACNLEIMPDJ(bool LBOHAHPMCJI = false)
	{
		foreach (LBNLMEEKMBK item in MNNJCNHEMKL)
		{
			item.CLOGBPAPLBC = GMMPPHLJNMG(item.ANMNDKFBGLL);
		}
	}

	private void FGCCJCKFPNN()
	{
		ANPEJKABBJA aNPEJKABBJA = Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM();
		if (MINONJIAHMF == null)
		{
			MINONJIAHMF = new FOGKDJMNAMG();
			aNPEJKABBJA.JHBJIBCCILG.Add(HHEPPGBKIHC, MINONJIAHMF);
		}
		if (PPFEMAOACNE.GMOJKPOMCNN)
		{
			foreach (LEHLFIHMDPK item in PPFEMAOACNE.IJAGNJHKLFA)
			{
				if (AJNABBFMNGF == 0)
				{
					if (MINONJIAHMF.GPENOCLDAFF.ContainsKey(item.ONFNKGIOIAH))
					{
						MINONJIAHMF.GPENOCLDAFF.Remove(item.ONFNKGIOIAH);
					}
					continue;
				}
				if (!MINONJIAHMF.GPENOCLDAFF.ContainsKey(item.ONFNKGIOIAH))
				{
					MINONJIAHMF.GPENOCLDAFF.Add(item.ONFNKGIOIAH, 0u);
				}
				foreach (uint item2 in LKPKEOCIFAI.NBGBAELAJDE.GetDataById(item.LEJCBAAFINL).CBNANIEIDMO)
				{
					if (LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2).EBGDFPKGDBA == AJNABBFMNGF)
					{
						MINONJIAHMF.GPENOCLDAFF[item.ONFNKGIOIAH] = item2;
						break;
					}
				}
			}
		}
		else
		{
			if (!MINONJIAHMF.GPENOCLDAFF.ContainsKey(PPFEMAOACNE.HGDCIDANMCL))
			{
				MINONJIAHMF.GPENOCLDAFF.Add(PPFEMAOACNE.HGDCIDANMCL, 0u);
			}
			MINONJIAHMF.GPENOCLDAFF[PPFEMAOACNE.HGDCIDANMCL] = AJNABBFMNGF;
		}
		LBNGEGOMEMM = AJNABBFMNGF;
		MACNLEIMPDJ();
	}

	private void PCDKKCKJPLM(KLPCHEMNJHA PGLMLJODELL)
	{
		if (PGLMLJODELL == null)
		{
			return;
		}
		BECNPANMANE(PPFEMAOACNE);
		PPFEMAOACNE = PGLMLJODELL;
		if (PPFEMAOACNE.GMOJKPOMCNN)
		{
			uint num = ((MINONJIAHMF != null && MINONJIAHMF.GPENOCLDAFF.ContainsKey(PPFEMAOACNE.IJAGNJHKLFA.get_Item(0).ONFNKGIOIAH)) ? MINONJIAHMF.GPENOCLDAFF[PPFEMAOACNE.IJAGNJHKLFA.get_Item(0).ONFNKGIOIAH] : 0u);
			LBNGEGOMEMM = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(num, ignoreEmpty: true)?.EBGDFPKGDBA ?? 0;
		}
		else
		{
			LBNGEGOMEMM = ((MINONJIAHMF != null && MINONJIAHMF.GPENOCLDAFF.ContainsKey(PPFEMAOACNE.HGDCIDANMCL)) ? MINONJIAHMF.GPENOCLDAFF[PPFEMAOACNE.HGDCIDANMCL] : 0u);
		}
		AJNABBFMNGF = LBNGEGOMEMM;
		CGJJLBBDPBK.Clear();
		if (PPFEMAOACNE.GMOJKPOMCNN)
		{
			HJCNDGDHBAI dataById = LKPKEOCIFAI.EKFNAGCJBPL.GetDataById(PPFEMAOACNE.HGDCIDANMCL);
			if (dataById != null)
			{
				foreach (uint item in dataById.PDMKPKOJOFD)
				{
					CGJJLBBDPBK.Add(item);
				}
			}
		}
		else
		{
			NCKCOELMFJL dataById2 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(PPFEMAOACNE.JBLCPIOIMNC.LEJCBAAFINL);
			if (dataById2 != null)
			{
				foreach (uint item2 in dataById2.CBNANIEIDMO)
				{
					CGJJLBBDPBK.Add(item2);
				}
			}
		}
		CGJJLBBDPBK.Insert(0, 0u);
		MNNJCNHEMKL.Clear();
		foreach (uint item3 in CGJJLBBDPBK)
		{
			LBNLMEEKMBK lBNLMEEKMBK = new LBNLMEEKMBK();
			lBNLMEEKMBK.ANMNDKFBGLL = item3;
			lBNLMEEKMBK.CLOGBPAPLBC = GMMPPHLJNMG(item3);
			lBNLMEEKMBK.DKDGFOIHGJE = 1u;
			if (item3 != 0)
			{
				CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item3, ignoreEmpty: true);
				if (dataById3 != null)
				{
					if (dataById3.CICBJAGANKJ != 0)
					{
						lBNLMEEKMBK.DKDGFOIHGJE = (uint)(HOMJKCMHFCE.OMFPOKKFHHO(dataById3.CICBJAGANKJ)?.IILPPJKCLIO ?? 0);
						lBNLMEEKMBK.FCDGHMGAKDL = false;
					}
					else
					{
						lBNLMEEKMBK.DKDGFOIHGJE = (uint)(HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById3.EBGDFPKGDBA).CICBJAGANKJ)?.IILPPJKCLIO ?? 0);
						lBNLMEEKMBK.FCDGHMGAKDL = false;
					}
				}
				else
				{
					lBNLMEEKMBK.DKDGFOIHGJE = (uint)(HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item3).CICBJAGANKJ)?.IILPPJKCLIO ?? 0);
					lBNLMEEKMBK.FCDGHMGAKDL = true;
				}
			}
			else if (PPFEMAOACNE.GMOJKPOMCNN)
			{
				BDFCAFEJNNF dataById4 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(PPFEMAOACNE.HGDCIDANMCL);
				lBNLMEEKMBK.ONNOKAHGCFP = dataById4.FHBHDMJNKAF;
			}
			else
			{
				LEHLFIHMDPK dataById5 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(PPFEMAOACNE.HGDCIDANMCL);
				lBNLMEEKMBK.ONNOKAHGCFP = dataById5.FHBHDMJNKAF;
			}
			MNNJCNHEMKL.Add(lBNLMEEKMBK);
		}
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: true);
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (LMMAHFOCJKI != null)
		{
			LMMAHFOCJKI.MHEEICBDOEE();
		}
		LMMAHFOCJKI = Singleton<NNHAJKKJGGJ>.Instance.ADGIIDFINIE(PLANLEMDGMC.gameObject, MNNJCNHEMKL, () =>
		{
			ADOPFGOOCNH();
		});
	}

	private void PKEFJJHIBIB(KLPCHEMNJHA PGLMLJODELL)
	{
		KPCIBBFKJLL CS_0024_003C_003E8__locals4 = new KPCIBBFKJLL();
		CS_0024_003C_003E8__locals4.furnitureData = PGLMLJODELL;
		PPFEMAOACNE = CS_0024_003C_003E8__locals4.furnitureData;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI();
		DIMAGDMNPDF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(CS_0024_003C_003E8__locals4.furnitureData.HGDCIDANMCL);
		if (DIMAGDMNPDF != null)
		{
			DIMAGDMNPDF.JFPOGAGGFHP = true;
			DIMAGDMNPDF.PFFIJPJBPJM(EHFFMDCELCN: true);
		}
		CBOCAGBPMLL();
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
		CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: false);
		HKFLKOGAOMD.HNHNMLLJGOI((GameObject go) =>
		{
			CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
			{
				JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH,
				HDMALLJCHOM = CS_0024_003C_003E8__locals4.furnitureData.HGDCIDANMCL
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA);
		});
	}

	public override void IOAHPGBIFOF(uint FGGOFDJBDKM, KLPCHEMNJHA EMFLAKIJLKP = null, bool FGMHKHLKFEA = false)
	{
		base.IOAHPGBIFOF(FGGOFDJBDKM, EMFLAKIJLKP, FGMHKHLKFEA);
		KHBIMBMPNKA();
		BMFLHKACKPI();
	}

	private void ADOPFGOOCNH(bool LBOHAHPMCJI = true)
	{
		if (LBOHAHPMCJI)
		{
			MNNJCNHEMKL = LMMAHFOCJKI.FNOOFEDENDP() as List<LBNLMEEKMBK>;
			for (int i = 0; i < MNNJCNHEMKL.Count; i++)
			{
				if (CGHKNKKJHKK != null && CGHKNKKJHKK.CBNANIEIDMO != 0)
				{
					if (CGHKNKKJHKK.CBNANIEIDMO == MNNJCNHEMKL.get_Item(i).ANMNDKFBGLL)
					{
						KMPHJHEDHIO = i;
						CGHKNKKJHKK.CBNANIEIDMO = 0u;
						break;
					}
					continue;
				}
				if (PELDEFFDBJP != null && PELDEFFDBJP.DJFAINDJOPE == MNNJCNHEMKL.get_Item(i).ANMNDKFBGLL)
				{
					KMPHJHEDHIO = i;
					break;
				}
				if (LBNGEGOMEMM == MNNJCNHEMKL.get_Item(i).ANMNDKFBGLL)
				{
					KMPHJHEDHIO = i;
					break;
				}
			}
		}
		CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: true);
		CMKMNMPAKDE.NDHGHLJMJKB = MNNJCNHEMKL.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		if (LBOHAHPMCJI)
		{
			CMKMNMPAKDE.CHMBEHKCGJE(KMPHJHEDHIO);
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		OIHBFLBCKLK oIHBFLBCKLK = OIAPNLFMIFI.DMLAAAJAFLL as OIHBFLBCKLK;
		LBNLMEEKMBK dMLAAAJAFLL = MNNJCNHEMKL.get_Item(JFDBEBMJNEE);
		oIHBFLBCKLK.PKBKGFGNFBL(JFDBEBMJNEE, dMLAAAJAFLL, OCGFPIIHEIM: false, GINFGBELFOH);
		if (KMPHJHEDHIO == JFDBEBMJNEE)
		{
			GINFGBELFOH(oIHBFLBCKLK);
		}
	}

	public GHFHDFMEGLC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NDJEPKAHFBG.HNHNMLLJGOI(FEBNMCNHLEL);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void MBCDFJIBIDN(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < KOIBEICHIFN.Count)
		{
			KLPCHEMNJHA kLPCHEMNJHA = KOIBEICHIFN.get_Item(JFDBEBMJNEE);
			Singleton<ELCLECKEIGP>.Instance.MIOMKGDAFMA(kLPCHEMNJHA.HGDCIDANMCL);
			PCDKKCKJPLM(kLPCHEMNJHA);
			CBOCAGBPMLL();
			ADOPFGOOCNH();
		}
	}

	private void LKOHMMFMMDH(LDLDDKKCPLH FDNGKGCIFJB, bool MLHDOIKFABN)
	{
		BAGGKFHJPBG = MLHDOIKFABN;
		if (MLHDOIKFABN)
		{
			if (FDNGKGCIFJB.LCHJEDDDPLP == 0)
			{
				EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: false);
				NECEGBGMNMF.text = FDNGKGCIFJB.NPAELKKBLIA();
				NECEGBGMNMF.color = Color.white;
				MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.JOPFAHLGKHJ);
				MBKFGBHFBAO.text = FDNGKGCIFJB.KPMPIFBHACK();
			}
			else
			{
				EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: true);
				EDHJLBNGGBG.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.LCHJEDDDPLP);
				NECEGBGMNMF.text = FDNGKGCIFJB.DHOAIKPCDIK();
				bool flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(FDNGKGCIFJB.LCHJEDDDPLP, 0L) > FDNGKGCIFJB.LJIKGLFJAPD;
				NECEGBGMNMF.color = (flag ? Color.white : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
				MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.JOPFAHLGKHJ);
				MBKFGBHFBAO.text = FDNGKGCIFJB.KPMPIFBHACK();
			}
		}
		else if (FDNGKGCIFJB.OLMPICICJNA == 0)
		{
			EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			NECEGBGMNMF.text = FDNGKGCIFJB.MDMAIPBEIOH();
			NECEGBGMNMF.color = Color.white;
			MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.OBEKMJGNOBK);
			MBKFGBHFBAO.text = FDNGKGCIFJB.OMBCFOGBHMF();
		}
		else
		{
			EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: true);
			EDHJLBNGGBG.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.OLMPICICJNA);
			NECEGBGMNMF.text = FDNGKGCIFJB.MBPJGOAIBLE();
			bool flag2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(FDNGKGCIFJB.OLMPICICJNA, 0L) > FDNGKGCIFJB.PEADMHHFIIH;
			NECEGBGMNMF.color = (flag2 ? Color.white : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
			MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.OBEKMJGNOBK);
			MBKFGBHFBAO.text = FDNGKGCIFJB.OMBCFOGBHMF();
		}
	}

	private void FEBNMCNHLEL(GameObject PJIBLJBPEAO)
	{
		if (LGNHNDGNDGN > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(LGNHNDGNDGN);
		}
	}

	private void JELKHJJEHDL(uint KMAEHLLIODO, uint LCHBIFICKIB)
	{
		BCGHBLIGELM CS_0024_003C_003E8__locals23 = new BCGHBLIGELM();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		CS_0024_003C_003E8__locals23.storeId = KMAEHLLIODO;
		CS_0024_003C_003E8__locals23.themeId = LCHBIFICKIB;
		HCLKAEMHKOC.KJKHOEOBEPE(CS_0024_003C_003E8__locals23.themeId != 0);
		if (CS_0024_003C_003E8__locals23.themeId != 0)
		{
			CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(CS_0024_003C_003E8__locals23.themeId);
			EMEGNPKPFKL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810111), dataById.FFDHEHBMLEA.EFBNCCHMFCE);
		}
		CS_0024_003C_003E8__locals23.storeData = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals23.storeId);
		if (CS_0024_003C_003E8__locals23.storeData == null || !CS_0024_003C_003E8__locals23.storeData.KGDOJPLMHGN())
		{
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: true);
			FIKFAJNENJN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool flag = CS_0024_003C_003E8__locals23.storeData.ECCLNGMKJJM != 0 && CS_0024_003C_003E8__locals23.storeData.NHNJCNKMKBO != 0;
		JNPAMFPAPFB.KJKHOEOBEPE(flag);
		if (flag)
		{
			PLBJEPNIECL.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.LHCKNFDBEMK(CS_0024_003C_003E8__locals23.storeData, KAAOJHDMIDH: true);
			});
			HNCECJCGPHD.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.LHCKNFDBEMK(CS_0024_003C_003E8__locals23.storeData, KAAOJHDMIDH: false);
			});
			LHCKNFDBEMK(CS_0024_003C_003E8__locals23.storeData, KAAOJHDMIDH: true);
		}
		else
		{
			LKOHMMFMMDH(CS_0024_003C_003E8__locals23.storeData, MLHDOIKFABN: true);
		}
		GHDMDAPFCCB.HNHNMLLJGOI((GameObject go) =>
		{
			DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals23.storeId, CS_0024_003C_003E8__locals23._003C_003E4__this.BAGGKFHJPBG ? CS_0024_003C_003E8__locals23.storeData.LCHJEDDDPLP : CS_0024_003C_003E8__locals23.storeData.OLMPICICJNA, (CS_0024_003C_003E8__locals23.themeId != 0) ? LGKMAACCKOO.LobbyFurnitureSuit : LGKMAACCKOO.LobbyFurniture);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
		});
	}

	public override void OOBMAFNFHCM(bool DADFFIFAJIG)
	{
		AHLDJHECJDA = HBJICCIFJLL;
		BMFLHKACKPI();
	}

	private void CBOCAGBPMLL()
	{
		if (PPFEMAOACNE == null)
		{
			return;
		}
		if (PPFEMAOACNE.GMOJKPOMCNN)
		{
			BDFCAFEJNNF dataById = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(PPFEMAOACNE.HGDCIDANMCL);
			MEILPKNECHC gCHJIGEGKLP = new MEILPKNECHC(new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]), new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]));
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP);
			return;
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(PPFEMAOACNE.HGDCIDANMCL);
		Transform gCHJIGEGKLP2 = kOALNCOOKKG?.HPNNKKAJCHP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP2, kOALNCOOKKG);
		if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(PPFEMAOACNE.HGDCIDANMCL, PPFEMAOACNE.GMOJKPOMCNN))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.DJDALMEOJHN(kOALNCOOKKG.GBNCDMBLKMC());
		}
	}

	public override void BNMIMODLHDJ()
	{
		IIOABMACGMK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMPHJHEDHIO = 0;
		HBJICCIFJLL = 0;
		PELDEFFDBJP = null;
		if (KOIBEICHIFN != null)
		{
			foreach (KLPCHEMNJHA item in KOIBEICHIFN)
			{
				if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item.HGDCIDANMCL, item.GMOJKPOMCNN))
				{
					Singleton<ELCLECKEIGP>.Instance.MIOMKGDAFMA(item.HGDCIDANMCL);
				}
			}
			foreach (uint item2 in HCGGPMOOEBH)
			{
				Singleton<ELCLECKEIGP>.Instance.AKOLKBGKFHM(item2);
			}
		}
		if (DIMAGDMNPDF != null)
		{
			DIMAGDMNPDF.JFPOGAGGFHP = false;
			DIMAGDMNPDF.PFFIJPJBPJM(EHFFMDCELCN: false);
			DIMAGDMNPDF = null;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LGDHPDCJOEI();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		FIKFAJNENJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStore");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		JNPAMFPAPFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSwitch");
		PLBJEPNIECL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Money");
		OHNPNPGEJAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum1");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		OFHLAAHNBDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum2");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		EDHJLBNGGBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon_Now");
		NECEGBGMNMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNowNum");
		MBKFGBHFBAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeNum");
		HLHIDGAOMKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExchange");
		NDJEPKAHFBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnActivity");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		FHMKJFDLDBP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTapList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		EMEGNPKPFKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyTheme");
		PLANLEMDGMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreen");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		HKFLKOGAOMD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCreate");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		EAOPPNEGODN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon1");
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		OIHBFLBCKLK iMBDBDFDNLH = new OIHBFLBCKLK(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private bool HBCPEPKHPBD(RectTransform DKLAFDIEJHH, Camera NBKOHMKKJII)
	{
		Vector3[] array = new Vector3[4];
		DKLAFDIEJHH.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(NBKOHMKKJII, array[i]);
			if (!RectTransformUtility.RectangleContainsScreenPoint(DDKJEHBNIIB, screenPoint, NBKOHMKKJII))
			{
				return false;
			}
		}
		return true;
	}

	public override void DCBHBOOGEOM()
	{
		base.DCBHBOOGEOM();
		GLJGNBHOECC gLJGNBHOECC = GMMPPHLJNMG(AJNABBFMNGF);
		if (gLJGNBHOECC == GLJGNBHOECC.HaveGot || gLJGNBHOECC == GLJGNBHOECC.NewGot)
		{
			GINFGBELFOH(PELDEFFDBJP);
		}
		if (NLAIIEPMNNH != null && !NLAIIEPMNNH.JBJEMMJENDC)
		{
			AHLDJHECJDA = HBJICCIFJLL;
			FHMKJFDLDBP.OOBMAFNFHCM();
		}
	}

	private void FKHCAEOLGDE(uint ANMNDKFBGLL)
	{
		GLJGNBHOECC gLJGNBHOECC = GMMPPHLJNMG(ANMNDKFBGLL);
		GNMDEMAPHGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		HLHIDGAOMKO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		NDJEPKAHFBG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		FIKFAJNENJN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (gLJGNBHOECC == GLJGNBHOECC.Locked)
		{
			if (PPFEMAOACNE.GMOJKPOMCNN)
			{
				HALIBMEIGFH dataById = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(ANMNDKFBGLL);
				if (dataById != null && dataById.CBNANIEIDMO.Count > 0)
				{
					ANMNDKFBGLL = dataById.CBNANIEIDMO[0];
				}
			}
			CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL, ignoreEmpty: true);
			if (dataById2 == null)
			{
				return;
			}
			uint lCHBIFICKIB = 0u;
			uint num = dataById2.BBHADLCJJBB;
			if (dataById2.EJAINCBCOHJ != 0)
			{
				num = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById2.EJAINCBCOHJ)?.BBHADLCJJBB ?? 0;
				lCHBIFICKIB = dataById2.EJAINCBCOHJ;
			}
			else if (dataById2.EJAINCBCOHJ == 0 && dataById2.EBGDFPKGDBA != 0)
			{
				uint num2 = 0u;
				HALIBMEIGFH dataById3 = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(dataById2.EBGDFPKGDBA);
				if (dataById3 != null && dataById3.CBNANIEIDMO.Count > 1)
				{
					foreach (uint item in dataById3.CBNANIEIDMO)
					{
						CONDFODNIPL dataById4 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item);
						if (dataById4.EJAINCBCOHJ != 0)
						{
							num2 = dataById4.EJAINCBCOHJ;
							break;
						}
					}
				}
				if (num2 != 0)
				{
					num = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(num2)?.BBHADLCJJBB ?? 0;
					lCHBIFICKIB = num2;
				}
			}
			if (num != 0)
			{
				FIKFAJNENJN.KJKHOEOBEPE(JLDANEKNAAH: true);
				JELKHJJEHDL(num, lCHBIFICKIB);
			}
			else
			{
				List<uint> list = Singleton<EEDEOLNDCFF>.Instance.IHIKBMAALDO(dataById2.HFECNFHCGGM);
				if (list.Count > 0)
				{
					NDJEPKAHFBG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					LGNHNDGNDGN = (int)list.get_Item(0);
				}
				else
				{
					NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
		if (gLJGNBHOECC == GLJGNBHOECC.HaveGot || gLJGNBHOECC == GLJGNBHOECC.NewGot)
		{
			FGCCJCKFPNN();
		}
	}

	private void BECNPANMANE(KLPCHEMNJHA PGLMLJODELL)
	{
		if (PGLMLJODELL == null)
		{
			return;
		}
		if (PGLMLJODELL.GMOJKPOMCNN)
		{
			foreach (LEHLFIHMDPK item in PGLMLJODELL.IJAGNJHKLFA)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(HHEPPGBKIHC, item.HGDCIDANMCL);
			}
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(HHEPPGBKIHC, PGLMLJODELL.HGDCIDANMCL);
	}

	private void PNDMIEJPIJO(PCNPPKINBJC OIAPNLFMIFI)
	{
		if (DIMAGDMNPDF != null)
		{
			DIMAGDMNPDF.JFPOGAGGFHP = false;
			DIMAGDMNPDF.PFFIJPJBPJM(EHFFMDCELCN: false);
			DIMAGDMNPDF = null;
		}
		if (NLAIIEPMNNH != null)
		{
			NLAIIEPMNNH.GHFBIPNAGJM(LIGNLLAANKI: true);
		}
		NLAIIEPMNNH = OIAPNLFMIFI;
		NLAIIEPMNNH.GHFBIPNAGJM(LIGNLLAANKI: false);
		NLAIIEPMNNH.LIECKMJFODD(KNFEIEGADEF: false);
		NLAIIEPMNNH.BCEGMOMEHNC(OAONPMIMEJA: false);
		HBJICCIFJLL = OIAPNLFMIFI.COACHGFPJNP;
		PELDEFFDBJP = null;
		KLPCHEMNJHA kLPCHEMNJHA = KOIBEICHIFN.get_Item(OIAPNLFMIFI.COACHGFPJNP);
		if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(kLPCHEMNJHA.HGDCIDANMCL, kLPCHEMNJHA.GMOJKPOMCNN))
		{
			MBCDFJIBIDN(OIAPNLFMIFI.COACHGFPJNP);
		}
		else
		{
			PKEFJJHIBIB(kLPCHEMNJHA);
		}
	}

	public GLJGNBHOECC GMMPPHLJNMG(uint ANMNDKFBGLL)
	{
		if (LBNGEGOMEMM == ANMNDKFBGLL)
		{
			return GLJGNBHOECC.Current;
		}
		if (ANMNDKFBGLL == 0)
		{
			return GLJGNBHOECC.HaveGot;
		}
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL, ignoreEmpty: true);
		if (dataById != null)
		{
			if (dataById.HFECNFHCGGM != 0)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L) <= 0)
				{
					return GLJGNBHOECC.Locked;
				}
			}
			else if (dataById.EBGDFPKGDBA != 0)
			{
				IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.EBGDFPKGDBA);
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.HFECNFHCGGM, 0L) <= 0)
				{
					return GLJGNBHOECC.Locked;
				}
			}
			if (!Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(ANMNDKFBGLL))
			{
				return GLJGNBHOECC.HaveGot;
			}
			return GLJGNBHOECC.NewGot;
		}
		IHDMGCPOKLN dataById3 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(ANMNDKFBGLL);
		if (dataById3 != null)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.HFECNFHCGGM, 0L) <= 0)
			{
				return GLJGNBHOECC.Locked;
			}
			if (!Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(ANMNDKFBGLL))
			{
				return GLJGNBHOECC.HaveGot;
			}
			return GLJGNBHOECC.NewGot;
		}
		return GLJGNBHOECC.None;
	}

	[CompilerGenerated]
	private void CMIBGONGLBO()
	{
		ADOPFGOOCNH();
	}

	private void BMFLHKACKPI()
	{
		FHMKJFDLDBP.NDHGHLJMJKB = KOIBEICHIFN.Count;
		FHMKJFDLDBP.CHMBEHKCGJE(AHLDJHECJDA);
		FHMKJFDLDBP.OOBMAFNFHCM();
	}

	private void GINFGBELFOH(OIHBFLBCKLK OIAPNLFMIFI)
	{
		bool flag = OIAPNLFMIFI.JPCDKDEOKMG.CLOGBPAPLBC != GLJGNBHOECC.Locked;
		if (PELDEFFDBJP != null)
		{
			PELDEFFDBJP.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		PELDEFFDBJP = OIAPNLFMIFI;
		PELDEFFDBJP.NKKEJDKGIKJ(GFDABLKFBKG: true);
		PELDEFFDBJP.LDKMJFKNNHG(OAONPMIMEJA: false);
		KMPHJHEDHIO = OIAPNLFMIFI.COACHGFPJNP;
		if (flag)
		{
			if (APIHIKNCIOA != null)
			{
				APIHIKNCIOA.KHIIEJHFING(CNNFNHEDIBM: false);
			}
			PELDEFFDBJP.KHIIEJHFING(CNNFNHEDIBM: true);
		}
		AJNABBFMNGF = OIAPNLFMIFI.DJFAINDJOPE;
		FKHCAEOLGDE(AJNABBFMNGF);
		if (flag)
		{
			APIHIKNCIOA = OIAPNLFMIFI;
			if (OIAPNLFMIFI.DJFAINDJOPE != 0)
			{
				Singleton<ELCLECKEIGP>.Instance.AKOLKBGKFHM(OIAPNLFMIFI.DJFAINDJOPE);
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HGHLFDPBKGO(PPFEMAOACNE, OIAPNLFMIFI.DJFAINDJOPE);
	}

	private void LHCKNFDBEMK(LDLDDKKCPLH FDNGKGCIFJB, bool KAAOJHDMIDH)
	{
		LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.LCHJEDDDPLP);
		OFHLAAHNBDO.text = FDNGKGCIFJB.DHOAIKPCDIK();
		OFHLAAHNBDO.color = (FDNGKGCIFJB.JOPFAHLGKHJ ? BJELBPNBMGF.JPDCCPKBBJJ("ffce9f") : Color.white);
		CMKLGAFEKJI.KJKHOEOBEPE(FDNGKGCIFJB.OLMPICICJNA != 0);
		if (FDNGKGCIFJB.OLMPICICJNA != 0)
		{
			EAOPPNEGODN.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.OLMPICICJNA);
			OHNPNPGEJAH.text = FDNGKGCIFJB.MBPJGOAIBLE();
		}
		else
		{
			OHNPNPGEJAH.text = FDNGKGCIFJB.MDMAIPBEIOH();
		}
		OHNPNPGEJAH.color = (FDNGKGCIFJB.OBEKMJGNOBK ? BJELBPNBMGF.JPDCCPKBBJJ("ffce9f") : Color.white);
		PLBJEPNIECL.interactable = !KAAOJHDMIDH;
		HNCECJCGPHD.interactable = KAAOJHDMIDH;
		LKOHMMFMMDH(FDNGKGCIFJB, !KAAOJHDMIDH);
	}

	private void KHBIMBMPNKA()
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(HHEPPGBKIHC);
		KOIBEICHIFN.Clear();
		DDGIPDFHABD dataById2 = LKPKEOCIFAI.CBHJHEKFNHA.GetDataById(dataById.EIOGAFCGGAF, ignoreEmpty: true);
		if (dataById2 != null)
		{
			foreach (uint item in dataById2.KNBIGFFGJJF)
			{
				BDFCAFEJNNF dataById3 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(item);
				if (dataById3.DPFBBPLKOGF != 1)
				{
					continue;
				}
				KLPCHEMNJHA kLPCHEMNJHA = new KLPCHEMNJHA();
				kLPCHEMNJHA.GMOJKPOMCNN = true;
				kLPCHEMNJHA.HGDCIDANMCL = item;
				List<LEHLFIHMDPK> list = new List<LEHLFIHMDPK>();
				foreach (uint item2 in dataById3.ONFNKGIOIAH)
				{
					list.Add(LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item2));
				}
				kLPCHEMNJHA.IJAGNJHKLFA = list;
				KOIBEICHIFN.Add(kLPCHEMNJHA);
			}
		}
		List<KLPCHEMNJHA> list2 = new List<KLPCHEMNJHA>();
		foreach (uint item3 in LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.EIOGAFCGGAF).HGDCIDANMCL)
		{
			LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item3);
			if (dataById4 != null && dataById4.LAFAKKGLMGN != 0 && dataById4.LDIKDAKCOIA == 1)
			{
				KLPCHEMNJHA kLPCHEMNJHA2 = new KLPCHEMNJHA();
				kLPCHEMNJHA2.GMOJKPOMCNN = false;
				kLPCHEMNJHA2.HGDCIDANMCL = item3;
				kLPCHEMNJHA2.JBLCPIOIMNC = dataById4;
				list2.Add(kLPCHEMNJHA2);
			}
		}
		list2.Sort((KLPCHEMNJHA a, KLPCHEMNJHA b) =>
		{
			if (a.JBLCPIOIMNC.PHBHEOMDJAE != b.JBLCPIOIMNC.PHBHEOMDJAE)
			{
				if (a.JBLCPIOIMNC.PHBHEOMDJAE >= b.JBLCPIOIMNC.PHBHEOMDJAE)
				{
					return 1;
				}
				return -1;
			}
			return (a.JBLCPIOIMNC.ONFNKGIOIAH >= b.JBLCPIOIMNC.ONFNKGIOIAH) ? 1 : (-1);
		});
		KOIBEICHIFN.AddRange(list2);
		foreach (KLPCHEMNJHA item4 in KOIBEICHIFN)
		{
			if (item4.GMOJKPOMCNN)
			{
				HJCNDGDHBAI dataById5 = LKPKEOCIFAI.EKFNAGCJBPL.GetDataById(item4.HGDCIDANMCL);
				if (dataById5 == null)
				{
					continue;
				}
				foreach (uint item5 in dataById5.PDMKPKOJOFD)
				{
					IHDMGCPOKLN dataById6 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item5);
					if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById6.HFECNFHCGGM, 0L) > 0 && Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(item5) && !HCGGPMOOEBH.Contains(item5))
					{
						HCGGPMOOEBH.Add(item5);
					}
				}
				continue;
			}
			NCKCOELMFJL dataById7 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(item4.JBLCPIOIMNC.LEJCBAAFINL, ignoreEmpty: true);
			if (dataById7 == null)
			{
				continue;
			}
			foreach (uint item6 in dataById7.CBNANIEIDMO)
			{
				CONDFODNIPL dataById8 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item6);
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById8.HFECNFHCGGM, 0L) > 0 && Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(item6) && !HCGGPMOOEBH.Contains(item6))
				{
					HCGGPMOOEBH.Add(item6);
				}
			}
		}
	}
}
