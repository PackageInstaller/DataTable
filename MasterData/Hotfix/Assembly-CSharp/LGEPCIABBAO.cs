using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LGEPCIABBAO : LAFHHMMEIFI
{
	private List<FLJDHHHJBGE> GOFEHDHDGLO = new List<FLJDHHHJBGE>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NAOJFEMEPIJ;

	private Text LALKKEHDAJD;

	private ScrollListChild JMAMFDKMCBM;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void BNACCIHFDLJ()
	{
		List<GGJFNNLNFCH> list = LKPKEOCIFAI.LAPCJNJBBLM.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GGJFNNLNFCH oHOBGIGFMNL = list.get_Item(i);
			FLJDHHHJBGE fLJDHHHJBGE;
			if (GOFEHDHDGLO.Count <= i)
			{
				fLJDHHHJBGE = new FLJDHHHJBGE(JMAMFDKMCBM.GHHMGPGKEBD());
				GOFEHDHDGLO.Add(fLJDHHHJBGE);
			}
			else
			{
				fLJDHHHJBGE = GOFEHDHDGLO.get_Item(i);
			}
			fLJDHHHJBGE.PKBKGFGNFBL(oHOBGIGFMNL);
		}
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = IILMGAEPFGL;
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OOGCGBKHKNN();
	}

	private void IILMGAEPFGL(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			uint num = uint.Parse(HOMJKCMHFCE.OMFPOKKFHHO(uint.Parse(LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL).BIHHIMKLKGC)).DPPENLJMBCA);
			uint gLMHFKJLMDP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num).AFALBEJNOGK;
			IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
			{
				GLMHFKJLMDP = gLMHFKJLMDP,
				NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIClothesPreview,
				OPKMALFJPLH = num
			};
			FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(gLMHFKJLMDP, num, jKDLNFGCMHA);
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
		}
	}

	public LGEPCIABBAO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		LALKKEHDAJD.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		OJEBPCEDGBL();
		BNACCIHFDLJ();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		LALKKEHDAJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextAcName");
		JMAMFDKMCBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTargetList");
	}

	private void OOGCGBKHKNN()
	{
		for (int num = GOFEHDHDGLO.Count - 1; num >= 0; num--)
		{
			GOFEHDHDGLO.get_Item(num).MHEEICBDOEE();
		}
		GOFEHDHDGLO.Clear();
	}
}
