namespace Animancer
{
	public interface ICloneable<out T>
	{
		T Clone(CloneContext context);
	}
}
