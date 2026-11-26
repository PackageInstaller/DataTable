namespace Lens.Gameplay.Modules.BigWorld;

public interface IGraphTarget
{
	T GetTarget<T>() where T : class, IGraphTarget;
}
