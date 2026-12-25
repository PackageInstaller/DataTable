using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompExpeditionTeamBase : GuildCompBase, IGuildCompExpeditionTeamBase, IGuildCompBase, IGuildExpeditionTeamBase
{
	protected IGuildCompTalentBase m_compTalentBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected GuildCompExpeditionTeamBase(IGuildCompOwner p1, IGuildExpeditionTeamDataContainerBase p2)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compTalentBase = m_owner._0024hdC();
		m_compMembersBase = m_owner._0024CdC();
		return true;
	}

	public int _0024McC()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMaxTeam) + m_compTalentBase._0024vcC(GuildTalentTreeEffectType.GuildTalentTreeEffectType_MaxTeam);
	}

	public int _0024ncC()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMaxTeamMember) + m_compTalentBase._0024vcC(GuildTalentTreeEffectType.GuildTalentTreeEffectType_MaxTeamMember);
	}

	public virtual void GmResetExpeditionTeamCD(string p1)
	{
	}
}
