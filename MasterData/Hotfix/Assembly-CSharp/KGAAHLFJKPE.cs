using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGAAHLFJKPE
{
	[CompilerGenerated]
	private sealed class KFJKJNCCLPJ
	{
		public Action<uint> onClick;

		public OGLMIDJKPFM data;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.Invoke(data.CBLHHMLLKCE);
		}

		public KFJKJNCCLPJ()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private Text PNKBEIFEHIH;

	private GFButton HJJAJDEFHFF;

	private Button NMLEDDFACCG;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform JDNIKOMNPDF;

	private RectTransform GKDDENBLEGI;

	private RectTransform OLOGEPBAGOD;

	public void PKBKGFGNFBL(OGLMIDJKPFM DMLAAAJAFLL, Action<uint> FAPMMFAGJFE = null)
	{
		KFJKJNCCLPJ CS_0024_003C_003E8__locals9 = new KFJKJNCCLPJ();
		CS_0024_003C_003E8__locals9.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals9.data = DMLAAAJAFLL;
		GAPBBEOBNKF.text = CS_0024_003C_003E8__locals9.data.CBLHHMLLKCE.ToString();
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9.onClick?.Invoke(CS_0024_003C_003E8__locals9.data.CBLHHMLLKCE);
		};
		FAALMOIFKAC.PNIJEOPHBEE();
		for (int num = 0; num < CS_0024_003C_003E8__locals9.data.LIPOMOGFIOP.OMLJOLDNBOE.Count; num++)
		{
			new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ()).OEFDOBHINHI(CS_0024_003C_003E8__locals9.data.LIPOMOGFIOP.OMLJOLDNBOE[num], (int)CS_0024_003C_003E8__locals9.data.LIPOMOGFIOP.DNKINNAGKKE[num], 0L);
		}
		switch (Singleton<KCCEOAPFOEH>.Instance.MNFKPNIJELL(CS_0024_003C_003E8__locals9.data.CBLHHMLLKCE))
		{
		case KCCEOAPFOEH.JAHPGAOJJPF.NotAchieved:
			JDNIKOMNPDF.KJKHOEOBEPE(JLDANEKNAAH: true);
			OLOGEPBAGOD.KJKHOEOBEPE(JLDANEKNAAH: false);
			GKDDENBLEGI.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case KCCEOAPFOEH.JAHPGAOJJPF.Received:
			JDNIKOMNPDF.KJKHOEOBEPE(JLDANEKNAAH: false);
			OLOGEPBAGOD.KJKHOEOBEPE(JLDANEKNAAH: false);
			GKDDENBLEGI.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case KCCEOAPFOEH.JAHPGAOJJPF.CanClaimed:
			JDNIKOMNPDF.KJKHOEOBEPE(JLDANEKNAAH: false);
			OLOGEPBAGOD.KJKHOEOBEPE(JLDANEKNAAH: true);
			GKDDENBLEGI.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KGAAHLFJKPE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PNKBEIFEHIH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_Time");
		HJJAJDEFHFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComBtn3ItemR");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JDNIKOMNPDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnComplete");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
	}
}
