#define LOG_WARNING
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class LoginLoadingPanelController : APanelController
{
	private MonoLoginLoadingPanelController monoData;

	private float _value;

	private float _curValue;

	private bool _inProgress;

	private bool _toClose;

	private const float _lerpTime = 0.1f;

	private float _accTime;

	private int _vfxVolume;

	private const float delayBeforeClose = 0.3f;

	private float _delayTimer;

	private string _curValueStr;

	protected override void OnOpen()
	{
		_delayTimer = 0f;
		_curValue = 0f;
		_toClose = false;
		_value = 0f;
		_inProgress = true;
		AddUpdate();
		Signals.Get<LoadingPanelSignal>().AddListener(OnRefreshPanel);
		monoData.txtSlider.SetText("0");
	}

	protected override void OnClose()
	{
		_inProgress = false;
		RemoveUpdate();
		Signals.Get<LoadingPanelSignal>().RemoveListener(OnRefreshPanel);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		_accTime += Time.deltaTime;
		monoData.sliderValue.value = _curValue;
		_curValueStr = Mathf.Clamp(Mathf.RoundToInt(_curValue * 100f), 0, 100).ToString();
		monoData.txtSlider.SetText(_curValueStr);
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
		_curValue = math.min(math.lerp(_curValue, _value, _accTime / 0.1f), 1f);
	}

	private void OnRefreshPanel(float value, bool close)
	{
		_accTime = 0f;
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
			monoData = GetComponent<MonoLoginLoadingPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
