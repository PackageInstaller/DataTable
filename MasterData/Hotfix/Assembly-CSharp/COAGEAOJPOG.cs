using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COAGEAOJPOG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, PJJAFEOKILO
{
	public enum JBNOFAEGLPA
	{
		Chip,
		Max
	}

	private IHKBMNNOLAO FOGFPHJIJKM;

	private Button CHACLAKJJDD;

	private RectTransform JHAKKFMENKC;

	private ScrollListChild DOHICHGDIPN;

	private Text MFMBPNHLAEB;

	private Text FAPBMGANLME;

	private Image GFJBDHLCEBH;

	private Image CKNAKMOAADN;

	public EBPKBHDNPAA HMOGIPGGFNK(int JFDBEBMJNEE, Action<int> PLCGFDNJJPI)
	{
		FADFLBJMJCN fADFLBJMJCN = new FADFLBJMJCN
		{
			JGHOMMNALCB = JFDBEBMJNEE,
			BPNKIHNBAED = PLCGFDNJJPI
		};
		if (JFDBEBMJNEE == 0)
		{
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(910001);
		}
		return new AGOFPLGPKPD(DOHICHGDIPN.GHHMGPGKEBD(), fADFLBJMJCN);
	}

	private void HKKENFBBLHD()
	{
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PEFEECLIDJG()
	{
		if (CHACLAKJJDD != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(CHACLAKJJDD).onClick = NNHIIEKMBGE;
		}
	}

	protected override void FALCDMCOLAO()
	{
		if (FOGFPHJIJKM != null)
		{
			FOGFPHJIJKM.GCOIBHGFMOC();
		}
	}

	public COAGEAOJPOG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public bool PGHPBNJJMKG(int JFDBEBMJNEE)
	{
		return true;
	}

	protected override void HEIOIBOCHLK()
	{
	}

	private void CABFAEFNFJI()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CHACLAKJJDD = componentInChildren.GMBACJEEACH<Button>("mBtn_Back");
		JHAKKFMENKC = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Right");
		DOHICHGDIPN = componentInChildren.GMBACJEEACH<ScrollListChild>("mSCL_Tab");
		MFMBPNHLAEB = componentInChildren.GMBACJEEACH<Text>("mText_Item1");
		FAPBMGANLME = componentInChildren.GMBACJEEACH<Text>("mText_Item2");
		GFJBDHLCEBH = componentInChildren.GMBACJEEACH<Image>("mImage_Item1");
		CKNAKMOAADN = componentInChildren.GMBACJEEACH<Image>("mImage_Item2");
	}

	public EHOJMFPOCAE ALLDAOKAPFO(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE == 0)
		{
			return new NOBAIJNKAGP(JHAKKFMENKC);
		}
		return null;
	}

	protected override void FAGHHFMMNLH()
	{
		CABFAEFNFJI();
		PEFEECLIDJG();
		HKKENFBBLHD();
		FOGFPHJIJKM = new IHKBMNNOLAO(this, 1, 0);
	}

	public void LFOBCGNGCPB(int JFDBEBMJNEE, EBPKBHDNPAA PBBKBPAENPO, EBPKBHDNPAA OCCJEANKFBN)
	{
	}
}
