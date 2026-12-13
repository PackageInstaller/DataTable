using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompExpeditionTeamBase : GuildCompBase, IGuildCompExpeditionTeamBase, IGuildCompBase, IGuildExpeditionTeamBase
{
	protected IGuildCompTalentBase m_compTalentBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected GuildCompExpeditionTeamBase(IGuildCompOwner _1, IGuildExpeditionTeamDataContainerBase _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compTalentBase = m_owner._0024mcC();
		m_compMembersBase = m_owner._0024HcC();
		return true;
	}

	public int _0024RbC()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMaxTeam) + m_compTalentBase._0024aBC(GuildTalentTreeEffectType.GuildTalentTreeEffectType_MaxTeam);
	}

	public int _0024sbC()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMaxTeamMember) + m_compTalentBase._0024aBC(GuildTalentTreeEffectType.GuildTalentTreeEffectType_MaxTeamMember);
	}

	public virtual void GmResetExpeditionTeamCD(string _1)
	{
	}
}
