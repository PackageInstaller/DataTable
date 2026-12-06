using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GF2.UI;

[RequireComponent(typeof(LoopListView2ForChat))]
public class SuperChatScrollerController : MonoBehaviour, PHFACKBLKDH, NNANODBMIKL, BDKIMGAMFOB
{
	[CompilerGenerated]
	private Action<int, LoopListViewItem2ForChat> CAEFEOKAEDP__BackingField;

	[CompilerGenerated]
	private Action<LoopListViewItem2ForChat> DHPABNPIFEE__BackingField;

	[CompilerGenerated]
	private Func<int, int> FHOLNCHNLAB__BackingField;

	private LoopListView2ForChat CAFFCALLNFK;

	private Action GCBLDEFFJLG;

	private bool GMGOIDMFEID;

	[CompilerGenerated]
	private JLKODOKJPJH FPLNBHPNMPK__BackingField;

	private IList<uint> IMMMFJKCAHE = new List<uint>();

	public Action<int, LoopListViewItem2ForChat> PLPAJEHLGFB
	{
		[CompilerGenerated]
		get
		{
			return CAEFEOKAEDP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CAEFEOKAEDP__BackingField = value;
		}
	}

	public Action<LoopListViewItem2ForChat> FNDPOPNPFMI
	{
		[CompilerGenerated]
		get
		{
			return DHPABNPIFEE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DHPABNPIFEE__BackingField = value;
		}
	}

	public Func<int, int> LEMBBJJMKGB
	{
		[CompilerGenerated]
		get
		{
			return FHOLNCHNLAB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FHOLNCHNLAB__BackingField = value;
		}
	}

	public bool JMPMDLNJKKJ
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and F8
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ < (int)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	public RectTransform NGKDJOAJPGD
	{
		get
		{
			if ((bool)CAFFCALLNFK)
			{
				return CAFFCALLNFK.DKCGJFAINGC;
			}
			return null;
		}
	}

	public JLKODOKJPJH PDFHJOCFOHM
	{
		[CompilerGenerated]
		get
		{
			return FPLNBHPNMPK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FPLNBHPNMPK__BackingField = value;
		}
	}

	public bool NNBMBEKBOEM
	{
		get
		{
			if (CAFFCALLNFK != null)
			{
				return CAFFCALLNFK.NNBMBEKBOEM;
			}
			return false;
		}
	}

	public ScrollRect PJDIBFNAAMB
	{
		get
		{
			if (CAFFCALLNFK != null)
			{
				return CAFFCALLNFK.JCDPLPCPPDA;
			}
			return null;
		}
	}

	public int NDHGHLJMJKB
	{
		get
		{
			return CAFFCALLNFK.OKNMDDOCCPI;
		}
		set
		{
			if (!GMGOIDMFEID)
			{
				Awake();
			}
			CAFFCALLNFK.FHFAPLPACHG(value, HAGCBPBCANE: false);
			CAFFCALLNFK.HCGEOCMKBIB();
		}
	}

	public event Action<IReadOnlyList<LoopListViewItem2ForChat>> PJLNOJGLAJF;

	public event Action<PointerEventData> BONEDDNPILJ;

	public event Action<PointerEventData> DIHJNMIPNJM;

	public event Action<PointerEventData> JHHKBEGIHCL;

	public event Action<Vector2> FGGLICCFMMH;

	public event Action<int> GCCDNBOHKMK;

	public event Action CGECMKLPJAO;

	public event Action KDNAGCJIADK;

	public event Action NMECDPIEDPL;

	public void CHMBEHKCGJE(int JFDBEBMJNEE, float MKEMAJFGGCH)
	{
		CAFFCALLNFK.NEAGEGMOMMB(JFDBEBMJNEE, MKEMAJFGGCH);
		CAFFCALLNFK.JMGKEPAKEFK();
		GCCDNBOHKMK?.Invoke(JFDBEBMJNEE);
	}

	public void MIKPPGCBDMC()
	{
		CAFFCALLNFK.FIPAMAJONPD();
	}

