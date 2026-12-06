using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class KADEMHEBALC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FIAPGBLCMCG : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int millisecondsDelay;

		public int frameCount;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					UniTask uniTask = UniTask.Delay(millisecondsDelay);
					UniTask uniTask2 = UniTask.DelayFrame(frameCount, PlayerLoopTiming.Update, cancellationToken);
					awaiter = UniTask.WhenAll(uniTask2, uniTask).AttachExternalCancellation(cancellationToken).GetAwaiter();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MENMAPDOMDK : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int frameCount;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.DelayFrame(frameCount).GetAwaiter();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CIFMEKPOJIP : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int millisecondsDelay;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.Delay(millisecondsDelay, DelayType.DeltaTime, PlayerLoopTiming.Update, cancellationToken).GetAwaiter();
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

	protected const float GKHFJHCKKFN = 0.15f;

	protected const int AKGJBNDEMKG = 10;

	protected List<UnityEngine.Object> JNLCGEAMOMI = new List<UnityEngine.Object>();

	protected readonly DNJBEJGCEKM KHKBNDHAHPG = new DNJBEJGCEKM(302001u, null);

	protected readonly INPOGMGKEKG IHLIFMDAJCD = new INPOGMGKEKG();

	private UIEventListener FAECCILOJDA;

	private NFFNPCIEDFA DOELGCJJHJF;

	protected abstract ADMOHHHBPKL IADFPNDOMEK { get; }

	protected Canvas FEIIHLLIMLL => Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(HFAKLOGEFPC).FCAFBHNFJAB.gameObject.GetComponent<Canvas>();

	protected static Camera MGMHNNGBGMA
	{
		get
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE3*/;
		}
	}

	protected GameObject PLPKAPBMKBK(uint OMDPMFDBGBO, GameObject PEDANDMBJDE, float NCLGJPKPJJD = 1f, Vector2 MKEMAJFGGCH = default(Vector2))
	{
		if (PEDANDMBJDE == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("modelGo is null!");
			return null;
		}
		return DOELGCJJHJF.FOEEIIOPDOE(OMDPMFDBGBO, PEDANDMBJDE, NCLGJPKPJJD, MKEMAJFGGCH);
	}

	protected virtual void NCFONHLGGKK(PointerEventData IKDKPBFGCLO)
	{
	}

	protected virtual void KCBJEEABHAM(PointerEventData IKDKPBFGCLO)
	{
	}

	protected GameObject MKLGCPMBMJM(uint OMDPMFDBGBO, GameObject KMACLHNAHAC, Transform HNALDJAOKKO, float NCLGJPKPJJD = 1f, bool HKAPDAGGPIH = true)
	{
		if (KMACLHNAHAC == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("goTargetCast is null!");
			return null;
		}
		return DOELGCJJHJF.FHEHOGKLJPK(OMDPMFDBGBO, KMACLHNAHAC, NCLGJPKPJJD, HNALDJAOKKO, HKAPDAGGPIH);
	}

	protected virtual void IAGLIDFNKFO(bool KGLHBNLBMMA)
	{
	}

	protected virtual void GKHEACBCKAK(PointerEventData IKDKPBFGCLO)
	{
	}

	protected GameObject MKLGCPMBMJM(uint OMDPMFDBGBO, GameObject KMACLHNAHAC, float NCLGJPKPJJD = 1f, bool HKAPDAGGPIH = true)
	{
		if (KMACLHNAHAC == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("goTargetCast is null!");
			return null;
		}
		return DOELGCJJHJF.FHEHOGKLJPK(OMDPMFDBGBO, KMACLHNAHAC, NCLGJPKPJJD, null, HKAPDAGGPIH);
	}

	protected abstract IList<uint> KNBMICMFPHH(uint DONIJOKCEHD);

	protected virtual void HKKODEKGBIG(PointerEventData IKDKPBFGCLO)
	{
	}

	[AsyncStateMachine(typeof(CIFMEKPOJIP))]
	protected UniTask LDFDKFBCNIF(int FCLKDPPGIHC, CancellationToken KBCBJCNJBBA = default(CancellationToken))
	{
		CIFMEKPOJIP stateMachine = default;
		stateMachine.millisecondsDelay = FCLKDPPGIHC;
		stateMachine.cancellationToken = KBCBJCNJBBA;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(FIAPGBLCMCG))]
	protected UniTask DPDPJPAJJIL(int FCLKDPPGIHC, int EKBHLHACOJD, CancellationToken KBCBJCNJBBA = default(CancellationToken))
	{
		FIAPGBLCMCG stateMachine = default;
		stateMachine.millisecondsDelay = FCLKDPPGIHC;
		stateMachine.frameCount = EKBHLHACOJD;
		stateMachine.cancellationToken = KBCBJCNJBBA;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected override void LKOLLIOIEBI()
	{
	}

	public virtual void POCADIOFKLJ()
	{
	}

	protected void EHDHIFDBLHC(bool KGLHBNLBMMA)
	{
		DOELGCJJHJF.FCHGPGONDMM(KGLHBNLBMMA);
	}

	public bool HGDDMEFBAHK()
	{
		return EHILOGHDJLP();
	}

	public new void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (!(MLLNNPOCEDM == null) && MLLNNPOCEDM.activeSelf != KGLHBNLBMMA)
		{
			MLLNNPOCEDM.SetActive(KGLHBNLBMMA);
			IAGLIDFNKFO(KGLHBNLBMMA);
			if (KGLHBNLBMMA)
			{
				EIDPDFOLFJB();
			}
			else
			{
				CEKNHAPFAOK();
			}
		}
	}

	protected override void INBCAKGPCNG()
	{
		MLLNNPOCEDM.name = string.Concat(IADFPNDOMEK, MLLNNPOCEDM.name);
		DOELGCJJHJF = new NFFNPCIEDFA(MJNHLHOIFMD);
		base.INBCAKGPCNG();
		FAECCILOJDA = MLLNNPOCEDM.AddComponent<UIEventListener>();
		FAECCILOJDA.LMJPEMCENCC += GKHEACBCKAK;
		FAECCILOJDA.JCFOHGPFPIK += HKKODEKGBIG;
		FAECCILOJDA.NLKENMHHMMI += NCFONHLGGKK;
		FAECCILOJDA.BONEDDNPILJ += KCBJEEABHAM;
		FAECCILOJDA.GNADAKIKALJ += HOIFFIIGKMB;
		FAECCILOJDA.DIHJNMIPNJM += HNHGEIBBBEJ;
		KOGMNNPOCNG = false;
	}

	[AsyncStateMachine(typeof(MENMAPDOMDK))]
	protected UniTask EJJEPHEEBAG(int EKBHLHACOJD)
	{
		MENMAPDOMDK stateMachine = default;
		stateMachine.frameCount = EKBHLHACOJD;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected void FDOCGMJCEED()
	{
		DOELGCJJHJF.NFDCDHCMMLG();
	}

	protected void LJPPFIFCJCK(RectTransform APGDOBGPBLP, int BFJLIJLCNDM, Vector2 MKEMAJFGGCH, RectTransform MEOLNJEGBAE, RectTransform KGMJNKCDJKO)
	{
		int num = (BFJLIJLCNDM - 1) % 3;
		int num2 = (BFJLIJLCNDM - 1) / 3;
		APGDOBGPBLP.anchorMin = new Vector2(0.5f * (float)num, 0.5f * (float)num2);
		APGDOBGPBLP.anchorMax = new Vector2(0.5f * (float)num, 0.5f * (float)num2);
		if (BFJLIJLCNDM == 2 && MKEMAJFGGCH == Vector2.zero)
		{
			APGDOBGPBLP.anchoredPosition = new Vector3(MKEMAJFGGCH.x - 380f, MKEMAJFGGCH.y + 50f, 0f);
		}
		else
		{
			APGDOBGPBLP.anchoredPosition = new Vector3(MKEMAJFGGCH.x, MKEMAJFGGCH.y, 0f);
		}
		switch (BFJLIJLCNDM)
		{
		case 1:
		case 4:
		case 7:
			MEOLNJEGBAE.anchoredPosition = new Vector2(92f, 0f);
			KGMJNKCDJKO.anchoredPosition = new Vector2(206f, 0f);
			break;
		case 3:
		case 6:
		case 9:
			MEOLNJEGBAE.anchoredPosition = new Vector2(974f, 0f);
			KGMJNKCDJKO.anchoredPosition = new Vector2(702f, 0f);
			break;
		case 2:
		case 5:
		case 8:
			break;
		}
	}

	protected virtual void BMAJHCJJHOO()
	{
	}

	protected virtual void HNHGEIBBBEJ(PointerEventData IKDKPBFGCLO)
	{
	}

	public void HMOFOGPNMMH()
	{
		BMAJHCJJHOO();
	}

	protected virtual bool EHILOGHDJLP()
	{
		return true;
	}

	protected override void MHEEICBDOEE()
	{
		FAECCILOJDA.LMJPEMCENCC -= GKHEACBCKAK;
		FAECCILOJDA.JCFOHGPFPIK -= HKKODEKGBIG;
		FAECCILOJDA.NLKENMHHMMI -= NCFONHLGGKK;
		FAECCILOJDA.BONEDDNPILJ -= KCBJEEABHAM;
		FAECCILOJDA.GNADAKIKALJ -= HOIFFIIGKMB;
		FAECCILOJDA.DIHJNMIPNJM -= HNHGEIBBBEJ;
		foreach (UnityEngine.Object item in JNLCGEAMOMI)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		JNLCGEAMOMI.Clear();
		FDOCGMJCEED();
		IHLIFMDAJCD.HIEEPMPIBJD();
		base.MHEEICBDOEE();
	}

	public KADEMHEBALC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected virtual void HOIFFIIGKMB(PointerEventData IKDKPBFGCLO)
	{
	}
}
