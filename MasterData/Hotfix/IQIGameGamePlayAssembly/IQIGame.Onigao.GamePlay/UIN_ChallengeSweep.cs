using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChallengeSweep : UIBaseNode
{
	protected class UIB_UIN_ChallengeSweep
	{
		public ExSlider slider { get; protected set; }

		public ExButton reduceBtn { get; protected set; }

		public ExButton addBtn { get; protected set; }

		public ExText textNum { get; protected set; }

		public ExImage costImage { get; protected set; }

		public ExText costNum { get; protected set; }

		public ExButtonBack cancelBtn { get; protected set; }

		public ExButton sureBtn { get; protected set; }

		public ExButtonBack button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExSlider>("slider", out var value);
			slider = value;
			__binding.TryGetVariableValue<ExButton>("reduceBtn", out var value2);
			reduceBtn = value2;
			__binding.TryGetVariableValue<ExButton>("addBtn", out var value3);
			addBtn = value3;
			__binding.TryGetVariableValue<ExText>("textNum", out var value4);
			textNum = value4;
			__binding.TryGetVariableValue<ExImage>("costImage", out var value5);
			costImage = value5;
			__binding.TryGetVariableValue<ExText>("costNum", out var value6);
			costNum = value6;
			__binding.TryGetVariableValue<ExButtonBack>("cancelBtn", out var value7);
			cancelBtn = value7;
			__binding.TryGetVariableValue<ExButton>("sureBtn", out var value8);
			sureBtn = value8;
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value9);
			button_Close = value9;
		}
	}

	private CfgChallengeLevel _cfg;

	private int _sweepCount;

	private int _useFormId;

	private bool _isSubmitting;

	protected UIB_UIN_ChallengeSweep ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChallengeSweep();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.reduceBtn.onClick.AddListener(OnClickReduceBtn);
		ui.addBtn.onClick.AddListener(OnClickAddBtn);
		ui.cancelBtn.onClick.AddListener(OnClickCancelBtn);
		ui.sureBtn.onClick.AddListener(OnClickSureBtn);
		ui.slider.onValueChanged.AddListener(OnSweepCountChanged);
		ui.button_Close.onClick.AddListener(OnClickCancelBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		Clear();
	}

	public void Show(CfgChallengeLevel cfg, int useFormId)
	{
		int num = ((cfg.Cost == 0) ? 20 : (Singleton<ItemModule>.Instance.GetNum(4) / cfg.Cost));
		if (num < 1)
		{
			NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_NoPower, () =>
			{
				Singleton<ItemModule>.Instance.BuyItem(4);
			});
			return;
		}
		_cfg = cfg;
		_useFormId = useFormId;
		_isSubmitting = false;
		Show();
		SetSubmitInteractable(interactable: true);
		ui.slider.minValue = 1f;
		int num2 = Math.Min(num, 20);
		ui.slider.maxValue = num2;
		ui.slider.value = Mathf.CeilToInt(ui.slider.maxValue / 2f);
		OnSweepCountChanged(ui.slider.value);
		SetImageSprite(ui.costImage, TableCenter.item.Get(4).Icon_fullPath);
	}

	private void OnClickReduceBtn()
	{
		int num = Mathf.Max((int)ui.slider.minValue, _sweepCount - 1);
		ui.slider.value = num;
		ui.textNum.text = num.ToString();
		ui.costNum.text = (num * _cfg.Cost).ToString();
	}

	private void OnClickAddBtn()
	{
		int num = (int)Mathf.Min(ui.slider.maxValue, _sweepCount + 1);
		ui.slider.value = num;
		ui.textNum.text = num.ToString();
		ui.costNum.text = (num * _cfg.Cost).ToString();
	}

	private void OnClickCancelBtn()
	{
		Hide();
	}

	private void OnClickSureBtn()
	{
		if (!_isSubmitting)
		{
			SweepChallenge().Forget();
		}
	}

	private void OnSweepCountChanged(float value)
	{
		_sweepCount = (int)value;
		ui.textNum.text = _sweepCount.ToString();
		ui.costNum.text = (_sweepCount * _cfg.Cost).ToString();
	}

	private async UniTaskVoid SweepChallenge()
	{
		if (_cfg == null || _sweepCount < 1)
		{
			return;
		}
		if (_cfg.Cost > 0 && Singleton<ItemModule>.Instance.GetNum(4) / _cfg.Cost < _sweepCount)
		{
			NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_NoPower, () =>
			{
				Singleton<ItemModule>.Instance.BuyItem(4);
			});
			return;
		}
		_isSubmitting = true;
		SetSubmitInteractable(interactable: false);
		if (!Singleton<ChallengeModule>.Instance.TryPrepareSettlementReturn(_cfg.ChallengeType))
		{
			_isSubmitting = false;
			SetSubmitInteractable(interactable: true);
			return;
		}
		bool requestPrepared = true;
		bool keepSettlementReturn = false;
		bool shouldHide = false;
		try
		{
			if (!(await ChallengeModule.NetCore.CS_challenge(_cfg.Id, _useFormId, _sweepCount)).IsSuccess)
			{
				shouldHide = true;
			}
			else
			{
				Singleton<FormationLastUsedModule>.Instance.SetPending("Challenge", _cfg.ChallengeType, _useFormId);
				keepSettlementReturn = true;
				shouldHide = true;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (requestPrepared)
			{
				Singleton<ChallengeModule>.Instance.CompleteChallengeRequest(keepSettlementReturn);
			}
			_isSubmitting = false;
			SetSubmitInteractable(interactable: true);
		}
		if (shouldHide)
		{
			Hide();
		}
	}

	private void Clear()
	{
		_cfg = null;
		_sweepCount = 0;
		_isSubmitting = false;
	}

	private void SetSubmitInteractable(bool interactable)
	{
		ui.sureBtn.interactable = interactable;
		ui.cancelBtn.interactable = interactable;
		ui.button_Close.interactable = interactable;
	}
}
