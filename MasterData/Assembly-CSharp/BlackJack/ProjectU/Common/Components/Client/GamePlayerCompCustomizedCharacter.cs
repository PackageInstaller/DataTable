using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCustomizedCharacter : GamePlayerCompCustomizedCharacterBase, IGamePlayerCompCustomizedCharacter, IGamePlayerCompCustomizedCharacterBase, IGamePlayerComp, IGamePlayerCustomizedCharacterBase, IGamePlayerCustomizedCharacterBattleBase, IGamePlayerCustomizedCharacter
{
	private ICustomizedCharacterDataContainer _0024cDb;

	public GamePlayerCompCustomizedCharacter(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024cDb = _0024NrB()._0024iRd() as ICustomizedCharacterDataContainer;
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public bool _0024nwd(int p1, out int p2, out int p3, out int p4)
	{
		p2 = 0;
		p3 = 0;
		p4 = 0;
		CustomizedCharacterInfo customizedCharacterInfo = _0024cDb._0024QXe(p1);
		if (customizedCharacterInfo == null)
		{
			return false;
		}
		p2 = customizedCharacterInfo._0024whb();
		long[] soulStoneInstanceIds = customizedCharacterInfo.SoulStoneInstanceIds;
		for (int i = 0; i < soulStoneInstanceIds.Length; i++)
		{
			if (soulStoneInstanceIds[i] > 0)
			{
				p3++;
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in customizedCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value > 0)
			{
				p4++;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (p2 < configDataConfigableConstInt || p3 < customizedCharacterInfo.SoulStoneInstanceIds.Length || p4 < customizedCharacterInfo.EquipInfos.Count)
		{
			return true;
		}
		return false;
	}

	public int _0024Nwd(long p1)
	{
		return _0024FRB(p1);
	}

	public int _0024owd(long p1)
	{
		return _0024eRB(p1);
	}

	public void _0024Owd(bool p1, List<CustomizedCharacterInfo> p2)
	{
		if (!_0024cDb._0024nXe() & p1)
		{
			_0024cDb._0024NXe();
			foreach (CustomizedCharacterInfo item in p2)
			{
				_0024cDb._0024qXe(item);
			}
			_0024dRB();
		}
		m_pvpActorCache.Clear();
	}

	public void _0024pwd(List<CustomizedCharacterInfo> p1)
	{
		if (!_0024cDb._0024nXe())
		{
			return;
		}
		_0024cDb._0024oXe();
		foreach (CustomizedCharacterInfo item in p1)
		{
			_0024cDb._0024qXe(item);
		}
		_0024dRB();
		m_pvpActorCache.Clear();
	}

	public void _0024Pwd()
	{
		m_pvpActorCache.Clear();
	}

	public void _0024qwd()
	{
		m_pvpActorCache.Clear();
	}

	public void _0024Qwd(int p1, int p2, bool p3, bool p4)
	{
		if (m_pvpActorCache.TryGetValue(p1, out var _))
		{
			_0024vrB(p1, p2, p3, out var _);
		}
	}

	public void _0024rwd(int p1, int p2, bool p3, bool p4)
	{
		if (m_pvpActorCache.TryGetValue(p1, out var _))
		{
			_0024VrB(p1, p2, p3, out var _);
		}
	}

	public void _0024Rwd(int p1, long p2)
	{
		if (m_pvpActorCache.TryGetValue(p1, out var _) && _0024JQD(p1, p2, out var p3))
		{
			_0024wrB(p1, p2, out p3);
		}
	}

	public void _0024swd(int p1, CharacterEquipType p2)
	{
		if (m_pvpActorCache.TryGetValue(p1, out var _) && _0024kQD(p1, p2, out var _))
		{
			_0024WrB(p1, p2);
		}
	}

	public void _0024Swd(int p1, long p2, int p3)
	{
		if (m_pvpActorCache.TryGetValue(p1, out var _) && _0024KQD(p1, p2, p3, out var p4))
		{
			_0024yrB(p1, p2, p3, out p4);
		}
	}

	public void _0024twd(int p1, long p2)
	{
		if (m_pvpActorCache.TryGetValue(p1, out var _) && _0024lQD(p1, p2, out var p3))
		{
			_0024YrB(p1, p2, out p3);
		}
	}
}
