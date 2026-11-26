using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityLogicOperateArgs : ITransmitArgs, IClass
{
	public List<EEntityType> targetEntityTypes { get; set; }

	public EntityLogicOperateType operateType { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		targetEntityTypes?.Clear();
		targetEntityTypes = null;
		operateType = EntityLogicOperateType.None;
	}
}
