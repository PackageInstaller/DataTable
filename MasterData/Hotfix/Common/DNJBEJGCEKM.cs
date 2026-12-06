using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

[DefaultMember("Item")]
public class DNJBEJGCEKM : IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class OICLLADIBII : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, object> _003C_003E2__current;

		public DNJBEJGCEKM _003C_003E4__this;

		private Dictionary<string, object>.Enumerator _003C_003E7__wrap1;

		KeyValuePair<string, object> IEnumerator<KeyValuePair<string, object>>.Current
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

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DNJBEJGCEKM dNJBEJGCEKM = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (dNJBEJGCEKM.MLKDCOFOHNO == null)
					{
						return false;
					}
					_003C_003E7__wrap1 = dNJBEJGCEKM.MLKDCOFOHNO.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					KeyValuePair<string, object> current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				CFLOAMBEKHM();
				_003C_003E7__wrap1 = default;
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
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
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

		[DebuggerHidden]
		public OICLLADIBII(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}
	}

	private Dictionary<string, object> MLKDCOFOHNO;

	[CompilerGenerated]
	private uint IMGDBPFDCLO__BackingField;

	[CompilerGenerated]
	private object DBDGBIGEOIM__BackingField;

	[CompilerGenerated]
	private object BPDNCHOKBHI__BackingField;

	public uint GPNEDNDNELJ
	{
		[CompilerGenerated]
		get
		{
			return IMGDBPFDCLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMGDBPFDCLO__BackingField = value;
		}
	}

	public object PGLIFEADPLM
	{
		[CompilerGenerated]
		get
		{
			return DBDGBIGEOIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBDGBIGEOIM__BackingField = value;
		}
	}

	public object NGKDJOAJPGD
	{
		[CompilerGenerated]
		get
		{
			return BPDNCHOKBHI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BPDNCHOKBHI__BackingField = value;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public object JOKJKBCBJAG(string JJHIEGJDPCP)
	{
		if (MLKDCOFOHNO == null)
		{
			return null;
		}
		if (!MLKDCOFOHNO.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return null;
		}
		return value;
	}

	public void HPBNKJPDKIC(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP.Equals("Sender"))
		{
			PGLIFEADPLM = value;
			return;
		}
		if (MLKDCOFOHNO == null)
		{
			MLKDCOFOHNO = new Dictionary<string, object>();
		}
		MLKDCOFOHNO.set_Item(JJHIEGJDPCP, value);
	}

	public void LDLOOKIHCMO(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		this.HPBNKJPDKIC(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public DNJBEJGCEKM(uint IHCHOJFOAAJ, object KLEKEKBHFIK, object FCMKJABEDAA, params object[] PEFNBPBLHKC)
	{
		GPNEDNDNELJ = IHCHOJFOAAJ;
		PGLIFEADPLM = KLEKEKBHFIK;
		NGKDJOAJPGD = FCMKJABEDAA;
		if (PEFNBPBLHKC.Length == 0 || !(PEFNBPBLHKC[0].GetType() == typeof(Dictionary<string, object>)))
		{
			return;
		}
		for (int i = 0; i < PEFNBPBLHKC.Length; i++)
		{
			foreach (KeyValuePair<string, object> item in PEFNBPBLHKC[i] as Dictionary<string, object>)
			{
				this.HPBNKJPDKIC(item.Key, item.Value);
			}
		}
	}

	public DNJBEJGCEKM(uint IHCHOJFOAAJ, object KLEKEKBHFIK, object FCMKJABEDAA)
	{
		GPNEDNDNELJ = IHCHOJFOAAJ;
		PGLIFEADPLM = KLEKEKBHFIK;
		NGKDJOAJPGD = FCMKJABEDAA;
	}

	[IteratorStateMachine(typeof(OICLLADIBII))]
	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OICLLADIBII(0)
		{
			_003C_003E4__this = this
		};
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ID:");
		stringBuilder.Append(GPNEDNDNELJ);
		if (PGLIFEADPLM != null)
		{
			stringBuilder.Append(" Sender: ");
			stringBuilder.Append(PGLIFEADPLM);
		}
		if (NGKDJOAJPGD != null)
		{
			stringBuilder.Append(" Content: ");
			stringBuilder.Append(NGKDJOAJPGD);
		}
		if (MLKDCOFOHNO != null && MLKDCOFOHNO.Count > 0)
		{
			foreach (KeyValuePair<string, object> item in MLKDCOFOHNO)
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(item.Key);
				stringBuilder.Append(": ");
				stringBuilder.Append(item.Value ?? string.Empty);
			}
		}
		return stringBuilder.ToString();
	}

	public void BPHECINOEEH(string JJHIEGJDPCP)
	{
		if (MLKDCOFOHNO != null && MLKDCOFOHNO.ContainsKey(JJHIEGJDPCP))
		{
			MLKDCOFOHNO.Remove(JJHIEGJDPCP);
		}
	}

	public DNJBEJGCEKM(uint IHCHOJFOAAJ, object KLEKEKBHFIK)
	{
		GPNEDNDNELJ = IHCHOJFOAAJ;
		PGLIFEADPLM = KLEKEKBHFIK;
		NGKDJOAJPGD = null;
	}

	public DNJBEJGCEKM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GPNEDNDNELJ = DKMPBDOFJNA.GPNEDNDNELJ;
		PGLIFEADPLM = DKMPBDOFJNA.PGLIFEADPLM;
		NGKDJOAJPGD = DKMPBDOFJNA.NGKDJOAJPGD;
		foreach (KeyValuePair<string, object> item in DKMPBDOFJNA.MLKDCOFOHNO)
		{
			this.HPBNKJPDKIC(item.Key, item.Value);
		}
	}

	public void GGMBBFPLMHH(object KLEKEKBHFIK, object FCMKJABEDAA)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		NGKDJOAJPGD = FCMKJABEDAA;
	}

	public static DNJBEJGCEKM CPHAJOBJLKL(uint IHCHOJFOAAJ, DNJBEJGCEKM DKMPBDOFJNA)
	{
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(IHCHOJFOAAJ, DKMPBDOFJNA.PGLIFEADPLM, DKMPBDOFJNA.NGKDJOAJPGD);
		foreach (KeyValuePair<string, object> item in DKMPBDOFJNA.MLKDCOFOHNO)
		{
			dNJBEJGCEKM.HPBNKJPDKIC(item.Key, item.Value);
		}
		return dNJBEJGCEKM;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return MLKDCOFOHNO.GetEnumerator();
	}
}
