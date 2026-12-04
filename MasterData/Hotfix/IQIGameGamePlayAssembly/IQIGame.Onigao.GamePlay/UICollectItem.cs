using System.Collections.Generic;
using System.Linq;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UICollectItem : UIBaseWindow
{
	protected class UIB_UICollectItem
	{
		public ExButton btnClose { get; protected set; }

		public ExButton btnGet { get; protected set; }

		public ExText curProgress { get; protected set; }

		public ExText desc { get; protected set; }

		public ExButton btnMask { get; protected set; }

		public ExLoopHorizontalScrollRect scrollRect { get; protected set; }

		public ExRawImage mask { get; protected set; }

		public GameObject haveReward { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButton>("btnGet", out var value2);
			btnGet = value2;
			__binding.TryGetVariableValue<ExText>("curProgress", out var value3);
			curProgress = value3;
			__binding.TryGetVariableValue<ExText>("desc", out var value4);
			desc = value4;
			__binding.TryGetVariableValue<ExButton>("btnMask", out var value5);
			btnMask = value5;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("scrollRect", out var value6);
			scrollRect = value6;
			__binding.TryGetVariableValue<ExRawImage>("mask", out var value7);
			mask = value7;
			__binding.TryGetVariableValue<GameObject>("haveReward", out var value8);
			haveReward = value8;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UICollectItem",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private CfgQuestPhase _curPhase;

	private int _curProgress;

	private List<CfgQuestPhase> _phases;

	private LoopScrollAdapter<UIN_QuestPhase> _phaseList;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UICollectItem ui { get; set; }

	private int completePhase
	{
		get
		{
			if (_curPhase.Progress > _curProgress)
			{
				return _curPhase.Phase - 1;
			}
			return _curPhase.Phase;
		}
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UICollectItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_phases = ListPool<CfgQuestPhase>.Get();
		_phaseList = InitLoopScroll<UIN_QuestPhase>(ui.scrollRect, RefreshPhaseItem);
		InitPhasesAndProgress();
	}

	private void InitPhasesAndProgress()
	{
		IReadOnlyList<CfgQuestPhase> dataList = TableCenter.questPhase.DataList;
		CfgQuest cfgQuest = TableCenter.quest.Get(TableCenter.global.CollectionItemQuest);
		if (cfgQuest == null)
		{
			return;
		}
		if (dataList.Count > cfgQuest.MaxPhase)
		{
			LogGame.LogError("[策划] 任务配置错误，任务阶段数量超过最大阶段数");
		}
		for (int i = 0; i < cfgQuest.MaxPhase; i++)
		{
			if (dataList.get_Item(i).QuestId == TableCenter.global.CollectItemQuest)
			{
				_phases.Add(dataList.get_Item(i));
			}
		}
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnBtnCloseClick);
		ui.btnMask.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshCurPhase();
		_phaseList.RefillCells(_phases.Count);
		ui.curProgress.text = $"{_curProgress.ToString()}/{_curPhase.Progress}";
		InitBtnGet();
		ui.mask.color = Color.white;
	}

	private void RefreshCurPhase()
	{
		_curPhase = null;
		_curProgress = (GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(TableCenter.global.CollectItemQuest, out var value) ? value.progress : 0);
		for (int i = 0; i < _phases.Count; i++)
		{
			if (_phases.get_Item(i).Progress > _curProgress)
			{
				_curPhase = _phases.get_Item(i);
				break;
			}
		}
		if (_curPhase == null)
		{
			_curPhase = _phases.Last();
		}
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		ListPool<CfgQuestPhase>.Put(_phases);
		_phases = null;
	}

	private void RefreshPhaseItem(UIN_QuestPhase item, int index)
	{
		CfgQuestPhase phase = _phases.get_Item(index);
		int prevProgress = ((index > 0) ? _phases.get_Item(index - 1).Progress : 0);
		item.Refresh(phase, _curProgress, prevProgress);
	}

	private void OnBtnCloseClick()
	{
		Close();
	}

	private void InitBtnGet()
	{
		if (!GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(TableCenter.global.CollectItemQuest, out var value))
		{
			ui.btnGet.SetActive(isActive: false);
			ui.haveReward.SetActive(value: false);
			return;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(TableCenter.global.CollectionItemQuest);
		if (cfgQuest == null)
		{
			ui.btnGet.SetActive(isActive: false);
			ui.haveReward.SetActive(value: false);
			return;
		}
		int rewardPhase = value.rewardPhase;
		if (rewardPhase >= cfgQuest.MaxPhase || completePhase == 0 || completePhase <= rewardPhase)
		{
			ui.btnGet.SetActive(isActive: false);
			ui.haveReward.SetActive(value: false);
		}
		else
		{
			ui.btnGet.SetActive(isActive: true);
			ui.haveReward.SetActive(value: true);
			ui.btnGet.onClick.AddListener(OnBtnGetClick);
		}
	}

	private void OnBtnGetClick()
	{
		DoGetReward(TableCenter.global.CollectItemQuest, completePhase).Forget();
	}

	private async UniTaskVoid DoGetReward(int questId, int phase)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		dictionary.Add(questId, phase);
		CNetQuest.GetPhaseRewardResultData getPhaseRewardResultData = await Singleton<QuestModule>.Instance.GetPhaseRewardAsync(dictionary);
		if (getPhaseRewardResultData.IsSuccess)
		{
			Close();
			NoticeModule.ShowUIItemGet(getPhaseRewardResultData.awards);
		}
	}
}
