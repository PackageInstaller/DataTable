using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JIEDAACABGC
{
	private List<MJHJCPICCOD> LMONCBPPNJA = new List<MJHJCPICCOD>();

	private HAJPDBCPEJG AMNLAPCHKLM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform JDNIKOMNPDF;

	private Button NMLEDDFACCG;

	private RectTransform GKDDENBLEGI;

	private Text GAIMALEKKHI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(HAJPDBCPEJG DMLAAAJAFLL)
	{
		AMNLAPCHKLM = DMLAAAJAFLL;
		GAIMALEKKHI.text = $"{DMLAAAJAFLL.HBKAGACFDJP.ToString():D2}";
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, DMLAAAJAFLL.IHCHOJFOAAJ);
		JDNIKOMNPDF.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		NMLEDDFACCG.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		GKDDENBLEGI.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		int num = 0;
		List<uint> list = DMLAAAJAFLL.EMPMEEGDDMO.Keys.ToList();
		list.Sort();
		foreach (uint item in list)
		{
			uint iNBEPFFJIJG = DMLAAAJAFLL.EMPMEEGDDMO[item];
			if (LMONCBPPNJA.Count <= num)
			{
				LMONCBPPNJA.Add(new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(item);
			LMONCBPPNJA.get_Item(num).AGBIEHDPONB(oEDJAIAEONJ, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			LMONCBPPNJA.get_Item(num).OEHACFHOMIH(pNJFNFMIEAA == PNJFNFMIEAA.Received);
			num++;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void ABKEHLDNPFD(GameObject PJIBLJBPEAO)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, AMNLAPCHKLM.IHCHOJFOAAJ, (int code) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JDNIKOMNPDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnComplete");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		GAIMALEKKHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextLv");
	}

	public JIEDAACABGC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = ABKEHLDNPFD;
	}
}
