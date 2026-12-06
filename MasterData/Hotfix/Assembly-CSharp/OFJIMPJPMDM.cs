using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OFJIMPJPMDM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct KLGCMCNIDKJ : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OFJIMPJPMDM _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			OFJIMPJPMDM oFJIMPJPMDM = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				uint[] array;
				switch (num)
				{
				default:
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnHideActorHudRoot, null, null);
					oFJIMPJPMDM.ODNKCAEEDNH.KJKHOEOBEPE(JLDANEKNAAH: true);
					if (oFJIMPJPMDM.EAPOOGOLKJA != null)
					{
						if (oFJIMPJPMDM.EAPOOGOLKJA.NLKCEHGPKIG == JBMCOJOIJKO.FNFAPNNDOMG.MEICBKILDEM.Double)
						{
							awaiter = oFJIMPJPMDM.OKFLJFIDGIM.DLHJPDJKNNG("Switch", 1).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00c5;
						}
						awaiter = oFJIMPJPMDM.OKFLJFIDGIM.DLHJPDJKNNG("Switch", 0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01cb;
					}
					oFJIMPJPMDM.AECNMEFIGOG();
					break;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cb;
				case 3:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023c;
					}
					IL_023c:
					awaiter.GetResult();
					oFJIMPJPMDM.AECNMEFIGOG();
					break;
					IL_0156:
					awaiter.GetResult();
					oFJIMPJPMDM.AECNMEFIGOG();
					break;
					IL_01cb:
					awaiter.GetResult();
					awaiter = oFJIMPJPMDM.DNNCHBIGBAI.DLHJPDJKNNG("Switch", oFJIMPJPMDM.EAPOOGOLKJA.MOLNBGJGIPN).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_023c;
					IL_00c5:
					awaiter.GetResult();
					array = BPEABJHNNOE.HJKHDEGDDLL((uint)oFJIMPJPMDM.EAPOOGOLKJA.MOLNBGJGIPN);
					oFJIMPJPMDM.DNNCHBIGBAI.DLHJPDJKNNG("Switch", (int)array[0]);
					awaiter = oFJIMPJPMDM.ENJCIOLCAPE.DLHJPDJKNNG("Switch", (int)array[1]).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0156;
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

	private JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.OLBEMLBAADN EAPOOGOLKJA;

	private ABMFPABCHEM FKDNMKJCLBH;

	private GameObject ODNKCAEEDNH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild CMDCJOOFDGO;

	private ScrollListChild EMHPBKLNJCF;

	private Animator OKFLJFIDGIM => ODNKCAEEDNH.GetComponentInChildren<Animator>();

	private Animator DNNCHBIGBAI
	{
		get
		{
			Transform transform = ODNKCAEEDNH.transform.Find("Root/Dice_1");
			if (transform != null)
			{
				return transform.GetComponentInChildren<Animator>();
			}
			return null;
		}
	}

	private Animator ENJCIOLCAPE
	{
		get
		{
			Transform transform = ODNKCAEEDNH.transform.Find("Root/Dice_2");
			if (transform != null)
			{
				return transform.GetComponentInChildren<Animator>();
			}
			return null;
		}
	}

	[CompilerGenerated]
	private void ABENFCJKNON(object PJIBLJBPEAO)
	{
		OKFLJFIDGIM?.SetTrigger("FadeOut");
		DNNCHBIGBAI?.SetTrigger("FadeOut");
		ENJCIOLCAPE?.SetTrigger("FadeOut");
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		ODNKCAEEDNH = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void AECNMEFIGOG()
	{
		JMNKAHAFJKC(0.5f, (object PJIBLJBPEAO) =>
		{
			OKFLJFIDGIM?.SetTrigger("FadeOut");
			DNNCHBIGBAI?.SetTrigger("FadeOut");
			ENJCIOLCAPE?.SetTrigger("FadeOut");
		});
		JMNKAHAFJKC(1f, (object PJIBLJBPEAO) =>
		{
			ODNKCAEEDNH.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnShowActorHudRoot, null, null);
			OBBAHOMKLNP();
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.FinishedRollingDice, null, null);
		});
	}

	public OFJIMPJPMDM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EAPOOGOLKJA = BLBAOLKJKLI.CEGOMBCLFEM as JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.OLBEMLBAADN;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		ODNKCAEEDNH = null;
	}

	[AsyncStateMachine(typeof(KLGCMCNIDKJ))]
	private UniTask HDAELOHCIMI()
	{
		KLGCMCNIDKJ stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CMDCJOOFDGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDice1");
		EMHPBKLNJCF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDice2");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is GGJBMFCIMLP gGJBMFCIMLP)
		{
			ODNKCAEEDNH = gGJBMFCIMLP.HKCAIJAJLAK;
		}
		HDAELOHCIMI();
	}

	[CompilerGenerated]
	private void IIEOLEHGDNC(object PJIBLJBPEAO)
	{
		ODNKCAEEDNH.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnShowActorHudRoot, null, null);
		OBBAHOMKLNP();
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.FinishedRollingDice, null, null);
	}
}
