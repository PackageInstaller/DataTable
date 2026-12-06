using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class NKHLABCOKNA : IEnumerable<FNMEMOPNLLJ>, IEnumerable
{
	private class NJBAIPDJKMJ : IEnumerable<HBLOAPNMMHD>, IEnumerable
	{
		private NKHLABCOKNA MODDFOIKNPA;

		public NJBAIPDJKMJ(NKHLABCOKNA DMLAAAJAFLL)
		{
			MODDFOIKNPA = DMLAAAJAFLL;
		}

		public IEnumerator<HBLOAPNMMHD> GetEnumerator()
		{
			foreach (JMIFFHFICEO item in MODDFOIKNPA.GADMABPMALH.CPKAEMIMMKK)
			{
				yield return new HBLOAPNMMHD(item);
			}
			foreach (JAJPAGIEILM item2 in MODDFOIKNPA.ALBEAGNEHHG)
			{
				foreach (JMIFFHFICEO item3 in item2.CPKAEMIMMKK)
				{
					yield return new HBLOAPNMMHD(item3);
				}
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class AKNCJEKEOKP : IEnumerator<FNMEMOPNLLJ>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private FNMEMOPNLLJ _003C_003E2__current;

		public NKHLABCOKNA _003C_003E4__this;

		private IEnumerator<FNMEMOPNLLJ> _003C_003E7__wrap1;

		private IEnumerator<JAJPAGIEILM> _003C_003E7__wrap2;

		FNMEMOPNLLJ IEnumerator<FNMEMOPNLLJ>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				NKHLABCOKNA nKHLABCOKNA = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = nKHLABCOKNA.GADMABPMALH.JIGJBMGEHKN.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0077;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0077;
				case 2:
					{
						_003C_003E1__state = -5;
						goto IL_00fd;
					}
					IL_0077:
					if (_003C_003E7__wrap1.MoveNext())
					{
						FNMEMOPNLLJ current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap2 = nKHLABCOKNA.ALBEAGNEHHG.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0117;
					IL_0117:
					if (_003C_003E7__wrap2.MoveNext())
					{
						JAJPAGIEILM current2 = _003C_003E7__wrap2.Current;
						_003C_003E7__wrap1 = current2.JIGJBMGEHKN.GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_00fd;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					return false;
					IL_00fd:
					if (_003C_003E7__wrap1.MoveNext())
					{
						FNMEMOPNLLJ current3 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 2;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap1 = null;
					goto IL_0117;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -5:
			case -4:
			case 2:
				try
				{
					if (num != -5 && num != 2)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						HLPHENMKAMD();
					}
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		[DebuggerHidden]
		public AKNCJEKEOKP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private void HLPHENMKAMD()
		{
			_003C_003E1__state = -4;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}
	}

	private IFJCENJHPJC MODDFOIKNPA;

	[CompilerGenerated]
	private readonly long BMPOFLDHALK__BackingField;

	[CompilerGenerated]
	private bool GALMJHAMGLB__BackingField;

	[CompilerGenerated]
	private readonly HOOKCBGHHLC HBNKAIKFOIB__BackingField;

	private NJBAIPDJKMJ GLMBDFKPCNB;

	[CompilerGenerated]
	private readonly int BKCANCDOMFG__BackingField;

	[CompilerGenerated]
	private readonly HBLOAPNMMHD HFOGJPCEKLK__BackingField;

	[CompilerGenerated]
	private readonly int KIGAFIKBBFM__BackingField;

	public IFJCENJHPJC JHGFEKCKHJJ => MODDFOIKNPA;

	public IReadOnlyList<GGIAAFEAFKI> BJAKBBCDHGF => MODDFOIKNPA.FNKCBFDDJNN;

	public int HCJPPENCLFB => MODDFOIKNPA.GPNEDNDNELJ;

	public long OLGAMPAGFCE
	{
		[CompilerGenerated]
		get
		{
			return BMPOFLDHALK__BackingField;
		}
	}

	public bool ODJIFEFPLIO
	{
		[CompilerGenerated]
		get
		{
			return GALMJHAMGLB__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			GALMJHAMGLB__BackingField = value;
		}
	}

	public HOOKCBGHHLC HNOBDDMAMNP
	{
		[CompilerGenerated]
		get
		{
			return HBNKAIKFOIB__BackingField;
		}
	}

	public virtual uint JNIJENPAJPO => MODDFOIKNPA.JNIJENPAJPO;

	public virtual IReadOnlyList<JAJPAGIEILM> ALBEAGNEHHG => MODDFOIKNPA.ALBEAGNEHHG;

	public IEnumerable<FNMEMOPNLLJ> KMJFHKHIHJC => this;

	public IEnumerable<HBLOAPNMMHD> CPKAEMIMMKK => GLMBDFKPCNB ?? (GLMBDFKPCNB = new NJBAIPDJKMJ(this));

	public virtual int BCPKHBFOPCD
	{
		[CompilerGenerated]
		get
		{
			return BKCANCDOMFG__BackingField;
		}
	}

	public virtual JAJPAGIEILM GADMABPMALH => MODDFOIKNPA.GADMABPMALH;

	public virtual HBLOAPNMMHD JNJPFNCPPEP
	{
		[CompilerGenerated]
		get
		{
			return HFOGJPCEKLK__BackingField;
		}
	}

	public virtual uint IPLEFPBPOLB => MODDFOIKNPA.IPLEFPBPOLB;

	public virtual uint FJEGIIJKDDE => MODDFOIKNPA.FJEGIIJKDDE;

	public uint AFIGIANPFFD => MODDFOIKNPA.AFIGIANPFFD;

	public uint PDHBMBNHGED => MODDFOIKNPA.PDHBMBNHGED;

	public virtual uint ADAMADEHEIE => MODDFOIKNPA.ADAMADEHEIE;

	public GPHJIJCPCJP AMIFEELGCLH => (GPHJIJCPCJP)MODDFOIKNPA.AMIFEELGCLH;

	public virtual MHFHHPEONLH BJLEJMHIFGA => MODDFOIKNPA.BJLEJMHIFGA;

	public virtual IReadOnlyList<uint> EOKPNDLIHHL => MODDFOIKNPA.EOKPNDLIHHL;

	public virtual IReadOnlyList<GCENHIFKCIF> KDBMOGBEMLH => MODDFOIKNPA.KDBMOGBEMLH;

	public virtual IReadOnlyList<GCENHIFKCIF> BOCMLDKPOAC => MODDFOIKNPA.BOCMLDKPOAC;

	public virtual IReadOnlyList<long> KGAPNBNMOLH => MODDFOIKNPA.KGAPNBNMOLH;

	public int FOJAPDMNOAP => MODDFOIKNPA.FOJAPDMNOAP;

	public long FCHCMHMHPPJ => MODDFOIKNPA.FCHCMHMHPPJ;

	public int BNFMIPDHKBK
	{
		[CompilerGenerated]
		get
		{
			return KIGAFIKBBFM__BackingField;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected NKHLABCOKNA(NKHLABCOKNA IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			throw new ArgumentNullException("source");
		}
		MODDFOIKNPA = IMJEPJKHLDA.MODDFOIKNPA;
		KIGAFIKBBFM__BackingField = IMJEPJKHLDA.BNFMIPDHKBK;
		BMPOFLDHALK__BackingField = IMJEPJKHLDA.OLGAMPAGFCE;
		ODJIFEFPLIO = IMJEPJKHLDA.ODJIFEFPLIO;
		HBNKAIKFOIB__BackingField = IMJEPJKHLDA.HNOBDDMAMNP;
		BKCANCDOMFG__BackingField = IMJEPJKHLDA.BCPKHBFOPCD;
		HFOGJPCEKLK__BackingField = IMJEPJKHLDA.JNJPFNCPPEP;
	}

	[IteratorStateMachine(typeof(AKNCJEKEOKP))]
	public IEnumerator<FNMEMOPNLLJ> GetEnumerator()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AKNCJEKEOKP(0)
		{
			_003C_003E4__this = this
		};
	}

	public bool DEHEMBJBCBF(uint KDLOGDNAJHF, out JAJPAGIEILM DLBHLOIANLA)
	{
		foreach (JAJPAGIEILM item in ALBEAGNEHHG)
		{
			if (item.FDGBMNHFJAL == KDLOGDNAJHF)
			{
				DLBHLOIANLA = item;
				return true;
			}
		}
		DLBHLOIANLA = null;
		return false;
	}

	public NKHLABCOKNA(IFJCENJHPJC BJNGHCLFJAL, long FDNLLFPJDHD, int KKGHFGOJGPJ)
	{
		KIGAFIKBBFM__BackingField = KKGHFGOJGPJ;
		MODDFOIKNPA = BJNGHCLFJAL;
		BMPOFLDHALK__BackingField = FDNLLFPJDHD;
		HBNKAIKFOIB__BackingField = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(MODDFOIKNPA.GADMABPMALH.FDGBMNHFJAL);
		int num = MODDFOIKNPA.GADMABPMALH.JIGJBMGEHKN.Count;
		foreach (JAJPAGIEILM item in MODDFOIKNPA.ALBEAGNEHHG)
		{
			num += item.JIGJBMGEHKN.Count;
		}
		BKCANCDOMFG__BackingField = num;
		HFOGJPCEKLK__BackingField = new HBLOAPNMMHD(MODDFOIKNPA.IKFMFCNICEE);
	}

	public NKHLABCOKNA FEIHGHHAHHE(GGIAAFEAFKI PDHILMIBIEK)
	{
		return new FILKAFGOMBM(this, PDHILMIBIEK);
	}
}
