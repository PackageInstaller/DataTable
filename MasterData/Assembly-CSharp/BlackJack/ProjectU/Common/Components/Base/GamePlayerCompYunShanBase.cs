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

	private IYunShanDataContainerBase _0024Rob;

	[CompilerGenerated]
	private Action<int, int> _0024sob;

	private Dictionary<int, IStaticActor> _0024Sob = new Dictionary<int, IStaticActor>();

	public event Action<int, int> EventOnYunShanEventFinish
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024sob;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024sob, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024sob;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024sob, value2, action2);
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
		_0024Rob = _0024kPB()._0024Bmd();
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_YunShan)
			{
				RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					int p = operationalActivityParms.get_Item(0).P1;
					ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p);
					if (configDataYunShanEntryInfo != null)
					{
						_0024Rob._0024JeE(p);
						if (!_0024Rob._0024OeE(p))
						{
							int num = _0024Rob._0024UeE(p);
							foreach (int initActor in configDataYunShanEntryInfo.InitActors)
							{
								_0024Rob._0024NeE(p, _0024MNc(initActor, num));
							}
						}
						_0024Rob._0024keE(p);
					}
				}
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_YunShan);
		if (iLBOperationalActivityBase != null && dateTime < iLBOperationalActivityBase._0024GCe())
		{
			_0024LNc(iLBOperationalActivityBase);
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public bool _0024RZD(int _1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		if (configDataYunShanAreaInfo == null)
		{
			return false;
		}
		if (configDataYunShanAreaInfo.UnlockEventId != 0 && !_0024Rob._0024VeE(configDataYunShanAreaInfo.EntryId, configDataYunShanAreaInfo.UnlockEventId))
		{
			return false;
		}
		if (configDataYunShanAreaInfo.DelayDays <= 0)
		{
			return true;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024lNc(configDataYunShanAreaInfo.EntryId);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime dateTime = iLBOperationalActivityBase._0024FCe().AddDays(configDataYunShanAreaInfo.DelayDays);
		dateTime = m_compBasicBase._0024fDD(dateTime);
		return dateTime <= m_compBasicBase._0024Jpd();
	}

	public bool _0024fAD(int _1, int _1)
	{
		return _0024Rob._0024VeE(_1, _1);
	}

	public bool _0024sZD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		if (configDataYunShanAreaInfo == null)
		{
			_1 = 12894;
			return false;
		}
		if (!_0024RZD(configDataYunShanAreaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		if (_0024lNc(configDataYunShanAreaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024Rob._0024neE(configDataYunShanAreaInfo.EntryId, _1))
		{
			_1 = 12896;
			return false;
		}
		foreach (int item in configDataYunShanAreaInfo.GetEventInProgress())
		{
			if (!_0024Rob._0024VeE(configDataYunShanAreaInfo.EntryId, item))
			{
				_1 = 12897;
				return false;
			}
		}
		return true;
	}

	public IEnumerable<IStaticActor> _0024SZD(int _1)
	{
		foreach (YunShanActorInfo item in _0024Rob._0024PeE(_1))
		{
			IStaticActor staticActor = _0024VKe(_1, item.CharId);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public bool _0024tZD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (!_0024NNc(_1, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1).TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			_1 = 12901;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024TZD(int _1, YunShanEventBattleParam _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (!_0024NNc(_1, out _1))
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

	public void _0024uZD(int _1, out int _1, out int _1)
	{
		_0024Rob._0024ueE(_1, out _1, out _1);
	}

	public bool _0024UZD(int _1, int _1, ushort _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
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
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (configDataYunShanEntryInfo.UnlockGuardEventId != 0 && !_0024Rob._0024VeE(_1, configDataYunShanEntryInfo.UnlockGuardEventId))
		{
			_1 = 12912;
			return false;
		}
		if (_0024Rob._0024peE(_1, _1) == null)
		{
			_1 = 3200;
			return false;
		}
		int num = _0024Rob._0024teE(_1, _1, _1);
		if (num > 0 && num == _1)
		{
			_1 = 12902;
			return false;
		}
		if (!_0024Rob._0024leE(_1, _1))
		{
			_1 = 12903;
			return false;
		}
		if (_0024Rob._0024meE(_1, _1) == _1)
		{
			_1 = 12902;
			return false;
		}
		return true;
	}

	public bool _0024vZD(int _1, int _1, ushort _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024Rob._0024peE(_1, _1) == null)
		{
			_1 = 3200;
			return false;
		}
		if (_0024Rob._0024teE(_1, _1, _1) == 0)
		{
			_1 = 12904;
			return false;
		}
		return true;
	}

	public bool _0024VZD(int _1, int _1, bool _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		IStaticActor staticActor = _0024VKe(_1, _1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		int num = _0024Rob._0024UeE(_1);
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
		return staticActor._0024VCC(_1, _1, out _1);
	}

	public bool _0024wZD(int _1, int _1, bool _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		IStaticActor staticActor = _0024VKe(_1, _1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024LHd(_1, _1, out _1);
	}

	public bool _0024WZD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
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
		if (!_0024RZD(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		if (_0024lNc(areaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (configDataYunShanRepeatInfo.PreUnlockId != 0 && !_0024Rob._0024WeE(areaInfo.EntryId, configDataYunShanRepeatInfo.PreUnlockId))
		{
			_1 = 12906;
			return false;
		}
		int num = (_0024Rob._0024WeE(areaInfo.EntryId, _1) ? configDataYunShanRepeatInfo.UseEnergy : configDataYunShanRepeatInfo.FirstUseEnergy);
		if (num > 0 && !m_compBasicBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024xZD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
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
		if (_0024lNc(areaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (!_0024Rob._0024WeE(areaInfo.EntryId, _1))
		{
			_1 = 12907;
			return false;
		}
		if (!configDataYunShanRepeatInfo.IsLoop)
		{
			_1 = 12908;
			return false;
		}
		if (configDataYunShanRepeatInfo.UseEnergy > 0 && !m_compBasicBase._0024bDD(configDataYunShanRepeatInfo.UseEnergy))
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
			if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataYunShanRepeatInfo.SweepItemId, 1))
			{
				_1 = 12910;
				return false;
			}
		}
		return true;
	}

	public IStaticActor _0024VKe(int _1, int _1)
	{
		if (_0024Sob.TryGetValue(_1, out var value))
		{
			return value;
		}
		YunShanActorInfo yunShanActorInfo = _0024Rob._0024peE(_1, _1);
		if (yunShanActorInfo == null)
		{
			return null;
		}
		value = _0024nNc(yunShanActorInfo, _0024Rob._0024UeE(_1));
		if (value != null)
		{
			_0024Sob.Add(_1, value);
		}
		return value;
	}

	private IEnumerable<ParticularBufInfo> _0024KNc(int _1)
	{
		foreach (YunShanActorInfo item in _0024Rob._0024PeE(_1))
		{
			foreach (int item2 in item._0024snb())
			{
				if (item2 == 0)
				{
					continue;
				}
				int num = _0024Rob._0024LeE(_1, item2);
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

	public bool _0024wKe(int _1, int _1, out int _1)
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

	public void _0024WKe(int _1, int _1, int _1)
	{
		_0024Rob._0024KeE(_1, _1, _1);
		YunShanLogGuardInfo yunShanLogGuardInfo = new YunShanLogGuardInfo();
		yunShanLogGuardInfo.itemid = _1.ToString();
		yunShanLogGuardInfo.quantity = _1;
		_0024VNc(_1, null, null, YunShanEventTriggerType.YunShanEventTriggerType_None, YunShanLogAction.GetItem, _1: false, null, yunShanLogGuardInfo);
	}

	public bool _0024xKe(int _1, int _1, out int _1)
	{
		if (_0024lNc(_1) == null)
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
		if (!_0024RZD(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		_1 = 0;
		if (_0024Rob._0024VeE(_1, _1))
		{
			return true;
		}
		_0024pNc(_1, _1);
		return true;
	}

	public bool _0024XKe(int _1, int _1, out int _1)
	{
		if (_0024lNc(_1) == null)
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
		if (!_0024RZD(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		_0024Rob._0024xeE(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024yKe(int _1, int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_1 = 4002;
			return false;
		}
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		int num = _0024Rob._0024UeE(_1);
		_0024qNc(_1, _1);
		_0024tNc(_1, num, out var _);
		_1 = 0;
		return true;
	}

	public bool _0024YKe(int _1, int _1, out int _1)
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
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		_0024Rob._0024TeE(_1, _1, 0);
		_0024Sob.Clear();
		_1 = 0;
		return true;
	}

	public bool _0024zKe(int _1, int _1, out int _1)
	{
		if (_0024lNc(_1) == null)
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
		if (_0024Rob._0024peE(_1, _1) != null)
		{
			_1 = 0;
			return true;
		}
		int num = _0024Rob._0024UeE(_1);
		_0024Rob._0024XeE(_1, _0024MNc(_1, num));
		_1 = 0;
		return true;
	}

	public bool _0024ZKe(int _1, int _1, out int _1)
	{
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024Rob._0024peE(_1, _1) == null)
		{
			_1 = 4002;
			return false;
		}
		_0024SNc(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024ale(int _1, int _1, out int _1)
	{
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		if (!_0024Rob._0024leE(_1, _1))
		{
			_1 = 12903;
			return false;
		}
		int num = _0024Rob._0024meE(_1, _1);
		if (num > 0)
		{
			_0024Rob._0024SeE(_1, num, _1);
		}
		_0024Rob._0024YeE(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024Ale(int _1, out int _1)
	{
		_1 = 0;
		if (_0024lNc(_1) == null)
		{
			_1 = 6955;
			return false;
		}
		List<int> list = _0024Rob._0024yeE(_1);
		if (list == null)
		{
			return true;
		}
		foreach (int item in list)
		{
			int num = _0024Rob._0024meE(_1, item);
			if (num > 0)
			{
				_0024Rob._0024SeE(_1, num, item);
			}
			_0024Rob._0024YeE(_1, item);
		}
		return true;
	}

	protected ILBOperationalActivityBase _0024lNc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_YunShan, ActivtyOpenLimitFlag.RewardEnd);
		if (iLBOperationalActivityBase != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
			if (operationalActivityParms.Count > 0 && operationalActivityParms.get_Item(0).P1 == _1)
			{
				return iLBOperationalActivityBase;
			}
		}
		return null;
	}

	private void _0024LNc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() != OperationalActivityType.OperationalActivityType_YunShan)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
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
		_0024Rob._0024JeE(p);
		if (!_0024Rob._0024OeE(p))
		{
			int num = _0024Rob._0024UeE(p);
			foreach (int initActor in configDataYunShanEntryInfo.InitActors)
			{
				_0024Rob._0024NeE(p, _0024MNc(initActor, num));
			}
		}
		_0024Rob._0024keE(p);
	}

	protected void _0024mNc(int _1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		_0024Rob._0024MeE(configDataYunShanAreaInfo.EntryId, _1);
	}

	private YunShanActorInfo _0024MNc(int _1, int _1)
	{
		YunShanActorInfo yunShanActorInfo = new YunShanActorInfo();
		yunShanActorInfo.CharId = _1;
		yunShanActorInfo.CanUse = true;
		ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(_1, _1);
		if (charSkillInfo == null)
		{
			return yunShanActorInfo;
		}
		IStaticActor staticActor = StaticActor.Builder._0024TnB(_1, _1, StaticActorSourceFromType.YunShanActor);
		if (staticActor == null)
		{
			return yunShanActorInfo;
		}
		staticActor._0024nHd();
		int _2;
		foreach (int skill in charSkillInfo.Skills)
		{
			if (staticActor._0024VCC(_1: true, skill, out _2))
			{
				staticActor._0024lHd(_1: true, skill, out _2);
				yunShanActorInfo.Skills.Add(skill);
			}
		}
		foreach (int passiveSkill in charSkillInfo.PassiveSkills)
		{
			if (staticActor._0024VCC(_1: false, passiveSkill, out _2))
			{
				staticActor._0024lHd(_1: false, passiveSkill, out _2);
				yunShanActorInfo.PassiveSkills.Add(passiveSkill);
			}
		}
		return yunShanActorInfo;
	}

	private IStaticActor _0024nNc(YunShanActorInfo _1, int _1)
	{
		IStaticActor staticActor = StaticActor.Builder._0024TnB(_1.CharId, _1, StaticActorSourceFromType.YunShanActor);
		if (staticActor == null)
		{
			return null;
		}
		staticActor._0024nHd();
		staticActor._0024PCC(_1.Skills);
		staticActor._0024tCC(_1.PassiveSkills);
		return staticActor;
	}

	private bool _0024NNc(int _1, out int _1)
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
		if (!_0024RZD(areaInfo.ID))
		{
			_1 = 12895;
			return false;
		}
		if (_0024lNc(areaInfo.EntryId) == null)
		{
			_1 = 6955;
			return false;
		}
		if (_0024Rob._0024VeE(areaInfo.EntryId, _1))
		{
			_1 = 12899;
			return false;
		}
		foreach (int preEventId in configDataYunShanEventInfo.PreEventIds)
		{
			if (preEventId != 0 && !_0024Rob._0024VeE(areaInfo.EntryId, preEventId))
			{
				_1 = 12900;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected void _0024oNc(int _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		m_compBattleBase._0024Hfd(BattleType.BattleType_YunShan, areaInfo.EntryId, _1, configDataYunShanEventInfo.Param);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShan, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024ONc(int _1, YunShanEventBattleResult _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		int entryId = areaInfo.EntryId;
		bool flag = true;
		if (_1 != null)
		{
			flag = _1.IsWin;
		}
		_0024PNc(entryId, _1, _1);
		int num = 0;
		if (flag)
		{
			int num2 = _0024Rob._0024UeE(entryId);
			num = configDataYunShanEventInfo.Exp;
			_0024qNc(entryId, num);
			if (num2 != _0024Rob._0024UeE(entryId))
			{
				_0024VNc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.LevelUp, _1: true, num, null);
			}
			if (configDataYunShanEventInfo.JoinCharId > 0)
			{
				int num3 = _0024Rob._0024UeE(entryId);
				_0024Rob._0024NeE(entryId, _0024MNc(configDataYunShanEventInfo.JoinCharId, num3));
				_0024VNc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.JoinChar, _1: true, num, null);
			}
			if (configDataYunShanEventInfo.QuitCharId > 0)
			{
				_0024SNc(entryId, configDataYunShanEventInfo.QuitCharId);
			}
			_0024tNc(entryId, num2, out var _2);
			if (_2)
			{
				_0024VNc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.LearnSkill, _1: true, num, null);
			}
			_0024pNc(entryId, _1);
		}
		_0024VNc(entryId, areaInfo.ID, _1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.EventFinish, flag, num, null);
	}

	private void _0024pNc(int _1, int _1)
	{
		_0024Rob._0024veE(_1, _1);
		if (_0024sob != null)
		{
			_0024sob(_1, _1);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.YunShanEventFinish, _1, _1));
	}

	private void _0024PNc(int _1, int _1, YunShanEventBattleResult _1)
	{
		if (_1 == null || _1.Record == null)
		{
			return;
		}
		m_compBattleBase._0024nfd();
		string text = null;
		if (_1.CharIds != null)
		{
			List<YunShanEventFightCustomInfo> list = new List<YunShanEventFightCustomInfo>();
			foreach (int charId in _1.CharIds)
			{
				YunShanActorInfo yunShanActorInfo = _0024Rob._0024peE(_1, charId);
				if (yunShanActorInfo == null)
				{
					continue;
				}
				YunShanEventFightCustomInfo yunShanEventFightCustomInfo = new YunShanEventFightCustomInfo();
				yunShanEventFightCustomInfo.heroid = charId.ToString();
				int num = 0;
				foreach (int item in yunShanActorInfo._0024snb())
				{
					num++;
					int num2 = _0024Rob._0024LeE(_1, item);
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

	private void _0024qNc(int _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		_0024Rob._0024ueE(_1, out var _2, out var _3);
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
		_0024Rob._0024TeE(_1, _2, _3);
	}

	protected void _0024QNc(int _1, int _1, ushort _1, int _1)
	{
		if (_0024Rob._0024teE(_1, _1, _1) > 0)
		{
			_0024Rob._0024seE(_1, _1, _1);
		}
		int num = _0024Rob._0024meE(_1, _1);
		if (num > 0)
		{
			_0024Rob._0024SeE(_1, num, _1);
		}
		_0024Rob._0024ReE(_1, _1, _1, _1);
	}

	protected void _0024rNc(int _1, int _1, ushort _1)
	{
		_0024Rob._0024seE(_1, _1, _1);
	}

	protected void _0024RNc(int _1, int _1, bool _1, int _1)
	{
		_0024VKe(_1, _1)._0024lHd(_1, _1, out var _);
		_0024Rob._0024QeE(_1, _1, _1, _1);
	}

	protected void _0024sNc(int _1, int _1, bool _1, int _1)
	{
		_0024VKe(_1, _1)._0024MHd(_1, _1, out var _);
		_0024Rob._0024reE(_1, _1, _1, _1);
	}

	private void _0024SNc(int _1, int _1)
	{
		for (ushort num = 0; num < 2; num++)
		{
			_0024Rob._0024seE(_1, _1, num);
		}
		_0024Rob._0024oeE(_1, _1);
		_0024Sob.Remove(_1);
	}

	private void _0024tNc(int _1, int _1, out bool _1)
	{
		_1 = false;
		int num = _0024Rob._0024UeE(_1);
		if (_1 >= num)
		{
			return;
		}
		foreach (int item in _0024Rob._0024qeE(_1))
		{
			IStaticActor staticActor = _0024VKe(_1, item);
			if (staticActor == null)
			{
				continue;
			}
			staticActor._0024BGd(num);
			ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(staticActor._0024QeC(), num);
			if (charSkillInfo == null)
			{
				continue;
			}
			int _2;
			foreach (int skill in charSkillInfo.Skills)
			{
				if (staticActor._0024VCC(_1: true, skill, out _2))
				{
					staticActor._0024lHd(_1: true, skill, out _2);
					_0024Rob._0024QeE(_1, staticActor._0024QeC(), _1: true, skill);
					_1 = true;
				}
			}
			foreach (int passiveSkill in charSkillInfo.PassiveSkills)
			{
				if (staticActor._0024VCC(_1: false, passiveSkill, out _2))
				{
					staticActor._0024lHd(_1: false, passiveSkill, out _2);
					_0024Rob._0024QeE(_1, staticActor._0024QeC(), _1: false, passiveSkill);
					_1 = true;
				}
			}
		}
	}

	protected void _0024TNc(int _1)
	{
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_YunShanRepeat, _1, configDataYunShanRepeatInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShanRepeat, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024uNc(int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
			ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
			bool flag = !_0024Rob._0024WeE(areaInfo.EntryId, _1);
			int num = (flag ? configDataYunShanRepeatInfo.FirstUseEnergy : configDataYunShanRepeatInfo.UseEnergy);
			if (num > 0)
			{
				m_compBasicBase._0024deD(-num, GameFunctionType.GameFunctionType_YunShan, _1: true, _1.ToString());
			}
			int num2 = (flag ? configDataYunShanRepeatInfo.FirstPlayerExp : configDataYunShanRepeatInfo.PlayerExp);
			if (num2 > 0)
			{
				m_compBasicBase._0024CeD(num2, GameFunctionType.GameFunctionType_YunShan, _1.ToString());
			}
			if (_1 != null && _1.Count > 0)
			{
				int num3 = (flag ? configDataYunShanRepeatInfo.FirstCharExp : configDataYunShanRepeatInfo.CharExp);
				foreach (int item in _1)
				{
					m_compCharacterBase._0024chD(item, num3, GameFunctionType.GameFunctionType_YunShan);
				}
			}
			if (flag)
			{
				_0024Rob._0024weE(areaInfo.EntryId, _1);
			}
		}
		m_compBattleBase._0024nfd();
		if (_1)
		{
			m_compBattleBase._0024aFd(BattleType.BattleType_YunShanRepeat, _1, _1);
		}
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YunShanRepeat, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
	}

	protected void _0024UNc(int _1)
	{
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
		if (configDataYunShanRepeatInfo.SweepItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataYunShanRepeatInfo.SweepItemId);
			m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataYunShanRepeatInfo.SweepItemId, 1, GameFunctionType.GameFunctionType_YunShan, _1.ToString());
		}
		if (configDataYunShanRepeatInfo.UseEnergy > 0)
		{
			m_compBasicBase._0024deD(-configDataYunShanRepeatInfo.UseEnergy, GameFunctionType.GameFunctionType_YunShan, _1: false, _1.ToString());
		}
		if (configDataYunShanRepeatInfo.PlayerExp > 0)
		{
			m_compBasicBase._0024CeD(configDataYunShanRepeatInfo.PlayerExp, GameFunctionType.GameFunctionType_YunShan, _1.ToString());
		}
	}

	private List<YunShanLogSkillInfo> _0024vNc(int _1, List<int> _1)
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

	private void _0024VNc(int _1, int? _1, int? _1, YunShanEventTriggerType _1, YunShanLogAction _1, bool _1, int? _1, YunShanLogGuardInfo _1)
	{
		int num = _0024Rob._0024UeE(_1);
		List<int> list = _0024Rob._0024qeE(_1);
		List<YunShanLogSkillInfo> list2 = _0024vNc(num, list);
		m_operateLog.OutputYunShanOperateLog(_1, _1, _1, _1, _1, num, _1, list, list2, _1);
	}

	private IEnumerable<BattleType> _0024ble()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_YunShan,
			BattleType.BattleType_YunShanRepeat
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ble
		return this._0024ble();
	}

	private bool _0024Ble(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ble
		return this._0024Ble(_1, out _1);
	}

	private IEnumerable<int> _0024cle(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cle
		return this._0024cle(_1);
	}

	private BattleBase _0024Cle(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cle
		return this._0024Cle(_1, _1);
	}

	private void _0024dle(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dle
		this._0024dle(_1);
	}

	private void _0024Dle(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dle
		this._0024Dle(_1, out _1);
	}

	private BattleCamp _0024ele(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ele
		return this._0024ele(_1);
	}

	private bool _0024Ele(BattleType _1)
	{
		return _1 == BattleType.BattleType_YunShan;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ele
		return this._0024Ele(_1);
	}

	private bool _0024fle(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		int num = m_compBattleBase._0024Gfd(0);
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
		{
			IStaticActor staticActor = _0024VKe(num, item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				_1 = 10024;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024mPB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicBase._0024PeD(), charInstanceInfo.m_charId);
				_1 = 1048;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fle
		return this._0024fle(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Fle(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fle
		this._0024Fle(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024gle(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gle
		this._0024gle(_1, ref _1, ref _1, _1);
	}

	private void _0024Gle(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != null && _1 == BattleType.BattleType_YunShan)
		{
			int num = m_compBattleBase._0024Gfd(0);
			IEnumerable<ParticularBufInfo> enumerable = _0024KNc(num);
			if (enumerable != null && enumerable.Any())
			{
				_1.AddRange(enumerable);
			}
		}
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gle
		this._0024Gle(_1, _1, ref _1, ref _1);
	}

	private void _0024hle(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hle
		this._0024hle(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Hle(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hle
		return this._0024Hle(_1);
	}

	public bool _0024XZD(int _1, int _1)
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
		if (_0024Rob._0024VeE(_1, configDataRefineDemonMaterialInfo.UnlockEvent))
		{
			return true;
		}
		return false;
	}

	public bool _0024yZD(int _1, RefineDemonFireLevel _1)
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
				if (_0024XZD(_1, material))
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public List<int> _0024YZD(int _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int condOrder in configDataRefineDemonEntryInfo.CondOrderList)
		{
			if (_0024Rob._0024zeE(_1, condOrder))
			{
				continue;
			}
			ConfigDataRefineDemonOrderInfo configDataRefineDemonOrderInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderInfo(condOrder);
			bool flag = false;
			foreach (int item in configDataRefineDemonOrderInfo.UnlockCond)
			{
				if (!_0024XZD(_1, item))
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

	public int _0024zZD(int _1)
	{
		return _0024Rob._0024aEE(_1);
	}

	public ConfigDataRefineDemonOrderDispatchInfo _0024ZZD(int _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		int num = _0024zZD(_1);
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

	public bool _0024aae(int _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_YunShan, out _1))
		{
			return false;
		}
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(_1);
		if (configDataYunShanEntryInfo == null)
		{
			_1 = 12891;
			return false;
		}
		if (configDataYunShanEntryInfo.UnlockRefineDemonEventId != 0 && !_0024Rob._0024VeE(_1, configDataYunShanEntryInfo.UnlockRefineDemonEventId))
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

	public bool _0024ile(int _1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(_1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return false;
		}
		foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
		{
			ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(material);
			if (configDataRefineDemonMaterialInfo.UnlockEvent != 0 && !_0024Rob._0024VeE(_1, configDataRefineDemonMaterialInfo.UnlockEvent))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Ile(int _1, int _1)
	{
		return _0024Rob._0024zeE(_1, _1);
	}

	protected void _0024wNc(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		int score = _1.Score;
		List<int> fixOrderList = _1.FixOrderList;
		int num = _0024Rob._0024aEE(_1);
		if (score > num)
		{
			_0024Rob._0024AEE(_1, score, m_compBasicBase._0024Jpd());
		}
		foreach (int item in fixOrderList)
		{
			_0024Rob._0024ZeE(_1, item);
		}
		int num2 = _1.RandomOrderCount + _1.BonusOrderCount + fixOrderList.Count;
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.YunShanRefineDemonMiniGameFinish, 5);
		objectGameEvent._0024ZGb(0, _1);
		objectGameEvent._0024ZGb(1, score);
		objectGameEvent._0024ZGb(2, num);
		objectGameEvent._0024ZGb(3, num2);
		objectGameEvent._0024ZGb(4, _1.BonusOrderCount);
		m_compEventPipeBase._0024AnD(objectGameEvent);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_YunShanRefineDemon, null, ScoreChangeType.ScoreChangeType_None, num, score, 0, 0);
	}
}
