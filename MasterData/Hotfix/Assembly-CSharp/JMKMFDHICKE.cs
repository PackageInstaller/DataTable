using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMKMFDHICKE
{
	[CompilerGenerated]
	private sealed class DPFGPIAKOMJ
	{
		public JMKMFDHICKE _003C_003E4__this;

		public Action<JPBNMLAOJGJ.JIGIJNGKFIJ> clickCallback;

		public JPBNMLAOJGJ.JIGIJNGKFIJ type;

		public DPFGPIAKOMJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IONALCKIEOG(GameObject o)
		{
			_003C_003E4__this.CPKMPFHDBDO();
			_003C_003E4__this.OCJHPGDFPFE(GFDABLKFBKG: true);
			clickCallback?.Invoke(type);
		}
	}

	[CompilerGenerated]
	private sealed class KMOBDOCBKNN
	{
		public JMKMFDHICKE _003C_003E4__this;

		public Action<uint> callback;

		public HJIDLMLOJGF esPackageItemSlotType;

		public KMOBDOCBKNN()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void GNNBBINAMOM(GameObject o)
		{
			_003C_003E4__this.OCJHPGDFPFE(GFDABLKFBKG: true);
			callback?.Invoke((uint)esPackageItemSlotType);
		}
	}

	private string HHCCPINIOMA = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Weapon.png";

	private string DEMICHEKIEB = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Weapon_BackStage.png";

	private string EOEEGAJIFJP = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_TabEquipment.png";

	private string HOHEIBLEKPC = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_TabPag.png";

	private string HJPKPEDKABM = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Repository.png";

	private string EBBNEJOJKLK = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Stash.png";

	private string JGJICBOANAK = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_QuickSlot.png";

	private JOHBJLDBAFE EEAOMFOBOPO;

	private HJIDLMLOJGF LLHOJABNPAH;

	private RectTransform PELLKEJMBKO;

	private ScrollRect OHHLNEPBBLL;

	public int PLOJGEPEHHL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Image BGGGAFKCENO;

	private Animator PJIGLJLDBIJ;

	private RectTransform OGDCODHAKIF;

	private Text ALECGJNLLNK;

	private Button HLKMGIMCGGN;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BGGGAFKCENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_icon");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
		OGDCODHAKIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RepairNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
	}

	public void PKBKGFGNFBL(JPBNMLAOJGJ.JIGIJNGKFIJ PAPJDGEPNMB, RectTransform PELLKEJMBKO, ScrollRect OHHLNEPBBLL, Action<JPBNMLAOJGJ.JIGIJNGKFIJ> OBCBPFPFOEO)
	{
		DPFGPIAKOMJ CS_0024_003C_003E8__locals8 = new DPFGPIAKOMJ();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.clickCallback = OBCBPFPFOEO;
		CS_0024_003C_003E8__locals8.type = PAPJDGEPNMB;
		switch (CS_0024_003C_003E8__locals8.type)
		{
		case JPBNMLAOJGJ.JIGIJNGKFIJ.Gun:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HHCCPINIOMA));
			break;
		case JPBNMLAOJGJ.JIGIJNGKFIJ.Equip:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(EOEEGAJIFJP));
			break;
		case JPBNMLAOJGJ.JIGIJNGKFIJ.Bag:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HOHEIBLEKPC));
			break;
		case JPBNMLAOJGJ.JIGIJNGKFIJ.Storage:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HJPKPEDKABM));
			break;
		case JPBNMLAOJGJ.JIGIJNGKFIJ.OtherWeapon:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(DEMICHEKIEB));
			break;
		}
		this.PELLKEJMBKO = PELLKEJMBKO;
		this.OHHLNEPBBLL = OHHLNEPBBLL;
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.CPKMPFHDBDO();
			CS_0024_003C_003E8__locals8._003C_003E4__this.OCJHPGDFPFE(GFDABLKFBKG: true);
			CS_0024_003C_003E8__locals8.clickCallback?.Invoke(CS_0024_003C_003E8__locals8.type);
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LKOLLIOIEBI()
	{
		KDICHLANMMG mCNIPAJHLGL = OMNKJEGBDFA.MCNIPAJHLGL;
		if (mCNIPAJHLGL == null)
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.None);
			return;
		}
		if (mCNIPAJHLGL.KMGKMBGJOCK == HJIDLMLOJGF.Fast && LLHOJABNPAH != HJIDLMLOJGF.Fast)
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.None);
			return;
		}
		if (LLHOJABNPAH == HJIDLMLOJGF.Bag || LLHOJABNPAH == HJIDLMLOJGF.Safe)
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.None);
			return;
		}
		bool flag = false;
		if (LLHOJABNPAH == HJIDLMLOJGF.Weapon)
		{
			HJIDLMLOJGF hJIDLMLOJGF = mCNIPAJHLGL.FEGHKMHMHPE.DGCLFFFHGPI().PAPJDGEPNMB switch
			{
				306 => HJIDLMLOJGF.WeaponMod, 
				318 => HJIDLMLOJGF.ExclusiveWeapon, 
				307 => HJIDLMLOJGF.WeaponBullet, 
				_ => HJIDLMLOJGF.None, 
			};
			if (hJIDLMLOJGF != HJIDLMLOJGF.None)
			{
				foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH())
				{
					if (OMNKJEGBDFA.PLDFIPDGECC(mCNIPAJHLGL.FEGHKMHMHPE, hJIDLMLOJGF, item))
					{
						flag = true;
						break;
					}
				}
			}
		}
		else
		{
			flag = OMNKJEGBDFA.PLDFIPDGECC(mCNIPAJHLGL.FEGHKMHMHPE, LLHOJABNPAH);
		}
		EEAOMFOBOPO.LPPAJJGAGKC(flag ? JOHBJLDBAFE.INNEMLMMAOL.CanIn : JOHBJLDBAFE.INNEMLMMAOL.None);
	}

	public void MHEEICBDOEE()
	{
	}

	public void BFIMKEGFBBE(int CDNEHIJFFOK)
	{
		PLOJGEPEHHL = CDNEHIJFFOK;
		OGDCODHAKIF.EJIOKCJNFOL(CDNEHIJFFOK != 0);
		ALECGJNLLNK.text = CDNEHIJFFOK.ToString();
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		HBIKALEDCHO.interactable = !GFDABLKFBKG;
	}

	public void CPKMPFHDBDO()
	{
		if (!(OHHLNEPBBLL == null) && !(PELLKEJMBKO == null))
		{
			RectTransform content = OHHLNEPBBLL.content;
			RectTransform rectTransform = ((OHHLNEPBBLL.viewport != null) ? OHHLNEPBBLL.viewport : OHHLNEPBBLL.GetComponent<RectTransform>());
			float num = content.rect.height - rectTransform.rect.height;
			if (!(num <= 0f))
			{
				float num2 = content.InverseTransformPoint(PELLKEJMBKO.position).y + (1f - PELLKEJMBKO.pivot.y) * PELLKEJMBKO.rect.height;
				float num3 = content.rect.yMax - num2;
				float value = 1f - num3 / num;
				OHHLNEPBBLL.onValueChanged.RemoveAllListeners();
				OHHLNEPBBLL.verticalNormalizedPosition = Mathf.Clamp01(value);
			}
		}
	}

	public JMKMFDHICKE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EEAOMFOBOPO = new JOHBJLDBAFE(HLKMGIMCGGN.transform);
	}

	public void AGBIEHDPONB(HJIDLMLOJGF AOPPPKPGCDB, Action<uint> JJKNCOLEFOO)
	{
		KMOBDOCBKNN CS_0024_003C_003E8__locals8 = new KMOBDOCBKNN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals8.esPackageItemSlotType = AOPPPKPGCDB;
		LLHOJABNPAH = CS_0024_003C_003E8__locals8.esPackageItemSlotType;
		switch (CS_0024_003C_003E8__locals8.esPackageItemSlotType)
		{
		case HJIDLMLOJGF.Equip:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(EOEEGAJIFJP));
			break;
		case HJIDLMLOJGF.Weapon:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HHCCPINIOMA));
			break;
		case HJIDLMLOJGF.Safe:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(EBBNEJOJKLK));
			break;
		case HJIDLMLOJGF.Fast:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(JGJICBOANAK));
			break;
		case HJIDLMLOJGF.Bag:
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HOHEIBLEKPC));
			break;
		}
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.OCJHPGDFPFE(GFDABLKFBKG: true);
			CS_0024_003C_003E8__locals8.callback?.Invoke((uint)CS_0024_003C_003E8__locals8.esPackageItemSlotType);
		};
	}
}
