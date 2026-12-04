using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMapPublicPool : Singleton<UIMapPublicPool>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBackground_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UIMapBackground> _003C_003Et__builder;

		public UIMapPublicPool _003C_003E4__this;

		public string path;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIMapPublicPool uIMapPublicPool = _003C_003E4__this;
			UIMapBackground result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				if (!(uIMapPublicPool._bgPath == path))
				{
					if (uIMapPublicPool._background != null)
					{
						UnityEngine.Object.Destroy(uIMapPublicPool._background.gameObject);
						uIMapPublicPool._background = null;
						uIMapPublicPool._bgPath = null;
					}
					ResLoader bgLoader = uIMapPublicPool._bgLoader;
					uIMapPublicPool._bgLoader = null;
					bgLoader?.Put2Pool();
					uIMapPublicPool._bgLoader = ResLoader.Create();
					awaiter = uIMapPublicPool._bgLoader.LoadABAssetAwait<GameObject>(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00e7;
				}
				result = uIMapPublicPool._background;
				goto end_IL_000e;
				IL_00e7:
				GameObject result2 = awaiter.GetResult();
				if (uIMapPublicPool._bgLoader == null)
				{
					result = null;
				}
				else
				{
					GameObject gameObject = result2.Instantiate();
					UIMapBackground component = gameObject.GetComponent<UIMapBackground>();
					if (component == null)
					{
						LogGame.LogError("地图UI缺少UIMapBackground组件");
						result = null;
					}
					else
					{
						uIMapPublicPool._bgPath = path;
						uIMapPublicPool._background = component;
						gameObject.SetActive(value: false);
						uIMapPublicPool._background.transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
						RectTransform obj = uIMapPublicPool._background.transform as RectTransform;
						obj.pivot = Vector2.zero;
						obj.anchorMin = Vector2.zero;
						obj.anchorMax = Vector2.zero;
						result = uIMapPublicPool._background;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GameObject _entityIconPrefab;

	private ResLoader _bgLoader;

	private UIMapBackground _background;

	private string _bgPath;

	private FogLoader _fogLoader = new FogLoader();

	private UIItemPool<UIN_MapEntityIcon> _entityIconPool;

	public UIItemPool<UIN_MapEntityIcon> entityIconPool
	{
		get
		{
			if (_entityIconPool == null)
			{
				_entityIconPool = new UIItemPool<UIN_MapEntityIcon>(_entityIconPrefab, null, hidePrefab: false);
			}
			return _entityIconPool;
		}
	}

	public ResLoader entityIconResLoader { get; private set; }

	private UIMapPublicPool()
	{
	}

	private async UniTask LoadPermanentRes()
	{
		if (!(_entityIconPrefab != null))
		{
			_entityIconPrefab = await entityIconResLoader.LoadABAssetAwait<GameObject>("Res/03_Prefabs/UI/Map/EntityIcon.prefab");
		}
	}

	private void ReleaseAll()
	{
		_entityIconPool?.DestroyAll();
		_bgPath = null;
		if (_background != null)
		{
			UnityEngine.Object.Destroy(_background.gameObject);
			_background = null;
		}
		if (_bgLoader != null)
		{
			ResLoader bgLoader = _bgLoader;
			_bgLoader = null;
			bgLoader.Put2Pool();
		}
		_fogLoader.Clear();
	}

	public async UniTask OnGameAreaChange()
	{
		ReleaseAll();
		if (entityIconResLoader == null)
		{
			entityIconResLoader = ResLoader.Create();
		}
		await LoadPermanentRes();
	}

	public void OnQuitGame()
	{
		ReleaseAll();
		_entityIconPool?.Dispose();
		_entityIconPool = null;
		if (_entityIconPrefab != null)
		{
			_entityIconPrefab = null;
		}
		entityIconResLoader?.Put2Pool();
		entityIconResLoader = null;
	}

	[AsyncStateMachine(typeof(_003CLoadBackground_003Ed__17))]
	public UniTask<UIMapBackground> LoadBackground(string path)
	{
		_003CLoadBackground_003Ed__17 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UIMapBackground>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public UniTask<GameObject> LoadFog(int sceneCid, string path)
	{
		return _fogLoader.LoadFog(sceneCid, path);
	}
}
