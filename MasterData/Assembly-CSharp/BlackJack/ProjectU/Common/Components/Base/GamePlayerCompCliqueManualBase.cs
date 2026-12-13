using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCliqueManualBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompCliqueManualBase, IGamePlayerComp, IGamePlayerCliqueManualBase, IGameEventPipeListener
{
	private IGamePlayerCompMissionBase _0024lhb;

	private IGamePlayerCompCampsiteBase _0024Lhb;

	private IGamePlayerCompEventPipeBase _0024mhb;

	private ICliqueManualDataContainerBase _0024Mhb;

	private IGamePlayerCompConditionBase _0024nhb;

	private IGamePlayerCompBattleBase _0024Nhb;

	private IGamePlayerCompBasicCtxBase _0024ohb;

	private readonly HashSet<int> _0024Ohb = new HashSet<int>();

	private readonly List<LockCliqueCharacter> _0024phb = new List<LockCliqueCharacter>();

	private readonly List<LockCliqueMission> _0024Phb = new List<LockCliqueMission>();

	private readonly List<WaitCompletedCliqueMission> _0024qhb = new List<WaitCompletedCliqueMission>();

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action<int> _0024Qhb;

	public event Action<int> EventOnCliqueMissionUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Qhb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qhb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Qhb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qhb, value2, action2);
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
		_0024lhb = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		_0024mhb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Lhb = _0024kPB()._0024ikD<IGamePlayerCompCampsiteBase>("Campsite");
		_0024nhb = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		_0024Nhb = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024ohb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024Mhb = _0024kPB()._0024HLd();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024Ohb.Clear();
		_0024phb.Clear();
		_0024Phb.Clear();
		_0024qhb.Clear();
		_0024zpB();
		_0024ZpB();
		_0024aPB();
		_0024APB();
		_0024bPB();
		_0024EPB();
		_0024mhb._0024ZMD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024bPB();
			break;
		case GameEventIdDefine.CampDialogComplete:
			_0024bPB();
			_0024EPB();
			break;
		case GameEventIdDefine.CompleteMission:
			_0024bPB();
			_0024EPB();
			break;
		case GameEventIdDefine.CompleteBattleAchievement:
			_0024EPB();
			break;
		}
	}

	public bool _0024tJD(int _1)
	{
		return _0024Mhb._0024EPe(_1);
	}

	public bool _0024TJD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueManual(_1) == null)
		{
			_1 = 6502;
			return false;
		}
		if (!_0024tJD(_1))
		{
			_0024Mhb._0024fPe(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024uJD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueCharacter(_1) == null)
		{
			_1 = 6503;
			return false;
		}
		if (!_0024Mhb._0024FPe(_1))
		{
			_0024Mhb._0024gPe(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024UJD(int _1, out int _1)
	{
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(_1);
		if (configDataCliqueMission == null)
		{
			_1 = 6504;
			return false;
		}
		if (!_0024Mhb._0024GPe(_1))
		{
			bool flag = _0024fPB(configDataCliqueMission);
			_0024Mhb._0024hPe(_1, flag);
			if (flag)
			{
				_0024mhb._0024AnD(new GameEventDefault(GameEventIdDefine.CompletedCliqueMission, _1));
			}
			else
			{
				_0024qhb.Add(new WaitCompletedCliqueMission(_1, configDataCliqueMission));
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024vJD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueMission(_1) == null)
		{
			_1 = 6504;
			return false;
		}
		if (!_0024Mhb._0024GPe(_1))
		{
			_1 = 6501;
			return false;
		}
		_0024Mhb._0024HPe(_1);
		_0024mhb._0024AnD(new GameEventDefault(GameEventIdDefine.CompletedCliqueMission, _1));
		_0024lPB($"CompletedCliqueMission UserId = {_0024ohb._0024PeD()}, CliqueMissionId = {_1}");
		_1 = 0;
		return true;
	}

	public void _0024VJD(int _1)
	{
		_0024Mhb._0024iPe(_1);
	}

	public bool _0024wJD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		CliqueMissionInfo cliqueMissionInfo = _0024Mhb._0024jPe(_1);
		if (cliqueMissionInfo == null)
		{
			_1 = 6501;
			return false;
		}
		if (cliqueMissionInfo.State != CliqueMissionState.Accept)
		{
			_1 = 6501;
			return false;
		}
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(_1);
		if (configDataCliqueMission == null)
		{
			_1 = -33;
			return false;
		}
		CliqueMissionType condType = configDataCliqueMission.MissionType.First().CondType;
		if (condType != CliqueMissionType.CliqueMissionType_CreateLife && condType != CliqueMissionType.CliqueMissionType_SpiritLight)
		{
			_1 = -33;
			return false;
		}
		_1 = configDataCliqueMission.MissionType.First().P2;
		return true;
	}

	public bool _0024WJD(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024Mhb._0024jPe(_1);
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

	private void _0024zpB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueManual())
		{
			int key = item.Key;
			if (!_0024Mhb._0024EPe(key))
			{
				_0024Ohb.Add(key);
			}
		}
	}

	private void _0024ZpB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueCharacter> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueCharacter())
		{
			int key = item.Key;
			if (!_0024Mhb._0024FPe(key))
			{
				_0024phb.Add(new LockCliqueCharacter(key, item.Value));
			}
		}
	}

	private void _0024aPB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueMission> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueMission())
		{
			int key = item.Key;
			if (!_0024Mhb._0024GPe(key))
			{
				_0024Phb.Add(new LockCliqueMission(key, item.Value));
			}
		}
	}

	private void _0024APB()
	{
		foreach (int item in _0024Mhb._0024JPe())
		{
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(item);
			if (configDataCliqueMission == null)
			{
				_0024MPB("InitWaitCompletedMission cant found config {0}", item);
			}
			else
			{
				_0024qhb.Add(new WaitCompletedCliqueMission(item, configDataCliqueMission));
			}
		}
	}

	private void _0024bPB()
	{
		IEnumerable<LockCliqueCharacter> enumerable = _0024BPB();
		_0024DPB(enumerable);
		IEnumerable<int> enumerable2 = _0024cPB(enumerable);
		_0024dPB(enumerable2);
		IEnumerable<LockCliqueMission> enumerable3 = _0024CPB();
		_0024ePB(enumerable3);
	}

	private IEnumerable<LockCliqueCharacter> _0024BPB()
	{
		List<LockCliqueCharacter> list = new List<LockCliqueCharacter>();
		foreach (LockCliqueCharacter item in _0024phb)
		{
			if (_0024nhb._0024kkD(item.Conf.UnLockCondition, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<int> _0024cPB(IEnumerable<LockCliqueCharacter> _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (LockCliqueCharacter item in _1)
		{
			int manualId = item.Conf.ManualId;
			if (_0024Ohb.Contains(manualId) && !hashSet.Contains(manualId))
			{
				hashSet.Add(manualId);
			}
		}
		return hashSet;
	}

	private IEnumerable<LockCliqueMission> _0024CPB()
	{
		List<LockCliqueMission> list = new List<LockCliqueMission>();
		foreach (LockCliqueMission item in _0024Phb)
		{
			if (_0024nhb._0024kkD(item.Conf.UnLockCondition, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void _0024dPB(IEnumerable<int> _1)
	{
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			if (_0024TJD(item, out var _2))
			{
				list.Add(item);
				continue;
			}
			_0024MPB("UnlockManuals Failed, Id: {0}, Result:{1}", item, _2);
		}
		foreach (int item2 in list)
		{
			_0024Ohb.Remove(item2);
		}
	}

	private void _0024DPB(IEnumerable<LockCliqueCharacter> _1)
	{
		List<LockCliqueCharacter> list = new List<LockCliqueCharacter>();
		foreach (LockCliqueCharacter item in _1)
		{
			if (_0024uJD(item.Id, out var _2))
			{
				list.Add(item);
				continue;
			}
			_0024MPB("UnlockCharacters Failed, Id: {0}, Result:{1}", item.Id, _2);
		}
		foreach (LockCliqueCharacter item2 in list)
		{
			_0024phb.Remove(item2);
		}
	}

	private void _0024ePB(IEnumerable<LockCliqueMission> _1)
	{
		List<LockCliqueMission> list = new List<LockCliqueMission>();
		foreach (LockCliqueMission item in _1)
		{
			int id = item.Id;
			if (_0024UJD(id, out var _2))
			{
				list.Add(item);
				continue;
			}
			_0024MPB("UnlockMissions Failed, Id: {0}, Result:{1}", id, _2);
		}
		foreach (LockCliqueMission item2 in list)
		{
			if (_0024Qhb != null)
			{
				_0024Qhb(item2.Id);
			}
			if (item2.Conf.IsSecretMission())
			{
				m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Secret, item2.Id, FinishTaskResult.FinishTaskResult_Succ);
			}
			_0024Phb.Remove(item2);
		}
	}

	private void _0024EPB()
	{
		List<WaitCompletedCliqueMission> list = new List<WaitCompletedCliqueMission>();
		foreach (WaitCompletedCliqueMission item in _0024qhb)
		{
			if (_0024fPB(item.Conf))
			{
				list.Add(item);
			}
		}
		foreach (WaitCompletedCliqueMission item2 in list)
		{
			if (!_0024vJD(item2.Id, out var ))
			{
				_0024MPB("OnTryCompleteCliqueMission completed mission failed, missionId={0} errCode={1}", item2.Id, );
			}
			_0024qhb.Remove(item2);
			if (item2.Conf.IsSecretMission())
			{
				m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Secret, item2.Id, FinishTaskResult.FinishTaskResult_CanGetReward);
			}
		}
	}

	private bool _0024fPB(ConfigDataCliqueMission _1)
	{
		foreach (CliqueMissionTypeInfo item in _1.MissionType)
		{
			if (!_0024FPB(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024FPB(CliqueMissionTypeInfo _1)
	{
		switch (_1.CondType)
		{
		case CliqueMissionType.CliqueMissionType_SpiritLight:
		case CliqueMissionType.CliqueMissionType_CreateLife:
			return _0024Nhb._0024ufd(_1.BattleAchievementId);
		case CliqueMissionType.CliqueMissionType_Mission:
			return _0024lhb._0024ZRD(_1.P1);
		case CliqueMissionType.CliqueMissionType_CampDialogue:
			return _0024Lhb._0024cGD(_1.P1);
		default:
			_0024MPB("CheckCliqueMissionSingleCondMatch Invalid type, condType={0}", (int)_1.CondType);
			return false;
		}
	}
}
