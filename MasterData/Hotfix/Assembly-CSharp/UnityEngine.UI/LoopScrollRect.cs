using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[DisallowMultipleComponent]
public abstract class LoopScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
{
	public enum LOKJKKPCANN
	{
		Unrestricted,
		Elastic,
		Clamped
	}

	public enum ABIDEEBMJEB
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

	[CompilerGenerated]
	private sealed class EDLHCDHLAJM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoopScrollRect _003C_003E4__this;

		public int index;

		public float speed;

		private bool _003CisScrolling_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ * (short)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= checked(/*Error near IL_0004: Stack underflow*/ * (short)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EDLHCDHLAJM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			LoopScrollRect loopScrollRect = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				if (!loopScrollRect.ELMDOAJLKMH)
				{
					float num2 = 0f;
					if (index < loopScrollRect.FPFJFPBKEMG)
					{
						num2 = (0f - Time.deltaTime) * speed;
					}
					else if (index >= loopScrollRect.NCKGIHBNEAN)
					{
						num2 = Time.deltaTime * speed;
					}
					else
					{
						loopScrollRect.AJNNIFCNAKP = new Bounds(loopScrollRect.JGDDFJNGHGF.rect.center, loopScrollRect.JGDDFJNGHGF.rect.size);
						Bounds bounds = loopScrollRect.BDKIEEHNHGH(index);
						float num3 = 0f;
						if (loopScrollRect.JAPJDGJCPNM == -1)
						{
							num3 = (loopScrollRect.reverseDirection ? (loopScrollRect.AJNNIFCNAKP.min.y - bounds.min.y) : (loopScrollRect.AJNNIFCNAKP.max.y - bounds.max.y));
						}
						else if (loopScrollRect.JAPJDGJCPNM == 1)
						{
							num3 = (loopScrollRect.reverseDirection ? (bounds.max.x - loopScrollRect.AJNNIFCNAKP.max.x) : (bounds.min.x - loopScrollRect.AJNNIFCNAKP.min.x));
						}
						num3 -= (float)loopScrollRect.NOJDGLMNGDB;
						if (loopScrollRect.totalCount >= 0)
						{
							if (num3 > 0f && loopScrollRect.NCKGIHBNEAN == loopScrollRect.totalCount && !loopScrollRect.reverseDirection)
							{
								bounds = loopScrollRect.BDKIEEHNHGH(loopScrollRect.totalCount - 1);
								if ((loopScrollRect.JAPJDGJCPNM == -1 && bounds.min.y > loopScrollRect.AJNNIFCNAKP.min.y) || (loopScrollRect.JAPJDGJCPNM == 1 && bounds.max.x < loopScrollRect.AJNNIFCNAKP.max.x))
								{
									_003CisScrolling_003E5__2 = false;
									goto IL_0339;
								}
							}
							else if (num3 < 0f && loopScrollRect.FPFJFPBKEMG == 0 && loopScrollRect.reverseDirection)
							{
								bounds = loopScrollRect.BDKIEEHNHGH(0);
								if ((loopScrollRect.JAPJDGJCPNM == -1 && bounds.max.y < loopScrollRect.AJNNIFCNAKP.max.y) || (loopScrollRect.JAPJDGJCPNM == 1 && bounds.min.x > loopScrollRect.AJNNIFCNAKP.min.x))
								{
									_003CisScrolling_003E5__2 = false;
									goto IL_0339;
								}
							}
						}
						float num4 = Time.deltaTime * speed;
						if (Mathf.Abs(num3) < num4)
						{
							_003CisScrolling_003E5__2 = false;
							num2 = num3;
						}
						else
						{
							num2 = Mathf.Sign(num3) * num4;
						}
					}
					if (num2 != 0f)
					{
						Vector2 vector = loopScrollRect.OEDODBGHECJ(num2);
						loopScrollRect.FCMKJABEDAA.anchoredPosition += vector;
						loopScrollRect.GOELJKBCBAC += vector;
						loopScrollRect.DEMHNEPGPOO += vector;
					}
				}
			}
			else
			{
				_003C_003E1__state = -1;
				loopScrollRect.IDPHMOOABBF = true;
				_003CisScrolling_003E5__2 = true;
			}
			if (_003CisScrolling_003E5__2)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0339;
			IL_0339:
			loopScrollRect.JDMHGECDCBO();
			loopScrollRect.OOAHPGPFBOH();
			loopScrollRect.IDPHMOOABBF = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[Tooltip("item prefab source")]
	public GameObject itemTemplate;

	protected int JPODLFPNJHD;

	[NonSerialized]
	[HideInInspector]
	public HEMOFEBKPBA itemUpdateCallback;

