namespace Azur.Gameplay.UI;

public interface IInitSystem : IUISystem
{
	void Initialize();
}
public interface IInitSystem<in T1> : IUISystem
{
	void Initialize(T1 p1);
}
public interface IInitSystem<in T1, in T2> : IUISystem
{
	void Initialize(T1 p1, T2 p2);
}
