using System;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class GENBBHIBOKB<T> where T : Enum
{
	private readonly HashSet<T> DFIIPOONLED = new HashSet<T>();

	private readonly Dictionary<T, int> LEIJGIFGNKE = new Dictionary<T, int>();

	private bool CBCEFDPCHJK;

	private bool MHBAGHGGKLJ;

	private T MNONEEBIIOD;

	private int KJOGOOFGJIE = int.MinValue;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public bool JOKJKBCBJAG(T LIGNEHLDCCF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCD*/;
	}

	public void HPBNKJPDKIC(T LIGNEHLDCCF, bool IMBDBDFDNLH)
	{
		if (value)
		{
			HHMAJHLPDKB(LIGNEHLDCCF);
		}
		else
		{
			DDFFPKBKAHM(LIGNEHLDCCF);
		}
	}

	public bool ECOAEPEPGDN(out T LIGNEHLDCCF)
	{
		LIGNEHLDCCF = default;
		if (DFIIPOONLED.Count == 0)
		{
			return false;
		}
		if (!CBCEFDPCHJK || MHBAGHGGKLJ)
		{
			KBCEPNGBAAP();
		}
		LIGNEHLDCCF = MNONEEBIIOD;
		return true;
	}

	private void JMBLOJBBMEF(T LIGNEHLDCCF, int OFEAMDIDEMG)
	{
		if (!CBCEFDPCHJK || OFEAMDIDEMG > KJOGOOFGJIE)
		{
			MNONEEBIIOD = LIGNEHLDCCF;
			KJOGOOFGJIE = OFEAMDIDEMG;
			CBCEFDPCHJK = true;
			MHBAGHGGKLJ = false;
		}
		else if (CBCEFDPCHJK && EqualityComparer<T>.Default.Equals(LIGNEHLDCCF, MNONEEBIIOD))
		{
			KJOGOOFGJIE = OFEAMDIDEMG;
			MHBAGHGGKLJ = true;
		}
	}

	public bool PKHLIKAKGGE()
	{
		return DFIIPOONLED.Count > 0;
	}

	public void GGDKMMHHCFG(T LIGNEHLDCCF, int OFEAMDIDEMG)
	{
		LEIJGIFGNKE.set_Item(LIGNEHLDCCF, OFEAMDIDEMG);
		if (DFIIPOONLED.Contains(LIGNEHLDCCF))
		{
			JMBLOJBBMEF(LIGNEHLDCCF, OFEAMDIDEMG);
		}
	}

	public void HHMAJHLPDKB(T LIGNEHLDCCF)
	{
		DFIIPOONLED.Add(LIGNEHLDCCF);
		PMGLPKDBDOI(LIGNEHLDCCF);
	}

	public void PIBEJPHFOJI()
	{
		DFIIPOONLED.Clear();
		CBCEFDPCHJK = false;
		KJOGOOFGJIE = int.MinValue;
		MHBAGHGGKLJ = false;
	}

	public HashSet<T> FPLONPLAFLI()
	{
		return DFIIPOONLED;
	}

	public void DDFFPKBKAHM(T LIGNEHLDCCF)
	{
		if (DFIIPOONLED.Remove(LIGNEHLDCCF) && CBCEFDPCHJK && EqualityComparer<T>.Default.Equals(LIGNEHLDCCF, MNONEEBIIOD))
		{
			MHBAGHGGKLJ = true;
		}
	}

	private void KBCEPNGBAAP()
	{
		CBCEFDPCHJK = false;
		KJOGOOFGJIE = int.MinValue;
		MHBAGHGGKLJ = false;
		foreach (T item in DFIIPOONLED)
		{
			int num = (LEIJGIFGNKE.TryGetValue(item, out var value) ? value : 0);
			if (!CBCEFDPCHJK || num > KJOGOOFGJIE)
			{
				MNONEEBIIOD = item;
				KJOGOOFGJIE = num;
				CBCEFDPCHJK = true;
			}
		}
	}

	private void PMGLPKDBDOI(T LIGNEHLDCCF)
	{
		int num = (LEIJGIFGNKE.TryGetValue(LIGNEHLDCCF, out var value) ? value : 0);
		if (!CBCEFDPCHJK || num > KJOGOOFGJIE)
		{
			MNONEEBIIOD = LIGNEHLDCCF;
			KJOGOOFGJIE = num;
			CBCEFDPCHJK = true;
			MHBAGHGGKLJ = false;
		}
	}

	public bool IJPBNGKKNBN(T LIGNEHLDCCF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCD*/;
	}
}
