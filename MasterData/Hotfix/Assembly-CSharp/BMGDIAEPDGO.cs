using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMGDIAEPDGO
{
	private uint INGBEEDBENB;

	private Action<uint> LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LLPGKNLCPBO;

	private RectTransform GMJGMENDLDL;

	private RectTransform HDNOCBKKKCH;

	private GFButton FKFGJKJBHMG;

	private Text ALECGJNLLNK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LLPGKNLCPBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ongoing");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FKFGJKJBHMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GuildWarEventDetailsTabItem");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void DBBPPHOCLEC()
	{
		int num = Singleton<DJPFBGFCPHG>.Instance.PPJGBEINDKE(INGBEEDBENB);
		int iPHIGCPAMGO = ((LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(INGBEEDBENB).PAPJDGEPNMB == 3) ? 399407 : 399408);
		int num2 = Singleton<DJPFBGFCPHG>.Instance.BMBMOFINJCL(INGBEEDBENB);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), $"{num}-{num2:D2}");
	}

	public BMGDIAEPDGO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FKFGJKJBHMG).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke(INGBEEDBENB);
		};
		LPPAJJGAGKC(DJPFBGFCPHG.IHPBLDMPKBK.None);
		LIGEKHLIBHL(JGOFOKFGDKI: false);
	}

	public void LPPAJJGAGKC(DJPFBGFCPHG.IHPBLDMPKBK DCNCKLOKFJM)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(DCNCKLOKFJM == DJPFBGFCPHG.IHPBLDMPKBK.Tip);
		GMJGMENDLDL.KJKHOEOBEPE(DCNCKLOKFJM == DJPFBGFCPHG.IHPBLDMPKBK.Completed);
		LLPGKNLCPBO.KJKHOEOBEPE(DCNCKLOKFJM == DJPFBGFCPHG.IHPBLDMPKBK.OnGoing);
	}

	public uint PGKAABPEEII()
	{
		return INGBEEDBENB;
	}

	public void PKBKGFGNFBL(uint IPOPMAMCKGL, Action<uint> JJKNCOLEFOO)
	{
		INGBEEDBENB = IPOPMAMCKGL;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		DBBPPHOCLEC();
		LPPAJJGAGKC(DMKHCGCPAEM());
	}

	public void MHEEICBDOEE()
	{
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		FKFGJKJBHMG.interactable = !JGOFOKFGDKI;
	}

	public DJPFBGFCPHG.IHPBLDMPKBK DMKHCGCPAEM()
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(INGBEEDBENB);
		if (dataById == null)
		{
			return DJPFBGFCPHG.IHPBLDMPKBK.None;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (uint item in dataById.NBLHJDLOIOB)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.FOFHINNBJCC(item))
			{
				bool flag4 = Singleton<DJPFBGFCPHG>.Instance.IOCNINNDEBH(item);
				if (flag4 && !Singleton<DJPFBGFCPHG>.Instance.KBPCLJEIBPM(item))
				{
					return DJPFBGFCPHG.IHPBLDMPKBK.Tip;
				}
				flag2 |= flag4;
				if (!Singleton<DJPFBGFCPHG>.Instance.CEFOBMFBKGB(item))
				{
					flag = flag || !flag4;
				}
				if (flag4)
				{
					flag3 |= Singleton<DJPFBGFCPHG>.Instance.IHBBLDEIPBE(item);
				}
			}
		}
		flag = !flag3 & flag;
		if (!flag2)
		{
			return DJPFBGFCPHG.IHPBLDMPKBK.None;
		}
		if (flag)
		{
			if (dataById.PAPJDGEPNMB != 3)
			{
				return DJPFBGFCPHG.IHPBLDMPKBK.OnGoing;
			}
			return DJPFBGFCPHG.IHPBLDMPKBK.None;
		}
		return DJPFBGFCPHG.IHPBLDMPKBK.Completed;
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke(INGBEEDBENB);
	}
}
