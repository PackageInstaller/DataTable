using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompTalentBase : GuildCompBase, IGuildCompTalentBase, IGuildCompBase, IGuildTalentBase
{
	protected IGuildTalentDataContainerBase m_dcBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected GuildCompTalentBase(IGuildCompOwner _1, IGuildTalentDataContainerBase _1)
		: base(_1)
	{
		m_dcBase = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024lXc();
		m_compMembersBase = m_owner._0024LXc();
		return true;
	}

	public GuildTalentStatusInfo _0024Axc(int _1)
	{
		return m_dcBase._0024yYc(_1);
	}

	public bool _0024bxc(string _1, int _1, bool _1, out int _1)
	{
		if (!_0024EG(_1))
		{
			_1 = 6184;
			return false;
		}
		if (_0024fG(_1))
		{
			_1 = 6183;
			return false;
		}
		GuildMemberInfo guildMemberInfo = _0024GG(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		int num = 0;
		ConfigableConstId configableConstId;
		if (_1)
		{
			configableConstId = ConfigableConstId.ConfigableConstId_GuildTalentDonateItemWeekTimes;
			num = guildMemberInfo.WeekDonationItem;
		}
		else
		{
			configableConstId = ConfigableConstId.ConfigableConstId_GuildTalentDonateCurrencyWeekTimes;
			num = guildMemberInfo.WeekDonationCrystal;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (num >= configDataConfigableConstInt)
		{
			_1 = 6181;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024Bxc()
	{
		return m_dcBase._0024zYc();
	}

	public bool _0024cxc(string _1, int _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = _0024GG(_1);
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6185;
			return false;
		}
		if (!_0024EG(_1))
		{
			_1 = 6184;
			return false;
		}
		if (_0024fG(_1))
		{
			_1 = 6183;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Cxc(string _1, out int _1)
	{
		if (_0024Bxc() == 0)
		{
			_1 = 6186;
			return false;
		}
		GuildMemberInfo guildMemberInfo = _0024GG(_1);
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6185;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024dxc(int _1)
	{
		m_dcBase._0024ZYc(_1);
	}

	public void _0024Dxc()
	{
		m_dcBase._0024ZYc(0);
	}

	public int _0024exc(GuildTalentTreeEffectType _1)
	{
		List<ConfigDataGuildTalentTree> guildTalentsFromEffectId = ConfigDataLoader.Instance.GetGuildTalentsFromEffectId(_1);
		if (guildTalentsFromEffectId == null || guildTalentsFromEffectId.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (ConfigDataGuildTalentTree item in guildTalentsFromEffectId)
		{
			int num2 = _0024FG(item.ID);
			if (0 < num2 && num2 <= item.EffectValue.Count)
			{
				num += item.EffectValue.get_Item(num2 - 1);
			}
		}
		return num;
	}

	public List<int> _0024Exc()
	{
		GuildTalentTreeEffectType guildTalentTreeEffectType = GuildTalentTreeEffectType.GuildTalentTreeEffectType_BuffEffect;
		List<ConfigDataGuildTalentTree> guildTalentsFromEffectId = ConfigDataLoader.Instance.GetGuildTalentsFromEffectId(guildTalentTreeEffectType);
		if (guildTalentsFromEffectId == null || guildTalentsFromEffectId.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (ConfigDataGuildTalentTree item in guildTalentsFromEffectId)
		{
			int num = _0024FG(item.ID);
			if (0 < num && num <= item.EffectValue.Count)
			{
				list.Add(item.EffectValue.get_Item(num - 1));
			}
		}
		return list;
	}

	protected void _0024eG(int _1, int _1, int _1)
	{
		m_dcBase._0024YYc(_1, _1, _1);
	}

	protected bool _0024EG(int _1)
	{
		ConfigDataGuildTalentTree configDataGuildTalentTree = ConfigDataLoader.Instance.GetConfigDataGuildTalentTree(_1);
		if (configDataGuildTalentTree == null)
		{
			return false;
		}
		foreach (Prerequest prerequest in configDataGuildTalentTree.Prerequests)
		{
			if (_0024Axc(prerequest.TalentID).m_level < prerequest.Level)
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024fG(int _1)
	{
		ConfigDataGuildTalentTree configDataGuildTalentTree = ConfigDataLoader.Instance.GetConfigDataGuildTalentTree(_1);
		if (configDataGuildTalentTree == null)
		{
			return false;
		}
		return configDataGuildTalentTree.LevelExp.Count <= _0024FG(_1);
	}

	protected int _0024FG(int _1)
	{
		return _0024Axc(_1)?.m_level ?? 0;
	}

	protected void _0024gG()
	{
		foreach (KeyValuePair<int, ConfigDataGuildTalentTree> item in ConfigDataLoader.Instance.GetAllConfigDataGuildTalentTree())
		{
			if (_0024Axc(item.Key) == null)
			{
				m_dcBase._0024azc(item.Key);
			}
		}
	}

	protected GuildMemberInfo _0024GG(string _1)
	{
		return m_compMembersBase._0024Jxc(_1);
	}
}
