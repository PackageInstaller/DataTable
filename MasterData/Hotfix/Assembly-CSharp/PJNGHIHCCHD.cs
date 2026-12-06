using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PJNGHIHCCHD
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JDGPHPHPFGE;

	private Image MMLBACNMKPL;

	public PJNGHIHCCHD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GPOAKEGCINL(bool KNEJDHGPNOO, bool ACHAKMCEFNF)
	{
		JDGPHPHPFGE.KJKHOEOBEPE(KNEJDHGPNOO);
		MMLBACNMKPL.KJKHOEOBEPE(KNEJDHGPNOO);
		Animation component = MMLBACNMKPL.GetComponent<Animation>();
		if ((component != null) & ACHAKMCEFNF)
		{
			component.Stop();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDGPHPHPFGE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Light");
		MMLBACNMKPL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LightFx");
	}
}
