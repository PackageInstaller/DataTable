using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGameActRedungeonSettlementBasicInfo : UIModule
{
	private const string TXT_ENTRUST_NAME = "txt_entrustName";

	private const string ACTIVE_FIRST_REWARD = "active_firstReward";

	private const string ACTIVE_CHEST_REWARD = "active_chestReward";

	private const string PAD_FIRST_REWARD_R3_LOC = "padFirstRewardR3Loc";

	private const string PAD_CHEST_REWARD_R3_LOC = "padChestRewardR3Loc";

	private LTextMeshProUGUIBinderWrap<string> m_txtEntrustName;

	private GameObjectBinderWrapBool m_activeFirstReward;

	private GameObjectBinderWrapBool m_activeChestReward;

	private GameObjectBinderWrapBool m_activePadFirstLoc;

	private GameObjectBinderWrapBool m_activePadChestLoc;

	private const string TRAN_MODULE_HERO_SHOW = "tran_moduleHeroShow";

	private const string LIST_FINISH_CONDITION = "list_finishCondition";

	private const string LIST_FIRST_REWARD = "list_firstReward";

	private const string LIST_CHEST_REWARD = "list_chestReward";

	private const string TMP_FINISH_TIME = "tmp_finishTime";

	private RectTransform m_tranModuleHeroShow;

	private LList m_listFinishCondition;

	private LList m_listFirstReward;

	private LList m_listChestReward;

	private LTextMeshProUGUI m_tmpFinishTime;

	private const int FINISH_CONDITION_COUNT = 3;

	private const float INIT_CONDITION_INTERVAL = 0.733f;

	private const float TEXT_ANIM_DURATION = 0.825f;

	private const float TEXT_ANIM_DELAY = 0.825f;

	private TableComponent<CellEntrustDungeonCondition> m_dungeonConditionTable;

	private TableComponent<CellEntrustDungeonReward> m_starRewardTable;

	private TableComponent<CellEntrustDungeonReward> m_chestRewardTable;

	private PageEntrustDungeonSettlementParams m_param;

	private TDRepeatEventLevel m_preLevelCof;

	private RepeatEventLevelMode m_levelModel;

	private int m_levelId;

	private int m_dungeonId;

	private Dictionary<int, CellEntrustDungeonReward> m_chesRewards = new Dictionary<int, CellEntrustDungeonReward>();

	private Dictionary<int, CellEntrustDungeonReward> m_firstRewards = new Dictionary<int, CellEntrustDungeonReward>();

	private ModuleHeroShow m_heroShowModule;

	private Action m_onSceneLoaded;

	private TimerComponent m_conditionTimerCom;

	private Action m_onQuit;

	private TimerComponent m_runeTimerCom;

	private CancellationTokenSource m_scrollingCts;

	private CancellationTokenSource m_finishConditionCts;

	private CancellationTokenSource m_starRewardCts;

	private CancellationTokenSource m_chestRewardCts;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtEntrustName = new LTextMeshProUGUIBinderWrap<string>("txt_entrustName", bind);
		m_activeFirstReward = new GameObjectBinderWrapBool("active_firstReward", bind);
		m_activeChestReward = new GameObjectBinderWrapBool("active_chestReward", bind);
		m_tranModuleHeroShow = bind.GetComponent<RectTransform>("tran_moduleHeroShow");
		m_listFinishCondition = bind.GetComponent<LList>("list_finishCondition");
		m_listFirstReward = bind.GetComponent<LList>("list_firstReward");
		m_listChestReward = bind.GetComponent<LList>("list_chestReward");
		m_tmpFinishTime = bind.GetComponent<LTextMeshProUGUI>("tmp_finishTime");
		m_activePadFirstLoc = new GameObjectBinderWrapBool("padFirstRewardR3Loc", bind);
		m_activePadChestLoc = new GameObjectBinderWrapBool("padChestRewardR3Loc", bind);
	}

	public override void Created()
	{
		m_heroShowModule = AddModule<ModuleHeroShow, GameObject>(this, m_tranModuleHeroShow.gameObject);
		m_dungeonConditionTable = AddComponent<TableComponent<CellEntrustDungeonCondition>>();
		m_starRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		m_chestRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		m_conditionTimerCom = AddComponent<TimerComponent>();
		m_runeTimerCom = AddComponent<TimerComponent>();
		LList listFinishCondition = m_listFinishCondition;
		listFinishCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listFinishCondition.onAddHandler, new Action<GameObject, int, bool>(_OnConditionListAddCell));
		LList listFirstReward = m_listFirstReward;
		listFirstReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listFirstReward.onAddHandler, new Action<GameObject, int, bool>(_OnFirstRewardListAddCell));
		LList listChestReward = m_listChestReward;
		listChestReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listChestReward.onAddHandler, new Action<GameObject, int, bool>(_OnChestRewardListAddCell));
	}

	public override void OnClose()
	{
		LList listFinishCondition = m_listFinishCondition;
		listFinishCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listFinishCondition.onAddHandler, new Action<GameObject, int, bool>(_OnConditionListAddCell));
		LList listFirstReward = m_listFirstReward;
		listFirstReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listFirstReward.onAddHandler, new Action<GameObject, int, bool>(_OnFirstRewardListAddCell));
		LList listChestReward = m_listChestReward;
		listChestReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listChestReward.onAddHandler, new Action<GameObject, int, bool>(_OnChestRewardListAddCell));
		m_chesRewards = null;
		m_firstRewards = null;
		m_scrollingCts?.Cancel();
		m_scrollingCts?.Dispose();
		m_scrollingCts = null;
		m_finishConditionCts?.Cancel();
		m_finishConditionCts?.Dispose();
		m_finishConditionCts = null;
		m_starRewardCts?.Cancel();
		m_starRewardCts?.Dispose();
		m_starRewardCts = null;
		m_chestRewardCts?.Cancel();
		m_chestRewardCts?.Dispose();
		m_chestRewardCts = null;
		base.OnClose();
		UISceneManager.SetSceneVisible();
	}

	public void SetData(PageEntrustDungeonSettlementParams param, Action onSceneLoaded, Action onQuit = null)
	{
		if (param != null)
		{
			m_param = param;
			m_onSceneLoaded = onSceneLoaded;
			m_onQuit = onQuit;
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			m_levelId = store.GetCurChallengeLevelId();
			m_preLevelCof = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
			m_levelModel = store.GetLevelModel(m_levelId);
			if (m_levelModel == RepeatEventLevelMode.Normal)
			{
				m_dungeonId = m_preLevelCof.normalDungeonId;
			}
			else
			{
				m_dungeonId = m_preLevelCof.hardDungeonId;
			}
			_LoadScene();
		}
	}

	private void _Refresh()
	{
		if (m_param != null)
		{
			if (m_levelModel == RepeatEventLevelMode.Normal)
			{
				m_txtEntrustName.Value = m_preLevelCof.normalName.value;
			}
			else
			{
				m_txtEntrustName.Value = m_preLevelCof.hardName.value;
			}
			StartTextAnim(m_tmpFinishTime, m_param.dungeonClearTime, 0.825f, 0.825f);
			_InitEntrustCondition();
			_InitReward();
		}
	}

	private void _LoadScene()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity?.GetEntity<HeroEntity>() != null)
		{
			HeroEntity entity = controllingHeroEntity.GetEntity<HeroEntity>();
			HeroShowData data = new HeroShowData
			{
				Id = entity.data.heroConfig.id,
				ClothingId = AzurWorld.heroMgr.GetUsingClothingId(entity.data.UUID, entity.data.heroConfig.id),
				FinishCallback = _OnSceneLoaded
			};
			m_heroShowModule.InitData(data);
			UISceneManager.SetSceneVisible();
		}
	}

	private void _InitEntrustCondition()
	{
		m_conditionTimerCom.AddTimerOnce("initCondition", (float delta) =>
		{
			m_listFinishCondition.totalCount = 3;
			m_listFinishCondition.ReloadData();
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				EDungeonChallengeStarAchievement eDungeonChallengeStarAchievement = (EDungeonChallengeStarAchievement)(1 << i);
				if ((m_param.starAchievementHis & eDungeonChallengeStarAchievement) == eDungeonChallengeStarAchievement)
				{
					num++;
				}
			}
			_PlayFinishConditionAudio(num);
		}, 0.733f);
	}

	private void _InitReward()
	{
		for (int num = m_param.chestRewards.Count - 1; num >= 0; num--)
		{
			if (m_param.chestRewards.get_Item(num).itemId == 0)
			{
				m_param.chestRewards.RemoveAt(num);
			}
		}
		for (int num2 = m_param.extraRewards.Count - 1; num2 >= 0; num2--)
		{
			if (m_param.extraRewards.get_Item(num2).itemId == 0)
			{
				m_param.extraRewards.RemoveAt(num2);
			}
		}
		for (int num3 = m_param.firstPassRewards.Count - 1; num3 >= 0; num3--)
		{
			if (m_param.firstPassRewards.get_Item(num3).itemId == 0)
			{
				m_param.firstPassRewards.RemoveAt(num3);
			}
		}
		int num4 = m_param.chestRewards.Count + m_param.extraRewards.Count;
		m_listChestReward.totalCount = num4;
		m_listChestReward.ReloadData();
		_PlayChestRewardItemAudio(m_listChestReward.totalCount);
		m_activeChestReward.Value = num4 > 0;
		if (m_param.firstPassRewards.Count > 0)
		{
			m_activeFirstReward.Value = true;
			int count = m_param.firstPassRewards.Count;
			m_listFirstReward.totalCount = count;
			m_listFirstReward.ReloadData();
			_PlayStarRewardItemAudio(m_listFirstReward.totalCount);
		}
		else
		{
			m_activeFirstReward.Value = false;
		}
		bool flag = m_param.firstPassRewards.Count > 0;
		m_activePadFirstLoc.Value = flag;
		m_activePadChestLoc.Value = !flag;
	}

	private void _OnSceneLoaded()
	{
		m_onSceneLoaded?.Invoke();
		_Refresh();
	}

	private void _OnConditionListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index < 0)
		{
			return;
		}
		CellEntrustDungeonCondition cellEntrustDungeonCondition = m_dungeonConditionTable.Spawn(go, index);
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_dungeonId);
		if (data == null)
		{
			MJLog.LogError("未找到id为 {0} 的副本，显示委托任务挑战失败。", m_dungeonId);
			return;
		}
		List<string> challengeConditionList = data.GetChallengeConditionList();
		LangString langString = data.challengeDes.SafeGetDataSlient(index);
		_ = challengeConditionList?.Count;
		if (challengeConditionList != null)
		{
			string condition = "";
			if (index < challengeConditionList.Count)
			{
				condition = langString.value;
			}
			EDungeonChallengeStarAchievement eDungeonChallengeStarAchievement = (EDungeonChallengeStarAchievement)(1 << index);
			cellEntrustDungeonCondition.Refresh(condition, (m_param.starAchievementHis & eDungeonChallengeStarAchievement) == eDungeonChallengeStarAchievement, index);
		}
		else
		{
			cellEntrustDungeonCondition.Refresh(string.Empty, isOn: false, index);
		}
	}

	private void _OnFirstRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustDungeonReward cellEntrustDungeonReward = m_starRewardTable.Spawn(go, index);
		CommonItem commonItem = m_param.firstPassRewards.get_Item(index);
		cellEntrustDungeonReward.Refresh(commonItem.itemId, commonItem.itemType, commonItem.itemNum, 0u, playFx: false, null, notShowAccess: false, commonItem.guid);
		cellEntrustDungeonReward.activeExtra = false;
		cellEntrustDungeonReward.SetShow(active: false);
		m_firstRewards.set_Item(index, cellEntrustDungeonReward);
	}

	private void _OnChestRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_param.chestRewards.Count + m_param.extraRewards.Count)
		{
			CellEntrustDungeonReward cellEntrustDungeonReward = m_chestRewardTable.Spawn(go, index);
			bool flag = index < m_param.extraRewards.Count;
			CommonItem commonItem = (flag ? m_param.extraRewards.get_Item(index) : m_param.chestRewards.get_Item(index - m_param.extraRewards.Count));
			cellEntrustDungeonReward.Refresh(commonItem.itemId, commonItem.itemType, commonItem.itemNum, 0u, playFx: false, null, notShowAccess: false, commonItem.guid);
			cellEntrustDungeonReward.activeExtra = flag;
			cellEntrustDungeonReward.SetShow(active: false);
			m_chesRewards.set_Item(index, cellEntrustDungeonReward);
		}
	}

	private void StartTextAnim(LTextMeshProUGUI textDisplay, float targetValue, float duration, float delay)
	{
		if (!(textDisplay == null))
		{
			textDisplay.text = FormatTimeFromSeconds(0f);
			StartScrolling(targetValue, textDisplay, duration, delay);
		}
	}

	private void StartScrolling(float newTargetValue, LTextMeshProUGUI textDisplay, float duration, float delay)
	{
		m_scrollingCts?.Cancel();
		m_scrollingCts?.Dispose();
		m_scrollingCts = new CancellationTokenSource();
		ScrollToValueAsync(newTargetValue, textDisplay, m_scrollingCts.Token, duration, delay).Forget();
	}

	private async UniTask ScrollToValueAsync(float endValue, LTextMeshProUGUI textDisplay, CancellationToken token, float duration, float delay)
	{
		_ = 1;
		try
		{
			await UniTask.Delay(TimeSpan.FromSeconds(delay), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			float elapsedTime = 0f;
			float startValue = 0f;
			for (; elapsedTime < duration; elapsedTime += Time.deltaTime)
			{
				token.ThrowIfCancellationRequested();
				float t = elapsedTime / duration;
				float t2 = EaseInOutQuad(t);
				float totalSeconds = Mathf.Lerp(startValue, endValue, t2);
				textDisplay.text = FormatTimeFromSeconds(totalSeconds);
				await UniTask.Yield(PlayerLoopTiming.Update, token);
			}
			AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Time");
			textDisplay.text = FormatTimeFromSeconds(endValue);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private float EaseInOutQuad(float t)
	{
		if (!(t < 0.5f))
		{
			return -1f + (4f - 2f * t) * t;
		}
		return 2f * t * t;
	}

	private string FormatTimeFromSeconds(float totalSeconds)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);
		return $"{(int)timeSpan.TotalHours:d2}:{timeSpan.Minutes:d2}:{timeSpan.Seconds:d2}";
	}

	private void _StartCancellableAudioLoop(ref CancellationTokenSource cts, int count, float delayMs, float intervalMs, string audioKey, Dictionary<int, CellEntrustDungeonReward> table, string debugContext = "")
	{
		cts?.Cancel();
		cts?.Dispose();
		cts = new CancellationTokenSource();
		_PlayAudioLoopAsync(count, delayMs, intervalMs, audioKey, debugContext, cts.Token, table).Forget();
	}

	private async UniTask _PlayAudioLoopAsync(int count, float delayMs, float intervalMs, string audioKey, string debugContext, CancellationToken token, Dictionary<int, CellEntrustDungeonReward> dic)
	{
		if (count <= 0)
		{
			return;
		}
		try
		{
			await UniTask.Delay(TimeSpan.FromMilliseconds(delayMs), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			int curCount = 0;
			while (curCount < count)
			{
				token.ThrowIfCancellationRequested();
				AudioManager.Play(audioKey);
				if (dic != null && dic.TryGetValue(curCount, out var value))
				{
					value.PlayFXAnim();
				}
				_ = debugContext + curCount;
				int num = curCount + 1;
				curCount = num;
				if (curCount < count)
				{
					await UniTask.Delay(TimeSpan.FromMilliseconds(intervalMs), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void _PlayFinishConditionAudio(int starNum)
	{
		_StartCancellableAudioLoop(ref m_finishConditionCts, starNum, 0f, 266f, "Play_SFX_System_UI_EnTrust_Settlement_Achievement", null, "星级");
	}

	private void _PlayStarRewardItemAudio(int starRewardNum)
	{
		_StartCancellableAudioLoop(ref m_starRewardCts, starRewardNum, 2233f, 100f, "Play_SFX_System_UI_EnTrust_Settlement_Rewards", m_firstRewards, "委托音效item");
	}

	private void _PlayChestRewardItemAudio(int chestRewardNum)
	{
		_StartCancellableAudioLoop(ref m_chestRewardCts, chestRewardNum, 2700f, 33f, "Play_SFX_System_UI_EnTrust_Settlement_Rewards", m_chesRewards, "委托音效chest");
	}
}
