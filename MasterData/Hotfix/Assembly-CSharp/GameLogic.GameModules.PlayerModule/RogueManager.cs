using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class RogueManager : IDisposable
{
	public enum EnumPluginType
	{
		TongHong = 1,
		YiHong,
		ShengCun,
		ZhuZhan,
		Max
	}

	public enum EnumEffectType
	{
		AddBuffGroupToPlayer = 1,
		AddAssistCharacter,
		AddBuffGroupToPlayerBasedOnRogueMoney
	}

	public enum BagChangeType
	{
		PluginAdd = 1,
		PluginRemove,
		PluginGrow,
		PluginDown,
		SupplyAdd,
		SupplyRemove,
		SuitAdd,
		MoneyChange,
		SupplyDestory
	}

	public enum EnumBagChangeSource
	{
		Normal,
		ChoosePlugin,
		ChooseSupply
	}

	private ProtoData_Rogue_baseInfo _rogueBase;

	private ProtoData_Rogue_challengeStart__base _challengeBase;

	private ProtoData_Rogue_challengeStart__base _last_challengeBase;

	private ProtoData_Rogue_challengeStart__base _last_ChooseRoomBase;

	private ProtoData_Rogue_challengeStart__role[] _challengeRole;

	private Dictionary<int, List<GameData_RoguePluginSuit>> _dictPluginSuit = new Dictionary<int, List<GameData_RoguePluginSuit>>();

	private Action _battleEndAction;

	private ProtoData_Rogue_challengeStart__role[] ChallengeRole
	{
		get
		{
			return _challengeRole;
		}
		set
		{
			_challengeRole = value;
			if (_challengeBase == null || _challengeRole == null)
			{
				return;
			}
			GameData_Rogue rogueData = DataMisc.GetRogueData(_challengeBase.area, _challengeBase.difficulty);
			if (rogueData == null || rogueData.Special != 1)
			{
				return;
			}
			List<int> rogueTutorialLevelCharacter = DataMisc.GetRogueTutorialLevelCharacter(rogueData);
			for (int i = 0; i < _challengeRole.Length; i++)
			{
				if (_challengeRole[i] != null && i < rogueTutorialLevelCharacter.Count)
				{
					_challengeRole[i].id = rogueTutorialLevelCharacter.get_Item(i);
					GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(rogueTutorialLevelCharacter.get_Item(i));
					if (data != null)
					{
						_challengeRole[i].lvl = data.level;
					}
				}
			}
		}
	}

	private RogueManager()
	{
		_dictPluginSuit.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RoguePluginSuit> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) == null)
			{
				continue;
			}
			if (!_dictPluginSuit.ContainsKey(dataList.get_Item(i).Type))
			{
				_dictPluginSuit.Add(dataList.get_Item(i).Type, new List<GameData_RoguePluginSuit> { dataList.get_Item(i) });
				continue;
			}
			List<GameData_RoguePluginSuit> list = _dictPluginSuit.get_Item(dataList.get_Item(i).Type);
			int num = 0;
			for (int j = 0; j < list.Count && list.get_Item(j).Num <= dataList.get_Item(i).Num; j++)
			{
				num++;
			}
			list.Insert(num, dataList.get_Item(i));
		}
	}

	public void Dispose()
	{
	}

	public void InitRogue(Action<bool> in_callBack)
	{
		_rogueBase = null;
		_challengeBase = null;
		ChallengeRole = null;
		_last_challengeBase = null;
		_last_ChooseRoomBase = null;
		proto_Rogue_baseInfo(in_callBack);
	}

	public void SetRogueTeam()
	{
		_ = _rogueBase;
	}

	public void StartRogue()
	{
		_ = _rogueBase;
	}

	public void ResumeRogue()
	{
		_ = _rogueBase;
	}

	public ProtoData_Rogue_baseInfo GetRogueBase()
	{
		return _rogueBase;
	}

	public ProtoData_Rogue_challengeStart__base GetChallengeBase()
	{
		if (_challengeBase == null)
		{
			return null;
		}
		return _challengeBase;
	}

	public ProtoData_Rogue_challengeStart__base GetLastChallengeBase()
	{
		return _last_challengeBase;
	}

	public void SetLastChallengeBase(ProtoData_Rogue_challengeStart__base in_lastChallengeBase)
	{
		_last_challengeBase = _last_ChooseRoomBase;
		_last_ChooseRoomBase = in_lastChallengeBase;
	}

	public ProtoData_Rogue_challengeStart__role[] GetChallengeRole()
	{
		if (ChallengeRole == null)
		{
			return null;
		}
		return ChallengeRole;
	}

	public EnumRogueState GetRogueState()
	{
		if (_challengeBase != null)
		{
			return (EnumRogueState)_challengeBase.state;
		}
		return EnumRogueState.None;
	}

	public Team GetRogueTeam()
	{
		Team team = new Team();
		Buddy[] standings = new Buddy[0];
		if (ChallengeRole != null)
		{
			List<Buddy> list = new List<Buddy>();
			for (int i = 0; i < ChallengeRole.Length; i++)
			{
				ProtoData_Rogue_challengeStart__role protoData_Rogue_challengeStart__role = ChallengeRole[i];
				if (protoData_Rogue_challengeStart__role == null)
				{
					continue;
				}
				GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(protoData_Rogue_challengeStart__role.id);
				if (data != null)
				{
					GameData_Rogue rogueData = DataMisc.GetRogueData(_challengeBase.area, _challengeBase.difficulty);
					if (rogueData != null && rogueData.Special == 1)
					{
						Buddy buddy = new Buddy(data, null);
						buddy.Refresh(protoData_Rogue_challengeStart__role);
						list.Add(buddy);
					}
					else
					{
						Buddy buddy2 = new Buddy(data, null);
						buddy2.Refresh(protoData_Rogue_challengeStart__role);
						list.Add(buddy2);
					}
				}
			}
			standings = list.ToArray();
		}
		team.Init(1, "rogueTeam", standings, STeamCondition.Default);
		return team;
	}

	public Buddy[] GetRogueTeamMember(int area, int difficulty)
	{
		Buddy[] array = new Buddy[3];
		if (_rogueBase != null && _rogueBase.info != null && _rogueBase.info.team != null)
		{
			GameData_Rogue rogueData = DataMisc.GetRogueData(area, difficulty);
			if (rogueData != null && rogueData.Special == 1)
			{
				List<int> rogueTutorialLevelCharacter = DataMisc.GetRogueTutorialLevelCharacter(rogueData);
				for (int i = 0; i < rogueTutorialLevelCharacter.Count; i++)
				{
					if (i >= array.Length)
					{
						continue;
					}
					GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(rogueTutorialLevelCharacter.get_Item(i));
					if (data != null)
					{
						array[i] = new Buddy(data, Singleton<PlayerManager>.Get().Master);
						GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(rogueTutorialLevelCharacter.get_Item(i));
						if (data2 != null)
						{
							array[i].IsVirtual = true;
							array[i].Level = data2.level;
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < _rogueBase.info.team.Length; j++)
				{
					if (_rogueBase.info.team[j].area != area || _rogueBase.info.team[j].difficulty != difficulty)
					{
						continue;
					}
					int[] member = _rogueBase.info.team[j].member;
					for (int k = 0; k < member.Length; k++)
					{
						if (k < array.Length)
						{
							array[k] = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(member[k]);
						}
					}
				}
			}
		}
		return array;
	}

	private void SetRogueTeamMember(int area, int difficulty, List<int> team)
	{
		if (_rogueBase == null || _rogueBase.info == null || _rogueBase.info.team == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _rogueBase.info.team.Length; i++)
		{
			if (_rogueBase.info.team[i].area != area || _rogueBase.info.team[i].difficulty != difficulty)
			{
				continue;
			}
			if (team != null && team.Count > 0)
			{
				int[] array = new int[team.Count];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = team.get_Item(j);
				}
				_rogueBase.info.team[i].member = array;
			}
			else
			{
				_rogueBase.info.team[i].member = null;
			}
			flag = true;
		}
		if (flag)
		{
			return;
		}
		ProtoData_Rogue_baseInfo__infoTeam[] array2 = new ProtoData_Rogue_baseInfo__infoTeam[_rogueBase.info.team.Length + 1];
		for (int k = 0; k < array2.Length; k++)
		{
			if (k < _rogueBase.info.team.Length)
			{
				array2[k] = _rogueBase.info.team[k];
				continue;
			}
			array2[k] = new ProtoData_Rogue_baseInfo__infoTeam();
			array2[k].area = area;
			array2[k].difficulty = difficulty;
			array2[k].member = team.ToArray();
		}
		_rogueBase.info.team = array2;
	}

	public int GetPluginLevel(int in_pluginId)
	{
		int num = 0;
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.plugin != null)
		{
			GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(in_pluginId);
			if (data != null)
			{
				if (_challengeBase.bag.plugin.ArrayContains(data.ID))
				{
					num = Mathf.Max(num, data.State);
				}
				GameData_RogueEffect data2 = Singleton<DataHub>.Get().GetData<GameData_RogueEffect>(data.EffectId);
				if (data2 != null)
				{
					Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueEffect> dataList);
					for (int i = 0; i < dataList.Count; i++)
					{
						GameData_RogueEffect gameData_RogueEffect = dataList.get_Item(i);
						if (gameData_RogueEffect.ID == data2.ID || gameData_RogueEffect.IntParam[0] != data2.IntParam[0])
						{
							continue;
						}
						Singleton<DataHub>.Get().GetDataList(out List<GameData_RoguePlugin> dataList2);
						for (int j = 0; j < dataList2.Count; j++)
						{
							GameData_RoguePlugin gameData_RoguePlugin = dataList2.get_Item(j);
							if (gameData_RoguePlugin.EffectId == gameData_RogueEffect.ID && _challengeBase.bag.plugin.ArrayContains(gameData_RoguePlugin.ID))
							{
								num = Mathf.Max(num, gameData_RoguePlugin.State);
							}
						}
					}
				}
			}
		}
		return num;
	}

	public void GetRogueFightParam(out float out_hp, out float out_attack, out float out_defence)
	{
		out_hp = 1f;
		out_attack = 1f;
		out_defence = 1f;
		if (_challengeBase != null && _challengeBase.difficultyRate != null)
		{
			out_hp = (float)(_challengeBase.difficultyRate.rogueDifficulty * _challengeBase.difficultyRate.rogueTemplateDifficulty) * _challengeBase.difficultyRate.hp.ToFloat10000();
			out_attack = (float)(_challengeBase.difficultyRate.rogueDifficulty * _challengeBase.difficultyRate.rogueTemplateDifficulty) * _challengeBase.difficultyRate.attack.ToFloat10000();
			out_defence = (float)(_challengeBase.difficultyRate.rogueDifficulty * _challengeBase.difficultyRate.rogueTemplateDifficulty) * _challengeBase.difficultyRate.defend.ToFloat10000();
		}
	}

	public GameData_Rogue GetGameData_Rogue()
	{
		if (_challengeBase != null)
		{
			return DataMisc.GetRogueData(_challengeBase.area, _challengeBase.difficulty);
		}
		return null;
	}

	public List<long> GetTeamHp()
	{
		List<long> list = new List<long>();
		if (_challengeBase == null || _challengeBase.hpList == null)
		{
			return list;
		}
		for (int i = 0; i < _challengeBase.hpList.Length; i++)
		{
			if (_challengeBase.hpList[i] >= 0)
			{
				list.Add(_challengeBase.hpList[i]);
			}
		}
		return list;
	}

	public long GetMaxHp(int in_index)
	{
		if (_challengeBase != null && _challengeBase.hpMaxList != null && 0 <= in_index && in_index < _challengeBase.hpMaxList.Length)
		{
			return _challengeBase.hpMaxList[in_index];
		}
		return -1L;
	}

	public List<int> GetRogueCombatBuffGroup(string in_characterAlias)
	{
		List<int> list = new List<int>();
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.effect != null)
		{
			for (int i = 0; i < _challengeBase.bag.effect.Length; i++)
			{
				int id = _challengeBase.bag.effect[i];
				GameData_RogueEffect data = Singleton<DataHub>.Get().GetData<GameData_RogueEffect>(id);
				if (data == null || data.Type != 1)
				{
					continue;
				}
				if (!data.StringParam[0].IsNullOrEmpty())
				{
					if (!in_characterAlias.IsNullOrEmpty() && data.StringParam[0].LineSpliteContain_or(in_characterAlias, '|'))
					{
						list.Add(data.IntParam[0]);
					}
				}
				else
				{
					list.Add(data.IntParam[0]);
				}
			}
		}
		return list;
	}

	public Vector2Int GetRogueCombatBuffGroupBasedOnRogueMoney(string in_characterAlias)
	{
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.effect != null)
		{
			int num = Mathf.FloorToInt(_challengeBase.bag.money / 100);
			if (num > 0)
			{
				for (int i = 0; i < _challengeBase.bag.effect.Length; i++)
				{
					int id = _challengeBase.bag.effect[i];
					GameData_RogueEffect data = Singleton<DataHub>.Get().GetData<GameData_RogueEffect>(id);
					if (data != null && data.Type == 3)
					{
						if (data.StringParam[0].IsNullOrEmpty())
						{
							return new Vector2Int(data.IntParam[0], num);
						}
						if (!in_characterAlias.IsNullOrEmpty() && data.StringParam[0].LineSpliteContain_or(in_characterAlias, '|'))
						{
							return new Vector2Int(data.IntParam[0], num);
						}
					}
				}
			}
		}
		return Vector2Int.zero;
	}

	public int GetBattleAssistCharacterId()
	{
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.effect != null)
		{
			for (int i = 0; i < _challengeBase.bag.effect.Length; i++)
			{
				int id = _challengeBase.bag.effect[i];
				GameData_RogueEffect data = Singleton<DataHub>.Get().GetData<GameData_RogueEffect>(id);
				if (data != null && data.Type == 2)
				{
					return data.IntParam[0];
				}
			}
		}
		return 0;
	}

	public float GetRoguePriceDiscount()
	{
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.processKV != null && _challengeBase.bag.processKV.Length > 17)
		{
			return (float)(100 + _challengeBase.bag.processKV[17]) / 100f;
		}
		return 1f;
	}

	public bool CheckRogueDiffClear(int area, int difficult)
	{
		if (_rogueBase == null || _rogueBase.info == null || _rogueBase.info.history == null)
		{
			return false;
		}
		ProtoData_Rogue_baseInfo__history[] history = _rogueBase.info.history;
		for (int i = 0; i < history.Length; i++)
		{
			if (history[i].area == area && history[i].difficulty == difficult && history[i].reward == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckRogueDiffUnlock(GameData_Rogue data)
	{
		if (_rogueBase == null || _rogueBase.info == null)
		{
			return false;
		}
		bool flag = false;
		ProtoData_Rogue_baseInfo__history[] history = _rogueBase.info.history;
		if (data != null)
		{
			flag = Singleton<PlayerManager>.Get().Master.Level >= data.unlockLevel;
			if (!string.IsNullOrEmpty(data.preCondition))
			{
				string[] array = data.preCondition.Split('|');
				if (array.Length >= 2)
				{
					int.TryParse(array[0], out var result);
					int.TryParse(array[1], out var result2);
					if (result > 0 && result2 >= 0)
					{
						if (history != null && history.Length != 0)
						{
							bool flag2 = false;
							for (int i = 0; i < history.Length; i++)
							{
								if (history[i].area == result && history[i].difficulty == result2 && history[i].reward == 1)
								{
									flag2 = true;
									break;
								}
							}
							flag &= flag2;
						}
						else
						{
							flag = false;
						}
					}
				}
			}
		}
		return flag;
	}

	public int GetPluginSuitLevel(int type)
	{
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.suitList != null)
		{
			for (int i = 0; i < _challengeBase.bag.suitList.Length; i++)
			{
				int id = _challengeBase.bag.suitList[i];
				GameData_RoguePluginSuit data = Singleton<DataHub>.Get().GetData<GameData_RoguePluginSuit>(id);
				if (data != null && type == data.Type)
				{
					return data.Level;
				}
			}
		}
		return 0;
	}

	public int GetPluginNum(int type)
	{
		int[] processKV = _challengeBase.bag.processKV;
		int num = 0;
		for (int i = 0; i < _challengeBase.bag.plugin.Length; i++)
		{
			int id = _challengeBase.bag.plugin[i];
			GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(id);
			if (data.Type == type)
			{
				num++;
				if (data.Quality == 3 && processKV.Length > 10)
				{
					num += processKV[10];
				}
			}
		}
		return num;
	}

	public int GetPluginSuitActivateNumDelta(int type)
	{
		int[] processKV = _challengeBase.bag.processKV;
		int num = type + 5;
		int result = 0;
		if (processKV.Length > num)
		{
			result = processKV[num];
		}
		return result;
	}

	private bool CheckNeedDisplayBagChange(ProtoData_Rogue_challengeStart__base new_baseInfo, Action finishAction, EnumBagChangeSource source = EnumBagChangeSource.Normal)
	{
		if (new_baseInfo.tempBagChange == null)
		{
			return false;
		}
		List<ProtoData_Rogue_BagChangeInfo> list = new List<ProtoData_Rogue_BagChangeInfo>();
		ProtoData_Rogue_BagChangeInfo protoData_Rogue_BagChangeInfo = null;
		ProtoData_Rogue_BagChangeInfo protoData_Rogue_BagChangeInfo2 = null;
		bool isRemoveDestory = false;
		for (int i = 0; i < new_baseInfo.tempBagChange.Length; i++)
		{
			ProtoData_Rogue_BagChangeInfo protoData_Rogue_BagChangeInfo3 = new_baseInfo.tempBagChange[i];
			if (protoData_Rogue_BagChangeInfo3.type == 9)
			{
				isRemoveDestory = true;
			}
			if (!CheckBagChangeTypeDisplay(protoData_Rogue_BagChangeInfo3, source, isRemoveDestory))
			{
				continue;
			}
			if (protoData_Rogue_BagChangeInfo3.type == 7)
			{
				protoData_Rogue_BagChangeInfo = protoData_Rogue_BagChangeInfo3;
			}
			else if (protoData_Rogue_BagChangeInfo3.type == 8)
			{
				if (protoData_Rogue_BagChangeInfo2 == null)
				{
					protoData_Rogue_BagChangeInfo2 = protoData_Rogue_BagChangeInfo3;
				}
				else
				{
					protoData_Rogue_BagChangeInfo2.ID += protoData_Rogue_BagChangeInfo3.ID;
				}
			}
			else
			{
				list.Add(protoData_Rogue_BagChangeInfo3);
			}
		}
		if (protoData_Rogue_BagChangeInfo2 != null)
		{
			list.Add(protoData_Rogue_BagChangeInfo2);
		}
		if (protoData_Rogue_BagChangeInfo != null)
		{
			list.Add(protoData_Rogue_BagChangeInfo);
		}
		if (list.Count > 0)
		{
			DisplayBagChange(list, finishAction);
			return true;
		}
		return false;
	}

	private void DisplayBagChange(List<ProtoData_Rogue_BagChangeInfo> bagChangeInfos, Action finishAction)
	{
		if (bagChangeInfos == null || bagChangeInfos.Count <= 0)
		{
			finishAction?.Invoke();
			return;
		}
		ProtoData_Rogue_BagChangeInfo protoData_Rogue_BagChangeInfo = bagChangeInfos.get_Item(0);
		bagChangeInfos.Remove(protoData_Rogue_BagChangeInfo);
		if (protoData_Rogue_BagChangeInfo.type == 8)
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>
			{
				new ProtoData_Item(703, protoData_Rogue_BagChangeInfo.ID)
			}, null, null, () =>
			{
				DisplayBagChange(bagChangeInfos, finishAction);
			}, isMerge: true, inDungeon: true);
		}
		else if (protoData_Rogue_BagChangeInfo.type == 7)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RogueSuitActive });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEvent_SuitChanged>()?.Invoke(protoData_Rogue_BagChangeInfo.ID, () =>
			{
				DisplayBagChange(bagChangeInfos, finishAction);
			});
		}
		else if (protoData_Rogue_BagChangeInfo.type == 3 || protoData_Rogue_BagChangeInfo.type == 4)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RoguePluginUp });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEvent_PluginUpgrade>()?.Invoke(protoData_Rogue_BagChangeInfo.type, protoData_Rogue_BagChangeInfo.ID, () =>
			{
				DisplayBagChange(bagChangeInfos, finishAction);
			});
		}
		else if (protoData_Rogue_BagChangeInfo.type == 1 || protoData_Rogue_BagChangeInfo.type == 2 || protoData_Rogue_BagChangeInfo.type == 5 || protoData_Rogue_BagChangeInfo.type == 6 || protoData_Rogue_BagChangeInfo.type == 9)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RoguePluginGet });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RoguePluginGet_RefreshPlugin>()?.Invoke(protoData_Rogue_BagChangeInfo.type, protoData_Rogue_BagChangeInfo.ID, () =>
			{
				DisplayBagChange(bagChangeInfos, finishAction);
			});
		}
		else
		{
			DisplayBagChange(bagChangeInfos, finishAction);
		}
	}

	private bool CheckBagChangeTypeDisplay(ProtoData_Rogue_BagChangeInfo data, EnumBagChangeSource source, bool isRemoveDestory)
	{
		if (data.type == 8 && data.ID <= 0)
		{
			return false;
		}
		switch (source)
		{
		case EnumBagChangeSource.ChoosePlugin:
			if (isRemoveDestory && (data.type == 1 || data.type == 9))
			{
				return true;
			}
			if (data.type == 3 || data.type == 7)
			{
				return true;
			}
			return false;
		case EnumBagChangeSource.ChooseSupply:
			if (data.type == 5)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public bool CheckRogueTeamMemberAllDead()
	{
		DCombatTeam combatTeamByID = Singleton<DCombatManager>.Get().GetCombatTeamByID(Singleton<PlayerManager>.Get().Master.UserID);
		if (combatTeamByID != null && combatTeamByID.Members != null)
		{
			bool result = true;
			for (int i = 0; i < combatTeamByID.Members.Count; i++)
			{
				Member member = combatTeamByID.Members.get_Item(i);
				if (member != null && member.combater != null && member.combater.Hp > 0)
				{
					result = false;
				}
			}
			return result;
		}
		return false;
	}

	public ProtoData_Rogue_challengeStart__supplyInfo GetSupplyInfo(int id)
	{
		if (_challengeBase != null && _challengeBase.bag != null && _challengeBase.bag.supplyInfos != null)
		{
			for (int i = 0; i < _challengeBase.bag.supplyInfos.Length; i++)
			{
				if (_challengeBase.bag.supplyInfos[i].ID == id)
				{
					return _challengeBase.bag.supplyInfos[i];
				}
			}
		}
		return null;
	}

	public void DoBattleEndAction()
	{
		_battleEndAction?.Invoke();
		_battleEndAction = null;
	}

	private void proto_Rogue_baseInfo(Action<bool> in_callBack)
	{
		string url = Proto_Rogue_baseInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_baseInfo proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				_rogueBase = proto.DATA;
				in_callBack?.Invoke(obj: true);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				in_callBack?.Invoke(obj: false);
			}
		});
	}

	public void proto_Rogue_ChoosePlugin(int index, Action finishAction)
	{
		string url = Proto_Rogue_choosePlugin.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_choosePlugin proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				if (!CheckNeedDisplayBagChange(_challengeBase, finishAction, EnumBagChangeSource.ChoosePlugin))
				{
					finishAction?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, index);
	}

	public void proto_Rogue_ChooseSupply(int index, Action finishAction)
	{
		string url = Proto_Rogue_chooseSupply.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_chooseSupply proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				if (!CheckNeedDisplayBagChange(_challengeBase, finishAction, EnumBagChangeSource.ChooseSupply))
				{
					finishAction?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, index);
	}

	public void proto_Rogue_SetTeam(int area, int difficult, List<int> team, Action finishAction)
	{
		string url = Proto_Rogue_setTeam.GetUrl(area, difficult);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_setTeam proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				SetRogueTeamMember(area, difficult, team);
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, team);
	}

	public void proto_Rogue_SettleReward(Action<ProtoData_Rogue_challengeReward> finishAction)
	{
		string url = Proto_Rogue_challengeReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_challengeReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.firstReward);
				finishAction?.Invoke(proto.DATA);
				proto_Rogue_baseInfo((bool issuccess) =>
				{
					Singleton<RedManager>.Get().UpdateRogueBonusRewardRed();
					Singleton<RedManager>.Get().UpdateRogueTalentRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_Rogue_BonusRewardRed>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Rogue_TalentActiveRed>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
				});
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_EndRogue(Action finishAction)
	{
		string url = Proto_Rogue_challengeAbort.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_challengeAbort proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_ResumeRogue(Action finishAction)
	{
		string url = Proto_Rogue_challengeResume.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_challengeResume proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_last_challengeBase = null;
				_last_ChooseRoomBase = null;
				_challengeBase = proto.DATA.data;
				ChallengeRole = proto.DATA.roleData;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_ChallengeStart(int area, int difficult, Action finishAction)
	{
		GameData_Rogue rogueData = DataMisc.GetRogueData(area, difficult);
		if (rogueData != null && rogueData.Special == 1)
		{
			List<int> rogueTutorialLevelCharacter = DataMisc.GetRogueTutorialLevelCharacter(rogueData);
			proto_Rogue_SetTeam(area, difficult, rogueTutorialLevelCharacter, () =>
			{
				string url2 = Proto_Rogue_challengeStart.GetUrl(area, difficult);
				Singleton<GameOnlineManager>.Get().ApiRequest(url2, (Proto_Rogue_challengeStart proto, string errorOrText) =>
				{
					if (proto != null && proto.RESULT == 1 && proto.DATA != null)
					{
						_last_challengeBase = null;
						_last_ChooseRoomBase = null;
						_challengeBase = proto.DATA.data;
						ChallengeRole = proto.DATA.roleData;
						finishAction?.Invoke();
					}
					else
					{
						Debug.LogError("Response error: " + errorOrText);
					}
				});
			});
			return;
		}
		string url = Proto_Rogue_challengeStart.GetUrl(area, difficult);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_challengeStart proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_last_challengeBase = null;
				_last_ChooseRoomBase = null;
				_challengeBase = proto.DATA.data;
				ChallengeRole = proto.DATA.roleData;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_ChooseRoom(int index, Action finishAction)
	{
		string url = Proto_Rogue_chooseRoom.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_chooseRoom proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, index);
	}

	public void RP_EnterRogueBattle(int dungeon_id)
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(dungeon_id, EnumDungeonType.Rogue);
		}
	}

	public void Proto_Rogue_battleFinish(int in_win, int in_time, long in_hp1, long in_hp2, long in_hp3, long in_hpMax1, long in_hpMax2, long in_hpMax3, Action<ProtoData_Rogue_challengeStart__base> finishAciotn)
	{
		string url = HttpProto.Proto_Rogue_battleFinish.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_battleFinish proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				SSReport.DungeonEnd(proto.DATA);
				_challengeBase = proto.DATA.data;
				if (in_win == 0)
				{
					_challengeBase.extra_output = null;
				}
				finishAciotn?.Invoke(_challengeBase);
				_battleEndAction = () =>
				{
					CheckNeedDisplayBagChange(_challengeBase, null);
				};
				if (in_win == 1 && MonoSingleton<DungeonSwitchMgr>.Valid())
				{
					DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
					if (dungeonContext != null && dungeonContext.DungeonGameData != null && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonContext.DungeonGameData.ID))
					{
						Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonContext.DungeonGameData.ID, 2, 0, 0, null);
					}
				}
			}
			else
			{
				Debug.LogError("rogue finish fail");
			}
		}, in_win, in_time, in_hp1, in_hp2, in_hp3, in_hpMax1, in_hpMax2, in_hpMax3);
	}

	public void proto_Rogue_ShopClose(Action finishAction)
	{
		string url = Proto_Rogue_shopClose.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_shopClose proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_ShopRefresh(Action finishAction)
	{
		string url = Proto_Rogue_shopRefresh.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_shopRefresh proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_ShopBuy(int shopIndex, Action finishAction)
	{
		string url = Proto_Rogue_shopBuy.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_shopBuy proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				if (!CheckNeedDisplayBagChange(_challengeBase, finishAction))
				{
					finishAction?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, shopIndex);
	}

	public void proto_Rogue_ChooseEvent(int eventIndex, Action finishAction)
	{
		string url = Proto_Rogue_chooseEvent.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_chooseEvent proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				if (!CheckNeedDisplayBagChange(_challengeBase, finishAction))
				{
					finishAction?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, eventIndex);
	}

	public void proto_Rogue_ChooseTreasure(bool isOpen, Action finishAction)
	{
		string url = Proto_Rogue_chooseTreasure.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_chooseTreasure proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				if (isOpen)
				{
					MasterPlayer master = Singleton<PlayerManager>.Get().Master;
					master.PackageSubSystem.UpdateData_numIncrease(_challengeBase.treasure_output);
					master.PackageSubSystem.UpdateData_numIncrease(_challengeBase.treasure_output_extra);
					for (int i = 0; i < _challengeBase.treasure_output.Length; i++)
					{
						if (_challengeBase.treasure_output[i].cItemId == GlobalConfig.ITEM_CSV_ID_EXP)
						{
							master.UpdatePlayerExp(master.Exp, _challengeBase.treasure_output[i].itemNum);
						}
					}
				}
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, (!isOpen) ? (-1) : 0);
	}

	public void proto_Rogue_marvaleRefresh(Action finishAction)
	{
		string url = Proto_Rogue_marvaleRefresh.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_marvaleRefresh proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void proto_Rogue_scoreReward(int[] ids, List<int> ranks, Action finishAction)
	{
		string url = Proto_Rogue_scoreReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_scoreReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
				List<int> list = new List<int>(_rogueBase.scoreInfo.reward);
				list.AddRange(ranks);
				_rogueBase.scoreInfo.reward = list.ToArray();
				finishAction?.Invoke();
				Singleton<RedManager>.Get().UpdateRogueBonusRewardRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Rogue_BonusRewardRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, ids);
	}

	public void Proto_Rogue_rebron(int id, Action<ProtoData_Rogue_challengeStart__base> finishAction)
	{
		string url = HttpProto.Proto_Rogue_rebron.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_rebron proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_challengeBase = proto.DATA.data;
				finishAction?.Invoke(_challengeBase);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id);
	}

	public void Proto_Rogue_setTalent(List<int> ids, Action<bool> action)
	{
		string url = HttpProto.Proto_Rogue_setTalent.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Rogue_setTalent proto, string errorOrText) =>
		{
			if (proto.RESULT == 1)
			{
				proto_Rogue_baseInfo((bool success) =>
				{
					action?.Invoke(success);
					if (_rogueBase != null && _rogueBase.info != null && _rogueBase.info.talents != null)
					{
						SSReport.RogueTalentActive(ids, _rogueBase.info.talents.Length);
					}
				});
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				action?.Invoke(obj: false);
			}
		}, ids);
	}
}
