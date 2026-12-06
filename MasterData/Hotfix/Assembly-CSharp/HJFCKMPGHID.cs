using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJFCKMPGHID : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LHEJCBEBBJJ
	{
		private List<CanvasGroup> KJJGNMPNNJA = new List<CanvasGroup>();

		private List<Text> MIMFOKPNICO = new List<Text>();

		private RectTransform IIHMKDNGOAA;

		public void MDKOMCBILFG(int JFDBEBMJNEE, float NCAKKBGLALN)
		{
			if (JFDBEBMJNEE >= KJJGNMPNNJA.Count)
			{
				ICGIBJMKKJL.HCACLDKOOCC("目标CanvasGroup缺失,此控件为 是手动指定的 当前{0} need{1}", KJJGNMPNNJA.Count, JFDBEBMJNEE + 1);
				return;
			}
			CanvasGroup canvasGroup = KJJGNMPNNJA.get_Item(JFDBEBMJNEE);
			if (!(null == canvasGroup))
			{
				canvasGroup.alpha = NCAKKBGLALN;
			}
		}

		public void MEGBENKDIPG(int JFDBEBMJNEE, int DMPMMDJONKM, int DFOJMJKMFLP)
		{
			if (JFDBEBMJNEE >= MIMFOKPNICO.Count)
			{
				ICGIBJMKKJL.HCACLDKOOCC("目标文本控件缺失,此控件的Text 是手动指定的 当前{0} need{1}", MIMFOKPNICO.Count, JFDBEBMJNEE + 1);
				return;
			}
			float nCAKKBGLALN = ((DMPMMDJONKM >= DFOJMJKMFLP) ? 0.2f : 1f);
			MDKOMCBILFG(JFDBEBMJNEE, nCAKKBGLALN);
			MIMFOKPNICO.get_Item(JFDBEBMJNEE).text = $"{DMPMMDJONKM}/{DFOJMJKMFLP}";
		}

		public void GDCNKNLNPAN(HJFCKMPGHID NMMILDIJDLE)
		{
			IIHMKDNGOAA = NMMILDIJDLE.GPICAOMKBLA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			KJJGNMPNNJA.Clear();
			KJJGNMPNNJA.Add(component.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Box3"));
			KJJGNMPNNJA.Add(component.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Box2"));
			KJJGNMPNNJA.Add(component.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Box1"));
			MIMFOKPNICO.Clear();
			MIMFOKPNICO.Add(component.GMBACJEEACH<Text>("mText_Num3"));
			MIMFOKPNICO.Add(component.GMBACJEEACH<Text>("mText_Num2"));
			MIMFOKPNICO.Add(component.GMBACJEEACH<Text>("mText_Num1"));
		}

		public void JHKBBAOEMDB(bool ECACABAAFDJ)
		{
			IIHMKDNGOAA.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Text JAEEMNNEDDN;

	private RectTransform KOCKKJICDBP;

	private GrabScreen MGHEEDMCHNN;

	private ScrollListChild DNCGGKIPIMG;

	private TextFit BENCIODCELI;

	private RectTransform GPICAOMKBLA;

	private RectTransform HFGHFMJGDEH;

	private RectTransform HDCELHLFHFB;

	private RectTransform KBJBOKEJGEE;

	private RectTransform ELNFJAGEIFC;

	private RectTransform JBNEPMNPOCA;

	private Text PICEKNEELPJ;

	private Text FEEDMKODPGJ;

	private TextImgColorList JGANDIIOFHM;

	private TextImgColorList CCECGIFHDJN;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	public HJFCKMPGHID(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		JAEEMNNEDDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MapName");
		KOCKKJICDBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Map");
		MGHEEDMCHNN = EBPOFLJGDIC.GMBACJEEACH<GrabScreen>("mGrabScreen_Root");
		DNCGGKIPIMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_CurrencyRoot");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_Describe");
		GPICAOMKBLA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BoxInfoRoot");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KBJBOKEJGEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraQuest1");
		EBPOFLJGDIC.DEEGNNPPAOH<RectTransform>("mTrans_EthnicQuest", out HDCELHLFHFB);
		EBPOFLJGDIC.DEEGNNPPAOH<RectTransform>("mTrans_ExtraQuest2", out ELNFJAGEIFC);
		EBPOFLJGDIC.DEEGNNPPAOH<RectTransform>("mTrans_MapInfo", out JBNEPMNPOCA);
		EBPOFLJGDIC.DEEGNNPPAOH<Text>("mText_ResourceLevel", out PICEKNEELPJ);
		EBPOFLJGDIC.DEEGNNPPAOH<Text>("mText_EnemyLevel", out FEEDMKODPGJ);
		EBPOFLJGDIC.DEEGNNPPAOH<TextImgColorList>("mColorList_ResourceLevel", out JGANDIIOFHM);
		EBPOFLJGDIC.DEEGNNPPAOH<TextImgColorList>("mColorList_EnemyLevel", out CCECGIFHDJN);
	}
}