	[NonSerialized]
	[HideInInspector]
	public HEMOFEBKPBA itemRecycleCallback;

	[Tooltip("Total count, negative means INFINITE mode")]
	public int totalCount;

	[Tooltip("Reverse direction for dragging")]
	public bool reverseDirection;

	[Tooltip("Rubber scale for outside")]
	public float rubberScale = 1f;

	protected float FFJNBOFAEKN;

	protected int FPFJFPBKEMG;

	protected int NCKGIHBNEAN;

	protected int JAPJDGJCPNM;

	private float NAJFCHGAOGI = -1f;

	protected GridLayoutGroup PAAKPCJAKFA;

	private int JGMIBBMFDKC = -1;

	private int OBKBBEPMNFN;

	[SerializeField]
	private RectTransform m_Content;

	[SerializeField]
	private bool m_Horizontal = true;

	[SerializeField]
	private bool m_Vertical = true;

	[SerializeField]
	private LOKJKKPCANN m_MovementType = LOKJKKPCANN.Elastic;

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
	private ABIDEEBMJEB m_HorizontalScrollbarVisibility;

	[SerializeField]
	private ABIDEEBMJEB m_VerticalScrollbarVisibility;

	[SerializeField]
	private float m_HorizontalScrollbarSpacing;

	[SerializeField]
	private float m_VerticalScrollbarSpacing;

	[SerializeField]
	private bool m_IsVerticalScrollbarRect = true;

	[SerializeField]
	private ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

	private Vector2 GEEGPLAEHNO = Vector2.zero;

	private Vector2 DEMHNEPGPOO = Vector2.zero;

	private RectTransform DEALIMCCJBL;

	private Bounds DDFIGBKNDLA;

	private Bounds AJNNIFCNAKP;

	private Vector2 JGHEBEKKDKP;

	private bool ELMDOAJLKMH;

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

	protected GameObject HEOMKIIOCPG;

	private bool IDPHMOOABBF;

	[CompilerGenerated]
	private float BBKOLCLKCHJ__BackingField;

	private readonly Vector3[] JKBEIHODHAK = new Vector3[4];

	protected float AHBIGIMIJEA
	{
		get
		{
			if (NAJFCHGAOGI >= 0f)
			{
				return NAJFCHGAOGI;
			}
			NAJFCHGAOGI = 0f;
			if (FCMKJABEDAA != null)
			{
				HorizontalOrVerticalLayoutGroup component = FCMKJABEDAA.GetComponent<HorizontalOrVerticalLayoutGroup>();
				if (component != null)
				{
					NAJFCHGAOGI = component.spacing;
				}
				PAAKPCJAKFA = FCMKJABEDAA.GetComponent<GridLayoutGroup>();
				if (PAAKPCJAKFA != null)
				{
					NAJFCHGAOGI = Mathf.Abs(CKIPGMNGDMH(PAAKPCJAKFA.spacing));
				}
			}
			return NAJFCHGAOGI;
		}
	}

	protected int NOJDGLMNGDB
	{
		get
		{
			if (JGMIBBMFDKC >= 0)
			{
				return JGMIBBMFDKC;
			}
			JGMIBBMFDKC = 0;
			if (FCMKJABEDAA != null)
			{
				LayoutGroup component = FCMKJABEDAA.GetComponent<LayoutGroup>();
				if (component != null)
				{
					JGMIBBMFDKC = (EBIJOMFBNKF ? component.padding.left : component.padding.top);
				}
			}
			return JGMIBBMFDKC;
		}
	}

	protected int MOGPHHCBNAH
	{
		get
		{
			if (OBKBBEPMNFN > 0)
			{
				return OBKBBEPMNFN;
			}
			OBKBBEPMNFN = 1;
			if (FCMKJABEDAA != null)
			{
				GridLayoutGroup component = FCMKJABEDAA.GetComponent<GridLayoutGroup>();
				if (component != null)
				{
					_ = component.constraint;
					OBKBBEPMNFN = component.constraintCount;
				}
			}
			return OBKBBEPMNFN;
		}
	}

	public int IJILLDPLFEN
	{
		get
		{
			return NCKGIHBNEAN;
		}
		set
		{
			NCKGIHBNEAN = value;
		}
	}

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

	public LOKJKKPCANN JOCEPIEBLOI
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

	public ABIDEEBMJEB HIKFMKLAJLH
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

