using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class SkillActionBase : ISkillAction
{
	public World OwnerWorld;

	public void Execute(uint entityId, uint senderID, uint casterId, SkillActionConfig skillActionConfig, FSkillActionExecuteParam executeParam)
	{
		OnExecute(entityId, senderID, casterId, skillActionConfig, executeParam);
	}

	protected virtual void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig skillActionConfig, FSkillActionExecuteParam executeParam)
	{
	}

	protected uint DecideTarget(List<int> p, uint entityId, uint senderId, uint casterId)
	{
		int type = ((p.Count > 0) ? p[0] : 0);
		return DecideTarget(type, entityId, senderId, casterId);
	}

	protected uint DecideTarget(int type, uint entityId, uint senderId, uint casterId)
	{
		return type switch
		{
			0 => entityId, 
			1 => senderId, 
			2 => casterId, 
			3 => GetAbilityTargetEntityId(entityId), 
			_ => entityId, 
		};
	}

	private uint GetAbilityTargetEntityId(uint entityId)
	{
		Entity entity = OwnerWorld.GetEntity(entityId);
		return ((entity == null) ? ((uint?)null) : entity.GetComponent<PlayerAimViewComponent>()?.AbilityTargetEntityId).GetValueOrDefault();
	}

	public virtual SkillActionContextBase AllocSkillActionContextBase()
	{
		return null;
	}
}
