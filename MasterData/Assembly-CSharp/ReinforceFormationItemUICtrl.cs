using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ReinforceFormationItemUICtrl : UIControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	private bool m_isDrag4Formation;

	private bool m_isDisableUpdate;

	private bool m_isPointDown;

	private Vector3 m_pointDownPos;

	private bool m_isLocked;

	private Vector2 m_tempScreenPosition;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private bool m_isCheckDragState;

	private int m_pointerId = int.MaxValue;

	private PlayerTeamBattleFormationInfo.ReInforceItem m_reinforceItem;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item;

	[AutoBind("./No", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_emptyGo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_transform;

	[AutoBind("./Item/ActorSign", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_actorSign;

	[AutoBind("./Item/ActorIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charIcon;

	[AutoBind("./Item/StarGroup/5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_star5;

	[AutoBind("./Item/StarGroup/6", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_star6;

	[AutoBind("./Item/SkillGroup/SkillImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillImage;

	[AutoBind("./Item/SkillGroup/BG/1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_skillBg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_selectCtrl;

	[AutoBind("./Item/NameRoot/Name", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameTxt;

	[AutoBind("./Item/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform property;

	public PlayerTeamBattleFormationInfo.ReInforceItem ReinforceItem => m_reinforceItem;

	public event Action<PlayerTeamBattleFormationInfo.ReInforceItem> EventOnDragBegin;

	public event Action<Vector2> EventOnDraging;

	public event Action<Vector2> EventOnDragEnd;

	public event Action<PlayerTeamBattleFormationInfo.ReInforceItem> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateInfo(PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		m_reinforceItem = _1;
		m_selectCtrl.SetToUIStateExtra("Normal");
		if (_1 == null)
		{
			m_item.SetActiveSafely(_1: false);
			m_emptyGo.SetActiveSafely(_1: true);
			return;
		}
		m_item.SetActiveSafely(_1: true);
		m_emptyGo.SetActiveSafely(_1: false);
		int num = ReinforceHelper._0024Hvb(_1.m_charId, _1.m_skillId);
		num = ((_1.m_star > num) ? _1.m_star : num);
		m_star5.SetActiveSafely(num > 4);
		m_star6.SetActiveSafely(num > 5);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_reinforceItem.m_skillId);
		m_skillImage.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
		m_charIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(m_reinforceItem.m_charId, m_reinforceItem.m_skinId));
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_reinforceItem.m_charId);
		m_nameTxt.SetTextSafely(configDataCharacterInfo.Name);
		m_actorSign.sprite = AssetUtility.GetSprite(ReinforceHelper._0024jvb(configDataCharacterInfo.ActorSign, 2));
		m_skillBg.sprite = AssetUtility.GetSprite(ReinforceHelper._0024jvb(configDataCharacterInfo.ActorSign, 1));
		ActorSignCareerCtrl.SetInfo(m_reinforceItem.m_charId, property);
	}

	public void UpdateSelectInfo(int _1)
	{
		string text = "Normal";
		if (m_reinforceItem != null && m_reinforceItem.m_charId == _1)
		{
			text = "Select";
		}
		m_selectCtrl.SetToUIStateExtra(text, false, false);
	}

	public void SetRectPosition(Vector2 _1)
	{
		if (m_isDisableUpdate)
		{
			if (m_parentTransform == null)
			{
				m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			if (m_canvasCamera == null)
			{
				m_canvasCamera = m_transform.GetComponentInParent<Camera>();
			}
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, _1, m_canvasCamera, out var localPoint))
			{
				m_transform.anchoredPosition = localPoint;
			}
		}
	}

	public void DisableUpdate()
	{
		m_isDisableUpdate = true;
	}

	protected void Update()
	{
		if (m_isDisableUpdate || !m_isPointDown)
		{
			return;
		}
		if (m_isCheckDragState)
		{
			Vector3 vector = GetCurrentTouchPosition() - m_pointDownPos;
			if (false)
			{
				float num = Mathf.Atan2(vector.x, Mathf.Abs(vector.y)) * 57.29578f;
				Debug.Log($"marix test {GetCurrentTouchPosition()} {m_pointDownPos} {vector.magnitude} {(double)Screen.width * 0.01} angle = {num}");
			}
			if ((double)vector.magnitude >= (double)Screen.width * 0.01)
			{
				OnDragBegin(GetCurrentTouchPosition());
				m_isDrag4Formation = true;
				m_isCheckDragState = false;
			}
		}
		if (m_isDrag4Formation)
		{
			OnDrag(GetCurrentTouchPosition());
		}
	}

	protected void OnApplicationFocus(bool _1)
	{
		if (!_1 && !m_isDisableUpdate)
		{
			m_isPointDown = false;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(m_tempScreenPosition);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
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

	public void InitDragEvent(Action<PlayerTeamBattleFormationInfo.ReInforceItem> _1, Action<Vector2> _1, Action<Vector2> _1, Action<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		EventOnDragBegin += _1;
		EventOnDraging += _1;
		EventOnDragEnd += _1;
		EventOnClick += _1;
	}

	public bool IsDragInRect(Vector2 _1, int _1, out PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		_1 = null;
		if (m_reinforceItem != null && _1 != m_reinforceItem.m_charId)
		{
			_1 = m_reinforceItem;
		}
		Camera componentInParent = GetComponentInParent<Camera>();
		return RectTransformUtility.RectangleContainsScreenPoint(m_transform, _1, componentInParent);
	}

	private void OnDragBegin(Vector3 _1)
	{
		if (!m_isLocked && EventOnDragBegin != null)
		{
			EventOnDragBegin(m_reinforceItem);
		}
	}

	private void OnDrag(Vector3 _1)
	{
		if (!m_isLocked)
		{
			m_tempScreenPosition = _1;
			if (EventOnDraging != null)
			{
				EventOnDraging(_1);
			}
		}
	}

	private void OnDragEnd(Vector3 _1)
	{
		if (!m_isLocked && EventOnDragEnd != null)
		{
			EventOnDragEnd(_1);
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (m_pointerId == int.MaxValue)
		{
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
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(_1.position);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick(m_reinforceItem);
		}
	}
}
