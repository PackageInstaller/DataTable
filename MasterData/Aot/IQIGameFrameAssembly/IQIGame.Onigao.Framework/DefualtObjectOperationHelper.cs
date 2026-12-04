namespace IQIGame.Onigao.Framework;

public class DefualtObjectOperationHelper<T> : IPoolObjectOperationHelper<T> where T : class, IPoolObject, new()
{
	public virtual T Create(string assetName)
	{
		T val = ClassPool.Get<T>();
		val.OnInit(assetName);
		return val;
	}

	public virtual void DestroyObject(T obj)
	{
		ClassPool.Put(obj);
	}

	public virtual void Dispose()
	{
	}
}
