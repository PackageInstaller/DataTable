using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CICOLOCCDBC
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NGGOFDIEBIE : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CICOLOCCDBC _003C_003E4__this;

		public KAMLBAFOHGG.IPDCGKBEPFK gameType;

		public int num;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CICOLOCCDBC cICOLOCCDBC = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				switch (num)
				{
				default:
					cICOLOCCDBC.AJNPIMLPCIG?.Cancel();
					cICOLOCCDBC.AJNPIMLPCIG = new CancellationTokenSource();
					cICOLOCCDBC.AGHHMENBCAK(IDJOLHPECMD: false);
					awaiter = UniTask.Delay(300, ignoreTimeScale: false, PlayerLoopTiming.Update, cICOLOCCDBC.AJNPIMLPCIG.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00ab;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 2:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ab:
					awaiter.GetResult();
					cICOLOCCDBC.AGHHMENBCAK(IDJOLHPECMD: true);
					if (gameType == KAMLBAFOHGG.IPDCGKBEPFK.Festival)
					{
						cICOLOCCDBC.LMOJAIEHJMC.KJKHOEOBEPE(JLDANEKNAAH: true);
						cICOLOCCDBC.AFFIIGEKHKM.KJKHOEOBEPE(JLDANEKNAAH: false);
						cICOLOCCDBC.ALECGJNLLNK.text = this.num.ToString();
					}
					else
					{
						cICOLOCCDBC.LMOJAIEHJMC.KJKHOEOBEPE(JLDANEKNAAH: false);
						cICOLOCCDBC.AFFIIGEKHKM.KJKHOEOBEPE(JLDANEKNAAH: true);
						cICOLOCCDBC.ALECGJNLLNK.text = Singleton<LMAIIFAKIDH>.Instance.DBDCHOAKJPH(this.num).ToString();
					}
					cICOLOCCDBC.FPOGKACDDGI.SetTrigger("FadeIn");
					awaiter = UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, cICOLOCCDBC.AJNPIMLPCIG.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01a5;
					IL_01a5:
					awaiter.GetResult();
					if ((bool)cICOLOCCDBC.IIOABMACGMK && (bool)cICOLOCCDBC.IIOABMACGMK.gameObject)
					{
						cICOLOCCDBC.FPOGKACDDGI.SetTrigger("FadeOut");
					}
					awaiter = UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, cICOLOCCDBC.AJNPIMLPCIG.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
				}
				awaiter.GetResult();
				cICOLOCCDBC.AGHHMENBCAK(IDJOLHPECMD: false);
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

	private CancellationTokenSource AJNPIMLPCIG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Image LMOJAIEHJMC;

	private Image AFFIIGEKHKM;

	private Animator FPOGKACDDGI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		AFFIIGEKHKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCatIcon");
		FPOGKACDDGI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_KittyCafeMakeResourceItem");
	}

	public void MHEEICBDOEE()
	{
		AJNPIMLPCIG?.Cancel();
	}

	public CICOLOCCDBC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[AsyncStateMachine(typeof(NGGOFDIEBIE))]
	public UniTaskVoid DDFBDNBDPON(KAMLBAFOHGG.IPDCGKBEPFK NLJONKNPIAL, int INBEPFFJIJG)
	{
		NGGOFDIEBIE stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.gameType = NLJONKNPIAL;
		stateMachine.num = INBEPFFJIJG;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
