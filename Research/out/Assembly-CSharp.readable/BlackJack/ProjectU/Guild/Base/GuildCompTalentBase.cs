using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompTalentBase : GuildCompBase, IGuildCompTalentBase, IGuildCompBase, IGuildTalentBase
{
	protected IGuildTalentDataContainerBase m_dcBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected GuildCompTalentBase(IGuildCompOwner p1, IGuildTalentDataContainerBase p2)
		: base(p1)
	{
		m_dcBase = p2;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024cdC();
		m_compMembersBase = m_owner._0024CdC();
		return true;
	}

	public GuildTalentStatusInfo _0024RcC(int p1)
	{
		return m_dcBase._0024peC(p1);
	}

	public bool _0024scC(string p1, int p2, bool p3, out int p4)
	{
		if (!_0024fG(p2))
		{
			p4 = 6184;
			return false;
		}
		if (_0024FG(p2))
		{
			p4 = 6183;
			return false;
		}
		GuildMemberInfo guildMemberInfo = _0024hG(p1);
		if (guildMemberInfo == null)
		{
			p4 = 6105;
			return false;
		}
		int num = 0;
		ConfigableConstId p5;
		if (p3)
		{
			p5 = ConfigableConstId.ConfigableConstId_GuildTalentDonateItemWeekTimes;
			num = guildMemberInfo.WeekDonationItem;
		}
		else
		{
			p5 = ConfigableConstId.ConfigableConstId_GuildTalentDonateCurrencyWeekTimes;
			num = guildMemberInfo.WeekDonationCrystal;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p5);
		if (num >= configDataConfigableConstInt)
		{
			p4 = 6181;
			return false;
		}
		p4 = 0;
		return true;
	}

	public int _0024ScC()
	{
		return m_dcBase._0024qeC();
	}

	public bool _0024tcC(string p1, int p2, out int p3)
	{
		GuildMemberInfo guildMemberInfo = _0024hG(p1);
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6185;
			return false;
		}
		if (!_0024fG(p2))
		{
			p3 = 6184;
			return false;
		}
		if (_0024FG(p2))
		{
			p3 = 6183;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024TcC(string p1, out int p2)
	{
		if (_0024ScC() == 0)
		{
			p2 = 6186;
			return false;
		}
		GuildMemberInfo guildMemberInfo = _0024hG(p1);
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p2 = 6185;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024ucC(int p1)
	{
		m_dcBase._0024QeC(p1);
	}

	public void _0024UcC()
	{
		m_dcBase._0024QeC(0);
	}

	public int _0024vcC(GuildTalentTreeEffectType p1)
	{
		List<ConfigDataGuildTalentTree> guildTalentsFromEffectId = ConfigDataLoader.Instance.GetGuildTalentsFromEffectId(p1);
		if (guildTalentsFromEffectId == null || guildTalentsFromEffectId.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (ConfigDataGuildTalentTree item in guildTalentsFromEffectId)
		{
			int num2 = _0024gG(item.ID);
			if (0 < num2 && num2 <= item.EffectValue.Count)
			{
				num += item.EffectValue.get_Item(num2 - 1);
			}
		}
		return num;
	}

	public List<int> _0024VcC()
	{
		GuildTalentTreeEffectType p = GuildTalentTreeEffectType.GuildTalentTreeEffectType_BuffEffect;
		List<ConfigDataGuildTalentTree> guildTalentsFromEffectId = ConfigDataLoader.Instance.GetGuildTalentsFromEffectId(p);
		if (guildTalentsFromEffectId == null || guildTalentsFromEffectId.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (ConfigDataGuildTalentTree item in guildTalentsFromEffectId)
		{
			int num = _0024gG(item.ID);
			if (0 < num && num <= item.EffectValue.Count)
			{
				list.Add(item.EffectValue.get_Item(num - 1));
			}
		}
		return list;
	}

	protected void _0024EG(int p1, int p2, int p3)
	{
		m_dcBase._0024PeC(p1, p2, p3);
	}

	protected bool _0024fG(int p1)
	{
		ConfigDataGuildTalentTree configDataGuildTalentTree = ConfigDataLoader.Instance.GetConfigDataGuildTalentTree(p1);
		if (configDataGuildTalentTree == null)
		{
			return false;
		}
		foreach (Prerequest prerequest in configDataGuildTalentTree.Prerequests)
		{
			if (_0024RcC(prerequest.TalentID).m_level < prerequest.Level)
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024FG(int p1)
	{
		ConfigDataGuildTalentTree configDataGuildTalentTree = ConfigDataLoader.Instance.GetConfigDataGuildTalentTree(p1);
		if (configDataGuildTalentTree == null)
		{
			return false;
		}
		return configDataGuildTalentTree.LevelExp.Count <= _0024gG(p1);
	}

	protected int _0024gG(int p1)
	{
		return _0024RcC(p1)?.m_level ?? 0;
	}

	protected void _0024GG()
	{
		foreach (KeyValuePair<int, ConfigDataGuildTalentTree> item in ConfigDataLoader.Instance.GetAllConfigDataGuildTalentTree())
		{
			if (_0024RcC(item.Key) == null)
			{
				m_dcBase._0024reC(item.Key);
			}
		}
	}

	protected GuildMemberInfo _0024hG(string p1)
	{
		return m_compMembersBase._0024ACC(p1);
	}
}
