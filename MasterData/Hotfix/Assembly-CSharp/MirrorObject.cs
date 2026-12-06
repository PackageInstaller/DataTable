using CommonFrameWork;
using UnityEngine;

[ExecuteInEditMode]
public class MirrorObject : MonoBehaviour
{
	public MirrorCamera mirrorCam;

	[HideInInspector]
	public int renderSeed;

	private bool FFAOEKLIALC;

	public void Start()
	{
		gameObject.layer = KBEBLHEANKM.DMJGHMNCFKN;
		FFAOEKLIALC = false;
	}

	public void OnWillRenderObject()
	{
		if (mirrorCam != null)
		{
			if (!FFAOEKLIALC)
			{
				Singleton<EAKLFIJDEMJ>.Instance.NMALMNGGAMO(this);
				FFAOEKLIALC = true;
			}
			Singleton<EAKLFIJDEMJ>.Instance.CMDIAGMCCOO(this);
		}
		else
		{
			FFAOEKLIALC = false;
		}
	}

	public MirrorObject()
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
