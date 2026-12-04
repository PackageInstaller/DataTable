using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessSkillNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<SkillNotifyReliable>
{
	public override void Execute()
	{
		base.Execute();
	}

	protected override bool ProcessSingleReliableMsg(SkillNotifyReliable msg)
	{
		Entity entity = GetWorld().GetEntity(msg.EntityId);
		if (entity != null && GetWorld().GetEntityActor<IEntityActor>(entity) is IAISkillCaster iAISkillCaster)
		{
			foreach (FAISKillNotifyData skillData in msg.SkillDatas)
			{
				if (skillData.State == EAISKillNotifyState.Release)
				{
					iAISkillCaster.ReleaseSkill(new FAISkillReleaseData
					{
						SkillHash = skillData.SkillHash
					});
				}
				else if (skillData.State == EAISKillNotifyState.Interrupted)
				{
					iAISkillCaster.StopSkillByHash(skillData.SkillHash);
				}
			}
		}
		return true;
	}
}
