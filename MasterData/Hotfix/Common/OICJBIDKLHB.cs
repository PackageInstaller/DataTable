using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class OICJBIDKLHB : IEnumerator
{
	public class IFAAKJMAKHJ : IEnumerator
	{
		private int MLDJIDOEBAO;

		public object CPBCCELOMJJ
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public IFAAKJMAKHJ(int CCFNJIAIHMB)
		{
			MLDJIDOEBAO = CCFNJIAIHMB;
		}

		public bool MoveNext()
		{
			MLDJIDOEBAO--;
			return MLDJIDOEBAO > 0;
		}

		public void Reset()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
	}

	private static int NEBPECCDNMI;

	public int IHCHOJFOAAJ;

	protected Stack<IEnumerator> KLAPBPDELBA;

	[CompilerGenerated]
	private NEFIHGOBJFD HEGBCGJCBHO__BackingField;

	public NEFIHGOBJFD OFCHBADIANN
	{
		[CompilerGenerated]
		get
		{
			return HEGBCGJCBHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEGBCGJCBHO__BackingField = value;
		}
	}

	public object CPBCCELOMJJ
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public bool Update()
	{
		if (KLAPBPDELBA.Count > 0)
		{
			IEnumerator enumerator = KLAPBPDELBA.Peek();
			if (!enumerator.MoveNext())
			{
				KLAPBPDELBA.Pop();
			}
			else
			{
				FFHGEFAPGDK(enumerator);
			}
		}
		if (KLAPBPDELBA.Count == 0)
		{
			OFCHBADIANN = NEFIHGOBJFD.Done;
		}
		return KLAPBPDELBA.Count > 0;
	}

	public bool MoveNext()
	{
		return Update();
	}

	static OICJBIDKLHB()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void Reset()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void FFHGEFAPGDK(IEnumerator ODLGJBEFNKN)
	{
		if (ODLGJBEFNKN.Current is IEnumerator)
		{
			KLAPBPDELBA.Push(ODLGJBEFNKN.Current as IEnumerator);
		}
		else if (ODLGJBEFNKN.Current != null)
		{
			throw new NotSupportedException($"No support type {ODLGJBEFNKN.Current.GetType()}");
		}
	}

	public void OFCHJEBIIKP()
	{
		while (KLAPBPDELBA.Count > 0)
		{
			OFCHBADIANN = NEFIHGOBJFD.Interrupt;
			if (KLAPBPDELBA.Pop() is OICJBIDKLHB oICJBIDKLHB)
			{
				oICJBIDKLHB.OFCHJEBIIKP();
			}
		}
	}

	public OICJBIDKLHB(IEnumerator AJNFEKLNILK)
	{
		IHCHOJFOAAJ = NEBPECCDNMI++;
		KLAPBPDELBA = new Stack<IEnumerator>();
		KLAPBPDELBA.Push(AJNFEKLNILK);
	}
}
