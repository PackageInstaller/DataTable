using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Simulators;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class BattleSimulatorManager : SimulatorContextBase
{
	public int defaultHeroId = MyPlayerHelper.GetPlayerDefaultId();

	public bool useConfigWave;

	public bool isRandomWave;

	public bool fixedWave;

	public bool useFormation;

	public bool dpsRecord;

	public bool ignoreLevelPressure;

	public bool isAutoFight;

	public bool isNoTeam;

	public int waveCount;

	public int startWave;

	public int startSubWave;

	public bool isNoMainControl;

	private static BattleSimulatorManager m_instance;

	public BattleTeam battleTeam { get; }

	public BattleEnemy battleEnemy { get; } = new BattleEnemy();

	public List<EntityManager.CreateMonsterData> debugMonsterList { get; private set; } = new List<EntityManager.CreateMonsterData>();

	public static BattleSimulatorManager instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new BattleSimulatorManager();
			}
			return m_instance;
		}
	}

	public BattleSimulatorManager()
	{
		battleTeam = new BattleTeam();
	}

	public static void SetBattleSimulationMonsterList(List<EntityManager.CreateMonsterData> monsterList)
	{
		m_instance.debugMonsterList = monsterList;
	}

	public static void SetBattleSimulationInfo(bool isConfig, bool isRandom, bool isFixed, bool isFormation, bool isRecordDps, bool autoFight, int waveCount, int startWave, int startSubWave, bool ignoreLevelPressure)
	{
		m_instance.useConfigWave = isConfig;
		m_instance.isRandomWave = isRandom;
		m_instance.fixedWave = isFixed;
		m_instance.useFormation = isFormation;
		m_instance.dpsRecord = isRecordDps;
		m_instance.isAutoFight = autoFight;
		m_instance.waveCount = waveCount;
		m_instance.startWave = startWave;
		m_instance.startSubWave = startSubWave;
		m_instance.ignoreLevelPressure = ignoreLevelPressure;
	}

	public void ExitBattle()
	{
	}

	[BlackList]
	public static List<CellItemInfo> GetMountList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDMount> item in TDBaseTable<TDMountTable, TDMount, int>.GetInstance())
		{
			TDMount value = item.Value;
			string value2 = value.name.value;
			if (string.IsNullOrEmpty(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = value2
				});
			}
			else if (value2.Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = value2
				});
			}
			else if (value.id.ToString().Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = value2
				});
			}
		}
		return list;
	}
}
