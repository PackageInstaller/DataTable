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
	private IGamePlayerCompMissionBase _0024ljb;

	private IGamePlayerCompCampsiteBase _0024Ljb;

	private IGamePlayerCompEventPipeBase _0024mjb;

	private ICliqueManualDataContainerBase _0024Mjb;

	private IGamePlayerCompConditionBase _0024njb;

	private IGamePlayerCompBattleBase _0024Njb;

	private IGamePlayerCompBasicCtxBase _0024ojb;

	private readonly HashSet<int> _0024Ojb = new HashSet<int>();

	private readonly List<LockCliqueCharacter> _0024pjb = new List<LockCliqueCharacter>();

	private readonly List<LockCliqueMission> _0024Pjb = new List<LockCliqueMission>();

	private readonly List<WaitCompletedCliqueMission> _0024qjb = new List<WaitCompletedCliqueMission>();

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action<int> _0024Qjb;

	public event Action<int> EventOnCliqueMissionUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Qjb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qjb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Qjb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qjb, value2, action2);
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
		_0024ljb = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		_0024mjb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Ljb = _0024fQB()._0024ypD<IGamePlayerCompCampsiteBase>("Campsite");
		_0024njb = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		_0024Njb = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024ojb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024Mjb = _0024fQB()._0024Kqd();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Ojb.Clear();
		_0024pjb.Clear();
		_0024Pjb.Clear();
		_0024qjb.Clear();
		_0024uqB();
		_0024UqB();
		_0024vqB();
		_0024VqB();
		_0024wqB();
		_0024ZqB();
		_0024mjb._0024PsD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
			_0024wqB();
			break;
		case GameEventIdDefine.CampDialogComplete:
			_0024wqB();
			_0024ZqB();
			break;
		case GameEventIdDefine.CompleteMission:
			_0024wqB();
			_0024ZqB();
			break;
		case GameEventIdDefine.CompleteBattleAchievement:
			_0024ZqB();
			break;
		}
	}

	public bool _0024jpD(int _1)
	{
		return _0024Mjb._0024YVe(_1);
	}

	public bool _0024JpD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueManual(_1) == null)
		{
			_1 = 6502;
			return false;
		}
		if (!_0024jpD(_1))
		{
			_0024Mjb._0024zVe(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024kpD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueCharacter(_1) == null)
		{
			_1 = 6503;
			return false;
		}
		if (!_0024Mjb._0024ZVe(_1))
		{
			_0024Mjb._0024awe(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024KpD(int _1, out int _1)
	{
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(_1);
		if (configDataCliqueMission == null)
		{
			_1 = 6504;
			return false;
		}
		if (!_0024Mjb._0024Awe(_1))
		{
			bool flag = _0024aQB(configDataCliqueMission);
			_0024Mjb._0024bwe(_1, flag);
			if (flag)
			{
				_0024mjb._0024QsD(new GameEventDefault(GameEventIdDefine.CompletedCliqueMission, _1));
			}
			else
			{
				_0024qjb.Add(new WaitCompletedCliqueMission(_1, configDataCliqueMission));
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024lpD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueMission(_1) == null)
		{
			_1 = 6504;
			return false;
		}
		if (!_0024Mjb._0024Awe(_1))
		{
			_1 = 6501;
			return false;
		}
		_0024Mjb._0024Bwe(_1);
		_0024mjb._0024QsD(new GameEventDefault(GameEventIdDefine.CompletedCliqueMission, _1));
		_0024gQB($"CompletedCliqueMission UserId = {_0024ojb._0024ojD()}, CliqueMissionId = {_1}");
		_1 = 0;
		return true;
	}

	public void _0024LpD(int _1)
	{
		_0024Mjb._0024cwe(_1);
	}

	public bool _0024mpD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		CliqueMissionInfo cliqueMissionInfo = _0024Mjb._0024dwe(_1);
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

	public bool _0024MpD(int _1)
	{
		CliqueMissionInfo cliqueMissionInfo = _0024Mjb._0024dwe(_1);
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

	private void _0024uqB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueManual())
		{
			int key = item.Key;
			if (!_0024Mjb._0024YVe(key))
			{
				_0024Ojb.Add(key);
			}
		}
	}

	private void _0024UqB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueCharacter> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueCharacter())
		{
			int key = item.Key;
			if (!_0024Mjb._0024ZVe(key))
			{
				_0024pjb.Add(new LockCliqueCharacter(key, item.Value));
			}
		}
	}

	private void _0024vqB()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueMission> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueMission())
		{
			int key = item.Key;
			if (!_0024Mjb._0024Awe(key))
			{
				_0024Pjb.Add(new LockCliqueMission(key, item.Value));
			}
		}
	}

	private void _0024VqB()
	{
		foreach (int item in _0024Mjb._0024Dwe())
		{
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(item);
			if (configDataCliqueMission == null)
			{
				_0024HQB("InitWaitCompletedMission cant found config {0}", item);
			}
			else
			{
				_0024qjb.Add(new WaitCompletedCliqueMission(item, configDataCliqueMission));
			}
		}
	}

	private void _0024wqB()
	{
		IEnumerable<LockCliqueCharacter> enumerable = _0024WqB();
		_0024YqB(enumerable);
		IEnumerable<int> enumerable2 = _0024xqB(enumerable);
		_0024yqB(enumerable2);
		IEnumerable<LockCliqueMission> enumerable3 = _0024XqB();
		_0024zqB(enumerable3);
	}

	private IEnumerable<LockCliqueCharacter> _0024WqB()
	{
		List<LockCliqueCharacter> list = new List<LockCliqueCharacter>();
		foreach (LockCliqueCharacter item in _0024pjb)
		{
			if (_0024njb._0024aPD(item.Conf.UnLockCondition, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<int> _0024xqB(IEnumerable<LockCliqueCharacter> _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (LockCliqueCharacter item in _1)
		{
			int manualId = item.Conf.ManualId;
			if (_0024Ojb.Contains(manualId) && !hashSet.Contains(manualId))
			{
				hashSet.Add(manualId);
			}
		}
		return hashSet;
	}

	private IEnumerable<LockCliqueMission> _0024XqB()
	{
		List<LockCliqueMission> list = new List<LockCliqueMission>();
		foreach (LockCliqueMission item in _0024Pjb)
		{
			if (_0024njb._0024aPD(item.Conf.UnLockCondition, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void _0024yqB(IEnumerable<int> _1)
	{
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			if (_0024JpD(item, out var _2))
			{
				list.Add(item);
				continue;
			}
			_0024HQB("UnlockManuals Failed, Id: {0}, Result:{1}", item, _2);
		}
		foreach (int item2 in list)
		{
			_0024Ojb.Remove(item2);
		}
	}

	private void _0024YqB(IEnumerable<LockCliqueCharacter> _1)
	{
		List<LockCliqueCharacter> list = new List<LockCliqueCharacter>();
		foreach (LockCliqueCharacter item in _1)
		{
			if (_0024kpD(item.Id, out var _2))
			{
				list.Add(item);
				continue;
			}
			_0024HQB("UnlockCharacters Failed, Id: {0}, Result:{1}", item.Id, _2);
		}
		foreach (LockCliqueCharacter item2 in list)
		{
			_0024pjb.Remove(item2);
		}
	}

	private void _0024zqB(IEnumerable<LockCliqueMission> _1)
	{
		List<LockCliqueMission> list = new List<LockCliqueMission>();
		foreach (LockCliqueMission item in _1)
		{
			int id = item.Id;
			if (_0024KpD(id, out var _2))
			{
				list.Add(item);
				continue;
			}
			_0024HQB("UnlockMissions Failed, Id: {0}, Result:{1}", id, _2);
		}
		foreach (LockCliqueMission item2 in list)
		{
			if (_0024Qjb != null)
			{
				_0024Qjb(item2.Id);
			}
			if (item2.Conf.IsSecretMission())
			{
				m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Secret, item2.Id, FinishTaskResult.FinishTaskResult_Succ);
			}
			_0024Pjb.Remove(item2);
		}
	}

	private void _0024ZqB()
	{
		List<WaitCompletedCliqueMission> list = new List<WaitCompletedCliqueMission>();
		foreach (WaitCompletedCliqueMission item in _0024qjb)
		{
			if (_0024aQB(item.Conf))
			{
				list.Add(item);
			}
		}
		foreach (WaitCompletedCliqueMission item2 in list)
		{
			if (!_0024lpD(item2.Id, out var ))
			{
				_0024HQB("OnTryCompleteCliqueMission completed mission failed, missionId={0} errCode={1}", item2.Id, );
			}
			_0024qjb.Remove(item2);
			if (item2.Conf.IsSecretMission())
			{
				m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Secret, item2.Id, FinishTaskResult.FinishTaskResult_CanGetReward);
			}
		}
	}

	private bool _0024aQB(ConfigDataCliqueMission _1)
	{
		foreach (CliqueMissionTypeInfo item in _1.MissionType)
		{
			if (!_0024AQB(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024AQB(CliqueMissionTypeInfo _1)
	{
		switch (_1.CondType)
		{
		case CliqueMissionType.CliqueMissionType_SpiritLight:
		case CliqueMissionType.CliqueMissionType_CreateLife:
			return _0024Njb._0024wJd(_1.BattleAchievementId);
		case CliqueMissionType.CliqueMissionType_Mission:
			return _0024ljb._0024rxD(_1.P1);
		case CliqueMissionType.CliqueMissionType_CampDialogue:
			return _0024Ljb._0024ALD(_1.P1);
		default:
			_0024HQB("CheckCliqueMissionSingleCondMatch Invalid type, condType={0}", (int)_1.CondType);
			return false;
		}
	}
}
