using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorCompEquipPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly List<CharacterEquipSectionPropertiesProvider> _0024Wk;

	private readonly CharacterEquipSuitPropertiesProvider _0024xk;

	private readonly Dictionary<CharacterEquipType, int> _0024Xk;

	private int _0024yk;

	public ActorCompEquipPropertiesProvider(ICommonActorCompOwner _1, int _1, List<CharacterEquipInstanceInfo> _1)
		: base(_1)
	{
		_0024Xk = new Dictionary<CharacterEquipType, int>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (CharacterEquipInstanceInfo item in _1)
		{
			_0024Xk.set_Item(item.m_equipType, item.m_section);
		}
		_0024Wk = new List<CharacterEquipSectionPropertiesProvider>();
		foreach (CharacterEquipInstanceInfo item2 in _1)
		{
			CharacterEquipSectionPropertiesProvider characterEquipSectionPropertiesProvider = new CharacterEquipSectionPropertiesProvider(_1, item2.m_equipType);
			characterEquipSectionPropertiesProvider._0024pAb(item2.m_section);
			_0024PV(characterEquipSectionPropertiesProvider);
			_0024Wk.Add(characterEquipSectionPropertiesProvider);
		}
		_0024yk = _0024tV();
		_0024xk = new CharacterEquipSuitPropertiesProvider(_1);
		_0024xk._0024QAb(_0024yk);
		_0024PV(_0024xk);
	}

	public void _0024sV(CharacterEquipType _1, int _1)
	{
		_0024Xk.set_Item(_1, _1);
		foreach (CharacterEquipSectionPropertiesProvider item in _0024Wk)
		{
			if (item.EquipType == _1)
			{
				item._0024PAb(_1);
				break;
			}
		}
		int num = _0024tV();
		if (_0024yk != num)
		{
			_0024yk = num;
			_0024xk._0024rAb(num);
		}
	}

	public List<ConfigDataCharacterEquipSuitInfo> _0024SV()
	{
		return _0024xk._0024SAb();
	}

	private int _0024tV()
	{
		int num = int.MaxValue;
		foreach (KeyValuePair<CharacterEquipType, int> item in _0024Xk)
		{
			if (item.Value < num)
			{
				num = item.Value;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024TV()
	{
		return _0024xk._0024sAb();
	}
}
