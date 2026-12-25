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

	public void ShowItem(StaticActor p1)
	{
		StaticActor = p1;
		Id = p1._0024IJC();
		ObjType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character;
		UIUtility.SetSmallHeadIcon(m_iconImage, m_qualityImage, p1._0024IJC());
		UIUtility.SetImageDefault(m_iconImage.gameObject);
		UIUtility.SetImageDefault(m_qualityImage.gameObject);
		m_canDrag = true;
	}

	public void ShowItem(int p1, int p2)
	{
		Id = p2;
		StaticActor = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		ObjType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter;
		UIUtility.SetSmallHeadIcon(m_iconImage, m_qualityImage, p1);
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(p1, p2);
		m_iconImage.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
		if (StaticActor == null || !StaticActor._0024Nmd().Contains(p2))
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

	public void ShowItem(BagItem p1)
	{
		m_canDrag = true;
		BagItem = p1;
		Id = p1.InstanceId;
		ObjType = HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal;
		UIUtility.SetCircleRarityImg((int)UIUtility.GetItemRarity(p1.m_itemId, p1.m_type), m_qualityImage);
		UIUtility.SetItemIcon(m_iconImage, p1.m_itemId, p1.m_type);
		UIUtility.SetImageDefault(m_iconImage.gameObject);
		UIUtility.SetImageDefault(m_qualityImage.gameObject);
	}

	public void SetSelect(bool p1)
	{
		m_confirm.SetActiveSafely(p1);
	}

	public void SetRectPosition(Vector2 p1)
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
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, p1, m_canvasCamera, out var localPoint))
			{
				m_transform.anchoredPosition = localPoint;
			}
		}
	}

	public void InitDragEvent(Action<long, Vector2> p1, Action<Vector2> p2, Action<Vector2> p3, Action<long> p4)
	{
		EventOnDragBegin += p1;
		EventOnDraging += p2;
		EventOnDragEnd += p3;
		EventOnClick += p4;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void DisableUpdate()
	{
		m_isDisableUpdate = true;
	}

	public void SetLoopRect(LoopHorizontalScrollRect p1)
	{
		m_loopHorizontalRect = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void SetIconColor(Color p1)
	{
		m_iconImage.color = p1;
		m_qualityImage.color = p1;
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
		return Input.mousePosition;
	}

	public void OnPointerDown(PointerEventData p1)
	{
		if (m_pointerId == int.MaxValue)
		{
			if (!m_canDrag)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip9);
				return;
			}
			m_pointerId = p1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_isDrag4Formation = false;
			m_pointDownPos = p1.position;
			EventSystem.current.pixelDragThreshold = 10000;
		}
	}

	public void OnPointerUp(PointerEventData p1)
	{
		if (m_pointerId == p1.pointerId)
		{
			SetIconColor(Color.white);
			m_isPointDown = false;
			if (m_isDrag4Formation)
			{
				OnDragEnd(p1.position);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
		}
	}

	public void SetScrollRectEnable(bool p1)
	{
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick(Id);
		}
	}

	private void OnDragBegin(Vector3 p1)
	{
		if (!m_isLocked)
		{
			if (EventOnDragBegin != null)
			{
				EventOnDragBegin(Id, p1);
			}
			SetIconColor(Color.gray);
		}
	}

	private void OnDrag(Vector3 p1)
	{
		if (!m_isLocked && EventOnDraging != null)
		{
			EventOnDraging(p1);
		}
	}

	private void OnDragEnd(Vector3 p1)
	{
		if (!m_isLocked && EventOnDragEnd != null)
		{
			EventOnDragEnd(p1);
		}
	}
}
