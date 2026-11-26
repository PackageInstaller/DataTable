namespace Lens.Framework.UI;

internal static class ListBinderHelperLinked
{
	public static void Register(IListBinderHelper node, IListBinderHelper newNode)
	{
		while (node.next != null)
		{
			node = node.next;
		}
		node.next = newNode;
	}

	public static void DestroyList(IListBinderHelper node)
	{
		do
		{
			IListBinderHelper next = node.next;
			node.next = null;
			node.OnDestroy();
			node = next;
		}
		while (node != null);
	}
}
