using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCDKHHNDAIP
{
	private List<ScrollListChild> PNNDJBMHAAJ;

	private List<Transform> HGKHGGBBKHA;

	private List<Image> NDGCNGGFCMK;

	private List<CNKCGIBKPIK> IPMMPMJJBNP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild POCMFOINKDM;

	private ScrollListChild HHHHOFPHHFL;

	private ScrollListChild KPBEJOIGKBF;

	private ScrollListChild OJOHCFHCAKJ;

	private ScrollListChild FDJCJMFMHKG;

	private RectTransform HBBDKHNFBME;

	private RectTransform MKHPKPPNGMO;

	private RectTransform ENOPNFABNCC;

	private RectTransform IIDKDIKFMFA;

	private Image PIEGABPLIAE;

	private Image LJJNELEDAKJ;

	private Image OIAIHGFONEK;

	private Image JPMBCJEHHIN;

	private Image PIBHNGANGPD;

	private Image IHFGFMJIICP;

	private RectTransform BJGMIIHPDEH;

	private RectTransform FNLNEMIDANB;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		POCMFOINKDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LevelPoint1");
		HHHHOFPHHFL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LevelPoint2");
		KPBEJOIGKBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LevelPoint3");
		OJOHCFHCAKJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LevelPoint4");
		FDJCJMFMHKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LevelPoint5");
		HBBDKHNFBME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelProgress1");
		MKHPKPPNGMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelProgress2");
		ENOPNFABNCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelProgress3");
		IIDKDIKFMFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelProgress4");
		PIEGABPLIAE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelProgressHead");
		LJJNELEDAKJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelProgress1");
		OIAIHGFONEK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelProgress2");
		JPMBCJEHHIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelProgress3");
		PIBHNGANGPD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelProgress4");
		IHFGFMJIICP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelProgressTail");
		BJGMIIHPDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelProgressHead");
		FNLNEMIDANB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelProgressTail");
	}

	private void IENHJLMKDOE(uint BCKJAFJBHIA, Image DEFOAMHMDLH)
	{
		uint num = Singleton<NHMFHBPOCJF>.Instance.IGIFFFCLGGO();
		if (num < BCKJAFJBHIA)
		{
			DEFOAMHMDLH.fillAmount = 0f;
		}
		else if (num > BCKJAFJBHIA)
		{
			DEFOAMHMDLH.fillAmount = 1f;
		}
		else
		{
			DEFOAMHMDLH.fillAmount = Singleton<NHMFHBPOCJF>.Instance.MJPDOAJMNHP();
		}
	}

	public NCDKHHNDAIP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PNNDJBMHAAJ = new List<ScrollListChild> { POCMFOINKDM, HHHHOFPHHFL, KPBEJOIGKBF, OJOHCFHCAKJ, FDJCJMFMHKG };
		HGKHGGBBKHA = new List<Transform> { HBBDKHNFBME, MKHPKPPNGMO, ENOPNFABNCC, IIDKDIKFMFA };
		NDGCNGGFCMK = new List<Image> { LJJNELEDAKJ, OIAIHGFONEK, JPMBCJEHHIN, PIBHNGANGPD };
		IPMMPMJJBNP = new List<CNKCGIBKPIK>(PNNDJBMHAAJ.Count);
	}

	private void IAAJLKFBICM()
	{
	}

	public void OIFNJBNCCKI(uint MIGNINMBJFH)
	{
		if (MIGNINMBJFH == 0)
		{
			IAAJLKFBICM();
			return;
		}
		JAICMKELOJG dataById = LKPKEOCIFAI.FHLCGHHPDCF.GetDataById(MIGNINMBJFH, ignoreEmpty: true);
		if (dataById == null)
		{
			IAAJLKFBICM();
			return;
		}
		int count = dataById.BJHIGAPDGBP.Count;
		int count2 = PNNDJBMHAAJ.Count;
		if (count > count2)
		{
			LoggerHelper.Error($"配置的等级数量({count})超过了可显示的等级数量({count2})，多余的等级内容将不显示，请重新评估需求");
		}
		for (int i = 0; i < count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			CNKCGIBKPIK cNKCGIBKPIK;
			if (i < IPMMPMJJBNP.Count)
			{
				cNKCGIBKPIK = IPMMPMJJBNP.get_Item(i);
			}
			else
			{
				if (i >= count2)
				{
					continue;
				}
				cNKCGIBKPIK = new CNKCGIBKPIK(PNNDJBMHAAJ.get_Item(i).JBJILGPFMHJ());
				IPMMPMJJBNP.Add(cNKCGIBKPIK);
			}
			PNNDJBMHAAJ.get_Item(i).KJKHOEOBEPE(JLDANEKNAAH: true);
			cNKCGIBKPIK.ABAGOKIGIEJ(num);
			uint num2 = Singleton<NHMFHBPOCJF>.Instance.IGIFFFCLGGO();
			cNKCGIBKPIK.LPPAJJGAGKC(num2 >= num);
			if (i > 0)
			{
				HGKHGGBBKHA.get_Item(i - 1).KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			if (i < NDGCNGGFCMK.Count)
			{
				IENHJLMKDOE(num, NDGCNGGFCMK.get_Item(i));
			}
		}
		for (int j = count; j < count2; j++)
		{
			PNNDJBMHAAJ.get_Item(j).KJKHOEOBEPE(JLDANEKNAAH: false);
			if (j > 0)
			{
				HGKHGGBBKHA.get_Item(j - 1).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (MIGNINMBJFH > 1)
		{
			BJGMIIHPDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			IENHJLMKDOE(dataById.BJHIGAPDGBP[0] - 1, PIEGABPLIAE);
		}
		else
		{
			BJGMIIHPDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (MIGNINMBJFH < LKPKEOCIFAI.MHBLLECOAOF.Count)
		{
			FNLNEMIDANB.KJKHOEOBEPE(JLDANEKNAAH: true);
			IENHJLMKDOE(dataById.BJHIGAPDGBP[count - 1], IHFGFMJIICP);
		}
		else
		{
			FNLNEMIDANB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
