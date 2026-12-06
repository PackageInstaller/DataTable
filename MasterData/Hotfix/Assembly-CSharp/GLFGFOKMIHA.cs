using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

public class GLFGFOKMIHA : BAOOGDJIBNK
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OHCOCAOAKKE : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GLFGFOKMIHA _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GLFGFOKMIHA gLFGFOKMIHA = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_0014;
				}
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00dc;
				IL_00dc:
				awaiter.GetResult();
				goto IL_0014;
				IL_0014:
				if (gLFGFOKMIHA.KOKEKJAEJKP)
				{
					Queue<string> hDBPHNOMLJN = gLFGFOKMIHA.HDBPHNOMLJN;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(hDBPHNOMLJN, ref lockTaken);
						if (gLFGFOKMIHA.HDBPHNOMLJN.Count > 0)
						{
							for (int i = 0; i < 50; i++)
							{
								if (gLFGFOKMIHA.HDBPHNOMLJN.Count <= 0)
								{
									break;
								}
								gLFGFOKMIHA.HDBPHNOMLJN.Dequeue();
							}
						}
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(hDBPHNOMLJN);
						}
					}
					awaiter = UniTask.DelayFrame(1).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00dc;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	private Queue<string> HDBPHNOMLJN = new Queue<string>();

	private bool KOKEKJAEJKP;

	private long COACHGFPJNP;

	private int EFLBGKOLNJC;

	private void EGAAFFHKAAL()
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		PlayerLoopSystem[] subSystemList = currentPlayerLoop.subSystemList;
		for (int i = 0; i < subSystemList.Length; i++)
		{
			if (subSystemList[i].type == typeof(Update))
			{
				ref PlayerLoopSystem.UpdateFunction updateDelegate = ref subSystemList[i].updateDelegate;
				updateDelegate = (PlayerLoopSystem.UpdateFunction)Delegate.Combine(updateDelegate, new PlayerLoopSystem.UpdateFunction(OLJACLNGNHB));
			}
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}

	public void CKHGCCLDHFA(string DKMPBDOFJNA)
	{
		//Discarded unreachable code: IL_0009, IL_004c
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_004d->IL004d: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004c*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	private void OLJACLNGNHB()
	{
		EFLBGKOLNJC = Time.frameCount;
	}

	public void NPDMGKJOMDO(string HGKJHPPGJMA)
	{
		KOKEKJAEJKP = true;
		EGAAFFHKAAL();
		GIIPCEIDJPL();
	}

	[AsyncStateMachine(typeof(OHCOCAOAKKE))]
	private UniTask GIIPCEIDJPL()
	{
		OHCOCAOAKKE stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void CKHGCCLDHFA(object DKMPBDOFJNA)
	{
		//Discarded unreachable code: IL_0009, IL_004c
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_004d->IL004d: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004c*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	public void OFCHJEBIIKP()
	{
		KOKEKJAEJKP = false;
		lock (HDBPHNOMLJN)
		{
			while (HDBPHNOMLJN.Count > 0)
			{
				HDBPHNOMLJN.Dequeue();
			}
		}
	}
}
