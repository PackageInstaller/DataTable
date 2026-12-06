using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LMPJLICDLDP : OJPIABCICAG
{
	private IBLDPOHLPNP JHGELDHFMEC;

	private ComScreenItemV2 IOMGEEBEKMG;

	private Action<Transform> FAPALAOFOPF;

	private uint ILCNAOPILBJ;

	private bool KCGAMAGILMP;

	private uint HBOENMIAGPO;

	private List<uint> ONJDMNBACNB = new List<uint>();

	private List<IHLIMPKMAMA> JEAAKGBNJFB = new List<IHLIMPKMAMA>();

	private bool KBOICMHAELD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Button JAILEGEKDNG;

	private Button CDEPHLPOLII;

	private ScrollListChild FIHGNKICEGC;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController FHMKJFDLDBP;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform ABDALNLHEPI;

	private RectTransform MKCMNILBLIG;

	private Text ALECGJNLLNK;

	private RectTransform DMJCCIDEPAN;

	public IBLDPOHLPNP OAJFEEJEEPH => JHGELDHFMEC;

	public RectTransform NMABAIJHEKO => MKCMNILBLIG;

	private void NOFLGEBJFEJ()
	{
		if (IOMGEEBEKMG != null && IOMGEEBEKMG.FNOOFEDENDP() is List<IHLIMPKMAMA> list)
		{
			if (ILCNAOPILBJ != 1)
			{
				for (int num = list.Count - 1; num >= 0; num--)
				{
					IHLIMPKMAMA iHLIMPKMAMA = list.get_Item(num);
					if (ILCNAOPILBJ != iHLIMPKMAMA.IGODHGLMPKI)
					{
						list.RemoveAt(num);
					}
				}
			}
			JEAAKGBNJFB = list;
		}
		IOMGEEBEKMG.HJGEEPHJFBJ();
		ABDALNLHEPI.KJKHOEOBEPE(JEAAKGBNJFB.Count == 0);
		CMKMNMPAKDE.OOBMAFNFHCM();
		CMKMNMPAKDE.FHFAPLPACHG(JEAAKGBNJFB.Count);
		CMKMNMPAKDE.HCGEOCMKBIB();
	}

	public void MHEEICBDOEE()
	{
	}

	private bool MEOPDJIJFPA(uint HNDJFLMBJMI)
	{
		return LKPKEOCIFAI.JLILODKNCMD.GetDataById(HNDJFLMBJMI, ignoreEmpty: true) != null;
	}

	public LMPJLICDLDP(Transform IIHMKDNGOAA, uint IOFIAEPHKGL, Action<Transform> GKBBHMFOLNH)
	{
		KCGAMAGILMP = IOFIAEPHKGL == 1;
		HBOENMIAGPO = IOFIAEPHKGL;
		FAPALAOFOPF = GKBBHMFOLNH;
		CABFAEFNFJI(IIHMKDNGOAA);
		DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		IGKGMJHFDMJ();
	}

	private bool CGMCDPCJMMI(uint HNDJFLMBJMI)
	{
		if (LKPKEOCIFAI.JLILODKNCMD.GetDataById(HNDJFLMBJMI, ignoreEmpty: true) != null)
		{
			if (HNDJFLMBJMI == 1)
			{
				return true;
			}
			OLNHKKBPACK dataById = LKPKEOCIFAI.ICFKGNNFGOI.GetDataById(HNDJFLMBJMI);
			if (dataById != null)
			{
				foreach (uint item in dataById.BHKLIAFGFBL)
				{
					IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item);
					if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.CICBJAGANKJ, 0L) > 0)
					{
						return true;
					}
				}
			}
			return false;
		}
		CHMLBMPKIFC dataById3 = LKPKEOCIFAI.COGEOKLKCHD.GetDataById(HNDJFLMBJMI);
		if (dataById3 != null)
		{
			return Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(dataById3.AKJFLNJEBCF) != null;
		}
		return false;
	}

	private void FEGOPGPPFAP(LoopGridViewItem OIAPNLFMIFI)
	{
		EHGCFCAFKJG iMBDBDFDNLH = new EHGCFCAFKJG(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OPHIDPEHBNI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < ONJDMNBACNB.Count && OIAPNLFMIFI.DMLAAAJAFLL is EHGCFCAFKJG eHGCFCAFKJG)
		{
			uint kLMEBCMCADN = ONJDMNBACNB.get_Item(JFDBEBMJNEE);
			eHGCFCAFKJG.KJFKOMLDANH(kLMEBCMCADN, FONHLCPLMOI);
			eHGCFCAFKJG.OnSelect(ILCNAOPILBJ == eHGCFCAFKJG.BJHIGAPDGBP);
			if (ILCNAOPILBJ == eHGCFCAFKJG.BJHIGAPDGBP && !KBOICMHAELD)
			{
				KBOICMHAELD = true;
				FONHLCPLMOI(eHGCFCAFKJG);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private int LOHBKMJGNIP(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == 0 && FMDHHEJLPML != 0)
		{
			return -1;
		}
		if (FMDHHEJLPML == 0 && ACCGGGPIHAM != 0)
		{
			return 1;
		}
		bool flag = CGMCDPCJMMI(ACCGGGPIHAM);
		bool flag2 = CGMCDPCJMMI(FMDHHEJLPML);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		bool flag3 = MEOPDJIJFPA(ACCGGGPIHAM);
		bool flag4 = MEOPDJIJFPA(FMDHHEJLPML);
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		if (flag3)
		{
			NKGECKMOJDA dataById = LKPKEOCIFAI.JLILODKNCMD.GetDataById(ACCGGGPIHAM);
			NKGECKMOJDA dataById2 = LKPKEOCIFAI.JLILODKNCMD.GetDataById(FMDHHEJLPML);
			return dataById.HDLBLNMJEIF.CompareTo(dataById2.HDLBLNMJEIF);
		}
		return ACCGGGPIHAM.CompareTo(FMDHHEJLPML);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		JAILEGEKDNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointLeft");
		CDEPHLPOLII = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointRight");
		FIHGNKICEGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSticker");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		FHMKJFDLDBP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTapList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		MKCMNILBLIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyTouchPad");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
	}

	public void IIOOPLIACDJ(int APPEABGJMOM)
	{
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(HBOENMIAGPO);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(801835), APPEABGJMOM, dataById.NDFDOOJLPEO);
		DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void OCGBNEPLMLC()
	{
		OOBMAFNFHCM();
	}

	private void OMFLBACCBKL()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = HMENCPFCJGE;
		FHMKJFDLDBP.FNDPOPNPFMI = FEGOPGPPFAP;
		CMKMNMPAKDE.PLPAJEHLGFB = ELKHBBJLGLJ;
		FHMKJFDLDBP.PLPAJEHLGFB = OPHIDPEHBNI;
		if (ONJDMNBACNB.Count > 0)
		{
			ILCNAOPILBJ = ONJDMNBACNB.First();
		}
		ABDALNLHEPI.KJKHOEOBEPE(JEAAKGBNJFB.Count > 0);
		FHMKJFDLDBP.FHFAPLPACHG(ONJDMNBACNB.Count);
		FHMKJFDLDBP.OOBMAFNFHCM();
	}

	private void ELKHBBJLGLJ(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < JEAAKGBNJFB.Count && OIAPNLFMIFI.DMLAAAJAFLL is GKNPBPFNBKO gKNPBPFNBKO)
		{
			IHLIMPKMAMA nKMIPLNKFGC = JEAAKGBNJFB.get_Item(JFDBEBMJNEE);
			gKNPBPFNBKO.LPGHBBNLIFA(nKMIPLNKFGC, KCGAMAGILMP);
			FAPALAOFOPF?.Invoke(gKNPBPFNBKO.IIOABMACGMK);
		}
	}

	private void FONHLCPLMOI(EHGCFCAFKJG OIAPNLFMIFI)
	{
		JEAAKGBNJFB.Clear();
		JHGELDHFMEC.AMCIGPCBILG();
		foreach (IHLIMPKMAMA item in Singleton<EFGLCGLPMEC>.Instance.APBDMANCHPH())
		{
			if (item.IGODHGLMPKI == OIAPNLFMIFI.BJHIGAPDGBP && item.JDEPGPMNDLF.Contains(HBOENMIAGPO) && (item.PAPJDGEPNMB != 3 || item.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.CICBJAGANKJ, 0L) > 0))
			{
				JEAAKGBNJFB.Add(item);
			}
		}
		ILCNAOPILBJ = OIAPNLFMIFI.BJHIGAPDGBP;
		IOMGEEBEKMG.ELJBEGGFCNM(JEAAKGBNJFB);
		NOFLGEBJFEJ();
		foreach (LoopGridViewItem item2 in FHMKJFDLDBP.MPMPDFCPKKC())
		{
			((EHGCFCAFKJG)item2.DMLAAAJAFLL).OnSelect(GFDABLKFBKG: false);
		}
		OIAPNLFMIFI.OnSelect(GFDABLKFBKG: true);
	}

	private void ABPEDDEIKNC()
	{
		if (KCGAMAGILMP)
		{
			IOMGEEBEKMG = Singleton<NNHAJKKJGGJ>.Instance.LGNAPBIEEAE(EIOLKJPFNDD.gameObject, JEAAKGBNJFB, NOFLGEBJFEJ);
		}
		else
		{
			IOMGEEBEKMG = Singleton<NNHAJKKJGGJ>.Instance.CONLMGBFCPB(EIOLKJPFNDD.gameObject, JEAAKGBNJFB, NOFLGEBJFEJ);
		}
		IOMGEEBEKMG.IsMultipleChoice = false;
	}

	public void OOBMAFNFHCM()
	{
		CMKMNMPAKDE.OOBMAFNFHCM();
		FHMKJFDLDBP.OOBMAFNFHCM();
	}

	private void HMENCPFCJGE(LoopGridViewItem OIAPNLFMIFI)
	{
		GKNPBPFNBKO iMBDBDFDNLH = new GKNPBPFNBKO(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void KNBAMPKCMNK()
	{
		ONJDMNBACNB.Clear();
		foreach (uint item in LKPKEOCIFAI.HEMOPJIPKOD.GetDataById(2L).BJHIGAPDGBP)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.ChatEmojiGroup))
			{
				ONJDMNBACNB.Add(item);
			}
		}
		LKPKEOCIFAI.JLILODKNCMD.ForcePreLoadAll();
		foreach (NKGECKMOJDA item2 in LKPKEOCIFAI.JLILODKNCMD.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item2.IGODHGLMPKI, HOMJKCMHFCE.AMIMOHLAOML.ChatEmojiGroup))
			{
				ONJDMNBACNB.Add(item2.IGODHGLMPKI);
			}
		}
		ONJDMNBACNB.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
		{
			if (ACCGGGPIHAM == 0 && FMDHHEJLPML != 0)
			{
				return -1;
			}
			if (FMDHHEJLPML == 0 && ACCGGGPIHAM != 0)
			{
				return 1;
			}
			bool flag = CGMCDPCJMMI(ACCGGGPIHAM);
			bool flag2 = CGMCDPCJMMI(FMDHHEJLPML);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			bool flag3 = MEOPDJIJFPA(ACCGGGPIHAM);
			bool flag4 = MEOPDJIJFPA(FMDHHEJLPML);
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return 1;
				}
				return -1;
			}
			if (flag3)
			{
				NKGECKMOJDA dataById = LKPKEOCIFAI.JLILODKNCMD.GetDataById(ACCGGGPIHAM);
				NKGECKMOJDA dataById2 = LKPKEOCIFAI.JLILODKNCMD.GetDataById(FMDHHEJLPML);
				return dataById.HDLBLNMJEIF.CompareTo(dataById2.HDLBLNMJEIF);
			}
			return ACCGGGPIHAM.CompareTo(FMDHHEJLPML);
		});
	}

	public void IGKGMJHFDMJ()
	{
		FIHGNKICEGC.PNIJEOPHBEE();
		KNBAMPKCMNK();
		JHGELDHFMEC = new IBLDPOHLPNP(FIHGNKICEGC.JBJILGPFMHJ());
		ABPEDDEIKNC();
		OMFLBACCBKL();
	}
}
