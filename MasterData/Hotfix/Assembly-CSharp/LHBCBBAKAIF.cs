using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class LHBCBBAKAIF : global::AHAAAPDFHHJ<FEBJGMIODBC>
{
	[CompilerGenerated]
	private sealed class PKDBJPFIHEM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LHBCBBAKAIF _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((ushort)unchecked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)))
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((ushort)unchecked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PKDBJPFIHEM(int _003C_003E1__state)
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
			LHBCBBAKAIF lHBCBBAKAIF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!lHBCBBAKAIF.PEIMNEINELE.JBGLABAJHFF.KGMBFFGHNDI(lHBCBBAKAIF.IAMNDCLKDIB.IEBJBCIMBDM))
			{
				if (++lHBCBBAKAIF.FGBDJEOILHE > lHBCBBAKAIF.DAGOOPKAJFH)
				{
					NKPCJIMOOLG.HCACLDKOOCC("执行单个角色回溯等待超时");
					lHBCBBAKAIF.HPAIBAOPIBM();
					lHBCBBAKAIF.KIKIGOOBEJP();
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			lHBCBBAKAIF.HPAIBAOPIBM();
			lHBCBBAKAIF.KIKIGOOBEJP();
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

	private PJBHFIBBAGC LKKEJFJJCPI;

	protected int DAGOOPKAJFH = 180;

	protected int FGBDJEOILHE;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LKKEJFJJCPI != null && !LKKEJFJJCPI.Update())
		{
			LKKEJFJJCPI = null;
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		if (LKKEJFJJCPI != null)
		{
			LKKEJFJJCPI.OFCHJEBIIKP();
			LKKEJFJJCPI = null;
		}
	}

	public LHBCBBAKAIF(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	private void HPAIBAOPIBM()
	{
		HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(IAMNDCLKDIB.IEBJBCIMBDM);
		if (hCMEGELGGDA == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("找不到角色Id: " + IAMNDCLKDIB.IEBJBCIMBDM);
			KIKIGOOBEJP();
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(609u, hCMEGELGGDA);
		PEIMNEINELE.DKOAFMOOAJI.CJDGEIJEMFD(hCMEGELGGDA);
		HCMEGELGGDA hCMEGELGGDA2 = PEIMNEINELE.DKOAFMOOAJI.MPDMMGLLOPI(IAMNDCLKDIB.DOHHHKIDDEJ);
		APMNFFDLMAA jEBLCNHOKLF = PEIMNEINELE.NKGFNBPBCGI<APMNFFDLMAA>();
		HAGJPJOODBL hAGJPJOODBL = PEIMNEINELE.NKGFNBPBCGI<HAGJPJOODBL>();
		hCMEGELGGDA2.KOPOLCBDIDH?.KHMJEHGANKH(jEBLCNHOKLF, hAGJPJOODBL.PDAELJDCAJG);
		hCMEGELGGDA2.ICMOFECFKMA();
		Singleton<MessageSystemEx>.Instance.SendMessage(93u, hCMEGELGGDA2);
	}

	[IteratorStateMachine(typeof(PKDBJPFIHEM))]
	private IEnumerator DEEHAGEDKCD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PKDBJPFIHEM(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void HPEMFOAJBLD()
	{
		FGBDJEOILHE = 0;
		LKKEJFJJCPI = new PJBHFIBBAGC(DEEHAGEDKCD());
	}
}
