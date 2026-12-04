using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class CameraCurveFactory
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetConfig_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CameraCurveConfig> _003C_003Et__builder;

		public string path;

		private UniTask<CameraCurveConfig>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CameraCurveConfig result2;
			try
			{
				UniTask<CameraCurveConfig>.Awaiter awaiter;
				if (num != 0)
				{
					if (_resLoader == null)
					{
						_resLoader = ResLoader.Create();
					}
					awaiter = _resLoader.LoadABAssetAwait<CameraCurveConfig>(path).GetAwaiter();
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
				CameraCurveConfig result = awaiter.GetResult();
				result2 = ((_resLoader != null) ? result : null);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private static ResLoader _resLoader;

	[AsyncStateMachine(typeof(_003CGetConfig_003Ed__1))]
	public static UniTask<CameraCurveConfig> GetConfig(string path)
	{
		_003CGetConfig_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<CameraCurveConfig>.Create();
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void Clear()
	{
		if (_resLoader != null)
		{
			ResLoader resLoader = _resLoader;
			_resLoader = null;
			resLoader.Put2Pool();
		}
	}
}
