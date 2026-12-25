using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorCompEnchantmentPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly List<CharacterEquipEnchantmentPropertiesProvider> _0024zk;

	public ActorCompEnchantmentPropertiesProvider(ICommonActorCompOwner p1, List<CharacterEquipInstanceInfo> p2)
		: base(p1)
	{
		_0024zk = new List<CharacterEquipEnchantmentPropertiesProvider>();
		foreach (CharacterEquipInstanceInfo item2 in p2)
		{
			CharacterEquipEnchantmentPropertiesProvider item = new CharacterEquipEnchantmentPropertiesProvider(item2.m_equipType, item2.m_scrollInfo);
			_0024zk.Add(item);
		}
	}

	public void _0024vV(int p1)
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1);
		if (configDataEnchantmentScrollInfo == null)
		{
			DebugUtility._0024WDb("找不到附魔卷轴 id:" + p1);
			return;
		}
		foreach (CharacterEquipEnchantmentPropertiesProvider item in _0024zk)
		{
			if (item.EquipType == configDataEnchantmentScrollInfo.Equip)
			{
				item._0024vbb(p1);
				break;
			}
		}
	}

	public IEnumerable<int> _0024VV()
	{
		List<int> list = null;
		foreach (CharacterEquipEnchantmentPropertiesProvider item in _0024zk)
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
