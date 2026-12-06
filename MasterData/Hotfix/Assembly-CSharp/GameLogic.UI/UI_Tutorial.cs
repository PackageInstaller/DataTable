using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Tutorial : UIBase
{
	private static readonly int _TEXT_HEIGHT_MARGIN = 70;

	private static readonly int _TEXT_WIDTH_MARGIN = 128;

	private static readonly int _TEXT_FRAME_Y_1 = 351;

	private static readonly int _TEXT_FRAME_Y_2 = -351;

	public GameObject uiObj_visualContent;

	public GameObject uiObj_bg;

	public GameObject uiObj_text;

	public UILabel uiLabel_text;

	public UI2DSprite uiSprite_textBg;

	public Transform uiTrans_highLight;

	public BoxCollider uiHighlightCollider;

	public Transform uiTrans_highLightEffect;

	public GameObject uiObj_effectCircle;

	public GameObject uiObj_effectSquare;

	public GameObject uiObj_effectSquare2;

	public TutorialKeyIndicat uiScript_keyIndicate;

	private string _textCache = string.Empty;

	private Transform _transHighlight;

	private Vector3 _lastTransHighlightPos = Vector3.zero;

	private Vector3 _lastTransHighlightSize = Vector3.zero;

	private int _highlightNodeOriLayer = -1;

	private UIPanel _highlightAddPanel;

	private Vector4 _highlightRemoveWidgetDepth = Vector4.zero;

	private int _highlightOriPanelDepth = int.MinValue;

	private List<EventDelegate> _highlightEventTriggerDelegate;

	private bool _anyKeyContinue = true;

	private int _highLightType;

	private UIBase _ui;

	private static float _textFrameY = _TEXT_FRAME_Y_2;

	protected override void setupDelegateCmd()
	{
		registerDelegateFunc(new UICmd_UI_Tutorial__Init(cmd__init));
		registerDelegateFunc(new UICmd_UI_Tutorial__KeyIndicat(cmd__keyIndicate));
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public static Transform RecursiveFindChild(Transform in_top, string in_name)
	{
		if (in_top == null || string.IsNullOrEmpty(in_name))
		{
			return null;
		}
		Transform[] componentsInChildren = in_top.GetComponentsInChildren<Transform>(includeInactive: true);
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.name == in_name)
				{
					return componentsInChildren[i];
				}
			}
		}
		return null;
	}

	public override void Init()
	{
		base.Init();
		_textCache = string.Empty;
		restoreHighlightNode();
		_anyKeyContinue = true;
		_highLightType = 0;
		NGUITools.SetActive(uiObj_bg, state: true);
		NGUITools.SetActive(uiObj_text, state: false);
		NGUITools.SetActive(uiObj_effectCircle, state: false);
		NGUITools.SetActive(uiObj_effectSquare, state: false);
		NGUITools.SetActive(uiObj_effectSquare2, state: false);
		NGUITools.SetActive(uiScript_keyIndicate.gameObject, state: false);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickMove>(callback_axis);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (!(_transHighlight != null))
		{
			return;
		}
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(_transHighlight);
		if (_transHighlight.position != _lastTransHighlightPos || bounds.size != _lastTransHighlightSize)
		{
			_lastTransHighlightPos = bounds.center;
			_lastTransHighlightSize = bounds.size;
			Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
			Camera uICamera2 = MonoSingleton<UIMgr>.Get().GetUICamera();
			if (uICamera != null && uICamera2 != null)
			{
				setTextPosition(uICamera);
				Vector3 position = _transHighlight.TransformPoint(bounds.center);
				Vector3 position2 = uICamera.WorldToScreenPoint(position);
				uiTrans_highLight.position = new Vector3(uICamera2.ScreenToWorldPoint(position2).x, uICamera2.ScreenToWorldPoint(position2).y, uiTrans_highLight.position.z);
			}
		}
		if (!uiObj_visualContent.activeSelf && NGUITools.GetActive(_transHighlight.gameObject) && _ui == null)
		{
			uiObj_visualContent.SetActive(value: true);
		}
	}

	public override void Term()
	{
		base.Term();
		restoreHighlightNode();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickMove>(callback_axis);
	}

	public void CB_clickBg()
	{
		if (_transHighlight == null)
		{
			CallBack_close();
		}
		else if (_anyKeyContinue)
		{
			CallBack_close();
		}
	}

	public void CB_clickHighlightArea()
	{
		if (_highlightEventTriggerDelegate != null)
		{
			EventDelegate.Execute(_highlightEventTriggerDelegate);
		}
		else if (_transHighlight != null)
		{
			BoxCollider componentInChildren = _transHighlight.GetComponentInChildren<BoxCollider>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.SendMessage("DoClick", null, SendMessageOptions.DontRequireReceiver);
			}
		}
		CallBack_close();
	}

	public static void SetTextPosition(int in_pos)
	{
		if (in_pos == 1)
		{
			_textFrameY = _TEXT_FRAME_Y_1;
		}
		else
		{
			_textFrameY = _TEXT_FRAME_Y_2;
		}
	}

	public void CallBack_close()
	{
		_ = _transHighlight == null;
		if (!GLMisc.GetActive(uiScript_keyIndicate.gameObject))
		{
			closeMe();
		}
	}

	private void cmd__init(string in_uiName, string in_uiHighlightNode, bool in_screenMask, string in_text, bool in_anyKeyContinue, int in_highLightType, bool in_useBtnClick)
	{
		_textCache = in_text;
		_highLightType = in_highLightType;
		_ = in_uiHighlightNode == "UIComponent_buddy_0";
		NGUITools.SetActive(uiObj_effectCircle, state: false);
		NGUITools.SetActive(uiObj_effectSquare, state: false);
		NGUITools.SetActive(uiObj_effectSquare2, state: false);
		uiObj_visualContent.SetActive(value: true);
		restoreHighlightNode();
		Camera textPosition = null;
		_ui = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(in_uiName);
		if (_ui != null)
		{
			textPosition = MonoSingleton<GUIRoot>.Get().UICamera;
			setHighlightNode(_ui.transform, in_uiHighlightNode, in_useBtnClick);
		}
		else
		{
			GameObject gameObject = GameObject.Find(in_uiName);
			GameObject gameObject2 = GameObject.Find("Touch Camera");
			if (gameObject2 != null)
			{
				textPosition = gameObject2.GetComponent<Camera>();
			}
			if (gameObject != null)
			{
				setHighlightNode(gameObject.transform, in_uiHighlightNode, in_useBtnClick);
			}
		}
		NGUITools.SetActive(uiObj_bg, in_screenMask);
		setTextPosition(textPosition);
		_anyKeyContinue = in_anyKeyContinue;
	}

	private void cmd__keyIndicate(List<VecInt2> btn_list, int btn_current, int btn_press_time, string in_uiName, string in_uiHighlightNode)
	{
		cmd__init(in_uiName, in_uiHighlightNode, in_screenMask: false, "", in_anyKeyContinue: false, 0, in_useBtnClick: false);
		GLMisc.SetActive(uiObj_text, in_enable: false);
		NGUITools.SetActive(uiScript_keyIndicate.gameObject, state: true);
		uiScript_keyIndicate.Init(btn_list, btn_current, btn_press_time);
	}

	private void setHighlightNode(Transform in_top, string in_uiHighlightNode, bool in_useBtnClick)
	{
		uiHighlightCollider.gameObject.SetActive(value: false);
		if (in_top == null || string.IsNullOrEmpty(in_uiHighlightNode))
		{
			return;
		}
		_transHighlight = RecursiveFindChild(in_top, in_uiHighlightNode);
		if (_transHighlight == null)
		{
			return;
		}
		uiHighlightCollider.gameObject.SetActive(value: true);
		uiObj_visualContent.SetActive(NGUITools.GetActive(_transHighlight.gameObject));
		_highlightNodeOriLayer = _transHighlight.gameObject.layer;
		_highlightAddPanel = null;
		_highlightRemoveWidgetDepth = Vector4.zero;
		if (_transHighlight.GetComponent<UIPanel>() == null)
		{
			UIWidget component = _transHighlight.gameObject.GetComponent<UIWidget>();
			if (component != null)
			{
				_highlightRemoveWidgetDepth = new Vector4(component.alpha, component.depth, component.width, component.height);
				Object.DestroyImmediate(component);
			}
			_highlightAddPanel = _transHighlight.gameObject.AddComponent<UIPanel>();
		}
		else
		{
			_highlightOriPanelDepth = _transHighlight.GetComponent<UIPanel>().depth;
		}
		Misc.SetLayer(_transHighlight.gameObject, LayerMask.NameToLayer(UIMgr.NAME_UI_LAYER_FRONTMOST));
		_transHighlight.GetComponent<UIPanel>().depth = GetComponent<UIPanel>().depth + 20;
		if (GLMisc.GetActive(_transHighlight.gameObject))
		{
			_transHighlight.gameObject.SetActive(value: false);
			_transHighlight.gameObject.SetActive(value: true);
		}
		_highlightEventTriggerDelegate = null;
		if (in_useBtnClick)
		{
			UIEventTrigger componentInChildren = _transHighlight.GetComponentInChildren<UIEventTrigger>(includeInactive: true);
			if (componentInChildren != null)
			{
				_highlightEventTriggerDelegate = componentInChildren.onClick;
			}
		}
	}

	private void restoreHighlightNode()
	{
		if (_transHighlight == null)
		{
			return;
		}
		Misc.SetLayer(_transHighlight.gameObject, _highlightNodeOriLayer);
		_highlightNodeOriLayer = -1;
		if (_highlightAddPanel != null)
		{
			Object.DestroyImmediate(_highlightAddPanel);
		}
		else if (_transHighlight.GetComponent<UIPanel>() != null)
		{
			_transHighlight.GetComponent<UIPanel>().depth = _highlightOriPanelDepth;
		}
		_highlightAddPanel = null;
		_highlightOriPanelDepth = int.MinValue;
		if (_highlightRemoveWidgetDepth.w != 0f)
		{
			UIWidget uIWidget = _transHighlight.gameObject.AddComponent<UIWidget>();
			if (uIWidget != null)
			{
				uIWidget.alpha = _highlightRemoveWidgetDepth.x;
				uIWidget.depth = (int)_highlightRemoveWidgetDepth.y;
				uIWidget.width = (int)_highlightRemoveWidgetDepth.z;
				uIWidget.height = (int)_highlightRemoveWidgetDepth.w;
			}
			_highlightRemoveWidgetDepth = Vector4.zero;
		}
		_transHighlight = null;
	}

	private void setTextPosition(Camera in_highlightUiCam)
	{
		setHighEffect(in_highlightUiCam);
		if (!string.IsNullOrEmpty(_textCache))
		{
			GLMisc.SetActive(uiObj_text, in_enable: true);
			uiLabel_text.text = Localization.Get(_textCache).Replace("^", "\n");
			uiSprite_textBg.height = uiLabel_text.height + _TEXT_HEIGHT_MARGIN;
			int width = uiLabel_text.width;
			uiSprite_textBg.width = width + _TEXT_WIDTH_MARGIN;
			uiObj_text.transform.localPosition = new Vector3(uiObj_text.transform.localPosition.x, _textFrameY, uiObj_text.transform.localPosition.z);
			if (!(_transHighlight == null))
			{
				_ = in_highlightUiCam == null;
			}
		}
	}

	private void setHighEffect(Camera in_highlightUiCam)
	{
		if (_transHighlight == null || in_highlightUiCam == null)
		{
			return;
		}
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(_transHighlight);
		Vector3 position = _transHighlight.TransformPoint(bounds.center);
		Vector3 position2 = in_highlightUiCam.WorldToScreenPoint(position);
		_lastTransHighlightPos = bounds.center;
		_lastTransHighlightSize = bounds.size;
		Vector3 vector = bounds.size;
		if (_transHighlight.gameObject.name.Contains("Touch Stick Control") || _transHighlight.gameObject.name.Contains("Touch Button Control A") || _transHighlight.gameObject.name.Contains("Touch Button Control RB"))
		{
			vector = new Vector3(100f, 100f, 1f);
		}
		Camera uICamera = MonoSingleton<UIMgr>.Get().GetUICamera();
		if (uICamera != null)
		{
			GLMisc.SetActive(uiObj_effectCircle, _highLightType == 0);
			GLMisc.SetActive(uiObj_effectSquare, _highLightType == 2);
			GLMisc.SetActive(uiObj_effectSquare2, _highLightType == 1);
			uiTrans_highLight.position = new Vector3(uICamera.ScreenToWorldPoint(position2).x, uICamera.ScreenToWorldPoint(position2).y, uiTrans_highLight.position.z);
			uiTrans_highLightEffect.localScale = Vector3.one;
			if (_highLightType == 2)
			{
				uiTrans_highLightEffect.localScale = new Vector3((vector.x / 503f != 0f) ? (vector.x / 503f) : 1f, (vector.y / 127f != 0f) ? (vector.y / 127f) : 1f, 1f);
			}
			else if (_highLightType == 1)
			{
				uiTrans_highLightEffect.localScale = new Vector3((vector.x / 503f != 0f) ? (vector.x / 503f) : 1f, (vector.y / 127f != 0f) ? (vector.y / 127f) : 1f, 1f);
			}
		}
		float x = Mathf.Max(150f, vector.x * 2f);
		float y = Mathf.Max(150f, vector.y * 2f);
		uiHighlightCollider.size = new Vector3(x, y, uiHighlightCollider.size.z);
	}

	private void callback_axis(int index, ControlAxisDegree circle, Vector2 axis, Vector2 startPos, Vector2 nowPos)
	{
		if (_transHighlight != null && _transHighlight.name.Contains("Touch Stick Control"))
		{
			CallBack_close();
		}
	}
}
