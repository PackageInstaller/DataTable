using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleSkillCvPop : UIEntityWindow
{
	protected class UIB_UIBattleSkillCvPop
	{
		public ExText text { get; protected set; }

		public ExRawImage image_HalfBody { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExRawImage>("image_HalfBody", out var value2);
			image_HalfBody = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleSkillCvPop",
		layer = EUILayer.Normal
	};

	private uint _timer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleSkillCvPop ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleSkillCvPop();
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
		if (_timer != 0)
		{
			Singleton<TimerManager>.Instance.StopTimer(_timer);
			_timer = 0u;
		}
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

	public async UniTaskVoid Show(CfgBattleBubble config, UnitView unit)
	{
		if (_timer != 0)
		{
			Singleton<TimerManager>.Instance.StopTimer(_timer);
			_timer = 0u;
		}
		int num = unit.skinID;
		if (num == 0)
		{
			int configID = unit.configID;
			num = TableCenter.hero.Get(configID).DefaultSkin;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(num);
		SetRawImageTextureAsync(ui.image_HalfBody, cfgSkin.BattleHalfBody_fullPath).Forget();
		ui.text.text = config.Desc;
		_timer = Singleton<TimerManager>.Instance.StartOneTimer(5f);
		uint nTimer = _timer;
		try
		{
			await _timer.AwaitTimer();
		}
		catch (OperationCanceledException)
		{
			return;
		}
		if (nTimer == _timer)
		{
			_timer = 0u;
			Close();
		}
	}
}
