using System;
using System.Collections.Generic;

public class PEONAGIPHCL<T> : Comparer<T>
{
	private static global::PEONAGIPHCL<T> ADKIKFEEMDJ;

	private IComparer<T> NMMGICIFPNA;

	public static global::PEONAGIPHCL<T> KFEPNBEHGIC => ADKIKFEEMDJ ?? (ADKIKFEEMDJ = new global::PEONAGIPHCL<T>());

	public override int Compare(T MDLJCPCEJCM, T JNMGEKPDOCF)
	{
		return NMMGICIFPNA.Compare(MDLJCPCEJCM, JNMGEKPDOCF);
	}

	public PEONAGIPHCL()
	{
		Type typeFromHandle = typeof(T);
		if (typeof(IComparable<>).MakeGenericType(typeof(T)).IsAssignableFrom(typeof(T)))
		{
			NMMGICIFPNA = Comparer<T>.Default;
		}
		else if (typeFromHandle.IsGenericType)
		{
			if (typeFromHandle.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				NMMGICIFPNA = Comparer<T>.Default;
			}
		}
		else if (typeFromHandle.IsEnum)
		{
			NMMGICIFPNA = null;
		}
		if (NMMGICIFPNA == null)
		{
			throw new NotSupportedException($"No valid Comparer for type:{typeFromHandle}");
		}
	}

	public unsafe override int GetHashCode()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ << (int)/*Error near IL_000d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
