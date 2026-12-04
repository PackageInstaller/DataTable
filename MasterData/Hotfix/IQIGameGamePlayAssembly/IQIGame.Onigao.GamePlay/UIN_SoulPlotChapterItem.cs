using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SoulPlotChapterItem : UIBaseNode
{
	protected class UIB_UIN_SoulPlotChapterItem
	{
		public ExText txt_Title { get; protected set; }

		public ExText txt_NumChapter { get; protected set; }

		public GameObject reward { get; protected set; }

		public GameObject lockGameObject { get; protected set; }

		public ExButton btn_StartChapter { get; protected set; }

		public ExButton btn_ReviewChapter { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject toggle { get; protected set; }

		public ExText txt_StartChapter { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public ExText txt_Num { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txt_Title", out var value);
			txt_Title = value;
			__binding.TryGetVariableValue<ExText>("txt_NumChapter", out var value2);
			txt_NumChapter = value2;
			__binding.TryGetVariableValue<GameObject>("reward", out var value3);
			reward = value3;
			__binding.TryGetVariableValue<GameObject>("lockGameObject", out var value4);
			lockGameObject = value4;
			__binding.TryGetVariableValue<ExButton>("btn_StartChapter", out var value5);
			btn_StartChapter = value5;
			__binding.TryGetVariableValue<ExButton>("btn_ReviewChapter", out var value6);
			btn_ReviewChapter = value6;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value7);
			commonItem = value7;
			__binding.TryGetVariableValue<GameObject>("toggle", out var value8);
			toggle = value8;
			__binding.TryGetVariableValue<ExText>("txt_StartChapter", out var value9);
			txt_StartChapter = value9;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value10);
			dynamicRedDot = value10;
			__binding.TryGetVariableValue<ExText>("txt_Num", out var value11);
			txt_Num = value11;
		}
	}

	public class ChapterItem : IReusableClass
	{
		public int cid;

		public CfgSoulPlotChapter config;

		public SoulData soul;

		public uint MaxStore => 3u;

		public bool IsComplete()
		{
			return soul.plotChapterCompleted.Contains(cid);
		}

		public void OnReset()
		{
			cid = 0;
			config = null;
			soul = null;
		}
	}

	private Action<int> _onClicked;

	private ChapterItem _chapterItem;

	private List<(int, int)> _rewardData = new List<(int, int)>();

	private bool _completed;

	private List<(bool, string)> _conditionData = new List<(bool, string)>();

	private ListScrollAdapter<UIN_OneItem> _rewards;

	private ListScrollAdapter<UIN_CommonToggleOn> _condition;

	protected UIB_UIN_SoulPlotChapterItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SoulPlotChapterItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_rewards = InitListScroll<UIN_OneItem>(ui.commonItem, OnRewardChanged);
		_condition = InitListScroll<UIN_CommonToggleOn>(ui.toggle, OnUnlockConditionChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btn_ReviewChapter.onClick.AddListener(OnClicked);
		ui.btn_StartChapter.onClick.AddListener(OnClicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetChapterIndex(int index)
	{
		ui.txt_Num.text = APIUINewMemory.GetChapterIndexText(index);
	}

	public void Refresh(ChapterItem item, bool completed, ChapterItem lastChapterItem, Action<int> onClicked)
	{
		ResetReusableState();
		if (item?.config == null)
		{
			LogGame.LogError("[UINewStoryChapter] Invalid chapter item.");
			return;
		}
		_chapterItem = item;
		CfgSoulPlotChapter config = item.config;
		ui.txt_Title.text = config.Name;
		ui.txt_NumChapter.text = config.ChapterName;
		bool flag = lastChapterItem?.IsComplete() ?? true;
		bool flag2 = flag;
		if (lastChapterItem != null)
		{
			_conditionData.Add((flag, APIUINewMemory.GetChapterCondition_LastChapter(lastChapterItem.config.Name)));
		}
		if (config.NeedHeroLevel.Count > 1)
		{
			int num = config.NeedHeroLevel.get_Item(0);
			int num2 = config.NeedHeroLevel.get_Item(1);
			if (num <= 0)
			{
				bool flag3 = false;
				List<HeroData> list = ListPool<HeroData>.Get();
				try
				{
					Singleton<HeroModule>.Instance.GetHeros(HeroClassType.None, list);
					for (int i = 0; i < list.Count; i++)
					{
						if (list.get_Item(i).cfgSoul.Id == item.soul.cid)
						{
							flag3 = list.get_Item(i).level >= num2;
							if (flag3)
							{
								break;
							}
						}
					}
				}
				finally
				{
					ListPool<HeroData>.Put(list);
				}
				_conditionData.Add((flag3, APIUINewMemory.GetChapterCondition_AnyHeroLevel(item.soul.cfgSoul.Name, config.NeedHeroLevel.get_Item(1))));
				flag2 &= flag3;
			}
			else
			{
				CfgHero cfgHero = TableCenter.hero.Get(num);
				HeroData hero = Singleton<HeroModule>.Instance.GetHero(cfgHero.Id);
				bool flag4 = hero != null && hero.level >= num2;
				_conditionData.Add((flag4, APIUINewMemory.GetChapterCondition_HeroLevel(cfgHero.Name, config.NeedHeroLevel.get_Item(1))));
				flag2 &= flag4;
			}
		}
		if (config.UnlockFavorDegreeLevel > 0)
		{
			GameDataCenter.PlayerData.soul.TryGetSoul(item.soul.cid, out var soulData);
			bool flag5 = soulData?.favorLv >= config.UnlockFavorDegreeLevel;
			_conditionData.Add((flag5, APIUINewMemory.GetChapterCondition_FavorLevel(config.UnlockFavorDegreeLevel)));
			flag2 &= flag5;
		}
		if (!flag2)
		{
			_condition.RefillCells(_conditionData.Count);
		}
		else
		{
			for (int j = 0; j < config.PlotReward.Count - 1; j += 2)
			{
				int item2 = config.PlotReward.get_Item(j);
				int item3 = config.PlotReward.get_Item(j + 1);
				_rewardData.Add((item2, item3));
			}
			ui.txt_StartChapter.text = APIUINewMemory.StartChapter_Story;
		}
		ui.btn_StartChapter.SetActive(flag2 && !completed);
		ui.btn_ReviewChapter.SetActive(completed);
		_completed = completed;
		ui.lockGameObject.SetActive(!flag2);
		ui.reward.SetActive(flag2);
		_onClicked = onClicked;
		_rewards.RefillCells(_rewardData.Count);
	}

	private void OnRewardChanged(UIN_OneItem item, int index)
	{
		(int, int) tuple = _rewardData.get_Item(index);
		item.ShowWithComplete(tuple.Item1, tuple.Item2, _completed);
	}

	private void OnUnlockConditionChanged(UIN_CommonToggleOn item, int index)
	{
		(bool, string) tuple = _conditionData.get_Item(index);
		item.Show(index, tuple.Item2);
		item.SetIsOn(tuple.Item1);
	}

	private void OnClicked()
	{
		_onClicked?.Invoke(_chapterItem?.cid ?? 0);
	}

	public void CheckRedPoint()
	{
		if (_chapterItem == null)
		{
			ui.dynamicRedDot.gameObject.SetActive(value: false);
			return;
		}
		ui.dynamicRedDot.gameObject.SetActive(value: true);
		ui.dynamicRedDot.Refresh(RedDotId.GirlNewMemoryChapter, _chapterItem.cid);
		if (Singleton<SoulModule>.Instance.CheckCanUsePlotChapter(_chapterItem.cid))
		{
			Singleton<SoulModule>.Instance.SetNewMemoryChapterRedDot(_chapterItem.soul.cid, _chapterItem.cid);
		}
	}

	private void ResetReusableState()
	{
		_onClicked = null;
		_chapterItem = null;
		_completed = false;
		_rewardData.Clear();
		_conditionData.Clear();
		ui.btn_StartChapter.SetActive(isActive: false);
		ui.btn_ReviewChapter.SetActive(isActive: false);
		ui.lockGameObject.SetActive(value: false);
		ui.reward.SetActive(value: false);
	}
}
