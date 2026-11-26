using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Lens.Gameplay.UI;

public class SevenDayUIScene : UISceneModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerate_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SevenDayUIScene _003C_003E4__this;

		public string path;

		public bool isSync;

		public Transform root;

		private int _003CloadVersion_003E5__2;

		private string _003CmodelPath_003E5__3;

		private UniTask<bool> _003CloadSceneTask_003E5__4;

		private bool _003CloadSceneResult_003E5__5;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SevenDayUIScene sevenDayUIScene = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask.Awaiter awaiter2;
				UniTask<bool>.Awaiter awaiter;
				bool result;
				switch (num)
				{
				default:
					_003CloadVersion_003E5__2 = sevenDayUIScene.m_loadVersion;
					_003CmodelPath_003E5__3 = TDUnitTable.GetModelPath(sevenDayUIScene.m_unitId, 1);
					_003CloadSceneTask_003E5__4 = sevenDayUIScene.Generate(path, isSync, root, true);
					awaiter2 = sevenDayUIScene.loader.Preload(_003CmodelPath_003E5__3, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_00cd;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012b:
					result = awaiter.GetResult();
					_003CloadSceneResult_003E5__5 = result;
					if (sevenDayUIScene.IsLoadValid(_003CloadVersion_003E5__2) && _003CloadSceneResult_003E5__5)
					{
						awaiter = sevenDayUIScene.LoadCharacter(_003CmodelPath_003E5__3, _003CloadVersion_003E5__2).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					}
					if (sevenDayUIScene.IsLoadValid(_003CloadVersion_003E5__2))
					{
						sevenDayUIScene.CompleteCharacterLoad(success: false);
					}
					result2 = false;
					goto end_IL_000e;
					IL_00cd:
					awaiter2.GetResult();
					awaiter = _003CloadSceneTask_003E5__4.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_012b;
				}
				bool result3 = awaiter.GetResult();
				if (!sevenDayUIScene.IsLoadValid(_003CloadVersion_003E5__2))
				{
					result2 = false;
				}
				else
				{
					bool num2 = _003CloadSceneResult_003E5__5 & result3;
					if (num2)
					{
						UISceneManager.SetSceneVisible();
						sevenDayUIScene.sceneRoot.ActiveTrans(isActive: true);
						sevenDayUIScene.cameraRoot.name = "uiSceneCamera";
						int? num3 = (CameraManager.mainCamera.gameObject.GetComponentInChildren<CinemachineBrain>().ActiveVirtualCamera as CinemachineVirtualCamera)?.Priority;
						sevenDayUIScene.cameraRoot.GetComponentInChildren<CinemachineVirtualCamera>().Priority = ((num3 > 0) ? (num3.Value + 10) : 200);
						sevenDayUIScene.cameraRoot.ActiveTrans(isActive: true);
					}
					result2 = num2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmodelPath_003E5__3 = null;
				_003CloadSceneTask_003E5__4 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmodelPath_003E5__3 = null;
			_003CloadSceneTask_003E5__4 = default;
			_003C_003Et__builder.SetResult(result2);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerate_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SevenDayUIScene _003C_003E4__this;

		public Transform root;

		public bool isSync;

		public string path;

		private int _003CloadVersion_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SevenDayUIScene sevenDayUIScene = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0184;
				}
				_003CloadVersion_003E5__2 = sevenDayUIScene.m_loadVersion;
				GameObject gameObject;
				if (!sevenDayUIScene.sceneRoot)
				{
					LoadComponent loadComponent = (sevenDayUIScene.loader = sevenDayUIScene.AddComponent<LoadComponent>());
					if (root == null)
					{
						root = LuaUtility.GetRootNode();
					}
					gameObject = null;
					if (isSync)
					{
						gameObject = sevenDayUIScene.loader.Load(path, root);
						goto IL_018d;
					}
					if (UIManager.isAsyncInstantiate)
					{
						awaiter = loadComponent.LoadInstantiateAsync(path, root, defaulActive: false, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0107;
					}
					awaiter = loadComponent.LoadAsync(path, root, defaulActive: false, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0184;
				}
				result = true;
				goto end_IL_000e;
				IL_018d:
				if (!sevenDayUIScene.IsLoadValid(_003CloadVersion_003E5__2))
				{
					if ((bool)gameObject)
					{
						UnityEngine.Object.Destroy(gameObject);
					}
					result = false;
				}
				else
				{
					bool flag = gameObject;
					if (flag)
					{
						sevenDayUIScene.sceneRoot = gameObject.transform;
						sevenDayUIScene.sceneRoot.transform.localPosition = UIManager.SceneLoadDefaultPosition;
						sevenDayUIScene.cameraRoot = sevenDayUIScene.sceneRoot.transform.FindInChildren("camera", includeHidden: true);
						sevenDayUIScene.modelRoot = sevenDayUIScene.sceneRoot.transform.FindInChildren("point_charactor", includeHidden: true);
						sevenDayUIScene.SetSceneWeather();
					}
					result = flag;
				}
				goto end_IL_000e;
				IL_0107:
				gameObject = awaiter.GetResult();
				goto IL_018d;
				IL_0184:
				gameObject = awaiter.GetResult();
				goto IL_018d;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCharacter_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SevenDayUIScene _003C_003E4__this;

		public int loadVersion;

		public string modelPath;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SevenDayUIScene sevenDayUIScene = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				if (sevenDayUIScene.IsLoadValid(loadVersion))
				{
					awaiter = sevenDayUIScene.loader.LoadAsync(modelPath, sevenDayUIScene.modelRoot, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_009d;
				}
				result = false;
				goto end_IL_000e;
				IL_009d:
				GameObject result2 = awaiter.GetResult();
				if (!sevenDayUIScene.IsLoadValid(loadVersion))
				{
					if ((bool)result2)
					{
						UnityEngine.Object.Destroy(result2);
					}
					result = false;
				}
				else
				{
					sevenDayUIScene.charaGo = result2;
					if ((bool)sevenDayUIScene.charaGo)
					{
						sevenDayUIScene.charaGo.AddComponent<UISceneModelTool>().SetCharacterBounds();
						sevenDayUIScene.charaGo.transform.localPosition = new Vector3(0f, 0f, 0f);
						sevenDayUIScene.charaGo.transform.localRotation = Quaternion.identity;
						BiologyAvatar componentInChildren = sevenDayUIScene.charaGo.GetComponentInChildren<BiologyAvatar>();
						componentInChildren.isSync = true;
						componentInChildren.Init();
						sevenDayUIScene.m_cacheEntity = UIManager.luaMiddleware.CreatePreviewNpcEntity(sevenDayUIScene.m_unitId, sevenDayUIScene.charaGo, null, EUIEntityEntranceType.SevenDaySign);
						if (sevenDayUIScene.m_cacheEntity == null)
						{
							sevenDayUIScene.CompleteCharacterLoad(success: false);
							result = false;
						}
						else
						{
							sevenDayUIScene.m_cacheEntity.Get<LuaFunction>("play")?.Action(sevenDayUIScene.m_cacheEntity, "Sign_Idle");
							sevenDayUIScene.CompleteCharacterLoad(success: true);
							result = true;
						}
					}
					else
					{
						sevenDayUIScene.CompleteCharacterLoad(success: false);
						result = false;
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

	private int m_charactorId = -1;

	private int m_unitId;

	public GameObject charaGo;

	public LuaTable m_cacheEntity;

	private int m_loadVersion;

	private string m_pendingAnimationName;

	private Action<bool> m_pendingAnimationCompleteCallback;

	private bool m_isCharacterLoadCompleted;

	public int CharactorId => m_charactorId;

	public int UnitId => m_unitId;

	public override void Created()
	{
	}

	public void SetData(int charactorId)
	{
		m_charactorId = charactorId;
		m_unitId = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(charactorId).unitId;
		m_pendingAnimationName = null;
		m_pendingAnimationCompleteCallback = null;
		m_isCharacterLoadCompleted = false;
	}

	public void PlayCharacterAnimationWithComplete(string animationName, Action<bool> callback)
	{
		if (m_cacheEntity != null)
		{
			PlayCharacterAnimationInternal(animationName, callback);
			return;
		}
		if (m_isCharacterLoadCompleted)
		{
			callback?.Invoke(obj: false);
			return;
		}
		m_pendingAnimationName = animationName;
		m_pendingAnimationCompleteCallback = callback;
	}

	[AsyncStateMachine(typeof(_003CGenerate_003Ed__15))]
	public UniTask<bool> Generate(string path, bool isSync = false, Transform root = null)
	{
		_003CGenerate_003Ed__15 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.isSync = isSync;
		stateMachine.root = root;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGenerate_003Ed__16))]
	public override UniTask<bool> Generate(string path, bool isSync = false, Transform root = null, bool isHighPriority = true)
	{
		_003CGenerate_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.isSync = isSync;
		stateMachine.root = root;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void SetSceneWeather()
	{
		RealWeatherController componentInChildren = sceneRoot.GetComponentInChildren<RealWeatherController>();
		float num = GameTime.GetVirMinute() / 60f;
		float time = ((!(6f <= num) || !(num < 18f)) ? 2400f : 600f);
		componentInChildren?.SetTime(time, 0f);
	}

	[AsyncStateMachine(typeof(_003CLoadCharacter_003Ed__18))]
	private UniTask<bool> LoadCharacter(string modelPath, int loadVersion)
	{
		_003CLoadCharacter_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.modelPath = modelPath;
		stateMachine.loadVersion = loadVersion;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void PlayCharacterAnimationInternal(string animationName, Action<bool> callback)
	{
		if (m_cacheEntity == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		LuaFunction luaFunction = m_cacheEntity.Get<LuaFunction>("playWithComplete");
		if (luaFunction == null)
		{
			callback?.Invoke(obj: false);
		}
		else
		{
			luaFunction.Action(m_cacheEntity, animationName, callback);
		}
	}

	private void CompleteCharacterLoad(bool success)
	{
		m_isCharacterLoadCompleted = true;
		if (m_pendingAnimationCompleteCallback != null)
		{
			string pendingAnimationName = m_pendingAnimationName;
			Action<bool> pendingAnimationCompleteCallback = m_pendingAnimationCompleteCallback;
			m_pendingAnimationName = null;
			m_pendingAnimationCompleteCallback = null;
			if (success)
			{
				PlayCharacterAnimationInternal(pendingAnimationName, pendingAnimationCompleteCallback);
			}
			else
			{
				pendingAnimationCompleteCallback(obj: false);
			}
		}
	}

	private bool IsLoadValid(int loadVersion)
	{
		return loadVersion == m_loadVersion;
	}

	public override void Destroy()
	{
		m_loadVersion++;
		m_pendingAnimationName = null;
		m_pendingAnimationCompleteCallback = null;
		m_isCharacterLoadCompleted = true;
		loader?.Release();
		if ((bool)charaGo)
		{
			UnityEngine.Object.Destroy(charaGo);
			charaGo = null;
		}
		m_cacheEntity?.Get<LuaFunction>("onDestroy")?.Action(m_cacheEntity);
		m_cacheEntity = null;
		base.Destroy();
	}
}
