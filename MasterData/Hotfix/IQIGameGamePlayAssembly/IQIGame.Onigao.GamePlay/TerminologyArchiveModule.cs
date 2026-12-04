using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class TerminologyArchiveModule : Singleton<TerminologyArchiveModule>
{
	public const int AllGroup = 0;

	private readonly List<int> _tempGroups = new List<int>();

	private readonly List<CfgTerminology> _tempTerminologies = new List<CfgTerminology>();

	private readonly HashSet<int> _redDotGroups = new HashSet<int>();

	private readonly HashSet<int> _redDotTerminologies = new HashSet<int>();

	private bool _isOpenUITerminologyArchives;

	private bool _isOpenUITerminologyTip;

	private TerminologyArchiveModuleData _terminologyArchiveModuleData => GameDataCenter.PlayerData?.terminologyArchive;

	private TerminologyArchiveModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.terminologyArchive = TerminologyArchiveModuleData.Create(playerPOD?.keywords);
		InitRedDot();
		AddListeners();
	}

	private void AddListeners()
	{
		MsgDispatcher.AddListener<int>(MsgEventType.StoryStart, OnStoryStart);
		MsgDispatcher.AddListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
	}

	private void RemoveListeners()
	{
		MsgDispatcher.RemoveListener<int>(MsgEventType.StoryStart, OnStoryStart);
		MsgDispatcher.RemoveListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (typeof(UITerminologyArchives) == windowType)
		{
			_isOpenUITerminologyArchives = isShow;
		}
		else if (typeof(UITerminologyTip) == windowType)
		{
			_isOpenUITerminologyTip = isShow;
		}
		if (_isOpenUITerminologyTip || _isOpenUITerminologyArchives)
		{
			MsgDispatcher.Broadcast(MsgEventType.StoryPause);
		}
	}

	public void ClearModule()
	{
		RemoveListeners();
		_terminologyArchiveModuleData?.Clear();
		_tempGroups.Clear();
		_tempTerminologies.Clear();
		_redDotGroups.Clear();
		_redDotTerminologies.Clear();
		_isOpenUITerminologyArchives = false;
		_isOpenUITerminologyTip = false;
	}

	public bool IsTerminologyRead(int terminologyId)
	{
		if (_terminologyArchiveModuleData != null && _terminologyArchiveModuleData.keywords.TryGetValue(terminologyId, out var value))
		{
			return value;
		}
		return false;
	}

	public IReadOnlyList<int> GetGroups()
	{
		_tempGroups.Clear();
		_tempGroups.Add(0);
		if (_terminologyArchiveModuleData == null)
		{
			return _tempGroups;
		}
		foreach (int key in _terminologyArchiveModuleData.keywords.Keys)
		{
			CfgTerminology cfgTerminology = TableCenter.terminology.Get(key);
			if (!cfgTerminology.IsHide && !_tempGroups.Contains(cfgTerminology.Group))
			{
				_tempGroups.Add(cfgTerminology.Group);
			}
		}
		_tempGroups.Sort();
		return _tempGroups;
	}

	public IReadOnlyList<CfgTerminology> GetTerminologies(int group, string keyword)
	{
		_tempTerminologies.Clear();
		if (TableCenter.terminology == null || _terminologyArchiveModuleData == null)
		{
			return _tempTerminologies;
		}
		bool flag = !string.IsNullOrEmpty(keyword);
		foreach (int key in _terminologyArchiveModuleData.keywords.Keys)
		{
			CfgTerminology cfgTerminology = TableCenter.terminology.Get(key);
			if (cfgTerminology.IsHide)
			{
				continue;
			}
			if (flag)
			{
				if (!string.IsNullOrEmpty(cfgTerminology.Name) && cfgTerminology.Name.Contains(keyword))
				{
					_tempTerminologies.Add(cfgTerminology);
				}
			}
			else if (cfgTerminology.Group == group || group == 0)
			{
				_tempTerminologies.Add(cfgTerminology);
			}
		}
		return _tempTerminologies;
	}

	public bool TryOpenTerminology(int terminologyId, bool isRead = false)
	{
		TerminologyArchiveModuleData terminologyArchiveModuleData = _terminologyArchiveModuleData;
		if (terminologyArchiveModuleData == null || terminologyArchiveModuleData.keywords.ContainsKey(terminologyId))
		{
			return false;
		}
		terminologyArchiveModuleData.keywords.TryAdd(terminologyId, isRead);
		CfgTerminology cfg = TableCenter.terminology.Get(terminologyId);
		AddTerminologyRedDot(cfg);
		SetTerminologyRedDotValue(terminologyId, isRead);
		SendUnlockTerminology(terminologyId);
		return true;
	}

	public void MarkRead(int terminologyId)
	{
		TerminologyArchiveModuleData terminologyArchiveModuleData = _terminologyArchiveModuleData;
		if (terminologyArchiveModuleData != null && terminologyArchiveModuleData.keywords.TryGetValue(terminologyId, out var value) && !value)
		{
			terminologyArchiveModuleData.keywords.set_Item(terminologyId, true);
			SetTerminologyRedDotValue(terminologyId, isRead: true);
			SendViewTerminology(terminologyId);
		}
	}

	private void InitRedDot()
	{
		_redDotGroups.Clear();
		_redDotTerminologies.Clear();
		if (TableCenter.terminology == null || _terminologyArchiveModuleData == null)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> keyword in _terminologyArchiveModuleData.keywords)
		{
			CfgTerminology cfg = TableCenter.terminology.Get(keyword.Key);
			AddTerminologyRedDot(cfg);
			SetTerminologyRedDotValue(keyword.Key, keyword.Value);
		}
	}

	private void AddGroupRedDot(int group)
	{
		if (_redDotGroups.Add(group))
		{
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.TerminologyArchiveGroup, group, 0L);
		}
	}

	private void AddTerminologyRedDot(CfgTerminology cfg)
	{
		if (cfg != null && _redDotTerminologies.Add(cfg.Id))
		{
			AddGroupRedDot(cfg.Group);
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.TerminologyArchiveItem, cfg.Id, cfg.Group);
		}
	}

	private void SetTerminologyRedDotValue(int terminologyId, bool isRead)
	{
		CfgTerminology cfgTerminology = TableCenter.terminology.Get(terminologyId);
		int value = 0;
		if (!cfgTerminology.IsHide && !isRead)
		{
			value = 1;
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.TerminologyArchiveItem, terminologyId, value);
	}

	private void OnStoryStart(int storyCid)
	{
		foreach (CfgTerminology data in TableCenter.terminology.DataList)
		{
			if (!data.IsLock || data.StoryDialogId == null)
			{
				continue;
			}
			foreach (int item in data.StoryDialogId)
			{
				if (item == storyCid)
				{
					TryOpenTerminology(data.Id);
					break;
				}
			}
		}
	}

	private void SendUnlockTerminology(int terminologyId)
	{
		if (!PlayerModule.NetCore.CS_unlockKeyword(terminologyId))
		{
			LogGame.LogWarning($"发送解锁失败，terminologyId:{terminologyId}");
		}
	}

	private void SendViewTerminology(int terminologyId)
	{
		if (!PlayerModule.NetCore.CS_viewKeyword(terminologyId))
		{
			LogGame.LogWarning($"查看失败, terminologyId:{terminologyId}");
		}
	}
}
