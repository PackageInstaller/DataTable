using System;
using System.Collections.Generic;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class BattleEnemy
{
	private BattleEnemyData m_data = new BattleEnemyData();

	private const string SAVE_KEY_PREFIX = "battle_editor_";

	public BattleEnemyItem CreateEnemyItem(int id, int lv, int waveIndex, int subWaveIndex, int enemyPackId)
	{
		m_data.curGuid++;
		BattleEnemyItem battleEnemyItem = new BattleEnemyItem
		{
			guid = m_data.curGuid,
			enemyPackId = enemyPackId,
			enemyId = id,
			lv = lv,
			waveId = waveIndex,
			subWaveId = subWaveIndex
		};
		m_data.enemyDic.set_Item(m_data.curGuid, battleEnemyItem);
		if (!m_data.enemyDicByWave.ContainsKey(waveIndex))
		{
			m_data.enemyDicByWave.set_Item(waveIndex, new Dictionary<int, Dictionary<int, BattleEnemyItem>>());
		}
		if (!m_data.enemyDicByWave.get_Item(waveIndex).ContainsKey(subWaveIndex))
		{
			m_data.enemyDicByWave.get_Item(waveIndex).set_Item(subWaveIndex, new Dictionary<int, BattleEnemyItem>());
		}
		m_data.enemyDicByWave.get_Item(waveIndex).get_Item(subWaveIndex).set_Item(m_data.curGuid, battleEnemyItem);
		return battleEnemyItem;
	}

	public void DeleteEnemyItem(int guid, int waveIndex, int subWaveIndex)
	{
		m_data.enemyDic.Remove(guid);
		if (m_data.enemyDicByWave.ContainsKey(waveIndex) && m_data.enemyDicByWave.get_Item(waveIndex).ContainsKey(subWaveIndex))
		{
			m_data.enemyDicByWave.get_Item(waveIndex).get_Item(subWaveIndex).Remove(guid);
		}
	}

	public void DeleteEnemyByWave(int waveIndex, int subWaveIndex = -1)
	{
		if (waveIndex <= 0 || !m_data.enemyDicByWave.ContainsKey(waveIndex) || (subWaveIndex > 0 && !m_data.enemyDicByWave.get_Item(waveIndex).ContainsKey(subWaveIndex)))
		{
			return;
		}
		if (subWaveIndex > 0)
		{
			Dictionary<int, BattleEnemyItem> dictionary = m_data.enemyDicByWave.get_Item(waveIndex).get_Item(subWaveIndex);
			m_data.enemyDicByWave.get_Item(waveIndex).Remove(subWaveIndex);
			{
				foreach (KeyValuePair<int, BattleEnemyItem> item in dictionary)
				{
					m_data.enemyDic.Remove(item.Key);
				}
				return;
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Dictionary<int, BattleEnemyItem>> item2 in m_data.enemyDicByWave.get_Item(waveIndex))
		{
			foreach (KeyValuePair<int, BattleEnemyItem> item3 in item2.Value)
			{
				list.Add(item3.Key);
			}
		}
		foreach (int item4 in list)
		{
			m_data.enemyDic.Remove(item4);
		}
		m_data.enemyDicByWave.Remove(waveIndex);
	}

	public Dictionary<int, BattleEnemyItem> SetEnemyData(Dictionary<int, BattleEnemyItem> battleEnemyItems, BattleSetPosInfo[] setPosInfos)
	{
		for (int i = 0; i < setPosInfos.Length; i++)
		{
			int key = i + 1;
			if (battleEnemyItems.ContainsKey(key))
			{
				battleEnemyItems.get_Item(key).setPosInfo = setPosInfos[i];
			}
		}
		return battleEnemyItems;
	}

	public BattleSetPosInfo CreateEnemySetInfo(int index, Vector3 pos, Quaternion rot)
	{
		return new BattleSetPosInfo
		{
			index = index,
			pos = pos,
			rot = rot
		};
	}

	public void ResetEnemySetInfo()
	{
		foreach (KeyValuePair<int, BattleEnemyItem> item in m_data.enemyDic)
		{
			item.Value.setPosInfo = null;
		}
	}

	public Dictionary<int, BattleEnemyItem> GetEnemyDic()
	{
		return m_data.enemyDic;
	}

	public Dictionary<int, Dictionary<int, Dictionary<int, BattleEnemyItem>>> GetEnemyDicByWave()
	{
		return m_data.enemyDicByWave;
	}

	public void SaveCurEnemy(int index)
	{
		string key = "battle_editor_" + index;
		string value = JsonUtility.ToJson(ConvertToSerializableData(m_data));
		PlayerPrefsUtility.SetString(key, value, forceNoEncrypt: true);
		PlayerPrefsUtility.Save();
	}

	public BattleEnemyData LoadEnemy(int index)
	{
		string key = "battle_editor_" + index;
		if (PlayerPrefsUtility.HasKey(key))
		{
			string json = PlayerPrefsUtility.GetString(key, string.Empty, forceNoEncrypt: true);
			try
			{
				SerializableBattleEnemyData serializableData = JsonUtility.FromJson<SerializableBattleEnemyData>(json);
				return ConvertToBattleEnemyData(serializableData) ?? new BattleEnemyData();
			}
			catch (Exception)
			{
				return new BattleEnemyData();
			}
		}
		return new BattleEnemyData();
	}

	public void ResetLoadEnemy(int index)
	{
		foreach (int item in new List<int>(m_data.enemyDic.Keys))
		{
			DeleteEnemyItem(item, 1, 1);
		}
		m_data.enemyDic.Clear();
		BattleEnemyData battleEnemyData = LoadEnemy(index);
		m_data.curGuid = battleEnemyData.curGuid;
		m_data.enemyDic = battleEnemyData.enemyDic;
		m_data.enemyDicByWave = battleEnemyData.enemyDicByWave;
	}

	public Dictionary<int, BattleEnemyData> LoadEnemyInfoDic()
	{
		Dictionary<int, BattleEnemyData> dictionary = new Dictionary<int, BattleEnemyData>();
		for (int i = 1; i <= 5; i++)
		{
			dictionary.set_Item(i, LoadEnemy(i));
		}
		return dictionary;
	}

	private SerializableBattleEnemyData ConvertToSerializableData(BattleEnemyData data)
	{
		SerializableBattleEnemyData serializableBattleEnemyData = new SerializableBattleEnemyData();
		serializableBattleEnemyData.curGuid = data.curGuid;
		foreach (KeyValuePair<int, BattleEnemyItem> item in data.enemyDic)
		{
			serializableBattleEnemyData.enemyList.Add(item.Value);
		}
		foreach (KeyValuePair<int, Dictionary<int, Dictionary<int, BattleEnemyItem>>> item2 in data.enemyDicByWave)
		{
			int key = item2.Key;
			foreach (KeyValuePair<int, Dictionary<int, BattleEnemyItem>> item3 in item2.Value)
			{
				int key2 = item3.Key;
				foreach (KeyValuePair<int, BattleEnemyItem> item4 in item3.Value)
				{
					int key3 = item4.Key;
					serializableBattleEnemyData.waveEnemyList.Add(new WaveEnemyInfo
					{
						waveId = key,
						subWaveId = key2,
						guid = key3
					});
				}
			}
		}
		return serializableBattleEnemyData;
	}

	private BattleEnemyData ConvertToBattleEnemyData(SerializableBattleEnemyData serializableData)
	{
		BattleEnemyData battleEnemyData = new BattleEnemyData();
		battleEnemyData.curGuid = serializableData.curGuid;
		foreach (BattleEnemyItem enemy in serializableData.enemyList)
		{
			battleEnemyData.enemyDic.set_Item(enemy.guid, enemy);
		}
		foreach (WaveEnemyInfo waveEnemy in serializableData.waveEnemyList)
		{
			if (!battleEnemyData.enemyDicByWave.ContainsKey(waveEnemy.waveId))
			{
				battleEnemyData.enemyDicByWave.set_Item(waveEnemy.waveId, new Dictionary<int, Dictionary<int, BattleEnemyItem>>());
			}
			if (!battleEnemyData.enemyDicByWave.get_Item(waveEnemy.waveId).ContainsKey(waveEnemy.subWaveId))
			{
				battleEnemyData.enemyDicByWave.get_Item(waveEnemy.waveId).set_Item(waveEnemy.subWaveId, new Dictionary<int, BattleEnemyItem>());
			}
			if (battleEnemyData.enemyDic.ContainsKey(waveEnemy.guid))
			{
				battleEnemyData.enemyDicByWave.get_Item(waveEnemy.waveId).get_Item(waveEnemy.subWaveId).set_Item(waveEnemy.guid, battleEnemyData.enemyDic.get_Item(waveEnemy.guid));
			}
		}
		return battleEnemyData;
	}
}
