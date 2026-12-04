using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITailingNpc : UIEntityWindow
{
	protected class UIB_UITailingNpc
	{
		public ExSlider warnSlider { get; protected set; }

		public ExImage fill { get; protected set; }

		public ExText exitTime { get; protected set; }

		public GameObject checkState { get; protected set; }

		public GameObject tailingState { get; protected set; }

		public GameObject missing { get; protected set; }

		public GameObject npcPoint { get; protected set; }

		public ExImage stateIcon { get; protected set; }

		public ExButton btnExit { get; protected set; }

		public RectTransform miniMap { get; protected set; }

		public RectTransform countDownEffect { get; protected set; }

		public RectTransform stateEffect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExSlider>("warnSlider", out var value);
			warnSlider = value;
			__binding.TryGetVariableValue<ExImage>("fill", out var value2);
			fill = value2;
			__binding.TryGetVariableValue<ExText>("exitTime", out var value3);
			exitTime = value3;
			__binding.TryGetVariableValue<GameObject>("checkState", out var value4);
			checkState = value4;
			__binding.TryGetVariableValue<GameObject>("tailingState", out var value5);
			tailingState = value5;
			__binding.TryGetVariableValue<GameObject>("missing", out var value6);
			missing = value6;
			__binding.TryGetVariableValue<GameObject>("npcPoint", out var value7);
			npcPoint = value7;
			__binding.TryGetVariableValue<ExImage>("stateIcon", out var value8);
			stateIcon = value8;
			__binding.TryGetVariableValue<ExButton>("btnExit", out var value9);
			btnExit = value9;
			__binding.TryGetVariableValue<RectTransform>("miniMap", out var value10);
			miniMap = value10;
			__binding.TryGetVariableValue<RectTransform>("countDownEffect", out var value11);
			countDownEffect = value11;
			__binding.TryGetVariableValue<RectTransform>("stateEffect", out var value12);
			stateEffect = value12;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITailingNpc",
		parentPath = "NpcTailing",
		layer = EUILayer.Normal
	};

	private float radius = 130f;

	public int cid;

	private UIEffectEntityView missEffect;

	private UIEffectEntityView stateEffect;

	private TailingState _currentState;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITailingNpc ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITailingNpc();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		ShowMissingEffect().Forget();
	}

	protected override void OnHide()
	{
		if (missEffect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(missEffect);
			missEffect = null;
		}
		if (stateEffect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(stateEffect);
			stateEffect = null;
		}
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnExit.onClick.AddListener(OnClickExit);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private TailingState GetTailingState(float warnValue)
	{
		if (warnValue >= 0.8f)
		{
			return TailingState.Danger;
		}
		if (warnValue >= 0.3f)
		{
			return TailingState.Warning;
		}
		return TailingState.Safe;
	}

	public void SetTailingWarnValue(float value)
	{
		TailingState tailingState = GetTailingState(value);
		ui.warnSlider.value = value;
		ui.missing.SetActive(value: false);
		ui.tailingState.SetActive(value: true);
		if (tailingState != _currentState)
		{
			_currentState = tailingState;
			SetImageSprite(ui.fill, APIUITailingNpc.GetTailingFillImage(tailingState));
			SetImageSprite(ui.stateIcon, APIUITailingNpc.GetStateIcon(tailingState));
			ShowStateEffect(tailingState).Forget();
		}
	}

	public void SetNpcPointPos(float distancePro, Vector3 forward)
	{
		if (distancePro > 0f)
		{
			distancePro = Mathf.Min(distancePro, 1f);
			Vector3 vector = Vector3.Normalize(forward) * distancePro * radius;
			ui.npcPoint.transform.localPosition = new Vector3(vector.x, vector.z, 0f);
		}
		else
		{
			ui.npcPoint.transform.localPosition = Vector3.zero;
		}
	}

	public void SetExitRemainTime(float remainTime)
	{
		ui.exitTime.text = $"{Math.Ceiling(remainTime)}秒";
		ui.tailingState.SetActive(value: false);
		ui.missing.SetActive(value: true);
	}

	public void Reset()
	{
		ui.warnSlider.value = 0f;
		SetImageSprite(ui.fill, APIUITailingNpc.GetTailingFillImage(TailingState.Safe));
		ui.tailingState.SetActive(value: false);
		ui.missing.SetActive(value: false);
	}

	private void OnClickExit()
	{
		MsgDispatcher.Broadcast(MsgEventType.TailingGamePause, arg1: true);
		OpenUIAsync<UITailingTips>(UD_TailingTips.Create(2, cid));
	}

	private async UniTaskVoid ShowMissingEffect()
	{
		if (missEffect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(missEffect);
			missEffect = null;
		}
		missEffect = Singleton<UIEffectManager>.Instance.CreateEntity(APIUITailingNpc.GetCountDownEffectPath());
		await Singleton<UIEffectManager>.Instance.LoadEntity(missEffect, ui.countDownEffect.transform);
	}

	private async UniTaskVoid ShowStateEffect(TailingState state)
	{
		if (stateEffect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(stateEffect);
			stateEffect = null;
		}
		stateEffect = Singleton<UIEffectManager>.Instance.CreateEntity(APIUITailingNpc.GetStateEffect(state));
		await Singleton<UIEffectManager>.Instance.LoadEntity(stateEffect, ui.stateEffect.transform);
	}
}
