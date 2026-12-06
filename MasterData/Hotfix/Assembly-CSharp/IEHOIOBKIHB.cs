using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IEHOIOBKIHB
{
	private Action<uint> GLNKIDPBGHO;

	private List<BAMOOJFIEEF> AFHIBPBDMIH = new List<BAMOOJFIEEF>();

	private NECOJIHKCEA BJJPFIMNOLA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OEGOMHBHPMI;

	private ScrollListChild PPOCIDJDMMH;

	private RectTransform ANKODADFFCN;

	private RectTransform OPADEMIFLMO;

	public RectTransform BLABEIGKNDH => OPADEMIFLMO;

	public IEHOIOBKIHB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(OEGOMHBHPMI).onClick = GJOAAKBJMLI;
		BECGLGNGOJH();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NGPHFPLMDOE()
	{
		if (DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ != null)
		{
			int num = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.LNCEEEKAGBJ();
			for (int i = 0; i < num; i++)
			{
				NDHMMAOAIGH aOOMDAPOHIG = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(i);
				BAMOOJFIEEF bAMOOJFIEEF = new BAMOOJFIEEF(PPOCIDJDMMH.GHHMGPGKEBD());
				bAMOOJFIEEF.PKBKGFGNFBL(aOOMDAPOHIG, CGJHOEBEGNI);
				AFHIBPBDMIH.Add(bAMOOJFIEEF);
			}
		}
	}

	private void BECGLGNGOJH()
	{
		int num = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.LNCEEEKAGBJ();
		for (int i = 0; i < num; i++)
		{
			NDHMMAOAIGH aOOMDAPOHIG = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(i);
			BAMOOJFIEEF bAMOOJFIEEF = new BAMOOJFIEEF(PPOCIDJDMMH.GHHMGPGKEBD());
			bAMOOJFIEEF.PKBKGFGNFBL(aOOMDAPOHIG, CGJHOEBEGNI);
			AFHIBPBDMIH.Add(bAMOOJFIEEF);
		}
	}

	private void GJOAAKBJMLI(GameObject PJIBLJBPEAO)
	{
		EHEJJLLGLCE(0u);
	}

	public void IPPHGLHMOEI()
	{
		for (int i = 0; i < AFHIBPBDMIH.Count; i++)
		{
			NDHMMAOAIGH aOOMDAPOHIG = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(i);
			AFHIBPBDMIH.get_Item(i).PKBKGFGNFBL(aOOMDAPOHIG, CGJHOEBEGNI);
		}
	}

	public void ELMINAIGGCA()
	{
		if (BJJPFIMNOLA.GIHOEOLGGNG == null)
		{
			return;
		}
		for (int i = 1; i <= AFHIBPBDMIH.Count; i++)
		{
			if (BJJPFIMNOLA.GIHOEOLGGNG.TryGetValue(i, out var value))
			{
				AFHIBPBDMIH.get_Item(i - 1).DAPEEPDMGKK(value.NDHMMAOAIGH, CGJHOEBEGNI);
			}
		}
	}

	[CompilerGenerated]
	private void FNHAGBECODP()
	{
		GJOAAKBJMLI(IIOABMACGMK.gameObject);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void EHEJJLLGLCE(uint IHCHOJFOAAJ)
	{
		GLNKIDPBGHO?.Invoke(IHCHOJFOAAJ);
		LJMIBEAMKKG(IHCHOJFOAAJ);
	}

	public IEHOIOBKIHB(Transform IIHMKDNGOAA, NECOJIHKCEA JNJOPJAEKLH)
	{
		BJJPFIMNOLA = JNJOPJAEKLH;
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(OEGOMHBHPMI).onClick = GJOAAKBJMLI;
		NGPHFPLMDOE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OEGOMHBHPMI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Character");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		ANKODADFFCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("PSConfirm");
		OPADEMIFLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("PSClose");
	}

	public void LJMIBEAMKKG(uint IHCHOJFOAAJ)
	{
		OEGOMHBHPMI.interactable = IHCHOJFOAAJ != 0;
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			LuaBindingNew component = OEGOMHBHPMI.GetComponent<LuaBindingNew>();
			HIDInputActionBinding hIDInputActionBinding = null;
			hIDInputActionBinding = ((!OEGOMHBHPMI.interactable) ? component.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, ANKODADFFCN, () =>
			{
				GJOAAKBJMLI(IIOABMACGMK.gameObject);
			}) : component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, IIOABMACGMK, ANKODADFFCN));
			if (hIDInputActionBinding != null)
			{
				if (IHCHOJFOAAJ == 0)
				{
					hIDInputActionBinding.hintId = 18;
				}
				else
				{
					hIDInputActionBinding.hintId = 710001;
				}
			}
		}
		for (int num = 0; num < AFHIBPBDMIH.Count; num++)
		{
			AFHIBPBDMIH.get_Item(num).GHFBIPNAGJM(NECKPKCEBJM: true);
		}
		if (IHCHOJFOAAJ != 0)
		{
			AFHIBPBDMIH.get_Item((int)(IHCHOJFOAAJ - 1)).GHFBIPNAGJM(NECKPKCEBJM: false);
		}
	}

	public void PPCLPDHBEPJ(Action<uint> HNKHJMHBHPB)
	{
		GLNKIDPBGHO = HNKHJMHBHPB;
	}

	private void CGJHOEBEGNI(uint IHCHOJFOAAJ)
	{
		EHEJJLLGLCE(IHCHOJFOAAJ);
	}
}
