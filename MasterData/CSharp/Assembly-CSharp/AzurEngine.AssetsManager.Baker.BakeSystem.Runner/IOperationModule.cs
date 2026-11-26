namespace AzurEngine.AssetsManager.Baker.BakeSystem.Runner;

public interface IOperationModule<T>
{
	void ProcessOne(OperationContext ctx, T item);
}
