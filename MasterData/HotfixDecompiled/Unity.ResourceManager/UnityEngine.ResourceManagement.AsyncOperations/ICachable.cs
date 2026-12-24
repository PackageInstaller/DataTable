namespace UnityEngine.ResourceManagement.AsyncOperations
{
	internal interface ICachable
	{
		IOperationCacheKey Key { get; set; }
	}
}
