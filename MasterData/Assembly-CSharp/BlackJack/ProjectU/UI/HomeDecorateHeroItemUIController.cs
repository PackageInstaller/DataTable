using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeDecorateHeroItemUIController : UIControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	private bool m_canDrag = true;

	private ScrollItemBaseUIController m_scrollItemCtrl;

	private LoopHorizontalScrollRect m_loopHorizontalRect;

	private long Id;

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

	[AutoBind("./QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Confirm", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_confirm;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_panelState;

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

	public StaticActor StaticActor { get; private set; }

	public HomeSceneCustsomizeObjectType ObjType { get; private set; }

	public BagItem BagItem { get; private set; }

	public event Action<long, Vector2> EventOnDragBegin;

	public event Action<Vector2> EventOnDraging;

	public event Action<Vector2> EventOnDragEnd;

	public event Action<long> EventOnClick;

	public void ShowItem(StaticActor _1)
	{
		StaticActor = _1;
		Id = _1._0024QeC();
		ObjType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character;
		UIUtility.SetSmallHeadIcon(m_iconImage, m_qualityImage, _1._0024QeC());
		UIUtility.SetImageDefault(m_iconImage.gameObject);
		UIUtility.SetImageDefault(m_qualityImage.gameObject);
		m_canDrag = true;
	}

	public void ShowItem(int _1, int _1)
	{
		Id = _1;
		StaticActor = GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor;
		ObjType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter;
		UIUtility.SetSmallHeadIcon(m_iconImage, m_qualityImage, _1);
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(_1, _1);
		m_iconImage.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
		if (StaticActor == null || !StaticActor._0024jGd().Contains(_1))
		{
			UIUtility.SetImageGray(m_iconImage.gameObject);
			UIUtility.SetImageGray(m_qualityImage.gameObject);
			m_canDrag = false;
		}
		else
		{
			UIUtility.SetImageDefault(m_iconImage.gameObject);
			UIUtility.SetImageDefault(m_qualityImage.gameObject);
			m_canDrag = true;
		}
	}

	public void ShowItem(BagItem _1)
	{
		m_canDrag = true;
		BagItem = _1;
		Id = _1.InstanceId;
		ObjType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal;
		UIUtility.SetCircleRarityImg((int)UIUtility.GetItemRarity(_1.m_itemId, _1.m_type), m_qualityImage);
		UIUtility.SetItemIcon(m_iconImage, _1.m_itemId, _1.m_type);
		UIUtility.SetImageDefault(m_iconImage.gameObject);
		UIUtility.SetImageDefault(m_qualityImage.gameObject);
	}

	public void SetSelect(bool _1)
	{
		m_confirm.SetActiveSafely(_1);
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

	public void InitDragEvent(Action<long, Vector2> _1, Action<Vector2> _1, Action<Vector2> _1, Action<long> _1)
	{
		EventOnDragBegin += _1;
		EventOnDraging += _1;
		EventOnDragEnd += _1;
		EventOnClick += _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void DisableUpdate()
	{
		m_isDisableUpdate = true;
	}

	public void SetLoopRect(LoopHorizontalScrollRect _1)
	{
		m_loopHorizontalRect = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void SetIconColor(Color _1)
	{
		m_iconImage.color = _1;
		m_qualityImage.color = _1;
	}

	protected void Update()
	{
		if (m_isDisableUpdate)
		{
			return;
		}
		if (m_isCheckDragState && m_isPointDown)
		{
			Vector3 vector = GetCurrentTouchPosition() - m_pointDownPos;
			if ((double)vector.magnitude >= (double)Screen.width * 0.01 * 0.8)
			{
				if (Mathf.Abs(Mathf.Atan2(vector.y, Mathf.Abs(vector.x)) * 57.29578f) > 20f)
				{
					OnDragBegin(GetCurrentTouchPosition());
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

	private Vector3 GetCurrentTouchPosition()
	{
		if (Input.touchCount == 1)
		{
			return Input.GetTouch(0).position;
		}
		return m_pointDownPos;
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
			SetIconColor(Color.white);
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

	public void SetScrollRectEnable(bool _1)
	{
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick(Id);
		}
	}

	private void OnDragBegin(Vector3 _1)
	{
		if (!m_isLocked)
		{
			if (EventOnDragBegin != null)
			{
				EventOnDragBegin(Id, _1);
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

	private void OnDragEnd(Vector3 _1)
	{
		if (!m_isLocked && EventOnDragEnd != null)
		{
			EventOnDragEnd(_1);
		}
	}
}
