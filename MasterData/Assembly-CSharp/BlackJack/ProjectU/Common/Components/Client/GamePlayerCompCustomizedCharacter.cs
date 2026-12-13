using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCustomizedCharacter : GamePlayerCompCustomizedCharacterBase, IGamePlayerCompCustomizedCharacter, IGamePlayerCompCustomizedCharacterBase, IGamePlayerComp, IGamePlayerCustomizedCharacterBase, IGamePlayerCustomizedCharacterBattleBase, IGamePlayerCustomizedCharacter
{
	private ICustomizedCharacterDataContainer _0024jbb;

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
		_0024jbb = _0024kPB()._0024dmd() as ICustomizedCharacterDataContainer;
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public bool _0024hQd(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		CustomizedCharacterInfo customizedCharacterInfo = _0024jbb._0024Hqe(_1);
		if (customizedCharacterInfo == null)
		{
			return false;
		}
		_1 = customizedCharacterInfo._0024NGb();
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

	public int _0024HQd(long _1)
	{
		return _0024cqB(_1);
	}

	public int _0024iQd(long _1)
	{
		return _0024AqB(_1);
	}

	public void _0024IQd(bool _1, List<CustomizedCharacterInfo> _1)
	{
		if (!_0024jbb._0024eqe() & _1)
		{
			_0024jbb._0024Eqe();
			foreach (CustomizedCharacterInfo item in _1)
			{
				_0024jbb._0024hqe(item);
			}
			_0024ZPB();
		}
		m_pvpActorCache.Clear();
	}

	public void _0024jQd(List<CustomizedCharacterInfo> _1)
	{
		if (!_0024jbb._0024eqe())
		{
			return;
		}
		_0024jbb._0024fqe();
		foreach (CustomizedCharacterInfo item in _1)
		{
			_0024jbb._0024hqe(item);
		}
		_0024ZPB();
		m_pvpActorCache.Clear();
	}

	public void _0024JQd()
	{
		m_pvpActorCache.Clear();
	}

	public void _0024kQd()
	{
		m_pvpActorCache.Clear();
	}

	public void _0024KQd(int _1, int _1, bool _1, bool _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _))
		{
			_0024RPB(_1, _1, _1, out var _);
		}
	}

	public void _0024lQd(int _1, int _1, bool _1, bool _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _))
		{
			_0024sPB(_1, _1, _1, out var _);
		}
	}

	public void _0024LQd(int _1, long _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024RkD(_1, _1, out var _2))
		{
			_0024SPB(_1, _1, out _2);
		}
	}

	public void _0024mQd(int _1, CharacterEquipType _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024skD(_1, _1, out var _))
		{
			_0024tPB(_1, _1);
		}
	}

	public void _0024MQd(int _1, long _1, int _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024SkD(_1, _1, _1, out var _2))
		{
			_0024UPB(_1, _1, _1, out _2);
		}
	}

	public void _0024nQd(int _1, long _1)
	{
		if (m_pvpActorCache.TryGetValue(_1, out var _) && _0024tkD(_1, _1, out var _2))
		{
			_0024vPB(_1, _1, out _2);
		}
	}
}
