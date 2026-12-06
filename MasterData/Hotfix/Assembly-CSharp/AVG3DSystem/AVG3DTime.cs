using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DTime : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PNGPKKIEHBN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DTime _003C_003E4__this;

		public float time;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xBF*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xBF*/;
			}
		}

		[DebuggerHidden]
		public PNGPKKIEHBN(int _003C_003E1__state)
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
			AVG3DTime aVG3DTime = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = PDEDHBDBNJL.JDIJHMKFGJH(aVG3DTime.unscaled, time);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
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

	private AVG3DEngine KABEFJGNOMD;

	[SerializeField]
	private bool unscaled;

	private int OLFFCCHBKAN;

	private int FEBCJPCGNLA;

	private int NHMAGPAFFNP;

	private bool LAMLEFGDBNL;

	internal AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public bool DAGJLIDCJAE
	{
		get
		{
			return unscaled;
		}
		set
		{
			unscaled = value;
		}
	}

	public float FJGEBJEBPJG
	{
		get
		{
			if (!DAGJLIDCJAE)
			{
				return Time.time;
			}
			return Time.unscaledTime;
		}
	}

	public float NOINMHMPKMJ => PDEDHBDBNJL.IMMHABCMKEK(unscaled);

	internal uint LOKNOGHDFLN()
	{
		int num = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OLFFCCHBKAN - NHMAGPAFFNP;
		if (num <= 0)
		{
			return 0u;
		}
		return (uint)num;
	}

	internal void AALEIBPBFPL()
	{
		LAMLEFGDBNL = true;
	}

	internal void HEAHGBMBIPL()
	{
		FEBCJPCGNLA = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	internal void LPGHBBNLIFA(AVG3DEngine JFEALCBKNHN)
	{
		KABEFJGNOMD = JFEALCBKNHN;
		OLFFCCHBKAN = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		NHMAGPAFFNP = 0;
	}

	internal void JNGEEGEOFCI()
	{
		NHMAGPAFFNP += (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - FEBCJPCGNLA;
	}

	public AVG3DTime()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	internal void Reset()
	{
		OLFFCCHBKAN = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		NHMAGPAFFNP = 0;
	}

	internal uint CFEIGOMPBNE()
	{
		if (!LAMLEFGDBNL)
		{
			return 0u;
		}
		if (KABEFJGNOMD.Paused)
		{
			NHMAGPAFFNP += (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - FEBCJPCGNLA;
		}
		int num = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OLFFCCHBKAN - NHMAGPAFFNP;
		if (num <= 0)
		{
			return 0u;
		}
		return (uint)num;
	}

	[IteratorStateMachine(typeof(PNGPKKIEHBN))]
	public IEnumerator JDIJHMKFGJH(float LMPKNNDBFFF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PNGPKKIEHBN(0)
		{
			_003C_003E4__this = this,
			time = LMPKNNDBFFF
		};
	}

	public void NIJCKENBIHJ()
	{
		LAMLEFGDBNL = false;
		OLFFCCHBKAN = 0;
		FEBCJPCGNLA = 0;
		NHMAGPAFFNP = 0;
	}
}
