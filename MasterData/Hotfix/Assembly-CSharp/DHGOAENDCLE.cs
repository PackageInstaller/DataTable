using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class DHGOAENDCLE
{
	private class DAKGAFDDBEB : AAAJCPJMFMI, IEnumerable<HBLOAPNMMHD>, IEnumerable
	{
		private JAJPAGIEILM PCCOADKMDPB;

		public int PLOJGEPEHHL => PCCOADKMDPB.CPKAEMIMMKK.Count;

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public IEnumerator<HBLOAPNMMHD> GetEnumerator()
		{
			foreach (JMIFFHFICEO item in PCCOADKMDPB.CPKAEMIMMKK)
			{
				yield return new HBLOAPNMMHD(item);
			}
		}

		public DAKGAFDDBEB(JAJPAGIEILM DMLAAAJAFLL)
		{
			PCCOADKMDPB = DMLAAAJAFLL;
		}
	}

	private class MOKALIHDKDL : AAAJCPJMFMI, IEnumerable<HBLOAPNMMHD>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class MBAPIENOKJJ : IEnumerator<HBLOAPNMMHD>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private HBLOAPNMMHD _003C_003E2__current;

			public MOKALIHDKDL _003C_003E4__this;

			private IEnumerator<JMIFFHFICEO> _003C_003E7__wrap1;

			private IEnumerator<JAJPAGIEILM> _003C_003E7__wrap2;

			HBLOAPNMMHD IEnumerator<HBLOAPNMMHD>.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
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

			private void HLPHENMKAMD()
			{
				_003C_003E1__state = -4;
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

			private bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					MOKALIHDKDL mOKALIHDKDL = _003C_003E4__this;
					switch (num)
					{
					default:
						return false;
					case 0:
						_003C_003E1__state = -1;
						_003C_003E7__wrap1 = mOKALIHDKDL.PCCOADKMDPB.GADMABPMALH.CPKAEMIMMKK.GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_0081;
					case 1:
						_003C_003E1__state = -3;
						goto IL_0081;
					case 2:
						{
							_003C_003E1__state = -5;
							goto IL_0111;
						}
						IL_0081:
						if (_003C_003E7__wrap1.MoveNext())
						{
							JMIFFHFICEO current = _003C_003E7__wrap1.Current;
							_003C_003E2__current = new HBLOAPNMMHD(current);
							_003C_003E1__state = 1;
							return true;
						}
						CFLOAMBEKHM();
						_003C_003E7__wrap1 = null;
						_003C_003E7__wrap2 = mOKALIHDKDL.PCCOADKMDPB.ALBEAGNEHHG.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_012b;
						IL_012b:
						if (_003C_003E7__wrap2.MoveNext())
						{
							JAJPAGIEILM current2 = _003C_003E7__wrap2.Current;
							_003C_003E7__wrap1 = current2.CPKAEMIMMKK.GetEnumerator();
							_003C_003E1__state = -5;
							goto IL_0111;
						}
						LPPHLEGPGFA();
						_003C_003E7__wrap2 = null;
						return false;
						IL_0111:
						if (_003C_003E7__wrap1.MoveNext())
						{
							JMIFFHFICEO current3 = _003C_003E7__wrap1.Current;
							_003C_003E2__current = new HBLOAPNMMHD(current3);
							_003C_003E1__state = 2;
							return true;
						}
						HLPHENMKAMD();
						_003C_003E7__wrap1 = null;
						goto IL_012b;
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
			public MBAPIENOKJJ(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			private void CFLOAMBEKHM()
			{
				_003C_003E1__state = -1;
				if (_003C_003E7__wrap1 != null)
				{
					_003C_003E7__wrap1.Dispose();
				}
			}
		}

		private readonly NKHLABCOKNA PCCOADKMDPB;

		public int PLOJGEPEHHL
		{
			get
			{
				int num = PCCOADKMDPB.GADMABPMALH.CPKAEMIMMKK.Count;
				foreach (JAJPAGIEILM item in PCCOADKMDPB.ALBEAGNEHHG)
				{
					num += item.CPKAEMIMMKK.Count;
				}
				return num;
			}
		}

		public MOKALIHDKDL(NKHLABCOKNA DMLAAAJAFLL)
		{
			PCCOADKMDPB = DMLAAAJAFLL;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		[IteratorStateMachine(typeof(MBAPIENOKJJ))]
		public IEnumerator<HBLOAPNMMHD> GetEnumerator()
		{
			//yield-return decompiler failed: Could not find currentField
			return new MBAPIENOKJJ(0)
			{
				_003C_003E4__this = this
			};
		}
	}

	[CompilerGenerated]
	private sealed class OCFKGFMPKND : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private PDIGOCPAIDE chargeThroughResult;

		public PDIGOCPAIDE _003C_003E3__chargeThroughResult;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)/*Error near IL_0002: ldloc 0 (out-of-bounds)*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)/*Error near IL_0002: ldloc 0 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OCFKGFMPKND(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			OCFKGFMPKND oCFKGFMPKND;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				oCFKGFMPKND = this;
			}
			else
			{
				oCFKGFMPKND = new OCFKGFMPKND(0);
			}
			oCFKGFMPKND.chargeThroughResult = _003C_003E3__chargeThroughResult;
			return oCFKGFMPKND;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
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
					_003C_003E7__wrap1 = chargeThroughResult.BPAMDEBIHLO.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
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

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}
	}

	[CompilerGenerated]
	private sealed class NCHPGCPHNCL : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private PBNNMNLLBDO displacementResult;

		public PBNNMNLLBDO _003C_003E3__displacementResult;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)/*Error near IL_0004: Stack underflow*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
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
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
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
		public NCHPGCPHNCL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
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
					_003C_003E7__wrap1 = displacementResult.BPAMDEBIHLO.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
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
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			NCHPGCPHNCL nCHPGCPHNCL;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				nCHPGCPHNCL = this;
			}
			else
			{
				nCHPGCPHNCL = new NCHPGCPHNCL(0);
			}
			nCHPGCPHNCL.displacementResult = _003C_003E3__displacementResult;
			return nCHPGCPHNCL;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class DJENAEAKHGH : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private AGDAOKGJLOM chargeResult;

		public AGDAOKGJLOM _003C_003E3__chargeResult;

		private IEnumerator<PDIGOCPAIDE> _003C_003E7__wrap1;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap2;

		private IEnumerator<PBNNMNLLBDO> _003C_003E7__wrap3;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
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
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private void LKPDENBADFK()
		{
			_003C_003E1__state = -6;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private void HLPHENMKAMD()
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
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = chargeResult.LGJKMGFNMMA.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00b5;
				case 1:
					_003C_003E1__state = -4;
					goto IL_009b;
				case 2:
					_003C_003E1__state = -5;
					goto IL_011a;
				case 3:
					{
						_003C_003E1__state = -7;
						goto IL_01a5;
					}
					IL_00b5:
					if (_003C_003E7__wrap1.MoveNext())
					{
						PDIGOCPAIDE current = _003C_003E7__wrap1.Current;
						_003C_003E7__wrap2 = current.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_009b;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap2 = chargeResult.BCCCLNIGICL.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_011a;
					IL_01a5:
					if (_003C_003E7__wrap2.MoveNext())
					{
						GCENHIFKCIF current2 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 3;
						return true;
					}
					LKPDENBADFK();
					_003C_003E7__wrap2 = null;
					goto IL_01bf;
					IL_011a:
					if (_003C_003E7__wrap2.MoveNext())
					{
						GCENHIFKCIF current3 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 2;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap3 = chargeResult.EOOHBHDPOND.GetEnumerator();
					_003C_003E1__state = -6;
					goto IL_01bf;
					IL_009b:
					if (_003C_003E7__wrap2.MoveNext())
					{
						GCENHIFKCIF current4 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current4;
						_003C_003E1__state = 1;
						return true;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					goto IL_00b5;
					IL_01bf:
					if (_003C_003E7__wrap3.MoveNext())
					{
						PBNNMNLLBDO current5 = _003C_003E7__wrap3.Current;
						_003C_003E7__wrap2 = current5.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -7;
						goto IL_01a5;
					}
					KIKNPGLNOMG();
					_003C_003E7__wrap3 = null;
					return false;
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

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			DJENAEAKHGH dJENAEAKHGH;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				dJENAEAKHGH = this;
			}
			else
			{
				dJENAEAKHGH = new DJENAEAKHGH(0);
			}
			dJENAEAKHGH.chargeResult = _003C_003E3__chargeResult;
			return dJENAEAKHGH;
		}

		private void KIKNPGLNOMG()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -4:
			case -3:
			case 1:
				try
				{
					if (num != -4 && num != 1)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LPPHLEGPGFA();
					}
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -5:
			case 2:
				try
				{
					break;
				}
				finally
				{
					HLPHENMKAMD();
				}
			case -7:
			case -6:
			case 3:
				try
				{
					if (num != -7 && num != 3)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LKPDENBADFK();
					}
				}
				finally
				{
					KIKNPGLNOMG();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		[DebuggerHidden]
		public DJENAEAKHGH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}
	}

	[CompilerGenerated]
	private sealed class OMEGGJEAKPJ : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private NCBFPNABIOG movementResult;

		public NCBFPNABIOG _003C_003E3__movementResult;

		private IEnumerator<PBNNMNLLBDO> _003C_003E7__wrap1;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap2;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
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
				throw /*Error near IL_0003: Stack underflow*/;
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

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_0089;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = movementResult.BPAMDEBIHLO.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00a3;
				IL_0089:
				if (_003C_003E7__wrap2.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = null;
				goto IL_00a3;
				IL_00a3:
				if (_003C_003E7__wrap1.MoveNext())
				{
					PBNNMNLLBDO current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.IHFKPLBOKOJ().GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0089;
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
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			OMEGGJEAKPJ oMEGGJEAKPJ;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				oMEGGJEAKPJ = this;
			}
			else
			{
				oMEGGJEAKPJ = new OMEGGJEAKPJ(0);
			}
			oMEGGJEAKPJ.movementResult = _003C_003E3__movementResult;
			return oMEGGJEAKPJ;
		}

		[DebuggerHidden]
		public OMEGGJEAKPJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					LPPHLEGPGFA();
				}
			}
			finally
			{
				CFLOAMBEKHM();
			}
		}
	}

	[CompilerGenerated]
	private sealed class CNIIELHKFME : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private FNMEMOPNLLJ sourceResult;

		public FNMEMOPNLLJ _003C_003E3__sourceResult;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		private IEnumerator<PBNNMNLLBDO> _003C_003E7__wrap2;

		private IEnumerator<NHCDBDGHMLG> _003C_003E7__wrap3;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/)))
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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private unsafe void LPPHLEGPGFA()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)(*(float*)(nint)/*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Not a type handle*/;
		}

		private unsafe void CFLOAMBEKHM()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)(*(float*)(nint)/*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Not a type handle*/;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		private void LKPDENBADFK()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[DebuggerHidden]
		public CNIIELHKFME(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			CNIIELHKFME cNIIELHKFME;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				cNIIELHKFME = this;
			}
			else
			{
				cNIIELHKFME = new CNIIELHKFME(0);
			}
			cNIIELHKFME.sourceResult = _003C_003E3__sourceResult;
			return cNIIELHKFME;
		}

		private void HLPHENMKAMD()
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
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -6:
			case -5:
			case 3:
				try
				{
					if (num != -6 && num != 3)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						KIKNPGLNOMG();
					}
				}
				finally
				{
					HLPHENMKAMD();
				}
			case -8:
			case -7:
			case 4:
				try
				{
					if (num != -8 && num != 4)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LPCIKIIAIEC();
					}
				}
				finally
				{
					LKPDENBADFK();
				}
			case -2:
			case -1:
			case 0:
				break;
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
					_003C_003E7__wrap1 = sourceResult.DGHIFOILNPO.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0078;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0078;
				case 2:
					_003C_003E1__state = -4;
					goto IL_00ed;
				case 3:
					_003C_003E1__state = -6;
					goto IL_0190;
				case 4:
					{
						_003C_003E1__state = -8;
						goto IL_024a;
					}
					IL_0078:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					if (sourceResult.LLPBAEMMHKK != null)
					{
						_003C_003E7__wrap1 = sourceResult.LLPBAEMMHKK.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_00ed;
					}
					goto IL_0107;
					IL_024a:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current2 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 4;
						return true;
					}
					LPCIKIIAIEC();
					_003C_003E7__wrap1 = null;
					goto IL_0264;
					IL_0190:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current3 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 3;
						return true;
					}
					KIKNPGLNOMG();
					_003C_003E7__wrap1 = null;
					goto IL_01aa;
					IL_00ed:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current4 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current4;
						_003C_003E1__state = 2;
						return true;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap1 = null;
					goto IL_0107;
					IL_0264:
					if (_003C_003E7__wrap3.MoveNext())
					{
						NHCDBDGHMLG current5 = _003C_003E7__wrap3.Current;
						_003C_003E7__wrap1 = current5.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -8;
						goto IL_024a;
					}
					LKPDENBADFK();
					_003C_003E7__wrap3 = null;
					break;
					IL_0107:
					if (sourceResult.EECGLANFGAP != null)
					{
						_003C_003E7__wrap2 = sourceResult.EECGLANFGAP.BPAMDEBIHLO.GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_01aa;
					}
					goto IL_01c4;
					IL_01c4:
					if (sourceResult.DLHONEBEKMH == null)
					{
						break;
					}
					_003C_003E7__wrap3 = sourceResult.DLHONEBEKMH.BPAMDEBIHLO.GetEnumerator();
					_003C_003E1__state = -7;
					goto IL_0264;
					IL_01aa:
					if (_003C_003E7__wrap2.MoveNext())
					{
						PBNNMNLLBDO current6 = _003C_003E7__wrap2.Current;
						_003C_003E7__wrap1 = current6.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -6;
						goto IL_0190;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap2 = null;
					goto IL_01c4;
				}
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

		private void KIKNPGLNOMG()
		{
			_003C_003E1__state = -5;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		private void LPCIKIIAIEC()
		{
			_003C_003E1__state = -7;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class NBIOMHBLJNB : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private JAJPAGIEILM skillResult;

		public JAJPAGIEILM _003C_003E3__skillResult;

		private IEnumerator<FNMEMOPNLLJ> _003C_003E7__wrap1;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap2;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)unchecked((uint)(int)/*Error near IL_0003: Stack underflow*/)))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)unchecked((uint)(int)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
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
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_0089;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = skillResult.JIGJBMGEHKN.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00a3;
				IL_0089:
				if (_003C_003E7__wrap2.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = null;
				goto IL_00a3;
				IL_00a3:
				if (_003C_003E7__wrap1.MoveNext())
				{
					FNMEMOPNLLJ current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.IHFKPLBOKOJ().GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0089;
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
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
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

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					LPPHLEGPGFA();
				}
			}
			finally
			{
				CFLOAMBEKHM();
			}
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			NBIOMHBLJNB nBIOMHBLJNB;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				nBIOMHBLJNB = this;
			}
			else
			{
				nBIOMHBLJNB = new NBIOMHBLJNB(0);
			}
			nBIOMHBLJNB.skillResult = _003C_003E3__skillResult;
			return nBIOMHBLJNB;
		}

		[DebuggerHidden]
		public NBIOMHBLJNB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}
	}

	[CompilerGenerated]
	private sealed class HOFMJJKLANP : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private GGIAAFEAFKI volleySkill;

		public GGIAAFEAFKI _003C_003E3__volleySkill;

		private IEnumerator<FNMEMOPNLLJ> _003C_003E7__wrap1;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap2;

		private IEnumerator<JAJPAGIEILM> _003C_003E7__wrap3;

		unsafe GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)Unsafe.Read<object>(unchecked((void*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)Unsafe.Read<object>(unchecked((void*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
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
					if (volleySkill.GADMABPMALH != null)
					{
						_003C_003E7__wrap1 = volleySkill.GADMABPMALH.JIGJBMGEHKN.GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_00c6;
					}
					goto IL_00e0;
				case 1:
					_003C_003E1__state = -4;
					goto IL_00ac;
				case 2:
					{
						_003C_003E1__state = -6;
						goto IL_0151;
					}
					IL_00c6:
					if (_003C_003E7__wrap1.MoveNext())
					{
						FNMEMOPNLLJ current = _003C_003E7__wrap1.Current;
						_003C_003E7__wrap2 = current.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_00ac;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					goto IL_00e0;
					IL_00e0:
					_003C_003E7__wrap3 = volleySkill.ALBEAGNEHHG.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_016b;
					IL_016b:
					if (_003C_003E7__wrap3.MoveNext())
					{
						JAJPAGIEILM current2 = _003C_003E7__wrap3.Current;
						_003C_003E7__wrap2 = current2.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -6;
						goto IL_0151;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap3 = null;
					return false;
					IL_00ac:
					if (_003C_003E7__wrap2.MoveNext())
					{
						GCENHIFKCIF current3 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 1;
						return true;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					goto IL_00c6;
					IL_0151:
					if (_003C_003E7__wrap2.MoveNext())
					{
						GCENHIFKCIF current4 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current4;
						_003C_003E1__state = 2;
						return true;
					}
					KIKNPGLNOMG();
					_003C_003E7__wrap2 = null;
					goto IL_016b;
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
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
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

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private void HLPHENMKAMD()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			HOFMJJKLANP hOFMJJKLANP;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				hOFMJJKLANP = this;
			}
			else
			{
				hOFMJJKLANP = new HOFMJJKLANP(0);
			}
			hOFMJJKLANP.volleySkill = _003C_003E3__volleySkill;
			return hOFMJJKLANP;
		}

		private void KIKNPGLNOMG()
		{
			_003C_003E1__state = -5;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		public HOFMJJKLANP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -4:
			case -3:
			case 1:
				try
				{
					if (num != -4 && num != 1)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LPPHLEGPGFA();
					}
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -6:
			case -5:
			case 2:
				try
				{
					if (num != -6 && num != 2)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						KIKNPGLNOMG();
					}
				}
				finally
				{
					HLPHENMKAMD();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}
	}

	[CompilerGenerated]
	private sealed class CCCNCBNFIFH : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IFJCENJHPJC skillInstance;

		public IFJCENJHPJC _003C_003E3__skillInstance;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		private IEnumerator<FNMEMOPNLLJ> _003C_003E7__wrap2;

		private IEnumerator<JAJPAGIEILM> _003C_003E7__wrap3;

		private IEnumerator<GGIAAFEAFKI> _003C_003E7__wrap4;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)unchecked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)))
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
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)unchecked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			CCCNCBNFIFH cCCNCBNFIFH;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				cCCNCBNFIFH = this;
			}
			else
			{
				cCCNCBNFIFH = new CCCNCBNFIFH(0);
			}
			cCCNCBNFIFH.skillInstance = _003C_003E3__skillInstance;
			return cCCNCBNFIFH;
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
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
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
					_003C_003E7__wrap1 = skillInstance.KDBMOGBEMLH.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_007c;
				case 1:
					_003C_003E1__state = -3;
					goto IL_007c;
				case 2:
					_003C_003E1__state = -5;
					goto IL_011d;
				case 3:
					_003C_003E1__state = -7;
					goto IL_01c5;
				case 4:
					_003C_003E1__state = -8;
					goto IL_0244;
				case 5:
					{
						_003C_003E1__state = -10;
						goto IL_02cf;
					}
					IL_007c:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					if (skillInstance.GADMABPMALH != null)
					{
						_003C_003E7__wrap2 = skillInstance.GADMABPMALH.JIGJBMGEHKN.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_0137;
					}
					goto IL_0151;
					IL_01df:
					if (_003C_003E7__wrap3.MoveNext())
					{
						JAJPAGIEILM current2 = _003C_003E7__wrap3.Current;
						_003C_003E7__wrap1 = current2.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -7;
						goto IL_01c5;
					}
					KIKNPGLNOMG();
					_003C_003E7__wrap3 = null;
					_003C_003E7__wrap1 = skillInstance.BOCMLDKPOAC.GetEnumerator();
					_003C_003E1__state = -8;
					goto IL_0244;
					IL_0244:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current3 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 4;
						return true;
					}
					LPCIKIIAIEC();
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap4 = skillInstance.FNKCBFDDJNN.GetEnumerator();
					_003C_003E1__state = -9;
					goto IL_02e9;
					IL_0137:
					if (_003C_003E7__wrap2.MoveNext())
					{
						FNMEMOPNLLJ current4 = _003C_003E7__wrap2.Current;
						_003C_003E7__wrap1 = current4.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_011d;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					goto IL_0151;
					IL_02e9:
					if (_003C_003E7__wrap4.MoveNext())
					{
						GGIAAFEAFKI current5 = _003C_003E7__wrap4.Current;
						_003C_003E7__wrap1 = current5.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -10;
						goto IL_02cf;
					}
					BJIPKKEJCPM();
					_003C_003E7__wrap4 = null;
					return false;
					IL_011d:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current6 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current6;
						_003C_003E1__state = 2;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap1 = null;
					goto IL_0137;
					IL_02cf:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current7 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current7;
						_003C_003E1__state = 5;
						return true;
					}
					HBMLGFDHPOC();
					_003C_003E7__wrap1 = null;
					goto IL_02e9;
					IL_01c5:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current8 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current8;
						_003C_003E1__state = 3;
						return true;
					}
					LKPDENBADFK();
					_003C_003E7__wrap1 = null;
					goto IL_01df;
					IL_0151:
					_003C_003E7__wrap3 = skillInstance.ALBEAGNEHHG.GetEnumerator();
					_003C_003E1__state = -6;
					goto IL_01df;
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
			case -7:
			case -6:
			case 3:
				try
				{
					if (num != -7 && num != 3)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LKPDENBADFK();
					}
				}
				finally
				{
					KIKNPGLNOMG();
				}
			case -8:
			case 4:
				try
				{
					break;
				}
				finally
				{
					LPCIKIIAIEC();
				}
			case -10:
			case -9:
			case 5:
				try
				{
					if (num != -10 && num != 5)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						HBMLGFDHPOC();
					}
				}
				finally
				{
					BJIPKKEJCPM();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		private void KIKNPGLNOMG()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		private unsafe void CFLOAMBEKHM()
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0004: Stack underflow*/& *(float*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Not a type handle*/;
		}

		private void BJIPKKEJCPM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		[DebuggerHidden]
		public CCCNCBNFIFH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		private void HBMLGFDHPOC()
		{
			_003C_003E1__state = -9;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		private void LKPDENBADFK()
		{
			_003C_003E1__state = -6;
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

		private unsafe void LPCIKIIAIEC()
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0004: Stack underflow*/& *(float*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Not a type handle*/;
		}
	}

	[CompilerGenerated]
	private sealed class KPCCOPGEHCI : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private OEHOEIKKKMH eventRoleUseSkill;

		public OEHOEIKKKMH _003C_003E3__eventRoleUseSkill;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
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
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KPCCOPGEHCI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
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
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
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

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -3;
				}
				else
				{
					_003C_003E1__state = -1;
					if (eventRoleUseSkill.IMEHFOJFKKB == null)
					{
						goto IL_008e;
					}
					_003C_003E7__wrap1 = eventRoleUseSkill.IMEHFOJFKKB.IHFKPLBOKOJ().GetEnumerator();
					_003C_003E1__state = -3;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				CFLOAMBEKHM();
				_003C_003E7__wrap1 = null;
				goto IL_008e;
				IL_008e:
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
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			KPCCOPGEHCI kPCCOPGEHCI;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				kPCCOPGEHCI = this;
			}
			else
			{
				kPCCOPGEHCI = new KPCCOPGEHCI(0);
			}
			kPCCOPGEHCI.eventRoleUseSkill = _003C_003E3__eventRoleUseSkill;
			return kPCCOPGEHCI;
		}
	}

	[CompilerGenerated]
	private sealed class MPAIONMBMML : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private EANDHFGGIIC eventRoleVerticalLift;

		public EANDHFGGIIC _003C_003E3__eventRoleVerticalLift;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		unsafe GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(byte*)(nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(byte*)(nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MPAIONMBMML(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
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
					_003C_003E7__wrap1 = eventRoleVerticalLift.DGHIFOILNPO.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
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
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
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
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			MPAIONMBMML mPAIONMBMML;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				mPAIONMBMML = this;
			}
			else
			{
				mPAIONMBMML = new MPAIONMBMML(0);
			}
			mPAIONMBMML.eventRoleVerticalLift = _003C_003E3__eventRoleVerticalLift;
			return mPAIONMBMML;
		}
	}

	[CompilerGenerated]
	private sealed class LOHBACDPFKC : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private COGIONIMADL battleKeyframe;

		public COGIONIMADL _003C_003E3__battleKeyframe;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap1;

		unsafe GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)(*unchecked((nuint*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)(*unchecked((nuint*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			LOHBACDPFKC lOHBACDPFKC;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				lOHBACDPFKC = this;
			}
			else
			{
				lOHBACDPFKC = new LOHBACDPFKC(0);
			}
			lOHBACDPFKC.battleKeyframe = _003C_003E3__battleKeyframe;
			return lOHBACDPFKC;
		}

		private void HLPHENMKAMD()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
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

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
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
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -5:
			case 3:
				try
				{
					break;
				}
				finally
				{
					HLPHENMKAMD();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		private void LPPHLEGPGFA()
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
					_003C_003E7__wrap1 = battleKeyframe.DGHIFOILNPO.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0074;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0074;
				case 2:
					_003C_003E1__state = -4;
					goto IL_0100;
				case 3:
					{
						_003C_003E1__state = -5;
						goto IL_0174;
					}
					IL_0074:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = null;
					if (battleKeyframe.CMGGLHPABHK != null && battleKeyframe.CMGGLHPABHK.IMEHFOJFKKB != null)
					{
						_003C_003E7__wrap1 = battleKeyframe.CMGGLHPABHK.IMEHFOJFKKB.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_0100;
					}
					goto IL_011a;
					IL_0174:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current2 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 3;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap1 = null;
					break;
					IL_011a:
					if (battleKeyframe.MBNPGKLFAKH == null)
					{
						break;
					}
					_003C_003E7__wrap1 = battleKeyframe.MBNPGKLFAKH.DGHIFOILNPO.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_0174;
					IL_0100:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GCENHIFKCIF current3 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 2;
						return true;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap1 = null;
					goto IL_011a;
				}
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
		public LOHBACDPFKC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}
	}

	[CompilerGenerated]
	private sealed class GKBDIGPKBJA : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private NHCDBDGHMLG targetResult;

		public NHCDBDGHMLG _003C_003E3__targetResult;

		private IEnumerator<FNMEMOPNLLJ> _003C_003E7__wrap1;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap2;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)unchecked((uint)checked((sbyte)/*Error near IL_0003: Stack underflow*/))))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)unchecked((uint)checked((sbyte)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_0089;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = targetResult.JIGJBMGEHKN.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00a3;
				IL_0089:
				if (_003C_003E7__wrap2.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = null;
				goto IL_00a3;
				IL_00a3:
				if (_003C_003E7__wrap1.MoveNext())
				{
					FNMEMOPNLLJ current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.IHFKPLBOKOJ().GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0089;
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

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					LPPHLEGPGFA();
				}
			}
			finally
			{
				CFLOAMBEKHM();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			GKBDIGPKBJA gKBDIGPKBJA;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				gKBDIGPKBJA = this;
			}
			else
			{
				gKBDIGPKBJA = new GKBDIGPKBJA(0);
			}
			gKBDIGPKBJA.targetResult = _003C_003E3__targetResult;
			return gKBDIGPKBJA;
		}

		[DebuggerHidden]
		public GKBDIGPKBJA(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}
	}

	[CompilerGenerated]
	private sealed class MIPIIEIIPPE : IEnumerable<GCENHIFKCIF>, IEnumerable, IEnumerator<GCENHIFKCIF>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GCENHIFKCIF _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private GCHNIIDFKPL batchResult;

		public GCHNIIDFKPL _003C_003E3__batchResult;

		private IEnumerator<NHCDBDGHMLG> _003C_003E7__wrap1;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap2;

		GCENHIFKCIF IEnumerator<GCENHIFKCIF>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)(ulong)/*Error near IL_0003: Stack underflow*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((byte)(ulong)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					LPPHLEGPGFA();
				}
			}
			finally
			{
				CFLOAMBEKHM();
			}
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GCENHIFKCIF>)this).GetEnumerator();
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
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_0089;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = batchResult.BPAMDEBIHLO.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00a3;
				IL_0089:
				if (_003C_003E7__wrap2.MoveNext())
				{
					GCENHIFKCIF current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = null;
				goto IL_00a3;
				IL_00a3:
				if (_003C_003E7__wrap1.MoveNext())
				{
					NHCDBDGHMLG current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.IHFKPLBOKOJ().GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0089;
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
		IEnumerator<GCENHIFKCIF> IEnumerable<GCENHIFKCIF>.GetEnumerator()
		{
			MIPIIEIIPPE mIPIIEIIPPE;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				mIPIIEIIPPE = this;
			}
			else
			{
				mIPIIEIIPPE = new MIPIIEIIPPE(0);
			}
			mIPIIEIIPPE.batchResult = _003C_003E3__batchResult;
			return mIPIIEIIPPE;
		}

		[DebuggerHidden]
		public MIPIIEIIPPE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static bool OFBKOOKHEEE(this GCENHIFKCIF NOKEFCCMOLA, out OFIPFCGNFJP LALKECOGIJA)
	{
		if (NOKEFCCMOLA.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.ModifyProperty && NOKEFCCMOLA.MGAFHOLJMJN.BMNIEEOHEIA == OFIPFCGNFJP.JAMPMFBCGBO.HealInfo && NOKEFCCMOLA.MGAFHOLJMJN.FLPGJPKMLCB.MGAFKFLJDMH)
		{
			LALKECOGIJA = NOKEFCCMOLA.MGAFHOLJMJN;
			return true;
		}
		LALKECOGIJA = null;
		return false;
	}

	public static AAAJCPJMFMI NBCBCLEGCAN(this JAJPAGIEILM DMLAAAJAFLL)
	{
		return new DAKGAFDDBEB(DMLAAAJAFLL);
	}

	[IteratorStateMachine(typeof(OCFKGFMPKND))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this PDIGOCPAIDE AFINELGFLAG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OCFKGFMPKND(-2)
		{
			_003C_003E3__chargeThroughResult = AFINELGFLAG
		};
	}

	[IteratorStateMachine(typeof(MPAIONMBMML))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this EANDHFGGIIC IIJNODEOONN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MPAIONMBMML(-2)
		{
			_003C_003E3__eventRoleVerticalLift = IIJNODEOONN
		};
	}

	public static bool KAGALAAMAIN(this JAJPAGIEILM DLBHLOIANLA)
	{
		if (DLBHLOIANLA.CPKAEMIMMKK.Count != 0)
		{
			return false;
		}
		return LKPKEOCIFAI.LIHJCAMGELB.GetDataById(DLBHLOIANLA.FDGBMNHFJAL).IJIKJPIEEGG == BNHJPKNHGOC.Roll;
	}

	[IteratorStateMachine(typeof(CNIIELHKFME))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this FNMEMOPNLLJ HCCMMEHPMJH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CNIIELHKFME(-2)
		{
			_003C_003E3__sourceResult = HCCMMEHPMJH
		};
	}

	[IteratorStateMachine(typeof(MIPIIEIIPPE))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this GCHNIIDFKPL DBAFEBNGDHP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MIPIIEIIPPE(-2)
		{
			_003C_003E3__batchResult = DBAFEBNGDHP
		};
	}

	[IteratorStateMachine(typeof(LOHBACDPFKC))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this COGIONIMADL DDFOOBHCPNI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LOHBACDPFKC(-2)
		{
			_003C_003E3__battleKeyframe = DDFOOBHCPNI
		};
	}

	[IteratorStateMachine(typeof(GKBDIGPKBJA))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this NHCDBDGHMLG PGGHMCGCKDG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GKBDIGPKBJA(-2)
		{
			_003C_003E3__targetResult = PGGHMCGCKDG
		};
	}

	public static bool NAIABGJKADP(this JAJPAGIEILM DLBHLOIANLA)
	{
		int num = DLBHLOIANLA.JMJECJIIAAI();
		if (DLBHLOIANLA.JIGJBMGEHKN.Count <= num)
		{
			return false;
		}
		if (DLBHLOIANLA.JIGJBMGEHKN[num].JNJMGPMMKMM != 2)
		{
			return false;
		}
		if (DLBHLOIANLA.JIGJBMGEHKN[num].DGHIFOILNPO == null)
		{
			return false;
		}
		foreach (GCENHIFKCIF item in DLBHLOIANLA.JIGJBMGEHKN[num].DGHIFOILNPO)
		{
			if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.ModifyProperty && item.MGAFHOLJMJN.BMNIEEOHEIA == OFIPFCGNFJP.JAMPMFBCGBO.WillChangedInfo && (item.MGAFHOLJMJN.PNBKGDBELLH.FCNOILMJIOH || item.MGAFHOLJMJN.PNBKGDBELLH.OOKJGCHPGAP))
			{
				return true;
			}
		}
		UnityEngine.Debug.LogWarning($"第一个SourceResult默认都是克制元素伤害，正常有数据则必然存在克制元素伤害，但是却没有在结算数据中找到克制元素伤害的数据！skillID = {DLBHLOIANLA.FDGBMNHFJAL}");
		return false;
	}

	[IteratorStateMachine(typeof(DJENAEAKHGH))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this AGDAOKGJLOM GONNPBPMAFI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DJENAEAKHGH(-2)
		{
			_003C_003E3__chargeResult = GONNPBPMAFI
		};
	}

	public static bool ICMKOBMEFCP(this JAJPAGIEILM JKNGHMEGEDL, out HBLOAPNMMHD IEELGIJIDAL)
	{
		if (JKNGHMEGEDL.CPKAEMIMMKK.Count > 0)
		{
			IEELGIJIDAL = new HBLOAPNMMHD(JKNGHMEGEDL.CPKAEMIMMKK[0]);
			return true;
		}
		IEELGIJIDAL = default;
		return false;
	}

	public static AAAJCPJMFMI NBCBCLEGCAN(this NKHLABCOKNA DMLAAAJAFLL)
	{
		return new MOKALIHDKDL(DMLAAAJAFLL);
	}

	[IteratorStateMachine(typeof(NCHPGCPHNCL))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this PBNNMNLLBDO IGKKBJBIJDO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NCHPGCPHNCL(-2)
		{
			_003C_003E3__displacementResult = IGKKBJBIJDO
		};
	}

	public static bool CGPCNPBFFDD(this JAJPAGIEILM JKNGHMEGEDL, out MNBHGAAKAKH DBBJOJFEGAA)
	{
		foreach (FNMEMOPNLLJ item in JKNGHMEGEDL.JIGJBMGEHKN)
		{
			if (item.JNJMGPMMKMM == 15)
			{
				uint num = item.LLPBAEMMHKK.HIEIAKBBOAE;
				MNBHGAAKAKH dataById = LKPKEOCIFAI.NILHOFNNNJI.GetDataById(num);
				if (dataById != null)
				{
					DBBJOJFEGAA = dataById;
					return true;
				}
			}
		}
		DBBJOJFEGAA = null;
		return false;
	}

	public static Vector3 BBIDCLOJABF(this LOFHGBGKOJO IMBDBDFDNLH)
	{
		return new Vector3(IMBDBDFDNLH.BDFDDDMNJBL, IMBDBDFDNLH.BOMFNOBHNJA, IMBDBDFDNLH.AOHJHBNOAIM);
	}

	public static int JMJECJIIAAI(this JAJPAGIEILM DLBHLOIANLA)
	{
		if (LKPKEOCIFAI.LIHJCAMGELB.GetDataById(DLBHLOIANLA.FDGBMNHFJAL).IJIKJPIEEGG == BNHJPKNHGOC.Roll)
		{
			return 1;
		}
		return 0;
	}

	[IteratorStateMachine(typeof(OMEGGJEAKPJ))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this NCBFPNABIOG JPBBBFIPJIO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OMEGGJEAKPJ(-2)
		{
			_003C_003E3__movementResult = JPBBBFIPJIO
		};
	}

	[IteratorStateMachine(typeof(CCCNCBNFIFH))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this IFJCENJHPJC MBAFEMAKGLC)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CCCNCBNFIFH(-2)
		{
			_003C_003E3__skillInstance = MBAFEMAKGLC
		};
	}

	[IteratorStateMachine(typeof(HOFMJJKLANP))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this GGIAAFEAFKI FNLEKDBMKPN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HOFMJJKLANP(-2)
		{
			_003C_003E3__volleySkill = FNLEKDBMKPN
		};
	}

	public static IEnumerable<long> HIPKGDGBIDC(this FNMEMOPNLLJ HCCMMEHPMJH)
	{
		FNMEMOPNLLJ fNMEMOPNLLJ = default;
		foreach (GCENHIFKCIF item in fNMEMOPNLLJ.DGHIFOILNPO)
		{
			if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.BeSuppress && (item.EKEGLAHPHGB.FCNOILMJIOH || item.EKEGLAHPHGB.OOKJGCHPGAP))
			{
				yield return item.EKEGLAHPHGB.GPNEDNDNELJ;
			}
		}
	}

	public static bool FIMFBCINKID(this GCENHIFKCIF NOKEFCCMOLA, out OFIPFCGNFJP KGCGKNPFHGD)
	{
		if (NOKEFCCMOLA.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.ModifyProperty && NOKEFCCMOLA.MGAFHOLJMJN.BMNIEEOHEIA == OFIPFCGNFJP.JAMPMFBCGBO.HurtInfo && NOKEFCCMOLA.MGAFHOLJMJN.IHGKODKFHHO.MGAFKFLJDMH)
		{
			KGCGKNPFHGD = NOKEFCCMOLA.MGAFHOLJMJN;
			return true;
		}
		KGCGKNPFHGD = null;
		return false;
	}

	[IteratorStateMachine(typeof(NBIOMHBLJNB))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this JAJPAGIEILM JKNGHMEGEDL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NBIOMHBLJNB(-2)
		{
			_003C_003E3__skillResult = JKNGHMEGEDL
		};
	}

	[IteratorStateMachine(typeof(KPCCOPGEHCI))]
	public static IEnumerable<GCENHIFKCIF> IHFKPLBOKOJ(this OEHOEIKKKMH HHHHEGDKIIM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KPCCOPGEHCI(-2)
		{
			_003C_003E3__eventRoleUseSkill = HHHHEGDKIIM
		};
	}

	public static bool MJPFEJNFGGD(this GCENHIFKCIF NOKEFCCMOLA, out OEHPBEFKFCG DMLAAAJAFLL)
	{
		if (NOKEFCCMOLA.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.RemoveGridCover)
		{
			DMLAAAJAFLL = NOKEFCCMOLA.PJAINHGMKCI;
			return true;
		}
		DMLAAAJAFLL = null;
		return false;
	}
}
