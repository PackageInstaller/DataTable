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

public class ENNGOFMOFJA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BNNLOJENHLC : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ENNGOFMOFJA _003C_003E4__this;

		public uint catId;

		public Action endCall;

		private CancellationToken _003Ctoken_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ENNGOFMOFJA eNNGOFMOFJA = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014e;
					}
					_003Ctoken_003E5__2 = eNNGOFMOFJA.IIOABMACGMK.GetCancellationTokenOnDestroy();
					FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(catId);
					eNNGOFMOFJA.AGHHMENBCAK(IDJOLHPECMD: true);
					eNNGOFMOFJA.BALPIFAECBK.text = dataById.DKONGDENPIF.EFBNCCHMFCE;
					eNNGOFMOFJA.OHBGEJILEOO.sprite = APCFNMEIDEM.MACCCIEPAOO(dataById.LAAFGKBDELF);
					awaiter = UniTask.Delay(1500, ignoreTimeScale: false, PlayerLoopTiming.Update, _003Ctoken_003E5__2).GetAwaiter();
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
				eNNGOFMOFJA.DGHMMHMKDJN.SetTrigger("FadeOut");
				awaiter = UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, _003Ctoken_003E5__2).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_014e;
				IL_014e:
				awaiter.GetResult();
				endCall?.Invoke();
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Image OHBGEJILEOO;

	private Animator DGHMMHMKDJN;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		OHBGEJILEOO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Cat");
		DGHMMHMKDJN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_KittyCafeMakeCatChItem");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[AsyncStateMachine(typeof(BNNLOJENHLC))]
	public UniTaskVoid AJEODGCDBDF(uint PJMBHGEABBN, Action EOKFNKBAIAL)
	{
		BNNLOJENHLC stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.catId = PJMBHGEABBN;
		stateMachine.endCall = EOKFNKBAIAL;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public ENNGOFMOFJA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}
}
