using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleEntrustDungeonSettlementBasicInfo : UIModule
{
	private const string TXT_ENTRUST_NAME = "txt_entrustName";

	private const string ACTIVE_STAR_REWARD = "active_star_reward";

	private const string ACTIVE_RUNE = "active_rune";

	private const string TXT_CUR_RUNE_NUM = "txt_cur_rune_num";

	private const string TXT_NEED_RUNE_NUM = "txt_need_rune_num";

	private const string IMG_ICON_RUNE = "img_icon_rune";

	private const string IMG_QUALITY_RUNE = "img_quality_rune";

	private const string ACTIVE_RUNE_ENOUGH = "active_rune_enough";

	private LTextMeshProUGUIBinderWrap<string> m_txtEntrustName;

	private GameObjectBinderWrapBool m_activeStarReward;

	private GameObjectBinderWrapBool m_activeRune;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurRuneNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtNeedRuneNum;

	private LImageBinderWrap<string> m_imgIconRune;

	private LImageBinderWrap<string> m_imgQualityRune;

	private GameObjectBinderWrapBool m_activeRuneEnough;

	private const string TRAN_MODULE_HERO_SHOW = "tran_moduleHeroShow";

	private const string LIST_FINISH_CONDITION = "list_finishCondition";

	private const string LIST_STAR_REWARD = "list_starReward";

	private const string LIST_CHEST_REWARD = "list_chestReward";

	private const string TMP_FINISH_TIME = "tmp_finishTime";

	private RectTransform m_tranModuleHeroShow;

	private LList m_listFinishCondition;

	private LList m_listStarReward;

	private LList m_listChestReward;

	private LTextMeshProUGUI m_tmpFinishTime;

	private const int FINISH_CONDITION_COUNT = 3;

	private const float INIT_CONDITION_INTERVAL = 0.733f;

	private const float TEXT_ANIM_DURATION = 0.825f;

	private const float TEXT_ANIM_DELAY = 0.825f;

	private readonly bool m_useCellConditionAudio = true;

	private TableComponent<CellEntrustDungeonCondition> m_dungeonConditionTable;

	private TableComponent<CellEntrustDungeonReward> m_starRewardTable;

	private TableComponent<CellEntrustDungeonReward> m_chestRewardTable;

	private PageEntrustDungeonSettlementParams m_param;

	private EDungeonEntrustChallengeType m_curChallengeType;

	private TDDungeonEntrust m_dungeonEntrustConfig;

	private TDDungeonMaterial m_dungeonMaterialConfig;

	private TDDungeonWeekly m_dungeonWeeklyConfig;

	private TDDungeonCrisiscrusade m_dungeonCrisiscrusadeConfig;

	private int m_dungeonId;

	private bool m_isEquipmentDungeon;

	private EntrustTaskNewStore m_entrustStore;

	private LuaTable m_luaRuneStore = LuaShitManager.GetTable("L_RuneStore");

	private Dictionary<int, CellEntrustDungeonReward> m_chesRewards = new Dictionary<int, CellEntrustDungeonReward>();

	private Dictionary<int, CellEntrustDungeonReward> m_starRewards = new Dictionary<int, CellEntrustDungeonReward>();

	private ModuleHeroShow m_heroShowModule;

	private Action m_onSceneLoaded;

	private TimerComponent m_conditionTimerCom;

	private Action m_onQuit;

	private TimerComponent m_runeTimerCom;

	private CancellationTokenSource m_scrollingCts;

	private CancellationTokenSource m_finishConditionCts;

	private CancellationTokenSource m_starRewardCts;

	private CancellationTokenSource m_chestRewardCts;

	public bool IsEquipmentDungeon => m_isEquipmentDungeon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranModuleHeroShow = bind.GetComponent<RectTransform>("tran_moduleHeroShow");
		m_listFinishCondition = bind.GetComponent<LList>("list_finishCondition");
		m_listStarReward = bind.GetComponent<LList>("list_starReward");
		m_listChestReward = bind.GetComponent<LList>("list_chestReward");
		m_tmpFinishTime = bind.GetComponent<LTextMeshProUGUI>("tmp_finishTime");
		m_txtEntrustName = new LTextMeshProUGUIBinderWrap<string>("txt_entrustName", bind);
		m_activeStarReward = new GameObjectBinderWrapBool("active_star_reward", bind);
		m_activeRune = new GameObjectBinderWrapBool("active_rune", bind);
		m_txtCurRuneNum = new LTextMeshProUGUIBinderWrap<string>("txt_cur_rune_num", bind);
		m_txtNeedRuneNum = new LTextMeshProUGUIBinderWrap<string>("txt_need_rune_num", bind);
		m_imgIconRune = new LImageBinderWrap<string>("img_icon_rune", bind);
		m_imgQualityRune = new LImageBinderWrap<string>("img_quality_rune", bind);
		m_activeRuneEnough = new GameObjectBinderWrapBool("active_rune_enough", bind);
	}

	public override void Created()
	{
		m_entrustStore = StoreManager.GetStore<EntrustTaskNewStore>();
		m_heroShowModule = AddModule<ModuleHeroShow, GameObject>(this, m_tranModuleHeroShow.gameObject);
		m_dungeonConditionTable = AddComponent<TableComponent<CellEntrustDungeonCondition>>();
		m_starRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		m_chestRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		m_conditionTimerCom = AddComponent<TimerComponent>();
		m_runeTimerCom = AddComponent<TimerComponent>();
		LList listFinishCondition = m_listFinishCondition;
		listFinishCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listFinishCondition.onAddHandler, new Action<GameObject, int, bool>(_OnConditionListAddCell));
		LList listStarReward = m_listStarReward;
		listStarReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listStarReward.onAddHandler, new Action<GameObject, int, bool>(_OnStarRewardListAddCell));
		LList listChestReward = m_listChestReward;
		listChestReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listChestReward.onAddHandler, new Action<GameObject, int, bool>(_OnChestRewardListAddCell));
	}

	public override void OnClose()
	{
		LList listFinishCondition = m_listFinishCondition;
		listFinishCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listFinishCondition.onAddHandler, new Action<GameObject, int, bool>(_OnConditionListAddCell));
		LList listStarReward = m_listStarReward;
		listStarReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listStarReward.onAddHandler, new Action<GameObject, int, bool>(_OnStarRewardListAddCell));
		LList listChestReward = m_listChestReward;
		listChestReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listChestReward.onAddHandler, new Action<GameObject, int, bool>(_OnChestRewardListAddCell));
		m_chesRewards = null;
		m_starRewards = null;
		m_scrollingCts?.Cancel();
		m_scrollingCts?.Dispose();
		m_scrollingCts = null;
		m_conditionTimerCom.ClearTimer();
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
	}

	public void SetData(PageEntrustDungeonSettlementParams param, Action onSceneLoaded, Action onQuit = null)
	{
		if (param == null)
		{
			return;
		}
		m_param = param;
		m_onSceneLoaded = onSceneLoaded;
		m_onQuit = onQuit;
		m_curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		int curChallengeId = AzurWorld.DungeonEntrustManager.store.GetCurChallengeId();
		switch (m_curChallengeType)
		{
		case EDungeonEntrustChallengeType.MainEntrust:
			m_dungeonEntrustConfig = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(curChallengeId);
			if (m_dungeonEntrustConfig == null)
			{
				MJLog.LogError("未找到id为 {0} 的委托，显示委托任务挑战失败。", curChallengeId);
				return;
			}
			m_dungeonId = m_dungeonEntrustConfig.dungeonId;
			break;
		case EDungeonEntrustChallengeType.SingleMaterial:
		case EDungeonEntrustChallengeType.MultiMaterial:
			m_dungeonMaterialConfig = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(curChallengeId);
			if (m_dungeonMaterialConfig == null)
			{
				MJLog.LogError("未找到id为 {0} 材料本，显示委托任务挑战失败。", curChallengeId);
				return;
			}
			m_dungeonId = m_dungeonMaterialConfig.dungeonId;
			break;
		case EDungeonEntrustChallengeType.SingleWeeklyBoss:
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			m_dungeonWeeklyConfig = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(curChallengeId);
			if (m_dungeonWeeklyConfig == null)
			{
				return;
			}
			m_dungeonId = m_dungeonWeeklyConfig.dungeonId;
			break;
		case EDungeonEntrustChallengeType.MultiCrisiscrusade:
			m_dungeonCrisiscrusadeConfig = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(curChallengeId);
			if (m_dungeonCrisiscrusadeConfig == null)
			{
				return;
			}
			m_dungeonId = m_dungeonCrisiscrusadeConfig.dungeonId;
			break;
		}
		m_isEquipmentDungeon = _CheckIsEquipmentDungeon();
		_LoadScene();
	}

	private bool _CheckIsEquipmentDungeon()
	{
		DungeonEntrustConfig dungeonEntrustConfig = null;
		switch (m_curChallengeType)
		{
		case EDungeonEntrustChallengeType.MainEntrust:
			dungeonEntrustConfig = new DungeonEntrustConfig(m_dungeonEntrustConfig);
			break;
		case EDungeonEntrustChallengeType.SingleMaterial:
		case EDungeonEntrustChallengeType.MultiMaterial:
			dungeonEntrustConfig = new DungeonEntrustConfig(m_dungeonMaterialConfig);
			break;
		case EDungeonEntrustChallengeType.SingleWeeklyBoss:
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			dungeonEntrustConfig = new DungeonEntrustConfig(m_dungeonWeeklyConfig);
			break;
		case EDungeonEntrustChallengeType.MultiCrisiscrusade:
			dungeonEntrustConfig = new DungeonEntrustConfig(m_dungeonCrisiscrusadeConfig);
			break;
		}
		if (dungeonEntrustConfig == null || dungeonEntrustConfig.ConfigEmpty())
		{
			return false;
		}
		foreach (RangeRewardData item in DataUtil.ParseRangeRewardConfig(dungeonEntrustConfig.RewardShow))
		{
			if (item.itemType == 15 || item.itemType == 33)
			{
				return true;
			}
		}
		return false;
	}

	private void _Refresh()
	{
		if (m_param != null)
		{
			switch (m_curChallengeType)
			{
			case EDungeonEntrustChallengeType.MainEntrust:
				m_txtEntrustName.Value = StringTool.Format(TDWordsTable.GetValue("show_dungeon_name_number"), m_dungeonEntrustConfig.name.value, m_dungeonEntrustConfig.subName);
				break;
			case EDungeonEntrustChallengeType.SingleMaterial:
			case EDungeonEntrustChallengeType.MultiMaterial:
			{
				TDDungeonMaterialDiff data2 = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(m_dungeonMaterialConfig.diff);
				m_txtEntrustName.Value = StringTool.Format(TDWordsTable.GetValue("show_dungeon_name_difficulty"), m_dungeonMaterialConfig.name.value, data2.name);
				break;
			}
			case EDungeonEntrustChallengeType.SingleWeeklyBoss:
			case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			{
				TDDungeonMaterialDiff data = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(m_dungeonWeeklyConfig.difficulty);
				m_txtEntrustName.Value = StringTool.Format(TDWordsTable.GetValue("show_dungeon_name_difficulty"), m_dungeonWeeklyConfig.name.value, data.name);
				break;
			}
			}
			StartTextAnim(m_tmpFinishTime, m_param.dungeonClearTime, 0.825f, 0.825f);
			_InitEntrustCondition();
			_InitReward();
			_RefreshRune();
		}
	}

	public ModuleHeroShow GetHeroShowModule()
	{
		return m_heroShowModule;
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
		}
	}

	private void _InitEntrustCondition()
	{
		m_listFinishCondition.totalCount = 3;
		m_listFinishCondition.ReloadData();
		if (m_useCellConditionAudio)
		{
			return;
		}
		m_conditionTimerCom.AddTimerOnce("initCondition", (float delta) =>
		{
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
			if (m_param.chestRewards.get_Item(num).itemId == 0 || m_param.chestRewards.get_Item(num).itemNum == 0)
			{
				m_param.chestRewards.RemoveAt(num);
			}
		}
		for (int num2 = m_param.extraRewards.Count - 1; num2 >= 0; num2--)
		{
			if (m_param.extraRewards.get_Item(num2).itemId == 0 || m_param.extraRewards.get_Item(num2).itemNum == 0)
			{
				m_param.extraRewards.RemoveAt(num2);
			}
		}
		for (int num3 = m_param.entrustRewards.Count - 1; num3 >= 0; num3--)
		{
			for (int num4 = m_param.entrustRewards.get_Item(num3).items.Count - 1; num4 >= 0; num4--)
			{
				if (m_param.entrustRewards.get_Item(num3).items.get_Item(num4).itemId == 0 || m_param.entrustRewards.get_Item(num3).items.get_Item(num4).itemNum == 0)
				{
					m_param.entrustRewards.RemoveAt(num3);
				}
			}
		}
		m_listChestReward.totalCount = m_param.chestRewards.Count + m_param.extraRewards.Count;
		m_listChestReward.ReloadData();
		_PlayChestRewardItemAudio(m_listChestReward.totalCount);
		int num5 = 0;
		foreach (EntrustRewardData entrustReward in m_param.entrustRewards)
		{
			num5 += entrustReward.items.Count;
		}
		if (num5 > 0)
		{
			m_activeStarReward.Value = true;
			m_listStarReward.totalCount = num5;
			m_listStarReward.ReloadData();
			_PlayStarRewardItemAudio(m_listStarReward.totalCount);
		}
		else
		{
			m_activeStarReward.Value = false;
		}
	}

	private void _RefreshRune()
	{
		if (m_curChallengeType != EDungeonEntrustChallengeType.MainEntrust)
		{
			m_activeRune.Value = false;
			return;
		}
		int state = -1;
		bool isRuneJump = m_entrustStore.GetIsRuneJump();
		int runeJumpEntrustId = m_entrustStore.GetRuneJumpEntrustId();
		if (isRuneJump && runeJumpEntrustId == AzurWorld.DungeonEntrustManager.store.GetCurChallengeId())
		{
			m_activeRune.Value = true;
			int curLackRuneItemId = m_entrustStore.getCurLackRuneItemId();
			uint curLackRuneNum = (uint)m_entrustStore.GetCurLackRuneNum();
			m_txtNeedRuneNum.Value = curLackRuneNum.ToString();
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(curLackRuneItemId);
			if (itemNumByItemId >= curLackRuneNum)
			{
				state = 2;
				m_activeRuneEnough.Value = false;
				m_txtCurRuneNum.Value = $"<color=#94fff6>{itemNumByItemId}</color>";
			}
			else if (m_luaRuneStore.DoFunc<int, int>("getMaxCanCompose", curLackRuneItemId) + itemNumByItemId >= curLackRuneNum)
			{
				state = 3;
				m_activeRuneEnough.Value = true;
				m_txtCurRuneNum.Value = $"<color=#fff4dd>{itemNumByItemId}</color>";
			}
			else
			{
				state = 1;
				m_activeRuneEnough.Value = false;
				m_txtCurRuneNum.Value = $"<color=#ffa1a1>{itemNumByItemId}</color>";
			}
			if (curLackRuneItemId != 0)
			{
				LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", 3, curLackRuneItemId);
				int num = luaTable.Get<int>("quality");
				string value = luaTable.Get<string>("icon");
				string value2 = $"UI/Page/BSCommon/tex_homecommontip_bg_quality_{num}.png";
				m_imgQualityRune.Value = value2;
				m_imgIconRune.Value = value;
			}
			if (state == 2 || state == 3)
			{
				m_runeTimerCom.AddTimerOnce("showRune", (float delta) =>
				{
					GameUtil.ShowCommonTip(new PageCommonTipParams
					{
						txtContent = ((state == 2) ? TDWordsTable.GetValue("residual_code_pageentrustdungeonsettlement_01") : TDWordsTable.GetValue("residual_code_pageentrustdungeonsettlement_02")),
						confirmCallback = () =>
						{
							m_entrustStore.setIsRuneRestore(value: true);
							m_onQuit?.Invoke();
							AzurWorld.UIRestoreMgr.ClearOriginByWordId(m_entrustStore.getRestoreCurWorldId());
						}
					});
				}, 4f);
			}
		}
		else
		{
			m_activeRune.Value = false;
		}
		m_entrustStore.setRuneComponentState(state);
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
			cellEntrustDungeonCondition.Refresh(condition, (m_param.starAchievementHis & eDungeonChallengeStarAchievement) == eDungeonChallengeStarAchievement, index, m_useCellConditionAudio);
		}
		else
		{
			cellEntrustDungeonCondition.Refresh(string.Empty, isOn: false, index, m_useCellConditionAudio);
		}
	}

	private void _OnStarRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		int key = index;
		CellEntrustDungeonReward cellEntrustDungeonReward = m_starRewardTable.Spawn(go, index);
		int num = m_param.entrustRewards.Count - 1;
		while (num >= 0)
		{
			EntrustRewardData entrustRewardData = m_param.entrustRewards.get_Item(num);
			if (index >= 0)
			{
				if (index >= entrustRewardData.items.Count)
				{
					index -= entrustRewardData.items.Count;
					num--;
					continue;
				}
				CommonItem commonItem = entrustRewardData.items.get_Item(entrustRewardData.items.Count - index - 1);
				cellEntrustDungeonReward.Refresh(commonItem.itemId, commonItem.itemType, commonItem.itemNum, entrustRewardData.star, playFx: false, null, notShowAccess: false, commonItem.guid);
				cellEntrustDungeonReward.SetShow(active: false);
				cellEntrustDungeonReward.activeExtra = false;
				m_starRewards.set_Item(key, cellEntrustDungeonReward);
				break;
			}
			break;
		}
	}

	private void _OnChestRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_param.chestRewards.Count + m_param.extraRewards.Count)
		{
			CellEntrustDungeonReward cellEntrustDungeonReward = m_chestRewardTable.Spawn(go, index);
			bool flag = index >= m_param.chestRewards.Count;
			CommonItem commonItem = (flag ? m_param.extraRewards.get_Item(index - m_param.chestRewards.Count) : m_param.chestRewards.get_Item(index));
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
				CellEntrustDungeonReward value;
				if (dic == null)
				{
					AudioManager.Play(audioKey);
				}
				else if (dic.TryGetValue(curCount, out value))
				{
					value.PlayFXAnim();
					AudioManager.Play(audioKey);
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
		_StartCancellableAudioLoop(ref m_starRewardCts, starRewardNum, 1650f, 33f, "Play_SFX_System_UI_EnTrust_Settlement_Rewards", m_starRewards, "委托音效item");
	}

	private void _PlayChestRewardItemAudio(int chestRewardNum)
	{
		_StartCancellableAudioLoop(ref m_chestRewardCts, chestRewardNum, 2100f, 33f, "Play_SFX_System_UI_EnTrust_Settlement_Rewards", m_chesRewards, "委托音效chest");
	}
}
