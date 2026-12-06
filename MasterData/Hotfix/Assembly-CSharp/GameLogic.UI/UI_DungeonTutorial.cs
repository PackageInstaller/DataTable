using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonTutorial : UIBase
{
	private static readonly string _PATH_EFFECT_PREFAB = "Prefab/Effect/UI/Tutorial/";

	private static readonly string ACTION_LAYER = "TutorialLayer";

	private static readonly string TIP_LAYER = "DialogTip";

	private static readonly string DIALOG_LAYER = "Dialog";

	private static readonly string ANIM_CLICK = "Click";

	private static readonly string ANIM_SLIDE = "Slide";

	private static readonly string ANIM_ATTACK = "Attack";

	private static readonly string ANIM_MOVE = "Move";

	private static readonly string ANIM_CHARGE = "Charge";

	private static readonly string ANIM_DODGE = "Dodge";

	private static readonly string ANIM_TIP = "Pointer";

	private static readonly string ANIM_EJECT = "Eject";

	private static readonly string ANIM_DISAPPEAR = "Disappear";

	public Transform uiTrans_clickAction;

	public Transform uiTrans_slideAction;

	public Transform uiTrans_combatAction;

	public Transform uiTrans_anchorTC;

	public Transform uiTrans_anchorBC;

	public Transform uiTrans_anchorTL;

	public Transform uiTrans_anchorTR;

	public Transform uiTrans_anchorML;

	public Transform uiTrans_anchorMR;

	public Transform uiTrans_anchorBL;

	public Transform uiTrans_anchorBR;

	public Transform uiTrans_anchorTMM;

	public Transform uiTrans_anchorBMM;

	public GameObject uiObj_btnSkip;

	public Transform uiTrans_speak;

	public UILabel uiLabel_speak;

	public UI2DSprite uiSprite_speaker;

	public UITexture uiTexture_speakBgS;

	public UITexture uiTexture_speakBgB;

	public Transform uiTrans_dialog;

	public UIController ctrl_reverse;

	public UILabel uiLabel_dialog;

	public UI2DSprite uiSprite_introS;

	public UI2DSprite uiSprite_introB;

	public UI2DSprite uiSprite_pin;

	public UILabel uiLabel_tips;

	public Transform uiTrans_mask;

	public UI2DSprite uiSprite_maskT;

	public UI2DSprite uiSprite_maskB;

	public UI2DSprite uiSprite_maskL;

	public UI2DSprite uiSprite_maskR;

	public UI2DSprite uiSprite_circle;

	public BoxCollider uiCollider_confirm;

	public UIEventTrigger uiEvent_click;

	public Transform uiTrans_effect;

	public UI2DSprite uiSprite_editor;

	public UI2DSprite uiSprite_mask;

	private int _closeType;

	private string _highLightNodePath = string.Empty;

	private GameObject _behighLightObject;

	private TutorialAction _activateAction;

	private Vector2 _activateActionPos = Vector2.zero;

	private string _endGoto = "";

	private uint _voiceId;

	private MaskParams _mask;

	private Transform _anchor;

	public int TutNum { get; private set; }

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		GLMisc.SetActive(uiTexture_speakBgS.gameObject, in_enable: true);
		GLMisc.SetActive(uiTexture_speakBgB.gameObject, !GLMisc.GetActive(uiTexture_speakBgS.gameObject));
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial_Combat_SetContent>(CallBack_SetContent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial_Combat_ActivateAction>(CallBack_ActiveAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial_Combat_Continue>(CallBack_ContinueSpeak);
		GLMisc.SetActive(uiObj_btnSkip, in_enable: false);
		GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: false);
	}

	public override void Term()
	{
		base.Term();
		if (_voiceId != 0 && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopSFX(_voiceId, isloop: false);
			_voiceId = 0u;
		}
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial_Combat_SetContent>(CallBack_SetContent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial_Combat_ActivateAction>(CallBack_ActiveAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial_Combat_Continue>(CallBack_ContinueSpeak);
		if (!GLMisc.InCity() && MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().Paused && (!MonoSingleton<UIMgr>.Valid() || !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Guide)))
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
		}
		if (!_endGoto.IsNullOrEmpty())
		{
			HelperGotoUI.Go(_endGoto);
			_endGoto = "";
		}
		_highLightNodePath = string.Empty;
		_behighLightObject = null;
		_activateAction = TutorialAction.None;
		_activateActionPos = Vector2.zero;
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (!_highLightNodePath.IsNullOrEmpty())
		{
			trySetHighLight();
		}
		else if (_behighLightObject != null && _activateAction == TutorialAction.Click)
		{
			Vector3 localPosition = uiTrans_clickAction.localPosition;
			localPosition.x += _activateActionPos.x;
			localPosition.y += _activateActionPos.y;
			uiTrans_clickAction.localPosition = localPosition;
		}
		UpdatePosition();
	}

	public override void CloseAnimStart()
	{
		base.CloseAnimStart();
		PlayAnim(ANIM_DISAPPEAR, DIALOG_LAYER);
	}

	public void CB_Confirm()
	{
		if (uiEvent_click != null && uiEvent_click.onClick != null)
		{
			EventDelegate.Execute(uiEvent_click.onClick);
		}
		CB_highLightConfirm();
	}

	public void CB_highLightConfirm()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_UI", "UI_Click_01");
		}
		_highLightNodePath = string.Empty;
		if (_behighLightObject != null)
		{
			_behighLightObject.SendMessage("DoClick", SendMessageOptions.DontRequireReceiver);
		}
		_behighLightObject = null;
		_activateAction = TutorialAction.None;
		_activateActionPos = Vector2.zero;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { PrefabName });
	}

	public void CB_skip()
	{
		Singleton<TutorialManager>.Get().Tutorial_end();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { PrefabName });
	}

	private void CallBack_SetContent(int num, MaskParams maskParam, DialogParams dialogParam, string tips, bool pause, int closeType, float duration, bool skip, string endGoto)
	{
		GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: false);
		_mask = maskParam;
		TutNum = num;
		_closeType = closeType;
		_endGoto = endGoto;
		uiLabel_tips.text = tips;
		if ((!GLMisc.InCity() && MonoSingleton<DCombatFramePlayer>.Valid() && !MonoSingleton<DCombatFramePlayer>.Get().Paused) & pause)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
		}
		_anchor = GetAnchor(dialogParam.anchor);
		uiTrans_mask.SetParent(_anchor);
		uiTrans_mask.localPosition = Vector3.zero;
		GLMisc.SetActive(uiSprite_circle.gameObject, in_enable: false);
		GLMisc.SetActive(uiSprite_maskT.gameObject, in_enable: false);
		GLMisc.SetActive(uiSprite_maskB.gameObject, in_enable: false);
		GLMisc.SetActive(uiSprite_maskL.gameObject, in_enable: false);
		GLMisc.SetActive(uiSprite_maskR.gameObject, in_enable: false);
		GLMisc.SetActive(uiTrans_effect, in_enable: false);
		PlayEffect(string.Empty, 0f, 0f);
		if (string.IsNullOrEmpty(dialogParam.dialog))
		{
			GLMisc.SetActive(uiTrans_dialog.gameObject, in_enable: false);
			GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: false);
		}
		else
		{
			if (string.IsNullOrEmpty(dialogParam.portrait))
			{
				GLMisc.SetActive(uiTrans_dialog.gameObject, in_enable: true);
				GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: false);
				uiLabel_dialog.text = dialogParam.dialog;
				GLMisc.SetActive(uiTrans_dialog.gameObject, in_enable: true);
				uiTrans_dialog.SetParent(_anchor);
				uiTrans_dialog.localPosition = new Vector3(dialogParam.x, dialogParam.y, 0f);
				if (dialogParam.width == 0 || dialogParam.height == 0)
				{
					uiLabel_dialog.overflowMethod = UILabel.Overflow.ResizeHeight;
				}
				else
				{
					uiLabel_dialog.overflowMethod = UILabel.Overflow.ShrinkContent;
					uiLabel_dialog.width = dialogParam.width;
					uiLabel_dialog.height = dialogParam.height;
				}
				if (uiLabel_dialog.height < 90)
				{
					GLMisc.SetActive(uiSprite_introS.gameObject, in_enable: true);
					GLMisc.SetActive(uiSprite_introB.gameObject, in_enable: false);
				}
				else
				{
					GLMisc.SetActive(uiSprite_introS.gameObject, in_enable: false);
					GLMisc.SetActive(uiSprite_introB.gameObject, in_enable: true);
				}
				GLMisc.SetActive(uiSprite_pin.gameObject, dialogParam.pin);
				switch (dialogParam.dir)
				{
				case PinDirection.Up:
					uiSprite_pin.transform.localPosition = new Vector3(0f, (float)dialogParam.height / 2f + 2f, 0f);
					uiSprite_pin.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
					break;
				case PinDirection.Down:
					uiSprite_pin.transform.localPosition = new Vector3(0f, (float)(-dialogParam.height) / 2f - 2f, 0f);
					uiSprite_pin.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
					break;
				case PinDirection.Left:
					uiSprite_pin.transform.localPosition = new Vector3(0f, (float)(-dialogParam.width) / 2f - 2f, 0f);
					uiSprite_pin.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
					break;
				case PinDirection.Right:
					uiSprite_pin.transform.localPosition = new Vector3(0f, (float)dialogParam.width / 2f + 2f, 0f);
					uiSprite_pin.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
					break;
				}
				uiSprite_pin.flip = (dialogParam.reverse ? UIBasicSprite.Flip.Horizontally : UIBasicSprite.Flip.Nothing);
			}
			else
			{
				GLMisc.SetActive(uiTrans_dialog.gameObject, in_enable: false);
				GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: true);
				ctrl_reverse.Switch(dialogParam.reverse ? 1 : 0);
				uiLabel_speak.text = dialogParam.dialog;
				GLMisc.SetActive(uiTexture_speakBgS.gameObject, uiLabel_speak.height < 100);
				GLMisc.SetActive(uiTexture_speakBgB.gameObject, !GLMisc.GetActive(uiTexture_speakBgS.gameObject));
				if (!string.IsNullOrEmpty(dialogParam.portrait))
				{
					if (dialogParam.isEnemy)
					{
						uiSprite_speaker.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Enemy.GetSprite(dialogParam.portrait);
					}
					else
					{
						uiSprite_speaker.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(dialogParam.portrait);
					}
				}
				else
				{
					uiSprite_speaker.sprite2D = null;
				}
				GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: true);
				uiTrans_speak.SetParent(_anchor);
				uiTrans_speak.localPosition = new Vector3(dialogParam.x, dialogParam.y, 0f);
			}
			PlayAnim(ANIM_TIP, TIP_LAYER);
			PlayAnim(ANIM_EJECT, DIALOG_LAYER);
		}
		if (!dialogParam.voice.IsNullOrEmpty())
		{
			uint num2 = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(dialogParam.voice);
			if (num2 != 0)
			{
				_voiceId = num2;
			}
		}
		_highLightNodePath = maskParam.path;
		if (string.IsNullOrEmpty(_highLightNodePath))
		{
			uiCollider_confirm.center = maskParam.rect.min;
			uiCollider_confirm.size = new Vector3(5000f, 5000f);
			GLMisc.SetActive(uiEvent_click.gameObject, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiEvent_click.gameObject, in_enable: true);
		}
		GLMisc.SetActive(uiTrans_clickAction.gameObject, in_enable: false);
		GLMisc.SetActive(uiTrans_slideAction.gameObject, in_enable: false);
		GLMisc.SetActive(uiTrans_combatAction.gameObject, in_enable: false);
		if (maskParam.effect == TutorialEffect.None)
		{
			PlayEffect(string.Empty, 0f, 0f);
		}
		else
		{
			uiTrans_effect.transform.SetParent(_anchor);
			PlayEffect(maskParam.effect.ToString(), maskParam.scaleX, maskParam.scaleY);
		}
		uiCollider_confirm.enabled = false;
		if (duration > 0f)
		{
			if (_closeType == 1)
			{
				DelayInvoke(duration, () =>
				{
					if (uiCollider_confirm != null)
					{
						uiCollider_confirm.enabled = true;
					}
				});
			}
			else if (_closeType == 2)
			{
				DelayInvoke(duration, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { PrefabName });
				});
			}
		}
		else if (_closeType == 1)
		{
			uiCollider_confirm.enabled = true;
		}
		else if (_closeType == 2)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { PrefabName });
		}
		GLMisc.SetActive(uiObj_btnSkip, in_enable: false);
		float delay = 15f;
		DelayInvokeOnce(delay, () =>
		{
			if (uiObj_btnSkip != null)
			{
				GLMisc.SetActive(uiObj_btnSkip, in_enable: true);
			}
		});
	}

	private void CallBack_ActiveAction(TutorialAction type, Vector2 pos, bool showClickEffect, int parentAnchor)
	{
		Transform transform = null;
		switch (type)
		{
		case TutorialAction.Slide:
			GLMisc.SetActive(uiTrans_slideAction.gameObject, in_enable: true);
			transform = uiTrans_slideAction;
			PlayAnim(ANIM_SLIDE, ACTION_LAYER);
			break;
		case TutorialAction.Click:
			if (_highLightNodePath.IsNullOrEmpty())
			{
				GLMisc.SetActive(uiTrans_clickAction.gameObject, in_enable: true);
				transform = uiTrans_clickAction;
				PlayAnim(ANIM_CLICK, ACTION_LAYER);
			}
			else
			{
				uiTrans_clickAction.localPosition = pos;
				_activateAction = type;
				_activateActionPos = pos;
			}
			break;
		case TutorialAction.Attack:
			GLMisc.SetActive(uiTrans_combatAction.gameObject, in_enable: true);
			transform = uiTrans_combatAction;
			PlayAnim(ANIM_ATTACK, ACTION_LAYER);
			break;
		case TutorialAction.Move:
			GLMisc.SetActive(uiTrans_combatAction.gameObject, in_enable: true);
			transform = uiTrans_combatAction;
			PlayAnim(ANIM_MOVE, ACTION_LAYER);
			break;
		case TutorialAction.Charge:
			GLMisc.SetActive(uiTrans_combatAction.gameObject, in_enable: true);
			transform = uiTrans_combatAction;
			PlayAnim(ANIM_CHARGE, ACTION_LAYER);
			break;
		case TutorialAction.Dodge:
			GLMisc.SetActive(uiTrans_combatAction.gameObject, in_enable: true);
			transform = uiTrans_combatAction;
			PlayAnim(ANIM_DODGE, ACTION_LAYER);
			break;
		}
		if (transform != null)
		{
			Transform anchor = GetAnchor((UIAnchorPosition)parentAnchor);
			transform.SetParent(anchor);
			transform.localPosition = pos;
		}
	}

	private void CallBack_ContinueSpeak(bool enabled)
	{
		if (_voiceId != 0 && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			if (enabled)
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(_voiceId);
			}
			else
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopSFX(_voiceId, isloop: false);
			}
		}
	}

	private void trySetHighLight()
	{
		if (_highLightNodePath.IsNullOrEmpty() || MonoSingleton<UIMgr>.Get().IsProhibit() || (GLMisc.InCity() && MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().IsInSchemaSwitch()))
		{
			return;
		}
		string[] array = _highLightNodePath.Split('/');
		if (array.Length < 2)
		{
			return;
		}
		string text = array[0];
		string text2 = _highLightNodePath.Replace(text + "/", "");
		UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(text);
		if (uI == null)
		{
			return;
		}
		GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: true);
		Transform transform = uI.transform.Find(text2);
		if (transform == null || (text2.Contains("UIComponent_dungeonEntrance_") && transform.transform.localScale != Vector3.one))
		{
			return;
		}
		if (uiEvent_click != null)
		{
			UIEventTrigger component = transform.gameObject.GetComponent<UIEventTrigger>();
			if (component != null)
			{
				uiEvent_click.onClick.AddRange(component.onClick);
			}
			_behighLightObject = transform.gameObject;
		}
		if (_activateAction == TutorialAction.Click)
		{
			GLMisc.SetActive(uiTrans_clickAction.gameObject, in_enable: true);
			Vector3 localPosition = uiTrans_clickAction.localPosition;
			localPosition.x += _activateActionPos.x;
			localPosition.y += _activateActionPos.y;
			uiTrans_clickAction.localPosition = localPosition;
			uiTrans_clickAction.localScale = GetScaleByArea(localPosition);
			PlayAnim(ANIM_CLICK, ACTION_LAYER);
		}
		MonoSingleton<UIMgr>.Get().UpdateUIDepth(this);
		GLMisc.SetActive(uiSprite_mask.gameObject, in_enable: false);
		_highLightNodePath = string.Empty;
	}

	private Vector2 GetScaleByArea(Vector2 pos)
	{
		int num = ((pos.x <= 0f) ? 1 : (-1));
		int num2 = ((pos.y >= 0f) ? 1 : (-1));
		return new Vector2(num, num2);
	}

	private void PlayEffect(string effect, float scaleX, float scaleY)
	{
		int childCount = uiTrans_effect.childCount;
		if (childCount > 0)
		{
			for (int i = 0; i < childCount; i++)
			{
				Transform child = uiTrans_effect.GetChild(i);
				if (child != null)
				{
					Object.Destroy(child.gameObject);
				}
			}
		}
		if (string.IsNullOrEmpty(effect))
		{
			return;
		}
		string path = _PATH_EFFECT_PREFAB + effect;
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
		if (!(gameObject != null))
		{
			return;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		if (gameObject2 != null)
		{
			gameObject2.transform.parent = uiTrans_effect;
			gameObject2.transform.localRotation = Quaternion.identity;
			if (scaleX > 0f && scaleY > 0f)
			{
				gameObject2.transform.localScale = new Vector3(scaleX, scaleY, 1f);
			}
			else
			{
				gameObject2.transform.localScale = Vector3.one;
			}
			gameObject2.transform.localPosition = Vector3.zero;
			Misc.SetLayer(gameObject2, uiTrans_effect.gameObject.layer);
			DynamicEffectLayer dynamicEffectLayer = gameObject2.SafeAddComponent<DynamicEffectLayer>();
			dynamicEffectLayer.uipanel = base.gameObject.GetComponent<UIPanel>();
			dynamicEffectLayer._dynamicOrder = 1;
			Animation component = gameObject2.GetComponent<Animation>();
			if (component != null)
			{
				component.Play();
			}
		}
	}

	private Transform GetAnchor(UIAnchorPosition anchor)
	{
		Transform result = uiObj_UIContent.transform;
		switch (anchor)
		{
		case UIAnchorPosition.TopLeft:
			result = uiTrans_anchorTL;
			break;
		case UIAnchorPosition.TopCenter:
			result = uiTrans_anchorTC;
			break;
		case UIAnchorPosition.TopRight:
			result = uiTrans_anchorTR;
			break;
		case UIAnchorPosition.MiddleLeft:
			result = uiTrans_anchorML;
			break;
		case UIAnchorPosition.MiddleCenter:
			result = uiObj_UIContent.transform;
			break;
		case UIAnchorPosition.MiddleRight:
			result = uiTrans_anchorMR;
			break;
		case UIAnchorPosition.BottomLeft:
			result = uiTrans_anchorBL;
			break;
		case UIAnchorPosition.BottomCenter:
			result = uiTrans_anchorBC;
			break;
		case UIAnchorPosition.BottomRight:
			result = uiTrans_anchorBR;
			break;
		case UIAnchorPosition.TopMiddleMiddle:
			result = uiTrans_anchorTMM;
			break;
		case UIAnchorPosition.BottomMiddleMiddle:
			result = uiTrans_anchorBMM;
			break;
		}
		return result;
	}

	private void UpdatePosition()
	{
		if (string.IsNullOrEmpty(_mask.path) || !_mask.search)
		{
			SetPosition(_mask, null, _anchor);
		}
		else if (!(_behighLightObject == null))
		{
			SetPosition(_mask, _behighLightObject.transform, _anchor);
		}
	}

	private Vector3 GetPosition(float offsetX, float offsetY, Transform node, Transform anchor)
	{
		Vector3 vector = Vector3.zero;
		if (node != null)
		{
			vector = node.position;
			if (anchor != null)
			{
				vector = anchor.InverseTransformPoint(vector);
			}
		}
		vector.x += offsetX;
		vector.y += offsetY;
		return vector;
	}

	private void SetPosition(MaskParams maskParam, Transform node, Transform anchor)
	{
		Vector3 position = GetPosition(maskParam.rect.x, maskParam.rect.y, node, anchor);
		float num = Mathf.Round(position.x);
		float num2 = Mathf.Round(position.y);
		int num3 = (int)maskParam.rect.width / 2 * 2;
		int num4 = (int)maskParam.rect.height / 2 * 2;
		Vector3 localPosition = uiSprite_maskT.gameObject.transform.localPosition;
		Vector3 localPosition2 = uiSprite_maskB.gameObject.transform.localPosition;
		Vector3 localPosition3 = uiSprite_maskL.gameObject.transform.localPosition;
		Vector3 localPosition4 = uiSprite_maskR.gameObject.transform.localPosition;
		localPosition.y = num2 + (float)(num4 / 2);
		uiSprite_maskT.gameObject.transform.localPosition = localPosition;
		localPosition2.y = num2 - (float)(num4 / 2);
		uiSprite_maskB.gameObject.transform.localPosition = localPosition2;
		localPosition3.x = num - (float)(num3 / 2);
		localPosition3.y = num2;
		uiSprite_maskL.gameObject.transform.localPosition = localPosition3;
		localPosition4.x = num + (float)(num3 / 2);
		localPosition4.y = num2;
		uiSprite_maskR.gameObject.transform.localPosition = localPosition4;
		if (maskParam.circle)
		{
			GLMisc.SetActive(uiSprite_circle.gameObject, in_enable: true);
			Vector3 localPosition5 = uiSprite_circle.gameObject.transform.localPosition;
			localPosition5.x = (localPosition3.x + localPosition4.x) / 2f;
			localPosition5.y = (localPosition.y + localPosition2.y) / 2f;
			uiSprite_circle.gameObject.transform.localPosition = localPosition5;
			uiSprite_circle.width = num3;
			uiSprite_circle.height = num4;
		}
		else
		{
			GLMisc.SetActive(uiSprite_circle.gameObject, in_enable: false);
		}
		Vector3 localPosition6 = uiSprite_editor.gameObject.transform.localPosition;
		localPosition6.x = (localPosition3.x + localPosition4.x) / 2f;
		localPosition6.y = (localPosition.y + localPosition2.y) / 2f;
		uiSprite_editor.gameObject.transform.localPosition = localPosition6;
		uiSprite_editor.width = num3;
		uiSprite_editor.height = num4;
		Vector3 localPosition7 = uiTrans_effect.gameObject.transform.localPosition;
		localPosition7.x = Mathf.Round(position.x);
		localPosition7.y = Mathf.Round(position.y);
		uiTrans_effect.gameObject.transform.localPosition = localPosition7;
		if (maskParam.mask)
		{
			if (maskParam.rect.width == 0f || maskParam.rect.height == 0f)
			{
				GLMisc.SetActive(uiSprite_circle.gameObject, in_enable: false);
				GLMisc.SetActive(uiSprite_maskT.gameObject, in_enable: true);
				GLMisc.SetActive(uiSprite_maskB.gameObject, in_enable: true);
				GLMisc.SetActive(uiSprite_maskL.gameObject, in_enable: false);
				GLMisc.SetActive(uiSprite_maskR.gameObject, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiSprite_maskT.gameObject, in_enable: true);
				GLMisc.SetActive(uiSprite_maskB.gameObject, in_enable: true);
				GLMisc.SetActive(uiSprite_maskL.gameObject, in_enable: true);
				GLMisc.SetActive(uiSprite_maskR.gameObject, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiSprite_circle.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskT.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskB.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskL.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskR.gameObject, in_enable: false);
		}
		if (maskParam.effect == TutorialEffect.None)
		{
			GLMisc.SetActive(uiTrans_effect, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiTrans_effect, in_enable: true);
		}
	}
}
