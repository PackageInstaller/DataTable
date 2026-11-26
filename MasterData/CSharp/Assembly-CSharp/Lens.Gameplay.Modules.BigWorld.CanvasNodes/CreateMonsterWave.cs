using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建波次怪物(Ex)")]
[Name("创建波次怪物(Ex)", 0)]
public class CreateMonsterWave : ActionTask
{
	private int m_waveIndex;

	private int m_subWaveIndex;

	private List<EntityManager.CreateMonsterData> m_createMonsterData = new List<EntityManager.CreateMonsterData>();

	private int m_waveCount;

	private List<List<int>> m_waveList = new List<List<int>>();

	private List<int> m_waveMonsterEntityIds = new List<int>();

	private TDEnemyDebugFormation formation;

	private bool m_readyWaveCount;

	private float[] m_timeRecord = new float[2];

	private float m_leftTime;

	private float m_subLeftTime;

	private Dictionary<int, List<int>> m_createMonsterDataDic = new Dictionary<int, List<int>>();

	private List<List<int>> m_waveRecord = new List<List<int>>();

	private List<List<float>> m_waveMaxDpsRecord = new List<List<float>>();

	private List<List<int>> m_waveMaxDpsTime = new List<List<int>>();

	private int m_waveStartTime;

	private List<List<int>> m_formationList = new List<List<int>>();

	private VisualizeDebugSystem m_visualizeDebugSystem;

	private const string format = "波次{0},子波次{1},时间{2}";

	private const string recordTxtPath = "../../Config/battle/战斗模拟器dps记录{0}.txt";

	protected override string info => "创建波次怪物(Ex)";

	private BattleSimulatorManager m_battleSimulator => BattleSimulatorManager.instance;

	protected override void OnExecute()
	{
		EntityManager.AddOnEntityDeadHandler(onMonsterDying);
		m_waveCount = 1;
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		if (m_battleSimulator.useConfigWave)
		{
			OnExecuteWithConfig();
		}
		else
		{
			OnExecuteNonConfig();
		}
		for (int i = 0; i < m_createMonsterData.Count; i++)
		{
			SkillCDManager.ClearCD((ulong)m_createMonsterData.get_Item(i).guid);
			battleFieldEntity.CreateMonster(m_createMonsterData.get_Item(i), MonsterCreateEnd);
		}
		if (!m_battleSimulator.dpsRecord)
		{
			return;
		}
		m_visualizeDebugSystem = VisualizeDebugSystem.GetInstance();
		if (m_visualizeDebugSystem != null)
		{
			if (!m_visualizeDebugSystem.GetActionActive("DisplayDPSPanelAction"))
			{
				m_visualizeDebugSystem.SetActionActive("DisplayDPSPanelAction", _active: true);
			}
			else
			{
				DPSRecordManager.ClearRecord();
			}
		}
	}

	private void OnExecuteWithConfig()
	{
		m_subWaveIndex = m_battleSimulator.startSubWave;
		if (m_battleSimulator.isRandomWave)
		{
			System.Random random = new System.Random();
			m_waveIndex = random.Next(m_battleSimulator.startWave, m_battleSimulator.startWave + m_battleSimulator.waveCount);
		}
		else
		{
			m_waveIndex = m_battleSimulator.startWave;
		}
		formation = TDEnemyDebugFormationTable.GetData(m_waveIndex, m_subWaveIndex);
		if (formation == null)
		{
			MJLog.LogError("没有这个波次ID的配置啊 波次ID为:{0},小波次ID为:{1}", m_waveIndex, m_subWaveIndex);
			EndAction(success: false);
			return;
		}
		RefreshFormation();
		RefreshWaveTimeData();
		m_waveList = formation.GetMonsterList();
		for (int i = 0; i < m_waveList.Count; i++)
		{
			EntityManager.CreateMonsterData item = new EntityManager.CreateMonsterData
			{
				configID = m_waveList.get_Item(i).get_Item(0),
				lv = m_waveList.get_Item(i).get_Item(1),
				waveId = m_waveIndex,
				campType = ECampType.Monster
			};
			m_createMonsterData.Add(item);
		}
	}

