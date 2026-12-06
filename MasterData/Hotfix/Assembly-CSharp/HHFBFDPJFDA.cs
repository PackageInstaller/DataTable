using DarKov.UI;
using UnityEngine;
using XLua.LuaUiBind;

public class HHFBFDPJFDA : AKKFPAFPIJA
{
	private LuaBindingNew EINDNCIFJDH;

	public DarkovJoystick CNLJGFPPGDH;

	public RectTransform COPGOHCPAMA;

	public RectTransform KGGHCPOOPJL;

	public RectTransform CFMKNKEMMCP;

	public Animator BOHDINBLODK;

	public RectTransform NLGHNHHHONL;

	public RectTransform AJEODDCKAGE;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		if (JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Move", out EINDNCIFJDH))
		{
			CNLJGFPPGDH = EINDNCIFJDH.GMBACJEEACH<DarkovJoystick>("mStick_Move");
			COPGOHCPAMA = EINDNCIFJDH.GMBACJEEACH<RectTransform>("dotGrey");
			KGGHCPOOPJL = EINDNCIFJDH.GMBACJEEACH<RectTransform>("dotOrange");
			CFMKNKEMMCP = EINDNCIFJDH.GMBACJEEACH<RectTransform>("joyStickGameObject");
			BOHDINBLODK = EINDNCIFJDH.GMBACJEEACH<Animator>("mAni_MoveBtn");
			AJEODDCKAGE = CFMKNKEMMCP.parent.GetComponent<RectTransform>();
			NLGHNHHHONL = KGGHCPOOPJL.parent.GetComponent<RectTransform>();
		}
	}

	public unsafe HHFBFDPJFDA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
