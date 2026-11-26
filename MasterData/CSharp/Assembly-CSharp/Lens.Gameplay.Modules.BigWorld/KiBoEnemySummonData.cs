using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoEnemySummonData : ITransmitArgs, IClass
{
	public EntityHandle kiBoEntity;

	public int petCfgId;

	public Action<EntityHandle> onKiBoShowEnd;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		kiBoEntity = null;
		petCfgId = 0;
		onKiBoShowEnd = null;
	}
}
