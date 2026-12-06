using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNEPABFHOJE
{
	public enum EHEAFCDBKIP
	{
		None,
		Title,
		Rate,
		UpRate,
		ComItem
	}

	public struct NJINKBHGNFB(int LLHOLOLDGHL, float AIJFCOCOIDE)
	{
		public int IILPPJKCLIO = LLHOLOLDGHL;

		public float GFDOANFMECB = AIJFCOCOIDE;

		public List<uint> OLDCFFCHHMK = new List<uint>();
	}

	public struct GMHMNBCLCDJ(Dictionary<int, List<uint>> FJCKKPPFOEF)
	{
		public Dictionary<int, List<uint>> OLDCFFCHHMK = FJCKKPPFOEF;
	}

	[CompilerGenerated]
	private sealed class DJPDMPIMNCN
	{
		public PCODPEIDJAH gunData;

		public FNEPABFHOJE _003C_003E4__this;

		public EJNIMGOPKGL weaponData;

		internal void OLIJCGFLJFH(GameObject o)
		{
			List<int> aAKOKEIHKDG = new List<int>
			{
				(int)gunData.IHCHOJFOAAJ,
				4,
				(int)_003C_003E4__this.BNGBDKFKIFH
			};
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
		}

		public DJPDMPIMNCN()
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

		internal void GGABPIPMKHJ(GameObject o)
		{
			KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
			{
				EICKOKPLAJM = weaponData.IHCHOJFOAAJ,
				EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
			});
		}
	}

	[CompilerGenerated]
	private sealed class DJCOKHMBPGA
	{
		public PCODPEIDJAH gunData;

		public FNEPABFHOJE _003C_003E4__this;

		public EJNIMGOPKGL weaponData;

		internal void DOBPOJOIHIP(GameObject o)
		{
			List<int> aAKOKEIHKDG = new List<int>
			{
				(int)gunData.IHCHOJFOAAJ,
				4,
				(int)_003C_003E4__this.BNGBDKFKIFH
			};
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
		}

		public DJCOKHMBPGA()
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

		internal void OFOOHFEKAKN(GameObject o)
		{
			KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
			{
				EICKOKPLAJM = weaponData.IHCHOJFOAAJ,
				EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
			});
		}
	}

	private uint BNGBDKFKIFH;

	private Dictionary<int, string> EHHJDMDNKEL = new Dictionary<int, string>
	{
		{ 3, "Icon_GashaponDialog_Purple" },
		{ 4, "Icon_GashaponDialog_Purple" },
		{ 5, "Icon_GashaponDialog_Golden" }
	};

	private Dictionary<int, int> IMDFONFBIIK = new Dictionary<int, int>
	{
		{ 3, 107035 },
		{ 4, 107036 },
		{ 5, 107037 }
	};

	private Dictionary<int, int> DEICNGMMDDI = new Dictionary<int, int>
	{
		{ 3, 107040 },
		{ 4, 107039 },
		{ 5, 107038 }
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Image HLNFILENOFI;

	private Image HOEDFKOPHJH;

	private RectTransform ECJJMIACKLD;

	private RectTransform OCEALFGBKCK;

	private RectTransform IIFEABDNMHO;

	private Text OAAFOMFNPON;

	private Text MCPJIDBPMLF;

	private RectTransform IIPIBFGDGOO;

	private RectTransform ENBPDDAMIKN;

	private RectTransform DAGCNADAPKA;

	private Text HHPKODDDDIA;

	private Text GANLJBFNFEE;

	private RectTransform MCAECGEEIFG;

	private RectTransform LAAGFNKOABN;

	private Image PEOFPKNJKEE;

	private Text KFPGMNEEBFF;

	private Text LJKFAHEHHFC;

	private ScrollListChild AEOCGCHAGFK;

	private void CCECHKJOOPO(Transform OFMMBJAKPIN, PCODPEIDJAH KHPNDKKKENF = null, EJNIMGOPKGL JPEAMCBKFNF = null)
	{
		DJPDMPIMNCN CS_0024_003C_003E8__locals24 = new DJPDMPIMNCN();
		CS_0024_003C_003E8__locals24.gunData = KHPNDKKKENF;
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.weaponData = JPEAMCBKFNF;
		if (CS_0024_003C_003E8__locals24.gunData == null && CS_0024_003C_003E8__locals24.weaponData == null)
		{
			LoggerHelper.Error("[UIGachaInfoItem.SetNormalItem] gunData与weaponData均为空, trans: " + OFMMBJAKPIN.name);
			return;
		}
		Text component = OFMMBJAKPIN.Find("Text_Name").GetComponent<Text>();
		Image component2 = OFMMBJAKPIN.Find("GrpQulityBg/Img_Quality").GetComponent<Image>();
		Image component3 = OFMMBJAKPIN.Find("GrpQulityBg/Img_QualityBg").GetComponent<Image>();
		GFButton component4 = OFMMBJAKPIN.GetComponent<GFButton>();
		component.text = ((CS_0024_003C_003E8__locals24.weaponData == null) ? CS_0024_003C_003E8__locals24.gunData.LOFOELMBDBM.EFBNCCHMFCE : CS_0024_003C_003E8__locals24.weaponData.LOFOELMBDBM.EFBNCCHMFCE);
		component2.color = HOMJKCMHFCE.BNKHNBLJLLJ((CS_0024_003C_003E8__locals24.weaponData == null) ? CS_0024_003C_003E8__locals24.gunData.LLHOLOLDGHL : CS_0024_003C_003E8__locals24.weaponData.LLHOLOLDGHL);
		component2.color = new Color(component2.color.r, component2.color.g, component2.color.b, 78f / 255f);
		component3.color = HOMJKCMHFCE.BNKHNBLJLLJ((CS_0024_003C_003E8__locals24.weaponData == null) ? CS_0024_003C_003E8__locals24.gunData.LLHOLOLDGHL : CS_0024_003C_003E8__locals24.weaponData.LLHOLOLDGHL);
		OFMMBJAKPIN.Find("Trans_GrpChr").gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals24.weaponData == null);
		OFMMBJAKPIN.Find("Trans_GrpWeapon").gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals24.gunData == null);
		if (CS_0024_003C_003E8__locals24.weaponData == null)
		{
			Image component5 = OFMMBJAKPIN.Find("Trans_GrpChr/Img_Chr").GetComponent<Image>();
			Image component6 = OFMMBJAKPIN.Find("Trans_GrpChr/GrpIconList/Img_Duty").GetComponent<Image>();
			component5.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Bust_" + CS_0024_003C_003E8__locals24.gunData.CLPIBAHMDDP);
			NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals24.gunData.NLICOIEBJDC);
			component6.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById.HJANMMINPGN);
			component6.KJKHOEOBEPE(JLDANEKNAAH: false);
			UIContainer component7 = OFMMBJAKPIN.Find("Trans_GrpChr/GrpIconList/GrpElement").GetComponent<UIContainer>();
			new PIIEKBFAJFM(component7.BAELAHFIHKD().transform).PKBKGFGNFBL(CS_0024_003C_003E8__locals24.gunData.FEEFMPNHIOM);
			component7.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(component4).onClick = (GameObject o) =>
			{
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)CS_0024_003C_003E8__locals24.gunData.IHCHOJFOAAJ,
					4,
					(int)CS_0024_003C_003E8__locals24._003C_003E4__this.BNGBDKFKIFH
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			};
		}
		else
		{
			OFMMBJAKPIN.Find("Trans_GrpWeapon/Img_Weapon").GetComponent<Image>().sprite = APCFNMEIDEM.LHBOAKNAHIG(CS_0024_003C_003E8__locals24.weaponData.NOAHFPNCGBI);
			MHCKECCEIAH.DCCGIKDBLPO(component4).onClick = (GameObject o) =>
			{
				KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
				{
					EICKOKPLAJM = CS_0024_003C_003E8__locals24.weaponData.IHCHOJFOAAJ,
					EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
				});
			};
		}
	}

	private void OKPAEMFGLNK(Transform OFMMBJAKPIN, PCODPEIDJAH KHPNDKKKENF = null, EJNIMGOPKGL JPEAMCBKFNF = null)
	{
		DJCOKHMBPGA CS_0024_003C_003E8__locals21 = new DJCOKHMBPGA();
		CS_0024_003C_003E8__locals21.gunData = KHPNDKKKENF;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.weaponData = JPEAMCBKFNF;
		if (CS_0024_003C_003E8__locals21.gunData == null && CS_0024_003C_003E8__locals21.weaponData == null)
		{
			LoggerHelper.Error("[UIGachaInfoItem.SetUpItem] gunData与weaponData均为空, trans: " + OFMMBJAKPIN.name);
			return;
		}
		Text component = OFMMBJAKPIN.Find("Text_Name").GetComponent<Text>();
		Image component2 = OFMMBJAKPIN.Find("GrpBg/Img_Bg").GetComponent<Image>();
		GFButton component3 = OFMMBJAKPIN.GetComponent<GFButton>();
		component.text = ((CS_0024_003C_003E8__locals21.gunData == null) ? CS_0024_003C_003E8__locals21.weaponData.LOFOELMBDBM.EFBNCCHMFCE : CS_0024_003C_003E8__locals21.gunData.LOFOELMBDBM.EFBNCCHMFCE);
		OFMMBJAKPIN.Find("Trans_GrpChr").gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals21.weaponData == null);
		OFMMBJAKPIN.Find("Trans_GrpWeapon").gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals21.gunData == null);
		component2.sprite = APCFNMEIDEM.AHPLGKIEBKA("GashaponPic", EHHJDMDNKEL.get_Item((CS_0024_003C_003E8__locals21.gunData == null) ? CS_0024_003C_003E8__locals21.weaponData.LLHOLOLDGHL : CS_0024_003C_003E8__locals21.gunData.LLHOLOLDGHL));
		if (CS_0024_003C_003E8__locals21.weaponData == null)
		{
			Image component4 = OFMMBJAKPIN.Find("Trans_GrpChr/Img_Chr").GetComponent<Image>();
			Image component5 = OFMMBJAKPIN.Find("Trans_GrpChr/GrpIconList/Img_Duty").GetComponent<Image>();
			component4.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Bust_" + CS_0024_003C_003E8__locals21.gunData.CLPIBAHMDDP);
			NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals21.gunData.NLICOIEBJDC);
			component5.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById.HJANMMINPGN);
			component5.KJKHOEOBEPE(JLDANEKNAAH: false);
			UIContainer component6 = OFMMBJAKPIN.Find("Trans_GrpChr/GrpIconList/GrpElement").GetComponent<UIContainer>();
			new PIIEKBFAJFM(component6.BAELAHFIHKD().transform).PKBKGFGNFBL(CS_0024_003C_003E8__locals21.gunData.FEEFMPNHIOM);
			component6.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(component3).onClick = (GameObject o) =>
			{
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)CS_0024_003C_003E8__locals21.gunData.IHCHOJFOAAJ,
					4,
					(int)CS_0024_003C_003E8__locals21._003C_003E4__this.BNGBDKFKIFH
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			};
		}
		else
		{
			OFMMBJAKPIN.Find("Trans_GrpWeapon/Img_Weapon").GetComponent<Image>().sprite = APCFNMEIDEM.LHBOAKNAHIG(CS_0024_003C_003E8__locals21.weaponData.NOAHFPNCGBI);
			MHCKECCEIAH.DCCGIKDBLPO(component3).onClick = (GameObject o) =>
			{
				KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
				{
					EICKOKPLAJM = CS_0024_003C_003E8__locals21.weaponData.IHCHOJFOAAJ,
					EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
				});
			};
		}
	}

	public void FICKOMEJPHO(uint BNGBDKFKIFH, NJINKBHGNFB DMLAAAJAFLL, bool IJBGCNHPFGD)
	{
		this.BNGBDKFKIFH = BNGBDKFKIFH;
		ECJJMIACKLD.gameObject.KLCJCELOAKB(DMLAAAJAFLL.IILPPJKCLIO == 5);
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(107059);
		HLNFILENOFI.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.IILPPJKCLIO);
		string text = string.Empty;
		if (IMDFONFBIIK.ContainsKey(DMLAAAJAFLL.IILPPJKCLIO) && DEICNGMMDDI.ContainsKey(DMLAAAJAFLL.IILPPJKCLIO))
		{
			text = (IJBGCNHPFGD ? HOMJKCMHFCE.OEFJKLGKDEC(IMDFONFBIIK.get_Item(DMLAAAJAFLL.IILPPJKCLIO)) : HOMJKCMHFCE.OEFJKLGKDEC(DEICNGMMDDI.get_Item(DMLAAAJAFLL.IILPPJKCLIO)));
		}
		ScrollListChild component = MCAECGEEIFG.GetComponent<ScrollListChild>();
		if (component != null)
		{
			foreach (uint item in DMLAAAJAFLL.OLDCFFCHHMK)
			{
				Transform oFMMBJAKPIN = component.GHHMGPGKEBD();
				PCODPEIDJAH kHPNDKKKENF = (IJBGCNHPFGD ? LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item) : null);
				EJNIMGOPKGL jPEAMCBKFNF = (IJBGCNHPFGD ? null : LKPKEOCIFAI.DGINJBPBGEM.GetDataById(item));
				OKPAEMFGLNK(oFMMBJAKPIN, kHPNDKKKENF, jPEAMCBKFNF);
			}
		}
		HHPKODDDDIA.text = text;
		GANLJBFNFEE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107041), text, $"{DMLAAAJAFLL.GFDOANFMECB * 100f}%");
	}

	public void HEPPAJDMKKD(uint BNGBDKFKIFH, int LLHOLOLDGHL, float AIJFCOCOIDE, GMHMNBCLCDJ OOFGNEJAKGA, GMHMNBCLCDJ KCILFCHCJLE)
	{
		this.BNGBDKFKIFH = BNGBDKFKIFH;
		HOEDFKOPHJH.color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
		MCPJIDBPMLF.text = $"{AIJFCOCOIDE * 100f}%";
		ENBPDDAMIKN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		DAGCNADAPKA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		List<int> list = new List<int>();
		if (OOFGNEJAKGA.OLDCFFCHHMK.ContainsKey(LLHOLOLDGHL) && OOFGNEJAKGA.OLDCFFCHHMK.get_Item(LLHOLOLDGHL).Count > 0)
		{
			ENBPDDAMIKN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			list.Add(IMDFONFBIIK.get_Item(LLHOLOLDGHL));
			ScrollListChild component = ENBPDDAMIKN.GetComponent<ScrollListChild>();
			if (component != null)
			{
				foreach (uint item in OOFGNEJAKGA.OLDCFFCHHMK.get_Item(LLHOLOLDGHL))
				{
					Transform oFMMBJAKPIN = component.GHHMGPGKEBD();
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item);
					CCECHKJOOPO(oFMMBJAKPIN, dataById);
				}
			}
		}
		if (KCILFCHCJLE.OLDCFFCHHMK.ContainsKey(LLHOLOLDGHL) && KCILFCHCJLE.OLDCFFCHHMK.get_Item(LLHOLOLDGHL).Count > 0)
		{
			DAGCNADAPKA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			list.Add(DEICNGMMDDI.get_Item(LLHOLOLDGHL));
			ScrollListChild component2 = DAGCNADAPKA.GetComponent<ScrollListChild>();
			if (component2 != null)
			{
				foreach (uint item2 in KCILFCHCJLE.OLDCFFCHHMK.get_Item(LLHOLOLDGHL))
				{
					Transform oFMMBJAKPIN2 = component2.GHHMGPGKEBD();
					EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(item2);
					CCECHKJOOPO(oFMMBJAKPIN2, null, dataById2);
				}
			}
		}
		IIPIBFGDGOO.gameObject.KLCJCELOAKB(list.Count == 2);
		if (list.Count == 0)
		{
			OAAFOMFNPON.text = string.Empty;
		}
		else if (list.Count == 1)
		{
			OAAFOMFNPON.text = HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(0));
		}
		else
		{
			OAAFOMFNPON.text = HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(0)) + "/" + HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(1));
		}
	}

	public FNEPABFHOJE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(EHEAFCDBKIP PAPJDGEPNMB)
	{
		ECJJMIACKLD.gameObject.KLCJCELOAKB(PAPJDGEPNMB != EHEAFCDBKIP.Rate && PAPJDGEPNMB != EHEAFCDBKIP.ComItem);
		OCEALFGBKCK.gameObject.KLCJCELOAKB(PAPJDGEPNMB == EHEAFCDBKIP.UpRate);
		IIFEABDNMHO.gameObject.KLCJCELOAKB(PAPJDGEPNMB == EHEAFCDBKIP.Rate);
		LAAGFNKOABN?.gameObject.KLCJCELOAKB(PAPJDGEPNMB == EHEAFCDBKIP.ComItem);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HLNFILENOFI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_UpLine");
		HOEDFKOPHJH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NormalLine");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		OCEALFGBKCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUp");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		OAAFOMFNPON = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalTitle");
		MCPJIDBPMLF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalRate");
		IIPIBFGDGOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalLine");
		ENBPDDAMIKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormalChr");
		DAGCNADAPKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormalWeapon");
		HHPKODDDDIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpTitle");
		GANLJBFNFEE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpRate");
		MCAECGEEIFG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UpContent");
		LAAGFNKOABN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComItem");
		PEOFPKNJKEE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemLine");
		KFPGMNEEBFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemDetail");
		LJKFAHEHHFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemUp");
		AEOCGCHAGFK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_ComItem");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GMLHPDCGHEJ(uint BNGBDKFKIFH, int LLHOLOLDGHL, float AIJFCOCOIDE, GMHMNBCLCDJ DDBFKOHOOGN)
	{
		this.BNGBDKFKIFH = BNGBDKFKIFH;
		HOEDFKOPHJH.color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
		int iPHIGCPAMGO = ((LLHOLOLDGHL == 4) ? 400150 : 400151);
		OAAFOMFNPON.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
		MCPJIDBPMLF.text = $"{AIJFCOCOIDE * 100f}%";
		ECJJMIACKLD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ScrollListChild component = DAGCNADAPKA.GetComponent<ScrollListChild>();
		if (!(component != null) || !DDBFKOHOOGN.OLDCFFCHHMK.TryGetValue(LLHOLOLDGHL, out var value))
		{
			return;
		}
		if (value.Count <= 0)
		{
			IIFEABDNMHO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			new MJHJCPICCOD(component.GHHMGPGKEBD()).OEFDOBHINHI(value.get_Item(i), 0, 0L);
		}
	}

	public void CFMBJHOJJGH(uint BNGBDKFKIFH, int LLHOLOLDGHL, float AIJFCOCOIDE, GMHMNBCLCDJ IBDIPCFLPFO)
	{
		this.BNGBDKFKIFH = BNGBDKFKIFH;
		HLNFILENOFI.color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
		HHPKODDDDIA.text = HOMJKCMHFCE.OEFJKLGKDEC(LLHOLOLDGHL switch
		{
			4 => 400150, 
			5 => 400149, 
			_ => 400151, 
		});
		GANLJBFNFEE.text = $"{AIJFCOCOIDE * 100f}%";
		ECJJMIACKLD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ScrollListChild component = MCAECGEEIFG.GetComponent<ScrollListChild>();
		if (!(component != null) || !IBDIPCFLPFO.OLDCFFCHHMK.TryGetValue(LLHOLOLDGHL, out var value))
		{
			return;
		}
		if (value.Count <= 0)
		{
			OCEALFGBKCK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			new GLJLEDJEOEH(component.GHHMGPGKEBD()).PKBKGFGNFBL(value.get_Item(i));
		}
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		MDPHBEDHNFI.text = FGEANDDHBBM;
	}

	public void HKPHCEPBCGL(uint BNGBDKFKIFH, int LLHOLOLDGHL, GMHMNBCLCDJ DNNGAAJKBJI, float AIJFCOCOIDE = 0f)
	{
		this.BNGBDKFKIFH = BNGBDKFKIFH;
		PEOFPKNJKEE.color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
		switch (LLHOLOLDGHL)
		{
		case 5:
			KFPGMNEEBFF.text = HOMJKCMHFCE.OEFJKLGKDEC(400149);
			LJKFAHEHHFC.text = HOMJKCMHFCE.OEFJKLGKDEC(400147);
			break;
		case 4:
			KFPGMNEEBFF.text = HOMJKCMHFCE.OEFJKLGKDEC(400150);
			LJKFAHEHHFC.text = HOMJKCMHFCE.OEFJKLGKDEC(400148);
			break;
		default:
			KFPGMNEEBFF.text = HOMJKCMHFCE.OEFJKLGKDEC(400151);
			LJKFAHEHHFC.text = string.Empty;
			break;
		}
		if (AIJFCOCOIDE > 0f)
		{
			MCPJIDBPMLF.text = $"{AIJFCOCOIDE * 100f}%";
		}
		if (!DNNGAAJKBJI.OLDCFFCHHMK.ContainsKey(LLHOLOLDGHL) || DNNGAAJKBJI.OLDCFFCHHMK.get_Item(LLHOLOLDGHL).Count <= 0 || !(AEOCGCHAGFK != null))
		{
			return;
		}
		foreach (uint item in DNNGAAJKBJI.OLDCFFCHHMK.get_Item(LLHOLOLDGHL))
		{
			new MJHJCPICCOD(AEOCGCHAGFK.GHHMGPGKEBD()).OEFDOBHINHI(item, 0, 0L);
		}
	}
}
