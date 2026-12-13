using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorDataContainer : IFaBaoActorDataContainer, ICommonActorFaBaoDataContainer, ICommonActorFaBaoBasicDataContainer, ICommonActorFaBaoForgeDataContainer, ICommonActorFaBaoSoulDataContainer, ICommonActorSkillDataContainer, ICommonActorBattlePowerDataContainer, IFaBaoActorBasicDataContainer, IFaBaoActorForgeDataContainer, IFaBaoActorSoulDataContainer, IFaBaoActorEnchantDataContainer
{
	protected readonly FaBaoInfo m_fabaoInfo;

	protected readonly ConfigDataFaBaoInfo m_confFaBaoInfo;

	private Action<FaBaoInfo> _0024hZA;

	public FaBaoActorDataContainer(FaBaoInfo _1)
	{
		m_fabaoInfo = _1;
		m_confFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(m_fabaoInfo.FaBaoId);
	}

	public void _0024Yrb(Action<FaBaoInfo> _1)
	{
		_0024hZA = (Action<FaBaoInfo>)Delegate.Combine(_0024hZA, _1);
	}

	protected void _0024zrb()
	{
		if (_0024hZA != null)
		{
			_0024hZA(m_fabaoInfo);
		}
	}

	public ConfigDataFaBaoInfo _0024esC()
	{
		return m_confFaBaoInfo;
	}

	public int _0024EsC()
	{
		return m_fabaoInfo.FaBaoId;
	}

	public bool _0024fsC()
	{
		return m_fabaoInfo.FaBaoUnLock;
	}

	public bool _0024tpd()
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024esC();
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo();
		faBaoLevelInfo.Level = 1;
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(faBaoLevelInfo.Level);
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = new Dictionary<int, FaBaoForgeSlotInfo>();
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			FaBaoForgeSlotInfo faBaoForgeSlotInfo = FaBaoForgeSlotInfo._0024aHb(forgeSlotInfo.ID);
			dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
		}
		faBaoLevelInfo.ForgeSlotInfos = dictionary;
		m_fabaoInfo.CurLevel = faBaoLevelInfo;
		m_fabaoInfo.Points = levelInfo.SkillPointByForge;
		Dictionary<int, FaBaoSoulSlotInfo> dictionary2 = new Dictionary<int, FaBaoSoulSlotInfo>();
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in configDataFaBaoInfo.SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024bHb(soulSlotInfo.ID);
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
		_0024zrb();
		return true;
	}

	public bool _0024Tpd()
	{
		m_fabaoInfo.FaBaoUnLock = true;
		_0024zrb();
		return true;
	}

	public int _0024upd()
	{
		return m_fabaoInfo.Points;
	}

	public int _0024Upd(int _1)
	{
		m_fabaoInfo.Points -= _1;
		if (m_fabaoInfo.Points < 0)
		{
			m_fabaoInfo.Points = 0;
		}
		_0024zrb();
		return m_fabaoInfo.Points;
	}

	public int _0024vpd(int _1)
	{
		m_fabaoInfo.Points += _1;
		_0024zrb();
		return m_fabaoInfo.Points;
	}

	public int _0024CRC()
	{
		return 0;
	}

	public void _0024dRC(int _1)
	{
	}

	public FaBaoEnchantSlotInfo _0024Vpd(int _1)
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

	public bool _0024wpd(int _1, int _1)
	{
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024Vpd(_1);
		if (faBaoEnchantSlotInfo == null)
		{
			return false;
		}
		faBaoEnchantSlotInfo.CharacterId = _1;
		_0024zrb();
		return true;
	}

	public int _0024FsC()
	{
		return m_fabaoInfo.Level;
	}

	public bool _0024gsC(int _1)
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

	public bool _0024Wpd(out int _1)
	{
		_1 = m_fabaoInfo.Level + 1;
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024esC();
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo
		{
			Level = _1
		};
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(faBaoLevelInfo.Level);
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = new Dictionary<int, FaBaoForgeSlotInfo>();
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			FaBaoForgeSlotInfo faBaoForgeSlotInfo = FaBaoForgeSlotInfo._0024aHb(forgeSlotInfo.ID);
			dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
		}
		faBaoLevelInfo.ForgeSlotInfos = dictionary;
		m_fabaoInfo.CurLevel = faBaoLevelInfo;
		_0024zrb();
		return true;
	}

	public FaBaoForgeSlotInfo _0024GsC(int _1)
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

	public bool _0024xpd(int _1)
	{
		FaBaoForgeSlotInfo faBaoForgeSlotInfo = _0024GsC(_1);
		if (faBaoForgeSlotInfo == null)
		{
			return false;
		}
		faBaoForgeSlotInfo.Actived = true;
		_0024zrb();
		return true;
	}

	public IEnumerable<int> _0024QRC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public IEnumerable<int> _0024rRC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024RRC(int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024sRC(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024SRC(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024tRC(int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024TRC(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024uRC(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public List<int> _0024URC()
	{
		throw new NotImplementedException();
	}

	public void _0024vRC(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024hsC(int _1, out FaBaoSoulSlotInfo _1, out FaBaoSoulType _1)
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

	public bool _0024Xpd(int _1)
	{
		if (!_0024hsC(_1, out var _2, out var _3))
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
		_0024zrb();
		return true;
	}

	public bool _0024ypd(int _1, int _1)
	{
		if (!_0024hsC(_1, out var _2, out var _3))
		{
			return false;
		}
		if (!_2.Unlock || _3 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return false;
		}
		_2.PointLevel = _1;
		_0024zrb();
		return true;
	}

	public bool _0024Ypd(int _1, FaBaoLinbaoHandBookInfo _1)
	{
		if (!_0024hsC(_1, out var _2, out var _3))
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
		_0024zrb();
		return true;
	}

	public bool _0024zpd(int _1, int _1, int _1)
	{
		if (!_0024hsC(_1, out var _2, out var _3))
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
		_0024zrb();
		return true;
	}
}
