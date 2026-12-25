using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorCompEquipPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly List<CharacterEquipSectionPropertiesProvider> _0024xk;

	private readonly CharacterEquipSuitPropertiesProvider _0024Xk;

	private readonly Dictionary<CharacterEquipType, int> _0024yk;

	private int _0024Yk;

	public ActorCompEquipPropertiesProvider(ICommonActorCompOwner p1, int p2, List<CharacterEquipInstanceInfo> p3)
		: base(p1)
	{
		_0024yk = new Dictionary<CharacterEquipType, int>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (CharacterEquipInstanceInfo item in p3)
		{
			_0024yk.set_Item(item.m_equipType, item.m_section);
		}
		_0024xk = new List<CharacterEquipSectionPropertiesProvider>();
		foreach (CharacterEquipInstanceInfo item2 in p3)
		{
			CharacterEquipSectionPropertiesProvider characterEquipSectionPropertiesProvider = new CharacterEquipSectionPropertiesProvider(p2, item2.m_equipType);
			characterEquipSectionPropertiesProvider._0024Vbb(item2.m_section);
			_0024QV(characterEquipSectionPropertiesProvider);
			_0024xk.Add(characterEquipSectionPropertiesProvider);
		}
		_0024Yk = _0024uV();
		_0024Xk = new CharacterEquipSuitPropertiesProvider(p2);
		_0024Xk._0024xbb(_0024Yk);
		_0024QV(_0024Xk);
	}

	public void _0024tV(CharacterEquipType p1, int p2)
	{
		_0024yk.set_Item(p1, p2);
		foreach (CharacterEquipSectionPropertiesProvider item in _0024xk)
		{
			if (item.EquipType == p1)
			{
				item._0024wbb(p2);
				break;
			}
		}
		int num = _0024uV();
		if (_0024Yk != num)
		{
			_0024Yk = num;
			_0024Xk._0024Xbb(num);
		}
	}

	public List<ConfigDataCharacterEquipSuitInfo> _0024TV()
	{
		return _0024Xk._0024zbb();
	}

	private int _0024uV()
	{
		int num = int.MaxValue;
		foreach (KeyValuePair<CharacterEquipType, int> item in _0024yk)
		{
			if (item.Value < num)
			{
				num = item.Value;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024UV()
	{
		return _0024Xk._0024Ybb();
	}
}
