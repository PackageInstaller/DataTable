using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuperScrollView;

public class LoopListView2 : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private class KPDIICCHEMK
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

	private Dictionary<string, LNNKIBNCLEN> PKELODOKABD = new Dictionary<string, LNNKIBNCLEN>();

	private List<LNNKIBNCLEN> IOJKHPGPEDF = new List<LNNKIBNCLEN>();

	[SerializeField]
	private List<ItemPrefabConfData> mItemPrefabDataList = new List<ItemPrefabConfData>();

	[SerializeField]
	private NALAEBGNPGP mArrangeType;

	private List<LoopListViewItem2> FEDBDKKLNEB = new List<LoopListViewItem2>();

	private RectTransform JMOAHPELGOO;

	private ScrollRect CAIECOMPLCA;

	private RectTransform CHMEPNKBNBC;

	private RectTransform PKMJLNHIDMJ;

	private float PBACLEGONIP = 20f;

	private int GBIIJKFIOHC;

	private bool FIIOGKEDHEO;

	private Func<LoopListView2, int, LoopListViewItem2> AOMGMPGOALP;

	private Vector3[] GNFPNIBBHJK = new Vector3[4];

	private Vector3[] ANAEGKMCJFC = new Vector3[4];

	private int CEDMOGEEJBE;

	private int JGOFBAILOLK;

	private bool KAMDAHDNENM = true;

	private bool DDHFENJKMEM = true;

	private DHGOEAHMMMA JGKKDBNEEHE;

	private float FPMFKFJGAOF = 300f;

	private float CAEACJCOCNL = 200f;

	private float GOMMLKDBJKC = 300f;

	private float MPBHDGCLCLB = 200f;

	[SerializeField]
	private bool mSupportScrollBar = true;

	private bool IAILPILPLIJ;

	private PointerEventData PJFOGBKOFEB;

	public Action mOnBeginDragAction;

	public Action mOnDragingAction;

	public Action mOnEndDragAction;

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

	public Action<LoopListView2, LoopListViewItem2> mOnSnapItemFinished;

	public Action<LoopListView2, LoopListViewItem2> mOnSnapNearestChanged;

	private int FMOIKKBAJEB = -1;

	private Vector2 MCHELLJKCIK;

	private bool GPKAPEMJODI;

	private int FJDJGGPLELF = 1;

	[SerializeField]
	private Vector2 mViewPortSnapPivot = Vector2.zero;

	[SerializeField]
	private Vector2 mItemSnapPivot = Vector2.zero;

	private ClickEventListener LAOJCPKEKNH;

	private KPDIICCHEMK HBGLIHECBNJ = new KPDIICCHEMK();

	private Vector3 GNNNKOMNGGJ = Vector3.zero;

	private bool CLLILLNJOCC;

	private int ILNAIKDPAIJ;

	public Action<LoopListView2> OnListViewStart;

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

	public List<ItemPrefabConfData> LHCACGOCLPJ => mItemPrefabDataList;

	public List<LoopListViewItem2> NBGJBKAKGMN => FEDBDKKLNEB;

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

	public LoopListViewItem2 LNJLCMNDCKA(int JFDBEBMJNEE)
	{
		return FEDBDKKLNEB.get_Item(JFDBEBMJNEE);
	}

	public int KNILEAONNCH(LoopListViewItem2 OIAPNLFMIFI)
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

	private float OIBLGLBDHCL(int FBLOLLOFEGM)
	{
		return JGKKDBNEEHE.OIBLGLBDHCL(FBLOLLOFEGM);
	}

	public Vector3 HKHKMNFAEMB(LoopListViewItem2 OIAPNLFMIFI, OCGHMIKPMEO JJBBPAKODEP = OCGHMIKPMEO.LeftBottom)
	{
		OIAPNLFMIFI.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
		return PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[(int)JJBBPAKODEP]);
	}

	private void LJLIBLFHDHP(RectTransform HEGABFLFDNF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xE3*/;
		}
		/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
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

	public void HBHOBOKBGFC(int ABJLICGLNLM, Func<LoopListView2, int, LoopListViewItem2> ALCHBMFNHMH, KPEEOAMJDGM PDFHJOCFOHM = null)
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
		JGKKDBNEEHE = new DHGOEAHMMMA(PBACLEGONIP);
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
		FIIOGKEDHEO = mArrangeType == NALAEBGNPGP.TopToBottom || mArrangeType == NALAEBGNPGP.BottomToTop;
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
			Debug.LogError("LoopListView2.InitListView method can be called only once.");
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
	}

	private float CNFKCLJHEPF()
	{
		if (mSupportScrollBar)
		{
			float num = ((JGKKDBNEEHE.PJJOPANPFEF > 0f) ? (JGKKDBNEEHE.PJJOPANPFEF - KOMMGFHNGGN) : 0f);
			if (num < 0f)
			{
				num = 0f;
			}
			return num;
		}
		int count = FEDBDKKLNEB.Count;
		switch (count)
		{
		case 0:
			return 0f;
		case 1:
			return FEDBDKKLNEB.get_Item(0).NNMEHCHAHPN;
		case 2:
			return FEDBDKKLNEB.get_Item(0).HOPGCDGFGHA + FEDBDKKLNEB.get_Item(1).NNMEHCHAHPN;
		default:
		{
			float num2 = 0f;
			for (int i = 0; i < count - 1; i++)
			{
				num2 += FEDBDKKLNEB.get_Item(i).HOPGCDGFGHA;
			}
			return num2 + FEDBDKKLNEB.get_Item(count - 1).NNMEHCHAHPN;
		}
		}
	}

	private void NMECCHDLIEP(RectTransform HEGABFLFDNF)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063->IL0063: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
			{
				if (checked((nint)/*Error near IL_0019: Stack underflow*/) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
				{
					/*Error near IL_0020: Unknown opcode: 0xA8*/;
				}
				_ = /*Error near IL_0063: Stack underflow*// /*Error near IL_0063: Stack underflow*/;
			}
			/*Error near IL_0063: Unknown opcode: 0xC7*/;
		}
		/*Error near IL_004d: Unknown opcode: 0xAC*/;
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
		LoopListViewItem2 loopListViewItem = FEDBDKKLNEB.get_Item(index);
		Vector3 anchoredPosition3D = loopListViewItem.HEBBAPGFALO.anchoredPosition3D;
		MPMEMMPGJID(loopListViewItem);
		LoopListViewItem2 loopListViewItem2 = KIAKEPJPNOP(FBLOLLOFEGM);
		if (loopListViewItem2 == null)
		{
			KPDCMHCONBF(num);
			return;
		}
		FEDBDKKLNEB.set_Item(index, loopListViewItem2);
		if (FIIOGKEDHEO)
		{
			anchoredPosition3D.x = loopListViewItem2.EGBHPIOMCFM;
		}
		else
		{
			anchoredPosition3D.y = loopListViewItem2.EGBHPIOMCFM;
		}
		loopListViewItem2.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
		BCHFPAIGGDC(FBLOLLOFEGM);
		LMGJJOJDDCJ();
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
			LoopListViewItem2 loopListViewItem = KIAKEPJPNOP(num);
			if (loopListViewItem == null)
			{
				break;
			}
			if (FIIOGKEDHEO)
			{
				anchoredPosition3D.x = loopListViewItem.EGBHPIOMCFM;
			}
			else
			{
				anchoredPosition3D.y = loopListViewItem.EGBHPIOMCFM;
			}
			loopListViewItem.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
			if (mSupportScrollBar)
			{
				if (FIIOGKEDHEO)
				{
					EADEJGFFEEP(num, loopListViewItem.HEBBAPGFALO.rect.height, loopListViewItem.HHNFJCNFFPH);
				}
				else
				{
					EADEJGFFEEP(num, loopListViewItem.HEBBAPGFALO.rect.width, loopListViewItem.HHNFJCNFFPH);
				}
			}
			FEDBDKKLNEB.Add(loopListViewItem);
		}
		GKBBFCABKLL();
		FJMOMGDEIOC();
		LMGJJOJDDCJ();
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

	private void PMIPMGEKABA(GameObject BPNAMLNEDMJ)
	{
		PFKACGGHHEP();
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
					LoopListViewItem2 loopListViewItem = MJKNHGDBPDA(HBGLIHECBNJ.GADFOJFENAM);
					if (loopListViewItem == null)
					{
						HBGLIHECBNJ.NIJCKENBIHJ();
					}
					else if (loopListViewItem.CKBCDPFIMLH == HBGLIHECBNJ.GADFOJFENAM)
					{
						HCNHOGMNKDM();
						HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem.NECFPCPBBNN;
						HBGLIHECBNJ.FAEKJAPCIJI = 0f;
						HBGLIHECBNJ.MOHLBFDKEEG = false;
						HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
					}
					else if (HBGLIHECBNJ.ODGOHLCFAFI != loopListViewItem.CKBCDPFIMLH)
					{
						HCNHOGMNKDM();
						HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem.NECFPCPBBNN;
						HBGLIHECBNJ.FAEKJAPCIJI = 0f;
						HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
						HBGLIHECBNJ.MOHLBFDKEEG = true;
						HBGLIHECBNJ.ODGOHLCFAFI = loopListViewItem.CKBCDPFIMLH;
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
			LoopListViewItem2 loopListViewItem2 = MJKNHGDBPDA(HBGLIHECBNJ.GADFOJFENAM);
			if (loopListViewItem2 == null)
			{
				HBGLIHECBNJ.NIJCKENBIHJ();
			}
			else if (loopListViewItem2.CKBCDPFIMLH == HBGLIHECBNJ.GADFOJFENAM)
			{
				HCNHOGMNKDM();
				HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem2.NECFPCPBBNN;
				HBGLIHECBNJ.FAEKJAPCIJI = 0f;
				HBGLIHECBNJ.MOHLBFDKEEG = false;
				HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
			}
			else
			{
				HCNHOGMNKDM();
				HBGLIHECBNJ.PKLDJFBLCAO = loopListViewItem2.NECFPCPBBNN;
				HBGLIHECBNJ.FAEKJAPCIJI = 0f;
				HBGLIHECBNJ.FHCHAOACHGK = NCBFNAAGEMK.SnapMoving;
				HBGLIHECBNJ.MOHLBFDKEEG = true;
				HBGLIHECBNJ.ODGOHLCFAFI = loopListViewItem2.CKBCDPFIMLH;
			}
		}
	}

	private LoopListViewItem2 KIAKEPJPNOP(int JFDBEBMJNEE)
	{
		if (mSupportScrollBar && JFDBEBMJNEE < 0)
		{
			return null;
		}
		if (GBIIJKFIOHC > 0 && JFDBEBMJNEE >= GBIIJKFIOHC)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = AOMGMPGOALP(this, JFDBEBMJNEE);
		if (loopListViewItem == null)
		{
			return null;
		}
		loopListViewItem.CKBCDPFIMLH = JFDBEBMJNEE;
		loopListViewItem.KNMOPPAGIHK = ILNAIKDPAIJ;
		return loopListViewItem;
	}

	public LoopListViewItem2 NJONHKLJOJP(int JFDBEBMJNEE)
	{
		int count = FEDBDKKLNEB.Count;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= count)
		{
			return null;
		}
		return FEDBDKKLNEB.get_Item(JFDBEBMJNEE);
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

	private void MPMEMMPGJID(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null) && !string.IsNullOrEmpty(OIAPNLFMIFI.IOHDHNKAMDO))
		{
			LNNKIBNCLEN value = null;
			if (PKELODOKABD.TryGetValue(OIAPNLFMIFI.IOHDHNKAMDO, out value))
			{
				value.IEJNHIHECKI(OIAPNLFMIFI);
			}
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
			LoopListViewItem2 loopListViewItem = FEDBDKKLNEB.get_Item(0);
			loopListViewItem.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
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
				num3 = num2 - loopListViewItem.HOPGCDGFGHA;
				num4 = num2 - loopListViewItem.NNMEHCHAHPN * (1f - mItemSnapPivot.x);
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
				num3 = num2 + loopListViewItem.HOPGCDGFGHA;
				num4 = num2 + loopListViewItem.NNMEHCHAHPN * mItemSnapPivot.x;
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
				LoopListViewItem2 loopListViewItem2 = HLGHJGFADJB(FMOIKKBAJEB);
				if (loopListViewItem2 != null)
				{
					mOnSnapItemFinished(this, loopListViewItem2);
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
			LoopListViewItem2 loopListViewItem = FEDBDKKLNEB.get_Item(0);
			loopListViewItem.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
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
				num3 = num2 - loopListViewItem.HOPGCDGFGHA;
				num4 = num2 - loopListViewItem.NNMEHCHAHPN * (1f - mItemSnapPivot.y);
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
				num3 = num2 + loopListViewItem.HOPGCDGFGHA;
				num4 = num2 + loopListViewItem.NNMEHCHAHPN * mItemSnapPivot.y;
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
				LoopListViewItem2 loopListViewItem2 = HLGHJGFADJB(FMOIKKBAJEB);
				if (loopListViewItem2 != null)
				{
					mOnSnapItemFinished(this, loopListViewItem2);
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

	private void FHJEMMBFJOG(RectTransform HEGABFLFDNF)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063->IL0063: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
			{
				if (checked((nint)/*Error near IL_0019: Stack underflow*/) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
				{
					/*Error near IL_0020: Unknown opcode: 0xA8*/;
				}
				_ = /*Error near IL_0063: Stack underflow*// /*Error near IL_0063: Stack underflow*/;
			}
			/*Error near IL_0063: Unknown opcode: 0xC7*/;
		}
		/*Error near IL_004d: Unknown opcode: 0xAC*/;
	}

	public LoopListViewItem2 PIJCOLNPJJD(string DGLEMEJCKGP)
	{
		LNNKIBNCLEN value = null;
		if (!PKELODOKABD.TryGetValue(DGLEMEJCKGP, out value))
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = value.HECIANNKDEB();
		RectTransform component = loopListViewItem.GetComponent<RectTransform>();
		component.SetParent(JMOAHPELGOO);
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		loopListViewItem.OOMDAECOEBK = this;
		return loopListViewItem;
	}

	private void ODEAKJIFMIA()
	{
		foreach (LoopListViewItem2 item in FEDBDKKLNEB)
		{
			MPMEMMPGJID(item);
		}
		FEDBDKKLNEB.Clear();
	}

	public LoopListViewItem2 HLGHJGFADJB(int FBLOLLOFEGM)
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

	public void EDPABJKNDMA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	public void NFHPHAFGGAL(string OEGJLBAHNMI)
	{
		ItemPrefabConfData itemPrefabConfData = ANILOEHACNJ(OEGJLBAHNMI);
		if (itemPrefabConfData == null)
		{
			return;
		}
		LNNKIBNCLEN value = null;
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
			value.LPGHBBNLIFA(itemPrefabConfData.mItemPrefab, itemPrefabConfData.mPadding, itemPrefabConfData.mStartPosOffset, itemPrefabConfData.mInitCreateCount, JMOAHPELGOO);
			if (num >= 0)
			{
				MCHBBCINPMJ(num, hIBJHKBGELE);
			}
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

	private void LMGJJOJDDCJ()
	{
		int count = IOJKHPGPEDF.Count;
		for (int i = 0; i < count; i++)
		{
			IOJKHPGPEDF.get_Item(i).KEFJEOHBJHF();
		}
	}

	public void DAOAFFNLOCA(Action<LoopListViewItem2, object> EKKHGACDHMG, object BLBAOLKJKLI)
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

	public LoopListViewItem2 MJKNHGDBPDA(int FBLOLLOFEGM)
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

	public void KLIHPBHEEFL()
	{
		if (FEDBDKKLNEB.Count != 0)
		{
			KPDCMHCONBF(FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH);
		}
	}

	public void JMGKEPAKEFK()
	{
		ONGKOMNOEHG(EGJMJPGDGIL: true);
	}

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = false;
			PJFOGBKOFEB = null;
			if (mOnEndDragAction != null)
			{
				mOnEndDragAction();
			}
			PFKACGGHHEP();
		}
	}

	private void LJBMLNNOHGF()
	{
		if (FEDBDKKLNEB.Count == 0)
		{
			return;
		}
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			LoopListViewItem2 loopListViewItem = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2 loopListViewItem2 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num = CNFKCLJHEPF();
			if (loopListViewItem.BJHMKIKDFBG > 0f || (loopListViewItem.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem.BJHMKIKDFBG != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (0f - loopListViewItem2.BENPJIOPEPG > num || (loopListViewItem2.CKBCDPFIMLH == JGOFBAILOLK && 0f - loopListViewItem2.BENPJIOPEPG != num))
			{
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.BottomToTop)
		{
			LoopListViewItem2 loopListViewItem3 = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2 loopListViewItem4 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num2 = CNFKCLJHEPF();
			if (loopListViewItem3.BENPJIOPEPG < 0f || (loopListViewItem3.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem3.BENPJIOPEPG != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (loopListViewItem4.BJHMKIKDFBG > num2 || (loopListViewItem4.CKBCDPFIMLH == JGOFBAILOLK && loopListViewItem4.BJHMKIKDFBG != num2))
			{
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.LeftToRight)
		{
			LoopListViewItem2 loopListViewItem5 = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2 loopListViewItem6 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num3 = CNFKCLJHEPF();
			if (loopListViewItem5.KPIDKKGGJCB < 0f || (loopListViewItem5.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem5.KPIDKKGGJCB != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (loopListViewItem6.AFNNAFMKBIB > num3 || (loopListViewItem6.CKBCDPFIMLH == JGOFBAILOLK && loopListViewItem6.AFNNAFMKBIB != num3))
			{
				FJMOMGDEIOC();
			}
		}
		else if (mArrangeType == NALAEBGNPGP.RightToLeft)
		{
			LoopListViewItem2 loopListViewItem7 = FEDBDKKLNEB.get_Item(0);
			LoopListViewItem2 loopListViewItem8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			float num4 = CNFKCLJHEPF();
			if (loopListViewItem7.AFNNAFMKBIB > 0f || (loopListViewItem7.CKBCDPFIMLH == CEDMOGEEJBE && loopListViewItem7.AFNNAFMKBIB != 0f))
			{
				FJMOMGDEIOC();
			}
			else if (0f - loopListViewItem8.KPIDKKGGJCB > num4 || (loopListViewItem8.CKBCDPFIMLH == JGOFBAILOLK && 0f - loopListViewItem8.KPIDKKGGJCB != num4))
			{
				FJMOMGDEIOC();
			}
		}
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
		LoopListViewItem2 loopListViewItem = KIAKEPJPNOP(FBLOLLOFEGM);
		if (loopListViewItem == null)
		{
			LMGJJOJDDCJ();
			return;
		}
		if (FIIOGKEDHEO)
		{
			zero.x = loopListViewItem.EGBHPIOMCFM;
		}
		else
		{
			zero.y = loopListViewItem.EGBHPIOMCFM;
		}
		loopListViewItem.HEBBAPGFALO.anchoredPosition3D = zero;
		if (mSupportScrollBar)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem.HEBBAPGFALO.rect.height, loopListViewItem.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem.HEBBAPGFALO.rect.width, loopListViewItem.HHNFJCNFFPH);
			}
		}
		FEDBDKKLNEB.Add(loopListViewItem);
		GKBBFCABKLL();
		DJEJJENLCMB(num + 100f, num + 100f, num, num);
		AFBDBPOGFMH();
		LMGJJOJDDCJ();
		PFKACGGHHEP();
		ONGKOMNOEHG(EGJMJPGDGIL: false, IOGHBGJBGGE: true);
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			OCCCGBGPAAA(IKDKPBFGCLO);
			if (mOnDragingAction != null)
			{
				mOnDragingAction();
			}
		}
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
				LoopListViewItem2 loopListViewItem = FEDBDKKLNEB.get_Item(i);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem.EGBHPIOMCFM, num3, 0f);
				num3 = num3 - loopListViewItem.HEBBAPGFALO.rect.height - loopListViewItem.HHNFJCNFFPH;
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
				LoopListViewItem2 loopListViewItem2 = FEDBDKKLNEB.get_Item(j);
				loopListViewItem2.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem2.EGBHPIOMCFM, num6, 0f);
				num6 = num6 + loopListViewItem2.HEBBAPGFALO.rect.height + loopListViewItem2.HHNFJCNFFPH;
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
				LoopListViewItem2 loopListViewItem3 = FEDBDKKLNEB.get_Item(k);
				loopListViewItem3.HEBBAPGFALO.anchoredPosition3D = new Vector3(num9, loopListViewItem3.EGBHPIOMCFM, 0f);
				num9 = num9 + loopListViewItem3.HEBBAPGFALO.rect.width + loopListViewItem3.HHNFJCNFFPH;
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
				LoopListViewItem2 loopListViewItem4 = FEDBDKKLNEB.get_Item(l);
				loopListViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(num12, loopListViewItem4.EGBHPIOMCFM, 0f);
				num12 = num12 - loopListViewItem4.HEBBAPGFALO.rect.width - loopListViewItem4.HHNFJCNFFPH;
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

	private void EADEJGFFEEP(int FBLOLLOFEGM, float CLNJDMBKPON, float LIAJHOKAFPH)
	{
		JGKKDBNEEHE.EADEJGFFEEP(FBLOLLOFEGM, CLNJDMBKPON + LIAJHOKAFPH);
		if (FBLOLLOFEGM >= DHIFFMOKCFL)
		{
			DHIFFMOKCFL = FBLOLLOFEGM;
			KOMMGFHNGGN = LIAJHOKAFPH;
		}
	}

	private void Update()
	{
		if (!CLLILLNJOCC)
		{
			return;
		}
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
	}

	public virtual void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			IAILPILPLIJ = true;
			OCCCGBGPAAA(IKDKPBFGCLO);
			HBGLIHECBNJ.NIJCKENBIHJ();
			if (mOnBeginDragAction != null)
			{
				mOnBeginDragAction();
			}
		}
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
				LoopListViewItem2 loopListViewItem = KIAKEPJPNOP(JFDBEBMJNEE);
				if (loopListViewItem == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopListViewItem.HEBBAPGFALO.rect.height, loopListViewItem.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem.EGBHPIOMCFM, IHOCPHIEBCH, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2 loopListViewItem2 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem2.KNMOPPAGIHK != ILNAIKDPAIJ && vector2.y - ANAEGKMCJFC[1].y > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem2);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2 loopListViewItem3 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem3.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector4 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem3.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[0].y - vector3.y > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem3);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (ANAEGKMCJFC[0].y - vector4.y < HGHFINKPALJ)
			{
				if (loopListViewItem3.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem3.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num2 = loopListViewItem3.CKBCDPFIMLH + 1;
				if (num2 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2 loopListViewItem4 = KIAKEPJPNOP(num2);
					if (!(loopListViewItem4 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num2, loopListViewItem4.HEBBAPGFALO.rect.height, loopListViewItem4.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem4);
						float y = loopListViewItem3.HEBBAPGFALO.anchoredPosition3D.y - loopListViewItem3.HEBBAPGFALO.rect.height - loopListViewItem3.HHNFJCNFFPH;
						loopListViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem4.EGBHPIOMCFM, y, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num2 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num2;
						}
						return true;
					}
					JGOFBAILOLK = loopListViewItem3.CKBCDPFIMLH;
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (vector.y - ANAEGKMCJFC[1].y < FIDAPDIDAFJ)
			{
				if (loopListViewItem2.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem2.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num3 = loopListViewItem2.CKBCDPFIMLH - 1;
				if (num3 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2 loopListViewItem5 = KIAKEPJPNOP(num3);
					if (!(loopListViewItem5 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num3, loopListViewItem5.HEBBAPGFALO.rect.height, loopListViewItem5.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopListViewItem5);
						float y2 = loopListViewItem2.HEBBAPGFALO.anchoredPosition3D.y + loopListViewItem5.HEBBAPGFALO.rect.height + loopListViewItem5.HHNFJCNFFPH;
						loopListViewItem5.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem5.EGBHPIOMCFM, y2, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num3 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num3;
						}
						return true;
					}
					CEDMOGEEJBE = loopListViewItem2.CKBCDPFIMLH;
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
				LoopListViewItem2 loopListViewItem6 = KIAKEPJPNOP(JFDBEBMJNEE2);
				if (loopListViewItem6 == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopListViewItem6.HEBBAPGFALO.rect.height, loopListViewItem6.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem6);
				loopListViewItem6.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem6.EGBHPIOMCFM, IHOCPHIEBCH2, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2 loopListViewItem7 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem7.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector5 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem7.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[0].y - vector5.y > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem7);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2 loopListViewItem8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem8.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector7 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector8 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!IAILPILPLIJ && loopListViewItem8.KNMOPPAGIHK != ILNAIKDPAIJ && vector8.y - ANAEGKMCJFC[1].y > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem8);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (vector7.y - ANAEGKMCJFC[1].y < HGHFINKPALJ)
			{
				if (loopListViewItem8.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem8.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num5 = loopListViewItem8.CKBCDPFIMLH + 1;
				if (num5 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2 loopListViewItem9 = KIAKEPJPNOP(num5);
					if (!(loopListViewItem9 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num5, loopListViewItem9.HEBBAPGFALO.rect.height, loopListViewItem9.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem9);
						float y3 = loopListViewItem8.HEBBAPGFALO.anchoredPosition3D.y + loopListViewItem8.HEBBAPGFALO.rect.height + loopListViewItem8.HHNFJCNFFPH;
						loopListViewItem9.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem9.EGBHPIOMCFM, y3, 0f);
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
				if (loopListViewItem7.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem7.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num6 = loopListViewItem7.CKBCDPFIMLH - 1;
				if (num6 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2 loopListViewItem10 = KIAKEPJPNOP(num6);
					if (loopListViewItem10 == null)
					{
						KAMDAHDNENM = false;
						return false;
					}
					if (mSupportScrollBar)
					{
						EADEJGFFEEP(num6, loopListViewItem10.HEBBAPGFALO.rect.height, loopListViewItem10.HHNFJCNFFPH);
					}
					FEDBDKKLNEB.Insert(0, loopListViewItem10);
					float y4 = loopListViewItem7.HEBBAPGFALO.anchoredPosition3D.y - loopListViewItem10.HEBBAPGFALO.rect.height - loopListViewItem10.HHNFJCNFFPH;
					loopListViewItem10.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopListViewItem10.EGBHPIOMCFM, y4, 0f);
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

	private void Start()
	{
		if (OnListViewStart != null)
		{
			OnListViewStart(this);
		}
	}

	private void CFKJMCNOJLK(GameObject BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	public void MCHBBCINPMJ(int CFGNBJFIDMI, Vector3 HIBJHKBGELE)
	{
		ODEAKJIFMIA();
		LoopListViewItem2 loopListViewItem = KIAKEPJPNOP(CFGNBJFIDMI);
		if (loopListViewItem == null)
		{
			return;
		}
		if (FIIOGKEDHEO)
		{
			HIBJHKBGELE.x = loopListViewItem.EGBHPIOMCFM;
		}
		else
		{
			HIBJHKBGELE.y = loopListViewItem.EGBHPIOMCFM;
		}
		loopListViewItem.HEBBAPGFALO.anchoredPosition3D = HIBJHKBGELE;
		if (mSupportScrollBar)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(CFGNBJFIDMI, loopListViewItem.HEBBAPGFALO.rect.height, loopListViewItem.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(CFGNBJFIDMI, loopListViewItem.HEBBAPGFALO.rect.width, loopListViewItem.HHNFJCNFFPH);
			}
		}
		FEDBDKKLNEB.Add(loopListViewItem);
		GKBBFCABKLL();
		FJMOMGDEIOC();
		DJEJJENLCMB(FPMFKFJGAOF, GOMMLKDBJKC, CAEACJCOCNL, MPBHDGCLCLB);
		LMGJJOJDDCJ();
	}

	private void NCMDHKLKBCP()
	{
		foreach (ItemPrefabConfData mItemPrefabData in mItemPrefabDataList)
		{
			if (mItemPrefabData.mItemPrefab == null)
			{
				Debug.LogError("A item prefab is null ");
				continue;
			}
			string text = mItemPrefabData.mItemPrefab.name;
			if (PKELODOKABD.ContainsKey(text))
			{
				Debug.LogError("A item prefab with name " + text + " has existed!");
				continue;
			}
			RectTransform component = mItemPrefabData.mItemPrefab.GetComponent<RectTransform>();
			if (component == null)
			{
				Debug.LogError("RectTransform component is not found in the prefab " + text);
				continue;
			}
			LJLIBLFHDHP(component);
			FHJEMMBFJOG(component);
			if (mItemPrefabData.mItemPrefab.GetComponent<LoopListViewItem2>() == null)
			{
				mItemPrefabData.mItemPrefab.AddComponent<LoopListViewItem2>();
			}
			LNNKIBNCLEN lNNKIBNCLEN = new LNNKIBNCLEN();
			lNNKIBNCLEN.LPGHBBNLIFA(mItemPrefabData.mItemPrefab, mItemPrefabData.mPadding, mItemPrefabData.mStartPosOffset, mItemPrefabData.mInitCreateCount, JMOAHPELGOO);
			PKELODOKABD.Add(text, lNNKIBNCLEN);
			IOJKHPGPEDF.Add(lNNKIBNCLEN);
		}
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
				LoopListViewItem2 loopListViewItem = KIAKEPJPNOP(JFDBEBMJNEE);
				if (loopListViewItem == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopListViewItem.HEBBAPGFALO.rect.width, loopListViewItem.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH, loopListViewItem.EGBHPIOMCFM, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2 loopListViewItem2 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem2.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[1].x - vector2.x > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem2);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2 loopListViewItem3 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem3.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector4 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem3.KNMOPPAGIHK != ILNAIKDPAIJ && vector3.x - ANAEGKMCJFC[2].x > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem3);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (vector4.x - ANAEGKMCJFC[2].x < HGHFINKPALJ)
			{
				if (loopListViewItem3.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem3.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num2 = loopListViewItem3.CKBCDPFIMLH + 1;
				if (num2 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2 loopListViewItem4 = KIAKEPJPNOP(num2);
					if (!(loopListViewItem4 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num2, loopListViewItem4.HEBBAPGFALO.rect.width, loopListViewItem4.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem4);
						float x = loopListViewItem3.HEBBAPGFALO.anchoredPosition3D.x + loopListViewItem3.HEBBAPGFALO.rect.width + loopListViewItem3.HHNFJCNFFPH;
						loopListViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(x, loopListViewItem4.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num2 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num2;
						}
						return true;
					}
					JGOFBAILOLK = loopListViewItem3.CKBCDPFIMLH;
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (ANAEGKMCJFC[1].x - vector.x < FIDAPDIDAFJ)
			{
				if (loopListViewItem2.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem2.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num3 = loopListViewItem2.CKBCDPFIMLH - 1;
				if (num3 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2 loopListViewItem5 = KIAKEPJPNOP(num3);
					if (!(loopListViewItem5 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num3, loopListViewItem5.HEBBAPGFALO.rect.width, loopListViewItem5.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopListViewItem5);
						float x2 = loopListViewItem2.HEBBAPGFALO.anchoredPosition3D.x - loopListViewItem5.HEBBAPGFALO.rect.width - loopListViewItem5.HHNFJCNFFPH;
						loopListViewItem5.HEBBAPGFALO.anchoredPosition3D = new Vector3(x2, loopListViewItem5.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num3 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num3;
						}
						return true;
					}
					CEDMOGEEJBE = loopListViewItem2.CKBCDPFIMLH;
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
				LoopListViewItem2 loopListViewItem6 = KIAKEPJPNOP(JFDBEBMJNEE2);
				if (loopListViewItem6 == null)
				{
					return false;
				}
				if (mSupportScrollBar)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopListViewItem6.HEBBAPGFALO.rect.width, loopListViewItem6.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopListViewItem6);
				loopListViewItem6.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH2, loopListViewItem6.EGBHPIOMCFM, 0f);
				GKBBFCABKLL();
				return true;
			}
			LoopListViewItem2 loopListViewItem7 = FEDBDKKLNEB.get_Item(0);
			loopListViewItem7.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector5 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem7.KNMOPPAGIHK != ILNAIKDPAIJ && vector5.x - ANAEGKMCJFC[2].x > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopListViewItem7);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			LoopListViewItem2 loopListViewItem8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopListViewItem8.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector7 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector8 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!IAILPILPLIJ && loopListViewItem8.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[1].x - vector8.x > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopListViewItem8);
				if (!mSupportScrollBar)
				{
					GKBBFCABKLL();
					LJBMLNNOHGF();
				}
				return true;
			}
			if (ANAEGKMCJFC[1].x - vector7.x < HGHFINKPALJ)
			{
				if (loopListViewItem8.CKBCDPFIMLH > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopListViewItem8.CKBCDPFIMLH;
					DDHFENJKMEM = true;
				}
				int num5 = loopListViewItem8.CKBCDPFIMLH + 1;
				if (num5 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopListViewItem2 loopListViewItem9 = KIAKEPJPNOP(num5);
					if (!(loopListViewItem9 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num5, loopListViewItem9.HEBBAPGFALO.rect.width, loopListViewItem9.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopListViewItem9);
						float x3 = loopListViewItem8.HEBBAPGFALO.anchoredPosition3D.x - loopListViewItem8.HEBBAPGFALO.rect.width - loopListViewItem8.HHNFJCNFFPH;
						loopListViewItem9.HEBBAPGFALO.anchoredPosition3D = new Vector3(x3, loopListViewItem9.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num5 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num5;
						}
						return true;
					}
					JGOFBAILOLK = loopListViewItem8.CKBCDPFIMLH;
					DDHFENJKMEM = false;
					LJBMLNNOHGF();
				}
			}
			if (vector6.x - ANAEGKMCJFC[2].x < FIDAPDIDAFJ)
			{
				if (loopListViewItem7.CKBCDPFIMLH < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopListViewItem7.CKBCDPFIMLH;
					KAMDAHDNENM = true;
				}
				int num6 = loopListViewItem7.CKBCDPFIMLH - 1;
				if (num6 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopListViewItem2 loopListViewItem10 = KIAKEPJPNOP(num6);
					if (!(loopListViewItem10 == null))
					{
						if (mSupportScrollBar)
						{
							EADEJGFFEEP(num6, loopListViewItem10.HEBBAPGFALO.rect.width, loopListViewItem10.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopListViewItem10);
						float x4 = loopListViewItem7.HEBBAPGFALO.anchoredPosition3D.x + loopListViewItem10.HEBBAPGFALO.rect.width + loopListViewItem10.HHNFJCNFFPH;
						loopListViewItem10.HEBBAPGFALO.anchoredPosition3D = new Vector3(x4, loopListViewItem10.EGBHPIOMCFM, 0f);
						GKBBFCABKLL();
						LJBMLNNOHGF();
						if (num6 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num6;
						}
						return true;
					}
					CEDMOGEEJBE = loopListViewItem7.CKBCDPFIMLH;
					KAMDAHDNENM = false;
				}
			}
		}
		return false;
	}

	public ItemPrefabConfData ANILOEHACNJ(string OEGJLBAHNMI)
	{
		foreach (ItemPrefabConfData mItemPrefabData in mItemPrefabDataList)
		{
			if (mItemPrefabData.mItemPrefab == null)
			{
				Debug.LogError("A item prefab is null ");
			}
			else if (OEGJLBAHNMI == mItemPrefabData.mItemPrefab.name)
			{
				return mItemPrefabData;
			}
		}
		return null;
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
		LoopListViewItem2 loopListViewItem = FEDBDKKLNEB.get_Item(0);
		loopListViewItem.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (mArrangeType == NALAEBGNPGP.TopToBottom)
		{
			num4 = (0f - (1f - mViewPortSnapPivot.y)) * PKMJLNHIDMJ.rect.height;
			num = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).y;
			num2 = num - loopListViewItem.HOPGCDGFGHA;
			num3 = num - loopListViewItem.NNMEHCHAHPN * (1f - mItemSnapPivot.y);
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
			num2 = num + loopListViewItem.HOPGCDGFGHA;
			num3 = num + loopListViewItem.NNMEHCHAHPN * mItemSnapPivot.y;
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
			num2 = num - loopListViewItem.HOPGCDGFGHA;
			num3 = num - loopListViewItem.NNMEHCHAHPN * (1f - mItemSnapPivot.x);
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
			num2 = num + loopListViewItem.HOPGCDGFGHA;
			num3 = num + loopListViewItem.NNMEHCHAHPN * mItemSnapPivot.x;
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

	public void BCHFPAIGGDC(int FBLOLLOFEGM)
	{
		LoopListViewItem2 loopListViewItem = HLGHJGFADJB(FBLOLLOFEGM);
		if (loopListViewItem == null)
		{
			return;
		}
		if (mSupportScrollBar)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem.HEBBAPGFALO.rect.height, loopListViewItem.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(FBLOLLOFEGM, loopListViewItem.HEBBAPGFALO.rect.width, loopListViewItem.HHNFJCNFFPH);
			}
		}
		GKBBFCABKLL();
		FJMOMGDEIOC();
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

	public void PFKACGGHHEP()
	{
		if (FJDJGGPLELF <= 0)
		{
			FJDJGGPLELF = 1;
		}
	}

	private void KGBGGIOICOB(RectTransform HEGABFLFDNF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xE3*/;
		}
		/*Error near IL_0059: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private bool IJBNEACBHBA(float HIBJHKBGELE, ref int JFDBEBMJNEE, ref float IHOCPHIEBCH)
	{
		return JGKKDBNEEHE.FBCGHHMHPKA(HIBJHKBGELE, ref JFDBEBMJNEE, ref IHOCPHIEBCH);
	}
}
