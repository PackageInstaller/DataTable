using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class LLICKJOJLCJ : global::OPNHILNJIEI<DGIJPJMKBHE>
{
	[CompilerGenerated]
	private sealed class FDNNFLPBAFB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float time;

		public LLICKJOJLCJ _003C_003E4__this;

		public Vector3 end;

		public NCNLJOAEJGK gridPoint;

		private float _003Ctemp_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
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
				((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public FDNNFLPBAFB(int _003C_003E1__state)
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
			LLICKJOJLCJ lLICKJOJLCJ = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctemp_003E5__2 = time;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctemp_003E5__2 > 0f)
			{
				_003Ctemp_003E5__2 -= Time.deltaTime * lLICKJOJLCJ.OGAHJJLDFAI.EELCGOKKNAE;
				_003C_003E2__current = lLICKJOJLCJ.OLMLDHPGFDG;
				_003C_003E1__state = 1;
				return true;
			}
			lLICKJOJLCJ.JOPHHGNACBO.BMPKMJAHGJB = end;
			lLICKJOJLCJ.GFKBKBMMPCO.GIHKAGKCKEL.BEPDNMEENHG(gridPoint);
			if (lLICKJOJLCJ.GFKBKBMMPCO.GIHKAGKCKEL is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.DIFFLAMCCHH(gridPoint);
			}
			lLICKJOJLCJ.MHIOJJOMPLN();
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

	[CompilerGenerated]
	private sealed class PFLAHAAJPDL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float time;

		public LLICKJOJLCJ _003C_003E4__this;

		public Vector3 end;

		private float _003Ctemp_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (short)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Invalid branch target*/;
				}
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
				checked
				{
					_ = (short)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Invalid branch target*/;
				}
			}
		}

		[DebuggerHidden]
		public PFLAHAAJPDL(int _003C_003E1__state)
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
			LLICKJOJLCJ lLICKJOJLCJ = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctemp_003E5__2 = time;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctemp_003E5__2 > 0f)
			{
				_003Ctemp_003E5__2 -= Time.deltaTime * lLICKJOJLCJ.OGAHJJLDFAI.EELCGOKKNAE;
				_003C_003E2__current = lLICKJOJLCJ.OLMLDHPGFDG;
				_003C_003E1__state = 1;
				return true;
			}
			Vector3 vector = end - lLICKJOJLCJ.JOPHHGNACBO.BMPKMJAHGJB;
			vector.y = 0f;
			lLICKJOJLCJ.JOPHHGNACBO.KEDKDBNFCJF = vector.normalized;
			lLICKJOJLCJ.MHIOJJOMPLN();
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

	private Vector3 KBOBFCDBMMI;

	private Vector3 HEHIFOFJBGM;

	private float OOCJAGGINDA;

	private WaitForEndOfFrame OLMLDHPGFDG = new WaitForEndOfFrame();

	protected override void HEDCNIKFCDC()
	{
		KBOBFCDBMMI = OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB;
		HEHIFOFJBGM = OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF;
		OOCJAGGINDA = (float)GFKBKBMMPCO.JNLNDLKGKDB * 1f / (float)EBCJIPKAPGO.OIGNLOMJACA();
		NCFBBJLIOEM();
	}

	[IteratorStateMachine(typeof(FDNNFLPBAFB))]
	private IEnumerator OBCBGFBEIOB(float LMPKNNDBFFF, Vector3 JCECOLIPJCB, NCNLJOAEJGK AHPBDLGGLLM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FDNNFLPBAFB(0)
		{
			_003C_003E4__this = this,
			time = LMPKNNDBFFF,
			end = JCECOLIPJCB,
			gridPoint = AHPBDLGGLLM
		};
	}

	private void NCFBBJLIOEM()
	{
		switch (GFKBKBMMPCO.NFMDBPDBAAG)
		{
		case JIOAFLMMDNB.IDDLMODFHIL.Move:
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(OBCBGFBEIOB(OOCJAGGINDA, GFKBKBMMPCO.JGHHIKAGEDC, GFKBKBMMPCO.BHHDFGNPJGE));
			break;
		case JIOAFLMMDNB.IDDLMODFHIL.Turn:
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(JPGCFBKOFCH(OOCJAGGINDA, GFKBKBMMPCO.JGHHIKAGEDC));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
	}

	[IteratorStateMachine(typeof(PFLAHAAJPDL))]
	private IEnumerator JPGCFBKOFCH(float LMPKNNDBFFF, Vector3 JCECOLIPJCB)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PFLAHAAJPDL(0)
		{
			_003C_003E4__this = this,
			time = LMPKNNDBFFF,
			end = JCECOLIPJCB
		};
	}

	protected override void CPBMNOHGBKN()
	{
	}
}
