namespace Lens.Framework.Utility;

public interface IEntityHandle
{
	T GetAliveEntity<T>() where T : class, IAliveEntity;
}
