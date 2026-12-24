namespace Animancer
{
	public interface IConvertable<out T>
	{
		T Convert();
	}
}
