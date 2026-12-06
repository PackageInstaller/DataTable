using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonSpeak : UIBase
{
	private static readonly string DIALOG_LAYER = "UI_DungeonSpeak";

	private static readonly string ANIM_EJECT = "Eject";

	private static readonly string ANIM_DISAPPEAR = "Disappear";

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

	public Transform uiTrans_speak;

	public UILabel uiLabel_speak;

	public UI2DSprite uiSprite_speaker;

	public UITexture uiTexture_speakBgS;

	public UITexture uiTexture_speakBgB;

	private uint _voiceId;

	private Transform _anchor;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonSpeak_SetContent>(CallBack_SetContent);
		GLMisc.SetActive(uiTexture_speakBgS.gameObject, in_enable: true);
		GLMisc.SetActive(uiTexture_speakBgB.gameObject, !GLMisc.GetActive(uiTexture_speakBgS.gameObject));
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonSpeak_SetContent>(CallBack_SetContent);
		if (_voiceId != 0 && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopSFX(_voiceId, isloop: false);
			_voiceId = 0u;
		}
	}

	public override void CloseAnimStart()
	{
		base.CloseAnimStart();
		PlayAnim(ANIM_DISAPPEAR, DIALOG_LAYER);
	}

	private void CallBack_SetContent(DialogParams dialogParam, float duration)
	{
		_anchor = GetAnchor(dialogParam.anchor);
		if (string.IsNullOrEmpty(dialogParam.dialog))
		{
			GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: false);
		}
		else
		{
			if (string.IsNullOrEmpty(dialogParam.portrait))
			{
				GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiTrans_speak.gameObject, in_enable: true);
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
			PlayAnim(ANIM_EJECT, DIALOG_LAYER);
		}
		if (!dialogParam.voice.IsNullOrEmpty())
		{
			uint num = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(dialogParam.voice);
			if (num != 0)
			{
				_voiceId = num;
			}
		}
		if (duration > 0f)
		{
			DelayInvokeOnce(duration, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { PrefabName });
			});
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
}
