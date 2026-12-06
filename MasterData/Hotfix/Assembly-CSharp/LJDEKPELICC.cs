using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class LJDEKPELICC
{
	[CompilerGenerated]
	private sealed class OKFELEHKLAI<T>
	{
		public Type type;

		internal bool FLDHKPIBFBF(object instance)
		{
			return type.IsInstanceOfType(instance);
		}

		public OKFELEHKLAI()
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
	}

	private Dictionary<Type, object> GNBOHOIGEIE = new Dictionary<Type, object>();

	public T GMBACJEEACH<T>() where T : class
	{
		Type typeFromHandle = typeof(T);
		if (GNBOHOIGEIE.TryGetValue(typeFromHandle, out var value))
		{
			return value as T;
		}
		return null;
	}

	public void HBADCEFODGB<T>(T BJNGHCLFJAL)
	{
		Type typeFromHandle = typeof(T);
		if (GNBOHOIGEIE.ContainsKey(typeFromHandle))
		{
			GNBOHOIGEIE.set_Item(typeFromHandle, (object)BJNGHCLFJAL);
		}
		else
		{
			GNBOHOIGEIE.Add(typeFromHandle, BJNGHCLFJAL);
		}
	}

	public void NIJCKENBIHJ()
	{
		GNBOHOIGEIE.Clear();
	}

	public IEnumerable<T> FJCKPKKAEON<T>()
	{
		OKFELEHKLAI<T> CS_0024_003C_003E8__locals2 = new OKFELEHKLAI<T>();
		CS_0024_003C_003E8__locals2.type = typeof(T);
		return GNBOHOIGEIE.Values.Where((object instance) => CS_0024_003C_003E8__locals2.type.IsInstanceOfType(instance)).Cast<T>();
	}
}
