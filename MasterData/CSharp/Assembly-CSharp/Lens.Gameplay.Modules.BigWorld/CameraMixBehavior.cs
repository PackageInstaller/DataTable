using System;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[Obsolete("废弃的插件")]
public class CameraMixBehavior : SkillBehaviorBase
{
	private EntityHandle m_unit;

	private ConfigCameraMixData m_data;

	private new bool isStart;

	private bool isMute;

	public override string behaviorName { get; set; } = "CameraMixBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_unit = unit;
		m_data = data.ReadAs<ConfigCameraMixData>();
	}

	public override void End()
	{
		base.End();
		isMute = false;
	}

	public override void OnReset()
	{
		base.OnReset();
		isMute = false;
	}
}
