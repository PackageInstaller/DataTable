namespace Poco;

public class UnityDumper : AbstractDumper
{
	public override AbstractNode getRoot()
	{
		return new RootNode();
	}
}
