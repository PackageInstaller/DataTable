namespace Lens.Gameplay.Managers;

public interface ISetterLink<T>
{
	void Execute<TVal>(T target, int propId, TVal val);
}
public interface ISetterLink<T, TArg>
{
	void Execute<TVal>(T target, TArg propId, TVal val);
}
