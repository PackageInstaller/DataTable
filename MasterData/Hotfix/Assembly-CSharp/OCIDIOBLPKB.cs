using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using Google.Protobuf.Collections;

public class OCIDIOBLPKB
{
	public enum KFACDFPALCC
	{
		Skill,
		Move
	}

	[CompilerGenerated]
	private sealed class KAJDIMNJIHD : IEnumerable<JAJPAGIEILM>, IEnumerable, IEnumerator<JAJPAGIEILM>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JAJPAGIEILM _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IFJCENJHPJC skillInstancePb;

		public IFJCENJHPJC _003C_003E3__skillInstancePb;

		private IEnumerator<GGIAAFEAFKI> _003C_003E7__wrap1;

		JAJPAGIEILM IEnumerator<JAJPAGIEILM>.Current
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
				if (/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/>= 7)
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
				if (/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/>= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (skillInstancePb.GADMABPMALH != null)
					{
						_003C_003E2__current = skillInstancePb.GADMABPMALH;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_0057;
				case 1:
					_003C_003E1__state = -1;
					goto IL_0057;
				case 2:
					{
						_003C_003E1__state = -3;
						break;
					}
					IL_0057:
					_003C_003E7__wrap1 = skillInstancePb.FNKCBFDDJNN.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					GGIAAFEAFKI current = _003C_003E7__wrap1.Current;
					if (current.GADMABPMALH != null)
					{
						_003C_003E2__current = current.GADMABPMALH;
						_003C_003E1__state = 2;
						return true;
					}
				}
				CFLOAMBEKHM();
				_003C_003E7__wrap1 = null;
				return false;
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
		public KAJDIMNJIHD(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<JAJPAGIEILM>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<JAJPAGIEILM> IEnumerable<JAJPAGIEILM>.GetEnumerator()
		{
			KAJDIMNJIHD kAJDIMNJIHD;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				kAJDIMNJIHD = this;
			}
			else
			{
				kAJDIMNJIHD = new KAJDIMNJIHD(0);
			}
			kAJDIMNJIHD.skillInstancePb = _003C_003E3__skillInstancePb;
			return kAJDIMNJIHD;
		}
	}

	[CompilerGenerated]
	private sealed class KNBFOKJPGFL : IEnumerable<JAJPAGIEILM>, IEnumerable, IEnumerator<JAJPAGIEILM>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JAJPAGIEILM _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IFJCENJHPJC skillInstancePb;

		public IFJCENJHPJC _003C_003E3__skillInstancePb;

		private IEnumerator<JAJPAGIEILM> _003C_003E7__wrap1;

		private IEnumerator<GGIAAFEAFKI> _003C_003E7__wrap2;

