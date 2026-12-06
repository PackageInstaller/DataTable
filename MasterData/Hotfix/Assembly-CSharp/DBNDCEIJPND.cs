using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBNDCEIJPND : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	private Dictionary<int, string> KEBHNAJCFJD = new Dictionary<int, string>
	{
		{ 1, "Icon_TargetPractice_Rated_1" },
		{ 2, "Icon_TargetPractice_Rated_2" },
		{ 3, "Icon_TargetPractice_Rated_3" },
		{ 4, "Icon_TargetPractice_Rated_4" },
		{ 5, "Icon_TargetPractice_Rated_5" }
	};

	private Dictionary<int, int> GEHLNJIKBFI = new Dictionary<int, int>
	{
		{ 1, 397018 },
		{ 2, 397019 },
		{ 3, 397020 },
		{ 4, 397021 },
		{ 5, 397022 }
	};

	private PCOILLAMMGA DJKEJHEMBPF;

	private HNOIJIAPLAD MKIAKIDCMOJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CBGLBBDEMPA;

	private Text MJMIPKLNPOA;

	private Text NLANDHEPBDG;

	private RectTransform NPALDGJJAIH;

	private RectTransform ECBIGIGMBOI;

	private Text LDIMAGLOLCN;

	private Image KFHGDLCEGKB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		if (DJKEJHEMBPF == null || MKIAKIDCMOJ == null)
		{
			DJKEJHEMBPF = OONDKLOOFHB;
			MKIAKIDCMOJ = PLIAKPIMEOB;
		}
		long num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		uint gIOGBPOAHOL = Singleton<DBMPJMJFMBJ>.Instance.PDEKLONJGMF(OONDKLOOFHB.GICFPAGICGE);
		uint CFPDINLKEEA = 0u;
		Singleton<DBMPJMJFMBJ>.Instance.JAGNPPOPKLE(gIOGBPOAHOL, out CFPDINLKEEA);
		MJMIPKLNPOA.text = num.ToString();
		NLANDHEPBDG.text = CFPDINLKEEA.ToString();
		if (num > CFPDINLKEEA)
		{
			NPALDGJJAIH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			NPALDGJJAIH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int key = Singleton<DBMPJMJFMBJ>.Instance.GJPCNIIEGBF(OONDKLOOFHB.GICFPAGICGE, (int)num) + 1;
		if (KEBHNAJCFJD.TryGetValue(key, out var value))
		{
			KFHGDLCEGKB.sprite = APCFNMEIDEM.HIBECGBMDFN(value);
		}
		CBGLBBDEMPA.text = HOMJKCMHFCE.OEFJKLGKDEC(GEHLNJIKBFI.get_Item(key));
	}

	public void LEMFMMMGJNG(bool DCBEIBGCADH)
	{
		if (DJKEJHEMBPF != null && MKIAKIDCMOJ != null)
		{
			PKBKGFGNFBL(MKIAKIDCMOJ, DJKEJHEMBPF);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CBGLBBDEMPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rated");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		NLANDHEPBDG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score_MaxScore");
		NPALDGJJAIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecord");
		ECBIGIGMBOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMaxScore");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		KFHGDLCEGKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCenter");
	}

	public DBNDCEIJPND(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementTargetPracticeInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
		Singleton<DBMPJMJFMBJ>.Instance.ILICJACHFJA();
		Singleton<DBMPJMJFMBJ>.Instance.GAONDCJEDOI(LEMFMMMGJNG);
	}

	public override void MHEEICBDOEE()
	{
		Singleton<DBMPJMJFMBJ>.Instance.GAONDCJEDOI(null);
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
	}
}
