using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorCompEnchantmentPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly List<CharacterEquipEnchantmentPropertiesProvider> _0024Yk;

	public ActorCompEnchantmentPropertiesProvider(ICommonActorCompOwner _1, List<CharacterEquipInstanceInfo> _1)
		: base(_1)
	{
		_0024Yk = new List<CharacterEquipEnchantmentPropertiesProvider>();
		foreach (CharacterEquipInstanceInfo item2 in _1)
		{
			CharacterEquipEnchantmentPropertiesProvider item = new CharacterEquipEnchantmentPropertiesProvider(item2.m_equipType, item2.m_scrollInfo);
			_0024Yk.Add(item);
		}
	}

	public void _0024uV(int _1)
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1);
		if (configDataEnchantmentScrollInfo == null)
		{
			DebugUtility._0024Pdb("找不到附魔卷轴 id:" + _1);
			return;
		}
		foreach (CharacterEquipEnchantmentPropertiesProvider item in _0024Yk)
		{
			if (item.EquipType == configDataEnchantmentScrollInfo.Equip)
			{
				item._0024OAb(_1);
				break;
			}
		}
	}

	public IEnumerable<int> _0024UV()
	{
		List<int> list = null;
		foreach (CharacterEquipEnchantmentPropertiesProvider item in _0024Yk)
		{
			if (item == null || item.ScrollId <= 0)
			{
				continue;
			}
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.ScrollId);
			if (configDataEnchantmentScrollInfo != null)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(configDataEnchantmentScrollInfo.ActorBuffId);
			}
		}
		if (list != null)
		{
			return list;
		}
		return EnumerableEmptyRefs.EmptyInts;
	}
}
