using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JABKINKMGBA : global::AHAAAPDFHHJ<LDBPHMHJHPH>
{
	[CompilerGenerated]
	private sealed class JIEPOOLLELC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public JABKINKMGBA _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 188 (out-of-bounds)*/;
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 188 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JIEPOOLLELC(int _003C_003E1__state)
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
			JABKINKMGBA CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				HNOIJIAPLAD jPAPDACHEFJ = CS_0024_003C_003E8__locals5.JPAPDACHEFJ;
				if ((jPAPDACHEFJ != null && jPAPDACHEFJ.OPHCNFHPCBI?.DBDDOHAJMDM == 0) || Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB != StageSide.Player1)
				{
					goto IL_00b7;
				}
				CS_0024_003C_003E8__locals5.FEGNIJOBGBB = false;
				Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.BCNCAGOHJEC(() =>
				{
					CS_0024_003C_003E8__locals5.FEGNIJOBGBB = true;
				});
			}
			if (!CS_0024_003C_003E8__locals5.FEGNIJOBGBB)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_00b7;
			IL_00b7:
			CS_0024_003C_003E8__locals5.FLABHIACHOK();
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

	private bool FEGNIJOBGBB;

	private HNOIJIAPLAD JPAPDACHEFJ;

	private bool INLMELECFCL;

	private AFBEHBPOGDI GODOIFNANFI;

	private bool PECEKPHFCNE;

	private void FLABHIACHOK()
	{
		if (GODOIFNANFI != null && GODOIFNANFI.AMOAPPGEFKK)
		{
			GODOIFNANFI.OOJFDJIKOOG();
			PECEKPHFCNE = true;
		}
		else
		{
			KIKIGOOBEJP();
		}
	}

	[CompilerGenerated]
	private void BKJIMJBGFML()
	{
		FEGNIJOBGBB = true;
	}

	protected override void HPEMFOAJBLD()
	{
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(84u, null);
		Singleton<OGNDAJIEOHA>.Instance.NILOENAJNFF();
		Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.HOKBKJCEMDF();
		PECEKPHFCNE = false;
		INLMELECFCL = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting;
		if (!INLMELECFCL)
		{
			LKKEJFJJCPI = new PJBHFIBBAGC(JJNFODCPCOF());
		}
		else
		{
			FLABHIACHOK();
		}
	}

	protected override void JBOIJIJMKMO()
	{
		base.JBOIJIJMKMO();
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(88u, null);
	}

	[IteratorStateMachine(typeof(JIEPOOLLELC))]
	private IEnumerator JJNFODCPCOF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JIEPOOLLELC(0)
		{
			_003C_003E4__this = this
		};
	}

	public JABKINKMGBA(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		JPAPDACHEFJ = LBAGFFMFJLC.EEJDOMEICDN.GJPJLECLPHJ;
		GODOIFNANFI = LBAGFFMFJLC.AHIHNDPHAFC?.PHLIFCFAGCH;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LKKEJFJJCPI != null && !LKKEJFJJCPI.Update())
		{
			LKKEJFJJCPI = null;
		}
		if (PECEKPHFCNE && (GODOIFNANFI == null || GODOIFNANFI.Update()))
		{
			KIKIGOOBEJP();
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		JPAPDACHEFJ = null;
		if (LKKEJFJJCPI != null)
		{
			LKKEJFJJCPI.OFCHJEBIIKP();
			LKKEJFJJCPI = null;
		}
	}
}
