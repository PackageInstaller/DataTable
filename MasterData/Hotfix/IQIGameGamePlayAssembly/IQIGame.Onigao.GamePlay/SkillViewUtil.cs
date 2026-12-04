using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class SkillViewUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetSkillConfigOnMainThread_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ByteBuf> _003C_003Et__builder;

		public string path;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ByteBuf result;
			try
			{
				SwitchToMainThreadAwaitable.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.SwitchToMainThread().GetAwaiter();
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
				awaiter.GetResult();
				ResLoader resLoader = ResLoader.Create();
				ByteBuf byteBuf = new ByteBuf(resLoader.LoadABAsset<TextAsset>(path).bytes);
				resLoader.Put2Pool();
				result = byteBuf;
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

	public static ByteBuf Load(string path)
	{
		return GetSkillConfigOnMainThread(path).AsTask().Result;
	}

	[AsyncStateMachine(typeof(_003CGetSkillConfigOnMainThread_003Ed__1))]
	private static UniTask<ByteBuf> GetSkillConfigOnMainThread(string path)
	{
		_003CGetSkillConfigOnMainThread_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ByteBuf>.Create();
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
