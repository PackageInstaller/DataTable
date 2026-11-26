using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LScrollRect")]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public abstract class LScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutGroup, ILayoutController, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
	public enum Direction
	{
		Horizontal,
		Vertical
	}

	public enum SnapAlign
	{
		Start,
		Center,
		End
	}

	public enum HideMode
	{
		SetActive = 0,
		Scale = 2,
		Alpha = 3
	}

	protected class ItemOriginalState
	{
		public bool hidden;

		public HideMode hiddenMode;

		public bool scaleCached;

		public Vector3 localScale;

		public bool alphaCached;

		public CanvasGroup canvasGroup;

		public float alpha;

		public bool interactable;

		public bool blocksRaycasts;

		public LayoutElement layoutElement;

		public bool ignoreLayout;
	}

	public enum MovementType
	{
		Unrestricted,
		Elastic,
		Clamped
	}

	public enum ScrollbarVisibility
	{
		Permanent,
		AutoHide
	}

	[Serializable]
	public class ScrollRectEvent : UnityEvent<Vector2>
	{
	}

	[Serializable]
	public class ScrollRectEventInt : UnityEvent<int>
	{
	}

	public enum EDisplayType
	{
		None,
		ScaleX,
		ScaleY,
		PosX,
		PosY,
		RotX,
		RotY
	}

	public enum EDisplayAlgorithm
	{
		Linear_0_To_1,
		Linear_1_To_0,
		Linear_0_To_1_To_0,
		Circle_Half_L,
		Circle_Half_R,
		Linear_A_To_1_To_B,
		Circle_Quater_L_Line,
		Custom
	}

	[Serializable]
	public class DisplayData
	{
		protected class AlgorithmData
		{
			protected string m_Values;

			protected bool m_UseDefaultValue;

			protected List<float> m_ValueList;

			protected List<float> ValueList
			{
				get
				{
					if (string.IsNullOrEmpty(m_Values))
					{
						return null;
					}
					if (m_ValueList == null)
					{
						string[] array = m_Values.Split('|');
						m_ValueList = new List<float>(array.Length);
						for (int i = 0; i < array.Length; i++)
						{
							m_ValueList.Add(float.Parse(array[i]));
						}
					}
					return m_ValueList;
				}
			}

			public AlgorithmData(string values)
			{
				m_Values = values;
			}

			public virtual float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				return ratio;
			}

			protected float GetHalfCircle(float ratio)
			{
				ratio = Mathf.Abs(2f * ratio - 1f);
				return 1f - Mathf.Sqrt(Mathf.Abs(1f - ratio * ratio));
			}
		}

		protected class AlgorithmData_Linear_0_To_1 : AlgorithmData
		{
			private float value;

			public AlgorithmData_Linear_0_To_1(string values)
				: base(values)
			{
				m_UseDefaultValue = !float.TryParse(values, out value);
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (!m_UseDefaultValue)
				{
					return value * ratio;
				}
				return defaultValue;
			}
		}

		protected class AlgorithmData_Linear_1_To_0 : AlgorithmData
		{
			private float value;

			public AlgorithmData_Linear_1_To_0(string values)
				: base(values)
			{
				m_UseDefaultValue = !float.TryParse(values, out value);
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (!m_UseDefaultValue)
				{
					return value * (1f - ratio);
				}
				return defaultValue;
			}
		}

		protected class AlgorithmData_Linear_0_To_1_To_0 : AlgorithmData
		{
			private float value;

			public AlgorithmData_Linear_0_To_1_To_0(string values)
				: base(values)
			{
				m_UseDefaultValue = !float.TryParse(values, out value);
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (!m_UseDefaultValue)
				{
					return value * (1f - Mathf.Abs(2f * ratio - 1f));
				}
				return defaultValue;
			}
		}

		protected class AlgorithmData_Circle_Half_L : AlgorithmData
		{
			private float value;

			public AlgorithmData_Circle_Half_L(string values)
				: base(values)
			{
				m_UseDefaultValue = !float.TryParse(values, out value);
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (!m_UseDefaultValue)
				{
					return value * GetHalfCircle(ratio);
				}
				return defaultValue;
			}
		}

		protected class AlgorithmData_Circle_Half_R : AlgorithmData
		{
			private float value;

			public AlgorithmData_Circle_Half_R(string values)
				: base(values)
			{
				m_UseDefaultValue = !float.TryParse(values, out value);
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (!m_UseDefaultValue)
				{
					return value * (1f - GetHalfCircle(ratio));
				}
				return defaultValue;
			}
		}

		protected class AlgorithmData_Linear_A_To_1_To_B : AlgorithmData
		{
			public AlgorithmData_Linear_A_To_1_To_B(string values)
				: base(values)
			{
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (ValueList == null || ValueList.Count < 3)
				{
					MJLog.LogError("DisplayData Params count is less than 3");
					return ratio;
				}
				float num = ValueList.get_Item(0);
				float num2 = ValueList.get_Item(1);
				float p = ValueList.get_Item(2);
				return Mathf.Max(Mathf.Pow(1f - Mathf.Abs(2f * ratio - 1f), p), ((double)ratio < 0.5) ? num : num2);
			}
		}

		protected class AlgorithmData_Circle_Quater_L_Line : AlgorithmData
		{
			public AlgorithmData_Circle_Quater_L_Line(string values)
				: base(values)
			{
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (ValueList == null || ValueList.Count < 2)
				{
					MJLog.LogError("DisplayData Params count is less than 2");
					return ratio;
				}
				float num = ValueList.get_Item(0);
				float num2 = ValueList.get_Item(1);
				float num3 = Mathf.Clamp01(0.5f - num2);
				if (!(ratio < num2))
				{
					return 0f;
				}
				return num * GetHalfCircle(num3 + ratio);
			}
		}

		protected class AlgorithmData_Custom : AlgorithmData
		{
			public AlgorithmData_Custom(string values)
				: base(values)
			{
			}

			public override float GetValue(float ratio, Vector3 scrollSize, float defaultValue)
			{
				if (ValueList == null)
				{
					MJLog.LogError("DisplayData Params is Null");
					return ratio;
				}
				int count = ValueList.Count;
				int value = (int)(ratio * (float)count);
				int value2 = (int)(ratio * (float)count) + 1;
				value = Mathf.Clamp(value, 0, count - 1);
				value2 = Mathf.Clamp(value2, 0, count - 1);
				return (ValueList.get_Item(value) + ValueList.get_Item(value2)) / 2f;
			}
		}

		public EDisplayType Type;

		public EDisplayAlgorithm Algorithm;

		public string Values;

		private AlgorithmData m_Data;

		protected AlgorithmData Data
		{
			get
			{
				if (m_Data != null)
				{
					return m_Data;
				}
				return Algorithm switch
				{
					EDisplayAlgorithm.Linear_0_To_1 => (AlgorithmData)new AlgorithmData_Linear_0_To_1(Values), 
					EDisplayAlgorithm.Linear_1_To_0 => new AlgorithmData_Linear_1_To_0(Values), 
					EDisplayAlgorithm.Linear_0_To_1_To_0 => new AlgorithmData_Linear_0_To_1_To_0(Values), 
					EDisplayAlgorithm.Circle_Half_L => new AlgorithmData_Circle_Half_L(Values), 
					EDisplayAlgorithm.Circle_Half_R => new AlgorithmData_Circle_Half_R(Values), 
					EDisplayAlgorithm.Linear_A_To_1_To_B => new AlgorithmData_Linear_A_To_1_To_B(Values), 
					EDisplayAlgorithm.Circle_Quater_L_Line => new AlgorithmData_Circle_Quater_L_Line(Values), 
					EDisplayAlgorithm.Custom => new AlgorithmData_Custom(Values), 
					_ => null, 
				};
			}
		}

		public bool TryGetDisplayValue(float ratio, Vector3 scrollSize, out float value)
		{
			value = 0f;
			AlgorithmData data = Data;
			if (data == null)
			{
				return false;
			}
			value = data.GetValue(ratio, scrollSize, GetDefaultValue(scrollSize));
			return true;
		}

		private float GetDefaultValue(Vector3 scrollSize)
		{
			switch (Type)
			{
			case EDisplayType.ScaleX:
			case EDisplayType.ScaleY:
				return 1f;
			case EDisplayType.PosX:
			case EDisplayType.PosY:
				return Mathf.Max(scrollSize.x, scrollSize.y) / 2f;
			case EDisplayType.RotX:
			case EDisplayType.RotY:
				return 180f;
			default:
				return 0f;
			}
		}

		public void SetDisplay(RectTransform content, float ratio, Vector3 scrollSize)
		{
			if (Data != null)
			{
				switch (Type)
				{
				case EDisplayType.ScaleX:
				{
					int num4 = 1;
					Vector3 localScale2 = content.transform.localScale;
					float value4 = Data.GetValue(ratio, scrollSize, num4);
					content.localScale = new Vector3(value4, localScale2.y, localScale2.z);
					break;
				}
				case EDisplayType.ScaleY:
				{
					int num3 = 1;
					Vector3 localScale = content.transform.localScale;
					float value3 = Data.GetValue(ratio, scrollSize, num3);
					content.localScale = new Vector3(localScale.x, value3, localScale.z);
					break;
				}
				case EDisplayType.PosX:
				{
					float defaultValue2 = Mathf.Max(scrollSize.x, scrollSize.y) / 2f;
					Vector3 localPosition2 = content.transform.localPosition;
					float value2 = Data.GetValue(ratio, scrollSize, defaultValue2);
					content.localPosition = new Vector3(value2, localPosition2.y, localPosition2.z);
					break;
				}
				case EDisplayType.PosY:
				{
					float defaultValue = Mathf.Max(scrollSize.x, scrollSize.y) / 2f;
					Vector3 localPosition = content.transform.localPosition;
					float value = Data.GetValue(ratio, scrollSize, defaultValue);
					content.localPosition = new Vector3(localPosition.x, value, localPosition.z);
					break;
				}
				case EDisplayType.RotX:
				{
					int num2 = 180;
					Vector3 localEulerAngles2 = content.transform.localEulerAngles;
					float x = 90f - Data.GetValue(ratio, scrollSize, num2);
					content.localEulerAngles = new Vector3(x, localEulerAngles2.y, localEulerAngles2.z);
					break;
				}
				case EDisplayType.RotY:
				{
					int num = 180;
					Vector3 localEulerAngles = content.transform.localEulerAngles;
					float y = 90f - Data.GetValue(ratio, scrollSize, num);
					content.localEulerAngles = new Vector3(localEulerAngles.x, y, localEulerAngles.z);
					break;
				}
				}
			}
		}
	}

	protected bool m_NeedReload;

	protected int m_ReloadParam_Offset;

	protected bool m_ReloadParam_FillViewRect;

	protected bool m_ReloadParam_Reverse;

	protected bool m_NeedRefresh;

	protected float m_ToHorizontalNormalizedPosition = float.NaN;

	protected float m_ToVerticalNormalizedPosition = float.NaN;

	public Action<LTableViewCell> cellOnRefreshDelegate;

	public CellOnUseDelegate cellOnUseDelegate;

	public CellOnUnUseDelegate cellOnUnuseDelegate;

	public Action<LTableViewCell> cellOnInstantiateDelegate;

	public Action rectOnBeginDrag;

	public Action rectOnEndDrag;

	public UnityEvent rectOnClick;

	public RefreshCellsFinish refreshCellsFinish;

	[SerializeField]
	public Direction direction = Direction.Vertical;

	[Tooltip("Total count, negative means INFINITE mode")]
	public int totalCount;

	protected float threshold;

	[Tooltip("Reverse direction for dragging")]
	public bool reverseDirection;

	[Tooltip("Rubber scale for outside")]
	public float rubberScale = 1f;

	public bool disableScroll;

	[SerializeField]
	private bool m_LoadCellByLine;

	[SerializeField]
	private FrameLoadComponent firstFrameLoader;

	[SerializeField]
	private FrameLoadComponent refreshFrameLoader;

	private FrameLoadComponent curFrameLoader;

	private float curFrameLoadTime;

	private float lastFrameLoadAnimFinish;

	private int m_LoadedCellNum;

	protected int itemTypeStart;

	protected int itemTypeEnd;

	protected bool m_RefreshingTypeIsReload;

	protected bool m_DuringRefreshing;

	protected bool m_RefreshDirtyMark;

	private int m_UpdateItemsFillFrame = -1;

	private int m_UpdateItemsFillCount;

	private bool m_UpdateItemsFillPending;

	private float m_SizeFilled;

	private int m_RecalcFilledSizeFrame = -1;

	private bool m_FillViewRect = true;

	private int m_Offset;

	private bool m_DimensionsChanged;

	protected bool curveDirty;

	protected bool curveNewItemDirty;

	private bool m_DisplayDirtyNextFrame;

	private const float SCROLL_OVERSHOOT_FACTOR = 0.9f;

	public Dictionary<int, UIModule> tableComponent;

	[Header("隐藏方式配置")]
	[SerializeField]
	protected HideMode m_hideMode;

	[SerializeField]
	[Tooltip("隐藏时的缩放，仅在 Scale 模式下生效（Transform.localScale）")]
	protected Vector3 m_hiddenScale = Vector3.zero;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("隐藏时的透明度，仅在 Alpha 模式下生效（需要 CanvasGroup）")]
	protected float m_hiddenAlpha;

	protected readonly Dictionary<GameObject, ItemOriginalState> m_itemStates = new Dictionary<GameObject, ItemOriginalState>();

	[SerializeField]
	private RectTransform m_Content;

	[SerializeField]
	private bool m_OverrideContentPivot;

	[SerializeField]
	private Vector2 m_ContentPivot = new Vector2(0.5f, 0.5f);

	[SerializeField]
	private MovementType m_MovementType = MovementType.Elastic;

	[SerializeField]
	private float m_Elasticity = 0.1f;

	[SerializeField]
	private bool m_Inertia = true;

	[SerializeField]
	private bool m_Snap;

	[SerializeField]
	private float m_SnapLerp = 200f;

	[SerializeField]
	[Tooltip("是否吸附到中心位置（默认吸附到边缘）")]
	private bool m_SnapToCenter;

	[SerializeField]
	private float m_DecelerationRate = 0.135f;

	[SerializeField]
	private float m_ScrollSensitivity = 7f;

	[SerializeField]
	[Tooltip("Align the scrolling axis to physical screen pixels.")]
	private bool m_PixelPerfectScrolling;

	[SerializeField]
	private RectTransform m_Viewport;

	[SerializeField]
	private LScrollbar m_Scrollbar;

	[SerializeField]
	private ScrollbarVisibility m_ScrollbarVisibility;

	[SerializeField]
	private ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

	[SerializeField]
	private ScrollRectEventInt m_OnCellUse = new ScrollRectEventInt();

	[SerializeField]
	private ScrollRectEventInt m_OnCellUnuse = new ScrollRectEventInt();

	private Vector2 m_PointerStartLocalCursor = Vector2.zero;

	private Vector2 m_ContentStartPosition = Vector2.zero;

	private RectTransform m_ViewRect;

	private Vector2 m_lastViewRect;

	private Bounds m_ContentBounds;

	private Bounds m_ViewBounds;

	private Vector2 m_Velocity;

	protected bool m_Dragging;

	private int? m_DragPointerId;

	private PointerEventData m_DragPointerEventData;

	private BaseInputModule m_DragInputModule;

	private bool m_InertiaClose;

	private Vector2 m_PrevPosition = Vector2.zero;

	private Bounds m_PrevContentBounds;

	private Bounds m_PrevViewBounds;

	private int m_PrevCurrentLines = -1;

	private int m_PrevTotalLines = -1;

	[NonSerialized]
	private bool m_HasRebuiltLayout;

	[NonSerialized]
	private RectTransform m_Rect;

	protected Dictionary<string, LinkedList<LTableViewCell>> m_reusableCells;

	protected List<LTableViewCell> m_usingCells = new List<LTableViewCell>();

	public bool IsUseOriPivot;

	private readonly Vector3[] m_Corners = new Vector3[4];

	[SerializeField]
	public List<DisplayData> displayData;

	public bool needReload => m_NeedReload;

	public bool CancelDragWhenScrollDisabled { get; set; }

	public bool IsRefreshType { get; set; }

	public FrameLoadComponent FirstFrameLoader
	{
		get
		{
			if (firstFrameLoader == null)
			{
				firstFrameLoader = new FrameLoadComponent();
				firstFrameLoader.enabled = m_LoadCellByLine;
				firstFrameLoader.perCount = 1;
				firstFrameLoader.perInterval = 0.016f;
			}
			return firstFrameLoader;
		}
	}

	public FrameLoadComponent RefreshFrameLoader
	{
		get
		{
			if (refreshFrameLoader == null)
			{
				refreshFrameLoader = new FrameLoadComponent();
			}
			return refreshFrameLoader;
		}
	}

	public bool LoadCellInBatches
	{
		get
		{
			if (IsRefreshType ? RefreshFrameLoader.enabled : FirstFrameLoader.enabled)
			{
				return Application.isPlaying;
			}
			return false;
		}
	}

	public bool IsDuringRefreshing => m_DuringRefreshing;

	public bool HasPendingCellUpdates
	{
		get
		{
			if (!IsReloadingOrRefreshing())
			{
				return m_UpdateItemsFillPending;
			}
			return true;
		}
	}

	protected virtual float contentSpacing => 0f;

	public virtual int contentConstraintCount => 1;

	protected virtual RectOffset padding => new RectOffset();

	private int StartLine => Mathf.CeilToInt((float)itemTypeStart / (float)contentConstraintCount);

	private int CurrentLines => Mathf.CeilToInt((float)(itemTypeEnd - itemTypeStart) / (float)contentConstraintCount);

	private int TotalLines => Mathf.CeilToInt((float)totalCount / (float)contentConstraintCount);

	public virtual bool CanScrollForward
	{
		get
		{
			if (!disableScroll && totalCount > 0)
			{
				if (!IsLoopingEnabled())
				{
					return GetLineIndex(itemTypeEnd - 1) < TotalLines - 1;
				}
				return true;
			}
			return false;
		}
	}

	public virtual bool CanScrollBackward
	{
		get
		{
			if (!disableScroll && totalCount > 0)
			{
				if (!IsLoopingEnabled())
				{
					return GetLineIndex(itemTypeStart) > 0;
				}
				return true;
			}
			return false;
		}
	}

	protected HideMode EffectiveHideMode
	{
		get
		{
			HideMode hideMode = m_hideMode;
			if ((uint)(hideMode - 2) <= 1u)
			{
				return m_hideMode;
			}
			return HideMode.SetActive;
		}
	}

	public RectTransform content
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

	public Vector2 contentPivot
	{
		get
		{
			return m_ContentPivot;
		}
		set
		{
			m_ContentPivot = value;
		}
	}

	public MovementType movementType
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

	public float elasticity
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

	public bool inertia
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

	public bool snap
	{
		get
		{
			return m_Snap;
		}
		set
		{
			m_Snap = value;
		}
	}

	public float snapLerp
	{
		get
		{
			return m_SnapLerp;
		}
		set
		{
			m_SnapLerp = value;
		}
	}

	public bool snapToCenter
	{
		get
		{
			return m_SnapToCenter;
		}
		set
		{
			m_SnapToCenter = value;
		}
	}

	public Action<int> snapAction { get; set; }

	public float decelerationRate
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

	public float scrollSensitivity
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

	public bool pixelPerfectScrolling
	{
		get
		{
			return m_PixelPerfectScrolling;
		}
		set
		{
			m_PixelPerfectScrolling = value;
		}
	}

	public RectTransform viewport
	{
		get
		{
			return m_Viewport;
		}
		set
		{
			m_Viewport = value;
			SetDirtyCaching();
		}
	}

	public LScrollbar scrollbar
	{
		get
		{
			return m_Scrollbar;
		}
		set
		{
			if ((bool)m_Scrollbar)
			{
				m_Scrollbar.onValueChanged.RemoveListener(SetNormalizedPosition);
			}
			m_Scrollbar = value;
			if ((bool)m_Scrollbar)
			{
				m_Scrollbar.onValueChanged.AddListener(SetNormalizedPosition);
			}
			SetDirtyCaching();
		}
	}

	public ScrollbarVisibility scrollbarVisibility
	{
		get
		{
			return m_ScrollbarVisibility;
		}
		set
		{
			m_ScrollbarVisibility = value;
			SetDirtyCaching();
		}
	}

	public ScrollRectEvent onValueChanged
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

	public ScrollRectEventInt onCellUse
	{
		get
		{
			return m_OnCellUse;
		}
		set
		{
			m_OnCellUse = value;
		}
	}

	public ScrollRectEventInt onCellUnuse
	{
		get
		{
			return m_OnCellUnuse;
		}
		set
		{
			m_OnCellUnuse = value;
		}
	}

	protected RectTransform viewRect
	{
		get
		{
			if (m_ViewRect == null)
			{
				m_ViewRect = m_Viewport;
			}
			if (m_ViewRect == null)
			{
				m_ViewRect = (RectTransform)transform;
			}
			return m_ViewRect;
		}
	}

	public Vector2 velocity
	{
		get
		{
			return m_Velocity;
		}
		set
		{
			m_Velocity = value;
		}
	}

	private RectTransform rectTransform
	{
		get
		{
			if (m_Rect == null)
			{
				m_Rect = GetComponent<RectTransform>();
			}
			return m_Rect;
		}
	}

	public IReadOnlyList<LTableViewCell> usingCells => m_usingCells;

	public Vector2 normalizedPosition
	{
		get
		{
			return new Vector2(horizontalNormalizedPosition, verticalNormalizedPosition);
		}
		set
		{
			m_ToHorizontalNormalizedPosition = value.x;
			m_ToVerticalNormalizedPosition = value.y;
		}
	}

	public float horizontalNormalizedPosition
	{
		get
		{
			UpdateBounds();
			if (totalCount > 0 && itemTypeEnd > itemTypeStart)
			{
				float num = m_ContentBounds.size.x / (float)CurrentLines;
				float num2 = num * (float)TotalLines;
				float num3 = m_ContentBounds.min.x - num * (float)StartLine;
				if (num2 <= m_ViewBounds.size.x)
				{
					return (m_ViewBounds.min.x > num3) ? 1 : 0;
				}
				return (m_ViewBounds.min.x - num3) / (num2 - m_ViewBounds.size.x);
			}
			return 0.5f;
		}
		set
		{
			m_ToHorizontalNormalizedPosition = value;
		}
	}

	public float verticalNormalizedPosition
	{
		get
		{
			UpdateBounds();
			if (totalCount > 0 && itemTypeEnd > itemTypeStart)
			{
				float num = m_ContentBounds.size.y / (float)CurrentLines;
				float num2 = num * (float)TotalLines;
				float num3 = m_ContentBounds.max.y + num * (float)StartLine;
				float num4 = num2 - m_ViewBounds.size.y;
				if (num2 <= m_ViewBounds.size.y)
				{
					return (num3 > m_ViewBounds.max.y) ? 1 : 0;
				}
				return (num4 - (num3 - m_ViewBounds.max.y)) / num4;
			}
			return 0.5f;
		}
		set
		{
			m_ToVerticalNormalizedPosition = value;
		}
	}

	public Vector3 contentAnchoredPosition
	{
		set
		{
			SetContentAnchoredPosition(value);
		}
	}

	public bool scrollingNeeded
	{
		get
		{
			if (Application.isPlaying)
			{
				if (CurrentLines < TotalLines)
				{
					return true;
				}
				if (direction == Direction.Horizontal)
				{
					return m_ContentBounds.size.x > m_ViewBounds.size.x + 0.01f;
				}
				if (direction == Direction.Vertical)
				{
					return m_ContentBounds.size.y > m_ViewBounds.size.y + 0.01f;
				}
			}
			return true;
		}
	}

	protected abstract float GetSize(LTableViewCell item);

	protected float GetDimension(Vector2 vector)
	{
		if (direction == Direction.Horizontal)
		{
			return 0f - vector.x;
		}
		if (direction == Direction.Vertical)
		{
			return vector.y;
		}
		return 0f;
	}

	protected Vector2 GetVector(float value)
	{
		if (direction == Direction.Vertical)
		{
			return new Vector2(0f, value);
		}
		if (direction == Direction.Horizontal)
		{
			return new Vector2(0f - value, 0f);
		}
		return Vector2.zero;
	}

	public int GetLineIndex(int index)
	{
		return index / contentConstraintCount;
	}

	public bool IsCellInCurrentRange(int index)
	{
		if (index >= itemTypeStart)
		{
			return index <= itemTypeEnd - 1;
		}
		return false;
	}

	public bool IsCellInFirstLine(int index)
	{
		if (!IsCellInCurrentRange(index))
		{
			return false;
		}
		return GetLineIndex(index) == GetLineIndex(itemTypeStart);
	}

	public bool IsCellInLastLine(int index)
	{
		if (!IsCellInCurrentRange(index))
		{
			return false;
		}
		return GetLineIndex(index) == GetLineIndex(itemTypeEnd - 1);
	}

	public float GetDistanceForNewItem(bool atEnd = true)
	{
		Bounds bounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		Bounds bounds2 = GetBounds();
		GetUpdateItemsThreshold(out var _, out var addThreshold);
		float num = 0f;
		if (atEnd)
		{
			if (direction == Direction.Horizontal)
			{
				num = bounds2.max.x - addThreshold - bounds.max.x;
			}
			else if (direction == Direction.Vertical)
			{
				num = bounds.min.y - (bounds2.min.y + addThreshold);
			}
		}
		else if (direction == Direction.Horizontal)
		{
			num = bounds2.min.x + addThreshold - bounds.min.x;
		}
		else if (direction == Direction.Vertical)
		{
			num = bounds.max.y - (bounds2.max.y - addThreshold);
		}
		return num / 0.9f;
	}

	protected void CacheItemState(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		HideMode effectiveHideMode = EffectiveHideMode;
		if (effectiveHideMode == HideMode.SetActive)
		{
			return;
		}
		if (!m_itemStates.TryGetValue(obj, out var value))
		{
			value = new ItemOriginalState();
			m_itemStates.Add(obj, value);
		}
		switch (effectiveHideMode)
		{
		case HideMode.Scale:
			if (!value.scaleCached)
			{
				value.localScale = obj.transform.localScale;
				value.scaleCached = true;
			}
			break;
		case HideMode.Alpha:
			if (!value.alphaCached)
			{
				value.canvasGroup = obj.GetComponent<CanvasGroup>();
				if (value.canvasGroup != null)
				{
					value.alpha = value.canvasGroup.alpha;
					value.interactable = value.canvasGroup.interactable;
					value.blocksRaycasts = value.canvasGroup.blocksRaycasts;
				}
				else
				{
					value.alpha = 1f;
					value.interactable = true;
					value.blocksRaycasts = true;
				}
				value.alphaCached = true;
			}
			break;
		}
	}

	private static LayoutElement GetOrCreateLayoutElement(GameObject obj, ItemOriginalState state)
	{
		if (state.layoutElement == null)
		{
			state.layoutElement = obj.GetComponent<LayoutElement>();
			if (state.layoutElement == null)
			{
				state.layoutElement = obj.AddComponent<LayoutElement>();
			}
		}
		return state.layoutElement;
	}

	protected void RestoreItemState(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		FrameLoadComponent.CompleteItemTweens(obj);
		if (!obj.activeSelf)
		{
			obj.SetActive(value: true);
		}
		if (!m_itemStates.TryGetValue(obj, out var value) || !value.hidden)
		{
			return;
		}
		switch (value.hiddenMode)
		{
		case HideMode.Scale:
			if (value.scaleCached && obj.transform.localScale != value.localScale)
			{
				obj.transform.localScale = value.localScale;
			}
			break;
		case HideMode.Alpha:
		{
			CanvasGroup canvasGroup = value.canvasGroup;
			if (canvasGroup == null)
			{
				canvasGroup = obj.GetComponent<CanvasGroup>();
				if (canvasGroup == null)
				{
					canvasGroup = obj.AddComponent<CanvasGroup>();
				}
				value.canvasGroup = canvasGroup;
			}
			canvasGroup.alpha = value.alpha;
			canvasGroup.interactable = value.interactable;
			canvasGroup.blocksRaycasts = value.blocksRaycasts;
			break;
		}
		}
		if (value.layoutElement != null && value.layoutElement.ignoreLayout != value.ignoreLayout)
		{
			value.layoutElement.ignoreLayout = value.ignoreLayout;
		}
		value.hidden = false;
	}

	protected void ApplyHide(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		FrameLoadComponent.CompleteItemTweens(obj);
		HideMode effectiveHideMode = EffectiveHideMode;
		if (effectiveHideMode == HideMode.SetActive)
		{
			if (obj.activeSelf)
			{
				obj.SetActive(value: false);
			}
			return;
		}
		CacheItemState(obj);
		ItemOriginalState itemOriginalState = m_itemStates.get_Item(obj);
		if (itemOriginalState.hidden)
		{
			return;
		}
		LayoutElement orCreateLayoutElement = GetOrCreateLayoutElement(obj, itemOriginalState);
		itemOriginalState.ignoreLayout = orCreateLayoutElement.ignoreLayout;
		if (!orCreateLayoutElement.ignoreLayout)
		{
			orCreateLayoutElement.ignoreLayout = true;
		}
		switch (effectiveHideMode)
		{
		case HideMode.Scale:
			if (obj.transform.localScale != m_hiddenScale)
			{
				obj.transform.localScale = m_hiddenScale;
			}
			break;
		case HideMode.Alpha:
		{
			CanvasGroup canvasGroup = itemOriginalState.canvasGroup;
			if (canvasGroup == null)
			{
				canvasGroup = obj.GetComponent<CanvasGroup>();
				if (canvasGroup != null)
				{
					itemOriginalState.alpha = canvasGroup.alpha;
					itemOriginalState.interactable = canvasGroup.interactable;
					itemOriginalState.blocksRaycasts = canvasGroup.blocksRaycasts;
				}
				else
				{
					canvasGroup = obj.AddComponent<CanvasGroup>();
				}
				itemOriginalState.canvasGroup = canvasGroup;
			}
			canvasGroup.alpha = m_hiddenAlpha;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
			break;
		}
		}
		itemOriginalState.hiddenMode = effectiveHideMode;
		itemOriginalState.hidden = true;
	}

	protected void ReleaseItemState(GameObject obj)
	{
		if (obj != null)
		{
			m_itemStates.Remove(obj);
		}
	}

	protected virtual bool UpdateItems(Bounds viewBounds, Bounds contentBounds)
	{
		if (m_DuringRefreshing || (LoadCellInBatches && m_RefreshDirtyMark))
		{
			return false;
		}
		bool result = false;
		GetUpdateItemsThreshold(out var deleteThreshold, out var addThreshold);
		if (direction == Direction.Horizontal)
		{
			if (viewBounds.max.x < contentBounds.max.x - deleteThreshold)
			{
				float num = DeleteItemAtEnd();
				float num2 = num;
				while (num > 0f && viewBounds.max.x < contentBounds.max.x - deleteThreshold - num2)
				{
					num = DeleteItemAtEnd();
					num2 += num;
				}
				if (num2 > 0f)
				{
					result = true;
				}
			}
			if (viewBounds.min.x > contentBounds.min.x + deleteThreshold)
			{
				float num3 = DeleteItemAtStart();
				float num4 = num3;
				while (num3 > 0f && viewBounds.min.x > contentBounds.min.x + deleteThreshold + num4)
				{
					num3 = DeleteItemAtStart();
					num4 += num3;
				}
				if (num4 > 0f)
				{
					result = true;
				}
			}
			if (viewBounds.max.x > contentBounds.max.x - addThreshold)
			{
				float num5 = NewItemAtEndForUpdateItems();
				float num6 = num5;
				while (num5 > 0f && viewBounds.max.x > contentBounds.max.x - addThreshold + num6)
				{
					num5 = NewItemAtEndForUpdateItems();
					num6 += num5;
				}
				if (num6 > 0f)
				{
					result = true;
				}
			}
			if (viewBounds.min.x < contentBounds.min.x + addThreshold)
			{
				float num7 = NewItemAtStartForUpdateItems();
				float num8 = num7;
				while (num7 > 0f && viewBounds.min.x < contentBounds.min.x + addThreshold - num8)
				{
					num7 = NewItemAtStartForUpdateItems();
					num8 += num7;
				}
				if (num8 > 0f)
				{
					result = true;
				}
			}
		}
		if (direction == Direction.Vertical)
		{
			if (viewBounds.min.y > contentBounds.min.y + deleteThreshold)
			{
				float num9 = DeleteItemAtEnd();
				float num10 = num9;
				while (num9 > 0f && viewBounds.min.y > contentBounds.min.y + deleteThreshold + num10)
				{
					num9 = DeleteItemAtEnd();
					num10 += num9;
				}
				if (num10 > 0f)
				{
					result = true;
				}
			}
			if (viewBounds.max.y < contentBounds.max.y - deleteThreshold)
			{
				float num11 = DeleteItemAtStart();
				float num12 = num11;
				while (num11 > 0f && viewBounds.max.y < contentBounds.max.y - deleteThreshold - num12)
				{
					num11 = DeleteItemAtStart();
					num12 += num11;
				}
				if (num12 > 0f)
				{
					result = true;
				}
			}
			if (viewBounds.min.y < contentBounds.min.y + addThreshold)
			{
				float num13 = NewItemAtEndForUpdateItems();
				float num14 = num13;
				while (num13 > 0f && viewBounds.min.y < contentBounds.min.y + addThreshold - num14)
				{
					num13 = NewItemAtEndForUpdateItems();
					num14 += num13;
				}
				if (num14 > 0f)
				{
					result = true;
				}
			}
			if (viewBounds.max.y > contentBounds.max.y - addThreshold)
			{
				float num15 = NewItemAtStartForUpdateItems();
				float num16 = num15;
				while (num15 > 0f && viewBounds.max.y > contentBounds.max.y - addThreshold + num16)
				{
					num15 = NewItemAtStartForUpdateItems();
					num16 += num15;
				}
				if (num16 > 0f)
				{
					result = true;
				}
			}
		}
		return result;
	}

	private float NewItemAtStartForUpdateItems()
	{
		return NewItemForUpdateItems(atStart: true);
	}

	private float NewItemAtEndForUpdateItems()
	{
		return NewItemForUpdateItems(atStart: false);
	}

	private float NewItemForUpdateItems(bool atStart)
	{
		if (!LoadCellInBatches)
		{
			if (!atStart)
			{
				return NewItemAtEnd();
			}
			return NewItemAtStart();
		}
		if (m_UpdateItemsFillFrame != Time.frameCount)
		{
			m_UpdateItemsFillFrame = Time.frameCount;
			m_UpdateItemsFillCount = 0;
		}
		int num = Mathf.Max(1, (IsRefreshType ? RefreshFrameLoader : FirstFrameLoader).perCount);
		if (m_UpdateItemsFillCount >= num)
		{
			m_UpdateItemsFillPending = true;
			return 0f;
		}
		float num2 = (atStart ? NewItemAtStart() : NewItemAtEnd());
		if (num2 > 0f)
		{
			m_UpdateItemsFillCount++;
		}
		return num2;
	}

	protected virtual void GetUpdateItemsThreshold(out float deleteThreshold, out float addThreshold)
	{
		deleteThreshold = threshold;
		addThreshold = 0f;
	}

	protected float GetSnapLerp()
	{
		return m_SnapLerp;
	}

	protected virtual int AdjustSnapTargetIndex(int index)
	{
		return index;
	}

	protected virtual bool ShouldContinueScrollToCellAfterMove(int index, SnapAlign snapAlign, float extraOffset, bool hasExtraOffset)
	{
		return false;
	}

	protected virtual void UnUseItemCall()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		m_reusableCells = new Dictionary<string, LinkedList<LTableViewCell>>();
		RefreshContentPivot();
		CheckLayout();
	}

	private void RefreshContentPivot(bool exceedsViewPort = false)
	{
		Vector2 pivot = (IsUseOriPivot ? m_Content.pivot : (Vector2.one * 0.5f));
		if (!(m_Content != null))
		{
			return;
		}
		if (m_OverrideContentPivot && !exceedsViewPort)
		{
			m_Content.pivot = m_ContentPivot;
			return;
		}
		pivot.set_Item((int)direction, (float)((direction != Direction.Horizontal) ? 1 : 0));
		if (reverseDirection)
		{
			pivot.set_Item((int)direction, (float)((direction == Direction.Horizontal) ? 1 : 0));
		}
		m_Content.pivot = pivot;
	}

	public abstract void CheckLayout();

	public void ClearCells()
	{
		if (Application.isPlaying)
		{
			itemTypeStart = 0;
			itemTypeEnd = 0;
			totalCount = 0;
			StoreAllCellsForReuse();
		}
	}

	public void SnapToLeft(Action<int> onSnapFinished = null)
	{
		int snapIndex = GetSnapIndex();
		snapIndex = AdjustSnapTargetIndex(snapIndex);
		snapIndex--;
		snapIndex = Mathf.Clamp(snapIndex, itemTypeStart, itemTypeEnd - 1);
		ScrollToCell(snapIndex, m_SnapLerp, null, onSnapFinished);
	}

	public void SnapToRight(Action<int> onSnapFinished = null)
	{
		int snapIndex = GetSnapIndex();
		snapIndex = AdjustSnapTargetIndex(snapIndex);
		snapIndex++;
		snapIndex = Mathf.Clamp(snapIndex, itemTypeStart, itemTypeEnd - 1);
		ScrollToCell(snapIndex, m_SnapLerp, null, onSnapFinished);
	}

	public void ScrollToCell(int index, float speed, SnapAlign? snapAlign = null, Action<int> onFinished = null)
	{
		if ((IsLoopingEnabled() || totalCount < 0 || (index >= 0 && index < totalCount)) && !(speed <= 0f))
		{
			SnapAlign snapAlign2 = (SnapAlign)(((int?)snapAlign) ?? (m_SnapToCenter ? 1 : 0));
			StopMovement();
			StartCoroutine(ScrollToCellCoroutine(index, speed, snapAlign2, onFinished));
		}
	}

	public void ScrollToShowCell(int index, float speed, int cellOffset = 0, Action<int> onFinished = null)
	{
		if ((!IsLoopingEnabled() && totalCount >= 0 && (index < 0 || index >= totalCount)) || speed <= 0f)
		{
			return;
		}
		if (index - contentConstraintCount * cellOffset >= itemTypeStart && index + contentConstraintCount * cellOffset < itemTypeEnd)
		{
			m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			Bounds bounds4Item = GetBounds4Item(index);
			if (!(bounds4Item.size == Vector3.zero))
			{
				bool flag = direction == Direction.Vertical;
				float num = (flag ? bounds4Item.min.y : bounds4Item.min.x);
				float num2 = (flag ? bounds4Item.max.y : bounds4Item.max.x);
				float num3 = (flag ? m_ViewBounds.min.y : m_ViewBounds.min.x);
				float num4 = (flag ? m_ViewBounds.max.y : m_ViewBounds.max.x);
				if (!(num >= num3) || !(num2 <= num4))
				{
					SnapAlign snapAlign = ((!reverseDirection) ? SnapAlign.End : SnapAlign.Start);
					SnapAlign snapAlign2 = (reverseDirection ? SnapAlign.End : SnapAlign.Start);
					ScrollToCell(index, speed, (num < num3) ? snapAlign : snapAlign2, onFinished);
				}
			}
		}
		else
		{
			if ((index - contentConstraintCount * cellOffset < itemTypeStart && itemTypeStart <= 0) || (index + contentConstraintCount * cellOffset >= itemTypeEnd && itemTypeEnd >= totalCount))
			{
				return;
			}
			int num5 = index;
			SnapAlign value = SnapAlign.Start;
			if (index - contentConstraintCount * cellOffset < itemTypeStart)
			{
				num5 = index - contentConstraintCount * cellOffset;
				if (num5 < 0)
				{
					num5 = 0;
				}
				value = SnapAlign.Start;
			}
			else if (index + contentConstraintCount * cellOffset >= itemTypeEnd)
			{
				num5 = index + contentConstraintCount * cellOffset;
				if (num5 >= totalCount)
				{
					num5 = totalCount - 1;
				}
				value = SnapAlign.End;
			}
			ScrollToCell(num5, speed, value, onFinished);
		}
	}

	public void ScrollToCellImmediate(int index, SnapAlign? snapAlign = null)
	{
		if (IsLoopingEnabled() || totalCount < 0 || (index >= 0 && index < totalCount))
		{
			StopMovement();
			ReloadData(index, fillViewRect: true, refreshImmediately: true);
			Canvas.ForceUpdateCanvases();
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			SnapAlign snapAlign2 = (SnapAlign)(((int?)snapAlign) ?? (m_SnapToCenter ? 1 : 0));
			if (TryGetOffsetToAlignIndex(index, snapAlign2, out var offset))
			{
				Vector2 anchoredPosition = content.anchoredPosition;
				anchoredPosition += GetVector(offset);
				SetContentAnchoredPosition(anchoredPosition);
			}
			UpdatePrevData();
		}
	}

	public void ScrollByDistance(float value)
	{
		UpdateBounds();
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		anchoredPosition += GetVector(value);
		Vector2 vector = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
		SetContentAnchoredPosition(anchoredPosition + vector * 0.9f);
	}

	public void ScrollByDistanceClampBounds(float value)
	{
		if (Mathf.Approximately(value, 0f))
		{
			return;
		}
		UpdateBounds();
		float num = value;
		if (!IsLoopingEnabled() && totalCount >= 0 && !m_SnapToCenter)
		{
			if (num > 0f && ((itemTypeEnd == totalCount && !reverseDirection) || (itemTypeStart == 0 && reverseDirection)))
			{
				Bounds bounds4Item = GetBounds4Item(totalCount - 1);
				float remainDistanceToEndBound = GetRemainDistanceToEndBound(bounds4Item);
				num = Mathf.Min(num, Mathf.Max(remainDistanceToEndBound, 0f));
			}
			else if (num < 0f && ((itemTypeStart == 0 && !reverseDirection) || (itemTypeEnd == totalCount && reverseDirection)))
			{
				Bounds bounds4Item2 = GetBounds4Item(0);
				float remainDistanceToStartBound = GetRemainDistanceToStartBound(bounds4Item2);
				num = Mathf.Max(num, 0f - Mathf.Max(remainDistanceToStartBound, 0f));
			}
		}
		if (!Mathf.Approximately(num, 0f))
		{
			Vector2 vector = m_Content.anchoredPosition + GetVector(num);
			Vector2 vector2 = CalculateOffset(vector - m_Content.anchoredPosition);
			SetContentAnchoredPosition(vector + vector2);
		}
	}

	private IEnumerator ScrollToCellCoroutine(int index, float speed, SnapAlign snapAlign, Action<int> onFinished = null)
	{
		bool needMoving = true;
		m_InertiaClose = true;
		while (needMoving)
		{
			yield return null;
			if (m_Dragging)
			{
				continue;
			}
			BeforeUpdateBounds();
			float num;
			if (index < itemTypeStart)
			{
				num = (0f - Time.deltaTime) * speed;
			}
			else if (index >= itemTypeEnd)
			{
				num = Time.deltaTime * speed;
			}
			else
			{
				m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
				Bounds bounds4Item = GetBounds4Item(index);
				float num2 = GetAlignOffset(m_ViewBounds, bounds4Item, snapAlign, index);
				if (!IsLoopingEnabled() && totalCount >= 0 && !m_SnapToCenter)
				{
					if (num2 > 0f && ((itemTypeEnd == totalCount && !reverseDirection) || (itemTypeStart == 0 && reverseDirection)))
					{
						Bounds bounds4Item2 = GetBounds4Item(totalCount - 1);
						float remainDistanceToEndBound = GetRemainDistanceToEndBound(bounds4Item2);
						num2 = Mathf.Min(num2, Mathf.Max(remainDistanceToEndBound, 0f));
					}
					else if (num2 < 0f && ((itemTypeStart == 0 && !reverseDirection) || (itemTypeEnd == totalCount && reverseDirection)))
					{
						Bounds bounds4Item3 = GetBounds4Item(0);
						float remainDistanceToStartBound = GetRemainDistanceToStartBound(bounds4Item3);
						num2 = Mathf.Max(num2, 0f - Mathf.Max(remainDistanceToStartBound, 0f));
					}
				}
				float num3 = Time.deltaTime * speed;
				if (Mathf.Abs(num2) < num3)
				{
					needMoving = false;
					num = num2;
				}
				else
				{
					num = Mathf.Sign(num2) * num3;
				}
			}
			if (num != 0f)
			{
				Vector2 vector = GetVector(num);
				if (m_SnapToCenter)
				{
					Vector2 vector2 = content.anchoredPosition + vector;
					SetContentAnchoredPosition(vector2);
				}
				else
				{
					content.anchoredPosition += vector;
				}
				m_ContentStartPosition += vector;
			}
			if (!needMoving && ShouldContinueScrollToCellAfterMove(index, snapAlign, 0f, hasExtraOffset: false))
			{
				needMoving = true;
			}
		}
		StopMovement();
		UpdatePrevData();
		onFinished?.Invoke(index);
	}

	private void RefreshCellsByCount(bool forceSync = false, bool reverse = false)
	{
		float time = Time.time;
		curFrameLoader = (IsRefreshType ? RefreshFrameLoader : FirstFrameLoader);
		int num;
		if (!forceSync && curFrameLoader.CheckAndInitial(totalCount, useCorutine: false))
		{
			if (m_LoadedCellNum == 0)
			{
				if (curFrameLoadTime == 0f)
				{
					curFrameLoadTime = time;
					return;
				}
				if (time - curFrameLoadTime < curFrameLoader.delay)
				{
					return;
				}
			}
			else if (time - curFrameLoadTime < curFrameLoader.perInterval)
			{
				return;
			}
			num = curFrameLoader.perCount;
			curFrameLoadTime = time;
		}
		else
		{
			curFrameLoader = null;
			curFrameLoadTime = 0f;
			num = int.MaxValue;
		}
		int num2 = 0;
		int num3 = (int)direction;
		float num4 = m_Content.localScale.get_Item(num3);
		float num5 = contentSpacing * num4;
		float num6 = 0f;
		num6 = ((!m_RefreshingTypeIsReload) ? Mathf.Max(m_ContentBounds.size.get_Item(num3), viewRect.rect.size.get_Item(num3) + num5) : (viewRect.rect.size.get_Item(num3) + num5));
		num6 += GetExtraFillSize();
		if (m_DuringRefreshing)
		{
			CanvasUpdateRegistry.instance.MarkScrollActive();
		}
		while (m_SizeFilled < num6 && num2 < num && (IsLoopingEnabled() || m_LoadedCellNum < totalCount))
		{
			float num7 = ((reverseDirection ^ reverse) ? NewItemAtStart() : NewItemAtEnd());
			if (num7 <= 0f)
			{
				break;
			}
			m_SizeFilled += num7;
			num2++;
		}
		m_DuringRefreshing = !IsLoopingEnabled() && m_LoadedCellNum < totalCount;
		if (m_FillViewRect && m_SizeFilled < num6)
		{
			int num8 = 0;
			while (m_SizeFilled < num6 && num2 < num && (IsLoopingEnabled() || m_LoadedCellNum < totalCount))
			{
				float num9 = ((reverseDirection ^ reverse) ? NewItemAtEnd() : NewItemAtStart());
				if (num9 <= 0f)
				{
					break;
				}
				m_SizeFilled += num9;
				num8++;
				num2++;
			}
			m_DuringRefreshing = !IsLoopingEnabled() && m_LoadedCellNum < totalCount;
			bool flag = false;
			if (m_RefreshingTypeIsReload)
			{
				int num10 = m_Offset - num8;
				if (num10 < 0)
				{
					num10 = 0;
				}
				if (num10 != m_Offset)
				{
					if (m_Snap)
					{
						InternalRefreshCells(isReload: true, num10, fillViewRect: false);
					}
					else
					{
						flag = true;
					}
				}
			}
			else
			{
				flag = true;
			}
			bool flag2 = ApplyCustomRefreshContentSize(num3);
			if (flag && m_Content != null)
			{
				Vector2 anchoredPosition = m_Content.anchoredPosition;
				m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
				m_ContentBounds = GetBounds();
				if (m_RefreshingTypeIsReload)
				{
					if (reverse)
					{
						anchoredPosition.set_Item(num3, 0f);
					}
					else
					{
						if (direction == Direction.Vertical)
						{
							anchoredPosition.set_Item(num3, m_ContentBounds.max.get_Item(num3) - m_ViewBounds.max.get_Item(num3) - num5);
						}
						if (direction == Direction.Horizontal)
						{
							anchoredPosition.set_Item(num3, m_ContentBounds.max.get_Item(num3) - m_ViewBounds.max.get_Item(num3) + num5);
						}
					}
					if (!flag2)
					{
						m_Content.SetSizeWithCurrentAnchors((num3 != 0) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal, m_SizeFilled / num4);
					}
					if (m_SizeFilled - anchoredPosition.get_Item(num3) <= viewRect.rect.size.get_Item(num3))
					{
						if ((m_SizeFilled <= viewRect.rect.size.get_Item(num3)) | reverse)
						{
							m_Content.anchoredPosition = Vector2.zero;
						}
						else
						{
							float num11 = m_SizeFilled - viewRect.rect.size.get_Item(num3) + num5;
							m_Content.anchoredPosition = ((num3 == 0) ? new Vector2(num11, 0f) : new Vector2(0f, num11));
						}
					}
					else
					{
						m_Content.anchoredPosition = anchoredPosition;
					}
				}
				else
				{
					float num12 = (m_Content.anchorMax.get_Item(num3) + m_Content.anchorMin.get_Item(num3)) / 2f;
					if (direction == Direction.Vertical)
					{
						anchoredPosition.set_Item(num3, (0f - (1f - num12)) * viewRect.rect.size.get_Item(num3));
					}
					if (direction == Direction.Horizontal)
					{
						anchoredPosition.set_Item(num3, (0f - num12) * viewRect.rect.size.get_Item(num3));
					}
					m_Content.anchoredPosition = anchoredPosition;
				}
				UpdateBounds();
				UpdateScrollbars(Vector2.zero);
			}
		}
		else
		{
			bool flag3 = ApplyCustomRefreshContentSize(num3);
			if (m_RefreshingTypeIsReload)
			{
				Vector2 anchoredPosition2 = m_Content.anchoredPosition;
				if (!reverse)
				{
					anchoredPosition2.set_Item(num3, 0f);
				}
				else
				{
					if (direction == Direction.Vertical)
					{
						anchoredPosition2.set_Item(num3, m_SizeFilled - viewRect.rect.size.get_Item(num3) - num5);
					}
					if (direction == Direction.Horizontal)
					{
						anchoredPosition2.set_Item(num3, viewRect.rect.size.get_Item(num3) - m_SizeFilled + num5);
					}
					if (!flag3)
					{
						m_Content.SetSizeWithCurrentAnchors((num3 != 0) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal, m_SizeFilled / num4);
					}
				}
				m_Content.anchoredPosition = anchoredPosition2;
			}
			UpdateScrollbars(Vector2.zero);
		}
		if (m_SizeFilled >= num6 || (!IsLoopingEnabled() && totalCount >= 0 && m_LoadedCellNum >= totalCount))
		{
			m_DuringRefreshing = false;
			m_RecalcFilledSizeFrame = Time.frameCount;
			refreshCellsFinish?.Invoke();
		}
		m_RefreshDirtyMark = true;
	}

	public void RefreshCells()
	{
		m_NeedRefresh = true;
		StoreAllCellsForReuse();
	}

	private IEnumerator RecalculateFilledSizeCoroutine()
	{
		yield return null;
		if (!m_DuringRefreshing)
		{
			RecalculateFilledSize();
		}
	}

	public void RecalculateFilledSize()
	{
		if (m_usingCells.Count == 0)
		{
			return;
		}
		int num = (int)direction;
		float num2 = m_Content.localScale.get_Item(num);
		float num3 = 0f;
		int num4 = contentConstraintCount;
		for (int i = 0; i < m_usingCells.Count; i += num4)
		{
			float num5 = 0f;
			int num6 = Mathf.Min(i + num4, m_usingCells.Count);
			for (int j = i; j < num6; j++)
			{
				num5 = Mathf.Max(num5, GetSize(m_usingCells.get_Item(j)));
			}
			num3 += num5;
		}
		if (direction == Direction.Horizontal)
		{
			num3 += (float)(padding.left + padding.right) * num2;
		}
		else if (direction == Direction.Vertical)
		{
			num3 += (float)(padding.top + padding.bottom) * num2;
		}
		if (Mathf.Abs(num3 - m_SizeFilled) < 1f)
		{
			return;
		}
		m_SizeFilled = num3;
		float num7 = viewRect.rect.size.get_Item(num) + contentSpacing * num2 + GetExtraFillSize();
		while (m_SizeFilled < num7)
		{
			float num8 = (reverseDirection ? NewItemAtStart() : NewItemAtEnd());
			if (num8 <= 0f)
			{
				num8 = (reverseDirection ? NewItemAtEnd() : NewItemAtStart());
				if (num8 <= 0f)
				{
					break;
				}
			}
			m_SizeFilled += num8;
		}
		if (!ApplyCustomRefreshContentSize(num))
		{
			m_Content.SetSizeWithCurrentAnchors((num != 0) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal, m_SizeFilled / num2);
		}
		UpdateBounds(updateItems: true);
		UpdateScrollbars(Vector2.zero);
	}

	protected virtual float GetSizeWithoutCell()
	{
		if (m_usingCells.Count <= 0)
		{
			return 0f;
		}
		return GetSize(m_usingCells.get_Item(0));
	}

	protected virtual float GetExtraFillSize()
	{
		return 0f;
	}

	protected virtual bool ApplyCustomRefreshContentSize(int axis)
	{
		return false;
	}

	protected virtual bool IsLoopingEnabled()
	{
		return false;
	}

	protected virtual int CalcRetainNum()
	{
		float num = 0f;
		float sizeWithoutCell = GetSizeWithoutCell();
		if (sizeWithoutCell <= 0f)
		{
			return 0;
		}
		if (direction == Direction.Vertical)
		{
			num = viewRect.rect.height;
		}
		else if (direction == Direction.Horizontal)
		{
			num = viewRect.rect.width;
		}
		return Mathf.CeilToInt(num / sizeWithoutCell) * contentConstraintCount;
	}

	protected virtual float CalcFilledSizeByCellNum(int cellNum)
	{
		float num = (float)Mathf.CeilToInt((float)cellNum / (float)contentConstraintCount) * GetSizeWithoutCell();
		if (direction == Direction.Horizontal)
		{
			num += (float)(padding.left + padding.right);
		}
		else if (direction == Direction.Vertical)
		{
			num += (float)(padding.top + padding.bottom);
		}
		return num;
	}

	protected void RefreshCellsOnRectSizeChange()
	{
		if (!IsActive() || m_DuringRefreshing)
		{
			return;
		}
		CanvasUpdateRegistry.instance.MarkScrollActive();
		int num = CalcRetainNum();
		if (num < 0)
		{
			return;
		}
		if (totalCount > 0)
		{
			num = Mathf.Clamp(num, 0, totalCount);
		}
		int count = m_usingCells.Count;
		if (reverseDirection)
		{
			for (int i = 0; i < m_usingCells.Count - num; i++)
			{
				StoreCellForReuse(m_usingCells.get_Item(i), i);
			}
		}
		else
		{
			for (int num2 = m_usingCells.Count - 1; num2 >= num; num2--)
			{
				StoreCellForReuse(m_usingCells.get_Item(num2), num2);
			}
		}
		int num3 = 0;
		int num4 = 0;
		if (m_usingCells.Count > 0)
		{
			num3 = m_usingCells.get_Item(0).id;
			num4 = m_usingCells.get_Item(m_usingCells.Count - 1).id + 1;
		}
		itemTypeStart = (itemTypeEnd = (reverseDirection ? (num3 - 1) : num4));
		if (num > count)
		{
			m_RefreshingTypeIsReload = true;
			m_LoadedCellNum = m_usingCells.Count;
			m_Offset = m_usingCells.Count;
			m_FillViewRect = true;
			m_DuringRefreshing = false;
			RefreshCellsByCount(forceSync: true);
		}
		if (reverseDirection)
		{
			itemTypeEnd = Mathf.Max(itemTypeEnd, num4);
		}
		else
		{
			itemTypeStart = Mathf.Min(itemTypeStart, num3);
		}
	}

	protected void InternalRefreshCells(bool isReload, int offset = 0, bool fillViewRect = true, bool reverse = false)
	{
		StopMovement();
		CanvasUpdateRegistry.instance.MarkScrollActive();
		if (isReload)
		{
			if (!IsLoopingEnabled() && totalCount > 0)
			{
				offset = Mathf.Clamp(offset, 0, totalCount - 1);
			}
			else if (totalCount == 0)
			{
				itemTypeStart = 0;
			}
			itemTypeStart = (reverseDirection ? (totalCount - offset) : offset);
			if (reverse)
			{
				itemTypeStart++;
			}
			itemTypeEnd = itemTypeStart;
		}
		else
		{
			if (!IsLoopingEnabled() && totalCount > 0)
			{
				itemTypeStart = Mathf.Clamp(itemTypeStart, 0, totalCount - 1);
			}
			else if (totalCount == 0)
			{
				itemTypeStart = 0;
			}
			itemTypeEnd = itemTypeStart;
		}
		if (!IsLoopingEnabled() && totalCount >= 0)
		{
			_ = itemTypeStart % contentConstraintCount;
		}
		StoreAllCellsForReuse();
		m_RefreshingTypeIsReload = isReload;
		m_LoadedCellNum = 0;
		if (direction == Direction.Horizontal)
		{
			m_SizeFilled = (float)(padding.left + padding.right) * m_Content.localScale.x;
		}
		else if (direction == Direction.Vertical)
		{
			m_SizeFilled = (float)(padding.top + padding.bottom) * m_Content.localScale.y;
		}
		m_Offset = offset;
		m_FillViewRect = fillViewRect;
		m_DuringRefreshing = true;
		curFrameLoadTime = 0f;
		RefreshCellsByCount(forceSync: false, reverse);
		RefreshContentPivot(IsLoopingEnabled() || m_LoadedCellNum < totalCount);
		if (Application.isPlaying)
		{
			SetDirty();
		}
		else
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			EnsureLayoutHasRebuilt();
		}
		if (ShouldUpdateDisplay())
		{
			UpdateDisplay();
		}
	}

	public void FocusItemIndex(int offset = 0, bool force = false, bool immediately = false)
	{
		int num = offset / contentConstraintCount * contentConstraintCount;
		if (!IsLoopingEnabled())
		{
			num = Mathf.Clamp(num, 0, totalCount - 1);
		}
		if (num != m_Offset || force)
		{
			if (!m_DuringRefreshing || m_NeedReload || m_NeedRefresh)
			{
				ReloadData(num, fillViewRect: true, immediately);
				return;
			}
			StopAllCoroutines();
			StartCoroutine(ReloadDataItor(num));
		}
	}

	public void FocusItemIndexLast(int offset = 0, bool force = false, bool immediately = false)
	{
		int num = offset / contentConstraintCount * contentConstraintCount;
		if (!IsLoopingEnabled())
		{
			num = Mathf.Clamp(num, 0, totalCount - 1);
		}
		if (!m_DuringRefreshing || m_NeedReload || m_NeedRefresh)
		{
			ReloadData(num, fillViewRect: true, immediately, reverse: true);
			return;
		}
		StopAllCoroutines();
		StartCoroutine(ReloadDataItor(num, reverse: true));
	}

	private IEnumerator ReloadDataItor(int offset, bool reverse = false)
	{
		yield return new WaitUntil(() => !m_DuringRefreshing);
		if (!reverse)
		{
			ScrollToCell(offset, 1000f);
		}
		else
		{
			ScrollToCell(offset, 1000f, SnapAlign.End);
		}
	}

	public void ReloadData(int offset = 0, bool fillViewRect = true, bool refreshImmediately = false, bool reverse = false)
	{
		m_NeedReload = true;
		m_ReloadParam_Offset = offset;
		m_ReloadParam_FillViewRect = fillViewRect;
		m_ReloadParam_Reverse = reverse;
		StoreAllCellsForReuse();
		if (refreshImmediately)
		{
			Update();
		}
	}

	private void PlayFrameLoadAnim(LTableViewCell newItem)
	{
		if (!(newItem == null))
		{
			curFrameLoader?.PlayItemAnim(newItem.gameObject, (float duration) =>
			{
				lastFrameLoadAnimFinish = curFrameLoadTime + duration;
			});
		}
	}

	private int GetInsertPos(int index)
	{
		int result = -1;
		foreach (LTableViewCell usingCell in usingCells)
		{
			if (usingCell.id == index)
			{
				result = usingCell.transform.GetSiblingIndex();
			}
		}
		if (usingCells.Count == index)
		{
			if (usingCells.Count == 0)
			{
				result = 0;
			}
			else
			{
				int index2 = usingCells.Count - 1;
				result = usingCells.get_Item(index2).transform.GetSiblingIndex() + 1;
			}
		}
		return result;
	}

	private void UpdateItemIndexAdd()
	{
		foreach (LTableViewCell usingCell in usingCells)
		{
			usingCell.id++;
		}
	}

	private void UpdateItemIndexAdd(int index)
	{
		int num = index;
		foreach (LTableViewCell usingCell in usingCells)
		{
			usingCell.id = num++;
		}
	}

	private void UpdateCellItemRemove()
	{
		foreach (LTableViewCell usingCell in usingCells)
		{
			usingCell.id--;
		}
	}

	private void UpdateCellItemRemove(int index)
	{
		foreach (LTableViewCell usingCell in usingCells)
		{
			if (usingCell.id > index)
			{
				usingCell.id--;
			}
		}
	}

	public bool RefreshItemByIndex(int index)
	{
		if (index < 0 || index >= totalCount)
		{
			MJLog.LogError("index:{0} is out of range", index);
			return false;
		}
		if (index >= itemTypeStart && index <= itemTypeEnd)
		{
			LTableViewCell lTableViewCell = usingCells.Find((LTableViewCell x) => x.id == index);
			if (lTableViewCell == null)
			{
				return false;
			}
			cellOnRefreshDelegate?.Invoke(lTableViewCell);
			return true;
		}
		return false;
	}

	public LTableViewCell GetItemByIndex(int index)
	{
		if (index < 0 || index >= totalCount)
		{
			MJLog.LogError("index:{0} is out of range", index);
			return null;
		}
		if (index >= itemTypeStart && index <= itemTypeEnd)
		{
			return usingCells.Find((LTableViewCell x) => x.id == index);
		}
		return null;
	}

	public bool AddItemByIndex(int index)
	{
		return AddItemByIndex(index, scrollToItem: true);
	}

	public bool AddItemByIndex(int index, bool scrollToItem)
	{
		if (index < 0 || index > totalCount)
		{
			MJLog.LogError("index:{0} is out of range", index);
			return false;
		}
		if (index >= itemTypeStart && index <= itemTypeEnd)
		{
			LTableViewCell lTableViewCell = usingCells.Find((LTableViewCell cell) => cell.id == index);
			LTableViewCell lTableViewCell2 = ((lTableViewCell == null && usingCells.Count > 0) ? usingCells.get_Item(usingCells.Count - 1) : null);
			int num = GetInsertPos(index);
			if (num >= 0)
			{
				float b = 0f;
				LTableViewCell lTableViewCell3 = InstantiateNextItem(index, isStart: true);
				if (lTableViewCell != null)
				{
					num = lTableViewCell.transform.GetSiblingIndex();
				}
				else if (lTableViewCell2 != null)
				{
					num = lTableViewCell2.transform.GetSiblingIndex() + 1;
				}
				lTableViewCell3.transform.SetSiblingIndex(num);
				b = Mathf.Max(GetSize(lTableViewCell3), b);
				PlayFrameLoadAnim(lTableViewCell3);
				itemTypeEnd++;
				totalCount++;
				UpdateItemIndexAdd(itemTypeStart);
				if (totalCount % contentConstraintCount == 0)
				{
					threshold = Mathf.Max(threshold, b);
					if (!reverseDirection && index == itemTypeStart)
					{
						Vector2 vector = GetVector(b);
						content.anchoredPosition += vector;
						m_PrevPosition += vector;
						m_ContentStartPosition += vector;
					}
					curveDirty = true;
					LayoutRebuilder.ForceRebuildLayoutImmediate(content);
					UpdateBounds(updateItems: true);
					if (scrollToItem)
					{
						ScrollToCell(index, 10000f);
					}
				}
			}
			else if (index == itemTypeEnd)
			{
				totalCount++;
			}
		}
		else if (index < itemTypeStart)
		{
			totalCount++;
			if (contentConstraintCount == 1)
			{
				itemTypeStart++;
				itemTypeEnd++;
				UpdateItemIndexAdd();
			}
			else
			{
				ReloadData(index, fillViewRect: true, refreshImmediately: true);
			}
		}
		else if (index > itemTypeEnd)
		{
			totalCount++;
		}
		return true;
	}

	public bool RemoveItemByIndex(int index)
	{
		if (index < 0 || index >= totalCount)
		{
			MJLog.LogError("index:{0} is out of range", index);
			return false;
		}
		if (index >= itemTypeStart && index <= itemTypeEnd)
		{
			int num = m_usingCells.FindIndex((LTableViewCell x) => x.id == index);
			if (num >= 0)
			{
				LTableViewCell cell = m_usingCells.get_Item(num);
				StoreCellForReuse(cell, num);
				if (itemTypeEnd == totalCount)
				{
					totalCount--;
					itemTypeEnd--;
					UpdateCellItemRemove(index);
				}
				else
				{
					totalCount--;
					LTableViewCell lTableViewCell = InstantiateNextItem(itemTypeEnd, isStart: false);
					if (reverseDirection)
					{
						lTableViewCell.transform.SetAsFirstSibling();
					}
					else
					{
						lTableViewCell.transform.SetAsLastSibling();
					}
					UpdateCellItemRemove(index);
				}
			}
		}
		else if (index < itemTypeStart)
		{
			totalCount--;
			if (contentConstraintCount == 1)
			{
				itemTypeStart--;
				itemTypeEnd--;
				UpdateCellItemRemove();
			}
			else
			{
				ReloadData(index, fillViewRect: true, refreshImmediately: true);
			}
		}
		else if (index > itemTypeEnd)
		{
			totalCount--;
		}
		return true;
	}

	protected float NewItemAtStart()
	{
		if (!IsLoopingEnabled() && totalCount >= 0 && itemTypeStart - contentConstraintCount < 0)
		{
			return 0f;
		}
		float num = 0f;
		int num2 = contentConstraintCount;
		for (int i = 0; i < num2; i++)
		{
			itemTypeStart--;
			LTableViewCell lTableViewCell = InstantiateNextItem(itemTypeStart, isStart: true);
			lTableViewCell.transform.SetAsFirstSibling();
			num = Mathf.Max(GetSize(lTableViewCell), num);
			m_LoadedCellNum++;
			PlayFrameLoadAnim(lTableViewCell);
		}
		threshold = Mathf.Max(threshold, num);
		if (!reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition += vector;
			m_PrevPosition += vector;
			m_ContentStartPosition += vector;
		}
		curveDirty = true;
		if (displayData != null && displayData.Count > 0)
		{
			m_DisplayDirtyNextFrame = true;
			m_HasRebuiltLayout = false;
		}
		return num;
	}

	protected float DeleteItemAtStart()
	{
		if (((m_Dragging || m_Velocity != Vector2.zero) && !IsLoopingEnabled() && totalCount >= 0 && itemTypeEnd >= totalCount - 1) || m_usingCells.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(0);
			num = Mathf.Max(GetSize(lTableViewCell), num);
			StoreCellForReuse(lTableViewCell, 0);
			itemTypeStart++;
			if (m_usingCells.Count == 0)
			{
				break;
			}
		}
		if (!reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition -= vector;
			m_PrevPosition -= vector;
			m_ContentStartPosition -= vector;
		}
		curveDirty = true;
		return num;
	}

	protected float NewItemAtEnd()
	{
		if (!IsLoopingEnabled() && totalCount >= 0 && itemTypeEnd >= totalCount)
		{
			return 0f;
		}
		float num = 0f;
		int num2 = contentConstraintCount - m_usingCells.Count % contentConstraintCount;
		for (int i = 0; i < num2; i++)
		{
			LTableViewCell lTableViewCell = InstantiateNextItem(itemTypeEnd, isStart: false);
			lTableViewCell.transform.SetAsLastSibling();
			num = Mathf.Max(GetSize(lTableViewCell), num);
			itemTypeEnd++;
			m_LoadedCellNum++;
			PlayFrameLoadAnim(lTableViewCell);
			if (!IsLoopingEnabled() && totalCount >= 0 && itemTypeEnd >= totalCount)
			{
				break;
			}
		}
		threshold = Mathf.Max(threshold, num);
		if (reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition -= vector;
			m_PrevPosition -= vector;
			m_ContentStartPosition -= vector;
		}
		curveDirty = true;
		if (displayData != null && displayData.Count > 0)
		{
			m_DisplayDirtyNextFrame = true;
			m_HasRebuiltLayout = false;
		}
		return num;
	}

	protected float DeleteItemAtEnd()
	{
		if (((m_Dragging || m_Velocity != Vector2.zero) && !IsLoopingEnabled() && totalCount >= 0 && itemTypeStart < contentConstraintCount) || m_usingCells.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			int num2 = m_usingCells.Count - 1;
			LTableViewCell lTableViewCell = m_usingCells.get_Item(num2);
			num = Mathf.Max(GetSize(lTableViewCell), num);
			StoreCellForReuse(lTableViewCell, num2);
			itemTypeEnd--;
			if (itemTypeEnd % contentConstraintCount == 0 || m_usingCells.Count == 0)
			{
				break;
			}
		}
		if (reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition += vector;
			m_PrevPosition += vector;
			m_ContentStartPosition += vector;
		}
		curveDirty = true;
		return num;
	}

	protected abstract LTableViewCell InstantiateNextItem(int itemIdx, bool isStart);

	protected void OnUseItem(LTableViewCell cell, bool isStart, int itemIdx)
	{
		if (isStart)
		{
			m_usingCells.Insert(itemIdx - itemTypeStart, cell);
		}
		else
		{
			m_usingCells.Add(cell);
		}
	}

	private void StoreAllCellsForReuse()
	{
		for (int num = m_usingCells.Count - 1; num >= 0; num--)
		{
			StoreCellForReuse(m_usingCells.get_Item(num), num);
		}
	}

	private void StoreCellForReuse(LTableViewCell cell, int usingCellIdx)
	{
		string text = cell.reuseIdentifier;
		if (text == null)
		{
			text = "";
		}
		InitReusableCells();
		if (!m_reusableCells.ContainsKey(text))
		{
			m_reusableCells.Add(text, new LinkedList<LTableViewCell>());
		}
		m_reusableCells.get_Item(text).AddFirst(cell);
		m_usingCells.RemoveAt(usingCellIdx);
		ApplyHide(cell.gameObject);
		CellOnUnuse(cell);
		cellOnUnuseDelegate?.Invoke(cell);
		onCellUnuse.Invoke(cell.id);
		cell.Unused(this);
		UnUseItemCall();
	}

	private void InitReusableCells()
	{
	}

	public LTableViewCell GetReusableCell(string reuseIdentifier)
	{
		if (reuseIdentifier == null)
		{
			reuseIdentifier = "";
		}
		InitReusableCells();
		if (!m_reusableCells.TryGetValue(reuseIdentifier, out var value))
		{
			return null;
		}
		if (value.Count == 0)
		{
			return null;
		}
		LTableViewCell value2 = value.First.Value;
		value.RemoveFirst();
		return value2;
	}

	protected virtual void CellOnUse(LTableViewCell cell, bool isStart, bool isReload)
	{
	}

	protected virtual void CellOnUnuse(LTableViewCell cell)
	{
	}

	public virtual void Rebuild(CanvasUpdate executing)
	{
		if (executing == CanvasUpdate.Prelayout)
		{
			UpdateCachedData();
		}
		if (executing == CanvasUpdate.PostLayout)
		{
			UpdateBounds();
			UpdateScrollbars(Vector2.zero);
			UpdatePrevData();
			m_HasRebuiltLayout = true;
		}
	}

	public virtual void LayoutComplete()
	{
	}

	public virtual void GraphicUpdateComplete()
	{
	}

	private void UpdateCachedData()
	{
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if ((bool)m_Scrollbar)
		{
			m_Scrollbar.onValueChanged.AddListener(SetNormalizedPosition);
		}
		if (m_DuringRefreshing)
		{
			InternalRefreshCells(isReload: true);
		}
		CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
	}

	protected override void OnDisable()
	{
		CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
		if ((bool)m_Scrollbar)
		{
			m_Scrollbar.onValueChanged.RemoveListener(SetNormalizedPosition);
		}
		if (!m_DuringRefreshing && Time.time - lastFrameLoadAnimFinish < 0.01f)
		{
			m_DuringRefreshing = true;
		}
		m_HasRebuiltLayout = false;
		m_Velocity = Vector2.zero;
		ResetDragPointer();
		LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		base.OnDisable();
	}

	protected virtual void OnApplicationFocus(bool hasFocus)
	{
		if (!hasFocus)
		{
			CancelInterruptedDrag();
		}
	}

	protected virtual void OnApplicationPause(bool isPaused)
	{
		if (isPaused)
		{
			CancelInterruptedDrag();
		}
	}

	private void ResetDragPointer()
	{
		m_Dragging = false;
		m_DragPointerId = null;
		m_DragPointerEventData = null;
		m_DragInputModule = null;
	}

	private void CancelInterruptedDrag()
	{
		if (m_DragPointerId.HasValue)
		{
			ResetDragPointer();
			m_Velocity = Vector2.zero;
			rectOnEndDrag?.Invoke();
		}
	}

	private void CancelInvalidDragPointer()
	{
		if (m_DragPointerId.HasValue && IsDragInputInvalid())
		{
			CancelInterruptedDrag();
		}
	}

	private bool IsDragInputInvalid()
	{
		if (m_DragPointerEventData == null)
		{
			return true;
		}
		if (m_DragPointerId.HasValue && m_DragPointerEventData.pointerId != m_DragPointerId.Value)
		{
			return true;
		}
		if ((object)m_DragInputModule != null)
		{
			if (m_DragInputModule == null || !m_DragInputModule.isActiveAndEnabled)
			{
				return true;
			}
			if (m_DragPointerEventData.currentInputModule != m_DragInputModule)
			{
				return true;
			}
		}
		if (m_DragPointerEventData is ExtendedPointerEventData extendedPointerEventData)
		{
			if (extendedPointerEventData.device != null)
			{
				return !extendedPointerEventData.device.added;
			}
			return true;
		}
		return false;
	}

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return m_Content != null;
		}
		return false;
	}

	private void EnsureLayoutHasRebuilt()
	{
		if (!m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
		{
			Canvas.ForceUpdateCanvases();
		}
	}

	public virtual void StopMovement()
	{
		m_Velocity = Vector2.zero;
		StopAllCoroutines();
	}

	public virtual void OnScroll(PointerEventData data)
	{
		if (disableScroll || !IsActive())
		{
			return;
		}
		EnsureLayoutHasRebuilt();
		UpdateBounds();
		Vector2 scrollDelta = data.scrollDelta;
		scrollDelta.y *= -1f;
		if (direction == Direction.Vertical)
		{
			if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
			{
				scrollDelta.y = scrollDelta.x;
			}
			scrollDelta.x = 0f;
		}
		if (direction == Direction.Horizontal)
		{
			if (Mathf.Abs(scrollDelta.y) > Mathf.Abs(scrollDelta.x))
			{
				scrollDelta.x = scrollDelta.y;
			}
			scrollDelta.y = 0f;
		}
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		anchoredPosition += scrollDelta * m_ScrollSensitivity;
		if (m_MovementType == MovementType.Clamped)
		{
			anchoredPosition += CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
		}
		bool dragging = m_Dragging;
		m_Dragging = true;
		try
		{
			SetContentAnchoredPosition(anchoredPosition);
		}
		finally
		{
			m_Dragging = dragging;
		}
		UpdateBounds();
	}

	public virtual void OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			if (m_DragPointerId == eventData.pointerId)
			{
				CancelInterruptedDrag();
			}
			else
			{
				CancelInvalidDragPointer();
			}
			if (disableScroll && CancelDragWhenScrollDisabled && eventData.pointerDrag == gameObject)
			{
				eventData.pointerDrag = null;
			}
			else if (!m_DragPointerId.HasValue)
			{
				m_Velocity = Vector2.zero;
			}
		}
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			CancelInvalidDragPointer();
			if (!disableScroll && !m_DragPointerId.HasValue && IsActive())
			{
				StopMovement();
				UpdateBounds();
				m_PointerStartLocalCursor = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out m_PointerStartLocalCursor);
				m_ContentStartPosition = m_Content.anchoredPosition;
				m_DragPointerId = eventData.pointerId;
				m_DragPointerEventData = eventData;
				m_DragInputModule = eventData.currentInputModule;
				m_Dragging = true;
				rectOnBeginDrag?.Invoke();
			}
		}
	}

	protected bool IsActiveDragPointer(PointerEventData eventData)
	{
		if (eventData != null && m_Dragging && m_DragPointerId.HasValue && m_DragPointerId.Value == eventData.pointerId)
		{
			return eventData.button == PointerEventData.InputButton.Left;
		}
		return false;
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (!IsActiveDragPointer(eventData))
		{
			return;
		}
		ResetDragPointer();
		if (!disableScroll)
		{
			if (m_Snap)
			{
				SnapToCell(snapAction);
			}
			rectOnEndDrag?.Invoke();
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (disableScroll || !IsActiveDragPointer(eventData) || !IsActive())
		{
			return;
		}
		m_InertiaClose = false;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out var localPoint))
		{
			return;
		}
		UpdateBounds();
		Vector2 vector = localPoint - m_PointerStartLocalCursor;
		Vector2 vector2 = m_ContentStartPosition + vector;
		Vector2 vector3 = CalculateOffset(vector2 - m_Content.anchoredPosition);
		vector2 += vector3;
		if (m_MovementType == MovementType.Elastic)
		{
			if (vector3.x != 0f)
			{
				vector2.x -= RubberDelta(vector3.x, m_ViewBounds.size.x) * rubberScale;
			}
			if (vector3.y != 0f)
			{
				vector2.y -= RubberDelta(vector3.y, m_ViewBounds.size.y) * rubberScale;
			}
		}
		SetContentAnchoredPosition(vector2);
	}

	protected virtual void SetContentAnchoredPosition(Vector2 position)
	{
		if (direction == Direction.Vertical)
		{
			position.x = m_Content.anchoredPosition.x;
		}
		if (direction == Direction.Horizontal)
		{
			position.y = m_Content.anchoredPosition.y;
		}
		position = SnapContentPositionToPixels(position);
		if (position != m_Content.anchoredPosition)
		{
			CanvasUpdateRegistry.instance.MarkScrollActive();
			m_Content.anchoredPosition = position;
			curveDirty = true;
			UpdateBounds(updateItems: true);
		}
	}

	private Vector2 SnapContentPositionToPixels(Vector2 position)
	{
		if (!m_PixelPerfectScrolling || m_Content == null || m_Content.parent == null)
		{
			return position;
		}
		Canvas canvas = GetComponentInParent<Canvas>()?.rootCanvas;
		if (canvas == null || canvas.renderMode == RenderMode.WorldSpace)
		{
			return position;
		}
		Camera worldCamera = canvas.worldCamera;
		Transform parent = m_Content.parent;
		Vector3 position2 = ((direction == Direction.Vertical) ? Vector3.up : Vector3.right);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(worldCamera, parent.TransformPoint(Vector3.zero));
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(worldCamera, parent.TransformPoint(position2));
		float num = ((direction == Direction.Vertical) ? (vector2.y - vector.y) : (vector2.x - vector.x));
		if (Mathf.Approximately(num, 0f))
		{
			return position;
		}
		Vector2 vector3 = RectTransformUtility.WorldToScreenPoint(worldCamera, m_Content.position);
		int index = (int)direction;
		float num2 = ((direction == Direction.Vertical) ? vector3.y : vector3.x) + (position.get_Item(index) - m_Content.anchoredPosition.get_Item(index)) * num;
		position.get_Item(index) += (Mathf.Round(num2) - num2) / num;
		return position;
	}

	public void EditorUpdate()
	{
		_ = Application.isPlaying;
	}

	protected virtual void Update()
	{
		if (m_NeedReload)
		{
			InternalRefreshCells(isReload: true, m_ReloadParam_Offset, m_ReloadParam_FillViewRect, m_ReloadParam_Reverse);
			m_NeedReload = false;
			m_NeedRefresh = false;
		}
		else if (m_NeedRefresh)
		{
			InternalRefreshCells(isReload: false);
			m_NeedReload = false;
			m_NeedRefresh = false;
		}
		if (HasRectChangedSignificantly(viewRect, m_lastViewRect))
		{
			m_lastViewRect = viewRect.rect.size;
			RefreshCellsByCount();
		}
	}

	protected virtual void LateUpdate()
	{
		CancelInvalidDragPointer();
		if (!m_Content)
		{
			return;
		}
		if (LoadCellInBatches && m_DuringRefreshing)
		{
			RefreshCellsByCount();
		}
		else
		{
			if (!float.IsNaN(m_ToHorizontalNormalizedPosition))
			{
				SetNormalizedPosition(m_ToHorizontalNormalizedPosition, Direction.Horizontal);
			}
			if (!float.IsNaN(m_ToVerticalNormalizedPosition))
			{
				SetNormalizedPosition(m_ToVerticalNormalizedPosition, Direction.Vertical);
			}
		}
		if (m_DimensionsChanged)
		{
			RefreshCellsOnRectSizeChange();
			m_DimensionsChanged = false;
		}
		EnsureLayoutHasRebuilt();
		UpdateScrollbarVisibility();
		UpdateBounds();
		if (m_UpdateItemsFillPending && !m_DuringRefreshing)
		{
			m_UpdateItemsFillPending = false;
			UpdateBounds(updateItems: true);
		}
		if (m_DisplayDirtyNextFrame)
		{
			m_DisplayDirtyNextFrame = false;
			if (ShouldUpdateDisplay())
			{
				UpdateDisplay();
			}
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Vector2 offset = CalculateOffset(Vector2.zero);
		offset = AdjustOffsetBeforeScrollPhysics(offset);
		if (!m_Dragging && (offset != Vector2.zero || m_Velocity != Vector2.zero))
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			for (int i = 0; i < 2; i++)
			{
				if (m_MovementType == MovementType.Elastic && offset.get_Item(i) != 0f)
				{
					float smoothTime = (m_RefreshDirtyMark ? 0f : m_Elasticity);
					float currentVelocity = m_Velocity.get_Item(i);
					anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + offset.get_Item(i), ref currentVelocity, smoothTime, float.PositiveInfinity, unscaledDeltaTime));
					m_Velocity.set_Item(i, currentVelocity);
					if (Mathf.Abs(m_Velocity.get_Item(i)) < 1f)
					{
						m_Velocity.set_Item(i, 0f);
					}
				}
				else if (m_Inertia)
				{
					if (!m_InertiaClose)
					{
						m_Velocity.get_Item(i) *= Mathf.Pow(m_DecelerationRate, unscaledDeltaTime);
						if (Mathf.Abs(m_Velocity.get_Item(i)) < 1f)
						{
							m_Velocity.set_Item(i, 0f);
						}
						anchoredPosition.get_Item(i) += m_Velocity.get_Item(i) * unscaledDeltaTime;
					}
				}
				else
				{
					m_Velocity.set_Item(i, 0f);
				}
			}
			if (m_Velocity != Vector2.zero || m_MovementType != MovementType.Elastic)
			{
				bool flag = m_MovementType == MovementType.Elastic && (!float.IsNaN(m_ToHorizontalNormalizedPosition) || !float.IsNaN(m_ToVerticalNormalizedPosition));
				if ((m_MovementType == MovementType.Clamped) | flag)
				{
					offset = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
					anchoredPosition += offset;
					m_Velocity = Vector2.zero;
				}
				SetContentAnchoredPosition(anchoredPosition);
			}
		}
		if (m_Dragging && m_Inertia)
		{
			Vector3 b = (m_Content.anchoredPosition - m_PrevPosition) / unscaledDeltaTime;
			m_Velocity = Vector3.Lerp(m_Velocity, b, unscaledDeltaTime * 10f);
		}
		bool flag2 = m_ViewBounds != m_PrevViewBounds;
		bool flag3 = CurrentLines != m_PrevCurrentLines || TotalLines != m_PrevTotalLines;
		if ((flag2 | flag3) || m_ContentBounds != m_PrevContentBounds || m_Content.anchoredPosition != m_PrevPosition)
		{
			UpdateScrollbars(offset);
			m_OnValueChanged.Invoke(normalizedPosition);
			UpdatePrevData();
			if (ShouldUpdateDisplay())
			{
				UpdateDisplay();
			}
		}
		m_ToHorizontalNormalizedPosition = float.NaN;
		m_ToVerticalNormalizedPosition = float.NaN;
		m_RefreshDirtyMark = false;
		if (m_RecalcFilledSizeFrame >= 0 && Time.frameCount > m_RecalcFilledSizeFrame && !m_DuringRefreshing)
		{
			m_RecalcFilledSizeFrame = -1;
			StartCoroutine(RecalculateFilledSizeCoroutine());
		}
	}

	protected virtual void BeforeUpdateBounds()
	{
	}

	protected virtual Vector2 AdjustOffsetBeforeScrollPhysics(Vector2 offset)
	{
		return offset;
	}

	protected virtual bool ShouldUpdateDisplay()
	{
		return true;
	}

	protected virtual float GetCenterSnapBoundsExpandSize(float viewSize, float itemSize)
	{
		return (viewSize + itemSize) / 2f;
	}

	private void UpdateDisplay()
	{
		if (m_DisplayDirtyNextFrame)
		{
			return;
		}
		int num = 0;
		for (int i = itemTypeStart; i < itemTypeEnd; i++)
		{
			if (num < usingCells.Count && !(usingCells.get_Item(num).content == null))
			{
				Bounds bounds4Item = GetBounds4Item(i);
				float ratio = ((direction == Direction.Vertical) ? Mathf.InverseLerp(m_ViewBounds.min.y, m_ViewBounds.max.y, bounds4Item.center.y) : Mathf.InverseLerp(m_ViewBounds.min.x, m_ViewBounds.max.x, bounds4Item.center.x));
				SetDisplay(usingCells.get_Item(num).content, ratio, m_ViewBounds.size);
				num++;
			}
		}
	}

	private void SnapToCell(Action<int> onSnapFinished = null)
	{
		BeforeUpdateBounds();
		int snapIndex = GetSnapIndex();
		snapIndex = AdjustSnapTargetIndex(snapIndex);
		snapIndex = Mathf.Clamp(snapIndex, itemTypeStart, itemTypeEnd - 1);
		ScrollToCell(snapIndex, m_SnapLerp, null, onSnapFinished);
	}

	public float GetBoundaryPaddingInset(int index, SnapAlign align)
	{
		if (IsLoopingEnabled())
		{
			return 0f;
		}
		int num = Mathf.Max(1, contentConstraintCount);
		switch (align)
		{
		case SnapAlign.Start:
			if (index >= 0 && index < num)
			{
				return GetPaddingAtStartSide() * m_Content.localScale.get_Item((int)direction);
			}
			break;
		case SnapAlign.End:
			if (totalCount > 0 && index >= (totalCount - 1) / num * num)
			{
				return GetPaddingAtEndSide() * m_Content.localScale.get_Item((int)direction);
			}
			break;
		}
		return 0f;
	}

	private float GetPaddingAtStartSide()
	{
		if (direction == Direction.Vertical)
		{
			return reverseDirection ? padding.bottom : padding.top;
		}
		return reverseDirection ? padding.right : padding.left;
	}

	private float GetPaddingAtEndSide()
	{
		if (direction == Direction.Vertical)
		{
			return reverseDirection ? padding.top : padding.bottom;
		}
		return reverseDirection ? padding.left : padding.right;
	}

	private float GetRemainDistanceToStartBound(Bounds firstBounds)
	{
		float num = ((m_Content != null) ? m_Content.localScale.get_Item((int)direction) : 1f);
		return ((direction == Direction.Vertical) ? (firstBounds.max.y - m_ViewBounds.max.y) : (m_ViewBounds.min.x - firstBounds.min.x)) + GetPaddingAtStartSide() * num;
	}

	private float GetRemainDistanceToEndBound(Bounds lastBounds)
	{
		float num = ((m_Content != null) ? m_Content.localScale.get_Item((int)direction) : 1f);
		return ((direction == Direction.Vertical) ? (m_ViewBounds.min.y - lastBounds.min.y) : (lastBounds.max.x - m_ViewBounds.max.x)) + GetPaddingAtEndSide() * num;
	}

	private float GetAlignOffset(Bounds view, Bounds item, SnapAlign align, int index)
	{
		float boundaryPaddingInset = GetBoundaryPaddingInset(index, align);
		if (direction == Direction.Vertical)
		{
			switch (align)
			{
			case SnapAlign.Start:
				if (!reverseDirection)
				{
					return view.max.y - boundaryPaddingInset - item.max.y;
				}
				return view.min.y + boundaryPaddingInset - item.min.y;
			case SnapAlign.Center:
				return view.center.y - item.center.y;
			case SnapAlign.End:
				if (!reverseDirection)
				{
					return view.min.y + boundaryPaddingInset - item.min.y;
				}
				return view.max.y - boundaryPaddingInset - item.max.y;
			}
		}
		else
		{
			switch (align)
			{
			case SnapAlign.Start:
				if (!reverseDirection)
				{
					return item.min.x - (view.min.x + boundaryPaddingInset);
				}
				return item.max.x - (view.max.x - boundaryPaddingInset);
			case SnapAlign.Center:
				return item.center.x - view.center.x;
			case SnapAlign.End:
				if (!reverseDirection)
				{
					return item.max.x - (view.max.x - boundaryPaddingInset);
				}
				return item.min.x - (view.min.x + boundaryPaddingInset);
			}
		}
		return 0f;
	}

	public int GetSnapIndex(bool findFarthest = false)
	{
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		float num = m_Velocity.get_Item((int)direction);
		float num2 = float.MaxValue;
		int num3 = 0;
		float num4 = 0f;
		int num5 = 0;
		if (num != 0f)
		{
			num5 = (((num < 0f) ^ (direction == Direction.Vertical)) ? 1 : (-1));
		}
		for (int i = itemTypeStart; i < itemTypeEnd; i++)
		{
			Bounds bounds4Item = GetBounds4Item(i);
			float num6 = 0f;
			if (m_SnapToCenter)
			{
				num6 = ((direction != Direction.Vertical) ? (bounds4Item.center.x - m_ViewBounds.center.x) : (bounds4Item.center.y - m_ViewBounds.center.y));
			}
			else if (direction == Direction.Vertical)
			{
				if (findFarthest)
				{
					num6 = (reverseDirection ? (bounds4Item.max.y - m_ViewBounds.max.y) : (bounds4Item.min.y - m_ViewBounds.min.y));
				}
				else
				{
					num6 = (reverseDirection ? (bounds4Item.min.y - m_ViewBounds.min.y) : (bounds4Item.max.y - m_ViewBounds.max.y));
				}
			}
			else if (findFarthest)
			{
				num6 = (reverseDirection ? (bounds4Item.min.x - m_ViewBounds.min.x) : (bounds4Item.max.x - m_ViewBounds.max.x));
			}
			else
			{
				num6 = (reverseDirection ? (bounds4Item.max.x - m_ViewBounds.max.x) : (bounds4Item.min.x - m_ViewBounds.min.x));
			}
			float num7 = Mathf.Abs(num6);
			if (!(num7 < num2))
			{
				break;
			}
			num2 = num7;
			num3 = i;
			num4 = num6;
		}
		if (Mathf.Abs(num) > 1000f && ((num > 0f) ^ (num4 < 0f)))
		{
			num3 += num5;
		}
		return Mathf.Clamp(num3, itemTypeStart, itemTypeEnd - 1);
	}

	protected bool TryGetOffsetToAlignIndex(int index, SnapAlign snapAlign, out float offset, float extraOffset = 0f)
	{
		offset = 0f;
		if (itemTypeEnd <= itemTypeStart)
		{
			return false;
		}
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		Bounds bounds4Item = GetBounds4Item(index);
		if (bounds4Item.size == Vector3.zero)
		{
			return false;
		}
		offset = GetAlignOffset(m_ViewBounds, bounds4Item, snapAlign, extraOffset, index);
		return true;
	}

	private bool HasRectChangedSignificantly(RectTransform rt, Vector2 lastSize, float tolerance = 0.1f)
	{
		Vector2 size = rt.rect.size;
		if (!(Mathf.Abs(size.x - lastSize.x) > tolerance))
		{
			return Mathf.Abs(size.y - lastSize.y) > tolerance;
		}
		return true;
	}

	private void UpdatePrevData()
	{
		if (m_Content == null)
		{
			m_PrevPosition = Vector2.zero;
		}
		else
		{
			m_PrevPosition = m_Content.anchoredPosition;
		}
		m_PrevViewBounds = m_ViewBounds;
		m_PrevContentBounds = m_ContentBounds;
		m_PrevCurrentLines = CurrentLines;
		m_PrevTotalLines = TotalLines;
	}

	protected void UpdateScrollbars(Vector2 offset)
	{
		if (!m_Scrollbar)
		{
			return;
		}
		m_Scrollbar.onValueChanged.RemoveListener(SetNormalizedPosition);
		if (direction == Direction.Horizontal)
		{
			if (m_ContentBounds.size.x > 0f && totalCount > 0)
			{
				m_Scrollbar.size = Mathf.Clamp01((m_ViewBounds.size.x - Mathf.Abs(offset.x)) / m_ContentBounds.size.x * (float)CurrentLines / (float)TotalLines);
			}
			else
			{
				m_Scrollbar.size = 1f;
			}
			m_Scrollbar.value = horizontalNormalizedPosition;
		}
		if (direction == Direction.Vertical)
		{
			if (m_ContentBounds.size.y > 0f && totalCount > 0)
			{
				m_Scrollbar.size = Mathf.Clamp01((m_ViewBounds.size.y - Mathf.Abs(offset.y)) / m_ContentBounds.size.y * (float)CurrentLines / (float)TotalLines);
			}
			else
			{
				m_Scrollbar.size = 1f;
			}
			m_Scrollbar.value = verticalNormalizedPosition;
		}
		m_Scrollbar.onValueChanged.AddListener(SetNormalizedPosition);
	}

	private void SetNormalizedPosition(float value)
	{
		SetNormalizedPosition(value, direction);
	}

	private void SetNormalizedPosition(float value, Direction direction)
	{
		if (direction == this.direction)
		{
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			Vector3 localPosition = m_Content.localPosition;
			float num = localPosition.get_Item((int)direction);
			float num2 = m_ContentBounds.size.get_Item((int)direction) / (float)CurrentLines;
			float num3 = num2 * (float)TotalLines - m_ViewBounds.size.get_Item((int)direction);
			float num4 = value;
			if ((direction == Direction.Vertical) ^ reverseDirection)
			{
				num4 = 1f - value;
			}
			switch (direction)
			{
			case Direction.Horizontal:
			{
				float num7 = m_ViewBounds.min.x - num4 * num3;
				float num8 = m_ContentBounds.min.x - num2 * (float)StartLine;
				num += num7 - num8;
				break;
			}
			case Direction.Vertical:
			{
				float num5 = m_ViewBounds.max.y + num4 * num3;
				float num6 = m_ContentBounds.max.y + num2 * (float)StartLine;
				num += num5 - num6;
				break;
			}
			}
			if (Mathf.Abs(localPosition.get_Item((int)direction) - num) > 0.01f)
			{
				localPosition.set_Item((int)direction, num);
				m_Content.localPosition = localPosition;
				m_Velocity.set_Item((int)direction, 0f);
				UpdateBounds(updateItems: true);
			}
		}
	}

	private static float RubberDelta(float overStretching, float viewSize)
	{
		return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
	}

	protected override void OnRectTransformDimensionsChange()
	{
		m_DimensionsChanged = true;
		SetDirty();
	}

	public virtual void SetLayoutHorizontal()
	{
	}

	public virtual void SetLayoutVertical()
	{
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		m_ContentBounds = GetBounds();
	}

	private void UpdateScrollbarVisibility()
	{
		if ((bool)m_Scrollbar && m_ScrollbarVisibility != ScrollbarVisibility.Permanent && m_Scrollbar.gameObject.activeSelf != scrollingNeeded)
		{
			m_Scrollbar.gameObject.SetActive(scrollingNeeded);
		}
	}

	private void UpdateBounds(bool updateItems = false)
	{
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		BeforeUpdateBounds();
		m_ContentBounds = GetBounds();
		if (m_Content == null)
		{
			return;
		}
		if ((Application.isPlaying & updateItems) && UpdateItems(m_ViewBounds, m_ContentBounds))
		{
			ApplyCustomRefreshContentSize((int)direction);
			BeforeUpdateBounds();
			Canvas.ForceUpdateCanvases();
			m_ContentBounds = GetBounds();
		}
		Vector3 size = m_ContentBounds.size;
		Vector3 center = m_ContentBounds.center;
		Vector3 vector = m_ViewBounds.size - size;
		if (vector.x > 0f)
		{
			center.x -= vector.x * (m_Content.pivot.x - 0.5f);
			size.x = m_ViewBounds.size.x;
		}
		if (vector.y > 0f)
		{
			center.y -= vector.y * (m_Content.pivot.y - 0.5f);
			size.y = m_ViewBounds.size.y;
		}
		if (m_SnapToCenter && !IsLoopingEnabled() && totalCount > 0)
		{
			float sizeWithoutCell = GetSizeWithoutCell();
			if (sizeWithoutCell > 0f)
			{
				if (direction == Direction.Horizontal)
				{
					float centerSnapBoundsExpandSize = GetCenterSnapBoundsExpandSize(m_ViewBounds.size.x, sizeWithoutCell);
					size.x += centerSnapBoundsExpandSize;
				}
				else if (direction == Direction.Vertical)
				{
					float centerSnapBoundsExpandSize2 = GetCenterSnapBoundsExpandSize(m_ViewBounds.size.y, sizeWithoutCell);
					size.y += centerSnapBoundsExpandSize2;
				}
			}
		}
		m_ContentBounds.size = size;
		m_ContentBounds.center = center;
	}

	private Bounds GetBounds()
	{
		if (m_Content == null)
		{
			return default;
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = viewRect.worldToLocalMatrix;
		m_Content.GetWorldCorners(m_Corners);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(m_Corners[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	private Bounds GetBounds4Item(int index)
	{
		if (m_Content == null)
		{
			return default;
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = viewRect.worldToLocalMatrix;
		int num = index - itemTypeStart;
		if (num < 0 || num >= m_usingCells.Count)
		{
			return default;
		}
		RectTransform boundsRectForItem = GetBoundsRectForItem(num);
		if (boundsRectForItem == null)
		{
			return default;
		}
		boundsRectForItem.GetWorldCorners(m_Corners);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(m_Corners[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	protected virtual RectTransform GetBoundsRectForItem(int offset)
	{
		return m_usingCells.get_Item(offset).transform as RectTransform;
	}

	protected Vector2 CalculateOffset(Vector2 delta)
	{
		Vector2 zero = Vector2.zero;
		if (m_MovementType == MovementType.Unrestricted)
		{
			return zero;
		}
		if (m_MovementType == MovementType.Clamped)
		{
			if (IsLoopingEnabled())
			{
				return zero;
			}
			if (totalCount < 0)
			{
				return zero;
			}
			if (GetDimension(delta) < 0f && itemTypeStart > 0)
			{
				return zero;
			}
			if (GetDimension(delta) > 0f && itemTypeEnd < totalCount)
			{
				return zero;
			}
		}
		Vector2 vector = m_ContentBounds.min;
		Vector2 vector2 = m_ContentBounds.max;
		if (direction == Direction.Horizontal)
		{
			vector.x += delta.x;
			vector2.x += delta.x;
			if (vector.x > m_ViewBounds.min.x)
			{
				zero.x = m_ViewBounds.min.x - vector.x;
			}
			else if (vector2.x < m_ViewBounds.max.x)
			{
				zero.x = m_ViewBounds.max.x - vector2.x;
			}
		}
		if (direction == Direction.Vertical)
		{
			vector.y += delta.y;
			vector2.y += delta.y;
			if (vector2.y < m_ViewBounds.max.y)
			{
				zero.y = m_ViewBounds.max.y - vector2.y;
			}
			else if (vector.y > m_ViewBounds.min.y)
			{
				zero.y = m_ViewBounds.min.y - vector.y;
			}
		}
		return zero;
	}

	protected void SetDirty()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}

	protected void SetDirtyCaching()
	{
		if (IsActive())
		{
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!m_Dragging)
		{
			rectOnClick?.Invoke();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	public void SetTableComponent(bool bAdd, int index, UIModule uiModule = null)
	{
		if (tableComponent == null)
		{
			tableComponent = new Dictionary<int, UIModule>();
		}
		if (bAdd)
		{
			if (tableComponent.ContainsKey(index))
			{
				tableComponent.set_Item(index, uiModule);
			}
			else
			{
				tableComponent.Add(index, uiModule);
			}
		}
		else
		{
			tableComponent.Remove(index);
		}
	}

	public bool CheckIsLuaTable()
	{
		return tableComponent == null;
	}

	public UIModule GetCSharpItemById(int id)
	{
		if (tableComponent != null && tableComponent.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public virtual LuaTable GetItemById(int id)
	{
		return null;
	}

	public bool IsReloadingOrRefreshing()
	{
		if (!m_NeedReload && !m_NeedRefresh)
		{
			return m_DuringRefreshing;
		}
		return true;
	}

	public void ScrollToCell(int index, float speed, float offset, SnapAlign? snapAlign = null, Action<int> onFinished = null, float startBoundaryOffset = 0f)
	{
		if ((IsLoopingEnabled() || totalCount < 0 || (index >= 0 && index < totalCount)) && !(speed <= 0f))
		{
			SnapAlign snapAlign2 = (SnapAlign)(((int?)snapAlign) ?? (m_SnapToCenter ? 1 : 0));
			StopMovement();
			StartCoroutine(ScrollToCellCoroutine(index, speed, offset, snapAlign2, onFinished, startBoundaryOffset));
		}
	}

	private IEnumerator ScrollToCellCoroutine(int index, float speed, float exOffset, SnapAlign snapAlign, Action<int> onFinished = null, float startBoundaryOffset = 0f)
	{
		bool needMoving = true;
		m_InertiaClose = true;
		while (needMoving)
		{
			yield return null;
			if (m_Dragging)
			{
				continue;
			}
			float num;
			if (index < itemTypeStart)
			{
				num = (0f - Time.deltaTime) * speed;
			}
			else if (index >= itemTypeEnd)
			{
				num = Time.deltaTime * speed;
			}
			else
			{
				m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
				Bounds bounds4Item = GetBounds4Item(index);
				float num2 = GetAlignOffset(m_ViewBounds, bounds4Item, snapAlign, exOffset, index);
				if (!IsLoopingEnabled() && totalCount >= 0 && !m_SnapToCenter)
				{
					if (num2 > 0f && ((itemTypeEnd == totalCount && !reverseDirection) || (itemTypeStart == 0 && reverseDirection)))
					{
						Bounds bounds4Item2 = GetBounds4Item(totalCount - 1);
						float remainDistanceToEndBound = GetRemainDistanceToEndBound(bounds4Item2);
						num2 = Mathf.Min(num2, Mathf.Max(remainDistanceToEndBound, 0f));
					}
					else if (num2 < 0f && ((itemTypeStart == 0 && !reverseDirection) || (itemTypeEnd == totalCount && reverseDirection)))
					{
						Bounds bounds4Item3 = GetBounds4Item(0);
						float a = GetRemainDistanceToStartBound(bounds4Item3) + startBoundaryOffset;
						num2 = Mathf.Max(num2, 0f - Mathf.Max(a, 0f));
					}
				}
				float num3 = Time.deltaTime * speed;
				if (Mathf.Abs(num2) < num3)
				{
					needMoving = false;
					num = num2;
				}
				else
				{
					num = Mathf.Sign(num2) * num3;
				}
			}
			if (num != 0f)
			{
				Vector2 vector = GetVector(num);
				if (m_SnapToCenter)
				{
					Vector2 vector2 = content.anchoredPosition + vector;
					SetContentAnchoredPosition(vector2);
				}
				else
				{
					content.anchoredPosition += vector;
				}
				m_PrevPosition += vector;
				m_ContentStartPosition += vector;
			}
			if (!needMoving && ShouldContinueScrollToCellAfterMove(index, snapAlign, exOffset, hasExtraOffset: true))
			{
				needMoving = true;
			}
		}
		StopMovement();
		UpdatePrevData();
		onFinished?.Invoke(index);
	}

	private float GetAlignOffset(Bounds view, Bounds item, SnapAlign align, float offset, int index)
	{
		float result = 0f;
		float boundaryPaddingInset = GetBoundaryPaddingInset(index, align);
		if (direction == Direction.Vertical)
		{
			switch (align)
			{
			case SnapAlign.Start:
				result = (reverseDirection ? (view.min.y + offset + boundaryPaddingInset - item.min.y) : (view.max.y - offset - boundaryPaddingInset - item.max.y));
				break;
			case SnapAlign.Center:
				result = item.center.y - view.center.y;
				break;
			case SnapAlign.End:
				result = (reverseDirection ? (view.max.y - offset - boundaryPaddingInset - item.max.y) : (view.min.y + offset + boundaryPaddingInset - item.min.y));
				break;
			}
		}
		else
		{
			switch (align)
			{
			case SnapAlign.Start:
				result = (reverseDirection ? (item.max.x - (view.max.x - offset - boundaryPaddingInset)) : (item.min.x - (view.min.x + offset + boundaryPaddingInset)));
				break;
			case SnapAlign.Center:
				result = item.center.x - view.center.x;
				break;
			case SnapAlign.End:
				result = (reverseDirection ? (item.min.x - (view.min.x + offset + boundaryPaddingInset)) : (item.max.x - (view.max.x - offset - boundaryPaddingInset)));
				break;
			}
		}
		return result;
	}

	public void ReloadDataAndKeepView(int totalCount)
	{
		EnsureLayoutHasRebuilt();
		UpdateBounds();
		this.totalCount = totalCount;
		UpdateBounds(updateItems: true);
		UpdateScrollbars(Vector2.zero);
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(i);
			int num = itemTypeStart + i;
			if (totalCount >= 0 && num >= totalCount)
			{
				break;
			}
			lTableViewCell.SetData(this, num);
			CellOnUse(lTableViewCell, isStart: false, isReload: true);
			cellOnUseDelegate?.Invoke(lTableViewCell, isStart: false, isReload: true);
			onCellUse.Invoke(lTableViewCell.id);
		}
		if (m_Content != null)
		{
			UpdateBounds(updateItems: true);
			UpdateScrollbars(Vector2.zero);
			UpdatePrevData();
		}
		SetDirty();
	}

	public void SetDisplay(RectTransform root, float ratio, Vector3 scrollSize)
	{
		if (root == null || displayData == null || displayData.Count == 0)
		{
			return;
		}
		foreach (DisplayData displayDatum in displayData)
		{
			displayDatum.SetDisplay(root, ratio, scrollSize);
		}
	}
}
