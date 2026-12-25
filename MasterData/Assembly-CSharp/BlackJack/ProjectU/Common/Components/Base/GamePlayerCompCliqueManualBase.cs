using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCliqueManualBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompCliqueManualBase, IGamePlayerComp, IGamePlayerCliqueManualBase, IGameEventPipeListener
{
	private IGamePlayerCompMissionBase _0024IJb;

	private IGamePlayerCompCampsiteBase _0024jJb;

	private IGamePlayerCompEventPipeBase _0024JJb;

	private ICliqueManualDataContainerBase _0024kJb;

	private IGamePlayerCompConditionBase _0024KJb;

	private IGamePlayerCompBattleBase _0024lJb;

	private IGamePlayerCompBasicCtxBase _0024LJb;

	private readonly HashSet<int> _0024mJb = new HashSet<int>();

	private readonly List<LockCliqueCharacter> _0024MJb = new List<LockCliqueCharacter>();

	private readonly List<LockCliqueMission> _0024nJb = new List<LockCliqueMission>();

	private readonly List<WaitCompletedCliqueMission> _0024NJb = new List<WaitCompletedCliqueMission>();

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action<int> _0024oJb;

	public event Action<int> EventOnCliqueMissionUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024oJb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oJb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024oJb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oJb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "CliqueManual";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024IJb = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		_0024JJb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024jJb = _0024NrB()._0024aQD<IGamePlayerCompCampsiteBase>("Campsite");
		_0024KJb = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		_0024lJb = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024LJb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024kJb = _0024NrB()._0024Mrd();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024mJb.Clear();
		_0024MJb.Clear();
		_0024nJb.Clear();
		_0024NJb.Clear();
		_0024CrB();
		_0024drB();
		_0024DrB();
		_0024erB();
		_0024ErB();
		_0024irB();
		_0024JJb._0024RtD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CompleteWayPointEvent,
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.CampDialogComplete,
			GameEventIdDefine.CompleteMission,
			GameEventIdDefine.CompleteBattleAchievement
		};
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024ErB();
			break;
		case GameEventIdDefine.CampDialogComplete:
			_0024ErB();
			_0024irB();
			break;
		case GameEventIdDefine.CompleteMission:
			_0024ErB();
			_0024irB();
			break;
		case GameEventIdDefine.CompleteBattleAchievement:
			_0024irB();
			break;
		}
	}

	public bool _0024lqD(int p1)
	{
		return _0024kJb._0024Nxe(p1);
	}

	public bool _0024LqD(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueManual(p1) == null)
		{
			p2 = 6502;
			return false;
		}
		if (!_0024lqD(p1))
		{
			_0024kJb._0024oxe(p1);
		}
		p2 = 0;
		return true;
	}

	public bool _0024mqD(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueCharacter(p1) == null)
		{
			p2 = 6503;
			return false;
		}
		if (!_0024kJb._0024Oxe(p1))
		{
			_0024kJb._0024pxe(p1);
		}
		p2 = 0;
		return true;
	}

	public bool _0024MqD(int p1, out int p2)
	{
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(p1);
		if (configDataCliqueMission == null)
		{
			p2 = 6504;
			return false;
		}
		if (!_0024kJb._0024Pxe(p1))
		{
			bool flag = _0024IrB(configDataCliqueMission);
			_0024kJb._0024qxe(p1, flag);
			if (flag)
			{
				_0024JJb._0024StD(new GameEventDefault(GameEventIdDefine.CompletedCliqueMission, p1));
			}
			else
			{
				_0024NJb.Add(new WaitCompletedCliqueMission(p1, configDataCliqueMission));
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024nqD(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueMission(p1) == null)
		{
			p2 = 6504;
			return false;
		}
		if (!_0024kJb._0024Pxe(p1))
		{
			p2 = 6501;
			return false;
		}
		_0024kJb._0024Qxe(p1);
		_0024JJb._0024StD(new GameEventDefault(GameEventIdDefine.CompletedCliqueMission, p1));
		_0024OrB($"CompletedCliqueMission UserId = {_0024LJb._0024qkD()}, CliqueMissionId = {p1}");
		p2 = 0;
		return true;
	}

	public void _0024NqD(int p1)
	{
		_0024kJb._0024rxe(p1);
	}

	public bool _0024oqD(int p1, out int p2, out int p3)
	{
		p3 = 0;
		p2 = 0;
		CliqueMissionInfo cliqueMissionInfo = _0024kJb._0024sxe(p1);
		if (cliqueMissionInfo == null)
		{
			p2 = 6501;
			return false;
		}
		if (cliqueMissionInfo.State != CliqueMissionState.Accept)
		{
			p2 = 6501;
			return false;
		}
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(p1);
		if (configDataCliqueMission == null)
		{
			p2 = -33;
			return false;
		}
		CliqueMissionType condType = configDataCliqueMission.MissionType.First().CondType;
		if (condType != CliqueMissionType.CliqueMissionType_CreateLife && condType != CliqueMissionType.CliqueMissionType_SpiritLight)
		{
			p2 = -33;
			return false;
		}
		p3 = configDataCliqueMission.MissionType.First().P2;
		return true;
	}

	public bool _0024OqD(int p1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024kJb._0024sxe(p1);
		if (cliqueMissionInfo == null)
		{
			return false;
		}
		if (cliqueMissionInfo.State != CliqueMissionState.Completed)
		{
			return cliqueMissionInfo.State == CliqueMissionState.GainReward;
		}
		return true;
	}

	private void _0024CrB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueManual())
		{
			int key = item.Key;
			if (!_0024kJb._0024Nxe(key))
			{
				_0024mJb.Add(key);
			}
		}
	}

	private void _0024drB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueCharacter> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueCharacter())
		{
			int key = item.Key;
			if (!_0024kJb._0024Oxe(key))
			{
				_0024MJb.Add(new LockCliqueCharacter(key, item.Value));
			}
		}
	}

	private void _0024DrB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueMission> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueMission())
		{
			int key = item.Key;
			if (!_0024kJb._0024Pxe(key))
			{
				_0024nJb.Add(new LockCliqueMission(key, item.Value));
			}
		}
	}

	private void _0024erB()
	{
		foreach (int item in _0024kJb._0024Sxe())
		{
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(item);
			if (configDataCliqueMission == null)
			{
				_0024qrB("InitWaitCompletedMission cant found config {0}", item);
			}
			else
			{
				_0024NJb.Add(new WaitCompletedCliqueMission(item, configDataCliqueMission));
			}
		}
	}

	private void _0024ErB()
	{
		IEnumerable<LockCliqueCharacter> p = _0024frB();
		_0024hrB(p);
		IEnumerable<int> p2 = _0024FrB(p);
		_0024GrB(p2);
		IEnumerable<LockCliqueMission> p3 = _0024grB();
		_0024HrB(p3);
	}

	private IEnumerable<LockCliqueCharacter> _0024frB()
	{
		List<LockCliqueCharacter> list = new List<LockCliqueCharacter>();
		foreach (LockCliqueCharacter item in _0024MJb)
		{
			if (_0024KJb._0024cQD(item.Conf.UnLockCondition, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<int> _0024FrB(IEnumerable<LockCliqueCharacter> p1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (LockCliqueCharacter item in p1)
		{
			int manualId = item.Conf.ManualId;
			if (_0024mJb.Contains(manualId) && !hashSet.Contains(manualId))
			{
				hashSet.Add(manualId);
			}
		}
		return hashSet;
	}

	private IEnumerable<LockCliqueMission> _0024grB()
	{
		List<LockCliqueMission> list = new List<LockCliqueMission>();
		foreach (LockCliqueMission item in _0024nJb)
		{
			if (_0024KJb._0024cQD(item.Conf.UnLockCondition, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void _0024GrB(IEnumerable<int> p1)
	{
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			if (_0024LqD(item, out var p2))
			{
				list.Add(item);
				continue;
			}
			_0024qrB("UnlockManuals Failed, Id: {0}, Result:{1}", item, p2);
		}
		foreach (int item2 in list)
		{
			_0024mJb.Remove(item2);
		}
	}

	private void _0024hrB(IEnumerable<LockCliqueCharacter> p1)
	{
		List<LockCliqueCharacter> list = new List<LockCliqueCharacter>();
		foreach (LockCliqueCharacter item in p1)
		{
			if (_0024mqD(item.Id, out var p2))
			{
				list.Add(item);
				continue;
			}
			_0024qrB("UnlockCharacters Failed, Id: {0}, Result:{1}", item.Id, p2);
		}
		foreach (LockCliqueCharacter item2 in list)
		{
			_0024MJb.Remove(item2);
		}
	}

	private void _0024HrB(IEnumerable<LockCliqueMission> p1)
	{
		List<LockCliqueMission> list = new List<LockCliqueMission>();
		foreach (LockCliqueMission item in p1)
		{
			int id = item.Id;
			if (_0024MqD(id, out var p2))
			{
				list.Add(item);
				continue;
			}
			_0024qrB("UnlockMissions Failed, Id: {0}, Result:{1}", id, p2);
		}
		foreach (LockCliqueMission item2 in list)
		{
			if (_0024oJb != null)
			{
				_0024oJb(item2.Id);
			}
			if (item2.Conf.IsSecretMission())
			{
				m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Secret, item2.Id, FinishTaskResult.FinishTaskResult_Succ);
			}
			_0024nJb.Remove(item2);
		}
	}

	private void _0024irB()
	{
		List<WaitCompletedCliqueMission> list = new List<WaitCompletedCliqueMission>();
		foreach (WaitCompletedCliqueMission item in _0024NJb)
		{
			if (_0024IrB(item.Conf))
			{
				list.Add(item);
			}
		}
		foreach (WaitCompletedCliqueMission item2 in list)
		{
			if (!_0024nqD(item2.Id, out var p))
			{
				_0024qrB("OnTryCompleteCliqueMission completed mission failed, missionId={0} errCode={1}", item2.Id, p);
			}
			_0024NJb.Remove(item2);
			if (item2.Conf.IsSecretMission())
			{
				m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Secret, item2.Id, FinishTaskResult.FinishTaskResult_CanGetReward);
			}
		}
	}

	private bool _0024IrB(ConfigDataCliqueMission p1)
	{
		foreach (CliqueMissionTypeInfo item in p1.MissionType)
		{
			if (!_0024jrB(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024jrB(CliqueMissionTypeInfo p1)
	{
		switch (p1.CondType)
		{
		case CliqueMissionType.CliqueMissionType_SpiritLight:
		case CliqueMissionType.CliqueMissionType_CreateLife:
			return _0024lJb._0024yKd(p1.BattleAchievementId);
		case CliqueMissionType.CliqueMissionType_Mission:
			return _0024IJb._0024tyD(p1.P1);
		case CliqueMissionType.CliqueMissionType_CampDialogue:
			return _0024jJb._0024CMD(p1.P1);
		default:
			_0024qrB("CheckCliqueMissionSingleCondMatch Invalid type, condType={0}", (int)p1.CondType);
			return false;
		}
	}
}
