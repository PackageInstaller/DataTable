using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.SDK;
using MICASDK;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal class LOACOFPFBDA : CJJDIKOABOG
{
	[CompilerGenerated]
	private sealed class AKEEIKGIJMK
	{
		public int dataId;

		public LOACOFPFBDA _003C_003E4__this;

		internal void ONNGCANOPBJ()
		{
			if (ResUtils.PKMENJKDGGG(dataId))
			{
				GAGGDPMNPPM content = new GAGGDPMNPPM((uint)(dataId + 1));
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.VoiceSetLog, null, content);
				_003C_003E4__this.AAGJJDICKOG(dataId);
			}
		}

		public AKEEIKGIJMK()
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

	[CompilerGenerated]
	private sealed class JECALKIGDHG
	{
		public int languageType;

		public int value;

		public LOACOFPFBDA _003C_003E4__this;

		public int curShownIndex;

		internal void EILPODEJIBO(object o)
		{
			GameSettingConfig.SetInt("LanguageTypeKey", languageType);
			GameRoot.Instance.LanguageType = (DMKMMCGGAKC)languageType;
			Singlet<PlatformLoginManager>.Instance.ChangeSDKLanguage(ANNGIJJGNHO.get_Item(value));
			Singleton<AccountNetCmdHandler>.Instance.DABIKKGCMNF(ANNGIJJGNHO.get_Item(value));
			NEHJGGJBEDO.NPEKLFNBIJH((DMKMMCGGAKC)languageType);
			_003C_003E4__this.KMMBFOJMMIL();
		}

		internal void NFCMBOPKEOK(object o)
		{
			if (_003C_003E4__this.GHIMDADNAJO.Count > 0)
			{
				_003C_003E4__this.GHIMDADNAJO.get_Item(0).EDIICGIBCKP.DBIEDJHJIDI(curShownIndex);
			}
		}

		public JECALKIGDHG()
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

	private readonly List<JBPLNLBAALL> GHIMDADNAJO = new List<JBPLNLBAALL>();

	private readonly List<JBPLNLBAALL> GKKGBANLOOJ = new List<JBPLNLBAALL>();

	private ScrollListChild FAALMOIFKAC;

	private readonly ScrollRect CAIECOMPLCA;

	private ScrollListChild DCNNMCOLDIC;

	private static readonly List<string> ANNGIJJGNHO = new List<string>();

	private void KMMBFOJMMIL()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			GHJCDLGCEBG();
			return;
		}
		Singlet<PlatformLoginManager>.Instance.CloseApplication();
		Singlet<PlatformLoginManager>.Instance.Reboot();
	}

	public LOACOFPFBDA(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CAIECOMPLCA = componentInChildren.GMBACJEEACH<ScrollRect>("mScrollRect");
		DCNNMCOLDIC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_TitleName");
		CPCAFANCFBD();
		BMJPNPGPIIG();
	}

	public override void OOBMAFNFHCM()
	{
		GHIMDADNAJO.HDHBFBKEMND();
		GKKGBANLOOJ.HDHBFBKEMND();
	}

	private void IIAILCINPGN(int IMBDBDFDNLH)
	{
		JECALKIGDHG CS_0024_003C_003E8__locals17 = new JECALKIGDHG();
		CS_0024_003C_003E8__locals17.value = IMBDBDFDNLH;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (Application.isEditor && CS_0024_003C_003E8__locals17.value == ANNGIJJGNHO.Count)
		{
			GameSettingConfig.DeleteKey("LanguageTypeKey");
			KMMBFOJMMIL();
			return;
		}
		CS_0024_003C_003E8__locals17.languageType = IPPDFMHNIKB(CS_0024_003C_003E8__locals17.value);
		if (CS_0024_003C_003E8__locals17.languageType == (int)GameRoot.Instance.LanguageType)
		{
			return;
		}
		CS_0024_003C_003E8__locals17.curShownIndex = DLOCJJOIFNJ((int)GameRoot.Instance.LanguageType);
		MessageBox.ShowTopMessageBox(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(104083), CS_0024_003C_003E8__locals17.value, (object o) =>
		{
			GameSettingConfig.SetInt("LanguageTypeKey", CS_0024_003C_003E8__locals17.languageType);
			GameRoot.Instance.LanguageType = (DMKMMCGGAKC)CS_0024_003C_003E8__locals17.languageType;
			Singlet<PlatformLoginManager>.Instance.ChangeSDKLanguage(ANNGIJJGNHO.get_Item(CS_0024_003C_003E8__locals17.value));
			Singleton<AccountNetCmdHandler>.Instance.DABIKKGCMNF(ANNGIJJGNHO.get_Item(CS_0024_003C_003E8__locals17.value));
			NEHJGGJBEDO.NPEKLFNBIJH((DMKMMCGGAKC)CS_0024_003C_003E8__locals17.languageType);
			CS_0024_003C_003E8__locals17._003C_003E4__this.KMMBFOJMMIL();
		}, (object o) =>
		{
			if (CS_0024_003C_003E8__locals17._003C_003E4__this.GHIMDADNAJO.Count > 0)
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.GHIMDADNAJO.get_Item(0).EDIICGIBCKP.DBIEDJHJIDI(CS_0024_003C_003E8__locals17.curShownIndex);
			}
		});
	}

	protected override UniTask HAPIHHEIADM()
	{
		return base.HAPIHHEIADM();
	}

	private void KIDPAOEFEMC(JBPLNLBAALL KAJPCBODAKO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	[CompilerGenerated]
	private void CBIGEPKIICP(float PKDJIHDKIIE)
	{
		AKEEIKGIJMK CS_0024_003C_003E8__locals9 = new AKEEIKGIJMK();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.dataId = (int)PKDJIHDKIIE;
		if (!ResUtils.PKMENJKDGGG(CS_0024_003C_003E8__locals9.dataId))
		{
			Singleton<GLPNLDJOLPF>.Instance.PALHMDLGKCB((DMKMMCGGAKC)CS_0024_003C_003E8__locals9.dataId, () =>
			{
				if (ResUtils.PKMENJKDGGG(CS_0024_003C_003E8__locals9.dataId))
				{
					GAGGDPMNPPM content2 = new GAGGDPMNPPM((uint)(CS_0024_003C_003E8__locals9.dataId + 1));
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.VoiceSetLog, null, content2);
					CS_0024_003C_003E8__locals9._003C_003E4__this.AAGJJDICKOG(CS_0024_003C_003E8__locals9.dataId);
				}
			});
		}
		else
		{
			GAGGDPMNPPM content = new GAGGDPMNPPM((uint)PKDJIHDKIIE + 1);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.VoiceSetLog, null, content);
			AAGJJDICKOG(CS_0024_003C_003E8__locals9.dataId);
		}
	}

	private int DLOCJJOIFNJ(int GGJODPLAGIM)
	{
		string tagByLanguageType = ClientConfig.GetTagByLanguageType(GGJODPLAGIM);
		for (int i = 0; i < ANNGIJJGNHO.Count; i++)
		{
			if (ANNGIJJGNHO.get_Item(i) == tagByLanguageType)
			{
				return i;
			}
		}
		Debug.LogError($"Can not find shownIndex for languageType:{GGJODPLAGIM}");
		return 0;
	}

	protected override void IBFLLHDMMKE()
	{
		GHIMDADNAJO.HIBOLFFMMNI();
		GKKGBANLOOJ.HIBOLFFMMNI();
		base.IBFLLHDMMKE();
	}

	[CompilerGenerated]
	private void KPFOEEBBAFK(float PKDJIHDKIIE)
	{
		IIAILCINPGN((int)PKDJIHDKIIE);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		OOBMAFNFHCM();
		return base.ABFGFMNBKDO();
	}

	private void AAGJJDICKOG(int IMBDBDFDNLH)
	{
		Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL = IMBDBDFDNLH;
		foreach (JBPLNLBAALL item in GKKGBANLOOJ)
		{
			item.LCBKBBFDMCE();
		}
	}

	private void CPCAFANCFBD()
	{
		if (!KBEBLHEANKM.LHPJEEKKJCE())
		{
			return;
		}
		GameObject gameObject = DCNNMCOLDIC.AGKMMNILDEP().gameObject;
		gameObject.SetActive(value: true);
		gameObject.transform.Find("GrpName/TextName").GetComponent<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(104081);
		JBPLNLBAALL jBPLNLBAALL = new JBPLNLBAALL(null);
		jBPLNLBAALL.JIKNGEPLDOD(KIDPAOEFEMC);
		List<string> list = new List<string>();
		List<PNIDGCMDDEM> list2 = LKPKEOCIFAI.JMBDJECHDHE.GetList();
		ANNGIJJGNHO.Clear();
		foreach (PNIDGCMDDEM item in list2)
		{
			ANNGIJJGNHO.Add(item.DJJPFKOHMEH);
			list.Add(item.PPNABNOHFMF);
		}
		if (Application.isEditor)
		{
			list.Add("还原默认语言（仅编辑器测试用）");
		}
		int num = DLOCJJOIFNJ((int)GameRoot.Instance.LanguageType);
		MIPGMOJKKFA.GJLHJGOCJNJ dMLAAAJAFLL = new MIPGMOJKKFA.GJLHJGOCJNJ
		{
			IHCHOJFOAAJ = 81,
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(104082),
			PAPJDGEPNMB = 2,
			IMBDBDFDNLH = num,
			FGNENDIPBHM = (float PKDJIHDKIIE) =>
			{
				IIAILCINPGN((int)PKDJIHDKIIE);
			},
			JPFCMHEDDEJ = list
		};
		OOKFJGMHLJB cNMMPAFFMMD = CIKOMNEDFOD as OOKFJGMHLJB;
		jBPLNLBAALL.CDGBJPIFIIN(FAALMOIFKAC.transform, cNMMPAFFMMD);
		jBPLNLBAALL.ACKGHGKFJDJ();
		jBPLNLBAALL.PKBKGFGNFBL(dMLAAAJAFLL);
		GHIMDADNAJO.Add(jBPLNLBAALL);
	}

	private void GHJCDLGCEBG()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			PlaystationSDKBridge.IMEHFOJFKKB.GIEPJKEJDDG();
		}
	}

	public static int IPPDFMHNIKB(int ANKJOOKIJMD)
	{
		if (Application.isEditor && ANKJOOKIJMD == ANNGIJJGNHO.Count)
		{
			return -1;
		}
		return ClientConfig.GetLanguageTypeByTag(ANNGIJJGNHO.get_Item(ANKJOOKIJMD));
	}

	public void LIBJFNOMMCE(bool NMBFAHLNFFF)
	{
		CAIECOMPLCA.enabled = NMBFAHLNFFF;
	}

	public override void PHJNOONAKID(DNPKFIHHJJF DONIJOKCEHD)
	{
	}

	private void BMJPNPGPIIG()
	{
		GameObject gameObject = DCNNMCOLDIC.AGKMMNILDEP().gameObject;
		gameObject.SetActive(value: true);
		gameObject.transform.Find("GrpName/TextName").GetComponent<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(104038);
		int num = (KBEBLHEANKM.LHPJEEKKJCE() ? 3 : 2);
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			num = 1;
		}
		List<int> list = new List<int> { 0, 1, 2 };
		List<int> list2 = new List<int> { 104039, 104040, 104080 };
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			list = new List<int> { 1 };
			list2 = new List<int> { 104040 };
		}
		for (int i = 0; i < num; i++)
		{
			JBPLNLBAALL jBPLNLBAALL = new JBPLNLBAALL(null);
			MIPGMOJKKFA.GJLHJGOCJNJ gJLHJGOCJNJ = new MIPGMOJKKFA.GJLHJGOCJNJ
			{
				IHCHOJFOAAJ = list.get_Item(i),
				PAPJDGEPNMB = 3,
				FGNENDIPBHM = (float PKDJIHDKIIE) =>
				{
					AKEEIKGIJMK CS_0024_003C_003E8__locals9 = new AKEEIKGIJMK();
					CS_0024_003C_003E8__locals9._003C_003E4__this = this;
					CS_0024_003C_003E8__locals9.dataId = (int)PKDJIHDKIIE;
					if (!ResUtils.PKMENJKDGGG(CS_0024_003C_003E8__locals9.dataId))
					{
						Singleton<GLPNLDJOLPF>.Instance.PALHMDLGKCB((DMKMMCGGAKC)CS_0024_003C_003E8__locals9.dataId, () =>
						{
							if (ResUtils.PKMENJKDGGG(CS_0024_003C_003E8__locals9.dataId))
							{
								GAGGDPMNPPM content2 = new GAGGDPMNPPM((uint)(CS_0024_003C_003E8__locals9.dataId + 1));
								Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.VoiceSetLog, null, content2);
								CS_0024_003C_003E8__locals9._003C_003E4__this.AAGJJDICKOG(CS_0024_003C_003E8__locals9.dataId);
							}
						});
					}
					else
					{
						GAGGDPMNPPM content = new GAGGDPMNPPM((uint)PKDJIHDKIIE + 1);
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.VoiceSetLog, null, content);
						AAGJJDICKOG(CS_0024_003C_003E8__locals9.dataId);
					}
				}
			};
			gJLHJGOCJNJ.IMBDBDFDNLH = Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL;
			gJLHJGOCJNJ.PAPJDGEPNMB = 3;
			gJLHJGOCJNJ.LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(list2.get_Item(i));
			OOKFJGMHLJB cNMMPAFFMMD = CIKOMNEDFOD as OOKFJGMHLJB;
			jBPLNLBAALL.CDGBJPIFIIN(FAALMOIFKAC.transform, cNMMPAFFMMD);
			jBPLNLBAALL.ACKGHGKFJDJ();
			jBPLNLBAALL.PKBKGFGNFBL(gJLHJGOCJNJ);
			GKKGBANLOOJ.Add(jBPLNLBAALL);
		}
		foreach (JBPLNLBAALL item in GKKGBANLOOJ)
		{
			item.LCBKBBFDMCE();
		}
	}
}
