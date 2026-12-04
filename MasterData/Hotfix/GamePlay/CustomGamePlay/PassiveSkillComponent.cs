using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PassiveSkillComponent : BaseComponent
{
	public PassiveSkillCompData PassiveSkillComp;

	public void Initialize()
	{
		PassiveSkillComp = CommonObjectPool.Instance().GetOneObject<PassiveSkillCompData>();
	}

	public override void OnReset()
	{
		if (PassiveSkillComp != null)
		{
			PassiveSkillComp.OnSkillAdd = null;
			PassiveSkillComp.OnSkillTrigger = null;
			PassiveSkillComp.OnSkillRemove = null;
			CommonObjectPool.Instance().RecycleToPool(ref PassiveSkillComp);
		}
	}
}
