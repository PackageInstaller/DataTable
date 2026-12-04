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

public class Live2DManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string name;

		public Live2D live2D;

		public Transform parent;

		public string layerName;

		public int orderLayer;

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
					string live2DPath = PathConstant.GetLive2DPath(name);
					live2D.SetCurrentResourceName(name);
					awaiter = live2D.Load(live2DPath, parent, layerName, orderLayer).GetAwaiter();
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

	public Live2D Create(UniAnimInitParam initParam)
	{
		Live2D live2D = ClassPool.Get<Live2D>();
		live2D.Initialize(initParam);
		Load(live2D.resourceName, live2D, initParam.parent, initParam.layerName, initParam.orderLayer).Forget();
		return live2D;
	}

	public (Live2D, UniTask<bool>) CreateAsync(UniAnimInitParam initParam)
	{
		Live2D live2D = ClassPool.Get<Live2D>();
		live2D.Initialize(initParam);
		UniTask<bool> item = Load(live2D.resourceName, live2D, initParam.parent, initParam.layerName, initParam.orderLayer);
		return (live2D, item);
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__2))]
	private UniTask<bool> Load(string name, Live2D live2D, Transform parent, string layerName, int orderLayer)
	{
		_003CLoad_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.name = name;
		stateMachine.live2D = live2D;
		stateMachine.parent = parent;
		stateMachine.layerName = layerName;
		stateMachine.orderLayer = orderLayer;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Initialize()
	{
		ManagerCenter.Entity.EnableGroup(11);
	}

	public void Dispose()
	{
		ManagerCenter.Entity.DisableGroup(11);
	}
}
