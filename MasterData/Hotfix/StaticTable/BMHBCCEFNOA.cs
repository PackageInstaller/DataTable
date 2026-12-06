using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class BMHBCCEFNOA : HCJBDCOCNMO
{
	[CompilerGenerated]
	private IReadOnlyList<GGLAKHIJOEP> KPDFHNOBOCA__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM GOMMIPBKDFL__BackingField;

	public IReadOnlyList<GGLAKHIJOEP> PCHIGKBNONL
	{
		[CompilerGenerated]
		get
		{
			return KPDFHNOBOCA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPDFHNOBOCA__BackingField = value;
		}
	}

	public PFOKKIECJCM OMKIBACAOIB
	{
		[CompilerGenerated]
		get
		{
			return GOMMIPBKDFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOMMIPBKDFL__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		PCHIGKBNONL = MCJIKJFDIIN(AGPGLEMOGIM[1]);
		OMKIBACAOIB = new PFOKKIECJCM(AGPGLEMOGIM[2]);
	}

	public static List<GGLAKHIJOEP> MCJIKJFDIIN(string OHOBGIGFMNL)
	{
		List<GGLAKHIJOEP> list = new List<GGLAKHIJOEP>();
		if (string.IsNullOrEmpty(OHOBGIGFMNL))
		{
			return list;
		}
		string[] array = OHOBGIGFMNL.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
		foreach (string text in array)
		{
			int num = text.IndexOf(FOLNGIKNDAM.JCPGMGCIBNJ[0]);
			int num2 = text.IndexOf('~');
			if (num < 0 || num2 < 0 || num2 > num)
			{
				NKPCJIMOOLG.HCACLDKOOCC("负防转伤TransmitPercent分段配置格式错误:" + OHOBGIGFMNL);
				continue;
			}
			fix64 IMBDBDFDNLH = fix64.MinValue;
			if (num2 > 1 && !HAOPACOHJNK(text.Substring(1, num2 - 1), OHOBGIGFMNL, out IMBDBDFDNLH))
			{
				continue;
			}
			fix64 IMBDBDFDNLH2 = fix64.MaxValue;
			if (num - num2 > 2)
			{
				string text2 = text.Substring(num2 + 1, num - num2 - 2);
				if (text2.Length > 0 && !HAOPACOHJNK(text2, OHOBGIGFMNL, out IMBDBDFDNLH2))
				{
					continue;
				}
			}
			if (HAOPACOHJNK(text.Substring(num + 1), OHOBGIGFMNL, out var IMBDBDFDNLH3))
			{
				list.Add(new GGLAKHIJOEP(IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3));
			}
		}
		return list;
	}

	private static bool HAOPACOHJNK(string FCMKJABEDAA, string OHOBGIGFMNL, out fix64 IMBDBDFDNLH)
	{
		if (int.TryParse(FCMKJABEDAA, out var result))
		{
			IMBDBDFDNLH = fix64.MEKONCAOKFG(result);
			return true;
		}
		IMBDBDFDNLH = default;
		NKPCJIMOOLG.HCACLDKOOCC("负防转伤TransmitPercent分段配置数值解析失败:" + OHOBGIGFMNL);
		return false;
	}

	public BMHBCCEFNOA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
