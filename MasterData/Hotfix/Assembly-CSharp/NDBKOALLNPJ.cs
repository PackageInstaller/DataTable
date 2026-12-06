using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDBKOALLNPJ
{
	private readonly List<MJHJCPICCOD> MOLLBAIAKEA;

	private Action<int> BIFACKGDONA;

	private int GBFDGLCHEBG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDAFFBKLJLD;

	private RectTransform FNJBCHEKNKP;

	private RectTransform POJNPJPABKE;

	private Button OPCEBOGODAP;

	private RectTransform EKLHDNDOBON;

	private Text IPHOOGNNKBI;

	private ScrollListChild BPBNPJJHEKA;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int CJMOHNKPPKA, int MHAPDALGMGH, KeyValuePair<int, int>[] MJBEIBBKNIN)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		if (MJBEIBBKNIN == null)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		MDAFFBKLJLD.text = $"{Math.Min(CJMOHNKPPKA, MHAPDALGMGH)}<color=#b5b8bf> /{MHAPDALGMGH}</color>";
		for (int i = 0; i < MJBEIBBKNIN.Length; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < MOLLBAIAKEA.Count)
			{
				mJHJCPICCOD = MOLLBAIAKEA.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(EKLHDNDOBON, OCGOGGDCOFE: true);
				MOLLBAIAKEA.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI((uint)MJBEIBBKNIN[i].Key, MJBEIBBKNIN[i].Value, 0L);
		}
	}

	public Button JGAJNKBEJJM()
	{
		return OPCEBOGODAP;
	}

	public void MEGBENKDIPG(string BGFLMMELMHG, string PKFFAOENGEL)
	{
		IPHOOGNNKBI.text = BGFLMMELMHG;
		OPCEBOGODAP.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>().text = PKFFAOENGEL;
	}

	public NDBKOALLNPJ(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("story/StoryChapterRewardItemV2.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
		MOLLBAIAKEA = new List<MJHJCPICCOD>();
		MHCKECCEIAH.DCCGIKDBLPO(OPCEBOGODAP).onClick = MMHBFKKCKCJ;
		OPCEBOGODAP.forbidRedundantClick = true;
	}

	public void FKMOPLFDHKC(Action<int> JJKNCOLEFOO)
	{
		BIFACKGDONA = JJKNCOLEFOO;
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDAFFBKLJLD = EBPOFLJGDIC.GMBACJEEACH<Text>("txtNum");
		FNJBCHEKNKP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("transUnFinish");
		POJNPJPABKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("transFinish");
		OPCEBOGODAP = EBPOFLJGDIC.GMBACJEEACH<Button>("transReceive");
		EKLHDNDOBON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("transItemList");
		IPHOOGNNKBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnFinish");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
	}

	public void LPPAJJGAGKC(HLKODPCMKNO.NFGFNIEFFNF DCNCKLOKFJM)
	{
		FNJBCHEKNKP.gameObject.JMHGAPHAOEO(DCNCKLOKFJM == HLKODPCMKNO.NFGFNIEFFNF.UnFinish);
		OPCEBOGODAP.gameObject.JMHGAPHAOEO(DCNCKLOKFJM == HLKODPCMKNO.NFGFNIEFFNF.Receive);
		POJNPJPABKE.gameObject.JMHGAPHAOEO(DCNCKLOKFJM == HLKODPCMKNO.NFGFNIEFFNF.Finish);
	}

	private void MMHBFKKCKCJ(GameObject PJIBLJBPEAO)
	{
		BIFACKGDONA?.Invoke(GBFDGLCHEBG);
	}
}
