using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorDataContainer : IFaBaoActorDataContainer, ICommonActorFaBaoDataContainer, ICommonActorFaBaoBasicDataContainer, ICommonActorFaBaoForgeDataContainer, ICommonActorFaBaoSoulDataContainer, ICommonActorSkillDataContainer, ICommonActorBattlePowerDataContainer, IFaBaoActorBasicDataContainer, IFaBaoActorForgeDataContainer, IFaBaoActorSoulDataContainer, IFaBaoActorEnchantDataContainer
{
	protected readonly FaBaoInfo m_fabaoInfo;

	protected readonly ConfigDataFaBaoInfo m_confFaBaoInfo;

	private Action<FaBaoInfo> _0024Eab;

	public FaBaoActorDataContainer(FaBaoInfo p1)
	{
		m_fabaoInfo = p1;
		m_confFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(m_fabaoInfo.FaBaoId);
	}

	public void _0024gsb(Action<FaBaoInfo> p1)
	{
		_0024Eab = (Action<FaBaoInfo>)Delegate.Combine(_0024Eab, p1);
	}

	protected void _0024Gsb()
	{
		if (_0024Eab != null)
		{
			_0024Eab(m_fabaoInfo);
		}
	}

	public ConfigDataFaBaoInfo _0024CtC()
	{
		return m_confFaBaoInfo;
	}

	public int _0024dtC()
	{
		return m_fabaoInfo.FaBaoId;
	}

	public bool _0024DtC()
	{
		return m_fabaoInfo.FaBaoUnLock;
	}

	public bool _0024vqd()
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024CtC();
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo();
		faBaoLevelInfo.Level = 1;
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(faBaoLevelInfo.Level);
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = new Dictionary<int, FaBaoForgeSlotInfo>();
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			FaBaoForgeSlotInfo faBaoForgeSlotInfo = FaBaoForgeSlotInfo._0024gib(forgeSlotInfo.ID);
			dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
		}
		faBaoLevelInfo.ForgeSlotInfos = dictionary;
		m_fabaoInfo.CurLevel = faBaoLevelInfo;
		m_fabaoInfo.Points = levelInfo.SkillPointByForge;
		Dictionary<int, FaBaoSoulSlotInfo> dictionary2 = new Dictionary<int, FaBaoSoulSlotInfo>();
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in configDataFaBaoInfo.SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024hib(soulSlotInfo.ID);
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
		_0024Gsb();
		return true;
	}

	public bool _0024Vqd()
	{
		m_fabaoInfo.FaBaoUnLock = true;
		_0024Gsb();
		return true;
	}

	public int _0024wqd()
	{
		return m_fabaoInfo.Points;
	}

	public int _0024Wqd(int p1)
	{
		m_fabaoInfo.Points -= p1;
		if (m_fabaoInfo.Points < 0)
		{
			m_fabaoInfo.Points = 0;
		}
		_0024Gsb();
		return m_fabaoInfo.Points;
	}

	public int _0024xqd(int p1)
	{
		m_fabaoInfo.Points += p1;
		_0024Gsb();
		return m_fabaoInfo.Points;
	}

	public int _0024bSC()
	{
		return 0;
	}

	public void _0024BSC(int p1)
	{
	}

	public FaBaoEnchantSlotInfo _0024Xqd(int p1)
	{
		if (m_fabaoInfo.EnchantSlotInfos == null)
		{
			return null;
		}
		if (!m_fabaoInfo.EnchantSlotInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024yqd(int p1, int p2)
	{
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024Xqd(p1);
		if (faBaoEnchantSlotInfo == null)
		{
			return false;
		}
		faBaoEnchantSlotInfo.CharacterId = p2;
		_0024Gsb();
		return true;
	}

	public int _0024etC()
	{
		return m_fabaoInfo.Level;
	}

	public bool _0024EtC(int p1)
	{
		if (m_fabaoInfo.CurLevel == null)
		{
			return false;
		}
		if (!m_fabaoInfo.CurLevel.ForgeSlotInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.Actived;
	}

	public bool _0024Yqd(out int p1)
	{
		p1 = m_fabaoInfo.Level + 1;
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024CtC();
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo
		{
			Level = p1
		};
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(faBaoLevelInfo.Level);
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = new Dictionary<int, FaBaoForgeSlotInfo>();
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			FaBaoForgeSlotInfo faBaoForgeSlotInfo = FaBaoForgeSlotInfo._0024gib(forgeSlotInfo.ID);
			dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
		}
		faBaoLevelInfo.ForgeSlotInfos = dictionary;
		m_fabaoInfo.CurLevel = faBaoLevelInfo;
		_0024Gsb();
		return true;
	}

	public FaBaoForgeSlotInfo _0024ftC(int p1)
	{
		if (m_fabaoInfo.CurLevel == null)
		{
			return null;
		}
		if (!m_fabaoInfo.CurLevel.ForgeSlotInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024zqd(int p1)
	{
		FaBaoForgeSlotInfo faBaoForgeSlotInfo = _0024ftC(p1);
		if (faBaoForgeSlotInfo == null)
		{
			return false;
		}
		faBaoForgeSlotInfo.Actived = true;
		_0024Gsb();
		return true;
	}

	public IEnumerable<int> _0024pSC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public IEnumerable<int> _0024PSC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024qSC(int p1)
	{
		throw new NotImplementedException();
	}

	public void _0024QSC(int p1)
	{
		throw new NotImplementedException();
	}

	public bool _0024rSC(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public void _0024RSC(int p1)
	{
		throw new NotImplementedException();
	}

	public void _0024sSC(int p1)
	{
		throw new NotImplementedException();
	}

	public bool _0024SSC(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public List<int> _0024tSC()
	{
		throw new NotImplementedException();
	}

	public void _0024TSC(int p1)
	{
		throw new NotImplementedException();
	}

	public bool _0024FtC(int p1, out FaBaoSoulSlotInfo p2, out FaBaoSoulType p3)
	{
		p3 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!m_fabaoInfo.SoulSlotInfos.TryGetValue(p1, out p2))
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = m_confFaBaoInfo.GetSoulSlotInfoById(p1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		p3 = soulSlotInfoById.SlotType;
		return true;
	}

	public bool _0024Zqd(int p1)
	{
		if (!_0024FtC(p1, out var p2, out var p3))
		{
			return false;
		}
		if (p2.Unlock)
		{
			return false;
		}
		p2.Unlock = true;
		if (p3 == FaBaoSoulType.FaBaoSoulType_Point)
		{
			p2.PointLevel = 1;
		}
		else
		{
			_ = 2;
		}
		_0024Gsb();
		return true;
	}

	public bool _0024aQd(int p1, int p2)
	{
		if (!_0024FtC(p1, out var p3, out var p4))
		{
			return false;
		}
		if (!p3.Unlock || p4 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return false;
		}
		p3.PointLevel = p2;
		_0024Gsb();
		return true;
	}

	public bool _0024AQd(int p1, FaBaoLinbaoHandBookInfo p2)
	{
		if (!_0024FtC(p1, out var p3, out var p4))
		{
			return false;
		}
		if (!p3.Unlock || p4 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return false;
		}
		if (p2 != null)
		{
			p3.LinbaoHandBookId = p2.LinbaoHandBookId;
			p3.LinbaoId = p2.LinbaoId;
		}
		else
		{
			p3.LinbaoHandBookId = 0;
			p3.LinbaoId = 0;
		}
		_0024Gsb();
		return true;
	}

	public bool _0024bQd(int p1, int p2, int p3)
	{
		if (!_0024FtC(p1, out var p4, out var p5))
		{
			return false;
		}
		if (!p4.Unlock || p5 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return false;
		}
		if (p4.LinbaoHandBookId != p2)
		{
			return false;
		}
		p4.LinbaoId = p3;
		_0024Gsb();
		return true;
	}
}
