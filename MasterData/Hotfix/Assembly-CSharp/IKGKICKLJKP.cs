using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKGKICKLJKP
{
	[CompilerGenerated]
	private sealed class NGKEHFPKEFO
	{
		public IKGKICKLJKP _003C_003E4__this;

		public Action<uint> clickGunItem;

		public List<uint> chips;

		internal void PDBCHIGAAGO(int pre, int next)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(_003C_003E4__this.ENIHGNMFCMH, ECACABAAFDJ: true);
			clickGunItem?.Invoke(chips.get_Item(next));
		}

		public NGKEHFPKEFO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private readonly global::HPDPDBICJFG<IMOBPDCLABK> MJPGHMECBDF = new global::HPDPDBICJFG<IMOBPDCLABK>();

	private Action PDPLIOIBFJL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button ENIHGNMFCMH;

	private ScrollListChild CJMNJGMBOFD;

	public void LPGHBBNLIFA(List<uint> CPLEHGHPINE, Action<uint> GPMDPCKNAIP, Action PDPLIOIBFJL, uint PCLAANFNHBN)
	{
		NGKEHFPKEFO CS_0024_003C_003E8__locals8 = new NGKEHFPKEFO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.clickGunItem = GPMDPCKNAIP;
		CS_0024_003C_003E8__locals8.chips = CPLEHGHPINE;
		this.PDPLIOIBFJL = PDPLIOIBFJL;
		for (int i = 0; i < CS_0024_003C_003E8__locals8.chips.Count; i++)
		{
			uint gNJBJFIDANB = CS_0024_003C_003E8__locals8.chips.get_Item(i);
			IMOBPDCLABK iMOBPDCLABK = new IMOBPDCLABK(CJMNJGMBOFD.JBJILGPFMHJ() as RectTransform);
			iMOBPDCLABK.LPGHBBNLIFA(gNJBJFIDANB, PCLAANFNHBN);
			MJPGHMECBDF.EFODBKIKGHK(iMOBPDCLABK);
		}
		MJPGHMECBDF.LFGFNNMLBCC((int pre, int next) =>
		{
			AGAKLCLLJEN.FPNPPHIPMGF(CS_0024_003C_003E8__locals8._003C_003E4__this.ENIHGNMFCMH, ECACABAAFDJ: true);
			CS_0024_003C_003E8__locals8.clickGunItem?.Invoke(CS_0024_003C_003E8__locals8.chips.get_Item(next));
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		CJMNJGMBOFD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Chip");
	}

	public IKGKICKLJKP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGAKLCLLJEN.IBMAIAPBOFM(ENIHGNMFCMH, NNDJMBLBNID);
		AGAKLCLLJEN.FPNPPHIPMGF(ENIHGNMFCMH, ECACABAAFDJ: false);
	}

	private void NNDJMBLBNID()
	{
		PDPLIOIBFJL?.Invoke();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(ENIHGNMFCMH, NNDJMBLBNID);
		MJPGHMECBDF.GCOIBHGFMOC();
		CJMNJGMBOFD.PNIJEOPHBEE();
	}
}
