using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NNHKIOEHOAB
{
	public uint BMJDHEIJHON;

	public uint PGAEIECCAMF;

	public Transform CKDEHPPKOEB;

	public uint KIIFBCPAGGM;

	public Button GDAFPBPJKPG;

	private ScrollListChild NIDLPPKNIDN;

	private Text KLBABEFKKFI;

	private Transform BFGKMEFGKLG;

	private Transform OCDBGHMJJGI;

	private LayoutElement EBCOCBBHPGA;

	private LayoutElement HLPKGBMLIGH;

	private LayoutElement OJLLGHCNJJB;

	private Transform BNEHAPFHIOO;

	private Transform MNPFLMBDKEK;

	private uint JDAIEKEOCKH;

	private List<uint> JODANFADIHD = new List<uint>();

	private int NEOOPPGEANC;

	private int FOACENJGPNH;

	private Text JMOHMCHPCGL;

	private Text OEGPIEMCOPD;

	private Text JCNHOABKONF;

	private Text BLEAEPLBFDB;

	private Transform AIJAOCLHKKF;

	private Transform HDDENEPAJFB;

	private RectTransform IADHCCLCCJD;

	private List<GameObject> ADGHDADNLIC = new List<GameObject>();

	private void IKEFOCHBIIC()
	{
		LuaBindingNew component = CKDEHPPKOEB.GetComponent<LuaBindingNew>();
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		NIDLPPKNIDN = component.GMBACJEEACH<ScrollListChild>("mTran_ItemRoot");
		KLBABEFKKFI = component.GMBACJEEACH<Text>("mText_AirValue");
		BFGKMEFGKLG = component.GMBACJEEACH<Transform>("mTran_AirValueRoot");
		OCDBGHMJJGI = component.GMBACJEEACH<Transform>("mTran_LineRoot");
		EBCOCBBHPGA = component.GMBACJEEACH<LayoutElement>("mLayout_Red");
		HLPKGBMLIGH = component.GMBACJEEACH<LayoutElement>("mLayout_Blue");
		OJLLGHCNJJB = component.GMBACJEEACH<LayoutElement>("mLayout_Yellow");
		BNEHAPFHIOO = component.GMBACJEEACH<Transform>("mText_AirSegment");
		MNPFLMBDKEK = component.GMBACJEEACH<Transform>("mGrpList");
		JMOHMCHPCGL = component.GMBACJEEACH<Text>("mRoundName");
		OEGPIEMCOPD = component.GMBACJEEACH<Text>("mRoundNum");
		JCNHOABKONF = component.GMBACJEEACH<Text>("mAirName");
		BLEAEPLBFDB = component.GMBACJEEACH<Text>("mAirNum");
		AIJAOCLHKKF = component.GMBACJEEACH<Transform>("m_GrpRoundInfo");
		HDDENEPAJFB = component.GMBACJEEACH<Transform>("m_GrpAirValueInfo");
		IADHCCLCCJD = component.GMBACJEEACH<RectTransform>("m_Lineinfo");
	}

	public void GCOIBHGFMOC()
	{
		foreach (GameObject item in ADGHDADNLIC)
		{
			Object.Destroy(item);
		}
	}

	public void IOCOMOKIKKD(uint ODLGJBEFNKN)
	{
	}

	private void EHHDIGMOFAA(Transform PPJGFEAOAKE, string JCFCHJDBMGL, string MOEKBCLKNBO)
	{
		LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
		Text text = component.GMBACJEEACH<Text>("m_TextName");
		Text text2 = component.GMBACJEEACH<Text>("m_TextNum");
		text.text = JCFCHJDBMGL;
		text2.text = MOEKBCLKNBO;
	}

	public void IOCOMOKIKKD()
	{
		_ = JDAIEKEOCKH;
		if (KIIFBCPAGGM == 0)
		{
			Debug.LogError("当前的关卡氧气值消耗为0，检查下配置");
			return;
		}
		KLBABEFKKFI.text = BMJDHEIJHON.ToString();
		Vector2 anchoredPosition = BFGKMEFGKLG.gameObject.GetComponent<RectTransform>().anchoredPosition;
		BFGKMEFGKLG.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)FOACENJGPNH + (float)NEOOPPGEANC * ((float)BMJDHEIJHON / (float)PGAEIECCAMF), anchoredPosition.y);
		GameObject gameObject = Object.Instantiate(AIJAOCLHKKF.gameObject, AIJAOCLHKKF.parent, worldPositionStays: false);
		EHHDIGMOFAA(AIJAOCLHKKF, HOMJKCMHFCE.OEFJKLGKDEC(903500), KIIFBCPAGGM.ToString());
		EHHDIGMOFAA(gameObject.transform, HOMJKCMHFCE.OEFJKLGKDEC(903501), (BMJDHEIJHON / KIIFBCPAGGM).ToString());
		ADGHDADNLIC.Add(gameObject);
	}

	public NNHKIOEHOAB(Transform JEEIEJGFAGF, uint ODLGJBEFNKN, uint HIDMHKCBMGC, uint IHCHOJFOAAJ, uint AJBHMIEMLKO, uint OJMENHBDBCD)
	{
		CKDEHPPKOEB = JEEIEJGFAGF;
		BMJDHEIJHON = ODLGJBEFNKN;
		PGAEIECCAMF = HIDMHKCBMGC;
		KIIFBCPAGGM = AJBHMIEMLKO;
		IKEFOCHBIIC();
		IPNFKGMIGKJ(IHCHOJFOAAJ);
	}

	private void IPNFKGMIGKJ(uint JIIPEPEMJPO)
	{
		IMGGJKFFJEB dataById = LKPKEOCIFAI.MGMNIHOKNCO.GetDataById(JIIPEPEMJPO);
		JDAIEKEOCKH = dataById.CKCNLFBBJOJ;
		NEOOPPGEANC = (int)IADHCCLCCJD.rect.width;
		FOACENJGPNH = -(NEOOPPGEANC / 2);
		JODANFADIHD.Add(0u);
		for (int i = 0; i < JDAIEKEOCKH; i++)
		{
			uint item = dataById.NCJOAIHMEEO[i];
			JODANFADIHD.Add(item);
		}
		List<GameObject> list = new List<GameObject>();
		foreach (uint item2 in JODANFADIHD)
		{
			GameObject gameObject = BNEHAPFHIOO.gameObject;
			GameObject gameObject2 = Object.Instantiate(gameObject, gameObject.transform.parent, worldPositionStays: false);
			gameObject2.gameObject.transform.localPosition = new Vector3((float)FOACENJGPNH + (float)(int)item2 / (float)PGAEIECCAMF * (float)NEOOPPGEANC, gameObject2.gameObject.transform.localPosition.y, gameObject2.gameObject.transform.localPosition.z);
			gameObject2.gameObject.GetComponent<Text>().text = item2.ToString();
			gameObject2.gameObject.SetActive(value: true);
			list.Add(gameObject2);
			ADGHDADNLIC.Add(gameObject2);
		}
		List<GameObject> list2 = new List<GameObject>();
		if (JDAIEKEOCKH <= 3)
		{
			int count = JODANFADIHD.Count;
			EBCOCBBHPGA.minWidth = (float)(JODANFADIHD.get_Item(1) - JODANFADIHD.get_Item(0)) / (float)PGAEIECCAMF * (float)NEOOPPGEANC;
			HLPKGBMLIGH.minWidth = (float)(JODANFADIHD.get_Item(count - 1) - JODANFADIHD.get_Item(count - 2)) / (float)PGAEIECCAMF * (float)NEOOPPGEANC;
			OJLLGHCNJJB.minWidth = (float)(JODANFADIHD.get_Item(2) - JODANFADIHD.get_Item(1)) / (float)PGAEIECCAMF * (float)NEOOPPGEANC;
			OJLLGHCNJJB.gameObject.SetActive(JDAIEKEOCKH == 3);
		}
		else
		{
			uint num = JDAIEKEOCKH - 3;
			for (int j = 0; j < num; j++)
			{
				GameObject gameObject3 = OJLLGHCNJJB.gameObject;
				GameObject gameObject4 = Object.Instantiate(gameObject3, gameObject3.transform.parent, worldPositionStays: false);
				gameObject4.gameObject.GetComponent<LayoutElement>().minWidth = (float)(JODANFADIHD.get_Item(2 + j) - JODANFADIHD.get_Item(1 + j)) / (float)PGAEIECCAMF * (float)NEOOPPGEANC;
				list2.Add(gameObject4);
				ADGHDADNLIC.Add(gameObject4);
			}
		}
		uint num2 = LKPKEOCIFAI.FNDKCHDODEH.PLCEHGBKPPD;
		uint num3 = LKPKEOCIFAI.FNDKCHDODEH.AHGKHNBGMLE;
		uint num4 = LKPKEOCIFAI.FNDKCHDODEH.DDMALFMNHDL;
		string mOEKBCLKNBO = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903505), num2);
		string mOEKBCLKNBO2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903505), num3);
		string mOEKBCLKNBO3 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903505), num4);
		GameObject gameObject5 = Object.Instantiate(HDDENEPAJFB.gameObject, HDDENEPAJFB.parent, worldPositionStays: false);
		GameObject gameObject6 = Object.Instantiate(HDDENEPAJFB.gameObject, HDDENEPAJFB.parent, worldPositionStays: false);
		EHHDIGMOFAA(HDDENEPAJFB, HOMJKCMHFCE.OEFJKLGKDEC(903502), mOEKBCLKNBO);
		EHHDIGMOFAA(gameObject5.transform, HOMJKCMHFCE.OEFJKLGKDEC(903503), mOEKBCLKNBO2);
		EHHDIGMOFAA(gameObject6.transform, HOMJKCMHFCE.OEFJKLGKDEC(903504), mOEKBCLKNBO3);
		ADGHDADNLIC.Add(gameObject5);
		ADGHDADNLIC.Add(gameObject6);
		IOCOMOKIKKD();
	}
}
