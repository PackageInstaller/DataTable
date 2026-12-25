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

public abstract class GamePlayerCompYunShanBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompYunShanBase, IGamePlayerComp, IGamePlayerYunShanBase, ICustomizedProviderForBattle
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

	private IYunShanDataContainerBase _0024KRb;

	[CompilerGenerated]
	private Action<int, int> _0024lRb;

	private Dictionary<int, IStaticActor> _0024LRb = new Dictionary<int, IStaticActor>();

	public event Action<int, int> EventOnYunShanEventFinish
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024lRb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024lRb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lRb, value2, action2);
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
		_0024KRb = _0024NrB()._0024GRd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_YunShan)
			{
				RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
				if (operationalActivityParms.Count != 0)
				{
					int p2 = operationalActivityParms.get_Item(0).P1;
					ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p2);
					if (configDataYunShanEntryInfo != null)
					{
						_0024KRb._0024RME(p2);
						if (!_0024KRb._0024WME(p2))
						{
							int p3 = _0024KRb._0024CnE(p2);
							foreach (int initActor in configDataYunShanEntryInfo.InitActors)
							{
								_0024KRb._0024VME(p2, _0024Ysc(initActor, p3));
							}
						}
						_0024KRb._0024sME(p2);
					}
				}
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_YunShan);
		if (iLBOperationalActivityBase != null && dateTime < iLBOperationalActivityBase._0024Hke())
		{
			_0024Xsc(iLBOperationalActivityBase);
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public bool _0024zGe(int p1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1);
		if (configDataYunShanAreaInfo == null)
		{
			return false;
		}
		if (configDataYunShanAreaInfo.UnlockEventId != 0 && !_0024KRb._0024DnE(configDataYunShanAreaInfo.EntryId, configDataYunShanAreaInfo.UnlockEventId))
		{
			return false;
		}
		if (configDataYunShanAreaInfo.DelayDays <= 0)
		{
			return true;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xsc(configDataYunShanAreaInfo.EntryId);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime p2 = iLBOperationalActivityBase._0024Gke().AddDays(configDataYunShanAreaInfo.DelayDays);
		p2 = m_compBasicBase._0024FJD(p2);
		return p2 <= m_compBasicBase._0024PUd();
	}

	public bool _0024FGD(int p1, int p2)
	{
		return _0024KRb._0024DnE(p1, p2);
	}

	public bool _0024ZGe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p2))
		{
			return false;
		}
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1);
		if (configDataYunShanAreaInfo == null)
		{
			p2 = 12894;
			return false;
		}
		if (!_0024zGe(configDataYunShanAreaInfo.ID))
		{
			p2 = 12895;
			return false;
		}
		if (_0024xsc(configDataYunShanAreaInfo.EntryId) == null)
		{
			p2 = 6955;
			return false;
		}
		if (_0024KRb._0024vME(configDataYunShanAreaInfo.EntryId, p1))
		{
			p2 = 12896;
			return false;
		}
		foreach (int item in configDataYunShanAreaInfo.GetEventInProgress())
		{
			if (!_0024KRb._0024DnE(configDataYunShanAreaInfo.EntryId, item))
			{
				p2 = 12897;
				return false;
			}
		}
		return true;
	}

	public IEnumerable<IStaticActor> _0024ahe(int p1)
	{
		foreach (YunShanActorInfo item in _0024KRb._0024XME(p1))
		{
			IStaticActor staticActor = _0024ESe(p1, item.CharId);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public bool _0024Ahe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p2))
		{
			return false;
		}
		if (!_0024Zsc(p1, out p2))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1).TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			p2 = 12901;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024bhe(int p1, YunShanEventBattleParam p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p3))
		{
			return false;
		}
		if (!_0024Zsc(p1, out p3))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1).TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle && p2 == null)
		{
			p3 = -33;
			return false;
		}
		return true;
	}

	public void _0024Bhe(int p1, out int p2, out int p3)
	{
		_0024KRb._0024cnE(p1, out p2, out p3);
	}

	public bool _0024che(int p1, int p2, ushort p3, int p4, out int p5)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p5))
		{
			return false;
		}
		if (p3 >= 2)
		{
			p5 = -33;
			return false;
		}
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p1);
		if (configDataYunShanEntryInfo == null)
		{
			p5 = 12911;
			return false;
		}
		if (_0024xsc(p1) == null)
		{
			p5 = 6955;
			return false;
		}
		if (configDataYunShanEntryInfo.UnlockGuardEventId != 0 && !_0024KRb._0024DnE(p1, configDataYunShanEntryInfo.UnlockGuardEventId))
		{
			p5 = 12912;
			return false;
		}
		if (_0024KRb._0024xME(p1, p2) == null)
		{
			p5 = 3200;
			return false;
		}
		int num = _0024KRb._0024bnE(p1, p2, p3);
		if (num > 0 && num == p4)
		{
			p5 = 12902;
			return false;
		}
		if (!_0024KRb._0024tME(p1, p4))
		{
			p5 = 12903;
			return false;
		}
		if (_0024KRb._0024uME(p1, p4) == p2)
		{
			p5 = 12902;
			return false;
		}
		return true;
	}

	public bool _0024Che(int p1, int p2, ushort p3, out int p4)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p4))
		{
			return false;
		}
		if (_0024xsc(p1) == null)
		{
			p4 = 6955;
			return false;
		}
		if (_0024KRb._0024xME(p1, p2) == null)
		{
			p4 = 3200;
			return false;
		}
		if (_0024KRb._0024bnE(p1, p2, p3) == 0)
		{
			p4 = 12904;
			return false;
		}
		return true;
	}

	public bool _0024dhe(int p1, int p2, bool p3, int p4, out int p5)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p5))
		{
			return false;
		}
		if (_0024xsc(p1) == null)
		{
			p5 = 6955;
			return false;
		}
		IStaticActor staticActor = _0024ESe(p1, p2);
		if (staticActor == null)
		{
			p5 = 3200;
			return false;
		}
		int p6 = _0024KRb._0024CnE(p1);
		ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(p2, p6);
		if (charSkillInfo == null)
		{
			p5 = 1025;
			return false;
		}
		if (!(p3 ? charSkillInfo.Skills : charSkillInfo.PassiveSkills).Contains(p4))
		{
			p5 = 1025;
			return false;
		}
		return staticActor._0024niC(p3, p4, out p5);
	}

	public bool _0024Dhe(int p1, int p2, bool p3, int p4, out int p5)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p5))
		{
			return false;
		}
		if (_0024xsc(p1) == null)
		{
			p5 = 6955;
			return false;
		}
		IStaticActor staticActor = _0024ESe(p1, p2);
		if (staticActor == null)
		{
			p5 = 3200;
			return false;
		}
		return staticActor._0024qnd(p3, p4, out p5);
	}

	public bool _0024ehe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p2))
		{
			return false;
		}
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(p1);
		if (configDataYunShanRepeatInfo == null)
		{
			p2 = 12905;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			p2 = 12893;
			return false;
		}
		if (!_0024zGe(areaInfo.ID))
		{
			p2 = 12895;
			return false;
		}
		if (_0024xsc(areaInfo.EntryId) == null)
		{
			p2 = 6955;
			return false;
		}
		if (configDataYunShanRepeatInfo.PreUnlockId != 0 && !_0024KRb._0024EnE(areaInfo.EntryId, configDataYunShanRepeatInfo.PreUnlockId))
		{
			p2 = 12906;
			return false;
		}
		int num = (_0024KRb._0024EnE(areaInfo.EntryId, p1) ? configDataYunShanRepeatInfo.UseEnergy : configDataYunShanRepeatInfo.FirstUseEnergy);
		if (num > 0 && !m_compBasicBase._0024BJD(num))
		{
			p2 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024Ehe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p2))
		{
			return false;
		}
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(p1);
		if (configDataYunShanRepeatInfo == null)
		{
			p2 = 12905;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			p2 = 12893;
			return false;
		}
		if (_0024xsc(areaInfo.EntryId) == null)
		{
			p2 = 6955;
			return false;
		}
		if (!_0024KRb._0024EnE(areaInfo.EntryId, p1))
		{
			p2 = 12907;
			return false;
		}
		if (!configDataYunShanRepeatInfo.IsLoop)
		{
			p2 = 12908;
			return false;
		}
		if (configDataYunShanRepeatInfo.UseEnergy > 0 && !m_compBasicBase._0024BJD(configDataYunShanRepeatInfo.UseEnergy))
		{
			p2 = 2005;
			return false;
		}
		if (configDataYunShanRepeatInfo.SweepItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataYunShanRepeatInfo.SweepItemId);
			if (configDataItemInfo == null)
			{
				p2 = 3022;
				return false;
			}
			if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataYunShanRepeatInfo.SweepItemId, 1))
			{
				p2 = 12910;
				return false;
			}
		}
		return true;
	}

	public IStaticActor _0024ESe(int p1, int p2)
	{
		if (_0024LRb.TryGetValue(p2, out var value))
		{
			return value;
		}
		YunShanActorInfo yunShanActorInfo = _0024KRb._0024xME(p1, p2);
		if (yunShanActorInfo == null)
		{
			return null;
		}
		value = _0024zsc(yunShanActorInfo, _0024KRb._0024CnE(p1));
		if (value != null)
		{
			_0024LRb.Add(p2, value);
		}
		return value;
	}

	private IEnumerable<ParticularBufInfo> _0024Wsc(int p1)
	{
		foreach (YunShanActorInfo item in _0024KRb._0024XME(p1))
		{
			foreach (int item2 in item._0024Bob())
			{
				if (item2 == 0)
				{
					continue;
				}
				int p2 = _0024KRb._0024TME(p1, item2);
				ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(p2);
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

	public bool _0024fSe(int p1, int p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p1) == null)
		{
			p3 = 3101;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(p2) == null)
		{
			p3 = 3101;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024FSe(int p1, int p2, int p3)
	{
		_0024KRb._0024SME(p1, p2, p3);
		YunShanLogGuardInfo yunShanLogGuardInfo = new YunShanLogGuardInfo();
		yunShanLogGuardInfo.itemid = p2.ToString();
		yunShanLogGuardInfo.quantity = p3;
		_0024HSc(p1, null, null, YunShanEventTriggerType.YunShanEventTriggerType_None, YunShanLogAction.GetItem, p6: false, null, yunShanLogGuardInfo);
	}

	public bool _0024gSe(int p1, int p2, out int p3)
	{
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p2);
		if (configDataYunShanEventInfo == null)
		{
			p3 = 12898;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			p3 = 12893;
			return false;
		}
		if (areaInfo.EntryId != p1)
		{
			p3 = 12911;
			return false;
		}
		if (!_0024zGe(areaInfo.ID))
		{
			p3 = 12895;
			return false;
		}
		p3 = 0;
		if (_0024KRb._0024DnE(p1, p2))
		{
			return true;
		}
		_0024bSc(p1, p2);
		return true;
	}

	public bool _0024GSe(int p1, int p2, out int p3)
	{
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p2);
		if (configDataYunShanEventInfo == null)
		{
			p3 = 12898;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			p3 = 12893;
			return false;
		}
		if (areaInfo.EntryId != p1)
		{
			p3 = 12911;
			return false;
		}
		if (!_0024zGe(areaInfo.ID))
		{
			p3 = 12895;
			return false;
		}
		_0024KRb._0024fnE(p1, p2);
		p3 = 0;
		return true;
	}

	public bool _0024hSe(int p1, int p2, out int p3)
	{
		if (p2 <= 0)
		{
			p3 = 4002;
			return false;
		}
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		int p4 = _0024KRb._0024CnE(p1);
		_0024cSc(p1, p2);
		_0024fSc(p1, p4, out var _);
		p3 = 0;
		return true;
	}

	public bool _0024HSe(int p1, int p2, out int p3)
	{
		if (p2 <= 0)
		{
			p3 = 4002;
			return false;
		}
		if (!ConfigDataLoader.Instance.GetAllConfigDataYunShanLevelInfo().Any())
		{
			p3 = 3101;
			return false;
		}
		int num = ConfigDataLoader.Instance.GetAllConfigDataYunShanLevelInfo().Max((KeyValuePair<int, ConfigDataYunShanLevelInfo> keyValuePair) => keyValuePair.Value.ID) + 1;
		if (p2 >= num)
		{
			p3 = 4002;
			return false;
		}
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		_0024KRb._0024BnE(p1, p2, 0);
		_0024LRb.Clear();
		p3 = 0;
		return true;
	}

	public bool _0024iSe(int p1, int p2, out int p3)
	{
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		ConfigDataStaticActorPoolInfo value = ConfigDataLoader.Instance.GetAllConfigDataStaticActorPoolInfo().FirstOrDefault((KeyValuePair<int, ConfigDataStaticActorPoolInfo> keyValuePair) => keyValuePair.Value.PoolType == StaticActorPoolType.StaticActorPoolType_YunShan && keyValuePair.Value.Param1 == p1).Value;
		if (value == null || !value.FilterParams.Contains(p2))
		{
			p3 = 1026;
			return false;
		}
		if (_0024KRb._0024xME(p1, p2) != null)
		{
			p3 = 0;
			return true;
		}
		int p4 = _0024KRb._0024CnE(p1);
		_0024KRb._0024FnE(p1, _0024Ysc(p2, p4));
		p3 = 0;
		return true;
	}

	public bool _0024ISe(int p1, int p2, out int p3)
	{
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		if (_0024KRb._0024xME(p1, p2) == null)
		{
			p3 = 4002;
			return false;
		}
		_0024ESc(p1, p2);
		p3 = 0;
		return true;
	}

	public bool _0024jSe(int p1, int p2, out int p3)
	{
		if (_0024xsc(p1) == null)
		{
			p3 = 6955;
			return false;
		}
		if (!_0024KRb._0024tME(p1, p2))
		{
			p3 = 12903;
			return false;
		}
		int num = _0024KRb._0024uME(p1, p2);
		if (num > 0)
		{
			_0024KRb._0024AnE(p1, num, p2);
		}
		_0024KRb._0024GnE(p1, p2);
		p3 = 0;
		return true;
	}

	public bool _0024JSe(int p1, out int p2)
	{
		p2 = 0;
		if (_0024xsc(p1) == null)
		{
			p2 = 6955;
			return false;
		}
		List<int> list = _0024KRb._0024gnE(p1);
		if (list == null)
		{
			return true;
		}
		foreach (int item in list)
		{
			int num = _0024KRb._0024uME(p1, item);
			if (num > 0)
			{
				_0024KRb._0024AnE(p1, num, item);
			}
			_0024KRb._0024GnE(p1, item);
		}
		return true;
	}

	protected ILBOperationalActivityBase _0024xsc(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_YunShan, ActivtyOpenLimitFlag.RewardEnd);
		if (iLBOperationalActivityBase != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024Fke().OperationalActivityParms;
			if (operationalActivityParms.Count > 0 && operationalActivityParms.get_Item(0).P1 == p1)
			{
				return iLBOperationalActivityBase;
			}
		}
		return null;
	}

	private void _0024Xsc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() != OperationalActivityType.OperationalActivityType_YunShan)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		if (operationalActivityParms.Count == 0)
		{
			return;
		}
		int p2 = operationalActivityParms.get_Item(0).P1;
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p2);
		if (configDataYunShanEntryInfo == null)
		{
			return;
		}
		_0024KRb._0024RME(p2);
		if (!_0024KRb._0024WME(p2))
		{
			int p3 = _0024KRb._0024CnE(p2);
			foreach (int initActor in configDataYunShanEntryInfo.InitActors)
			{
				_0024KRb._0024VME(p2, _0024Ysc(initActor, p3));
			}
		}
		_0024KRb._0024sME(p2);
	}

	protected void _0024ysc(int p1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1);
		_0024KRb._0024UME(configDataYunShanAreaInfo.EntryId, p1);
	}

	private YunShanActorInfo _0024Ysc(int p1, int p2)
	{
		YunShanActorInfo yunShanActorInfo = new YunShanActorInfo();
		yunShanActorInfo.CharId = p1;
		yunShanActorInfo.CanUse = true;
		ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(p1, p2);
		if (charSkillInfo == null)
		{
			return yunShanActorInfo;
		}
		IStaticActor staticActor = StaticActor.Builder._0024xOB(p1, p2, StaticActorSourceFromType.YunShanActor);
		if (staticActor == null)
		{
			return yunShanActorInfo;
		}
		staticActor._0024Rnd();
		int p3;
		foreach (int skill in charSkillInfo.Skills)
		{
			if (staticActor._0024niC(p1: true, skill, out p3))
			{
				staticActor._0024Pnd(p1: true, skill, out p3);
				yunShanActorInfo.Skills.Add(skill);
			}
		}
		foreach (int passiveSkill in charSkillInfo.PassiveSkills)
		{
			if (staticActor._0024niC(p1: false, passiveSkill, out p3))
			{
				staticActor._0024Pnd(p1: false, passiveSkill, out p3);
				yunShanActorInfo.PassiveSkills.Add(passiveSkill);
			}
		}
		return yunShanActorInfo;
	}

	private IStaticActor _0024zsc(YunShanActorInfo p1, int p2)
	{
		IStaticActor staticActor = StaticActor.Builder._0024xOB(p1.CharId, p2, StaticActorSourceFromType.YunShanActor);
		if (staticActor == null)
		{
			return null;
		}
		staticActor._0024Rnd();
		staticActor._0024hiC(p1.Skills);
		staticActor._0024KiC(p1.PassiveSkills);
		return staticActor;
	}

	private bool _0024Zsc(int p1, out int p2)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1);
		if (configDataYunShanEventInfo == null)
		{
			p2 = 12898;
			return false;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			p2 = 12893;
			return false;
		}
		if (!_0024zGe(areaInfo.ID))
		{
			p2 = 12895;
			return false;
		}
		if (_0024xsc(areaInfo.EntryId) == null)
		{
			p2 = 6955;
			return false;
		}
		if (_0024KRb._0024DnE(areaInfo.EntryId, p1))
		{
			p2 = 12899;
			return false;
		}
		foreach (int preEventId in configDataYunShanEventInfo.PreEventIds)
		{
			if (preEventId != 0 && !_0024KRb._0024DnE(areaInfo.EntryId, preEventId))
			{
				p2 = 12900;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	protected void _0024aSc(int p1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1);
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		m_compBattleBase._0024LKd(BattleType.BattleType_YunShan, areaInfo.EntryId, p1, configDataYunShanEventInfo.Param);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_YunShan, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024ASc(int p1, YunShanEventBattleResult p2)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1);
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		int entryId = areaInfo.EntryId;
		bool flag = true;
		if (p2 != null)
		{
			flag = p2.IsWin;
		}
		_0024BSc(entryId, p1, p2);
		int num = 0;
		if (flag)
		{
			int num2 = _0024KRb._0024CnE(entryId);
			num = configDataYunShanEventInfo.Exp;
			_0024cSc(entryId, num);
			if (num2 != _0024KRb._0024CnE(entryId))
			{
				_0024HSc(entryId, areaInfo.ID, p1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.LevelUp, p6: true, num, null);
			}
			if (configDataYunShanEventInfo.JoinCharId > 0)
			{
				int p3 = _0024KRb._0024CnE(entryId);
				_0024KRb._0024VME(entryId, _0024Ysc(configDataYunShanEventInfo.JoinCharId, p3));
				_0024HSc(entryId, areaInfo.ID, p1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.JoinChar, p6: true, num, null);
			}
			if (configDataYunShanEventInfo.QuitCharId > 0)
			{
				_0024ESc(entryId, configDataYunShanEventInfo.QuitCharId);
			}
			_0024fSc(entryId, num2, out var p4);
			if (p4)
			{
				_0024HSc(entryId, areaInfo.ID, p1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.LearnSkill, p6: true, num, null);
			}
			_0024bSc(entryId, p1);
		}
		_0024HSc(entryId, areaInfo.ID, p1, configDataYunShanEventInfo.TriggerType, YunShanLogAction.EventFinish, flag, num, null);
	}

	private void _0024bSc(int p1, int p2)
	{
		_0024KRb._0024dnE(p1, p2);
		if (_0024lRb != null)
		{
			_0024lRb(p1, p2);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.YunShanEventFinish, p1, p2));
	}

	private void _0024BSc(int p1, int p2, YunShanEventBattleResult p3)
	{
		if (p3 == null || p3.Record == null)
		{
			return;
		}
		m_compBattleBase._0024rKd();
		string p4 = null;
		if (p3.CharIds != null)
		{
			List<YunShanEventFightCustomInfo> list = new List<YunShanEventFightCustomInfo>();
			foreach (int charId in p3.CharIds)
			{
				YunShanActorInfo yunShanActorInfo = _0024KRb._0024xME(p1, charId);
				if (yunShanActorInfo == null)
				{
					continue;
				}
				YunShanEventFightCustomInfo yunShanEventFightCustomInfo = new YunShanEventFightCustomInfo();
				yunShanEventFightCustomInfo.heroid = charId.ToString();
				int num = 0;
				foreach (int item in yunShanActorInfo._0024Bob())
				{
					num++;
					int num2 = _0024KRb._0024TME(p1, item);
					if (num2 > 0)
					{
						yunShanEventFightCustomInfo.item.Add(num.ToString(), num2.ToString());
					}
				}
				list.Add(yunShanEventFightCustomInfo);
			}
			p4 = JsonConvert.SerializeObject(list);
		}
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_YunShan, p3.Record.m_controlTypes.get_Item(0), p3.IsWin ? BattleResult.Win : BattleResult.Fail, p3.Record, p3.StatisticsInfo, null, null, p4);
	}

	private void _0024cSc(int p1, int p2)
	{
		if (p2 <= 0)
		{
			return;
		}
		_0024KRb._0024cnE(p1, out var p3, out var p4);
		p4 += p2;
		bool flag = true;
		for (ConfigDataYunShanLevelInfo configDataYunShanLevelInfo = ConfigDataLoader.Instance.GetConfigDataYunShanLevelInfo(p3); configDataYunShanLevelInfo != null; configDataYunShanLevelInfo = ConfigDataLoader.Instance.GetConfigDataYunShanLevelInfo(p3))
		{
			if (p4 < configDataYunShanLevelInfo.Exp)
			{
				flag = false;
				break;
			}
			p3++;
			p4 -= configDataYunShanLevelInfo.Exp;
		}
		if (flag)
		{
			p4 = 0;
		}
		_0024KRb._0024BnE(p1, p3, p4);
	}

	protected void _0024CSc(int p1, int p2, ushort p3, int p4)
	{
		if (_0024KRb._0024bnE(p1, p2, p3) > 0)
		{
			_0024KRb._0024anE(p1, p2, p3);
		}
		int num = _0024KRb._0024uME(p1, p4);
		if (num > 0)
		{
			_0024KRb._0024AnE(p1, num, p4);
		}
		_0024KRb._0024ZME(p1, p2, p3, p4);
	}

	protected void _0024dSc(int p1, int p2, ushort p3)
	{
		_0024KRb._0024anE(p1, p2, p3);
	}

	protected void _0024DSc(int p1, int p2, bool p3, int p4)
	{
		_0024ESe(p1, p2)._0024Pnd(p3, p4, out var _);
		_0024KRb._0024YME(p1, p2, p3, p4);
	}

	protected void _0024eSc(int p1, int p2, bool p3, int p4)
	{
		_0024ESe(p1, p2)._0024rnd(p3, p4, out var _);
		_0024KRb._0024zME(p1, p2, p3, p4);
	}

	private void _0024ESc(int p1, int p2)
	{
		for (ushort num = 0; num < 2; num++)
		{
			_0024KRb._0024anE(p1, p2, num);
		}
		_0024KRb._0024wME(p1, p2);
		_0024LRb.Remove(p2);
	}

	private void _0024fSc(int p1, int p2, out bool p3)
	{
		p3 = false;
		int num = _0024KRb._0024CnE(p1);
		if (p2 >= num)
		{
			return;
		}
		foreach (int item in _0024KRb._0024yME(p1))
		{
			IStaticActor staticActor = _0024ESe(p1, item);
			if (staticActor == null)
			{
				continue;
			}
			staticActor._0024gmd(num);
			ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(staticActor._0024IJC(), num);
			if (charSkillInfo == null)
			{
				continue;
			}
			int p4;
			foreach (int skill in charSkillInfo.Skills)
			{
				if (staticActor._0024niC(p1: true, skill, out p4))
				{
					staticActor._0024Pnd(p1: true, skill, out p4);
					_0024KRb._0024YME(p1, staticActor._0024IJC(), p3: true, skill);
					p3 = true;
				}
			}
			foreach (int passiveSkill in charSkillInfo.PassiveSkills)
			{
				if (staticActor._0024niC(p1: false, passiveSkill, out p4))
				{
					staticActor._0024Pnd(p1: false, passiveSkill, out p4);
					_0024KRb._0024YME(p1, staticActor._0024IJC(), p3: false, passiveSkill);
					p3 = true;
				}
			}
		}
	}

	protected void _0024FSc(int p1)
	{
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_YunShanRepeat, p1, configDataYunShanRepeatInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_YunShanRepeat, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024gSc(int p1, bool p2, List<int> p3, BattleRecord p4, BattleStatisticsInfo p5)
	{
		if (p2)
		{
			ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(p1);
			ConfigDataYunShanAreaInfo areaInfo = configDataYunShanRepeatInfo.GetAreaInfo();
			bool flag = !_0024KRb._0024EnE(areaInfo.EntryId, p1);
			int num = (flag ? configDataYunShanRepeatInfo.FirstUseEnergy : configDataYunShanRepeatInfo.UseEnergy);
			if (num > 0)
			{
				m_compBasicBase._0024DkD(-num, GameFunctionType.GameFunctionType_YunShan, p3: true, p1.ToString());
			}
			int num2 = (flag ? configDataYunShanRepeatInfo.FirstPlayerExp : configDataYunShanRepeatInfo.PlayerExp);
			if (num2 > 0)
			{
				m_compBasicBase._0024dkD(num2, GameFunctionType.GameFunctionType_YunShan, p1.ToString());
			}
			if (p3 != null && p3.Count > 0)
			{
				int p6 = (flag ? configDataYunShanRepeatInfo.FirstCharExp : configDataYunShanRepeatInfo.CharExp);
				foreach (int item in p3)
				{
					m_compCharacterBase._0024unD(item, p6, GameFunctionType.GameFunctionType_YunShan);
				}
			}
			if (flag)
			{
				_0024KRb._0024enE(areaInfo.EntryId, p1);
			}
		}
		m_compBattleBase._0024rKd();
		if (p2)
		{
			m_compBattleBase._0024Eld(BattleType.BattleType_YunShanRepeat, p4, p5);
		}
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_YunShanRepeat, p4.m_controlTypes.get_Item(0), p2 ? BattleResult.Win : BattleResult.Fail, p4, p5);
	}

	protected void _0024GSc(int p1)
	{
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(p1);
		if (configDataYunShanRepeatInfo.SweepItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataYunShanRepeatInfo.SweepItemId);
			m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataYunShanRepeatInfo.SweepItemId, 1, GameFunctionType.GameFunctionType_YunShan, p1.ToString());
		}
		if (configDataYunShanRepeatInfo.UseEnergy > 0)
		{
			m_compBasicBase._0024DkD(-configDataYunShanRepeatInfo.UseEnergy, GameFunctionType.GameFunctionType_YunShan, p3: false, p1.ToString());
		}
		if (configDataYunShanRepeatInfo.PlayerExp > 0)
		{
			m_compBasicBase._0024dkD(configDataYunShanRepeatInfo.PlayerExp, GameFunctionType.GameFunctionType_YunShan, p1.ToString());
		}
	}

	private List<YunShanLogSkillInfo> _0024hSc(int p1, List<int> p2)
	{
		if (p2 == null)
		{
			return null;
		}
		List<YunShanLogSkillInfo> list = new List<YunShanLogSkillInfo>();
		foreach (int item in p2)
		{
			List<int> p3 = new List<int>();
			ConfigDataYunShanCharSkillInfo.GetCharSkills(item, p1, ref p3, ref p3);
			if (p3.Count != 0)
			{
				YunShanLogSkillInfo yunShanLogSkillInfo = new YunShanLogSkillInfo();
				yunShanLogSkillInfo.heroid = item.ToString();
				yunShanLogSkillInfo.skillid = p3;
				list.Add(yunShanLogSkillInfo);
			}
		}
		return list;
	}

	private void _0024HSc(int p1, int? p2, int? p3, YunShanEventTriggerType p4, YunShanLogAction p5, bool p6, int? p7, YunShanLogGuardInfo p8)
	{
		int num = _0024KRb._0024CnE(p1);
		List<int> list = _0024KRb._0024yME(p1);
		List<YunShanLogSkillInfo> p9 = _0024hSc(num, list);
		m_operateLog.OutputYunShanOperateLog(p2, p3, p4, p5, p6, num, p7, list, p9, p8);
	}

	private IEnumerable<BattleType> _0024kSe()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_YunShan,
			BattleType.BattleType_YunShanRepeat
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kSe
		return this._0024kSe();
	}

	private bool _0024KSe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KSe
		return this._0024KSe(p1, out p2);
	}

	private IEnumerable<int> _0024lSe(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lSe
		return this._0024lSe(p1);
	}

	private BattleBase _0024LSe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LSe
		return this._0024LSe(p1, p2);
	}

	private void _0024mSe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mSe
		this._0024mSe(p1);
	}

	private void _0024MSe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MSe
		this._0024MSe(p1, out p2);
	}

	private BattleCamp _0024nSe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nSe
		return this._0024nSe(p1);
	}

	private bool _0024NSe(BattleType p1)
	{
		return p1 == BattleType.BattleType_YunShan;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NSe
		return this._0024NSe(p1);
	}

	private bool _0024oSe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		p3 = 0;
		int p4 = m_compBattleBase._0024KKd(0);
		foreach (PlayerTeamBattleFormationInfo.Item item in p2)
		{
			IStaticActor staticActor = _0024ESe(p4, item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				p3 = 10024;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024OMD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024PrB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicBase._0024qkD(), charInstanceInfo.m_charId);
				p3 = 1048;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oSe
		return this._0024oSe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024OSe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OSe
		this._0024OSe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024pSe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pSe
		this._0024pSe(p1, ref p2, ref p3, p4);
	}

	private void _0024PSe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p3 != null && p1 == BattleType.BattleType_YunShan)
		{
			int p5 = m_compBattleBase._0024KKd(0);
			IEnumerable<ParticularBufInfo> enumerable = _0024Wsc(p5);
			if (enumerable != null && enumerable.Any())
			{
				p3.AddRange(enumerable);
			}
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PSe
		this._0024PSe(p1, p2, ref p3, ref p4);
	}

	private void _0024qSe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qSe
		this._0024qSe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024QSe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QSe
		return this._0024QSe(p1);
	}

	public bool _0024fhe(int p1, int p2)
	{
		ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(p2);
		if (configDataRefineDemonMaterialInfo == null)
		{
			return false;
		}
		if (configDataRefineDemonMaterialInfo.UnlockEvent == 0)
		{
			return true;
		}
		if (_0024KRb._0024DnE(p1, configDataRefineDemonMaterialInfo.UnlockEvent))
		{
			return true;
		}
		return false;
	}

	public bool _0024Fhe(int p1, RefineDemonFireLevel p2)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(p1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return false;
		}
		foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
		{
			ConfigDataRefineDemonFireLevelInfo configDataRefineDemonFireLevelInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonFireLevelInfo(material);
			if (configDataRefineDemonFireLevelInfo != null && configDataRefineDemonFireLevelInfo.RefineDemonFireLevel == p2)
			{
				if (_0024fhe(p1, material))
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public List<int> _0024ghe(int p1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(p1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int condOrder in configDataRefineDemonEntryInfo.CondOrderList)
		{
			if (_0024KRb._0024hnE(p1, condOrder))
			{
				continue;
			}
			ConfigDataRefineDemonOrderInfo configDataRefineDemonOrderInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderInfo(condOrder);
			bool flag = false;
			foreach (int item in configDataRefineDemonOrderInfo.UnlockCond)
			{
				if (!_0024fhe(p1, item))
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

	public int _0024Ghe(int p1)
	{
		return _0024KRb._0024inE(p1);
	}

	public ConfigDataRefineDemonOrderDispatchInfo _0024hhe(int p1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(p1);
		int num = _0024Ghe(p1);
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

	public bool _0024Hhe(int p1, out int p2)
	{
		p2 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p2))
		{
			return false;
		}
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p1);
		if (configDataYunShanEntryInfo == null)
		{
			p2 = 12891;
			return false;
		}
		if (configDataYunShanEntryInfo.UnlockRefineDemonEventId != 0 && !_0024KRb._0024DnE(p1, configDataYunShanEntryInfo.UnlockRefineDemonEventId))
		{
			p2 = 12913;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(p1) == null)
		{
			p2 = 12891;
			return false;
		}
		return true;
	}

	public bool _0024rSe(int p1)
	{
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(p1);
		if (configDataRefineDemonEntryInfo == null)
		{
			return false;
		}
		foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
		{
			ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(material);
			if (configDataRefineDemonMaterialInfo.UnlockEvent != 0 && !_0024KRb._0024DnE(p1, configDataRefineDemonMaterialInfo.UnlockEvent))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024RSe(int p1, int p2)
	{
		return _0024KRb._0024hnE(p1, p2);
	}

	protected void _0024iSc(int p1, YunShanRefineDemonSingleGameStatistic p2)
	{
		int score = p2.Score;
		List<int> fixOrderList = p2.FixOrderList;
		int num = _0024KRb._0024inE(p1);
		if (score > num)
		{
			_0024KRb._0024InE(p1, score, m_compBasicBase._0024PUd());
		}
		foreach (int item in fixOrderList)
		{
			_0024KRb._0024HnE(p1, item);
		}
		int num2 = p2.RandomOrderCount + p2.BonusOrderCount + fixOrderList.Count;
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.YunShanRefineDemonMiniGameFinish, 5);
		objectGameEvent._0024iHb(0, p1);
		objectGameEvent._0024iHb(1, score);
		objectGameEvent._0024iHb(2, num);
		objectGameEvent._0024iHb(3, num2);
		objectGameEvent._0024iHb(4, p2.BonusOrderCount);
		m_compEventPipeBase._0024StD(objectGameEvent);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_YunShanRefineDemon, null, ScoreChangeType.ScoreChangeType_None, num, score, 0, 0);
	}
}
