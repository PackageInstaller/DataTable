using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMOFIEPBCOD : KBAJCNAFAIA
{
	private CCCLAPKGJFN LODHFFKAFCM;

	private List<EHONBEPNAOA> KEBNBPGJFMJ = new List<EHONBEPNAOA>();

	private List<GameObject> CBKHCGFFOEG = new List<GameObject>();

	private Action<EOICOPLMKAL, MFGDPCEMNDN> JLHMFOOHNEE;

	private List<POBHCIGBHML> MIHCLADIFCJ = new List<POBHCIGBHML>();

	private List<uint> MJHAJKHCHAH = new List<uint>();

	private List<KDDAAFEOACL> IECDBCLNHNE = new List<KDDAAFEOACL>();

	private int AFEMANFGMCM;

	private int LJKDBDPCOKF;

	private List<uint> IPLGFEPBHJA = new List<uint>();

	private int NOEFLKLAAMC;

	private uint BALNCIAPEIN;

	private uint JINPKNHAODH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JAEEMNNEDDN;

	private Text HEEGBFHBCHO;

	private ScrollListChild FAALMOIFKAC;

	private Text IMGCMLJFCKD;

	private Text COMDLADLABA;

	private ScrollListChild APDELJLGFOP;

	private RectTransform OBOEPKHJEBJ;

	private GFButton LALOIPJEIPO;

	private Text PFAIBGILLEC;

	private GFButton DMMEDPJKLDB;

	private GFButton HILCJOFGADC;

	private Button DGOCDBAAALO;

	private Image FBAJLIBBGID;

	private void BKMKPHAHEDB(DBAOLJCDGPE KDPDMPJNIKP)
	{
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(KDPDMPJNIKP.OBABGIKACIM);
		if (dataById != null && dataById.PAPJDGEPNMB == 9 && dataById.KBHGPEKAJLM != 0)
		{
			JINPKNHAODH = EFBEMALADAI.OKHOGAFGCKL(dataById.KBHGPEKAJLM);
		}
		else
		{
			List<FBLHJKBNBMI> list = Singleton<EJNANJKMKOA>.Instance.BGBNNOKAMKP();
			JINPKNHAODH = 0u;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					JINPKNHAODH += list.get_Item(i).JNOOCBHKNPD;
				}
			}
		}
		PFAIBGILLEC.text = JINPKNHAODH.ToString();
	}

	private void OLHELKNPLOE(GameObject PJIBLJBPEAO)
	{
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
		LEDOJKHKKKD lEDOJKHKKKD = new LEDOJKHKKKD();
		for (int j = 0; j < IECDBCLNHNE.Count; j++)
		{
			if (IECDBCLNHNE.get_Item(j) != null)
			{
				lEDOJKHKKKD.FJJCGMPCCFB.Add(IECDBCLNHNE.get_Item(j).HFFBNOLPGEK);
			}
		}
		lEDOJKHKKKD.OBABGIKACIM = BALNCIAPEIN;
		lEDOJKHKKKD.PCMOLHHNKKA = null;
		lEDOJKHKKKD.NGACELKEAFH = () =>
		{
			List<uint> list = new List<uint>();
			for (int k = 0; k < LODHFFKAFCM.NFPLENHMGFK; k++)
			{
				if (IECDBCLNHNE.get_Item(k) != null && IECDBCLNHNE.get_Item(k).HFFBNOLPGEK != null)
				{
					list.Add(IECDBCLNHNE.get_Item(k).HFFBNOLPGEK.OMPKIALFHKL);
				}
			}
			bool flag = IPLGFEPBHJA.Count <= 0;
			if (flag)
			{
				NOEFLKLAAMC = list.Count;
			}
			LLLAEFENGBB lLLAEFENGBB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LLLAEFENGBB>(LODPNJFOIBN.UIGuildWarMainPanel);
			if (lLLAEFENGBB != null)
			{
				Singleton<EJNANJKMKOA>.Instance.DAFNKFGMEME(lLLAEFENGBB.FHCNCMJKFCG, LODHFFKAFCM.GMAAJDPGHCK(), list, flag ? list : IPLGFEPBHJA, NOEFLKLAAMC + 1, (bool errorCode) =>
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildWarFleetPanel);
				});
			}
		};
		lEDOJKHKKKD.CBKLJBGAJMM = LJKDBDPCOKF > AFEMANFGMCM;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBatConfirmDialog, lEDOJKHKKKD);
	}

	private void HIGEMPDFNGJ(bool PDNLPMPHINF, List<int> EGEPAPIPAOE, int FEAMOAEMMGC)
	{
		if (PDNLPMPHINF)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(82012));
		}
		IPLGFEPBHJA.Clear();
		for (int i = 0; i < EGEPAPIPAOE.Count; i++)
		{
			IPLGFEPBHJA.Add((uint)EGEPAPIPAOE.get_Item(i));
		}
		NOEFLKLAAMC = FEAMOAEMMGC;
	}

	private void PFOBCKJMDPN(EOICOPLMKAL AHIMLLJCLLP, MFGDPCEMNDN OIAPNLFMIFI)
	{
		JLHMFOOHNEE?.Invoke(AHIMLLJCLLP, OIAPNLFMIFI);
	}

	private bool MFJEFGEDLLF(List<KDDAAFEOACL> KOPPIJJNKKG)
	{
		if (IECDBCLNHNE.Count != KOPPIJJNKKG.Count)
		{
			return true;
		}
		for (int i = 0; i < IECDBCLNHNE.Count; i++)
		{
			if (IECDBCLNHNE.get_Item(i) == null && KOPPIJJNKKG.get_Item(i) != null)
			{
				return true;
			}
			if (IECDBCLNHNE.get_Item(i) != null && KOPPIJJNKKG.get_Item(i) == null)
			{
				return true;
			}
			if (IECDBCLNHNE.get_Item(i) != null && KOPPIJJNKKG.get_Item(i) != null && IECDBCLNHNE.get_Item(i).HFFBNOLPGEK.OMPKIALFHKL != KOPPIJJNKKG.get_Item(i).HFFBNOLPGEK.OMPKIALFHKL)
			{
				return true;
			}
		}
		return false;
	}

	public void IPPHGLHMOEI(DBAOLJCDGPE KDPDMPJNIKP)
	{
		if (KDPDMPJNIKP == null)
		{
			return;
		}
		MJHAJKHCHAH.Clear();
		BALNCIAPEIN = KDPDMPJNIKP.OBABGIKACIM;
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(KDPDMPJNIKP.OBABGIKACIM);
		JAEEMNNEDDN.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		HEEGBFHBCHO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399194), dataById.BLJABADIBLL);
		LJKDBDPCOKF = (int)dataById.BLJABADIBLL;
		for (int i = 0; i < MIHCLADIFCJ.Count; i++)
		{
			MIHCLADIFCJ.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < dataById.OCHPJOOGPJG.Count; j++)
		{
			if (j >= MIHCLADIFCJ.Count)
			{
				POBHCIGBHML item = new POBHCIGBHML(FAALMOIFKAC.GHHMGPGKEBD());
				MIHCLADIFCJ.Add(item);
			}
			MIHCLADIFCJ.get_Item(j).PKBKGFGNFBL(j, dataById.OCHPJOOGPJG[j]);
			ANADPOOBMNK dataById2 = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(dataById.OCHPJOOGPJG[j]);
			MJHAJKHCHAH.AddRange(dataById2.HNFPIKGOGBC);
		}
		BKMKPHAHEDB(KDPDMPJNIKP);
	}

	public void EDHAGIKDPNP(List<KDDAAFEOACL> KOPPIJJNKKG)
	{
		if (MFJEFGEDLLF(KOPPIJJNKKG))
		{
			IPLGFEPBHJA.Clear();
			NOEFLKLAAMC = LODHFFKAFCM.NFPLENHMGFK;
		}
		IECDBCLNHNE.Clear();
		for (int i = 0; i < KOPPIJJNKKG.Count; i++)
		{
			IECDBCLNHNE.Add(KOPPIJJNKKG.get_Item(i));
		}
		int num = 0;
		int num2 = 0;
		for (int j = 0; j < LODHFFKAFCM.NFPLENHMGFK; j++)
		{
			EHONBEPNAOA eHONBEPNAOA = KEBNBPGJFMJ.get_Item(j);
			if (KOPPIJJNKKG.get_Item(j) != null)
			{
				eHONBEPNAOA.MACBMMFILFM(KOPPIJJNKKG.get_Item(j).HFFBNOLPGEK, PFOBCKJMDPN, KOPPIJJNKKG.get_Item(j).JGHOMMNALCB, CALJLOFNMCJ: true);
				eHONBEPNAOA.HGPHDADPPGC(LODKEAKEJKN((uint)KOPPIJJNKKG.get_Item(j).HFFBNOLPGEK.ABJMLBBDLJF));
				eHONBEPNAOA.MJECGMAMCOB(JMIBAFKJDJF: false);
				eHONBEPNAOA.ICAFCNMNPOP(JMIBAFKJDJF: false);
				int num3 = KOPPIJJNKKG.get_Item(j).HFFBNOLPGEK.IHEAEIAIEAK;
				DJPFBGFCPHG.GLFENGBPAEA gLFENGBPAEA = Singleton<DJPFBGFCPHG>.Instance.MHKCBBMCFLA(DJPFBGFCPHG.EILEBCMJJEJ.CombatEfficiency, (uint)KOPPIJJNKKG.get_Item(j).HFFBNOLPGEK.ABJMLBBDLJF);
				num3 = Mathf.CeilToInt((float)num3 + (float)num3 * gLFENGBPAEA.DPGBJOENADJ + gLFENGBPAEA.KOHENAGFNJB);
				if (Singleton<DJPFBGFCPHG>.Instance.IKCNKGCEEBC())
				{
					if (LODHFFKAFCM.DEPMAAHEDEO.TryGetValue(KOPPIJJNKKG.get_Item(j).HFFBNOLPGEK.KHPNDKKKENF.FEEFMPNHIOM, out var _))
					{
						eHONBEPNAOA.GNPFJIPOHNB(num3, CCCLAPKGJFN.FLPJGEBEKOJ);
					}
					else
					{
						eHONBEPNAOA.GNPFJIPOHNB(num3, CCCLAPKGJFN.AHGNJMADLGL);
					}
				}
				else
				{
					eHONBEPNAOA.FDIGKDLFMDD(CCCLAPKGJFN.AHGNJMADLGL);
				}
				num += num3;
				num2++;
			}
			eHONBEPNAOA.AGHHMENBCAK(KOPPIJJNKKG.get_Item(j) != null);
			CBKHCGFFOEG.get_Item(j).SetActive(KOPPIJJNKKG.get_Item(j) == null);
		}
		COMDLADLABA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399196), EFBEMALADAI.BAIACJDFPGD(num2));
		IMGCMLJFCKD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399195), num + JINPKNHAODH);
		AFEMANFGMCM = num + (int)JINPKNHAODH;
	}

	private void OMKCLJJCFEP(GameObject PJIBLJBPEAO)
	{
		List<NCFCOIONJIO> list = new List<NCFCOIONJIO>();
		if (IPLGFEPBHJA.Count > 0)
		{
			for (int i = 0; i < IPLGFEPBHJA.Count; i++)
			{
				for (int j = 0; j < IECDBCLNHNE.Count; j++)
				{
					if (IECDBCLNHNE.get_Item(j) != null && IECDBCLNHNE.get_Item(j).HFFBNOLPGEK.OMPKIALFHKL == IPLGFEPBHJA.get_Item(i))
					{
						NCFCOIONJIO nCFCOIONJIO = NCFCOIONJIO.GHMPEKMPECH(IECDBCLNHNE.get_Item(j).HFFBNOLPGEK, DBMEIAMKKKC: false);
						nCFCOIONJIO.AJNCDMFBGCB = false;
						list.Add(nCFCOIONJIO);
					}
				}
			}
			NCFCOIONJIO item = NCFCOIONJIO.GHMPEKMPECH(Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.BJHIGAPDGBP);
			list.Insert(NOEFLKLAAMC, item);
		}
		else
		{
			for (int k = 0; k < IECDBCLNHNE.Count; k++)
			{
				if (IECDBCLNHNE.get_Item(k) != null)
				{
					NCFCOIONJIO nCFCOIONJIO2 = NCFCOIONJIO.GHMPEKMPECH(IECDBCLNHNE.get_Item(k).HFFBNOLPGEK, DBMEIAMKKKC: false);
					nCFCOIONJIO2.AJNCDMFBGCB = false;
					list.Add(nCFCOIONJIO2);
				}
			}
			NCFCOIONJIO item2 = NCFCOIONJIO.GHMPEKMPECH(Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.BJHIGAPDGBP);
			list.Add(item2);
		}
		KHGMBJADFOE.KDMLDNILJPO lCHDHKPOFMB = KHGMBJADFOE.KDMLDNILJPO.CJBGJGGBFHM(GMDHDIBKINA.MCDAKDBJJPP + 1, list, HIGEMPDFNGJ);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(46, lCHDHKPOFMB);
	}

	public void KNJIBLECEHO(Action<EOICOPLMKAL, MFGDPCEMNDN> EEEHEFOFAMO)
	{
		JLHMFOOHNEE = EEEHEFOFAMO;
	}

	public void MHEEICBDOEE()
	{
	}

	private void FKHCBDKFMDG(GameObject PJIBLJBPEAO)
	{
		List<FBLHJKBNBMI> list = Singleton<EJNANJKMKOA>.Instance.BGBNNOKAMKP();
		if (list == null)
		{
			return;
		}
		DCNCDKKFJGD dCNCDKKFJGD = new DCNCDKKFJGD();
		for (int i = 0; i < list.Count; i++)
		{
			uint num = Singleton<DJPFBGFCPHG>.Instance.DKIJOHJBPKM(list.get_Item(i).BJHIGAPDGBP, list.get_Item(i).CBLHHMLLKCE);
			if (num != 0)
			{
				dCNCDKKFJGD.BGMEPDMOBJK.Add(num);
			}
		}
		if (dCNCDKKFJGD.BGMEPDMOBJK.Count <= 0)
		{
			LoggerHelper.Error("没有获取正确的skillid");
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBatSupportTeamDialog, dCNCDKKFJGD);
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

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GMOFIEPBCOD(Transform IIHMKDNGOAA, CCCLAPKGJFN NFNJMCIOLPK)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LODHFFKAFCM = NFNJMCIOLPK;
		MHCKECCEIAH.DCCGIKDBLPO(DMMEDPJKLDB).onClick = OMKCLJJCFEP;
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = BKAOENDIDNE;
		MHCKECCEIAH.DCCGIKDBLPO(DGOCDBAAALO).onClick = OLHELKNPLOE;
		MHCKECCEIAH.DCCGIKDBLPO(LALOIPJEIPO).onClick = FKHCBDKFMDG;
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JAEEMNNEDDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MapName");
		HEEGBFHBCHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FleetNum");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IMGCMLJFCKD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Efficiency");
		COMDLADLABA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Supply");
		APDELJLGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_List");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		LALOIPJEIPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SupprotItem");
		PFAIBGILLEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupprotNum");
		DMMEDPJKLDB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AntoChange");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		DGOCDBAAALO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Explore");
		FBAJLIBBGID = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Support");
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

	[CompilerGenerated]
	private void JENKNPJBMEH()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < LODHFFKAFCM.NFPLENHMGFK; i++)
		{
			if (IECDBCLNHNE.get_Item(i) != null && IECDBCLNHNE.get_Item(i).HFFBNOLPGEK != null)
			{
				list.Add(IECDBCLNHNE.get_Item(i).HFFBNOLPGEK.OMPKIALFHKL);
			}
		}
		bool flag = IPLGFEPBHJA.Count <= 0;
		if (flag)
		{
			NOEFLKLAAMC = list.Count;
		}
		LLLAEFENGBB lLLAEFENGBB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LLLAEFENGBB>(LODPNJFOIBN.UIGuildWarMainPanel);
		if (lLLAEFENGBB != null)
		{
			Singleton<EJNANJKMKOA>.Instance.DAFNKFGMEME(lLLAEFENGBB.FHCNCMJKFCG, LODHFFKAFCM.GMAAJDPGHCK(), list, flag ? list : IPLGFEPBHJA, NOEFLKLAAMC + 1, (bool errorCode) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildWarFleetPanel);
			});
		}
	}
}
