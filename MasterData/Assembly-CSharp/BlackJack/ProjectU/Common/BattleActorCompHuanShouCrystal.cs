using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompHuanShouCrystal : BattleActorCompBase, IBufProvider
{
	private IBattleActorCompPropertiesCalc _0024pk;

	private SBSectHuanShouBattleInstanceInfo _0024Pk;

	public BattleActorCompHuanShouCrystal(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.HuanShouCrystal;
	}

	public IEnumerable<int> _0024JoC()
	{
		if (_0024Pk == null)
		{
			yield break;
		}
		foreach (int crystalTermBuff in _0024Pk.CrystalTermBuffList)
		{
			yield return crystalTermBuff;
		}
		foreach (int crystalPlateBuff in _0024Pk.CrystalPlateBuffList)
		{
			yield return crystalPlateBuff;
		}
	}

	private void _0024mV()
	{
		_0024pk = m_owner._0024qtC();
		if (_0024Pk == null || (_0024Pk.PropertyInfo.Count == 0 && _0024Pk.ElementInfo.Count == 0))
		{
			return;
		}
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (KeyValuePair<PropertiesId, Fix64> item in _0024Pk.PropertyInfo)
		{
			list.Add(new CommonPropertyInfo(item.Key, (int)(long)item.Value));
		}
		foreach (KeyValuePair<ActorSign, int> item2 in _0024Pk.ElementInfo)
		{
			PropertiesId? any2SignEnhancePropertiesIdBySrcSign = ActorSignMultHelper.GetAny2SignEnhancePropertiesIdBySrcSign(item2.Key);
			if (any2SignEnhancePropertiesIdBySrcSign.HasValue && item2.Value > 0)
			{
				list.Add(new CommonPropertyInfo(any2SignEnhancePropertiesIdBySrcSign.Value, item2.Value * 100));
			}
		}
		SimplePropertiesProvider p = new SimplePropertiesProvider(list);
		_0024pk._0024upC(p);
		m_owner._0024CgC()._0024upC(p);
	}

	private SBSectHuanShouBattleInstanceInfo _0024MV()
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return null;
		}
		ControllerId p = battleActorChar._0024sKC();
		return m_env._0024dzC(p);
	}

	public void _0024nV()
	{
		_0024Pk = _0024MV();
		_0024mV();
	}
}
