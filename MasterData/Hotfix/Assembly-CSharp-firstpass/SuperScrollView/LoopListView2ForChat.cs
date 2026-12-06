using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuperScrollView;

public class LoopListView2ForChat : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private class CBMANCGIHDF
	{
		public NCBFNAAGEMK FHCHAOACHGK;

		public int GADFOJFENAM;

		public float PKLDJFBLCAO;

		public float FAEKJAPCIJI;

		public bool BLCEMGKEPBJ;

		public bool MOHLBFDKEEG;

		public int ODGOHLCFAFI = -1;

		public float CDMBKLJBMDI = -1f;

		public void NIJCKENBIHJ()
		{
			FHCHAOACHGK = NCBFNAAGEMK.NoTargetSet;
			ODGOHLCFAFI = -1;
			BLCEMGKEPBJ = false;
			CDMBKLJBMDI = -1f;
		}
	}

	private Dictionary<string, ANEMIGENLHB> PKELODOKABD = new Dictionary<string, ANEMIGENLHB>();

	private List<ANEMIGENLHB> IOJKHPGPEDF = new List<ANEMIGENLHB>();

	[SerializeField]
	private List<NHKDEDIKPNO> mItemPrefabDataList = new List<NHKDEDIKPNO>();

	[SerializeField]
	private NALAEBGNPGP mArrangeType;

	private List<LoopListViewItem2ForChat> FEDBDKKLNEB = new List<LoopListViewItem2ForChat>();

	private RectTransform JMOAHPELGOO;

	private ScrollRect CAIECOMPLCA;

	private RectTransform CHMEPNKBNBC;

	private RectTransform PKMJLNHIDMJ;

	private float PBACLEGONIP = 20f;

	private int GBIIJKFIOHC;

	private bool FIIOGKEDHEO;

	private Func<LoopListView2ForChat, int, LoopListViewItem2ForChat> AOMGMPGOALP;

	private Vector3[] GNFPNIBBHJK = new Vector3[4];

	private Vector3[] ANAEGKMCJFC = new Vector3[4];

	private int CEDMOGEEJBE;

	private int JGOFBAILOLK;

	private bool KAMDAHDNENM = true;

	private bool DDHFENJKMEM = true;

	private DHGOEAHMMMA JGKKDBNEEHE;

	private float FPMFKFJGAOF = 600f;

	private float CAEACJCOCNL = 500f;

	private float GOMMLKDBJKC = 600f;

	private float MPBHDGCLCLB = 500f;

	[SerializeField]
	private bool mSupportScrollBar = true;

	private bool IAILPILPLIJ;

	private PointerEventData PJFOGBKOFEB;

	public Action<PointerEventData> mOnBeginDragAction;

	public Action<PointerEventData> mOnDragingAction;

	public Action<PointerEventData> mOnEndDragAction;

	public Action<Vector2> mOnScrollValueChange;

	private int DHIFFMOKCFL;

	private float KOMMGFHNGGN;

	private float PPOJGKAPCPF;

	private float EKCIDMNKPKA = 0.3f;

	private float ODFEFEACFCJ = 0.1f;

	private float IENEAMEGAEO = 145f;

	private float OBAGNNCOJMK = 3400f;

	[SerializeField]
	private bool mItemSnapEnable;

	private Vector3 OEPCJIHKCIA = Vector3.zero;

	public Action<LoopListView2ForChat, LoopListViewItem2ForChat> mOnSnapItemFinished;

	public Action<LoopListView2ForChat, LoopListViewItem2ForChat> mOnSnapNearestChanged;

	private int FMOIKKBAJEB = -1;

	private Vector2 MCHELLJKCIK;

	private bool GPKAPEMJODI;

	private int FJDJGGPLELF = 1;

	[SerializeField]
	private Vector2 mViewPortSnapPivot = Vector2.zero;

	[SerializeField]
	private Vector2 mItemSnapPivot = Vector2.zero;

	private ClickEventListener LAOJCPKEKNH;

	private CBMANCGIHDF HBGLIHECBNJ = new CBMANCGIHDF();

	private Vector3 GNNNKOMNGGJ = Vector3.zero;

	private bool CLLILLNJOCC;

	private int ILNAIKDPAIJ;

	public Action<LoopListView2ForChat> OnListViewStart;

	private bool BNMHEPFDBGJ;

	[SerializeField]
	private bool mControlChild;

	public NALAEBGNPGP AOONHEONOMH
	{
		get
		{
			return mArrangeType;
		}
		set
		{
			mArrangeType = value;
		}
	}

	public bool NNBMBEKBOEM => BNMHEPFDBGJ;

	public bool PNKPLKMAGAO
	{
		get
		{
			return mControlChild;
		}
		set
		{
			if (mControlChild != value)
			{
				mControlChild = value;
				FHNFCGCEONO();
			}
		}
	}

	public List<NHKDEDIKPNO> LHCACGOCLPJ => mItemPrefabDataList;

	public List<LoopListViewItem2ForChat> NBGJBKAKGMN => FEDBDKKLNEB;

	public bool OAJFBIPKEBA => FIIOGKEDHEO;

	public int OKNMDDOCCPI => GBIIJKFIOHC;

	public RectTransform DKCGJFAINGC => JMOAHPELGOO;

	public ScrollRect JCDPLPCPPDA => CAIECOMPLCA;

	public bool OCIOEKODNBC => IAILPILPLIJ;

	public bool HKJOIOMMKHG
	{
		get
		{
			return mItemSnapEnable;
		}
		set
		{
			mItemSnapEnable = value;
		}
	}

	public bool HKKBGPGDHDI
	{
		get
		{
			return mSupportScrollBar;
		}
		set
		{
			mSupportScrollBar = value;
		}
	}

	public float HCCHDDHJPKP
	{
		get
		{
			return OBAGNNCOJMK;
		}
		set
		{
			OBAGNNCOJMK = value;
		}
	}

	public int OPDDMFMMOIB => FEDBDKKLNEB.Count;

	public float FCBAPBJEOMG
	{
		get
		{
			if (FIIOGKEDHEO)
			{
				return PKMJLNHIDMJ.rect.height;
			}
			return PKMJLNHIDMJ.rect.width;
		}
	}

	public float OOLJNABNOPN => PKMJLNHIDMJ.rect.width;

	public float GPLLFLEIBFJ => PKMJLNHIDMJ.rect.height;

	public int FANOIANOPHH => FMOIKKBAJEB;

	public event Action<IReadOnlyList<LoopListViewItem2ForChat>> PJLNOJGLAJF;

	private float OIBLGLBDHCL(int FBLOLLOFEGM)
	{
		return JGKKDBNEEHE.OIBLGLBDHCL(FBLOLLOFEGM);
	}

	private void Start()
	{
		if (OnListViewStart != null)
		{
			OnListViewStart(this);
		}
	}

	private void Update()
	{
		if (!CLLILLNJOCC)
		{
			return;
		}
		PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
		if (GPKAPEMJODI)
		{
			GPKAPEMJODI = false;
			if (FIIOGKEDHEO)
			{
				if (CAIECOMPLCA.velocity.y * MCHELLJKCIK.y > 0f)
				{
					CAIECOMPLCA.velocity = MCHELLJKCIK;
				}
			}
			else if (CAIECOMPLCA.velocity.x * MCHELLJKCIK.x > 0f)
			{
				CAIECOMPLCA.velocity = MCHELLJKCIK;
			}
		}
		if (mSupportScrollBar)
		{
			JGKKDBNEEHE.Update(EMLKIPEMFDD: false);
		}
		ONGKOMNOEHG();
		DJEJJENLCMB(FPMFKFJGAOF, GOMMLKDBJKC, CAEACJCOCNL, MPBHDGCLCLB);
		LMGJJOJDDCJ();
		OEPCJIHKCIA = JMOAHPELGOO.anchoredPosition3D;
		if (BNMHEPFDBGJ)
		{
			BNMHEPFDBGJ = false;
			ICIBDOIHGAH();
		}
	}

	public void JMGKEPAKEFK()
	{
		ONGKOMNOEHG(EGJMJPGDGIL: true);
	}

	public void KLIHPBHEEFL()
	{
		if (FEDBDKKLNEB.Count != 0)
		{
			KPDCMHCONBF(FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH);
		}
	}

	private void DHNKLMHGFJC()
	{
		LAOJCPKEKNH = null;
		Scrollbar scrollbar = null;
		if (FIIOGKEDHEO && CAIECOMPLCA.verticalScrollbar != null)
		{
			scrollbar = CAIECOMPLCA.verticalScrollbar;
		}
		if (!FIIOGKEDHEO && CAIECOMPLCA.horizontalScrollbar != null)
		{
			scrollbar = CAIECOMPLCA.horizontalScrollbar;
		}
		if (!(scrollbar == null))
		{
			ClickEventListener clickEventListener = (LAOJCPKEKNH = ClickEventListener.GMBACJEEACH(scrollbar.gameObject));
			clickEventListener.DDFHHAPKALE(PMIPMGEKABA);
			clickEventListener.LNFNHNPBBBN(CFKJMCNOJLK);
		}
	}

	public void LEGFODDCFFP(bool HAGCBPBCANE = true)
	{
		PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
		if (HAGCBPBCANE)
		{
			JMOAHPELGOO.anchoredPosition3D = Vector3.zero;
		}
		PFKACGGHHEP();
	}

	public void BCHFPAIGGDC(int FBLOLLOFEGM)
	{
		LoopListViewItem2ForChat loopListViewItem2ForChat = HLGHJGFADJB(FBLOLLOFEGM);
		if (loopListViewItem2ForChat == null)
		{
			return;
		}
		if (mSupportScrollBar)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem2ForChat.HEBBAPGFALO.rect.height, loopListViewItem2ForChat.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem2ForChat.HEBBAPGFALO.rect.width, loopListViewItem2ForChat.HHNFJCNFFPH);
			}
		}
		GKBBFCABKLL();
		FJMOMGDEIOC();
	}

	public void CHHMMJAGMHA()
	{
		ICIBDOIHGAH();
	}

	private void OCCCGBGPAAA(PointerEventData IKDKPBFGCLO)
	{
		if (PJFOGBKOFEB == null)
		{
			PJFOGBKOFEB = new PointerEventData(EventSystem.current);
		}
		PJFOGBKOFEB.button = IKDKPBFGCLO.button;
		PJFOGBKOFEB.position = IKDKPBFGCLO.position;
		PJFOGBKOFEB.pointerPressRaycast = IKDKPBFGCLO.pointerPressRaycast;
		PJFOGBKOFEB.pointerCurrentRaycast = IKDKPBFGCLO.pointerCurrentRaycast;
	}

	public void EAAJOEAMNAK(int FBLOLLOFEGM, float BNICGKBHEFB = -1f)
	{
		if (GBIIJKFIOHC > 0)
		{
			if (FBLOLLOFEGM >= GBIIJKFIOHC)
			{
				FBLOLLOFEGM = GBIIJKFIOHC - 1;
			}
			if (FBLOLLOFEGM < 0)
			{
				FBLOLLOFEGM = 0;
			}
		}
		CAIECOMPLCA.StopMovement();
		HBGLIHECBNJ.GADFOJFENAM = FBLOLLOFEGM;
		HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.TargetHasSet;
		HBGLIHECBNJ.BLCEMGKEPBJ = true;
		HBGLIHECBNJ.CDMBKLJBMDI = BNICGKBHEFB;
	}

	public void NEAGEGMOMMB(int FBLOLLOFEGM, float MKEMAJFGGCH)
	{
		CAIECOMPLCA.StopMovement();
		HBGLIHECBNJ.NIJCKENBIHJ();
		if (GBIIJKFIOHC == 0 || (FBLOLLOFEGM < 0 && GBIIJKFIOHC > 0))
		{
			return;
		}
		if (GBIIJKFIOHC > 0 && FBLOLLOFEGM >= GBIIJKFIOHC)
		{
			FBLOLLOFEGM = GBIIJKFIOHC - 1;
		}
		if (MKEMAJFGGCH < 0f)
		{
			MKEMAJFGGCH = 0f;
		}
		Vector3 zero = Vector3.zero;
		float num = FCBAPBJEOMG;
		if (MKEMAJFGGCH > num)
		{
			MKEMAJFGGCH = num;
		}
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			float num2 = JMOAHPELGOO.anchoredPosition3D.y;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			zero.y = 0f - num2 - MKEMAJFGGCH;
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			float num3 = JMOAHPELGOO.anchoredPosition3D.y;
			if (num3 > 0f)
			{
				num3 = 0f;
			}
			zero.y = 0f - num3 + MKEMAJFGGCH;
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			float num4 = JMOAHPELGOO.anchoredPosition3D.x;
			if (num4 > 0f)
			{
				num4 = 0f;
			}
			zero.x = 0f - num4 + MKEMAJFGGCH;
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			float num5 = JMOAHPELGOO.anchoredPosition3D.x;
			if (num5 < 0f)
			{
				num5 = 0f;
			}
			zero.x = 0f - num5 - MKEMAJFGGCH;
		}
		ODEAKJIFMIA();
		LoopListViewItem2ForChat loopListViewItem2ForChat = KIAKEPJPNOP(FBLOLLOFEGM);
		if (loopListViewItem2ForChat == null)
		{
			LMGJJOJDDCJ();
			return;
		}
		if (FIIOGKEDHEO)
		{
			zero.x = loopListViewItem2ForChat.EGBHPIOMCFM;
		}
		else
		{
			zero.y = loopListViewItem2ForChat.EGBHPIOMCFM;
		}
		loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D = zero;
		if (mSupportScrollBar)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem2ForChat.HEBBAPGFALO.rect.height, loopListViewItem2ForChat.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem2ForChat.HEBBAPGFALO.rect.width, loopListViewItem2ForChat.HHNFJCNFFPH);
			}
		}
		FEDBDKKLNEB.Add(loopListViewItem2ForChat);
		GKBBFCABKLL();
		DJEJJENLCMB(num + 100f, num + 100f, num, num);
		AFBDBPOGFMH();
		LMGJJOJDDCJ();
		PFKACGGHHEP();
		ONGKOMNOEHG(EGJMJPGDGIL: false, IOGHBGJBGGE: true);
	}

	public void FHFAPLPACHG(int ODCLEJNOGJF, bool HAGCBPBCANE = true)
	{
		if (ODCLEJNOGJF == GBIIJKFIOHC)
		{
			return;
		}
		HBGLIHECBNJ.NIJCKENBIHJ();
		GBIIJKFIOHC = ODCLEJNOGJF;
		if (GBIIJKFIOHC < 0)
		{
			mSupportScrollBar = false;
		}
		if (mSupportScrollBar)
		{
			JGKKDBNEEHE.MELFNIGCDHO(GBIIJKFIOHC);
		}
		else
		{
			JGKKDBNEEHE.MELFNIGCDHO(0);
		}
		if (GBIIJKFIOHC == 0)
		{
			JGOFBAILOLK = 0;
			CEDMOGEEJBE = 0;
			DDHFENJKMEM = false;
			KAMDAHDNENM = false;
			ODEAKJIFMIA();
			LMGJJOJDDCJ();
			GKBBFCABKLL();
			return;
		}
		if (JGOFBAILOLK >= GBIIJKFIOHC)
		{
			JGOFBAILOLK = GBIIJKFIOHC - 1;
		}
		FJDJGGPLELF = 1;
		DDHFENJKMEM = true;
		KAMDAHDNENM = true;
		if (HAGCBPBCANE)
		{
			NEAGEGMOMMB(0, 0f);
			return;
		}
		if (FEDBDKKLNEB.Count == 0)
		{
			NEAGEGMOMMB(0, 0f);
			return;
		}
		int num = GBIIJKFIOHC - 1;
		if (FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1).CKBCDPFIMLH <= num)
		{
			GKBBFCABKLL();
			FJMOMGDEIOC();
		}
		else
		{
			NEAGEGMOMMB(num, 0f);
		}
	}

	private void ODEAKJIFMIA()
	{
		foreach (LoopListViewItem2ForChat item in FEDBDKKLNEB)
		{
			MPMEMMPGJID(item);
		}
		FEDBDKKLNEB.Clear();
	}

	private void LJBMLNNOHGF()
	{
		if (FEDBDKKLNEB.Count == 0)
		{
			return;
		}
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2ForChat loopListViewItem2ForChat2 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num = CNFKCLJHEPF();
			if (loopListViewItem2ForChat.BJHMKIKDFBG > 0f || (loopListViewItem2ForChat.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem2ForChat.BJHMKIKDFBG != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (0f - loopListViewItem2ForChat2.BENPJIOPEPG > num || (loopListViewItem2ForChat2.CKBCDPFIMLH == JGOFBAILOLK && 0f - loopListViewItem2ForChat2.BENPJIOPEPG != num))
			{
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat3 = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2ForChat loopListViewItem2ForChat4 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num2 = CNFKCLJHEPF();
			if (loopListViewItem2ForChat3.BENPJIOPEPG < 0f || (loopListViewItem2ForChat3.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem2ForChat3.BENPJIOPEPG != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (loopListViewItem2ForChat4.BJHMKIKDFBG > num2 || (loopListViewItem2ForChat4.CKBCDPFIMLH == JGOFBAILOLK && loopListViewItem2ForChat4.BJHMKIKDFBG != num2))
			{
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat5 = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2ForChat loopListViewItem2ForChat6 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num3 = CNFKCLJHEPF();
			if (loopListViewItem2ForChat5.KPIDKKGGJCB < 0f || (loopListViewItem2ForChat5.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem2ForChat5.KPIDKKGGJCB != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (loopListViewItem2ForChat6.AFNNAFMKBIB > num3 || (loopListViewItem2ForChat6.CKBCDPFIMLH == JGOFBAILOLK && loopListViewItem2ForChat6.AFNNAFMKBIB != num3))
			{
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat7 = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2ForChat loopListViewItem2ForChat8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num4 = CNFKCLJHEPF();
			if (loopListViewItem2ForChat7.AFNNAFMKBIB > 0f || (loopListViewItem2ForChat7.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem2ForChat7.AFNNAFMKBIB != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (0f - loopListViewItem2ForChat8.KPIDKKGGJCB > num4 || (loopListViewItem2ForChat8.CKBCDPFIMLH == JGOFBAILOLK && 0f - loopListViewItem2ForChat8.KPIDKKGGJCB != num4))
			{
				FJMOMGDEIOC();
			}
		}
	}

	private void FHNFCGCEONO()
	{
	}

	public LoopListViewItem2ForChat PIJCOLNPJJD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= mItemPrefabDataList.Count)
		{
			return null;
		}
		return PIJCOLNPJJD(mItemPrefabDataList.get_Item(JFDBEBMJNEE).DOIDJKKCFGC.name);
	}

	private void ICIBDOIHGAH()
	{
		IReadOnlyList<LoopListViewItem2ForChat> obj = LIEAFHPMJJP();
		PJLNOJGLAJF?.Invoke(obj);
	}

	public void FIPAMAJONPD()
	{
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(0f, 1f);
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(0f, 0f);
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(0f, 1f);
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(1f, 1f);
		}
	}

	private void OnRectTransformDimensionsChange()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)checked((byte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_000b: Stack underflow*/;
	}

	private void OKJEPDLPOEP(RectTransform AHKOKMMOBLO)
	{
		ICanvasElement[] componentsInChildren = AHKOKMMOBLO.GetComponentsInChildren<ICanvasElement>();
		ICanvasElement[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Rebuild(CanvasUpdate.Layout);
		}
		array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Rebuild(CanvasUpdate.PostLayout);
		}
	}

	private void LMGJJOJDDCJ()
	{
		int count = IOJKHPGPEDF.Count;
		for (int i = 0; i < count; i++)
		{
			IOJKHPGPEDF.get_Item(i).KEFJEOHBJHF();
		}
	}

	private void GKBBFCABKLL()
	{
		float num = CNFKCLJHEPF();
		if (FIIOGKEDHEO)
		{
			if (JMOAHPELGOO.rect.height != num)
			{
				JMOAHPELGOO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
			}
		}
		else if (JMOAHPELGOO.rect.width != num)
		{
			JMOAHPELGOO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
		}
	}

	private void LJLIBLFHDHP(RectTransform HEGABFLFDNF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xE3*/;
		}
		/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void ONGKOMNOEHG(bool EGJMJPGDGIL = false, bool IOGHBGJBGGE = false)
	{
		if (mItemSnapEnable)
		{
			if (FIIOGKEDHEO)
			{
				FLOBCPMHOGG(EGJMJPGDGIL, IOGHBGJBGGE);
			}
			else
			{
				BMBNKOKJAKA(EGJMJPGDGIL, IOGHBGJBGGE);
			}
		}
	}

	public void EDPABJKNDMA()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ != ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void JNKAFBBEGMK(List<NHKDEDIKPNO> BBDDJFOGABC)
	{
		mItemPrefabDataList.Clear();
		mItemPrefabDataList.AddRange(BBDDJFOGABC);
	}

	public void HBHOBOKBGFC(int ABJLICGLNLM, Func<LoopListView2ForChat, int, LoopListViewItem2ForChat> ALCHBMFNHMH, JLKODOKJPJH PDFHJOCFOHM = null)
	{
		if (PDFHJOCFOHM != null)
		{
			FPMFKFJGAOF = PDFHJOCFOHM.FPMFKFJGAOF;
			CAEACJCOCNL = PDFHJOCFOHM.CAEACJCOCNL;
			GOMMLKDBJKC = PDFHJOCFOHM.GOMMLKDBJKC;
			MPBHDGCLCLB = PDFHJOCFOHM.MPBHDGCLCLB;
			EKCIDMNKPKA = PDFHJOCFOHM.EKCIDMNKPKA;
			ODFEFEACFCJ = PDFHJOCFOHM.ODFEFEACFCJ;
			IENEAMEGAEO = PDFHJOCFOHM.IENEAMEGAEO;
			PBACLEGONIP = PDFHJOCFOHM.PBACLEGONIP;
		}
		CAIECOMPLCA = gameObject.GetComponent<ScrollRect>();
		if (CAIECOMPLCA == null)
		{
			Debug.LogError("ListView Init Failed! ScrollRect component not found!");
			return;
		}
		if (FPMFKFJGAOF <= CAEACJCOCNL)
		{
			Debug.LogError("mDistanceForRecycle0 should be bigger than mDistanceForNew0");
		}
		if (GOMMLKDBJKC <= MPBHDGCLCLB)
		{
			Debug.LogError("mDistanceForRecycle1 should be bigger than mDistanceForNew1");
		}
		HBGLIHECBNJ.NIJCKENBIHJ();
		FIIOGKEDHEO = mArrangeType == NALAEBGNPGP.TopToBottom || mArrangeType == NALAEBGNPGP.BottomToTop;
		RectOffset rectOffset = mItemPrefabDataList.get_Item(0).OPCKKDMOOKF;
		if (OAJFBIPKEBA)
		{
			JGKKDBNEEHE = new DHGOEAHMMMA(PBACLEGONIP, rectOffset.top, rectOffset.bottom);
		}
		else
		{
			JGKKDBNEEHE = new DHGOEAHMMMA(PBACLEGONIP, rectOffset.left, rectOffset.right);
		}
		CHMEPNKBNBC = CAIECOMPLCA.GetComponent<RectTransform>();
		JMOAHPELGOO = CAIECOMPLCA.content;
		PKMJLNHIDMJ = CAIECOMPLCA.viewport;
		if (PKMJLNHIDMJ == null)
		{
			PKMJLNHIDMJ = CHMEPNKBNBC;
		}
		if (CAIECOMPLCA.horizontalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && CAIECOMPLCA.horizontalScrollbar != null)
		{
			Debug.LogError("ScrollRect.horizontalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
		}
		if (CAIECOMPLCA.verticalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && CAIECOMPLCA.verticalScrollbar != null)
		{
			Debug.LogError("ScrollRect.verticalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
		}
		CAIECOMPLCA.horizontal = !FIIOGKEDHEO;
		CAIECOMPLCA.vertical = FIIOGKEDHEO;
		DHNKLMHGFJC();
		FHJEMMBFJOG(PKMJLNHIDMJ);
		LJLIBLFHDHP(JMOAHPELGOO);
		NMECCHDLIEP(JMOAHPELGOO);
		NCMDHKLKBCP();
		AOMGMPGOALP = ALCHBMFNHMH;
		if (CLLILLNJOCC)
		{
			Debug.LogError("LoopListView2ForChat.InitListView method can be called only once.");
		}
		CLLILLNJOCC = true;
		LEGFODDCFFP();
		HBGLIHECBNJ.NIJCKENBIHJ();
		GBIIJKFIOHC = ABJLICGLNLM;
		if (GBIIJKFIOHC < 0)
		{
			mSupportScrollBar = false;
		}
		if (mSupportScrollBar)
		{
			JGKKDBNEEHE.MELFNIGCDHO(GBIIJKFIOHC);
		}
		else
		{
			JGKKDBNEEHE.MELFNIGCDHO(0);
		}
		JGOFBAILOLK = 0;
		CEDMOGEEJBE = 0;
		FJDJGGPLELF = 1;
		DDHFENJKMEM = true;
		KAMDAHDNENM = true;
		GKBBFCABKLL();
		CAIECOMPLCA.onValueChanged.AddListener(FGGLICCFMMH);
	}

	private void IOLFAANEBND()
	{
		if (FEDBDKKLNEB.Count == 0)
		{
			HBGLIHECBNJ.NIJCKENBIHJ();
			return;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.SnapMoveFinish)
		{
			if (HBGLIHECBNJ.GADFOJFENAM == FMOIKKBAJEB)
			{
				return;
			}
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.NoTargetSet;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.SnapMoving)
		{
			if (HBGLIHECBNJ.BLCEMGKEPBJ)
			{
				if (HBGLIHECBNJ.MOHLBFDKEEG)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat = MJKNHGDBPDA(HBGLIHECBNJ.GADFOJFENAM);
					if (loopListViewItem2ForChat == null)
					{
						HBGLIHECBNJ.NIJCKENBIHJ();
					}
					else if (loopListViewItem2ForChat.CKBCDPFIMLH == HBGLIHECBNJ.GADFOJFENAM)
					{
						HCNHOGMNKDM();
						HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem2ForChat.NECFPCPBBNN;
						HBGLIHECBNJ.FAEKJAPCIJI = 0f;
						HBGLIHECBNJ.MOHLBFDKEEG = false;
						HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
					}
					else if (HBGLIHECBNJ.ODGOHLCFAFI != loopListViewItem2ForChat.CKBCDPFIMLH)
					{
						HCNHOGMNKDM();
						HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem2ForChat.NECFPCPBBNN;
						HBGLIHECBNJ.FAEKJAPCIJI = 0f;
						HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
						HBGLIHECBNJ.MOHLBFDKEEG = true;
						HBGLIHECBNJ.ODGOHLCFAFI = loopListViewItem2ForChat.CKBCDPFIMLH;
					}
				}
				return;
			}
			if (HBGLIHECBNJ.GADFOJFENAM == FMOIKKBAJEB)
			{
				return;
			}
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.NoTargetSet;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.NoTargetSet)
		{
			if (HLGHJGFADJB(FMOIKKBAJEB) == null)
			{
				return;
			}
			HBGLIHECBNJ.GADFOJFENAM = FMOIKKBAJEB;
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.TargetHasSet;
			HBGLIHECBNJ.BLCEMGKEPBJ = false;
		}
		if (HBGLIHECBNJ.FHCHAOACHGK == NCBFNAAGEMK.TargetHasSet)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat2 = MJKNHGDBPDA(HBGLIHECBNJ.GADFOJFENAM);
			if (loopListViewItem2ForChat2 == null)
			{
				HBGLIHECBNJ.NIJCKENBIHJ();
			}
			else if (loopListViewItem2ForChat2.CKBCDPFIMLH == HBGLIHECBNJ.GADFOJFENAM)
			{
				HCNHOGMNKDM();
				HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem2ForChat2.NECFPCPBBNN;
				HBGLIHECBNJ.FAEKJAPCIJI = 0f;
				HBGLIHECBNJ.MOHLBFDKEEG = false;
				HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
			}
			else
			{
				HCNHOGMNKDM();
				HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem2ForChat2.NECFPCPBBNN;
				HBGLIHECBNJ.FAEKJAPCIJI = 0f;
				HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
				HBGLIHECBNJ.MOHLBFDKEEG = true;
				HBGLIHECBNJ.ODGOHLCFAFI = loopListViewItem2ForChat2.CKBCDPFIMLH;
			}
		}
	}

	public void PFKACGGHHEP()
	{
		if (FJDJGGPLELF <= 0)
		{
			FJDJGGPLELF = 1;
		}
	}

	private bool IJBNEACBHBA(float HIBJHKBGELE, ref int JFDBEBMJNEE, ref float IHOCPHIEBCH)
	{
		return JGKKDBNEEHE.FBCGHHMHPKA(HIBJHKBGELE, ref JFDBEBMJNEE, ref IHOCPHIEBCH);
	}

	public void EAODGHNHFKO()
	{
		for (int i = 0; i < FEDBDKKLNEB.Count; i++)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(i);
			if (!loopListViewItem2ForChat.enabled)
			{
				continue;
			}
			HHFDLBECGIC(loopListViewItem2ForChat);
			if (mSupportScrollBar)
			{
				if (FIIOGKEDHEO)
				{
					EADEJGFFEEP(loopListViewItem2ForChat.CKBCDPFIMLH, loopListViewItem2ForChat.HEBBAPGFALO.rect.height, loopListViewItem2ForChat.HHNFJCNFFPH);
				}
				else
				{
					EADEJGFFEEP(loopListViewItem2ForChat.CKBCDPFIMLH, loopListViewItem2ForChat.HEBBAPGFALO.rect.width, loopListViewItem2ForChat.HHNFJCNFFPH);
				}
			}
		}
		GKBBFCABKLL();
		FJMOMGDEIOC();
	}

	private void OnTransformChildrenChanged()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)checked((byte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_000b: Stack underflow*/;
	}

	public Vector3 HKHKMNFAEMB(LoopListViewItem2ForChat OIAPNLFMIFI, OCGHMIKPMEO JJBBPAKODEP = OCGHMIKPMEO.LeftBottom)
	{
		OIAPNLFMIFI.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
		return PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[(int)JJBBPAKODEP]);
	}

	public void DJEJJENLCMB(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		ILNAIKDPAIJ++;
		if (FIIOGKEDHEO)
		{
			bool flag = true;
			int num = 0;
			int num2 = 9999;
			while (flag)
			{
				num++;
				if (num >= num2)
				{
					Debug.LogError("UpdateListView Vertical while loop " + num + " times! something is wrong!");
					break;
				}
				flag = BAHAHNKJIBN(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ);
			}
			return;
		}
		bool flag2 = true;
		int num3 = 0;
		int num4 = 9999;
		while (flag2)
		{
			num3++;
			if (num3 >= num4)
			{
				Debug.LogError("UpdateListView  Horizontal while loop " + num3 + " times! something is wrong!");
				break;
			}
			flag2 = KOELNMCFMML(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ);
		}
	}

	public int KNILEAONNCH(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return -1;
		}
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return -1;
		}
		for (int i = 0; i < count; i++)
		{
			if (FEDBDKKLNEB.get_Item(i) == OIAPNLFMIFI)
			{
				return i;
			}
		}
		return -1;
	}

	private void EADEJGFFEEP(int FBLOLLOFEGM, float CLNJDMBKPON, float LIAJHOKAFPH)
	{
		JGKKDBNEEHE.EADEJGFFEEP(FBLOLLOFEGM, CLNJDMBKPON + LIAJHOKAFPH);
		if (FBLOLLOFEGM >= DHIFFMOKCFL)
		{
			DHIFFMOKCFL = FBLOLLOFEGM;
			KOMMGFHNGGN = LIAJHOKAFPH;
		}
	}

	public void KPDCMHCONBF(int CFGNBJFIDMI)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		Vector3 anchoredPosition3D = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
		ODEAKJIFMIA();
		for (int i = 0; i < count; i++)
		{
			int num = CFGNBJFIDMI + i;
			LoopListViewItem2ForChat loopListViewItem2ForChat = KIAKEPJPNOP(num);
			if (loopListViewItem2ForChat == null)
			{
				break;
			}
			if (FIIOGKEDHEO)
			{
				anchoredPosition3D.x = loopListViewItem2ForChat.EGBHPIOMCFM;
			}
			else
			{
				anchoredPosition3D.y = loopListViewItem2ForChat.EGBHPIOMCFM;
			}
			loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
			if (mSupportScrollBar)
			{
				if (FIIOGKEDHEO)
				{
					EADEJGFFEEP(num, loopListViewItem2ForChat.HEBBAPGFALO.rect.height, loopListViewItem2ForChat.HHNFJCNFFPH);
				}
				else
				{
					EADEJGFFEEP(num, loopListViewItem2ForChat.HEBBAPGFALO.rect.width, loopListViewItem2ForChat.HHNFJCNFFPH);
				}
			}
			FEDBDKKLNEB.Add(loopListViewItem2ForChat);
		}
		GKBBFCABKLL();
		FJMOMGDEIOC();
		LMGJJOJDDCJ();
	}

	public void HCGEOCMKBIB()
	{
		BNMHEPFDBGJ = true;
	}

	public void HCNHOGMNKDM()
	{
		if (!mItemSnapEnable)
		{
			return;
		}
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		_ = JMOAHPELGOO.anchoredPosition3D;
		LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(0);
		loopListViewItem2ForChat.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			num4 = (0f - (1f - mViewPortSnapPivot.y)) * PKMJLNHIDMJ.rect.height;
			num = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).y;
			num2 = num - loopListViewItem2ForChat.HOPGCDGFGHA;
			num3 = num - loopListViewItem2ForChat.NNMEHCHAHPN * (1f - mItemSnapPivot.y);
			for (int i = 0; i < count; i++)
			{
				FEDBDKKLNEB.get_Item(i).NECFPCPBBNN = num4 - num3;
				if (i + 1 < count)
				{
					num = num2;
					num2 -= FEDBDKKLNEB.get_Item(i + 1).HOPGCDGFGHA;
					num3 = num - FEDBDKKLNEB.get_Item(i + 1).NNMEHCHAHPN * (1f - mItemSnapPivot.y);
				}
			}
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			num4 = mViewPortSnapPivot.y * PKMJLNHIDMJ.rect.height;
			num = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]).y;
			num2 = num + loopListViewItem2ForChat.HOPGCDGFGHA;
			num3 = num + loopListViewItem2ForChat.NNMEHCHAHPN * mItemSnapPivot.y;
			for (int j = 0; j < count; j++)
			{
				FEDBDKKLNEB.get_Item(j).NECFPCPBBNN = num4 - num3;
				if (j + 1 < count)
				{
					num = num2;
					num2 += FEDBDKKLNEB.get_Item(j + 1).HOPGCDGFGHA;
					num3 = num + FEDBDKKLNEB.get_Item(j + 1).NNMEHCHAHPN * mItemSnapPivot.y;
				}
			}
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			num4 = (0f - (1f - mViewPortSnapPivot.x)) * PKMJLNHIDMJ.rect.width;
			num = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]).x;
			num2 = num - loopListViewItem2ForChat.HOPGCDGFGHA;
			num3 = num - loopListViewItem2ForChat.NNMEHCHAHPN * (1f - mItemSnapPivot.x);
			for (int k = 0; k < count; k++)
			{
				FEDBDKKLNEB.get_Item(k).NECFPCPBBNN = num4 - num3;
				if (k + 1 < count)
				{
					num = num2;
					num2 -= FEDBDKKLNEB.get_Item(k + 1).HOPGCDGFGHA;
					num3 = num - FEDBDKKLNEB.get_Item(k + 1).NNMEHCHAHPN * (1f - mItemSnapPivot.x);
				}
			}
		}
		else
		{
			if (mArrangeType != NALAEBGNPGP.LeftToRight)
			{
				return;
			}
			num4 = mViewPortSnapPivot.x * PKMJLNHIDMJ.rect.width;
			num = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).x;
			num2 = num + loopListViewItem2ForChat.HOPGCDGFGHA;
			num3 = num + loopListViewItem2ForChat.NNMEHCHAHPN * mItemSnapPivot.x;
			for (int l = 0; l < count; l++)
			{
				FEDBDKKLNEB.get_Item(l).NECFPCPBBNN = num4 - num3;
				if (l + 1 < count)
				{
					num = num2;
					num2 += FEDBDKKLNEB.get_Item(l + 1).HOPGCDGFGHA;
					num3 = num + FEDBDKKLNEB.get_Item(l + 1).NNMEHCHAHPN * mItemSnapPivot.x;
				}
			}
		}
	}

	public void JPDAIMOFLDE(int FBLOLLOFEGM)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0 || FBLOLLOFEGM < FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH || FBLOLLOFEGM > FEDBDKKLNEB.get_Item(count - 1).CKBCDPFIMLH)
		{
			return;
		}
		int num = FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH;
		int index = FBLOLLOFEGM - num;
		LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(index);
		Vector3 anchoredPosition3D = loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D;
		MPMEMMPGJID(loopListViewItem2ForChat);
		LoopListViewItem2ForChat loopListViewItem2ForChat2 = KIAKEPJPNOP(FBLOLLOFEGM);
		if (loopListViewItem2ForChat2 == null)
		{
			KPDCMHCONBF(num);
			return;
		}
		FEDBDKKLNEB.set_Item(index, loopListViewItem2ForChat2);
		if (FIIOGKEDHEO)
		{
			anchoredPosition3D.x = loopListViewItem2ForChat2.EGBHPIOMCFM;
		}
		else
		{
			anchoredPosition3D.y = loopListViewItem2ForChat2.EGBHPIOMCFM;
		}
		loopListViewItem2ForChat2.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
		BCHFPAIGGDC(FBLOLLOFEGM);
		LMGJJOJDDCJ();
	}

	private void FLOBCPMHOGG(bool EGJMJPGDGIL = false, bool IOGHBGJBGGE = false)
	{
		if (!mItemSnapEnable)
		{
			return;
		}
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		bool flag = anchoredPosition3D.y != GNNNKOMNGGJ.y;
		GNNNKOMNGGJ = anchoredPosition3D;
		if (!flag && FJDJGGPLELF > 0)
		{
			FJDJGGPLELF--;
			flag = true;
		}
		if (flag)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2ForChat.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			int num = -1;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = float.MaxValue;
			float num6 = 0f;
			float num7 = 0f;
			if (mArrangeType == NALAEBGNPGP.TopToBottom)
			{
				num7 = (0f - (1f - mViewPortSnapPivot.y)) * PKMJLNHIDMJ.rect.height;
				num2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).y;
				num3 = num2 - loopListViewItem2ForChat.HOPGCDGFGHA;
				num4 = num2 - loopListViewItem2ForChat.NNMEHCHAHPN * (1f - mItemSnapPivot.y);
				for (int i = 0; i < count; i++)
				{
					num6 = Mathf.Abs(num7 - num4);
					if (!(num6 < num5))
					{
						break;
					}
					num5 = num6;
					num = i;
					if (i + 1 < count)
					{
						num2 = num3;
						num3 -= FEDBDKKLNEB.get_Item(i + 1).HOPGCDGFGHA;
						num4 = num2 - FEDBDKKLNEB.get_Item(i + 1).NNMEHCHAHPN * (1f - mItemSnapPivot.y);
					}
				}
			}
			else if (mArrangeType == NALAEBGNPGP.BottomToTop)
			{
				num7 = mViewPortSnapPivot.y * PKMJLNHIDMJ.rect.height;
				num2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]).y;
				num3 = num2 + loopListViewItem2ForChat.HOPGCDGFGHA;
				num4 = num2 + loopListViewItem2ForChat.NNMEHCHAHPN * mItemSnapPivot.y;
				for (int j = 0; j < count; j++)
				{
					num6 = Mathf.Abs(num7 - num4);
					if (!(num6 < num5))
					{
						break;
					}
					num5 = num6;
					num = j;
					if (j + 1 < count)
					{
						num2 = num3;
						num3 += FEDBDKKLNEB.get_Item(j + 1).HOPGCDGFGHA;
						num4 = num2 + FEDBDKKLNEB.get_Item(j + 1).NNMEHCHAHPN * mItemSnapPivot.y;
					}
				}
			}
			if (num >= 0)
			{
				int fMOIKKBAJEB = FMOIKKBAJEB;
				FMOIKKBAJEB = FEDBDKKLNEB.get_Item(num).CKBCDPFIMLH;
				if ((IOGHBGJBGGE || FEDBDKKLNEB.get_Item(num).CKBCDPFIMLH != fMOIKKBAJEB) && mOnSnapNearestChanged != null)
				{
					mOnSnapNearestChanged(this, FEDBDKKLNEB.get_Item(num));
				}
			}
			else
			{
				FMOIKKBAJEB = -1;
			}
		}
		if (!HOFMJLPCJJL())
		{
			EDPABJKNDMA();
			return;
		}
		float num8 = Mathf.Abs(CAIECOMPLCA.velocity.y);
		IOLFAANEBND();
		if (HBGLIHECBNJ.FHCHAOACHGK != NCBFNAAGEMK.SnapMoving)
		{
			return;
		}
		if (num8 > 0f)
		{
			CAIECOMPLCA.StopMovement();
		}
		float fAEKJAPCIJI = HBGLIHECBNJ.FAEKJAPCIJI;
		if (!HBGLIHECBNJ.MOHLBFDKEEG)
		{
			if (PPOJGKAPCPF * HBGLIHECBNJ.PKLDJFBLCAO < 0f)
			{
				PPOJGKAPCPF = 0f;
			}
			HBGLIHECBNJ.FAEKJAPCIJI = Mathf.SmoothDamp(HBGLIHECBNJ.FAEKJAPCIJI, HBGLIHECBNJ.PKLDJFBLCAO, ref PPOJGKAPCPF, EKCIDMNKPKA);
		}
		else
		{
			float num9 = HBGLIHECBNJ.CDMBKLJBMDI;
			if (num9 <= 0f)
			{
				num9 = OBAGNNCOJMK;
			}
			PPOJGKAPCPF = num9 * Mathf.Sign(HBGLIHECBNJ.PKLDJFBLCAO);
			HBGLIHECBNJ.FAEKJAPCIJI = Mathf.MoveTowards(HBGLIHECBNJ.FAEKJAPCIJI, HBGLIHECBNJ.PKLDJFBLCAO, num9 * Time.deltaTime);
		}
		float num10 = HBGLIHECBNJ.FAEKJAPCIJI - fAEKJAPCIJI;
		if (EGJMJPGDGIL || Mathf.Abs(HBGLIHECBNJ.PKLDJFBLCAO - HBGLIHECBNJ.FAEKJAPCIJI) < ODFEFEACFCJ)
		{
			anchoredPosition3D.y = anchoredPosition3D.y + HBGLIHECBNJ.PKLDJFBLCAO - fAEKJAPCIJI;
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoveFinish;
			if (mOnSnapItemFinished != null)
			{
				LoopListViewItem2ForChat loopListViewItem2ForChat2 = HLGHJGFADJB(FMOIKKBAJEB);
				if (loopListViewItem2ForChat2 != null)
				{
					mOnSnapItemFinished(this, loopListViewItem2ForChat2);
				}
			}
		}
		else
		{
			anchoredPosition3D.y += num10;
		}
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			float max = ANAEGKMCJFC[0].y + JMOAHPELGOO.rect.height;
			anchoredPosition3D.y = Mathf.Clamp(anchoredPosition3D.y, 0f, max);
			JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			float min = ANAEGKMCJFC[1].y - JMOAHPELGOO.rect.height;
			anchoredPosition3D.y = Mathf.Clamp(anchoredPosition3D.y, min, 0f);
			JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
		}
	}

	private void HHFDLBECGIC(LoopListViewItem2ForChat NDAPCHJMBGA)
	{
		if (mControlChild && !(NDAPCHJMBGA == null))
		{
			if (OAJFBIPKEBA)
			{
				NDAPCHJMBGA.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, OOLJNABNOPN - (float)NDAPCHJMBGA.HJLPBGEKBPO.left - (float)NDAPCHJMBGA.HJLPBGEKBPO.right);
			}
			else
			{
				NDAPCHJMBGA.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GPLLFLEIBFJ - (float)NDAPCHJMBGA.HJLPBGEKBPO.top - (float)NDAPCHJMBGA.HJLPBGEKBPO.bottom);
			}
		}
	}

	public LoopListViewItem2ForChat HLGHJGFADJB(int FBLOLLOFEGM)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return null;
		}
		if (FBLOLLOFEGM < FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH || FBLOLLOFEGM > FEDBDKKLNEB.get_Item(count - 1).CKBCDPFIMLH)
		{
			return null;
		}
		int index = FBLOLLOFEGM - FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH;
		return FEDBDKKLNEB.get_Item(index);
	}

	private void CFKJMCNOJLK(GameObject BPNAMLNEDMJ)
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ != ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private float CNFKCLJHEPF()
	{
		int num = 0;
		if (mItemPrefabDataList.Count > 0)
		{
			RectOffset rectOffset = mItemPrefabDataList.get_Item(0).OPCKKDMOOKF;
			num = rectOffset.top + rectOffset.bottom;
		}
		if (mSupportScrollBar)
		{
			float num2 = ((JGKKDBNEEHE.PJJOPANPFEF > 0f) ? (JGKKDBNEEHE.PJJOPANPFEF - KOMMGFHNGGN) : 0f);
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			return num2 + (float)num;
		}
		int count = FEDBDKKLNEB.Count;
		float num3 = 0f;
		if (count == 1)
		{
			num3 = FEDBDKKLNEB.get_Item(0).NNMEHCHAHPN;
		}
		if (count == 2)
		{
			num3 = FEDBDKKLNEB.get_Item(0).HOPGCDGFGHA + FEDBDKKLNEB.get_Item(1).NNMEHCHAHPN;
		}
		else
		{
			for (int i = 0; i < count - 1; i++)
			{
				num3 += FEDBDKKLNEB.get_Item(i).HOPGCDGFGHA;
			}
			num3 += FEDBDKKLNEB.get_Item(count - 1).NNMEHCHAHPN;
		}
		return num3 + (float)num;
	}

	private void FGGLICCFMMH(Vector2 AOFBMHNMJHP)
	{
		mOnScrollValueChange?.Invoke(AOFBMHNMJHP);
	}

	private LoopListViewItem2ForChat KIAKEPJPNOP(int JFDBEBMJNEE)
	{
		if (mSupportScrollBar && JFDBEBMJNEE < 0)
		{
			return null;
		}
		if (GBIIJKFIOHC > 0 && JFDBEBMJNEE >= GBIIJKFIOHC)
		{
			return null;
		}
		LoopListViewItem2ForChat loopListViewItem2ForChat = AOMGMPGOALP(this, JFDBEBMJNEE);
		if (loopListViewItem2ForChat == null)
		{
			return null;
		}
		loopListViewItem2ForChat.CKBCDPFIMLH = JFDBEBMJNEE;
		loopListViewItem2ForChat.KNMOPPAGIHK = ILNAIKDPAIJ;
		HHFDLBECGIC(loopListViewItem2ForChat);
		loopListViewItem2ForChat.CCMCPMDPPFB();
		return loopListViewItem2ForChat;
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			OCCCGBGPAAA(IKDKPBFGCLO);
			mOnDragingAction?.Invoke(IKDKPBFGCLO);
		}
	}

	public LoopListViewItem2ForChat NJONHKLJOJP(int JFDBEBMJNEE)
	{
		int count = FEDBDKKLNEB.Count;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= count)
		{
			return null;
		}
		return FEDBDKKLNEB.get_Item(JFDBEBMJNEE);
	}

	private void KGBGGIOICOB(RectTransform HEGABFLFDNF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xE3*/;
		}
		/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public LoopListViewItem2ForChat PIJCOLNPJJD(string DGLEMEJCKGP)
	{
		ANEMIGENLHB value = null;
		if (!PKELODOKABD.TryGetValue(DGLEMEJCKGP, out value))
		{
			return null;
		}
		LoopListViewItem2ForChat loopListViewItem2ForChat = value.HECIANNKDEB();
		RectTransform component = loopListViewItem2ForChat.GetComponent<RectTransform>();
		component.SetParent(JMOAHPELGOO);
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		loopListViewItem2ForChat.OOMDAECOEBK = this;
		return loopListViewItem2ForChat;
	}

	private void FJMOMGDEIOC()
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		MCHELLJKCIK = (JMOAHPELGOO.anchoredPosition3D - OEPCJIHKCIA) / Time.deltaTime;
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			float num = 0f;
			if (mSupportScrollBar)
			{
				num = 0f - OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH);
			}
			float y = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D.y;
			float num2 = num - y;
			float num3 = num;
			for (int i = 0; i < count; i++)
			{
				LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(i);
				loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat.EGBHPIOMCFM, num3, 0f);
				num3 = num3 - loopListViewItem2ForChat.HEBBAPGFALO.rect.height - loopListViewItem2ForChat.HHNFJCNFFPH;
			}
			if (num2 != 0f)
			{
				Vector2 vector = JMOAHPELGOO.anchoredPosition3D;
				vector.y -= num2;
				JMOAHPELGOO.anchoredPosition3D = vector;
			}
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			float num4 = 0f;
			if (mSupportScrollBar)
			{
				num4 = OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH);
			}
			float y2 = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D.y;
			float num5 = num4 - y2;
			float num6 = num4;
			for (int j = 0; j < count; j++)
			{
				LoopListViewItem2ForChat loopListViewItem2ForChat2 = FEDBDKKLNEB.get_Item(j);
				loopListViewItem2ForChat2.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat2.EGBHPIOMCFM, num6, 0f);
				num6 = num6 + loopListViewItem2ForChat2.HEBBAPGFALO.rect.height + loopListViewItem2ForChat2.HHNFJCNFFPH;
			}
			if (num5 != 0f)
			{
				Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D.y -= num5;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
			}
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			float num7 = 0f;
			if (mSupportScrollBar)
			{
				num7 = OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH);
			}
			float x = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D.x;
			float num8 = num7 - x;
			float num9 = num7;
			for (int k = 0; k < count; k++)
			{
				LoopListViewItem2ForChat loopListViewItem2ForChat3 = FEDBDKKLNEB.get_Item(k);
				loopListViewItem2ForChat3.HEBBAPGFALO.anchoredPosition3D = new Vector3(num9, loopListViewItem2ForChat3.EGBHPIOMCFM, 0f);
				num9 = num9 + loopListViewItem2ForChat3.HEBBAPGFALO.rect.width + loopListViewItem2ForChat3.HHNFJCNFFPH;
			}
			if (num8 != 0f)
			{
				Vector3 anchoredPosition3D2 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D2.x -= num8;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D2;
			}
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			float num10 = 0f;
			if (mSupportScrollBar)
			{
				num10 = 0f - OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH);
			}
			float x2 = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D.x;
			float num11 = num10 - x2;
			float num12 = num10;
			for (int l = 0; l < count; l++)
			{
				LoopListViewItem2ForChat loopListViewItem2ForChat4 = FEDBDKKLNEB.get_Item(l);
				loopListViewItem2ForChat4.HEBBAPGFALO.anchoredPosition3D = new Vector3(num12, loopListViewItem2ForChat4.EGBHPIOMCFM, 0f);
				num12 = num12 - loopListViewItem2ForChat4.HEBBAPGFALO.rect.width - loopListViewItem2ForChat4.HHNFJCNFFPH;
			}
			if (num11 != 0f)
			{
				Vector3 anchoredPosition3D3 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D3.x -= num11;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D3;
			}
		}
		if (IAILPILPLIJ)
		{
			CAIECOMPLCA.OnBeginDrag(PJFOGBKOFEB);
			CAIECOMPLCA.Rebuild(CanvasUpdate.PostLayout);
			CAIECOMPLCA.velocity = MCHELLJKCIK;
			GPKAPEMJODI = true;
		}
	}

	public IReadOnlyList<LoopListViewItem2ForChat> LIEAFHPMJJP()
	{
		return FEDBDKKLNEB.ToList();
	}

	public LoopListViewItem2ForChat LNJLCMNDCKA(int JFDBEBMJNEE)
	{
		return FEDBDKKLNEB.get_Item(JFDBEBMJNEE);
	}

	private unsafe void NMECCHDLIEP(RectTransform HEGABFLFDNF)
	{
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_002f: Invalid comparison between Unknown and I8
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_005c->IL005c: Incompatible stack heights: 1 vs 0
		//IL_005a->IL005a: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			goto IL_0042;
		}
		if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ == /*Error near IL_0013: Stack underflow*/)
		{
			if ((int)/*Error near IL_0018: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((nint)/*Error near IL_0019: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ != /*Error near IL_0020: Stack underflow*/)
			{
				goto IL_0062;
			}
			while (true)
			{
				if ((int)/*Error near IL_0023: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0021: Stack underflow*/))
				{
					if (/*Error near IL_0025: Stack underflow*/ >= /*Error near IL_0025: Stack underflow*/)
					{
						break;
					}
					if (/*Error near IL_003c: Stack underflow*/ >= /*Error near IL_003c: Stack underflow*/)
					{
						goto IL_0041;
					}
					if (/*Error near IL_003e: Stack underflow*/ <= /*Error near IL_003e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0040: Stack underflow*/ == /*Error near IL_0040: Stack underflow*/)
					{
						goto IL_0040;
					}
					checked
					{
						if (/*Error near IL_0053: Stack underflow*/ != /*Error near IL_0053: Stack underflow*/)
						{
							if (unchecked((int)/*Error near IL_0058: Stack underflow*/) != 0)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_005a: Stack underflow*/ > /*Error near IL_005a: Stack underflow*/)
							{
								if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
								{
								}
								if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
								{
									if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
									{
										if ((nint)/*Error near IL_0019: Stack underflow*/ == 0)
										{
											/*Error: Invalid branch target*/;
										}
										if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
										{
											continue;
										}
										goto IL_0062;
									}
									/*Error near IL_0063: Unknown opcode: 0xC7*/;
								}
								/*Error near IL_004d: Unknown opcode: 0xB2*/;
							}
						}
						else
						{
							if (/*Error near IL_0059: Stack underflow*/ != /*Error near IL_0059: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = (sbyte)/*Error near IL_005a: Stack underflow*/;
						}
					}
				}
				/*Error near IL_005a: ldarg 68 (out-of-bounds)*/;
				goto IL_005c;
			}
			if (/*Error near IL_0027: Stack underflow*/ < /*Error near IL_0027: Stack underflow*/)
			{
				goto IL_0048;
			}
			if (/*Error near IL_0029: Stack underflow*/ != /*Error near IL_0029: Stack underflow*/)
			{
				goto IL_0040;
			}
			if (/*Error near IL_002b: Stack underflow*/ != /*Error near IL_002b: Stack underflow*/)
			{
				goto IL_005c;
			}
			if ((ulong)checked((long)/*Error near IL_002c: Stack underflow*/) <= (ulong)checked((long)(*unchecked((uint*)(nint)/*Error near IL_002c: ldloc 2 (out-of-bounds)*/))))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0033: Stack underflow*/ == /*Error near IL_0033: Stack underflow*/)
			{
				goto IL_0033;
			}
		}
		else
		{
			if ((long)/*Error near IL_0031: Stack underflow*/ <= -8842245326901143757L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0033: Stack underflow*/ == /*Error near IL_0033: Stack underflow*/)
			{
				goto IL_0033;
			}
		}
		goto IL_004b;
		IL_005c:
		if ((int)/*Error near IL_005f: Stack underflow*/ < (int)checked((byte)/*Error near IL_005d: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0064: Stack underflow*/ >= /*Error near IL_0064: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0066: Stack underflow*/ >= /*Error near IL_0066: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ == /*Error near IL_0067: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0067: Read out of bounds.*/;
		IL_0040:
		if (/*Error near IL_0042: Stack underflow*/ > /*Error near IL_0042: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0042;
		IL_0062:
		_ = /*Error near IL_0063: Stack underflow*// /*Error near IL_0063: Stack underflow*/;
		/*Error near IL_0063: Unknown opcode: 0xC7*/;
		IL_0048:
		if (/*Error near IL_004a: Stack underflow*/ >= /*Error near IL_004a: Stack underflow*/)
		{
			goto IL_004b;
		}
		goto IL_005c;
		IL_0033:
		_ = *(short*)55;
		/*Error near IL_0036: Unknown opcode: 0xB0*/;
		IL_004b:
		if (/*Error near IL_004d: Stack underflow*/ <= /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004d: Unknown opcode: 0xB2*/;
		IL_0041:
		if (/*Error near IL_0043: Stack underflow*/ != /*Error near IL_0043: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0048: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0048;
		IL_0042:
		if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0048: Stack underflow*/ < (int)checked((byte)(*unchecked((uint*)(nint)/*Error near IL_0045: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0048;
	}

	private bool HOFMJLPCJJL()
	{
		if (IAILPILPLIJ)
		{
			return false;
		}
		if (LAOJCPKEKNH != null && LAOJCPKEKNH.AOIGGMGMOLK)
		{
			return false;
		}
		if (FIIOGKEDHEO)
		{
			if (JMOAHPELGOO.rect.height <= GPLLFLEIBFJ)
			{
				return false;
			}
		}
		else if (JMOAHPELGOO.rect.width <= OOLJNABNOPN)
		{
			return false;
		}
		float num = 0f;
		num = ((!FIIOGKEDHEO) ? Mathf.Abs(CAIECOMPLCA.velocity.x) : Mathf.Abs(CAIECOMPLCA.velocity.y));
		if (num > IENEAMEGAEO)
		{
			return false;
		}
		float num2 = 3f;
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			float num3 = ANAEGKMCJFC[2].x - JMOAHPELGOO.rect.width;
			if (anchoredPosition3D.x < num3 - num2 || anchoredPosition3D.x > num2)
			{
				return false;
			}
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			float num4 = ANAEGKMCJFC[1].x + JMOAHPELGOO.rect.width;
			if (anchoredPosition3D.x > num4 + num2 || anchoredPosition3D.x < 0f - num2)
			{
				return false;
			}
		}
		else if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			float num5 = ANAEGKMCJFC[0].y + JMOAHPELGOO.rect.height;
			if (anchoredPosition3D.y > num5 + num2 || anchoredPosition3D.y < 0f - num2)
			{
				return false;
			}
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			float num6 = ANAEGKMCJFC[1].y - JMOAHPELGOO.rect.height;
			if (anchoredPosition3D.y < num6 - num2 || anchoredPosition3D.y > num2)
			{
				return false;
			}
		}
		return true;
	}

	private bool BAHAHNKJIBN(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (GBIIJKFIOHC == 0)
		{
			if (FEDBDKKLNEB.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return false;
		}
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num = JMOAHPELGOO.anchoredPosition3D.y;
				if (num < 0f)
				{
					num = 0f;
				}
				int JFDBEBMJNEE = 0;
				float IHOCPHIEBCH = 0f - num;
				if (mSupportScrollBar)
				{
					if (!IJBNEACBHBA(num, ref JFDBEBMJNEE, ref IHOCPHIEBCH))
					{
						return false;
					}
					IHOCPHIEBCH = 0f - IHOCPHIEBCH;
				}
				LoopListViewItem2ForChat loopListViewItem2ForChat = KIAKEPJPNOP(JFDBEBMJNEE);
				if (loopListViewItem2ForChat == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopListViewItem2ForChat.HEBBAPGFALO.rect.height, loopListViewItem2ForChat.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem2ForChat);
				loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat.EGBHPIOMCFM, IHOCPHIEBCH, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat2 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2ForChat2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat2.KNMOPPAGIHK != ILNAIKDPAIJ && vector2.y - ANAEGKMCJFC[1].y > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem2ForChat2);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat3 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem2ForChat3.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector4 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat3.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[0].y - vector3.y > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem2ForChat3);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (ANAEGKMCJFC[0].y - vector4.y < HGHFINKPALJ)
			{
				if (loopListViewItem2ForChat3.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem2ForChat3.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num2 = loopListViewItem2ForChat3.CKBCDPFIMLH + 1;
				if (num2 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat4 = KIAKEPJPNOP(num2);
					if (!(loopListViewItem2ForChat4 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num2, loopListViewItem2ForChat4.HEBBAPGFALO.rect.height, loopListViewItem2ForChat4.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem2ForChat4);
						float y = loopListViewItem2ForChat3.HEBBAPGFALO.anchoredPosition3D.y - loopListViewItem2ForChat3.HEBBAPGFALO.rect.height - loopListViewItem2ForChat3.HHNFJCNFFPH;
						loopListViewItem2ForChat4.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat4.EGBHPIOMCFM, y, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num2 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num2;
						}
						return true;
					}
					JGOFBAILOLK = loopListViewItem2ForChat3.CKBCDPFIMLH;
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (vector.y - ANAEGKMCJFC[1].y < FIDAPDIDAFJ)
			{
				if (loopListViewItem2ForChat2.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem2ForChat2.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num3 = loopListViewItem2ForChat2.CKBCDPFIMLH - 1;
				if (num3 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat5 = KIAKEPJPNOP(num3);
					if (!(loopListViewItem2ForChat5 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num3, loopListViewItem2ForChat5.HEBBAPGFALO.rect.height, loopListViewItem2ForChat5.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopListViewItem2ForChat5);
						float y2 = loopListViewItem2ForChat2.HEBBAPGFALO.anchoredPosition3D.y + loopListViewItem2ForChat5.HEBBAPGFALO.rect.height + loopListViewItem2ForChat5.HHNFJCNFFPH;
						loopListViewItem2ForChat5.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat5.EGBHPIOMCFM, y2, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num3 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num3;
						}
						return true;
					}
					CEDMOGEEJBE = loopListViewItem2ForChat2.CKBCDPFIMLH;
					KAMDAHDNENM = false;
				}
			}
		}
		else
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num4 = JMOAHPELGOO.anchoredPosition3D.y;
				if (num4 > 0f)
				{
					num4 = 0f;
				}
				int JFDBEBMJNEE2 = 0;
				float IHOCPHIEBCH2 = 0f - num4;
				if (mSupportScrollBar && !IJBNEACBHBA(0f - num4, ref JFDBEBMJNEE2, ref IHOCPHIEBCH2))
				{
					return false;
				}
				LoopListViewItem2ForChat loopListViewItem2ForChat6 = KIAKEPJPNOP(JFDBEBMJNEE2);
				if (loopListViewItem2ForChat6 == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopListViewItem2ForChat6.HEBBAPGFALO.rect.height, loopListViewItem2ForChat6.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem2ForChat6);
				loopListViewItem2ForChat6.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat6.EGBHPIOMCFM, IHOCPHIEBCH2, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat7 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2ForChat7.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector5 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat7.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[0].y - vector5.y > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem2ForChat7);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem2ForChat8.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector7 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector8 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat8.KNMOPPAGIHK != ILNAIKDPAIJ && vector8.y - ANAEGKMCJFC[1].y > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem2ForChat8);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (vector7.y - ANAEGKMCJFC[1].y < HGHFINKPALJ)
			{
				if (loopListViewItem2ForChat8.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem2ForChat8.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num5 = loopListViewItem2ForChat8.CKBCDPFIMLH + 1;
				if (num5 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat9 = KIAKEPJPNOP(num5);
					if (!(loopListViewItem2ForChat9 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num5, loopListViewItem2ForChat9.HEBBAPGFALO.rect.height, loopListViewItem2ForChat9.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem2ForChat9);
						float y3 = loopListViewItem2ForChat8.HEBBAPGFALO.anchoredPosition3D.y + loopListViewItem2ForChat8.HEBBAPGFALO.rect.height + loopListViewItem2ForChat8.HHNFJCNFFPH;
						loopListViewItem2ForChat9.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat9.EGBHPIOMCFM, y3, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num5 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num5;
						}
						return true;
					}
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (ANAEGKMCJFC[0].y - vector6.y < FIDAPDIDAFJ)
			{
				if (loopListViewItem2ForChat7.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem2ForChat7.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num6 = loopListViewItem2ForChat7.CKBCDPFIMLH - 1;
				if (num6 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat10 = KIAKEPJPNOP(num6);
					if (loopListViewItem2ForChat10 == null)
					{
						KAMDAHDNENM = false;
						return false;
					}
					if (mSupportScrollBar)
					{
						EADEJGFFEEP(num6, loopListViewItem2ForChat10.HEBBAPGFALO.rect.height, loopListViewItem2ForChat10.HHNFJCNFFPH);
					}
					FEDBDKKLNEB.Insert(0, loopListViewItem2ForChat10);
					float y4 = loopListViewItem2ForChat7.HEBBAPGFALO.anchoredPosition3D.y - loopListViewItem2ForChat10.HEBBAPGFALO.rect.height - loopListViewItem2ForChat10.HHNFJCNFFPH;
					loopListViewItem2ForChat10.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2ForChat10.EGBHPIOMCFM, y4, 0f);
					GKBBFCABKLL();
					LJBMLNNOHGF();
					if (num6 < CEDMOGEEJBE)
					{
						CEDMOGEEJBE = num6;
					}
					return true;
				}
			}
		}
		return false;
	}

	private bool KOELNMCFMML(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (GBIIJKFIOHC == 0)
		{
			if (FEDBDKKLNEB.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return false;
		}
		if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num = JMOAHPELGOO.anchoredPosition3D.x;
				if (num > 0f)
				{
					num = 0f;
				}
				int JFDBEBMJNEE = 0;
				float IHOCPHIEBCH = 0f - num;
				if (mSupportScrollBar && !IJBNEACBHBA(0f - num, ref JFDBEBMJNEE, ref IHOCPHIEBCH))
				{
					return false;
				}
				LoopListViewItem2ForChat loopListViewItem2ForChat = KIAKEPJPNOP(JFDBEBMJNEE);
				if (loopListViewItem2ForChat == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopListViewItem2ForChat.HEBBAPGFALO.rect.width, loopListViewItem2ForChat.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem2ForChat);
				loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH, loopListViewItem2ForChat.EGBHPIOMCFM, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat2 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2ForChat2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat2.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[1].x - vector2.x > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem2ForChat2);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat3 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem2ForChat3.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector4 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat3.KNMOPPAGIHK != ILNAIKDPAIJ && vector3.x - ANAEGKMCJFC[2].x > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem2ForChat3);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (vector4.x - ANAEGKMCJFC[2].x < HGHFINKPALJ)
			{
				if (loopListViewItem2ForChat3.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem2ForChat3.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num2 = loopListViewItem2ForChat3.CKBCDPFIMLH + 1;
				if (num2 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat4 = KIAKEPJPNOP(num2);
					if (!(loopListViewItem2ForChat4 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num2, loopListViewItem2ForChat4.HEBBAPGFALO.rect.width, loopListViewItem2ForChat4.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem2ForChat4);
						float x = loopListViewItem2ForChat3.HEBBAPGFALO.anchoredPosition3D.x + loopListViewItem2ForChat3.HEBBAPGFALO.rect.width + loopListViewItem2ForChat3.HHNFJCNFFPH;
						loopListViewItem2ForChat4.HEBBAPGFALO.anchoredPosition3D = new Vector3(x, loopListViewItem2ForChat4.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num2 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num2;
						}
						return true;
					}
					JGOFBAILOLK = loopListViewItem2ForChat3.CKBCDPFIMLH;
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (ANAEGKMCJFC[1].x - vector.x < FIDAPDIDAFJ)
			{
				if (loopListViewItem2ForChat2.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem2ForChat2.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num3 = loopListViewItem2ForChat2.CKBCDPFIMLH - 1;
				if (num3 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat5 = KIAKEPJPNOP(num3);
					if (!(loopListViewItem2ForChat5 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num3, loopListViewItem2ForChat5.HEBBAPGFALO.rect.width, loopListViewItem2ForChat5.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopListViewItem2ForChat5);
						float x2 = loopListViewItem2ForChat2.HEBBAPGFALO.anchoredPosition3D.x - loopListViewItem2ForChat5.HEBBAPGFALO.rect.width - loopListViewItem2ForChat5.HHNFJCNFFPH;
						loopListViewItem2ForChat5.HEBBAPGFALO.anchoredPosition3D = new Vector3(x2, loopListViewItem2ForChat5.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num3 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num3;
						}
						return true;
					}
					CEDMOGEEJBE = loopListViewItem2ForChat2.CKBCDPFIMLH;
					KAMDAHDNENM = false;
				}
			}
		}
		else
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num4 = JMOAHPELGOO.anchoredPosition3D.x;
				if (num4 < 0f)
				{
					num4 = 0f;
				}
				int JFDBEBMJNEE2 = 0;
				float IHOCPHIEBCH2 = 0f - num4;
				if (mSupportScrollBar)
				{
					if (!IJBNEACBHBA(num4, ref JFDBEBMJNEE2, ref IHOCPHIEBCH2))
					{
						return false;
					}
					IHOCPHIEBCH2 = 0f - IHOCPHIEBCH2;
				}
				LoopListViewItem2ForChat loopListViewItem2ForChat6 = KIAKEPJPNOP(JFDBEBMJNEE2);
				if (loopListViewItem2ForChat6 == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopListViewItem2ForChat6.HEBBAPGFALO.rect.width, loopListViewItem2ForChat6.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem2ForChat6);
				loopListViewItem2ForChat6.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH2, loopListViewItem2ForChat6.EGBHPIOMCFM, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat7 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2ForChat7.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector5 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat7.KNMOPPAGIHK != ILNAIKDPAIJ && vector5.x - ANAEGKMCJFC[2].x > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem2ForChat7);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2ForChat loopListViewItem2ForChat8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem2ForChat8.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector7 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector8 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem2ForChat8.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[1].x - vector8.x > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem2ForChat8);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (ANAEGKMCJFC[1].x - vector7.x < HGHFINKPALJ)
			{
				if (loopListViewItem2ForChat8.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem2ForChat8.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num5 = loopListViewItem2ForChat8.CKBCDPFIMLH + 1;
				if (num5 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat9 = KIAKEPJPNOP(num5);
					if (!(loopListViewItem2ForChat9 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num5, loopListViewItem2ForChat9.HEBBAPGFALO.rect.width, loopListViewItem2ForChat9.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem2ForChat9);
						float x3 = loopListViewItem2ForChat8.HEBBAPGFALO.anchoredPosition3D.x - loopListViewItem2ForChat8.HEBBAPGFALO.rect.width - loopListViewItem2ForChat8.HHNFJCNFFPH;
						loopListViewItem2ForChat9.HEBBAPGFALO.anchoredPosition3D = new Vector3(x3, loopListViewItem2ForChat9.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num5 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num5;
						}
						return true;
					}
					JGOFBAILOLK = loopListViewItem2ForChat8.CKBCDPFIMLH;
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (vector6.x - ANAEGKMCJFC[2].x < FIDAPDIDAFJ)
			{
				if (loopListViewItem2ForChat7.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem2ForChat7.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num6 = loopListViewItem2ForChat7.CKBCDPFIMLH - 1;
				if (num6 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2ForChat loopListViewItem2ForChat10 = KIAKEPJPNOP(num6);
					if (!(loopListViewItem2ForChat10 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num6, loopListViewItem2ForChat10.HEBBAPGFALO.rect.width, loopListViewItem2ForChat10.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopListViewItem2ForChat10);
						float x4 = loopListViewItem2ForChat7.HEBBAPGFALO.anchoredPosition3D.x + loopListViewItem2ForChat10.HEBBAPGFALO.rect.width + loopListViewItem2ForChat10.HHNFJCNFFPH;
						loopListViewItem2ForChat10.HEBBAPGFALO.anchoredPosition3D = new Vector3(x4, loopListViewItem2ForChat10.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num6 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num6;
						}
						return true;
					}
					CEDMOGEEJBE = loopListViewItem2ForChat7.CKBCDPFIMLH;
					KAMDAHDNENM = false;
				}
			}
		}
		return false;
	}

	public void NFHPHAFGGAL(string OEGJLBAHNMI)
	{
		NHKDEDIKPNO nHKDEDIKPNO = ANILOEHACNJ(OEGJLBAHNMI);
		if (nHKDEDIKPNO == null)
		{
			return;
		}
		ANEMIGENLHB value = null;
		if (PKELODOKABD.TryGetValue(OEGJLBAHNMI, out value))
		{
			int num = -1;
			Vector3 hIBJHKBGELE = Vector3.zero;
			if (FEDBDKKLNEB.Count > 0)
			{
				num = FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH;
				hIBJHKBGELE = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
			}
			ODEAKJIFMIA();
			LMGJJOJDDCJ();
			value.NBMOCKPCHGI();
			value.LPGHBBNLIFA(nHKDEDIKPNO.DOIDJKKCFGC, nHKDEDIKPNO.LAKNGCEJOOK, nHKDEDIKPNO.CBPNPJCAONC, nHKDEDIKPNO.NNMOAIJPBGE, JMOAHPELGOO, nHKDEDIKPNO.OPCKKDMOOKF);
			if (num >= 0)
			{
				MCHBBCINPMJ(num, hIBJHKBGELE);
			}
		}
	}

	private void BMBNKOKJAKA(bool EGJMJPGDGIL = false, bool IOGHBGJBGGE = false)
	{
		if (!mItemSnapEnable)
		{
			return;
		}
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
		bool flag = anchoredPosition3D.x != GNNNKOMNGGJ.x;
		GNNNKOMNGGJ = anchoredPosition3D;
		if (!flag && FJDJGGPLELF > 0)
		{
			FJDJGGPLELF--;
			flag = true;
		}
		if (flag)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2ForChat.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			int num = -1;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = float.MaxValue;
			float num6 = 0f;
			float num7 = 0f;
			if (mArrangeType == NALAEBGNPGP.RightToLeft)
			{
				num7 = (0f - (1f - mViewPortSnapPivot.x)) * PKMJLNHIDMJ.rect.width;
				num2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]).x;
				num3 = num2 - loopListViewItem2ForChat.HOPGCDGFGHA;
				num4 = num2 - loopListViewItem2ForChat.NNMEHCHAHPN * (1f - mItemSnapPivot.x);
				for (int i = 0; i < count; i++)
				{
					num6 = Mathf.Abs(num7 - num4);
					if (!(num6 < num5))
					{
						break;
					}
					num5 = num6;
					num = i;
					if (i + 1 < count)
					{
						num2 = num3;
						num3 -= FEDBDKKLNEB.get_Item(i + 1).HOPGCDGFGHA;
						num4 = num2 - FEDBDKKLNEB.get_Item(i + 1).NNMEHCHAHPN * (1f - mItemSnapPivot.x);
					}
				}
			}
			else if (mArrangeType == NALAEBGNPGP.LeftToRight)
			{
				num7 = mViewPortSnapPivot.x * PKMJLNHIDMJ.rect.width;
				num2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).x;
				num3 = num2 + loopListViewItem2ForChat.HOPGCDGFGHA;
				num4 = num2 + loopListViewItem2ForChat.NNMEHCHAHPN * mItemSnapPivot.x;
				for (int j = 0; j < count; j++)
				{
					num6 = Mathf.Abs(num7 - num4);
					if (!(num6 < num5))
					{
						break;
					}
					num5 = num6;
					num = j;
					if (j + 1 < count)
					{
						num2 = num3;
						num3 += FEDBDKKLNEB.get_Item(j + 1).HOPGCDGFGHA;
						num4 = num2 + FEDBDKKLNEB.get_Item(j + 1).NNMEHCHAHPN * mItemSnapPivot.x;
					}
				}
			}
			if (num >= 0)
			{
				int fMOIKKBAJEB = FMOIKKBAJEB;
				FMOIKKBAJEB = FEDBDKKLNEB.get_Item(num).CKBCDPFIMLH;
				if ((IOGHBGJBGGE || FEDBDKKLNEB.get_Item(num).CKBCDPFIMLH != fMOIKKBAJEB) && mOnSnapNearestChanged != null)
				{
					mOnSnapNearestChanged(this, FEDBDKKLNEB.get_Item(num));
				}
			}
			else
			{
				FMOIKKBAJEB = -1;
			}
		}
		if (!HOFMJLPCJJL())
		{
			EDPABJKNDMA();
			return;
		}
		float num8 = Mathf.Abs(CAIECOMPLCA.velocity.x);
		IOLFAANEBND();
		if (HBGLIHECBNJ.FHCHAOACHGK != NCBFNAAGEMK.SnapMoving)
		{
			return;
		}
		if (num8 > 0f)
		{
			CAIECOMPLCA.StopMovement();
		}
		float fAEKJAPCIJI = HBGLIHECBNJ.FAEKJAPCIJI;
		if (!HBGLIHECBNJ.MOHLBFDKEEG)
		{
			if (PPOJGKAPCPF * HBGLIHECBNJ.PKLDJFBLCAO < 0f)
			{
				PPOJGKAPCPF = 0f;
			}
			HBGLIHECBNJ.FAEKJAPCIJI = Mathf.SmoothDamp(HBGLIHECBNJ.FAEKJAPCIJI, HBGLIHECBNJ.PKLDJFBLCAO, ref PPOJGKAPCPF, EKCIDMNKPKA);
		}
		else
		{
			float num9 = HBGLIHECBNJ.CDMBKLJBMDI;
			if (num9 <= 0f)
			{
				num9 = OBAGNNCOJMK;
			}
			PPOJGKAPCPF = num9 * Mathf.Sign(HBGLIHECBNJ.PKLDJFBLCAO);
			HBGLIHECBNJ.FAEKJAPCIJI = Mathf.MoveTowards(HBGLIHECBNJ.FAEKJAPCIJI, HBGLIHECBNJ.PKLDJFBLCAO, num9 * Time.deltaTime);
		}
		float num10 = HBGLIHECBNJ.FAEKJAPCIJI - fAEKJAPCIJI;
		if (EGJMJPGDGIL || Mathf.Abs(HBGLIHECBNJ.PKLDJFBLCAO - HBGLIHECBNJ.FAEKJAPCIJI) < ODFEFEACFCJ)
		{
			anchoredPosition3D.x = anchoredPosition3D.x + HBGLIHECBNJ.PKLDJFBLCAO - fAEKJAPCIJI;
			HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoveFinish;
			if (mOnSnapItemFinished != null)
			{
				LoopListViewItem2ForChat loopListViewItem2ForChat2 = HLGHJGFADJB(FMOIKKBAJEB);
				if (loopListViewItem2ForChat2 != null)
				{
					mOnSnapItemFinished(this, loopListViewItem2ForChat2);
				}
			}
		}
		else
		{
			anchoredPosition3D.x += num10;
		}
		if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			float min = ANAEGKMCJFC[2].x - JMOAHPELGOO.rect.width;
			anchoredPosition3D.x = Mathf.Clamp(anchoredPosition3D.x, min, 0f);
			JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			float max = ANAEGKMCJFC[1].x + JMOAHPELGOO.rect.width;
			anchoredPosition3D.x = Mathf.Clamp(anchoredPosition3D.x, 0f, max);
			JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
		}
	}

	private void MPMEMMPGJID(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null) && !string.IsNullOrEmpty(OIAPNLFMIFI.IOHDHNKAMDO))
		{
			ANEMIGENLHB value = null;
			if (PKELODOKABD.TryGetValue(OIAPNLFMIFI.IOHDHNKAMDO, out value))
			{
				value.IEJNHIHECKI(OIAPNLFMIFI);
			}
		}
	}

	public void GOIDGILAGFI()
	{
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(0f, 0f);
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(0f, 1f);
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(1f, 1f);
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			JCDPLPCPPDA.normalizedPosition = new Vector2(0f, 1f);
		}
	}

	private void PMIPMGEKABA(GameObject BPNAMLNEDMJ)
	{
		PFKACGGHHEP();
	}

	public NHKDEDIKPNO ANILOEHACNJ(string OEGJLBAHNMI)
	{
		foreach (NHKDEDIKPNO mItemPrefabData in mItemPrefabDataList)
		{
			if (mItemPrefabData.DOIDJKKCFGC == null)
			{
				Debug.LogError("A item prefab is null ");
			}
			else if (OEGJLBAHNMI == mItemPrefabData.DOIDJKKCFGC.name)
			{
				return mItemPrefabData;
			}
		}
		return null;
	}

	private unsafe void FHJEMMBFJOG(RectTransform HEGABFLFDNF)
	{
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_002f: Invalid comparison between Unknown and I8
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_005c->IL005c: Incompatible stack heights: 1 vs 0
		//IL_005a->IL005a: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			goto IL_0042;
		}
		if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ == /*Error near IL_0013: Stack underflow*/)
		{
			if ((int)/*Error near IL_0018: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((nint)/*Error near IL_0019: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ != /*Error near IL_0020: Stack underflow*/)
			{
				goto IL_0062;
			}
			while (true)
			{
				if ((int)/*Error near IL_0023: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0021: Stack underflow*/))
				{
					if (/*Error near IL_0025: Stack underflow*/ >= /*Error near IL_0025: Stack underflow*/)
					{
						break;
					}
					if (/*Error near IL_003c: Stack underflow*/ >= /*Error near IL_003c: Stack underflow*/)
					{
						goto IL_0041;
					}
					if (/*Error near IL_003e: Stack underflow*/ <= /*Error near IL_003e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0040: Stack underflow*/ == /*Error near IL_0040: Stack underflow*/)
					{
						goto IL_0040;
					}
					checked
					{
						if (/*Error near IL_0053: Stack underflow*/ != /*Error near IL_0053: Stack underflow*/)
						{
							if (unchecked((int)/*Error near IL_0058: Stack underflow*/) != 0)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_005a: Stack underflow*/ > /*Error near IL_005a: Stack underflow*/)
							{
								if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
								{
								}
								if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
								{
									if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
									{
										if ((nint)/*Error near IL_0019: Stack underflow*/ == 0)
										{
											/*Error: Invalid branch target*/;
										}
										if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
										{
											continue;
										}
										goto IL_0062;
									}
									/*Error near IL_0063: Unknown opcode: 0xC7*/;
								}
								/*Error near IL_004d: Unknown opcode: 0xB2*/;
							}
						}
						else
						{
							if (/*Error near IL_0059: Stack underflow*/ != /*Error near IL_0059: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = (sbyte)/*Error near IL_005a: Stack underflow*/;
						}
					}
				}
				/*Error near IL_005a: ldarg 68 (out-of-bounds)*/;
				goto IL_005c;
			}
			if (/*Error near IL_0027: Stack underflow*/ < /*Error near IL_0027: Stack underflow*/)
			{
				goto IL_0048;
			}
			if (/*Error near IL_0029: Stack underflow*/ != /*Error near IL_0029: Stack underflow*/)
			{
				goto IL_0040;
			}
			if (/*Error near IL_002b: Stack underflow*/ != /*Error near IL_002b: Stack underflow*/)
			{
				goto IL_005c;
			}
			if ((ulong)checked((long)/*Error near IL_002c: Stack underflow*/) <= (ulong)checked((long)(*unchecked((uint*)(nint)/*Error near IL_002c: ldloc 2 (out-of-bounds)*/))))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0033: Stack underflow*/ == /*Error near IL_0033: Stack underflow*/)
			{
				goto IL_0033;
			}
		}
		else
		{
			if ((long)/*Error near IL_0031: Stack underflow*/ <= -8842245326901143757L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0033: Stack underflow*/ == /*Error near IL_0033: Stack underflow*/)
			{
				goto IL_0033;
			}
		}
		goto IL_004b;
		IL_005c:
		if ((int)/*Error near IL_005f: Stack underflow*/ < (int)checked((byte)/*Error near IL_005d: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0064: Stack underflow*/ >= /*Error near IL_0064: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0066: Stack underflow*/ >= /*Error near IL_0066: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ == /*Error near IL_0067: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0067: Read out of bounds.*/;
		IL_0040:
		if (/*Error near IL_0042: Stack underflow*/ > /*Error near IL_0042: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0042;
		IL_0062:
		_ = /*Error near IL_0063: Stack underflow*// /*Error near IL_0063: Stack underflow*/;
		/*Error near IL_0063: Unknown opcode: 0xC7*/;
		IL_0048:
		if (/*Error near IL_004a: Stack underflow*/ >= /*Error near IL_004a: Stack underflow*/)
		{
			goto IL_004b;
		}
		goto IL_005c;
		IL_0033:
		_ = *(short*)55;
		/*Error near IL_0036: Unknown opcode: 0xB0*/;
		IL_004b:
		if (/*Error near IL_004d: Stack underflow*/ <= /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004d: Unknown opcode: 0xB2*/;
		IL_0041:
		if (/*Error near IL_0043: Stack underflow*/ != /*Error near IL_0043: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0048: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0048;
		IL_0042:
		if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0048: Stack underflow*/ < (int)checked((byte)(*unchecked((uint*)(nint)/*Error near IL_0045: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0048;
	}

	public LoopListViewItem2ForChat MJKNHGDBPDA(int FBLOLLOFEGM)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return null;
		}
		if (FBLOLLOFEGM < FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH)
		{
			return FEDBDKKLNEB.get_Item(0);
		}
		if (FBLOLLOFEGM > FEDBDKKLNEB.get_Item(count - 1).CKBCDPFIMLH)
		{
			return FEDBDKKLNEB.get_Item(count - 1);
		}
		int index = FBLOLLOFEGM - FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH;
		return FEDBDKKLNEB.get_Item(index);
	}

	private void NCMDHKLKBCP()
	{
		foreach (NHKDEDIKPNO mItemPrefabData in mItemPrefabDataList)
		{
			if (mItemPrefabData.DOIDJKKCFGC == null)
			{
				Debug.LogError("A item prefab is null ");
				continue;
			}
			string text = mItemPrefabData.DOIDJKKCFGC.name;
			if (PKELODOKABD.ContainsKey(text))
			{
				Debug.LogError("A item prefab with name " + text + " has existed!");
				continue;
			}
			RectTransform component = mItemPrefabData.DOIDJKKCFGC.GetComponent<RectTransform>();
			if (component == null)
			{
				Debug.LogError("RectTransform component is not found in the prefab " + text);
				continue;
			}
			LJLIBLFHDHP(component);
			FHJEMMBFJOG(component);
			if (mItemPrefabData.DOIDJKKCFGC.GetComponent<LoopListViewItem2ForChat>() == null)
			{
				mItemPrefabData.DOIDJKKCFGC.AddComponent<LoopListViewItem2ForChat>();
			}
			ANEMIGENLHB aNEMIGENLHB = new ANEMIGENLHB();
			aNEMIGENLHB.LPGHBBNLIFA(mItemPrefabData.DOIDJKKCFGC, mItemPrefabData.LAKNGCEJOOK, mItemPrefabData.CBPNPJCAONC, mItemPrefabData.NNMOAIJPBGE, JMOAHPELGOO, mItemPrefabData.OPCKKDMOOKF);
			PKELODOKABD.Add(text, aNEMIGENLHB);
			IOJKHPGPEDF.Add(aNEMIGENLHB);
		}
	}

	public virtual void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = true;
			OCCCGBGPAAA(IKDKPBFGCLO);
			HBGLIHECBNJ.NIJCKENBIHJ();
			mOnBeginDragAction?.Invoke(IKDKPBFGCLO);
		}
	}

	private void AFBDBPOGFMH()
	{
		if (FEDBDKKLNEB.Count == 0)
		{
			return;
		}
		FJMOMGDEIOC();
		float num = FCBAPBJEOMG;
		float num2 = CNFKCLJHEPF();
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			if (num2 <= num)
			{
				Vector3 anchoredPosition3D = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D.y = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			if (PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).y < ANAEGKMCJFC[1].y)
			{
				Vector3 anchoredPosition3D2 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D2.y = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D2;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			float num3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]).y - ANAEGKMCJFC[0].y;
			if (num3 > 0f)
			{
				Vector3 anchoredPosition3D3 = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
				anchoredPosition3D3.y -= num3;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D3;
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			if (num2 <= num)
			{
				Vector3 anchoredPosition3D4 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D4.y = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D4;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			if (PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]).y > ANAEGKMCJFC[0].y)
			{
				Vector3 anchoredPosition3D5 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D5.y = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D5;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			float num4 = ANAEGKMCJFC[1].y - vector.y;
			if (num4 > 0f)
			{
				Vector3 anchoredPosition3D6 = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
				anchoredPosition3D6.y += num4;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D6;
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			if (num2 <= num)
			{
				Vector3 anchoredPosition3D7 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D7.x = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D7;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			if (PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).x > ANAEGKMCJFC[1].x)
			{
				Vector3 anchoredPosition3D8 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D8.x = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D8;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			float num5 = ANAEGKMCJFC[2].x - vector2.x;
			if (num5 > 0f)
			{
				Vector3 anchoredPosition3D9 = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
				anchoredPosition3D9.x += num5;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D9;
				FJMOMGDEIOC();
			}
		}
		else
		{
			if (mArrangeType != NALAEBGNPGP.RightToLeft)
			{
				return;
			}
			if (num2 <= num)
			{
				Vector3 anchoredPosition3D10 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D10.x = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D10;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			if (PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]).x < ANAEGKMCJFC[2].x)
			{
				Vector3 anchoredPosition3D11 = JMOAHPELGOO.anchoredPosition3D;
				anchoredPosition3D11.x = 0f;
				JMOAHPELGOO.anchoredPosition3D = anchoredPosition3D11;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, FEDBDKKLNEB.get_Item(0).EGBHPIOMCFM, 0f);
				FJMOMGDEIOC();
				return;
			}
			FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1).HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			float num6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).x - ANAEGKMCJFC[1].x;
			if (num6 > 0f)
			{
				Vector3 anchoredPosition3D12 = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
				anchoredPosition3D12.x -= num6;
				FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D12;
				FJMOMGDEIOC();
			}
		}
	}

	public void DAOAFFNLOCA(Action<LoopListViewItem2ForChat, object> EKKHGACDHMG, object BLBAOLKJKLI)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		int count = FEDBDKKLNEB.Count;
		if (count != 0)
		{
			for (int i = 0; i < count; i++)
			{
				EKKHGACDHMG(FEDBDKKLNEB.get_Item(i), BLBAOLKJKLI);
			}
		}
	}

	public void MCHBBCINPMJ(int CFGNBJFIDMI, Vector3 HIBJHKBGELE)
	{
		ODEAKJIFMIA();
		LoopListViewItem2ForChat loopListViewItem2ForChat = KIAKEPJPNOP(CFGNBJFIDMI);
		if (loopListViewItem2ForChat == null)
		{
			return;
		}
		if (FIIOGKEDHEO)
		{
			HIBJHKBGELE.x = loopListViewItem2ForChat.EGBHPIOMCFM;
		}
		else
		{
			HIBJHKBGELE.y = loopListViewItem2ForChat.EGBHPIOMCFM;
		}
		loopListViewItem2ForChat.HEBBAPGFALO.anchoredPosition3D = HIBJHKBGELE;
		if (mSupportScrollBar)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(CFGNBJFIDMI, loopListViewItem2ForChat.HEBBAPGFALO.rect.height, loopListViewItem2ForChat.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(CFGNBJFIDMI, loopListViewItem2ForChat.HEBBAPGFALO.rect.width, loopListViewItem2ForChat.HHNFJCNFFPH);
			}
		}
		FEDBDKKLNEB.Add(loopListViewItem2ForChat);
		GKBBFCABKLL();
		FJMOMGDEIOC();
		DJEJJENLCMB(FPMFKFJGAOF, GOMMLKDBJKC, CAEACJCOCNL, MPBHDGCLCLB);
		LMGJJOJDDCJ();
	}

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = false;
			PJFOGBKOFEB = null;
			mOnEndDragAction?.Invoke(IKDKPBFGCLO);
			PFKACGGHHEP();
		}
	}
}
