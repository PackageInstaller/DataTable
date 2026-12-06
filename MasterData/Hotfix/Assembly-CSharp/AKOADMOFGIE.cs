using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKOADMOFGIE
{
	[CompilerGenerated]
	private uint IJNJAPFOOBA__BackingField;

	private Action<uint> LKABPMLEGBO;

	private static readonly int OBIJECNIPDF = Animator.StringToHash("UnLock");

	private bool NANAHOJDIBF = true;

	private string EOEEGAJIFJP = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_TabEquipment.png";

	private string HHCCPINIOMA = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Weapon.png";

	private string EBBNEJOJKLK = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Stash.png";

	private string JGJICBOANAK = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_QuickSlot.png";

	private string HOHEIBLEKPC = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_TabPag.png";

	private string GLMBGMFFFLA = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Consumables.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Image BGGGAFKCENO;

	private Animator PJIGLJLDBIJ;

	public uint HNDJFLMBJMI
	{
		[CompilerGenerated]
		get
		{
			return IJNJAPFOOBA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJNJAPFOOBA__BackingField = value;
		}
	}

	public void LFCAADDDMCI(bool GAELCNFLJGA)
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool HJAADDBHFJK)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(HJAADDBHFJK);
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject NAPOICNDPCB)
	{
		LKABPMLEGBO?.Invoke(HNDJFLMBJMI);
	}

	public void GJAAJCJAKJJ(bool FGHPJNKLJLD)
	{
		PJIGLJLDBIJ.SetBool(OBIJECNIPDF, FGHPJNKLJLD);
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		HBIKALEDCHO.interactable = !GFDABLKFBKG;
	}

	public void EHHDIGMOFAA(uint IHCHOJFOAAJ, string PNGCMDKCJHK)
	{
		HNDJFLMBJMI = IHCHOJFOAAJ;
		BGGGAFKCENO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Icon/Repository", PNGCMDKCJHK);
	}

	public void AGBIEHDPONB(AEMMAGNNCEO JGIKCFBDMLA, Action<uint> JJKNCOLEFOO)
	{
		switch (JGIKCFBDMLA)
		{
		case AEMMAGNNCEO.Equipment:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(EOEEGAJIFJP));
			break;
		case AEMMAGNNCEO.Weapon:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HHCCPINIOMA));
			break;
		case AEMMAGNNCEO.SafeBox:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(EBBNEJOJKLK));
			break;
		case AEMMAGNNCEO.QuickBar:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(JGJICBOANAK));
			break;
		case AEMMAGNNCEO.MainBag:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HOHEIBLEKPC));
			break;
		case AEMMAGNNCEO.TempBag:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(GLMBGMFFFLA));
			break;
		}
		HNDJFLMBJMI = (uint)JGIKCFBDMLA;
		LKABPMLEGBO = JJKNCOLEFOO;
	}

	public AKOADMOFGIE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject NAPOICNDPCB) =>
		{
			LKABPMLEGBO?.Invoke(HNDJFLMBJMI);
		};
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = null;
	}

	public void MPJLIKCKPBC(Action<uint> JJKNCOLEFOO)
	{
		LKABPMLEGBO = JJKNCOLEFOO;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BGGGAFKCENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_icon");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
	}
}
