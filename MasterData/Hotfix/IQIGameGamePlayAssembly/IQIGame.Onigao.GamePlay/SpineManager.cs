using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SpineManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string name;

		public Spine spine;

		public Transform parent;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					string spinePrefabPath = PathConstant.GetSpinePrefabPath(name);
					spine.SetCurrentResourceName(name);
					awaiter = spine.Load(spinePrefabPath, parent, string.Empty, 0).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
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

	public void Initialize()
	{
		ManagerCenter.Entity.EnableGroup(15);
	}

	public Spine Create(UniAnimInitParam initParam)
	{
		Spine spine = ClassPool.Get<Spine>();
		spine.Initialize(initParam);
		Load(initParam.resourceName, spine, initParam.parent).Forget();
		return spine;
	}

	public (Spine, UniTask<bool>) CreateAsync(UniAnimInitParam initParam)
	{
		Spine spine = ClassPool.Get<Spine>();
		spine.Initialize(initParam);
		UniTask<bool> item = Load(initParam.resourceName, spine, initParam.parent);
		return (spine, item);
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__3))]
	private UniTask<bool> Load(string name, Spine spine, Transform parent)
	{
		_003CLoad_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.name = name;
		stateMachine.spine = spine;
		stateMachine.parent = parent;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
		ManagerCenter.Entity.DisableGroup(15);
	}
}
