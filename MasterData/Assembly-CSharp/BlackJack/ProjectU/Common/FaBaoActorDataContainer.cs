using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorDataContainer : IFaBaoActorDataContainer, ICommonActorFaBaoDataContainer, ICommonActorFaBaoBasicDataContainer, ICommonActorFaBaoForgeDataContainer, ICommonActorFaBaoSoulDataContainer, ICommonActorSkillDataContainer, ICommonActorBattlePowerDataContainer, IFaBaoActorBasicDataContainer, IFaBaoActorForgeDataContainer, IFaBaoActorSoulDataContainer, IFaBaoActorEnchantDataContainer
{
	protected readonly FaBaoInfo m_fabaoInfo;

	protected readonly ConfigDataFaBaoInfo m_confFaBaoInfo;

	private Action<FaBaoInfo> _0024qXA;

	public FaBaoActorDataContainer(FaBaoInfo _1)
	{
		m_fabaoInfo = _1;
		m_confFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(m_fabaoInfo.FaBaoId);
	}

	public void _0024Vrb(Action<FaBaoInfo> _1)
	{
		_0024qXA = (Action<FaBaoInfo>)Delegate.Combine(_0024qXA, _1);
	}

	protected void _0024wrb()
	{
		if (_0024qXA != null)
		{
			_0024qXA(m_fabaoInfo);
		}
	}

	public ConfigDataFaBaoInfo _0024hNC()
	{
		return m_confFaBaoInfo;
	}

	public int _0024HNC()
	{
		return m_fabaoInfo.FaBaoId;
	}

	public bool _0024iNC()
	{
		return m_fabaoInfo.FaBaoUnLock;
	}

	public bool _0024qKd()
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024hNC();
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo();
		faBaoLevelInfo.Level = 1;
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(faBaoLevelInfo.Level);
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = new Dictionary<int, FaBaoForgeSlotInfo>();
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			FaBaoForgeSlotInfo faBaoForgeSlotInfo = FaBaoForgeSlotInfo._0024Xhb(forgeSlotInfo.ID);
			dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
		}
		faBaoLevelInfo.ForgeSlotInfos = dictionary;
		m_fabaoInfo.CurLevel = faBaoLevelInfo;
		m_fabaoInfo.Points = levelInfo.SkillPointByForge;
		Dictionary<int, FaBaoSoulSlotInfo> dictionary2 = new Dictionary<int, FaBaoSoulSlotInfo>();
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in configDataFaBaoInfo.SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024Yhb(soulSlotInfo.ID);
			dictionary2.Add(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
		}
		m_fabaoInfo.SoulSlotInfos = dictionary2;
		Dictionary<int, FaBaoEnchantSlotInfo> dictionary3 = new Dictionary<int, FaBaoEnchantSlotInfo>();
		m_fabaoInfo.EnchantSlotInfos = dictionary3;
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in configDataFaBaoInfo.EnchantSlotInfos)
		{
			FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = new FaBaoEnchantSlotInfo
			{
				SlotId = enchantSlotInfo.ID,
				CharacterId = 0
			};
			dictionary3.Add(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
		}
		_0024wrb();
		return true;
	}

	public bool _0024QKd()
	{
		m_fabaoInfo.FaBaoUnLock = true;
		_0024wrb();
		return true;
	}

	public int _0024rKd()
	{
		return m_fabaoInfo.Points;
	}

	public int _0024RKd(int _1)
	{
		m_fabaoInfo.Points -= _1;
		if (m_fabaoInfo.Points < 0)
		{
			m_fabaoInfo.Points = 0;
		}
		_0024wrb();
		return m_fabaoInfo.Points;
	}

	public int _0024sKd(int _1)
	{
		m_fabaoInfo.Points += _1;
		_0024wrb();
		return m_fabaoInfo.Points;
	}

	public int _0024FnC()
	{
		return 0;
	}

	public void _0024gnC(int _1)
	{
	}

	public FaBaoEnchantSlotInfo _0024SKd(int _1)
	{
		if (m_fabaoInfo.EnchantSlotInfos == null)
		{
			return null;
		}
		if (!m_fabaoInfo.EnchantSlotInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024tKd(int _1, int _1)
	{
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024SKd(_1);
		if (faBaoEnchantSlotInfo == null)
		{
			return false;
		}
		faBaoEnchantSlotInfo.CharacterId = _1;
		_0024wrb();
		return true;
	}

	public int _0024INC()
	{
		return m_fabaoInfo.Level;
	}

	public bool _0024jNC(int _1)
	{
		if (m_fabaoInfo.CurLevel == null)
		{
			return false;
		}
		if (!m_fabaoInfo.CurLevel.ForgeSlotInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.Actived;
	}

	public bool _0024TKd(out int _1)
	{
		_1 = m_fabaoInfo.Level + 1;
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024hNC();
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo
		{
			Level = _1
		};
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(faBaoLevelInfo.Level);
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = new Dictionary<int, FaBaoForgeSlotInfo>();
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			FaBaoForgeSlotInfo faBaoForgeSlotInfo = FaBaoForgeSlotInfo._0024Xhb(forgeSlotInfo.ID);
			dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
		}
		faBaoLevelInfo.ForgeSlotInfos = dictionary;
		m_fabaoInfo.CurLevel = faBaoLevelInfo;
		_0024wrb();
		return true;
	}

	public FaBaoForgeSlotInfo _0024JNC(int _1)
	{
		if (m_fabaoInfo.CurLevel == null)
		{
			return null;
		}
		if (!m_fabaoInfo.CurLevel.ForgeSlotInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024uKd(int _1)
	{
		FaBaoForgeSlotInfo faBaoForgeSlotInfo = _0024JNC(_1);
		if (faBaoForgeSlotInfo == null)
		{
			return false;
		}
		faBaoForgeSlotInfo.Actived = true;
		_0024wrb();
		return true;
	}

	public IEnumerable<int> _0024TnC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public IEnumerable<int> _0024unC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024UnC(int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024vnC(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024VnC(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024wnC(int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024WnC(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024xnC(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public List<int> _0024XnC()
	{
		throw new NotImplementedException();
	}

	public void _0024ynC(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024kNC(int _1, out FaBaoSoulSlotInfo _1, out FaBaoSoulType _1)
	{
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!m_fabaoInfo.SoulSlotInfos.TryGetValue(_1, out _1))
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = m_confFaBaoInfo.GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		_1 = soulSlotInfoById.SlotType;
		return true;
	}

	public bool _0024UKd(int _1)
	{
		if (!_0024kNC(_1, out var _2, out var _3))
		{
			return false;
		}
		if (_2.Unlock)
		{
			return false;
		}
		_2.Unlock = true;
		if (_3 == FaBaoSoulType.FaBaoSoulType_Point)
		{
			_2.PointLevel = 1;
		}
		else
		{
			_ = 2;
		}
		_0024wrb();
		return true;
	}

	public bool _0024vKd(int _1, int _1)
	{
		if (!_0024kNC(_1, out var _2, out var _3))
		{
			return false;
		}
		if (!_2.Unlock || _3 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return false;
		}
		_2.PointLevel = _1;
		_0024wrb();
		return true;
	}

	public bool _0024VKd(int _1, FaBaoLinbaoHandBookInfo _1)
	{
		if (!_0024kNC(_1, out var _2, out var _3))
		{
			return false;
		}
		if (!_2.Unlock || _3 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return false;
		}
		if (_1 != null)
		{
			_2.LinbaoHandBookId = _1.LinbaoHandBookId;
			_2.LinbaoId = _1.LinbaoId;
		}
		else
		{
			_2.LinbaoHandBookId = 0;
			_2.LinbaoId = 0;
		}
		_0024wrb();
		return true;
	}

	public bool _0024wKd(int _1, int _1, int _1)
	{
		if (!_0024kNC(_1, out var _2, out var _3))
		{
			return false;
		}
		if (!_2.Unlock || _3 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return false;
		}
		if (_2.LinbaoHandBookId != _1)
		{
			return false;
		}
		_2.LinbaoId = _1;
		_0024wrb();
		return true;
	}
}
