using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBMNGICPMCH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HAMFNPMCOFE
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

		public void JHKBBAOEMDB(bool ECACABAAFDJ)
		{
			IIHMKDNGOAA.gameObject.SetActive(ECACABAAFDJ);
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

		public void GDCNKNLNPAN(EBMNGICPMCH NMMILDIJDLE)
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
	}

	private AIOEKONCNGO FKJFFFCOMJI;

	private NFCKOJPEHFF GEIAKIMDHCO;

	private KPDBKFGIMBG MLLPBHKOICF;

	private OKLKJHNPIBC MINKCGGCFPF;

	private AFOALJONBCA AEHIHFPFPHF;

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

	private void NHOHDLNNPHG()
	{
		string text = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM).MOLMKCBPIAH.EFBNCCHMFCE;
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic)
		{
			KILFIHGDDBN dataById = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO);
			if (dataById != null)
			{
				string text2 = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				JAEEMNNEDDN.text = text2 + "-" + text;
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC($"种族塔模式，小地图塔名无法显示！原因：ethnic_map_group表中找不到对应的数据。questId={DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO}。如果是Debug工具进入关卡，需正确填写任务ID，才能显示塔名");
			}
			AGAKLCLLJEN.FPNPPHIPMGF(JBNEPMNPOCA, ECACABAAFDJ: true);
			BNLIPFPJANI dataById2 = LKPKEOCIFAI.EMDHGGNKHGL.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM);
			int iPHIGCPAMGO = GPBOAEFNIBK.EBKGCAEHMPK(dataById2?.HGFDJICAFFG ?? 0);
			AGAKLCLLJEN.MEGBENKDIPG(PICEKNEELPJ, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO));
			int iPHIGCPAMGO2 = GPBOAEFNIBK.GKJKHCBHOKI(dataById2?.HIIFCEKBCJM ?? 0);
			AGAKLCLLJEN.MEGBENKDIPG(FEEDMKODPGJ, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO2));
			int index = 0;
			if (dataById2 != null)
			{
				index = ((dataById2.HGFDJICAFFG == 3) ? 1 : ((dataById2.HGFDJICAFFG <= 3) ? 2 : 0));
			}
			AGAKLCLLJEN.GDHPMKMKMNF(PICEKNEELPJ, JGANDIIOFHM.TextColor.get_Item(index));
			AGAKLCLLJEN.GDHPMKMKMNF(FEEDMKODPGJ, CCECGIFHDJN.TextColor.get_Item(index));
		}
		else
		{
			JAEEMNNEDDN.text = text;
			AGAKLCLLJEN.FPNPPHIPMGF(JBNEPMNPOCA, ECACABAAFDJ: false);
		}
		AGAKLCLLJEN.FPNPPHIPMGF(BENCIODCELI, ECACABAAFDJ: false);
	}

	private void IDPJJLAAEIK()
	{
		if (MINKCGGCFPF == null)
		{
			MINKCGGCFPF = new OKLKJHNPIBC();
			MINKCGGCFPF.GDCNKNLNPAN(this);
		}
	}

	private void JEAKHNAGDLI()
	{
		if (GEIAKIMDHCO == null)
		{
			GEIAKIMDHCO = new NFCKOJPEHFF();
			GEIAKIMDHCO.GDCNKNLNPAN(HFGHFMJGDEH, HDCELHLFHFB);
		}
	}

	private void MJMGJOEPJIC()
	{
		if (FKJFFFCOMJI == null)
		{
			FKJFFFCOMJI = AIOEKONCNGO.CPHAJOBJLKL(KOCKKJICDBP);
			FKJFFFCOMJI.MDLEAHPFKOC(JLDANEKNAAH: false);
			FKJFFFCOMJI.HEIOIBOCHLK();
		}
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

	private void GPHNFJHIPEF(object BPNAMLNEDMJ)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	private void GGCNNIIOKJK()
	{
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzWeekly && AEHIHFPFPHF == null)
		{
			AEHIHFPFPHF = new AFOALJONBCA(DNCGGKIPIMG);
			AEHIHFPFPHF.MIDHGKADLJF(NIHDAEAFJCK.DzExplorationVal, NIHDAEAFJCK.DzExplorationValMax, MMIHBIJOONG.GMBACJEEACH(NIHDAEAFJCK.DzExplorationVal));
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GEIAKIMDHCO.HEIOIBOCHLK();
		MLLPBHKOICF.HEIOIBOCHLK();
		MINKCGGCFPF.HEIOIBOCHLK();
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	public EBMNGICPMCH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MJMGJOEPJIC();
		JEAKHNAGDLI();
		LDCMJDNFLHL();
		IDPJJLAAEIK();
		GGCNNIIOKJK();
		KBJBOKEJGEE.gameObject.SetActive(value: false);
		NHOHDLNNPHG();
		BKLNOBHICGJ();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		FKJFFFCOMJI.FALCDMCOLAO();
		GEIAKIMDHCO.FALCDMCOLAO();
		MLLPBHKOICF.FALCDMCOLAO();
		AEHIHFPFPHF?.FALCDMCOLAO();
	}

	private void MODICEEOPPK()
	{
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA).onClick = null;
		FKJFFFCOMJI.EONICAIEHAG(KOLLBCBJPCF);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110030u, GPHNFJHIPEF);
	}

	private void BKLNOBHICGJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA).onClick = GPHNFJHIPEF;
		FKJFFFCOMJI.ILLMMDKDDAO(KOLLBCBJPCF);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		Singleton<MessageSystemEx>.Instance.AddListener(110030u, GPHNFJHIPEF);
	}

	private void LDCMJDNFLHL()
	{
		if (MLLPBHKOICF == null)
		{
			MLLPBHKOICF = new KPDBKFGIMBG(KBJBOKEJGEE);
		}
	}
}
