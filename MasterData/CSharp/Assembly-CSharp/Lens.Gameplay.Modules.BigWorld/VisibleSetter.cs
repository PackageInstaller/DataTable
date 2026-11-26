using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class VisibleSetter
{
	public virtual void Init()
	{
	}

	public virtual void Dispose()
	{
	}

	public abstract void OnAdd(EEntityHideSource reason, IVisibleSetterData data);

	public abstract void OnRemove(EEntityHideSource reason, IVisibleSetterData data);

	public virtual bool IsForceShow(EntityHandle entity)
	{
		return false;
	}

	public abstract bool CanShow(EntityHandle entity);

	public abstract void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons);

	public abstract void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result);
}
