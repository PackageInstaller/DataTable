using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBDMLIIENOC
{
	[CompilerGenerated]
	private sealed class NKHFAPLNLLM
	{
		public Action<BBDMLIIENOC> onClick;

		public BBDMLIIENOC _003C_003E4__this;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(_003C_003E4__this);
			_003C_003E4__this.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		}

		public NKHFAPLNLLM()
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

	public HCHOJALMNCF.EFDKNOOAEHA NLCEOGLCJCH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OHDCOJBEFMG;

	private Image LMOJAIEHJMC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	public void MHEEICBDOEE()
	{
	}

	public BBDMLIIENOC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void PKBKGFGNFBL(HCHOJALMNCF.EFDKNOOAEHA GGFKMNJJDLE, Action<BBDMLIIENOC> FAPMMFAGJFE)
	{
		NKHFAPLNLLM CS_0024_003C_003E8__locals5 = new NKHFAPLNLLM();
		CS_0024_003C_003E8__locals5.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		NLCEOGLCJCH = GGFKMNJJDLE;
		string pPLJJKBFGDO = "Img_ESQuest_Type_1";
		string text = "";
		switch (GGFKMNJJDLE)
		{
		case HCHOJALMNCF.EFDKNOOAEHA.All:
			pPLJJKBFGDO = "Img_ESQuest_Type_1";
			break;
		case HCHOJALMNCF.EFDKNOOAEHA.Acceptable:
			pPLJJKBFGDO = "Img_ESQuest_Type_2";
			text = HOMJKCMHFCE.OEFJKLGKDEC(2007046);
			break;
		case HCHOJALMNCF.EFDKNOOAEHA.Doing:
			pPLJJKBFGDO = "Img_ESQuest_Type_3";
			text = HOMJKCMHFCE.OEFJKLGKDEC(2007047);
			break;
		}
		LMOJAIEHJMC.sprite = APCFNMEIDEM.EBHDBNMGPPG(pPLJJKBFGDO);
		DCLHIBHKHKB.text = text;
		MHCKECCEIAH.DCCGIKDBLPO(OHDCOJBEFMG).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals5.onClick?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
			CS_0024_003C_003E8__locals5._003C_003E4__this.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		};
	}

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		OHDCOJBEFMG.interactable = !BBIDFCCAKMM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OHDCOJBEFMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESPlayerQuestTypeTabItem");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}
}
