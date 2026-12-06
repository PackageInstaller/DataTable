using System;
using System.Collections.Generic;

public static class BFBOFABHFJK
{
	private sealed class BBDCOINGMED
	{
		private readonly Queue<KEACCMCJOOH> HDFOKNDGKBC;

		private readonly Type MHNDGFBBDBE;

		private int OLOKHABELMC;

		private int NFHFKPLEGGM;

		private int FNHGBNIPGBK;

		private int MDKMFOLFDGN;

		private int AJFOIIDGFBG;

		private bool BJELGKMHFMN;

		public Type NLEJLJNMJKJ => MHNDGFBBDBE;

		public bool AEACLBMCOGB => BJELGKMHFMN;

		public int MJOEFGKGGDG => HDFOKNDGKBC.Count;

		public int MGIKFIMPAFM => OLOKHABELMC;

		public int MEPIAGEPODH => NFHFKPLEGGM;

		public int MGLBCJGHCFN => FNHGBNIPGBK;

		public int GCPKEOFDAFH => MDKMFOLFDGN;

		public int ADNPICDDIBP => AJFOIIDGFBG;

		public void LDLOOKIHCMO(int CCFNJIAIHMB)
		{
			lock (HDFOKNDGKBC)
			{
				MDKMFOLFDGN += CCFNJIAIHMB;
				while (CCFNJIAIHMB-- > 0)
				{
					HDFOKNDGKBC.Enqueue((KEACCMCJOOH)Activator.CreateInstance(MHNDGFBBDBE));
				}
			}
		}

		public BBDCOINGMED(Type MECIEDCJBCF)
		{
			HDFOKNDGKBC = new Queue<KEACCMCJOOH>();
			MHNDGFBBDBE = MECIEDCJBCF;
			OLOKHABELMC = 0;
			NFHFKPLEGGM = 0;
			FNHGBNIPGBK = 0;
			MDKMFOLFDGN = 0;
			AJFOIIDGFBG = 0;
			BJELGKMHFMN = false;
		}

		public void LDLOOKIHCMO<T>(int CCFNJIAIHMB) where T : class, KEACCMCJOOH, new()
		{
			if (typeof(T) != MHNDGFBBDBE)
			{
				throw new Exception("Type is invalid.");
			}
			lock (HDFOKNDGKBC)
			{
				MDKMFOLFDGN += CCFNJIAIHMB;
				while (CCFNJIAIHMB-- > 0)
				{
					HDFOKNDGKBC.Enqueue(new T());
				}
			}
		}

		public void GCOIBHGFMOC(KEACCMCJOOH GPOBGIEPJFC)
		{
			GPOBGIEPJFC.NIJCKENBIHJ();
			lock (HDFOKNDGKBC)
			{
				if (KFHBHFKNNCC && HDFOKNDGKBC.Contains(GPOBGIEPJFC))
				{
					throw new Exception("The reference has been released.");
				}
				HDFOKNDGKBC.Enqueue(GPOBGIEPJFC);
			}
			FNHGBNIPGBK++;
			OLOKHABELMC--;
		}

		public T KIOMHMGBHLJ<T>() where T : class, KEACCMCJOOH, new()
		{
			if (typeof(T) != MHNDGFBBDBE)
			{
				throw new Exception("Type is invalid.");
			}
			OLOKHABELMC++;
			NFHFKPLEGGM++;
			lock (HDFOKNDGKBC)
			{
				if (HDFOKNDGKBC.Count > 0)
				{
					return (T)HDFOKNDGKBC.Dequeue();
				}
			}
			MDKMFOLFDGN++;
			T val = new T();
			BJELGKMHFMN = val.AEACLBMCOGB();
			return val;
		}

		public void KDHBOCEPDEK()
		{
			lock (HDFOKNDGKBC)
			{
				AJFOIIDGFBG += HDFOKNDGKBC.Count;
				HDFOKNDGKBC.Clear();
			}
		}

		public KEACCMCJOOH KIOMHMGBHLJ()
		{
			OLOKHABELMC++;
			NFHFKPLEGGM++;
			lock (HDFOKNDGKBC)
			{
				if (HDFOKNDGKBC.Count > 0)
				{
					return HDFOKNDGKBC.Dequeue();
				}
			}
			MDKMFOLFDGN++;
			KEACCMCJOOH kEACCMCJOOH = (KEACCMCJOOH)Activator.CreateInstance(MHNDGFBBDBE);
			BJELGKMHFMN = kEACCMCJOOH.AEACLBMCOGB();
			return kEACCMCJOOH;
		}

		public void BPHECINOEEH(int CCFNJIAIHMB)
		{
			lock (HDFOKNDGKBC)
			{
				if (CCFNJIAIHMB > HDFOKNDGKBC.Count)
				{
					CCFNJIAIHMB = HDFOKNDGKBC.Count;
				}
				AJFOIIDGFBG += CCFNJIAIHMB;
				while (CCFNJIAIHMB-- > 0)
				{
					HDFOKNDGKBC.Dequeue();
				}
			}
		}
	}

	private static readonly Dictionary<Type, BBDCOINGMED> LFHHIHDECDI = new Dictionary<Type, BBDCOINGMED>();

	private static bool KFHBHFKNNCC = false;

