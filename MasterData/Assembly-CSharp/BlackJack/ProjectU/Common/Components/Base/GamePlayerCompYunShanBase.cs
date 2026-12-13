using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Google.Protobuf.Collections;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompYunShanBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompYunShanBase, IGamePlayerComp, IGamePlayerYunShanBase, ICustomizedProviderForBattle
{
	private class YunShanEventFightCustomInfo
	{
		public string heroid;

		public Dictionary<string, string> item = new Dictionary<string, string>();
	}

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompRankingListBase m_compRankingListBase;

	protected IOperateLog m_operateLog;

	private IYunShanDataContainerBase _0024orb;

	[CompilerGenerated]
	private Action<int, int> _0024Orb;

	private Dictionary<int, IStaticActor> _0024prb = new Dictionary<int, IStaticActor>();

	public event Action<int, int> EventOnYunShanEventFinish
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024Orb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Orb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024Orb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Orb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "YunShan";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024orb = _0024fQB()._0024EQd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_YunShan)
			{
				RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024QIe().OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					int p = operationalActivityParms.get_Item(0).P1;
					ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p);
					if (configDataYunShanEntryInfo != null)
					{
						_0024orb._0024aLE(p);
						if (!_0024orb._0024fLE(p))
						{
							int num = _0024orb._0024lLE(p);
							foreach (int initActor in configDataYunShanEntryInfo.InitActors)
							{
								_0024orb._0024eLE(p, _0024ERc(initActor, num));
							}
						}
						_0024orb._0024ALE(p);
					}
				}
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_YunShan);
		if (iLBOperationalActivityBase != null && dateTime < iLBOperationalActivityBase._0024SIe())
		{
			_0024DRc(iLBOperationalActivityBase);
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public bool _0024OFe(int _1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		if (configDataYunShanAreaInfo == null)
		{
			return false;
		}
		if (configDataYunShanAreaInfo.UnlockEventId != 0 && !_0024orb._0024mLE(configDataYunShanAreaInfo.EntryId, configDataYunShanAreaInfo.UnlockEventId))
		{
			return false;
		}
		if (configDataYunShanAreaInfo.DelayDays <= 0)
		{
			return true;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024dRc(configDataYunShanAreaInfo.EntryId);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime dateTime = iLBOperationalActivityBase._0024RIe().AddDays(configDataYunShanAreaInfo.DelayDays);
		dateTime = m_compBasicBase._0024DID(dateTime);
		return dateTime <= m_compBasicBase._0024NTd();
	}

	public bool _0024DFD(int _1, int _1)
	{
		return _0024orb._0024mLE(_1, _1);
	}

	public bool _0024pFe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		if (configDataYunShanAreaInfo == null)
		{
			_1 = 12894;
			return false;
		}
		if (!_0024OFe(configDataYunShanAreaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		if (_0024dRc(configDataYunShanAreaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024orb._0024DLE(configDataYunShanAreaInfo.EntryId, _1))
		{
			_1 = 12896;
			return false;
		}
		foreach (int item in configDataYunShanAreaInfo.GetEventInProgress())
		{
			if (!_0024orb._0024mLE(configDataYunShanAreaInfo.EntryId, item))
			{
				_1 = 12897;
				return false;
			}
		}
		return true;
	}

	public IEnumerable<IStaticActor> _0024PFe(int _1)
	{
		foreach (YunShanActorInfo item in _0024orb._0024gLE(_1))
		{
			IStaticActor staticActor = _0024Pre(_1, item.CharId);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public bool _0024qFe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (!_0024FRc(_1, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1).TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			_1 = 12901;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024QFe(int _1, YunShanEventBattleParam _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (!_0024FRc(_1, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1).TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle && _1 == null)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	public void _0024rFe(int _1, out int _1, out int _1)
	{
		_0024orb._0024KLE(_1, out _1, out _1);
	}

	public bool _0024RFe(int _1, int _1, ushort _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_1 >= 2)
		{
			_1 = -33;
			return false;
		}
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(_1);
		if (configDataYunShanEntryInfo == null)
		{
			_1 = 12911;
			return false;
		}
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (configDataYunShanEntryInfo.UnlockGuardEventId != 0 && !_0024orb._0024mLE(_1, configDataYunShanEntryInfo.UnlockGuardEventId))
		{
			_1 = 12912;
			return false;
		}
		if (_0024orb._0024FLE(_1, _1) == null)
		{
			_1 = 3200;
			return false;
		}
		int num = _0024orb._0024JLE(_1, _1, _1);
		if (num > 0 && num == _1)
		{
			_1 = 12902;
			return false;
		}
		if (!_0024orb._0024BLE(_1, _1))
		{
			_1 = 12903;
			return false;
		}
		if (_0024orb._0024CLE(_1, _1) == _1)
		{
			_1 = 12902;
			return false;
		}
		return true;
	}

	public bool _0024sFe(int _1, int _1, ushort _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024orb._0024FLE(_1, _1) == null)
		{
			_1 = 3200;
			return false;
		}
		if (_0024orb._0024JLE(_1, _1, _1) == 0)
		{
			_1 = 12904;
			return false;
		}
		return true;
	}

	public bool _0024SFe(int _1, int _1, bool _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		IStaticActor staticActor = _0024Pre(_1, _1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		int num = _0024orb._0024lLE(_1);
		ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(_1, num);
		if (charSkillInfo == null)
		{
			_1 = 1025;
			return false;
		}
		if (!(_1 ? charSkillInfo.Skills : charSkillInfo.PassiveSkills).Contains(_1))
		{
			_1 = 1025;
			return false;
		}
		return staticActor._0024rhC(_1, _1, out _1);
	}

	public bool _0024tFe(int _1, int _1, bool _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		IStaticActor staticActor = _0024Pre(_1, _1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024omd(_1, _1, out _1);
	}

	public bool _0024TFe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
		if (configDataYunShanRepeatInfo == null)
		{
			_1 = 12905;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			_1 = 12893;
			return false;
		}
		if (!_0024OFe(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		if (_0024dRc(areaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (configDataYunShanRepeatInfo.PreUnlockId != 0 && !_0024orb._0024nLE(areaInfo.EntryId, configDataYunShanRepeatInfo.PreUnlockId))
		{
			_1 = 12906;
			return false;
		}
		int num = (_0024orb._0024nLE(areaInfo.EntryId, _1) ? configDataYunShanRepeatInfo.UseEnergy : configDataYunShanRepeatInfo.FirstUseEnergy);
		if (num > 0 && !m_compBasicBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024uFe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
		if (configDataYunShanRepeatInfo == null)
		{
			_1 = 12905;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			_1 = 12893;
			return false;
		}
		if (_0024dRc(areaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (!_0024orb._0024nLE(areaInfo.EntryId, _1))
		{
			_1 = 12907;
			return false;
		}
		if (!configDataYunShanRepeatInfo.IsLoop)
		{
			_1 = 12908;
			return false;
		}
		if (configDataYunShanRepeatInfo.UseEnergy > 0 && !m_compBasicBase._0024ZiD(configDataYunShanRepeatInfo.UseEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (configDataYunShanRepeatInfo.SweepItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataYunShanRepeatInfo.SweepItemId);
			if (configDataItemInfo == null)
			{
				_1 = 3022;
				return false;
			}
			if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataYunShanRepeatInfo.SweepItemId, 1))
			{
				_1 = 12910;
				return false;
			}
		}
		return true;
	}

	public IStaticActor _0024Pre(int _1, int _1)
	{
		if (_0024prb.TryGetValue(_1, out var value))
		{
			return value;
		}
		YunShanActorInfo yunShanActorInfo = _0024orb._0024FLE(_1, _1);
		if (yunShanActorInfo == null)
		{
			return null;
		}
		value = _0024fRc(yunShanActorInfo, _0024orb._0024lLE(_1));
		if (value != null)
		{
			_0024prb.Add(_1, value);
		}
		return value;
	}

	private IEnumerable<ParticularBufInfo> _0024CRc(int _1)
	{
		foreach (YunShanActorInfo item in _0024orb._0024gLE(_1))
		{
			foreach (int item2 in item._0024Vnb())
			{
				if (item2 == 0)
				{
					continue;
				}
				int num = _0024orb._0024cLE(_1, item2);
				ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(num);
				if (configDataYunShanGuardInfo == null)
				{
					continue;
				}
				foreach (int item3 in configDataYunShanGuardInfo.Buff)
				{
					yield return new ParticularBufInfo
					{
						BufId = item3,
						BufSrcType = BufSrcType.YunShan,
						CharId = item.CharId
					};
				}
			}
		}
	}

	public bool _0024qre(int _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024Qre(int _1, int _1, int _1)
	{
		_0024orb._0024bLE(_1, _1, _1);
		YunShanLogGuardInfo yunShanLogGuardInfo = new YunShanLogGuardInfo();
		yunShanLogGuardInfo.itemid = _1.ToString();
		yunShanLogGuardInfo.quantity = _1;
		_0024NRc(_1, null, null, YunShanEventTriggerType.YunShanEventTriggerType_None, YunShanLogAction.GetItem, _1: false, null, yunShanLogGuardInfo);
	}

	public bool _0024rre(int _1, int _1, out int _1)
	{
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo == null)
		{
			_1 = 12898;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			_1 = 12893;
			return false;
		}
		if (areaInfo.EntryId != _1)
		{
			_1 = 12911;
			return false;
		}
		if (!_0024OFe(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		_1 = 0;
		if (_0024orb._0024mLE(_1, _1))
		{
			return true;
		}
		_0024hRc(_1, _1);
		return true;
	}

	public bool _0024Rre(int _1, int _1, out int _1)
	{
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo == null)
		{
			_1 = 12898;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			_1 = 12893;
			return false;
		}
		if (areaInfo.EntryId != _1)
		{
			_1 = 12911;
			return false;
		}
		if (!_0024OFe(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		_0024orb._0024NLE(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024sre(int _1, int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_1 = 4002;
			return false;
		}
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		int num = _0024orb._0024lLE(_1);
		_0024iRc(_1, _1);
		_0024lRc(_1, num, out var _);
		_1 = 0;
		return true;
	}

	public bool _0024Sre(int _1, int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_1 = 4002;
			return false;
		}
		if (!ConfigDataLoader.Instance.GetAllConfigDataYunShanLevelInfo().Any())
		{
			_1 = 3101;
			return false;
		}
		int num = ConfigDataLoader.Instance.GetAllConfigDataYunShanLevelInfo().Max((KeyValuePair<int, ConfigDataYunShanLevelInfo> keyValuePair) => keyValuePair.Value.ID) + 1;
		if (_1 >= num)
		{
			_1 = 4002;
			return false;
		}
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		_0024orb._0024kLE(_1, _1, 0);
		_0024prb.Clear();
		_1 = 0;
		return true;
	}

	public bool _0024tre(int _1, int _1, out int _1)
	{
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		ConfigDataStaticActorPoolInfo value = ConfigDataLoader.Instance.GetAllConfigDataStaticActorPoolInfo().FirstOrDefault((KeyValuePair<int, ConfigDataStaticActorPoolInfo> keyValuePair) => keyValuePair.Value.PoolType == StaticActorPoolType.StaticActorPoolType_YunShan && keyValuePair.Value.Param1 == _1).Value;
		if (value == null || !value.FilterParams.Contains(_1))
		{
			_1 = 1026;
			return false;
		}
		if (_0024orb._0024FLE(_1, _1) != null)
		{
			_1 = 0;
			return true;
		}
		int num = _0024orb._0024lLE(_1);
		_0024orb._0024oLE(_1, _0024ERc(_1, num));
		_1 = 0;
		return true;
	}

	public bool _0024Tre(int _1, int _1, out int _1)
	{
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024orb._0024FLE(_1, _1) == null)
		{
			_1 = 4002;
			return false;
		}
		_0024KRc(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024ure(int _1, int _1, out int _1)
	{
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (!_0024orb._0024BLE(_1, _1))
		{
			_1 = 12903;
			return false;
		}
		int num = _0024orb._0024CLE(_1, _1);
		if (num > 0)
		{
			_0024orb._0024jLE(_1, num, _1);
		}
		_0024orb._0024pLE(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024Ure(int _1, out int _1)
	{
		_1 = 0;
		if (_0024dRc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		List<int> list = _0024orb._0024OLE(_1);
		if (list == null)
		{
			return true;
		}
		foreach (int item in list)
		{
			int num = _0024orb._0024CLE(_1, item);
			if (num > 0)
			{
				_0024orb._0024jLE(_1, num, item);
			}
			_0024orb._0024pLE(_1, item);
		}
		return true;
	}

	protected ILBOperationalActivityBase _0024dRc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_YunShan, ActivtyOpenLimitFlag.RewardEnd);
		if (iLBOperationalActivityBase != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024QIe().OperationalActivityParms;
			if (operationalActivityParms.Count > 0 && operationalActivityParms.get_Item(0).P1 == _1)
			{
				return iLBOperationalActivityBase;
			}
		}
		return null;
	}

	private void _0024DRc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() != OperationalActivityType.OperationalActivityType_YunShan)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		if (operationalActivityParms.Count == 0)
		{
			return;
		}
		int p = operationalActivityParms.get_Item(0).P1;
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p);
		if (configDataYunShanEntryInfo == null)
		{
			return;
		}
		_0024orb._0024aLE(p);
		if (!_0024orb._0024fLE(p))
		{
			int num = _0024orb._0024lLE(p);
			foreach (int initActor in configDataYunShanEntryInfo.InitActors)
			{
				_0024orb._0024eLE(p, _0024ERc(initActor, num));
			}
		}
		_0024orb._0024ALE(p);
	}

	protected void _0024eRc(int _1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		_0024orb._0024dLE(configDataYunShanAreaInfo.EntryId, _1);
	}

	private YunShanActorInfo _0024ERc(int _1, int _1)
	{
		YunShanActorInfo yunShanActorInfo = new YunShanActorInfo();
		yunShanActorInfo.CharId = _1;
		yunShanActorInfo.CanUse = true;
		ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(_1, _1);
		if (charSkillInfo == null)
		{
			return yunShanActorInfo;
		}
		IStaticActor staticActor = StaticActor.Builder._0024OoB(_1, _1, StaticActorSourceFromType.YunShanActor);
		if (staticActor == null)
		{
			return yunShanActorInfo;
		}
		staticActor._0024Pmd();
		int _2;
		foreach (int skill in charSkillInfo.Skills)
		{
			if (staticActor._0024rhC(_1: true, skill, out _2))
			{
				staticActor._0024Nmd(_1: true, skill, out _2);
				yunShanActorInfo.Skills.Add(skill);
			}
		}
		foreach (int passiveSkill in charSkillInfo.PassiveSkills)
		{
			if (staticActor._0024rhC(_1: false, passiveSkill, out _2))
			{
				staticActor._0024Nmd(_1: false, passiveSkill, out _2);
				yunShanActorInfo.PassiveSkills.Add(passiveSkill);
			}
		}
		return yunShanActorInfo;
	}

	private IStaticActor _0024fRc(YunShanActorInfo _1, int _1)
	{
		IStaticActor staticActor = StaticActor.Builder._0024OoB(_1.CharId, _1, StaticActorSourceFromType.YunShanActor);
		if (staticActor == null)
		{
			return null;
		}
		staticActor._0024Pmd();
		staticActor._0024lhC(_1.Skills);
		staticActor._0024OhC(_1.PassiveSkills);
		return staticActor;
	}

	private bool _0024FRc(int _1, out int _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo == null)
		{
			_1 = 12898;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			_1 = 12893;
			return false;
		}
		if (!_0024OFe(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		if (_0024dRc(areaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024orb._0024mLE(areaInfo.EntryId, _1))
		{
			_1 = 12899;
			return false;
		}
		foreach (int preEventId in configDataYunShanEventInfo.PreEventIds)
		{
			if (preEventId != 0 && !_0024orb._0024mLE(areaInfo.EntryId, preEventId))
			{
				_1 = 12900;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected void _0024gRc(int _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		m_compBattleBase._0024JJd(BattleType.BattleType_YunShan, areaInfo.EntryId, _1, configDataYunShanEventInfo.Param);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShan, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024GRc(int _1, YunShanEventBattleResult _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		int entryId = areaInfo.EntryId;
		bool flag = true;
		if (_1 != null)
		{
			flag = _1.IsWin;
		}
		_0024HRc(entryId, _1, _1);
		int num = 0;
		if (flag)
		{
			int num2 = _0024orb._0024lLE(entryId);
			num = configDataYunShanEventInfo.Exp;
			_0024iRc(entryId, num);
			if (num2 != _0024orb._0024lLE(entryId))
			{
				_0024NRc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.LevelUp, _1: true, num, null);
			}
			if (configDataYunShanEventInfo.JoinCharId > 0)
			{
				int num3 = _0024orb._0024lLE(entryId);
				_0024orb._0024eLE(entryId, _0024ERc(configDataYunShanEventInfo.JoinCharId, num3));
				_0024NRc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.JoinChar, _1: true, num, null);
			}
			if (configDataYunShanEventInfo.QuitCharId > 0)
			{
				_0024KRc(entryId, configDataYunShanEventInfo.QuitCharId);
			}
			_0024lRc(entryId, num2, out var _2);
			if (_2)
			{
				_0024NRc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.LearnSkill, _1: true, num, null);
			}
			_0024hRc(entryId, _1);
		}
		_0024NRc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.EventFinish, flag, num, null);
	}

	private void _0024hRc(int _1, int _1)
	{
		_0024orb._0024LLE(_1, _1);
		if (_0024Orb != null)
		{
			_0024Orb(_1, _1);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.YunShanEventFinish, _1, _1));
	}

	private void _0024HRc(int _1, int _1, YunShanEventBattleResult _1)
	{
		if (_1 == null || _1.Record == null)
		{
			return;
		}
		m_compBattleBase._0024pJd();
		string text = null;
		if (_1.CharIds != null)
		{
			List<YunShanEventFightCustomInfo> list = new List<YunShanEventFightCustomInfo>();
			foreach (int charId in _1.CharIds)
			{
				YunShanActorInfo yunShanActorInfo = _0024orb._0024FLE(_1, charId);
				if (yunShanActorInfo == null)
				{
					continue;
				}
				YunShanEventFightCustomInfo yunShanEventFightCustomInfo = new YunShanEventFightCustomInfo();
				yunShanEventFightCustomInfo.heroid = charId.ToString();
				int num = 0;
				foreach (int item in yunShanActorInfo._0024Vnb())
				{
					num++;
					int num2 = _0024orb._0024cLE(_1, item);
					if (num2 > 0)
					{
						yunShanEventFightCustomInfo.item.Add(num.ToString(), num2.ToString());
					}
				}
				list.Add(yunShanEventFightCustomInfo);
			}
			text = JsonConvert.SerializeObject(list);
		}
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShan, _1.Record.m_controlTypes.get_Item(0), _1.IsWin ? BattleResult.Win : BattleResult.Fail, _1.Record, _1.StatisticsInfo, null, null, text);
	}

	private void _0024iRc(int _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		_0024orb._0024KLE(_1, out var _2, out var _3);
		_3 += _1;
		bool flag = true;
		for (ConfigDataYunShanLevelInfo configDataYunShanLevelInfo = ConfigDataLoader.Instance.GetConfigDataYunShanLevelInfo(_2); configDataYunShanLevelInfo != null; configDataYunShanLevelInfo = ConfigDataLoader.Instance.GetConfigDataYunShanLevelInfo(_2))
		{
			if (_3 < configDataYunShanLevelInfo.Exp)
			{
				flag = false;
				break;
			}
			_2++;
			_3 -= configDataYunShanLevelInfo.Exp;
		}
		if (flag)
		{
			_3 = 0;
		}
		_0024orb._0024kLE(_1, _2, _3);
	}

	protected void _0024IRc(int _1, int _1, ushort _1, int _1)
	{
		if (_0024orb._0024JLE(_1, _1, _1) > 0)
		{
			_0024orb._0024ILE(_1, _1, _1);
		}
		int num = _0024orb._0024CLE(_1, _1);
		if (num > 0)
		{
			_0024orb._0024jLE(_1, num, _1);
		}
		_0024orb._0024iLE(_1, _1, _1, _1);
	}

	protected void _0024jRc(int _1, int _1, ushort _1)
	{
		_0024orb._0024ILE(_1, _1, _1);
	}

	protected void _0024JRc(int _1, int _1, bool _1, int _1)
	{
		_0024Pre(_1, _1)._0024Nmd(_1, _1, out var _);
		_0024orb._0024hLE(_1, _1, _1, _1);
	}

	protected void _0024kRc(int _1, int _1, bool _1, int _1)
	{
		_0024Pre(_1, _1)._0024pmd(_1, _1, out var _);
		_0024orb._0024HLE(_1, _1, _1, _1);
	}

	private void _0024KRc(int _1, int _1)
	{
		for (ushort num = 0; num < 2; num++)
		{
			_0024orb._0024ILE(_1, _1, num);
		}
		_0024orb._0024ELE(_1, _1);
		_0024prb.Remove(_1);
	}

	private void _0024lRc(int _1, int _1, out bool _1)
	{
		_1 = false;
		int num = _0024orb._0024lLE(_1);
		if (_1 >= num)
		{
			return;
		}
		foreach (int item in _0024orb._0024GLE(_1))
		{
			IStaticActor staticActor = _0024Pre(_1, item);
			if (staticActor == null)
			{
				continue;
			}
			staticActor._0024eld(num);
			ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(staticActor._0024MIC(), num);
			if (charSkillInfo == null)
			{
				continue;
			}
			int _2;
			foreach (int skill in charSkillInfo.Skills)
			{
				if (staticActor._0024rhC(_1: true, skill, out _2))
				{
					staticActor._0024Nmd(_1: true, skill, out _2);
					_0024orb._0024hLE(_1, staticActor._0024MIC(), _1: true, skill);
					_1 = true;
				}
			}
			foreach (int passiveSkill in charSkillInfo.PassiveSkills)
			{
				if (staticActor._0024rhC(_1: false, passiveSkill, out _2))
				{
					staticActor._0024Nmd(_1: false, passiveSkill, out _2);
					_0024orb._0024hLE(_1, staticActor._0024MIC(), _1: false, passiveSkill);
					_1 = true;
				}
			}
		}
	}

	protected void _0024LRc(int _1)
	{
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_YunShanRepeat, _1, configDataYunShanRepeatInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShanRepeat, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024mRc(int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
			ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
			bool flag = !_0024orb._0024nLE(areaInfo.EntryId, _1);
			int num = (flag ? configDataYunShanRepeatInfo.FirstUseEnergy : configDataYunShanRepeatInfo.UseEnergy);
			if (num > 0)
			{
				m_compBasicBase._0024BjD(-num, GameFunctionType.GameFunctionType_YunShan, _1: true, _1.ToString());
			}
			int num2 = (flag ? configDataYunShanRepeatInfo.FirstPlayerExp : configDataYunShanRepeatInfo.PlayerExp);
			if (num2 > 0)
			{
				m_compBasicBase._0024bjD(num2, GameFunctionType.GameFunctionType_YunShan, _1.ToString());
			}
			if (_1 != null && _1.Count > 0)
			{
				int num3 = (flag ? configDataYunShanRepeatInfo.FirstCharExp : configDataYunShanRepeatInfo.CharExp);
				foreach (int item in _1)
				{
					m_compCharacterBase._0024smD(item, num3, GameFunctionType.GameFunctionType_YunShan);
				}
			}
			if (flag)
			{
				_0024orb._0024MLE(areaInfo.EntryId, _1);
			}
		}
		m_compBattleBase._0024pJd();
		if (_1)
		{
			m_compBattleBase._0024Ckd(BattleType.BattleType_YunShanRepeat, _1, _1);
		}
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShanRepeat, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
	}

	protected void _0024MRc(int _1)
	{
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
		if (configDataYunShanRepeatInfo.SweepItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataYunShanRepeatInfo.SweepItemId);
			m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataYunShanRepeatInfo.SweepItemId, 1, GameFunctionType.GameFunctionType_YunShan, _1.ToString());
		}
		if (configDataYunShanRepeatInfo.UseEnergy > 0)
		{
			m_compBasicBase._0024BjD(-configDataYunShanRepeatInfo.UseEnergy, GameFunctionType.GameFunctionType_YunShan, _1: false, _1.ToString());
		}
		if (configDataYunShanRepeatInfo.PlayerExp > 0)
		{
			m_compBasicBase._0024bjD(configDataYunShanRepeatInfo.PlayerExp, GameFunctionType.GameFunctionType_YunShan, _1.ToString());
		}
	}

	private List<YunShanLogSkillInfo> _0024nRc(int _1, List<int> _1)
	{
		if (_1 == null)
		{
			return null;
		}
		List<YunShanLogSkillInfo> list = new List<YunShanLogSkillInfo>();
		foreach (int item in _1)
		{
			List<int> _2 = new List<int>();
			ConfigDataYunShanCharSkillInfo.GetCharSkills(item, _1, ref _2, ref _2);
			if (_2.Count != 0)
			{
				YunShanLogSkillInfo yunShanLogSkillInfo = new YunShanLogSkillInfo();
				yunShanLogSkillInfo.heroid = item.ToString();
				yunShanLogSkillInfo.skillid = _2;
				list.Add(yunShanLogSkillInfo);
			}
		}
		return list;
	}

	private void _0024NRc(int _1, int? _1, int? _1, YunShanEventTriggerType _1, YunShanLogAction _1, bool _1, int? _1, YunShanLogGuardInfo _1)
	{
		int num = _0024orb._0024lLE(_1);
		List<int> list = _0024orb._0024GLE(_1);
		List<YunShanLogSkillInfo> list2 = _0024nRc(num, list);
		m_operateLog.OutputYunShanOperateLog(_1, _1, _1, _1, _1, num, _1, list, list2, _1);
	}

	private IEnumerable<BattleType> _0024vre()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_YunShan,
			BattleType.BattleType_YunShanRepeat
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vre
		return this._0024vre();
	}

	private bool _0024Vre(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vre
		return this._0024Vre(_1, out _1);
	}

	private IEnumerable<int> _0024wre(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wre
		return this._0024wre(_1);
	}

	private BattleBase _0024Wre(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wre
		return this._0024Wre(_1, _1);
	}

	private void _0024xre(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xre
		this._0024xre(_1);
	}

	private void _0024Xre(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xre
		this._0024Xre(_1, out _1);
	}

	private BattleCamp _0024yre(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yre
		return this._0024yre(_1);
	}

	private bool _0024Yre(BattleType _1)
	{
		return _1 == BattleType.BattleType_YunShan;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yre
		return this._0024Yre(_1);
	}

	private bool _0024zre(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		int num = m_compBattleBase._0024IJd(0);
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
		{
			IStaticActor staticActor = _0024Pre(num, item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				_1 = 10024;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024hQB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicBase._0024ojD(), charInstanceInfo.m_charId);
				_1 = 1048;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zre
		return this._0024zre(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Zre(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zre
		this._0024Zre(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024aRe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aRe
		this._0024aRe(_1, ref _1, ref _1, _1);
	}

	private void _0024ARe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != null && _1 == BattleType.BattleType_YunShan)
		{
			int num = m_compBattleBase._0024IJd(0);
			IEnumerable<ParticularBufInfo> enumerable = _0024CRc(num);
			if (enumerable != null && enumerable.Any())
			{
				_1.AddRange(enumerable);
			}
		}
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ARe
		this._0024ARe(_1, _1, ref _1, ref _1);
	}

	private void _0024bRe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bRe
		this._0024bRe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024BRe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BRe
		return this._0024BRe(_1);
	}

	public bool _0024UFe(int _1, int _1)
	{
		ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(_1);
		if (configDataRefineDemonMaterialInfo == null)
		{
			return false;
		}
		if (configDataRefineDemonMaterialInfo.UnlockEvent == 0)
		{
			return true;
		}
		if (_0024orb._0024mLE(_1, configDataRefineDemonMaterialInfo.UnlockEvent))
		{
			return true;
		}
		return false;
	}

	public bool _0024vFe(int _1, RefineDemonFireLevel _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return false;
		}
		foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
		{
			ConfigDataRefineDemonFireLevelInfo configDataRefineDemonFireLevelInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonFireLevelInfo(material);
			if (configDataRefineDemonFireLevelInfo != null && configDataRefineDemonFireLevelInfo.RefineDemonFireLevel == _1)
			{
				if (_0024UFe(_1, material))
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public List<int> _0024VFe(int _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int condOrder in configDataRefineDemonEntryInfo.CondOrderList)
		{
			if (_0024orb._0024PLE(_1, condOrder))
			{
				continue;
			}
			ConfigDataRefineDemonOrderInfo configDataRefineDemonOrderInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderInfo(condOrder);
			bool flag = false;
			foreach (int item in configDataRefineDemonOrderInfo.UnlockCond)
			{
				if (!_0024UFe(_1, item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(condOrder);
			}
		}
		return list;
	}

	public int _0024wFe(int _1)
	{
		return _0024orb._0024QLE(_1);
	}

	public ConfigDataRefineDemonOrderDispatchInfo _0024WFe(int _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		int num = _0024wFe(_1);
		ConfigDataRefineDemonOrderDispatchInfo result = null;
		for (int i = 0; i < configDataRefineDemonEntryInfo.DispatchInfos.Count; i++)
		{
			ConfigDataRefineDemonOrderDispatchInfo configDataRefineDemonOrderDispatchInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderDispatchInfo(configDataRefineDemonEntryInfo.DispatchInfos.get_Item(i));
			if (num >= configDataRefineDemonOrderDispatchInfo.UnlockScore)
			{
				result = configDataRefineDemonOrderDispatchInfo;
			}
		}
		return result;
	}

	public bool _0024xFe(int _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(_1);
		if (configDataYunShanEntryInfo == null)
		{
			_1 = 12891;
			return false;
		}
		if (configDataYunShanEntryInfo.UnlockRefineDemonEventId != 0 && !_0024orb._0024mLE(_1, configDataYunShanEntryInfo.UnlockRefineDemonEventId))
		{
			_1 = 12913;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1) == null)
		{
			_1 = 12891;
			return false;
		}
		return true;
	}

	public bool _0024cRe(int _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return false;
		}
		foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
		{
			ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(material);
			if (configDataRefineDemonMaterialInfo.UnlockEvent != 0 && !_0024orb._0024mLE(_1, configDataRefineDemonMaterialInfo.UnlockEvent))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024CRe(int _1, int _1)
	{
		return _0024orb._0024PLE(_1, _1);
	}

	protected void _0024oRc(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		int score = _1.Score;
		List<int> fixOrderList = _1.FixOrderList;
		int num = _0024orb._0024QLE(_1);
		if (score > num)
		{
			_0024orb._0024rLE(_1, score, m_compBasicBase._0024NTd());
		}
		foreach (int item in fixOrderList)
		{
			_0024orb._0024qLE(_1, item);
		}
		int num2 = _1.RandomOrderCount + _1.BonusOrderCount + fixOrderList.Count;
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.YunShanRefineDemonMiniGameFinish, 5);
		objectGameEvent._0024chb(0, _1);
		objectGameEvent._0024chb(1, score);
		objectGameEvent._0024chb(2, num);
		objectGameEvent._0024chb(3, num2);
		objectGameEvent._0024chb(4, _1.BonusOrderCount);
		m_compEventPipeBase._0024QsD(objectGameEvent);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_YunShanRefineDemon, null, ScoreChangeType.ScoreChangeType_None, num, score, 0, 0);
	}
}
