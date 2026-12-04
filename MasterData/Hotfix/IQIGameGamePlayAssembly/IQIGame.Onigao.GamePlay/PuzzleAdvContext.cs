using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvContext : IDisposable
{
	public int cid;

	private Dictionary<int, bool> _partsComplete = new Dictionary<int, bool>();

	public readonly List<int> clues = new List<int>();

	public readonly List<int> tips = new List<int>();

	public readonly List<int> targetTips = new List<int>();

	public int curVisual;

	private readonly List<string> _roomVisualCache = new List<string>();

	private Dictionary<int, PuzzleAdvParts> _parts = new Dictionary<int, PuzzleAdvParts>();

	private Dictionary<int, PuzzleAdvParts> _triggerParts = new Dictionary<int, PuzzleAdvParts>();

	private Action<int> _onPartComplete;

	private Action<int> _onClueGet;

	public string showDescBeforeChangeRoom;

	private int _bgm;

	public int curRoom { get; private set; }

	public int roomVisualCount => _roomVisualCache.Count;

	public bool isActive { get; private set; }

	public PuzzleAdvContext(int cid)
	{
		this.cid = cid;
		isActive = true;
	}

	public PuzzleAdvParts FindParts(int cid)
	{
		_parts.TryGetValue(cid, out var value);
		return value;
	}

	private List<PuzzleAdvParts> DetachParts(bool includeTriggers)
	{
		List<PuzzleAdvParts> list = new List<PuzzleAdvParts>(_parts.Values);
		_parts.Clear();
		if (includeTriggers)
		{
			list.AddRange(_triggerParts.Values);
			_triggerParts.Clear();
		}
		foreach (PuzzleAdvParts item in list)
		{
			item.PrepareRecycle();
		}
		return list;
	}

	private static async UniTask ReleaseParts(List<PuzzleAdvParts> parts)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			while (parts.get_Item(i).isBusy)
			{
				await UniTask.Yield();
			}
			PuzzleAdvParts data = parts.get_Item(i);
			parts.set_Item(i, (PuzzleAdvParts)null);
			ClassPool.PutAutoType(data);
		}
		parts.Clear();
	}

	public void ReleaseRoomParts()
	{
		ReleaseParts(DetachParts(includeTriggers: false)).Forget();
	}

	public void Dispose()
	{
		isActive = false;
		List<PuzzleAdvParts> parts = DetachParts(includeTriggers: true);
		_onPartComplete = null;
		_onClueGet = null;
		if (_bgm != 0)
		{
			ManagerCenter.Audio.RemoveBgm(_bgm);
			_bgm = 0;
		}
		ReleaseParts(parts).Forget();
	}

	public void SetRoom(int roomCid)
	{
		if (roomCid == cid)
		{
			return;
		}
		curRoom = roomCid;
		curVisual = 0;
		CfgPuzzleAdvRoom cfgPuzzleAdvRoom = TableCenter.puzzleAdvRoom.Get(curRoom);
		_roomVisualCache.Clear();
		_roomVisualCache.Add(cfgPuzzleAdvRoom.RoomPrefab1_fullPath);
		if (!string.IsNullOrEmpty(cfgPuzzleAdvRoom.RoomPrefab2))
		{
			_roomVisualCache.Add(cfgPuzzleAdvRoom.RoomPrefab2_fullPath);
		}
		if (!string.IsNullOrEmpty(cfgPuzzleAdvRoom.RoomPrefab3))
		{
			_roomVisualCache.Add(cfgPuzzleAdvRoom.RoomPrefab3_fullPath);
		}
		if (!string.IsNullOrEmpty(cfgPuzzleAdvRoom.RoomPrefab4))
		{
			_roomVisualCache.Add(cfgPuzzleAdvRoom.RoomPrefab4_fullPath);
		}
		if (cfgPuzzleAdvRoom.BGM != _bgm)
		{
			if (_bgm != 0)
			{
				ManagerCenter.Audio.SwitchBgm(cfgPuzzleAdvRoom.BGM);
			}
			else
			{
				ManagerCenter.Audio.AddBgm(cfgPuzzleAdvRoom.BGM);
			}
			_bgm = cfgPuzzleAdvRoom.BGM;
		}
	}

	public string GetPrefab()
	{
		curVisual = (curVisual + roomVisualCount) % roomVisualCount;
		return _roomVisualCache.get_Item(curVisual);
	}

	public bool IsPartsComplete(int cid)
	{
		bool value;
		return _partsComplete.TryGetValue(cid, out value) & value;
	}

	public void SetPartsComplete(int cid)
	{
		_partsComplete.set_Item(cid, true);
		_onPartComplete?.Invoke(cid);
	}

	public PuzzleAdvParts GetOrAddParts(int cid)
	{
		if (_parts.TryGetValue(cid, out var value))
		{
			return value;
		}
		value = PuzzleAdvFactory.CreateParts(cid, this);
		_parts.set_Item(cid, value);
		return value;
	}

	public PuzzleAdvParts GetOrAddTriggerParts(int cid)
	{
		if (_triggerParts.TryGetValue(cid, out var value))
		{
			return value;
		}
		value = PuzzleAdvFactory.CreateParts(cid, this);
		_triggerParts.set_Item(cid, value);
		return value;
	}

	public void OnGotClue(int clueCid)
	{
		_onClueGet?.Invoke(clueCid);
	}

	public void RegisterOnPartComplete(Action<int> onPartComplete)
	{
		_onPartComplete = (Action<int>)Delegate.Combine(_onPartComplete, onPartComplete);
	}

	public void RegisterOnClueGet(Action<int> onClueGet)
	{
		_onClueGet = (Action<int>)Delegate.Combine(_onClueGet, onClueGet);
	}

	public void UnregisterOnPartComplete(Action<int> onPartComplete)
	{
		_onPartComplete = (Action<int>)Delegate.Remove(_onPartComplete, onPartComplete);
	}

	public void UnregisterOnClueGet(Action<int> onClueGet)
	{
		_onClueGet = (Action<int>)Delegate.Remove(_onClueGet, onClueGet);
	}

	public int GetTargetTip()
	{
		while (targetTips.Count > 0)
		{
			int num = targetTips.get_Item(0);
			CfgPuzzleAdvTargetTips cfgPuzzleAdvTargetTips = TableCenter.puzzleAdvTargetTips.Get(num);
			bool flag = true;
			for (int i = 0; i < cfgPuzzleAdvTargetTips.CompletParts.Count; i++)
			{
				if (!IsPartsComplete(cfgPuzzleAdvTargetTips.CompletParts.get_Item(i)))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				for (int j = 0; j < cfgPuzzleAdvTargetTips.CompletClue.Count; j++)
				{
					if (!clues.Contains(cfgPuzzleAdvTargetTips.CompletClue.get_Item(j)))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				targetTips.RemoveAt(0);
				continue;
			}
			bool flag2 = true;
			for (int k = 0; k < cfgPuzzleAdvTargetTips.DisplayParts.Count; k++)
			{
				if (!IsPartsComplete(cfgPuzzleAdvTargetTips.DisplayParts.get_Item(k)))
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				for (int l = 0; l < cfgPuzzleAdvTargetTips.DisplayClue.Count; l++)
				{
					if (!clues.Contains(cfgPuzzleAdvTargetTips.DisplayClue.get_Item(l)))
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag2)
			{
				return num;
			}
			return 0;
		}
		return 0;
	}
}
