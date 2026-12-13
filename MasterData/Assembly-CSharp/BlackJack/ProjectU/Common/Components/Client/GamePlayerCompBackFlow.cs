using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBackFlow : GamePlayerCompBackFlowBase, IGamePlayerCompBackFlow, IGamePlayerCompBackFlowBase, IGamePlayerComp, IGamePlayerBackFlowBase, IGamePlayerBackFlow
{
	private IBackFlowDataContainer _0024DAb;

	private List<BackFlowRecommendItemInfo> _0024eAb;

	private IGamePlayerCompCharacter _0024EAb;

	private IGamePlayerCompOperationalActivity _0024fAb;

	public GamePlayerCompBackFlow(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024EAb = _0024kPB()._0024ikD<IGamePlayerCompCharacter>("Character");
		_0024fAb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024DAb = _0024kPB()._0024cmd() as IBackFlowDataContainer;
		return true;
	}

	public void _0024hOd(int _1)
	{
		_0024bKB(_1);
	}

	public List<int> _0024HOd()
	{
		return _0024DAb._0024lMe();
	}

	public bool _0024iOd(int _1)
	{
		ConfigDataBackFlowHeadlinesItemInfo configDataBackFlowHeadlinesItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowHeadlinesItemInfo(_1);
		if (configDataBackFlowHeadlinesItemInfo == null)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataBackFlowHeadlinesItemInfo.ConditionsForOpen, out _2);
	}

	public List<BackFlowRecommendItemInfo> _0024IOd()
	{
		if (_0024eAb != null)
		{
			return _0024eAb;
		}
		if (_0024fAb._0024ITD())
		{
			return null;
		}
		_0024fAb._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		List<BackFlowRecommendItemInfo> list = new List<BackFlowRecommendItemInfo>();
		foreach (KeyValuePair<int, ConfigDataBackFlowRecommendItemInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataBackFlowRecommendItemInfo())
		{
			if (item2.Value.Type == BackFlowRecommendType.BackFlowRecommendType_Resource)
			{
				if (m_compConditionBase._0024kkD(item2.Value.Conditions, out var _))
				{
					BackFlowRecommendItemInfo item = new BackFlowRecommendItemInfo(item2.Key);
					list.Add(item);
				}
			}
			else if (item2.Value.Type == BackFlowRecommendType.BackFlowRecommendType_Power)
			{
				BackFlowRecommendItemInfo backFlowRecommendItemInfo = _0024ehB(item2.Value);
				if (backFlowRecommendItemInfo != null)
				{
					list.Add(backFlowRecommendItemInfo);
				}
			}
		}
		list.Sort((BackFlowRecommendItemInfo backFlowRecommendItemInfo2, BackFlowRecommendItemInfo backFlowRecommendItemInfo3) =>
		{
			ConfigDataBackFlowRecommendItemInfo configDataBackFlowRecommendItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowRecommendItemInfo(backFlowRecommendItemInfo2.Id);
			ConfigDataBackFlowRecommendItemInfo configDataBackFlowRecommendItemInfo2 = ConfigDataLoader.Instance.GetConfigDataBackFlowRecommendItemInfo(backFlowRecommendItemInfo3.Id);
			if (configDataBackFlowRecommendItemInfo2 == null)
			{
				return -1;
			}
			return (configDataBackFlowRecommendItemInfo == null) ? 1 : (configDataBackFlowRecommendItemInfo2.Priority - configDataBackFlowRecommendItemInfo.Priority);
		});
		_0024eAb = list;
		return _0024eAb;
	}

	private BackFlowRecommendItemInfo _0024ehB(ConfigDataBackFlowRecommendItemInfo _1)
	{
		if (_1 == null || _1.Type != BackFlowRecommendType.BackFlowRecommendType_Power)
		{
			return null;
		}
		if (!m_compConditionBase._0024kkD(_1.Conditions, out var _2))
		{
			return null;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BackFlowRecommendPowerActorCountMin);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BackFlowRecommendPowerActorCountMax);
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (IStaticActor item in _0024EAb._0024AhD())
		{
			if (item._0024OGd(_1.CharConditions, out _2))
			{
				list.Add(item);
			}
		}
		if (list.Count < configDataConfigableConstInt)
		{
			return null;
		}
		list.Sort((IStaticActor staticActor2, IStaticActor staticActor) => staticActor._0024GfC() - staticActor2._0024GfC());
		BackFlowRecommendPowerItemInfo backFlowRecommendPowerItemInfo = new BackFlowRecommendPowerItemInfo(_1.ID);
		backFlowRecommendPowerItemInfo.CharacterIds.AddRange(from staticActor in list.GetRange(0, Math.Min(configDataConfigableConstInt2, list.Count))
			select staticActor._0024QeC());
		return backFlowRecommendPowerItemInfo;
	}

	public List<ConfigDataBackFlowBlessItemInfo> _0024jOd()
	{
		List<ConfigDataBackFlowBlessItemInfo> list = new List<ConfigDataBackFlowBlessItemInfo>();
		if (m_compOperationalActivityBase._0024ITD())
		{
			return list;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return list;
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024tjb(iLBOperationalActivityBase._0024dCe(), BackFlowType.BackFlowType_Bless);
		if (configDataBackFlowActivity == null)
		{
			return list;
		}
		foreach (ActivityParam operationalActivityParm in configDataBackFlowActivity.OperationalActivityParms)
		{
			ConfigDataBackFlowBlessItemInfo configDataBackFlowBlessItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessItemInfo(operationalActivityParm.P1);
			if (configDataBackFlowBlessItemInfo != null)
			{
				list.Add(configDataBackFlowBlessItemInfo);
			}
		}
		return list;
	}

	public ConfigDataBackFlowBlessItemInfo[] _0024JOd()
	{
		List<ConfigDataBackFlowBlessItemInfo> list = new List<ConfigDataBackFlowBlessItemInfo>();
		List<ConfigDataBackFlowBlessItemInfo> list2 = _0024jOd();
		if (list2 == null)
		{
			return list.ToArray();
		}
		foreach (ConfigDataBackFlowBlessItemInfo item in list2)
		{
			if (m_compConditionBase._0024kkD(item.UnlockConds, out var _))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}
}
