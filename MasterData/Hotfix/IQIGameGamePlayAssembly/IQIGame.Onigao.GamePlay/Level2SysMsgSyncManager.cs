using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace IQIGame.Onigao.GamePlay;

public class Level2SysMsgSyncManager : Singleton<Level2SysMsgSyncManager>
{
	public enum SyncArea
	{
		None,
		System,
		Level
	}

	private SyncArea _curArea;

	private Dictionary<LogicSimulateSysMsgType, MsgEventType> _level2SysMsgType = new Dictionary<LogicSimulateSysMsgType, MsgEventType> { 
	{
		LogicSimulateSysMsgType.QuestTrackUpdate,
		MsgEventType.QuestTrackUpdate
	} };

	public bool ignoreSys => _curArea == SyncArea.Level;

	private Level2SysMsgSyncManager()
	{
	}

	public void Switch(SyncArea area)
	{
		_curArea = area;
	}

	public void BroadcastSysMsg(MsgEventType msgType)
	{
		if (!ignoreSys)
		{
			MsgDispatcher.Broadcast(msgType);
		}
	}

	public void BroadcastSysMsg<T>(MsgEventType msgType, T t)
	{
		if (!ignoreSys)
		{
			MsgDispatcher.Broadcast(msgType, t);
		}
	}

	public void BroadcastLvMsg(LogicSimulateSysMsgType msgType)
	{
		if (_level2SysMsgType.TryGetValue(msgType, out var value))
		{
			MsgDispatcher.Broadcast(value);
		}
		else
		{
			LogMsgNotExistErr(msgType);
		}
	}

	public void BroadcastLvMsg<T>(LogicSimulateSysMsgType msgType, T t)
	{
		if (_level2SysMsgType.TryGetValue(msgType, out var value))
		{
			MsgDispatcher.Broadcast(value, t);
		}
		else
		{
			LogMsgNotExistErr(msgType);
		}
	}

	private void LogMsgNotExistErr(LogicSimulateSysMsgType msgType)
	{
		LogGame.LogError($"MsgType[{msgType}] not supported.");
	}
}
