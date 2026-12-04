namespace CustomGamePlay;

public interface INavigationAnimProxy : IAnimProxy
{
	bool TraverseSpecialPath(AISpecialNavigationComponent specialPathNotifyData);

	bool InterruptTraversingSpecialPath(AISpecialNavigationComponent specialPathNotifyData);
}
