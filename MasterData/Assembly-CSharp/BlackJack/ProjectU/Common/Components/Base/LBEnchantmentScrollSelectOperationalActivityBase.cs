using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBEnchantmentScrollSelectOperationalActivityBase : LBOperationalActivityBase, ILBEnchantmentScrollSelectOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly EnchantmentScrollSelectActivityInfo m_readOnlyInfo;

	public LBEnchantmentScrollSelectOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		m_readOnlyInfo = _1 as EnchantmentScrollSelectActivityInfo;
	}

	public int _0024FIe()
	{
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = _0024HIe();
		if (configDataEnchantmentScrollSelectInfo == null)
		{
			return 0;
		}
		return configDataEnchantmentScrollSelectInfo.FreeTimes - m_readOnlyInfo.FreeTimes;
	}

	public int _0024gIe()
	{
		return m_readOnlyInfo.SelectTimes;
	}

	public IEnumerable<int> _0024GIe()
	{
		return m_readOnlyInfo.SelectTimesRewardIndexes;
	}

	public bool _0024hIe(int _1)
	{
		return m_readOnlyInfo.SelectTimesRewardIndexes.Contains(_1);
	}

	public ConfigDataEnchantmentScrollSelectInfo _0024HIe()
	{
		int p = _0024QIe().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollSelectInfo(p);
	}
}