	public ABIDEEBMJEB KDBEOAKOGEO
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
			if (totalCount > 0 && NCKGIHBNEAN > FPFJFPBKEMG)
			{
				float num = DDFIGBKNDLA.size.x / (float)(NCKGIHBNEAN - FPFJFPBKEMG);
				float num2 = num * (float)totalCount;
				float num3 = DDFIGBKNDLA.min.x - num * (float)FPFJFPBKEMG;
				if (num2 <= AJNNIFCNAKP.size.x)
				{
					return (AJNNIFCNAKP.min.x > num3) ? 1 : 0;
				}
				return (AJNNIFCNAKP.min.x - num3) / (num2 - AJNNIFCNAKP.size.x);
			}
			return 0.5f;
		}
		set
		{
			//IL_0007: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0009: Stack underflow*/ >= 0.0009348708f)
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
			if (totalCount > 0 && NCKGIHBNEAN > FPFJFPBKEMG)
			{
				float num = DDFIGBKNDLA.size.y / (float)(NCKGIHBNEAN - FPFJFPBKEMG);
				float num2 = num * (float)totalCount;
				float num3 = DDFIGBKNDLA.max.y + num * (float)FPFJFPBKEMG;
				if (num2 <= AJNNIFCNAKP.size.y)
				{
					return (num3 > AJNNIFCNAKP.max.y) ? 1 : 0;
				}
				return (num3 - AJNNIFCNAKP.max.y) / (num2 - AJNNIFCNAKP.size.y);
			}
			return 0.5f;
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

	public virtual float IIONLLLKMPF
	{
		[CompilerGenerated]
		get
		{
			return BBKOLCLKCHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBKOLCLKCHJ__BackingField = value;
		}
	}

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

	private void OOAHPGPFBOH()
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

	private void PFPDGFHPGEP()
	{
		if ((bool)m_VerticalScrollbar && m_VerticalScrollbarVisibility != ABIDEEBMJEB.Permanent && m_VerticalScrollbar.gameObject.activeSelf != NDIPMPMGGKN)
		{
			m_VerticalScrollbar.gameObject.SetActive(NDIPMPMGGKN);
		}
		if ((bool)m_HorizontalScrollbar && m_HorizontalScrollbarVisibility != ABIDEEBMJEB.Permanent && m_HorizontalScrollbar.gameObject.activeSelf != MMCDLEKHKHF)
		{
			m_HorizontalScrollbar.gameObject.SetActive(MMCDLEKHKHF);
		}
	}

	protected void LPGHBBNLIFA()
	{
		if (!HEOMKIIOCPG)
		{
			GameObject gameObject = new GameObject("root_cache");
			gameObject.transform.SetParent(FCMKJABEDAA.parent, worldPositionStays: false);
			gameObject.SetActive(value: false);
			HEOMKIIOCPG = gameObject;
			itemTemplate.SetActive(value: false);
		}
	}

	private Bounds FBEPBOAODPF()
	{
		if (m_Content == null)
		{
			return default;
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = JGDDFJNGHGF.worldToLocalMatrix;
		m_Content.GetWorldCorners(JKBEIHODHAK);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(JKBEIHODHAK[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	public virtual void CalculateLayoutInputHorizontal()
	{
	}

	private void PINMEOCFEKF(float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	protected abstract float CKIPGMNGDMH(Vector2 KABIAPCDDHC);

	public virtual void GraphicUpdateComplete()
	{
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
		IPLGLAOPMAI = false;
		ADGNANBPDHN.Clear();
		JGHEBEKKDKP = Vector2.zero;
		LayoutRebuilder.MarkLayoutForRebuild(AJCPPGBMDJO);
		base.OnDisable();
	}

	protected float OINOJINNADE()
	{
		if (totalCount >= 0 && FPFJFPBKEMG - MOGPHHCBNAH < 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < MOGPHHCBNAH; i++)
		{
			FPFJFPBKEMG--;
			RectTransform rectTransform = KBLHBKHOJIJ(FPFJFPBKEMG);
			rectTransform.SetAsFirstSibling();
			num = Mathf.Max(PGCMAAPABCK(rectTransform), num);
		}
		FFJNBOFAEKN = Mathf.Max(FFJNBOFAEKN, num * 1.5f);
		if (!reverseDirection)
		{
			Vector2 vector = OEDODBGHECJ(num);
			FCMKJABEDAA.anchoredPosition += vector;
			GOELJKBCBAC += vector;
			DEMHNEPGPOO += vector;
		}
		return num;
	}

	protected float OGEBCIBKCPE()
	{
		if (((ELMDOAJLKMH || JGHEBEKKDKP != Vector2.zero) && totalCount >= 0 && FPFJFPBKEMG < MOGPHHCBNAH) || FCMKJABEDAA.childCount == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < MOGPHHCBNAH; i++)
		{
			RectTransform rectTransform = FCMKJABEDAA.GetChild(FCMKJABEDAA.childCount - 1) as RectTransform;
			num = Mathf.Max(PGCMAAPABCK(rectTransform), num);
			IEJNHIHECKI(rectTransform);
			NCKGIHBNEAN--;
			if (NCKGIHBNEAN % MOGPHHCBNAH == 0 || FCMKJABEDAA.childCount == 0)
			{
				break;
			}
		}
		if (reverseDirection)
		{
			Vector2 vector = OEDODBGHECJ(num);
			FCMKJABEDAA.anchoredPosition += vector;
			GOELJKBCBAC += vector;
			DEMHNEPGPOO += vector;
		}
		return num;
	}

	private Bounds BDKIEEHNHGH(int JFDBEBMJNEE)
	{
		if (m_Content == null)
		{
			return default;
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = JGDDFJNGHGF.worldToLocalMatrix;
		int num = JFDBEBMJNEE - FPFJFPBKEMG;
		if (num < 0 || num >= m_Content.childCount)
		{
			return default;
		}
		RectTransform rectTransform = m_Content.GetChild(num) as RectTransform;
		if (rectTransform == null)
		{
			return default;
		}
		rectTransform.GetWorldCorners(JKBEIHODHAK);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(JKBEIHODHAK[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	public virtual void LayoutComplete()
	{
	}

	protected virtual void IEJNHIHECKI(Transform IEELGIJIDAL)
	{
		if (!HEOMKIIOCPG)
		{
			LPGHBBNLIFA();
		}
		IEELGIJIDAL.SetParent(HEOMKIIOCPG.transform, worldPositionStays: false);
		if (itemRecycleCallback != null)
		{
			itemRecycleCallback.NBEIDALGGAH(IEELGIJIDAL.gameObject);
		}
	}

	[IteratorStateMachine(typeof(EDLHCDHLAJM))]
	private IEnumerator HBPHKBLEKIH(int JFDBEBMJNEE, float GMLNMKJCLGK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EDLHCDHLAJM(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			speed = GMLNMKJCLGK
		};
	}

	protected float KILLGAICNCE()
	{
		if (((ELMDOAJLKMH || JGHEBEKKDKP != Vector2.zero) && totalCount >= 0 && NCKGIHBNEAN >= totalCount - 1) || FCMKJABEDAA.childCount == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < MOGPHHCBNAH; i++)
		{
			RectTransform rectTransform = FCMKJABEDAA.GetChild(0) as RectTransform;
			num = Mathf.Max(PGCMAAPABCK(rectTransform), num);
			IEJNHIHECKI(rectTransform);
			FPFJFPBKEMG++;
			if (FCMKJABEDAA.childCount == 0)
			{
				break;
			}
		}
		if (!reverseDirection)
		{
			Vector2 vector = OEDODBGHECJ(num);
			FCMKJABEDAA.anchoredPosition -= vector;
			GOELJKBCBAC -= vector;
			DEMHNEPGPOO -= vector;
		}
		return num;
	}

	protected virtual bool BLBEOKAFLGD(Bounds BKNBFELGHNJ, Bounds MLGLGFODBGK)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void EDNAIEOIKCK(int MKEMAJFGGCH = 0)
	{
		if (!Application.isPlaying || itemTemplate == null)
		{
			return;
		}
		if (!HEOMKIIOCPG)
		{
			LPGHBBNLIFA();
		}
		JDMHGECDCBO();
		FPFJFPBKEMG = (reverseDirection ? (totalCount - MKEMAJFGGCH) : MKEMAJFGGCH);
		NCKGIHBNEAN = FPFJFPBKEMG;
		if (totalCount < 0 || FPFJFPBKEMG % MOGPHHCBNAH != 0)
		{
		}
		while (FCMKJABEDAA.childCount > 0)
		{
			IEJNHIHECKI(FCMKJABEDAA.GetChild(0));
		}
		float num = 0f;
		float num2 = 0f;
		float num3;
		for (num = ((JAPJDGJCPNM != -1) ? JGDDFJNGHGF.rect.size.x : JGDDFJNGHGF.rect.size.y); num > num2; num2 += num3)
		{
			num3 = (reverseDirection ? OINOJINNADE() : LKDLIPCIBPO());
			if (num3 <= 0f)
			{
				break;
			}
		}
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		if (JAPJDGJCPNM == -1)
		{
			anchoredPosition.y = 0f;
		}
		else if (JAPJDGJCPNM == 1)
		{
			anchoredPosition.x = 0f;
		}
		m_Content.anchoredPosition = anchoredPosition;
	}

	private Vector2 HMHGCBPAIPA(Vector2 LNMBPJHDCHD)
	{
		Vector2 zero = Vector2.zero;
		if (m_MovementType == LOKJKKPCANN.Unrestricted)
		{
			return zero;
		}
		Vector2 vector = DDFIGBKNDLA.min;
		Vector2 vector2 = DDFIGBKNDLA.max;
		if (m_Horizontal)
		{
			vector.x += LNMBPJHDCHD.x;
			vector2.x += LNMBPJHDCHD.x;
			if (vector.x > AJNNIFCNAKP.min.x)
			{
				zero.x = AJNNIFCNAKP.min.x - vector.x;
			}
			else if (vector2.x < AJNNIFCNAKP.max.x)
			{
				zero.x = AJNNIFCNAKP.max.x - vector2.x;
			}
		}
		if (m_Vertical)
		{
			vector.y += LNMBPJHDCHD.y;
			vector2.y += LNMBPJHDCHD.y;
			if (vector2.y < AJNNIFCNAKP.max.y)
			{
				zero.y = AJNNIFCNAKP.max.y - vector2.y;
			}
			else if (vector.y > AJNNIFCNAKP.min.y)
			{
				zero.y = AJNNIFCNAKP.min.y - vector.y;
			}
		}
		return zero;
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
	}

	protected void EFNKABBDJLN()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(AJCPPGBMDJO);
		}
	}

	private void KPEIBHIBNNN()
	{
		if (!IPLGLAOPMAI && !CanvasUpdateRegistry.IsRebuildingLayout())
		{
			Canvas.ForceUpdateCanvases();
		}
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

	public void DHKHLPILPIE()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		FPFJFPBKEMG = 0;
		NCKGIHBNEAN = 0;
		totalCount = 0;
		if (!(FCMKJABEDAA == null))
		{
			while (FCMKJABEDAA.childCount > 0)
			{
				IEJNHIHECKI(FCMKJABEDAA.GetChild(0));
			}
		}
	}

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			ELMDOAJLKMH = false;
		}
	}

	public virtual void CalculateLayoutInputVertical()
	{
	}

	protected override void OnRectTransformDimensionsChange()
	{
		EFNKABBDJLN();
	}

	protected float LKDLIPCIBPO()
	{
		if (totalCount >= 0 && NCKGIHBNEAN >= totalCount)
		{
			return 0f;
		}
		float num = 0f;
		int num2 = MOGPHHCBNAH - FCMKJABEDAA.childCount % MOGPHHCBNAH;
		for (int i = 0; i < num2; i++)
		{
			RectTransform oIAPNLFMIFI = KBLHBKHOJIJ(NCKGIHBNEAN);
			num = Mathf.Max(PGCMAAPABCK(oIAPNLFMIFI), num);
			NCKGIHBNEAN++;
			if (totalCount >= 0 && NCKGIHBNEAN >= totalCount)
			{
				break;
			}
		}
		FFJNBOFAEKN = Mathf.Max(FFJNBOFAEKN, num * 1.5f);
		if (reverseDirection)
		{
			Vector2 vector = OEDODBGHECJ(num);
			FCMKJABEDAA.anchoredPosition -= vector;
			GOELJKBCBAC -= vector;
			DEMHNEPGPOO -= vector;
		}
		return num;
	}

	public void JIHHJKJNHKD()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		NCKGIHBNEAN = FPFJFPBKEMG;
		for (int i = 0; i < FCMKJABEDAA.childCount; i++)
		{
			if (NCKGIHBNEAN < totalCount)
			{
				GKHIABNLNHG(FCMKJABEDAA.GetChild(i), NCKGIHBNEAN);
				NCKGIHBNEAN++;
			}
			else
			{
				IEJNHIHECKI(FCMKJABEDAA.GetChild(i));
				i--;
			}
		}
	}

	protected override void Start()
	{
		LPGHBBNLIFA();
	}

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return m_Content != null;
		}
		return false;
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(JGDDFJNGHGF, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint))
		{
			return;
		}
		KIPEKCGDNHB();
		Vector2 vector = localPoint - GEEGPLAEHNO;
		Vector2 vector2 = DEMHNEPGPOO + vector;
		Vector2 vector3 = HMHGCBPAIPA(vector2 - m_Content.anchoredPosition);
		vector2 += vector3;
		if (m_MovementType == LOKJKKPCANN.Elastic)
		{
			if (vector3.x != 0f)
			{
				vector2.x -= CIDBEGAMMHN(vector3.x, AJNNIFCNAKP.size.x) * rubberScale;
			}
			if (vector3.y != 0f)
			{
				vector2.y -= CIDBEGAMMHN(vector3.y, AJNNIFCNAKP.size.y) * rubberScale;
			}
		}
		LKHFPFKDMME(vector2);
	}

	public void PEFPIKNIMCM()
	{
		OBKBBEPMNFN = 0;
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

	public virtual void OnInitializePotentialDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			JGHEBEKKDKP = Vector2.zero;
		}
	}

	public virtual void JDMHGECDCBO()
	{
		JGHEBEKKDKP = Vector2.zero;
	}

	protected LoopScrollRect()
	{
		IIONLLLKMPF = -1f;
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
		JPOEBPKMPAD = flag4 && (bool)BHFLMBFNDGC && HIKFMKLAJLH == ABIDEEBMJEB.AutoHideAndExpandViewport;
		JFAOFCCOAID = flag4 && (bool)NPKPCLHEADA && KDBEOAKOGEO == ABIDEEBMJEB.AutoHideAndExpandViewport;
		AONLPHIEBBF = ((BHFLMBFNDGC == null) ? 0f : BHFLMBFNDGC.rect.height);
		DIIKGJGCFBO = ((NPKPCLHEADA == null) ? 0f : NPKPCLHEADA.rect.width);
	}

	protected virtual void GKHIABNLNHG(Transform IEELGIJIDAL, int JFDBEBMJNEE)
	{
		if (itemUpdateCallback != null)
		{
			itemUpdateCallback.NBEIDALGGAH(IEELGIJIDAL.gameObject, JFDBEBMJNEE);
		}
	}

	private void MBMEPFIPIHD(float IMBDBDFDNLH, int AINAKKLMPEA)
	{
		if (totalCount > 0 && NCKGIHBNEAN > FPFJFPBKEMG)
		{
			KPEIBHIBNNN();
			KIPEKCGDNHB();
			Vector3 localPosition = m_Content.localPosition;
			float num = localPosition.get_Item(AINAKKLMPEA);
			switch (AINAKKLMPEA)
			{
			case 0:
			{
				float num5 = DDFIGBKNDLA.size.x / (float)(NCKGIHBNEAN - FPFJFPBKEMG);
				float num6 = num5 * (float)totalCount;
				float num7 = DDFIGBKNDLA.min.x - num5 * (float)FPFJFPBKEMG;
				num += AJNNIFCNAKP.min.x - IMBDBDFDNLH * (num6 - AJNNIFCNAKP.size.get_Item(AINAKKLMPEA)) - num7;
				break;
			}
			case 1:
			{
				float num2 = DDFIGBKNDLA.size.y / (float)(NCKGIHBNEAN - FPFJFPBKEMG);
				float num3 = num2 * (float)totalCount;
				float num4 = DDFIGBKNDLA.max.y + num2 * (float)FPFJFPBKEMG;
				num -= num4 - IMBDBDFDNLH * (num3 - AJNNIFCNAKP.size.y) - AJNNIFCNAKP.max.y;
				break;
			}
			}
			if (Mathf.Abs(localPosition.get_Item(AINAKKLMPEA) - num) > 0.01f)
			{
				localPosition.set_Item(AINAKKLMPEA, num);
				m_Content.localPosition = localPosition;
				JGHEBEKKDKP.set_Item(AINAKKLMPEA, 0f);
				KIPEKCGDNHB(MNPOIOFACKA: true);
			}
		}
	}

	public void LGLHFBFAOJC(int MKEMAJFGGCH = 0)
	{
		if (!Application.isPlaying || itemTemplate == null)
		{
			return;
		}
		JDMHGECDCBO();
		NCKGIHBNEAN = (reverseDirection ? MKEMAJFGGCH : (totalCount - MKEMAJFGGCH));
		FPFJFPBKEMG = NCKGIHBNEAN;
		if (totalCount < 0 || FPFJFPBKEMG % MOGPHHCBNAH != 0)
		{
		}
		while (FCMKJABEDAA.childCount > 0)
		{
			IEJNHIHECKI(FCMKJABEDAA.GetChild(0));
		}
		float num = 0f;
		float num2 = 0f;
		float num3;
		for (num = ((JAPJDGJCPNM != -1) ? JGDDFJNGHGF.rect.size.x : JGDDFJNGHGF.rect.size.y); num > num2; num2 += num3)
		{
			num3 = (reverseDirection ? LKDLIPCIBPO() : OINOJINNADE());
			if (num3 <= 0f)
			{
				break;
			}
		}
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		float num4 = Mathf.Max(0f, num2 - num);
		if (reverseDirection)
		{
			num4 = 0f - num4;
		}
		if (JAPJDGJCPNM == -1)
		{
			anchoredPosition.y = num4;
		}
		else if (JAPJDGJCPNM == 1)
		{
			anchoredPosition.x = 0f - num4;
		}
		m_Content.anchoredPosition = anchoredPosition;
	}

	protected void KIPEKCGDNHB(bool MNPOIOFACKA = false)
	{
		AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
		DDFIGBKNDLA = FBEPBOAODPF();
		if (!(m_Content == null))
		{
			if ((Application.isPlaying & MNPOIOFACKA) && BLBEOKAFLGD(AJNNIFCNAKP, DDFIGBKNDLA))
			{
				Canvas.ForceUpdateCanvases();
				DDFIGBKNDLA = FBEPBOAODPF();
			}
			Vector3 size = DDFIGBKNDLA.size;
			Vector3 center = DDFIGBKNDLA.center;
			Vector3 vector = AJNNIFCNAKP.size - size;
			if (vector.x > 0f)
			{
				center.x -= vector.x * (m_Content.pivot.x - 0.5f);
				size.x = AJNNIFCNAKP.size.x;
			}
			if (vector.y > 0f)
			{
				center.y -= vector.y * (m_Content.pivot.y - 0.5f);
				size.y = AJNNIFCNAKP.size.y;
			}
			DDFIGBKNDLA.size = size;
			DDFIGBKNDLA.center = center;
		}
	}

	protected abstract Vector2 OEDODBGHECJ(float IMBDBDFDNLH);

	public virtual void SetLayoutVertical()
	{
		MDKOFCGDFHP();
		AJNNIFCNAKP = new Bounds(JGDDFJNGHGF.rect.center, JGDDFJNGHGF.rect.size);
		DDFIGBKNDLA = FBEPBOAODPF();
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
			KIPEKCGDNHB(MNPOIOFACKA: true);
		}
	}

	public virtual void OnScroll(PointerEventData DMLAAAJAFLL)
	{
		if (!IsActive())
		{
			return;
		}
		KPEIBHIBNNN();
		KIPEKCGDNHB();
		Vector2 scrollDelta = DMLAAAJAFLL.scrollDelta;
		scrollDelta.y *= -1f;
		if (LOAIICGOGCJ && !EBIJOMFBNKF)
		{
			if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
			{
				scrollDelta.y = scrollDelta.x;
			}
			scrollDelta.x = 0f;
		}
		if (EBIJOMFBNKF && !LOAIICGOGCJ)
		{
			if (Mathf.Abs(scrollDelta.y) > Mathf.Abs(scrollDelta.x))
			{
				scrollDelta.x = scrollDelta.y;
			}
			scrollDelta.y = 0f;
		}
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		anchoredPosition += scrollDelta * m_ScrollSensitivity;
		if (m_MovementType == LOKJKKPCANN.Clamped)
		{
			anchoredPosition += HMHGCBPAIPA(anchoredPosition - m_Content.anchoredPosition);
		}
		LKHFPFKDMME(anchoredPosition);
		KIPEKCGDNHB();
	}

	public void NFGIPMNCPNJ()
	{
		if (!Application.isPlaying || !isActiveAndEnabled)
		{
			return;
		}
		NCKGIHBNEAN = FPFJFPBKEMG;
		for (int i = 0; i < FCMKJABEDAA.childCount; i++)
		{
			if (NCKGIHBNEAN < totalCount)
			{
				GKHIABNLNHG(FCMKJABEDAA.GetChild(i), i);
				NCKGIHBNEAN++;
			}
			else
			{
				IEJNHIHECKI(FCMKJABEDAA.GetChild(i));
				i--;
			}
		}
	}

	public void NBPHDFLEDKE(int JFDBEBMJNEE, float GMLNMKJCLGK)
	{
		if (totalCount >= 0 && (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= totalCount))
		{
			Debug.LogWarningFormat("invalid index {0}", JFDBEBMJNEE);
		}
		else if (GMLNMKJCLGK <= 0f)
		{
			Debug.LogWarningFormat("invalid speed {0}", GMLNMKJCLGK);
		}
		else
		{
			StopAllCoroutines();
			StartCoroutine(HBPHKBLEKIH(JFDBEBMJNEE, GMLNMKJCLGK));
		}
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

	protected virtual void LateUpdate()
	{
		if (!m_Content)
		{
			return;
		}
		KPEIBHIBNNN();
		PFPDGFHPGEP();
		KIPEKCGDNHB();
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Vector2 vector = HMHGCBPAIPA(Vector2.zero);
		if (!ELMDOAJLKMH && (vector != Vector2.zero || JGHEBEKKDKP != Vector2.zero))
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			for (int i = 0; i < 2; i++)
			{
				if (m_MovementType == LOKJKKPCANN.Elastic && vector.get_Item(i) != 0f)
				{
					float currentVelocity = JGHEBEKKDKP.get_Item(i);
					anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + vector.get_Item(i), ref currentVelocity, m_Elasticity, float.PositiveInfinity, unscaledDeltaTime));
					JGHEBEKKDKP.set_Item(i, currentVelocity);
				}
				else if (m_Inertia)
				{
					JGHEBEKKDKP.get_Item(i) *= Mathf.Pow(m_DecelerationRate, unscaledDeltaTime);
					if (Mathf.Abs(JGHEBEKKDKP.get_Item(i)) < 1f)
					{
						JGHEBEKKDKP.set_Item(i, 0f);
					}
					anchoredPosition.get_Item(i) += JGHEBEKKDKP.get_Item(i) * unscaledDeltaTime;
				}
				else
				{
					JGHEBEKKDKP.set_Item(i, 0f);
				}
			}
			if (JGHEBEKKDKP != Vector2.zero)
			{
				if (m_MovementType == LOKJKKPCANN.Clamped)
				{
					vector = HMHGCBPAIPA(anchoredPosition - m_Content.anchoredPosition);
					anchoredPosition += vector;
				}
				LKHFPFKDMME(anchoredPosition);
			}
		}
		if (ELMDOAJLKMH && m_Inertia)
		{
			Vector3 b = (m_Content.anchoredPosition - GOELJKBCBAC) / unscaledDeltaTime;
			JGHEBEKKDKP = Vector3.Lerp(JGHEBEKKDKP, b, unscaledDeltaTime * 10f);
		}
		if (!IDPHMOOABBF && (AJNNIFCNAKP != GCEJOBPEBFO || DDFIGBKNDLA != EKAJECPAIBA || m_Content.anchoredPosition != GOELJKBCBAC))
		{
			JAANFBFOPOM(vector);
			m_OnValueChanged.Invoke(JCNCMIHNCOF);
			OOAHPGPFBOH();
		}
	}

	protected RectTransform KBLHBKHOJIJ(int JIAPEOOKHKO)
	{
		if (!HEOMKIIOCPG)
		{
			LPGHBBNLIFA();
		}
		GameObject gameObject;
		if (HEOMKIIOCPG.transform.childCount > 0)
		{
			gameObject = HEOMKIIOCPG.transform.GetChild(0).gameObject;
			gameObject.name = Regex.Replace(gameObject.name, "_(\\d+)", "_" + JIAPEOOKHKO);
			gameObject.transform.SetParent(FCMKJABEDAA, worldPositionStays: false);
		}
		else
		{
			gameObject = Object.Instantiate(itemTemplate.gameObject, FCMKJABEDAA, worldPositionStays: false);
			gameObject.name = string.Format("item_{0}({0})", JPODLFPNJHD);
			JPODLFPNJHD++;
		}
		if (!gameObject.activeInHierarchy)
		{
			gameObject.SetActive(value: true);
		}
		GKHIABNLNHG(gameObject.transform, JIAPEOOKHKO);
		return gameObject.transform as RectTransform;
	}

	protected void CDNOMHIGDKF()
	{
		if (IsActive())
		{
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			LayoutRebuilder.MarkLayoutForRebuild(AJCPPGBMDJO);
		}
	}

	protected abstract float PGCMAAPABCK(RectTransform OIAPNLFMIFI);

	protected virtual void JAANFBFOPOM(Vector2 MKEMAJFGGCH)
	{
		if ((bool)m_HorizontalScrollbar)
		{
			if (DDFIGBKNDLA.size.x > 0f && totalCount > 0)
			{
				m_HorizontalScrollbar.size = Mathf.Clamp01((AJNNIFCNAKP.size.x - Mathf.Abs(MKEMAJFGGCH.x)) / DDFIGBKNDLA.size.x * (float)(NCKGIHBNEAN - FPFJFPBKEMG) / (float)totalCount);
			}
			else
			{
				m_HorizontalScrollbar.size = 1f;
			}
			m_HorizontalScrollbar.value = PMJBFFBCHJI;
		}
		if (!m_VerticalScrollbar)
		{
			return;
		}
		if (DDFIGBKNDLA.size.y > 0f && totalCount > 0)
		{
			if (m_IsVerticalScrollbarRect)
			{
				m_VerticalScrollbar.size = Mathf.Clamp01((AJNNIFCNAKP.size.y - Mathf.Abs(MKEMAJFGGCH.y)) / DDFIGBKNDLA.size.y * (float)(NCKGIHBNEAN - FPFJFPBKEMG) / (float)totalCount);
			}
			else
			{
				m_VerticalScrollbar.size = 0f;
			}
		}
		else
		{
			m_VerticalScrollbar.size = 1f;
		}
		m_VerticalScrollbar.value = ABIEAFHLELM;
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

	private void NBMBGLMEKHB(float IMBDBDFDNLH)
	{
		//IL_0007: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0009: Stack underflow*/ >= 0.0009348708f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
