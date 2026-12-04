using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBigBGAssetController
{
	private ResLoader resLoader;

	private GameObject bgGo;

	private bool _disposed;

	private int _loadSeq;

	public int cid { get; private set; }

	public async UniTask ReLoad(int cid, string path, Transform parent)
	{
		if (_disposed || cid == 0)
		{
			return;
		}
		int seq = ++_loadSeq;
		if (this.cid == cid)
		{
			return;
		}
		ResLoader loader = ResLoader.Create();
		GameObject newGo = null;
		try
		{
			GameObject gameObject = await loader.LoadABAssetAwait<GameObject>(path);
			if (seq != _loadSeq)
			{
				loader.Put2Pool();
				return;
			}
			if (gameObject == null)
			{
				loader.Put2Pool();
				return;
			}
			newGo = UnityEngine.Object.Instantiate(gameObject);
			newGo.transform.localPosition = Vector3.zero;
			if (parent != null)
			{
				newGo.transform.SetParent(parent, worldPositionStays: false);
			}
			if (bgGo != null)
			{
				UnityEngine.Object.Destroy(bgGo);
			}
			if (resLoader != null)
			{
				resLoader.Put2Pool();
				resLoader = null;
			}
			this.cid = cid;
			bgGo = newGo;
			resLoader = loader;
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			if (newGo != null)
			{
				UnityEngine.Object.Destroy(newGo);
			}
			loader.Put2Pool();
		}
	}

	public void Dispose()
	{
		_disposed = true;
		if (bgGo != null)
		{
			UnityEngine.Object.Destroy(bgGo);
			bgGo = null;
		}
		if (this.resLoader != null)
		{
			ResLoader resLoader = this.resLoader;
			this.resLoader = null;
			resLoader.Put2Pool();
		}
		cid = 0;
		_loadSeq = 0;
	}
}
