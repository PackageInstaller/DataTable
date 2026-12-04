using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class EntityDriverFootPrintPool : IReusableClass
{
	public string prefabPath;

	private Queue<EntityDriverFootPrint> _pool = new Queue<EntityDriverFootPrint>();

	private ResLoader _resLoader;

	public uint MaxStore => 2u;

	public EntityDriverFootPrint Obtain()
	{
		EntityDriverFootPrint entityDriverFootPrint = null;
		if (_pool.Count > 0)
		{
			entityDriverFootPrint = _pool.Dequeue();
			entityDriverFootPrint.OnGetFromPool();
		}
		else
		{
			if (_resLoader == null)
			{
				_resLoader = ResLoader.Create();
			}
			entityDriverFootPrint = ClassPool<EntityDriverFootPrint>.Get();
			entityDriverFootPrint.Init(this, _resLoader);
		}
		return entityDriverFootPrint;
	}

	public void Put(EntityDriverFootPrint fp)
	{
		fp.OnBack2Pool();
		_pool.Enqueue(fp);
	}

	public void OnReset()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		prefabPath = null;
		Enumerator<EntityDriverFootPrint> enumerator = _pool.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ClassPool.Put(enumerator.Current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		_pool.Clear();
		if (_resLoader != null)
		{
			ResLoader resLoader = _resLoader;
			_resLoader = null;
			resLoader.Put2Pool();
		}
	}
}
