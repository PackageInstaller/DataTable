using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private class MySkillActionHitInfo
	{
		public static readonly int MAX_INFO_NUMBER = 5;

		public int SkillActionId;

		public List<uint> ListHitTarget = new List<uint>();
	}

	private class ActionEvent_animBlendInfo
	{
		public uint remoteSerial;

		public ActionEvent_animBlend animBlend;

		public float leftSec;
	}

	private List<DCombater> _combaterPool;

	private Dictionary<Character, DCombater> _campRed;

	private Dictionary<Character, DCombater> _campBlue;

	private Dictionary<Character, DCombater> _campNeutral;

	private Dictionary<int, DCombatTeam> _teamPool;

	private Camp _allyCamp;

	private uint _serialBase;

	private System.Random _random;

	public int RandomNpcSpawnCounter;

	private List<int> _extraRedBuffGroupIds = new List<int>();

	private List<int> _extraBlueBuffGroupIds = new List<int>();

	private List<int> _abyssStampBuffGroupIds = new List<int>();

	private int _monsterDiffLevel;

	private List<MySkillActionHitInfo> _listMyHitInfo = new List<MySkillActionHitInfo>();

	private List<ActionEvent_animBlendInfo> _listAnimBlendInfo = new List<ActionEvent_animBlendInfo>();

	private List<(BoxCollider, Vector2, Vector2)> _listAirWallLines = new List<(BoxCollider, Vector2, Vector2)>();

	private string cacheName = DCombatDefine.Cmd.Move.ToString();

	private DCombaterAnalysis _woodAnalysis;

	public List<int> ExtraRedBuffGroupIds => _extraRedBuffGroupIds;

	public List<int> ExtraBlueBuffGroupIds => _extraBlueBuffGroupIds;

	public List<int> AbyssStampBuffGroupIds => _abyssStampBuffGroupIds;

	public int MonsterDiffLevel => _monsterDiffLevel;

	public int LevelID { get; set; }

	public bool InFight { get; private set; }

	public bool CombatOver { get; set; }

	public void Dispose()
	{
		foreach (KeyValuePair<Character, DCombater> item in _campRed)
		{
			item.Key.Trait.Remove(TagEnum.CampRed);
			item.Value.Destroy(isQuit: true);
		}
		_campRed.Clear();
		foreach (KeyValuePair<Character, DCombater> item2 in _campBlue)
		{
			item2.Key.Trait.Remove(TagEnum.CampBlue);
			item2.Value.Destroy(isQuit: true);
		}
		_campBlue.Clear();
		foreach (KeyValuePair<Character, DCombater> item3 in _campNeutral)
		{
			item3.Key.Trait.Remove(TagEnum.CampNeutral);
			item3.Value.Destroy(isQuit: true);
		}
		_campNeutral.Clear();
		_combaterPool.Clear();
		_teamPool.Clear();
		_listAirWallLines.Clear();
		_extraRedBuffGroupIds.Clear();
		_extraBlueBuffGroupIds.Clear();
		_abyssStampBuffGroupIds.Clear();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_animPause>(Callback_ActionEvent_animPause);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_playAnim>(Callback_ActionEvent_playAnim);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_timeScale>(Callback_ActionEvent_timeScale);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_attackPause>(Callback_ActionEvent_attackPause);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_fireBullet>(Callback_ActionEvent_fireBullet);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_playEffect>(Callback_ActionEvent_playEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_removeEffect>(Callback_ActionEvent_removeEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_activeBuff>(Callback_ActionEvent_activeBuff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_removeAllBuff>(Callback_ActionEvent_removeAllBuff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_actionCanFinish>(Callback_ActionEvent_actionCanFinish);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_checkState>(Callback_ActionEvent_checkState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_recordInput_start>(Callback_ActionEvent_recordInput_start);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_recordInput_over>(Callback_ActionEvent_recordInput_over);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_joyStickControl>(Callback_ActionEvent_joyStickControl);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_findTarget>(Callback_ActionEvent_findTarget);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_shiftSpeed>(Callback_ActionEvent_shiftSpeed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_turnScheme>(Callback_ActionEvent_turnScheme);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_changePriority>(Callback_ActionEvent_changePriority);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_script>(Callback_ActionEvent_customScript);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_hitPause>(Callback_ActionEvent_hitPause);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_rootMotionRatio>(Callback_ActionEvent_rootMotionRatio);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(Callback_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ShieldPointChange>(Callback_CombatShieldPointChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterFail>(Callback_CombatCombaterFail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatStatusChange>(Callback_CombatStatusChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_changeModelAvatarId>(Callback_ActionEvent_changeModelAvatarId);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_matModifier>(Callback_ActionEvent_matModifier);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_combatTimeScale>(sig_ActionEvent_combatTimeScale);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_selfFrameJump>(Callback_ActionEvent_selfFrameJump);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_chargeShow>(Callback_ActionEvent_chargeShow);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_forceCloseTarget>(Callback_ActionEvent_forceCloseTarget);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombaterFromTarget>(Callback_RemoveCombaterFromTarget);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackHit>(Callback_AttackHit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_changeEffectAlpha>(Callback_ActionEvent_changeEffectAlpha);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_colliderControl>(Callback_ActionEvent_colliderControl);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_playActionCameraPath>(Callback_ActionEvent_actionCameraPath);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_freeHeight>(Callback_ActionEvent_freeHeight);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_animBlend>(Callback_ActionEvent_animBlend);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_followPath>(Callback_ActionEvent_followPath);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__Start>(Callback_CombatStart);
	}

	public int GetTimeScale()
	{
		return 1;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		UpdateTeam(time.deltaTime);
		UpdateCombaters(time);
	}

	public void Play()
	{
	}

	public void Stop()
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			_combaterPool.get_Item(i).RequestStop();
		}
	}

	public void SetRandomSeed(int seed)
	{
		_random = new System.Random(seed);
	}

	public int Random(int maxNotInclude)
	{
		return _random.Next(0, maxNotInclude);
	}

	public int Random(int min, int maxNotInclude)
	{
		return _random.Next(min, maxNotInclude);
	}

	public Vector3 FindRandomMoveDestination(Vector3 in_center, int in_radius)
	{
		if (in_radius < 1)
		{
			return in_center;
		}
		int count = DataMisc.ListVectorRotateYCache.Count;
		if (in_radius == 0 || count == 0)
		{
			return in_center;
		}
		int num = Random(in_radius);
		int num2 = Random(count);
		for (int i = 0; i < in_radius; i++)
		{
			int num3 = (num + i) % in_radius + 1;
			for (int j = 0; j < count; j++)
			{
				int index = (num2 + i) % count;
				Vector3 vector = DataMisc.ListVectorRotateYCache.get_Item(index);
				Vector3 vector2 = in_center + vector * num3;
				if (GLMisc.CheckNavValidPoint(vector2, 0.1f, 1, out var _))
				{
					int sCENE_BLOCK_MASK_SCENE_AND_TERRAIN = DCombatBulletSkill.SCENE_BLOCK_MASK_SCENE_AND_TERRAIN;
					sCENE_BLOCK_MASK_SCENE_AND_TERRAIN |= 0x8000000;
					if (!Physics.Raycast(in_center + new Vector3(0f, 0.4f, 0f), (vector2 - in_center).normalized, out var _, Vector3.Distance(vector2, in_center), sCENE_BLOCK_MASK_SCENE_AND_TERRAIN))
					{
						return vector2;
					}
				}
			}
		}
		return in_center;
	}

	public void SetSerialBase(uint serialBase)
	{
		_serialBase = (serialBase & 0xFFFF) | 0x7FFFFFFF;
	}

	public DCombatTeam GetManualCombatTeam()
	{
		foreach (KeyValuePair<int, DCombatTeam> item in _teamPool)
		{
			if (item.Value.InManual)
			{
				return item.Value;
			}
		}
		return null;
	}

	public DCombatTeam GetCombatTeam(Team team)
	{
		foreach (KeyValuePair<int, DCombatTeam> item in _teamPool)
		{
			if (item.Value.BindTeam == team)
			{
				return item.Value;
			}
		}
		return null;
	}

	public DCombatTeam GetCombatTeamByID(int teamID)
	{
		if (!_teamPool.TryGetValue(teamID, out var value))
		{
			return null;
		}
		return value;
	}

	private void FindExtraBuffGroups()
	{
		Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
		_extraRedBuffGroupIds.Clear();
		_extraBlueBuffGroupIds.Clear();
		_abyssStampBuffGroupIds.Clear();
		_monsterDiffLevel = 0;
		if (currentDungeon == null || currentDungeon.DungeonContext == null || currentDungeon.DungeonContext.DungeonGameData == null)
		{
			return;
		}
		if (currentDungeon.DungeonContext.DungeonGameData.forcemonsterlevel > 0)
		{
			_monsterDiffLevel = currentDungeon.DungeonContext.DungeonGameData.forcemonsterlevel;
		}
		if (currentDungeon.DungeonContext.DungeonGameData.subType == 16)
		{
			ProtoData_BountyEvent protoData_BountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>()?.CurrentBountyEvent;
			if (protoData_BountyEvent == null)
			{
				return;
			}
			if (protoData_BountyEvent.traits != null)
			{
				int[] traits = protoData_BountyEvent.traits;
				foreach (int id in traits)
				{
					GameData_WantedTraits data = Singleton<DataHub>.Get().GetData<GameData_WantedTraits>(id);
					if (data == null)
					{
						continue;
					}
					List<int> list = data.StartBuffGroup.ParseIntFromStr_cache();
					if (list != null && list.Count != 0)
					{
						if (data.BuffGroupObject == 1)
						{
							_extraRedBuffGroupIds.AddRange(list);
						}
						else if (data.BuffGroupObject == 2)
						{
							_extraBlueBuffGroupIds.AddRange(list);
						}
					}
				}
			}
			GameData_WantedDungeon data2 = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(protoData_BountyEvent.wantedId);
			GameData_WantedDifficultyReward gameData_WantedDifficultyReward = DataMisc.GetWantedDifficultyReward(level: Singleton<PlayerManager>.Get().Master.Level, outputType: data2.OutputType);
			if (gameData_WantedDifficultyReward != null)
			{
				List<int> list2 = gameData_WantedDifficultyReward.Difficult.ParseIntFromStr_cache(';');
				if (list2 != null && list2.Count > protoData_BountyEvent.grade)
				{
					_monsterDiffLevel = list2.get_Item(protoData_BountyEvent.grade);
				}
			}
		}
		else
		{
			if (currentDungeon.DungeonContext.DungeonGameData.subType == 17)
			{
				List<int> recordList = Singleton<RotateActivityManager>.Get().RecordList;
				if (recordList == null || recordList.Count <= 0)
				{
					return;
				}
				{
					foreach (int item in recordList)
					{
						GameData_RotationChip data3 = Singleton<DataHub>.Get().GetData<GameData_RotationChip>(item);
						if (data3 != null)
						{
							_extraRedBuffGroupIds.Add(data3.ChipEffect);
						}
					}
					return;
				}
			}
			if (currentDungeon.DungeonContext.DungeonGameData.subType != 15)
			{
				return;
			}
			GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
			if (abyssSeasonData == null || abyssSeasonData.OpenTags.IsNullOrEmpty())
			{
				return;
			}
			List<int> list3 = new List<int>();
			string[] array = abyssSeasonData.OpenTags.Split(';');
			for (int j = 0; j < array.Length; j++)
			{
				int num = array[j].ToInt();
				if (num > 0)
				{
					list3.Add(num);
				}
			}
			if (list3.Count <= 0)
			{
				return;
			}
			List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(701);
			for (int k = 0; k < itemOfType.Count; k++)
			{
				GameData_AbyssStamp abyssStampByCItemId = DataMisc.GetAbyssStampByCItemId(itemOfType.get_Item(k).cItemId);
				if (abyssStampByCItemId != null && list3.Contains(abyssStampByCItemId.tag) && !abyssStampByCItemId.buffs.IsNullOrEmpty())
				{
					List<int> collection = abyssStampByCItemId.buffs.ParseIntFromStr_cache();
					_abyssStampBuffGroupIds.AddRange(collection);
				}
			}
		}
	}

	public DCombatTeam CreateCombatTeam(int teamID, Team team, Camp camp, bool manual, Vector3 pos, Quaternion rot)
	{
		FindExtraBuffGroups();
		DCombatTeam dCombatTeam = new DCombatTeam(teamID, team, camp, manual);
		_teamPool.set_Item(teamID, dCombatTeam);
		dCombatTeam.Init(pos, rot);
		return dCombatTeam;
	}

	public int GetCharacterCountByID(int in_roleId)
	{
		return GetCombaterCount(_campRed) + GetCombaterCount(_campBlue) + GetCombaterCount(_campNeutral);
		int GetCombaterCount(Dictionary<Character, DCombater> camp)
		{
			int num = 0;
			foreach (KeyValuePair<Character, DCombater> item in camp)
			{
				if (item.Key.Data.ID == in_roleId)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int GetCharacterCountByAlias(string in_alias)
	{
		return GetCombaterCount(_campRed) + GetCombaterCount(_campBlue) + GetCombaterCount(_campNeutral);
		int GetCombaterCount(Dictionary<Character, DCombater> camp)
		{
			int num = 0;
			foreach (KeyValuePair<Character, DCombater> item in camp)
			{
				if (item.Key.Data.alias.LineSpliteContain_and(in_alias))
				{
					num++;
				}
			}
			return num;
		}
	}

	public void HideCharacterByGroupCode(string in_group, bool in_hide)
	{
		if (in_group != null)
		{
			hideCombater(_campRed, in_hide);
			hideCombater(_campBlue, in_hide);
			hideCombater(_campNeutral, in_hide);
		}
		void hideCombater(Dictionary<Character, DCombater> camp, bool flag)
		{
			foreach (KeyValuePair<Character, DCombater> item in camp)
			{
				if (item.Key != null && item.Key.GroupCode == in_group)
				{
					item.Key.gameObject.SetActive(!flag);
				}
			}
		}
	}

	public int GetCharacterCountByGroupCode(string in_group)
	{
		return GetCombaterCount(_campRed) + GetCombaterCount(_campBlue) + GetCombaterCount(_campNeutral);
		int GetCombaterCount(Dictionary<Character, DCombater> camp)
		{
			int num = 0;
			foreach (KeyValuePair<Character, DCombater> item in camp)
			{
				if (item.Key.GroupCode == in_group)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int GetCharacterAliveCountByGroupCode(string in_group)
	{
		return GetCombaterCount(_campRed) + GetCombaterCount(_campBlue) + GetCombaterCount(_campNeutral);
		int GetCombaterCount(Dictionary<Character, DCombater> camp)
		{
			int num = 0;
			foreach (KeyValuePair<Character, DCombater> item in camp)
			{
				if (item.Key.GroupCode == in_group && item.Value.Alive)
				{
					num++;
				}
			}
			return num;
		}
	}

	public void ClearAllCharacterBuff()
	{
		foreach (KeyValuePair<Character, DCombater> item in _campRed)
		{
			if (item.Value != null)
			{
				item.Value.ClearAllBuff();
			}
		}
		foreach (KeyValuePair<Character, DCombater> item2 in _campBlue)
		{
			if (item2.Value != null)
			{
				item2.Value.ClearAllBuff();
			}
		}
		foreach (KeyValuePair<Character, DCombater> item3 in _campNeutral)
		{
			if (item3.Value != null)
			{
				item3.Value.ClearAllBuff();
			}
		}
	}

	public DCombater GetManualCombater()
	{
		foreach (KeyValuePair<int, DCombatTeam> item in _teamPool)
		{
			if (item.Value.InManual)
			{
				return item.Value.GetStagedCombater();
			}
		}
		return null;
	}

	public void GetAllCombaters(ref List<DCombater> combaters)
	{
		foreach (KeyValuePair<Character, DCombater> item in _campRed)
		{
			combaters.Add(item.Value);
		}
		foreach (KeyValuePair<Character, DCombater> item2 in _campNeutral)
		{
			combaters.Add(item2.Value);
		}
		foreach (KeyValuePair<Character, DCombater> item3 in _campBlue)
		{
			combaters.Add(item3.Value);
		}
	}

	public void GetCombatersInConditions(ref List<DCombater> combaters, List<DCombater> sources = null, Camp? camp = null, bool? isPlayer = null, int buffId = 0, DCombater pushOut = null, string buffAlias = null, List<DCombater> container = null, bool isContain = true)
	{
		if (combaters == null)
		{
			combaters = new List<DCombater>();
		}
		else
		{
			combaters.Clear();
		}
		if (sources == null)
		{
			sources = _combaterPool;
		}
		for (int i = 0; i < sources.Count; i++)
		{
			DCombater dCombater = sources.get_Item(i);
			if ((!camp.HasValue || dCombater.Camp == camp) && (!isPlayer.HasValue || dCombater.IsPlayer == isPlayer) && (buffId <= 0 || dCombater.HasBuff(buffId)) && (pushOut == null || (dCombater.Valid && dCombater != pushOut && dCombater != null && (dCombater.BindChar?.ActiveModel?.Bounds).HasValue && dCombater.BindChar.ActiveModel.Bounds.Value.Intersects(pushOut.BindChar.ActiveModel.Bounds.Value))) && (buffAlias.IsNullOrEmpty() || dCombater.HasBuffOfAlias(buffAlias)) && (container == null || container.Contains(dCombater) == isContain))
			{
				combaters.Add(dCombater);
			}
		}
	}

	public void GetCampTeams(ref List<DCombatTeam> teams, Camp camp)
	{
		foreach (DCombatTeam value in _teamPool.Values)
		{
			if (value.Camp == camp)
			{
				teams.Add(value);
			}
		}
	}

	public List<DCombater> GetCampCombaters(Camp camp = Camp.Red)
	{
		List<DCombater> list = new List<DCombater>();
		switch (camp)
		{
		case Camp.Red:
			foreach (KeyValuePair<Character, DCombater> item in _campRed)
			{
				list.Add(item.Value);
			}
			break;
		case Camp.Neutral:
			foreach (KeyValuePair<Character, DCombater> item2 in _campNeutral)
			{
				list.Add(item2.Value);
			}
			break;
		case Camp.Blue:
			foreach (KeyValuePair<Character, DCombater> item3 in _campBlue)
			{
				list.Add(item3.Value);
			}
			break;
		}
		return list;
	}

	public DCombater GetCombater(uint rs)
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			if (_combaterPool.get_Item(i) != null && _combaterPool.get_Item(i).BindChar != null && _combaterPool.get_Item(i).BindChar.RemoteSerial == rs)
			{
				return _combaterPool.get_Item(i);
			}
		}
		return null;
	}

	public DCombater GetCombater(CommonModel commonModel)
	{
		if (commonModel != null)
		{
			for (int i = 0; i < _combaterPool.Count; i++)
			{
				if (_combaterPool.get_Item(i) != null && _combaterPool.get_Item(i).BindChar != null && _combaterPool.get_Item(i).BindChar.ActiveModel != null && _combaterPool.get_Item(i).BindChar.ActiveModel == commonModel)
				{
					return _combaterPool.get_Item(i);
				}
			}
		}
		return null;
	}

	public DCombater GetValidCombater(uint rs)
	{
		DCombater dCombater = GetCombater(rs);
		if (dCombater != null && !dCombater.Valid)
		{
			dCombater = null;
		}
		return dCombater;
	}

	public DCombater GetAliveCombater(uint rs)
	{
		DCombater dCombater = GetCombater(rs);
		if (dCombater != null && !dCombater.Alive)
		{
			dCombater = null;
		}
		return dCombater;
	}

	public DCombater GetValidCombater(Character character)
	{
		DCombater dCombater = GetCombater(character);
		if (dCombater != null && !dCombater.Valid)
		{
			dCombater = null;
		}
		return dCombater;
	}

	public DCombater GetValidCombater(CommonModel commonModel)
	{
		DCombater dCombater = GetCombater(commonModel);
		if (dCombater != null && !dCombater.Valid)
		{
			dCombater = null;
		}
		return dCombater;
	}

	public List<DCombater> GetCombaterPool()
	{
		return _combaterPool;
	}

	public void GetValidCombatersByCamp(Camp camp, ref List<DCombater> combaters)
	{
		Dictionary<Character, DCombater> dictionary = null;
		switch (camp)
		{
		case Camp.Red:
			dictionary = _campRed;
			break;
		case Camp.Blue:
			dictionary = _campBlue;
			break;
		case Camp.Neutral:
			dictionary = _campNeutral;
			break;
		}
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<Character, DCombater> item in dictionary)
		{
			if (item.Value.Valid)
			{
				combaters.Add(item.Value);
			}
		}
	}

	public void GetValidCombatersByCharacterID(int charID, ref List<DCombater> combaters)
	{
		if (charID == 0)
		{
			return;
		}
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			if (_combaterPool.get_Item(i).Valid && _combaterPool.get_Item(i).BindChar.Data.ID == charID)
			{
				combaters.Add(_combaterPool.get_Item(i));
			}
		}
	}

	public void GetValidCombatersByCharacterAlias(string alias, ref List<DCombater> combaters)
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			if (_combaterPool.get_Item(i).Valid && (alias == "*" || _combaterPool.get_Item(i).BindChar.Data.alias.LineSpliteContain_and(alias)))
			{
				combaters.Add(_combaterPool.get_Item(i));
			}
		}
	}

	public void GetValidCombatersByOwner(DCombater owner, ref List<DCombater> combaters)
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			if (_combaterPool.get_Item(i).Valid && _combaterPool.get_Item(i).Owner == owner)
			{
				combaters.Add(_combaterPool.get_Item(i));
			}
		}
	}

	public void GetValidAlliedCombaters(Character character, ref List<DCombater> allies)
	{
		Dictionary<Character, DCombater> dictionary = null;
		if (character.Trait.Check(TagEnum.CampRed))
		{
			dictionary = _campRed;
		}
		else if (character.Trait.Check(TagEnum.CampBlue))
		{
			dictionary = _campBlue;
		}
		else if (character.Trait.Check(TagEnum.CampNeutral))
		{
			dictionary = _campNeutral;
		}
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<Character, DCombater> item in dictionary)
		{
			if (item.Value.BindChar != character && item.Value.Valid)
			{
				allies.Add(item.Value);
			}
		}
	}

	public void GetValidHostileCombaters(Character character, bool withNeutral, ref List<DCombater> hostile)
	{
		if (character == null || hostile == null)
		{
			return;
		}
		if (character.Trait.Check(TagEnum.CampRed))
		{
			foreach (KeyValuePair<Character, DCombater> item in _campBlue)
			{
				if (item.Value.BindChar != character && item.Value.Valid && item.Value.Alive && !item.Value.Cloaking)
				{
					hostile.Add(item.Value);
				}
			}
			if (!withNeutral)
			{
				return;
			}
			{
				foreach (KeyValuePair<Character, DCombater> item2 in _campNeutral)
				{
					if (item2.Value.BindChar != character && item2.Value.Valid && item2.Value.Alive)
					{
						hostile.Add(item2.Value);
					}
				}
				return;
			}
		}
		if (character.Trait.Check(TagEnum.CampBlue))
		{
			foreach (KeyValuePair<Character, DCombater> item3 in _campRed)
			{
				if (item3.Value.BindChar != character && item3.Value.Valid && item3.Value.Alive && !item3.Value.Cloaking)
				{
					hostile.Add(item3.Value);
				}
			}
			if (!withNeutral)
			{
				return;
			}
			{
				foreach (KeyValuePair<Character, DCombater> item4 in _campNeutral)
				{
					if (item4.Value.BindChar != character && item4.Value.Valid && item4.Value.Alive)
					{
						hostile.Add(item4.Value);
					}
				}
				return;
			}
		}
		if (!character.Trait.Check(TagEnum.CampNeutral))
		{
			return;
		}
		foreach (KeyValuePair<Character, DCombater> item5 in _campBlue)
		{
			if (item5.Value.BindChar != character && item5.Value.Valid && item5.Value.Alive)
			{
				hostile.Add(item5.Value);
			}
		}
		foreach (KeyValuePair<Character, DCombater> item6 in _campRed)
		{
			if (item6.Value.BindChar != character && item6.Value.Valid && item6.Value.Alive)
			{
				hostile.Add(item6.Value);
			}
		}
	}

	public void ScaleTime(float scale, float time)
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			_combaterPool.get_Item(i).ScaleTime(scale, time);
		}
	}

	public void ScaleTime(float scale)
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			_combaterPool.get_Item(i).ScaleTime(scale);
		}
	}

	public void CombaterStart()
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			_combaterPool.get_Item(i).StartCombat();
		}
	}

	public void CombaterShutdown()
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			_combaterPool.get_Item(i).ShutdownCombat();
		}
	}

	public DCombater CreateCombater(Character bindChar, Camp camp, uint rs)
	{
		DCombater dCombater = null;
		if (camp != Camp.Void && bindChar != null)
		{
			bindChar.Trait.Remove(TagEnum.Ally, TagEnum.Hostile);
			bindChar.Trait.Add((_allyCamp == camp) ? TagEnum.Ally : TagEnum.Hostile);
			bindChar.RemoteSerial = ((rs != 0) ? rs : (++_serialBase));
			bindChar.CreateAvatarModels(ModelType.Default, useGoodShow: false);
			bindChar.BindEquipModels();
			if (bindChar.ActiveModel != null)
			{
				bindChar.ActiveModel.CanRecycle = true;
			}
			dCombater = new DCombater(bindChar, camp);
			_combaterPool.Add(dCombater);
			switch (camp)
			{
			case Camp.Red:
				_campRed.Add(bindChar, dCombater);
				break;
			case Camp.Blue:
				_campBlue.Add(bindChar, dCombater);
				break;
			case Camp.Neutral:
				_campNeutral.Add(bindChar, dCombater);
				break;
			}
			dCombater.SetManual(manual: false);
			dCombater.StartCombat();
		}
		_combaterPool.Sort((DCombater left, DCombater right) =>
		{
			if (left.BindChar == null || right.BindChar == null)
			{
				return 0;
			}
			if (left.BindChar.RemoteSerial > right.BindChar.RemoteSerial)
			{
				return 1;
			}
			return (left.BindChar.RemoteSerial != right.BindChar.RemoteSerial) ? (-1) : 0;
		});
		if (dCombater != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__Create>()?.Invoke(dCombater);
		}
		return dCombater;
	}

	public void RemoveCombater(Character character)
	{
		if (_campBlue.TryGetValue(character, out var value))
		{
			character.Trait.Remove(TagEnum.CampBlue);
			_campBlue.Remove(character);
		}
		else if (_campRed.TryGetValue(character, out value))
		{
			character.Trait.Remove(TagEnum.CampRed);
			_campRed.Remove(character);
		}
		else if (_campNeutral.TryGetValue(character, out value))
		{
			character.Trait.Remove(TagEnum.CampNeutral);
			_campNeutral.Remove(character);
		}
		if (_combaterPool.Remove(value))
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__RemoveCombater>()?.Invoke(value);
			value.Destroy(isQuit: false);
		}
	}

	public void SetCombaterCamp(DCombater combater, Camp newCamp)
	{
		Camp camp = combater.Camp;
		if (camp != newCamp && newCamp != Camp.Void)
		{
			switch (camp)
			{
			case Camp.Red:
				_campRed.Remove(combater.BindChar);
				break;
			case Camp.Blue:
				_campBlue.Remove(combater.BindChar);
				break;
			case Camp.Neutral:
				_campNeutral.Remove(combater.BindChar);
				break;
			}
			switch (newCamp)
			{
			case Camp.Red:
				_campRed.Add(combater.BindChar, combater);
				break;
			case Camp.Blue:
				_campBlue.Add(combater.BindChar, combater);
				break;
			case Camp.Neutral:
				_campNeutral.Add(combater.BindChar, combater);
				break;
			}
			combater.SetCamp(newCamp);
		}
	}

	public void SetAllyCamp(Camp allyCamp)
	{
		_allyCamp = allyCamp;
	}

	public DCombatCmd CreateRemoteCmd(uint rs, DCombatDefine.Cmd type)
	{
		DCombatCmd dCombatCmd = null;
		if (type == DCombatDefine.Cmd.Switch || type == DCombatDefine.Cmd.Respawn)
		{
			return ObjectCache<DCombatCmd>.Get(type.ToString());
		}
		return Singleton<DCombatManager>.Get().GetCombater(rs)?.CreateCmd(type);
	}

	public void CreateMoveCmd(DCombater combater, Vector3[] dest, float speed, bool withRunAciton, int smooth, bool manual)
	{
		DCombatCmdMove dCombatCmdMove = combater.CreateCmd(cacheName) as DCombatCmdMove;
		dCombatCmdMove.dest = dest;
		dCombatCmdMove.speed = speed;
		dCombatCmdMove.withRunAction = withRunAciton;
		dCombatCmdMove.smooth = smooth;
		dCombatCmdMove.manual = manual;
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmdMove);
	}

	public void CreateShiftCmd(DCombater combater, Vector3[] dest, float speed, SmoothType smooth, int bindStateNum)
	{
		DCombatCmdShift dCombatCmdShift = combater.CreateCmd(DCombatDefine.Cmd.Shift) as DCombatCmdShift;
		dCombatCmdShift.dest = dest;
		dCombatCmdShift.speed = speed;
		dCombatCmdShift.smooth = smooth;
		dCombatCmdShift.bindStateNum = bindStateNum;
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmdShift);
	}

	public void CreateTurnCmd(DCombater combater, Vector3 dir, int smooth, int bindStateNum)
	{
		DCombatCmdTurn dCombatCmdTurn = combater.CreateCmd(DCombatDefine.Cmd.Turn) as DCombatCmdTurn;
		dCombatCmdTurn.dir = dir;
		dCombatCmdTurn.smooth = smooth;
		dCombatCmdTurn.bindStateNum = bindStateNum;
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmdTurn);
	}

	public void CreateStopCmd(DCombater combater)
	{
		DCombatCmd cmd = combater.CreateCmd(DCombatDefine.Cmd.Stop);
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(cmd);
	}

	public void CreateAttackCmd(DCombater combater, SkillAction skillAction, DCombater target, Collider targetHitBody, Vector3 refDir, bool syncDenied)
	{
		DCombatCmdAttack dCombatCmdAttack = combater.CreateCmd(DCombatDefine.Cmd.Attack) as DCombatCmdAttack;
		if (syncDenied)
		{
			dCombatCmdAttack.CanSync = false;
		}
		dCombatCmdAttack.skillAction = skillAction;
		dCombatCmdAttack.target = target;
		dCombatCmdAttack.targetHitBody = targetHitBody;
		dCombatCmdAttack.refDir = refDir;
		combater.LockSkillPoint(skillAction);
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmdAttack);
	}

	public void ClearAttackCmd(DCombater combater)
	{
		MonoSingleton<DCombatFramePlayer>.Get().ClearAttackCmd(combater);
	}

	public void CreateFailCmd(DCombater combater)
	{
		DCombatCmd dCombatCmd = combater.CreateCmd(DCombatDefine.Cmd.Fail);
		dCombatCmd.CanSync = false;
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmd);
	}

	public void CreateSwitchCmd(int teamID, int teamIndex, bool canSync)
	{
		DCombatCmdSwitch dCombatCmdSwitch = ObjectCache<DCombatCmd>.Get(DCombatDefine.Cmd.Switch.ToString()) as DCombatCmdSwitch;
		dCombatCmdSwitch.CanSync = canSync;
		dCombatCmdSwitch.State = DCombatDefine.CmdState.Exec;
		dCombatCmdSwitch.teamID = teamID;
		dCombatCmdSwitch.teamIndex = teamIndex;
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmdSwitch);
	}

	public void CreateRespawnCmd(int teamID)
	{
		DCombatCmdRespawn dCombatCmdRespawn = ObjectCache<DCombatCmd>.Get(DCombatDefine.Cmd.Respawn.ToString()) as DCombatCmdRespawn;
		dCombatCmdRespawn.CanSync = true;
		dCombatCmdRespawn.State = DCombatDefine.CmdState.Exec;
		dCombatCmdRespawn.teamID = teamID;
		MonoSingleton<DCombatFramePlayer>.Get().SubmitCmd(dCombatCmdRespawn);
	}

	public void ManualSwitchNext(int teamID, bool canSync = true)
	{
		int index = -1;
		GetCombatTeamByID(teamID)?.GetCombaterNext(out index);
		if (index != -1)
		{
			CreateSwitchCmd(teamID, index, canSync);
		}
	}

	public void ManualSwitch(int teamID, int index)
	{
		GetCombatTeamByID(teamID)?.GetStagedCombater()?.RequestSwitch(teamID, index, fromManual: true);
	}

	public bool ManualAttack(DCombater player, ControlButton key, bool pressButton)
	{
		Skill skill = player?.BindChar.SkillSystem.GetSelectSkillByKey(key, player);
		if (skill?.EntryAction != null)
		{
			DCombatDefine.SkillInvoke skillInvoke = DCombatDefine.SkillInvoke.Press;
			skillInvoke = ((key != ControlButton.RB) ? ((!pressButton) ? DCombatDefine.SkillInvoke.Release : DCombatDefine.SkillInvoke.Press) : DCombatDefine.SkillInvoke.Slide);
			return player.RequestAttack(skill.EntryAction, skillInvoke);
		}
		return false;
	}

	public void ManualMove(DCombater player, Vector3 dir, bool runSpeed)
	{
		player?.RequestMove(dir, runSpeed, SmoothType.Fatest, manual: true);
	}

	public void ManualTurn(DCombater player, Vector3 dir)
	{
		player?.RequestTurn(dir, SmoothType.Fast);
	}

	public void ManualStop(DCombater player)
	{
		player?.RequestStop();
	}

	public List<uint> GetTargetOfMyHit(int in_skillAction)
	{
		for (int i = 0; i < _listMyHitInfo.Count; i++)
		{
			if (_listMyHitInfo.get_Item(i).SkillActionId == in_skillAction)
			{
				return _listMyHitInfo.get_Item(i).ListHitTarget;
			}
		}
		return null;
	}

	public DCombaterAnalysis GetWoodAnalysis()
	{
		if (_woodAnalysis == null)
		{
			_woodAnalysis = GetCampCombaters(Camp.Blue).Find((DCombater x) => x != null && x.BindChar?.Data?.ID == 100401)?.Analysis;
		}
		return _woodAnalysis;
	}

	protected DCombatManager()
	{
		IEqualityComparer<Character> comparer = Equality<Character>.CreateComparer((Character p) => p.RemoteSerial);
		_combaterPool = new List<DCombater>(20);
		_campRed = new Dictionary<Character, DCombater>(5, comparer);
		_campBlue = new Dictionary<Character, DCombater>(5, comparer);
		_campNeutral = new Dictionary<Character, DCombater>(5, comparer);
		_teamPool = new Dictionary<int, DCombatTeam>();
		SetRandomSeed(UnityEngine.Random.Range(0, 500000));
		SetSerialBase((uint)Random(500000));
		refreshRandomNpc();
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_animPause>(Callback_ActionEvent_animPause);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_playAnim>(Callback_ActionEvent_playAnim);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_timeScale>(Callback_ActionEvent_timeScale);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_attackPause>(Callback_ActionEvent_attackPause);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_fireBullet>(Callback_ActionEvent_fireBullet);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_playEffect>(Callback_ActionEvent_playEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_removeEffect>(Callback_ActionEvent_removeEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_activeBuff>(Callback_ActionEvent_activeBuff);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_removeAllBuff>(Callback_ActionEvent_removeAllBuff);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_actionCanFinish>(Callback_ActionEvent_actionCanFinish);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_checkState>(Callback_ActionEvent_checkState);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_recordInput_start>(Callback_ActionEvent_recordInput_start);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_recordInput_over>(Callback_ActionEvent_recordInput_over);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_joyStickControl>(Callback_ActionEvent_joyStickControl);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_findTarget>(Callback_ActionEvent_findTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_shiftSpeed>(Callback_ActionEvent_shiftSpeed);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_turnScheme>(Callback_ActionEvent_turnScheme);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_changePriority>(Callback_ActionEvent_changePriority);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_script>(Callback_ActionEvent_customScript);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_hitPause>(Callback_ActionEvent_hitPause);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_rootMotionRatio>(Callback_ActionEvent_rootMotionRatio);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(Callback_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ShieldPointChange>(Callback_CombatShieldPointChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterFail>(Callback_CombatCombaterFail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatStatusChange>(Callback_CombatStatusChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_changeModelAvatarId>(Callback_ActionEvent_changeModelAvatarId);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_matModifier>(Callback_ActionEvent_matModifier);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_combatTimeScale>(sig_ActionEvent_combatTimeScale);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_selfFrameJump>(Callback_ActionEvent_selfFrameJump);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_chargeShow>(Callback_ActionEvent_chargeShow);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_forceCloseTarget>(Callback_ActionEvent_forceCloseTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombaterFromTarget>(Callback_RemoveCombaterFromTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackHit>(Callback_AttackHit);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_changeEffectAlpha>(Callback_ActionEvent_changeEffectAlpha);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_colliderControl>(Callback_ActionEvent_colliderControl);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_playActionCameraPath>(Callback_ActionEvent_actionCameraPath);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_freeHeight>(Callback_ActionEvent_freeHeight);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_animBlend>(Callback_ActionEvent_animBlend);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_followPath>(Callback_ActionEvent_followPath);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__Start>(Callback_CombatStart);
	}

	private void refreshRandomNpc()
	{
		RandomNpcSpawnCounter = 0;
		if (!MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			return;
		}
		Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
		if (currentDungeon != null && currentDungeon.DungeonContext != null && currentDungeon.DungeonContext.DungeonGameData != null && currentDungeon.DungeonContext.DungeonGameData.randomNpcId > 0 && Random(0, 10000) < currentDungeon.DungeonContext.DungeonGameData.randomNpcChance && MonoSingleton<WorldSceneMgr>.Valid())
		{
			WorldTriggerArray currentWorldTriggerArray = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldTriggerArray;
			if (currentWorldTriggerArray != null)
			{
				RandomNpcSpawnCounter = currentWorldTriggerArray.GetRandomNpcSpawnCounter();
			}
		}
	}

	private void UpdateTeam(float deltaTime)
	{
		foreach (KeyValuePair<int, DCombatTeam> item in _teamPool)
		{
			item.Value.Update(deltaTime);
		}
	}

	private void UpdateCombaters(DCombatDefine.FrameWatch time)
	{
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			_combaterPool.get_Item(i).Update(time);
		}
	}

	public DCombater GetCombater(Character character)
	{
		DCombater value = null;
		if (character != null)
		{
			Dictionary<Character, DCombater> dictionary = null;
			if (character.Trait.Check(TagEnum.CampRed))
			{
				dictionary = _campRed;
			}
			else if (character.Trait.Check(TagEnum.CampBlue))
			{
				dictionary = _campBlue;
			}
			else if (character.Trait.Check(TagEnum.CampNeutral))
			{
				dictionary = _campNeutral;
			}
			dictionary?.TryGetValue(character, out value);
		}
		return value;
	}

	private void Callback_ActionEvent_playAnim(ActionData in_data, string in_animname, bool in_faceLastHitDir)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null)
		{
			validCombater.Find<Combat_PlayAniamtion>()?.Invoke(in_animname);
			if (in_faceLastHitDir)
			{
				validCombater.TurnToLastHitDir();
			}
		}
	}

	private void Callback_ActionEvent_actionCameraPath(ActionData in_data, string in_assetName)
	{
		if (MonoSingleton<ActionCameraPathMgr>.Valid())
		{
			MonoSingleton<ActionCameraPathMgr>.Get().PlayActionCameraPath(in_assetName);
		}
	}

	private void Callback_ActionEvent_freeHeight(ActionData in_data, bool in_freeHeight)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
		{
			validCombater.BindChar.ActiveModel.NeedRectifyHeight = !in_freeHeight;
		}
	}

	private void Callback_ActionEvent_animBlend(ActionData in_data, ActionEvent_animBlend in_animBlend)
	{
		addAnimBlend(in_data.MyRemoteSerial, in_animBlend);
	}

	private void Callback_ActionEvent_followPath(ActionData in_data, ActionEvent_followPath in_followPath)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_FollowPath>()?.Invoke(in_followPath);
	}

	private void Callback_CombatStart()
	{
	}

	private void CheckMeOutOfAirWalls()
	{
		if (_listAirWallLines == null || _listAirWallLines.Count == 0)
		{
			return;
		}
		DCombater validCombater = GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null || validCombater.BindChar == null || validCombater.BindChar.ActiveModel == null)
		{
			return;
		}
		DCombater markTarget = MonoSingleton<DCombatFramePlayer>.Get().MarkTarget;
		if (markTarget == null || markTarget.BindChar == null)
		{
			return;
		}
		Vector2 in_p = validCombater.BindChar.Position.IgnoreY();
		Vector2 in_p2 = markTarget.BindChar.Position.IgnoreY();
		foreach (var (boxCollider, in_q, in_q2) in _listAirWallLines)
		{
			if (boxCollider.gameObject.activeInHierarchy && GLMisc.LineSegementsIntersect(in_p, in_p2, in_q, in_q2, out var _))
			{
				validCombater.BindChar.ActiveModel.rayCheck = false;
				validCombater.BindChar.ActiveModel.CC.enabled = false;
				return;
			}
		}
		validCombater.BindChar.ActiveModel.rayCheck = true;
		validCombater.BindChar.ActiveModel.CC.enabled = true;
	}

	private void Callback_ActionEvent_animPause(ActionData in_data)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
		{
			validCombater.BindChar.ActiveModel.PauseNowAction(in_pause: true);
		}
	}

	private void Callback_ActionEvent_colliderControl(ActionData in_data, string in_colliderName, bool in_enable)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null)
		{
			Singleton<DCombatActionManager>.Get().ActionDataColliderControl(in_data, in_colliderName, in_enable, validCombater);
		}
	}

	private void Callback_ActionEvent_hitPause(ActionData in_data)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_HitPause>()?.Invoke();
	}

	private void Callback_ActionEvent_rootMotionRatio(ActionData in_data, EnumRootMotionRatio in_type, bool in_needTarget, float in_ratioX, float in_ratioY, float in_ratioZ, float in_seconds, float in_distance, float in_maxDistance, bool in_CanMoveFarFromTarget)
	{
		if (in_data == null)
		{
			return;
		}
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater == null || validCombater.Core == null || in_seconds <= 0f)
		{
			return;
		}
		float x = in_ratioX;
		float y = in_ratioY;
		float z = in_ratioZ;
		switch (in_type)
		{
		case EnumRootMotionRatio.TimePass:
			if (in_needTarget && validCombater.SkillTarget == null)
			{
				return;
			}
			break;
		case EnumRootMotionRatio.CloseTarget:
		{
			if (validCombater.SkillTarget == null || validCombater.SkillTarget.BindChar == null || validCombater.BindChar == null)
			{
				return;
			}
			Vector3 towardDir = validCombater.Core.GetTowardDir(validCombater.SkillTarget);
			validCombater.RequestTurn(towardDir, int.MaxValue);
			float num = validCombater.GetDistanceToCombater(validCombater.SkillTarget, out var out_hitBody);
			if (MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().HitBody != null)
			{
				out_hitBody = MonoSingleton<DCombatFramePlayer>.Get().HitBody;
			}
			if (out_hitBody != null)
			{
				num = validCombater.GetDistanceToCollider(out_hitBody);
				num -= in_distance;
			}
			if (in_maxDistance > 0f)
			{
				num = Mathf.Clamp(num, -1f * in_maxDistance, in_maxDistance);
			}
			if (num <= 0f && !in_CanMoveFarFromTarget)
			{
				return;
			}
			z = num / in_seconds;
			x = 1f;
			y = 1f;
			break;
		}
		}
		if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
		{
			validCombater.BindChar.ActiveModel.ChangeActionMotionRatio(new Vector3(x, y, z), in_seconds);
		}
	}

	private void Callback_ActionEvent_forceCloseTarget(ActionData mo_data, float in_seconds, float in_distance, float in_maxDistance, EnumForceCloseType in_type, string in_markerName, bool in_considerTargetSize, bool in_CanMoveFarFromTarget, bool in_UseMarkerRotation)
	{
		if (mo_data == null)
		{
			return;
		}
		DCombater validCombater = GetValidCombater(mo_data.MyRemoteSerial);
		if (validCombater == null || validCombater.Core == null || validCombater.BindChar == null)
		{
			return;
		}
		switch (in_type)
		{
		case EnumForceCloseType.SkillTarget:
		{
			if (validCombater.SkillTarget == null || !(validCombater.SkillTarget.BindChar != null))
			{
				break;
			}
			Vector3 towardDir = validCombater.Core.GetTowardDir(validCombater.SkillTarget);
			validCombater.RequestTurn(towardDir, int.MaxValue);
			float num = validCombater.GetDistanceToCombater(validCombater.SkillTarget, out var out_hitBody);
			if (validCombater.InManual && MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().HitBody != null)
			{
				out_hitBody = MonoSingleton<DCombatFramePlayer>.Get().HitBody;
			}
			if (out_hitBody != null)
			{
				num = validCombater.GetDistanceToCollider(out_hitBody);
				if (validCombater.SkillTarget.BindChar.ActiveModel != null)
				{
					CharacterController component = validCombater.SkillTarget.BindChar.ActiveModel.GetComponent<CharacterController>();
					if (component != null && !(in_distance >= 0f))
					{
						num += 2f * component.radius;
					}
				}
				num -= in_distance;
				if (in_maxDistance > 0f)
				{
					num = Mathf.Clamp(num, -1f * in_maxDistance, in_maxDistance);
				}
				if (num <= 0f && !in_CanMoveFarFromTarget)
				{
					break;
				}
			}
			Vector3 vector2 = validCombater.BindChar.Position + num * (validCombater.SkillTarget.BindChar.Position - validCombater.BindChar.Position).normalized;
			if (in_seconds > 0f)
			{
				validCombater.Find<Combat_ForcePositionMove>()?.Invoke(vector2, in_seconds);
				mo_data.UseForceCloseTarget = true;
			}
			else if (validCombater.BindChar?.ActiveModel?.CachedTrans != null)
			{
				validCombater.BindChar.ActiveModel.CachedTrans.position = vector2;
			}
			break;
		}
		case EnumForceCloseType.Marker:
		{
			if (string.IsNullOrEmpty(in_markerName))
			{
				break;
			}
			WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[in_markerName];
			if (worldMarker == null)
			{
				break;
			}
			Vector3 dir = worldMarker.transform.position - validCombater.BindChar.Position;
			dir.y = 0f;
			validCombater.RequestTurn(dir, int.MaxValue);
			float groundDistance = GLMisc.GetGroundDistance(validCombater.BindChar.Position, worldMarker.transform.position);
			groundDistance -= in_distance;
			Vector3 vector = validCombater.BindChar.Position + groundDistance * (worldMarker.transform.position - validCombater.BindChar.Position).normalized;
			if (in_seconds > 0f)
			{
				if (in_UseMarkerRotation)
				{
					validCombater.Find<Combat_ForcePositionMove>()?.Invoke(vector, in_seconds, worldMarker.transform.rotation * Vector3.forward);
				}
				else
				{
					validCombater.Find<Combat_ForcePositionMove>()?.Invoke(vector, in_seconds);
				}
				mo_data.UseForceCloseTarget = true;
			}
			else if (validCombater.BindChar?.ActiveModel?.CachedTrans != null)
			{
				validCombater.BindChar.ActiveModel.CachedTrans.position = vector;
			}
			break;
		}
		}
	}

	private void Callback_ActionEvent_attackPause(ActionData in_data, float in_seconds, float in_scale)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_AttackPause>()?.Invoke(in_scale, in_seconds);
	}

	private void Callback_ActionEvent_timeScale(ActionData in_data, float in_seconds, float in_scale, bool in_effectOnlySelf)
	{
		if (!in_effectOnlySelf)
		{
			MonoSingleton<DCombatFramePlayer>.Get().ScaleTime(in_scale, in_seconds);
		}
		else
		{
			GetValidCombater(in_data.MyRemoteSerial)?.ScaleTime(in_scale, in_seconds);
		}
	}

	private void Callback_ActionEvent_fireBullet(ActionData in_data, string in_bulletName, string in_aliasName, EnumEffectBindPoint in_bindPoint, EnumEffectEndCondition in_endType, bool in_followPos, bool in_followRot, int in_bulletId, string in_unlockLimit, BulletEffectType in_bulletType, string in_effectName, string in_effectAlias, EnumEffectBindPoint in_effectBindPoint, float in_flySpeed, int in_skillId, bool in_onlyPlayerCanPlay)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && (!in_onlyPlayerCanPlay || validCombater.InManual))
		{
			int num = 0;
			in_unlockLimit = GLMisc.GetUnlockString(in_unlockLimit);
			if (GLMisc.IsUnlockParamFullFill(validCombater, in_unlockLimit))
			{
				in_unlockLimit.IsNullOrEmpty();
				validCombater.Find<Combat_FireBullet>()?.Invoke(in_bulletName, in_aliasName, in_bindPoint.ToString(), in_endType == EnumEffectEndCondition.AttackStatus, in_followPos, in_followRot, in_bulletId + num, in_bulletType, in_effectName, in_effectAlias, in_effectBindPoint.ToString(), in_flySpeed, in_skillId, in_data.ActionId);
			}
		}
	}

	private void Callback_ActionEvent_playEffect(ActionData in_data, string in_effectName, string in_aliasName, EnumEffectBindPoint in_bindPoint, EnumEffectEndCondition in_endType, bool in_followPos, bool in_followRot, string in_unlockLimit, bool in_actionEndStopFollow, bool in_onlyPlayerCanPlay, bool in_supporterSetLayer)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && (!in_onlyPlayerCanPlay || validCombater.InManual))
		{
			in_unlockLimit = GLMisc.GetUnlockString(in_unlockLimit);
			if (GLMisc.IsUnlockParamFullFill(validCombater, in_unlockLimit))
			{
				validCombater.Find<Combat_PlayEffect>()?.Invoke(in_effectName, in_aliasName, in_bindPoint.ToString(), in_endType == EnumEffectEndCondition.AttackStatus, in_followPos, in_followRot, in_actionEndStopFollow, in_supporterSetLayer);
			}
		}
	}

	private void Callback_ActionEvent_removeEffect(ActionData in_data, string in_aliasname, bool in_clearScene)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_RemoveEffect>()?.Invoke(in_aliasname);
		if (in_clearScene && MonoSingleton<EffectMgr>.Valid())
		{
			MonoSingleton<EffectMgr>.Get().RemoveEffectShowOfAlias(in_aliasname);
		}
	}

	private void Callback_ActionEvent_activeBuff(ActionData in_data, int in_buffid, string in_unlockLimit, float in_bufflength, bool in_attackStatus, bool in_withUpgrade, bool in_isBuffGroup)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater == null)
		{
			return;
		}
		in_unlockLimit = GLMisc.GetUnlockString(in_unlockLimit);
		if (!GLMisc.IsUnlockParamFullFill(validCombater, in_unlockLimit))
		{
			return;
		}
		in_unlockLimit.IsNullOrEmpty();
		if (in_isBuffGroup)
		{
			GameData_BuffGroup gameData_BuffGroup = new GameData_BuffGroup();
			gameData_BuffGroup = ((in_buffid >= 0) ? Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(in_buffid) : Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(-in_buffid));
			if (gameData_BuffGroup == null)
			{
				return;
			}
			for (int i = 0; i < gameData_BuffGroup.buffID.Length; i++)
			{
				int num = gameData_BuffGroup.buffID[i];
				float num2 = gameData_BuffGroup.buffTime[i];
				if (in_bufflength > 0f)
				{
					num2 = in_bufflength;
				}
				if (num < 0)
				{
					validCombater.CreateBuff(num, num2, null);
				}
				else if (in_buffid < 0 && num > 0)
				{
					validCombater.CreateBuff(-num, num2, null);
				}
				else
				{
					validCombater?.Find<Combat_ActivateBuff>()?.Invoke(num, num2, in_attackStatus);
				}
			}
			validCombater.CheckSkillAux(32, validCombater, validCombater, null, null, gameData_BuffGroup.buffGroupAlias);
		}
		else
		{
			int num3 = in_buffid;
			if (in_withUpgrade)
			{
				num3 += GLMisc.GetLevelOfSkillAction(validCombater, in_data.ActionId);
			}
			if (num3 < 0)
			{
				validCombater.CreateBuff(num3, in_bufflength, null);
			}
			else if (Singleton<DataHub>.Get().GetData<GameData_Buff>(num3) != null)
			{
				validCombater?.Find<Combat_ActivateBuff>()?.Invoke(num3, in_bufflength, in_attackStatus);
			}
		}
	}

	private void Callback_ActionEvent_removeAllBuff(ActionData in_data, int in_bufftype, string in_buffAlias)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		validCombater.ClearBuffOfType((DCombatDefine.BuffType)in_bufftype);
		validCombater.ClearBuffOfAlias(in_buffAlias);
	}

	private void Callback_ActionEvent_actionCanFinish(ActionData in_data, bool moveCanInterrupt)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_ActionCanFinish>()?.Invoke(moveCanInterrupt);
	}

	private void Callback_ActionEvent_checkState(ActionData in_data, EnumCheckType in_checkType, List<VecStr2> in_condition, string in_animname, int in_priority)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		switch (in_checkType)
		{
		case EnumCheckType.Fail:
			validCombater?.Find<Combat_HitCheckFail>()?.Invoke(in_animname);
			break;
		case EnumCheckType.Float:
			validCombater?.Find<Combat_HitCheckFloat>()?.Invoke(in_animname);
			break;
		case EnumCheckType.Stamina:
			if (validCombater == null || in_condition.Count == 0)
			{
				break;
			}
			{
				foreach (VecStr2 item in in_condition)
				{
					if (float.TryParse(item.x, out var result5) && validCombater.Stamina >= result5 && int.TryParse(item.y, out var result6))
					{
						validCombater.SetStamina(validCombater.Stamina - result5);
						SkillAction skillAction2 = validCombater.BindChar.SkillSystem.GetSkillAction(result6);
						validCombater?.Find<Combat_ChangeAttack>()?.Invoke(in_data, skillAction2, in_priority);
						break;
					}
				}
				break;
			}
		case EnumCheckType.Buff:
		case EnumCheckType.BuffSwitchAction:
			if (validCombater == null || in_condition.Count == 0)
			{
				break;
			}
			{
				foreach (VecStr2 item2 in in_condition)
				{
					int result = 0;
					int result2 = 0;
					string text = "";
					string text2 = "";
					if (!item2.x.Contains("|"))
					{
						int.TryParse(item2.x, out result);
					}
					else
					{
						string[] array = item2.x.Split('|');
						if (array.Length == 2)
						{
							int.TryParse(array[0], out result);
							text = array[1];
						}
						else if (array.Length == 3)
						{
							int.TryParse(array[0], out result);
							text = array[1];
							int.TryParse(array[2], out result2);
							if (result2 < 0)
							{
								result2 = 0;
							}
						}
						else if (array.Length == 4)
						{
							int.TryParse(array[0], out result);
							text2 = array[1];
							text = array[2];
							int.TryParse(array[3], out result2);
							if (result2 < 0)
							{
								result2 = 0;
							}
						}
					}
					bool flag = false;
					if (result > 0)
					{
						if (result2 == 0)
						{
							flag = validCombater.HasBuff(result);
						}
						else
						{
							DCombatBuff buff = validCombater.GetBuff(result);
							if (buff != null)
							{
								flag = buff.Count >= result2;
							}
						}
					}
					if (!flag || (!text.IsNullOrEmpty() && validCombater.HasBuffOfAlias(text)) || (!text2.IsNullOrEmpty() && !validCombater.HasBuffOfAlias(text2)))
					{
						continue;
					}
					switch (in_checkType)
					{
					case EnumCheckType.Buff:
					{
						if (int.TryParse(item2.y, out var result4))
						{
							SkillAction skillAction = validCombater.BindChar.SkillSystem.GetSkillAction(result4);
							validCombater?.Find<Combat_ChangeAttack>()?.Invoke(in_data, skillAction, in_priority);
						}
						break;
					}
					case EnumCheckType.BuffSwitchAction:
					{
						if (int.TryParse(item2.y, out var result3))
						{
							if (in_priority > 0)
							{
								validCombater?.Find<Combat_ChangePriority>()?.Invoke(in_priority);
							}
							GameData_HitAction data = Singleton<DataHub>.Get().GetData<GameData_HitAction>(result3);
							validCombater?.Find<Combat_ChangeHitAction>()?.Invoke(data);
						}
						break;
					}
					}
					break;
				}
				break;
			}
		}
	}

	private void Callback_ActionEvent_selfFrameJump(ActionData in_data, EnumFrameJumpCheckType in_checkType, List<VecStr2> in_condition, List<bool> in_consumeStamina)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater == null)
		{
			return;
		}
		switch (in_checkType)
		{
		case EnumFrameJumpCheckType.Stamina:
		{
			if (in_condition.Count == 0)
			{
				break;
			}
			for (int i = 0; i < in_condition.Count; i++)
			{
				VecStr2 vecStr = in_condition.get_Item(i);
				if (float.TryParse(vecStr.x, out var result3) && validCombater.Stamina >= result3)
				{
					if (i < in_consumeStamina.Count && in_consumeStamina.get_Item(i))
					{
						validCombater.SetStamina(validCombater.Stamina - result3);
					}
					if (int.TryParse(vecStr.y, out var result4))
					{
						in_data.SetToFrame(result4);
						break;
					}
				}
			}
			break;
		}
		case EnumFrameJumpCheckType.BuffId:
			if (in_condition.Count == 0)
			{
				break;
			}
			{
				foreach (VecStr2 item in in_condition)
				{
					if (int.TryParse(item.x, out var result) && validCombater.HasBuff(result) && int.TryParse(item.y, out var result2))
					{
						in_data.SetToFrame(result2);
						break;
					}
				}
				break;
			}
		}
	}

	private void Callback_ActionEvent_chargeShow(ActionData in_data, int period, float duration, bool isLast)
	{
		if (!(in_data == null))
		{
			DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
			if (validCombater != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__ChargeShow>()?.Invoke(validCombater, period, duration, isLast);
			}
		}
	}

	private void Callback_ActionEvent_recordInput_start(uint in_rs, Dictionary<int, int> in_translateMap)
	{
		GetValidCombater(in_rs)?.SetSkillActionTransition(in_translateMap);
	}

	private void Callback_ActionEvent_recordInput_over(uint in_rs)
	{
		GetValidCombater(in_rs)?.SetSkillActionTransition(null);
	}

	private void Callback_ActionEvent_joyStickControl(ActionData in_data, bool in_enable)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && validCombater.InManual)
		{
			validCombater.Find<Combat_EnableJoyStick>()?.Invoke(in_enable);
		}
	}

	private void Callback_ActionEvent_findTarget(ActionData in_data, int in_type, string in_alias)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_FindTarget>()?.Invoke((DCombatDefine.TargetScheme)in_type, in_alias);
	}

	private void Callback_ActionEvent_shiftSpeed(ActionData in_data, float in_shiftspeed)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_ChangeShiftSpeed>()?.Invoke(in_shiftspeed);
	}

	private void Callback_ActionEvent_turnScheme(ActionData in_data, int in_turnscheme, bool in_reverse)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_ChangeTurnScheme>()?.Invoke((EnumTurnScheme)in_turnscheme, in_reverse);
	}

	private void Callback_ActionEvent_changePriority(ActionData in_data, int in_offset)
	{
		GetValidCombater(in_data.MyRemoteSerial)?.Find<Combat_ChangePriority>()?.Invoke(in_offset);
	}

	private void Callback_ActionEvent_customScript(ActionData in_data, string in_scriptname, string in_funcname, bool in_onlyPlayerCanPlay)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && (!in_onlyPlayerCanPlay || validCombater.InManual))
		{
			validCombater.Find<Combat_CustomScript>()?.Invoke(in_scriptname, in_funcname);
		}
	}

	private void Callback_ActionEvent_changeEffectAlpha(ActionData in_data, string in_alias, float in_from, float in_to, float in_time)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null)
		{
			CommonEffect effectOfAliasOnMe = validCombater.GetEffectOfAliasOnMe(in_alias);
			if (effectOfAliasOnMe != null)
			{
				effectOfAliasOnMe.gameObject.SafeAddComponent<ParticleAlphaChange>().SetChange(in_from, in_to, in_time);
			}
		}
	}

	private void Callback_ActionEvent_changeModelAvatarId(ActionData in_data, int in_modelAvatarId)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && validCombater.BindChar != null)
		{
			validCombater.SetAvatar(in_modelAvatarId);
			ModelAvatar activeAvatar = validCombater.BindChar.GetActiveAvatar();
			if (activeAvatar != null && activeAvatar.Model != null)
			{
				activeAvatar.Model.enabled = false;
				activeAvatar.Model.PlayStageAction(activeAvatar.ModelData.stageAction);
				validCombater.AddMatModifierByStr(activeAvatar.ModelData.stageMatMod);
			}
		}
	}

	private void Callback_ActionEvent_matModifier(ActionData in_data, string in_mmStr)
	{
		if (!string.IsNullOrEmpty(in_mmStr))
		{
			DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
			if (validCombater != null && !(validCombater.BindChar == null) && !(validCombater.BindChar.ActiveModel == null))
			{
				validCombater.AddMatModifierByStr(in_mmStr);
			}
		}
	}

	private void sig_ActionEvent_combatTimeScale(ActionData in_data, float in_scale, int in_prior, float in_seconds, bool in_self, bool in_scene, TimeScaleParamType in_paramType)
	{
		DCombater validCombater = GetValidCombater(in_data.MyRemoteSerial);
		if (validCombater != null && MonoSingleton<DCombatFramePlayer>.Valid())
		{
			switch (in_paramType)
			{
			case TimeScaleParamType.GlobalHit:
				in_scale = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYERROLE_HITPAUSE_SCALE);
				in_seconds = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYERROLE_HITPAUSE_TIME);
				break;
			case TimeScaleParamType.GlobalLaunch:
				in_scale = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYERROLE_LAUNCHPAUSE_SCALE);
				in_seconds = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYERROLE_LAUNCHPAUSE_TIME);
				break;
			case TimeScaleParamType.GlobalEnhanced:
				in_scale = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYERROLE_ENHANCEDPAUSE_SCALE);
				in_seconds = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYERROLE_ENHANCEDPAUSE_TIME);
				break;
			}
			if (in_self)
			{
				MonoSingleton<DCombatFramePlayer>.Get().AddCombaterScale(validCombater, in_scale, in_seconds, in_prior);
			}
			if (in_scene)
			{
				MonoSingleton<DCombatFramePlayer>.Get().AddSceneScale(in_scale, in_seconds, in_prior);
			}
		}
	}

	private void Callback_CombatHarmConfirm(GameData_Bullet bulletdata, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (in_bullet == null)
		{
			return;
		}
		if (in_foot != null && in_foot.Valid)
		{
			if (in_bullet.RpCounterAfterColliderEnableAttacker++ == 0)
			{
				int skillActionId = in_bullet.SkillActionId;
				int bulletParamAfterCombaterBuffEffect = GLMisc.GetBulletParamAfterCombaterBuffEffect(in_foot, BulletParam.attackRpInc, bulletdata.attackRpInc, in_bullet.Alias);
				if (bulletParamAfterCombaterBuffEffect > 0)
				{
					in_foot.EarnRp(bulletParamAfterCombaterBuffEffect, skillActionId, GLMisc.IsBulletIsRageBall(bulletdata.ID));
				}
			}
			int bulletParamAfterCombaterBuffEffect2 = GLMisc.GetBulletParamAfterCombaterBuffEffect(in_foot, BulletParam.attackStaminiaInc, bulletdata.attackStaminiaInc, in_bullet.Alias);
			if (bulletParamAfterCombaterBuffEffect2 > 0)
			{
				in_foot.AddStamina(bulletParamAfterCombaterBuffEffect2.ToFloat10000());
			}
			if (in_foot.InManual && in_bullet.SlpCounterAfterColliderEnableAttacker++ == 0)
			{
				int bulletParamAfterCombaterBuffEffect3 = GLMisc.GetBulletParamAfterCombaterBuffEffect(in_foot, BulletParam.attackSlpInc, bulletdata.attackSlpInc, in_bullet.Alias);
				in_foot.EarnSlp(bulletParamAfterCombaterBuffEffect3);
			}
		}
		if (in_foot != null && in_foot.IsPlayer && in_bullet.CombatRankCounterAfterColliderEnable++ == 0 && bulletdata != null)
		{
			int bulletParamAfterCombaterBuffEffect4 = GLMisc.GetBulletParamAfterCombaterBuffEffect(in_foot, BulletParam.rankInc, bulletdata.attackCombatRankInc, in_bullet.Alias);
			int out_combatRankPointAdd = 0;
			float out_combatRankPointAddRatio = 0f;
			if (in_bullet.Skill != null && in_bullet.Skill.Data != null && in_foot.BindChar != null && in_foot.BindChar.SkillSystem != null)
			{
				in_foot.BindChar.SkillSystem.GetSkillBonus_combatRank(in_bullet.Skill.Data.ID, out out_combatRankPointAdd, out out_combatRankPointAddRatio);
			}
			int num = bulletParamAfterCombaterBuffEffect4 + out_combatRankPointAdd;
			if (num > 0 || out_combatRankPointAddRatio > 0f)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__CombatRankPointChange>()?.Invoke(num, 0f, out_combatRankPointAddRatio);
			}
		}
	}

	private void Callback_CombatShieldPointChange(DCombater combater, int point)
	{
		if (combater == null || combater.BindChar == null || combater.BindChar.Data == null || combater.BindChar.Data.weakTime.IsNullOrEmpty() || point != 0 || combater.HasBuff(DCombatDefine.BuffWeaken))
		{
			return;
		}
		int value = ++combater.ShieldBreakCounter;
		float result = 0f;
		string[] array = combater.BindChar.Data.weakTime.Split('|');
		value = Mathf.Clamp(value, 1, array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			if (i + 1 == value)
			{
				float.TryParse(array[i], out result);
				break;
			}
		}
		if (result == 0f)
		{
			return;
		}
		GameData_BuffGroup data = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_WEAKEN_BUFFGROUPID));
		if (data != null)
		{
			for (int j = 0; j < data.buffID.Length; j++)
			{
				int num = data.buffID[j];
				if (num != 0)
				{
					if (data.buffTime[j] > 0f)
					{
						combater.CreateBuff(num, data.buffTime[j], null);
					}
					else
					{
						combater.CreateBuff(num, result, null);
					}
				}
			}
			combater.CheckSkillAux(32, null, combater, null, null, data.buffGroupAlias);
		}
		if (combater.Core != null)
		{
			combater.Core.Reset_IsWeakened(WeakenedState: true);
		}
	}

	private void Callback_CombatCombaterFail(DCombater combater)
	{
		if (combater.BindChar.Trait.Check(TagEnum.Object))
		{
			return;
		}
		if (combater.Camp == Camp.Red)
		{
			foreach (DCombater value in _campBlue.Values)
			{
				value.ResetThreat(value.BindChar.RemoteSerial);
			}
			return;
		}
		if (combater.Camp != Camp.Blue)
		{
			return;
		}
		foreach (DCombater value2 in _campRed.Values)
		{
			value2.ResetThreat(value2.BindChar.RemoteSerial);
		}
	}

	private void Callback_RemoveCombaterFromTarget(DCombater combater)
	{
		if (combater == null)
		{
			return;
		}
		for (int i = 0; i < _combaterPool.Count; i++)
		{
			if (_combaterPool.get_Item(i) != null && _combaterPool.get_Item(i).Core != null && _combaterPool.get_Item(i).SkillTarget != null && _combaterPool.get_Item(i).SkillTarget == combater)
			{
				_combaterPool.get_Item(i).Core.SetSkillTarget(null, null);
			}
		}
	}

	private void Callback_AttackHit(DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (in_foot == null || in_ass == null || in_ass.BindChar == null || in_bullet == null || !in_foot.InManual)
		{
			return;
		}
		int skillActionId = in_bullet.SkillActionId;
		uint remoteSerial = in_ass.BindChar.RemoteSerial;
		if (skillActionId < 0 || remoteSerial == 0)
		{
			return;
		}
		MySkillActionHitInfo mySkillActionHitInfo = null;
		for (int i = 0; i < _listMyHitInfo.Count; i++)
		{
			if (_listMyHitInfo.get_Item(i).SkillActionId == skillActionId)
			{
				mySkillActionHitInfo = _listMyHitInfo.get_Item(i);
				break;
			}
		}
		if (mySkillActionHitInfo == null)
		{
			mySkillActionHitInfo = new MySkillActionHitInfo();
			if (_listMyHitInfo.Count == MySkillActionHitInfo.MAX_INFO_NUMBER)
			{
				_listMyHitInfo.RemoveAt(0);
			}
			_listMyHitInfo.Add(mySkillActionHitInfo);
		}
		mySkillActionHitInfo.SkillActionId = skillActionId;
		for (int j = 0; j < mySkillActionHitInfo.ListHitTarget.Count; j++)
		{
			if (mySkillActionHitInfo.ListHitTarget.get_Item(j) == remoteSerial)
			{
				return;
			}
		}
		mySkillActionHitInfo.ListHitTarget.Add(remoteSerial);
	}

	private void Callback_CombatStatusChange(bool fight)
	{
		InFight = fight;
	}

	private void addAnimBlend(uint in_remoteSerial, ActionEvent_animBlend in_animBlend)
	{
		if (!(in_animBlend == null) && !(in_animBlend.LastSec <= 0f))
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(in_remoteSerial);
			if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null && validCombater.BindChar.ActiveModel.AddActionBlend(in_animBlend))
			{
				_listAnimBlendInfo.Add(new ActionEvent_animBlendInfo
				{
					remoteSerial = in_remoteSerial,
					animBlend = in_animBlend,
					leftSec = in_animBlend.LastSec
				});
			}
		}
	}

	public void UpdateAnimBlend(uint in_remoteSerial, float in_deltaTime)
	{
		for (int num = _listAnimBlendInfo.Count - 1; num >= 0; num--)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_listAnimBlendInfo.get_Item(num).remoteSerial);
			if (validCombater != null && validCombater.Valid)
			{
				if (in_remoteSerial == _listAnimBlendInfo.get_Item(num).remoteSerial)
				{
					_listAnimBlendInfo.get_Item(num).leftSec -= in_deltaTime;
					if (_listAnimBlendInfo.get_Item(num).leftSec <= 0f)
					{
						if (validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
						{
							validCombater.BindChar.ActiveModel.RemoveActionBlend(_listAnimBlendInfo.get_Item(num).animBlend);
						}
						_listAnimBlendInfo.RemoveAt(num);
					}
				}
			}
			else
			{
				if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
				{
					validCombater.BindChar.ActiveModel.RemoveActionBlend(_listAnimBlendInfo.get_Item(num).animBlend);
				}
				_listAnimBlendInfo.RemoveAt(num);
			}
		}
	}

	public void PreloadTeamEffectCache(DCombatTeam in_ct)
	{
		if (in_ct == null || in_ct.Members == null || !MonoSingleton<EffectMgr>.Valid())
		{
			return;
		}
		CinemachineShaker.ShakerInit();
		List<string> list = new List<string>();
		List<Member> members = in_ct.Members;
		for (int i = 0; i < members.Count; i++)
		{
			if (members.get_Item(i) == null || members.get_Item(i).combater == null || members.get_Item(i).combater.BindChar == null)
			{
				continue;
			}
			if (members.get_Item(i).combater.BindChar.SkillSystem.SkillInputDict != null)
			{
				foreach (KeyValuePair<ControlButton, List<SkillInput>> item in members.get_Item(i).combater.BindChar.SkillSystem.SkillInputDict)
				{
					if (item.Value == null)
					{
						continue;
					}
					for (int j = 0; j < item.Value.Count; j++)
					{
						SkillInput skillInput = item.Value.get_Item(j);
						if (skillInput == null || skillInput.Skill == null || skillInput.Skill.Data == null || skillInput.Skill.Data.action == null)
						{
							continue;
						}
						for (int k = 0; k < skillInput.Skill.Data.action.Length; k++)
						{
							GameData_SkillAction data = Singleton<DataHub>.Get().GetData<GameData_SkillAction>(skillInput.Skill.Data.action[k]);
							if (data == null)
							{
								continue;
							}
							ActionData actionData = Singleton<DCombatActionManager>.Get().GetActionData(0u, data.actionName, 0);
							if (!(actionData != null) || actionData.ActionLine == null || actionData.ActionLine.ListKey == null)
							{
								continue;
							}
							for (int l = 0; l < actionData.ActionLine.ListKey.Count; l++)
							{
								ActionKey actionKey = actionData.ActionLine.ListKey.get_Item(l);
								if (actionKey == null || actionKey.ListEvent == null)
								{
									continue;
								}
								for (int m = 0; m < actionKey.ListEvent.Count; m++)
								{
									ActionEvent actionEvent = actionKey.ListEvent.get_Item(m);
									if (actionEvent.EventType == ActionEventType.Effect)
									{
										ActionEvent_effect actionEvent_effect = actionEvent as ActionEvent_effect;
										if (!actionEvent_effect.EffectName.IsNullOrEmpty())
										{
											list.Add(ActionEvent_effect.SRC_PATH + actionEvent_effect.EffectName);
										}
									}
									else if (actionEvent.EventType == ActionEventType.Bullet)
									{
										ActionEvent_bullet actionEvent_bullet = actionEvent as ActionEvent_bullet;
										if (!actionEvent_bullet.BindEffectName.IsNullOrEmpty())
										{
											list.Add(ActionEvent_bullet.EFF_SRC_PATH + actionEvent_bullet.BindEffectName);
										}
										if (!actionEvent_bullet.EffectName.IsNullOrEmpty())
										{
											list.Add(ActionEvent_bullet.BUL_SRC_PATH + actionEvent_bullet.EffectName);
										}
									}
								}
							}
						}
					}
				}
			}
			if (!(members.get_Item(i).combater.BindChar.ActiveModel != null) || !(members.get_Item(i).combater.BindChar.ActiveModel.AnimationComponent != null) || members.get_Item(i).combater.BindChar.ActiveModel.AnimationComponent.AnimationClips == null)
			{
				continue;
			}
			for (int n = 0; n < members.get_Item(i).combater.BindChar.ActiveModel.AnimationComponent.AnimationClips.Length; n++)
			{
				AnimationClip animationClip = members.get_Item(i).combater.BindChar.ActiveModel.AnimationComponent.AnimationClips[n];
				if (!(animationClip != null) || animationClip.events == null)
				{
					continue;
				}
				for (int num = 0; num < animationClip.events.Length; num++)
				{
					AnimationEvent animationEvent = animationClip.events[num];
					if (animationEvent == null || animationEvent.stringParameter.IsNullOrEmpty())
					{
						continue;
					}
					string[] array = animationEvent.stringParameter.Split('|');
					foreach (string text in array)
					{
						if (!text.IsNullOrEmpty())
						{
							string[] array2 = text.Split(':');
							if (array2.Length != 0 && array2[0] == "PlayEffect" && array2.Length == 5 && !array2[1].IsNullOrEmpty())
							{
								list.Add(array2[1]);
							}
						}
					}
				}
			}
		}
		MonoSingleton<EffectMgr>.Get().RelateEffectCreate = false;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(list.get_Item(num3), null);
			if (!(commonEffect != null))
			{
				continue;
			}
			if (MonoSingleton<EffectMgr>.Get().CacheEffect(commonEffect))
			{
				if (commonEffect.NeedLoadEffectAsset())
				{
					commonEffect.LoadEffectAsset();
				}
				commonEffect.Destroy();
			}
			if (commonEffect.enableEffect != null && !commonEffect.enableEffect.Path.IsNullOrEmpty())
			{
				CommonEffect commonEffect2 = MonoSingleton<EffectMgr>.Get().PlayEffect(commonEffect.enableEffect.Path, null);
				if (commonEffect2 != null && MonoSingleton<EffectMgr>.Get().CacheEffect(commonEffect2))
				{
					if (commonEffect2.NeedLoadEffectAsset())
					{
						commonEffect2.LoadEffectAsset();
					}
					commonEffect2.Destroy();
				}
			}
			if (commonEffect.disableEffect == null || commonEffect.disableEffect.Path.IsNullOrEmpty())
			{
				continue;
			}
			CommonEffect commonEffect3 = MonoSingleton<EffectMgr>.Get().PlayEffect(commonEffect.disableEffect.Path, null);
			if (commonEffect3 != null && MonoSingleton<EffectMgr>.Get().CacheEffect(commonEffect3))
			{
				if (commonEffect3.NeedLoadEffectAsset())
				{
					commonEffect3.LoadEffectAsset();
				}
				commonEffect3.Destroy();
			}
		}
		MonoSingleton<EffectMgr>.Get().RelateEffectCreate = true;
	}
}
