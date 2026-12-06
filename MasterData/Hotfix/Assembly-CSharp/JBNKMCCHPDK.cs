using DarkSpace;
using UnityEngine;
using UnityEngine.Rendering;

public class JBNKMCCHPDK : PFBMJGNNMAN
{
	private ObjectPool<GameObject> EHKNNMPHMAF = new ObjectPool<GameObject>(CLPDGMJNAAO, EKMGKBCEJIL, collectionCheck: true, PPCOFGNDKDP);

	public GameObject ECFIMKGGDPN()
	{
		return EHKNNMPHMAF.Get();
	}

	private static void EKMGKBCEJIL(GameObject NMNGGKPJHLD)
	{
		NMNGGKPJHLD.transform.parent = IDMJPDKAIOJ.MEEDMDMIPFM;
		NMNGGKPJHLD.transform.localScale = Vector3.one;
	}

	private static void CLPDGMJNAAO(GameObject NMNGGKPJHLD)
	{
		NMNGGKPJHLD.transform.parent = DarkGameRoot.Ins.CameraPointRoot.transform;
		NMNGGKPJHLD.transform.localScale = Vector3.one;
	}

	public override void GHPCAEGMIMN()
	{
	}

	public override void NICOKPIEMHN()
	{
		EHKNNMPHMAF.Destroy();
	}

	public override void FLEEKHBILKG()
	{
	}

	private static void PPCOFGNDKDP(GameObject NMNGGKPJHLD)
	{
		//IL_0007: Invalid comparison between Unknown and Obj
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0009: Stack underflow*/ == null)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < checked(/*Error near IL_000c: Stack underflow*/ * /*Error near IL_000c: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Read out of bounds.*/;
	}

	public void HNIBJBAELML(GameObject BPNAMLNEDMJ)
	{
		if ((bool)BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ.transform.parent = null;
			EHKNNMPHMAF.Release(BPNAMLNEDMJ);
		}
	}
}
