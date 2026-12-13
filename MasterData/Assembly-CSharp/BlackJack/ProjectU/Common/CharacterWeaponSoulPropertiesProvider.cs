using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponSoulPropertiesProvider : CommonPropertiesProvider
{
	private IEnumerable<SoulItemInfo> _0024iW;

	public void _0024kbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024Kbb(_1);
	}

	private void _0024Kbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024iW = _1;
		_0024Pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024lbb();
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024lbb()
	{
		if (_0024iW == null || !_0024iW.Any())
		{
			return;
		}
		foreach (SoulItemInfo item in _0024iW)
		{
			if (item == null)
			{
				continue;
			}
			ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(item.Level);
			if (configDataSoulLevelInfo == null)
			{
				continue;
			}
			int num = Math.Min(configDataSoulLevelInfo.UnlockCount, item.AdvanceProperties.Count);
			for (int i = 0; i < num; i++)
			{
				_0024obb(new CommonPropertyInfo
				{
					Id = item.AdvanceProperties.get_Item(i).Id,
					Value = item.AdvanceProperties.get_Item(i).Value
				});
			}
			if (!ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.ContainsKey(item.Config.BaseGrowGroupId))
			{
				break;
			}
			Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(item.Config.BaseGrowGroupId);
			if (!dictionary.ContainsKey(item.Level))
			{
				break;
			}
			ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo = dictionary.get_Item(item.Level);
			foreach (CommonPropertyInfo baseProperty in item.Config.BaseProperties)
			{
				_0024obb(new CommonPropertyInfo
				{
					Id = baseProperty.Id,
					Value = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100)
				});
			}
		}
		int  = 0;
		int num2 = CommonActorCompWeapon._0024hv(_0024iW, ref );
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num2);
		if (configDataSoulSuitInfo == null)
		{
			return;
		}
		if ( >= 2)
		{
			foreach (CommonPropertyInfo twoProperty in configDataSoulSuitInfo.TwoProperties)
			{
				_0024obb(new CommonPropertyInfo
				{
					Id = twoProperty.Id,
					Value = twoProperty.Value
				});
			}
		}
		if ( < 3)
		{
			return;
		}
		foreach (CommonPropertyInfo threeProperty in configDataSoulSuitInfo.ThreeProperties)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = threeProperty.Id,
				Value = threeProperty.Value
			});
		}
	}

	public void _0024Lbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024Kbb(_1);
	}

	public void _0024mbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024Kbb(_1);
	}

	public void _0024Mbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024Kbb(_1);
	}

	public void _0024nbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024Kbb(_1);
	}
}
