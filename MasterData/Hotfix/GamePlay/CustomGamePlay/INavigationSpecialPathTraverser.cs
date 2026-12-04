namespace CustomGamePlay;

public interface INavigationSpecialPathTraverser : INavigationPathTraverser
{
	bool Traverse(INavigationSpecialPath linkPath);

	bool EndTraverse(INavigationSpecialPath linkPath);

	bool IsTraversingLink();

	INavigationSpecialPath GetTraversingSpecialPath();
}
