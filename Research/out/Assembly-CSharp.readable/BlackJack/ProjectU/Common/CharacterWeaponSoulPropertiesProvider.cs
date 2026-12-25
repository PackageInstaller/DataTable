using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponSoulPropertiesProvider : CommonPropertiesProvider
{
	private IEnumerable<SoulItemInfo> _0024Bx;

	public void _0024QBb(IEnumerable<SoulItemInfo> p1)
	{
		_0024rBb(p1);
	}

	private void _0024rBb(IEnumerable<SoulItemInfo> p1)
	{
		_0024Bx = p1;
		_0024wBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024RBb();
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024RBb()
	{
		if (_0024Bx == null || !_0024Bx.Any())
		{
			return;
		}
		foreach (SoulItemInfo item in _0024Bx)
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
				_0024UBb(new CommonPropertyInfo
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
				_0024UBb(new CommonPropertyInfo
				{
					Id = baseProperty.Id,
					Value = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100)
				});
			}
		}
		int p = 0;
		int p2 = CommonActorCompWeapon._0024iv(_0024Bx, ref p);
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(p2);
		if (configDataSoulSuitInfo == null)
		{
			return;
		}
		if (p >= 2)
		{
			foreach (CommonPropertyInfo twoProperty in configDataSoulSuitInfo.TwoProperties)
			{
				_0024UBb(new CommonPropertyInfo
				{
					Id = twoProperty.Id,
					Value = twoProperty.Value
				});
			}
		}
		if (p < 3)
		{
			return;
		}
		foreach (CommonPropertyInfo threeProperty in configDataSoulSuitInfo.ThreeProperties)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = threeProperty.Id,
				Value = threeProperty.Value
			});
		}
	}

	public void _0024sBb(IEnumerable<SoulItemInfo> p1)
	{
		_0024rBb(p1);
	}

	public void _0024SBb(IEnumerable<SoulItemInfo> p1)
	{
		_0024rBb(p1);
	}

	public void _0024tBb(IEnumerable<SoulItemInfo> p1)
	{
		_0024rBb(p1);
	}

	public void _0024TBb(IEnumerable<SoulItemInfo> p1)
	{
		_0024rBb(p1);
	}
}
