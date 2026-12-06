using CommonFrameWork;
using TarodevController;
using UnityEngine;

public class Env_cold : MonoBehaviour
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

	private Bounds DFADCJIPDON;

	private float BCKLONABFIE;

	private int BECEDEICAJO;

	private void Update()
	{
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	private void Start()
	{
		PEOMDIHIEGP = GetComponent<BoxCollider2D>();
		DFADCJIPDON = PEOMDIHIEGP.bounds;
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
	}

	private void AEFBLOOHDLJ()
	{
		AMPAPIMMJND = RightDown_in || LeftDown_in || RightUp_in || LeftUp_in;
		if (RightDown_in || LeftDown_in || RightUp_in || LeftUp_in)
		{
			BECEDEICAJO = ((!(ADJLDNENEON.enchant_Value > 0f)) ? 1 : 2);
			BCKLONABFIE += Time.deltaTime;
			if (BCKLONABFIE >= 0.1f)
			{
				ADJLDNENEON.enchant_Value -= (float)BECEDEICAJO * Time.deltaTime * (float)ADJLDNENEON.enchant_add_rate;
				ADJLDNENEON.enchant_Value = Mathf.Clamp(ADJLDNENEON.enchant_Value, -100f, 100f);
				ADJLDNENEON.is_Enchant = true;
			}
		}
		if (!AMPAPIMMJND && KHBKCHICBDP)
		{
			BCKLONABFIE = 0f;
			ADJLDNENEON.is_Enchant = false;
		}
		KHBKCHICBDP = AMPAPIMMJND;
	}

	public Env_cold()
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

	private void FAKKDEIPMGI()
	{
		DFADCJIPDON = PEOMDIHIEGP.bounds;
		RightDown_in = DFADCJIPDON.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = DFADCJIPDON.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = DFADCJIPDON.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = DFADCJIPDON.Contains(ADJLDNENEON.ENDCAJMJALL);
	}
}
