using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class PKPEGAHOMKC : global::AHAAAPDFHHJ<EPOJEHOHGLN>
{
	[CompilerGenerated]
	private sealed class LJHPAFPOCPN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PKPEGAHOMKC _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0004: Stack underflow*/ == (nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0004: Stack underflow*/ == (nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LJHPAFPOCPN(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PKPEGAHOMKC pKPEGAHOMKC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				pKPEGAHOMKC.NFLLBFNDEDF(null, null);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!pKPEGAHOMKC.FBLFHKLDPKC || !pKPEGAHOMKC.EFFCDELKGKN.CHBHOPHEGHL())
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			pKPEGAHOMKC.KIKIGOOBEJP();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private bool FBLFHKLDPKC;

	private OILMPPCEINN EFFCDELKGKN;

	private long IPHJAIAAFPL = -1L;

	private bool INLMELECFCL;

	private PJBHFIBBAGC LKKEJFJJCPI;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LKKEJFJJCPI != null && !LKKEJFJJCPI.Update())
		{
			LKKEJFJJCPI = null;
		}
	}

	private void NFLLBFNDEDF(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
	{
		Singleton<OGNDAJIEOHA>.Instance.GGCGLHNKPDB = true;
		Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF = true;
		if (!INLMELECFCL && NNNBEMJEAPG((StageSide)IAMNDCLKDIB.HPMLIOLJFFH))
		{
			PEIMNEINELE.DBKDFKOEEIF.AddListener(11u, PNEHLDEBJCD);
			FBLFHKLDPKC = false;
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(10u, (StageSide)IAMNDCLKDIB.HPMLIOLJFFH, PMPEMCDFAAC);
		}
		else
		{
			FBLFHKLDPKC = true;
		}
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		PEIMNEINELE.DKOAFMOOAJI.FIODGKHBNAF((StageSide)IAMNDCLKDIB.HPMLIOLJFFH, list);
		for (int i = 0; i < list.Count; i++)
		{
			HCMEGELGGDA hCMEGELGGDA = list.get_Item(i);
			if (!hCMEGELGGDA.LADOMFNPHAO)
			{
				hCMEGELGGDA.AAEIBDCIHDI();
			}
			List<BALGKLDJEIK> list2 = global::CBJBMMNFNCJ<List<BALGKLDJEIK>>.BPNNBLKPKGL();
			list2.Clear();
			PEIMNEINELE.DKOAFMOOAJI.APFGDAHGAMK(hCMEGELGGDA.GPNEDNDNELJ, list2);
			foreach (BALGKLDJEIK item in list2)
			{
				if (!item.LADOMFNPHAO)
				{
					item.AAEIBDCIHDI();
				}
			}
			global::CBJBMMNFNCJ<List<BALGKLDJEIK>>.ReleaseGlobal(list2);
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		int num = Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG;
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(25u, (StageSide)IAMNDCLKDIB.HPMLIOLJFFH, num);
		if (INLMELECFCL)
		{
			KIKIGOOBEJP();
		}
	}

	public PKPEGAHOMKC(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		EFFCDELKGKN = LBAGFFMFJLC.NKGFNBPBCGI<OILMPPCEINN>();
	}

	protected override void JBOIJIJMKMO()
	{
		base.JBOIJIJMKMO();
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(71u, null);
	}

	[IteratorStateMachine(typeof(LJHPAFPOCPN))]
	private IEnumerator JDIMDAPMGGG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LJHPAFPOCPN(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		FBLFHKLDPKC = false;
		IPHJAIAAFPL = -1L;
		PEIMNEINELE.DBKDFKOEEIF.RemoveListener(11u, PNEHLDEBJCD);
	}

	private bool NNNBEMJEAPG(StageSide ECPLMNIMDGH)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OAHPONOJEMC.Count == 0)
		{
			if (ECPLMNIMDGH != StageSide.Player1)
			{
				return ECPLMNIMDGH == StageSide.Player2;
			}
			return true;
		}
		int item = 0;
		switch (ECPLMNIMDGH)
		{
		case StageSide.Player1:
			item = 1;
			break;
		case StageSide.Player2:
			item = 2;
			break;
		case StageSide.Player3:
			item = 3;
			break;
		case StageSide.Player4:
			item = 4;
			break;
		}
		return Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OAHPONOJEMC.Contains(item);
	}

	private void PNEHLDEBJCD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FBLFHKLDPKC = true;
	}

	protected override void HPEMFOAJBLD()
	{
		if (DKHLGGKBGMA.BNFMIPDHKBK != 0)
		{
			KIKIGOOBEJP();
			return;
		}
		INLMELECFCL = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting;
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(101135u, (StageSide)IAMNDCLKDIB.HPMLIOLJFFH);
		LKKEJFJJCPI = new PJBHFIBBAGC(JDIMDAPMGGG());
		Singleton<OGNDAJIEOHA>.Instance.KDPHBIDEFIL();
	}
}
