using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OODPPDMLCBM
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FHHKNIGICLN : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public OODPPDMLCBM _003C_003E4__this;

		public float secondTime;

		public Action endFunciton;

		private float _003Cstart_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			OODPPDMLCBM oODPPDMLCBM = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				oODPPDMLCBM.AJNPIMLPCIG?.Cancel();
				oODPPDMLCBM.AJNPIMLPCIG = new CancellationTokenSource();
				if (!(secondTime <= 0f))
				{
					_003Cstart_003E5__2 = Time.time;
					goto IL_005e;
				}
				endFunciton?.Invoke();
				goto end_IL_000e;
				IL_00c1:
				awaiter.GetResult();
				float num2 = Mathf.Clamp01((Time.time - _003Cstart_003E5__2) / secondTime);
				oODPPDMLCBM.IFDBPEJFMPA.fillAmount = num2;
				if (!(num2 >= 1f))
				{
					goto IL_005e;
				}
				endFunciton?.Invoke();
				goto end_IL_000e;
				IL_005e:
				awaiter = UniTask.Yield(PlayerLoopTiming.Update, oODPPDMLCBM.AJNPIMLPCIG.Token).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00c1;
				end_IL_000e:;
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

	public CancellationTokenSource AJNPIMLPCIG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image IFDBPEJFMPA;

	public OODPPDMLCBM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (AJNPIMLPCIG == null)
		{
			AJNPIMLPCIG = new CancellationTokenSource();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IFDBPEJFMPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar");
	}

	public void OFCHJEBIIKP()
	{
		AJNPIMLPCIG?.Cancel();
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[AsyncStateMachine(typeof(FHHKNIGICLN))]
	public UniTaskVoid GMBABDPHHIL(float DLOANEGPJGO, Action ODIFBFAJJAA = null)
	{
		FHHKNIGICLN stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.secondTime = DLOANEGPJGO;
		stateMachine.endFunciton = ODIFBFAJJAA;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
