using UnityEngine;

namespace UI._3DModel.CollectionRoom;

public class UIHandmadeBoxItem : MonoBehaviour
{
	public enum IONEANFAMNL
	{
		Normal = 1,
		HL = 2,
		CanSet = 3,
		CanNotSet = 4,
		HasModel = 0
	}

	private static readonly int CLBLKEGJNCF = Animator.StringToHash("Action");

	public Animator Animator;

	public IONEANFAMNL CurrentHandmadeBoxItemType = IONEANFAMNL.Normal;

	private bool MOEPIOKPBEB;

	private bool CACJNAJMOLJ;

	private Vector2Int FNIKKDEKIKN;

	public Vector2Int ILPJBHMHCGP => FNIKKDEKIKN;

	public void LPGHBBNLIFA()
	{
		Animator.keepAnimatorControllerStateOnDisable = true;
		GONMDIAFIKN();
	}

	public void NKBLDOJBBNC(bool GLMJJHHFEGG)
	{
		CACJNAJMOLJ = GLMJJHHFEGG;
	}

	public void PFCMEJCNCJO(int MGNGEPIFCGB, int EIMFOCJDJHP)
	{
		FNIKKDEKIKN = new Vector2Int(MGNGEPIFCGB, EIMFOCJDJHP);
	}

	public void GONMDIAFIKN()
	{
		APHONHMEMJG(IONEANFAMNL.Normal);
		MOEPIOKPBEB = false;
		CACJNAJMOLJ = false;
	}

	public void DPFICIBAILK(Vector2Int BKBOJCBNHBA, Vector2Int AJKFCPJPDHH, bool LDBDNHNOCFN)
	{
		if ((FNIKKDEKIKN.x >= BKBOJCBNHBA.x && FNIKKDEKIKN.x < BKBOJCBNHBA.x + AJKFCPJPDHH.x && FNIKKDEKIKN.y >= BKBOJCBNHBA.y && FNIKKDEKIKN.y < BKBOJCBNHBA.y + AJKFCPJPDHH.y) || !(AJKFCPJPDHH != default(Vector2Int)))
		{
			if (!LDBDNHNOCFN && (MOEPIOKPBEB || AJKFCPJPDHH == default(Vector2Int)))
			{
				CurrentHandmadeBoxItemType = IONEANFAMNL.Normal;
			}
			MOEPIOKPBEB = LDBDNHNOCFN;
		}
	}

	public void BOHGDDNHAAG(Vector2Int BKBOJCBNHBA, Vector2Int AJKFCPJPDHH)
	{
		if (MOEPIOKPBEB)
		{
			return;
		}
		if (FNIKKDEKIKN.x >= BKBOJCBNHBA.x && FNIKKDEKIKN.x < BKBOJCBNHBA.x + AJKFCPJPDHH.x)
		{
			if (FNIKKDEKIKN.y >= 0 && FNIKKDEKIKN.y < AJKFCPJPDHH.y)
			{
				CurrentHandmadeBoxItemType = (CACJNAJMOLJ ? IONEANFAMNL.CanNotSet : IONEANFAMNL.CanSet);
			}
			else if (FNIKKDEKIKN.y >= BKBOJCBNHBA.y && FNIKKDEKIKN.y < BKBOJCBNHBA.y + AJKFCPJPDHH.y)
			{
				CurrentHandmadeBoxItemType = IONEANFAMNL.HL;
			}
			else
			{
				CurrentHandmadeBoxItemType = IONEANFAMNL.Normal;
			}
		}
		else
		{
			CurrentHandmadeBoxItemType = IONEANFAMNL.Normal;
		}
		PLDEKPHBOJM();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/* /*Error near IL_0007: ldloc 200 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void PLDEKPHBOJM()
	{
		if (MOEPIOKPBEB)
		{
			CurrentHandmadeBoxItemType = IONEANFAMNL.HasModel;
		}
		Animator.SetInteger(CLBLKEGJNCF, (int)CurrentHandmadeBoxItemType);
	}

	public void APHONHMEMJG(IONEANFAMNL HOEPENOLMLG)
	{
		CurrentHandmadeBoxItemType = HOEPENOLMLG;
		PLDEKPHBOJM();
	}

	public void MHEEICBDOEE()
	{
	}
}
