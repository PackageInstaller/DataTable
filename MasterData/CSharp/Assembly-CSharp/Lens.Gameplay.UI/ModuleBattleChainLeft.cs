using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.TeamMatch.Material;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleChainLeft : UIModule
{
	private const string SHOW_TIMER_KEY_0 = "ModuleBattleChainLeft_Show_0";

	private const string SHOW_TIMER_KEY_1 = "ModuleBattleChainLeft_Show_1";

	private const string HIDE_TIMER_KEY_0 = "ModuleBattleChainLeft_Hide_0";

	private const string HIDE_TIMER_KEY_1 = "ModuleBattleChainLeft_Hide_1";

	private const string CFG_SHOW_DURATION = "BATTLE_CHAIN_LEFT_SHOW_DURATION";

	private const float DEFAULT_SHOW_DURATION = 2f;

	private const float MAIN_CONTROL_EXTRA_DURATION = 1f;

	private const string VIEW_0 = "viewChainLeft0";

	private const string VIEW_1 = "viewChainLeft1";

	private TimerComponent _timer;

	private readonly ModuleBattleChainLeftView[] _views = new ModuleBattleChainLeftView[2];

	private int _curSlot = -1;

	private bool m_isDestroy;

	private readonly Dictionary<ulong, Texture2D> _preloadHeadTextures = new Dictionary<ulong, Texture2D>();

	private readonly HashSet<ulong> _preloadRequested = new HashSet<ulong>();

	private static float showDuration => TDGameTable.GetDataByDefaultFloat("BATTLE_CHAIN_LEFT_SHOW_DURATION", 2f);

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_views[0] = bind.GetComponent<ModuleBattleChainLeftView>("viewChainLeft0");
		_views[1] = bind.GetComponent<ModuleBattleChainLeftView>("viewChainLeft1");
		HideSlot(0);
		HideSlot(1);
		m_isDestroy = false;
		PreloadHeroIcons();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ExternalManager.AddEvent(EExternalEventType.BreakCombineAttackBegin, OnBreakCombineAttackBegin);
		PreloadHeroIcons();
	}

	public override void OnClose()
	{
		base.OnClose();
		ExternalManager.RemoveEvent(EExternalEventType.BreakCombineAttackBegin, OnBreakCombineAttackBegin);
		_timer.ClearTimer();
		_curSlot = -1;
		HideSlot(0);
		HideSlot(1);
	}

	public override void Destroy()
	{
		ReleasePreloadHeroIcons();
		base.Destroy();
		m_isDestroy = true;
	}

	private void PreloadHeroIcons()
	{
		ITeamMatchBattleAdapter teamMatchBattleAdapter = AzurWorld.MultipleDungeonMgr?.CurBattleAdapter;
		if (teamMatchBattleAdapter == null)
		{
			return;
		}
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			teamMatchBattleAdapter.GetDataList(value);
			foreach (MultTeamNumData item in value)
			{
				if (item == null)
				{
					continue;
				}
				ulong playerId = (ulong)item.PlayerId;
				if (playerId == 0L || !_preloadRequested.Add(playerId) || !item.TryGetHeroById(item.MainHeroPos, out var data))
				{
					continue;
				}
				int heroId = data.HeroId;
				if (heroId != num && heroId != num2)
				{
					continue;
				}
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 5, (Texture2D texture) =>
				{
					if (!(texture == null))
					{
						if (m_isDestroy)
						{
							PhotoManager.ReleaseTexture(texture);
						}
						else
						{
							if (_preloadHeadTextures.TryGetValue(playerId, out var value2) && value2 != texture)
							{
								PhotoManager.ReleaseTexture(value2);
							}
							_preloadHeadTextures.set_Item(playerId, texture);
						}
					}
				}, heroId);
			}
		}
	}

	private void ReleasePreloadHeroIcons()
	{
		foreach (KeyValuePair<ulong, Texture2D> preloadHeadTexture in _preloadHeadTextures)
		{
			if (preloadHeadTexture.Value != null)
			{
				PhotoManager.ReleaseTexture(preloadHeadTexture.Value);
			}
		}
		_preloadHeadTextures.Clear();
		_preloadRequested.Clear();
	}

	private void OnBreakCombineAttackBegin(BaseEventArgs args)
	{
		if (args is CommonThreeIntEventArgs { int1Arg: >0 } e)
		{
			if (e.int3Arg == 1 && _curSlot >= 0)
			{
				ClearSlot(_curSlot);
				_curSlot = -1;
			}
			Show(e.int1Arg, e.int2Arg);
		}
	}

	private void Show(int heroId, int playerId)
	{
		int num = ((_curSlot < 0) ? ((_timer.FindTimer(GetHideTimerKey(0)) && !_timer.FindTimer(GetHideTimerKey(1))) ? 1 : 0) : ((_curSlot == 0) ? 1 : 0));
		ModuleBattleChainLeftView moduleBattleChainLeftView = _views[num];
		if (moduleBattleChainLeftView == null)
		{
			MJLog.LogError("[连携] 连携左侧台词槽位 {0} 未绑定 View", num, ELogModule.BattleLogic);
			return;
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_Chain_TabChar_Left");
		if (_curSlot >= 0)
		{
			StartHide(_curSlot);
		}
		_timer.RemoveTimer(GetHideTimerKey(num));
		_preloadHeadTextures.TryGetValue((ulong)playerId, out var value);
		moduleBattleChainLeftView.Show(heroId, playerId, GetPlayerTeamPos(playerId), value);
		_curSlot = num;
		string showTimerKey = GetShowTimerKey(num);
		_timer.RemoveTimer(showTimerKey);
		_timer.AddTimerOnce(showTimerKey, (num == 0) ? new OnTimer(OnShowTimeUp0) : new OnTimer(OnShowTimeUp1), GetShowDuration(playerId));
	}

	private static int GetPlayerTeamPos(int playerId)
	{
		return (AzurWorld.MultipleDungeonMgr?.CurBattleAdapter?.GetTeamDataInPlayerId(playerId))?.TeamPos ?? (-1);
	}

	private float GetShowDuration(int playerId)
	{
		if (playerId <= 0 || playerId != (int)AzurWorld.playerMgr.myPlayerId)
		{
			return showDuration;
		}
		float combineUltTimelineTrackDuration = GetCombineUltTimelineTrackDuration();
		if (combineUltTimelineTrackDuration <= 0f)
		{
			return showDuration;
		}
		return combineUltTimelineTrackDuration + 1f;
	}

	private static float GetCombineUltTimelineTrackDuration()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return 0f;
		}
		SkillProperty skillProperty = controllingHeroEntity.GetEntity<HeroEntity>()?.data?.skillProperty;
		if (skillProperty == null)
		{
			return 0f;
		}
		SkillProperty.Skill skillBySlot = skillProperty.GetSkillBySlot(4);
		if (skillBySlot == null)
		{
			return 0f;
		}
		ConfigSkillControlData controlData = SkillUtility.LoadSkillConfigWithFallback(skillProperty, skillBySlot.id, out var _);
		if (!controlData.isValidConfig)
		{
			return 0f;
		}
		int num = skillBySlot.skillPlayer?.skillIndex ?? 0;
		float num2 = FindTimelineTrackDuration(controlData, num);
		if (num2 > 0f)
		{
			return num2;
		}
		for (int i = 0; i < controlData.skillPlayers.Count; i++)
		{
			if (i != num)
			{
				num2 = FindTimelineTrackDuration(controlData, i);
				if (num2 > 0f)
				{
					return num2;
				}
			}
		}
		return 0f;
	}

	private static float FindTimelineTrackDuration(ConfigSkillControlData controlData, int subSkillIndex)
	{
		if (subSkillIndex < 0 || subSkillIndex >= controlData.skillPlayers.Count)
		{
			return 0f;
		}
		foreach (ConfigBehaviorlineTrackControlData item in controlData.skillPlayers[subSkillIndex].skillTrackDatas.AsRealConfigArray<ConfigBehaviorlineTrackControlData>())
		{
			if (item == null || item.mute || (item.multiplayerDisabled && AzurWorld.Instance.IsMulitPlayerOnlineMode))
			{
				continue;
			}
			foreach (ConfigBehaviorlineControlData item2 in item.behaviorlineControl)
			{
				foreach (IConfigSkillBehaviorData item3 in item2.behaviorList.AsInterfaceArray<IConfigSkillBehaviorData>())
				{
					if (item3.runtimeType == typeof(TimelineBehaviorV2))
					{
						return (float)item3.frameCount * TimeManager.fixedDeltaTime;
					}
				}
			}
		}
		return 0f;
	}

	private void OnShowTimeUp0(float deltaTime)
	{
		OnShowTimeUp(0);
	}

	private void OnShowTimeUp1(float deltaTime)
	{
		OnShowTimeUp(1);
	}

	private void OnShowTimeUp(int slot)
	{
		StartHide(slot, removeShowTimer: false);
	}

	private void ClearSlot(int slot)
	{
		_timer.RemoveTimer(GetShowTimerKey(slot));
		_timer.RemoveTimer(GetHideTimerKey(slot));
		HideSlot(slot);
	}

	private void StartHide(int slot, bool removeShowTimer = true)
	{
		ModuleBattleChainLeftView moduleBattleChainLeftView = _views[slot];
		if (!(moduleBattleChainLeftView == null))
		{
			if (removeShowTimer)
			{
				_timer.RemoveTimer(GetShowTimerKey(slot));
			}
			if (_curSlot == slot)
			{
				_curSlot = -1;
			}
			moduleBattleChainLeftView.PlayHide();
			string hideTimerKey = GetHideTimerKey(slot);
			_timer.RemoveTimer(hideTimerKey);
			_timer.AddTimerOnce(hideTimerKey, (slot == 0) ? new OnTimer(OnHideFinished0) : new OnTimer(OnHideFinished1), moduleBattleChainLeftView.hideDuration);
		}
	}

	private void OnHideFinished0(float deltaTime)
	{
		HideSlot(0);
	}

	private void OnHideFinished1(float deltaTime)
	{
		HideSlot(1);
	}

	private void HideSlot(int slot)
	{
		_views[slot]?.Hide();
	}

	private static string GetShowTimerKey(int slot)
	{
		if (slot != 0)
		{
			return "ModuleBattleChainLeft_Show_1";
		}
		return "ModuleBattleChainLeft_Show_0";
	}

	private static string GetHideTimerKey(int slot)
	{
		if (slot != 0)
		{
			return "ModuleBattleChainLeft_Hide_1";
		}
		return "ModuleBattleChainLeft_Hide_0";
	}
}