	private void OnExecuteNonConfig()
	{
		m_waveIndex = 1;
		m_subWaveIndex = 1;
		List<EntityManager.CreateMonsterData> debugMonsterList = BattleSimulatorManager.instance.debugMonsterList;
		for (int i = 0; i < debugMonsterList.Count; i++)
		{
			CacheWaves(debugMonsterList.get_Item(i).waveId, debugMonsterList.get_Item(i).subWaveId);
			int key = (debugMonsterList.get_Item(i).waveId << 16) | debugMonsterList.get_Item(i).subWaveId;
			if (m_createMonsterDataDic.ContainsKey(key))
			{
				m_createMonsterDataDic.get_Item(key).Add(i);
			}
			else
			{
				List<int> list = new List<int>();
				list.Add(i);
				m_createMonsterDataDic.Add(key, list);
			}
			if (debugMonsterList.get_Item(i).waveId == m_waveIndex && debugMonsterList.get_Item(i).subWaveId == m_subWaveIndex)
			{
				m_createMonsterData.Add(debugMonsterList.get_Item(i));
			}
		}
	}

	private void MonsterCreateEnd(EntityHandle entity)
	{
		entity.GetEntity<MonsterEntity>().data.SetIsLocalLogic(flag: true);
		m_waveMonsterEntityIds.Add(entity.entity.data.entityId);
	}

	private void TryDoNextWave()
	{
		if ((m_waveCount >= m_battleSimulator.waveCount && m_battleSimulator.waveCount > 0) || (m_battleSimulator.waveCount == 0 && !m_battleSimulator.useConfigWave))
		{
			EndAction();
			return;
		}
		DpsRecord();
		m_createMonsterData.Clear();
		if (m_battleSimulator.useConfigWave)
		{
			m_subWaveIndex++;
			formation = TDEnemyDebugFormationTable.GetData(m_waveIndex, m_subWaveIndex);
			if (formation == null)
			{
				if (m_readyWaveCount)
				{
					EndAction();
					return;
				}
				m_subWaveIndex = 0;
				RefreshWaveIndex();
				m_readyWaveCount = true;
				TryDoNextWave();
				return;
			}
			RefreshFormation();
			RefreshWaveTimeData();
			m_waveCount += (m_readyWaveCount ? 1 : 0);
			m_readyWaveCount = false;
			m_waveList = formation.GetMonsterList();
			for (int i = 0; i < m_waveList.Count; i++)
			{
				EntityManager.CreateMonsterData item = new EntityManager.CreateMonsterData
				{
					configID = m_waveList.get_Item(i).get_Item(0),
					lv = m_waveList.get_Item(i).get_Item(1),
					waveId = m_waveIndex,
					campType = ECampType.Monster
				};
				m_createMonsterData.Add(item);
			}
		}
		else
		{
			m_subWaveIndex++;
			if (m_subWaveIndex > m_waveRecord.get_Item(m_waveIndex - 1).Count)
			{
				m_waveIndex++;
				m_subWaveIndex = 1;
				if (m_waveIndex > m_waveRecord.Count)
				{
					m_waveCount++;
					m_waveIndex = 1;
				}
			}
			int key = (m_waveIndex << 16) | m_subWaveIndex;
			List<EntityManager.CreateMonsterData> debugMonsterList = BattleSimulatorManager.instance.debugMonsterList;
			List<int> list = m_createMonsterDataDic.get_Item(key);
			for (int j = 0; j < list.Count; j++)
			{
				m_createMonsterData.Add(debugMonsterList.get_Item(list.get_Item(j)));
			}
		}
		for (int k = 0; k < m_createMonsterData.Count; k++)
		{
			SkillCDManager.ClearCD((ulong)m_createMonsterData.get_Item(k).guid);
			ownerSystem.entity.GetEntity<BattleFieldEntity>().CreateMonster(m_createMonsterData.get_Item(k), MonsterCreateEnd);
		}
	}

	private void onMonsterDying(EntityHandle entity)
	{
		if (m_waveMonsterEntityIds.Contains(entity.entity.data.entityId))
		{
			m_waveMonsterEntityIds.Remove(entity.entity.data.entityId);
			EntityManager.RemoveEntityWithEntityId(entity.entity.data.entityId);
			if (m_waveMonsterEntityIds.Count <= 0)
			{
				TryDoNextWave();
			}
		}
	}

