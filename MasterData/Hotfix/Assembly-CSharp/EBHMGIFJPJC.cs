using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBHMGIFJPJC
{
	[CompilerGenerated]
	private sealed class HBLJMOEMAEK
	{
		public Action<EBHMGIFJPJC> clickReduce;

		public EBHMGIFJPJC _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			clickReduce?.Invoke(_003C_003E4__this);
		}

		public HBLJMOEMAEK()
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

	private Action<EBHMGIFJPJC> PKKOPOBBDEK;

	private uint PJKJJMPGAJL;

	private int NCDEKEPNEAA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton LEOGAEKLFIH;

	private Button DBGMIKIGDAK;

	private RectTransform MLIFOADNEJB;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform MPIJNJIAOMB;

	private Image GCLAMIDCKEG;

	public uint HFECNFHCGGM => PJKJJMPGAJL;

	public int IPOMMNGHBKE => NCDEKEPNEAA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LEOGAEKLFIH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyCookFoodAddItem");
		DBGMIKIGDAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpReduce");
		MLIFOADNEJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reduce");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		MPIJNJIAOMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Add");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void OKNCGABDJBA()
	{
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		MPIJNJIAOMB.KJKHOEOBEPE(JLDANEKNAAH: true);
		MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCLAMIDCKEG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void PKBKGFGNFBL(int GNGJHBFEKMI, uint KOKKEMABOMA, int CLAJAFLEIKJ, int DOBDEGELOOC, bool LPGHEPDPNJK, Action<EBHMGIFJPJC> JJGPOGKNBJJ = null)
	{
		HBLJMOEMAEK CS_0024_003C_003E8__locals5 = new HBLJMOEMAEK();
		CS_0024_003C_003E8__locals5.clickReduce = JJGPOGKNBJJ;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		NCDEKEPNEAA = GNGJHBFEKMI;
		PJKJJMPGAJL = KOKKEMABOMA;
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		MPIJNJIAOMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCLAMIDCKEG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		PKKOPOBBDEK = CS_0024_003C_003E8__locals5.clickReduce;
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
		DOBDEGELOOC = Math.Max(DOBDEGELOOC, 0);
		ALECGJNLLNK.text = ((CLAJAFLEIKJ > DOBDEGELOOC) ? $"<color=#FF5E41>{DOBDEGELOOC}/{CLAJAFLEIKJ}</color>" : $"{DOBDEGELOOC}/{CLAJAFLEIKJ}");
		LEOGAEKLFIH.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals5.clickReduce?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
		});
		ALECGJNLLNK.transform.parent.KJKHOEOBEPE(LPGHEPDPNJK);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EBHMGIFJPJC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DBGMIKIGDAK.ABKMCKCGHPF(LONBBKFIMID);
	}

	public void MHEEICBDOEE()
	{
	}

	public void CMPGDPKFKDD()
	{
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		MPIJNJIAOMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCLAMIDCKEG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void LONBBKFIMID()
	{
		PKKOPOBBDEK?.Invoke(this);
	}
}
