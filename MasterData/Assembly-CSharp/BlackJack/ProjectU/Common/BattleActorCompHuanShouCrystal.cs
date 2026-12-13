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

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.HuanShouCrystal;
	}

	public IEnumerable<int> _0024OIC()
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

	private void _0024lV()
	{
		_0024Ok = m_owner._0024UNC();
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
		_0024Ok._0024zJC(simplePropertiesProvider);
		m_owner._0024lAC()._0024zJC(simplePropertiesProvider);
	}

	private SBSectHuanShouBattleInstanceInfo _0024LV()
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return null;
		}
		ControllerId controllerId = battleActorChar._0024yfC();
		return m_env._0024aTC(controllerId);
	}

	public void _0024mV()
	{
		_0024pk = _0024LV();
		_0024lV();
	}
}
