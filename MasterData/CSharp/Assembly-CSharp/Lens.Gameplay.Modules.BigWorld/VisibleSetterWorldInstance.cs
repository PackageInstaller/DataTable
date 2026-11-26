using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class VisibleSetterWorldInstance
{
	public virtual void Init()
	{
	}

	public virtual void Dispose()
	{
	}

	public abstract void OnAdd(EEntityHideSource reason, IVisibleSetterData data);

	public abstract void OnRemove(EEntityHideSource reason, IVisibleSetterData data);

	public abstract bool CanShow(int worldInstanceId);

	public abstract void GetHideReasons(int worldInstanceId, ref List<EEntityHideSource> reasons);

	public abstract void GetRelatedWorldInstance(IVisibleSetterData data, ref List<int> result);
}