		JAJPAGIEILM IEnumerator<JAJPAGIEILM>.Current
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
				if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/>= 7)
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
				if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/>= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KNBFOKJPGFL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<JAJPAGIEILM>)this).GetEnumerator();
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

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator<JAJPAGIEILM> IEnumerable<JAJPAGIEILM>.GetEnumerator()
		{
			KNBFOKJPGFL kNBFOKJPGFL;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				kNBFOKJPGFL = this;
			}
			else
			{
				kNBFOKJPGFL = new KNBFOKJPGFL(0);
			}
			kNBFOKJPGFL.skillInstancePb = _003C_003E3__skillInstancePb;
			return kNBFOKJPGFL;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = skillInstancePb.ALBEAGNEHHG.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0070;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0070;
				case 2:
					{
						_003C_003E1__state = -5;
						goto IL_00f9;
					}
					IL_0070:
					if (_003C_003E7__wrap1.MoveNext())
					{
						JAJPAGIEILM current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap2 = skillInstancePb.FNKCBFDDJNN.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0113;
					IL_0113:
					if (_003C_003E7__wrap2.MoveNext())
					{
						GGIAAFEAFKI current2 = _003C_003E7__wrap2.Current;
						_003C_003E7__wrap1 = current2.ALBEAGNEHHG.GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_00f9;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					return false;
					IL_00f9:
					if (_003C_003E7__wrap1.MoveNext())
					{
						JAJPAGIEILM current3 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 2;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap1 = null;
					goto IL_0113;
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

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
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

	[CompilerGenerated]
	private sealed class CEGIJFEMMLK : IEnumerable<JAJPAGIEILM>, IEnumerable, IEnumerator<JAJPAGIEILM>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JAJPAGIEILM _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IFJCENJHPJC skillInstancePb;

		public IFJCENJHPJC _003C_003E3__skillInstancePb;

		private IEnumerator<JAJPAGIEILM> _003C_003E7__wrap1;

		private IEnumerator<GGIAAFEAFKI> _003C_003E7__wrap2;

		private GGIAAFEAFKI _003CvolleySkill_003E5__4;

		JAJPAGIEILM IEnumerator<JAJPAGIEILM>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch ((int)/*Error near IL_0007: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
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
				switch ((int)/*Error near IL_0007: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<JAJPAGIEILM>)this).GetEnumerator();
		}

		private void HLPHENMKAMD()
		{
			_003C_003E1__state = -4;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[DebuggerHidden]
		public CEGIJFEMMLK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<JAJPAGIEILM> IEnumerable<JAJPAGIEILM>.GetEnumerator()
		{
			CEGIJFEMMLK cEGIJFEMMLK;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				cEGIJFEMMLK = this;
			}
			else
			{
				cEGIJFEMMLK = new CEGIJFEMMLK(0);
			}
			cEGIJFEMMLK.skillInstancePb = _003C_003E3__skillInstancePb;
			return cEGIJFEMMLK;
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -3:
			case 2:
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
			case 3:
			case 4:
				try
				{
					if (num != -5 && num != 4)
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
			case 1:
				break;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (skillInstancePb.GADMABPMALH != null)
					{
						_003C_003E2__current = skillInstancePb.GADMABPMALH;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_0062;
				case 1:
					_003C_003E1__state = -1;
					goto IL_0062;
				case 2:
					_003C_003E1__state = -3;
					goto IL_00ab;
				case 3:
					_003C_003E1__state = -4;
					goto IL_012d;
				case 4:
					{
						_003C_003E1__state = -5;
						goto IL_0173;
					}
					IL_012d:
					_003C_003E7__wrap1 = _003CvolleySkill_003E5__4.ALBEAGNEHHG.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_0173;
					IL_0062:
					_003C_003E7__wrap1 = skillInstancePb.ALBEAGNEHHG.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00ab;
					IL_00ab:
					if (_003C_003E7__wrap1.MoveNext())
					{
						JAJPAGIEILM current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 2;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap2 = skillInstancePb.FNKCBFDDJNN.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0194;
					IL_0194:
					if (_003C_003E7__wrap2.MoveNext())
					{
						_003CvolleySkill_003E5__4 = _003C_003E7__wrap2.Current;
						if (_003CvolleySkill_003E5__4.GADMABPMALH != null)
						{
							_003C_003E2__current = _003CvolleySkill_003E5__4.GADMABPMALH;
							_003C_003E1__state = 3;
							return true;
						}
						goto IL_012d;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					return false;
					IL_0173:
					if (_003C_003E7__wrap1.MoveNext())
					{
						JAJPAGIEILM current2 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 4;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap1 = null;
					_003CvolleySkill_003E5__4 = null;
					goto IL_0194;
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
	}

	public long DCMABPJDJHK;

	public uint IBDFAEDKDFD;

	public uint CMKDIEIPNIF;

	public AKMOPIFGKBB KKGEHCPMFDC;

	public Dictionary<long, LGKCHFJHBCM> EHHIAPPPHGA;

	public Dictionary<long, KNLFOJIAFEI> AJLHMBIHHPP;

	public Dictionary<long, bool> IJPOLMAAPCC;

	public readonly List<AKMOPIFGKBB> CPKAEMIMMKK = new List<AKMOPIFGKBB>(8);

	public readonly List<AKMOPIFGKBB> BALFNDFPILI = new List<AKMOPIFGKBB>(2);

	public readonly List<KeyValuePair<uint, List<AKMOPIFGKBB>>> ONNLICIHIAD = new List<KeyValuePair<uint, List<AKMOPIFGKBB>>>(2);

	private readonly Dictionary<uint, MADPBOMAJEK> DMBJNNFCGDK = new Dictionary<uint, MADPBOMAJEK>();

	private bool EMKAKFGHGNL;

	public GPHJIJCPCJP AMIFEELGCLH;

	public uint ENFBDEJGEFG;

	public bool CLMJHBAMGGP;

	private CAHJKIGHPIA PNFJJMNHJIM;

	public readonly Dictionary<long, Dictionary<DevelopProperty, List<OFIPFCGNFJP>>> COAMAIOBFOD = new Dictionary<long, Dictionary<DevelopProperty, List<OFIPFCGNFJP>>>();

	public readonly Dictionary<long, Dictionary<int, int>> FJPECOLGFFB = new Dictionary<long, Dictionary<int, int>>();

	public readonly Dictionary<uint, OJKOJNAMLGC> AENNACGJGIC = new Dictionary<uint, OJKOJNAMLGC>();

	private void DGFOPPHKBFN(IFJCENJHPJC DAPABOGOEPI, long GFPOFFPJBCE)
	{
		foreach (JAJPAGIEILM item2 in AOBAPDBOHFB(DAPABOGOEPI))
		{
			foreach (JMIFFHFICEO item3 in item2.CPKAEMIMMKK)
			{
				AKMOPIFGKBB item = new AKMOPIFGKBB(item3.GPNEDNDNELJ, (KJJGJOKJEMG)item3.NLCEOGLCJCH);
				CPKAEMIMMKK.Add(item);
				BALFNDFPILI.Add(item);
			}
		}
		foreach (JAJPAGIEILM item4 in EPKELDJJKGD(DAPABOGOEPI))
		{
			foreach (JMIFFHFICEO item5 in item4.CPKAEMIMMKK)
			{
				CPKAEMIMMKK.Add(new AKMOPIFGKBB(item5.GPNEDNDNELJ, (KJJGJOKJEMG)item5.NLCEOGLCJCH));
			}
		}
	}

	[IteratorStateMachine(typeof(CEGIJFEMMLK))]
	private static IEnumerable<JAJPAGIEILM> PKIHNBNKBFB(IFJCENJHPJC DAPABOGOEPI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CEGIJFEMMLK(-2)
		{
			_003C_003E3__skillInstancePb = DAPABOGOEPI
		};
	}

	private void EDDFNGAPBLD(List<GCENHIFKCIF> DGOLDGBGJMK)
	{
		if (DGOLDGBGJMK == null)
		{
			return;
		}
		foreach (GCENHIFKCIF item in DGOLDGBGJMK)
		{
			if (item.BMNIEEOHEIA != GCENHIFKCIF.LOMKAGNKDEP.AddMagicField)
			{
				continue;
			}
			CBKMGCONGGK cBKMGCONGGK = item.CAFAFMICHCI;
			if (cBKMGCONGGK.BAFGCBANOIH == 0)
			{
				continue;
			}
			OJKOJNAMLGC oJKOJNAMLGC = new OJKOJNAMLGC();
			oJKOJNAMLGC.CEHDCBAJBNI = cBKMGCONGGK.BAFGCBANOIH;
			oJKOJNAMLGC.HPBIDFGBDID = cBKMGCONGGK.FDGBMNHFJAL;
			oJKOJNAMLGC.HPMLIOLJFFH = (StageSide)cBKMGCONGGK.HPMLIOLJFFH;
			foreach (uint item2 in cBKMGCONGGK.PPGIAPCPFCP)
			{
				AENNACGJGIC.set_Item(item2, oJKOJNAMLGC);
			}
		}
	}

	private void DBJCAMHALNP(List<GCENHIFKCIF> DGOLDGBGJMK)
	{
		if (DGOLDGBGJMK == null)
		{
			return;
		}
		COAMAIOBFOD.Clear();
		FJPECOLGFFB.Clear();
		foreach (GCENHIFKCIF item in DGOLDGBGJMK)
		{
			if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.ModifyProperty)
			{
				OFIPFCGNFJP oFIPFCGNFJP = item.MGAFHOLJMJN;
				long key = oFIPFCGNFJP.GPNEDNDNELJ;
				DevelopProperty key2 = (DevelopProperty)oFIPFCGNFJP.NLCEOGLCJCH;
				if (!COAMAIOBFOD.TryGetValue(key, out var value))
				{
					Dictionary<DevelopProperty, List<OFIPFCGNFJP>> dictionary;
					COAMAIOBFOD.set_Item(key, dictionary = new Dictionary<DevelopProperty, List<OFIPFCGNFJP>>());
					value = dictionary;
				}
				if (!value.TryGetValue(key2, out var value2))
				{
					List<OFIPFCGNFJP> list;
					value.set_Item(key2, list = new List<OFIPFCGNFJP>());
					value2 = list;
				}
				value2.Add(oFIPFCGNFJP);
			}
			else if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.ModifyDynamicAttr)
			{
				JDEDNLBONPD jDEDNLBONPD = item.DEFEOHOMJOD;
				long key3 = jDEDNLBONPD.GGCNAAFDMME;
				if (!FJPECOLGFFB.TryGetValue(key3, out var value3))
				{
					Dictionary<int, int> dictionary2;
					FJPECOLGFFB.set_Item(key3, dictionary2 = new Dictionary<int, int>());
					value3 = dictionary2;
				}
				value3.set_Item(jDEDNLBONPD.NLCEOGLCJCH, jDEDNLBONPD.DNKINNAGKKE);
			}
			else if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.RemoveDynamicAttr)
			{
				ILJOMCFBOMM iLJOMCFBOMM = item.GFKFEPCFJFP;
				long key4 = iLJOMCFBOMM.GGCNAAFDMME;
				if (!FJPECOLGFFB.TryGetValue(key4, out var value4))
				{
					Dictionary<int, int> dictionary2;
					FJPECOLGFFB.set_Item(key4, dictionary2 = new Dictionary<int, int>());
					value4 = dictionary2;
				}
				value4.set_Item(iLJOMCFBOMM.NLCEOGLCJCH, 0);
			}
		}
	}

	[IteratorStateMachine(typeof(KNBFOKJPGFL))]
	private static IEnumerable<JAJPAGIEILM> EPKELDJJKGD(IFJCENJHPJC DAPABOGOEPI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KNBFOKJPGFL(-2)
		{
			_003C_003E3__skillInstancePb = DAPABOGOEPI
		};
	}

	private void MLDLDIOGMLD(IFJCENJHPJC DAPABOGOEPI, long GFPOFFPJBCE)
	{
		if (GFPOFFPJBCE != DCMABPJDJHK)
		{
			return;
		}
		foreach (JAJPAGIEILM item in PKIHNBNKBFB(DAPABOGOEPI))
		{
			foreach (JMIFFHFICEO item2 in item.CPKAEMIMMKK)
			{
				ICBDPBBKAGK(item2.GPNEDNDNELJ, item);
			}
		}
	}

	public void FNGHHMCDJCP(OCILIOLDNBI JPBKFJGOIKG)
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		List<long> list2 = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
		List<GCENHIFKCIF> list3 = global::CBJBMMNFNCJ<List<GCENHIFKCIF>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(list, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
		foreach (HCMEGELGGDA item in list)
		{
			list2.Add(item.GPNEDNDNELJ);
		}
		for (int i = 0; i < JPBKFJGOIKG.DIGNIMLKPLN.Count; i++)
		{
			CAHJKIGHPIA cAHJKIGHPIA = JPBKFJGOIKG.DIGNIMLKPLN[i];
			if (cAHJKIGHPIA.FAFBKFPMIHC != 0)
			{
				PNFJJMNHJIM = cAHJKIGHPIA;
			}
			uint fLBANJHADIM = cAHJKIGHPIA.LOAHGILLJIB?.GADMABPMALH?.FDGBMNHFJAL ?? 0;
			list3.AddRange(cAHJKIGHPIA.HANEACLAPMB);
			for (int j = 0; j < cAHJKIGHPIA.HANEACLAPMB.Count; j++)
			{
				KNMGGEGFHMM(cAHJKIGHPIA.HANEACLAPMB[j], cAHJKIGHPIA.OFIIKKPCNGJ, fLBANJHADIM, out var MGCHOMNCHKJ);
				if (list2.Contains(MGCHOMNCHKJ))
				{
					list2.Remove(MGCHOMNCHKJ);
				}
			}
			if (cAHJKIGHPIA.LOAHGILLJIB == null)
			{
				continue;
			}
			foreach (GCENHIFKCIF item2 in cAHJKIGHPIA.LOAHGILLJIB.IHFKPLBOKOJ())
			{
				list3.Add(item2);
				KNMGGEGFHMM(item2, cAHJKIGHPIA.OFIIKKPCNGJ, fLBANJHADIM, out var MGCHOMNCHKJ2);
				if (list2.Contains(MGCHOMNCHKJ2))
				{
					list2.Remove(MGCHOMNCHKJ2);
				}
			}
			if (cAHJKIGHPIA.LOAHGILLJIB.GADMABPMALH != null && cAHJKIGHPIA.LOAHGILLJIB.GADMABPMALH.FDGBMNHFJAL == CMKDIEIPNIF)
			{
				DGFOPPHKBFN(cAHJKIGHPIA.LOAHGILLJIB, cAHJKIGHPIA.OFIIKKPCNGJ);
				MLDLDIOGMLD(cAHJKIGHPIA.LOAHGILLJIB, cAHJKIGHPIA.OFIIKKPCNGJ);
			}
			if (cAHJKIGHPIA.LOAHGILLJIB.GADMABPMALH != null)
			{
				FAAFMMCPNDE(cAHJKIGHPIA.LOAHGILLJIB, cAHJKIGHPIA.OFIIKKPCNGJ);
			}
		}
		MLMPNMMGHKM(JPBKFJGOIKG, list3);
		DBJCAMHALNP(list3);
		MMOIOGHJKBH(list3);
		EDDFNGAPBLD(list3);
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<GCENHIFKCIF>>.ReleaseGlobal(list3);
	}

	public bool IDMKMLFHEHI()
	{
		return EMKAKFGHGNL;
	}

	private void FAAFMMCPNDE(IFJCENJHPJC DAPABOGOEPI, long GFPOFFPJBCE)
	{
		if (GFPOFFPJBCE != DCMABPJDJHK)
		{
			return;
		}
		foreach (JAJPAGIEILM item in PKIHNBNKBFB(DAPABOGOEPI))
		{
			foreach (JMIFFHFICEO item2 in item.CPKAEMIMMKK)
			{
				ILFLMAMIKPN(item2.GPNEDNDNELJ, item);
			}
		}
		CLGLJKFIPMO(DAPABOGOEPI.GADMABPMALH, DAPABOGOEPI.GADMABPMALH.FDGBMNHFJAL);
		foreach (JAJPAGIEILM item3 in DAPABOGOEPI.ALBEAGNEHHG)
		{
			CLGLJKFIPMO(item3, DAPABOGOEPI.GADMABPMALH.FDGBMNHFJAL);
		}
	}

	private void LPGHBBNLIFA()
	{
		EHHIAPPPHGA = global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.BPNNBLKPKGL();
		AJLHMBIHHPP = global::CBJBMMNFNCJ<Dictionary<long, KNLFOJIAFEI>>.BPNNBLKPKGL();
		IJPOLMAAPCC = global::CBJBMMNFNCJ<Dictionary<long, bool>>.BPNNBLKPKGL();
	}

	private KNLFOJIAFEI KOMIHACAGCC(long IHCHOJFOAAJ)
	{
		KNLFOJIAFEI kNLFOJIAFEI = new KNLFOJIAFEI();
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(IHCHOJFOAAJ);
		kNLFOJIAFEI.GPNEDNDNELJ = IHCHOJFOAAJ;
		if (gEDOJPFMCMG != null)
		{
			kNLFOJIAFEI.FNLEFMLEHNK = gEDOJPFMCMG.FNLEFMLEHNK;
			kNLFOJIAFEI.GDINNFLFIBD = gEDOJPFMCMG.GDINNFLFIBD;
			kNLFOJIAFEI.JEPIDDBKLIN = gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ;
			kNLFOJIAFEI.FGEPKHPHEIM = gEDOJPFMCMG.BDILEKECPDO;
			kNLFOJIAFEI.KFEFKPKMNBF = gEDOJPFMCMG.KFEFKPKMNBF;
			kNLFOJIAFEI.HINKEHNBMFC = gEDOJPFMCMG.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.SpecialEnergy, false);
			kNLFOJIAFEI.DKKIMFPDBFC = gEDOJPFMCMG.IHJPDFHFHHD;
			kNLFOJIAFEI.LADOMFNPHAO = false;
			if (gEDOJPFMCMG.LGLBKLAMBEL != null)
			{
				foreach (KeyValuePair<BIHDIDKEHCB, int> item in gEDOJPFMCMG.LGLBKLAMBEL)
				{
					kNLFOJIAFEI.CKOIIDKOMCM(item.Key, item.Value);
				}
			}
			if (gEDOJPFMCMG is FEAOJHGABFL { ADOPBBLOAFE: { } aDOPBBLOAFE } && aDOPBBLOAFE.Length != 0)
			{
				kNLFOJIAFEI.BMIAHEKADNK = new int[aDOPBBLOAFE.Length];
				for (int i = 0; i < aDOPBBLOAFE.Length; i++)
				{
					kNLFOJIAFEI.BMIAHEKADNK[i] = aDOPBBLOAFE[i];
				}
			}
		}
		return kNLFOJIAFEI;
	}

	[IteratorStateMachine(typeof(KAJDIMNJIHD))]
	private static IEnumerable<JAJPAGIEILM> AOBAPDBOHFB(IFJCENJHPJC DAPABOGOEPI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KAJDIMNJIHD(-2)
		{
			_003C_003E3__skillInstancePb = DAPABOGOEPI
		};
	}

	private bool BPILEHJOEJO(long MGCHOMNCHKJ, List<GCENHIFKCIF> DGOLDGBGJMK)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MGCHOMNCHKJ);
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		hCMEGELGGDA.EEABDLONLCC(list);
		LOPBIAHANBK(list);
		foreach (GCENHIFKCIF item in DGOLDGBGJMK)
		{
			switch (item.BMNIEEOHEIA)
			{
			case GCENHIFKCIF.LOMKAGNKDEP.AddBuff:
			{
				EAEGOBPPEJE dataById2 = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(item.MGENFCLAJHM.MCECGOJNAPA);
				if (dataById2.OMNGFADIEGG && !list.Contains((int)dataById2.BJHIGAPDGBP))
				{
					list.Add((int)dataById2.BJHIGAPDGBP);
				}
				break;
			}
			case GCENHIFKCIF.LOMKAGNKDEP.RemoveBuff:
			{
				EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(item.LLKMDLBHLIO.MCECGOJNAPA);
				if (dataById.OMNGFADIEGG && list.Contains((int)dataById.BJHIGAPDGBP))
				{
					list.Remove((int)dataById.BJHIGAPDGBP);
				}
				break;
			}
			}
		}
		int count = list.Count;
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
		return count != 0;
	}

	private bool HMKMDKJLIMG(long MGCHOMNCHKJ, RepeatedField<GCENHIFKCIF> DGOLDGBGJMK)
	{
		if (DGOLDGBGJMK == null)
		{
			return true;
		}
		bool result = false;
		foreach (GCENHIFKCIF item in DGOLDGBGJMK)
		{
			if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.ModifyProperty && item.MGAFHOLJMJN.BMNIEEOHEIA != OFIPFCGNFJP.JAMPMFBCGBO.None && item.MGAFHOLJMJN.GPNEDNDNELJ == MGCHOMNCHKJ)
			{
				result = true;
			}
			else if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.RoleStageSideChanged && item.LMMBDNFJJBN.GPNEDNDNELJ == MGCHOMNCHKJ)
			{
				result = true;
			}
			else if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.RoleGridChanged && item.KNMJJKFLIBO.GPNEDNDNELJ == MGCHOMNCHKJ)
			{
				result = true;
			}
		}
		return result;
	}

	private void ILFLMAMIKPN(long MGCHOMNCHKJ, JAJPAGIEILM HAGGMIMCDEM)
	{
		LGKCHFJHBCM lGKCHFJHBCM = GDPFAFHJFJA(MGCHOMNCHKJ, OAONPMIMEJA: true);
		foreach (FNMEMOPNLLJ item in HAGGMIMCDEM.JIGJBMGEHKN)
		{
			lGKCHFJHBCM.HMKMDKJLIMG |= HMKMDKJLIMG(MGCHOMNCHKJ, item.DGHIFOILNPO);
			if (item.JNJMGPMMKMM == 48)
			{
				GDPFAFHJFJA(MGCHOMNCHKJ, OAONPMIMEJA: true).IIKLIGKJFEH = true;
			}
		}
	}

	public LGKCHFJHBCM GDPFAFHJFJA(long IHCHOJFOAAJ, bool OAONPMIMEJA = false)
	{
		if (EHHIAPPPHGA.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		if (OAONPMIMEJA)
		{
			LGKCHFJHBCM lGKCHFJHBCM = OCELLAIFIAG(IHCHOJFOAAJ);
			EHHIAPPPHGA.Add(IHCHOJFOAAJ, lGKCHFJHBCM);
			return lGKCHFJHBCM;
		}
		return null;
	}

	private void CLGLJKFIPMO(JAJPAGIEILM HAGGMIMCDEM, uint FAMHNPEIEFP)
	{
		if (FAMHNPEIEFP != CMKDIEIPNIF)
		{
			return;
		}
		JFMJPOGGDGO jFMJPOGGDGO = HAGGMIMCDEM.AKMIHLBIKOH;
		if (!DMBJNNFCGDK.ContainsKey(HAGGMIMCDEM.FDGBMNHFJAL))
		{
			if (jFMJPOGGDGO != null)
			{
				DMBJNNFCGDK.Add(HAGGMIMCDEM.FDGBMNHFJAL, new MADPBOMAJEK((byte)jFMJPOGGDGO.ILFGOGHHKPC, ValueTuple.Create(jFMJPOGGDGO.NNBNDJMKHAB, jFMJPOGGDGO.AMDKJLOOHGE, jFMJPOGGDGO.BIAGGPLPPIC, jFMJPOGGDGO.ICNBGCCJDIB)));
			}
			else
			{
				DMBJNNFCGDK.Add(HAGGMIMCDEM.FDGBMNHFJAL, new MADPBOMAJEK(0, ValueTuple.Create(0, 0, 0, 0)));
			}
		}
	}

	public LGKCHFJHBCM OCELLAIFIAG(long IHCHOJFOAAJ)
	{
		return new LGKCHFJHBCM();
	}

	public IReadOnlyList<GGIAAFEAFKI> PBAKCBIMNCD()
	{
		return PNFJJMNHJIM?.LOAHGILLJIB?.FNKCBFDDJNN;
	}

	private void ICBDPBBKAGK(long MGCHOMNCHKJ, JAJPAGIEILM HAGGMIMCDEM)
	{
		LGKCHFJHBCM lGKCHFJHBCM = GDPFAFHJFJA(MGCHOMNCHKJ, OAONPMIMEJA: true);
		lGKCHFJHBCM.BGNGHDPGLFL = ((lGKCHFJHBCM.BGNGHDPGLFL == 0) ? HAGGMIMCDEM.KBOAENIGFPA : lGKCHFJHBCM.BGNGHDPGLFL);
		lGKCHFJHBCM.HHCCPINIOMA = ((lGKCHFJHBCM.HHCCPINIOMA == 0) ? HAGGMIMCDEM.ELJOPMMGKAH : lGKCHFJHBCM.HHCCPINIOMA);
	}

	public KNLFOJIAFEI BPICINGCFAP(long IHCHOJFOAAJ, bool OAONPMIMEJA = false)
	{
		if (AJLHMBIHHPP.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		if (OAONPMIMEJA)
		{
			KNLFOJIAFEI kNLFOJIAFEI = KOMIHACAGCC(IHCHOJFOAAJ);
			AJLHMBIHHPP.Add(IHCHOJFOAAJ, kNLFOJIAFEI);
			return kNLFOJIAFEI;
		}
		return null;
	}

	public OCIDIOBLPKB(long MGCHOMNCHKJ, uint GMBJNEACJLN, uint HNHGFJPMGOL)
	{
		DCMABPJDJHK = MGCHOMNCHKJ;
		IBDFAEDKDFD = GMBJNEACJLN;
		CMKDIEIPNIF = HNHGFJPMGOL;
		LPGHBBNLIFA();
	}

	private void MLMPNMMGHKM(OCILIOLDNBI JPBKFJGOIKG, List<GCENHIFKCIF> DGOLDGBGJMK)
	{
		foreach (KeyValuePair<long, KNLFOJIAFEI> item in AJLHMBIHHPP)
		{
			HMMODFDAJNB(item.Key, item.Value, JPBKFJGOIKG, DGOLDGBGJMK);
		}
	}

	private void MMOIOGHJKBH(List<GCENHIFKCIF> DGOLDGBGJMK)
	{
		if (DGOLDGBGJMK == null)
		{
			return;
		}
		foreach (GCENHIFKCIF item in DGOLDGBGJMK)
		{
			switch (item.BMNIEEOHEIA)
			{
			case GCENHIFKCIF.LOMKAGNKDEP.AddBuff:
			{
				DNIKLFOGMDC dNIKLFOGMDC = item.MGENFCLAJHM;
				long key = dNIKLFOGMDC.GPNEDNDNELJ;
				if (AJLHMBIHHPP.TryGetValue(key, out var value2))
				{
					value2.FJGCIBBAJMA(dNIKLFOGMDC.MCECGOJNAPA, dNIKLFOGMDC.OLGAMPAGFCE, dNIKLFOGMDC.NGPABPFGPOL);
				}
				break;
			}
			case GCENHIFKCIF.LOMKAGNKDEP.ModifyBuff:
			{
				JOMCKGIONKA jOMCKGIONKA = item.FJPFDLKGNOA;
				long num2 = jOMCKGIONKA.GPNEDNDNELJ;
				if (AJLHMBIHHPP.TryGetValue(num2, out var value3))
				{
					int jDIOPLGDMBD2 = jOMCKGIONKA.MCECGOJNAPA;
					FPJOLKOMCBK oKMABFADNIH2 = KNJGMHBILAP(num2, jDIOPLGDMBD2);
					value3.FJGCIBBAJMA(jDIOPLGDMBD2, oKMABFADNIH2, jOMCKGIONKA.NGPABPFGPOL);
				}
				break;
			}
			case GCENHIFKCIF.LOMKAGNKDEP.RemoveBuff:
			{
				KHFIEJLOHFK kHFIEJLOHFK = item.LLKMDLBHLIO;
				long num = kHFIEJLOHFK.GPNEDNDNELJ;
				if (AJLHMBIHHPP.TryGetValue(num, out var value))
				{
					int jDIOPLGDMBD = kHFIEJLOHFK.MCECGOJNAPA;
					FPJOLKOMCBK oKMABFADNIH = KNJGMHBILAP(num, jDIOPLGDMBD);
					value.FJGCIBBAJMA(jDIOPLGDMBD, oKMABFADNIH, 0);
				}
				break;
			}
			}
		}
	}

	public bool LPCCKPFEFFD(long IHCHOJFOAAJ)
	{
		if (IJPOLMAAPCC.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return false;
	}

	private void LOPBIAHANBK(List<int> EJPEBFLLLEB)
	{
		for (int num = EJPEBFLLLEB.Count - 1; num >= 0; num--)
		{
			if (!LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(EJPEBFLLLEB.get_Item(num)).OMNGFADIEGG)
			{
				EJPEBFLLLEB.Remove(EJPEBFLLLEB.get_Item(num));
			}
		}
	}

	public void KNMGGEGFHMM(GCENHIFKCIF NOKEFCCMOLA, long GFPOFFPJBCE, uint FLBANJHADIM, out long MGCHOMNCHKJ)
	{
		MGCHOMNCHKJ = 0L;
		switch (NOKEFCCMOLA.BMNIEEOHEIA)
		{
		case GCENHIFKCIF.LOMKAGNKDEP.RemoveGridCover:
		{
			OEHPBEFKFCG oEHPBEFKFCG = NOKEFCCMOLA.PJAINHGMKCI;
			if (!IJPOLMAAPCC.ContainsKey(oEHPBEFKFCG.GPNEDNDNELJ))
			{
				IJPOLMAAPCC.Add(oEHPBEFKFCG.GPNEDNDNELJ, value: true);
			}
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.ModifyProperty:
		{
			OFIPFCGNFJP oFIPFCGNFJP = NOKEFCCMOLA.MGAFHOLJMJN;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(oFIPFCGNFJP.GPNEDNDNELJ, OAONPMIMEJA: true);
			MGCHOMNCHKJ = oFIPFCGNFJP.GPNEDNDNELJ;
			kNLFOJIAFEI.MGAFHOLJMJN((DevelopProperty)oFIPFCGNFJP.NLCEOGLCJCH, oFIPFCGNFJP.PNLGLJCACPE);
			switch (oFIPFCGNFJP.BMNIEEOHEIA)
			{
			case OFIPFCGNFJP.JAMPMFBCGBO.HurtInfo:
				if (GFPOFFPJBCE == DCMABPJDJHK)
				{
					LGKCHFJHBCM lGKCHFJHBCM = GDPFAFHJFJA(MGCHOMNCHKJ, OAONPMIMEJA: true);
					KJHFGPHIHIJ kJHFGPHIHIJ = oFIPFCGNFJP.IHGKODKFHHO;
					GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(FLBANJHADIM, ignoreEmpty: true);
					if (kJHFGPHIHIJ.MGAFKFLJDMH && (dataById == null || !dataById.FEAOBHEJDDM))
					{
						lGKCHFJHBCM.COCDDNACICJ = ((lGKCHFJHBCM.COCDDNACICJ <= 0f) ? ((float)kJHFGPHIHIJ.DCNDNCLKCBF) : lGKCHFJHBCM.COCDDNACICJ);
						lGKCHFJHBCM.FLLOMKBBOEK = ((lGKCHFJHBCM.FLLOMKBBOEK <= 0f) ? ((float)kJHFGPHIHIJ.CMBHLJEKEHO) : lGKCHFJHBCM.FLLOMKBBOEK);
						lGKCHFJHBCM.OEDJHNMOJEC = ((lGKCHFJHBCM.OEDJHNMOJEC <= 0) ? kJHFGPHIHIJ.AADGPANIIBG : lGKCHFJHBCM.OEDJHNMOJEC);
						lGKCHFJHBCM.OFHHGMAHFGC(kJHFGPHIHIJ.PBHDLCJGCOF);
					}
				}
				else
				{
					BPICINGCFAP(GFPOFFPJBCE, OAONPMIMEJA: true);
				}
				break;
			case OFIPFCGNFJP.JAMPMFBCGBO.HealInfo:
				GDPFAFHJFJA(MGCHOMNCHKJ, OAONPMIMEJA: true);
				break;
			}
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.RoleGridChanged:
		{
			CFBKDMOKOMI cFBKDMOKOMI = NOKEFCCMOLA.KNMJJKFLIBO;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(cFBKDMOKOMI.GPNEDNDNELJ, OAONPMIMEJA: true);
			MGCHOMNCHKJ = cFBKDMOKOMI.GPNEDNDNELJ;
			kNLFOJIAFEI.NEJMONNNEGM(NOKEFCCMOLA.KNMJJKFLIBO.BHJFHKNNFHO);
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.Dead:
		{
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(NOKEFCCMOLA.DHBMJMFFEKP.GPNEDNDNELJ, OAONPMIMEJA: true);
			kNLFOJIAFEI.LADOMFNPHAO = true;
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.ModifyShieldValueInfo:
		{
			GMLHOAHBIPB gMLHOAHBIPB = NOKEFCCMOLA.JJOANOIFMOM;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(gMLHOAHBIPB.GGCNAAFDMME, OAONPMIMEJA: true);
			kNLFOJIAFEI.CKOIIDKOMCM((BIHDIDKEHCB)gMLHOAHBIPB.HFGLBPFJAHK, gMLHOAHBIPB.PNLGLJCACPE);
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.ElementWeakUpgrade:
		{
			FNHCCGEKLNN fNHCCGEKLNN = NOKEFCCMOLA.PHMMPOAPDGL;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(fNHCCGEKLNN.HBLLANIANHO, OAONPMIMEJA: true);
			{
				foreach (KeyValuePair<int, int> item in fNHCCGEKLNN.IGBKEHKKDMN)
				{
					kNLFOJIAFEI.DPKCKJPOADD(item.Key, item.Value);
				}
				break;
			}
		}
		case GCENHIFKCIF.LOMKAGNKDEP.BulletWeakUpgrade:
		{
			NMIEKLKLPKE nMIEKLKLPKE = NOKEFCCMOLA.FGGKIGOEOPP;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(nMIEKLKLPKE.HBLLANIANHO, OAONPMIMEJA: true);
			{
				foreach (KeyValuePair<int, int> item2 in nMIEKLKLPKE.GBKDNNODHLH)
				{
					kNLFOJIAFEI.JMFDHAJAFDK(item2.Key, item2.Value);
				}
				break;
			}
		}
		case GCENHIFKCIF.LOMKAGNKDEP.MagicFieldElementApply:
		{
			PPNENCOFKBA pPNENCOFKBA = NOKEFCCMOLA.FDOKEFINAMA;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(pPNENCOFKBA.GGCNAAFDMME, OAONPMIMEJA: true);
			kNLFOJIAFEI.BMBLHGHAKLE(NJHOOKGFIDN: true, pPNENCOFKBA.LLBBONIKJLL, pPNENCOFKBA.BGNGHDPGLFL);
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.MagicFieldElementRemove:
		{
			OBBPHDKBDAF oBBPHDKBDAF = NOKEFCCMOLA.LKJDJPCIKOO;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(oBBPHDKBDAF.GGCNAAFDMME, OAONPMIMEJA: true);
			kNLFOJIAFEI.BMBLHGHAKLE(NJHOOKGFIDN: false, oBBPHDKBDAF.LLBBONIKJLL, oBBPHDKBDAF.BGNGHDPGLFL);
			break;
		}
		case GCENHIFKCIF.LOMKAGNKDEP.AbilitySlotCharge:
		{
			DHANCALJHHC dHANCALJHHC = NOKEFCCMOLA.BMIAHEKADNK;
			KNLFOJIAFEI kNLFOJIAFEI = BPICINGCFAP(dHANCALJHHC.HDNOFLPMLOE, OAONPMIMEJA: true);
			kNLFOJIAFEI.HOCBOBECAFG(dHANCALJHHC.DMNFLGOJGPC, dHANCALJHHC.DNKINNAGKKE);
			break;
		}
		}
	}

	public Dictionary<uint, MADPBOMAJEK> AAADELLOIKE()
	{
		return DMBJNNFCGDK;
	}

	private static bool PMNBAHFIOLA(JMIFFHFICEO CCIMMDPDEGO)
	{
		switch ((KJJGJOKJEMG)CCIMMDPDEGO.NLCEOGLCJCH)
		{
		case KJJGJOKJEMG.eRole:
		case KJJGJOKJEMG.eGridCover:
		case KJJGJOKJEMG.eBodyPart:
			return true;
		default:
			return false;
		}
	}

	[CompilerGenerated]
	internal static FPJOLKOMCBK KNJGMHBILAP(long MGCHOMNCHKJ, int JDIOPLGDMBD)
	{
		return Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MGCHOMNCHKJ)?.JLDFADONOKJ(JDIOPLGDMBD);
	}

	private void HMMODFDAJNB(long MGCHOMNCHKJ, KNLFOJIAFEI GJDBMFBMHBB, OCILIOLDNBI JPBKFJGOIKG, List<GCENHIFKCIF> DGOLDGBGJMK)
	{
		bool flag = false;
		ulong aFAJCAIAFPN = 0uL;
		uint kKADNMJJGNA = 0u;
		List<long> list = null;
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MGCHOMNCHKJ);
		if (hCMEGELGGDA == null)
		{
			return;
		}
		foreach (CAHJKIGHPIA item in JPBKFJGOIKG.DIGNIMLKPLN)
		{
			IFJCENJHPJC iFJCENJHPJC = item.LOAHGILLJIB;
			if (iFJCENJHPJC == null || iFJCENJHPJC.GADMABPMALH == null)
			{
				continue;
			}
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(iFJCENJHPJC.GADMABPMALH.FDGBMNHFJAL);
			HCMEGELGGDA hCMEGELGGDA2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item.OFIIKKPCNGJ);
			if (PNFJJMNHJIM == null)
			{
				continue;
			}
			if (item.MOIMKODEHOC >= PNFJJMNHJIM.LOAHGILLJIB.GPNEDNDNELJ && item.OFIIKKPCNGJ == MGCHOMNCHKJ && (((dataById.LCHEENAAGGA >> 27) & 1) == 1 || ((dataById.LCHEENAAGGA >> 28) & 1) == 1 || ((dataById.LCHEENAAGGA >> 32) & 1) == 1 || ((dataById.LCHEENAAGGA >> 36) & 1) == 1) && hCMEGELGGDA2 != null && iFJCENJHPJC.FFLPOHGNOJL)
			{
				flag = true;
				aFAJCAIAFPN = dataById.LCHEENAAGGA;
				if (list == null)
				{
					list = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
				}
				foreach (JAJPAGIEILM item2 in AOBAPDBOHFB(iFJCENJHPJC))
				{
					foreach (JMIFFHFICEO item3 in item2.CPKAEMIMMKK)
					{
						if (PMNBAHFIOLA(item3))
						{
							list.Add(item3.GPNEDNDNELJ);
						}
					}
				}
			}
			else if (!hCMEGELGGDA.ABNKINHJJGO && item.MOIMKODEHOC >= PNFJJMNHJIM.LOAHGILLJIB.GPNEDNDNELJ && hCMEGELGGDA2 != null && iFJCENJHPJC.FFLPOHGNOJL)
			{
				if ((dataById.LCHEENAAGGA & 1) != 1 || item.OFIIKKPCNGJ != MGCHOMNCHKJ)
				{
					continue;
				}
				flag = true;
				aFAJCAIAFPN = dataById.LCHEENAAGGA;
				if (list == null)
				{
					list = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
				}
				foreach (JAJPAGIEILM item4 in AOBAPDBOHFB(iFJCENJHPJC))
				{
					foreach (JMIFFHFICEO item5 in item4.CPKAEMIMMKK)
					{
						if (PMNBAHFIOLA(item5))
						{
							list.Add(item5.GPNEDNDNELJ);
						}
					}
				}
			}
			else if (item.OFIIKKPCNGJ == MGCHOMNCHKJ && (dataById.GEGFPOOFMCO.INPBCOFFDBE & 2) != 0)
			{
				kKADNMJJGNA = dataById.BJHIGAPDGBP;
			}
		}
		GJDBMFBMHBB.JOEHCBDOCIB = flag;
		GJDBMFBMHBB.KAJHAJDJJJN = (flag ? list : null);
		GJDBMFBMHBB.AFAJCAIAFPN = aFAJCAIAFPN;
		GJDBMFBMHBB.BPILEHJOEJO = BPILEHJOEJO(MGCHOMNCHKJ, DGOLDGBGJMK);
		GJDBMFBMHBB.KKADNMJJGNA = kKADNMJJGNA;
	}
}
