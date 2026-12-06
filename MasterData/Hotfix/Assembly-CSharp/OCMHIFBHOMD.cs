using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCMHIFBHOMD : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public abstract class KLMGMGCDOBD : FCIOAMHJMGM
	{
		protected class EEDKJKJANDA
		{
			private LuaBindingNew EBPOFLJGDIC;

			private Text DCLHIBHKHKB;

			private ScrollListChild DKNPBPGEHMI;

			private UIRichText JLANDIPLNBF;

			private RectTransform GACOOLLAOBD;

			private Image HLDKGJKDIFA;

			private RectTransform GNFEANCLJDP;

			private Image IHDMMECFANH;

			private ScrollListChild DOPHBDFCNDE;

			private GameObject OCJJGAOBAFC;

			public EEDKJKJANDA(GameObject IIHMKDNGOAA)
			{
				OCJJGAOBAFC = IIHMKDNGOAA;
				EBPOFLJGDIC = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
				JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Info");
				JLANDIPLNBF.EDGMLECEGOB(null, LMIFAPIKJAL: true, OENKFHGLEEJ);
				GACOOLLAOBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBuff");
				HLDKGJKDIFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mIconBuff");
				GNFEANCLJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpSkin");
				IHDMMECFANH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgSkinIcon");
				DOPHBDFCNDE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrpTab");
			}

			public void MHCBHMHCEJC(string LOFOELMBDBM)
			{
				DCLHIBHKHKB.text = LOFOELMBDBM;
			}

			public void OMNCNFGADNN(string OBGCHNBPGJP)
			{
				DOPHBDFCNDE.GHHMGPGKEBD(DOPHBDFCNDE.transform.parent).GetComponentInChildren<LuaBindingNew>(includeInactive: true).GMBACJEEACH<Text>("mText_Type")
					.IADCEMBKBHK(OBGCHNBPGJP);
			}

			public void NEKNJFDNGGJ(Sprite LAPPKLMMMEN)
			{
				GACOOLLAOBD.KJKHOEOBEPE(JLDANEKNAAH: true);
				HLDKGJKDIFA.sprite = LAPPKLMMMEN;
			}

			public void PPFAMNKOMPJ(string LOFOELMBDBM)
			{
				JLANDIPLNBF.text = LOFOELMBDBM;
			}

			public void LHHNILKKAHB(Sprite LAPPKLMMMEN)
			{
				GNFEANCLJDP.KJKHOEOBEPE(JLDANEKNAAH: true);
				IHDMMECFANH.sprite = LAPPKLMMMEN;
			}

			public void GCOIBHGFMOC(bool HBBIHLOGEDB = true)
			{
				if (HBBIHLOGEDB && OCJJGAOBAFC != null)
				{
					UnityEngine.Object.Destroy(OCJJGAOBAFC);
				}
			}
		}

		protected class EKMMCIBFDJH
		{
			private LuaBindingNew EBPOFLJGDIC;

			private Text DCLHIBHKHKB;

			private UIRichText JLANDIPLNBF;

			private Image IKEKJIFJGJN;

			private Transform OCJJGAOBAFC;

			private Transform DOPHBDFCNDE;

			public void NEKNJFDNGGJ(string LOFOELMBDBM, string GLGNFCLLIKL)
			{
				DCLHIBHKHKB.text = LOFOELMBDBM;
				JLANDIPLNBF.text = GLGNFCLLIKL;
			}

			public void GCOIBHGFMOC(bool HBBIHLOGEDB = true)
			{
				if (HBBIHLOGEDB && DOPHBDFCNDE != null)
				{
					UnityEngine.Object.Destroy(DOPHBDFCNDE.gameObject);
				}
			}

			public EKMMCIBFDJH(Transform IIHMKDNGOAA)
			{
				OCJJGAOBAFC = IIHMKDNGOAA;
				EBPOFLJGDIC = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
				IKEKJIFJGJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
				JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Des");
				DOPHBDFCNDE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab").AGKMMNILDEP();
				DOPHBDFCNDE.GetComponentInChildren<LuaBindingNew>(includeInactive: true).GMBACJEEACH<Text>("mText_Type").IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(570184));
			}

			public void JILLEHMKDPL(uint GLMHFKJLMDP)
			{
				MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(GLMHFKJLMDP);
				if (dataById != null)
				{
					IKEKJIFJGJN.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.AFMGAJCPLGL);
				}
			}

			public void HFPLGJACEHA(uint GLMHFKJLMDP)
			{
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
				IKEKJIFJGJN.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
			}
		}

		public class FALLFJFFEGI
		{
			private Text NEPMFJFBPAG;

			private UIRichText MIMGHGNCBCP;

			private GameObject FGIAILLPFEB;

			private Transform ONPHCGNHFJG;

			private Transform KBGJAPICAHB;

			public void GCOIBHGFMOC()
			{
				UnityEngine.Object.Destroy(FGIAILLPFEB);
			}

			public FALLFJFFEGI(Transform OIAPNLFMIFI, Transform IIHMKDNGOAA, string GLGNFCLLIKL, string JJDBINEHHEK, bool HDLCPDJDIEG)
			{
				FGIAILLPFEB = UnityEngine.Object.Instantiate(OIAPNLFMIFI.gameObject, IIHMKDNGOAA, worldPositionStays: false);
				LuaBindingNew component = FGIAILLPFEB.GetComponent<LuaBindingNew>();
				NEPMFJFBPAG = component.GMBACJEEACH<Text>("mText_Num");
				MIMGHGNCBCP = component.GMBACJEEACH<UIRichText>("mText_Desc");
				MIMGHGNCBCP.EDGMLECEGOB(null, LMIFAPIKJAL: true, OENKFHGLEEJ);
				ONPHCGNHFJG = component.GMBACJEEACH<Transform>("mTransMythic");
				KBGJAPICAHB = component.GMBACJEEACH<Transform>("mTransMyUnite");
				KBGJAPICAHB.KJKHOEOBEPE(HDLCPDJDIEG);
				ONPHCGNHFJG.KJKHOEOBEPE(!HDLCPDJDIEG);
				MIMGHGNCBCP.text = GLGNFCLLIKL;
				NEPMFJFBPAG.text = JJDBINEHHEK;
			}
		}

		protected List<EEDKJKJANDA> HBBIDGJOIBI;

		public KLMGMGCDOBD(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Invalid field token*/;
		}

		protected string OGENCOPOFLA(AMOLJFDNBBA GNHNOJGJINP)
		{
			List<string> list = new List<string>();
			string[] array = GNHNOJGJINP.EKLCJLPPFLD.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (array2 != null && array2.Length > 1)
				{
					int.TryParse(array2[1], out var result);
					AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(result);
					if (dataById != null)
					{
						list.Add(dataById.MOLMKCBPIAH.EFBNCCHMFCE);
					}
				}
			}
			string format = GNHNOJGJINP.CBKAMNBKFLA.EFBNCCHMFCE;
			object[] args = list.ToArray();
			return string.Format(format, args);
		}

		protected override void IBFLLHDMMKE()
		{
			if (HBBIDGJOIBI != null)
			{
				foreach (EEDKJKJANDA item in HBBIDGJOIBI)
				{
					item.GCOIBHGFMOC();
				}
				HBBIDGJOIBI.Clear();
				HBBIDGJOIBI = null;
			}
			base.IBFLLHDMMKE();
		}

		protected override UniTask HAPIHHEIADM()
		{
			if (HBBIDGJOIBI != null)
			{
				foreach (EEDKJKJANDA item in HBBIDGJOIBI)
				{
					item.GCOIBHGFMOC();
				}
				HBBIDGJOIBI.Clear();
				HBBIDGJOIBI = null;
			}
			return base.HAPIHHEIADM();
		}
	}

	public class PBCMOGAGKBG : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private Text LDIMAGLOLCN;

		private Text MHFAOAFEOME;

		private Text CKOCMAINNKG;

		private Text CDAMCDOPICB;

		private Button GDAFPBPJKPG;

		private Button MDOKDHOMPNJ;

		private Button EDDJELCJGJE;

		private RectTransform INDJIGPILHB;

		private Text JILPFDGCBGL;

		private Text ELDEEEAMMAJ;

		private Button KHGOOEDKBGE;

		private RectTransform CGIEGMJIJHI;

		private RectTransform NMPPLJGHMCO;

		private ScrollListChild AHCMJNGKCBD;

		private RectTransform GJGPINHEJCE;

		private RectTransform KIFIBKCAKDC;

		private RectTransform MHEMBFKODCG;

		private RectTransform IGAOBBPNPFF;

		private RectTransform BMDGCFKDBGK;

		private new GameObject OCJJGAOBAFC;

		private Transform KBCACOLBNJK;

		private Transform OJMHDMBKGFL;

		private Transform ODOMPIKFCKK;

		private Text EDMEAFDNLGA;

		private Text KIHHNLJACJB;

		private bool AKPFCNPJKGC;

		public void FMKPEDLJPHJ()
		{
			AGNHMGJAANF();
		}

		private new void GCOIBHGFMOC()
		{
			if (KBCACOLBNJK != null)
			{
				UnityEngine.Object.Destroy(KBCACOLBNJK.gameObject);
			}
		}

		private void IJHMJGHIKFP()
		{
			uint num = Singleton<ELCLECKEIGP>.Instance.HHMJCBCMMBI;
			uint num2 = Singleton<ELCLECKEIGP>.Instance.ICLOMKJALBP;
			AKPFCNPJKGC = Singleton<ELCLECKEIGP>.Instance.JDBFFIOCHAC;
			List<CKIOEKAGNNF> list = Singleton<ELCLECKEIGP>.Instance.JPHDBEEABIE();
			if (AKPFCNPJKGC)
			{
				GJGPINHEJCE.parent.IDHJKFFKNME(JLDANEKNAAH: false);
				JOEGBPJOBJE(list);
				CGIEGMJIJHI.KJKHOEOBEPE(list.Count == 0);
				CKOCMAINNKG.transform.parent.KJKHOEOBEPE(list.Count > 0);
				JILPFDGCBGL.KJKHOEOBEPE(list.Count == 0);
				MHEMBFKODCG.KJKHOEOBEPE(list.Count > 0);
				KIHHNLJACJB.KJKHOEOBEPE(list.Count > 0);
				OJMHDMBKGFL.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.KPDDEOFPLFA);
				return;
			}
			FGJFHJBAGHM dataById = LKPKEOCIFAI.MHFBFDBOKCF.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				uint.TryParse(dataById.MOELFJNGPDD, out var result);
				BBKEEPOHAKK(GJGPINHEJCE, JPKBLHJDOAI.MEKONCAOKFG(dataById.NMINKOKIIGE), result);
			}
			if (num2 != 0)
			{
				KBCACOLBNJK = UnityEngine.Object.Instantiate(GJGPINHEJCE, GJGPINHEJCE.parent);
				int num3 = (int)NJLJGIPKOMP.EFLDOLLGCDG();
				int num4 = ((num3 == 0) ? 7 : num3);
				AINEJLDIPDC dataById2 = LKPKEOCIFAI.GIMIEPCGHED.GetDataById(num4);
				string eBNPONDAACC = dataById2.GEKCIAINONG.EFBNCCHMFCE;
				if (dataById2.JFBIHLDPBLD == num2)
				{
					eBNPONDAACC = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800779), dataById2.GEKCIAINONG.EFBNCCHMFCE);
				}
				BBKEEPOHAKK(KBCACOLBNJK, eBNPONDAACC, num2);
			}
			CGIEGMJIJHI.KJKHOEOBEPE(num == 0);
			CKOCMAINNKG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			JILPFDGCBGL.KJKHOEOBEPE(num == 0);
			MHEMBFKODCG.KJKHOEOBEPE(num != 0);
			KIHHNLJACJB.KJKHOEOBEPE(JLDANEKNAAH: false);
			OJMHDMBKGFL.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.KPDDEOFPLFA);
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		private void JOEGBPJOBJE(List<CKIOEKAGNNF> EBEGAPOPMKO)
		{
			for (int i = 0; i < EBEGAPOPMKO.Count; i++)
			{
				Transform obj = ((GJGPINHEJCE.parent.childCount - 1 < i + 1) ? UnityEngine.Object.Instantiate(GJGPINHEJCE, GJGPINHEJCE.parent) : GJGPINHEJCE.parent.GetChild(i));
				obj.SetSiblingIndex(i);
				LuaBindingNew component = obj.GetComponent<LuaBindingNew>();
				obj.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (component == null)
				{
					continue;
				}
				Text text = component.GMBACJEEACH<Text>("mText_NameCook");
				Text text2 = component.GMBACJEEACH<Text>("mText_TextInfo");
				text2.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint dHEJJEENMJE = EBEGAPOPMKO.get_Item(i).DHEJJEENMJE;
				BDPBNDNFJPO bDPBNDNFJPO = Singleton<ELCLECKEIGP>.Instance.EAHHNGOFJMB(dHEJJEENMJE);
				if (bDPBNDNFJPO == null)
				{
					continue;
				}
				text2.text = HOMJKCMHFCE.OEFJKLGKDEC(803257) + ":" + BDPBNDNFJPO.PNFPMEIBKDM(bDPBNDNFJPO.BJHIGAPDGBP, EBEGAPOPMKO.get_Item(i).CBLHHMLLKCE);
				KIHHNLJACJB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803233), EBEGAPOPMKO.Count, 3);
				string text3 = "";
				if (EBEGAPOPMKO.get_Item(i).AFGFCCFFEFI != 0)
				{
					ODAEGNGHOJG dataById = LKPKEOCIFAI.PHPCAAFLICK.GetDataById(EBEGAPOPMKO.get_Item(i).AFGFCCFFEFI);
					if (dataById != null)
					{
						string s = dataById.MOELFJNGPDD;
						text3 = dataById.DOBECFGDNCH.EFBNCCHMFCE;
						if (uint.TryParse(s, out var result))
						{
							AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(result, ignoreEmpty: true);
							if (dataById2 != null)
							{
								string fCMKJABEDAA = text2.text + "\n" + HOMJKCMHFCE.OEFJKLGKDEC(803258) + ":" + dataById2.JNKJGPLPKNN.EFBNCCHMFCE;
								text2.IADCEMBKBHK(fCMKJABEDAA);
							}
						}
					}
				}
				text.text = text3 + bDPBNDNFJPO.MOLMKCBPIAH;
			}
		}

		private unsafe void BOJNLONIDGG()
		{
			//IL_0002: Invalid comparison between Unknown and F8
			if ((double)/*Error near IL_0004: Stack underflow*/ <= *(double*)5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0xAD*/;
		}

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
			MHFAOAFEOME = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FoodName");
			CKOCMAINNKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FoodDes");
			CDAMCDOPICB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CafeName");
			GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
			MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
			EDDJELCJGJE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto_Cafe");
			INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
			JILPFDGCBGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FoodNameEmpty");
			ELDEEEAMMAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CafeNameEmpty");
			KHGOOEDKBGE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto_Cook");
			CGIEGMJIJHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CookEmpty");
			NMPPLJGHMCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CafeEmpty");
			AHCMJNGKCBD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChildList_CafeAttr");
			GJGPINHEJCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CookGrpInfo");
			KIFIBKCAKDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CafeName");
			MHEMBFKODCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FoodName");
			IGAOBBPNPFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CookEffect");
			BMDGCFKDBGK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CafeEffect");
			EDMEAFDNLGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CafeDes");
			KIHHNLJACJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DishBuffNum");
			OJMHDMBKGFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint0");
			ODOMPIKFCKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint");
			EDDJELCJGJE.KJKHOEOBEPE(JLDANEKNAAH: false);
			KHGOOEDKBGE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void BBKEEPOHAKK(Transform IIFNEBFEMAN, string EBNPONDAACC, uint JDIOPLGDMBD)
		{
			LuaBindingNew component = IIFNEBFEMAN.GetComponent<LuaBindingNew>();
			IIFNEBFEMAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			Text text = component.GMBACJEEACH<Text>("mText_NameCook");
			Text text2 = component.GMBACJEEACH<Text>("mText_TextInfo");
			text2.transform.parent.IDHJKFFKNME(JLDANEKNAAH: true);
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
			if (dataById != null)
			{
				text2.text = dataById.JNKJGPLPKNN.EFBNCCHMFCE;
				text2.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			text.text = EBNPONDAACC;
		}

		private void AGNHMGJAANF()
		{
			EDDJELCJGJE.ABKMCKCGHPF(BOJNLONIDGG);
			KHGOOEDKBGE.ABKMCKCGHPF(BOJNLONIDGG);
			EDDJELCJGJE.KJKHOEOBEPE(JLDANEKNAAH: true);
			KHGOOEDKBGE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public override void OOBMAFNFHCM()
		{
			BFAAELECHPG();
			IJHMJGHIKFP();
			IGAOBBPNPFF.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal));
			BMDGCFKDBGK.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink));
		}

		public PBCMOGAGKBG(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			OCJJGAOBAFC = IIHMKDNGOAA.gameObject;
			CABFAEFNFJI();
		}

		protected override UniTask HAPIHHEIADM()
		{
			GCOIBHGFMOC();
			return base.HAPIHHEIADM();
		}

		protected override void IBFLLHDMMKE()
		{
			GCOIBHGFMOC();
			base.IBFLLHDMMKE();
		}

		private void BFAAELECHPG()
		{
			uint num = Singleton<ELCLECKEIGP>.Instance.NBOAJFHLBBF;
			OBBLLJMKINK dataById = LKPKEOCIFAI.HCDIEIJNCHP.GetDataById(num, ignoreEmpty: true);
			uint cOMOPPJNCBP = 0u;
			if (dataById != null)
			{
				cOMOPPJNCBP = dataById.NPHIFIMDPEA;
			}
			LMHDAELCOLA lMHDAELCOLA = Singleton<ELCLECKEIGP>.Instance.BHBFLCLOHOL(cOMOPPJNCBP);
			NMPPLJGHMCO.KJKHOEOBEPE(lMHDAELCOLA == null);
			CDAMCDOPICB.KJKHOEOBEPE(lMHDAELCOLA != null);
			ELDEEEAMMAJ.KJKHOEOBEPE(lMHDAELCOLA == null);
			KIFIBKCAKDC.KJKHOEOBEPE(lMHDAELCOLA != null);
			AHCMJNGKCBD.PNIJEOPHBEE();
			ODOMPIKFCKK.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.JINCGHEACFE);
			if (dataById != null)
			{
				Image aAKDAINNPBB = AHCMJNGKCBD.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_Item");
				EDMEAFDNLGA.text = dataById?.MFDGJNDEAPN.EFBNCCHMFCE;
				CDAMCDOPICB.text = dataById.NMINKOKIIGE.EFBNCCHMFCE;
				ECLEKHEMIDB dataById2 = LKPKEOCIFAI.CBMCJNAHDEL.GetDataById(dataById.JGDPFCOKAHL);
				try
				{
					uint kOKKEMABOMA = uint.Parse(dataById2.FJOHFBDLKDH.First().Split(':').First());
					aAKDAINNPBB.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				}
				catch (Exception)
				{
					NKPCJIMOOLG.HCACLDKOOCC("DropPackage配置表错误{0} ", dataById.JGDPFCOKAHL);
				}
			}
		}
	}

	public class FDKFPNGGCCC : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private Transform MAMDEAANJID;

		private Image JKNBGOOANMB;

		private Text ENDIIIGOHLO;

		private UIRichText ABGPFFJACKG;

		private Transform JDKCNOPEECK;

		private ScrollListChild JFLAJGIMNAD;

		private CDOFBNAEOPG.BHNKNDMLJFO GADOOBILDBI;

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			JKNBGOOANMB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeekBuff");
			ENDIIIGOHLO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeekName");
			ABGPFFJACKG = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_WeekDes");
			ABGPFFJACKG.EDGMLECEGOB(null, LMIFAPIKJAL: true, OENKFHGLEEJ);
			JDKCNOPEECK = EBPOFLJGDIC.GMBACJEEACH<Transform>("mGrpTip");
			JFLAJGIMNAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChildBuff");
		}

		private void HDDCJNOAPJK()
		{
			MBODMMLLPAP dataById = LKPKEOCIFAI.CGELICDEEND.GetDataById(Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG);
			if (dataById != null)
			{
				AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(dataById.CPDJOLKJDGL);
				EEEDIEHKNPC.BuffDetailInfo buffDetailInfo = new EEEDIEHKNPC.BuffDetailInfo(dataById2.BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH), dataById2.JNKJGPLPKNN.EFBNCCHMFCE, null, GKHIJJPDAGD: false, 0u, null, StageSide.Player1, 0u, 0L);
				ABGPFFJACKG.text = buffDetailInfo.BuffDetailDes;
				ENDIIIGOHLO.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				JKNBGOOANMB.sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById2.POCDOGDOJGI);
			}
		}

		protected override UniTask HAPIHHEIADM()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*Error near IL_0003: Unknown opcode: 0xCA*/;
		}

		public FDKFPNGGCCC(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null, object LCHDHKPOFMB = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			if (LCHDHKPOFMB != null)
			{
				GADOOBILDBI = (CDOFBNAEOPG.BHNKNDMLJFO)LCHDHKPOFMB;
			}
			CABFAEFNFJI();
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		public override void OOBMAFNFHCM()
		{
			HDDCJNOAPJK();
			MALJHPBNKIA();
		}

		private void MALJHPBNKIA()
		{
			JDKCNOPEECK.KJKHOEOBEPE(GADOOBILDBI.IHFGDHGIMHD);
			HBBIDGJOIBI = new List<EEDKJKJANDA>();
			for (int i = 0; i < GADOOBILDBI.LNACJKKBFCK.Count; i++)
			{
				CDOFBNAEOPG.ENMALGDEHBA eNMALGDEHBA = GADOOBILDBI.LNACJKKBFCK.get_Item(i);
				AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(eNMALGDEHBA.MCECGOJNAPA);
				EEDKJKJANDA eEDKJKJANDA = new EEDKJKJANDA(JFLAJGIMNAD.GHHMGPGKEBD().gameObject);
				eEDKJKJANDA.LHHNILKKAHB(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
				eEDKJKJANDA.MHCBHMHCEJC(dataById.MOLMKCBPIAH.EFBNCCHMFCE);
				EEEDIEHKNPC.BuffDetailInfo buffDetailInfo = new EEEDIEHKNPC.BuffDetailInfo(dataById.BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH), dataById.JNKJGPLPKNN.EFBNCCHMFCE, null, GKHIJJPDAGD: false, 0u, null, StageSide.Player1, 0u, 0L);
				eEDKJKJANDA.PPFAMNKOMPJ(buffDetailInfo.BuffDetailDes);
				HBBIDGJOIBI.Add(eEDKJKJANDA);
			}
		}
	}

	public class DNOFKEOKIPI : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private Button GDAFPBPJKPG;

		private GFButton ABJMCEJEJDP;

		private Button MDOKDHOMPNJ;

		private ScrollListChild FAALMOIFKAC;

		private Text AFJBHFDBAPF;

		private AutoScrollFade CCPNLHKDDHE;

		private Animator MFMGIBHCKHG;

		private Animator IIELBLPBLKC;

		private RectTransform CDJGOMODJAB;

		private Transform HNNFGPNJIAD;

		private uint JBNLGMDCFFI;

		private AAINJJBBNDM IAODALOHIHI;

		private List<MPAENJGLFDK> EPBKKELNHHL;

		private static readonly int DPEBNNNHNMB = Animator.StringToHash("Bool");

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		}

		private void BECGLGNGOJH()
		{
			EPBKKELNHHL = new List<MPAENJGLFDK>();
			for (int i = 0; i < IAODALOHIHI.GKNKONNLLKB.Count; i++)
			{
				MPAENJGLFDK mPAENJGLFDK = new MPAENJGLFDK(FAALMOIFKAC.JBJILGPFMHJ(), CHBOGBJFMKI: true);
				EPBKKELNHHL.Add(mPAENJGLFDK);
				OFDAMGPAIAG(i, mPAENJGLFDK);
			}
		}

		public DNOFKEOKIPI(RectTransform IIHMKDNGOAA, uint JBNLGMDCFFI)
			: base(IIHMKDNGOAA)
		{
			CABFAEFNFJI();
			this.JBNLGMDCFFI = JBNLGMDCFFI;
		}

		private void OFDAMGPAIAG(int JFDBEBMJNEE, MPAENJGLFDK OIAPNLFMIFI)
		{
			NFAJOHLIDOJ dataById = LKPKEOCIFAI.HFEBJCHEMEO.GetDataById(IAODALOHIHI.GKNKONNLLKB[JFDBEBMJNEE]);
			if (dataById != null)
			{
				OIAPNLFMIFI.NEKNJFDNGGJ(dataById.OLNCLMIIDAK);
				OIAPNLFMIFI.AEPOKHAIAAI(dataById.IEELGIJIDAL == 2);
			}
		}

		protected override void IBFLLHDMMKE()
		{
			NFLKPGBCBDO();
			base.IBFLLHDMMKE();
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		protected override UniTask HAPIHHEIADM()
		{
			NFLKPGBCBDO();
			return base.HAPIHHEIADM();
		}

		private void NFLKPGBCBDO()
		{
			if (EPBKKELNHHL == null)
			{
				return;
			}
			foreach (MPAENJGLFDK item in EPBKKELNHHL)
			{
				item.GCOIBHGFMOC();
			}
			EPBKKELNHHL.Clear();
			EPBKKELNHHL = null;
		}

		private void MPCNKJNKGOL()
		{
			IAODALOHIHI = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		}

		public override void OOBMAFNFHCM()
		{
			MPCNKJNKGOL();
			BECGLGNGOJH();
		}
	}

	public class JEEEODCFGHF : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private ScrollListChild GJLLICNGNLB;

		private List<FALLFJFFEGI> LJOLCAJDICB;

		private GameObject OMBPDPPKGKP;

		private Transform FDEFCCMNGIB;

		private Transform MBJEFHBILCP;

		private List<uint> KEFMNDOJNKH = new List<uint>();

		public JEEEODCFGHF(RectTransform IIHMKDNGOAA, RectTransform FLAOHJMLBGD, RectTransform FFNLAHKNNJO)
			: base(IIHMKDNGOAA)
		{
			CABFAEFNFJI();
			FDEFCCMNGIB = FLAOHJMLBGD;
			MBJEFHBILCP = FFNLAHKNNJO;
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		private void KIIINOKOCAI()
		{
			KEFMNDOJNKH.Clear();
			LJOLCAJDICB = new List<FALLFJFFEGI>();
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI)
			{
				if (bOMIGPKFMMI.AJJKCKLJLEN != null)
				{
					foreach (uint item3 in bOMIGPKFMMI.AJJKCKLJLEN)
					{
						KEFMNDOJNKH.Add(item3);
					}
					KEFMNDOJNKH.Sort(HOHNNDCCCDA);
					foreach (uint item4 in KEFMNDOJNKH)
					{
						JCCMMKKEOCC dataById = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(item4);
						string gLGNFCLLIKL = FKMFKJHEBJL.HILLBIENGDC(dataById.BJHIGAPDGBP, NBADOACPLGH.BGKJEOKCGDO(dataById.MFDGJNDEAPN.EFBNCCHMFCE), dataById.EKLCJLPPFLD);
						FALLFJFFEGI item = new FALLFJFFEGI(GJLLICNGNLB.childItem, GJLLICNGNLB.transform, gLGNFCLLIKL, dataById.JJDBINEHHEK.ToString(), HDLCPDJDIEG: true);
						LJOLCAJDICB.Add(item);
					}
				}
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FHGGJCMAKPP { MNLOBDNHMLN: not null } fHGGJCMAKPP)
			{
				foreach (uint item5 in fHGGJCMAKPP.MNLOBDNHMLN)
				{
					KEFMNDOJNKH.Add(item5);
				}
				KEFMNDOJNKH.Sort(HOHNNDCCCDA);
				foreach (uint item6 in KEFMNDOJNKH)
				{
					MBDIDLLOBNH dataById2 = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(item6);
					FALLFJFFEGI item2 = new FALLFJFFEGI(GJLLICNGNLB.childItem, GJLLICNGNLB.transform, dataById2.MFDGJNDEAPN.EFBNCCHMFCE, dataById2.JJDBINEHHEK.ToString(), HDLCPDJDIEG: false);
					LJOLCAJDICB.Add(item2);
				}
			}
			OMBPDPPKGKP.SetActive(KEFMNDOJNKH.Count > 0);
			FDEFCCMNGIB.KJKHOEOBEPE(KEFMNDOJNKH.Count > 0);
			MBJEFHBILCP.KJKHOEOBEPE(KEFMNDOJNKH.Count == 0);
		}

		private void NFLKPGBCBDO()
		{
			if (LJOLCAJDICB == null)
			{
				return;
			}
			foreach (FALLFJFFEGI item in LJOLCAJDICB)
			{
				item.GCOIBHGFMOC();
			}
			LJOLCAJDICB.Clear();
			LJOLCAJDICB = null;
		}

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			OMBPDPPKGKP = EBPOFLJGDIC.GMBACJEEACH<Transform>("m_GrpList").gameObject;
			GJLLICNGNLB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGripListContent");
			OMBPDPPKGKP.SetActive(value: false);
		}

		public override void OOBMAFNFHCM()
		{
			KIIINOKOCAI();
		}

		protected override UniTask HAPIHHEIADM()
		{
			NFLKPGBCBDO();
			return base.HAPIHHEIADM();
		}

		private int HOHNNDCCCDA(uint JPCOPJPNLCI, uint MNBIFOMOPAC)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		protected override void IBFLLHDMMKE()
		{
			NFLKPGBCBDO();
			base.IBFLLHDMMKE();
		}
	}

	public class KHMGEDIHEFF : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private ScrollListChild FAALMOIFKAC;

		public override void OOBMAFNFHCM()
		{
			FFHANEBEGEH();
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		}

		protected override UniTask HAPIHHEIADM()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*Error near IL_0003: Unknown opcode: 0xCA*/;
		}

		private void FFHANEBEGEH()
		{
			HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
			if (hNOIJIAPLAD.LNJMKFILNNF.Count > 0)
			{
				HBBIDGJOIBI = new List<EEDKJKJANDA>();
				for (int i = 0; i < hNOIJIAPLAD.LNJMKFILNNF.Count; i++)
				{
					AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(hNOIJIAPLAD.LNJMKFILNNF[i]);
					EEDKJKJANDA eEDKJKJANDA = new EEDKJKJANDA(FAALMOIFKAC.GHHMGPGKEBD().gameObject);
					eEDKJKJANDA.NEKNJFDNGGJ(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
					eEDKJKJANDA.MHCBHMHCEJC(JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH));
					eEDKJKJANDA.PPFAMNKOMPJ(OGENCOPOFLA(dataById));
					HBBIDGJOIBI.Add(eEDKJKJANDA);
				}
			}
			else
			{
				OCJJGAOBAFC.gameObject.SetActive(value: false);
			}
		}

		public KHMGEDIHEFF(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			CABFAEFNFJI();
		}
	}

	public class EHBIEIACOJF : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private ScrollListChild FAALMOIFKAC;

		private CDOFBNAEOPG.BHNKNDMLJFO GADOOBILDBI;

		private void CCDHPLPGNNC()
		{
			if (GADOOBILDBI.LNACJKKBFCK == null)
			{
				return;
			}
			HBBIDGJOIBI = new List<EEDKJKJANDA>();
			for (int i = 0; i < GADOOBILDBI.LNACJKKBFCK.Count; i++)
			{
				AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(GADOOBILDBI.LNACJKKBFCK.get_Item(i).MCECGOJNAPA);
				EEDKJKJANDA eEDKJKJANDA = new EEDKJKJANDA(FAALMOIFKAC.GHHMGPGKEBD().gameObject);
				if (GADOOBILDBI.AADKNEJCGLH)
				{
					eEDKJKJANDA.LHHNILKKAHB(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
				}
				else
				{
					eEDKJKJANDA.NEKNJFDNGGJ(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
				}
				eEDKJKJANDA.MHCBHMHCEJC(dataById.MOLMKCBPIAH.EFBNCCHMFCE);
				EEEDIEHKNPC.BuffDetailInfo buffDetailInfo = new EEEDIEHKNPC.BuffDetailInfo(dataById.BJHIGAPDGBP, dataById.MOLMKCBPIAH.EFBNCCHMFCE, dataById.JNKJGPLPKNN.EFBNCCHMFCE, null, GKHIJJPDAGD: false, 0u, null, StageSide.Player1, 0u, 0L);
				eEDKJKJANDA.PPFAMNKOMPJ(buffDetailInfo.BuffDetailDes);
				HBBIDGJOIBI.Add(eEDKJKJANDA);
			}
		}

		protected override UniTask HAPIHHEIADM()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*Error near IL_0003: Unknown opcode: 0xCA*/;
		}

		public override void OOBMAFNFHCM()
		{
			CCDHPLPGNNC();
		}

		public EHBIEIACOJF(RectTransform IIHMKDNGOAA, object LCHDHKPOFMB)
			: base(IIHMKDNGOAA)
		{
			if (LCHDHKPOFMB != null)
			{
				GADOOBILDBI = (CDOFBNAEOPG.BHNKNDMLJFO)LCHDHKPOFMB;
			}
			CABFAEFNFJI();
		}

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}
	}

	public class FCMIHPLFFJF : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private ScrollListChild FAALMOIFKAC;

		private CDOFBNAEOPG.BHNKNDMLJFO GADOOBILDBI;

		private EKMMCIBFDJH LILOMPAKFGF;

		private Transform CGPDDNBDKOH;

		private void CCDHPLPGNNC()
		{
			HBBIDGJOIBI = new List<EEDKJKJANDA>();
			for (int i = 0; i < GADOOBILDBI.LNACJKKBFCK.Count; i++)
			{
				if (GADOOBILDBI.LNACJKKBFCK.get_Item(i).KPPJEELNIEO == 0)
				{
					AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(GADOOBILDBI.LNACJKKBFCK.get_Item(i).MCECGOJNAPA);
					EEDKJKJANDA eEDKJKJANDA = new EEDKJKJANDA(FAALMOIFKAC.GHHMGPGKEBD().gameObject);
					if (GADOOBILDBI.AADKNEJCGLH)
					{
						eEDKJKJANDA.LHHNILKKAHB(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
					}
					else
					{
						eEDKJKJANDA.NEKNJFDNGGJ(APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI));
					}
					eEDKJKJANDA.MHCBHMHCEJC(JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH));
					eEDKJKJANDA.PPFAMNKOMPJ(OGENCOPOFLA(dataById));
					eEDKJKJANDA.OMNCNFGADNN(HOMJKCMHFCE.OEFJKLGKDEC(570185));
					HBBIDGJOIBI.Add(eEDKJKJANDA);
				}
				else
				{
					LILOMPAKFGF = new EKMMCIBFDJH(CGPDDNBDKOH);
					AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(GADOOBILDBI.LNACJKKBFCK.get_Item(i).MCECGOJNAPA);
					LILOMPAKFGF.NEKNJFDNGGJ(JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH), OGENCOPOFLA(dataById2));
					LILOMPAKFGF.JILLEHMKDPL(GADOOBILDBI.LNACJKKBFCK.get_Item(i).KPPJEELNIEO);
				}
			}
		}

		protected override void IBFLLHDMMKE()
		{
			if (LILOMPAKFGF != null)
			{
				LILOMPAKFGF.GCOIBHGFMOC();
				LILOMPAKFGF = null;
			}
			base.IBFLLHDMMKE();
		}

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Buff");
			CGPDDNBDKOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpChr");
		}

		public override void OOBMAFNFHCM()
		{
			CCDHPLPGNNC();
		}

		public FCMIHPLFFJF(RectTransform IIHMKDNGOAA, object LCHDHKPOFMB)
			: base(IIHMKDNGOAA)
		{
			if (LCHDHKPOFMB != null)
			{
				GADOOBILDBI = (CDOFBNAEOPG.BHNKNDMLJFO)LCHDHKPOFMB;
			}
			CABFAEFNFJI();
		}

		protected override UniTask HAPIHHEIADM()
		{
			if (LILOMPAKFGF != null)
			{
				LILOMPAKFGF.GCOIBHGFMOC();
				LILOMPAKFGF = null;
			}
			return base.HAPIHHEIADM();
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}
	}

	public class NBBPIEGMGFE : KLMGMGCDOBD
	{
		private ScrollListChild FAALMOIFKAC;

		private SuperChatScrollerController CMKMNMPAKDE;

		private Transform EPMPLPGCNAN;

		private Transform OMBPDPPKGKP;

		private ACELKAKFCMK FFCEPCBFANA;

		private List<uint> BICHLBNJLDL = new List<uint>();

		private void CCDHPLPGNNC()
		{
			KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
			FAALMOIFKAC.PNIJEOPHBEE();
			switch (FFCEPCBFANA)
			{
			case ACELKAKFCMK.RogueV2Chip:
				BICHLBNJLDL = kFBGFGGEFOE.FNBPIHNEPNK();
				CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
				CMKMNMPAKDE.PLPAJEHLGFB = EDLLEPHELLB;
				EPMPLPGCNAN.KJKHOEOBEPE(BICHLBNJLDL.Count == 0);
				OMBPDPPKGKP.KJKHOEOBEPE(BICHLBNJLDL.Count > 0);
				CMKMNMPAKDE.FHFAPLPACHG(BICHLBNJLDL.Count);
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
				});
				break;
			case ACELKAKFCMK.RogueV2BuildInfo:
			{
				List<EBKDDIEBKNH> list = kFBGFGGEFOE.MLDLNMMPCGG();
				EPMPLPGCNAN.KJKHOEOBEPE(list.Count == 0);
				OMBPDPPKGKP.KJKHOEOBEPE(list.Count > 0);
				for (int num = 0; num < list.Count; num++)
				{
					EBKDDIEBKNH hGLCDIOLHCD = list.get_Item(num);
					Transform oFMMBJAKPIN = FAALMOIFKAC.JBJILGPFMHJ();
					CBMJAHMAKFH(oFMMBJAKPIN, num, hGLCDIOLHCD);
				}
				break;
			}
			case ACELKAKFCMK.RogueV2Precious:
				BICHLBNJLDL = kFBGFGGEFOE.GIIPIIKILGF();
				CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
				CMKMNMPAKDE.PLPAJEHLGFB = GKNAKFIHPDL;
				EPMPLPGCNAN.KJKHOEOBEPE(BICHLBNJLDL.Count == 0);
				OMBPDPPKGKP.KJKHOEOBEPE(BICHLBNJLDL.Count > 0);
				CMKMNMPAKDE.FHFAPLPACHG(BICHLBNJLDL.Count);
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
				});
				break;
			}
		}

		private bool CODPCNFECOI(ScrollListChild NJCDNKHADPI, EBKDDIEBKNH LNGOOLDOFDF)
		{
			uint num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.KCKOAEKADLD(LNGOOLDOFDF.IHCHOJFOAAJ);
			bool result = false;
			for (int i = 0; i < LNGOOLDOFDF.KAPIAFCKDFL.Count; i++)
			{
				uint num2 = LNGOOLDOFDF.KAPIAFCKDFL[i];
				if (num >= num2)
				{
					CJJBBEJMPKN cJJBBEJMPKN = new CJJBBEJMPKN(NJCDNKHADPI.JBJILGPFMHJ());
					(string, string, string) tuple = LGFAIDCGEPJ.EAOFFIFFGIE(LNGOOLDOFDF, i);
					cJJBBEJMPKN.KGOKIIEGCBH(tuple.Item1, tuple.Item2, tuple.Item3);
					result = true;
				}
			}
			return result;
		}

		public override void OOBMAFNFHCM()
		{
			CCDHPLPGNNC();
		}

		[CompilerGenerated]
		private void MHLFPGGJKMC(object BPHHALPPCME)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
		}

		private static string GMLNBCHAHHM(int JFDBEBMJNEE)
		{
			switch (JFDBEBMJNEE)
			{
			case 0:
				return HOMJKCMHFCE.OEFJKLGKDEC(382161);
			case 1:
			case 2:
				return HOMJKCMHFCE.OEFJKLGKDEC(382100);
			default:
				return "{0}";
			}
		}

		private void CBMJAHMAKFH(Transform OFMMBJAKPIN, int JFDBEBMJNEE, EBKDDIEBKNH HGLCDIOLHCD)
		{
			KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
			LuaBindingNew component = OFMMBJAKPIN.GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Type");
			Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImg_Icon");
			ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
			string text2 = string.Format(GMLNBCHAHHM(JFDBEBMJNEE), HGLCDIOLHCD.FGEANDDHBBM.EFBNCCHMFCE);
			text.text = text2;
			aAKDAINNPBB.NOKAKOLECDM(MCMDOCNFDEG.HDIKOIFJKPI(HGLCDIOLHCD.IHCHOJFOAAJ));
			bool flag = HGLCDIOLHCD.IHCHOJFOAAJ == kFBGFGGEFOE.HOGIJJNNCAM;
			scrollListChild.PNIJEOPHBEE();
			if (flag)
			{
				HOPGKHINCFP(scrollListChild, HGLCDIOLHCD);
				NMELBNOCIOO(scrollListChild, HGLCDIOLHCD);
			}
			bool flag2 = CODPCNFECOI(scrollListChild, HGLCDIOLHCD);
			scrollListChild.transform.parent.KJKHOEOBEPE(flag2 | flag);
		}

		private void HOPGKHINCFP(ScrollListChild NJCDNKHADPI, EBKDDIEBKNH HGLCDIOLHCD)
		{
			KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
			foreach (uint item in HGLCDIOLHCD.HEFCLHIKOAM)
			{
				List<KeyValuePair<uint, uint>> list = kFBGFGGEFOE.BEAKADDOIEF(item, HGLCDIOLHCD.IHCHOJFOAAJ);
				bool flag = true;
				foreach (KeyValuePair<uint, uint> item2 in list)
				{
					if (item2.Key != kFBGFGGEFOE.HOGIJJNNCAM && kFBGFGGEFOE.OFHPOENIPAO(item2.Key) < item2.Value)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					EABPAPMLFGM dataById = LKPKEOCIFAI.EDGEGNJIANJ.GetDataById(item);
					string jFOMIIPOOFO = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
					new CJJBBEJMPKN(NJCDNKHADPI.JBJILGPFMHJ()).KGOKIIEGCBH(dataById.KHDNACGNDLK.EFBNCCHMFCE, jFOMIIPOOFO, dataById.HJANMMINPGN);
				}
			}
		}

		private void GKNAKFIHPDL(int JFDBEBMJNEE, LoopListViewItem2ForChat BPNAMLNEDMJ)
		{
			(BPNAMLNEDMJ.DMLAAAJAFLL as CJJBBEJMPKN).OMCAEECFBKJ(BICHLBNJLDL.get_Item(JFDBEBMJNEE));
		}

		private void CABFAEFNFJI()
		{
			LuaBindingNew component = OCJJGAOBAFC.GetComponent<LuaBindingNew>();
			FAALMOIFKAC = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
			CMKMNMPAKDE = component.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
			LuaBindingNew component2 = CIKOMNEDFOD.MLLNNPOCEDM.GetComponent<LuaBindingNew>();
			EPMPLPGCNAN = component2.GMBACJEEACH<Transform>("m_GrpNone");
			OMBPDPPKGKP = component2.GMBACJEEACH<Transform>("m_GrpList");
		}

		private void FNDPOPNPFMI(LoopListViewItem2ForChat BPNAMLNEDMJ)
		{
			CJJBBEJMPKN iMBDBDFDNLH = new CJJBBEJMPKN(BPNAMLNEDMJ.transform);
			BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
		}

		private void EDLLEPHELLB(int JFDBEBMJNEE, LoopListViewItem2ForChat BPNAMLNEDMJ)
		{
			(BPNAMLNEDMJ.DMLAAAJAFLL as CJJBBEJMPKN).EDGJJBAMFDF(BICHLBNJLDL.get_Item(JFDBEBMJNEE));
		}

		[CompilerGenerated]
		private void KFLDJMDBDFK(object BPHHALPPCME)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
		}

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		private void NMELBNOCIOO(ScrollListChild NJCDNKHADPI, EBKDDIEBKNH HGLCDIOLHCD)
		{
			uint num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.KCKOAEKADLD(HGLCDIOLHCD.IHCHOJFOAAJ);
			CNFJJOHIGJH cNFJJOHIGJH = null;
			foreach (uint item in HGLCDIOLHCD.NEGECDFHCLM)
			{
				CNFJJOHIGJH dataById = LKPKEOCIFAI.KONPBBDMLEC.GetDataById(item);
				if (cNFJJOHIGJH == null || dataById.DLNMMODBIIJ <= num)
				{
					cNFJJOHIGJH = dataById;
				}
			}
			if (cNFJJOHIGJH != null)
			{
				string jFOMIIPOOFO = FKMFKJHEBJL.GCFGFDPMHFF(cNFJJOHIGJH.PAICNDDONKG);
				new CJJBBEJMPKN(NJCDNKHADPI.JBJILGPFMHJ()).KGOKIIEGCBH(cNFJJOHIGJH.MDOJNHGFLFL.EFBNCCHMFCE, jFOMIIPOOFO, cNFJJOHIGJH.HJANMMINPGN);
			}
		}

		public NBBPIEGMGFE(RectTransform IIHMKDNGOAA, ACELKAKFCMK OJFADPECCCJ, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			FFCEPCBFANA = OJFADPECCCJ;
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
			CABFAEFNFJI();
		}
	}

	public class NCLFNKNFGHG : KLMGMGCDOBD
	{
		private LuaBindingNew EBPOFLJGDIC;

		private ScrollListChild FAALMOIFKAC;

		private CDOFBNAEOPG.BHNKNDMLJFO GADOOBILDBI;

		protected override UniTask ABFGFMNBKDO()
		{
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		protected override UniTask HAPIHHEIADM()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*Error near IL_0003: Unknown opcode: 0xCA*/;
		}

		private void CABFAEFNFJI()
		{
			EBPOFLJGDIC = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		}

		public override void OOBMAFNFHCM()
		{
			CCDHPLPGNNC();
		}

		private void CCDHPLPGNNC()
		{
			HBBIDGJOIBI = new List<EEDKJKJANDA>();
			for (int i = 0; i < GADOOBILDBI.LNACJKKBFCK.Count; i++)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(GADOOBILDBI.LNACJKKBFCK.get_Item(i).MCECGOJNAPA);
				EEDKJKJANDA eEDKJKJANDA = new EEDKJKJANDA(FAALMOIFKAC.GHHMGPGKEBD().gameObject);
				eEDKJKJANDA.NEKNJFDNGGJ(APCFNMEIDEM.EDNEPIAHFOO(dataById.HJANMMINPGN));
				eEDKJKJANDA.MHCBHMHCEJC(dataById.MOLMKCBPIAH.EFBNCCHMFCE + " " + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GADOOBILDBI.LNACJKKBFCK.get_Item(i).CBLHHMLLKCE.ToString()));
				string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(dataById.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false);
				eEDKJKJANDA.PPFAMNKOMPJ(EOICOPLMKAL.JGDNDCLHBNO(dataById.BJHIGAPDGBP, aHNGDJFGGCL));
				HBBIDGJOIBI.Add(eEDKJKJANDA);
			}
		}

		public NCLFNKNFGHG(RectTransform IIHMKDNGOAA, object LCHDHKPOFMB)
			: base(IIHMKDNGOAA)
		{
			if (LCHDHKPOFMB != null)
			{
				GADOOBILDBI = (CDOFBNAEOPG.BHNKNDMLJFO)LCHDHKPOFMB;
			}
			CABFAEFNFJI();
		}
	}

	public enum ACELKAKFCMK
	{
		None,
		Weather,
		Lobby,
		Expand,
		GuildBoss,
		SpecialBuff,
		HeroMode,
		RogueChip,
		RogueSuit,
		RogueV2Chip,
		RogueV2Precious,
		RogueV2BuildInfo,
		SupportBuff
	}

	public struct CDOFBNAEOPG
	{
		public struct ENMALGDEHBA
		{
			public uint MCECGOJNAPA;

			public uint KPPJEELNIEO;

			public uint CBLHHMLLKCE;
		}

		public struct BHNKNDMLJFO
		{
			public List<ENMALGDEHBA> LNACJKKBFCK;

			public bool IHFGDHGIMHD;

			public bool AADKNEJCGLH;

			public bool NNDDOJDIHDG;
		}

		public bool EPHODNLCHGK;

		public string JGELOAILFMB;

		public ACELKAKFCMK NFFKJPBFJEF;

		public object CEGOMBCLFEM;
	}

	public sealed class IIIFEDDCEPK
	{
		public List<CDOFBNAEOPG> HAMLNLPHDEN;

		public string GOLAOIABNFD;

		public IIIFEDDCEPK()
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
	}

	private class KNGNOFMICGF : global::ILIPKMFINDP<ACELKAKFCMK>
	{
		private Text ADDOEFIDCLO;

		private Button LNJFLMIBCBO;

		private Transform EANLGNOHIBE;

		public void PKBKGFGNFBL(string FGEANDDHBBM)
		{
			ADDOEFIDCLO.text = FGEANDDHBBM;
		}

		public override void GCOIBHGFMOC()
		{
			UnityEngine.Object.Destroy(EANLGNOHIBE.gameObject);
			base.GCOIBHGFMOC();
		}

		public KNGNOFMICGF(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			ADDOEFIDCLO = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			EANLGNOHIBE = IIHMKDNGOAA;
		}
	}

	private IIIFEDDCEPK HMOPLPGFIJI;

	private readonly global::MLFNNNDPGMD<global::ILIPKMFINDP<ACELKAKFCMK>, ACELKAKFCMK> MJBLIAGCNFK = new global::MLFNNNDPGMD<global::ILIPKMFINDP<ACELKAKFCMK>, ACELKAKFCMK>();

	private readonly global::KHALMBNHAMD<FCIOAMHJMGM, ACELKAKFCMK> GGBHAMCGNKA = new global::KHALMBNHAMD<FCIOAMHJMGM, ACELKAKFCMK>();

	private ScrollListChild MLJPFJFFIIA;

	private ScrollListChild DHHLNFGHCFH;

	private ScrollListChild DOIDLKBLDEM;

	private ScrollListChild OINPCOIMAIF;

	private ScrollListChild ANDOAMIGFPP;

	private ScrollListChild PCFJJMHJGMH;

	private ScrollListChild BHONGNFMGDN;

	private RectTransform JMLAAKFHPLK;

	private RectTransform FDCENFEAAIJ;

	private RectTransform NLJMCNDPNLJ;

	private RectTransform LIKMPCMOIMC;

	private RectTransform BMMCPCGOEOD;

	private RectTransform DNNJBKDMCPN;

	private RectTransform OMOOEONMMBO;

	private RectTransform LODHOPPEKJN;

	private Button GDAFPBPJKPG;

	private Button LEDMAFIMOLA;

	public RectTransform OIOJHEFIPDM;

	public RectTransform OMBPDPPKGKP;

	private RectTransform EFKFILEIJKL;

	private Text KBOMLNAKKAE;

	private Text FFOEPFDOJAE;

	public static KOOODOBOGBA.OFPKOLFGBEM OENKFHGLEEJ;

	private void DLEHLPLDNBK(ACELKAKFCMK COMOPPJNCBP)
	{
		if (JMLAAKFHPLK != null)
		{
			LuaBindingNew component = JMLAAKFHPLK.GetComponent<LuaBindingNew>();
			component.GMBACJEEACH<RectTransform>("mTransBuff").KJKHOEOBEPE(COMOPPJNCBP == ACELKAKFCMK.RogueChip);
			component.GMBACJEEACH<RectTransform>("mTransArchives").KJKHOEOBEPE(COMOPPJNCBP == ACELKAKFCMK.RogueSuit);
		}
		if (FDCENFEAAIJ != null)
		{
			LuaBindingNew component2 = FDCENFEAAIJ.GetComponent<LuaBindingNew>();
			component2.GMBACJEEACH<RectTransform>("RogueV2BuildInfo").KJKHOEOBEPE(COMOPPJNCBP == ACELKAKFCMK.RogueV2BuildInfo);
			component2.GMBACJEEACH<RectTransform>("RogueV2Chip").KJKHOEOBEPE(COMOPPJNCBP == ACELKAKFCMK.RogueV2Chip);
			component2.GMBACJEEACH<RectTransform>("RogueV2Precious").KJKHOEOBEPE(COMOPPJNCBP == ACELKAKFCMK.RogueV2Precious);
		}
		switch (COMOPPJNCBP)
		{
		case ACELKAKFCMK.RogueChip:
			FFOEPFDOJAE.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(381090));
			break;
		case ACELKAKFCMK.RogueSuit:
			FFOEPFDOJAE.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(381091));
			break;
		case ACELKAKFCMK.RogueV2Chip:
			FFOEPFDOJAE.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382096));
			break;
		case ACELKAKFCMK.RogueV2Precious:
			FFOEPFDOJAE.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382098));
			break;
		default:
			FFOEPFDOJAE.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(393015));
			break;
		}
	}

	private FCIOAMHJMGM PAJLEMDGHCA(ACELKAKFCMK PAPJDGEPNMB)
	{
		if (!LFALJOKFAAA.MCIBBIEGLAJ(PAPJDGEPNMB))
		{
			return null;
		}
		object obj = null;
		foreach (CDOFBNAEOPG item in HMOPLPGFIJI.HAMLNLPHDEN)
		{
			if (item.NFFKJPBFJEF == PAPJDGEPNMB)
			{
				obj = item.CEGOMBCLFEM;
				break;
			}
		}
		switch (PAPJDGEPNMB)
		{
		case ACELKAKFCMK.RogueChip:
			if (JMLAAKFHPLK == null)
			{
				JMLAAKFHPLK = DHHLNFGHCFH.AGKMMNILDEP();
			}
			return new PAAGLMJHEPO.ILIICOLHEOL(JMLAAKFHPLK.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTransBuff"), CHBOGBJFMKI: true, null, OIOJHEFIPDM, OMBPDPPKGKP);
		case ACELKAKFCMK.RogueSuit:
			if (JMLAAKFHPLK == null)
			{
				JMLAAKFHPLK = DHHLNFGHCFH.AGKMMNILDEP();
			}
			return new PAAGLMJHEPO.DAMMGMNEDJI(JMLAAKFHPLK.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTransArchives"), CHBOGBJFMKI: true, null, OIOJHEFIPDM, OMBPDPPKGKP);
		case ACELKAKFCMK.Lobby:
			if (NLJMCNDPNLJ == null)
			{
				NLJMCNDPNLJ = OINPCOIMAIF.AGKMMNILDEP();
			}
			return new PBCMOGAGKBG(NLJMCNDPNLJ);
		case ACELKAKFCMK.GuildBoss:
			if (LIKMPCMOIMC == null)
			{
				LIKMPCMOIMC = ANDOAMIGFPP.AGKMMNILDEP();
			}
			return new FDKFPNGGCCC(LIKMPCMOIMC, null, obj);
		case ACELKAKFCMK.Expand:
			return new JEEEODCFGHF(DNNJBKDMCPN, OMBPDPPKGKP, OIOJHEFIPDM);
		case ACELKAKFCMK.Weather:
			return new KHMGEDIHEFF(OMOOEONMMBO);
		case ACELKAKFCMK.SpecialBuff:
			if (obj is CDOFBNAEOPG.BHNKNDMLJFO { NNDDOJDIHDG: not false })
			{
				if (LODHOPPEKJN == null)
				{
					LODHOPPEKJN = BHONGNFMGDN.AGKMMNILDEP();
				}
				OMOOEONMMBO.KJKHOEOBEPE(JLDANEKNAAH: false);
				return new FCMIHPLFFJF(LODHOPPEKJN, obj);
			}
			LODHOPPEKJN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return new EHBIEIACOJF(OMOOEONMMBO, obj);
		case ACELKAKFCMK.HeroMode:
			if (BMMCPCGOEOD == null)
			{
				BMMCPCGOEOD = PCFJJMHJGMH.AGKMMNILDEP();
			}
			return new DNOFKEOKIPI(BMMCPCGOEOD, (obj as uint?) ?? 0);
		case ACELKAKFCMK.RogueV2Chip:
		{
			if (FDCENFEAAIJ == null)
			{
				FDCENFEAAIJ = DOIDLKBLDEM.AGKMMNILDEP();
			}
			RectTransform iIHMKDNGOAA = FDCENFEAAIJ.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("RogueV2Chip");
			MFOJJCADFLK.KJKHOEOBEPE(JLDANEKNAAH: IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FNBPIHNEPNK().Count == 0, AAKDAINNPBB: OIOJHEFIPDM);
			return new NBBPIEGMGFE(iIHMKDNGOAA, ACELKAKFCMK.RogueV2Chip, this);
		}
		case ACELKAKFCMK.RogueV2BuildInfo:
			if (FDCENFEAAIJ == null)
			{
				FDCENFEAAIJ = DOIDLKBLDEM.AGKMMNILDEP();
			}
			return new NBBPIEGMGFE(FDCENFEAAIJ.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("RogueV2BuildInfo"), ACELKAKFCMK.RogueV2BuildInfo, this);
		case ACELKAKFCMK.RogueV2Precious:
		{
			if (FDCENFEAAIJ == null)
			{
				FDCENFEAAIJ = DOIDLKBLDEM.AGKMMNILDEP();
			}
			List<uint> list = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.GIIPIIKILGF();
			OIOJHEFIPDM.KJKHOEOBEPE(list.Count == 0);
			return new NBBPIEGMGFE(FDCENFEAAIJ.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("RogueV2Precious"), ACELKAKFCMK.RogueV2Precious, this);
		}
		case ACELKAKFCMK.SupportBuff:
			LODHOPPEKJN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return new NCLFNKNFGHG(OMOOEONMMBO, obj);
		default:
			return null;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_GrpClose");
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MLJPFJFFIIA = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab");
		LEDMAFIMOLA = component.GMBACJEEACH<Button>("m_BtnCloseBg");
		MHCKECCEIAH.DCCGIKDBLPO(LEDMAFIMOLA).onClick = PMFPKGHKKNI;
		DHHLNFGHCFH = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Rogue");
		DOIDLKBLDEM = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_RogueV2");
		OINPCOIMAIF = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Lobby");
		ANDOAMIGFPP = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Guild");
		PCFJJMHJGMH = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Hero");
		BHONGNFMGDN = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_WorldBoss");
		DNNJBKDMCPN = component.GMBACJEEACH<RectTransform>("mTransPlusBuff");
		OMOOEONMMBO = component.GMBACJEEACH<RectTransform>("mTransComBuff");
		EFKFILEIJKL = component.GMBACJEEACH<RectTransform>("mTransGrpTime");
		OIOJHEFIPDM = component.GMBACJEEACH<RectTransform>("m_GrpNone");
		OMBPDPPKGKP = component.GMBACJEEACH<RectTransform>("m_GrpList");
		KBOMLNAKKAE = component.GMBACJEEACH<Text>("mText_TitleText");
		FFOEPFDOJAE = component.GMBACJEEACH<Text>("mTextNone");
		OENKFHGLEEJ = HFAKLOGEFPC;
		HMOPLPGFIJI = (IIIFEDDCEPK)MMCIMBBDCPD.CEGOMBCLFEM;
		List<CDOFBNAEOPG> list = new List<CDOFBNAEOPG>();
		CDOFBNAEOPG cDOFBNAEOPG = default;
		if (HMOPLPGFIJI.HAMLNLPHDEN.Count > 0)
		{
			cDOFBNAEOPG = HMOPLPGFIJI.HAMLNLPHDEN.get_Item(0);
		}
		foreach (CDOFBNAEOPG item in HMOPLPGFIJI.HAMLNLPHDEN)
		{
			if (!item.EPHODNLCHGK)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			cDOFBNAEOPG = list.get_Item(0);
			if (list.Count > 1)
			{
				foreach (CDOFBNAEOPG item2 in list)
				{
					KNGNOFMICGF kNGNOFMICGF = new KNGNOFMICGF(MLJPFJFFIIA.AGKMMNILDEP());
					kNGNOFMICGF.PKBKGFGNFBL(item2.JGELOAILFMB);
					MJBLIAGCNFK.EFODBKIKGHK(kNGNOFMICGF, item2.NFFKJPBFJEF);
				}
			}
		}
		MLJPFJFFIIA.KJKHOEOBEPE(MJBLIAGCNFK.PLOJGEPEHHL > 0);
		if (!MFOJJCADFLK.FNGCCMMKDEK(HMOPLPGFIJI.GOLAOIABNFD))
		{
			KBOMLNAKKAE.text = HMOPLPGFIJI.GOLAOIABNFD;
		}
		else if (MJBLIAGCNFK.PLOJGEPEHHL == 0 && !MFOJJCADFLK.FNGCCMMKDEK(cDOFBNAEOPG.JGELOAILFMB))
		{
			KBOMLNAKKAE.text = cDOFBNAEOPG.JGELOAILFMB;
		}
		GGBHAMCGNKA.LPJIKLHNGFA(PAJLEMDGHCA);
		if (MJBLIAGCNFK.PLOJGEPEHHL > 0)
		{
			MJBLIAGCNFK.CPJBEGADIPP();
			MJBLIAGCNFK.LFGFNNMLBCC(JANJCJEIHJC);
			MJBLIAGCNFK.MLOGMAKDOEA(cDOFBNAEOPG.NFFKJPBFJEF);
		}
		else
		{
			JANJCJEIHJC(ACELKAKFCMK.None, cDOFBNAEOPG.NFFKJPBFJEF);
		}
	}

	private void PNOIGEDOIFF()
	{
	}

	private void JANJCJEIHJC(ACELKAKFCMK NLAPLMOGJLC, ACELKAKFCMK MBJFDNPFFDM)
	{
		OMBPDPPKGKP.KJKHOEOBEPE(LFALJOKFAAA.MCIBBIEGLAJ(MBJFDNPFFDM));
		OIOJHEFIPDM.KJKHOEOBEPE(!LFALJOKFAAA.MCIBBIEGLAJ(MBJFDNPFFDM));
		DHHLNFGHCFH.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.RogueSuit || MBJFDNPFFDM == ACELKAKFCMK.RogueChip);
		DOIDLKBLDEM.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.RogueV2Chip || MBJFDNPFFDM == ACELKAKFCMK.RogueV2BuildInfo || MBJFDNPFFDM == ACELKAKFCMK.RogueV2Precious);
		OINPCOIMAIF.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.Lobby);
		ANDOAMIGFPP.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.GuildBoss);
		PCFJJMHJGMH.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.HeroMode);
		DNNJBKDMCPN.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.Expand);
		OMOOEONMMBO.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.Weather || MBJFDNPFFDM == ACELKAKFCMK.SpecialBuff || MBJFDNPFFDM == ACELKAKFCMK.SupportBuff);
		EFKFILEIJKL.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.Lobby);
		BHONGNFMGDN.KJKHOEOBEPE(MBJFDNPFFDM == ACELKAKFCMK.SpecialBuff);
		GGBHAMCGNKA.CNDBBOIPNFJ(NLAPLMOGJLC, MBJFDNPFFDM);
		DLEHLPLDNBK(MBJFDNPFFDM);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public OCMHIFBHOMD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private new void MHEEICBDOEE()
	{
		MJBLIAGCNFK.GCOIBHGFMOC();
		GGBHAMCGNKA.GCOIBHGFMOC();
		if (JMLAAKFHPLK != null)
		{
			UnityEngine.Object.Destroy(JMLAAKFHPLK.gameObject);
		}
		if (NLJMCNDPNLJ != null)
		{
			UnityEngine.Object.Destroy(NLJMCNDPNLJ.gameObject);
		}
		if (LIKMPCMOIMC != null)
		{
			UnityEngine.Object.Destroy(LIKMPCMOIMC.gameObject);
		}
		if (BMMCPCGOEOD != null)
		{
			UnityEngine.Object.Destroy(BMMCPCGOEOD.gameObject);
		}
		if (LODHOPPEKJN != null)
		{
			UnityEngine.Object.Destroy(LODHOPPEKJN.gameObject);
		}
		if (FDCENFEAAIJ != null)
		{
			UnityEngine.Object.Destroy(FDCENFEAAIJ.gameObject);
		}
	}

	private void ELNDJNFKFON()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		MHEEICBDOEE();
	}

	private void GCGFEILBGDM()
	{
	}
}
