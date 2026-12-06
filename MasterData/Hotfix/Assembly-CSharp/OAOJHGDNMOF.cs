using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Sirenix.Utilities;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OAOJHGDNMOF
{
	private JHEPKEMFDEH HANACKMCPLB;

	private HNOIJIAPLAD MKIAKIDCMOJ;

	private readonly List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PCLDBOLBMOD;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private Text KNIMJPBAKCP;

	private GFButton EFCKAEEBPKA;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private Text DCMBJCNLOPN;

	private RectTransform PGOOGNAGKON;

	private RectTransform AFDCHDAMHOB;

	private SuperGridScrollerController AMOFIIMHOAE;

	private ScrollRect PAIDOLOCKGC;

	private RectTransform GNKBEFFADIE;

	private RectTransform MAPPPADFFEB;

	private RectTransform ABDALNLHEPI;

	private GFButton FBHCEEKDOJG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PCLDBOLBMOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Code");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		KNIMJPBAKCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Challenge");
		EFCKAEEBPKA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CombatEXLevelEnterItem");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		PGOOGNAGKON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffList");
		AFDCHDAMHOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffItem");
		AMOFIIMHOAE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpBuffList");
		PAIDOLOCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpListReward");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		MAPPPADFFEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		FBHCEEKDOJG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buff");
	}

	public void PKBKGFGNFBL(JHEPKEMFDEH IPMPLCKLDEG)
	{
		HANACKMCPLB = IPMPLCKLDEG;
		MKIAKIDCMOJ = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HANACKMCPLB.GICFPAGICGE);
		PCLDBOLBMOD.text = MKIAKIDCMOJ.FKDGELDHGHP;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(MKIAKIDCMOJ.MOLMKCBPIAH);
		foreach (KeyValuePair<uint, uint> item in MKIAKIDCMOJ.KMKKPPIPBCC)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			CANOAFMBLPC.Add(mJHJCPICCOD);
		}
		PAIDOLOCKGC.horizontal = CANOAFMBLPC.Count > 3;
		AMOFIIMHOAE.FNDPOPNPFMI = IMEGMNLEKDE;
		AMOFIIMHOAE.PLPAJEHLGFB = IBKHNIKNMJB;
		ButtonEventTriggerListener.GMBACJEEACH(EFCKAEEBPKA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FOEFMDEABCJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FBHCEEKDOJG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LFLOKFMOHOK();
		};
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in CANOAFMBLPC)
		{
			item.MHEEICBDOEE();
		}
		CANOAFMBLPC.Clear();
	}

	public OAOJHGDNMOF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void AKLOMAPPBNK(GameObject PJIBLJBPEAO)
	{
		LFLOKFMOHOK();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		uint num = ((JFDBEBMJNEE < MKIAKIDCMOJ.LNJMKFILNNF.Count) ? MKIAKIDCMOJ.LNJMKFILNNF[JFDBEBMJNEE] : MKIAKIDCMOJ.BMEACNGCOKB[JFDBEBMJNEE - MKIAKIDCMOJ.LNJMKFILNNF.Count]);
		Sprite sprite = APCFNMEIDEM.EDNEPIAHFOO(LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num).POCDOGDOJGI);
		FDMMKGKDJHI.transform.GetChild(1).GetComponent<Image>().sprite = sprite;
	}

	private void FOEFMDEABCJ()
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HANACKMCPLB.GICFPAGICGE);
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(HANACKMCPLB.GICFPAGICGE);
		Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(dataById, hBPIDIGCCAA, HANACKMCPLB.GICFPAGICGE);
	}

	[CompilerGenerated]
	private void BEJLMONJKII(GameObject PJIBLJBPEAO)
	{
		FOEFMDEABCJ();
	}

	private void IMEGMNLEKDE(LoopGridViewItem FDMMKGKDJHI)
	{
		RectTransform iMBDBDFDNLH = Object.Instantiate(AFDCHDAMHOB, AFDCHDAMHOB.parent.transform);
		FDMMKGKDJHI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void LFLOKFMOHOK()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatEXBuffDialog, new APIGJBLHGHA.BECHOCFNDGJ(MKIAKIDCMOJ));
	}

	public void OOBMAFNFHCM(bool AKJFLNJEBCF, bool IEDFNEGOLPB, bool AIMKFDCHIPN)
	{
		EFCKAEEBPKA.interactable = AKJFLNJEBCF;
		HDNOCBKKKCH.gameObject.SetActive(IEDFNEGOLPB);
		GNKBEFFADIE.gameObject.SetActive(AIMKFDCHIPN);
		JLANDIPLNBF.text = "";
		if (AKJFLNJEBCF)
		{
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			MAPPPADFFEB.gameObject.SetActive(value: true);
			KNIMJPBAKCP.text = HOMJKCMHFCE.OEFJKLGKDEC(AIMKFDCHIPN ? 103404 : 103012);
			if (MKIAKIDCMOJ.BMEACNGCOKB.IsNullOrEmpty())
			{
				DCMBJCNLOPN.text = HOMJKCMHFCE.OEFJKLGKDEC(103607);
				PGOOGNAGKON.gameObject.SetActive(value: false);
			}
			else
			{
				DCMBJCNLOPN.text = HOMJKCMHFCE.OEFJKLGKDEC(103606);
				if (MKIAKIDCMOJ.BMEACNGCOKB.Count + MKIAKIDCMOJ.LNJMKFILNNF.Count == 0)
				{
					ABDALNLHEPI.gameObject.SetActive(value: true);
					PGOOGNAGKON.gameObject.SetActive(value: false);
				}
				else
				{
					ABDALNLHEPI.gameObject.SetActive(value: false);
					PGOOGNAGKON.gameObject.SetActive(value: true);
					AMOFIIMHOAE.FHFAPLPACHG(MKIAKIDCMOJ.LNJMKFILNNF.Count + MKIAKIDCMOJ.BMEACNGCOKB.Count);
				}
			}
		}
		else
		{
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			MAPPPADFFEB.gameObject.SetActive(value: false);
			DCMBJCNLOPN.text = HOMJKCMHFCE.OEFJKLGKDEC(103605);
			PGOOGNAGKON.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < MKIAKIDCMOJ.KMKKPPIPBCC.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(HANACKMCPLB.GICFPAGICGE);
			CANOAFMBLPC.get_Item(i).OEHACFHOMIH(oJKLJBHFLLF.IGAHIEELFOG > 0);
		}
	}
}
