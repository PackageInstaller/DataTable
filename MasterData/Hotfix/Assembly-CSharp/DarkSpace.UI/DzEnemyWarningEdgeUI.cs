using UnityEngine;
using XLua.LuaUiBind;

namespace DarkSpace.UI;

public class DzEnemyWarningEdgeUI : DzEdgeBaseUI
{
	private Transform IPNIAACLFGP;

	private Animator JODIKCJCEIP;

	private static readonly int MCHCBNJDIDL = Animator.StringToHash("FadeIn");

	private static readonly int LECKKOBJBPK = Animator.StringToHash("FadeOut");

	protected override float NJMFAFGLCED => (float)LKPKEOCIFAI.FNDKCHDODEH.LFMGJGJBLLK;

	protected override float OJLPLMFIJGM => (float)LKPKEOCIFAI.FNDKCHDODEH.FNDGBDLKMNH;

	protected override Vector3 HNOFFPNGLDF => Vector3.down;

	protected override void IBOILHENDFI(bool APILLHCGNJF)
	{
		base.IBOILHENDFI(APILLHCGNJF);
		JODIKCJCEIP.enabled = true;
		if (APILLHCGNJF)
		{
			JODIKCJCEIP.ResetTrigger(MCHCBNJDIDL);
			JODIKCJCEIP.SetTrigger(LECKKOBJBPK);
		}
		else
		{
			JODIKCJCEIP.SetTrigger(MCHCBNJDIDL);
			JODIKCJCEIP.ResetTrigger(LECKKOBJBPK);
		}
	}

	public DzEnemyWarningEdgeUI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IPNFKGMIGKJ()
	{
		LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Transform>("mComp_Arrow", out IPNIAACLFGP);
		component.DEEGNNPPAOH<Animator>("mComp_animator", out JODIKCJCEIP);
	}

	public override void PJFNFLFBFJI(BDMBBEEBBJP JENCAPAELCK)
	{
		base.PJFNFLFBFJI(JENCAPAELCK);
		IPNFKGMIGKJ();
		JODIKCJCEIP.enabled = false;
		transform.localScale = Vector3.zero;
	}

	protected override void IEHFGCONEJO(float PFOFDJHFBLE)
	{
		base.IEHFGCONEJO(PFOFDJHFBLE);
		IPNIAACLFGP.localEulerAngles = new Vector3(0f, 0f, PFOFDJHFBLE);
	}
}
