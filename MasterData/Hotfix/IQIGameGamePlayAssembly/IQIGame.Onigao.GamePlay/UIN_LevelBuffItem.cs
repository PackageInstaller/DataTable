using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LevelBuffItem : UIBaseNode
{
	protected class UIB_UIN_LevelBuffItem
	{
		public ExImage icon { get; protected set; }

		public ExText count { get; protected set; }

		public ExButton btn { get; protected set; }

		public ExText time { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("count", out var value2);
			count = value2;
			__binding.TryGetVariableValue<ExButton>("btn", out var value3);
			btn = value3;
			__binding.TryGetVariableValue<ExText>("time", out var value4);
			time = value4;
		}
	}

	private const float BlinkThreshold = 5f;

	private LevelBuffData _buffData;

	private ExImage _buffIcon;

	private ExText _stackCount;

	private ExText _countDown;

	private CanvasGroup _canvasGroup;

	private float _updateTimer;

	protected UIB_UIN_LevelBuffItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LevelBuffItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffIcon = ui.icon;
		_stackCount = ui.count;
		_countDown = ui.time;
		_canvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
		ui.btn.onClick.AddListener(OnBuffClick);
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		Singleton<CodeBasedBlinkEffectGenerator>.Instance.StopBlink(_canvasGroup);
		_updateTimer = 0f;
	}

	protected override void OnDispose()
	{
	}

	public void ShowByData(LevelBuffData buffData)
	{
		Show();
		Refresh(buffData);
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		_updateTimer += unscaledDt;
		if (_updateTimer > 0.5f)
		{
			_updateTimer = 0f;
			UpdateCountdown();
		}
	}

	private void UpdateCountdown()
	{
		int num = _buffData.endTime - Singleton<GameServerModule>.Instance.ServerTimestampSec;
		if ((float)num > 5f)
		{
			Singleton<CodeBasedBlinkEffectGenerator>.Instance.StopBlink(_canvasGroup);
		}
		else
		{
			Singleton<CodeBasedBlinkEffectGenerator>.Instance.StartBlink(_canvasGroup, 1f, 1f, 0.5f);
		}
		if (num > 0)
		{
			_countDown.text = APICommon.SecondsToHMS(num);
		}
		else
		{
			_countDown.text = string.Empty;
		}
	}

	private void Refresh(LevelBuffData buffData)
	{
		SetImageSprite(_buffIcon, buffData.cfgBuff.Icon_fullPath);
		_stackCount.text = ((buffData.stack > 1) ? buffData.stack.ToString() : string.Empty);
		_buffData = buffData;
		UpdateCountdown();
	}

	private void OnBuffClick()
	{
		OpenUI<UILevelBuff>(UD_LevelBuff.Create(_buffData));
	}
}
