using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILotteryReward : UIInteractTaskWindow<int>
{
	protected class UIB_UILotteryReward
	{
		public ExRawImage background { get; protected set; }

		public GameObject newNode { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject hero { get; protected set; }

		public GameObject equip { get; protected set; }

		public ExButton btnSkip { get; protected set; }

		public ExButton btnNext { get; protected set; }

		public GameObject tempSwitchEffect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("background", out var value);
			background = value;
			__binding.TryGetVariableValue<GameObject>("newNode", out var value2);
			newNode = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<GameObject>("hero", out var value4);
			hero = value4;
			__binding.TryGetVariableValue<GameObject>("equip", out var value5);
			equip = value5;
			__binding.TryGetVariableValue<ExButton>("btnSkip", out var value6);
			btnSkip = value6;
			__binding.TryGetVariableValue<ExButton>("btnNext", out var value7);
			btnNext = value7;
			__binding.TryGetVariableValue<GameObject>("tempSwitchEffect", out var value8);
			tempSwitchEffect = value8;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILotteryReward",
		layer = EUILayer.Normal
	};

	private Queue<LotteryCardPOD> _showQueue = new Queue<LotteryCardPOD>();

	private UIN_LotteryRewardHeroPanel _heroPanel;

	private UIN_LotteryRewardEquipPanel _equipPanel;

	private uint _cdTimer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILotteryReward ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILotteryReward();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_heroPanel = InitChildNode<UIN_LotteryRewardHeroPanel>(ui.hero);
		_equipPanel = InitChildNode<UIN_LotteryRewardEquipPanel>(ui.equip);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_LotteryReward uD_LotteryReward = data as UD_LotteryReward;
		StartShow(uD_LotteryReward.rewards);
	}

	protected override void OnHide()
	{
		_showQueue.Clear();
		if (_cdTimer != 0)
		{
			_cdTimer.StopTimer();
			_cdTimer = 0u;
		}
		ui.tempSwitchEffect.SetActive(value: false);
	}

	protected override void AddUGUIListener()
	{
		ui.btnNext.onClick.AddListener(OnClickBtnNext);
		ui.btnSkip.onClick.AddListener(OnClickBtnSkip);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void StartShow(List<LotteryCardPOD> rewards)
	{
		ui.btnSkip.gameObject.SetActive(value: true);
		_showQueue.Clear();
		foreach (LotteryCardPOD reward in rewards)
		{
			_showQueue.Enqueue(reward);
		}
		ShowNext();
	}

	private void ShowNext()
	{
		if (_showQueue.Count == 0)
		{
			CallTaskComplete(isOK: true, 0);
		}
		else if (CheckCD())
		{
			ui.tempSwitchEffect.SetActive(value: false);
			ui.tempSwitchEffect.SetActive(value: true);
			LotteryCardPOD lotteryCardPOD = _showQueue.Dequeue();
			ui.btnSkip.gameObject.SetActive(_showQueue.Count > 0);
			CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(lotteryCardPOD.cardId);
			bool flag = cfgLotteryCard.HeroId != 0;
			ui.newNode.SetActive(lotteryCardPOD.isNew);
			string empty = string.Empty;
			int num = 0;
			if (flag)
			{
				CfgHero cfgHero = TableCenter.hero.Get(cfgLotteryCard.HeroId);
				empty = TableCenter.soul.Get(cfgHero.SoulId).Name;
				num = cfgHero.GetDefaultBigStar();
			}
			else
			{
				CfgItem cfgItem = TableCenter.item.Get(cfgLotteryCard.ItemId);
				empty = cfgItem.Name;
				num = cfgItem.Quality;
			}
			ui.textName.text = empty;
			SetRawImageTexture(ui.background, APIUILotteryReward.GetBackground(num, flag));
			if (flag)
			{
				_heroPanel.Show(cfgLotteryCard);
				_equipPanel.Hide();
			}
			else
			{
				_heroPanel.Hide();
				_equipPanel.Show(cfgLotteryCard);
			}
		}
	}

	private bool CheckCD()
	{
		if (_cdTimer == 0)
		{
			StartCDTimer().Forget();
			return true;
		}
		return false;
	}

	private async UniTaskVoid StartCDTimer()
	{
		_cdTimer = ManagerCenter.Timer.StartOneTimer(1f);
		try
		{
			await _cdTimer.AwaitTimer();
		}
		finally
		{
			_cdTimer = 0u;
		}
	}

	private void OnClickBtnNext()
	{
		ShowNext();
	}

	private void OnClickBtnSkip()
	{
		CallTaskComplete(isOK: false, 0);
	}
}
