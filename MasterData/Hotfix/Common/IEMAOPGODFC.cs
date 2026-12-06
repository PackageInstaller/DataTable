using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Google.Protobuf;

public class IEMAOPGODFC
{
	[CompilerGenerated]
	private sealed class MLLIJIAHDBJ : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string filePath;

		public string _003C_003E3__filePath;

		private IEnumerator<string> _003C_003E7__wrap1;

		private IEnumerator _003C_003E7__wrap2;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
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
		public MLLIJIAHDBJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			MLLIJIAHDBJ mLLIJIAHDBJ;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				mLLIJIAHDBJ = this;
			}
			else
			{
				mLLIJIAHDBJ = new MLLIJIAHDBJ(0);
			}
			mLLIJIAHDBJ.filePath = _003C_003E3__filePath;
			return mLLIJIAHDBJ;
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
					goto IL_00ad;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = File.ReadLines(filePath).GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00c7;
				IL_00ad:
				if (_003C_003E7__wrap2.MoveNext())
				{
					Match match = (Match)_003C_003E7__wrap2.Current;
					_003C_003E2__current = match.Groups.get_Item(1).Value;
					_003C_003E1__state = 1;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = null;
				goto IL_00c7;
				IL_00c7:
				if (_003C_003E7__wrap1.MoveNext())
				{
					string current = _003C_003E7__wrap1.Current;
					MatchCollection matchCollection = IPFPKNPPKOP.Matches(current);
					_003C_003E7__wrap2 = matchCollection.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_00ad;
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

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static readonly Regex IPFPKNPPKOP = new Regex("\\[NBCOPPB\\](.*?)\\[/NBCOPPB\\]", RegexOptions.Compiled);

	public static string KCOMDIODKCH<T>(T DKMPBDOFJNA) where T : IMessage, new()
	{
		return JGJHCLEHMAE.CPGPOPAENFH(DKMPBDOFJNA);
	}

	public static List<T> CKNIPFNBMPM<T>(string FBIHLBMACFJ) where T : IMessage, new()
	{
		List<T> list = new List<T>();
		foreach (string item2 in FBHGBMFCNPH(FBIHLBMACFJ))
		{
			try
			{
				T item = JGJHCLEHMAE.BIEPKLJPILC<T>(item2);
				list.Add(item);
			}
			catch
			{
			}
		}
		return list;
	}

	public static List<string> CDACMMEKHBA(string NGMJNALKGGH)
	{
		return IPFPKNPPKOP.Matches(NGMJNALKGGH).Cast<Match>().Select((Func<Match, string>)((Match m) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFE33*/;
		}))
			.ToList();
	}

	public static List<IMessage> CKNIPFNBMPM(string FBIHLBMACFJ)
	{
		List<IMessage> list = new List<IMessage>();
		foreach (string item2 in FBHGBMFCNPH(FBIHLBMACFJ))
		{
			try
			{
				IMessage item = JGJHCLEHMAE.GCOFAHPBIIL(item2);
				list.Add(item);
			}
			catch
			{
			}
		}
		return list;
	}

	[IteratorStateMachine(typeof(MLLIJIAHDBJ))]
	public static IEnumerable<string> FBHGBMFCNPH(string FBIHLBMACFJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MLLIJIAHDBJ(-2)
		{
			_003C_003E3__filePath = FBIHLBMACFJ
		};
	}

	public static List<string> DJMKEOGDBDE(string PODNNEJLNDA)
	{
		return IPFPKNPPKOP.Matches(PODNNEJLNDA).Cast<Match>().Select((Func<Match, string>)((Match m) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFE33*/;
		}))
			.ToList();
	}

	public IEMAOPGODFC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
