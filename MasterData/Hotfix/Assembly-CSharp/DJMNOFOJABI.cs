using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJMNOFOJABI
{
	private List<MBOMBJPLPNL> ANKBKLELAEJ = new List<MBOMBJPLPNL>();

	private AIFLOBFCICA FHOCMJFNBHH;

	private MADPBNNGJHL LIBJHDKCLGM;

	private List<LuaBindingNew> MFJHJFGGIAB = new List<LuaBindingNew>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private Text DCLHIBHKHKB;

	private Text EHJJHDDOCPM;

	private Text BLEDHPAJHJE;

	private RectTransform HFGHFMJGDEH;

	private RectTransform LLEIEBMJBMC;

	private RectTransform APLBEHGHFGC;

	private RectTransform AEJDEKFAIHJ;

	public void LFILIJGGCCL(AIFLOBFCICA DGGPDBFJIDJ)
	{
		if (DGGPDBFJIDJ == null)
		{
			return;
		}
		AEJDEKFAIHJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		EGPFLLNFIFN(JMIBAFKJDJF: true);
		for (int i = 0; i < DGGPDBFJIDJ.IBIIFDICNLL.Count; i++)
		{
			LuaBindingNew luaBindingNew = null;
			if (MFJHJFGGIAB.Count <= i)
			{
				luaBindingNew = Object.Instantiate(AEJDEKFAIHJ.gameObject, AEJDEKFAIHJ.parent).GetComponent<LuaBindingNew>();
				if (luaBindingNew == null)
				{
					break;
				}
				MFJHJFGGIAB.Add(luaBindingNew);
			}
			else
			{
				luaBindingNew = MFJHJFGGIAB.get_Item(i);
			}
			Text text = luaBindingNew.GMBACJEEACH<Text>("mText_Name");
			if (text != null)
			{
				text.text = AccountNetCmdHandler.MBOFIKPHPBM(DGGPDBFJIDJ.IBIIFDICNLL[i])?.MOLMKCBPIAH;
				luaBindingNew.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		for (int j = DGGPDBFJIDJ.IBIIFDICNLL.Count; j < MFJHJFGGIAB.Count; j++)
		{
			MFJHJFGGIAB.get_Item(j).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void PKBKGFGNFBL(uint MCGAGLHLLPG, string IJJEMNECEBM, List<MFGKAOKKJKG> LGEHPHLDANM, bool MIEOHLEINND)
	{
		LIBJHDKCLGM = LKPKEOCIFAI.CBOFGDAIMPP.GetDataById(MCGAGLHLLPG);
		AEAEMNGPIFA.text = IJJEMNECEBM;
		MAEEKCIBDJE(JMIBAFKJDJF: true);
		for (int i = 0; i < LGEHPHLDANM.Count; i++)
		{
			MBOMBJPLPNL mBOMBJPLPNL = null;
			if (i >= ANKBKLELAEJ.Count)
			{
				mBOMBJPLPNL = new MBOMBJPLPNL(Object.Instantiate(LLEIEBMJBMC, HFGHFMJGDEH));
				ANKBKLELAEJ.Add(mBOMBJPLPNL);
			}
			else
			{
				mBOMBJPLPNL = ANKBKLELAEJ.get_Item(i);
			}
			mBOMBJPLPNL.AGHHMENBCAK(IDJOLHPECMD: true);
			JHCFGJPMEPJ aGIAEBKPEIM = null;
			switch (LGEHPHLDANM.get_Item(i).BPFEPODOAGF)
			{
			case 1u:
				aGIAEBKPEIM = LIBJHDKCLGM.FDOIOMELPJK;
				break;
			case 2u:
				aGIAEBKPEIM = LIBJHDKCLGM.KNAPPOIOCJC;
				break;
			case 3u:
				aGIAEBKPEIM = LIBJHDKCLGM.BEHIDLJNABC;
				break;
			}
			mBOMBJPLPNL.PKBKGFGNFBL(LGEHPHLDANM.get_Item(i), aGIAEBKPEIM, LGEHPHLDANM.get_Item(i).BPFEPODOAGF, MIEOHLEINND);
		}
		for (int j = LGEHPHLDANM.Count; j < ANKBKLELAEJ.Count; j++)
		{
			ANKBKLELAEJ.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void MAEEKCIBDJE(bool JMIBAFKJDJF)
	{
		AEAEMNGPIFA.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void EGPFLLNFIFN(bool JMIBAFKJDJF)
	{
		APLBEHGHFGC.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void PKBKGFGNFBL(List<HFPBIIGAJOD> HGPOKBEFFFF, string IJJEMNECEBM, bool MIEOHLEINND)
	{
		AEAEMNGPIFA.text = IJJEMNECEBM;
		for (int i = 0; i < HGPOKBEFFFF.Count; i++)
		{
			MBOMBJPLPNL mBOMBJPLPNL = null;
			if (i >= ANKBKLELAEJ.Count)
			{
				mBOMBJPLPNL = new MBOMBJPLPNL(Object.Instantiate(LLEIEBMJBMC, HFGHFMJGDEH));
				ANKBKLELAEJ.Add(mBOMBJPLPNL);
			}
			else
			{
				mBOMBJPLPNL = ANKBKLELAEJ.get_Item(i);
			}
			mBOMBJPLPNL.DDLGPHJIAEE(HGPOKBEFFFF.get_Item(i), MIEOHLEINND);
			mBOMBJPLPNL.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		for (int j = HGPOKBEFFFF.Count; j < ANKBKLELAEJ.Count; j++)
		{
			ANKBKLELAEJ.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HHKCABHHFNM(bool JMIBAFKJDJF)
	{
		for (int i = 0; i < ANKBKLELAEJ.Count; i++)
		{
			ANKBKLELAEJ.get_Item(i).AGHHMENBCAK(JMIBAFKJDJF);
		}
	}

	public DJMNOFOJABI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LLEIEBMJBMC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < ANKBKLELAEJ.Count; i++)
		{
			ANKBKLELAEJ.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < MFJHJFGGIAB.Count; j++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(MFJHJFGGIAB.get_Item(j).transform);
		}
		ANKBKLELAEJ.Clear();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		BLEDHPAJHJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum_1");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		LLEIEBMJBMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUpdatesTime");
		APLBEHGHFGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnReward");
		AEJDEKFAIHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnRewardTime");
	}
}