	public void ClearCurrWaveMonster()
	{
		if (m_waveMonsterEntityIds.Count > 0)
		{
			for (int num = m_waveMonsterEntityIds.Count - 1; num >= 0; num--)
			{
				EntityManager.RemoveEntityWithEntityId(m_waveMonsterEntityIds.get_Item(num));
			}
			m_waveMonsterEntityIds.Clear();
		}
	}

	protected override void OnUpdate()
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		if (m_leftTime > 0f)
		{
			m_leftTime -= battleFieldEntity.deltaTimeFrame;
		}
		if (m_subLeftTime > 0f)
		{
			m_subLeftTime -= battleFieldEntity.deltaTimeFrame;
		}
		if ((m_timeRecord[0] > 0f && m_leftTime < 0f) || (m_timeRecord[1] > 0f && m_subLeftTime < 0f))
		{
			if (m_timeRecord[0] > 0f && m_leftTime < 0f)
			{
				m_subWaveIndex = 0;
				RefreshWaveIndex();
				m_readyWaveCount = true;
			}
			ClearCurrWaveMonster();
			TryDoNextWave();
		}
	}

	private void CacheWaves(int waveId, int subWaveId)
	{
		if (waveId > m_waveRecord.Count)
		{
			for (int i = 0; i < waveId - m_waveRecord.Count; i++)
			{
				m_waveRecord.Add(new List<int>());
			}
		}
		if (subWaveId > m_waveRecord.get_Item(waveId - 1).Count)
		{
			for (int j = 0; j < subWaveId - m_waveRecord.get_Item(waveId - 1).Count; j++)
			{
				m_waveRecord.get_Item(waveId - 1).Add(0);
			}
		}
		m_waveRecord.get_Item(waveId - 1).get_Item(subWaveId - 1)++;
	}

	public void RefreshWaveIndex()
	{
		if (!m_battleSimulator.fixedWave)
		{
			if (m_battleSimulator.isRandomWave)
			{
				System.Random random = new System.Random();
				m_waveIndex = random.Next(m_battleSimulator.startWave, m_battleSimulator.startWave + m_battleSimulator.waveCount);
			}
			else
			{
				m_waveIndex++;
			}
		}
	}

	private void RefreshWaveTimeData()
	{
		TDEnemyDebugFormationTime data = TDBaseTable<TDEnemyDebugFormationTimeTable, TDEnemyDebugFormationTime, int>.GetData(m_waveIndex);
		m_timeRecord[1] = formation.wave_time;
		m_subLeftTime = m_timeRecord[1];
		if (m_readyWaveCount)
		{
			m_timeRecord[0] = ((data == null) ? (-1) : data.time);
			m_leftTime = m_timeRecord[0];
		}
	}

	private void RefreshFormation()
	{
		if (m_battleSimulator.useFormation)
		{
			m_formationList = formation.formation_list;
			BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
			int num = ((battleTeam.currentTeam.Count >= m_formationList.Count) ? battleTeam.currentTeam.Count : m_formationList.Count);
			for (int i = 0; i < num; i++)
			{
				int petId = ((i < m_formationList.Count) ? m_formationList.get_Item(i).get_Item(1) : 0);
				int heroId = ((i < m_formationList.Count) ? m_formationList.get_Item(i).get_Item(0) : 0);
				battleTeam.SetTeamInfo(i, petId, heroId);
			}
			if (AzurWorld.playerMgr.myPlayerUnitAdapter is SimulatorPlayerUnitAdapter simulatorPlayerUnitAdapter)
			{
				simulatorPlayerUnitAdapter.isCustom = true;
				simulatorPlayerUnitAdapter.isAutoFight = m_battleSimulator.isAutoFight;
				simulatorPlayerUnitAdapter.SwitchSimulatorFormation();
			}
		}
	}

	protected override void OnStop()
	{
		EntityManager.RemoveOnEntityDeadHandler(onMonsterDying);
		if (m_battleSimulator.dpsRecord)
		{
			DpsRecord();
			OutPutMaxDpsRecord();
			VisualizeDebugSystem instance = VisualizeDebugSystem.GetInstance();
			if (instance.GetActionActive("DisplayDPSPanelAction"))
			{
				instance.SetActionActive("DisplayDPSPanelAction", _active: false);
			}
		}
	}

	private void DpsRecord()
	{
		if (m_battleSimulator.dpsRecord && !m_readyWaveCount)
		{
			if (VisualizeDebugSystem.GetInstance().GetActionActive("DisplayDPSPanelAction"))
			{
				m_waveStartTime = DPSRecordManager.TempRecord();
			}
			if (m_battleSimulator.useConfigWave)
			{
				DpsRecordWithConfig();
			}
			else
			{
				DpsRecrodNonConfig();
			}
		}
	}

	private void DpsRecordWithConfig()
	{
		if (!m_battleSimulator.dpsRecord)
		{
			return;
		}
		if (m_waveMaxDpsRecord.Count == 0)
		{
			m_waveMaxDpsRecord.Add(new List<float>());
			m_waveMaxDpsTime.Add(new List<int>());
		}
		float avgDmgByTime = DPSRecordManager.GetAvgDmgByTime(m_waveStartTime);
		if (m_battleSimulator.fixedWave)
		{
			if (m_waveMaxDpsRecord.Count > 0)
			{
				int index = m_subWaveIndex - 1;
				if (avgDmgByTime > m_waveMaxDpsRecord.get_Item(0).get_Item(index))
				{
					m_waveMaxDpsRecord.get_Item(0).set_Item(index, avgDmgByTime);
					m_waveMaxDpsTime.get_Item(0).set_Item(index, m_waveStartTime);
				}
			}
			else
			{
				m_waveMaxDpsRecord.get_Item(0).Add(avgDmgByTime);
				m_waveMaxDpsTime.get_Item(0).Add(m_waveStartTime);
			}
		}
		else
		{
			m_waveMaxDpsRecord.get_Item(0).Add(avgDmgByTime);
			m_waveMaxDpsTime.get_Item(0).Add(m_waveStartTime);
		}
	}

	private void DpsRecrodNonConfig()
	{
		float avgDmgByTime = DPSRecordManager.GetAvgDmgByTime(m_waveStartTime);
		if (m_waveCount == 1)
		{
			if (m_waveIndex > m_waveMaxDpsRecord.Count)
			{
				m_waveMaxDpsRecord.Add(new List<float>());
				m_waveMaxDpsTime.Add(new List<int>());
			}
			m_waveMaxDpsRecord.get_Item(m_waveIndex - 1).Add(avgDmgByTime);
			m_waveMaxDpsTime.get_Item(m_waveIndex - 1).Add(m_waveStartTime);
		}
		else
		{
			int index = m_waveIndex - 1;
			int index2 = m_subWaveIndex - 1;
			if (avgDmgByTime > m_waveMaxDpsRecord.get_Item(index).get_Item(index2))
			{
				m_waveMaxDpsRecord.get_Item(index).set_Item(index2, avgDmgByTime);
				m_waveMaxDpsTime.get_Item(index).set_Item(index2, m_waveStartTime);
			}
		}
	}

	private void OutPutMaxDpsRecord()
	{
		double timeStamp = double.MinValue;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < m_waveMaxDpsTime.Count; i++)
		{
			for (int j = 0; j < m_waveMaxDpsTime.get_Item(i).Count; j++)
			{
				if (i == 0 && j == 0)
				{
					timeStamp = m_waveMaxDpsTime.get_Item(i).get_Item(j);
				}
				DPSRecordManager.EditorDpsRecordData dpsRecordByTime = DPSRecordManager.GetDpsRecordByTime(m_waveMaxDpsTime.get_Item(i).get_Item(j));
				if (i > 0 || j > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.AppendLine($"波次{i + 1},子波次{j + 1},时间{TimeUtility.GetTimeStringWithFormat(m_waveMaxDpsTime.get_Item(i).get_Item(j))}");
				DPSRecordManager.BuildRecord(dpsRecordByTime, stringBuilder);
			}
		}
		FileUtility.WriteTextFile(Path.GetFullPath(Path.Combine(Application.dataPath, string.Format("../../Config/battle/战斗模拟器dps记录{0}.txt", TimeUtility.GetTimeStringWithFormat(timeStamp, "yyyy-MM-dd_HH-mm-ss")))), stringBuilder.ToString());
	}
}
