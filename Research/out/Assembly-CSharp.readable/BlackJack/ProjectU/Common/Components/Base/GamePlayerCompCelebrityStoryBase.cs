using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCelebrityStoryBase : GamePlayerCompBase, IGamePlayerCompCelebrityStoryBase, IGamePlayerComp, IGamePlayerCelebrityStoryBase
{
	private ICelebrityStoryDataContainerBase _0024Ejb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompCelebrityStoryBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024Ejb = _0024NrB()._0024URd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public bool _0024kMD(int p1, List<int> p2, Dictionary<int, int> p3, out int p4)
	{
		p4 = 0;
		if (p1 != _0024MOB())
		{
			p4 = 15551;
			return false;
		}
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(p1);
		if (configDataCelebrifyStoryEntryInfo == null)
		{
			p4 = 15551;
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
		if (p2 == null || p3 == null || p3.Count != list.Count)
		{
			p4 = -33;
			return false;
		}
		foreach (KeyValuePair<int, int> item in p3)
		{
			if (item.Value < 0)
			{
				p4 = -33;
				return false;
			}
			if (!list.Contains((CelebrifyStoryOriginPropType)item.Key))
			{
				p4 = -33;
				return false;
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item2 in p2)
		{
			hashSet.Add(item2);
		}
		if (hashSet.Count != p2.Count)
		{
			p4 = -33;
			return false;
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024Ejb._0024bwe(p1);
		if (celebrityStoryEntryInfo != null && !celebrityStoryEntryInfo._0024Kgb())
		{
			p4 = 15552;
			return false;
		}
		if (p2.Count > configDataCelebrifyStoryEntryInfo.OriginNumMax)
		{
			p4 = 15553;
			return false;
		}
		List<ConfigDataCelebrifyStoryOriginInfo> list2 = _0024LMD(p1);
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (int oid in p2)
		{
			ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = list2.Find((ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2) => configDataCelebrifyStoryOriginInfo2.ID == oid);
			if (configDataCelebrifyStoryOriginInfo == null)
			{
				p4 = 15554;
				return false;
			}
			foreach (int conflictId in configDataCelebrifyStoryOriginInfo.ConflictIds)
			{
				if (hashSet2.Contains(conflictId))
				{
					p4 = -33;
					return false;
				}
				hashSet2.Add(conflictId);
			}
		}
		int num = 0;
		foreach (CelebrifyStoryOriginPropType propId in list)
		{
			int value = 0;
			p3.TryGetValue((int)propId, out value);
			OriginPropMaxInfo originPropMaxInfo = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo2) => originPropMaxInfo2.Prop == propId);
			if (originPropMaxInfo != null && originPropMaxInfo.MaxVal > 0 && value > originPropMaxInfo.MaxVal)
			{
				p4 = -33;
				return false;
			}
			num += value;
		}
		if (num != configDataCelebrifyStoryEntryInfo.InitOrginPoints + _0024mMD(p1))
		{
			p4 = -33;
			return false;
		}
		return true;
	}

	protected void _0024iOB(int p1, List<int> p2, Dictionary<int, int> p3, ref CelebrityStoryEventInfo p4, bool p5)
	{
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(p1);
		if (configDataCelebrifyStoryEntryInfo == null)
		{
			return;
		}
		Random random = new Random(p4.RandomSeed);
		CelebrityStoryGameInfo p6 = new CelebrityStoryGameInfo();
		p6.OriginIds.AddRange(p2);
		foreach (KeyValuePair<int, int> item in p3)
		{
			p6.OriginProps.set_Item(item.Key, item.Value);
			p6.CelebrityProps.set_Item(item.Key, item.Value);
		}
		int value = p6._0024ngb(configDataCelebrifyStoryEntryInfo.DefaultSouMin, random);
		p6.OriginProps.set_Item(6, value);
		p6.CelebrityProps.set_Item(6, value);
		p6.CurAge = -1;
		p6.BackgroupPic = configDataCelebrifyStoryEntryInfo.BackGroupPicId;
		int p7 = 0;
		p6.SpineId = _0024IOB(p1, p6.SpineGroupId, 0, random, out p7);
		p6.SpineGroupId = p7;
		_0024Ejb._0024Cwe(p1, p6);
		CelebrityStoryEventInfo celebrityStoryEventInfo = _0024jOB(p1, random);
		if (p5 && celebrityStoryEventInfo != null)
		{
			p4.EventId = celebrityStoryEventInfo.EventId;
			if (celebrityStoryEventInfo.DoneEffectIds.Count > 0)
			{
				for (int num = celebrityStoryEventInfo.DoneEffectIds.Count - 1; num >= 0; num--)
				{
					p4.DoneEffectIds.Insert(0, celebrityStoryEventInfo.DoneEffectIds.get_Item(num));
				}
			}
		}
		_0024kOB(p1, ref p6, ref p4, random, p5: true);
	}

	private int _0024IOB(int p1, int p2, int p3, Random p4, out int p5)
	{
		p5 = p2;
		List<ConfigDataCelebrifyStorySpineGroupInfo> allByGroup = ConfigDataCelebrifyStorySpineGroupInfo.GetAllByGroup(ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(p1).SpineGroupId, p3);
		if (allByGroup.Count > 0)
		{
			ConfigDataCelebrifyStorySpineGroupInfo configDataCelebrifyStorySpineGroupInfo = allByGroup.get_Item(0);
			if (configDataCelebrifyStorySpineGroupInfo.ID == p2)
			{
				return 0;
			}
			if (configDataCelebrifyStorySpineGroupInfo.SpineIds.Count > 0)
			{
				p5 = configDataCelebrifyStorySpineGroupInfo.ID;
				return configDataCelebrifyStorySpineGroupInfo.SpineIds.get_Item(p4.Next(0, configDataCelebrifyStorySpineGroupInfo.SpineIds.Count));
			}
		}
		return 0;
	}

	protected CelebrityStoryEventInfo _0024jOB(int p1, Random p2)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024Ejb._0024cwe(p1);
		CelebrityStoryEventInfo celebrityStoryEventInfo = celebrityStoryGameInfo._0024Ogb();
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
						return _0024JOB(configDataCelebrifyStoryEventInfo, i);
					}
				}
			}
		}
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(p1);
		int num = celebrityStoryGameInfo.CurAge + 1;
		int value2 = 0;
		celebrityStoryGameInfo.AgeForceEvents.TryGetValue(num, out value2);
		if (value2 > 0)
		{
			ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(value2);
			if (configDataCelebrifyStoryEventInfo2 != null)
			{
				return _0024JOB(configDataCelebrifyStoryEventInfo2, num);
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
			if (flag && _0024lOB(p1, celebrityStoryGameInfo, item.PreConditionIds) && (!item.TriggeOnce || !celebrityStoryGameInfo._0024ogb(item.ID)))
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
			int num2 = item2.EventRateBase + celebrityStoryGameInfo._0024pgb(item2.ID, item2.RateGroupIds);
			if (num2 < 0)
			{
				num2 = 0;
			}
			dictionary.set_Item(item2.ID, num2);
		}
		int selEvtId = p2.GetRandomBumberByAccumulateWeight(dictionary);
		ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo3 = list.Find((ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo4) => configDataCelebrifyStoryEventInfo4.ID == selEvtId);
		if (configDataCelebrifyStoryEventInfo3 == null)
		{
			return null;
		}
		return _0024JOB(configDataCelebrifyStoryEventInfo3, num);
	}

	private CelebrityStoryEventInfo _0024JOB(ConfigDataCelebrifyStoryEventInfo p1, int p2)
	{
		CelebrityStoryEventInfo celebrityStoryEventInfo = new CelebrityStoryEventInfo
		{
			StartAge = p2,
			RealEndAge = p2,
			EndAge = p2,
			EventId = p1.ID
		};
		if (p1.KeepAge > 1)
		{
			celebrityStoryEventInfo.EndAge = celebrityStoryEventInfo.StartAge + (p1.KeepAge - 1);
		}
		celebrityStoryEventInfo.DoneEffectIds.AddRange(p1.EffectIds);
		return celebrityStoryEventInfo;
	}

	protected void _0024kOB(int p1, ref CelebrityStoryGameInfo p2, ref CelebrityStoryEventInfo p3, Random p4, bool p5 = false)
	{
		List<int> list = new List<int>(p3.DoneEffectIds);
		p3.DoneEffectIds.Clear();
		_0024Ejb._0024hwe(p1, p3.StartAge);
		List<ConfigDataCelebrifyStoryEffectInfo> list2 = new List<ConfigDataCelebrifyStoryEffectInfo>();
		foreach (int item in list)
		{
			ConfigDataCelebrifyStoryEffectInfo configDataCelebrifyStoryEffectInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEffectInfo(item);
			if (configDataCelebrifyStoryEffectInfo != null && _0024lOB(p1, p2, configDataCelebrifyStoryEffectInfo.Conditons))
			{
				list2.Add(configDataCelebrifyStoryEffectInfo);
			}
		}
		List<ConfigDataCelebrifyStoryEffectInfo> list3 = new List<ConfigDataCelebrifyStoryEffectInfo>();
		if (p5)
		{
			list3.AddRange(list2);
		}
		else
		{
			ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(p3.EventId);
			if (configDataCelebrifyStoryEventInfo != null && configDataCelebrifyStoryEventInfo.IsEffectOr)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (ConfigDataCelebrifyStoryEffectInfo item2 in list2)
				{
					int num = 0;
					num += item2.Rate;
					foreach (CSEffectExtRateInfo item3 in item2.ExtRateInfo)
					{
						if (_0024lOB(p1, p2, new List<int> { item3.CondID }))
						{
							num += item3.P1;
							num += p2._0024mgb(item3.Prop) * item3.P2;
						}
					}
					if (num < 0)
					{
						num = 0;
					}
					dictionary.set_Item(item2.ID, num);
				}
				int eId = p4.GetRandomBumberByAccumulateWeight(dictionary);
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
			_0024KOB(p1, ref p2, item4, p4);
			p3.DoneEffectIds.Add(item4.ID);
		}
		if (p3.EndAge > p3.StartAge)
		{
			int curAge = p2.CurAge;
			int num2 = 0;
			for (int num3 = p3.StartAge + 1; num3 <= p3.EndAge; num3++)
			{
				if (p2.AgeForceEvents.ContainsKey(num3))
				{
					num2 = num3;
					break;
				}
			}
			curAge = ((num2 <= 0) ? p3.EndAge : (num2 - 1));
			int num4 = p2._0024mgb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
			if (curAge > num4)
			{
				curAge = num4;
			}
			p3.RealEndAge = curAge;
			_0024Ejb._0024hwe(p1, curAge);
		}
		_0024Ejb._0024dwe(p1, p3);
	}

	private void _0024KOB(int p1, ref CelebrityStoryGameInfo p2, ConfigDataCelebrifyStoryEffectInfo p3, Random p4)
	{
		if (p2 == null || p3 == null)
		{
			return;
		}
		foreach (CStoryEffectInfo effectInfo in p3.EffectInfos)
		{
			if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropModify)
			{
				_0024Ejb._0024Dwe(p1, (CelebrifyStoryOriginPropType)effectInfo.P1, effectInfo.P2);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropRandom)
			{
				int p5 = p4.Next(effectInfo.P2, effectInfo.P3);
				_0024Ejb._0024Dwe(p1, (CelebrifyStoryOriginPropType)effectInfo.P1, p5);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_EventGroupRateModify)
			{
				_0024Ejb._0024ewe(p1, effectInfo.P1, effectInfo.P2);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_EventRateModify)
			{
				_0024Ejb._0024Ewe(p1, effectInfo.P1, effectInfo.P2);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_EventForceTrigge)
			{
				_0024Ejb._0024fwe(p1, effectInfo.P2, effectInfo.P1);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_SetBackgroupPic)
			{
				_0024Ejb._0024Fwe(p1, effectInfo.P1);
			}
			else if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_DiredAfterYear)
			{
				int num = p2._0024mgb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
				int p6 = -1 * (num - (p2.CurAge + effectInfo.P1));
				_0024Ejb._0024Dwe(p1, CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin, p6);
			}
		}
		_0024Ejb._0024Gwe(p1, p3.TriggeEnd);
	}

	protected bool _0024lOB(int p1, CelebrityStoryGameInfo p2, List<int> p3)
	{
		if (p2 == null)
		{
			return false;
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024Ejb._0024bwe(p1);
		if (celebrityStoryEntryInfo == null)
		{
			return false;
		}
		if (p3.Count == 0)
		{
			return true;
		}
		foreach (int item in p3)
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
					int num = p2._0024mgb(propCond.Prop);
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
					bool flag2 = p2._0024ogb(eventCond.EventId);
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
				bool flag4 = p2.OriginIds.Contains(originCond.OriginId);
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

	public bool _0024KMD(int p1, out int p2)
	{
		p2 = 0;
		if (p1 != _0024MOB())
		{
			p2 = 15551;
			return false;
		}
		if (_0024Ejb._0024cwe(p1).IsGameOver)
		{
			p2 = 15555;
			return false;
		}
		return true;
	}

	protected void _0024LOB(int p1, ref CelebrityStoryEventInfo p2)
	{
		CelebrityStoryGameInfo p3 = _0024Ejb._0024cwe(p1);
		if (p3 != null && !p3.IsGameOver)
		{
			Random random = null;
			if (p2 == null)
			{
				random = new Random(p3._0024Ogb().RandomSeed);
				int p4 = p3.CurAge + 1;
				_0024Ejb._0024hwe(p1, p4);
			}
			else
			{
				random = new Random(p2.RandomSeed);
				_0024kOB(p1, ref p3, ref p2, random);
			}
			int p5 = 0;
			int num = _0024IOB(p1, p3.SpineGroupId, p3.CurAge, random, out p5);
			if (num > 0)
			{
				_0024Ejb._0024gwe(p1, p5, num);
			}
			int num2 = p3._0024mgb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
			if (p3.CurAge >= num2)
			{
				_0024mOB(p1);
			}
		}
	}

	protected void _0024mOB(int p1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024Ejb._0024cwe(p1);
		if (celebrityStoryGameInfo == null)
		{
			return;
		}
		foreach (ConfigDataCelebrifyStoryOriginInfo item in ConfigDataCelebrifyStoryOriginInfo.GetAllByGroup(ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(p1).OriginGroupId))
		{
			if (item.UnlockConditions.Count != 0 && !_0024Ejb._0024Iwe(p1, item.ID) && _0024lOB(p1, celebrityStoryGameInfo, item.UnlockConditions))
			{
				_0024Ejb._0024jwe(p1, item.ID);
			}
		}
		if (celebrityStoryGameInfo.LastEndId > 0)
		{
			ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(celebrityStoryGameInfo.LastEndId);
			if (configDataCelebrifyStoryEndInfo != null && configDataCelebrifyStoryEndInfo.PicId > 0)
			{
				_0024Ejb._0024Fwe(p1, configDataCelebrifyStoryEndInfo.PicId);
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
			int num = celebrityStoryGameInfo._0024mgb(item2);
			if (_0024Ejb._0024Hwe(p1, item2, num))
			{
				dictionary.set_Item(item2, num);
			}
		}
		_0024Ejb._0024iwe(p1);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.CelebrityGameFinish, 1);
		objectGameEvent._0024iHb(0, _0024Ejb._0024bwe(p1));
		m_compEventPipeBase._0024StD(objectGameEvent);
		if (dictionary.Count > 0)
		{
			_0024lMD(p1, dictionary);
		}
	}

	protected virtual void _0024lMD(int p1, Dictionary<CelebrifyStoryOriginPropType, int> p2)
	{
	}

	public List<ConfigDataCelebrifyStoryOriginInfo> _0024LMD(int p1)
	{
		List<ConfigDataCelebrifyStoryOriginInfo> list = new List<ConfigDataCelebrifyStoryOriginInfo>();
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(p1);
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
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024Ejb._0024bwe(p1);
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

	public int _0024mMD(int p1)
	{
		int num = 0;
		foreach (ConfigDataCelebrifyStoryOriginInfo item in _0024LMD(p1))
		{
			num += item.OrginPoints;
		}
		return num;
	}

	protected int _0024MOB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_CelebrityStory, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		if (iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Count == 0)
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P1;
	}

	public int _0024MMD()
	{
		return _0024MOB();
	}

	public CelebrityStoryEntryInfo _0024nMD()
	{
		int p = _0024MOB();
		return _0024Ejb._0024bwe(p);
	}

	public void _0024NMD(int p1, int p2, int p3)
	{
		_0024Ejb._0024fwe(p1, p2, p3);
	}

	public void _0024oMD(int p1)
	{
		_0024Ejb._0024Bwe(p1);
	}
}
