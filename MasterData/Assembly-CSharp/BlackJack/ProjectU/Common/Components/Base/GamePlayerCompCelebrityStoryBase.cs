using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCelebrityStoryBase : GamePlayerCompBase, IGamePlayerCompCelebrityStoryBase, IGamePlayerComp, IGamePlayerCelebrityStoryBase
{
	private ICelebrityStoryDataContainerBase _0024HGb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompCelebrityStoryBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "CelebrityStory";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024HGb = _0024kPB()._0024Pmd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public bool _0024JGD(int _1, List<int> _1, Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		if (_1 != _0024fnB())
		{
			_1 = 15551;
			return false;
		}
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1);
		if (configDataCelebrifyStoryEntryInfo == null)
		{
			_1 = 15551;
			return false;
		}
		List<CelebrifyStoryOriginPropType> list = new List<CelebrifyStoryOriginPropType>
		{
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_TiZi,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GengGu,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_HuiShi,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_QiYun,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_MeiLi
		};
		if (_1 == null || _1 == null || _1.Count != list.Count)
		{
			_1 = -33;
			return false;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (item.Value < 0)
			{
				_1 = -33;
				return false;
			}
			if (!list.Contains((CelebrifyStoryOriginPropType)item.Key))
			{
				_1 = -33;
				return false;
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item2 in _1)
		{
			hashSet.Add(item2);
		}
		if (hashSet.Count != _1.Count)
		{
			_1 = -33;
			return false;
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024HGb._0024soe(_1);
		if (celebrityStoryEntryInfo != null && !celebrityStoryEntryInfo._0024dFb())
		{
			_1 = 15552;
			return false;
		}
		if (_1.Count > configDataCelebrifyStoryEntryInfo.OriginNumMax)
		{
			_1 = 15553;
			return false;
		}
		List<ConfigDataCelebrifyStoryOriginInfo> list2 = _0024lGD(_1);
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (int oid in _1)
		{
			ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = list2.Find((ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2) => configDataCelebrifyStoryOriginInfo2.ID == oid);
			if (configDataCelebrifyStoryOriginInfo == null)
			{
				_1 = 15554;
				return false;
			}
			foreach (int conflictId in configDataCelebrifyStoryOriginInfo.ConflictIds)
			{
				if (hashSet2.Contains(conflictId))
				{
					_1 = -33;
					return false;
				}
				hashSet2.Add(conflictId);
			}
		}
		int num = 0;
		foreach (CelebrifyStoryOriginPropType propId in list)
		{
			int value = 0;
			_1.TryGetValue((int)propId, out value);
			OriginPropMaxInfo originPropMaxInfo = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo2) => originPropMaxInfo2.Prop == propId);
			if (originPropMaxInfo != null && originPropMaxInfo.MaxVal > 0 && value > originPropMaxInfo.MaxVal)
			{
				_1 = -33;
				return false;
			}
			num += value;
		}
		if (num != configDataCelebrifyStoryEntryInfo.InitOrginPoints + _0024LGD(_1))
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024AnB(int _1, List<int> _1, Dictionary<int, int> _1, ref CelebrityStoryEventInfo _1, bool _1)
	{
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1);
		if (configDataCelebrifyStoryEntryInfo == null)
		{
			return;
		}
		Random random = new Random(_1.RandomSeed);
		CelebrityStoryGameInfo _2 = new CelebrityStoryGameInfo();
		_2.OriginIds.AddRange(_1);
		foreach (KeyValuePair<int, int> item in _1)
		{
			_2.OriginProps.set_Item(item.Key, item.Value);
			_2.CelebrityProps.set_Item(item.Key, item.Value);
		}
		int value = _2._0024FFb(configDataCelebrifyStoryEntryInfo.DefaultSouMin, random);
		_2.OriginProps.set_Item(6, value);
		_2.CelebrityProps.set_Item(6, value);
		_2.CurAge = -1;
		_2.BackgroupPic = configDataCelebrifyStoryEntryInfo.BackGroupPicId;
		int _3 = 0;
		_2.SpineId = _0024bnB(_1, _2.SpineGroupId, 0, random, out _3);
		_2.SpineGroupId = _3;
		_0024HGb._0024Toe(_1, _2);
		CelebrityStoryEventInfo celebrityStoryEventInfo = _0024BnB(_1, random);
		if (_1 && celebrityStoryEventInfo != null)
		{
			_1.EventId = celebrityStoryEventInfo.EventId;
			if (celebrityStoryEventInfo.DoneEffectIds.Count > 0)
			{
				for (int num = celebrityStoryEventInfo.DoneEffectIds.Count - 1; num >= 0; num--)
				{
					_1.DoneEffectIds.Insert(0, celebrityStoryEventInfo.DoneEffectIds.get_Item(num));
				}
			}
		}
		_0024CnB(_1, ref _2, ref _1, random, _1: true);
	}

	private int _0024bnB(int _1, int _1, int _1, Random _1, out int _1)
	{
		_1 = _1;
		List<ConfigDataCelebrifyStorySpineGroupInfo> allByGroup = ConfigDataCelebrifyStorySpineGroupInfo.GetAllByGroup(ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1).SpineGroupId, _1);
		if (allByGroup.Count > 0)
		{
			ConfigDataCelebrifyStorySpineGroupInfo configDataCelebrifyStorySpineGroupInfo = allByGroup.get_Item(0);
			if (configDataCelebrifyStorySpineGroupInfo.ID == _1)
			{
				return 0;
			}
			if (configDataCelebrifyStorySpineGroupInfo.SpineIds.Count > 0)
			{
				_1 = configDataCelebrifyStorySpineGroupInfo.ID;
				return configDataCelebrifyStorySpineGroupInfo.SpineIds.get_Item(_1.Next(0, configDataCelebrifyStorySpineGroupInfo.SpineIds.Count));
			}
		}
		return 0;
	}

	protected CelebrityStoryEventInfo _0024BnB(int _1, Random _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024HGb._0024toe(_1);
		CelebrityStoryEventInfo celebrityStoryEventInfo = celebrityStoryGameInfo._0024hFb();
		if (celebrityStoryEventInfo != null && celebrityStoryEventInfo.EndAge > celebrityStoryEventInfo.RealEndAge)
		{
			for (int i = celebrityStoryGameInfo.CurAge + 1; i <= celebrityStoryEventInfo.EndAge; i++)
			{
				int value = 0;
				celebrityStoryGameInfo.AgeForceEvents.TryGetValue(i, out value);
				if (value > 0)
				{
					ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(value);
					if (configDataCelebrifyStoryEventInfo != null)
					{
						return _0024cnB(configDataCelebrifyStoryEventInfo, i);
					}
				}
			}
		}
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1);
		int num = celebrityStoryGameInfo.CurAge + 1;
		int value2 = 0;
		celebrityStoryGameInfo.AgeForceEvents.TryGetValue(num, out value2);
		if (value2 > 0)
		{
			ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(value2);
			if (configDataCelebrifyStoryEventInfo2 != null)
			{
				return _0024cnB(configDataCelebrifyStoryEventInfo2, num);
			}
		}
		List<ConfigDataCelebrifyStoryEventInfo> list = new List<ConfigDataCelebrifyStoryEventInfo>();
		foreach (ConfigDataCelebrifyStoryEventInfo item in ConfigDataCelebrifyStoryEventInfo.GetAllByGroup(configDataCelebrifyStoryEntryInfo.EventGroupId))
		{
			bool flag = false;
			foreach (CStoryAgeRangeInfo ageRange in item.AgeRanges)
			{
				if (num >= ageRange.MinAge && num <= ageRange.MaxAge)
				{
					flag = true;
					break;
				}
			}
			if (flag && _0024DnB(_1, celebrityStoryGameInfo, item.PreConditionIds) && (!item.TriggeOnce || !celebrityStoryGameInfo._0024GFb(item.ID)))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataCelebrifyStoryEventInfo item2 in list)
		{
			int num2 = item2.EventRateBase + celebrityStoryGameInfo._0024HFb(item2.ID, item2.RateGroupIds);
			if (num2 < 0)
			{
				num2 = 0;
			}
			dictionary.set_Item(item2.ID, num2);
		}
		int selEvtId = _1.GetRandomBumberByAccumulateWeight(dictionary);
		ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo3 = list.Find((ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo4) => configDataCelebrifyStoryEventInfo4.ID == selEvtId);
		if (configDataCelebrifyStoryEventInfo3 == null)
		{
			return null;
		}
		return _0024cnB(configDataCelebrifyStoryEventInfo3, num);
	}

	private CelebrityStoryEventInfo _0024cnB(ConfigDataCelebrifyStoryEventInfo _1, int _1)
	{
		CelebrityStoryEventInfo celebrityStoryEventInfo = new CelebrityStoryEventInfo
		{
			StartAge = _1,
			RealEndAge = _1,
			EndAge = _1,
			EventId = _1.ID
		};
		if (_1.KeepAge > 1)
		{
			celebrityStoryEventInfo.EndAge = celebrityStoryEventInfo.StartAge + (_1.KeepAge - 1);
		}
		celebrityStoryEventInfo.DoneEffectIds.AddRange(_1.EffectIds);
		return celebrityStoryEventInfo;
	}

	protected void _0024CnB(int _1, ref CelebrityStoryGameInfo _1, ref CelebrityStoryEventInfo _1, Random _1, bool _1 = false)
	{
		List<int> list = new List<int>(_1.DoneEffectIds);
		_1.DoneEffectIds.Clear();
		_0024HGb._0024yoe(_1, _1.StartAge);
		List<ConfigDataCelebrifyStoryEffectInfo> list2 = new List<ConfigDataCelebrifyStoryEffectInfo>();
		foreach (int item in list)
		{
			ConfigDataCelebrifyStoryEffectInfo configDataCelebrifyStoryEffectInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEffectInfo(item);
			if (configDataCelebrifyStoryEffectInfo != null && _0024DnB(_1, _1, configDataCelebrifyStoryEffectInfo.Conditons))
			{
				list2.Add(configDataCelebrifyStoryEffectInfo);
			}
		}
		List<ConfigDataCelebrifyStoryEffectInfo> list3 = new List<ConfigDataCelebrifyStoryEffectInfo>();
		if (_1)
		{
			list3.AddRange(list2);
		}
		else
		{
			ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(_1.EventId);
			if (configDataCelebrifyStoryEventInfo != null && configDataCelebrifyStoryEventInfo.IsEffectOr)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (ConfigDataCelebrifyStoryEffectInfo item2 in list2)
				{
					int num = 0;
					num += item2.Rate;
					foreach (CSEffectExtRateInfo item3 in item2.ExtRateInfo)
					{
						if (_0024DnB(_1, _1, new List<int> { item3.CondID }))
						{
							num += item3.P1;
							num += _1._0024EFb(item3.Prop) * item3.P2;
						}
					}
					if (num < 0)
					{
						num = 0;
					}
					dictionary.set_Item(item2.ID, num);
				}
				int eId = _1.GetRandomBumberByAccumulateWeight(dictionary);
				ConfigDataCelebrifyStoryEffectInfo configDataCelebrifyStoryEffectInfo2 = list2.Find((ConfigDataCelebrifyStoryEffectInfo configDataCelebrifyStoryEffectInfo3) => configDataCelebrifyStoryEffectInfo3.ID == eId);
				if (configDataCelebrifyStoryEffectInfo2 != null)
				{
					list3.Add(configDataCelebrifyStoryEffectInfo2);
				}
			}
			else
			{
				list3.AddRange(list2);
			}
		}
		foreach (ConfigDataCelebrifyStoryEffectInfo item4 in list3)
		{
			_0024dnB(_1, ref _1, item4, _1);
			_1.DoneEffectIds.Add(item4.ID);
		}
		if (_1.EndAge > _1.StartAge)
		{
			int curAge = _1.CurAge;
			int num2 = 0;
			for (int num3 = _1.StartAge + 1; num3 <= _1.EndAge; num3++)
			{
				if (_1.AgeForceEvents.ContainsKey(num3))
				{
					num2 = num3;
					break;
				}
			}
			curAge = ((num2 <= 0) ? _1.EndAge : (num2 - 1));
			int num4 = _1._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
			if (curAge > num4)
			{
				curAge = num4;
			}
			_1.RealEndAge = curAge;
			_0024HGb._0024yoe(_1, curAge);
		}
		_0024HGb._0024uoe(_1, _1);
	}

	private void _0024dnB(int _1, ref CelebrityStoryGameInfo _1, ConfigDataCelebrifyStoryEffectInfo _1, Random _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (CStoryEffectInfo effectInfo in _1.EffectInfos)
		{
			if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropModify)
			{
				_0024HGb._0024Uoe(_1, (CelebrifyStoryOriginPropType)effectInfo.P1, effectInfo.P2);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropRandom)
			{
				int num = _1.Next(effectInfo.P2, effectInfo.P3);
				_0024HGb._0024Uoe(_1, (CelebrifyStoryOriginPropType)effectInfo.P1, num);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_EventGroupRateModify)
			{
				_0024HGb._0024voe(_1, effectInfo.P1, effectInfo.P2);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_EventRateModify)
			{
				_0024HGb._0024Voe(_1, effectInfo.P1, effectInfo.P2);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_EventForceTrigge)
			{
				_0024HGb._0024woe(_1, effectInfo.P2, effectInfo.P1);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_SetBackgroupPic)
			{
				_0024HGb._0024Woe(_1, effectInfo.P1);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_DiredAfterYear)
			{
				int num2 = _1._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
				int num3 = -1 * (num2 - (_1.CurAge + effectInfo.P1));
				_0024HGb._0024Uoe(_1, CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin, num3);
			}
		}
		_0024HGb._0024Xoe(_1, _1.TriggeEnd);
	}

	protected bool _0024DnB(int _1, CelebrityStoryGameInfo _1, List<int> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024HGb._0024soe(_1);
		if (celebrityStoryEntryInfo == null)
		{
			return false;
		}
		if (_1.Count == 0)
		{
			return true;
		}
		foreach (int item in _1)
		{
			ConfigDataCelebrifyStoryConditionInfo configDataCelebrifyStoryConditionInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryConditionInfo(item);
			if (configDataCelebrifyStoryConditionInfo == null)
			{
				return false;
			}
			if (configDataCelebrifyStoryConditionInfo.PropConds.Count > 0)
			{
				Dictionary<CelebrifyStoryOriginPropType, bool> dictionary = new Dictionary<CelebrifyStoryOriginPropType, bool>();
				Dictionary<CelebrifyStoryOriginPropType, bool> dictionary2 = new Dictionary<CelebrifyStoryOriginPropType, bool>();
				foreach (CSPropCondInfo propCond in configDataCelebrifyStoryConditionInfo.PropConds)
				{
					bool value = true;
					int num = _1._0024EFb(propCond.Prop);
					if (propCond.MinVal > 0 && num < propCond.MinVal)
					{
						value = false;
					}
					if (propCond.MaxVal > 0 && num > propCond.MaxVal)
					{
						value = false;
					}
					if (propCond.IsOr)
					{
						dictionary.set_Item(propCond.Prop, value);
					}
					else
					{
						dictionary2.set_Item(propCond.Prop, value);
					}
				}
				bool flag = false;
				foreach (KeyValuePair<CelebrifyStoryOriginPropType, bool> item2 in dictionary)
				{
					if (item2.Value)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					if (dictionary.Count > 0 && dictionary2.Count == 0)
					{
						return false;
					}
					foreach (KeyValuePair<CelebrifyStoryOriginPropType, bool> item3 in dictionary2)
					{
						if (!item3.Value)
						{
							return false;
						}
					}
				}
			}
			if (configDataCelebrifyStoryConditionInfo.EventConds.Count > 0)
			{
				Dictionary<int, bool> dictionary3 = new Dictionary<int, bool>();
				Dictionary<int, bool> dictionary4 = new Dictionary<int, bool>();
				foreach (CSEventCondInfo eventCond in configDataCelebrifyStoryConditionInfo.EventConds)
				{
					bool flag2 = _1._0024GFb(eventCond.EventId);
					if (eventCond.IsOr)
					{
						dictionary3.set_Item(eventCond.EventId, eventCond.IsTrigged == flag2);
					}
					else
					{
						dictionary4.set_Item(eventCond.EventId, eventCond.IsTrigged == flag2);
					}
				}
				bool flag3 = false;
				foreach (KeyValuePair<int, bool> item4 in dictionary3)
				{
					if (item4.Value)
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					if (dictionary3.Count > 0 && dictionary4.Count == 0)
					{
						return false;
					}
					foreach (KeyValuePair<int, bool> item5 in dictionary4)
					{
						if (!item5.Value)
						{
							return false;
						}
					}
				}
			}
			if (configDataCelebrifyStoryConditionInfo.GameTimes > 0 && celebrityStoryEntryInfo.GameTimes < configDataCelebrifyStoryConditionInfo.GameTimes)
			{
				return false;
			}
			if (configDataCelebrifyStoryConditionInfo.OriginConds.Count <= 0)
			{
				continue;
			}
			foreach (CSOriginCondInfo originCond in configDataCelebrifyStoryConditionInfo.OriginConds)
			{
				bool flag4 = _1.OriginIds.Contains(originCond.OriginId);
				if (originCond.Selected)
				{
					if (!flag4)
					{
						return false;
					}
				}
				else if (flag4)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024kGD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 != _0024fnB())
		{
			_1 = 15551;
			return false;
		}
		if (_0024HGb._0024toe(_1).IsGameOver)
		{
			_1 = 15555;
			return false;
		}
		return true;
	}

	protected void _0024enB(int _1, ref CelebrityStoryEventInfo _1)
	{
		CelebrityStoryGameInfo _2 = _0024HGb._0024toe(_1);
		if (_2 != null && !_2.IsGameOver)
		{
			Random random = null;
			if (_1 == null)
			{
				random = new Random(_2._0024hFb().RandomSeed);
				int num = _2.CurAge + 1;
				_0024HGb._0024yoe(_1, num);
			}
			else
			{
				random = new Random(_1.RandomSeed);
				_0024CnB(_1, ref _2, ref _1, random);
			}
			int _3 = 0;
			int num2 = _0024bnB(_1, _2.SpineGroupId, _2.CurAge, random, out _3);
			if (num2 > 0)
			{
				_0024HGb._0024xoe(_1, _3, num2);
			}
			int num3 = _2._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
			if (_2.CurAge >= num3)
			{
				_0024EnB(_1);
			}
		}
	}

	protected void _0024EnB(int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024HGb._0024toe(_1);
		if (celebrityStoryGameInfo == null)
		{
			return;
		}
		foreach (ConfigDataCelebrifyStoryOriginInfo item in ConfigDataCelebrifyStoryOriginInfo.GetAllByGroup(ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1).OriginGroupId))
		{
			if (item.UnlockConditions.Count != 0 && !_0024HGb._0024Zoe(_1, item.ID) && _0024DnB(_1, celebrityStoryGameInfo, item.UnlockConditions))
			{
				_0024HGb._0024aOe(_1, item.ID);
			}
		}
		if (celebrityStoryGameInfo.LastEndId > 0)
		{
			ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(celebrityStoryGameInfo.LastEndId);
			if (configDataCelebrifyStoryEndInfo != null && configDataCelebrifyStoryEndInfo.PicId > 0)
			{
				_0024HGb._0024Woe(_1, configDataCelebrifyStoryEndInfo.PicId);
			}
		}
		List<CelebrifyStoryOriginPropType> list = new List<CelebrifyStoryOriginPropType>
		{
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua
		};
		Dictionary<CelebrifyStoryOriginPropType, int> dictionary = new Dictionary<CelebrifyStoryOriginPropType, int>();
		foreach (CelebrifyStoryOriginPropType item2 in list)
		{
			int num = celebrityStoryGameInfo._0024EFb(item2);
			if (_0024HGb._0024Yoe(_1, item2, num))
			{
				dictionary.set_Item(item2, num);
			}
		}
		_0024HGb._0024zoe(_1);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.CelebrityGameFinish, 1);
		objectGameEvent._0024ZGb(0, _0024HGb._0024soe(_1));
		m_compEventPipeBase._0024AnD(objectGameEvent);
		if (dictionary.Count > 0)
		{
			_0024KGD(_1, dictionary);
		}
	}

	protected virtual void _0024KGD(int _1, Dictionary<CelebrifyStoryOriginPropType, int> _1)
	{
	}

	public List<ConfigDataCelebrifyStoryOriginInfo> _0024lGD(int _1)
	{
		List<ConfigDataCelebrifyStoryOriginInfo> list = new List<ConfigDataCelebrifyStoryOriginInfo>();
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1);
		if (configDataCelebrifyStoryEntryInfo == null)
		{
			return list;
		}
		foreach (ConfigDataCelebrifyStoryOriginInfo item in ConfigDataCelebrifyStoryOriginInfo.GetAllByGroup(configDataCelebrifyStoryEntryInfo.OriginGroupId))
		{
			if (item.UnlockConditions.Count == 0)
			{
				list.Add(item);
			}
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024HGb._0024soe(_1);
		if (celebrityStoryEntryInfo != null)
		{
			foreach (int unlockOriginId in celebrityStoryEntryInfo.UnlockOriginIds)
			{
				ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(unlockOriginId);
				if (configDataCelebrifyStoryOriginInfo != null)
				{
					list.Add(configDataCelebrifyStoryOriginInfo);
				}
			}
		}
		list.Sort((ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2, ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo3) => configDataCelebrifyStoryOriginInfo2.ID - configDataCelebrifyStoryOriginInfo3.ID);
		return list;
	}

	public int _0024LGD(int _1)
	{
		int num = 0;
		foreach (ConfigDataCelebrifyStoryOriginInfo item in _0024lGD(_1))
		{
			num += item.OrginPoints;
		}
		return num;
	}

	protected int _0024fnB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_CelebrityStory, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		if (iLBOperationalActivityBase._0024ECe().OperationalActivityParms.Count == 0)
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P1;
	}

	public int _0024mGD()
	{
		return _0024fnB();
	}

	public CelebrityStoryEntryInfo _0024MGD()
	{
		int num = _0024fnB();
		return _0024HGb._0024soe(num);
	}

	public void _0024nGD(int _1, int _1, int _1)
	{
		_0024HGb._0024woe(_1, _1, _1);
	}

	public void _0024NGD(int _1)
	{
		_0024HGb._0024Soe(_1);
	}
}
