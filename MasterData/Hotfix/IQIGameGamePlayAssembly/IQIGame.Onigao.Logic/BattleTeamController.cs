using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattleTeamController : TController
{
	public class BattleTeamInfo
	{
		public uint teamGuid;

		public int stageDepth;

		public BattleTeamPOD teamPod;

		public bool complete;

		public uint baseGuid;

		public static BattleTeamInfo Create(uint baseGuid, BattleTeamPOD pod, int depth)
		{
			if (depth > 8)
			{
				LogGame.LogError("战斗转阶段队伍不允许嵌套超过8层");
			}
			uint num = GenGuid(baseGuid, depth);
			return new BattleTeamInfo
			{
				teamGuid = num,
				baseGuid = baseGuid,
				stageDepth = depth,
				teamPod = pod,
				complete = false
			};
		}

		public static uint GenGuid(uint baseGuid, int depth)
		{
			return (baseGuid << 3) | (uint)depth;
		}
	}

	private BattlePlayController _playCtrl;

	private Dictionary<int, BattleTeam> _teams = new Dictionary<int, BattleTeam>();

	public Dictionary<uint, BattleTeamInfo> allTeam = new Dictionary<uint, BattleTeamInfo>();

	public Queue<BattleTeamInfo> monsterQueue = new Queue<BattleTeamInfo>();

	public List<int> allMonsterTeam = new List<int>();

	private BattleTeamInfo _curTeamInfo;

	private uint _genTeamGuid;

	private int _curStageDepth;

	public Dictionary<int, BattleTeam> teams => _teams;

	public void Initialize(BattlePlayController playCtrl)
	{
		_playCtrl = playCtrl;
	}

	public void Enable(CreateBattlePOD rResp)
	{
		AddHeroTeam(rResp.redTeams.get_Item(0));
		if (rResp.blueTeams.Count <= 0)
		{
			LogicLog.LogError("至少要有一个怪物队伍");
			return;
		}
		_genTeamGuid = 0u;
		_curStageDepth = 0;
		for (int i = 0; i < rResp.blueTeams.Count; i++)
		{
			BattleTeamInfo battleTeamInfo = BattleTeamInfo.Create(_genTeamGuid++, rResp.blueTeams.get_Item(i), _curStageDepth);
			monsterQueue.Enqueue(battleTeamInfo);
			allTeam.Add(battleTeamInfo.teamGuid, battleTeamInfo);
			allMonsterTeam.Add(rResp.blueTeams.get_Item(i).monsterTeamID);
		}
		BattleTeamInfo battleTeamInfo2 = default;
		if (monsterQueue.TryDequeue(ref battleTeamInfo2))
		{
			_curTeamInfo = battleTeamInfo2;
			AddMonsterTeam(battleTeamInfo2.teamPod);
		}
	}

	public bool NextMonsterWave()
	{
		_curStageDepth = 0;
		BattleTeamInfo teamInfo = default;
		if (monsterQueue.TryDequeue(ref teamInfo))
		{
			_playCtrl.battle.NotifyPendingUpdates();
			ChangeMonsterTeam(teamInfo);
			_playCtrl.battle.NotifyNextWave(teams.get_Item(1));
			return true;
		}
		return false;
	}

	public bool NextMonsterStage()
	{
		_playCtrl.condCtrl.ClearMonsterStageCond();
		BattleTeam battleTeam = _playCtrl.teamCtrl.teams.get_Item(1);
		CfgMonsterTeam cfgMonsterTeam = TableCenter.monsterTeam.Get(battleTeam.cid);
		CfgBattleTransition cfgBattleTransition = TableCenter.battleTransition.Get(cfgMonsterTeam.BattleTransition);
		int nextMonsterTeam = cfgBattleTransition.NextMonsterTeam;
		if (nextMonsterTeam > 0)
		{
			_curStageDepth++;
			BattleTeamPOD pod = UnitFactory.CreateMonsterTeamPOD(nextMonsterTeam);
			BattleTeamInfo battleTeamInfo = BattleTeamInfo.Create(_curTeamInfo.baseGuid, pod, _curStageDepth);
			allTeam.Add(battleTeamInfo.teamGuid, battleTeamInfo);
			_playCtrl.battle.NotifyPendingUpdates();
			ChangeMonsterTeam(battleTeamInfo);
			if (cfgBattleTransition.ReBornPoint)
			{
				BattleTeam battleTeam2 = teams.get_Item(0);
				for (int i = 0; i < battleTeam2.units.Count; i++)
				{
					Unit unit = battleTeam2.units.get_Item(i);
					if (!unit.IsDead(waitDead: true) && unit.summoner == null && !unit.IsTotem() && unit.unitPOD != null)
					{
						unit.SetPosWithoutCheck(unit.bornPos, unit.bornForward);
					}
				}
			}
			_playCtrl.battle.NotifyNextStage(teams.get_Item(1), cfgMonsterTeam.BattleTransition, cfgBattleTransition.ReBornPoint);
			return true;
		}
		return false;
	}

	private void ChangeMonsterTeam(BattleTeamInfo teamInfo)
	{
		if (_curTeamInfo != null)
		{
			_curTeamInfo.complete = true;
		}
		_curTeamInfo = teamInfo;
		if (_teams.TryGetValue(1, out var value))
		{
			for (int num = value.units.Count - 1; num >= 0; num--)
			{
				Unit unit = value.units.get_Item(num);
				_playCtrl.unitCtrl.RemoveUnit(unit, notify: false);
			}
			value.units.Clear();
		}
		AddMonsterTeam(teamInfo.teamPod);
		_playCtrl.queueCtrl.RefreshQueue();
		_playCtrl.startRound = _playCtrl.realRound;
	}

	protected override void OnDispose()
	{
		teams.Clear();
	}

	private void AddHeroTeam(BattleTeamPOD rHeroBattleTeam)
	{
		int num = 0;
		BattleTeam battleTeam = new BattleTeam().Initialize(rHeroBattleTeam.teamIndex, rHeroBattleTeam.monsterTeamID);
		_teams.set_Item(num, battleTeam);
		for (int i = 0; i < rHeroBattleTeam.units.Count; i++)
		{
			BattleUnitPOD battleUnitPOD = rHeroBattleTeam.units.get_Item(i);
			Unit unit = UnitFactory.CreateBattleUnit(_playCtrl.battle, num, battleUnitPOD, bDefaultAI: false, _playCtrl.battleType == BattleType.WorldBoss);
			unit.statistics.isMvp = battleUnitPOD.leader;
			_playCtrl.unitCtrl.AddUnit(unit);
		}
		battleTeam.subtitute = rHeroBattleTeam.substitute;
	}

	private void AddMonsterTeam(BattleTeamPOD monsterBattleTeam)
	{
		try
		{
			int key = 1;
			_teams.set_Item(key, new BattleTeam().Initialize(monsterBattleTeam.teamIndex, monsterBattleTeam.monsterTeamID));
			Battle battle = _playCtrl.battle;
			for (int i = 0; i < monsterBattleTeam.units.Count; i++)
			{
				BattleUnitPOD battleUnitPOD = monsterBattleTeam.units.get_Item(i);
				if (battleUnitPOD != null)
				{
					Unit unit = UnitFactory.CreateBattleUnit(battle, monsterBattleTeam.teamIndex, battleUnitPOD, bDefaultAI: true, _playCtrl.battleType == BattleType.WorldBoss);
					_playCtrl.unitCtrl.AddUnit(unit);
				}
			}
			if (monsterBattleTeam.monsterTeamID > 0)
			{
				CfgMonsterTeam cfgMonsterTeam = TableCenter.monsterTeam.Get(monsterBattleTeam.monsterTeamID);
				_playCtrl.SetStageTransition(cfgMonsterTeam.BattleTransition);
			}
		}
		catch
		{
			LogicLog.LogError($"创建敌方队伍失败，队伍ID：[{monsterBattleTeam.monsterTeamID}]，需要检查怪物坐标下标是否满足对应战斗场景的怪物数量");
			throw;
		}
	}

	public (int, int) GetBossStatistics()
	{
		int num = 0;
		int num2 = 0;
		_teams.TryGetValue(1, out var value);
		foreach (BattleTeamInfo value2 in allTeam.Values)
		{
			if (value2?.teamPod != null && value2.stageDepth == 0)
			{
				(int, int) bossStatisticsRecursive = GetBossStatisticsRecursive(value2, value);
				num += bossStatisticsRecursive.Item1;
				num2 += bossStatisticsRecursive.Item2;
			}
		}
		return (num, num2);
	}

	private (int totalHp, int lastHp) GetBossStatisticsRecursive(BattleTeamInfo teamInfo, BattleTeam currentTeam)
	{
		BattleTeamPOD battleTeamPOD = teamInfo?.teamPod;
		if (battleTeamPOD == null)
		{
			return (totalHp: 0, lastHp: 0);
		}
		int num = 0;
		int num2 = 0;
		int num3 = 2;
		for (int i = 0; i < battleTeamPOD.units.Count; i++)
		{
			BattleUnitPOD battleUnitPOD = battleTeamPOD.units.get_Item(i);
			if (battleUnitPOD == null || battleUnitPOD.unitType != 1 || battleUnitPOD.attrs == null || battleUnitPOD.attrs.Length <= num3)
			{
				continue;
			}
			CfgMonster cfgMonster = TableCenter.monster.Get(battleUnitPOD.configID);
			if (cfgMonster == null || !cfgMonster.IsBoss)
			{
				continue;
			}
			int num4 = Math.Max(0, battleUnitPOD.attrs[num3]);
			num += num4;
			if (teamInfo != null && teamInfo.complete)
			{
				continue;
			}
			if (teamInfo != _curTeamInfo)
			{
				num2 += num4;
			}
			else
			{
				if (currentTeam == null)
				{
					continue;
				}
				for (int j = 0; j < currentTeam.units.Count; j++)
				{
					Unit unit = currentTeam.units.get_Item(j);
					if (unit != null && unit.unitPOD == battleUnitPOD)
					{
						AttributeComponent component = unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
						if (component != null)
						{
							num2 += Math.Max(0, component.Get(EAttributeType.Hp).ToInt());
						}
						break;
					}
				}
			}
		}
		CfgMonsterTeam cfgMonsterTeam = TableCenter.monsterTeam.Get(battleTeamPOD.monsterTeamID);
		if (cfgMonsterTeam == null || cfgMonsterTeam.BattleTransition <= 0)
		{
			return (totalHp: num, lastHp: num2);
		}
		CfgBattleTransition cfgBattleTransition = TableCenter.battleTransition.Get(cfgMonsterTeam.BattleTransition);
		if (cfgBattleTransition == null || cfgBattleTransition.NextMonsterTeam <= 0)
		{
			return (totalHp: num, lastHp: num2);
		}
		int nextMonsterTeam = cfgBattleTransition.NextMonsterTeam;
		int num5 = teamInfo.stageDepth + 1;
		if (num5 >= 8)
		{
			LogicLog.LogError($"怪物队伍转阶段深度超出范围，MonsterTeamID：{nextMonsterTeam}，StageDepth：{num5}");
			return (totalHp: num, lastHp: num2);
		}
		uint key = BattleTeamInfo.GenGuid(teamInfo.baseGuid, num5);
		if (!allTeam.TryGetValue(key, out var value))
		{
			BattleTeamPOD pod = UnitFactory.CreateMonsterTeamPOD(nextMonsterTeam);
			value = BattleTeamInfo.Create(teamInfo.baseGuid, pod, num5);
		}
		(int, int) bossStatisticsRecursive = GetBossStatisticsRecursive(value, currentTeam);
		num += bossStatisticsRecursive.Item1;
		num2 += bossStatisticsRecursive.Item2;
		return (totalHp: num, lastHp: num2);
	}

	public void OnUnitRemoved(Unit unit)
	{
		if (teams.TryGetValue(unit.teamIndex, out var value))
		{
			value.units.Remove(unit);
		}
	}
}
