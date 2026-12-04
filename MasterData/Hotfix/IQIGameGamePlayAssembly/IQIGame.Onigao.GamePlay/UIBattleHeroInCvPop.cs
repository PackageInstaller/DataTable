using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleHeroInCvPop : UIEntityWindow
{
	protected class UIB_UIBattleHeroInCvPop
	{
		public ExImage image_Head { get; protected set; }

		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Head", out var value);
			image_Head = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleHeroInCvPop",
		layer = EUILayer.Normal
	};

	private uint _timer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleHeroInCvPop ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleHeroInCvPop();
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
		SetImageSprite(ui.image_Head, cfgSkin.HeadIcon_fullPath);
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
