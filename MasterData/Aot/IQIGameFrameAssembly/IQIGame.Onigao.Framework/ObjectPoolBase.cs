using System;

namespace IQIGame.Onigao.Framework;

public abstract class ObjectPoolBase
{
	public abstract int Id { get; }

	public abstract ObjPoolTypeGroupKey FullName { get; }

	public abstract Type ObjectType { get; }

	public abstract int TotalCount { get; }

	public abstract float AutoReleaseInterval { get; set; }

	public abstract int SameResCapacity { get; set; }

	public abstract int TotalCapacity { get; set; }

	public abstract float ExpireTime { get; set; }

	public abstract int GetSpecificResCount(string assetName);

	public abstract IPoolObject GetObject(string assetName);

	public abstract void PutBackObject(IPoolObject obj);

	public abstract void Release();

	public abstract void ForceReleaseAll();

	public abstract void OnUpdate(float elapseSeconds, float realElapseSeconds);

	public abstract void Dispose();
}
