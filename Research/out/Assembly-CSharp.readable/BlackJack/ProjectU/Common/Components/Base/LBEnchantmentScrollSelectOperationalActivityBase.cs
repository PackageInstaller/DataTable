using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBEnchantmentScrollSelectOperationalActivityBase : LBOperationalActivityBase, ILBEnchantmentScrollSelectOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly EnchantmentScrollSelectActivityInfo m_readOnlyInfo;

	public LBEnchantmentScrollSelectOperationalActivityBase(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		m_readOnlyInfo = p1 as EnchantmentScrollSelectActivityInfo;
	}

	public int _0024UJe()
	{
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = _0024WJe();
		if (configDataEnchantmentScrollSelectInfo == null)
		{
			return 0;
		}
		return configDataEnchantmentScrollSelectInfo.FreeTimes - m_readOnlyInfo.FreeTimes;
	}

	public int _0024vJe()
	{
		return m_readOnlyInfo.SelectTimes;
	}

	public IEnumerable<int> _0024VJe()
	{
		return m_readOnlyInfo.SelectTimesRewardIndexes;
	}

	public bool _0024wJe(int p1)
	{
		return m_readOnlyInfo.SelectTimesRewardIndexes.Contains(p1);
	}

	public ConfigDataEnchantmentScrollSelectInfo _0024WJe()
	{
		int p = _0024Fke().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollSelectInfo(p);
	}
}
