using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldNodeSetter : VisibleSetter
{
	private Dictionary<string, HashSet<EEntityHideSource>> m_ReasonDict = new Dictionary<string, HashSet<EEntityHideSource>>();

	public override void OnAdd(EEntityHideSource reason, IVisibleSetterData data)
	{
		throw new NotImplementedException();
	}

	public override void OnRemove(EEntityHideSource reason, IVisibleSetterData data)
	{
		throw new NotImplementedException();
	}

	public override bool CanShow(EntityHandle entity)
	{
		throw new NotImplementedException();
	}

	public override void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		throw new NotImplementedException();
	}

	public override void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result)
	{
		throw new NotImplementedException();
	}
}
