#define LOG_WARNING
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class LoadingBossPanelController : APanelController
{
	private MonoLoadingBossPanelController monoData;

	private int _tipTypeId;

	private float _value;

	private float _curValue;

	private bool _inProgress;

	private bool _toClose;

	private const float SPEED_PROGRESS = 2f;

	private int _vfxVolume;

	private const float delayBeforeClose = 0.3f;

	private float _delayTimer;

	protected override void OnOpen()
	{
		_delayTimer = 0f;
		_curValue = 0f;
		_inProgress = false;
		_toClose = false;
		_value = (Data as LoadingPanelData)?.value ?? 0f;
		_inProgress = true;
		monoData.txtSlider.SetText("0");
		AddUpdate();
		Signals.Get<LoadingPanelSignal>().AddListener(OnRefreshPanel);
		_vfxVolume = GameSettingManager.VfxVolumeV;
		AudioManager.Instance.SetRTPCValue("Option_SFX_Volume_Percent", 0f);
		Signals.Get<CommandUpdateSignal>().Dispatch(arg1: false);
		EventDoClose += DoClose;
	}

	private void DoClose()
	{
		Signals.Get<CommandUpdateSignal>().Dispatch(arg1: true);
	}

	protected override void OnClose()
	{
		EventDoClose -= DoClose;
		AudioManager.Instance.SetRTPCValue("Option_SFX_Volume_Percent", _vfxVolume);
		_inProgress = false;
		RemoveUpdate();
		Signals.Get<LoadingPanelSignal>().RemoveListener(OnRefreshPanel);
	}

	protected override void OnUpdate()
	{
		int value = Mathf.Clamp((int)(_curValue * 100f), 0, 100);
		monoData.txtSlider.SetText(IntToStringCache.ToStringCached(value));
		monoData.sliderValue.value = _curValue;
		if (_curValue >= _value)
		{
			if (!_toClose)
			{
				_inProgress = false;
				RemoveUpdate();
				return;
			}
			_delayTimer += Time.deltaTime;
			if (_delayTimer >= 0.3f)
			{
				_delayTimer = 0f;
				_inProgress = false;
				RemoveUpdate();
				CloseUI();
				return;
			}
		}
		_curValue += Time.deltaTime * 2f;
	}

	private void OnRefreshPanel(float value, bool close)
	{
		if (value <= _value)
		{
			CSnapLogInstance.Warning($"[Loading] Input value less then Cur value! {_value} =>{value}");
		}
		_value = value;
		if (close)
		{
			_toClose = close;
		}
		if (!_inProgress)
		{
			_inProgress = true;
			AddUpdate();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLoadingBossPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
