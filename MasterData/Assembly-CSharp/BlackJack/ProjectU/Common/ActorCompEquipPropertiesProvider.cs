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
			characterEquipSectionPropertiesProvider._0024QAb(item2.m_section);
			_0024pV(characterEquipSectionPropertiesProvider);
			_0024Wk.Add(characterEquipSectionPropertiesProvider);
		}
		_0024yk = _0024SV();
		_0024xk = new CharacterEquipSuitPropertiesProvider(_1);
		_0024xk._0024sAb(_0024yk);
		_0024pV(_0024xk);
	}

	public void _0024RV(CharacterEquipType _1, int _1)
	{
		_0024Xk.set_Item(_1, _1);
		foreach (CharacterEquipSectionPropertiesProvider item in _0024Wk)
		{
			if (item.EquipType == _1)
			{
				item._0024rAb(_1);
				break;
			}
		}
		int num = _0024SV();
		if (_0024yk != num)
		{
			_0024yk = num;
			_0024xk._0024SAb(num);
		}
	}

	public List<ConfigDataCharacterEquipSuitInfo> _0024sV()
	{
		return _0024xk._0024uAb();
	}

	private int _0024SV()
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

	public IEnumerable<int> _0024tV()
	{
		return _0024xk._0024TAb();
	}
}
