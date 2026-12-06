using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPGGHMKODKD
{
	private List<OKEHCODINGJ> PFHNLBJBFOD;

	public EDIICGIBCKP.JDJKGABBNBB AHOGKOFFDKM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button NKNOLIPPHIB;

	public void KPHHCGJGBJN(ButtonEventTriggerListener.KLCLKGNOJHB PCDBCFPBPPH)
	{
		MHCKECCEIAH.DCCGIKDBLPO(NKNOLIPPHIB).onClick = PCDBCFPBPPH;
	}

	public void OGGCIBGBFGL(string LOFOELMBDBM)
	{
		MDPHBEDHNFI.text = LOFOELMBDBM;
	}

	public void OEDFJDMPDIK(EDIICGIBCKP.JDJKGABBNBB PAPJDGEPNMB)
	{
		AHOGKOFFDKM = PAPJDGEPNMB;
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NKNOLIPPHIB).onClick = null;
	}

	private void ABMPCKACMDK(bool KGLHBNLBMMA)
	{
		if (NKNOLIPPHIB != null && NKNOLIPPHIB.transform.parent != null)
		{
			NKNOLIPPHIB.transform.parent.gameObject.KJKHOEOBEPE(KGLHBNLBMMA);
		}
	}

	public MPGGHMKODKD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ABMPCKACMDK(KGLHBNLBMMA: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IKMCNBHLKMN(List<OKEHCODINGJ> DMLAAAJAFLL)
	{
		PFHNLBJBFOD = DMLAAAJAFLL;
		if (DMLAAAJAFLL.Count <= 1)
		{
			NKNOLIPPHIB.transform.parent.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			ABMPCKACMDK(KGLHBNLBMMA: false);
		}
		else
		{
			bool flag = ResUtils.DEHNAOMANPC(DMLAAAJAFLL);
			ABMPCKACMDK(!flag);
		}
	}

	public void NFHGNOOIHKJ()
	{
		if (PFHNLBJBFOD != null)
		{
			IKMCNBHLKMN(PFHNLBJBFOD);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		NKNOLIPPHIB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Download");
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
		}
	}
}
