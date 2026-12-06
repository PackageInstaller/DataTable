using Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineBrain))]
public class CheckForCameraBlending : MonoBehaviour
{
	public delegate void NDCBBMOJKOJ();

	public delegate void EJLPMDJOCDA();

	private CinemachineBrain CKHLJMIONGL;

	private bool CKMNOABKBMA;

	public static event NDCBBMOJKOJ LGOGDJNIOEB;

	public static event EJLPMDJOCDA BFPLNGANGGJ;

	private void Awake()
	{
		CKHLJMIONGL = GetComponent<CinemachineBrain>();
	}

	public CheckForCameraBlending()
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

	private void Update()
	{
		if (CKHLJMIONGL.IsBlending)
		{
			if (!CKMNOABKBMA && LGOGDJNIOEB != null)
			{
				LGOGDJNIOEB();
			}
			CKMNOABKBMA = true;
		}
		else if (CKMNOABKBMA)
		{
			if (BFPLNGANGGJ != null)
			{
				BFPLNGANGGJ();
			}
			CKMNOABKBMA = false;
		}
	}

	private void Start()
	{
		CKMNOABKBMA = false;
	}
}
