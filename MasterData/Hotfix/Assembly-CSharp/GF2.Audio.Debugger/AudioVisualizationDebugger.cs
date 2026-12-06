using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace GF2.Audio.Debugger;

public class AudioVisualizationDebugger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EGJJKAEFNHN
	{
		public PIHHLFFNOCK type;

		public EGJJKAEFNHN()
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

		internal void GJHLFPDJMEH(bool isOn)
		{
			MFBOGOKIIAH(type, isOn);
		}
	}

	public InputField searchInputField;

	public InputField delayTimeInputField;

	public Button audioTypeButton;

	public ScrollRect audioTypeScrollRect;

	public ScrollRect debugInfosScrollRect;

	public Transform audioTypeScrollRectContent;

	public Transform debugInfosScrollRectContent;

	public Toggle show3DRangeToggle;

	public Toggle alignmentToggle;

	public Button closeButton;

	public SuperGridScrollerController debugInfoGrid;

	public GameObject debugObjectPrefab;

	public RectTransform panelRoot;

	public RectTransform HUDRoot;

	private Transform MEIJDLOIMCA;

	private List<Transform> NLPNNFKGDEB;

	private Transform EEBGDDIAHBB;

	private Camera EACOILHKGIO;

	private List<KAKHFLBJHIJ> MKMKAIBKHMO = new List<KAKHFLBJHIJ>();

	private HashSet<PIHHLFFNOCK> FGNIEKGCDCI = new HashSet<PIHHLFFNOCK>();

	private Dictionary<PIHHLFFNOCK, List<KAKHFLBJHIJ>> HCPBLGCNJHH = new Dictionary<PIHHLFFNOCK, List<KAKHFLBJHIJ>>();

	private Queue<AudioVisualizationObject> MACKLEJDLCN = new Queue<AudioVisualizationObject>();

	private Dictionary<GameObject, AudioVisualizationObject> KLGMLOOFINH = new Dictionary<GameObject, AudioVisualizationObject>();

	private List<AudioVisualizationLogSystem.HLMHNDHHLJE> HEGILEOBHPJ = new List<AudioVisualizationLogSystem.HLMHNDHHLJE>();

	private Dictionary<int, AudioVisualizationObject> JBOCNPIKAOM = new Dictionary<int, AudioVisualizationObject>();

	private HashSet<KAKHFLBJHIJ> KBMGGINDFGA = new HashSet<KAKHFLBJHIJ>();

	private string EPMKIKHOFED;

	private ELFHGMIKNKC DAJCDMAMFBD;

	private bool OJNLLIDKJNH;

	private bool PGDCPJIGIMO;

	private static AudioVisualizationDebugger HIBKCGELMJI;

	private float EFJAPPGCLGE = 0.5f;

	private HashSet<int> AELFBFBCOKE = new HashSet<int>();

	private HashSet<int> FLELBOCEBDK = new HashSet<int>();

	public Transform LLNJHDNLCPB => EEBGDDIAHBB;

	public Camera MGMHNNGBGMA => EACOILHKGIO;

	public static AudioVisualizationDebugger IMEHFOJFKKB => HIBKCGELMJI;

	private bool NIJBOCEENOP(KAKHFLBJHIJ CBJNHMPKKCN)
	{
		if (FGNIEKGCDCI.Contains(CBJNHMPKKCN.BEBFPFAFNNB))
		{
			if (!string.IsNullOrEmpty(EPMKIKHOFED))
			{
				return CBJNHMPKKCN.HEFAJMPBHHL.IndexOf(EPMKIKHOFED, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	private void IBCOENICHGE()
	{
		if (debugInfoGrid.ABIEAFHLELM <= 0.001f)
		{
			DAJCDMAMFBD?.OFCHJEBIIKP();
			DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				if (debugInfoGrid != null)
				{
					debugInfoGrid.CHMBEHKCGJE(MKMKAIBKHMO.Count - 1, IBNEEGGFFAD: false);
					debugInfoGrid.JDMHGECDCBO();
				}
			});
		}
		debugInfoGrid.NDHGHLJMJKB = MKMKAIBKHMO?.Count ?? 0;
		debugInfoGrid.OOBMAFNFHCM();
	}

	private void GENAGGKOHMP()
	{
		MKMKAIBKHMO.Clear();
		foreach (PIHHLFFNOCK item in FGNIEKGCDCI)
		{
			if (HCPBLGCNJHH.TryGetValue(item, out var value))
			{
				MKMKAIBKHMO.AddRange(value);
			}
		}
		MKMKAIBKHMO.Sort((KAKHFLBJHIJ a, KAKHFLBJHIJ b) => a.LMPKNNDBFFF.CompareTo(b.LMPKNNDBFFF));
		if (!string.IsNullOrEmpty(EPMKIKHOFED))
		{
			MKMKAIBKHMO.RemoveAll((KAKHFLBJHIJ CBJNHMPKKCN) => CBJNHMPKKCN.HEFAJMPBHHL.IndexOf(EPMKIKHOFED, StringComparison.OrdinalIgnoreCase) < 0);
		}
	}

	private void BDELIMHFMKO()
	{
		audioTypeScrollRect.gameObject.SetActive(!audioTypeScrollRect.gameObject.activeSelf);
	}

	public static void DDNBCPJIDHG(string EMMOGKMBEIP, string IPOOHDCBDBG, GameObject GMGFIDINPKJ, PIHHLFFNOCK BEBFPFAFNNB, CriAtomExPlayback HLAIJFCOGBM)
	{
		if (HIBKCGELMJI != null && HIBKCGELMJI.OJNLLIDKJNH)
		{
			if (!HIBKCGELMJI.HCPBLGCNJHH.TryGetValue(BEBFPFAFNNB, out var value))
			{
				value = new List<KAKHFLBJHIJ>();
				HIBKCGELMJI.HCPBLGCNJHH.Add(BEBFPFAFNNB, value);
			}
			KAKHFLBJHIJ kAKHFLBJHIJ = new KAKHFLBJHIJ
			{
				EMMOGKMBEIP = EMMOGKMBEIP,
				IPOOHDCBDBG = IPOOHDCBDBG,
				LMPKNNDBFFF = DateTime.Now.Ticks,
				GMGFIDINPKJ = GMGFIDINPKJ,
				BEBFPFAFNNB = BEBFPFAFNNB,
				HEFAJMPBHHL = EMMOGKMBEIP + "/" + IPOOHDCBDBG,
				AKLKOMCIFLF = ((GMGFIDINPKJ == null) ? string.Empty : GMGFIDINPKJ.DKGODJFHGNL()),
				HLAIJFCOGBM = HLAIJFCOGBM
			};
			if (value.Count >= 512)
			{
				HIBKCGELMJI.MKMKAIBKHMO.Remove(value.get_Item(0));
				value.RemoveAt(0);
			}
			value.Add(kAKHFLBJHIJ);
			HIBKCGELMJI.JHHIFIFOGBA(kAKHFLBJHIJ);
			if (HIBKCGELMJI.NIJBOCEENOP(kAKHFLBJHIJ))
			{
				HIBKCGELMJI.MKMKAIBKHMO.Add(kAKHFLBJHIJ);
				HIBKCGELMJI.IBCOENICHGE();
			}
		}
	}

	private void PCLEDDAPKGO()
	{
		if (PGDCPJIGIMO)
		{
			return;
		}
		PGDCPJIGIMO = true;
		OJNLLIDKJNH = false;
		foreach (KAKHFLBJHIJ item in KBMGGINDFGA)
		{
			item.DHLNDNMFJBD?.CIHOBLAFLGL();
		}
		KBMGGINDFGA.Clear();
		foreach (AudioVisualizationObject value in JBOCNPIKAOM.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
		JBOCNPIKAOM.Clear();
		while (MACKLEJDLCN.Count > 0)
		{
			AudioVisualizationObject audioVisualizationObject = MACKLEJDLCN.Dequeue();
			if (audioVisualizationObject != null)
			{
				UnityEngine.Object.Destroy(audioVisualizationObject.gameObject);
			}
		}
		if (audioTypeButton != null)
		{
			audioTypeButton.onClick.RemoveListener(BDELIMHFMKO);
		}
		if (closeButton != null)
		{
			closeButton.onClick.RemoveListener(MIJLHLPJHGP);
		}
		if (show3DRangeToggle != null)
		{
			show3DRangeToggle.onValueChanged.RemoveListener(DLFBDIBLAJF);
		}
		if (alignmentToggle != null)
		{
			alignmentToggle.onValueChanged.RemoveListener(KLNILKIFCHH);
		}
		if (searchInputField != null)
		{
			searchInputField.onEndEdit.RemoveListener(BEPCPOAKLPJ);
		}
		if (delayTimeInputField != null)
		{
			delayTimeInputField.onEndEdit.RemoveListener(AMHOKOIOHAI);
		}
		DAJCDMAMFBD?.OFCHJEBIIKP();
		if (debugInfoGrid != null)
		{
			SuperGridScrollerController superGridScrollerController = debugInfoGrid;
			superGridScrollerController.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(superGridScrollerController.FNDPOPNPFMI, new Action<LoopGridViewItem>(LGIKFCALIDD));
			SuperGridScrollerController superGridScrollerController2 = debugInfoGrid;
			superGridScrollerController2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(superGridScrollerController2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(HEKNEJJLCFH));
			debugInfoGrid.NBMOCKPCHGI();
			debugInfoGrid = null;
		}
		MKMKAIBKHMO.Clear();
		if (HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
	}

	public static void MFBOGOKIIAH(PIHHLFFNOCK BEBFPFAFNNB, bool JNFINIOCLBP)
	{
		if (HIBKCGELMJI != null)
		{
			if (JNFINIOCLBP)
			{
				HIBKCGELMJI.FGNIEKGCDCI.Add(BEBFPFAFNNB);
			}
			else
			{
				HIBKCGELMJI.FGNIEKGCDCI.Remove(BEBFPFAFNNB);
			}
			HIBKCGELMJI.GENAGGKOHMP();
			HIBKCGELMJI.IBCOENICHGE();
		}
	}

	private void BEPCPOAKLPJ(string EFAOABPGIJN)
	{
		EPMKIKHOFED = EFAOABPGIJN;
		GENAGGKOHMP();
		IBCOENICHGE();
	}

	[CompilerGenerated]
	private void BJGELCKAFPN(object BPHHALPPCME)
	{
		if (debugInfoGrid != null)
		{
			debugInfoGrid.CHMBEHKCGJE(MKMKAIBKHMO.Count - 1, IBNEEGGFFAD: false);
			debugInfoGrid.JDMHGECDCBO();
		}
	}

	private void Update()
	{
		BFDNNGLDBNO();
	}

	public void KLNILKIFCHH(bool JNFINIOCLBP)
	{
		if (panelRoot != null)
		{
			if (JNFINIOCLBP)
			{
				panelRoot.pivot = new Vector2(0f, 1f);
				panelRoot.anchorMin = new Vector2(0f, 1f);
				panelRoot.anchorMax = new Vector2(0f, 1f);
				panelRoot.anchoredPosition = Vector3.zero;
			}
			else
			{
				panelRoot.pivot = new Vector2(1f, 1f);
				panelRoot.anchorMin = new Vector2(1f, 1f);
				panelRoot.anchorMax = new Vector2(1f, 1f);
				panelRoot.anchoredPosition = Vector3.zero;
			}
		}
	}

	public void DLFBDIBLAJF(bool JNFINIOCLBP)
	{
		foreach (GameObject item in (from kvp in KLGMLOOFINH
			where kvp.Key == null || kvp.Value == null
			select kvp.Key).ToList())
		{
			KLGMLOOFINH.Remove(item);
		}
		foreach (AudioVisualizationObject value in KLGMLOOFINH.Values)
		{
			if (value != null)
			{
				value.ECACABAAFDJ = JNFINIOCLBP;
			}
		}
		foreach (AudioVisualizationObject value2 in JBOCNPIKAOM.Values)
		{
			if (value2 != null)
			{
				value2.ECACABAAFDJ = JNFINIOCLBP;
			}
		}
	}

	private void LGIKFCALIDD(LoopGridViewItem OIAPNLFMIFI)
	{
		KOGHJNPFIIN iMBDBDFDNLH = new KOGHJNPFIIN(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private bool GFMNNLDOINK(KAKHFLBJHIJ CBJNHMPKKCN)
	{
		if (CriWareAudioController.IMEHFOJFKKB == null || CBJNHMPKKCN.GMGFIDINPKJ != CriWareAudioController.IMEHFOJFKKB.gameObject)
		{
			return true;
		}
		return false;
	}

	private void JHHIFIFOGBA(KAKHFLBJHIJ CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.GMGFIDINPKJ != null && GFMNNLDOINK(CBJNHMPKKCN))
		{
			CBJNHMPKKCN.DHLNDNMFJBD = new AudioVisualizationLogSystem.JPPBOBHPCDH();
			AudioVisualizationLogSystem.NAGNGPDDKAC(CBJNHMPKKCN.GMGFIDINPKJ, CBJNHMPKKCN.IPOOHDCBDBG, CBJNHMPKKCN.DHLNDNMFJBD, EFJAPPGCLGE);
			KBMGGINDFGA.Add(CBJNHMPKKCN);
		}
	}

	private void OnDestroy()
	{
		PCLEDDAPKGO();
	}

	private void FEPOJINGMFA()
	{
		IEnumerator enumerator = Enum.GetValues(typeof(PIHHLFFNOCK)).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				EGJJKAEFNHN CS_0024_003C_003E8__locals4 = new EGJJKAEFNHN();
				CS_0024_003C_003E8__locals4.type = (PIHHLFFNOCK)enumerator.Current;
				Transform transform = UnityEngine.Object.Instantiate(MEIJDLOIMCA);
				transform.transform.SetParent(audioTypeScrollRectContent, worldPositionStays: false);
				transform.transform.localPosition = Vector3.zero;
				transform.transform.localScale = Vector3.one;
				transform.transform.Find("Toggle/Label").GetComponent<Text>().text = CS_0024_003C_003E8__locals4.type.ToString();
				Toggle component = transform.transform.Find("Toggle").GetComponent<Toggle>();
				component.isOn = true;
				component.onValueChanged.AddListener((bool isOn) =>
				{
					MFBOGOKIIAH(CS_0024_003C_003E8__locals4.type, isOn);
				});
				FGNIEKGCDCI.Add(CS_0024_003C_003E8__locals4.type);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	private void HEKNEJJLCFH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MKMKAIBKHMO.Count && OIAPNLFMIFI.DMLAAAJAFLL is KOGHJNPFIIN kOGHJNPFIIN)
		{
			KAKHFLBJHIJ oBEHNOOLDJK = MKMKAIBKHMO.get_Item(JFDBEBMJNEE);
			kOGHJNPFIIN.PKBKGFGNFBL(JFDBEBMJNEE, oBEHNOOLDJK, ADLPPLMPCJG);
		}
	}

	private void ADLPPLMPCJG(KOGHJNPFIIN OIAPNLFMIFI)
	{
		KAKHFLBJHIJ kAKHFLBJHIJ = OIAPNLFMIFI.DDNBCPJIDHG;
		LoggerHelper.Info($"[CriAtom Debug] 音频Log完整日志：{kAKHFLBJHIJ.HEFAJMPBHHL} AudioType:{kAKHFLBJHIJ.BEBFPFAFNNB} SourceObject:{kAKHFLBJHIJ.AKLKOMCIFLF}");
	}

	private void Start()
	{
		EEBGDDIAHBB = GameObject.Find("UICanvasRoot").transform.Find("AudioDebugRoot/AudioDebugCanvas");
		EACOILHKGIO = GameObject.Find("UICanvasRoot").transform.Find("AudioDebugRoot/AudioDebugCamera").GetComponent<Camera>();
		MEIJDLOIMCA = audioTypeScrollRectContent.GetComponent<ScrollListChild>().childItem;
		audioTypeButton.onClick.AddListener(BDELIMHFMKO);
		closeButton.onClick.AddListener(MIJLHLPJHGP);
		show3DRangeToggle.onValueChanged.AddListener(DLFBDIBLAJF);
		alignmentToggle.onValueChanged.AddListener(KLNILKIFCHH);
		KLNILKIFCHH(alignmentToggle.isOn);
		searchInputField.onEndEdit.AddListener(BEPCPOAKLPJ);
		delayTimeInputField.onEndEdit.AddListener(AMHOKOIOHAI);
		SuperGridScrollerController superGridScrollerController = debugInfoGrid;
		superGridScrollerController.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(superGridScrollerController.FNDPOPNPFMI, new Action<LoopGridViewItem>(LGIKFCALIDD));
		SuperGridScrollerController superGridScrollerController2 = debugInfoGrid;
		superGridScrollerController2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(superGridScrollerController2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(HEKNEJJLCFH));
		FEPOJINGMFA();
		OJNLLIDKJNH = true;
	}

	private void MIJLHLPJHGP()
	{
		PCLEDDAPKGO();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
	}

	[CompilerGenerated]
	private bool BDPAMFKOHKJ(KAKHFLBJHIJ CBJNHMPKKCN)
	{
		return CBJNHMPKKCN.HEFAJMPBHHL.IndexOf(EPMKIKHOFED, StringComparison.OrdinalIgnoreCase) < 0;
	}

	private void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void AMHOKOIOHAI(string EFAOABPGIJN)
	{
		if (float.TryParse(EFAOABPGIJN, out var result))
		{
			EFJAPPGCLGE = result;
		}
	}

	private void BFDNNGLDBNO()
	{
		KBMGGINDFGA.RemoveWhere((KAKHFLBJHIJ info) =>
		{
			if (info.GMGFIDINPKJ == null || !CriAtomPlugin.IsLibraryInitialized() || info.HLAIJFCOGBM.GetStatus() == CriAtomExPlayback.Status.Removed)
			{
				info.DHLNDNMFJBD?.CIHOBLAFLGL();
				info.GCIDJDKHNJD = DateTime.Now.Ticks;
				return true;
			}
			return false;
		});
		if (!(AudioVisualizationLogSystem.IMEHFOJFKKB != null) || !show3DRangeToggle.isOn)
		{
			return;
		}
		AudioVisualizationLogSystem.IMEHFOJFKKB.MCJFKEJFAGM(HEGILEOBHPJ);
		FLELBOCEBDK.Clear();
		AELFBFBCOKE.Clear();
		foreach (AudioVisualizationLogSystem.HLMHNDHHLJE item in HEGILEOBHPJ)
		{
			FLELBOCEBDK.Add(item.DONIJOKCEHD);
		}
		foreach (int key in JBOCNPIKAOM.Keys)
		{
			if (!FLELBOCEBDK.Contains(key))
			{
				AELFBFBCOKE.Add(key);
			}
		}
		foreach (int item2 in AELFBFBCOKE)
		{
			AudioVisualizationObject audioVisualizationObject = JBOCNPIKAOM.get_Item(item2);
			if (audioVisualizationObject != null)
			{
				audioVisualizationObject.ECACABAAFDJ = false;
				audioVisualizationObject.NIJCKENBIHJ();
				MACKLEJDLCN.Enqueue(audioVisualizationObject);
			}
			JBOCNPIKAOM.Remove(item2);
		}
		foreach (AudioVisualizationLogSystem.HLMHNDHHLJE item3 in HEGILEOBHPJ)
		{
			if (!JBOCNPIKAOM.TryGetValue(item3.DONIJOKCEHD, out var value))
			{
				if (MACKLEJDLCN.Count > 0)
				{
					value = MACKLEJDLCN.Dequeue();
				}
				else
				{
					GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/AudioChecker/AudioVisualizationHUD.prefab", HUDRoot);
					if (gameObject != null)
					{
						value = gameObject.GetComponent<AudioVisualizationObject>();
					}
				}
				if (value != null)
				{
					JBOCNPIKAOM.set_Item(item3.DONIJOKCEHD, value);
				}
			}
			if (value != null)
			{
				value.ECACABAAFDJ = true;
				value.ODABMLGKIBL = item3.EFAOABPGIJN;
				value.targetPos = item3.MJKKFAGFKPA;
				value.FADKNEGGNHE();
			}
		}
	}
}
