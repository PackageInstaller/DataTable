using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI;

[AddComponentMenu("UI/ChildCenterScrollRect", 37)]
[SelectionBase]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[DisallowMultipleComponent]
public class ChildCenterScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController, NEPDHHCDMOM
{
	public enum BLLCHLBLGEA
	{
		Unrestricted,
		Elastic,
		Clamped
	}

	public enum BHHKJIJOAPN
	{
		Permanent,
		AutoHide,
		AutoHideAndExpandViewport
	}

	[Serializable]
	public class ScrollRectEvent : UnityEvent<Vector2>
	{
		public ScrollRectEvent()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}
	}

	public NDLPBGGFIIO.AMPBGAJFEGK scrollActionGroup = NDLPBGGFIIO.AMPBGAJFEGK.RightStick;

	public float GamepadScrollSpeed = 2f;

	[NonSerialized]
	private bool NFOKDICBLEG;

	[SerializeField]
	private RectTransform m_Content;

	[SerializeField]
	private bool m_Horizontal = true;

	[SerializeField]
	private bool m_Vertical = true;

	[SerializeField]
	private BLLCHLBLGEA m_MovementType = BLLCHLBLGEA.Elastic;

	[SerializeField]
	private float m_Elasticity = 0.1f;

	[SerializeField]
	private bool m_Inertia = true;

	[SerializeField]
	private float m_DecelerationRate = 0.135f;

	[SerializeField]
	private float m_ScrollSensitivity = 1f;

	[SerializeField]
	private RectTransform m_Viewport;

	[SerializeField]
	private Scrollbar m_HorizontalScrollbar;

	[SerializeField]
	private Scrollbar m_VerticalScrollbar;

	[SerializeField]
	private BHHKJIJOAPN m_HorizontalScrollbarVisibility;

	[SerializeField]
	private BHHKJIJOAPN m_VerticalScrollbarVisibility;

	[SerializeField]
	private float m_HorizontalScrollbarSpacing;

	[SerializeField]
	private float m_VerticalScrollbarSpacing;

	[SerializeField]
	private ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

	private Vector2 GEEGPLAEHNO = Vector2.zero;

	protected Vector2 DEMHNEPGPOO = Vector2.zero;

	private RectTransform DEALIMCCJBL;

	protected Bounds DDFIGBKNDLA;

	private Bounds AJNNIFCNAKP;

	private Vector2 JGHEBEKKDKP;

	private bool ELMDOAJLKMH;

	private bool NCFJIGJHLDC;

	private Vector2 GOELJKBCBAC = Vector2.zero;

	private Bounds EKAJECPAIBA;

	private Bounds GCEJOBPEBFO;

	[NonSerialized]
	private bool IPLGLAOPMAI;

	private bool JPOEBPKMPAD;

	private bool JFAOFCCOAID;

	private float AONLPHIEBBF;

	private float DIIKGJGCFBO;

	[NonSerialized]
	private RectTransform GKAHJNLDKJF;

	private RectTransform BHFLMBFNDGC;

	private RectTransform NPKPCLHEADA;

	private DrivenRectTransformTracker ADGNANBPDHN;

	private List<float> MGFPKLCGEED = new List<float>();

	private float NMAAMJGGICB;

	private bool OLHIPMDJAPN;

	public Action<GameObject> OnCenter;

	public Vector2 cellSize = Vector2.zero;

	public float centerSpeed = 20f;

	private readonly Vector3[] JKBEIHODHAK = new Vector3[4];

	public RectTransform FCMKJABEDAA
	{
		get
		{
			return m_Content;
		}
		set
		{
			m_Content = value;
		}
	}

	public bool EBIJOMFBNKF
	{
		get
		{
			return m_Horizontal;
		}
		set
		{
			m_Horizontal = value;
		}
	}

	public bool LOAIICGOGCJ
	{
		get
		{
			return m_Vertical;
		}
		set
		{
			m_Vertical = value;
		}
	}

	public BLLCHLBLGEA JOCEPIEBLOI
	{
		get
		{
			return m_MovementType;
		}
		set
		{
			m_MovementType = value;
		}
	}

	public float DNEHCMJINGH
	{
		get
		{
			return m_Elasticity;
		}
		set
		{
			m_Elasticity = value;
		}
	}

	public bool GBCDLAKJPCL
	{
		get
		{
			return m_Inertia;
		}
		set
		{
			m_Inertia = value;
		}
	}

	public float CJDKIPBPAHC
	{
		get
		{
			return m_DecelerationRate;
		}
		set
		{
			m_DecelerationRate = value;
		}
	}

	public float LCBMFCGEDGC
	{
		get
		{
			return m_ScrollSensitivity;
		}
		set
		{
			m_ScrollSensitivity = value;
		}
	}

	public RectTransform KFDHPCJLIPL
	{
		get
		{
			return m_Viewport;
		}
		set
		{
			m_Viewport = value;
			CDNOMHIGDKF();
		}
	}

	public Scrollbar JACCAICJPPC
	{
		get
		{
			return m_HorizontalScrollbar;
		}
		set
		{
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.RemoveListener(NBMBGLMEKHB);
			}
			m_HorizontalScrollbar = value;
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.AddListener(NBMBGLMEKHB);
			}
			CDNOMHIGDKF();
		}
	}

	public Scrollbar LCBNPGAMKFF
	{
		get
		{
			return m_VerticalScrollbar;
		}
		set
		{
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.RemoveListener(PINMEOCFEKF);
			}
			m_VerticalScrollbar = value;
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.AddListener(PINMEOCFEKF);
			}
			CDNOMHIGDKF();
		}
	}

	public BHHKJIJOAPN HIKFMKLAJLH
	{
		get
		{
			return m_HorizontalScrollbarVisibility;
		}
		set
		{
			m_HorizontalScrollbarVisibility = value;
			CDNOMHIGDKF();
		}
	}

	public BHHKJIJOAPN KDBEOAKOGEO
	{
		get
		{
			return m_VerticalScrollbarVisibility;
		}
		set
		{
			m_VerticalScrollbarVisibility = value;
			CDNOMHIGDKF();
		}
	}

	public float PPBLFBPBJFI
	{
		get
		{
			return m_HorizontalScrollbarSpacing;
		}
		set
		{
			m_HorizontalScrollbarSpacing = value;
			EFNKABBDJLN();
		}
	}

	public float JIDCBIHOCGD
	{
		get
		{
			return m_VerticalScrollbarSpacing;
		}
		set
		{
			m_VerticalScrollbarSpacing = value;
			EFNKABBDJLN();
		}
	}

	public ScrollRectEvent NLGHKEIMJDB
	{
		get
		{
			return m_OnValueChanged;
		}
		set
		{
			m_OnValueChanged = value;
		}
	}

	protected RectTransform JGDDFJNGHGF
	{
		get
		{
			if (DEALIMCCJBL == null)
			{
				DEALIMCCJBL = m_Viewport;
			}
			if (DEALIMCCJBL == null)
			{
				DEALIMCCJBL = (RectTransform)transform;
			}
			return DEALIMCCJBL;
		}
	}

	public Vector2 BIMLBBMNGDF
	{
		get
		{
			return JGHEBEKKDKP;
		}
		set
		{
			JGHEBEKKDKP = value;
		}
	}

	private RectTransform AJCPPGBMDJO
	{
		get
		{
			if (GKAHJNLDKJF == null)
			{
				GKAHJNLDKJF = GetComponent<RectTransform>();
			}
			return GKAHJNLDKJF;
		}
	}

	public Vector2 JCNCMIHNCOF
	{
		get
		{
			return new Vector2(PMJBFFBCHJI, ABIEAFHLELM);
		}
		set
		{
			MBMEPFIPIHD(value.x, 0);
			MBMEPFIPIHD(value.y, 1);
		}
	}

	public float PMJBFFBCHJI
	{
		get
		{
			KIPEKCGDNHB();
			if (DDFIGBKNDLA.size.x <= AJNNIFCNAKP.size.x || Mathf.Approximately(DDFIGBKNDLA.size.x, AJNNIFCNAKP.size.x))
			{
				return (AJNNIFCNAKP.min.x > DDFIGBKNDLA.min.x) ? 1 : 0;
			}
			return (AJNNIFCNAKP.min.x - DDFIGBKNDLA.min.x) / (DDFIGBKNDLA.size.x - AJNNIFCNAKP.size.x);
		}
		set
		{
			//IL_0007: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0009: Stack underflow*/ >= 7.912209E-05f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public float ABIEAFHLELM
	{
		get
		{
			KIPEKCGDNHB();
			if (DDFIGBKNDLA.size.y <= AJNNIFCNAKP.size.y || Mathf.Approximately(DDFIGBKNDLA.size.y, AJNNIFCNAKP.size.y))
			{
				return (AJNNIFCNAKP.min.y > DDFIGBKNDLA.min.y) ? 1 : 0;
			}
			return (AJNNIFCNAKP.min.y - DDFIGBKNDLA.min.y) / (DDFIGBKNDLA.size.y - AJNNIFCNAKP.size.y);
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Read out of bounds.*/;
		}
	}

	private bool MMCDLEKHKHF
	{
		get
		{
			if (Application.isPlaying)
			{
				return DDFIGBKNDLA.size.x > AJNNIFCNAKP.size.x + 0.01f;
			}
			return true;
		}
	}

	private bool NDIPMPMGGKN
	{
		get
		{
			if (Application.isPlaying)
			{
				return DDFIGBKNDLA.size.y > AJNNIFCNAKP.size.y + 0.01f;
			}
			return true;
		}
	}

	public virtual float IBPHJBKAOAG => -1f;

	public virtual float FDPBPPNLIOM => -1f;

	public virtual float IIONLLLKMPF => -1f;

	public virtual float MJPJJFIDCMA => -1f;

	public virtual float IKKKEBJPIPO => -1f;

	public virtual float OMJBJLBLNEH => -1f;

	public virtual int GEBFLHLPMCA
	{
		get
		{
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void MNJJCCIDLDM()
	{
		NFOKDICBLEG = false;
	}

	public virtual void SetLayoutVertical()
	{
		MDKOFCGDFHP();
		AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
		DDFIGBKNDLA = FBEPBOAODPF();
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (!ELMDOAJLKMH || IKDKPBFGCLO.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(JGDDFJNGHGF, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint))
		{
			return;
		}
		KIPEKCGDNHB();
		Vector2 vector = localPoint - GEEGPLAEHNO;
		Vector2 vector2 = DEMHNEPGPOO + vector;
		Vector2 vector3 = HMHGCBPAIPA(vector2 - m_Content.anchoredPosition);
		vector2 += vector3;
		if (m_MovementType == BLLCHLBLGEA.Elastic)
		{
			if (vector3.x != 0f)
			{
				vector2.x -= CIDBEGAMMHN(vector3.x, AJNNIFCNAKP.size.x);
			}
			if (vector3.y != 0f)
			{
				vector2.y -= CIDBEGAMMHN(vector3.y, AJNNIFCNAKP.size.y);
			}
		}
		LKHFPFKDMME(vector2);
	}

	private void MDKOFCGDFHP()
	{
		if (JFAOFCCOAID && (bool)m_HorizontalScrollbar)
		{
			ADGNANBPDHN.Add(this, BHFLMBFNDGC, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.SizeDeltaX);
			BHFLMBFNDGC.anchorMin = new Vector2(0f, BHFLMBFNDGC.anchorMin.y);
			BHFLMBFNDGC.anchorMax = new Vector2(1f, BHFLMBFNDGC.anchorMax.y);
			BHFLMBFNDGC.anchoredPosition = new Vector2(0f, BHFLMBFNDGC.anchoredPosition.y);
			if (NDIPMPMGGKN)
			{
				BHFLMBFNDGC.sizeDelta = new Vector2(0f - (DIIKGJGCFBO + m_VerticalScrollbarSpacing), BHFLMBFNDGC.sizeDelta.y);
			}
			else
			{
				BHFLMBFNDGC.sizeDelta = new Vector2(0f, BHFLMBFNDGC.sizeDelta.y);
			}
		}
		if (JPOEBPKMPAD && (bool)m_VerticalScrollbar)
		{
			ADGNANBPDHN.Add(this, NPKPCLHEADA, DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaY);
			NPKPCLHEADA.anchorMin = new Vector2(NPKPCLHEADA.anchorMin.x, 0f);
			NPKPCLHEADA.anchorMax = new Vector2(NPKPCLHEADA.anchorMax.x, 1f);
			NPKPCLHEADA.anchoredPosition = new Vector2(NPKPCLHEADA.anchoredPosition.x, 0f);
			if (MMCDLEKHKHF)
			{
				NPKPCLHEADA.sizeDelta = new Vector2(NPKPCLHEADA.sizeDelta.x, 0f - (AONLPHIEBBF + m_HorizontalScrollbarSpacing));
			}
			else
			{
				NPKPCLHEADA.sizeDelta = new Vector2(NPKPCLHEADA.sizeDelta.x, 0f);
			}
		}
	}

	private void KPEIBHIBNNN()
	{
		if (!IPLGLAOPMAI && !CanvasUpdateRegistry.IsRebuildingLayout())
		{
			Canvas.ForceUpdateCanvases();
		}
	}

	internal static void IBJGCBFIPII(ref Bounds BKNBFELGHNJ, ref Vector2 EFEPPLGIHHE, ref Vector3 HHFIJDBABGB, ref Vector3 EGCELMKPGOP)
	{
		Vector3 vector = BKNBFELGHNJ.size - HHFIJDBABGB;
		if (vector.x > 0f)
		{
			EGCELMKPGOP.x -= vector.x * (EFEPPLGIHHE.x - 0.5f);
			HHFIJDBABGB.x = BKNBFELGHNJ.size.x;
		}
		if (vector.y > 0f)
		{
			EGCELMKPGOP.y -= vector.y * (EFEPPLGIHHE.y - 0.5f);
			HHFIJDBABGB.y = BKNBFELGHNJ.size.y;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if ((bool)m_HorizontalScrollbar)
		{
			m_HorizontalScrollbar.onValueChanged.AddListener(NBMBGLMEKHB);
		}
		if ((bool)m_VerticalScrollbar)
		{
			m_VerticalScrollbar.onValueChanged.AddListener(PINMEOCFEKF);
		}
		CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
		EFNKABBDJLN();
	}

	public void Reset()
	{
		MGFPKLCGEED.Clear();
		OnCenter = null;
	}

	protected override void OnDisable()
	{
		CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
		if ((bool)m_HorizontalScrollbar)
		{
			m_HorizontalScrollbar.onValueChanged.RemoveListener(NBMBGLMEKHB);
		}
		if ((bool)m_VerticalScrollbar)
		{
			m_VerticalScrollbar.onValueChanged.RemoveListener(PINMEOCFEKF);
		}
		ELMDOAJLKMH = false;
		NCFJIGJHLDC = false;
		IPLGLAOPMAI = false;
		ADGNANBPDHN.Clear();
		JGHEBEKKDKP = Vector2.zero;
		LayoutRebuilder.MarkLayoutForRebuild(AJCPPGBMDJO);
		base.OnDisable();
	}

	protected void KIPEKCGDNHB()
	{
		AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
		DDFIGBKNDLA = FBEPBOAODPF();
		if (m_Content == null)
		{
			return;
		}
		Vector3 HHFIJDBABGB = DDFIGBKNDLA.size;
		Vector3 EGCELMKPGOP = DDFIGBKNDLA.center;
		Vector2 EFEPPLGIHHE = m_Content.pivot;
		IBJGCBFIPII(ref AJNNIFCNAKP, ref EFEPPLGIHHE, ref HHFIJDBABGB, ref EGCELMKPGOP);
		DDFIGBKNDLA.size = HHFIJDBABGB;
		DDFIGBKNDLA.center = EGCELMKPGOP;
		if (JOCEPIEBLOI != BLLCHLBLGEA.Clamped)
		{
			return;
		}
		Vector2 zero = Vector2.zero;
		if (AJNNIFCNAKP.max.x > DDFIGBKNDLA.max.x)
		{
			zero.x = Math.Min(AJNNIFCNAKP.min.x - DDFIGBKNDLA.min.x, AJNNIFCNAKP.max.x - DDFIGBKNDLA.max.x);
		}
		else if (AJNNIFCNAKP.min.x < DDFIGBKNDLA.min.x)
		{
			zero.x = Math.Max(AJNNIFCNAKP.min.x - DDFIGBKNDLA.min.x, AJNNIFCNAKP.max.x - DDFIGBKNDLA.max.x);
		}
		if (AJNNIFCNAKP.min.y < DDFIGBKNDLA.min.y)
		{
			zero.y = Math.Max(AJNNIFCNAKP.min.y - DDFIGBKNDLA.min.y, AJNNIFCNAKP.max.y - DDFIGBKNDLA.max.y);
		}
		else if (AJNNIFCNAKP.max.y > DDFIGBKNDLA.max.y)
		{
			zero.y = Math.Min(AJNNIFCNAKP.min.y - DDFIGBKNDLA.min.y, AJNNIFCNAKP.max.y - DDFIGBKNDLA.max.y);
		}
		if (zero.sqrMagnitude > float.Epsilon)
		{
			EGCELMKPGOP = m_Content.anchoredPosition + zero;
			if (!m_Horizontal)
			{
				EGCELMKPGOP.x = m_Content.anchoredPosition.x;
			}
			if (!m_Vertical)
			{
				EGCELMKPGOP.y = m_Content.anchoredPosition.y;
			}
			IBJGCBFIPII(ref AJNNIFCNAKP, ref EFEPPLGIHHE, ref HHFIJDBABGB, ref EGCELMKPGOP);
		}
	}

	private void JAANFBFOPOM(Vector2 MKEMAJFGGCH)
	{
		if ((bool)m_HorizontalScrollbar)
		{
			if (DDFIGBKNDLA.size.x > 0f)
			{
				m_HorizontalScrollbar.size = Mathf.Clamp01((AJNNIFCNAKP.size.x - Mathf.Abs(MKEMAJFGGCH.x)) / DDFIGBKNDLA.size.x);
			}
			else
			{
				m_HorizontalScrollbar.size = 1f;
			}
			m_HorizontalScrollbar.value = PMJBFFBCHJI;
		}
		if ((bool)m_VerticalScrollbar)
		{
			if (DDFIGBKNDLA.size.y > 0f)
			{
				m_VerticalScrollbar.size = Mathf.Clamp01((AJNNIFCNAKP.size.y - Mathf.Abs(MKEMAJFGGCH.y)) / DDFIGBKNDLA.size.y);
			}
			else
			{
				m_VerticalScrollbar.size = 1f;
			}
			m_VerticalScrollbar.value = ABIEAFHLELM;
		}
	}

	protected virtual void LKHFPFKDMME(Vector2 OPADFCOKLIM)
	{
		if (!m_Horizontal)
		{
			OPADFCOKLIM.x = m_Content.anchoredPosition.x;
		}
		if (!m_Vertical)
		{
			OPADFCOKLIM.y = m_Content.anchoredPosition.y;
		}
		if (OPADFCOKLIM != m_Content.anchoredPosition)
		{
			m_Content.anchoredPosition = OPADFCOKLIM;
			KIPEKCGDNHB();
		}
	}

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return m_Content != null;
		}
		return false;
	}

	private void LOGBHKAIHHN()
	{
		Transform transform = base.transform;
		BHFLMBFNDGC = ((m_HorizontalScrollbar == null) ? null : (m_HorizontalScrollbar.transform as RectTransform));
		NPKPCLHEADA = ((m_VerticalScrollbar == null) ? null : (m_VerticalScrollbar.transform as RectTransform));
		bool flag = JGDDFJNGHGF.parent == transform;
		bool flag2 = !BHFLMBFNDGC || BHFLMBFNDGC.parent == transform;
		bool flag3 = !NPKPCLHEADA || NPKPCLHEADA.parent == transform;
		bool flag4 = flag & flag2 & flag3;
		JPOEBPKMPAD = flag4 && (bool)BHFLMBFNDGC && HIKFMKLAJLH == BHHKJIJOAPN.AutoHideAndExpandViewport;
		JFAOFCCOAID = flag4 && (bool)NPKPCLHEADA && KDBEOAKOGEO == BHHKJIJOAPN.AutoHideAndExpandViewport;
		AONLPHIEBBF = ((BHFLMBFNDGC == null) ? 0f : BHFLMBFNDGC.rect.height);
		DIIKGJGCFBO = ((NPKPCLHEADA == null) ? 0f : NPKPCLHEADA.rect.width);
	}

	public virtual void JDMHGECDCBO()
	{
		JGHEBEKKDKP = Vector2.zero;
	}

	public virtual void GraphicUpdateComplete()
	{
	}

	public virtual void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left && IsActive())
		{
			KIPEKCGDNHB();
			GEEGPLAEHNO = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(JGDDFJNGHGF, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out GEEGPLAEHNO);
			DEMHNEPGPOO = m_Content.anchoredPosition;
			ELMDOAJLKMH = true;
		}
	}

	private float JHFNLIPJIBP(float BLDENLPOKIM, bool COJINCJCGBD = false)
	{
		int index = 0;
		float result = 0f;
		float num = float.PositiveInfinity;
		for (int i = 0; i < MGFPKLCGEED.Count; i++)
		{
			float num2 = MGFPKLCGEED.get_Item(i);
			float num3 = Mathf.Abs(num2 - BLDENLPOKIM);
			if (num3 < num)
			{
				num = num3;
				result = num2;
				index = i;
			}
		}
		if (COJINCJCGBD)
		{
			GameObject obj = m_Content.GetChild(index).gameObject;
			OnCenter?.Invoke(obj);
		}
		return result;
	}

	public virtual void Rebuild(CanvasUpdate DHCOOKIDKMA)
	{
		if (DHCOOKIDKMA == CanvasUpdate.Prelayout)
		{
			LOGBHKAIHHN();
		}
		if (DHCOOKIDKMA == CanvasUpdate.PostLayout)
		{
			KIPEKCGDNHB();
			JAANFBFOPOM(Vector2.zero);
			OOAHPGPFBOH();
			IPLGLAOPMAI = true;
		}
	}

	private static void OKDKBGHGAJC(bool AFLABHLIACI, bool GDOHLGPPCMI, BHHKJIJOAPN BGBNFLAKOML, Scrollbar FKIDJBFJOLN)
	{
		if (!FKIDJBFJOLN)
		{
			return;
		}
		if (BGBNFLAKOML == BHHKJIJOAPN.Permanent)
		{
			if (FKIDJBFJOLN.gameObject.activeSelf != GDOHLGPPCMI)
			{
				FKIDJBFJOLN.gameObject.SetActive(GDOHLGPPCMI);
			}
		}
		else if (FKIDJBFJOLN.gameObject.activeSelf != AFLABHLIACI)
		{
			FKIDJBFJOLN.gameObject.SetActive(AFLABHLIACI);
		}
	}

	public virtual void LayoutComplete()
	{
	}

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			ELMDOAJLKMH = false;
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		EFNKABBDJLN();
	}

	public virtual void CalculateLayoutInputHorizontal()
	{
	}

	public GameObject OCIDLLOJCDO()
	{
		int num = 0;
		float num2 = float.PositiveInfinity;
		float num3 = (EBIJOMFBNKF ? m_Content.localPosition.x : m_Content.localPosition.y);
		for (int i = 0; i < MGFPKLCGEED.Count; i++)
		{
			float num4 = MGFPKLCGEED.get_Item(i);
			float num5 = Mathf.Abs(num4 - num3);
			if (num5 < num2)
			{
				num2 = num5;
				num = i;
			}
		}
		if (num < FCMKJABEDAA.childCount)
		{
			return FCMKJABEDAA.GetChild(num).gameObject;
		}
		return null;
	}

	private static float CIDBEGAMMHN(float MHNPCGIBMCO, float IMPFALOPJFF)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between I4 and Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ < -1)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_0004: Stack underflow*/;
			/*Error near IL_0004: stloc 0 (out-of-bounds)*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((short)/*Error near IL_0009: Stack underflow*/) == (int)/*Error near IL_0009: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ < /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: stloc 0 (out-of-bounds)*/;
		if (/*Error near IL_0016: Stack underflow*/ << (int)/*Error near IL_0016: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_001c: Stack underflow*/;
			/*Error near IL_001c: stloc 0 (out-of-bounds)*/;
		}
		if ((int)/*Error near IL_0022: Stack underflow*/ <= (int)(ulong)(double)/*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ == /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0028: Stack underflow*/ < /*Error near IL_0028: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0028: Read out of bounds.*/;
	}

	private Vector2 HMHGCBPAIPA(Vector2 LNMBPJHDCHD)
	{
		return FMLOJCMOCEF(ref AJNNIFCNAKP, ref DDFIGBKNDLA, m_Horizontal, m_Vertical, m_MovementType, ref LNMBPJHDCHD);
	}

	private void PFPDGFHPGEP()
	{
		OKDKBGHGAJC(NDIPMPMGGKN, m_Vertical, m_VerticalScrollbarVisibility, m_VerticalScrollbar);
		OKDKBGHGAJC(MMCDLEKHKHF, m_Horizontal, m_HorizontalScrollbarVisibility, m_HorizontalScrollbar);
	}

	public void FPDCOEECBLH()
	{
		NFOKDICBLEG = true;
	}

	public virtual void CalculateLayoutInputVertical()
	{
	}

	protected virtual void MBMEPFIPIHD(float IMBDBDFDNLH, int AINAKKLMPEA)
	{
		KPEIBHIBNNN();
		KIPEKCGDNHB();
		float num = DDFIGBKNDLA.size.get_Item(AINAKKLMPEA) - AJNNIFCNAKP.size.get_Item(AINAKKLMPEA);
		float num2 = AJNNIFCNAKP.min.get_Item(AINAKKLMPEA) - IMBDBDFDNLH * num;
		float num3 = m_Content.localPosition.get_Item(AINAKKLMPEA) + num2 - DDFIGBKNDLA.min.get_Item(AINAKKLMPEA);
		Vector3 localPosition = m_Content.localPosition;
		if (Mathf.Abs(localPosition.get_Item(AINAKKLMPEA) - num3) > 0.01f)
		{
			localPosition.set_Item(AINAKKLMPEA, num3);
			m_Content.localPosition = localPosition;
			JGHEBEKKDKP.set_Item(AINAKKLMPEA, 0f);
			KIPEKCGDNHB();
		}
	}

	private Bounds FBEPBOAODPF()
	{
		if (m_Content == null)
		{
			return default;
		}
		m_Content.GetWorldCorners(JKBEIHODHAK);
		Matrix4x4 KGOGIGKJELJ = JGDDFJNGHGF.worldToLocalMatrix;
		return IELLDAADIKP(JKBEIHODHAK, ref KGOGIGKJELJ);
	}

	protected void OOAHPGPFBOH()
	{
		if (m_Content == null)
		{
			GOELJKBCBAC = Vector2.zero;
		}
		else
		{
			GOELJKBCBAC = m_Content.anchoredPosition;
		}
		GCEJOBPEBFO = AJNNIFCNAKP;
		EKAJECPAIBA = DDFIGBKNDLA;
	}

	public virtual void OnScroll(PointerEventData DMLAAAJAFLL)
	{
	}

	protected void EFNKABBDJLN()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(AJCPPGBMDJO);
		}
	}

	protected virtual void LateUpdate()
	{
		if (!m_Content)
		{
			return;
		}
		POKNHBEOPAJ();
		KPEIBHIBNNN();
		KIPEKCGDNHB();
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Vector2 vector = HMHGCBPAIPA(Vector2.zero);
		if (!ELMDOAJLKMH && (vector != Vector2.zero || JGHEBEKKDKP != Vector2.zero))
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			for (int i = 0; i < 2; i++)
			{
				if (m_MovementType == BLLCHLBLGEA.Elastic && vector.get_Item(i) != 0f)
				{
					float currentVelocity = JGHEBEKKDKP.get_Item(i);
					float num = m_Elasticity;
					if (NCFJIGJHLDC)
					{
						num *= 3f;
					}
					anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + vector.get_Item(i), ref currentVelocity, num, float.PositiveInfinity, unscaledDeltaTime));
					if (Mathf.Abs(currentVelocity) < 1f)
					{
						if ((EBIJOMFBNKF && i == 0) || (!EBIJOMFBNKF && i == 1))
						{
							JHFNLIPJIBP(m_Content.anchoredPosition.get_Item(i), COJINCJCGBD: true);
						}
						currentVelocity = 0f;
					}
					JGHEBEKKDKP.set_Item(i, currentVelocity);
				}
				else if (m_Inertia)
				{
					if ((!EBIJOMFBNKF || i != 0) && (EBIJOMFBNKF || i != 1))
					{
						continue;
					}
					OLHIPMDJAPN = true;
					JGHEBEKKDKP.get_Item(i) *= Mathf.Pow(m_DecelerationRate, unscaledDeltaTime);
					if (Mathf.Abs(JGHEBEKKDKP.get_Item(i)) < 40f)
					{
						NMAAMJGGICB = JHFNLIPJIBP(EBIJOMFBNKF ? m_Content.localPosition.x : m_Content.localPosition.y);
						float t = Mathf.Sqrt(Mathf.Abs(anchoredPosition.get_Item(i) - NMAAMJGGICB)) / centerSpeed;
						float num2 = Mathf.Lerp(anchoredPosition.get_Item(i), NMAAMJGGICB, t);
						if (Mathf.Abs(num2 - NMAAMJGGICB) <= 5f)
						{
							JGHEBEKKDKP.set_Item(i, 0f);
							anchoredPosition.set_Item(i, NMAAMJGGICB);
							JHFNLIPJIBP(NMAAMJGGICB, COJINCJCGBD: true);
							OLHIPMDJAPN = false;
						}
						else
						{
							anchoredPosition.set_Item(i, num2);
						}
					}
					else
					{
						anchoredPosition.get_Item(i) += JGHEBEKKDKP.get_Item(i) * unscaledDeltaTime;
					}
				}
				else
				{
					JGHEBEKKDKP.set_Item(i, 0f);
				}
			}
			if (m_MovementType == BLLCHLBLGEA.Clamped)
			{
				vector = HMHGCBPAIPA(anchoredPosition - m_Content.anchoredPosition);
				anchoredPosition += vector;
			}
			LKHFPFKDMME(anchoredPosition);
		}
		if (ELMDOAJLKMH && m_Inertia)
		{
			Vector3 b = (m_Content.anchoredPosition - GOELJKBCBAC) / unscaledDeltaTime;
			JGHEBEKKDKP = Vector3.Lerp(JGHEBEKKDKP, b, unscaledDeltaTime * 10f);
		}
		if (AJNNIFCNAKP != GCEJOBPEBFO || DDFIGBKNDLA != EKAJECPAIBA || m_Content.anchoredPosition != GOELJKBCBAC)
		{
			JAANFBFOPOM(vector);
			UISystemProfilerApi.AddMarker("ScrollRect.value", this);
			m_OnValueChanged.Invoke(JCNCMIHNCOF);
			OOAHPGPFBOH();
		}
		PFPDGFHPGEP();
		NCFJIGJHLDC = false;
	}

	private void PINMEOCFEKF(float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	public void IABIILBFNNG(Action<GameObject> AAEGIANKLIF = null, int JFDBEBMJNEE = 1)
	{
		if (m_Content == null)
		{
			return;
		}
		HorizontalOrVerticalLayoutGroup component = m_Content.GetComponent<HorizontalOrVerticalLayoutGroup>();
		Vector2 zero = Vector2.zero;
		if (component != null)
		{
			if (EBIJOMFBNKF)
			{
				float num = (float)component.padding.left + cellSize.x * 0.5f;
				MGFPKLCGEED.Add(num);
				for (int i = 0; i < m_Content.childCount - 1; i++)
				{
					num += cellSize.x + component.spacing;
					MGFPKLCGEED.Add(num);
				}
				zero.x = ((JFDBEBMJNEE >= MGFPKLCGEED.Count) ? MGFPKLCGEED.get_Item(MGFPKLCGEED.Count - 1) : MGFPKLCGEED.get_Item(JFDBEBMJNEE - 1));
			}
			else
			{
				float num2 = (float)component.padding.top + cellSize.y * 0.5f;
				MGFPKLCGEED.Add(num2);
				for (int j = 0; j < m_Content.childCount - 1; j++)
				{
					num2 += cellSize.y + component.spacing;
					MGFPKLCGEED.Add(num2);
				}
				zero.y = ((JFDBEBMJNEE >= MGFPKLCGEED.Count) ? MGFPKLCGEED.get_Item(MGFPKLCGEED.Count - 1) : MGFPKLCGEED.get_Item(JFDBEBMJNEE - 1));
			}
		}
		else
		{
			GridLayoutGroup component2 = m_Content.GetComponent<GridLayoutGroup>();
			if (component2 != null)
			{
				if (EBIJOMFBNKF)
				{
					float num3 = GetComponent<RectTransform>().rect.width * 0.5f - cellSize.x * 0.5f;
					for (int k = 0; k < m_Content.childCount - 1; k++)
					{
						num3 += cellSize.x + component2.spacing.x;
						MGFPKLCGEED.Add(num3);
					}
					zero.x = ((JFDBEBMJNEE >= MGFPKLCGEED.Count) ? MGFPKLCGEED.get_Item(MGFPKLCGEED.Count - 1) : MGFPKLCGEED.get_Item(JFDBEBMJNEE - 1));
				}
				else
				{
					float num4 = GetComponent<RectTransform>().rect.height * 0.5f - cellSize.y * 0.5f;
					for (int l = 0; l < m_Content.childCount - 1; l++)
					{
						num4 += cellSize.y + component2.spacing.y;
						MGFPKLCGEED.Add(num4);
					}
					zero.y = ((JFDBEBMJNEE >= MGFPKLCGEED.Count) ? MGFPKLCGEED.get_Item(MGFPKLCGEED.Count - 1) : MGFPKLCGEED.get_Item(JFDBEBMJNEE - 1));
				}
			}
		}
		if (AAEGIANKLIF != null)
		{
			OnCenter = AAEGIANKLIF;
		}
		LKHFPFKDMME(zero);
	}

	private void NBMBGLMEKHB(float IMBDBDFDNLH)
	{
		//IL_0007: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0009: Stack underflow*/ >= 7.912209E-05f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void SetLayoutHorizontal()
	{
		ADGNANBPDHN.Clear();
		if (JPOEBPKMPAD || JFAOFCCOAID)
		{
			ADGNANBPDHN.Add(this, JGDDFJNGHGF, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta);
			JGDDFJNGHGF.anchorMin = Vector2.zero;
			JGDDFJNGHGF.anchorMax = Vector2.one;
			JGDDFJNGHGF.sizeDelta = Vector2.zero;
			JGDDFJNGHGF.anchoredPosition = Vector2.zero;
			LayoutRebuilder.ForceRebuildLayoutImmediate(FCMKJABEDAA);
			AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
			DDFIGBKNDLA = FBEPBOAODPF();
		}
		if (JFAOFCCOAID && NDIPMPMGGKN)
		{
			JGDDFJNGHGF.sizeDelta = new Vector2(0f - (DIIKGJGCFBO + m_VerticalScrollbarSpacing), JGDDFJNGHGF.sizeDelta.y);
			LayoutRebuilder.ForceRebuildLayoutImmediate(FCMKJABEDAA);
			AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
			DDFIGBKNDLA = FBEPBOAODPF();
		}
		if (JPOEBPKMPAD && MMCDLEKHKHF)
		{
			JGDDFJNGHGF.sizeDelta = new Vector2(JGDDFJNGHGF.sizeDelta.x, 0f - (AONLPHIEBBF + m_HorizontalScrollbarSpacing));
			AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
			DDFIGBKNDLA = FBEPBOAODPF();
		}
		if (JFAOFCCOAID && NDIPMPMGGKN && JGDDFJNGHGF.sizeDelta.x == 0f && JGDDFJNGHGF.sizeDelta.y < 0f)
		{
			JGDDFJNGHGF.sizeDelta = new Vector2(0f - (DIIKGJGCFBO + m_VerticalScrollbarSpacing), JGDDFJNGHGF.sizeDelta.y);
		}
	}

	internal static Bounds IELLDAADIKP(Vector3[] OAFJKNEONNM, ref Matrix4x4 KGOGIGKJELJ)
	{
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = KGOGIGKJELJ.MultiplyPoint3x4(OAFJKNEONNM[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	public virtual void OnInitializePotentialDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left && !OLHIPMDJAPN)
		{
			JGHEBEKKDKP = Vector2.zero;
		}
	}

	protected ChildCenterScrollRect()
	{
	}

	protected void CDNOMHIGDKF()
	{
		if (IsActive())
		{
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			LayoutRebuilder.MarkLayoutForRebuild(AJCPPGBMDJO);
			DEALIMCCJBL = null;
		}
	}

	private void POKNHBEOPAJ()
	{
		if (!NFOKDICBLEG)
		{
			return;
		}
		float num = 0f - ACIBCKBEFJB.AEJJFEKGPAA(scrollActionGroup, m_Vertical);
		ELMDOAJLKMH = Mathf.Abs(num) > 0.05f;
		if (!ELMDOAJLKMH)
		{
			return;
		}
		DEMHNEPGPOO = m_Content.anchoredPosition;
		KIPEKCGDNHB();
		Vector2 vector = default;
		vector = ((!m_Vertical) ? new Vector2(num, 0f) : new Vector2(0f, num));
		Vector2 vector2 = DEMHNEPGPOO + vector * GamepadScrollSpeed;
		Vector2 vector3 = HMHGCBPAIPA(vector2 - m_Content.anchoredPosition);
		vector2 += vector3;
		if (m_MovementType == BLLCHLBLGEA.Elastic)
		{
			if (vector3.x != 0f)
			{
				vector2.x -= CIDBEGAMMHN(vector3.x, AJNNIFCNAKP.size.x);
			}
			if (vector3.y != 0f)
			{
				vector2.y -= CIDBEGAMMHN(vector3.y, AJNNIFCNAKP.size.y);
			}
		}
		LKHFPFKDMME(vector2);
	}

	internal static Vector2 FMLOJCMOCEF(ref Bounds BKNBFELGHNJ, ref Bounds MLGLGFODBGK, bool EBIJOMFBNKF, bool LOAIICGOGCJ, BLLCHLBLGEA JOCEPIEBLOI, ref Vector2 LNMBPJHDCHD)
	{
		Vector2 zero = Vector2.zero;
		if (JOCEPIEBLOI == BLLCHLBLGEA.Unrestricted)
		{
			return zero;
		}
		Vector2 vector = MLGLGFODBGK.min;
		Vector2 vector2 = MLGLGFODBGK.max;
		if (EBIJOMFBNKF)
		{
			vector.x += LNMBPJHDCHD.x;
			vector2.x += LNMBPJHDCHD.x;
			float num = BKNBFELGHNJ.max.x - vector2.x;
			float num2 = BKNBFELGHNJ.min.x - vector.x;
			if (num2 < -0.1f)
			{
				zero.x = num2;
			}
			else if (num > 0.1f)
			{
				zero.x = num;
			}
		}
		if (LOAIICGOGCJ)
		{
			vector.y += LNMBPJHDCHD.y;
			vector2.y += LNMBPJHDCHD.y;
			float num3 = BKNBFELGHNJ.max.y - vector2.y;
			float num4 = BKNBFELGHNJ.min.y - vector.y;
			if (num3 > 0.1f)
			{
				zero.y = num3;
			}
			else if (num4 < -0.1f)
			{
				zero.y = num4;
			}
		}
		return zero;
	}
}
