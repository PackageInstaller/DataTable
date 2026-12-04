using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class TAnyVal<T> : TAny, IReusableClassWithFree, IReusableClass
{
	public T value { get; set; }

	public uint MaxStore => 10u;

	public TAnyVal(T v)
	{
		value = v;
	}

	public TAnyVal()
	{
	}

	public virtual void Serialize(SOutputStream _buf)
	{
	}

	public virtual void DeSerialize(SInputStream _buf)
	{
	}

	public virtual void Free()
	{
		ClassPool.Put(this);
	}

	public void OnReset()
	{
		value = default;
	}
}
