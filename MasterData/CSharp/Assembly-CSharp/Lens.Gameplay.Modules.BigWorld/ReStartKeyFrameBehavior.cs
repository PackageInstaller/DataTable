using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public class ReStartKeyFrameBehavior : SkillBehaviorBase
{
	private EntityHandle m_aliveHandle;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_aliveHandle = entity;
	}

	public override void Start()
	{
		base.Start();
		ServiceProxy.Instance.Get<SkillService>().SendSkillEffectDone(m_aliveHandle.GetData<AliveData>().UUID, skillId);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_aliveHandle = null;
	}
}
