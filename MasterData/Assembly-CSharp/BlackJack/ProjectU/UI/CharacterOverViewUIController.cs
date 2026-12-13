using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterOverViewUIController : UIControllerBase
{
	public float m_scaleFactor = 0.5f;

	public float m_scaleMin = 0.5f;

	private bool m_isShowBtnAndWorldPanel = true;

	public CharacterDialogUIController m_dialogUICtrl;

	private bool m_beginBgDrag;

	private bool m_isVertical;

	private int m_touchNum;

	[Header("竖直的Y轴移最大位置")]
	public int m_vertical_yup = 400;

	[Header("竖直的Y轴移最小位置")]
	public int m_vertical_ydown = -400;

	[Header("竖直的x轴移动最大位置")]
	public int m_vertical_xright = 100;

	[Header("竖直的x轴最大位置")]
	public int m_vertical_xleft = -600;

	[Header("水平的Y轴移最大位置")]
	public int m_horizon_yup = 600;

	[Header("水平的Y轴移最小位置")]
	public int m_horizon_yDown = -300;

	[Header("水平的x轴移动最大位置")]
	public int m_horizon_xright = 200;

	[Header("水平的x轴最大位置")]
	public int m_horizon_xleft = -200;

	public Vector3 m_hideButtonPos = Vector3.zero;

	public Vector3 m_hdeSwitchButtonPos = Vector3.zero;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Char/CharBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_charBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charGameObjectRoot;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogObj;

	[AutoBind("./ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_hideButton;

	[AutoBind("./RotationButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_hideSwitchButton;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bgImageButton;

	public bool IsVertical => m_isVertical;

	public event Action EventOnUIHideButtonClick;

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "ListToPreview" : "DetailToPreview", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateClosePanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "PreviewToList" : "PreviewToDetail", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_hideButton.onClick.AddListener(OnUIHideButtonClick);
		m_hideSwitchButton.onClick.AddListener(OnUIHideSwitchButtonClick);
		m_bgImageButton.onClick.AddListener(OnUIHideBackButtonClick);
		m_hideButtonPos = m_hideButton.transform.localPosition;
		m_hdeSwitchButtonPos = m_hideSwitchButton.transform.localPosition;
		EventTriggerDragListener eventTriggerDragListener = m_bgImage.gameObject.AddComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener != null)
		{
			eventTriggerDragListener.onDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener.onDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerDrag));
			eventTriggerDragListener.onBeginDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener.onBeginDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerBeginDrag));
			eventTriggerDragListener.onEndDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener.onEndDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerEndDrag));
		}
		EventTriggerDragListener eventTriggerDragListener2 = m_charBtn.gameObject.AddComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener2 != null)
		{
			eventTriggerDragListener2.onDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener2.onDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerDrag));
			eventTriggerDragListener2.onBeginDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener2.onBeginDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerBeginDrag));
			eventTriggerDragListener2.onEndDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener2.onEndDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerEndDrag));
		}
		m_heroWrap.Init(m_staticHeroWrap);
		m_heroWrap.actionOnClick = OnActorClick;
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialogObj);
		gameObject.SetActive(value: true);
		m_vertical_yup = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewVerticalUpYUp);
		m_vertical_ydown = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewVerticalUpYDown);
		m_vertical_xright = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewVerticalUpXRight);
		m_vertical_xleft = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewVerticalUpXLeft);
		m_horizon_yup = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewHorizonYup);
		m_horizon_yDown = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewHorizonYDown);
		m_horizon_xright = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewHorizonXRight);
		m_horizon_xleft = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CharacterOverViewHorizonXLeft);
	}

	private void OnActorClick(FlatActorWrap _1)
	{
		if (!m_beginBgDrag)
		{
			m_dialogUICtrl.PlayOneRandomPerformance(m_isShowBtnAndWorldPanel);
		}
	}

	public void CleanCache()
	{
		m_isShowBtnAndWorldPanel = true;
	}

	public void UpdateViewInHeroOverView(CharacterShowInfo _1)
	{
		m_heroWrap.SetActor(_1.m_info._0024ReC(), EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_heroWrap.SetNormalColor();
		m_heroWrap.Stop(0f);
		m_dialogUICtrl.InitDialog(_1.m_info._0024ReC(), CharacterDialogUIController.DialogShowState.OverView, m_heroWrap);
	}

	public void SetUIParams(Vector2 _1, Vector2 _1, float _1)
	{
		RectTransform component = m_bgImage.GetComponent<RectTransform>();
		component.sizeDelta = _1;
		component.localScale = _1;
		gameObject.transform.localPosition = new Vector3(0f, 0f);
		m_hideButton.transform.localPosition = m_hideButtonPos;
		m_hideSwitchButton.transform.localPosition = m_hdeSwitchButtonPos;
		m_isVertical = true;
		SwitchCharMode();
	}

	private void OnBgTriggerBeginDrag(GameObject _1, PointerEventData _1)
	{
		if (Input.touchCount <= 1)
		{
			m_beginBgDrag = true;
		}
	}

	private void Update()
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		float num = 0f;
		if (Math.Abs(axis) > 0.01f)
		{
			num = axis;
		}
		else if (Input.touchCount == 2)
		{
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			Vector2 vector3 = Vector2.zero;
			Vector2 vector4 = Vector2.zero;
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Moved)
				{
					if (i == 0)
					{
						vector = touch.deltaPosition;
					}
					else
					{
						vector2 = touch.deltaPosition;
					}
				}
				if (i == 0)
				{
					vector3 = touch.position;
				}
				else
				{
					vector4 = touch.position;
				}
			}
			float magnitude = (vector4 - vector3).magnitude;
			num = ((vector4 + vector2 - (vector3 + vector)).magnitude - magnitude) * 0.01f;
		}
		if (num != 0f)
		{
			Vector3 b = m_heroWrap.transform.localScale + num * m_scaleFactor * Vector3.one;
			b.x = Mathf.Clamp(b.x, m_scaleMin, 1f);
			b.y = Mathf.Clamp(b.y, m_scaleMin, 1f);
			b.z = 1f;
			m_heroWrap.transform.localScale = Vector3.Lerp(m_heroWrap.transform.localScale, b, 0.2f);
		}
	}

	private void OnBgTriggerDrag(GameObject _1, PointerEventData _1)
	{
		if (Input.touchCount > 1)
		{
			m_touchNum = Input.touchCount;
		}
		else if (Input.touchCount == 1 && m_touchNum > 1)
		{
			m_touchNum = Input.touchCount;
			OnBgTriggerBeginDrag(_1, _1);
		}
		else
		{
			Vector3 vector = new Vector3(_1.delta.x, _1.delta.y);
			HeroCharUIController_OnDragHeroChar(vector);
		}
	}

	private void OnBgTriggerEndDrag(GameObject _1, PointerEventData _1)
	{
		m_beginBgDrag = false;
	}

	private void HeroCharUIController_OnDragHeroChar(Vector3 _1)
	{
		RectTransform component = gameObject.transform.GetComponent<RectTransform>();
		Vector2 vector = UIUtility.ScreenToLocalPosition(Vector2.zero, component, GetComponentInParent<Camera>());
		_1 = UIUtility.ScreenToLocalPosition(_1, component, GetComponentInParent<Camera>()) - vector;
		Vector3 zero = Vector3.zero;
		zero = gameObject.transform.localPosition + _1;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (m_isVertical)
		{
			num = m_vertical_yup;
			num2 = m_vertical_ydown;
			num3 = m_vertical_xright;
			num4 = m_vertical_xleft;
			float x = zero.x;
			float y = zero.y;
			if (y > (float)num || y < (float)num2 || x > (float)num3 || x < (float)num4)
			{
				return;
			}
		}
		else
		{
			num = m_horizon_yup;
			num2 = m_horizon_yDown;
			num3 = m_horizon_xright;
			num4 = m_horizon_xleft;
			float x2 = zero.x;
			float y2 = zero.y;
			if (y2 > (float)num || y2 < (float)num2 || x2 > (float)num3 || x2 < (float)num4)
			{
				return;
			}
		}
		gameObject.transform.localPosition += _1;
		m_hideButton.transform.localPosition -= _1;
		m_hideSwitchButton.transform.localPosition -= _1;
	}

	public void SwitchCharMode()
	{
		m_isVertical = !m_isVertical;
		if (!m_isVertical)
		{
			m_heroWrap.transform.localRotation = Quaternion.Euler(Vector3.zero);
			m_bgImage.transform.localRotation = Quaternion.Euler(Vector3.zero);
			m_dialogObj.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		else
		{
			m_heroWrap.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 90f));
			m_bgImage.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 90f));
			m_dialogObj.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 90f));
		}
	}

	private void OnUIHideButtonClick()
	{
		if (EventOnUIHideButtonClick != null)
		{
			EventOnUIHideButtonClick();
		}
	}

	private void OnUIHideSwitchButtonClick()
	{
		SwitchCharMode();
		gameObject.transform.localPosition = new Vector3(0f, 0f);
		m_hideButton.transform.localPosition = m_hideButtonPos;
		m_hideSwitchButton.transform.localPosition = m_hdeSwitchButtonPos;
	}

	private void OnUIHideBackButtonClick()
	{
		m_isShowBtnAndWorldPanel = !m_isShowBtnAndWorldPanel;
		SetUIHideButtonAndWordPanel(m_isShowBtnAndWorldPanel);
	}

	private void SetUIHideButtonAndWordPanel(bool _1)
	{
		m_hideButton.SetActiveSafely(_1);
		m_hideSwitchButton.SetActiveSafely(_1);
		if (!_1)
		{
			m_dialogUICtrl.StopPerformace();
		}
	}
}
