using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TUnit_property
{
	public int id { get; private set; }

	public int baseAttributeId { get; private set; }

	public int behavior { get; private set; }

	public MyFloat confrontDistance { get; private set; }

	public MyFloat avoidnessHeatLevel { get; private set; }

	public MyFloat avoidnessHeatDecayRate { get; private set; }

	public MyFloat flashRate { get; private set; }
}
