using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCustomizedCharacter : GamePlayerCompCustomizedCharacterBase, IGamePlayerCompCustomizedCharacter, IGamePlayerCompCustomizedCharacterBase, IGamePlayerComp, IGamePlayerCustomizedCharacterBase, IGamePlayerCustomizedCharacterBattleBase, IGamePlayerCustomizedCharacter
{
	private ICustomizedCharacterDataContainer _0024Edb;

	public GamePlayerCompCustomizedCharacter(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Edb = _0024fQB()._0024gQd() as ICustomizedCharacterDataContainer;
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public bool _0024lvd(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		CustomizedCharacterInfo customizedCharacterInfo = _0024Edb._0024BWe(_1);
		if (customizedCharacterInfo == null)
		{
			return false;
		}
		_1 = customizedCharacterInfo._0024qGb();
		long[] soulStoneInstanceIds = customizedCharacterInfo.SoulStoneInstanceIds;
		for (int i = 0; i < soulStoneInstanceIds.Length; i++)
		{
			if (soulStoneInstanceIds[i] > 0)
			{
				_1++;
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in customizedCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value > 0)
			{
				_1++;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (_1 < configDataConfigableConstInt || _1 < customizedCharacterInfo.SoulStoneInstanceIds.Length || _1 < customizedCharacterInfo.EquipInfos.Count)
		{
			return true;
		}
		return false;
	}

	public int _0024Lvd(long _1)
	{
		return _0024xQB(_1);
	}

	public int _0024mvd(long _1)
	{
		return _0024VQB(_1);
	}

	public void _0024Mvd(bool _1, List<CustomizedCharacterInfo> _1)
	{
		if (!_0024Edb._0024ywe() & _1)
		{
			_0024Edb._0024Ywe();
			foreach (CustomizedCharacterInfo item in _1)
			{
				_0024Edb._0024bWe(item);
			}
			_0024UQB();
		}
		m_pvpActorCache.Clear();
	}

	public void _0024nvd(List<CustomizedCharacterInfo> _1)
	{
		if (!_0024Edb._0024ywe())
		{
			return;
		}
		_0024Edb._0024zwe();
		foreach (CustomizedCharacterInfo item in _1)
		{
			_0024Edb._0024bWe(item);
		}
		_0024UQB();
		m_pvpActorCache.Clear();
	}

	public void _0024Nvd()
	{
		m_pvpActorCache.Clear();
	}

	public void _0024ovd()
	{
		m_pvpActorCache.Clear();
	}

	public void _0024Ovd(int _1, int _1, bool _1, bool _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _))
		{
			_0024MQB(_1, _1, _1, out var _);
		}
	}

	public void _0024pvd(int _1, int _1, bool _1, bool _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _))
		{
			_0024nQB(_1, _1, _1, out var _);
		}
	}

	public void _0024Pvd(int _1, long _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024HPD(_1, _1, out var _2))
		{
			_0024NQB(_1, _1, out _2);
		}
	}

	public void _0024qvd(int _1, CharacterEquipType _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024iPD(_1, _1, out var _))
		{
			_0024oQB(_1, _1);
		}
	}

	public void _0024Qvd(int _1, long _1, int _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024IPD(_1, _1, _1, out var _2))
		{
			_0024PQB(_1, _1, _1, out _2);
		}
	}

	public void _0024rvd(int _1, long _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024jPD(_1, _1, out var _2))
		{
			_0024qQB(_1, _1, out _2);
		}
	}
}
