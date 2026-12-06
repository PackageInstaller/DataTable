using System;
using UnityEngine;

public class ELFHGMIKNKC
{
	private int NINNEDGPAKI;

	private float AICLOCGAEIB;

	private bool KKJJGIDIOMJ;

	private object AJPEPFHABLL;

	private Action<object> NEFPLGLCGNJ;

	public bool CHBHOPHEGHL => KKJJGIDIOMJ;

	public void OEIAOOGFNBJ(int PMPFKPHJBBP, Action<object> EKKHGACDHMG, object BLBAOLKJKLI)
	{
		NINNEDGPAKI = Mathf.CeilToInt((float)PMPFKPHJBBP * EBCJIPKAPGO.KCDABGKEOAL);
		NEFPLGLCGNJ = EKKHGACDHMG;
		AJPEPFHABLL = BLBAOLKJKLI;
		AICLOCGAEIB = 0f;
		KKJJGIDIOMJ = false;
	}

	public void Update()
	{
		if (!KKJJGIDIOMJ)
		{
			AICLOCGAEIB++;
			if (AICLOCGAEIB >= (float)Mathf.CeilToInt((float)NINNEDGPAKI * EBCJIPKAPGO.KCDABGKEOAL))
			{
				KKJJGIDIOMJ = true;
				NEFPLGLCGNJ?.Invoke(AJPEPFHABLL);
			}
		}
	}

	public ELFHGMIKNKC()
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

	public void OFCHJEBIIKP()
	{
		KKJJGIDIOMJ = true;
	}
}
