using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompHuanShouCrystal : BattleActorCompBase, IBufProvider
{
	private IBattleActorCompPropertiesCalc _0024Ok;

	private SBSectHuanShouBattleInstanceInfo _0024pk;

	public BattleActorCompHuanShouCrystal(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.HuanShouCrystal;
	}

	public IEnumerable<int> _0024lnC()
	{
		if (_0024pk == null)
		{
			yield break;
		}
		foreach (int crystalTermBuff in _0024pk.CrystalTermBuffList)
		{
			yield return crystalTermBuff;
		}
		foreach (int crystalPlateBuff in _0024pk.CrystalPlateBuffList)
		{
			yield return crystalPlateBuff;
		}
	}

	private void _0024KV()
	{
		_0024Ok = m_owner._0024RsC();
		if (_0024pk == null || (_0024pk.PropertyInfo.Count == 0 && _0024pk.ElementInfo.Count == 0))
		{
			return;
		}
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (KeyValuePair<PropertiesId, Fix64> item in _0024pk.PropertyInfo)
		{
			list.Add(new CommonPropertyInfo(item.Key, (int)(long)item.Value));
		}
		foreach (KeyValuePair<ActorSign, int> item2 in _0024pk.ElementInfo)
		{
			PropertiesId? any2SignEnhancePropertiesIdBySrcSign = ActorSignMultHelper.GetAny2SignEnhancePropertiesIdBySrcSign(item2.Key);
			if (any2SignEnhancePropertiesIdBySrcSign.HasValue && item2.Value > 0)
			{
				list.Add(new CommonPropertyInfo(any2SignEnhancePropertiesIdBySrcSign.Value, item2.Value * 100));
			}
		}
		SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(list);
		_0024Ok._0024VoC(simplePropertiesProvider);
		m_owner._0024hfC()._0024VoC(simplePropertiesProvider);
	}

	private SBSectHuanShouBattleInstanceInfo _0024lV()
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return null;
		}
		ControllerId controllerId = battleActorChar._0024UJC();
		return m_env._0024CyC(controllerId);
	}

	public void _0024LV()
	{
		_0024pk = _0024lV();
		_0024KV();
	}
}
