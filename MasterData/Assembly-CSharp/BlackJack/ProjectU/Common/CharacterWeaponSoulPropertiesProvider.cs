using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponSoulPropertiesProvider : CommonPropertiesProvider
{
	private IEnumerable<SoulItemInfo> _0024lW;

	public void _0024Lbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024mbb(_1);
	}

	private void _0024mbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024lW = _1;
		_0024rbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Mbb();
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024Mbb()
	{
		if (_0024lW == null || !_0024lW.Any())
		{
			return;
		}
		foreach (SoulItemInfo item in _0024lW)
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
				_0024Pbb(new CommonPropertyInfo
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
				_0024Pbb(new CommonPropertyInfo
				{
					Id = baseProperty.Id,
					Value = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100)
				});
			}
		}
		int  = 0;
		int num2 = CommonActorCompWeapon._0024Gv(_0024lW, ref );
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num2);
		if (configDataSoulSuitInfo == null)
		{
			return;
		}
		if ( >= 2)
		{
			foreach (CommonPropertyInfo twoProperty in configDataSoulSuitInfo.TwoProperties)
			{
				_0024Pbb(new CommonPropertyInfo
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
			_0024Pbb(new CommonPropertyInfo
			{
				Id = threeProperty.Id,
				Value = threeProperty.Value
			});
		}
	}

	public void _0024nbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024mbb(_1);
	}

	public void _0024Nbb(IEnumerable<SoulItemInfo> _1)
	{
		_0024mbb(_1);
	}

	public void _0024obb(IEnumerable<SoulItemInfo> _1)
	{
		_0024mbb(_1);
	}

	public void _0024Obb(IEnumerable<SoulItemInfo> _1)
	{
		_0024mbb(_1);
	}
}
