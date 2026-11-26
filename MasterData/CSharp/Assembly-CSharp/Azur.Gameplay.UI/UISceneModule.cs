using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using UnityEngine;

namespace Azur.Gameplay.UI;

public abstract class UISceneModule : UIEntity, IBevSystem, IUISystem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerate_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UISceneModule _003C_003E4__this;

		public Transform root;

		public bool isSync;

		public string path;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UISceneModule uISceneModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				}
				GameObject gameObject;
				if (!uISceneModule.sceneRoot)
				{
					uISceneModule.loader = uISceneModule.AddComponent<LoadComponent>();
					if (root == null)
					{
						root = LuaUtility.GetRootNode();
					}
					gameObject = null;
					if (isSync)
					{
						gameObject = uISceneModule.loader.Load(path, root);
						goto IL_0188;
					}
					if (UIManager.isAsyncInstantiate)
					{
						awaiter = uISceneModule.loader.LoadInstantiateAsync(path, root, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00ff;
					}
					awaiter = uISceneModule.loader.LoadAsync(path, root, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0180;
				}
				result = true;
				goto end_IL_000e;
				IL_0188:
				bool flag = gameObject;
				if (flag)
				{
					UISceneManager.SetSceneVisible();
					uISceneModule.sceneRoot = gameObject.transform;
					uISceneModule.sceneRoot.localPosition = UIManager.SceneLoadDefaultPosition;
					uISceneModule.cameraRoot = uISceneModule.sceneRoot.transform.FindInChildren("camera", includeHidden: true);
					uISceneModule.modelRoot = uISceneModule.sceneRoot.transform.FindInChildren("point_charactor", includeHidden: true);
					uISceneModule.Created();
				}
				result = flag;
				goto end_IL_000e;
				IL_00ff:
				gameObject = awaiter.GetResult();
				goto IL_0188;
				IL_0180:
				gameObject = awaiter.GetResult();
				goto IL_0188;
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

	public Transform sceneRoot { get; protected set; }

	public Transform modelRoot { get; protected set; }

	public Transform cameraRoot { get; protected set; }

	public LoadComponent loader { get; protected set; }

	public EUIStatus status { get; set; }

	public bool bOpen { get; set; }

	public bool bShow { get; set; }

	[AsyncStateMachine(typeof(_003CGenerate_003Ed__28))]
	public virtual UniTask<bool> Generate(string path, bool isSync = false, Transform root = null, bool isExtraPriority = true)
	{
		_003CGenerate_003Ed__28 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.isSync = isSync;
		stateMachine.root = root;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public abstract void Created();

	public virtual void OnPreOpen()
	{
	}

	public virtual void OnOpen()
	{
	}

	public void OnTopChange()
	{
	}

	public virtual void OnShow()
	{
		if ((bool)sceneRoot)
		{
			UISceneManager.SetSceneVisible();
			sceneRoot.ActiveTrans(isActive: true);
		}
	}

	public virtual void OnHide()
	{
		if ((bool)sceneRoot)
		{
			sceneRoot.ActiveTrans(isActive: false);
			UISceneManager.SetSceneVisible();
		}
	}

	public virtual void OnClose()
	{
		if ((bool)sceneRoot)
		{
			sceneRoot.ActiveTrans(isActive: false);
			UISceneManager.SetSceneVisible();
		}
	}

	public override void Destroy()
	{
		if ((bool)sceneRoot)
		{
			UnityEngine.Object.Destroy(sceneRoot.gameObject);
		}
		base.Destroy();
	}
}
