using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AITemplateSingletonComponent : BaseComponent
{
	private MonsterInstance? m_InstanceInfo;

	public MonsterInstance GetInstanceInfo(World world)
	{
		if (m_InstanceInfo == null)
		{
			IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
			m_InstanceInfo = service.GetTables().TbMonsterInstance.Get(0);
		}
		return m_InstanceInfo;
	}

	public override void OnReset()
	{
		m_InstanceInfo = null;
	}
}
