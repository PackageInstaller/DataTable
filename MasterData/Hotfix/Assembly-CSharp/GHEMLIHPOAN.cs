using GF.DarKov;
using UnityEngine;
using UnityEngine.Rendering;

public class GHEMLIHPOAN : NNMDFGDHBIO
{
	private ObjectPool<GameObject> EHKNNMPHMAF = new ObjectPool<GameObject>(CLPDGMJNAAO, EKMGKBCEJIL, collectionCheck: true, PPCOFGNDKDP);

	public override void BIAFEHHDHEF()
	{
	}

	public void HNIBJBAELML(GameObject BPNAMLNEDMJ)
	{
		if ((bool)BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ.transform.parent = DarKovGameRoot.Ins.PoolRoot.transform;
			EHKNNMPHMAF.Release(BPNAMLNEDMJ);
		}
	}

	public override void DMACILDKJIL()
	{
	}

	public GameObject ECFIMKGGDPN()
	{
		return EHKNNMPHMAF.Get();
	}

	public override void HFDIIEGCJFF()
	{
		EHKNNMPHMAF.Destroy();
	}

	private static void EKMGKBCEJIL(GameObject NMNGGKPJHLD)
	{
		NMNGGKPJHLD.transform.parent = CBCLCGLIMIH.MEEDMDMIPFM;
		NMNGGKPJHLD.transform.localScale = Vector3.one;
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

	private static void CLPDGMJNAAO(GameObject NMNGGKPJHLD)
	{
		NMNGGKPJHLD.transform.parent = DarKovGameRoot.Ins.CameraPointRoot.transform;
		NMNGGKPJHLD.transform.localScale = Vector3.one;
	}
}
