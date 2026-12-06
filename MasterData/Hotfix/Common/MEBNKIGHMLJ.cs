using System;

[AKKEFECJKHH]
internal class MEBNKIGHMLJ : CPIIJIOFBAD
{
	private Action NKMFKDOKDIB;

	public override void NALMLFBHNBK()
	{
		JNIOMFNJBID.EJCOJJOOHFG(this);
	}

	public override void Clear()
	{
		NKMFKDOKDIB = null;
	}

	public MEBNKIGHMLJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC, Action EKKHGACDHMG)
	{
		base.LPGHBBNLIFA(LBAGFFMFJLC);
		NKMFKDOKDIB = EKKHGACDHMG;
	}

	public override string PEGMNNNIFLG()
	{
		if (NKMFKDOKDIB != null)
		{
			return "Method.Name:" + NKMFKDOKDIB.Method.Name + "  Target:" + NKMFKDOKDIB.Target?.GetType().Name;
		}
		return string.Empty;
	}

	public override void DGFCIHCNDKP()
	{
		NKMFKDOKDIB?.Invoke();
	}
}
