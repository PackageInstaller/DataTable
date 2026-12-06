using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJEBFFJBMPG : JJJIPEBLKII
{
	public Transform ELFPMBBMELF;

	public LuaBindingNew LPEODAJOHNJ;

	public ScrollListChild GNNMDHAOFOL;

	public ScrollListChild KGCKJBEILIG;

	public RectTransform PLNPNAENBPO;

	public Button ACDOAOLAFHJ;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		if (JFECKPKINIC.DEEGNNPPAOH<Transform>("mBind_BuffRoot", out ELFPMBBMELF))
		{
			LPEODAJOHNJ = ELFPMBBMELF.gameObject.GetComponent<LuaBindingNew>();
			if (LPEODAJOHNJ.DEEGNNPPAOH<RectTransform>("mTran_Line", out PLNPNAENBPO))
			{
				AGAKLCLLJEN.FPNPPHIPMGF(PLNPNAENBPO.gameObject, ECACABAAFDJ: false);
			}
			LPEODAJOHNJ.DEEGNNPPAOH<Button>("mBtn_BuffDetails", out ACDOAOLAFHJ);
			LPEODAJOHNJ.DEEGNNPPAOH<ScrollListChild>("mScroll_PlayerBuff", out GNNMDHAOFOL);
			LPEODAJOHNJ.DEEGNNPPAOH<ScrollListChild>("mScroll_CarBuff", out KGCKJBEILIG);
		}
	}
}
