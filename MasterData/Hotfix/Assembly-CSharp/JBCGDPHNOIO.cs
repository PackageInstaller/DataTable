using System;
using System.Reflection;
using System.Text;

public static class JBCGDPHNOIO
{
	public static DILMEGFGPBI JLIFAFAFPEJ()
	{
		uint num = 0u;
		for (int i = 1; i < 22; i++)
		{
			num |= (uint)(1 << i);
		}
		return (DILMEGFGPBI)num;
	}

	public static bool AOPLGLFGGIA(DILMEGFGPBI BCDLGENOHEG, MLOPDAPGEGH KAAFGNGLFGL)
	{
		return (BCDLGENOHEG & BHEOKIBOMJF(KAAFGNGLFGL)) != 0;
	}

	public static string LOBBEKICANH(DILMEGFGPBI BCDLGENOHEG)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 1; i < 22; i++)
		{
			if (((uint)BCDLGENOHEG & (uint)(1 << i)) != 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('、');
				}
				stringBuilder.Append(KKLCDLIJPOO.HEAKDELLBPK((MLOPDAPGEGH)i));
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString();
		}
		return "空";
	}

	public static bool AOPLGLFGGIA(GHEOJHMLIIN BCDLGENOHEG, NHMIALIMBEH NJLELAOLJLP)
	{
		return (BCDLGENOHEG & BHEOKIBOMJF(NJLELAOLJLP)) != 0;
	}

	public static GHEOJHMLIIN BHEOKIBOMJF(NHMIALIMBEH NJLELAOLJLP)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0003: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0006: Stack underflow*// /*Error near IL_0006: Stack underflow*/;
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public static string LOBBEKICANH(GHEOJHMLIIN BCDLGENOHEG)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 1; i < 11; i++)
		{
			if (((uint)BCDLGENOHEG & (uint)(1 << i)) != 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('、');
				}
				stringBuilder.Append(JMMBFCGNAKA.HEAKDELLBPK((NHMIALIMBEH)i));
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString();
		}
		return "空";
	}

	public static GHEOJHMLIIN PNGEMFGMOHB()
	{
		uint num = 0u;
		for (int i = 1; i < 11; i++)
		{
			num |= (uint)(1 << i);
		}
		return (GHEOJHMLIIN)num;
	}

	public static string KDNDELJGKKC()
	{
		StringBuilder stringBuilder = new StringBuilder();
		FieldInfo[] fields = typeof(DILMEGFGPBI).GetFields(BindingFlags.Static | BindingFlags.Public);
		for (int i = 0; i < fields.Length; i++)
		{
			uint num = Convert.ToUInt32(fields[i].GetRawConstantValue());
			if (num == 0)
			{
				continue;
			}
			if (!Enum.TryParse<MLOPDAPGEGH>(fields[i].Name, out var result))
			{
				stringBuilder.AppendLine("[错] 掩码成员 " + fields[i].Name + " 在类别枚举里没有同名项");
				continue;
			}
			uint num2 = (uint)(1 << (int)result);
			if (num != num2)
			{
				stringBuilder.AppendLine("[错] 掩码 " + fields[i].Name + " 位序与类别值不符,应为 1u << " + (int)result);
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString();
		}
		return null;
	}

	public static DILMEGFGPBI BHEOKIBOMJF(MLOPDAPGEGH KAAFGNGLFGL)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0003: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0006: Stack underflow*// /*Error near IL_0006: Stack underflow*/;
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
