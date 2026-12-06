using System;

public class GMIJFHMCJJG : AGJJAJMOEEO, ADBLGNPIBCJ
{
	public uint PGMBFLKLAMJ;

	public PFOKKIECJCM[] OOEFDGHFJEG;

	private static PFOKKIECJCM BPNKKHBLGCB(string FCMKJABEDAA)
	{
		if (FCMKJABEDAA.DMILCPDEDKK("sk") || FCMKJABEDAA.DMILCPDEDKK("&"))
		{
			NKPCJIMOOLG.HCACLDKOOCC("[SoulSkillRateParam] 魂技系数元素不支持嵌套sk或&前缀: " + FCMKJABEDAA);
			return default;
		}
		return new PFOKKIECJCM(FCMKJABEDAA);
	}

	public PIEJFELDPBB JEJJCEFNKBC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new PIEJFELDPBB
		{
			PGMBFLKLAMJ = PGMBFLKLAMJ,
			OOEFDGHFJEG = MLJAAIOBKGA.NBJAIIHOMJG(OOEFDGHFJEG)
		};
	}

	public override string ToString()
	{
		int[] array = new int[OOEFDGHFJEG?.Length ?? 0];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = OOEFDGHFJEG[i].DNKINNAGKKE;
		}
		return "sk" + PGMBFLKLAMJ + "|" + string.Join("|", array);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, JEJJCEFNKBC(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<PIEJFELDPBB>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected void KDDHKNKGMEJ(in PIEJFELDPBB MINCLGMPODP, EEOOCJKKFLF MLJAAIOBKGA)
	{
		PGMBFLKLAMJ = MINCLGMPODP.PGMBFLKLAMJ;
		OOEFDGHFJEG = MLJAAIOBKGA.DILACAFPPLJ<PFOKKIECJCM>(MINCLGMPODP.OOEFDGHFJEG);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		PGMBFLKLAMJ = 0u;
		HNHBCCDGDDP.HLLDFDHEBDH(OOEFDGHFJEG);
		OOEFDGHFJEG = null;
	}

	public static GMIJFHMCJJG MCJIKJFDIIN(string FCMKJABEDAA)
	{
		if (string.IsNullOrEmpty(FCMKJABEDAA) || !FCMKJABEDAA.DMILCPDEDKK("sk"))
		{
			return null;
		}
		return new GMIJFHMCJJG(FCMKJABEDAA);
	}

	public GMIJFHMCJJG(string FCMKJABEDAA)
	{
		string[] array = FCMKJABEDAA.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
		PGMBFLKLAMJ = 0u;
		OOEFDGHFJEG = Array.Empty<PFOKKIECJCM>();
		if (array.Length >= 1)
		{
			uint.TryParse(array[0].Substring(2), out PGMBFLKLAMJ);
		}
		if (array.Length >= 2)
		{
			OOEFDGHFJEG = new PFOKKIECJCM[array.Length - 1];
			for (int i = 1; i < array.Length; i++)
			{
				OOEFDGHFJEG[i - 1] = BPNKKHBLGCB(array[i]);
			}
		}
	}

	public PFOKKIECJCM LMJIGNEPKGM(int BHOIAFAGDIA)
	{
		if (OOEFDGHFJEG == null || OOEFDGHFJEG.Length == 0)
		{
			return default;
		}
		if (BHOIAFAGDIA <= 1)
		{
			return OOEFDGHFJEG[0];
		}
		if (BHOIAFAGDIA > OOEFDGHFJEG.Length)
		{
			return OOEFDGHFJEG[OOEFDGHFJEG.Length - 1];
		}
		return OOEFDGHFJEG[BHOIAFAGDIA - 1];
	}

	public GMIJFHMCJJG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
