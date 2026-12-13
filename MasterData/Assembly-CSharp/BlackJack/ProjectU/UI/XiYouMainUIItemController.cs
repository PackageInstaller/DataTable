using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouMainUIItemController : UIControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public ConfigDataUnrealSeaXiYouItem m_itemConf;

	public bool m_isIn;

	private bool m_canDrag = true;

	private bool m_isLocked;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private bool m_isDisableUpdate;

	private bool m_isPointDown;

	private Vector3 m_pointDownPos;

	private bool m_isCheckDragState;

	private bool m_isDrag4Formation;

	private int m_pointerId = int.MaxValue;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_transform;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public ScrollItemBaseUIController ScrollItemCtrl
	{
		get
		{
			if (m_scrollItemCtrl == null)
			{
				m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
				m_scrollItemCtrl.Init(this);
			}
			return m_scrollItemCtrl;
		}
	}

	public event Action<int, Vector2> EventOnDragBegin;

	public event Action<Vector2> EventOnDraging;

	public event Action<Vector2> EventOnDragEnd;

	public event Action<ConfigDataUnrealSeaXiYouItem> EventOnClick;

	public void ShowItem(ConfigDataUnrealSeaXiYouItem _1, bool _1 = false)
	{
		m_itemConf = _1;
		m_isIn = _1;
		ShowInternal();
	}

	public void InitDragEvent(Action<int, Vector2> _1, Action<Vector2> _1, Action<Vector2> _1, Action<ConfigDataUnrealSeaXiYouItem> _1)
	{
		EventOnDragBegin += _1;
		EventOnDraging += _1;
		EventOnDragEnd += _1;
		EventOnClick += _1;
	}

	public void DisableUpdate()
	{
		m_isDisableUpdate = true;
	}

	public void SetRectPosition(Vector2 _1)
	{
		if (m_isDisableUpdate)
		{
			if (m_parentTransform == null)
			{
				m_parentTransform = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			if (m_canvasCamera == null)
			{
				m_canvasCamera = gameObject.GetComponentInParent<Camera>();
			}
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, _1, m_canvasCamera, out var localPoint))
			{
				m_transform.anchoredPosition = localPoint;
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected void Update()
	{
		if (m_isDisableUpdate)
		{
			return;
		}
		if (m_isCheckDragState && m_isPointDown)
		{
			Vector3 vector = UIUtility.GetCurrentTouchPosition() - m_pointDownPos;
			if ((double)vector.magnitude >= (double)Screen.width * 0.01 * 0.8)
			{
				if (Mathf.Abs(Mathf.Atan2(vector.y, Mathf.Abs(vector.x)) * 57.29578f) > 20f)
				{
					OnDragBegin(UIUtility.GetCurrentTouchPosition());
					m_isDrag4Formation = true;
				}
				else if (EventSystem.current != null)
				{
					EventSystem.current.pixelDragThreshold = 5;
				}
				m_isCheckDragState = false;
			}
		}
		if (m_isDrag4Formation)
		{
			OnDrag(CommonUtility.GetTouchPosition());
		}
	}

	private void ShowInternal()
	{
		m_ctrl.SetToUIStateExtra(m_isIn ? "Grey" : "Common");
		m_itemIcon.sprite = AssetUtility.GetSprite(m_itemConf.Icon);
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (m_pointerId == int.MaxValue)
		{
			if (!m_canDrag)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip9);
				return;
			}
			m_pointerId = _1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_isDrag4Formation = false;
			m_pointDownPos = _1.position;
			EventSystem.current.pixelDragThreshold = 10000;
		}
	}

	public void OnPointerUp(PointerEventData _1)
	{
		if (m_pointerId == _1.pointerId)
		{
			m_isPointDown = false;
			if (m_isDrag4Formation)
			{
				OnDragEnd(_1.position);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
		}
	}

	private void OnDragEnd(Vector3 _1)
	{
		if (!m_isLocked)
		{
			SetIconColor(Color.white);
			if (EventOnDragEnd != null)
			{
				EventOnDragEnd(_1);
			}
		}
	}

	private void OnDragBegin(Vector3 _1)
	{
		if (!m_isLocked)
		{
			if (EventOnDragBegin != null)
			{
				EventOnDragBegin(m_itemConf.ID, _1);
			}
			SetIconColor(Color.gray);
		}
	}

	private void OnDrag(Vector3 _1)
	{
		if (!m_isLocked && EventOnDraging != null)
		{
			EventOnDraging(_1);
		}
	}

	private void SetIconColor(Color _1)
	{
		m_itemIcon.color = _1;
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick(m_itemConf);
		}
	}
}
