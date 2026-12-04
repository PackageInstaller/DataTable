using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILoadingEffect : UIEntityWindow
{
	protected class UIB_UILoadingEffect
	{
		public RectTransform effect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("effect", out var value);
			effect = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILoadingEffect",
		layer = EUILayer.Loading,
		businessType = 2,
		permanent = true
	};

	private UIEffectEntityView _effect;

	private string _curEffectPath;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILoadingEffect ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILoadingEffect();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public async UniTaskVoid ShowEffect(string effectPath)
	{
		_curEffectPath = effectPath;
		UIEffectEntityView rEntity = Singleton<UIEffectManager>.Instance.CreateEntity(effectPath);
		if (await Singleton<UIEffectManager>.Instance.LoadEntity(rEntity, ui.effect) != EntityLoadState.Error)
		{
			if (_curEffectPath != effectPath)
			{
				Singleton<UIEffectManager>.Instance.HideEntity(rEntity);
			}
			else
			{
				_effect = rEntity;
			}
		}
	}

	public async UniTask StopEffect()
	{
		if (_effect != null)
		{
			if (_effect.controller.threePart && _effect.controller.endDuration > 0f)
			{
				_effect.controller.curPlayStage = EffectControlBehaviour.EEffectStageType.End;
				await UniTask.Delay((int)(_effect.controller.endDuration * 1000f));
			}
			Singleton<UIEffectManager>.Instance.HideEntity(_effect);
			_effect = null;
		}
		_curEffectPath = null;
	}
}
