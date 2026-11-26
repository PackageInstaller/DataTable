using Azur.Core.MMap;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class MountControlBehavior : SkillBehaviorBase
{
	private ConfigMountControlBehaviorData m_data;

	private EntityHandle m_entity;

	public override string behaviorName { get; set; } = "MountControlBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigMountControlBehaviorData>();
		m_entity = entity;
	}

	public override void Start()
	{
		base.Start();
		PetData data = m_entity.GetData<PetData>();
		if (data == null)
		{
			return;
		}
		data.skillMountStatus.Clear();
		foreach (WorldMapPlayerMountStatusType item in m_data.mountStatus)
		{
			data.skillMountStatus.Add(item);
		}
	}

	public override void End()
	{
		PetData data = m_entity.GetData<PetData>();
		if (data != null)
		{
			data.skillMountStatus.Clear();
			base.End();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
	}
}
