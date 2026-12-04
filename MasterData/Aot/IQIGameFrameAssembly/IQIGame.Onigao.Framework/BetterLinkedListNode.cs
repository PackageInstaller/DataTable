namespace IQIGame.Onigao.Framework;

public class BetterLinkedListNode<T> : IReusableClass
{
	public T value;

	public BetterLinkedListNode<T> prev;

	public BetterLinkedListNode<T> next;

	public uint MaxStore => 5u;

	public void OnReset()
	{
		value = default;
		prev = null;
		next = null;
	}
}
