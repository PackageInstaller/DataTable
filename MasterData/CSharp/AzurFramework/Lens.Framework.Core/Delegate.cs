namespace Lens.Framework.Core;

public class Delegate
{
	public delegate void EventHandler();

	public delegate void EventHandler<T>(T data);

	public delegate void DataHandler<T>(T data);

	public delegate void DataHandler<T, K>(T a, K b);

	public delegate void DataHandler<T, K, J>(T a, K b, J c);

	public delegate void DataHandler<T, K, J, L>(T a, K b, J c, L d);
}
