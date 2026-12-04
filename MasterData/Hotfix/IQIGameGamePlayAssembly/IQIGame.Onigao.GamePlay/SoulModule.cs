using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SoulModule : Singleton<SoulModule>, CNetSoul, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGiveGift_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CNetSoul.GiveGiftResultData> _003C_003Et__builder;

		public int soulId;

		public int giftId;

		public int count;

		private UniTask<CNetSoul.GiveGiftResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CNetSoul.GiveGiftResultData result2;
			try
			{
				UniTask<CNetSoul.GiveGiftResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_giveGift(soulId, giftId, count).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetSoul.GiveGiftResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					GameDataCenter.PlayerData.todayGiveGiftCount += count;
					MsgDispatcher.Broadcast(MsgEventType.SoulGiveGiftSuccess);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetSoulSkin_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CNetSkin.SetSoulSkinResultData> _003C_003Et__builder;

		public int soulId;

		public int skinId;

		public SoulModule _003C_003E4__this;

		private UniTask<CNetSkin.SetSoulSkinResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SoulModule soulModule = _003C_003E4__this;
			CNetSkin.SetSoulSkinResultData result2;
			try
			{
				UniTask<CNetSkin.SetSoulSkinResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = SkinModule.NetCore.CS_setSoulSkin(soulId, skinId).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetSkin.SetSoulSkinResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					SoulData soulData = soulModule.soul.UpdateSkin(soulId, skinId);
					if (soulData != null)
					{
						MsgDispatcher.Broadcast(MsgEventType.SoulUpdate, soulData);
					}
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int _curPlayingPlotCid;

	private readonly List<int> _newMemoryChapterRedDotCache = new List<int>();

	private readonly List<int> _delayRefreshSoulRedDot = new List<int>();

	private readonly Dictionary<int, int> _questSoulCache = new Dictionary<int, int>();

	private SoulModuleData soul => GameDataCenter.PlayerData?.soul;

	public static CNetSoul NetCore => Singleton<SoulModule>.Instance;

	private SoulModule()
	{
	}

	ISession CNetSoul.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		SoulModuleData soulModuleData = new SoulModuleData(playerPOD.souls);
		GameDataCenter.PlayerData.soul = soulModuleData;
		InitRedDot();
		MsgDispatcher.AddListener<int>(MsgEventType.OneHeroChanged, OnHeroChanged);
		MsgDispatcher.AddListener<SoulData>(MsgEventType.SoulAdd, OnSoulAdd);
		MsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestStateChange);
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, OnFuncOpen);
		MsgDispatcher.AddListener<DailyResetPOD>(MsgEventType.DailyReset, OnDailyReset);
		GameDataCenter.onInitComplete = (Action)Delegate.Combine(GameDataCenter.onInitComplete, new Action(RefreshRedDot));
		_questSoulCache.Clear();
		_delayRefreshSoulRedDot.Clear();
		_newMemoryChapterRedDotCache.Clear();
	}

	private void InitRedDot()
	{
		foreach (KeyValuePair<int, SoulData> soul in soul.GetSouls())
		{
			AddRedDot(soul.Key);
		}
	}

	public void ClearModule()
	{
		MsgDispatcher.RemoveListener<int>(MsgEventType.OneHeroChanged, OnHeroChanged);
		MsgDispatcher.RemoveListener<SoulData>(MsgEventType.SoulAdd, OnSoulAdd);
		MsgDispatcher.RemoveListener<List<int>>(MsgEventType.QuestCommit, OnQuestStateChange);
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, OnFuncOpen);
		MsgDispatcher.RemoveListener<DailyResetPOD>(MsgEventType.DailyReset, OnDailyReset);
		GameDataCenter.onInitComplete = (Action)Delegate.Remove(GameDataCenter.onInitComplete, new Action(RefreshRedDot));
		soul?.Clear();
	}

	public async UniTask StartSoulPlot(int chapterId, bool rewarded)
	{
		EStoryMode storyMode = (rewarded ? EStoryMode.Local : EStoryMode.SoulPlot);
		CfgSoulPlotChapter rConfig = TableCenter.soulPlotChapter.Get(chapterId);
		_curPlayingPlotCid = chapterId;
		await Singleton<StoryManager>.Instance.StartPlayStoryById(rConfig.StoryDialog, 0, null, storyMode);
		_curPlayingPlotCid = 0;
		CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(rConfig.SoulPlotGroupId);
		RefreshRedDot(cfgSoulPlotGroup.SoulId);
	}

	public async UniTask RepoSoulStoryPlot()
	{
		if (_curPlayingPlotCid != 0)
		{
			await RepoSoulPlot(_curPlayingPlotCid);
		}
		_curPlayingPlotCid = 0;
	}

	public async UniTask RepoSoulPlot(int chapterId)
	{
		CNetSoul.CompletedPlotChapterResultData completedPlotChapterResultData = await NetCore.CS_completedPlotChapter(chapterId);
		if (completedPlotChapterResultData.IsSuccess)
		{
			SoulData soulData = soul.RewardSoulFavor(chapterId);
			if (soulData != null)
			{
				MsgDispatcher.Broadcast(MsgEventType.NewMemoryChanged, soulData);
			}
			NoticeModule.ShowUIItemGet(completedPlotChapterResultData.showRewards);
		}
	}

	[AsyncStateMachine(typeof(_003CGiveGift_003Ed__16))]
	public UniTask<CNetSoul.GiveGiftResultData> GiveGift(int soulId, int giftId, int count)
	{
		_003CGiveGift_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<CNetSoul.GiveGiftResultData>.Create();
		stateMachine.soulId = soulId;
		stateMachine.giftId = giftId;
		stateMachine.count = count;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetSoulSkin_003Ed__17))]
	public UniTask<CNetSkin.SetSoulSkinResultData> SetSoulSkin(int soulId, int skinId)
	{
		_003CSetSoulSkin_003Ed__17 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<CNetSkin.SetSoulSkinResultData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.soulId = soulId;
		stateMachine.skinId = skinId;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask UnlockSlotGroup(int groupCid)
	{
		if ((await NetCore.CS_activePlotGroup(groupCid)).IsSuccess)
		{
			CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(groupCid);
			if (soul.TryGetSoul(cfgSoulPlotGroup.SoulId, out var soulData))
			{
				soulData.unlockPlotGroup.Add(groupCid);
				RefreshRedDot(cfgSoulPlotGroup.SoulId);
				MsgDispatcher.Broadcast(MsgEventType.NewMemoryChanged, soulData);
			}
		}
	}

	private void AddRedDot(int soulId)
	{
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlSoul, soulId, 0L);
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlNewMemory, soulId, soulId);
		if (TableCenter.soulPlotGroup.SoulIdMap.TryGetValue(soulId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				int num = value.get_Item(i);
				Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlNewMemoryGroup, num, soulId);
				Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlNewMemoryChapter, num, num);
				if (TableCenter.soulPlotChapter.GroupIdMap.TryGetValue(num, out var value2))
				{
					for (int j = 0; j < value2.Count; j++)
					{
						Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlNewMemoryChapter, value2.get_Item(j), num);
					}
				}
			}
		}
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlDating, soulId, soulId);
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlMemory, soulId, soulId);
		if (!TableCenter.soulMemoryChapter.soulLvMap.TryGetValue(soulId, out var value3))
		{
			return;
		}
		foreach (int value4 in value3.Values)
		{
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlMemoryChapter, value4, soulId);
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlMemoryChapterUnlock, value4, value4);
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.GirlMemoryChapterReward, value4, value4);
		}
	}

	private void OnQuestStateChange(List<int> cids)
	{
		List<int> list = ListPool<int>.Get();
		for (int i = 0; i < cids.Count; i++)
		{
			int key = cids.get_Item(i);
			if (_questSoulCache.TryGetValue(key, out var value))
			{
				list.Add(value);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			int soulId = list.get_Item(j);
			RefreshRedDot(soulId);
		}
		ListPool<int>.Put(list);
	}

	private void OnFuncOpen(int openFunc)
	{
		switch (openFunc)
		{
		case 10028:
			RefreshRedDot();
			break;
		case 10036:
			RefreshDatingRedDot();
			break;
		}
	}

	private void RefreshRedDot()
	{
		foreach (KeyValuePair<int, SoulData> soul in soul.GetSouls())
		{
			RefreshRedDot(soul.Key);
		}
	}

	public void RefreshRedDot(int soulId)
	{
		RefreshDatingRedDot(soulId);
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10028) || !soul.TryGetSoul(soulId, out var _))
		{
			return;
		}
		if (TableCenter.soulPlotGroup.SoulIdMap.TryGetValue(soulId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				int num = value.get_Item(i);
				Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.GirlNewMemoryChapter, num, CheckNeedUnlockPlotGroup(num) ? 1 : 0);
				if (TableCenter.soulPlotChapter.GroupIdMap.TryGetValue(num, out var value2))
				{
					for (int j = 0; j < value2.Count; j++)
					{
						Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.GirlNewMemoryChapter, value2.get_Item(j), CheckCanUsePlotChapter(value2.get_Item(j)) ? 1 : 0);
					}
				}
			}
		}
		if (!TableCenter.soulMemoryChapter.soulLvMap.TryGetValue(soulId, out var value3))
		{
			return;
		}
		foreach (int value4 in value3.Values)
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.GirlMemoryChapterUnlock, value4, CheckMemoryChapterUnlockRedDot(value4) ? 1 : 0);
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.GirlMemoryChapterReward, value4, CheckMemoryChapterRewardRedDot(value4) ? 1 : 0);
		}
	}

	public void RefreshDatingRedDot()
	{
		foreach (KeyValuePair<int, SoulData> soul in soul.GetSouls())
		{
			RefreshDatingRedDot(soul.Key);
		}
	}

	private void RefreshDatingRedDot(int soulId)
	{
		if (soul.TryGetSoul(soulId, out var _))
		{
			bool flag = Singleton<FunctionModule>.Instance.CheckIsOpen(10028) && Singleton<FunctionModule>.Instance.CheckIsOpen(10036) && Singleton<DatingModule>.Instance.GetDatingRemainCount() > 0 && Singleton<DatingModule>.Instance.HasAvailableDatingPlace(soulId);
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.GirlDating, soulId, flag ? 1 : 0);
		}
	}

	private void OnDailyReset(DailyResetPOD dailyReset)
	{
		RefreshDatingRedDot();
	}

	public void RefreshRedDotDelay()
	{
		for (int i = 0; i < _delayRefreshSoulRedDot.Count; i++)
		{
			RefreshRedDot(_delayRefreshSoulRedDot.get_Item(i));
		}
		_delayRefreshSoulRedDot.Clear();
	}

	private bool CheckNeedUnlockPlotGroup(int groupId)
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10028))
		{
			return false;
		}
		CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(groupId);
		if (soul.TryGetSoul(cfgSoulPlotGroup.SoulId, out var soulData) && soulData.unlockPlotGroup.Contains(groupId))
		{
			return false;
		}
		return CheckCanUnlockPlotGroup(groupId);
	}

	public bool CheckCanUnlockPlotGroup(int groupId)
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10028))
		{
			return false;
		}
		CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(groupId);
		if (!soul.TryGetSoul(cfgSoulPlotGroup.SoulId, out var soulData))
		{
			return false;
		}
		if (cfgSoulPlotGroup.HeroId > 0 && (Singleton<HeroModule>.Instance.GetHero(cfgSoulPlotGroup.HeroId)?.id ?? 0) == 0L)
		{
			return false;
		}
		if (cfgSoulPlotGroup.ItemId > 0)
		{
			ItemData itemOneByCid = Singleton<ItemModule>.Instance.GetItemOneByCid(cfgSoulPlotGroup.ItemId);
			if (itemOneByCid == null || itemOneByCid.num == 0)
			{
				return false;
			}
		}
		if (cfgSoulPlotGroup.PreGroup > 0)
		{
			if (!soulData.unlockPlotGroup.Contains(cfgSoulPlotGroup.PreGroup))
			{
				return false;
			}
			if (TableCenter.soulPlotChapter.GroupIdMap.TryGetValue(cfgSoulPlotGroup.PreGroup, out var value))
			{
				bool flag = true;
				for (int i = 0; i < value.Count; i++)
				{
					if (!soulData.plotChapterCompleted.Contains(value.get_Item(i)))
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckCanUsePlotChapter(int chapterId)
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10028))
		{
			return false;
		}
		CfgSoulPlotChapter cfgSoulPlotChapter = TableCenter.soulPlotChapter.Get(chapterId);
		CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(cfgSoulPlotChapter.SoulPlotGroupId);
		if (!soul.TryGetSoul(cfgSoulPlotGroup.SoulId, out var soulData))
		{
			return false;
		}
		if (!soulData.unlockPlotGroup.Contains(cfgSoulPlotGroup.Id))
		{
			return false;
		}
		if (soulData.plotChapterCompleted.Contains(chapterId))
		{
			return false;
		}
		if (!TableCenter.soulPlotChapter.GroupIdMap.TryGetValue(cfgSoulPlotChapter.SoulPlotGroupId, out var value))
		{
			return false;
		}
		int num = value.IndexOf(chapterId);
		if (num < 0)
		{
			return false;
		}
		if (num > 0)
		{
			int item = value.get_Item(num - 1);
			if (!soulData.plotChapterCompleted.Contains(item))
			{
				return false;
			}
		}
		if (cfgSoulPlotChapter.NeedHeroLevel.Count > 1)
		{
			int num2 = cfgSoulPlotChapter.NeedHeroLevel.get_Item(0);
			int num3 = cfgSoulPlotChapter.NeedHeroLevel.get_Item(1);
			if (num2 <= 0)
			{
				bool flag = false;
				List<HeroData> list = ListPool<HeroData>.Get();
				Singleton<HeroModule>.Instance.GetHeros(HeroClassType.None, list);
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).cfgSoul.Id == soulData.cid && list.get_Item(i).level >= num3)
					{
						flag = true;
						break;
					}
				}
				ListPool<HeroData>.Put(list);
				if (!flag)
				{
					return false;
				}
			}
			else
			{
				CfgHero cfgHero = TableCenter.hero.Get(num2);
				if ((Singleton<HeroModule>.Instance.GetHero(cfgHero.Id)?.level ?? 0) < num3)
				{
					return false;
				}
			}
		}
		if (cfgSoulPlotChapter.UnlockFavorDegreeLevel > 0 && soulData.favorLv < cfgSoulPlotChapter.UnlockFavorDegreeLevel)
		{
			return false;
		}
		if (cfgSoulPlotChapter.QuestId > 0)
		{
			if (GameDataCenter.PlayerData.quest.committedQuests.Contains(cfgSoulPlotChapter.QuestId))
			{
				return true;
			}
			_questSoulCache.set_Item(cfgSoulPlotChapter.QuestId, soulData.cid);
			if (GameDataCenter.PlayerData.quest.currentQuests.ContainsKey(cfgSoulPlotChapter.QuestId))
			{
				return false;
			}
		}
		if (_newMemoryChapterRedDotCache.Contains(chapterId))
		{
			return false;
		}
		if (new PlayerPreferenceBool(GetNewMemoryChapterRedDotKey(chapterId)).Value)
		{
			_newMemoryChapterRedDotCache.Add(chapterId);
			return false;
		}
		return true;
	}

	private bool CheckMemoryChapterUnlockRedDot(int chapterId)
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10028))
		{
			return false;
		}
		CfgSoulMemoryChapter cfgSoulMemoryChapter = TableCenter.soulMemoryChapter.Get(chapterId);
		if (cfgSoulMemoryChapter.MemoryType == 3)
		{
			return false;
		}
		if (soul.TryGetSoul(cfgSoulMemoryChapter.SoulId, out var soulData))
		{
			if (!soulData.cfgSoul.IsSoulMemoryOpen)
			{
				return false;
			}
			if (soulData.memoryChapters.ContainsKey(chapterId))
			{
				return false;
			}
			CfgSoulMemoryChapter cfgSoulMemoryChapter2 = TableCenter.soulMemoryChapter.Get(chapterId);
			bool flag = true;
			if (cfgSoulMemoryChapter2.PreMemoryChapter > 0)
			{
				flag = soulData.memoryChapters.ContainsKey(cfgSoulMemoryChapter2.PreMemoryChapter);
			}
			if (flag)
			{
				for (int i = 0; i < cfgSoulMemoryChapter2.UnlockCostItem.Count - 1; i += 2)
				{
					int cid = cfgSoulMemoryChapter2.UnlockCostItem.get_Item(i);
					int num = cfgSoulMemoryChapter2.UnlockCostItem.get_Item(i + 1);
					if (Singleton<ItemModule>.Instance.GetNum(cid) < num)
					{
						flag = false;
						break;
					}
				}
			}
			if ((cfgSoulMemoryChapter.HeroFateTrajectoryStage > 0) & flag)
			{
				int soulId = cfgSoulMemoryChapter2.SoulId;
				Dictionary<int, HeroData> dicCidHero = GameDataCenter.PlayerData.hero.dicCidHero;
				bool flag2 = false;
				foreach (HeroData value in dicCidHero.Values)
				{
					if (value.cfgSoul.Id == soulId && value.fateTrajectoryStage >= cfgSoulMemoryChapter2.HeroFateTrajectoryStage)
					{
						flag2 = true;
						break;
					}
				}
				flag &= flag2;
			}
			return flag;
		}
		return false;
	}

	public bool CheckMemoryChapterRewardRedDot(int chapterId)
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10028))
		{
			return false;
		}
		CfgSoulMemoryChapter cfgSoulMemoryChapter = TableCenter.soulMemoryChapter.Get(chapterId);
		if (cfgSoulMemoryChapter.MemoryType == 3)
		{
			return false;
		}
		if (soul.TryGetSoul(cfgSoulMemoryChapter.SoulId, out var soulData) && soulData.cfgSoul.IsSoulMemoryOpen && soulData.memoryChapters.TryGetValue(chapterId, out var value))
		{
			return !value.isGetReward;
		}
		return false;
	}

	private void OnHeroChanged(int heroCid)
	{
		RefreshRedDot(TableCenter.hero.Get(heroCid)?.SoulId ?? 0);
	}

	private void OnSoulAdd(SoulData soulData)
	{
		AddRedDot(soulData.cid);
		RefreshDatingRedDot(soulData.cid);
	}

	public void SetNewMemoryChapterRedDot(int soulCid, int chapterId)
	{
		_newMemoryChapterRedDotCache.Add(chapterId);
		new PlayerPreferenceBool(GetNewMemoryChapterRedDotKey(chapterId)).Value = true;
		_delayRefreshSoulRedDot.Add(soulCid);
	}

	private string GetNewMemoryChapterRedDotKey(int chapterId)
	{
		return "Game_SoulNewMemory_" + GameDataCenter.PlayerData.pid + "_" + chapterId;
	}

	void CNetSoul.SC_notifySoulActive(ISession session, SoulPOD soulPOD)
	{
		SoulData soulData = soul.UpdateSoul(soulPOD);
		if (soulData != null)
		{
			MsgDispatcher.Broadcast(MsgEventType.SoulUpdate, soulData);
			RefreshRedDot(soulPOD.cid);
		}
	}

	void CNetSoul.SC_notifySoulFavorChange(ISession session, int soulCid, int favor, int favorLevel, int favorMaxLv)
	{
		SoulData soulData = soul.UpdateSoulFavor(soulCid, favor, favorLevel, favorMaxLv);
		if (soulData != null)
		{
			MsgDispatcher.Broadcast(MsgEventType.SoulUpdate, soulData);
			RefreshRedDot(soulCid);
		}
	}
}
