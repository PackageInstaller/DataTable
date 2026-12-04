namespace IQIGame.Onigao.Framework;

public interface IPoolObjectOperationHelper<T> where T : IPoolObject
{
	T Create(string assetName);

	void DestroyObject(T obj);

	void Dispose();
}
