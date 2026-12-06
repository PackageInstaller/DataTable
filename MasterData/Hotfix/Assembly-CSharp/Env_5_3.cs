using CommonFrameWork;
using TarodevController;
using UnityEngine;

public class Env_5_3 : MonoBehaviour
{
	private HocoldPlayerController ADJLDNENEON;

	[SerializeField]
	private bool LeftUp_in;

	[SerializeField]
	private bool LeftDown_in;

	[SerializeField]
	private bool RightUp_in;

	[SerializeField]
	private bool RightDown_in;

	private bool AMPAPIMMJND;

	private bool KHBKCHICBDP;

	private BoxCollider2D PEOMDIHIEGP;

	public BoxCollider2D box_Test;

	private Bounds DFADCJIPDON;

	private void Update()
	{
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	public Env_5_3()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void AEFBLOOHDLJ()
	{
		AMPAPIMMJND = RightDown_in || LeftDown_in || RightUp_in || LeftUp_in;
		if (RightDown_in || LeftDown_in || RightUp_in || LeftUp_in)
		{
			PEOMDIHIEGP.enabled = false;
		}
		if (!AMPAPIMMJND && KHBKCHICBDP)
		{
			PEOMDIHIEGP.enabled = true;
		}
		KHBKCHICBDP = AMPAPIMMJND;
	}

	private void FAKKDEIPMGI()
	{
		DFADCJIPDON = box_Test.bounds;
		RightDown_in = DFADCJIPDON.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = DFADCJIPDON.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = DFADCJIPDON.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = DFADCJIPDON.Contains(ADJLDNENEON.ENDCAJMJALL);
	}

	private void Start()
	{
		PEOMDIHIEGP = GetComponent<BoxCollider2D>();
		DFADCJIPDON = box_Test.bounds;
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
	}
}
