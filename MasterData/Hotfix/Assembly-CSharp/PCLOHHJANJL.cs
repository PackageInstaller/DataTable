using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class PCLOHHJANJL
{
	public class CMMCCOKELIC
	{
		private Dictionary<Type, PCLOHHJANJL> FLAFEMNDPDI = new Dictionary<Type, PCLOHHJANJL>(1);

		[CompilerGenerated]
		private GKCAJHOMOPH AGKADIOLAHE__BackingField;

		public GKCAJHOMOPH ACKBJCHJADL
		{
			[CompilerGenerated]
			get
			{
				return AGKADIOLAHE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AGKADIOLAHE__BackingField = value;
			}
		}

		public bool AGBBKODHDAC(PCLOHHJANJL JANDJMLLKOE)
		{
			Type type = JANDJMLLKOE.GetType();
			if (FLAFEMNDPDI.ContainsKey(type))
			{
				ICGIBJMKKJL.HCACLDKOOCC("AddDeco type = {0} 重复加入", type);
				return false;
			}
			JANDJMLLKOE.NMMILDIJDLE = this;
			FLAFEMNDPDI.Add(type, JANDJMLLKOE);
			JANDJMLLKOE.JHBCJPEIMAH();
			return false;
		}

		public T ICELJPLCFOI<T>() where T : PCLOHHJANJL
		{
			HHMBMLNFMLM<T>(out var PIDKCNDGKEF);
			return PIDKCNDGKEF;
		}

		public CMMCCOKELIC(GKCAJHOMOPH JBMFNALODFH)
		{
			ACKBJCHJADL = JBMFNALODFH;
		}

		public bool CEKGGFAALIM(PCLOHHJANJL JANDJMLLKOE)
		{
			Type type = JANDJMLLKOE.GetType();
			bool result = FLAFEMNDPDI.Remove(type);
			JANDJMLLKOE.HGHBAGHHFIA();
			return result;
		}

		public bool HHMBMLNFMLM<T>(out T PIDKCNDGKEF) where T : PCLOHHJANJL
		{
			Type typeFromHandle = typeof(T);
			if (FLAFEMNDPDI.TryGetValue(typeFromHandle, out var value))
			{
				PIDKCNDGKEF = value as T;
				return true;
			}
			PIDKCNDGKEF = null;
			return false;
		}

		public void PGKKCJCPJMC()
		{
			foreach (KeyValuePair<Type, PCLOHHJANJL> item in FLAFEMNDPDI)
			{
				item.Value.DKIFHCJHMEG();
			}
		}

		public void BGEOHDGJPOC()
		{
			FLAFEMNDPDI.Clear();
		}
	}

	private CMMCCOKELIC NMMILDIJDLE;

	public GKCAJHOMOPH HHCGBIIMFED => NMMILDIJDLE.ACKBJCHJADL;

	protected PCLOHHJANJL()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void DJHBJHBKIMK()
	{
	}

	protected virtual void HEGGGFMJEJP()
	{
	}

	protected virtual bool FEIGKOPOJHI()
	{
		return true;
	}

	private void DKIFHCJHMEG()
	{
		if (FEIGKOPOJHI())
		{
			CCHJCIGJJDH();
		}
	}

	private void JHBCJPEIMAH()
	{
		if (FEIGKOPOJHI())
		{
			HEGGGFMJEJP();
		}
	}

	protected virtual void CCHJCIGJJDH()
	{
	}

	private void HGHBAGHHFIA()
	{
		if (FEIGKOPOJHI())
		{
			DJHBJHBKIMK();
		}
	}
}
