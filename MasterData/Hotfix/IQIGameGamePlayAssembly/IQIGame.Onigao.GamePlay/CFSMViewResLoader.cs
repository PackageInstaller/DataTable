using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class CFSMViewResLoader : ICFSMResLoader, IReusableClass
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadOnMainThread_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public CFSMViewResLoader _003C_003E4__this;

		public string path;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CFSMViewResLoader cFSMViewResLoader = _003C_003E4__this;
			byte[] result;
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
				if (cFSMViewResLoader.resLoader != null)
				{
					ResLoader resLoader = cFSMViewResLoader.resLoader;
					cFSMViewResLoader.resLoader = null;
					resLoader.Put2Pool();
				}
				if (cFSMViewResLoader.resLoader == null)
				{
					cFSMViewResLoader.resLoader = ResLoader.Create();
				}
				TextAsset textAsset = cFSMViewResLoader.resLoader.LoadABAsset<TextAsset>(path);
				result = ((cFSMViewResLoader.resLoader != null) ? textAsset.bytes : null);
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

	private ResLoader resLoader;

	public uint MaxStore => 50u;

	public byte[] Load(string path)
	{
		if (Thread.CurrentThread.ManagedThreadId == ManagerCenter.mainThreadId)
		{
			if (resLoader == null)
			{
				resLoader = ResLoader.Create();
			}
			TextAsset textAsset = resLoader.LoadABAsset<TextAsset>(path);
			if (textAsset == null)
			{
				return null;
			}
			return textAsset.bytes;
		}
		return LoadOnMainThread(path).AsTask().Result;
	}

	[AsyncStateMachine(typeof(_003CLoadOnMainThread_003Ed__4))]
	private UniTask<byte[]> LoadOnMainThread(string path)
	{
		_003CLoadOnMainThread_003Ed__4 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<byte[]>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void OnReset()
	{
		ResLoader resLoader = this.resLoader;
		this.resLoader = null;
		resLoader?.Put2Pool();
	}
}
