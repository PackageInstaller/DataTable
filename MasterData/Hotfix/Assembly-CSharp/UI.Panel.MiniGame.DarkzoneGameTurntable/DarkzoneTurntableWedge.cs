using UnityEngine;
using XLua.LuaUiBind;

namespace UI.Panel.MiniGame.DarkzoneGameTurntable;

public class DarkzoneTurntableWedge : MonoBehaviour
{
	private bool ECACABAAFDJ;

	private Animator PFCCGBMFHJM;

	private float DHGMFPJDFNG;

	private int JFDBEBMJNEE;

	private bool PKMOINEKCNC;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public float HJFMEKNFHOF()
	{
		return DHGMFPJDFNG;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		this.ECACABAAFDJ = ECACABAAFDJ;
		PFCCGBMFHJM.SetInteger(GGKJCGLJEKO, ECACABAAFDJ ? 2 : 0);
	}

	public void BOEMCIMHBLG()
	{
		if (!PKMOINEKCNC)
		{
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			PFCCGBMFHJM = component.GMBACJEEACH<Animator>("mAnimator_DarkzoneGameTurntableItem");
			PFCCGBMFHJM.keepAnimatorControllerStateOnDisable = true;
			PKMOINEKCNC = true;
		}
	}

	public void DNODLOGKAIC(bool AKGFJPOGHIF)
	{
		if (!ECACABAAFDJ)
		{
			PFCCGBMFHJM.SetInteger(GGKJCGLJEKO, AKGFJPOGHIF ? 1 : 0);
		}
	}

	public bool GGAMCFHBHBP()
	{
		return ECACABAAFDJ;
	}

	public void FBDPGDOINDK(int JFDBEBMJNEE)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
	}

	public void GCOIBHGFMOC()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void Awake()
	{
		BOEMCIMHBLG();
	}

	public DarkzoneTurntableWedge()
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
