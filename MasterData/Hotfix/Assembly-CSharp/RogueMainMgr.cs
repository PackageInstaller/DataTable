using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.Operation;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;

public class RogueMainMgr : WorldMgrBase
{
	[HideInInspector]
	public AssetPath guideEffect1;

	[HideInInspector]
	public AssetPath guideEffect2;

	public static readonly string winAnimMarker = "Level_Victory_Marker";

	public static readonly string CHRACTER_CAMERA_NAMR = "ougi_skill_01_Camera";

	public static bool ShowCameraAnmi = false;

	private List<Character> _characters = new List<Character>();

	private DCombatTeam _playerTeam;

	private CommonEffect _guideEffectInstance1;

	private CommonEffect _guideEffectInstance2;

	private bool _levelLoaded;

	private bool _dungeonAnimEnd;

	private bool _dungeonMsgEnd;

	protected override void Update()
	{
		base.Update();
		Singleton<UIPanelDepthManager>.Get().Update();
		Singleton<UIDamageElementManager>.Get().Update();
		Singleton<UIChargeShowManager>.Get().Update();
		Singleton<UIAttackTipManager>.Get().Update();
		Singleton<UIHpBarManager>.Get().Update();
		Singleton<UIDamageTextManager>.Get().Update();
		Singleton<UIEnemyPointerManager>.Get().Update();
	}

	private void LateUpdate()
	{
		DCombater dCombater = _playerTeam?.GetStagedCombater();
		if (dCombater != null && _guideEffectInstance1 != null && _guideEffectInstance2 != null)
		{
			if (WorldGuideMarker.Current != null)
			{
				_guideEffectInstance1.ShowEffect(value: true);
				_guideEffectInstance2.ShowEffect(value: true);
				Vector3 position = dCombater.BindChar.Position;
				position.y += 0.02f;
				_guideEffectInstance1.Body.position = position;
				_guideEffectInstance2.Body.position = position;
				Vector3 forward = WorldGuideMarker.Current.CachedTrans.position - position;
				forward.y = 0f;
				_guideEffectInstance1.Body.rotation = Quaternion.LookRotation(forward);
				ConstRotation.Rotate(_guideEffectInstance2.Body, _guideEffectInstance1.Body.rotation, 1f);
			}
			else
			{
				_guideEffectInstance1.ShowEffect(value: false);
				_guideEffectInstance2.ShowEffect(value: false);
			}
		}
	}

