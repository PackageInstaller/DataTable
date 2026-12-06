public abstract class ContainerBase
{
	public abstract string Key { get; }

	public abstract void RefreshModel(object items);
}
