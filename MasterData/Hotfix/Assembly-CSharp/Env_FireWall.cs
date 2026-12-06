using CommonFrameWork;
using TarodevController;
using UnityEngine;

public class Env_FireWall : MonoBehaviour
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

	[SerializeField]
	private BoxCollider2D box;

	private Bounds DFADCJIPDON;

	private void Update()
	{
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	private void AEFBLOOHDLJ()
	{
		if ((RightDown_in || LeftDown_in || RightUp_in || LeftUp_in) && !ADJLDNENEON.enchant_cold)
		{
			ADJLDNENEON.ICNEAHCIBDP();
		}
	}

	private void FAKKDEIPMGI()
	{
		DFADCJIPDON = box.bounds;
		RightDown_in = DFADCJIPDON.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = DFADCJIPDON.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = DFADCJIPDON.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = DFADCJIPDON.Contains(ADJLDNENEON.ENDCAJMJALL);
	}

	public Env_FireWall()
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

	private void Start()
	{
		box = GetComponent<BoxCollider2D>();
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		DFADCJIPDON = box.bounds;
	}
}