	protected override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__KeyRelease>(Callback_InputKeyRelease);
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__Create>(Callback_CharacterCreate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__TeamActivate>(Callback_TeamSwitchActivate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombater>(Callback_CombatRemoveCombater);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RespawnTeam>(Callback_CombatRespawnTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__PlaySandEnter>(Callback_WorldPlaySandEnter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(Callback_EndConditionResult);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndState>(Callback_WorldLevelEndState);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_EnableCombatUI>(Callback_HiddenFightUI);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_EnableCombatUIByDrama>(Callback_HiddenFightUIByDrama);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playStart>(callback_ScenarioStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(callback_ScenarioEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon_DungeonMsgEnd>(CallBack_DungeonMsgEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon_DungeonAnimEnd>(CallBack_DungeonAnimEnd);
		Singleton<SignalManager>.Get().Find<Signal_Input__ChangeJoyStickMode>()?.Invoke(JoyStickMode.Dungeon);
		DCombatFramePlayer.Init();
		Singleton<UIPanelDepthManager>.Get().Init();
		Singleton<UIDamageElementManager>.Get().Init();
		Singleton<UIHpBarManager>.Get().Init();
		Singleton<UIDamageTextManager>.Get().Init();
		Singleton<UIEnemyPointerManager>.Get().Init();
		Singleton<UIAttackTipManager>.Get().Init();
		Singleton<UIChargeShowManager>.Get().Init();
		Singleton<AuxOperationManager>.Get().Init();
	}

	protected override void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyRelease>(Callback_InputKeyRelease);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__Create>(Callback_CharacterCreate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__TeamActivate>(Callback_TeamSwitchActivate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombater>(Callback_CombatRemoveCombater);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RespawnTeam>(Callback_CombatRespawnTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__PlaySandEnter>(Callback_WorldPlaySandEnter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(Callback_EndConditionResult);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndState>(Callback_WorldLevelEndState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_EnableCombatUI>(Callback_HiddenFightUI);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_EnableCombatUIByDrama>(Callback_HiddenFightUIByDrama);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playStart>(callback_ScenarioStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playEnd>(callback_ScenarioEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon_DungeonMsgEnd>(CallBack_DungeonMsgEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon_DungeonAnimEnd>(CallBack_DungeonAnimEnd);
		Singleton<UIPanelDepthManager>.Get().Dispose();
		Singleton<UIDamageElementManager>.Get().Dispose();
		Singleton<UIHpBarManager>.Get().Dispose();
		Singleton<UIDamageTextManager>.Get().Dispose();
		Singleton<UIEnemyPointerManager>.Get().Dispose();
		Singleton<UIAttackTipManager>.Get().Dispose();
		Singleton<UIChargeShowManager>.Get().Dispose();
		Singleton<AuxOperationManager>.Get().Dispose();
		DCombatFramePlayer.Term();
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().EndTimeCount();
		}
		for (int i = 0; i < _characters.Count; i++)
		{
			if (_characters.get_Item(i) != null)
			{
				_characters.get_Item(i).Term();
			}
		}
		if (_playerTeam?.BindTeam != null)
		{
			_playerTeam.BindTeam.Deactivate(dontDestroyAvatarModels: false);
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__ChangeJoyStickMode>()?.Invoke(JoyStickMode.Common);
	}

	private void Callback_HiddenFightUI(bool enable)
	{
		if (enable)
		{
			MonoSingleton<UIMgr>.Get().RecoverNowShownUI();
			Singleton<SignalManager>.Get()?.Find<Signal_Flush_SystemEnableAllControlUI>()?.Invoke(enabled: true);
			Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: true);
		}
		else
		{
			MonoSingleton<UIMgr>.Get().HideNowShownUI();
			Singleton<SignalManager>.Get()?.Find<Signal_Flush_SystemEnableAllControlUI>()?.Invoke(enabled: false);
			Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: false);
		}
	}

	private void Callback_HiddenFightUIByDrama(bool enable)
	{
		if (enable)
		{
			MonoSingleton<UIMgr>.Get().RecoverNowShownUI();
			Singleton<SignalManager>.Get()?.Find<Signal_Flush_DramaEnableAllControlUI>()?.Invoke(enabled: true);
			Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: true);
		}
		else
		{
			MonoSingleton<UIMgr>.Get().HideNowShownUI();
			Singleton<SignalManager>.Get()?.Find<Signal_Flush_DramaEnableAllControlUI>()?.Invoke(enabled: false);
			Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: false);
		}
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		gameObject.SetActive(value: true);
		Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeRequest>()?.Invoke(WorldMode.WorldB, WorldChangeMode.Mode1, immediate: true);
		Singleton<DCombatManager>.Get().SetAllyCamp(Camp.Red);
		Team rogueTeam = Singleton<RogueManager>.Get().GetRogueTeam();
		int userID = Singleton<PlayerManager>.Get().Master.UserID;
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(id);
		Transform cachedTrans = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[data.playerMarker].CachedTrans;
		DungeonMainMgr.RotateDungeonCharacterLight(data, MonoSingleton<WorldSceneMgr>.Get().CurrentWorldCharacterLight, cachedTrans);
		_playerTeam = Singleton<DCombatManager>.Get().CreateCombatTeam(userID, rogueTeam, Camp.Red, manual: true, cachedTrans.position, cachedTrans.rotation);
		Singleton<DCombatManager>.Get().PreloadTeamEffectCache(_playerTeam);
		rogueBattleInit();
		GameData_Dungeon dungeonGameData = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData;
		bool ShowCameraAnmi = true;
		_dungeonAnimEnd = false;
		_dungeonMsgEnd = false;
		if (!dungeonGameData.endCondition.IsNullOrEmpty() && dungeonGameData.endCondition.Split('|').ToList().Contains("1;0;0"))
		{
			ShowCameraAnmi = false;
		}
		if (dungeonGameData != null && !string.IsNullOrEmpty(dungeonGameData.showStartDrama))
		{
			ShowDrama(dungeonGameData.showStartDrama, null);
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
		}
		ShowCamera();
		if (dungeonGameData.showStartDrama.IsNullOrEmpty() && !MonoSingleton<WwiseAudioMgr>.Get().IsPlayingBGM(data.bgm) && !string.IsNullOrEmpty(data.bgm))
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(data.bgm);
		}
		void DungeonStart()
		{
			MonoSingleton<DCombatFramePlayer>.Get().Play();
			MonoSingleton<DCombatFramePlayer>.Get().SetStartTime(0L);
			_levelLoaded = true;
			Singleton<SignalManager>.Get().Find<Signal_World__LoadEndLoadUI>()?.Invoke(id, initParam);
			Singleton<SignalManager>.Get().Find<Signal_Combat__MoveBegin>()?.Invoke(null);
			Singleton<SignalManager>.Get().Find<Signal_Combat__Start>()?.Invoke();
			if (MonoSingleton<DungeonSwitchMgr>.Valid())
			{
				MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext()?.BeginTimeCount();
			}
		}
		void ShowCamera()
		{
			if (ShowCameraAnmi)
			{
				DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
				if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null && validCombater.BindChar.ActiveModelData != null && !validCombater.BindChar.ActiveModelData.stageAnime.IsNullOrEmpty())
				{
					validCombater.BindChar.ActiveModel.RectifyHeight();
					MonoSingleton<EffectMgr>.Get().PlayEffect(ActionEvent_effect.SRC_PATH + "Effect_PlayerRole_StageCamera_UI", MonoSingleton<GameMain>.Get().MainCamera.transform, "PlayerRole_StageCamera");
					validCombater.CreateEffect(ActionEvent_effect.SRC_PATH + validCombater.BindChar.ActiveModelData.stageAnime, "PlayerRole_StageCamera", validCombater.BindChar.ActiveModel.transform, followPos: false, followRot: false, DCombatDefine.EffectSource.Scene);
				}
				else
				{
					Debug.LogError("no ActiveModelData.stageAnime ");
				}
				GameTimer.Create(GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_CHARACTER_SHOWANIM_DURATION), null, DungeonStart);
			}
			else
			{
				DungeonStart();
			}
			ShowCameraAnmi = false;
		}
	}

	private void rogueBattleInit()
	{
		bool flag = false;
		int index = -1;
		if (_playerTeam != null && _playerTeam.Members != null)
		{
			List<long> teamHp = Singleton<RogueManager>.Get().GetTeamHp();
			for (int i = 0; i < _playerTeam.Members.Count; i++)
			{
				if (_playerTeam.Members.get_Item(i) == null || _playerTeam.Members.get_Item(i).combater == null || _playerTeam.Members.get_Item(i).combater.BindChar == null || _playerTeam.Members.get_Item(i).combater.BindChar.Data == null)
				{
					continue;
				}
				List<int> rogueCombatBuffGroup = Singleton<RogueManager>.Get().GetRogueCombatBuffGroup(_playerTeam.Members.get_Item(i).combater.BindChar.Data.alias);
				for (int j = 0; j < rogueCombatBuffGroup.Count; j++)
				{
					_playerTeam.Members.get_Item(i).combater.CreateBuffGroup(rogueCombatBuffGroup.get_Item(j));
				}
				Vector2Int rogueCombatBuffGroupBasedOnRogueMoney = Singleton<RogueManager>.Get().GetRogueCombatBuffGroupBasedOnRogueMoney(_playerTeam.Members.get_Item(i).combater.BindChar.Data.alias);
				if (rogueCombatBuffGroupBasedOnRogueMoney != Vector2Int.zero)
				{
					for (int k = 0; k < rogueCombatBuffGroupBasedOnRogueMoney.y; k++)
					{
						_playerTeam.Members.get_Item(i).combater.CreateBuffGroup(rogueCombatBuffGroupBasedOnRogueMoney.x);
					}
				}
				if (i < teamHp.Count)
				{
					if (_playerTeam.Members.get_Item(i).combater.Core != null)
					{
						_playerTeam.Members.get_Item(i).combater.Core.SetHp(teamHp.get_Item(i), null, null, null);
					}
					if (teamHp.get_Item(i) > 0)
					{
						index = i;
					}
					else if (i == 0)
					{
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			Singleton<DCombatManager>.Get().ManualSwitch(_playerTeam.ID, index);
		}
		int battleAssistCharacterId = Singleton<RogueManager>.Get().GetBattleAssistCharacterId();
		if (battleAssistCharacterId <= 0)
		{
			return;
		}
		GroupMember groupMember = new GroupMember
		{
			CharacterID = battleAssistCharacterId,
			DelayTime = 0f
		};
		if (MonoSingleton<WorldSceneMgr>.Valid())
		{
			WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray["Marker_npc"];
			if (worldMarker == null)
			{
				worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray["Marker"];
			}
			if (worldMarker != null)
			{
				groupMember.MarkerPos = worldMarker.transform.position;
				groupMember.MarkerRot = worldMarker.transform.rotation;
			}
		}
		Camp camp = Camp.Red;
		CharacterGroup characterGroup = CharacterGroup.Create("RogueAssist", camp, new GroupMember[1] { groupMember }, CharacterTag.Zero, null, immediate: true);
		if (characterGroup == null)
		{
			return;
		}
		Character character = characterGroup.GetCharacter(battleAssistCharacterId);
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
		if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.Data != null)
		{
			List<int> rogueCombatBuffGroup2 = Singleton<RogueManager>.Get().GetRogueCombatBuffGroup(validCombater.BindChar.Data.alias);
			for (int l = 0; l < rogueCombatBuffGroup2.Count; l++)
			{
				validCombater.CreateBuffGroup(rogueCombatBuffGroup2.get_Item(l));
			}
		}
	}

	private void Callback_InputKeyRelease(int index, int key)
	{
		switch (key)
		{
		case 15:
			if (GetComponent<UISoundEffect>() != null)
			{
				GetComponent<UISoundEffect>().PlaySE();
			}
			CommonUI.OpenPauseUI();
			break;
		case 9:
		{
			DCombatSetting dCombatSetting = Singleton<DCombatSetting>.Get();
			dCombatSetting.ToggleAidedBattle(!dCombatSetting.InAidedBattle, isInit: false);
			break;
		}
		}
	}

	private void Callback_CharacterCreate(Character character)
	{
		if (character.Trait.Check(TagEnum.Player))
		{
			return;
		}
		_characters.Add(character);
		Camp camp = Camp.Neutral;
		if (character.Trait.Check(TagEnum.CampRed))
		{
			camp = Camp.Red;
		}
		else if (character.Trait.Check(TagEnum.CampBlue))
		{
			camp = Camp.Blue;
		}
		Singleton<DCombatManager>.Get().CreateCombater(character, camp, 0u);
		if (camp != Camp.Red)
		{
			return;
		}
		WorldPlaySand current = WorldPlaySand.Current;
		if (current != null && !current.InBox(character))
		{
			WorldMarker marker = current.GetMarker(0);
			if (marker != null)
			{
				marker.Locate(character.ActiveModel.CachedTrans);
			}
		}
	}

	private void Callback_TeamSwitchActivate(Team team, Buddy active, bool respawn)
	{
		Character bindChar = active.BindChar;
		Singleton<CharacterManager>.Get().SetTargetCharacter(bindChar);
		DCombater dCombater = Singleton<DCombatManager>.Get().GetCombatTeam(team)?.GetCombater(bindChar);
		if (dCombater != null && _levelLoaded)
		{
			int id;
			float life;
			if (respawn)
			{
				id = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBATER_RESPAWN_BUFF);
				life = (float)GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBATER_RESPAWN_BUFF_TIME) / 1000f;
			}
			else
			{
				id = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBATER_SWITCH_BUFF);
				life = (float)GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBATER_SWITCH_BUFF_TIME) / 1000f;
			}
			dCombater.CreateBuff(id, life, dCombater.SnapshotCombatContext());
		}
	}

	private void Callback_CombatRemoveCombater(DCombater combater)
	{
		Character bindChar = combater.BindChar;
		if (_characters.Contains(bindChar))
		{
			if (bindChar.Data != null && !bindChar.Data.alias.Contains("BodyKeep"))
			{
				_characters.Remove(bindChar);
				bindChar.Term();
			}
		}
		else if (combater.InManual)
		{
			Singleton<DCombatManager>.Get().ManualSwitchNext(_playerTeam.ID);
		}
	}

	private void Callback_CombatRespawnTeam(bool in_success)
	{
		RespawnFromFail(in_success ? _playerTeam : null, sync: false);
	}

	private void Callback_WorldPlaySandEnter()
	{
		WorldPlaySand current = WorldPlaySand.Current;
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		if (!(current != null) || manualCombater == null)
		{
			return;
		}
		List<DCombater> allies = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidAlliedCombaters(manualCombater.BindChar, ref allies);
		for (int i = 0; i < allies.Count; i++)
		{
			if (!current.InBox(allies.get_Item(i).BindChar))
			{
				WorldMarker marker = current.GetMarker(i);
				if (marker != null)
				{
					marker.Locate(allies.get_Item(i).BindChar.ActiveModel.CachedTrans);
				}
			}
		}
	}

	private void Callback_EndConditionResult(bool win, int conditionFlag)
	{
		if (win)
		{
			if (DungeonContext_endConditionMonitor.IsConditionTrue(EnumDungeonEndConditionType.BehaviacWin, conditionFlag))
			{
				StartSuccessProc(0f);
			}
			else if (DungeonContext_endConditionMonitor.IsConditionTrue(EnumDungeonEndConditionType.BossDie, conditionFlag))
			{
				KillCombatersByCamp(Camp.Blue);
				StartSuccessProc(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_END_SLOW_SCALE_LENGTH_MAX).ToFloat10000());
			}
			else
			{
				StartSuccessProc(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_END_SLOW_SCALE_LENGTH_MAX).ToFloat10000());
			}
		}
		else if (DungeonContext_endConditionMonitor.IsConditionTrue(EnumDungeonEndConditionType.PlayerDie, conditionFlag))
		{
			StartFailProc(teamFail: true);
		}
		else
		{
			StartFailProc(teamFail: false);
		}
	}

	private void Callback_WorldLevelEndState(int levelId, bool win)
	{
		GameData_Dungeon levelData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(levelId);
		if (win)
		{
			GameTimer.Create(levelData.showSuccessInterval, null, () =>
			{
				if (MonoSingleton<EffectMgr>.Valid())
				{
					MonoSingleton<EffectMgr>.Get().ClearEffects(new string[2]
					{
						DCombatEffectManager._EFFECT_ABYSS_IN_EFFECT2,
						DCombatEffectManager._EFFECT_ABYSS_IN_EFFECT3
					});
				}
				ShowSuccessResult(levelData.showEndDrama, _playerTeam.BindTeam, winAnimMarker, 0f, levelData.skipSuccessPose);
			});
		}
		else
		{
			ShowFailResult(levelData.showFailInterval);
		}
	}

	private void callback_ScenarioStart(string scenarioName)
	{
		if (MonoSingleton<UITransitionMgr>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ColliderBlock });
			if (MonoSingleton<UIMgr>.Get().GetUI<UI_Loading>(Name_UI.UI_Loading) != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Loading });
			}
		}
	}

	private void callback_ScenarioEnd(string scenarioName)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ColliderBlock });
		if (MonoSingleton<UITransitionMgr>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
			if (MonoSingleton<UIMgr>.Get().GetUI<UI_Loading>(Name_UI.UI_Loading) != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Loading });
			}
		}
	}

	private void CallBack_DungeonMsgEnd()
	{
		_dungeonMsgEnd = true;
		ShowDungeonResult();
	}

	private void CallBack_DungeonAnimEnd()
	{
		_dungeonAnimEnd = true;
		ShowDungeonResult();
	}

	private void ShowDungeonResult()
	{
		if (!_dungeonAnimEnd || !_dungeonMsgEnd)
		{
			return;
		}
		if (MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonType == EnumDungeonType.Abyss)
		{
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssDungeonResult))
			{
				MonoSingleton<VrJoyStick>.Get()?.EnableJoystick(enabled: false);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssDungeonResult });
			}
		}
		else if (MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonType == EnumDungeonType.Rotation)
		{
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_RotateDungeonResult))
			{
				MonoSingleton<VrJoyStick>.Get()?.EnableJoystick(enabled: false);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateDungeonResult });
			}
		}
		else if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonResult))
		{
			MonoSingleton<VrJoyStick>.Get()?.EnableJoystick(enabled: false);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonResult });
		}
	}
}
