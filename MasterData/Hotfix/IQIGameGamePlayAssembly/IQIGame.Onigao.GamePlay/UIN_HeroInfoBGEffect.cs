using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoBGEffect : UIBaseNode
{
	protected class UIB_UIN_HeroInfoBGEffect
	{
		public Animator fX_UI_qiehuan_hong { get; protected set; }

		public Animator fX_UI_qiehuan_lan { get; protected set; }

		public ExCanvas bGEffect { get; protected set; }

		public Animation bGAniamtion { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Animator>("fX_UI_qiehuan_hong", out var value);
			fX_UI_qiehuan_hong = value;
			__binding.TryGetVariableValue<Animator>("fX_UI_qiehuan_lan", out var value2);
			fX_UI_qiehuan_lan = value2;
			__binding.TryGetVariableValue<ExCanvas>("bGEffect", out var value3);
			bGEffect = value3;
			__binding.TryGetVariableValue<Animation>("bGAniamtion", out var value4);
			bGAniamtion = value4;
		}
	}

	private enum EPlayStage
	{
		Change,
		Loop
	}

	private EHeroInfoBGEffectType _curType;

	private EHeroInfoBGEffectType _targetType;

	private EPlayStage _curStage;

	private float _curTime;

	private float _blueTime;

	private List<Renderer> _renderers = new List<Renderer>();

	protected UIB_UIN_HeroInfoBGEffect ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoBGEffect();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_curType = EHeroInfoBGEffectType.Red;
		_curStage = EPlayStage.Loop;
		_renderers.Clear();
		_renderers.AddRange(ui.fX_UI_qiehuan_hong.GetComponentsInChildren<Renderer>());
		_renderers.AddRange(ui.fX_UI_qiehuan_lan.GetComponentsInChildren<Renderer>());
	}

	protected override void OnShow()
	{
		for (int i = 0; i < _renderers.Count; i++)
		{
			_renderers.get_Item(i).sortingLayerName = ui.bGEffect.sortingLayerName;
			_renderers.get_Item(i).sortingOrder = ui.bGEffect.sortingOrder + 1;
		}
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_renderers.Clear();
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		_curTime += dt;
		if (_curStage == EPlayStage.Change)
		{
			if (_curTime > 2f)
			{
				_curStage = EPlayStage.Loop;
			}
		}
		else if (_curType != _targetType)
		{
			_curStage = EPlayStage.Change;
			_curType = _targetType;
			_curTime = 0f;
		}
		else if (_curTime > 3f)
		{
			_curTime = 2f;
		}
		AnimUpdate();
	}

	public void ShowBg(EHeroInfoBGEffectType type)
	{
		_targetType = type;
		string animation = ((_targetType == EHeroInfoBGEffectType.Red) ? "UIHeroInfo_red" : "UIHeroInfo_blue");
		ui.bGAniamtion.CrossFade(animation, 0.2f);
	}

	private void AnimUpdate()
	{
		Animator mainAnimator = ((_curType == EHeroInfoBGEffectType.Red) ? ui.fX_UI_qiehuan_hong : ui.fX_UI_qiehuan_lan);
		Animator endAnimator = ((_curType == EHeroInfoBGEffectType.Red) ? ui.fX_UI_qiehuan_lan : ui.fX_UI_qiehuan_hong);
		switch (_curStage)
		{
		case EPlayStage.Change:
			HandleChangeState(mainAnimator, endAnimator);
			break;
		case EPlayStage.Loop:
			HandleLoopState(mainAnimator, endAnimator);
			break;
		}
	}

	private void HandleChangeState(Animator mainAnimator, Animator endAnimator)
	{
		if (mainAnimator != null)
		{
			mainAnimator.gameObject.SetActive(value: true);
			float curTime = _curTime;
			mainAnimator.speed = 0f;
			float normalizedTime = Mathf.Clamp(curTime, 0f, 2f) / 5f;
			mainAnimator.Play(0, -1, normalizedTime);
		}
		if (endAnimator != null)
		{
			endAnimator.speed = 0f;
			float normalizedTime2 = Mathf.Clamp(3f + _curTime, 3f, 5f) / 5f;
			endAnimator.Play(0, -1, normalizedTime2);
		}
	}

	private void HandleLoopState(Animator mainAnimator, Animator endAnimator)
	{
		if (mainAnimator != null)
		{
			mainAnimator.gameObject.SetActive(value: true);
			mainAnimator.speed = 0f;
			float num = 1f;
			float num2 = (_curTime - 2f) % num;
			float normalizedTime = (2f + num2) / 5f;
			mainAnimator.Play(0, -1, normalizedTime);
		}
		if (endAnimator != null)
		{
			endAnimator.gameObject.SetActive(value: false);
		}
	}
}
