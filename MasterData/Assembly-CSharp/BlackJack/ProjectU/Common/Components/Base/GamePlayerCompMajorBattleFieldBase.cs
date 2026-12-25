using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompMajorBattleFieldBase : GamePlayerCompBase, IGamePlayerCompMajorBattleFieldBase, IGamePlayerComp, IGamePlayerMajorBattleFieldBase, ICustomizedProviderForBattle
{
	protected IMajorBattleFieldDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	private IGamePlayerCompCharacterBase _0024Hnb;

	private IGamePlayerCompEventPipeBase _0024inb;

	private readonly Dictionary<int, MajorBattleFieldMap> _0024Inb = new Dictionary<int, MajorBattleFieldMap>();

	public override string GetName()
	{
		return "MajorBattleField";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024zRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024Hnb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		_0024inb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (m_compBattleBase != null)
		{
			m_compBattleBase._0024Kld(this);
		}
		if (m_dcBase == null || m_compOperationalActivityBase == null || m_compBattleBase == null || m_compEquipSeparatorBase == null || _0024Hnb == null || _0024inb == null)
		{
			return false;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MajorBattleField)
			{
				List<ConfigDataMajorBattleFieldEntryInfo> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEntryInfo()
					select keyValuePair.Value into configDataMajorBattleFieldEntryInfo
					where configDataMajorBattleFieldEntryInfo.OperationalActivityId == p1._0024eke()
					select configDataMajorBattleFieldEntryInfo).ToList();
				if (list.Count != 0)
				{
					foreach (ConfigDataMajorBattleFieldEntryInfo item in list)
					{
						m_dcBase._0024XCE(item.ID);
						_0024ZZB(item.ID);
					}
				}
			}
		};
		return true;
	}

	public override void _0024Bxd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
			{
				if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MajorBattleField)
				{
					List<ConfigDataMajorBattleFieldEntryInfo> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEntryInfo()
						select keyValuePair.Value into configDataMajorBattleFieldEntryInfo
						where configDataMajorBattleFieldEntryInfo.OperationalActivityId == p1._0024eke()
						select configDataMajorBattleFieldEntryInfo).ToList();
					if (list.Count != 0)
					{
						foreach (ConfigDataMajorBattleFieldEntryInfo item in list)
						{
							m_dcBase._0024XCE(item.ID);
							_0024ZZB(item.ID);
						}
					}
				}
			};
		}
		foreach (int item2 in _0024Inb.Keys.ToList())
		{
			_0024ZZB(item2);
		}
		base._0024Bxd();
	}

	protected GamePlayerCompMajorBattleFieldBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public MajorBattleFieldEntryInfo _0024ODe(int p1)
	{
		return m_dcBase._0024VCE(p1);
	}

	public MajorBattleFieldRunInfo _0024pDe(int p1)
	{
		return _0024ODe(p1)?.CurrentRun;
	}

	public MajorBattleFieldTeamInfo _0024PDe(int p1, int p2)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null || !majorBattleFieldRunInfo.Teams.TryGetValue(p2, out var value))
		{
			return null;
		}
		return value;
	}

	public MajorBattleFieldGridInfo _0024qDe(int p1, int p2)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null || !majorBattleFieldRunInfo.Grids.TryGetValue(p2, out var value))
		{
			return null;
		}
		return value;
	}

	public long _0024Qie(int p1, int p2)
	{
		MajorBattleFieldRunInfo run = _0024pDe(p1);
		if (run == null || !run.Grids.TryGetValue(p2, out var value))
		{
			return 0L;
		}
		return (from p3 in value.StaticEffectIds
			select ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(p3) into configDataMajorBattleFieldGridEffectInfo
			where configDataMajorBattleFieldGridEffectInfo.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_BattleTurnSupplyCostDelta && configDataMajorBattleFieldGridEffectInfo.Conditions.All((MajorBattleFieldEventConditionItem p3) => _0024bac(run, p3, p2))
			select configDataMajorBattleFieldGridEffectInfo).Sum((Func<ConfigDataMajorBattleFieldGridEffectInfo, long>)((ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo) => configDataMajorBattleFieldGridEffectInfo.P1));
	}

	protected int _0024nZB(int p1, int p2, int p3)
	{
		long num = (from configDataMajorBattleFieldCommanderEffectInfo in _0024aac(p1, p2)
			where configDataMajorBattleFieldCommanderEffectInfo.Type == MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_BattleTurnSupplyCostDelta
			select configDataMajorBattleFieldCommanderEffectInfo).Sum((Func<ConfigDataMajorBattleFieldCommanderEffectInfo, long>)((ConfigDataMajorBattleFieldCommanderEffectInfo configDataMajorBattleFieldCommanderEffectInfo) => configDataMajorBattleFieldCommanderEffectInfo.P1));
		num += _0024Qie(p1, p3);
		return (int)Math.Max(-2147483648L, Math.Min(2147483647L, num));
	}

	public List<int> _0024rie(int p1, int p2)
	{
		List<int> list = new List<int>();
		MajorBattleFieldRunInfo run = _0024pDe(p1);
		if (run == null || !run.Grids.TryGetValue(p2, out var value))
		{
			return list;
		}
		MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo = run.Enemies.Values.FirstOrDefault((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo2) => majorBattleFieldEnemyInfo2.GridId == p2 && !majorBattleFieldEnemyInfo2.IsDefeated);
		if (majorBattleFieldEnemyInfo != null)
		{
			list.Add(majorBattleFieldEnemyInfo.EnemyId);
		}
		foreach (int staticEffectId in value.StaticEffectIds)
		{
			ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(staticEffectId);
			if (configDataMajorBattleFieldGridEffectInfo.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_UnoccupiedEnemySupport && configDataMajorBattleFieldGridEffectInfo.Conditions.All((MajorBattleFieldEventConditionItem p3) => _0024bac(run, p3, p2)))
			{
				list.Add(configDataMajorBattleFieldGridEffectInfo.P1);
			}
		}
		return list;
	}

	public bool _0024QDe(int p1, int p2, out int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p3 = 0;
			p4 = 16219;
			return false;
		}
		return _0024TZB(p1, majorBattleFieldRunInfo, p2, out p3, out p4);
	}

	public bool _0024rDe(int p1, int p2, out List<BattleNpcInitInfo> p3, out int p4)
	{
		p3 = new List<BattleNpcInitInfo>();
		p4 = 0;
		MajorBattleFieldRunInfo run = _0024pDe(p1);
		if (run == null || !run.Grids.ContainsKey(p2))
		{
			p4 = 16219;
			return false;
		}
		foreach (int item in _0024rie(p1, p2))
		{
			ConfigDataMajorBattleFieldEnemyUnitInfo configDataMajorBattleFieldEnemyUnitInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEnemyUnitInfo(item);
			if (configDataMajorBattleFieldEnemyUnitInfo == null)
			{
				p4 = 16201;
				return false;
			}
			List<MajorBattleFieldEnemyMemberItem> list = (from majorBattleFieldEnemyMemberItem in configDataMajorBattleFieldEnemyUnitInfo.Members
				where majorBattleFieldEnemyMemberItem.Difficulty == run.Difficulty
				orderby majorBattleFieldEnemyMemberItem.Slot
				select majorBattleFieldEnemyMemberItem).ToList();
			if (list.Count == 0)
			{
				p4 = 16201;
				return false;
			}
			foreach (MajorBattleFieldEnemyMemberItem item2 in list)
			{
				p3.Add(new BattleNpcInitInfo
				{
					CharId = item2.CharacterId,
					Level = item2.Level
				});
			}
		}
		return true;
	}

	public IEnumerable<IStaticActor> _0024Rie(int p1, int p2)
	{
		if (!_0024XZB(p1, p2, out var p3, out var p4, out var _))
		{
			yield break;
		}
		foreach (int item in p3)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024ItD(p4, item);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public IStaticActor _0024sie(int p1, int p2, int p3)
	{
		if (!_0024XZB(p1, p2, out var p4, out var p5, out var _) || !p4.Contains(p3))
		{
			return null;
		}
		return m_compEquipSeparatorBase._0024ItD(p5, p3);
	}

	public bool _0024KDe(int p1, int p2, out int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p3 = 0;
			p4 = 16204;
			return false;
		}
		return _0024wZB(majorBattleFieldRunInfo, p2, out p3, out p4);
	}

	public bool _0024lDe(int p1, int p2, out int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p3 = 0;
			p4 = 16204;
			return false;
		}
		return _0024WZB(majorBattleFieldRunInfo, p2, out p3, out p4);
	}

	public bool _0024mDe(int p1, int p2, out int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p3 = 0;
			p4 = 16204;
			return false;
		}
		return MajorBattleFieldMap._0024cbc(majorBattleFieldRunInfo, p2, out p3, out p4);
	}

	public bool _0024MDe(int p1, int p2, out List<int> p3, out int p4)
	{
		p3 = null;
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p4 = 16204;
			return false;
		}
		if (!majorBattleFieldRunInfo.Grids.ContainsKey(p2))
		{
			p4 = 16211;
			return false;
		}
		p3 = new List<int>();
		foreach (int item in majorBattleFieldRunInfo.Routes.Keys.OrderBy((int result) => result))
		{
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(item);
			if (configDataMajorBattleFieldRouteInfo.FromGridId == p2 || configDataMajorBattleFieldRouteInfo.ToGridId == p2)
			{
				p3.Add(item);
			}
		}
		p4 = 0;
		return true;
	}

	public bool _0024nDe(int p1, int p2, out List<MajorBattleFieldReachableGridInfo> p3, out int p4)
	{
		p3 = null;
		if (!_0024kDe(p1, out var p5, out p4))
		{
			return false;
		}
		return p5._0024dbc(p2, out p3, out p4);
	}

	public bool _0024NDe(int p1, int p2, int p3, out List<MajorBattleFieldReachableGridInfo> p4, out bool p5, out int p6)
	{
		p4 = null;
		p5 = false;
		if (!_0024kDe(p1, out var p7, out p6))
		{
			return false;
		}
		if (!p7._0024Cbc(p2, p3, out var p8, out p6))
		{
			return false;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		p4 = new List<MajorBattleFieldReachableGridInfo>(p8.PathGridIds.Count);
		int num = 0;
		long num2 = 0L;
		for (int i = 0; i < p8.PathGridIds.Count; i++)
		{
			int num3 = p8.PathGridIds.get_Item(i);
			Grid2D location = p8.PathLocations.get_Item(i);
			if (i > 0)
			{
				Grid2D grid2D = p8.PathLocations.get_Item(i - 1);
				int num4 = Math.Abs(location.m_x - grid2D.m_x) + Math.Abs(location.m_y - grid2D.m_y);
				num += num4;
				num2 += (long)num4 * (long)((p7._0024yAc(num3).State.Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player) ? configDataMajorBattleFieldEntryInfo.FriendlyGridMoveCost : configDataMajorBattleFieldEntryInfo.EnemyGridMoveCost);
			}
			p4.Add(new MajorBattleFieldReachableGridInfo
			{
				GridId = num3,
				Location = location,
				PathGridCount = num,
				PathCost = (int)num2,
				RequiresBattle = (i == p8.PathGridIds.Count - 1 && p8.RequiresBattle)
			});
		}
		p5 = p8.RequiresBattle;
		return true;
	}

	public IEnumerable<MajorBattleFieldEntryInfo> _0024LDe()
	{
		foreach (KeyValuePair<int, ConfigDataMajorBattleFieldEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEntryInfo())
		{
			MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(item.Key);
			if (majorBattleFieldEntryInfo != null)
			{
				yield return majorBattleFieldEntryInfo;
			}
		}
	}

	public bool _0024kDe(int p1, out MajorBattleFieldMap p2, out int p3)
	{
		p2 = null;
		p3 = 0;
		if (_0024Inb.TryGetValue(p1, out var value))
		{
			if (value.IsCurrent)
			{
				p2 = value;
				return true;
			}
			_0024ZZB(p1);
		}
		if (!_0024pZB(p1, p2: false, out p3))
		{
			return false;
		}
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p3 = 16204;
			return false;
		}
		if (!MajorBattleFieldMap._0024Abc(majorBattleFieldRunInfo, () => _0024pDe(p1), out p2, out p3))
		{
			return false;
		}
		_0024Inb.Add(p1, p2);
		return true;
	}

	public bool _0024JDe(int p1, List<int> p2, List<int> p3, out int p4)
	{
		if (!_0024pZB(p1, p2: false, out p4))
		{
			return false;
		}
		if (!_0024UZB(p1, out var p5, out var p6, out p4))
		{
			return false;
		}
		if (p5.CurrentRun != null)
		{
			p4 = 16203;
			return false;
		}
		if (p2 == null || p3 == null || p2.Count != p6.CommanderCount || p3.Count < p6.MinDeputyCount || p3.Count > p6.MaxDeputyCount || p2.Concat(p3).Distinct().Count() != p2.Count + p3.Count || p2.Concat(p3).Any((int num2) => num2 <= 0 || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2) == null))
		{
			p4 = 16206;
			return false;
		}
		if (p2.Concat(p3).Any((int p7) => _0024Hnb._0024qnD(p7) == null))
		{
			p4 = 16223;
			return false;
		}
		foreach (int item in p2)
		{
			int num = _0024Aac(p1, item, MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_MoveCostDelta);
			if (p6.BaseMoveCost + num < 0)
			{
				p4 = 16220;
				return false;
			}
		}
		return true;
	}

	public bool _0024GDe(int p1, int p2, List<int> p3, out int p4)
	{
		if (!_0024pZB(p1, p2: false, out p4))
		{
			return false;
		}
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			p4 = 16202;
			return false;
		}
		MajorBattleFieldRunInfo run = majorBattleFieldEntryInfo.CurrentRun;
		if (run == null)
		{
			p4 = 16204;
			return false;
		}
		if (run.IsFinish)
		{
			p4 = 16205;
			return false;
		}
		if (!run.Teams.TryGetValue(p2, out var value))
		{
			p4 = 16207;
			return false;
		}
		if (value.IsDeployed)
		{
			p4 = 16208;
			return false;
		}
		if (value.LastReturnDay == run.Day)
		{
			p4 = 16226;
			return false;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		ConfigDataMajorBattleFieldMapInfo configDataMajorBattleFieldMapInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapInfo(configDataMajorBattleFieldEntryInfo.MapId);
		if (configDataMajorBattleFieldMapInfo == null || !run.Grids.TryGetValue(configDataMajorBattleFieldMapInfo.HomeGridId, out var value2) || value2.Owner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player)
		{
			p4 = 16219;
			return false;
		}
		if (p3 == null || p3.Count < configDataMajorBattleFieldEntryInfo.MinDeployDeputyCount || p3.Count > configDataMajorBattleFieldEntryInfo.MaxTeamDeputyCount || p3.Distinct().Count() != p3.Count || p3.Any((int item) => !run.DeputyCharIds.Contains(item)) || run.Teams.Values.Where((MajorBattleFieldTeamInfo majorBattleFieldTeamInfo) => majorBattleFieldTeamInfo.IsDeployed).SelectMany((MajorBattleFieldTeamInfo majorBattleFieldTeamInfo) => majorBattleFieldTeamInfo.DeputyCharIds).Intersect(p3)
			.Any())
		{
			p4 = 16206;
			return false;
		}
		return true;
	}

	public bool _0024hDe(int p1, int p2, out int p3)
	{
		if (!_0024pZB(p1, p2: false, out p3))
		{
			return false;
		}
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			p3 = 16202;
			return false;
		}
		MajorBattleFieldRunInfo currentRun = majorBattleFieldEntryInfo.CurrentRun;
		if (currentRun == null)
		{
			p3 = 16204;
			return false;
		}
		if (currentRun.IsFinish)
		{
			p3 = 16205;
			return false;
		}
		if (!currentRun.Teams.TryGetValue(p2, out var value))
		{
			p3 = 16207;
			return false;
		}
		if (!value.IsDeployed)
		{
			p3 = 16209;
			return false;
		}
		return true;
	}

	public bool _0024fDe(int p1, int p2, out int p3)
	{
		if (!_0024pZB(p1, p2: false, out p3))
		{
			return false;
		}
		MajorBattleFieldRunInfo p4;
		MajorBattleFieldTeamInfo p5;
		return _0024vZB(p1, p2, out p4, out p5, out p3);
	}

	public bool _0024FDe(int p1, int p2, List<int> p3, out int p4)
	{
		if (!_0024pZB(p1, p2: false, out p4))
		{
			return false;
		}
		if (!_0024vZB(p1, p2, out var p5, out var _, out p4) || !_0024zZB(p5, p2, p3, out var p7, out p4))
		{
			return false;
		}
		if (p7.RequiresBattle)
		{
			p4 = 16213;
			return false;
		}
		return true;
	}

	public bool _0024IDe(int p1, int p2, List<int> p3, out int p4, out int p5)
	{
		p4 = 0;
		if (!_0024pZB(p1, p2: false, out p5))
		{
			return false;
		}
		if (!_0024vZB(p1, p2, out var p6, out var _, out p5) || !_0024zZB(p6, p2, p3, out var p8, out p5))
		{
			return false;
		}
		if (!p8.RequiresBattle)
		{
			p5 = 16214;
			return false;
		}
		if (!_0024TZB(p1, p6, p3.Last(), out var p9, out p5))
		{
			return false;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		if (!m_compEquipSeparatorBase._0024ktD(configDataMajorBattleFieldEntryInfo.EquipSeparatorType))
		{
			p5 = 16219;
			return false;
		}
		p4 = p9;
		return true;
	}

	protected bool _0024NZB(int p1, int p2, BattleRecord p3, BattleStatisticsInfo p4, out int p5)
	{
		if (!_0024pZB(p1, p2: false, out p5))
		{
			return false;
		}
		if (!_0024vZB(p1, p2, out var p6, out var p7, out p5))
		{
			return false;
		}
		MajorBattleFieldTeamBattleInfo battle = p7.BattleInfo;
		if (battle == null || battle.PathGridIds == null || battle.PathGridIds.Count < 2 || battle.FromGridId != p7.GridId || battle.FromGridId != battle.PathGridIds.First() || battle.TargetGridId != battle.PathGridIds.Last())
		{
			p5 = 16215;
			return false;
		}
		if (!_0024zZB(p6, p2, battle.PathGridIds, out var p8, out p5))
		{
			return false;
		}
		if (!p8.RequiresBattle)
		{
			p5 = 16214;
			return false;
		}
		if (p7.BattleWinCount < 0 || p7.BattleWinCount == int.MaxValue)
		{
			p5 = 16220;
			return false;
		}
		if (p3 == null || p4 == null || p3.m_controlTypes == null || p3.m_controlTypes.Count == 0)
		{
			p5 = 16215;
			return false;
		}
		if (!p3.m_winTeam.HasValue || p3.m_winTeam == BattleTeamType.Invalid || p3.m_winTeam == BattleTeamType.Env || !Enum.IsDefined(typeof(BattleTeamType), p3.m_winTeam.Value))
		{
			p5 = 16215;
			return false;
		}
		MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo = p6.Enemies.Values.FirstOrDefault((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo2) => !majorBattleFieldEnemyInfo2.IsDefeated && majorBattleFieldEnemyInfo2.GridId == battle.TargetGridId);
		if (!_0024TZB(p1, p6, battle.TargetGridId, out var p9, out p5))
		{
			p5 = 16215;
			return false;
		}
		if (!m_compBattleBase._0024cld(BattleType.BattleType_MajorBattleField, out p5, p1, p2, p6.Difficulty, majorBattleFieldEnemyInfo?.EnemyId ?? 0, p9, battle.TargetGridId, battle.FromGridId, p6.Supply, p6.DeputyCharIds.Count, _0024nZB(p1, p2, battle.TargetGridId)))
		{
			p5 = 16215;
			return false;
		}
		if (p3.m_battleType != BattleType.BattleType_MajorBattleField || p3.m_battleSceneId != p9)
		{
			p5 = 16215;
			return false;
		}
		return true;
	}

	public bool _0024gDe(int p1, out int p2)
	{
		if (!_0024pZB(p1, p2: false, out p2))
		{
			return false;
		}
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			p2 = 16202;
			return false;
		}
		MajorBattleFieldRunInfo currentRun = majorBattleFieldEntryInfo.CurrentRun;
		if (currentRun == null)
		{
			p2 = 16204;
			return false;
		}
		if (currentRun.IsFinish)
		{
			p2 = 16205;
			return false;
		}
		return true;
	}

	public bool _0024HDe(int p1, int p2, out int p3)
	{
		if (!_0024pZB(p1, p2: false, out p3))
		{
			return false;
		}
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			p3 = 16202;
			return false;
		}
		MajorBattleFieldRunInfo currentRun = majorBattleFieldEntryInfo.CurrentRun;
		if (currentRun == null)
		{
			p3 = 16204;
			return false;
		}
		if (currentRun.IsFinish)
		{
			p3 = 16205;
			return false;
		}
		if (p2 >= currentRun.Difficulty || !ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1).AllowedDifficulties.Contains(p2))
		{
			p3 = 16216;
			return false;
		}
		return true;
	}

	public bool _0024iDe(int p1, out int p2)
	{
		if (!_0024pZB(p1, p2: false, out p2))
		{
			return false;
		}
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			p2 = 16202;
			return false;
		}
		if (majorBattleFieldEntryInfo.CurrentRun == null)
		{
			p2 = 16204;
			return false;
		}
		return true;
	}

	protected bool _0024oZB(int p1, int p2, out int p3)
	{
		if (!_0024pZB(p1, p2: true, out p3))
		{
			return false;
		}
		if (!_0024UZB(p1, out var p4, out var _, out p3))
		{
			return false;
		}
		ConfigDataMajorBattleFieldAnecdoteInfo configDataMajorBattleFieldAnecdoteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldAnecdoteInfo(p2);
		if (configDataMajorBattleFieldAnecdoteInfo == null || configDataMajorBattleFieldAnecdoteInfo.EntryId != p1)
		{
			p3 = 16225;
			return false;
		}
		if (configDataMajorBattleFieldAnecdoteInfo.AchievementIds == null || configDataMajorBattleFieldAnecdoteInfo.AchievementIds.Count == 0)
		{
			p3 = 16201;
			return false;
		}
		if (!configDataMajorBattleFieldAnecdoteInfo.AchievementIds.All(m_compBattleBase._0024yKd))
		{
			p3 = 16217;
			return false;
		}
		return _0024VZB(p4.AnecdoteRewardStates, p2, out p3);
	}

	protected bool _0024OZB(int p1, int p2, out int p3)
	{
		if (!_0024pZB(p1, p2: true, out p3))
		{
			return false;
		}
		if (!_0024UZB(p1, out var p4, out var _, out p3))
		{
			return false;
		}
		ConfigDataMajorBattleFieldPerformanceInfo reward = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPerformanceInfo(p2);
		if (reward == null || reward.EntryId != p1)
		{
			p3 = 16225;
			return false;
		}
		List<ConfigDataMajorBattleFieldAnecdoteInfo> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo()
			select keyValuePair.Value into configDataMajorBattleFieldAnecdoteInfo
			where configDataMajorBattleFieldAnecdoteInfo.EntryId == p1 && configDataMajorBattleFieldAnecdoteInfo.GroupId == reward.GroupId
			select configDataMajorBattleFieldAnecdoteInfo).ToList();
		if (list.Count == 0 || list.Any((ConfigDataMajorBattleFieldAnecdoteInfo configDataMajorBattleFieldAnecdoteInfo) => configDataMajorBattleFieldAnecdoteInfo.AchievementIds == null || configDataMajorBattleFieldAnecdoteInfo.AchievementIds.Count == 0))
		{
			p3 = 16201;
			return false;
		}
		if (!list.All((ConfigDataMajorBattleFieldAnecdoteInfo configDataMajorBattleFieldAnecdoteInfo) => configDataMajorBattleFieldAnecdoteInfo.AchievementIds.All(m_compBattleBase._0024yKd)))
		{
			p3 = 16217;
			return false;
		}
		return _0024VZB(p4.PerformanceRewardStates, p2, out p3);
	}

	protected bool _0024pZB(int p1, bool p2, out int p3)
	{
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			p3 = 16201;
			return false;
		}
		return m_compOperationalActivityBase._0024MBe(configDataMajorBattleFieldEntryInfo.OperationalActivityId, out p3, p2 ? ActivtyOpenLimitFlag.RewardEnd : ActivtyOpenLimitFlag.InOperation);
	}

	protected void _0024PZB(int p1, List<int> p2, List<int> p3, List<ObjectGameEvent> p4, out MajorBattleFieldOperationResultInfo p5)
	{
		ConfigDataMajorBattleFieldEntryInfo conf = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (int item in p2)
		{
			int value = _0024Aac(p1, item, MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_MoveCostDelta);
			dictionary.Add(item, value);
			int value2 = _0024Aac(p1, item, MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_DailyActionDelta);
			dictionary2.Add(item, value2);
		}
		Dictionary<int, MajorBattleFieldInitialOwner> dictionary3 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldMapGridInfo()
			select keyValuePair.Value into configDataMajorBattleFieldMapGridInfo
			where configDataMajorBattleFieldMapGridInfo.MapId == conf.MapId
			select configDataMajorBattleFieldMapGridInfo).ToDictionary((ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo) => configDataMajorBattleFieldMapGridInfo.ID, (ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo) => configDataMajorBattleFieldMapGridInfo.InitialOwner);
		Dictionary<int, MajorBattleFieldRouteConnectivityConfig> p6 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldRouteInfo()
			select keyValuePair.Value into configDataMajorBattleFieldRouteInfo
			where configDataMajorBattleFieldRouteInfo.MapId == conf.MapId && configDataMajorBattleFieldRouteInfo.InitialExists
			select configDataMajorBattleFieldRouteInfo).ToDictionary((ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo) => configDataMajorBattleFieldRouteInfo.ID, (ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo) => configDataMajorBattleFieldRouteInfo.Direction);
		Dictionary<int, List<int>> p7 = dictionary3.Keys.ToDictionary((int result) => result, (int p8) => ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p8).EffectIds.Where((int p9) => !ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(p9).IsDynamic).ToList());
		int num = _0024NrB()._0024AQD()._0024wjD();
		int index = 0;
		for (int num2 = 0; num2 < conf.DifficultiesFromLevel.Count && num >= conf.DifficultiesFromLevel.get_Item(num2); num2++)
		{
			index = num2;
		}
		m_dcBase._0024yCE(p1, conf.AllowedDifficulties.get_Item(index), conf.InitialSupply, conf.MaxSupply, p2, p3, dictionary, dictionary2, dictionary3, p7, p6);
		_0024ZZB(p1);
		MajorBattleFieldRunInfo currentRun = m_dcBase._0024VCE(p1).CurrentRun;
		MajorBattleFieldOperationResultInfo majorBattleFieldOperationResultInfo = new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1,
			SupplyBefore = currentRun.Supply
		};
		_0024Cac(currentRun, majorBattleFieldOperationResultInfo);
		_0024gac(currentRun, majorBattleFieldOperationResultInfo);
		majorBattleFieldOperationResultInfo.SupplyAfter = currentRun.Supply;
		p5 = majorBattleFieldOperationResultInfo;
	}

	protected void _0024qZB(int p1, int p2, List<int> p3)
	{
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		m_dcBase._0024YCE(p1, p2, ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapInfo(configDataMajorBattleFieldEntryInfo.MapId).HomeGridId, p3);
		m_dcBase._0024MpE(p1, p2, _0024Aac(p1, p2, MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_MoveCostDelta), _0024Aac(p1, p2, MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_DailyActionDelta));
	}

	protected void _0024QZB(int p1, int p2)
	{
		m_dcBase._0024zCE(p1, p2);
	}

	protected void _0024rZB(int p1, int p2, List<int> p3, List<ObjectGameEvent> p4, out MajorBattleFieldOperationResultInfo p5)
	{
		MajorBattleFieldRunInfo currentRun = m_dcBase._0024VCE(p1).CurrentRun;
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = currentRun.Teams.get_Item(p2);
		MajorBattleFieldOperationResultInfo majorBattleFieldOperationResultInfo = new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1,
			SupplyBefore = currentRun.Supply
		};
		m_dcBase._0024ZCE(p1, p2, p3.Last());
		if (currentRun.Grids.get_Item(majorBattleFieldTeamInfo.GridId).Owner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player)
		{
			_0024Jac(m_dcBase._0024VCE(p1), p2, majorBattleFieldTeamInfo.GridId, p4, majorBattleFieldOperationResultInfo);
			_0024Cac(currentRun, majorBattleFieldOperationResultInfo);
			_0024gac(currentRun, majorBattleFieldOperationResultInfo);
		}
		majorBattleFieldOperationResultInfo.SupplyAfter = currentRun.Supply;
		p5 = majorBattleFieldOperationResultInfo;
	}

	protected void _0024wac(int p1, int p2, bool p3, int p4, Dictionary<int, int> p5, List<int> p6, BattleRecord p7, BattleStatisticsInfo p8, out MajorBattleFieldOperationResultInfo p9)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		MajorBattleFieldRunInfo currentRun = majorBattleFieldEntryInfo.CurrentRun;
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = currentRun.Teams.get_Item(p2);
		MajorBattleFieldOperationResultInfo majorBattleFieldOperationResultInfo = new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1,
			SupplyBefore = currentRun.Supply
		};
		List<ObjectGameEvent> list = new List<ObjectGameEvent>();
		m_dcBase._0024edE(p1, p4);
		if (p3)
		{
			int target = majorBattleFieldTeamInfo.BattleInfo.TargetGridId;
			MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo = currentRun.Enemies.Values.FirstOrDefault((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo2) => !majorBattleFieldEnemyInfo2.IsDefeated && majorBattleFieldEnemyInfo2.GridId == target);
			_ = majorBattleFieldEnemyInfo?.EnemyId;
			if (majorBattleFieldEnemyInfo != null)
			{
				m_dcBase._0024gdE(p1, majorBattleFieldEnemyInfo.EnemyId);
				majorBattleFieldOperationResultInfo.EnemyChanges.Add(new MajorBattleFieldEnemyChangeInfo
				{
					EnemyId = majorBattleFieldEnemyInfo.EnemyId,
					OldGridId = target,
					NewGridId = 0,
					IsDefeated = true
				});
				_0024Iac(list, GameEventIdDefine.MajorBattleFieldEnemyDefeated, p1, majorBattleFieldEnemyInfo.EnemyId, currentRun.Day, currentRun.Difficulty);
			}
			m_dcBase._0024adE(p1, p2, target);
			m_dcBase._0024npE(p1, p2, p5);
			_0024Jac(majorBattleFieldEntryInfo, p2, target, list, majorBattleFieldOperationResultInfo);
		}
		else
		{
			m_dcBase._0024AdE(p1, p2);
		}
		m_compBattleBase._0024rKd();
		if (p3)
		{
			foreach (int item in p6)
			{
				m_compBattleBase._0024YKd(item);
			}
			_0024Cac(currentRun, majorBattleFieldOperationResultInfo);
			_0024gac(currentRun, majorBattleFieldOperationResultInfo);
			m_compBattleBase._0024Eld(BattleType.BattleType_MajorBattleField, p7, p8);
		}
		_0024hac(list);
		majorBattleFieldOperationResultInfo.SupplyAfter = currentRun.Supply;
		p9 = majorBattleFieldOperationResultInfo;
	}

	protected void _0024sZB(int p1, List<ObjectGameEvent> p2, out MajorBattleFieldOperationResultInfo p3)
	{
		MajorBattleFieldRunInfo currentRun = m_dcBase._0024VCE(p1).CurrentRun;
		MajorBattleFieldOperationResultInfo majorBattleFieldOperationResultInfo = new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1,
			SupplyBefore = currentRun.Supply
		};
		int num = (int)Math.Min(currentRun.Supply, _0024eac(currentRun));
		m_dcBase._0024edE(currentRun.EntryId, -num);
		m_dcBase._0024cdE(p1);
		_0024OrB("MajorBattleField DayEnd SupplySettled EntryId={0} Cost={1} SupplyAfter={2} DayAfter={3}", p1, num, currentRun.Supply, currentRun.Day);
		_0024Cac(currentRun, majorBattleFieldOperationResultInfo);
		_0024gac(currentRun, majorBattleFieldOperationResultInfo);
		_ = majorBattleFieldOperationResultInfo.GridOwnerChanges.Count;
		majorBattleFieldOperationResultInfo.SupplyAfter = currentRun.Supply;
		p3 = majorBattleFieldOperationResultInfo;
	}

	protected void _0024SZB(int p1, int p2)
	{
		m_dcBase._0024CdE(p1, p2);
	}

	protected void _0024tZB(int p1)
	{
		m_dcBase._0024ddE(p1);
		_0024ZZB(p1);
	}

	protected bool _0024TZB(int p1, MajorBattleFieldRunInfo p2, int p3, out int p4, out int p5)
	{
		p4 = 0;
		p5 = 0;
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		if (configDataMajorBattleFieldEntryInfo == null || !p2.Grids.TryGetValue(p3, out var value))
		{
			p5 = 16201;
			return false;
		}
		int num = configDataMajorBattleFieldEntryInfo.AllowedDifficulties.IndexOf(p2.Difficulty);
		ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p3);
		ConfigDataMajorBattleFieldSceneOverrideInfo configDataMajorBattleFieldSceneOverrideInfo = ((value.BattleSceneOverrideConfId == 0) ? null : ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldSceneOverrideInfo(value.BattleSceneOverrideConfId));
		if (configDataMajorBattleFieldMapGridInfo == null || (value.BattleSceneOverrideConfId != 0 && configDataMajorBattleFieldSceneOverrideInfo == null))
		{
			p5 = 16201;
			return false;
		}
		RepeatedField<int> repeatedField = ((configDataMajorBattleFieldSceneOverrideInfo == null) ? configDataMajorBattleFieldMapGridInfo.BattleSceneIds : configDataMajorBattleFieldSceneOverrideInfo.BattleSceneIds);
		if (num < 0 || num >= repeatedField.Count || ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(repeatedField.get_Item(num)) == null)
		{
			p5 = 16201;
			return false;
		}
		p4 = repeatedField.get_Item(num);
		return true;
	}

	private bool _0024uZB(MajorBattleFieldRunInfo p1, int p2, int p3, List<int> p4, List<int> p5, List<int> p6, out int p7)
	{
		p7 = 0;
		if (p1 == null || p4 == null || p5 == null || p6 == null || !p1.Teams.TryGetValue(p2, out var value) || !value.IsDeployed || !p1.Grids.ContainsKey(p3))
		{
			p7 = 16219;
			return false;
		}
		ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p3);
		if (configDataMajorBattleFieldMapGridInfo == null)
		{
			p7 = 16219;
			return false;
		}
		HashSet<int> p8 = new HashSet<int>();
		foreach (ConfigDataMajorBattleFieldCommanderEffectInfo item in _0024aac(p1.EntryId, p2))
		{
			if (item.Type == MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_TargetGridEffect && (item.P1 == 0 || item.P1 == (int)configDataMajorBattleFieldMapGridInfo.Kind) && !_0024Gac(item.P2, p4, p5, p6, p8, out p7))
			{
				return false;
			}
		}
		foreach (MajorBattleFieldGridInfo grid in p1.Grids.Values.OrderBy((MajorBattleFieldGridInfo majorBattleFieldGridInfo) => majorBattleFieldGridInfo.GridId))
		{
			foreach (int staticEffectId in grid.StaticEffectIds)
			{
				ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(staticEffectId);
				if (configDataMajorBattleFieldGridEffectInfo.Conditions.All((MajorBattleFieldEventConditionItem p9) => _0024bac(p1, p9, grid.GridId)) && (configDataMajorBattleFieldGridEffectInfo.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_GarrisonEffect || (grid.GridId == p3 && configDataMajorBattleFieldGridEffectInfo.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_UnoccupiedBattleEffect)) && !_0024Gac(configDataMajorBattleFieldGridEffectInfo.P1, p4, p5, p6, p8, out p7))
				{
					return false;
				}
			}
		}
		foreach (MajorBattleFieldGridEffectStateInfo dynamicEffect in p1.Grids.get_Item(p3).DynamicEffects)
		{
			ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(dynamicEffect.GridEffectConfId);
			if (configDataMajorBattleFieldGridEffectInfo2.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_UnoccupiedTargetEffect && !_0024Gac(configDataMajorBattleFieldGridEffectInfo2.P2, p4, p5, p6, p8, out p7))
			{
				return false;
			}
		}
		HashSet<int> hashSet = new HashSet<int>(value.DeputyCharIds) { value.TeamId };
		foreach (ConfigDataMajorBattleFieldFeaturedCharacterInfo item2 in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldFeaturedCharacterInfo()
			select keyValuePair.Value into configDataMajorBattleFieldFeaturedCharacterInfo
			where configDataMajorBattleFieldFeaturedCharacterInfo.GroupId == ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId).FeaturedCharacterGroupId
			orderby configDataMajorBattleFieldFeaturedCharacterInfo.ID
			select configDataMajorBattleFieldFeaturedCharacterInfo)
		{
			if (!hashSet.Contains(item2.CharacterId))
			{
				continue;
			}
			foreach (int effectId in item2.EffectIds)
			{
				if (!_0024Gac(effectId, p4, p5, p6, p8, out p7))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024UZB(int p1, out MajorBattleFieldEntryInfo p2, out ConfigDataMajorBattleFieldEntryInfo p3, out int p4)
	{
		p2 = null;
		p3 = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		p4 = 0;
		if (p3 == null)
		{
			p4 = 16201;
			return false;
		}
		p2 = m_dcBase._0024VCE(p1);
		if (p2 == null)
		{
			p4 = 16202;
			return false;
		}
		return true;
	}

	private bool _0024vZB(int p1, int p2, out MajorBattleFieldRunInfo p3, out MajorBattleFieldTeamInfo p4, out int p5)
	{
		p4 = null;
		p3 = null;
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_dcBase._0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			p5 = 16202;
			return false;
		}
		p3 = majorBattleFieldEntryInfo.CurrentRun;
		if (p3 == null)
		{
			p5 = 16204;
			return false;
		}
		if (p3.IsFinish)
		{
			p5 = 16205;
			return false;
		}
		if (!p3.Teams.TryGetValue(p2, out p4))
		{
			p5 = 16207;
			return false;
		}
		if (!p4.IsDeployed)
		{
			p5 = 16209;
			return false;
		}
		if (p4.ActionCountUsed < 0)
		{
			p5 = 16219;
			return false;
		}
		if (!_0024WZB(p3, p2, out var p6, out p5))
		{
			return false;
		}
		if (p6 <= 0)
		{
			p5 = 16210;
			return false;
		}
		return true;
	}

	private static bool _0024VZB(Dictionary<int, bool> p1, int p2, out int p3)
	{
		p3 = 0;
		if (p1.TryGetValue(p2, out var value) & value)
		{
			p3 = 16218;
			return false;
		}
		return true;
	}

	private bool _0024wZB(MajorBattleFieldRunInfo p1, int p2, out int p3, out int p4)
	{
		p3 = 0;
		p4 = 0;
		int extraDailyActionCount = p1.Teams.get_Item(p2).ExtraDailyActionCount;
		long num = (long)ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId).BaseDailyActionCount + (long)extraDailyActionCount;
		if (num > int.MaxValue)
		{
			p4 = 16220;
			return false;
		}
		p3 = (int)Math.Max(0L, num);
		return true;
	}

	private bool _0024WZB(MajorBattleFieldRunInfo p1, int p2, out int p3, out int p4)
	{
		p3 = 0;
		if (!_0024wZB(p1, p2, out var p5, out p4))
		{
			return false;
		}
		p3 = Math.Max(0, p5 - p1.Teams.get_Item(p2).ActionCountUsed);
		return true;
	}

	private bool _0024xZB(int p1, int p2, out List<int> p3, out int p4)
	{
		p3 = null;
		p4 = 0;
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024PDe(p1, p2);
		if (majorBattleFieldTeamInfo == null)
		{
			p4 = 16207;
			return false;
		}
		if (!majorBattleFieldTeamInfo.IsDeployed)
		{
			p4 = 16209;
			return false;
		}
		p3 = new List<int> { majorBattleFieldTeamInfo.TeamId };
		p3.AddRange(majorBattleFieldTeamInfo.DeputyCharIds);
		return true;
	}

	private bool _0024XZB(int p1, int p2, out List<int> p3, out EquipSeparatorType p4, out int p5)
	{
		p4 = EquipSeparatorType.EquipSeparatorType_Unknow;
		p3 = null;
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			p5 = 16201;
			return false;
		}
		if (!_0024xZB(p1, p2, out p3, out p5))
		{
			return false;
		}
		p4 = configDataMajorBattleFieldEntryInfo.EquipSeparatorType;
		return true;
	}

	private void _0024yZB(ILBOperationalActivityBase p1)
	{
		if (p1 == null || p1._0024fke() != OperationalActivityType.OperationalActivityType_MajorBattleField)
		{
			return;
		}
		List<ConfigDataMajorBattleFieldEntryInfo> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEntryInfo()
			select keyValuePair.Value into configDataMajorBattleFieldEntryInfo
			where configDataMajorBattleFieldEntryInfo.OperationalActivityId == p1._0024eke()
			select configDataMajorBattleFieldEntryInfo).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (ConfigDataMajorBattleFieldEntryInfo item in list)
		{
			m_dcBase._0024XCE(item.ID);
			_0024ZZB(item.ID);
		}
	}

	private bool _0024YZB(MajorBattleFieldRunInfo p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (p1.Routes.ContainsKey(p2) == p3)
		{
			p4 = 16221;
			return false;
		}
		if (p3 && !MajorBattleFieldMap._0024Bbc(p1, out p4, p2))
		{
			return false;
		}
		if (p3)
		{
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(p2);
			m_dcBase._0024GdE(p1.EntryId, p2, configDataMajorBattleFieldRouteInfo.Direction);
		}
		else
		{
			m_dcBase._0024hdE(p1.EntryId, p2);
		}
		return true;
	}

	private bool _0024zZB(MajorBattleFieldRunInfo p1, int p2, List<int> p3, out MajorBattleFieldPathInfo p4, out int p5)
	{
		p4 = null;
		if (!_0024kDe(p1.EntryId, out var p6, out p5))
		{
			return false;
		}
		return p6._0024zAc(p2, p3, out p4, out p5);
	}

	private void _0024ZZB(int p1)
	{
		if (_0024Inb.TryGetValue(p1, out var value))
		{
			value._0024abc();
			_0024Inb.Remove(p1);
		}
	}

	private IEnumerable<ConfigDataMajorBattleFieldCommanderEffectInfo> _0024aac(int p1, int p2)
	{
		ConfigDataMajorBattleFieldEntryInfo entry = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		ConfigDataCharacterInfo character = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		return from configDataMajorBattleFieldCommanderEffectInfo in (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldCommanderEffectGroupInfo()
				select keyValuePair.Value into configDataMajorBattleFieldCommanderEffectGroupInfo
				where configDataMajorBattleFieldCommanderEffectGroupInfo.GroupId == entry.CommanderEffectGroupId && configDataMajorBattleFieldCommanderEffectGroupInfo.Career == character.Career
				orderby configDataMajorBattleFieldCommanderEffectGroupInfo.ID
				select configDataMajorBattleFieldCommanderEffectGroupInfo).SelectMany((ConfigDataMajorBattleFieldCommanderEffectGroupInfo configDataMajorBattleFieldCommanderEffectGroupInfo) => configDataMajorBattleFieldCommanderEffectGroupInfo.EffectIds).Select(ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldCommanderEffectInfo)
			where configDataMajorBattleFieldCommanderEffectInfo.UnlockConditions.All((MajorBattleFieldEventConditionItem p3) => _0024pAc(p1, p2, p3))
			select configDataMajorBattleFieldCommanderEffectInfo;
	}

	private bool _0024pAc(int p1, int p2, MajorBattleFieldEventConditionItem p3)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (p3.Type == MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_TeamHaveCareerNum)
		{
			MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024PDe(p1, p2);
			int num = ((majorBattleFieldTeamInfo != null) ? Enumerable.Count(majorBattleFieldTeamInfo.DeputyCharIds, (int p4) => ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4).Career == (CareerType)p3.P1) : 0);
			if (p3.P2 != 1)
			{
				if (p3.P2 != 2)
				{
					if (p3.P2 == 3)
					{
						return num < p3.P3;
					}
					return false;
				}
				return num == p3.P3;
			}
			return num > p3.P3;
		}
		if (majorBattleFieldRunInfo != null)
		{
			return _0024bac(majorBattleFieldRunInfo, p3);
		}
		return false;
	}

	private int _0024Aac(int p1, int p2, MajorBattleFieldCommanderEffectType p3)
	{
		return (from configDataMajorBattleFieldCommanderEffectInfo in _0024aac(p1, p2)
			where configDataMajorBattleFieldCommanderEffectInfo.Type == p3
			select configDataMajorBattleFieldCommanderEffectInfo).Sum((ConfigDataMajorBattleFieldCommanderEffectInfo configDataMajorBattleFieldCommanderEffectInfo) => configDataMajorBattleFieldCommanderEffectInfo.P1);
	}

	private bool _0024bac(MajorBattleFieldRunInfo p1, MajorBattleFieldEventConditionItem p2, int p3 = 0)
	{
		switch (p2.Type)
		{
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_DayReached:
			return p1.Day >= p2.P1;
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_GridOccupied:
			return p1.Grids.get_Item((p2.P1 == 0) ? p3 : p2.P1).Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player;
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_GridNotOccupied:
			return p1.Grids.get_Item((p2.P1 == 0) ? p3 : p2.P1).Owner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player;
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_EnemyDefeated:
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_EnemyAlive:
		{
			if (p1.Enemies.TryGetValue(p2.P1, out var value))
			{
				if (p2.Type != MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_EnemyAlive)
				{
					return value.IsDefeated;
				}
				return !value.IsDefeated;
			}
			return false;
		}
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_EnemyAtGrid:
		{
			if (p1.Enemies.TryGetValue(p2.P1, out var value2) && !value2.IsDefeated)
			{
				return value2.GridId == p2.P2;
			}
			return false;
		}
		case MajorBattleFieldEventConditionType.MajorBattleFieldEventConditionType_SupplyCompare:
			if (p2.P1 != 1)
			{
				if (p2.P1 == 2)
				{
					return p1.Supply < p2.P2;
				}
				return false;
			}
			return p1.Supply >= p2.P2;
		default:
			throw new InvalidOperationException("MajorBattleField condition must pass configuration validation.");
		}
	}

	private static bool _0024Bac(MajorBattleFieldGridEffectStateInfo p1, MajorBattleFieldGridEffectStateInfo p2)
	{
		if (p1.SourceGridId == p2.SourceGridId)
		{
			return p1.GridEffectConfId == p2.GridEffectConfId;
		}
		return false;
	}

	private static void _0024cac(MajorBattleFieldOperationResultInfo p1, int p2, MajorBattleFieldGridEffectStateInfo p3, bool p4, bool p5)
	{
		p1?.GridEffectChanges.Add(new MajorBattleFieldGridEffectChangeInfo
		{
			GridId = p2,
			SourceGridId = p3.SourceGridId,
			GridEffectConfId = p3.GridEffectConfId,
			IsDynamic = p4,
			IsAdded = p5
		});
	}

	private void _0024Cac(MajorBattleFieldRunInfo p1, MajorBattleFieldOperationResultInfo p2)
	{
		_0024dac(p1, out var next, out var p3);
		foreach (MajorBattleFieldGridInfo grid in p1.Grids.Values.OrderBy((MajorBattleFieldGridInfo majorBattleFieldGridInfo) => majorBattleFieldGridInfo.GridId))
		{
			foreach (MajorBattleFieldGridEffectStateInfo item in grid.DynamicEffects.Where((MajorBattleFieldGridEffectStateInfo p4) => !next.get_Item(grid.GridId).Any((MajorBattleFieldGridEffectStateInfo p5) => _0024Bac(p4, p5))))
			{
				_0024cac(p2, grid.GridId, item, p4: true, p5: false);
			}
			foreach (MajorBattleFieldGridEffectStateInfo item2 in from p4 in next.get_Item(grid.GridId)
				where !grid.DynamicEffects.Any((MajorBattleFieldGridEffectStateInfo p5) => _0024Bac(p4, p5))
				select p4)
			{
				_0024cac(p2, grid.GridId, item2, p4: true, p5: true);
			}
			m_dcBase._0024jdE(p1.EntryId, grid.GridId, next.get_Item(grid.GridId), p3.TryGetValue(grid.GridId, out var value) ? value : 0);
		}
	}

	private void _0024dac(MajorBattleFieldRunInfo p1, out Dictionary<int, List<MajorBattleFieldGridEffectStateInfo>> p2, out Dictionary<int, int> p3)
	{
		p2 = p1.Grids.Keys.ToDictionary((int result) => result, (int num2) => new List<MajorBattleFieldGridEffectStateInfo>());
		p3 = new Dictionary<int, int>();
		Dictionary<int, long> dictionary = new Dictionary<int, long>();
		long num = (from majorBattleFieldGridEffectStateInfo2 in p1.Grids.Values.SelectMany((MajorBattleFieldGridInfo majorBattleFieldGridInfo) => majorBattleFieldGridInfo.DynamicEffects)
			select majorBattleFieldGridEffectStateInfo2.ActivationOrder).DefaultIfEmpty(0L).Max();
		foreach (MajorBattleFieldGridInfo grid in p1.Grids.Values.OrderBy((MajorBattleFieldGridInfo majorBattleFieldGridInfo) => majorBattleFieldGridInfo.GridId))
		{
			ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(grid.GridId);
			if (configDataMajorBattleFieldMapGridInfo == null)
			{
				_0024qrB("MajorBattleField dynamic effect skipped: EntryId={0} SourceGridId={1} missing MapGridInfo", p1.EntryId, grid.GridId);
				continue;
			}
			foreach (int item in configDataMajorBattleFieldMapGridInfo.EffectIds.OrderBy((int result) => result))
			{
				ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(item);
				if (configDataMajorBattleFieldGridEffectInfo == null)
				{
					_0024qrB("MajorBattleField dynamic effect skipped: EntryId={0} SourceGridId={1} EffectId={2} missing GridEffectInfo", p1.EntryId, grid.GridId, item);
				}
				else
				{
					if (!configDataMajorBattleFieldGridEffectInfo.IsDynamic)
					{
						continue;
					}
					List<MajorBattleFieldGridEffectStateInfo> value;
					MajorBattleFieldGridInfo value2;
					if (configDataMajorBattleFieldGridEffectInfo.Type != MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_UnoccupiedTargetEffect && configDataMajorBattleFieldGridEffectInfo.Type != MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_CaptureSceneOverride)
					{
						_0024qrB("MajorBattleField dynamic effect skipped: EntryId={0} SourceGridId={1} EffectId={2} Type={3} invalid dynamic effect type", p1.EntryId, grid.GridId, item, configDataMajorBattleFieldGridEffectInfo.Type);
					}
					else if (!p2.TryGetValue(configDataMajorBattleFieldGridEffectInfo.P1, out value) || !p1.Grids.TryGetValue(configDataMajorBattleFieldGridEffectInfo.P1, out value2))
					{
						_0024qrB("MajorBattleField dynamic effect skipped: EntryId={0} SourceGridId={1} EffectId={2} Type={3} TargetGridId={4} missing target grid", p1.EntryId, grid.GridId, item, configDataMajorBattleFieldGridEffectInfo.Type, configDataMajorBattleFieldGridEffectInfo.P1);
					}
					else
					{
						if (!configDataMajorBattleFieldGridEffectInfo.UnlockConditions.All((MajorBattleFieldEventConditionItem p4) => _0024bac(p1, p4, grid.GridId)))
						{
							continue;
						}
						MajorBattleFieldGridEffectStateInfo activated = new MajorBattleFieldGridEffectStateInfo
						{
							SourceGridId = grid.GridId,
							GridEffectConfId = item
						};
						if (configDataMajorBattleFieldGridEffectInfo.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_CaptureSceneOverride)
						{
							MajorBattleFieldGridEffectStateInfo majorBattleFieldGridEffectStateInfo = value2.DynamicEffects.FirstOrDefault((MajorBattleFieldGridEffectStateInfo p4) => _0024Bac(p4, activated));
							activated.ActivationOrder = ((majorBattleFieldGridEffectStateInfo != null && majorBattleFieldGridEffectStateInfo.ActivationOrder > 0) ? majorBattleFieldGridEffectStateInfo.ActivationOrder : (++num));
							if (!dictionary.TryGetValue(configDataMajorBattleFieldGridEffectInfo.P1, out var value3) || activated.ActivationOrder > value3)
							{
								dictionary.set_Item(configDataMajorBattleFieldGridEffectInfo.P1, activated.ActivationOrder);
								p3.set_Item(configDataMajorBattleFieldGridEffectInfo.P1, configDataMajorBattleFieldGridEffectInfo.P2);
							}
						}
						value.Add(activated);
					}
				}
			}
		}
	}

	private int _0024Dac(MajorBattleFieldRunInfo p1, int p2, int p3)
	{
		long num = (from configDataMajorBattleFieldCommanderEffectInfo in _0024aac(p1.EntryId, p2)
			where configDataMajorBattleFieldCommanderEffectInfo.Type == MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_CaptureSupplyDelta
			select configDataMajorBattleFieldCommanderEffectInfo).Sum((Func<ConfigDataMajorBattleFieldCommanderEffectInfo, long>)((ConfigDataMajorBattleFieldCommanderEffectInfo configDataMajorBattleFieldCommanderEffectInfo) => configDataMajorBattleFieldCommanderEffectInfo.P1));
		MajorBattleFieldGridInfo grid = p1.Grids.get_Item(p3);
		foreach (int staticEffectId in grid.StaticEffectIds)
		{
			ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(staticEffectId);
			if (grid.Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player && configDataMajorBattleFieldGridEffectInfo.Type == MajorBattleFieldGridEffectType.MajorBattleFieldGridEffectType_CaptureSupplyDelta && configDataMajorBattleFieldGridEffectInfo.Conditions.All((MajorBattleFieldEventConditionItem p4) => _0024bac(p1, p4, grid.GridId)))
			{
				num += configDataMajorBattleFieldGridEffectInfo.P1;
			}
		}
		return (int)Math.Max(-p1.MaxSupply, Math.Min(p1.MaxSupply, num));
	}

	public long _0024jDe(int p1)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo != null)
		{
			return _0024eac(majorBattleFieldRunInfo);
		}
		return 0L;
	}

	private long _0024eac(MajorBattleFieldRunInfo p1)
	{
		ConfigDataMajorBattleFieldEntryInfo entry = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId);
		long num = ((long)p1.CommanderCharIds.Count + (long)p1.DeputyCharIds.Count) * entry.SingleSupplyCost;
		SupplyExtraCostItem supplyExtraCostItem = entry.BattleSupplyExtraCost.FirstOrDefault((SupplyExtraCostItem supplyExtraCostItem2) => supplyExtraCostItem2.Count == p1.DeputyCharIds.Count - entry.MinDeputyCount);
		if (p1.DeputyCharIds.Count >= entry.MinDeputyCount && supplyExtraCostItem != null && supplyExtraCostItem.Cost >= 0)
		{
			num += supplyExtraCostItem.Cost;
		}
		foreach (int commanderCharId in p1.CommanderCharIds)
		{
			int num2 = _0024Aac(p1.EntryId, commanderCharId, MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_DaySupplyCostDelta);
			num += num2;
		}
		return Math.Max(0L, num);
	}

	private void _0024PAc(MajorBattleFieldRunInfo p1, int p2, MajorBattleFieldInitialOwner p3, MajorBattleFieldOperationResultInfo p4, int p5 = 0)
	{
		MajorBattleFieldGridInfo majorBattleFieldGridInfo = p1.Grids.get_Item(p2);
		if (majorBattleFieldGridInfo.Owner != p3)
		{
			p4.GridOwnerChanges.Add(new MajorBattleFieldGridOwnerChangeInfo
			{
				GridId = p2,
				OldOwner = majorBattleFieldGridInfo.Owner,
				NewOwner = p3,
				EventId = p5
			});
			m_dcBase._0024EdE(p1.EntryId, p2, p3);
		}
	}

	private bool _0024fac(MajorBattleFieldRunInfo p1, int p2, out bool p3, out int p4)
	{
		p3 = false;
		ConfigDataMajorBattleFieldEventInfo configDataMajorBattleFieldEventInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEventInfo(p2);
		if (configDataMajorBattleFieldEventInfo == null || configDataMajorBattleFieldEventInfo.EntryId != p1.EntryId)
		{
			p4 = 16201;
			return false;
		}
		p4 = 0;
		p3 = configDataMajorBattleFieldEventInfo.Conditions.All((MajorBattleFieldEventConditionItem p5) => _0024bac(p1, p5));
		return true;
	}

	private bool _0024Fac(MajorBattleFieldRunInfo p1, int p2, MajorBattleFieldOperationResultInfo p3, out int p4)
	{
		ConfigDataMajorBattleFieldEventInfo configDataMajorBattleFieldEventInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEventInfo(p2);
		ConfigDataMajorBattleFieldEventEffectInfo configDataMajorBattleFieldEventEffectInfo = ((configDataMajorBattleFieldEventInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEventEffectInfo(configDataMajorBattleFieldEventInfo.EffectId));
		if (configDataMajorBattleFieldEventEffectInfo == null)
		{
			p4 = 16201;
			return false;
		}
		p3 = p3 ?? new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1.EntryId
		};
		switch (configDataMajorBattleFieldEventEffectInfo.Type)
		{
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_RouteChange:
		{
			if (configDataMajorBattleFieldEventEffectInfo.P2 != 1 && configDataMajorBattleFieldEventEffectInfo.P2 != 2)
			{
				p4 = 16201;
				return false;
			}
			p1.Routes.TryGetValue(configDataMajorBattleFieldEventEffectInfo.P1, out var value3);
			if (!_0024YZB(p1, configDataMajorBattleFieldEventEffectInfo.P1, configDataMajorBattleFieldEventEffectInfo.P2 == 1, out p4))
			{
				return false;
			}
			p1.Routes.TryGetValue(configDataMajorBattleFieldEventEffectInfo.P1, out var value4);
			p3.RouteChanges.Add(new MajorBattleFieldRouteChangeInfo
			{
				RouteId = configDataMajorBattleFieldEventEffectInfo.P1,
				EventId = p2,
				OldDirection = value3,
				NewDirection = value4
			});
			break;
		}
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_RouteModify:
		{
			if (!p1.Routes.ContainsKey(configDataMajorBattleFieldEventEffectInfo.P1))
			{
				p4 = 16221;
				return false;
			}
			MajorBattleFieldRouteConnectivityConfig majorBattleFieldRouteConnectivityConfig = p1.Routes.get_Item(configDataMajorBattleFieldEventEffectInfo.P1);
			m_dcBase._0024HdE(p1.EntryId, configDataMajorBattleFieldEventEffectInfo.P1, (MajorBattleFieldRouteConnectivityConfig)configDataMajorBattleFieldEventEffectInfo.P2);
			if (majorBattleFieldRouteConnectivityConfig != p1.Routes.get_Item(configDataMajorBattleFieldEventEffectInfo.P1))
			{
				p3.RouteChanges.Add(new MajorBattleFieldRouteChangeInfo
				{
					RouteId = configDataMajorBattleFieldEventEffectInfo.P1,
					EventId = p2,
					OldDirection = majorBattleFieldRouteConnectivityConfig,
					NewDirection = p1.Routes.get_Item(configDataMajorBattleFieldEventEffectInfo.P1)
				});
			}
			break;
		}
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_EnemyRemove:
		{
			if (p1.Enemies.TryGetValue(configDataMajorBattleFieldEventEffectInfo.P1, out var value2) && !value2.IsDefeated)
			{
				int gridId = value2.GridId;
				m_dcBase._0024xCE(p1.EntryId, configDataMajorBattleFieldEventEffectInfo.P1);
				p3.EnemyChanges.Add(new MajorBattleFieldEnemyChangeInfo
				{
					EventId = p2,
					EnemyId = configDataMajorBattleFieldEventEffectInfo.P1,
					OldGridId = gridId,
					NewGridId = 0
				});
			}
			break;
		}
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_GridOwnerChange:
			_0024PAc(p1, configDataMajorBattleFieldEventEffectInfo.P1, (MajorBattleFieldInitialOwner)configDataMajorBattleFieldEventEffectInfo.P2, p3, p2);
			break;
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_EnemySpawn:
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_EnemyMove:
		{
			bool flag = configDataMajorBattleFieldEventEffectInfo.Type == MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_EnemySpawn;
			int destination = (flag ? configDataMajorBattleFieldEventEffectInfo.P2 : configDataMajorBattleFieldEventEffectInfo.P3);
			bool flag2 = p1.Enemies.TryGetValue(configDataMajorBattleFieldEventEffectInfo.P1, out var value);
			if (ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEnemyUnitInfo(configDataMajorBattleFieldEventEffectInfo.P1) == null || !p1.Grids.ContainsKey(destination))
			{
				p4 = 16201;
				return false;
			}
			if ((flag & flag2) || (!flag && (!flag2 || value.IsDefeated || value.GridId != configDataMajorBattleFieldEventEffectInfo.P2 || configDataMajorBattleFieldEventEffectInfo.P2 == destination)) || p1.Teams.Values.Any((MajorBattleFieldTeamInfo majorBattleFieldTeamInfo) => majorBattleFieldTeamInfo.IsDeployed && majorBattleFieldTeamInfo.GridId == destination) || p1.Enemies.Values.Any((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo) => !majorBattleFieldEnemyInfo.IsDefeated && majorBattleFieldEnemyInfo.GridId == destination))
			{
				p4 = 16221;
				return false;
			}
			int oldGridId = ((!flag) ? value.GridId : 0);
			MajorBattleFieldInitialOwner owner = p1.Grids.get_Item(destination).Owner;
			if (flag)
			{
				m_dcBase._0024fdE(p1.EntryId, configDataMajorBattleFieldEventEffectInfo.P1, destination);
			}
			else
			{
				m_dcBase._0024FdE(p1.EntryId, configDataMajorBattleFieldEventEffectInfo.P1, destination);
			}
			if (owner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy)
			{
				p3.GridOwnerChanges.Add(new MajorBattleFieldGridOwnerChangeInfo
				{
					GridId = destination,
					OldOwner = owner,
					NewOwner = MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy,
					EventId = p2
				});
			}
			p3.EnemyChanges.Add(new MajorBattleFieldEnemyChangeInfo
			{
				EventId = p2,
				EnemyId = configDataMajorBattleFieldEventEffectInfo.P1,
				OldGridId = oldGridId,
				NewGridId = destination
			});
			break;
		}
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_GridEffectChange:
		{
			MajorBattleFieldGridInfo majorBattleFieldGridInfo = p1.Grids.get_Item(configDataMajorBattleFieldEventEffectInfo.P1);
			if (configDataMajorBattleFieldEventEffectInfo.P3 == 2 && !majorBattleFieldGridInfo.StaticEffectIds.Contains(configDataMajorBattleFieldEventEffectInfo.P2))
			{
				p4 = 16221;
				return false;
			}
			if (configDataMajorBattleFieldEventEffectInfo.P3 == 1)
			{
				m_dcBase._0024idE(p1.EntryId, majorBattleFieldGridInfo.GridId, configDataMajorBattleFieldEventEffectInfo.P2);
			}
			else
			{
				m_dcBase._0024IdE(p1.EntryId, majorBattleFieldGridInfo.GridId, configDataMajorBattleFieldEventEffectInfo.P2);
			}
			_0024cac(p3, majorBattleFieldGridInfo.GridId, new MajorBattleFieldGridEffectStateInfo
			{
				SourceGridId = majorBattleFieldGridInfo.GridId,
				GridEffectConfId = configDataMajorBattleFieldEventEffectInfo.P2
			}, p4: false, configDataMajorBattleFieldEventEffectInfo.P3 == 1);
			break;
		}
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_SupplyChange:
			m_dcBase._0024edE(p1.EntryId, configDataMajorBattleFieldEventEffectInfo.P1);
			break;
		default:
			p4 = 16201;
			return false;
		case MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_Dialog:
			break;
		}
		_0024Cac(p1, p3);
		p4 = 0;
		return true;
	}

	private void _0024gac(MajorBattleFieldRunInfo p1, MajorBattleFieldOperationResultInfo p2)
	{
		p2 = p2 ?? new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1.EntryId
		};
		foreach (int item in (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEventInfo()
			select keyValuePair.Value into configDataMajorBattleFieldEventInfo
			where configDataMajorBattleFieldEventInfo.EntryId == p1.EntryId && !p1.CompletedEventIds.Contains(configDataMajorBattleFieldEventInfo.ID)
			select configDataMajorBattleFieldEventInfo.ID into result
			orderby result
			select result).ToList())
		{
			if (_0024fac(p1, item, out var p3, out var _) && p3)
			{
				MajorBattleFieldOperationResultInfo majorBattleFieldOperationResultInfo = new MajorBattleFieldOperationResultInfo
				{
					EntryId = p1.EntryId
				};
				if (!_0024Fac(p1, item, majorBattleFieldOperationResultInfo, out var p5))
				{
					_0024OrB("MajorBattleField MapEvent Rejected Stage=Execute EntryId={0} EventId={1} ErrorCode={2}", p1.EntryId, item, p5);
					continue;
				}
				m_dcBase._0024JdE(p1.EntryId, item);
				p2.GridOwnerChanges.AddRange(majorBattleFieldOperationResultInfo.GridOwnerChanges);
				p2.GridEffectChanges.AddRange(majorBattleFieldOperationResultInfo.GridEffectChanges);
				p2.EnemyChanges.AddRange(majorBattleFieldOperationResultInfo.EnemyChanges);
				p2.RouteChanges.AddRange(majorBattleFieldOperationResultInfo.RouteChanges);
				p2.TriggeredEventIds.Add(item);
				_0024OrB("MajorBattleField MapEvent Applied EntryId={0} EventId={1} Day={2} Supply={3}", p1.EntryId, item, p1.Day, p1.Supply);
			}
		}
		_0024Cac(p1, p2);
	}

	private bool _0024Gac(int p1, List<int> p2, List<int> p3, List<int> p4, HashSet<int> p5, out int p6)
	{
		p6 = 0;
		ConfigDataCommonEffectInfo configDataCommonEffectInfo = ConfigDataLoader.Instance.GetConfigDataCommonEffectInfo(p1);
		if (p2 == null || p3 == null || p4 == null || configDataCommonEffectInfo == null)
		{
			p6 = 16201;
			return false;
		}
		if (configDataCommonEffectInfo.Type == AffixType.AffixType_EventTrigger)
		{
			p4.AddRange(configDataCommonEffectInfo.ParamList);
			return true;
		}
		if (!p5.Add(p1))
		{
			return true;
		}
		if (configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Side || configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Both)
		{
			foreach (int param in configDataCommonEffectInfo.ParamList)
			{
				if (!p2.Contains(param))
				{
					p2.Add(param);
				}
			}
		}
		if (configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Enemy || configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Both)
		{
			foreach (int param2 in configDataCommonEffectInfo.ParamList)
			{
				if (!p3.Contains(param2))
				{
					p3.Add(param2);
				}
			}
		}
		return true;
	}

	public bool _0024Sie(int p1, out int p2)
	{
		return _0024QOE(p1, p2: false, out p2);
	}

	public bool _0024QOE(int p1, bool p2, out int p3)
	{
		if (m_dcBase._0024VCE(p1) == null)
		{
			p3 = 16202;
			return false;
		}
		if (p2)
		{
			foreach (int item in (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo()
				select keyValuePair.Value into configDataMajorBattleFieldAnecdoteInfo
				where configDataMajorBattleFieldAnecdoteInfo.EntryId == p1 && configDataMajorBattleFieldAnecdoteInfo.AchievementIds != null
				select configDataMajorBattleFieldAnecdoteInfo).SelectMany((ConfigDataMajorBattleFieldAnecdoteInfo configDataMajorBattleFieldAnecdoteInfo) => configDataMajorBattleFieldAnecdoteInfo.AchievementIds).Distinct())
			{
				m_compBattleBase._0024zKd(item);
			}
			m_dcBase._0024ddE(p1);
			_0024ZZB(p1);
		}
		m_dcBase._0024wCE(p1);
		p3 = 0;
		return true;
	}

	public bool _0024tie(int p1, int p2, bool p3, out int p4)
	{
		if (m_dcBase._0024VCE(p1) == null || !ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo().Any((KeyValuePair<int, ConfigDataMajorBattleFieldAnecdoteInfo> keyValuePair) => keyValuePair.Value.EntryId == p1 && keyValuePair.Value.AchievementIds.Contains(p2)))
		{
			p4 = 4002;
			return false;
		}
		if (p3)
		{
			m_compBattleBase._0024YKd(p2);
		}
		else
		{
			m_compBattleBase._0024zKd(p2);
		}
		p4 = 0;
		return true;
	}

	public bool _0024Tie(int p1, int p2, out int p3)
	{
		p3 = 0;
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p3 = 16204;
			return false;
		}
		if (p2 < 0 || p2 > majorBattleFieldRunInfo.MaxSupply)
		{
			p3 = 4002;
			return false;
		}
		m_dcBase._0024edE(p1, p2 - majorBattleFieldRunInfo.Supply);
		return true;
	}

	public bool _0024uie(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			p4 = 16204;
			return false;
		}
		if (!majorBattleFieldRunInfo.Teams.ContainsKey(p2))
		{
			p4 = 16207;
			return false;
		}
		if (p3 < 0)
		{
			p4 = 4002;
			return false;
		}
		m_dcBase._0024WCE(p1, p2, p3);
		return true;
	}

	public bool _0024Uie(int p1, int p2, out int p3)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		p3 = 16204;
		if (majorBattleFieldRunInfo == null)
		{
			return false;
		}
		ConfigDataMajorBattleFieldEventInfo configDataMajorBattleFieldEventInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEventInfo(p2);
		if (configDataMajorBattleFieldEventInfo == null || configDataMajorBattleFieldEventInfo.EntryId != p1)
		{
			p3 = 4002;
			return false;
		}
		MajorBattleFieldOperationResultInfo p4 = new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1
		};
		if (!_0024Fac(majorBattleFieldRunInfo, p2, p4, out p3))
		{
			return false;
		}
		m_dcBase._0024JdE(p1, p2);
		_0024OrB("MajorBattleField GM ExecuteEvent EntryId={0} EventId={1}", p1, p2);
		return true;
	}

	public bool _0024vie(int p1, int p2, int p3, bool p4, out int p5)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		p5 = 16204;
		if (majorBattleFieldRunInfo == null)
		{
			return false;
		}
		if (majorBattleFieldRunInfo.Enemies.ContainsKey(p2) == p4)
		{
			p5 = 16221;
			return false;
		}
		if (p4)
		{
			if (ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEnemyUnitInfo(p2) == null || !majorBattleFieldRunInfo.Grids.ContainsKey(p3))
			{
				p5 = 4002;
				return false;
			}
			if (majorBattleFieldRunInfo.Teams.Values.Any((MajorBattleFieldTeamInfo majorBattleFieldTeamInfo) => majorBattleFieldTeamInfo.IsDeployed && majorBattleFieldTeamInfo.GridId == p3) || majorBattleFieldRunInfo.Enemies.Values.Any((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo) => !majorBattleFieldEnemyInfo.IsDefeated && majorBattleFieldEnemyInfo.GridId == p3))
			{
				p5 = 16221;
				return false;
			}
			m_dcBase._0024fdE(p1, p2, p3);
		}
		else
		{
			m_dcBase._0024xCE(p1, p2);
		}
		_0024Cac(majorBattleFieldRunInfo, new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1
		});
		p5 = 0;
		_0024OrB("MajorBattleField GM ChangeEnemy EntryId={0} EnemyId={1} GridId={2} Add={3}", p1, p2, p3, p4);
		return true;
	}

	public bool _0024Vie(int p1, int p2, int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		p4 = 16204;
		if (majorBattleFieldRunInfo == null)
		{
			return false;
		}
		if (p3 <= 0 || !majorBattleFieldRunInfo.Grids.ContainsKey(p3) || !majorBattleFieldRunInfo.Enemies.TryGetValue(p2, out var value) || value.IsDefeated)
		{
			p4 = 4002;
			return false;
		}
		if (value.GridId == p3)
		{
			p4 = 0;
			return true;
		}
		if (majorBattleFieldRunInfo.Teams.Values.Any((MajorBattleFieldTeamInfo majorBattleFieldTeamInfo) => majorBattleFieldTeamInfo.IsDeployed && majorBattleFieldTeamInfo.GridId == p3) || majorBattleFieldRunInfo.Enemies.Values.Any((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo) => !majorBattleFieldEnemyInfo.IsDefeated && majorBattleFieldEnemyInfo.GridId == p3))
		{
			p4 = 16221;
			return false;
		}
		int gridId = value.GridId;
		m_dcBase._0024FdE(p1, p2, p3);
		_0024Cac(majorBattleFieldRunInfo, new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1
		});
		p4 = 0;
		_0024OrB("MajorBattleField GM MoveEnemy EntryId={0} EnemyId={1} OldGridId={2} GridId={3}", p1, p2, gridId, p3);
		return true;
	}

	public bool _0024wie(int p1, int p2, bool p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		p4 = 16204;
		if (majorBattleFieldRunInfo == null)
		{
			return false;
		}
		if (!_0024YZB(majorBattleFieldRunInfo, p2, p3, out p4))
		{
			return false;
		}
		_0024OrB("MajorBattleField GM ChangeRoute EntryId={0} RouteId={1} Add={2}", p1, p2, p3);
		return true;
	}

	public bool _0024rOE(int p1, int p2, int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		p4 = 16204;
		if (majorBattleFieldRunInfo == null)
		{
			return false;
		}
		p4 = 4002;
		if (!majorBattleFieldRunInfo.Teams.ContainsKey(p2) || !majorBattleFieldRunInfo.Teams.get_Item(p2).IsDeployed || !majorBattleFieldRunInfo.Grids.ContainsKey(p3))
		{
			return false;
		}
		if (majorBattleFieldRunInfo.Teams.Values.Any((MajorBattleFieldTeamInfo majorBattleFieldTeamInfo) => majorBattleFieldTeamInfo.TeamId != p2 && majorBattleFieldTeamInfo.IsDeployed && majorBattleFieldTeamInfo.GridId == p3) || majorBattleFieldRunInfo.Enemies.Values.Any((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo) => !majorBattleFieldEnemyInfo.IsDefeated && majorBattleFieldEnemyInfo.GridId == p3))
		{
			p4 = 16221;
			return false;
		}
		m_dcBase._0024BpE(p1, p2, p3);
		m_dcBase._0024EdE(p1, p3, MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player);
		_0024Cac(majorBattleFieldRunInfo, new MajorBattleFieldOperationResultInfo
		{
			EntryId = p1
		});
		p4 = 0;
		return true;
	}

	public bool _0024Wie(int p1, int p2, int p3, out int p4)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		p4 = 16204;
		if (majorBattleFieldRunInfo == null)
		{
			return false;
		}
		if (p3 < 1 || p3 > 3 || !majorBattleFieldRunInfo.Routes.ContainsKey(p2))
		{
			p4 = 4002;
			return false;
		}
		m_dcBase._0024HdE(p1, p2, (MajorBattleFieldRouteConnectivityConfig)p3);
		p4 = 0;
		_0024OrB("MajorBattleField GM RouteDirection EntryId={0} RouteId={1} Direction={2}", p1, p2, p3);
		return true;
	}

	protected void _0024hac(List<ObjectGameEvent> p1)
	{
		foreach (ObjectGameEvent item in p1)
		{
			try
			{
				_0024inb._0024StD(item);
			}
			catch (Exception ex)
			{
				_0024qrB("MajorBattleField task notification failed: {0}", ex);
			}
		}
	}

	[Conditional("CODEX_AUTOTEST")]
	protected void _0024Hac(int p1, int p2, List<BagItem> p3, IGamePlayerCompBagBase p4)
	{
	}

	[Conditional("CODEX_AUTOTEST")]
	protected void _0024iac(string p1, object p2)
	{
	}

	private static void _0024Iac(List<ObjectGameEvent> p1, GameEventIdDefine p2, params int[] p3)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(p2, p3.Length);
		for (int i = 0; i < p3.Length; i++)
		{
			objectGameEvent._0024iHb(i, p3[i]);
		}
		p1.Add(objectGameEvent);
	}

	private static void _0024jac(int p1, List<ObjectGameEvent> p2)
	{
		_0024Iac(p2, GameEventIdDefine.MajorBattleFieldOccupiedGridCountChanged, p1);
	}

	private void _0024Jac(MajorBattleFieldEntryInfo p1, int p2, int p3, List<ObjectGameEvent> p4, MajorBattleFieldOperationResultInfo p5)
	{
		MajorBattleFieldRunInfo currentRun = p1.CurrentRun;
		_0024PAc(currentRun, p3, MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player, p5);
		_0024Iac(p4, GameEventIdDefine.MajorBattleFieldTargetOccupied, p1.EntryId, p3, currentRun.Day, currentRun.Difficulty);
		_0024jac(p1.EntryId, p4);
		int num = _0024Dac(currentRun, p2, p3);
		m_dcBase._0024edE(currentRun.EntryId, num);
		_0024OrB("MajorBattleField Capture Applied EntryId={0} TeamId={1} GridId={2} RequestedSupplyDelta={3} SupplyAfter={4}", p1.EntryId, p2, p3, num, currentRun.Supply);
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId);
		if (p3 == ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapInfo(configDataMajorBattleFieldEntryInfo.MapId).TargetGridId && !currentRun.IsFinish)
		{
			m_dcBase._0024DdE(p1.EntryId);
			_0024OrB("MajorBattleField RunCompleted Applied EntryId={0} Day={1} Difficulty={2}", p1.EntryId, currentRun.Day, currentRun.Difficulty);
			_0024Iac(p4, GameEventIdDefine.MajorBattleFieldRunWon, p1.EntryId, currentRun.Day, currentRun.Difficulty);
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_MajorBattleField;
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		return null;
	}

	public BattleBase _0024tld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		return new Battle4MajorBattleField(p2);
	}

	public void _0024Tld(BattleType p1)
	{
	}

	public void _0024uld(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	public BattleCamp _0024Uld(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024vld(BattleType p1)
	{
		return false;
	}

	public bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		p3 = 1086;
		return false;
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		p3 = 1086;
		return false;
	}

	public void _0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		int p6 = m_compBattleBase._0024KKd(0);
		int p7 = m_compBattleBase._0024KKd(1);
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024PDe(p6, p7);
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p6);
		if (p1 != BattleType.BattleType_MajorBattleField || majorBattleFieldTeamInfo == null || configDataMajorBattleFieldEntryInfo == null)
		{
			return;
		}
		int val = Math.Max(1, Math.Min(10000, configDataMajorBattleFieldEntryInfo.BattleHpInheritMinPercent));
		foreach (KeyValuePair<int, int> item in majorBattleFieldTeamInfo.CharHpRemainPercent)
		{
			if (item.Key == majorBattleFieldTeamInfo.CommanderCharId || majorBattleFieldTeamInfo.DeputyCharIds.Contains(item.Key))
			{
				p3.set_Item(item.Key, Math.Max(val, Math.Min(10000, item.Value)));
			}
		}
	}

	public void _0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	public void _0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	public void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (_0024kac(out var p5, out var p6, out var _))
		{
			p3.AddRange(p5);
			p4.AddRange(p6);
		}
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		_0024kac(out var _, out var _, out var p4);
		return p4;
	}

	private bool _0024kac(out List<int> p1, out List<int> p2, out List<int> p3)
	{
		int p4 = m_compBattleBase._0024KKd(0);
		int p5 = m_compBattleBase._0024KKd(1);
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p4);
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024PDe(p4, p5);
		p1 = new List<int>();
		p2 = new List<int>();
		p3 = new List<int>();
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_MajorBattleField || majorBattleFieldRunInfo == null || majorBattleFieldTeamInfo == null || majorBattleFieldTeamInfo.BattleInfo == null || !_0024uZB(majorBattleFieldRunInfo, p5, majorBattleFieldTeamInfo.BattleInfo.TargetGridId, p1, p2, p3, out var _))
		{
			p1.Clear();
			p2.Clear();
			p3.Clear();
			return false;
		}
		return true;
	}
}
