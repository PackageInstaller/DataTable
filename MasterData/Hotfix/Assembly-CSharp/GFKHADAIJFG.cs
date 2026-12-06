using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFKHADAIJFG
{
	private List<uint> ONMCEKINEND = new List<uint>();

	private List<int> CMEMMMLKMOC = new List<int>();

	private PNJFNFMIEAA MIAFGJHLGMJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private SuperGridScrollerController CMKMNMPAKDE;

	public GFKHADAIJFG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		ODCPCCFKEHB obj = FJBGLHBOJJI.DMLAAAJAFLL as ODCPCCFKEHB;
		obj.PKBKGFGNFBL(ONMCEKINEND.get_Item(JFDBEBMJNEE), CMEMMMLKMOC.get_Item(JFDBEBMJNEE));
		obj.OEHACFHOMIH(MIAFGJHLGMJ == PNJFNFMIEAA.Received);
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		ODCPCCFKEHB iMBDBDFDNLH = new ODCPCCFKEHB(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	public void PKBKGFGNFBL(uint IKFDAONOKLM)
	{
		MIAFGJHLGMJ = Singleton<MHJIIPMGNOD>.Instance.HKHOPHKBBJC(IKFDAONOKLM);
		FDAIFEJKFKN dataById = LKPKEOCIFAI.ICBIMCMNNAP.GetDataById(IKFDAONOKLM);
		AMFPGGLMNAH.text = HOMJKCMHFCE.OEFJKLGKDEC(2014013) + dataById.IFBNBJDBGCH;
		ONMCEKINEND.Clear();
		foreach (KeyValuePair<uint, uint> item in dataById.AGIAEBKPEIM)
		{
			ONMCEKINEND.Add(item.Key);
		}
		ONMCEKINEND.Sort();
		CMEMMMLKMOC.Clear();
		foreach (uint item2 in ONMCEKINEND)
		{
			CMEMMMLKMOC.Add((int)dataById.AGIAEBKPEIM[item2]);
		}
		CMKMNMPAKDE.NDHGHLJMJKB = ONMCEKINEND.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}
}