	public static bool HGOIALPCACA
	{
		get
		{
			return KFHBHFKNNCC;
		}
		set
		{
			KFHBHFKNNCC = value;
		}
	}

	public static int PLOJGEPEHHL => LFHHIHDECDI.Count;

	public static BCMCKOGKLCJ[] JPPFGIKIGPL()
	{
		int num = 0;
		BCMCKOGKLCJ[] array = null;
		lock (LFHHIHDECDI)
		{
			array = new BCMCKOGKLCJ[LFHHIHDECDI.Count];
			foreach (KeyValuePair<Type, BBDCOINGMED> item in LFHHIHDECDI)
			{
				array[num++] = new BCMCKOGKLCJ(item.Key, item.Value.MJOEFGKGGDG, item.Value.MGIKFIMPAFM, item.Value.MEPIAGEPODH, item.Value.MGLBCJGHCFN, item.Value.GCPKEOFDAFH, item.Value.ADNPICDDIBP);
			}
			return array;
		}
	}

	public static void GCOIBHGFMOC(KEACCMCJOOH GPOBGIEPJFC)
	{
		if (GPOBGIEPJFC == null)
		{
			throw new Exception("Reference is invalid.");
		}
		Type type = GPOBGIEPJFC.GetType();
		IKPABKCMAJH(type);
		FMKNOADPPFN(type).GCOIBHGFMOC(GPOBGIEPJFC);
	}

	public static void LDLOOKIHCMO<T>(int CCFNJIAIHMB) where T : class, KEACCMCJOOH, new()
	{
		FMKNOADPPFN(typeof(T)).LDLOOKIHCMO<T>(CCFNJIAIHMB);
	}

	private static BBDCOINGMED FMKNOADPPFN(Type MECIEDCJBCF)
	{
		if (MECIEDCJBCF == null)
		{
			throw new Exception("ReferenceType is invalid.");
		}
		BBDCOINGMED value = null;
		lock (LFHHIHDECDI)
		{
			if (!LFHHIHDECDI.TryGetValue(MECIEDCJBCF, out value))
			{
				value = new BBDCOINGMED(MECIEDCJBCF);
				LFHHIHDECDI.Add(MECIEDCJBCF, value);
			}
		}
		return value;
	}

	public static void KDHBOCEPDEK<T>() where T : class, KEACCMCJOOH
	{
		FMKNOADPPFN(typeof(T)).KDHBOCEPDEK();
	}

	public static void LDLOOKIHCMO(Type MECIEDCJBCF, int CCFNJIAIHMB)
	{
		IKPABKCMAJH(MECIEDCJBCF);
		FMKNOADPPFN(MECIEDCJBCF).LDLOOKIHCMO(CCFNJIAIHMB);
	}

	private static void IKPABKCMAJH(Type MECIEDCJBCF)
	{
		if (KFHBHFKNNCC)
		{
			if (MECIEDCJBCF == null)
			{
				throw new Exception("Reference type is invalid.");
			}
			if (!MECIEDCJBCF.IsClass || MECIEDCJBCF.IsAbstract)
			{
				throw new Exception("Reference type is not a non-abstract class type.");
			}
			if (!typeof(KEACCMCJOOH).IsAssignableFrom(MECIEDCJBCF))
			{
				throw new Exception($"Reference type '{MECIEDCJBCF.FullName}' is invalid.");
			}
		}
	}

	public static void BPHECINOEEH<T>(int CCFNJIAIHMB) where T : class, KEACCMCJOOH
	{
		FMKNOADPPFN(typeof(T)).BPHECINOEEH(CCFNJIAIHMB);
	}

	public static void KDHBOCEPDEK(Type MECIEDCJBCF)
	{
		IKPABKCMAJH(MECIEDCJBCF);
		FMKNOADPPFN(MECIEDCJBCF).KDHBOCEPDEK();
	}

	public static KEACCMCJOOH KIOMHMGBHLJ(Type MECIEDCJBCF)
	{
		IKPABKCMAJH(MECIEDCJBCF);
		return FMKNOADPPFN(MECIEDCJBCF).KIOMHMGBHLJ();
	}

	public static void BPHECINOEEH(Type MECIEDCJBCF, int CCFNJIAIHMB)
	{
		IKPABKCMAJH(MECIEDCJBCF);
		FMKNOADPPFN(MECIEDCJBCF).BPHECINOEEH(CCFNJIAIHMB);
	}

	public static void KGMHJINBNED()
	{
		lock (LFHHIHDECDI)
		{
			HashSet<Type> hashSet = new HashSet<Type>();
			foreach (KeyValuePair<Type, BBDCOINGMED> item in LFHHIHDECDI)
			{
				if (!item.Value.AEACLBMCOGB)
				{
					item.Value.KDHBOCEPDEK();
					hashSet.Add(item.Key);
				}
			}
			foreach (Type item2 in hashSet)
			{
				LFHHIHDECDI.Remove(item2);
			}
		}
	}

	public static void LPGHBBNLIFA()
	{
	}

	public static T KIOMHMGBHLJ<T>() where T : class, KEACCMCJOOH, new()
	{
		return FMKNOADPPFN(typeof(T)).KIOMHMGBHLJ<T>();
	}
}
