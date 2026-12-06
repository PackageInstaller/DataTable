using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class CommandCenterPuppy : MonoBehaviour
{
	public Vector3 OriPos;

	public Vector3 OriEulerAngles;

	public Vector3 OriScale;

	public float HudEulerAnglesY;

	private Transform NBDCJEFOPML;

	private Animator EOBHELMIIEL;

	[CompilerGenerated]
	private Vector3 LKPPGENENEC()
	{
		return NBDCJEFOPML.localEulerAngles;
	}

	private void Awake()
	{
		NBDCJEFOPML = transform;
		EOBHELMIIEL = GetComponent<Animator>();
		if ((bool)EOBHELMIIEL)
		{
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		}
	}

	public void HHFIGAOBMCF(bool NCBKICPGAGB, float MKLGCENPBKL)
	{
		DOTween.To(() => NBDCJEFOPML.localEulerAngles, (Vector3 MDLJCPCEJCM) =>
		{
			NBDCJEFOPML.localEulerAngles = MDLJCPCEJCM;
		}, new Vector3(NBDCJEFOPML.localEulerAngles.x, NCBKICPGAGB ? HudEulerAnglesY : OriEulerAngles.y, NBDCJEFOPML.localEulerAngles.z), MKLGCENPBKL);
	}

	[CompilerGenerated]
	private void PGGKJPPNMAA(Vector3 MDLJCPCEJCM)
	{
		NBDCJEFOPML.localEulerAngles = MDLJCPCEJCM;
	}

	public CommandCenterPuppy()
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
}
