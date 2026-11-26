namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

public interface IMigratable
{
}
public interface IMigratable<T> : IMigratable
{
	void Migrate(T model);
}
