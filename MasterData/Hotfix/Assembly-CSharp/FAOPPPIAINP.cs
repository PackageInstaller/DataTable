using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAOPPPIAINP
{
	private Action GDLFDPMPIDP;

	private uint AJOLKBDEEKI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OPONDBHHJDP;

	private RectTransform HCCCMKBBEIF;

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
	}

	public void GHFBIPNAGJM(bool LMOJOLOLOCJ)
	{
		OPONDBHHJDP.interactable = LMOJOLOLOCJ;
	}

	public void MHEEICBDOEE()
	{
	}

	public void OOBMAFNFHCM()
	{
		bool jLDANEKNAAH = Singleton<CPEBOKAGMIK>.Instance.PDAIDFFEFFF(AJOLKBDEEKI) || Singleton<KDNAIFILDIH>.Instance.CKDGJMKGPNL(AJOLKBDEEKI);
		HCCCMKBBEIF.KJKHOEOBEPE(jLDANEKNAAH);
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public bool NAOENJOIJJP()
	{
		return OPONDBHHJDP.interactable;
	}

	public void JPPFKIJODAG(Action PJOEPJLIBJB)
	{
		GDLFDPMPIDP = PJOEPJLIBJB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
	{
		GDLFDPMPIDP?.Invoke();
	}

	public void FCHGPGONDMM(bool NECKPKCEBJM)
	{
		AGHHMENBCAK(NECKPKCEBJM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OPONDBHHJDP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnChrSkin");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public FAOPPPIAINP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(OPONDBHHJDP).onClick = PHKMMPGAKNC;
	}
}
