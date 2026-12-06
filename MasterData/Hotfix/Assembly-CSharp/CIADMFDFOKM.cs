using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIADMFDFOKM : JJJIPEBLKII
{
	public GFButton HJMBKLAAKDM;

	public GFButton ALDMMAKGAOF;

	public GFButton DODLMPPFMPJ;

	public RectTransform BPOEDBGKFHC;

	public GFButton JLFDIEDHPNP;

	public GFButton OKIAHPPINNA;

	public GFButton EAKKMIPIHLG;

	public Animator OEMPBINIBDE;

	public RectTransform CLFCAGKILEB;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Back", out HJMBKLAAKDM);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Guide", out ALDMMAKGAOF);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Map", out DODLMPPFMPJ);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Reset", out JLFDIEDHPNP);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_Action", out BPOEDBGKFHC);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Exit", out OKIAHPPINNA);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Statistics", out EAKKMIPIHLG);
		OEMPBINIBDE = EAKKMIPIHLG?.GetComponent<Animator>();
		if (OEMPBINIBDE != null)
		{
			OEMPBINIBDE.keepAnimatorControllerStateOnDisable = true;
		}
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_StatisticsAni", out CLFCAGKILEB);
	}
}
