#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using ProtoCsmsg;
using UnityEngine;

namespace CSnap.Client;

public class loadingPanelController : APanelController
{
	private MonoLoadingPanelController monoData;

	private ModelLoading _modelLoading;

	private int _tipTypeId;

	private float _value;

	private float _curValue;

	private bool _inProgress;

	private bool _toClose;

	private const float SPEED_PROGRESS = 2f;

	private int _vfxVolume;

	private const float delayBeforeClose = 0.3f;

	private float _delayTimer;

	private uint _timer;

	private Action _fadeInEndCallBack;

	private bool _isEnterOfflineMode;

	private bool _isReady;

	private float _maxAssetProgress;

	private LoadingPercentParameter _loadingPercentParameter;

	private float _timeoutTimer;

	private const float TIMEOUT_DURATION = 5f;

	protected override void OnOpen()
	{
		_isEnterOfflineMode = false;
		Debug.Log("[Loading]:MatchLoadingPanelController  OnOpen");
		_delayTimer = 0f;
		_curValue = 0f;
		_inProgress = false;
		_toClose = false;
		_value = (Data as LoadingPanelData)?.value ?? 0f;
		_inProgress = true;
		monoData.txtSlider.SetText("0");
		AddUpdate();
		Signals.Get<LoadingPanelSignal>().AddListener(OnRefreshPanel);
		_modelLoading = ModelFacade4All.GetModel<ModelLoading>();
		if (_modelLoading != null)
		{
			Signals.Get<LoadingTipChanged>().AddListener(UpdateTipInfo);
			_tipTypeId = 1;
			_modelLoading.CreateTipListData(_tipTypeId);
		}
		monoData.btnBg.onClick.AddListener(OnButtonBGClick);
		_vfxVolume = GameSettingManager.VfxVolumeV;
		AudioManager.Instance.SetRTPCValue("Option_SFX_Volume_Percent", 0f);
		Signals.Get<CommandUpdateSignal>().Dispatch(arg1: false);
		EventDoClose += DoClose;
		_loadingPercentParameter = null;
		_isReady = false;
		Signals.Get<MatchLoadingStartSignal>().AddListener(OnMatchLoadingStart);
		Signals.Get<LoadingStartSignal>().AddListener(OnLoadingStart);
		RefreshSeasonInfo();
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
		if (_modelLoading != null)
		{
			Signals.Get<LoadingTipChanged>().RemoveListener(UpdateTipInfo);
			_modelLoading.ClearTipListData(_tipTypeId);
		}
		monoData.btnBg.onClick.RemoveListener(OnButtonBGClick);
		Signals.Get<MatchLoadingStartSignal>().RemoveListener(OnMatchLoadingStart);
		Signals.Get<LoadingStartSignal>().RemoveListener(OnLoadingStart);
		Signals.Get<GameReadySignal>().RemoveListener(OnGameReady);
		Signals.Get<LoadingMatchPanelSignal>().RemoveListener(OnRefreshMatchPanel);
		ClearTimer();
		if (_isEnterOfflineMode)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				uint sceneAndModeId = LevelUtils.GetSceneAndModeId(world);
				MonoSingleton<GuideManager>.Instance.CheckActiveGuideFlow((int)sceneAndModeId, FlowPrepareCompleteEnum.AssetComplete);
			}
		}
	}

	protected override void OnUpdate()
	{
		if (!_isEnterOfflineMode)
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
			return;
		}
		if (_curValue >= 1f && _isReady)
		{
			Close();
			return;
		}
		if (_timeoutTimer >= 5f)
		{
			_maxAssetProgress = 1f;
		}
		if (_maxAssetProgress < 1f)
		{
			_maxAssetProgress = _loadingPercentParameter.CurrentPercent;
			if (_isReady && _maxAssetProgress < 1f)
			{
				_timeoutTimer += Time.deltaTime;
			}
			if (_maxAssetProgress >= 1f && !_isReady)
			{
				_maxAssetProgress = 0.9f;
			}
		}
		else
		{
			_timeoutTimer = 0f;
		}
		_maxAssetProgress = math.min(_maxAssetProgress, 1f);
		float num = 0f;
		if (_curValue < _maxAssetProgress)
		{
			num = math.min(0.01f, _maxAssetProgress - _curValue);
			if (_maxAssetProgress >= 1f)
			{
				num = RandomUtil.worldRandomFloat(0.02f, 0.05f);
			}
		}
		else if (_maxAssetProgress == 0.9f)
		{
			num = 0.01f;
		}
		_curValue += num;
		_curValue = math.clamp(_curValue, 0f, 1f);
		monoData.txtSlider.SetText(IntToStringCache.ToStringCached((int)(_curValue * 100f)));
		monoData.sliderValue.value = _curValue;
	}

	private void OnMatchLoadingStart(Action callBack, SC_AllowJoinBattle joinBattleInfo, int mapId)
	{
		Signals.Get<LoadingPanelSignal>().RemoveListener(OnRefreshPanel);
		RemoveUpdate();
		_isEnterOfflineMode = true;
		Signals.Get<GameReadySignal>().AddListener(OnGameReady);
		Signals.Get<LoadingMatchPanelSignal>().AddListener(OnRefreshMatchPanel);
		Signals.Get<MatchLoadingEndSignal>().AddListener(OnMatchLoadingEnd);
		MonoSingleton<GuideManager>.Instance.WaitLoad(FlowPrepareCompleteEnum.AssetComplete);
		ClearTimer();
		_fadeInEndCallBack = callBack;
		monoData.txtSlider.SetText("0");
		monoData.sliderValue.value = 0f;
		float length = Anim.get_Item(AnimName_fadeIn).length;
		_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeEnd, length);
	}

	private void OnLoadingStart(Action callBack, SC_AllowJoinBattle joinBattleInfo, int mapId)
	{
		Signals.Get<MatchLoadingStartSignal>().RemoveListener(OnMatchLoadingStart);
		_isEnterOfflineMode = false;
		ClearTimer();
		_fadeInEndCallBack = callBack;
		monoData.txtSlider.SetText("0");
		monoData.sliderValue.value = 0f;
		float length = Anim.get_Item(AnimName_fadeIn).length;
		_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeEnd, length);
	}

	private void OnTimeEnd()
	{
		ClearTimer();
		_fadeInEndCallBack?.Invoke();
		_fadeInEndCallBack = null;
	}

	private void ClearTimer()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
	}

	private void OnRefreshMatchPanel(LoadingPercentParameter percentParameter)
	{
		if (_loadingPercentParameter == null && percentParameter != null)
		{
			_loadingPercentParameter = percentParameter;
			AddUpdate();
		}
	}

	private void OnGameReady(bool isReady)
	{
		_isReady = isReady;
	}

	private void OnMatchLoadingEnd(int value)
	{
		Signals.Get<LoadingMatchPanelSignal>().RemoveListener(OnRefreshMatchPanel);
		switch (value)
		{
		case 0:
			MainCamera.inst.SetCullingMaskAddUI();
			break;
		case 1:
			MainCamera.inst.SetCullingMaskEverything();
			break;
		case 2:
			CloseUI();
			break;
		}
	}

	private void RefreshSeasonInfo()
	{
		_ = ModelFacade4All.GetModel<ModelBattleSeason>().StartSettleSeasonId;
		_ = 0;
		monoData.listText.IdleAll();
		for (int i = 0; i < 4; i++)
		{
			monoData.listText.AddListItem();
		}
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

	private void OnButtonBGClick()
	{
		_modelLoading.ChangeTipByClick(_tipTypeId);
	}

	private void UpdateTipInfo(List<string> tips)
	{
		if (tips.get_Item(0) != null && tips.get_Item(0) != "")
		{
			monoData.txtName.text = tips.get_Item(0);
		}
		if (tips.get_Item(1) != null && tips.get_Item(1) != "")
		{
			monoData.txtMain.text = tips.get_Item(1);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoLoadingPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
