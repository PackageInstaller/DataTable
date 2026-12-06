using System;
using System.Collections.Generic;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBPOLOJBOGG : KBAJCNAFAIA
{
	private CCCLAPKGJFN LODHFFKAFCM;

	private List<EHONBEPNAOA> KEBNBPGJFMJ = new List<EHONBEPNAOA>();

	private List<GameObject> CBKHCGFFOEG = new List<GameObject>();

	private Action<EOICOPLMKAL, MFGDPCEMNDN> JLHMFOOHNEE;

	private List<POBHCIGBHML> MIHCLADIFCJ = new List<POBHCIGBHML>();

	private List<uint> MJHAJKHCHAH = new List<uint>();

	private DBAOLJCDGPE KIFPDPMGEFC;

	private List<KDDAAFEOACL> IECDBCLNHNE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Text IMGCMLJFCKD;

	private ScrollListChild APDELJLGFOP;

	private RectTransform OBOEPKHJEBJ;

	private GFButton LALOIPJEIPO;

	private GFButton HILCJOFGADC;

	private GFButton MBPBAMFONFO;

	private Text KPMLNHOGNHN;

	private Image HLIJHFLOHDE;

	private Text AAMLPFIGDLN;

	private Text DCLHIBHKHKB;

	private Text ACGJGHKOCBF;

	private Image FOBCCEGPHCE;

	private ScrollListChild IHJDAIBONNI;

	private Button DLGIJCBELIG;

	private Image DDJOJFIFGHB;

	private Image FBAJLIBBGID;

	private Image FOILCMHJDIP;

	private void PFOBCKJMDPN(EOICOPLMKAL AHIMLLJCLLP, MFGDPCEMNDN OIAPNLFMIFI)
	{
		JLHMFOOHNEE?.Invoke(AHIMLLJCLLP, OIAPNLFMIFI);
	}

	private void FKHCBDKFMDG(GameObject PJIBLJBPEAO)
	{
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected I4, but got Obj
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
		{
			/*Error near IL_000c: Unknown opcode: 0xE2*/;
		}
		MOHDKPICDFM mOHDKPICDFM = (MOHDKPICDFM)/*Error near IL_0059: Stack underflow*/;
		if ((int)/*Error near IL_005c: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_005a: Stack underflow*/))
		{
			_ = /*Error near IL_005d: Stack underflow*/- /*Error near IL_005d: Stack underflow*/;
			switch ((int)this)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			case 6:
				/*Error: Invalid branch target*/;
			case 7:
				/*Error: Invalid branch target*/;
			case 8:
				/*Error: Invalid branch target*/;
			case 9:
				/*Error: Invalid branch target*/;
			case 10:
				/*Error: Invalid branch target*/;
			case 11:
				/*Error: Invalid branch target*/;
			case 12:
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0096: Stack underflow*/ <= /*Error near IL_0096: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 1;
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IMGCMLJFCKD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Efficiency");
		APDELJLGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_List");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		LALOIPJEIPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SupprotItem");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		MBPBAMFONFO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Punish");
		KPMLNHOGNHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportNum");
		HLIJHFLOHDE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PunishIcon");
		AAMLPFIGDLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PunishNum");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ACGJGHKOCBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProNum");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		IHJDAIBONNI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Element");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Details");
		DDJOJFIFGHB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelIcon");
		FBAJLIBBGID = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Support");
		FOILCMHJDIP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rate");
	}

	private void NFHBCDGDBPG(GameObject PJIBLJBPEAO)
	{
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(KIFPDPMGEFC.HNBCJLFBJJB);
		HHJMIOFNAOC dataById2 = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.AKLDKDNDKIP);
		HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.AKLDKDNDKIP);
		int num = (int)HOMJKCMHFCE.NOILIBKKKNN(dataById2.CJMNKOPNMGO)[0];
		KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(num, FHJLLIHHFIA: true);
		if (kIGIFPPMDJM != null)
		{
			Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE(num, (int)(dataById3.BDJMJJMOJBK + kIGIFPPMDJM.DNODFMAFGGN), (int)dataById3.IHCHOJFOAAJ);
			return;
		}
		MODJOHAABAE dataById4 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(num);
		if (dataById4 != null)
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)dataById4.IHCHOJFOAAJ, (int)(dataById3.BDJMJJMOJBK + dataById4.DNODFMAFGGN));
		}
	}

	private void BKAOENDIDNE(GameObject PJIBLJBPEAO)
	{
		for (int i = 0; i < LODHFFKAFCM.NFPLENHMGFK; i++)
		{
			if (KEBNBPGJFMJ.get_Item(i) != null && KEBNBPGJFMJ.get_Item(i).KDDAAFEOACL != null)
			{
				PFOBCKJMDPN(KEBNBPGJFMJ.get_Item(i).KDDAAFEOACL.HFFBNOLPGEK, KEBNBPGJFMJ.get_Item(i));
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PHAKHBOKHOF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.KBFJJEPNPOD.GHGOADKJMFJ, 0L) <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390266));
		}
		else
		{
			if (!Singleton<DJPFBGFCPHG>.Instance.ADBIIOIKDNO())
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < IECDBCLNHNE.Count; i++)
			{
				if (IECDBCLNHNE.get_Item(i) != null)
				{
					num++;
				}
			}
			if (num <= 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(108106));
				return;
			}
			uint hNBCJLFBJJB = KIFPDPMGEFC.HNBCJLFBJJB;
			AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(hNBCJLFBJJB);
			if (LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.AKLDKDNDKIP) == null)
			{
				return;
			}
			StageOther stageOther = new StageOther();
			stageOther.GuildwarBossrush = new IGONAOMGKDB();
			stageOther.GuildwarBossrush.LMCKFHOGJDO = Singleton<DJPFBGFCPHG>.Instance.EINIAHKENKF;
			stageOther.GuildwarBossrush.EBMDNLECIFP = KIFPDPMGEFC.HNBCJLFBJJB;
			stageOther.GuildwarBossrush.BOFNDDFNGMD = LODHFFKAFCM.GMAAJDPGHCK();
			DJPFBGFCPHG.GLFENGBPAEA gLFENGBPAEA = Singleton<DJPFBGFCPHG>.Instance.AJBJKDJKELC(DJPFBGFCPHG.EILEBCMJJEJ.InvestigationPoints, dataById.IHCHOJFOAAJ);
			stageOther.GuildwarBossrush.PHMIPFILKJD.Add(1u, new IGONAOMGKDB.GCLEBMIDKGK.FIIGHOJLJII
			{
				KOHENAGFNJB = gLFENGBPAEA.KOHENAGFNJB,
				DPGBJOENADJ = gLFENGBPAEA.DPGBJOENADJ
			});
			for (int j = 0; j < IECDBCLNHNE.Count; j++)
			{
				KDDAAFEOACL kDDAAFEOACL = IECDBCLNHNE.get_Item(j);
				if (kDDAAFEOACL != null)
				{
					stageOther.GuildwarBossrush.GGOACJOHDGJ.Add(kDDAAFEOACL.BJHIGAPDGBP);
				}
			}
			if (stageOther.GuildwarBossrush.GGOACJOHDGJ.Count != GMDHDIBKINA.MCDAKDBJJPP)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108109), ""), MessageBox.MNHIMMPCGOE.eNone, stageOther, GOBDKKBNDJM);
			}
			else
			{
				GOBDKKBNDJM(stageOther);
			}
		}
	}

	public bool LODKEAKEJKN(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		for (int i = 0; i < MJHAJKHCHAH.Count; i++)
		{
			if (dataById.FKBBDBJJMAE.Contains(MJHAJKHCHAH.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void MHEEICBDOEE()
	{
	}

	public void IPPHGLHMOEI(DBAOLJCDGPE KDPDMPJNIKP)
	{
		if (KDPDMPJNIKP == null)
		{
			return;
		}
		MJHAJKHCHAH.Clear();
		KIFPDPMGEFC = KDPDMPJNIKP;
		uint hNBCJLFBJJB = KDPDMPJNIKP.HNBCJLFBJJB;
		uint num = Singleton<DJPFBGFCPHG>.Instance.POLLIOIBDEG(hNBCJLFBJJB);
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(hNBCJLFBJJB);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		uint num2 = Singleton<DJPFBGFCPHG>.Instance.JPPMBPFKNNH(num, dataById.NNOIDBNBAEH);
		INCHONNIDCI dataById2 = LKPKEOCIFAI.KJICDPDCKND.GetDataById(num2);
		FOILCMHJDIP.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById2.HJANMMINPGN);
		uint num3 = Singleton<DJPFBGFCPHG>.Instance.CGMDOALAOID(dataById.NNOIDBNBAEH);
		if (num > num3)
		{
			ACGJGHKOCBF.text = num.ToString();
		}
		else
		{
			ACGJGHKOCBF.text = $"{num}/{dataById2.PLBJLNMMDCI}";
		}
		FOBCCEGPHCE.sprite = APCFNMEIDEM.DPCGOJHNAOL(dataById.KLPGHIAFNLC);
		new PIIEKBFAJFM(IHJDAIBONNI.GHHMGPGKEBD()).PKBKGFGNFBL(dataById.FEEFMPNHIOM);
		for (int i = 0; i < dataById.OCHPJOOGPJG.Count; i++)
		{
			if (i >= MIHCLADIFCJ.Count)
			{
				POBHCIGBHML item = new POBHCIGBHML(FAALMOIFKAC.GHHMGPGKEBD());
				MIHCLADIFCJ.Add(item);
			}
			MIHCLADIFCJ.get_Item(i).PKBKGFGNFBL(i, dataById.OCHPJOOGPJG[i]);
			ANADPOOBMNK dataById3 = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(dataById.OCHPJOOGPJG[i]);
			if (dataById3 != null)
			{
				MJHAJKHCHAH.AddRange(dataById3.HNFPIKGOGBC);
			}
		}
		HLIJHFLOHDE.sprite = APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.KBFJJEPNPOD.GHGOADKJMFJ);
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.KBFJJEPNPOD.GHGOADKJMFJ, 0L) > 0)
		{
			AAMLPFIGDLN.color = new Color(1f, 1f, 1f, 1f);
		}
		else
		{
			AAMLPFIGDLN.color = new Color(1f, 0f, 0f, 1f);
		}
		AAMLPFIGDLN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(351226), 1);
		uint num4 = 0u;
		for (int j = 0; j < Singleton<DJPFBGFCPHG>.Instance.PDCPMLDAHLM.Count; j++)
		{
			num4 += Singleton<DJPFBGFCPHG>.Instance.PDCPMLDAHLM[j].JNOOCBHKNPD;
		}
		KPMLNHOGNHN.text = num4.ToString();
	}

	private void GOBDKKBNDJM(object BLBAOLKJKLI)
	{
		StageOther fAGMGGJEEDO = BLBAOLKJKLI as StageOther;
		uint hNBCJLFBJJB = KIFPDPMGEFC.HNBCJLFBJJB;
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(hNBCJLFBJJB);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.AKLDKDNDKIP);
		Singleton<FBMILMFLJFI>.Instance.EGGFLAJIGLM(dataById2, null, GOLHHIBEAII: false, fAGMGGJEEDO);
	}

	public void KNJIBLECEHO(Action<EOICOPLMKAL, MFGDPCEMNDN> EEEHEFOFAMO)
	{
		JLHMFOOHNEE = EEEHEFOFAMO;
	}

	public HBPOLOJBOGG(Transform IIHMKDNGOAA, CCCLAPKGJFN NFNJMCIOLPK)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LODHFFKAFCM = NFNJMCIOLPK;
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = BKAOENDIDNE;
		MHCKECCEIAH.DCCGIKDBLPO(LALOIPJEIPO).onClick = FKHCBDKFMDG;
		MHCKECCEIAH.DCCGIKDBLPO(MBPBAMFONFO).onClick = PHAKHBOKHOF;
		MHCKECCEIAH.DCCGIKDBLPO(DLGIJCBELIG).onClick = NFHBCDGDBPG;
		for (int i = 0; i < LODHFFKAFCM.NFPLENHMGFK; i++)
		{
			EHONBEPNAOA eHONBEPNAOA = new EHONBEPNAOA(APDELJLGFOP.GHHMGPGKEBD());
			KEBNBPGJFMJ.Add(eHONBEPNAOA);
			eHONBEPNAOA.AGHHMENBCAK(IDJOLHPECMD: false);
			CBKHCGFFOEG.Add(UnityEngine.Object.Instantiate(OBOEPKHJEBJ.gameObject, APDELJLGFOP.transform));
			CBKHCGFFOEG.get_Item(i).SetActive(value: true);
		}
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void EDHAGIKDPNP(List<KDDAAFEOACL> KOPPIJJNKKG)
	{
		IECDBCLNHNE = KOPPIJJNKKG;
		int num = 0;
		for (int i = 0; i < LODHFFKAFCM.NFPLENHMGFK; i++)
		{
			EHONBEPNAOA eHONBEPNAOA = KEBNBPGJFMJ.get_Item(i);
			if (KOPPIJJNKKG.get_Item(i) != null)
			{
				eHONBEPNAOA.MACBMMFILFM(KOPPIJJNKKG.get_Item(i).HFFBNOLPGEK, PFOBCKJMDPN, KOPPIJJNKKG.get_Item(i).JGHOMMNALCB, CALJLOFNMCJ: true);
				eHONBEPNAOA.HGPHDADPPGC(LODKEAKEJKN(KOPPIJJNKKG.get_Item(i).HFFBNOLPGEK.OMPKIALFHKL));
				eHONBEPNAOA.MJECGMAMCOB(JMIBAFKJDJF: false);
				eHONBEPNAOA.ICAFCNMNPOP(JMIBAFKJDJF: false);
				num += KOPPIJJNKKG.get_Item(i).HFFBNOLPGEK.IHEAEIAIEAK;
			}
			eHONBEPNAOA.AGHHMENBCAK(KOPPIJJNKKG.get_Item(i) != null);
			CBKHCGFFOEG.get_Item(i).SetActive(KOPPIJJNKKG.get_Item(i) == null);
		}
		IMGCMLJFCKD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399195), num + Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.JNOOCBHKNPD);
	}
}
