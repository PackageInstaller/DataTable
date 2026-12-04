using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityDriverFootPrint : IReusableClass
{
	[ClassPoolCheckIgnore]
	private MaterialPropertyBlock _matPropBlock = new MaterialPropertyBlock();

	private GameObject _printGo;

	private Renderer _mainRenderer;

	private EntityDriverFootPrintPool _pool;

	private ResLoader _resLoader;

	public uint MaxStore => 200u;

	public void OnReset()
	{
		Object.Destroy(_printGo);
		_printGo = null;
		_mainRenderer = null;
		_resLoader = null;
		_pool = null;
		_matPropBlock.Clear();
	}

	public void OnBack2Pool()
	{
		if (_printGo != null)
		{
			_printGo.SetActive(value: false);
			_printGo.transform.parent = ManagerCenter.Entity.transform;
		}
	}

	public void OnGetFromPool()
	{
		_printGo?.SetActive(value: true);
	}

	public void Init(EntityDriverFootPrintPool pool, ResLoader resLoader)
	{
		_pool = pool;
		_resLoader = resLoader;
	}

	public async UniTask Print(string prefabPath, bool isLeft, Vector3 pos, Quaternion rotation)
	{
		if (_printGo == null)
		{
			_printGo = (await _resLoader.LoadABAssetAwait<GameObject>(prefabPath)).Instantiate();
			_mainRenderer = _printGo.GetComponent<Renderer>();
			_printGo.transform.parent = ManagerCenter.Entity.transform;
		}
		SetLeftRight(isLeft);
		_printGo.transform.position = pos;
		_printGo.transform.rotation = rotation;
	}

	private void SetLeftRight(bool isLeft)
	{
		_mainRenderer.GetPropertyBlock(_matPropBlock);
		Vector4 value = (isLeft ? new Vector4(1f, 1f, 0f, 0f) : new Vector4(-1f, 1f, 1f, 0f));
		_matPropBlock.SetVector("_MainTex_ST", value);
		_mainRenderer.SetPropertyBlock(_matPropBlock, 0);
	}

	public void Put2Pool()
	{
		_pool.Put(this);
	}
}
