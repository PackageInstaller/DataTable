using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class LACJHPEEBJD : HJMFBDDOMOE
{
	[CompilerGenerated]
	private sealed class CJBHPEKOJIF : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public LACJHPEEBJD _003C_003E4__this;

		private IntPtr _003CL_003E5__2;

		private BOBHLFMFMNG _003Ctranslator_003E5__3;

		private int _003ColdTop_003E5__4;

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
				_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAC*/;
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
				_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAC*/;
			}
		}

		[DebuggerHidden]
		public CJBHPEKOJIF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			LACJHPEEBJD lACJHPEEBJD = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CL_003E5__2 = lACJHPEEBJD.KHMOHFCNBGB.KAMIBMCMPJA;
				_003Ctranslator_003E5__3 = lACJHPEEBJD.KHMOHFCNBGB.AMAAGLKOCEL;
				_003ColdTop_003E5__4 = HPOICJENMAH.GCMKMKHKMMI(_003CL_003E5__2);
				HPOICJENMAH.JKBLHGGOOME(_003CL_003E5__2, lACJHPEEBJD.IOKCFEMFCDN);
				HPOICJENMAH.NNHPLOJOBFK(_003CL_003E5__2);
				break;
			case 1:
				_003C_003E1__state = -1;
				HPOICJENMAH.FAAKKCPBKGO(_003CL_003E5__2, 1);
				break;
			}
			if (HPOICJENMAH.OAKNKGFOKJA(_003CL_003E5__2, -2) != 0)
			{
				_003C_003E2__current = _003Ctranslator_003E5__3.FFIDBACBGBP(_003CL_003E5__2, -2);
				_003C_003E1__state = 1;
				return true;
			}
			HPOICJENMAH.OEIKCAOKJNI(_003CL_003E5__2, _003ColdTop_003E5__4);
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

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			CJBHPEKOJIF result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new CJBHPEKOJIF(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Obsolete("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
	public object JOKJKBCBJAG(string JGKAHBPHPFO)
	{
		return BEFHLEKGEFL<object>(JGKAHBPHPFO);
	}

	public void HPBNKJPDKIC(string JGKAHBPHPFO, object IMBDBDFDNLH)
	{
		JCPIHJGOMCJ(JGKAHBPHPFO, value);
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Obsolete("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
	public object JOKJKBCBJAG(object JGKAHBPHPFO)
	{
		return GMBACJEEACH<object>(JGKAHBPHPFO);
	}

	public void HPBNKJPDKIC(object JGKAHBPHPFO, object IMBDBDFDNLH)
	{
		FEFCMDCNIAL(JGKAHBPHPFO, value);
	}

	public int LFBGOBBCKDE
	{
		get
		{
			lock (KHMOHFCNBGB.PNPPKOFIMHE)
			{
				IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
				int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
				HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
				int result = (int)HPOICJENMAH.LEKDJFJMFLJ(kAMIBMCMPJA, -1);
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
				return result;
			}
		}
	}

	public void GMBACJEEACH<TKey, TValue>(TKey JJHIEGJDPCP, out TValue IMBDBDFDNLH)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, JJHIEGJDPCP);
			if (HPOICJENMAH.JJNCGOBONGD(kAMIBMCMPJA, -2) != 0)
			{
				string text = HPOICJENMAH.BAHPHLNEHEJ(kAMIBMCMPJA, -1);
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
				throw new Exception(string.Concat(new object[4] { "get field [", JJHIEGJDPCP, "] error:", text }));
			}
			FMPPFHIOMEA fMPPFHIOMEA = HPOICJENMAH.KFCLOMNCKBK(kAMIBMCMPJA, -1);
			Type typeFromHandle = typeof(TValue);
			if (fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNIL && IELPCHNHIAE.MECLEDEDMPC(typeFromHandle))
			{
				throw new InvalidCastException("can not assign nil to " + typeFromHandle.BDLKHFPEKDF());
			}
			try
			{
				aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -1, out IMBDBDFDNLH);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
			}
		}
	}

	[Obsolete("not thread safe!", true)]
	public IEnumerable<T> EOHOACEHGKG<T>()
	{
		IntPtr L = KHMOHFCNBGB.KAMIBMCMPJA;
		BOBHLFMFMNG translator = KHMOHFCNBGB.AMAAGLKOCEL;
		int oldTop = HPOICJENMAH.GCMKMKHKMMI(L);
		HPOICJENMAH.JKBLHGGOOME(L, IOKCFEMFCDN);
		HPOICJENMAH.NNHPLOJOBFK(L);
		while (HPOICJENMAH.OAKNKGFOKJA(L, -2) != 0)
		{
			if (translator.OAAOPNIDFAH<T>(L, -2))
			{
				translator.GMBACJEEACH(L, -2, out T NECKPKCEBJM);
				yield return NECKPKCEBJM;
			}
			HPOICJENMAH.FAAKKCPBKGO(L, 1);
		}
		HPOICJENMAH.OEIKCAOKJNI(L, oldTop);
	}

	[IteratorStateMachine(typeof(CJBHPEKOJIF))]
	[Obsolete("not thread safe!", true)]
	public IEnumerable EOHOACEHGKG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CJBHPEKOJIF(-2)
		{
			_003C_003E4__this = this
		};
	}

	public void EJDGKGJDJDH(LACJHPEEBJD KLLFJJLHDFF)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			OIAODKAJCGJ(KHMOHFCNBGB.KAMIBMCMPJA);
			KLLFJJLHDFF.OIAODKAJCGJ(KHMOHFCNBGB.KAMIBMCMPJA);
			HPOICJENMAH.GLPHBFIGBHJ(KHMOHFCNBGB.KAMIBMCMPJA, -2);
			HPOICJENMAH.FAAKKCPBKGO(KHMOHFCNBGB.KAMIBMCMPJA, 1);
		}
	}

	public T AAHLMJMJLOG<T>()
	{
		IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
		BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			OIAODKAJCGJ(kAMIBMCMPJA);
			T result = (T)aMAAGLKOCEL.FFIDBACBGBP(kAMIBMCMPJA, -1, typeof(T));
			HPOICJENMAH.FAAKKCPBKGO(KHMOHFCNBGB.KAMIBMCMPJA, 1);
			return result;
		}
	}

	internal override void OIAODKAJCGJ(IntPtr KAMIBMCMPJA)
	{
		HPOICJENMAH.JKBLHGGOOME(KAMIBMCMPJA, IOKCFEMFCDN);
	}

	public LACJHPEEBJD(int GPOBGIEPJFC, APNHOPGJGHN GHMMHBPKEJA)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ % /*Error near IL_0004: ldarg 3 (out-of-bounds)*/== 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[Obsolete("use no boxing version: Get<TKey, TValue> !")]
	public T GMBACJEEACH<T>(object JJHIEGJDPCP)
	{
		GMBACJEEACH<object, T>(JJHIEGJDPCP, out var IMBDBDFDNLH);
		return IMBDBDFDNLH;
	}

	public TValue GMBACJEEACH<TKey, TValue>(TKey JJHIEGJDPCP)
	{
		GMBACJEEACH<TKey, TValue>(JJHIEGJDPCP, out var IMBDBDFDNLH);
		return IMBDBDFDNLH;
	}

	public void HJKKADLIFFF<TKey, TValue>(Action<TKey, TValue> EKKHGACDHMG)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			try
			{
				HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
				HPOICJENMAH.NNHPLOJOBFK(kAMIBMCMPJA);
				while (HPOICJENMAH.OAKNKGFOKJA(kAMIBMCMPJA, -2) != 0)
				{
					if (aMAAGLKOCEL.OAAOPNIDFAH<TKey>(kAMIBMCMPJA, -2))
					{
						aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -2, out TKey NECKPKCEBJM);
						aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -1, out TValue NECKPKCEBJM2);
						EKKHGACDHMG(NECKPKCEBJM, NECKPKCEBJM2);
					}
					HPOICJENMAH.FAAKKCPBKGO(kAMIBMCMPJA, 1);
				}
			}
			finally
			{
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
			}
		}
	}

	public TValue GMBACJEEACH<TValue>(string JJHIEGJDPCP)
	{
		GMBACJEEACH<string, TValue>(JJHIEGJDPCP, out var IMBDBDFDNLH);
		return IMBDBDFDNLH;
	}

	public void FEFCMDCNIAL<TKey, TValue>(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, JJHIEGJDPCP);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, IMBDBDFDNLH);
			if (HPOICJENMAH.MPMDNPOOCJG(kAMIBMCMPJA, -3) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
		}
	}

	public void JCPIHJGOMCJ<T>(string LJOKKHADJFE, T AANCOLACKNB)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			KHMOHFCNBGB.AMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, AANCOLACKNB);
			if (HPOICJENMAH.EAHPOKOOCEG(kAMIBMCMPJA, -2, LJOKKHADJFE) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
		}
	}

	public T BEFHLEKGEFL<T>(string LJOKKHADJFE)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			if (HPOICJENMAH.JCBHEGKBCDA(kAMIBMCMPJA, -1, LJOKKHADJFE) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			if (HPOICJENMAH.KFCLOMNCKBK(kAMIBMCMPJA, -1) == FMPPFHIOMEA.LUA_TNIL && IELPCHNHIAE.MECLEDEDMPC(typeof(T)))
			{
				throw new InvalidCastException("can not assign nil to " + typeof(T).BDLKHFPEKDF());
			}
			T NECKPKCEBJM;
			try
			{
				aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -1, out NECKPKCEBJM);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
			}
			return NECKPKCEBJM;
		}
	}

	public bool HJIKLJHBBCE<TKey>(TKey JJHIEGJDPCP)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, JJHIEGJDPCP);
			if (HPOICJENMAH.JJNCGOBONGD(kAMIBMCMPJA, -2) != 0)
			{
				string text = HPOICJENMAH.BAHPHLNEHEJ(kAMIBMCMPJA, -1);
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
				throw new Exception(string.Concat(new object[4] { "get field [", JJHIEGJDPCP, "] error:", text }));
			}
			bool result = HPOICJENMAH.KFCLOMNCKBK(kAMIBMCMPJA, -1) != FMPPFHIOMEA.LUA_TNIL;
			HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
			return result;
		}
	}

	public override string ToString()
	{
		return "table :" + IOKCFEMFCDN;
	}
}
