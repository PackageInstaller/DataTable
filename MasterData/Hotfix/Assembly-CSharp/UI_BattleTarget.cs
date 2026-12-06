using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;

public class UI_BattleTarget : UIBase
{
	public UILabel uiLabel_title;

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_portrait;

	private int _killNum;

	private float _totalCountDown;

	private float _countDown;

	private float _spentTime;

	private string _textDesc;

	private int _commonCounter;

	private GameData_BattleTarget _btData;

	private bool _isGamePause;

	private Action _refreshTimeAction;

	private ExtraTarget _type;

	public override void Init()
	{
		base.Init();
		GLMisc.SetText(uiLabel_title, string.Empty);
		RegHandler();
	}

	public override void Term()
	{
		base.Term();
		UnregHandler();
	}

	private void RegHandler()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__killEnemy>(CallBack_KillEnemy);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_BattleTips_InitDesc>(CallBack_InitDesc);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_BattleTarget_RefreshIcon>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__addCounter>(CallBack_DungeonDesignGraph__addCounter);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_EnableCombatUI>(Callback_EnableGameTimer);
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonExplore__addCounter>(Callback_Explore__addCounter);
	}

	private void UnregHandler()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__killEnemy>(CallBack_KillEnemy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_BattleTips_InitDesc>(CallBack_InitDesc);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_BattleTarget_RefreshIcon>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__addCounter>(CallBack_DungeonDesignGraph__addCounter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_EnableCombatUI>(Callback_EnableGameTimer);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonExplore__addCounter>(Callback_Explore__addCounter);
	}

	private void CallBack_InitDesc(int id)
	{
		_btData = Singleton<DataHub>.Get().GetData<GameData_BattleTarget>(id);
		if (_btData == null)
		{
			closeMe();
			return;
		}
		_type = (ExtraTarget)_btData.ExtraType;
		IninParams();
		SetLabelDesc();
		RefreshLabelDesc2();
	}

	private void CallBack_RefreshPortrait(string path, bool isItem)
	{
		if (string.IsNullOrEmpty(path))
		{
			uiSprite_portrait.alpha = 0f;
			uiSprite_icon.alpha = 1f;
			return;
		}
		uiSprite_portrait.alpha = 1f;
		uiSprite_icon.alpha = 0f;
		if (isItem)
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(path);
		}
		else
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(path);
		}
	}

	private void IninParams()
	{
		_killNum = 0;
		_spentTime = 0f;
		_totalCountDown = _btData.ExtraParam1;
		_commonCounter = 0;
	}

	private void SetLabelDesc()
	{
		_textDesc = _btData.Context;
		GLMisc.SetText(uiLabel_title, _textDesc);
	}

	private void RefreshLabelDesc2()
	{
		int param1 = _btData.ExtraParam1;
		string strId = _btData.ExtraStr;
		string text = _textDesc;
		if (!string.IsNullOrEmpty(text))
		{
			text += "\n";
		}
		switch (_type)
		{
		case ExtraTarget.KillEnemy:
			if (param1 != 0)
			{
				GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, _killNum.ToString(), param1.ToString()));
			}
			else
			{
				GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, _killNum.ToString()));
			}
			break;
		case ExtraTarget.SpentTime:
			if (param1 != 0)
			{
				_refreshTimeAction = () =>
				{
					GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, Mathf.CeilToInt(_spentTime).ToString(), param1.ToString()));
				};
			}
			else
			{
				_refreshTimeAction = () =>
				{
					GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, Mathf.CeilToInt(_spentTime).ToString()));
				};
			}
			break;
		case ExtraTarget.CountDown:
			_refreshTimeAction = () =>
			{
				GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, Mathf.Max(0, Mathf.CeilToInt(_countDown)).ToString()));
			};
			break;
		case ExtraTarget.CommonCounter:
			if (param1 != 0)
			{
				GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, _commonCounter.ToString(), param1.ToString()));
			}
			else
			{
				GLMisc.SetText(uiLabel_title, text + GLMisc.StringText(strId, _commonCounter.ToString()));
			}
			break;
		}
	}

	private void CallBack_KillEnemy(int totalValue)
	{
		_killNum++;
		if (_type == ExtraTarget.KillEnemy)
		{
			RefreshLabelDesc2();
		}
	}

	private void CallBack_DungeonDesignGraph__addCounter()
	{
		_commonCounter++;
		if (_type == ExtraTarget.CommonCounter)
		{
			RefreshLabelDesc2();
		}
	}

	private void Callback_EnableGameTimer(bool enable)
	{
		_isGamePause = !enable;
	}

	private void Callback_Explore__addCounter(string title, int current, int max)
	{
		_type = ExtraTarget.Explore;
		GLMisc.SetText(uiLabel_title, $"{title}\n{current}/{max}");
	}

	private void Update()
	{
		if (!_isGamePause && MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null)
			{
				_spentTime = dungeonContext.DungeonPassTime;
				_countDown = _totalCountDown - _spentTime;
				_refreshTimeAction?.Invoke();
			}
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
