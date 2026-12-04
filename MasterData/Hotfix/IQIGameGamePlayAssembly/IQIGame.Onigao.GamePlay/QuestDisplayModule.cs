using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class QuestDisplayModule : Singleton<QuestDisplayModule>
{
	private class ShowData : IReusableClass
	{
		public CfgQuest cfgTrunkQuest;

		public int hourBefore;

		public int hourNow;

		public int preStoryCid;

		public CfgQuest cfgPopupQuest;

		public CfgQuestChapter cfgPopupChapter;

		public uint MaxStore => 3u;

		public void OnReset()
		{
			cfgTrunkQuest = null;
			hourBefore = 0;
			hourNow = 0;
			preStoryCid = 0;
			cfgPopupQuest = null;
			cfgPopupChapter = null;
		}
	}

	private Queue<ShowData> s_waitShowDisplayQueue = new Queue<ShowData>();

	private int _recoredHourBefore = -1;

	private Dictionary<int, CfgQuestChapter> _questChapterMap = new Dictionary<int, CfgQuestChapter>();

	public int recoredHour => _recoredHourBefore;

	private QuestDisplayModule()
	{
	}

	public void InitModule()
	{
		_recoredHourBefore = GetRequiredHourOfClockTime();
		for (int i = 0; i < TableCenter.questChapter.DataList.Count; i++)
		{
			CfgQuestChapter cfgQuestChapter = TableCenter.questChapter.DataList.get_Item(i);
			if (cfgQuestChapter.PopupQuest.Count == 0)
			{
				continue;
			}
			if (cfgQuestChapter.PopupQuest.Count != 2)
			{
				LogGame.LogError($"QuestChapter.PopupQuest错误，必须填2个数据。id:{cfgQuestChapter.Id}");
				continue;
			}
			if (cfgQuestChapter.PopupPrefab.Count != 2)
			{
				LogGame.LogError($"QuestChapter.PopupPrefab错误，必须填2个数据。id:{cfgQuestChapter.Id}");
				continue;
			}
			for (int j = 0; j < cfgQuestChapter.PopupQuest.Count; j++)
			{
				int key = cfgQuestChapter.PopupQuest.get_Item(j);
				_questChapterMap.set_Item(key, cfgQuestChapter);
			}
		}
		MsgDispatcher.AddListener(MsgEventType.GameplayAreaSceneLoaded, OnEnterAreaScene);
	}

	public int GetRequiredHourOfClockTime()
	{
		int result = -1;
		foreach (QuestData currentQuest in GameDataCenter.PlayerData.quest.currentQuests)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
			if (cfgQuest.Type == QuestType.Main && cfgQuest.ForceMainCityTime != 0)
			{
				result = cfgQuest.ForceMainCityTime % 24;
				break;
			}
		}
		return result;
	}

	public void ResetRecordHour()
	{
		_recoredHourBefore = -1;
	}

	public async UniTask ShowDisplayQueueOnQuestAdd(List<QuestPOD> questList)
	{
		int num = 0;
		CfgQuest cfgQuest = null;
		CfgQuest cfgQuest2 = null;
		CfgQuestChapter cfgPopupChapter = null;
		foreach (QuestPOD quest in questList)
		{
			CfgQuest cfgQuest3 = TableCenter.quest.Get(quest.cid);
			if (num == 0 && cfgQuest3.ReceiveStory != 0)
			{
				num = cfgQuest3.ReceiveStory;
			}
			if (cfgQuest == null && cfgQuest3.Type == QuestType.Main)
			{
				cfgQuest = cfgQuest3;
			}
			if (cfgQuest2 == null && _questChapterMap.TryGetValue(cfgQuest3.Id, out var value) && value.PopupQuest.get_Item(0) == cfgQuest3.Id)
			{
				cfgQuest2 = cfgQuest3;
				cfgPopupChapter = value;
			}
		}
		if (cfgQuest == null && num == 0 && cfgQuest2 == null)
		{
			return;
		}
		int recoredHourBefore = _recoredHourBefore;
		int hourNow = recoredHourBefore;
		if (cfgQuest != null)
		{
			int requiredHourOfClockTime = GetRequiredHourOfClockTime();
			if (requiredHourOfClockTime != -1)
			{
				hourNow = (_recoredHourBefore = requiredHourOfClockTime);
			}
		}
		if (!IsSceneReady())
		{
			ShowData showData = ClassPool<ShowData>.Get();
			showData.cfgTrunkQuest = cfgQuest;
			showData.hourBefore = recoredHourBefore;
			showData.hourNow = hourNow;
			showData.preStoryCid = num;
			showData.cfgPopupQuest = cfgQuest2;
			showData.cfgPopupChapter = cfgPopupChapter;
			s_waitShowDisplayQueue.Enqueue(showData);
		}
		else
		{
			await PlayOnShow(cfgQuest, recoredHourBefore, hourNow, num, cfgQuest2, cfgPopupChapter);
		}
	}

	private async UniTask PlayOnShow(CfgQuest cfgTrunkQuest, int hourBefore, int hourNow, int preStoryCid, CfgQuest cfgPopupQuest, CfgQuestChapter cfgPopupChapter)
	{
		if (cfgTrunkQuest != null)
		{
			await RefreshSceneDayNight(hourBefore, hourNow);
		}
		if (preStoryCid != 0)
		{
			await Singleton<StoryManager>.Instance.StartPlayStoryById(preStoryCid);
		}
		if (cfgPopupQuest != null && cfgPopupChapter != null)
		{
			await PopChapterStart(cfgPopupChapter);
		}
	}

	private bool IsSceneReady()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.None && Singleton<CreateRoleModule>.Instance.notEnterFormalSceneYet)
		{
			return true;
		}
		return Singleton<GameplayAreaManager>.Instance.isSceneReady;
	}

	private void OnEnterAreaScene()
	{
		PlayWaitQueue().Forget();
	}

	private async UniTaskVoid PlayWaitQueue()
	{
		while (s_waitShowDisplayQueue.Count > 0)
		{
			ShowData showData = s_waitShowDisplayQueue.Dequeue();
			CfgQuest cfgTrunkQuest = showData.cfgTrunkQuest;
			int preStoryCid = showData.preStoryCid;
			int hourBefore = showData.hourBefore;
			int hourNow = showData.hourNow;
			CfgQuest cfgPopupQuest = showData.cfgPopupQuest;
			CfgQuestChapter cfgPopupChapter = showData.cfgPopupChapter;
			ClassPool<ShowData>.Put(showData);
			await PlayOnShow(cfgTrunkQuest, hourBefore, hourNow, preStoryCid, cfgPopupQuest, cfgPopupChapter);
		}
	}

	private async UniTask RefreshSceneDayNight(int hourBefore, int hourNow)
	{
		if (hourNow != hourBefore && Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.MainCity)
		{
			int hour = GameDataCenter.ClientDisplayTime.Hour;
			int hourBefore2 = ((hourBefore == -1) ? hour : hourBefore);
			int hour2 = ((hourNow == -1) ? hour : hourNow);
			await Singleton<MainCityModule>.Instance.ChangeDisplayTime(hourBefore2, hour2);
		}
	}

	public async UniTask ShowDisplayQueueOnQuestCommit(List<int> questCids, List<ItemShowPOD> awards, QuestCommitOp operationType)
	{
		foreach (int questCid in questCids)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
			if (cfgQuest.CommitStory != 0)
			{
				await Singleton<StoryManager>.Instance.StartPlayStoryById(cfgQuest.CommitStory);
				break;
			}
		}
		int num = awards?.Count ?? 0;
		if (num > 0)
		{
			List<ItemShowPOD> list = new List<ItemShowPOD>();
			for (int i = 0; i < num; i++)
			{
				ItemShowPOD itemShowPOD = awards.get_Item(i);
				if (TableCenter.item.Get(itemShowPOD.cid).IsVisible)
				{
					list.Add(itemShowPOD);
				}
			}
			switch (operationType)
			{
			case QuestCommitOp.CBatch:
				NoticeModule.ShowUIItemGet(list);
				break;
			case QuestCommitOp.SAuo:
				foreach (ItemShowPOD item in list)
				{
					NoticeModule.ShowGetItemOnSecondarySystemNoticePanel(item.cid, item.num);
				}
				break;
			default:
				if (list.Count > 0)
				{
					NoticeModule.ShowUIItemGet(list);
				}
				break;
			}
			ListPool<ItemShowPOD>.Put(list);
		}
		if (operationType != QuestCommitOp.SAuo)
		{
			return;
		}
		foreach (int questCid2 in questCids)
		{
			if (_questChapterMap.TryGetValue(questCid2, out var value) && value.PopupQuest.get_Item(1) == questCid2)
			{
				PopChapterComplete(value);
				break;
			}
		}
	}

	private async UniTask PopChapterStart(CfgQuestChapter cfgQuestChapter)
	{
		if (string.IsNullOrEmpty(cfgQuestChapter.PopupPrefab.get_Item(0)))
		{
			LogGame.LogError($"QuestChapter配置了章节开始任务(PopupQuest[0]), 但没有配置章节开始预设(PopupPrefab[0])。id:{cfgQuestChapter.Id}");
		}
		else if (!(await ManagerCenter.UI.ShowWindowAsync<UIQuestChapterStart>(UD_QuestChapterStart.Create(cfgQuestChapter))))
		{
			LogGame.LogError("UI UIQuestChapterStart 打开失败，可能被切换场景强制关闭。");
		}
		else
		{
			await ManagerCenter.UI.GetInteractTaskUI<UIQuestChapterStart>().AwaitOperation();
		}
	}

	private void PopChapterComplete(CfgQuestChapter cfgQuestChapter)
	{
		if (string.IsNullOrEmpty(cfgQuestChapter.PopupPrefab.get_Item(1)))
		{
			LogGame.LogError($"QuestChapter配置了章节结束任务(PopupQuest[1]), 但没有配置章节结束预设(PopupPrefab[1])。id:{cfgQuestChapter.Id}");
		}
		else
		{
			ManagerCenter.UI.ShowWindow<UIQuestChapterEnd>(UD_QuestChapterEnd.Create(cfgQuestChapter));
		}
	}

	public void ClearModule()
	{
		MsgDispatcher.RemoveListener(MsgEventType.GameplayAreaSceneLoaded, OnEnterAreaScene);
		ShowData data = default;
		while (s_waitShowDisplayQueue.TryDequeue(ref data))
		{
			ClassPool<ShowData>.Put(data);
		}
		_recoredHourBefore = -1;
		_questChapterMap.Clear();
	}
}
