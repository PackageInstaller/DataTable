using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class BattleVideoRecord
{
	public enum VideoDataType
	{
		StartEvent,
		FinsihEvent,
		UnitInfo,
		UnitSelect,
		UISelect,
		StoryEvent,
		RandomSeed,
		WZDInfo,
		ZuoBi_AddUnit,
		ZuoBi_DeleteUnit,
		ZuoBi_ActiveUnit,
		ZuoBi_AddHP,
		ZuoBi_AddArmor,
		ZuoBi_Dying,
		ZuoBi_AddBuff,
		ZuoBi_DragUnit
	}

	public const char VideoDataSplit = '#';

	public const char VideoDataInerSplit = '$';

	private bool _recordToLocal = true;

	private int _index;

	private float _videoTime;

	private StringBuilder _stringBuilder = new StringBuilder();

	private string _path = string.Empty;

	private string _battleId;

	private Dictionary<string, string> _serverData = new Dictionary<string, string>();

	private bool CheckCanRecord()
	{
		if (BaseBattleScene.inst.FromVideo)
		{
			return false;
		}
		return true;
	}

	public void InitRecord()
	{
		if (CheckCanRecord())
		{
			_battleId = LocalPlayer.inst.model.userID + "_" + RpcClient.inst.ServerTimeMS;
			_recordToLocal = false;
			InitVideoFile();
			BattleStart();
		}
	}

	private void InitVideoFile()
	{
		if (_recordToLocal)
		{
			string text = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
			string text2 = BaseBattleScene.inst.mapData.mapName + "_" + BaseBattleScene.inst.mapData.id;
			text2 = text2.Replace(" ", string.Empty);
			string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../BattleVideo"));
			_path = Path.GetFullPath(Path.Combine(Application.dataPath, "../BattleVideo/" + text2 + "_" + text + ".txt"));
			if (!Directory.Exists(fullPath))
			{
				Directory.CreateDirectory(fullPath);
			}
			FileStream fileStream = new FileStream(_path, FileMode.OpenOrCreate);
			fileStream.Close();
		}
	}

	public void OnBattleStart()
	{
		if (CheckCanRecord())
		{
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				RecordUnitInfo(allAliveUnitByType.get_Item(i).model.Info);
			}
			SaveInfoToFile(VideoDataType.WZDInfo, WMJson.Serialize(MapData.wzdServerRecord));
			BaseBattleScene.inst.StartCoroutine(RecordTime());
		}
	}

	private IEnumerator RecordTime()
	{
		while (true)
		{
			yield return new WaitForEndOfFrame();
			_videoTime += Time.deltaTime;
		}
	}

	private void SaveInfoToFile(VideoDataType type, string info)
	{
		if (CheckCanRecord())
		{
			if (type != VideoDataType.StartEvent && _recordToLocal)
			{
				_stringBuilder.Append('#');
			}
			_stringBuilder.Append(_index);
			_stringBuilder.Append('$');
			_index++;
			float videoTime = _videoTime;
			_stringBuilder.Append(videoTime);
			_stringBuilder.Append('$');
			_stringBuilder.Append((int)type);
			if (!string.IsNullOrEmpty(info))
			{
				_stringBuilder.Append('$');
				_stringBuilder.Append(info);
			}
			if (_recordToLocal)
			{
				FileStream fileStream = new FileStream(_path, FileMode.Append);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.Write(_stringBuilder.ToString());
				streamWriter.Close();
				fileStream.Close();
			}
			else
			{
				_serverData.Clear();
				_serverData.set_Item("battleInfo", _stringBuilder.ToString());
				_serverData.set_Item("mapId", BaseBattleScene.inst.mapData.id);
				_serverData.set_Item("battleId", _battleId);
				_serverData.set_Item("isFinish", (type != VideoDataType.FinsihEvent) ? "0" : "1");
				RpcClient.inst.RpcWithoutBack("main.logic_chapter.record_player_battle_action", _serverData);
			}
			_stringBuilder.Clear();
		}
	}

	private void BattleStart()
	{
		SaveInfoToFile(VideoDataType.StartEvent, string.Empty);
	}

	public void RecordUnitInfo(UnitInfo unit)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.UnitInfo, unit.Serialize());
		}
	}

	public void RecordBattleUnitSelect(UnitSelectEventType selectType, string gridPos)
	{
		if (CheckCanRecord())
		{
			_stringBuilder.Append((int)selectType);
			_stringBuilder.Append('$');
			_stringBuilder.Append(gridPos);
			string info = _stringBuilder.ToString();
			_stringBuilder.Clear();
			SaveInfoToFile(VideoDataType.UnitSelect, info);
		}
	}

	public void RecordAIEvent(BaseUnitCtrl unit, AIStateEventType eventType, AIEventParam param)
	{
		if (CheckCanRecord() && eventType != AIStateEventType.SelectUnit && eventType != AIStateEventType.SelectOptionGrid && eventType != AIStateEventType.ClickNormalGrid && eventType != AIStateEventType.ClickBlank)
		{
			_stringBuilder.Append(unit.model.dynamicId);
			_stringBuilder.Append('$');
			_stringBuilder.Append((int)eventType);
			if (eventType == AIStateEventType.ClickSkillBtn)
			{
				_stringBuilder.Append('$');
				SelectSkillParam selectSkillParam = param as SelectSkillParam;
				_stringBuilder.Append(selectSkillParam.skillInfo.ID);
			}
			string info = _stringBuilder.ToString();
			_stringBuilder.Clear();
			SaveInfoToFile(VideoDataType.UISelect, info);
		}
	}

	public void RecordStoryEvent(List<GridVector> pos)
	{
		if (CheckCanRecord())
		{
			string info = WMJson.Serialize(pos);
			SaveInfoToFile(VideoDataType.StoryEvent, info);
		}
	}

	public void RecordRandomSeed(int seed)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.RandomSeed, seed.ToString());
		}
	}

	public void RecordBattleFinish()
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.FinsihEvent, null);
		}
	}

	public void RecordZuoBi_AddUnit(int cardId, GridVector pos, bool isMonster)
	{
		if (CheckCanRecord())
		{
			_stringBuilder.Append(cardId);
			_stringBuilder.Append('$');
			_stringBuilder.Append(pos.ToString());
			_stringBuilder.Append('$');
			_stringBuilder.Append(isMonster);
			string info = _stringBuilder.ToString();
			_stringBuilder.Clear();
			SaveInfoToFile(VideoDataType.ZuoBi_AddUnit, info);
		}
	}

	public void RecordZuoBi_DeleteUnit(BaseUnitCtrl unit)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.ZuoBi_DeleteUnit, unit.model.dynamicId.ToString());
		}
	}

	public void RecordZuoBi_RevertCD(BaseUnitCtrl unit)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.ZuoBi_ActiveUnit, unit.model.dynamicId.ToString());
		}
	}

	public void RecordZuoBi_AddHP(BaseUnitCtrl unit)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.ZuoBi_AddHP, unit.model.dynamicId.ToString());
		}
	}

	public void RecordZuoBi_AddArmor(BaseUnitCtrl unit)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.ZuoBi_AddArmor, unit.model.dynamicId.ToString());
		}
	}

	public void RecordZuoBi_Dying(BaseUnitCtrl unit)
	{
		if (CheckCanRecord())
		{
			SaveInfoToFile(VideoDataType.ZuoBi_Dying, unit.model.dynamicId.ToString());
		}
	}

	public void RecordZuoBi_AddBuff(BaseUnitCtrl unit, string buffId, string duration)
	{
		if (CheckCanRecord())
		{
			_stringBuilder.Append(unit.model.dynamicId.ToString());
			_stringBuilder.Append('$');
			_stringBuilder.Append(buffId);
			_stringBuilder.Append('$');
			string value = ((!string.IsNullOrEmpty(duration)) ? duration : "0");
			_stringBuilder.Append(value);
			string info = _stringBuilder.ToString();
			_stringBuilder.Clear();
			SaveInfoToFile(VideoDataType.ZuoBi_AddBuff, info);
		}
	}

	public void RecordZuoBi_DragUnit(BaseUnitCtrl unit, GridVector pos)
	{
		if (CheckCanRecord())
		{
			_stringBuilder.Append(unit.model.dynamicId.ToString());
			_stringBuilder.Append('$');
			_stringBuilder.Append(pos.ToString());
			string info = _stringBuilder.ToString();
			_stringBuilder.Clear();
			SaveInfoToFile(VideoDataType.ZuoBi_DragUnit, info);
		}
	}

	public void Clear()
	{
	}
}
