using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCIGIBOGDGA
{
	private List<MJHJCPICCOD> LBGGNIGGPEA = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KCDGAIEEALN;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private ScrollListChild PGKGGJBDDKI;

	private ScrollListChild FLEOPMJPINI;

	private Animator BDOHHLOOFPP;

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
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PGKGGJBDDKI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem1");
		FLEOPMJPINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem2");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public DCIGIBOGDGA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint ALILHFIFOGH, uint AMBEGJFIDFJ, int LLHOLOLDGHL)
	{
		uint num = Singleton<DJPFBGFCPHG>.Instance.MGNFANHMHDK(AMBEGJFIDFJ);
		BDOHHLOOFPP.SetBool("Now", ALILHFIFOGH == num);
		KCDGAIEEALN.text = LLHOLOLDGHL.ToString();
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(ALILHFIFOGH);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		ALECGJNLLNK.text = Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(ALILHFIFOGH, AMBEGJFIDFJ);
		DJPFBGFCPHG.HCLIOCKFDBN hCLIOCKFDBN = DJPFBGFCPHG.HCLIOCKFDBN.CanNotReceive;
		if (ALILHFIFOGH == num)
		{
			hCLIOCKFDBN = Singleton<DJPFBGFCPHG>.Instance.KKLNCPLMLMM(AMBEGJFIDFJ);
		}
		PNNLADICLEM pNNLADICLEM = Singleton<DJPFBGFCPHG>.Instance.HOOINNPIBLL(ALILHFIFOGH, AMBEGJFIDFJ);
		string kLBMEOMAFIA = "";
		switch (LLHOLOLDGHL)
		{
		case 1:
			kLBMEOMAFIA = pNNLADICLEM.DFIPPKOLGFJ;
			break;
		case 2:
			kLBMEOMAFIA = pNNLADICLEM.KEJCDDIFOIN;
			break;
		case 3:
			kLBMEOMAFIA = pNNLADICLEM.FJDKJMEGKMA;
			break;
		}
		Dictionary<uint, uint> dictionary = kLBMEOMAFIA.EMMANJGGEMM();
		List<uint> list = dictionary.Keys.ToList();
		list.Sort();
		foreach (MJHJCPICCOD item in LBGGNIGGPEA)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < LBGGNIGGPEA.Count)
			{
				mJHJCPICCOD = LBGGNIGGPEA.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FLEOPMJPINI.GHHMGPGKEBD());
				LBGGNIGGPEA.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), (int)dictionary.get_Item(list.get_Item(i)), 0L);
			mJHJCPICCOD.FJMNGEOGJKF(hCLIOCKFDBN == DJPFBGFCPHG.HCLIOCKFDBN.Finished);
		}
	}
}
