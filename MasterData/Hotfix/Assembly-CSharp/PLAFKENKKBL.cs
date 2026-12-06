using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLAFKENKKBL
{
	[CompilerGenerated]
	private sealed class NNLHMGEMDHC
	{
		public PLAFKENKKBL _003C_003E4__this;

		public Action<FBGCLIOMHED> clickGunItem;

		public List<FBGCLIOMHED> guns;

		internal void PDBCHIGAAGO(int pre, int next)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(_003C_003E4__this.ENIHGNMFCMH, ECACABAAFDJ: true);
			clickGunItem?.Invoke(guns.get_Item(next));
		}

		public NNLHMGEMDHC()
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

	private readonly global::HPDPDBICJFG<NLNNPCHNAHO> MJPGHMECBDF = new global::HPDPDBICJFG<NLNNPCHNAHO>();

	private Action PDPLIOIBFJL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button ENIHGNMFCMH;

	private ScrollListChild CMONGCKLGBJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PLAFKENKKBL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGAKLCLLJEN.IBMAIAPBOFM(ENIHGNMFCMH, NNDJMBLBNID);
		AGAKLCLLJEN.FPNPPHIPMGF(ENIHGNMFCMH, ECACABAAFDJ: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		CMONGCKLGBJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Char");
	}

	public void MHEEICBDOEE()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(ENIHGNMFCMH, NNDJMBLBNID);
		MJPGHMECBDF.GCOIBHGFMOC();
		CMONGCKLGBJ.PNIJEOPHBEE();
	}

	public void LPGHBBNLIFA(List<FBGCLIOMHED> MJBCLIGOCKL, Action<FBGCLIOMHED> GPMDPCKNAIP, Action PDPLIOIBFJL, uint PCLAANFNHBN)
	{
		NNLHMGEMDHC CS_0024_003C_003E8__locals8 = new NNLHMGEMDHC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.clickGunItem = GPMDPCKNAIP;
		CS_0024_003C_003E8__locals8.guns = MJBCLIGOCKL;
		this.PDPLIOIBFJL = PDPLIOIBFJL;
		for (int i = 0; i < CS_0024_003C_003E8__locals8.guns.Count; i++)
		{
			FBGCLIOMHED aHIMLLJCLLP = CS_0024_003C_003E8__locals8.guns.get_Item(i);
			NLNNPCHNAHO nLNNPCHNAHO = new NLNNPCHNAHO(CMONGCKLGBJ.JBJILGPFMHJ() as RectTransform);
			nLNNPCHNAHO.LPGHBBNLIFA(aHIMLLJCLLP, PCLAANFNHBN);
			MJPGHMECBDF.EFODBKIKGHK(nLNNPCHNAHO);
		}
		MJPGHMECBDF.LFGFNNMLBCC((int pre, int next) =>
		{
			AGAKLCLLJEN.FPNPPHIPMGF(CS_0024_003C_003E8__locals8._003C_003E4__this.ENIHGNMFCMH, ECACABAAFDJ: true);
			CS_0024_003C_003E8__locals8.clickGunItem?.Invoke(CS_0024_003C_003E8__locals8.guns.get_Item(next));
		});
	}

	private void NNDJMBLBNID()
	{
		PDPLIOIBFJL?.Invoke();
	}
}
