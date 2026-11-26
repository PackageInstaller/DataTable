using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityHandle : IEntityHandle
{
	public Entity entity { get; internal set; }

	T IEntityHandle.GetAliveEntity<T>()
	{
		if (IsValid())
		{
			return entity as T;
		}
		return null;
	}

	public bool IsValid()
	{
		if (entity != null)
		{
			return entity.IsValid();
		}
		return false;
	}

	public T GetEntity<T>() where T : Entity
	{
		if (IsValid())
		{
			return entity as T;
		}
		return null;
	}

	public T GetData<T>() where T : BaseData
	{
		if (IsValid())
		{
			return entity.data as T;
		}
		return null;
	}

	internal void Dispose()
	{
		if (entity != null)
		{
			entity = null;
		}
	}
}