	private void Awake()
	{
		if (GMGOIDMFEID)
		{
			return;
		}
		GMGOIDMFEID = true;
		CAFFCALLNFK = base.gameObject.GetComponent<LoopListView2ForChat>();
		ScrollRect component = base.gameObject.GetComponent<ScrollRect>();
		VerticalLayoutGroup component2 = component.content.GetComponent<VerticalLayoutGroup>();
		HorizontalLayoutGroup component3 = component.content.GetComponent<HorizontalLayoutGroup>();
		LayoutGroup component4 = component.content.GetComponent<LayoutGroup>();
		if ((bool)component4)
		{
			component4.enabled = false;
		}
		List<NHKDEDIKPNO> list = new List<NHKDEDIKPNO>();
		NAAEKJCOIAI[] components = component.content.GetComponents<NAAEKJCOIAI>();
		foreach (NAAEKJCOIAI nAAEKJCOIAI in components)
		{
			if (nAAEKJCOIAI.BJPHPFFLPPA == null)
			{
				LoggerHelper.Error("虚拟列表content下Prefab为空：" + ENGMGLPAKGK.LFABLBHJIIM(component.content.gameObject));
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(nAAEKJCOIAI.BJPHPFFLPPA, component.content);
			RectTransform component5 = gameObject.GetComponent<RectTransform>();
			gameObject.SetActive(value: false);
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			NHKDEDIKPNO nHKDEDIKPNO = new NHKDEDIKPNO();
			nHKDEDIKPNO.DOIDJKKCFGC = gameObject;
			if ((bool)component2)
			{
				if (CAFFCALLNFK.PNKPLKMAGAO)
				{
					component5.LLMGIEBKEDP(KFKBJFIBKKB.TopCenter);
					component5.AFNPHLIEGKK(AACPACOELMO.TopCenter);
				}
				nHKDEDIKPNO.LAKNGCEJOOK = component2.spacing;
				nHKDEDIKPNO.OPCKKDMOOKF = component2.padding;
			}
			if ((bool)component3)
			{
				nHKDEDIKPNO.LAKNGCEJOOK = component3.spacing;
				nHKDEDIKPNO.OPCKKDMOOKF = component3.padding;
			}
			list.Add(nHKDEDIKPNO);
		}
		if (list.Count == 0)
		{
			LoggerHelper.Error("虚拟列表content下Prefab为空：" + ENGMGLPAKGK.LFABLBHJIIM(CAFFCALLNFK.JCDPLPCPPDA.content.gameObject));
			return;
		}
		if (list.Count > 1)
		{
			string text = string.Join(",", list.Select((NHKDEDIKPNO conf) => conf.DOIDJKKCFGC.name));
			Debug.Log("虚拟列表多Prefab: " + ENGMGLPAKGK.LFABLBHJIIM(component.content.gameObject) + " prefabType顺序[" + text + "]");
		}
		ContentSizeFitter component6 = component.content.GetComponent<ContentSizeFitter>();
		if ((bool)component6 && component6.enabled)
		{
			component6.enabled = false;
		}
		CAFFCALLNFK.JNKAFBBEGMK(list);
		CAFFCALLNFK.HBHOBOKBGFC(0, NFDEBNOFKEH, PDFHJOCFOHM);
		LoopListView2ForChat cAFFCALLNFK = CAFFCALLNFK;
		cAFFCALLNFK.mOnBeginDragAction = (Action<PointerEventData>)Delegate.Combine(cAFFCALLNFK.mOnBeginDragAction, new Action<PointerEventData>(EBBHGBHBHFJ));
		LoopListView2ForChat cAFFCALLNFK2 = CAFFCALLNFK;
		cAFFCALLNFK2.mOnEndDragAction = (Action<PointerEventData>)Delegate.Combine(cAFFCALLNFK2.mOnEndDragAction, new Action<PointerEventData>(OLHPBJMCEAA));
		LoopListView2ForChat cAFFCALLNFK3 = CAFFCALLNFK;
		cAFFCALLNFK3.mOnDragingAction = (Action<PointerEventData>)Delegate.Combine(cAFFCALLNFK3.mOnDragingAction, new Action<PointerEventData>(CDPKNDCJOBN));
		LoopListView2ForChat cAFFCALLNFK4 = CAFFCALLNFK;
		cAFFCALLNFK4.mOnScrollValueChange = (Action<Vector2>)Delegate.Combine(cAFFCALLNFK4.mOnScrollValueChange, new Action<Vector2>(EBEJAHNOFIJ));
		LoopListView2ForChat cAFFCALLNFK5 = CAFFCALLNFK;
		cAFFCALLNFK5.mOnSnapItemFinished = (Action<LoopListView2ForChat, LoopListViewItem2ForChat>)Delegate.Combine(cAFFCALLNFK5.mOnSnapItemFinished, new Action<LoopListView2ForChat, LoopListViewItem2ForChat>(AIMMFNJFMOI));
		CAFFCALLNFK.PJLNOJGLAJF += AIFCIKFHOFB;
	}

	public IReadOnlyList<LoopListViewItem2ForChat> LIEAFHPMJJP()
	{
		return CAFFCALLNFK.LIEAFHPMJJP();
	}

	private void OnDestroy()
	{
		FNDPOPNPFMI = null;
		PLPAJEHLGFB = null;
		LEMBBJJMKGB = null;
		CAFFCALLNFK.PJLNOJGLAJF -= AIFCIKFHOFB;
		LoopListView2ForChat cAFFCALLNFK = CAFFCALLNFK;
		cAFFCALLNFK.mOnBeginDragAction = (Action<PointerEventData>)Delegate.Remove(cAFFCALLNFK.mOnBeginDragAction, new Action<PointerEventData>(EBBHGBHBHFJ));
		LoopListView2ForChat cAFFCALLNFK2 = CAFFCALLNFK;
		cAFFCALLNFK2.mOnEndDragAction = (Action<PointerEventData>)Delegate.Remove(cAFFCALLNFK2.mOnEndDragAction, new Action<PointerEventData>(OLHPBJMCEAA));
		LoopListView2ForChat cAFFCALLNFK3 = CAFFCALLNFK;
		cAFFCALLNFK3.mOnDragingAction = (Action<PointerEventData>)Delegate.Remove(cAFFCALLNFK3.mOnDragingAction, new Action<PointerEventData>(CDPKNDCJOBN));
		LoopListView2ForChat cAFFCALLNFK4 = CAFFCALLNFK;
		cAFFCALLNFK4.mOnScrollValueChange = (Action<Vector2>)Delegate.Remove(cAFFCALLNFK4.mOnScrollValueChange, new Action<Vector2>(EBEJAHNOFIJ));
		LoopListView2ForChat cAFFCALLNFK5 = CAFFCALLNFK;
		cAFFCALLNFK5.mOnSnapItemFinished = (Action<LoopListView2ForChat, LoopListViewItem2ForChat>)Delegate.Remove(cAFFCALLNFK5.mOnSnapItemFinished, new Action<LoopListView2ForChat, LoopListViewItem2ForChat>(AIMMFNJFMOI));
		BONEDDNPILJ = null;
		DIHJNMIPNJM = null;
		JHHKBEGIHCL = null;
		FGGLICCFMMH = null;
	}

	private void EBBHGBHBHFJ(PointerEventData LBOJDPGAFCH)
	{
		BONEDDNPILJ?.Invoke(LBOJDPGAFCH);
	}

	public void HCGEOCMKBIB()
	{
		if (!GMGOIDMFEID)
		{
			Awake();
		}
		CAFFCALLNFK.HCGEOCMKBIB();
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE, bool IBNEEGGFFAD = true, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		if (IBNEEGGFFAD)
		{
			NEFJKEMKFAH(JFDBEBMJNEE, ECEEOMFCHKE);
			return;
		}
		CAFFCALLNFK.NEAGEGMOMMB(JFDBEBMJNEE, 0f);
		CAFFCALLNFK.JMGKEPAKEFK();
		ECEEOMFCHKE?.Invoke();
		GCCDNBOHKMK?.Invoke(JFDBEBMJNEE);
	}

	private void CDPKNDCJOBN(PointerEventData LBOJDPGAFCH)
	{
		JHHKBEGIHCL?.Invoke(LBOJDPGAFCH);
	}

	public void CHHMMJAGMHA()
	{
		if (!GMGOIDMFEID)
		{
			Awake();
		}
		CAFFCALLNFK.CHHMMJAGMHA();
	}

	public void OIKPCDMHNEH()
	{
		CAFFCALLNFK.GOIDGILAGFI();
	}

	public void FHFAPLPACHG(int CCFNJIAIHMB)
	{
		if (!GMGOIDMFEID)
		{
			Awake();
		}
		CAFFCALLNFK.FHFAPLPACHG(CCFNJIAIHMB, HAGCBPBCANE: false);
	}

	private void AIFCIKFHOFB(IReadOnlyList<LoopListViewItem2ForChat> CGPDDCAAGID)
	{
		PJLNOJGLAJF?.Invoke(CGPDDCAAGID);
		GCCDNBOHKMK?.Invoke(-1);
	}

	[Obsolete("弃用")]
	public void CHMBEHKCGJE(GameObject PJIBLJBPEAO, bool IBNEEGGFFAD = true, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		throw new Exception("此方法弃用");
	}

	public void EIIEDBELKHI(IList<uint> IMMMFJKCAHE)
	{
		this.IMMMFJKCAHE = IMMMFJKCAHE;
	}

	public void JDMHGECDCBO()
	{
		CAFFCALLNFK.JCDPLPCPPDA.StopMovement();
	}

	public void NEFJKEMKFAH(int JFDBEBMJNEE, Action ECEEOMFCHKE = null, float BNICGKBHEFB = 3000f)
	{
		CAFFCALLNFK.EAAJOEAMNAK(JFDBEBMJNEE, BNICGKBHEFB);
		GCBLDEFFJLG = ECEEOMFCHKE;
		GCCDNBOHKMK?.Invoke(JFDBEBMJNEE);
	}

	public void OOBMAFNFHCM()
	{
		CAFFCALLNFK.KLIHPBHEEFL();
		CGECMKLPJAO?.Invoke();
	}

	private LoopListViewItem2ForChat NFDEBNOFKEH(LoopListView2ForChat OECAIDKGGGG, int FBLOLLOFEGM)
	{
		int num = 0;
		if (LEMBBJJMKGB != null)
		{
			num = LEMBBJJMKGB(FBLOLLOFEGM);
			int count = OECAIDKGGGG.LHCACGOCLPJ.Count;
			if (num < 0 || num >= count)
			{
				LoggerHelper.Error($"{ENGMGLPAKGK.LFABLBHJIIM(gameObject)} 虚拟列表prefabType越界: {num}, 有效范围0..{count - 1}, 已回落0号prefab");
				num = 0;
			}
		}
		LoopListViewItem2ForChat loopListViewItem2ForChat = OECAIDKGGGG.PIJCOLNPJJD(num);
		if (loopListViewItem2ForChat == null)
		{
			LoggerHelper.Error($"{ENGMGLPAKGK.LFABLBHJIIM(gameObject)} 未能正确实例化虚拟列表Item, prefabType:{num}");
			return null;
		}
		loopListViewItem2ForChat.KCADELJACPM = num;
		if (!loopListViewItem2ForChat.LNNPDIMKPEC)
		{
			loopListViewItem2ForChat.LNNPDIMKPEC = true;
			ContentSizeFitter contentSizeFitter = loopListViewItem2ForChat.gameObject.GGIKAPJFCNL<ContentSizeFitter>();
			if (OECAIDKGGGG.OAJFBIPKEBA)
			{
				contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
				contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			}
			else
			{
				contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
				contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			}
			FNDPOPNPFMI?.Invoke(loopListViewItem2ForChat);
		}
		PLPAJEHLGFB?.Invoke(FBLOLLOFEGM, loopListViewItem2ForChat);
		return loopListViewItem2ForChat;
	}

	public IReadOnlyList<GameObject> MNHIIJICEKM()
	{
		return (IReadOnlyList<GameObject>)(from view in CAFFCALLNFK.LIEAFHPMJJP()
			select view.gameObject);
	}

	private void OLHPBJMCEAA(PointerEventData LBOJDPGAFCH)
	{
		DIHJNMIPNJM?.Invoke(LBOJDPGAFCH);
	}

	public int FOFDJMEODGG(uint KOKKEMABOMA)
	{
		if (IMMMFJKCAHE == null)
		{
			LoggerHelper.Error("ItemIdList is null");
			return -1;
		}
		return IMMMFJKCAHE.IndexOf(KOKKEMABOMA);
	}

	private void AIMMFNJFMOI(LoopListView2ForChat AJHOHMNKFJH, LoopListViewItem2ForChat MHKAFCPGLBK)
	{
		if (GCBLDEFFJLG != null)
		{
			GCBLDEFFJLG();
			GCBLDEFFJLG = null;
		}
	}

	private void Start()
	{
	}

	public void GDHKJHHKLAN(int JFDBEBMJNEE)
	{
		CAFFCALLNFK.JPDAIMOFLDE(JFDBEBMJNEE);
		KDNAGCJIADK?.Invoke();
	}

	public GameObject NBLENEFDOAL(int JFDBEBMJNEE)
	{
		LoopListViewItem2ForChat loopListViewItem2ForChat = CAFFCALLNFK.HLGHJGFADJB(JFDBEBMJNEE);
		if (loopListViewItem2ForChat == null)
		{
			return null;
		}
		return loopListViewItem2ForChat.gameObject;
	}

	public LoopListViewItem2ForChat LKJODPPBHEN(int JFDBEBMJNEE)
	{
		LoopListViewItem2ForChat loopListViewItem2ForChat = CAFFCALLNFK.HLGHJGFADJB(JFDBEBMJNEE);
		if (loopListViewItem2ForChat == null)
		{
			return null;
		}
		return loopListViewItem2ForChat;
	}

	public void OOBMAFNFHCM(int JFDBEBMJNEE)
	{
		GDHKJHHKLAN(JFDBEBMJNEE);
	}

	private void EBEJAHNOFIJ(Vector2 AOFBMHNMJHP)
	{
		FGGLICCFMMH?.Invoke(AOFBMHNMJHP);
	}

	public bool NFPCBJLKFBL(int JFDBEBMJNEE)
	{
		return CAFFCALLNFK.HLGHJGFADJB(JFDBEBMJNEE) != null;
	}
}
