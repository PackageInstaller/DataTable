using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPKPECDNJMO
{
	[CompilerGenerated]
	private sealed class OHHFMEKPFDA
	{
		public MPKPECDNJMO _003C_003E4__this;

		public Action<uint> clickGunItem;

		public List<uint> items;

		public OHHFMEKPFDA()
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

		internal void PDBCHIGAAGO(int pre, int next)
		{
			if (IKNJDCOHGPN.GMBACJEEACH().DOBPJKAEKBP.IHPPHDNAJBJ())
			{
				AGAKLCLLJEN.FPNPPHIPMGF(_003C_003E4__this.LKCDBAIEFKO, ECACABAAFDJ: true);
			}
			else
			{
				AGAKLCLLJEN.FPNPPHIPMGF(_003C_003E4__this.ENIHGNMFCMH, ECACABAAFDJ: true);
			}
			clickGunItem?.Invoke(items.get_Item(next));
		}
	}

	private readonly global::HPDPDBICJFG<HNDDJFAPHDB> MJPGHMECBDF = new global::HPDPDBICJFG<HNDDJFAPHDB>();

	private Action PDPLIOIBFJL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button ENIHGNMFCMH;

	private Button LKCDBAIEFKO;

	private ScrollListChild OBMPBOHLIOG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(ENIHGNMFCMH, NNDJMBLBNID);
		AGAKLCLLJEN.IHDPIKDLLLP(LKCDBAIEFKO, NNDJMBLBNID);
		MJPGHMECBDF.GCOIBHGFMOC();
		OBMPBOHLIOG.PNIJEOPHBEE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		OBMPBOHLIOG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Item");
	}

	public void LPGHBBNLIFA(List<uint> FJCKKPPFOEF, Action<uint> GPMDPCKNAIP, Action PDPLIOIBFJL)
	{
		OHHFMEKPFDA CS_0024_003C_003E8__locals9 = new OHHFMEKPFDA();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.clickGunItem = GPMDPCKNAIP;
		CS_0024_003C_003E8__locals9.items = FJCKKPPFOEF;
		this.PDPLIOIBFJL = PDPLIOIBFJL;
		for (int i = 0; i < CS_0024_003C_003E8__locals9.items.Count; i++)
		{
			uint dCLGHCDMDLC = CS_0024_003C_003E8__locals9.items.get_Item(i);
			HNDDJFAPHDB hNDDJFAPHDB = new HNDDJFAPHDB(OBMPBOHLIOG.JBJILGPFMHJ() as RectTransform);
			hNDDJFAPHDB.PKBKGFGNFBL(dCLGHCDMDLC);
			hNDDJFAPHDB.OOBMAFNFHCM();
			MJPGHMECBDF.EFODBKIKGHK(hNDDJFAPHDB);
		}
		MJPGHMECBDF.LFGFNNMLBCC((int pre, int next) =>
		{
			if (IKNJDCOHGPN.GMBACJEEACH().DOBPJKAEKBP.IHPPHDNAJBJ())
			{
				AGAKLCLLJEN.FPNPPHIPMGF(CS_0024_003C_003E8__locals9._003C_003E4__this.LKCDBAIEFKO, ECACABAAFDJ: true);
			}
			else
			{
				AGAKLCLLJEN.FPNPPHIPMGF(CS_0024_003C_003E8__locals9._003C_003E4__this.ENIHGNMFCMH, ECACABAAFDJ: true);
			}
			CS_0024_003C_003E8__locals9.clickGunItem?.Invoke(CS_0024_003C_003E8__locals9.items.get_Item(next));
		});
	}

	private void NNDJMBLBNID()
	{
		PDPLIOIBFJL?.Invoke();
	}

	public MPKPECDNJMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGAKLCLLJEN.IBMAIAPBOFM(ENIHGNMFCMH, NNDJMBLBNID);
		AGAKLCLLJEN.IBMAIAPBOFM(LKCDBAIEFKO, NNDJMBLBNID);
		AGAKLCLLJEN.FPNPPHIPMGF(ENIHGNMFCMH, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(LKCDBAIEFKO, ECACABAAFDJ: false);
	}
}
