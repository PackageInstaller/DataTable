using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public sealed class AnimatorTimelineAudioGroupRuntimeContextSet
{
	private readonly AnimatorTimelineEntityAudioGroupRuntimeContext m_entityContext = new AnimatorTimelineEntityAudioGroupRuntimeContext();

	private readonly object m_membershipToken = new object();

	private IList<AnimatorTimelineAudioGroupInfo> m_configGroups;

	private int m_configId;

	public void Initialize(IList<AnimatorTimelineAudioGroupInfo> entityGroups, IList<AnimatorTimelineAudioGroupInfo> configGroups, int configId)
	{
		Reset();
		m_entityContext.Initialize(entityGroups);
		m_configGroups = configGroups;
		m_configId = configId;
	}

	public void Reset()
	{
		AnimatorTimelineSharedAudioGroupRuntimeRegistry.RemoveMemberFromAll(m_membershipToken);
		m_entityContext.Reset();
		m_configGroups = null;
		m_configId = 0;
	}

	public AnimatorTimelineAudioGroupInfo GetGroupById(AnimatorTimelineAudioGroupScope scope, string groupId)
	{
		return scope switch
		{
			AnimatorTimelineAudioGroupScope.Entity => m_entityContext.GetGroupById(groupId), 
			AnimatorTimelineAudioGroupScope.Config => AnimatorTimelineAudioGroupInfoUtility.GetGroupById(m_configGroups, groupId), 
			_ => BattleConfigManager.AnimatorTimelineAudioGroupConfig?.GetGroupById(groupId), 
		};
	}

	public bool TryPassGroupCD(AnimatorTimelineAudioGroupScope scope, string groupId)
	{
		AnimatorTimelineAudioGroupInfo groupById = GetGroupById(scope, groupId);
		if (groupById == null)
		{
			return true;
		}
		if (scope == AnimatorTimelineAudioGroupScope.Entity)
		{
			return m_entityContext.TryPassGroupCD(groupById);
		}
		return AnimatorTimelineSharedAudioGroupRuntimeRegistry.TryPassGroupCD(GetSharedKey(scope, groupById.id), groupById.groupCD);
	}

	public bool TryPassEnterCD(AnimatorTimelineAudioGroupScope scope, AnimatorTimelineAudioGroupInfo group)
	{
		if (scope == AnimatorTimelineAudioGroupScope.Entity)
		{
			return m_entityContext.TryPassEnterCD(group);
		}
		return AnimatorTimelineSharedAudioGroupRuntimeRegistry.TryPassEnterCD(GetSharedKey(scope, group.id), group.enterCD);
	}

	public bool TryPassExitCD(AnimatorTimelineAudioGroupScope scope, AnimatorTimelineAudioGroupInfo group)
	{
		if (scope == AnimatorTimelineAudioGroupScope.Entity)
		{
			return m_entityContext.TryPassExitCD(group);
		}
		return AnimatorTimelineSharedAudioGroupRuntimeRegistry.TryPassExitCD(GetSharedKey(scope, group.id), group.exitCD);
	}

	public bool IncrementGroupCount(AnimatorTimelineCountGroupScope scope, string groupId)
	{
		if (scope == AnimatorTimelineCountGroupScope.Entity)
		{
			return m_entityContext.IncrementGroupCount(groupId);
		}
		if (GetGroupById(AnimatorTimelineAudioGroupScope.Config, groupId) == null)
		{
			return false;
		}
		AnimatorTimelineSharedAudioGroupRuntimeRegistry.IncrementGroupCount(GetSharedKey(AnimatorTimelineAudioGroupScope.Config, groupId));
		return true;
	}

	public bool TryGetGroupCount(AnimatorTimelineAudioGroupScope scope, string groupId, out int count)
	{
		count = 0;
		switch (scope)
		{
		case AnimatorTimelineAudioGroupScope.Entity:
			return m_entityContext.TryGetGroupCount(groupId, out count);
		case AnimatorTimelineAudioGroupScope.Config:
			if (GetGroupById(scope, groupId) != null)
			{
				count = AnimatorTimelineSharedAudioGroupRuntimeRegistry.GetGroupCount(GetSharedKey(scope, groupId));
				return true;
			}
			goto default;
		default:
			return false;
		}
	}

	public void EnterGroup(EntityHandle entity, AnimatorTimelineAudioGroupScope scope, string groupId)
	{
		if (GetGroupById(scope, groupId) == null)
		{
			return;
		}
		if (scope == AnimatorTimelineAudioGroupScope.Entity)
		{
			m_entityContext.ResetGroupCount(groupId);
			AnimatorTimelineAudioGroupUtility.TryPlayEnter(entity, scope, groupId, this);
			return;
		}
		AnimatorTimelineSharedAudioGroupKey sharedKey = GetSharedKey(scope, groupId);
		if (AnimatorTimelineSharedAudioGroupRuntimeRegistry.AddMember(sharedKey, m_membershipToken))
		{
			if (scope == AnimatorTimelineAudioGroupScope.Config)
			{
				AnimatorTimelineSharedAudioGroupRuntimeRegistry.ResetGroupCount(sharedKey);
			}
			AnimatorTimelineAudioGroupUtility.TryPlayEnter(entity, scope, groupId, this);
		}
	}

	public void LeaveGroup(EntityHandle entity, AnimatorTimelineAudioGroupScope scope, string groupId)
	{
		if (string.IsNullOrEmpty(groupId))
		{
			return;
		}
		if (scope == AnimatorTimelineAudioGroupScope.Entity)
		{
			AnimatorTimelineAudioGroupUtility.TryPlayExit(entity, scope, groupId, this);
			m_entityContext.ResetGroupCount(groupId);
			return;
		}
		AnimatorTimelineSharedAudioGroupKey sharedKey = GetSharedKey(scope, groupId);
		if (AnimatorTimelineSharedAudioGroupRuntimeRegistry.RemoveMember(sharedKey, m_membershipToken))
		{
			AnimatorTimelineAudioGroupUtility.TryPlayExit(entity, scope, groupId, this);
			if (scope == AnimatorTimelineAudioGroupScope.Config)
			{
				AnimatorTimelineSharedAudioGroupRuntimeRegistry.ResetGroupCount(sharedKey);
			}
		}
	}

	private AnimatorTimelineSharedAudioGroupKey GetSharedKey(AnimatorTimelineAudioGroupScope scope, string groupId)
	{
		return new AnimatorTimelineSharedAudioGroupKey(scope, m_configId, groupId);
	}
}
