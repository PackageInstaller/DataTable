using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LobbyTransitionLoadingCtrl : MonoBehaviour
{
	private LuaBindingNew CHGDHFKLIFB;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	public void PHAPPIBPKED(int CJKIMHCCNEJ)
	{
	}

	public void IPNFKGMIGKJ()
	{
		if (LobbyHelper.ELPMFBDPLID())
		{
			KNLOEPNJDIK.SetTrigger("ToSunFadeIn");
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(802002);
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("ToMoonFadeIn");
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(802001);
		}
	}

	private void OnDestroy()
	{
	}

	private void Awake()
	{
		if (CHGDHFKLIFB == null)
		{
			CHGDHFKLIFB = GetComponent<LuaBindingNew>();
			KNLOEPNJDIK = CHGDHFKLIFB.GMBACJEEACH<Animator>("mAnimator_Root");
			DCLHIBHKHKB = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Name");
		}
	}

	public LobbyTransitionLoadingCtrl()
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
