using CommonFrameWork;
using TarodevController;
using UnityEngine;

public class Rebirth : MonoBehaviour
{
	private HocoldPlayerController ADJLDNENEON;

	private Bounds DFADCJIPDON;

	private BoxCollider2D PEOMDIHIEGP;

	public bool isReverse;

	[SerializeField]
	private bool LeftUp_in;

	[SerializeField]
	private bool LeftDown_in;

	[SerializeField]
	private bool RightUp_in;

	[SerializeField]
	private bool RightDown_in;

	public void HLOBLMHHEMN()
	{
		if (!(ADJLDNENEON.rebirth == transform))
		{
			ADJLDNENEON.rebirth = transform;
			Singleton<JIMGANIOJPP>.Instance.HLOBLMHHEMN(ADJLDNENEON.rebirth.position, isReverse);
		}
	}

	private void FNBKBBAGHIF()
	{
		if (RightDown_in || LeftDown_in || RightUp_in || LeftUp_in)
		{
			HLOBLMHHEMN();
		}
	}

	private void Start()
	{
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		PEOMDIHIEGP = GetComponent<BoxCollider2D>();
		DFADCJIPDON = PEOMDIHIEGP.bounds;
	}

	private void Update()
	{
		CIPOEGOECCG();
		FNBKBBAGHIF();
	}

	public Rebirth()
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

	private void CIPOEGOECCG()
	{
		DFADCJIPDON = PEOMDIHIEGP.bounds;
		RightDown_in = DFADCJIPDON.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = DFADCJIPDON.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = DFADCJIPDON.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = DFADCJIPDON.Contains(ADJLDNENEON.ENDCAJMJALL);
	}
}
