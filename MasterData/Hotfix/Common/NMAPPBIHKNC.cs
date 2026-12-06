using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

internal class NMAPPBIHKNC<T> : OKPJIKKKNHD where T : ENBCHGELAGL
{
	[CompilerGenerated]
	private sealed class GHDGGBPMICI
	{
		public long priority;

		internal bool FMGHOJGAACN(long item)
		{
			return item.Equals(priority);
		}

		public GHDGGBPMICI()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	[CompilerGenerated]
	private sealed class BPFOMLJPNJF : IEnumerator<Action<T>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Action<T> _003C_003E2__current;

		public global::NMAPPBIHKNC<T> _003C_003E4__this;

		private int _003Ci_003E5__2;

		unsafe Action<T> IEnumerator<Action<T>>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0003: ldloca 53 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0003: ldloca 53 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BPFOMLJPNJF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			global::NMAPPBIHKNC<T> nMAPPBIHKNC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = nMAPPBIHKNC.AFLNBAIIGNM.Count - 1;
				goto IL_0075;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2--;
				goto IL_0075;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0075:
				if (_003Ci_003E5__2 >= 0)
				{
					_003C_003E2__current = nMAPPBIHKNC.AFLNBAIIGNM.get_Item(_003Ci_003E5__2);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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

	[CompilerGenerated]
	private sealed class OLMIHCOPOEC
	{
		public KeyValuePair<Action<T>, long> temp;

		internal bool PNEJKPGFCEC(long item)
		{
			return item.Equals(temp.Value);
		}

		public OLMIHCOPOEC()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	private List<long> ECGNLNDAHDD = new List<long>();

	private List<Action<T>> AFLNBAIIGNM = new List<Action<T>>();

	private Dictionary<Action<T>, long> JGIHHIALENE = new Dictionary<Action<T>, long>();

	private void DFJMDGNEMKD(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		List<long> eCGNLNDAHDD = ECGNLNDAHDD;
		int index = MDLJCPCEJCM;
		List<long> eCGNLNDAHDD2 = ECGNLNDAHDD;
		int index2 = JNMGEKPDOCF;
		long num = ECGNLNDAHDD.get_Item(JNMGEKPDOCF);
		long num2 = ECGNLNDAHDD.get_Item(MDLJCPCEJCM);
		long num3;
		eCGNLNDAHDD.set_Item(index, num3 = num);
		eCGNLNDAHDD2.set_Item(index2, num3 = num2);
		List<Action<T>> aFLNBAIIGNM = AFLNBAIIGNM;
		index2 = MDLJCPCEJCM;
		List<Action<T>> aFLNBAIIGNM2 = AFLNBAIIGNM;
		index = JNMGEKPDOCF;
		Action<T> action = AFLNBAIIGNM.get_Item(JNMGEKPDOCF);
		Action<T> action2 = AFLNBAIIGNM.get_Item(MDLJCPCEJCM);
		Action<T> action3;
		aFLNBAIIGNM.set_Item(index2, action3 = action);
		aFLNBAIIGNM2.set_Item(index, action3 = action2);
	}

	public void LGMEJLADPNF(Action<T> GLOMABFJPLO, long OFEAMDIDEMG)
	{
		GHDGGBPMICI CS_0024_003C_003E8__locals3 = new GHDGGBPMICI();
		CS_0024_003C_003E8__locals3.priority = OFEAMDIDEMG;
		int num = ECGNLNDAHDD.FindIndex((long item) => item.Equals(CS_0024_003C_003E8__locals3.priority));
		if (num < 0)
		{
			if (JGIHHIALENE.ContainsKey(GLOMABFJPLO) && JGIHHIALENE.get_Item(GLOMABFJPLO) == CS_0024_003C_003E8__locals3.priority)
			{
				JGIHHIALENE.Remove(GLOMABFJPLO);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("正在取消监听不存在的注册，是否有啥问题？");
			}
		}
		else
		{
			List<Action<T>> aFLNBAIIGNM = AFLNBAIIGNM;
			int index = num;
			aFLNBAIIGNM.set_Item(index, (Action<T>)Delegate.Remove(aFLNBAIIGNM.get_Item(index), GLOMABFJPLO));
		}
	}

	public override void NIJCKENBIHJ()
	{
		foreach (Action<T> item in AFLNBAIIGNM)
		{
			Delegate[] invocationList = item.GetInvocationList();
			Array.Clear(invocationList, 0, invocationList.Length);
		}
		AFLNBAIIGNM.Clear();
		ECGNLNDAHDD.Clear();
		JGIHHIALENE.Clear();
	}

	public void EEIPOPIDPGA(Action<T> GLOMABFJPLO, long OFEAMDIDEMG)
	{
		JGIHHIALENE.Add(GLOMABFJPLO, OFEAMDIDEMG);
	}

	public void HEKHPDNAFMB(T KPDPBBHNFLL)
	{
		OOBMAFNFHCM();
		if (AFLNBAIIGNM.Count != ECGNLNDAHDD.Count)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Trigger事件和优先级序列长度不等，程序检查相关逻辑");
		}
		for (int num = AFLNBAIIGNM.Count - 1; num >= 0; num--)
		{
			AFLNBAIIGNM.get_Item(num)?.Invoke(KPDPBBHNFLL);
		}
	}

	private void NILMFMFCNOC()
	{
		for (int i = 0; i < ECGNLNDAHDD.Count; i++)
		{
			for (int j = i + 1; j < ECGNLNDAHDD.Count; j++)
			{
				if (ECGNLNDAHDD.get_Item(i) > ECGNLNDAHDD.get_Item(j))
				{
					DFJMDGNEMKD(i, j);
				}
			}
		}
	}

	[IteratorStateMachine(typeof(global::NMAPPBIHKNC<>.BPFOMLJPNJF))]
	private IEnumerator<Action<T>> NDFDIIFCCMA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BPFOMLJPNJF(0)
		{
			_003C_003E4__this = this
		};
	}

	private void AMJIEKAHCIF(T BPNAMLNEDMJ)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OOBMAFNFHCM()
	{
		using (Dictionary<Action<T>, long>.Enumerator enumerator = JGIHHIALENE.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				OLMIHCOPOEC CS_0024_003C_003E8__locals6 = new OLMIHCOPOEC();
				CS_0024_003C_003E8__locals6.temp = enumerator.Current;
				if (!ECGNLNDAHDD.Contains(CS_0024_003C_003E8__locals6.temp.Value))
				{
					ECGNLNDAHDD.Add(CS_0024_003C_003E8__locals6.temp.Value);
					Action<T> a = AMJIEKAHCIF;
					a = (Action<T>)Delegate.Combine(a, CS_0024_003C_003E8__locals6.temp.Key);
					AFLNBAIIGNM.Add(a);
					continue;
				}
				int num = ECGNLNDAHDD.FindIndex((long item) => item.Equals(CS_0024_003C_003E8__locals6.temp.Value));
				List<Action<T>> aFLNBAIIGNM = AFLNBAIIGNM;
				int index = num;
				aFLNBAIIGNM.set_Item(index, (Action<T>)Delegate.Combine(aFLNBAIIGNM.get_Item(index), CS_0024_003C_003E8__locals6.temp.Key));
			}
		}
		NILMFMFCNOC();
		JGIHHIALENE.Clear();
	}
}
