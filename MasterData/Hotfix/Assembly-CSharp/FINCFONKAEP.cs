using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class FINCFONKAEP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct GIOGJGKJKBP
	{
		public HNOIJIAPLAD HPOFMLPILJM;

		public string GGGHKBMEBLA;
	}

	private class JANOJBAKFCJ
	{
		[CompilerGenerated]
		private sealed class AHMIMMEEHOI
		{
			public Action<HNOIJIAPLAD, bool> openStage;

			public GIOGJGKJKBP data;

			public bool loadConfig;

			public AHMIMMEEHOI()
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

			internal void IONALCKIEOG()
			{
				openStage(data.HPOFMLPILJM, loadConfig);
			}
		}

		private Text BFDBOIFOODE;

		private Button FHAMHJLOFPI;

		public JANOJBAKFCJ(Transform IIHMKDNGOAA)
		{
			BFDBOIFOODE = IIHMKDNGOAA.GetComponentInChildren<Text>();
			FHAMHJLOFPI = IIHMKDNGOAA.GetComponent<Button>();
		}

		public void PKBKGFGNFBL(GIOGJGKJKBP DMLAAAJAFLL, bool PIKBCDJGMEB, Action<HNOIJIAPLAD, bool> LPDCIBBDDNH)
		{
			AHMIMMEEHOI CS_0024_003C_003E8__locals7 = new AHMIMMEEHOI();
			CS_0024_003C_003E8__locals7.openStage = LPDCIBBDDNH;
			CS_0024_003C_003E8__locals7.data = DMLAAAJAFLL;
			CS_0024_003C_003E8__locals7.loadConfig = PIKBCDJGMEB;
			BFDBOIFOODE.text = CS_0024_003C_003E8__locals7.data.GGGHKBMEBLA;
			FHAMHJLOFPI.onClick.RemoveAllListeners();
			FHAMHJLOFPI.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals7.openStage(CS_0024_003C_003E8__locals7.data.HPOFMLPILJM, CS_0024_003C_003E8__locals7.loadConfig);
			});
		}
	}

	private GameObject MMEIBMCOCJJ;

	private GameObject FJFDJNBCMGD;

	private GameObject CHACLAKJJDD;

	private GameObject OLDJBFIGFIA;

	private Image KCMOCCEHEPG;

	private InputField GALEJFAKINI;

	private ScrollRect CAIECOMPLCA;

	private Transform LDKFEHLAOOL;

	private Toggle EIHAHAAIJAB;

	private Toggle NOFLEHFDIKP;

	private InputField GPFGBLKBNJG;

	private string ACHCADMMJJO;

	private bool AIDHKFDAFBK;

	private Dictionary<GameObject, GIOGJGKJKBP> GJGKLKDBILN = new Dictionary<GameObject, GIOGJGKJKBP>();

	private Dictionary<GameObject, uint> JEIJHLGFACL = new Dictionary<GameObject, uint>();

	private SuperGridScrollerController FHCHCINEOLP;

	private static uint FLJPGPACJGC;

	private List<GIOGJGKJKBP> JEFKJLILDJC = new List<GIOGJGKJKBP>();

	private Button MICKDPCHIOO;

	private Button MKGKBGLLNBC;

	public static string HDOFMHBFAKE;

	private Button DGJAAGECLAF;

	private uint JBJCHHOECHK;

	private const uint ALJJIKNBPHF = 91369u;

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem EFAKEPODPEA)
	{
		(EFAKEPODPEA.DMLAAAJAFLL as JANOJBAKFCJ).PKBKGFGNFBL(JEFKJLILDJC.get_Item(JFDBEBMJNEE), EIHAHAAIJAB.isOn, DOEAHBKNDEB);
	}

	private void PKMLJNIPLKI(string NJLELAOLJLP)
	{
		string text = NJLELAOLJLP.Trim();
		if (text == "")
		{
			return;
		}
		JEFKJLILDJC.Clear();
		foreach (HNOIJIAPLAD item2 in LKPKEOCIFAI.KDDGNMEDEIO.GetList())
		{
			string text2 = LKFEHFBGALJ(item2);
			if (text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) != -1)
			{
				GIOGJGKJKBP item = new GIOGJGKJKBP
				{
					HPOFMLPILJM = item2,
					GGGHKBMEBLA = text2
				};
				JEFKJLILDJC.Add(item);
			}
		}
		DHKAMIGDAFL();
	}

	private void EJLLIFDHCEA(bool DOPNDNCHIAB)
	{
		EIHAHAAIJAB.interactable = !DOPNDNCHIAB;
		MKGKBGLLNBC.gameObject.SetActive(!DOPNDNCHIAB && AIDHKFDAFBK);
		Text componentInChildren = MICKDPCHIOO.GetComponentInChildren<Text>();
		if (componentInChildren != null)
		{
			componentInChildren.text = (DOPNDNCHIAB ? "进入空场" : ACHCADMMJJO);
		}
	}

	private GameObject NLLOHDHNCBC()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(OLDJBFIGFIA, MMEIBMCOCJJ.transform);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	private void DCGEPNEELFE()
	{
		JEFKJLILDJC.Clear();
		foreach (HNOIJIAPLAD item2 in LKPKEOCIFAI.KDDGNMEDEIO.GetList())
		{
			if (JBJCHHOECHK == item2.DDEBGGPJONC)
			{
				string gGGHKBMEBLA = LKFEHFBGALJ(item2);
				GIOGJGKJKBP item = new GIOGJGKJKBP
				{
					HPOFMLPILJM = item2,
					GGGHKBMEBLA = gGGHKBMEBLA
				};
				JEFKJLILDJC.Add(item);
			}
		}
		DHKAMIGDAFL();
	}

	protected override void FAGHHFMMNLH()
	{
		Transform transform = MLLNNPOCEDM.transform;
		MMEIBMCOCJJ = transform.Find("Panel/Image/ScrollRect/Holder").gameObject;
		FHCHCINEOLP = transform.Find("Panel/Image/ScrollRect").GetComponent<SuperGridScrollerController>();
		FJFDJNBCMGD = transform.Find("Panel/Chapter/ScrollRect/Holder").gameObject;
		CHACLAKJJDD = transform.Find("BackButton").gameObject;
		GALEJFAKINI = transform.Find("Panel/Image/InputField").GetComponent<InputField>();
		CAIECOMPLCA = transform.Find("Panel/Chapter/ScrollRect").GetComponent<ScrollRect>();
		LDKFEHLAOOL = transform.Find("Panel/Chapter/ScrollRect/Holder").GetComponent<Transform>();
		EIHAHAAIJAB = transform.Find("LoadConfigToggle").GetComponent<Toggle>();
		MICKDPCHIOO = transform.Find("Panel/Image/ButtonEnter").GetComponent<Button>();
		MKGKBGLLNBC = transform.Find("Panel/Image/CustomCombatSim").GetComponent<Button>();
		DGJAAGECLAF = transform.Find("Panel/Image/ButtonSubStage").GetComponent<Button>();
		GPFGBLKBNJG = transform.Find("Panel/Image/InputFieldEnter").GetComponent<InputField>();
		EventTriggerListener.GMBACJEEACH(CHACLAKJJDD).onClick = FMJCAONMDDD;
		GALEJFAKINI.onValueChanged.RemoveAllListeners();
		GALEJFAKINI.onValueChanged.AddListener(PKMLJNIPLKI);
		MICKDPCHIOO.onClick.RemoveAllListeners();
		MICKDPCHIOO.onClick.AddListener(CBEDNNPEKOD);
		MKGKBGLLNBC.onClick.RemoveAllListeners();
		MKGKBGLLNBC.onClick.AddListener(OBGKIKKHEBP);
		if (!MFOJJCADFLK.FNGCCMMKDEK(HDOFMHBFAKE))
		{
			GPFGBLKBNJG.text = HDOFMHBFAKE;
		}
		GPFGBLKBNJG.onValueChanged.RemoveAllListeners();
		GPFGBLKBNJG.onValueChanged.AddListener(OEFLKCFJIDF);
		FHCHCINEOLP.FNDPOPNPFMI = IMEGMNLEKDE;
		FHCHCINEOLP.PLPAJEHLGFB = IBKHNIKNMJB;
		DGJAAGECLAF.onClick.RemoveAllListeners();
		DGJAAGECLAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		DGJAAGECLAF.onClick.AddListener(FPPACNOGKEK);
		Transform transform2 = EIHAHAAIJAB.transform.parent.Find("BattlePerformanceToggle");
		if (transform2 == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(EIHAHAAIJAB.gameObject, EIHAHAAIJAB.transform.parent);
			gameObject.name = "BattlePerformanceToggle";
			gameObject.GetComponent<RectTransform>().anchoredPosition = EIHAHAAIJAB.GetComponent<RectTransform>().anchoredPosition + new Vector2(-190f, 0f);
			transform2 = gameObject.transform;
		}
		NOFLEHFDIKP = transform2.GetComponent<Toggle>();
		NOFLEHFDIKP.onValueChanged.RemoveAllListeners();
		NOFLEHFDIKP.isOn = false;
		NOFLEHFDIKP.onValueChanged.AddListener(EJLLIFDHCEA);
		Text componentInChildren = NOFLEHFDIKP.GetComponentInChildren<Text>();
		if (componentInChildren != null)
		{
			componentInChildren.text = "空场性能模式";
		}
		Text componentInChildren2 = MICKDPCHIOO.GetComponentInChildren<Text>();
		ACHCADMMJJO = ((componentInChildren2 == null) ? string.Empty : componentInChildren2.text);
		AIDHKFDAFBK = MKGKBGLLNBC.gameObject.activeSelf;
	}

	private void OEFLKCFJIDF(string NJLELAOLJLP)
	{
		HDOFMHBFAKE = NJLELAOLJLP;
	}

	private void DHKAMIGDAFL()
	{
		FHCHCINEOLP.NDHGHLJMJKB = JEFKJLILDJC.Count;
		FHCHCINEOLP.OOBMAFNFHCM();
	}

	private void DOEAHBKNDEB(HNOIJIAPLAD PLIAKPIMEOB, bool PIKBCDJGMEB)
	{
		if (PLIAKPIMEOB == null)
		{
			Debug.LogError("[BattlePerformance] 关卡数据为空，无法加载场景");
			return;
		}
		bool flag = NOFLEHFDIKP != null && NOFLEHFDIKP.isOn;
		JMONJFCHFJH jMONJFCHFJH = Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(PLIAKPIMEOB, GOLHHIBEAII: false, !flag && PIKBCDJGMEB, null, null, flag);
		if (!flag || jMONJFCHFJH != null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILevelSelectPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		}
	}

	private void IMEGMNLEKDE(LoopGridViewItem AOOJHHPFEPH)
	{
		JANOJBAKFCJ iMBDBDFDNLH = new JANOJBAKFCJ(AOOJHHPFEPH.HEBBAPGFALO);
		AOOJHHPFEPH.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private string LKFEHFBGALJ(HNOIJIAPLAD DMLAAAJAFLL)
	{
		return DMLAAAJAFLL.MOLMKCBPIAH.EFBNCCHMFCE + Environment.NewLine + "[" + DMLAAAJAFLL.BJHIGAPDGBP + "]";
	}

	public void CFNMHOGNGOA(RectTransform BMLBBGFNEJM, RectTransform IEELGIJIDAL)
	{
		Canvas.ForceUpdateCanvases();
		BMLBBGFNEJM.anchoredPosition = (Vector2)CAIECOMPLCA.transform.InverseTransformPoint(BMLBBGFNEJM.position) - (Vector2)CAIECOMPLCA.transform.InverseTransformPoint(IEELGIJIDAL.position) - new Vector2(0f, 300f);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		GameObject bPNAMLNEDMJ = null;
		LKPKEOCIFAI.KDDGNMEDEIO.ForcePreLoadAll();
		List<HNOIJIAPLAD> list = HOMJKCMHFCE.ILFOIOJCABM();
		ButtonEventTriggerListener.KLCLKGNOJHB onClick = KILPCNBOAKN;
		for (int i = 0; i < list.Count; i++)
		{
			uint value = list.get_Item(i).DDEBGGPJONC;
			if (!JEIJHLGFACL.ContainsValue(value))
			{
				GameObject gameObject = PAEEPOACLJN();
				Text componentInChildren = gameObject.GetComponentInChildren<Text>();
				if (componentInChildren != null)
				{
					componentInChildren.text = value.ToString();
				}
				JEIJHLGFACL.Add(gameObject, value);
				ButtonEventTriggerListener.GMBACJEEACH(gameObject).onClick = onClick;
				if (i == 0)
				{
					bPNAMLNEDMJ = gameObject;
				}
			}
		}
		DCGEPNEELFE();
		KILPCNBOAKN(bPNAMLNEDMJ);
	}

	private void CBEDNNPEKOD()
	{
		if (uint.TryParse(GPFGBLKBNJG.text, out var result))
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(result);
			if (dataById != null)
			{
				DOEAHBKNDEB(dataById, EIHAHAAIJAB.isOn);
			}
		}
		else
		{
			Debug.LogError("非法ID");
		}
	}

	private void OBGKIKKHEBP()
	{
		uint num = 91369u;
		if (!string.IsNullOrEmpty(GPFGBLKBNJG.text) && uint.TryParse(GPFGBLKBNJG.text, out var result))
		{
			num = result;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.CustomSimCombatPanel, num, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
	}

	private void KILPCNBOAKN(GameObject BPNAMLNEDMJ)
	{
		Image component = BPNAMLNEDMJ.GetComponent<Image>();
		component.color = Color.green;
		if (KCMOCCEHEPG != null)
		{
			KCMOCCEHEPG.color = Color.white;
		}
		KCMOCCEHEPG = component;
		if (JEIJHLGFACL.ContainsKey(BPNAMLNEDMJ))
		{
			uint num = (JBJCHHOECHK = JEIJHLGFACL.get_Item(BPNAMLNEDMJ));
			DCGEPNEELFE();
			{
				foreach (KeyValuePair<GameObject, GIOGJGKJKBP> item in GJGKLKDBILN)
				{
					if (item.Value.HPOFMLPILJM.KOIMMNKCGEE == num)
					{
						FLJPGPACJGC = num;
					}
				}
				return;
			}
		}
		FLJPGPACJGC = 0u;
	}

	private void FPPACNOGKEK()
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(91339L);
		if (dataById != null)
		{
			DOEAHBKNDEB(dataById, EIHAHAAIJAB.isOn);
		}
	}

	private GameObject PAEEPOACLJN()
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("LevelSelect/ChapterBtn.prefab");
		gameObject.transform.SetParent(FJFDJNBCMGD.transform);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	protected override void FALCDMCOLAO()
	{
		foreach (KeyValuePair<GameObject, GIOGJGKJKBP> item in GJGKLKDBILN)
		{
			UnityEngine.Object.Destroy(item.Key);
		}
		GJGKLKDBILN.Clear();
		foreach (KeyValuePair<GameObject, uint> item2 in JEIJHLGFACL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.Key);
		}
		JEIJHLGFACL.Clear();
	}

	private void FMJCAONMDDD(GameObject BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILevelSelectPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
	}

	public FINCFONKAEP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}
}
