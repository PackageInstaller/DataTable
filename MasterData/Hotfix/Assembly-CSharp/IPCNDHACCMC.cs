using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPCNDHACCMC
{
	private Action<IPCNDHACCMC> PGBMBKHNDAC;

	private OJCKAPJJMJO LCJAIDKJINL;

	private List<MJHJCPICCOD> OEGEFIMONFI = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private Button NMLEDDFACCG;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
	}

	public void MFKLHCJBFMH()
	{
		NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		Singleton<BNBBMLJDNKF>.Instance.ODNPKJJGEEE(LCJAIDKJINL.IHCHOJFOAAJ, (int errorCode) =>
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
		PGBMBKHNDAC(this);
	}

	public void PCHJACLDKCP()
	{
		MFKLHCJBFMH();
		if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < LCJAIDKJINL.KDJGOMNJJDG)
		{
			KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(LCJAIDKJINL.BJHIGAPDGBP))
		{
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public IPCNDHACCMC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = FKKHFNPNKLA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		LCJAIDKJINL = null;
		foreach (MJHJCPICCOD item in OEGEFIMONFI)
		{
			item.MHEEICBDOEE();
		}
		OEGEFIMONFI.Clear();
		if (null != IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(OJCKAPJJMJO ILIEJECHCID, Action<IPCNDHACCMC> PGBMBKHNDAC)
	{
		LCJAIDKJINL = ILIEJECHCID;
		EGGFMCMCMOK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800003), ILIEJECHCID.KDJGOMNJJDG);
		MFKLHCJBFMH();
		if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < ILIEJECHCID.KDJGOMNJJDG)
		{
			KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(ILIEJECHCID.BJHIGAPDGBP))
		{
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (OEGEFIMONFI.Count > 0)
		{
			foreach (MJHJCPICCOD item in OEGEFIMONFI)
			{
				item.MHEEICBDOEE();
			}
			OEGEFIMONFI.Clear();
		}
		foreach (KeyValuePair<uint, uint> item2 in ILIEJECHCID.AGIAEBKPEIM.OrderBy((KeyValuePair<uint, uint> kv) => kv.Key).ToDictionary((KeyValuePair<uint, uint> kv) => kv.Key, (KeyValuePair<uint, uint> kv) => kv.Value))
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(item2.Key, (int)item2.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: true);
			OEGEFIMONFI.Add(mJHJCPICCOD);
		}
		this.PGBMBKHNDAC = PGBMBKHNDAC;
	}
}
