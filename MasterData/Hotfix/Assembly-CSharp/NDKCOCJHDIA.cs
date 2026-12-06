using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDKCOCJHDIA
{
	[CompilerGenerated]
	private sealed class OLNOEJPJIAE
	{
		public NDKCOCJHDIA _003C_003E4__this;

		public bool isDisable;

		public LDLDDKKCPLH data;

		internal void AHJGIHDPLNG(GameObject go)
		{
			if (_003C_003E4__this.OHPBGKHMLLJ || _003C_003E4__this.ODECJLMEHOH)
			{
				KHLHEMECDPM kHLHEMECDPM = data.NDNLKANMBJF();
				if (kHLHEMECDPM != null && !string.IsNullOrEmpty(kHLHEMECDPM.HJANMMINPGN))
				{
					NLMJDPDDGON.HPFLJPDNFOK(kHLHEMECDPM.LOFOELMBDBM.EFBNCCHMFCE, kHLHEMECDPM.HJANMMINPGN, kHLHEMECDPM.JNKJGPLPKNN.EFBNCCHMFCE, kHLHEMECDPM.LLHOLOLDGHL, kHLHEMECDPM);
					return;
				}
				string text = _003C_003E4__this.JPCDKDEOKMG.HJANMMINPGN;
				if (string.IsNullOrEmpty(text) && _003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP != 0 && HOMJKCMHFCE.OMFPOKKFHHO(_003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP) != null)
				{
					text = HOMJKCMHFCE.OMFPOKKFHHO(_003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP).HJANMMINPGN;
				}
				NLMJDPDDGON.KKHPDLHPCMD(_003C_003E4__this.JPCDKDEOKMG.LOFOELMBDBM, text, _003C_003E4__this.JPCDKDEOKMG.JNKJGPLPKNN, _003C_003E4__this.JPCDKDEOKMG.LLHOLOLDGHL, HOMJKCMHFCE.OMFPOKKFHHO(_003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP, GCKPICGHAPN: true));
			}
			else
			{
				MNFAIDGAPKG.CIFHNBGDJJJ cIFHNBGDJJJ = new MNFAIDGAPKG.CIFHNBGDJJJ(_003C_003E4__this.JPCDKDEOKMG, 0L, null, PIENLHHAGHK: true);
				if (_003C_003E4__this.MDGMOALONOI)
				{
					cIFHNBGDJJJ.NIFGFLBFFHI = HOMJKCMHFCE.OEFJKLGKDEC(106309);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, cIFHNBGDJJJ);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, cIFHNBGDJJJ);
				}
			}
		}

		internal void IONALCKIEOG(object o)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetInteger("Lock", (!isDisable) ? 2 : 0);
		}

		public OLNOEJPJIAE()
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

	private LDLDDKKCPLH JPCDKDEOKMG;

	private KHLHEMECDPM LIBJHDKCLGM;

	private int COACHGFPJNP;

	private int KNIPGLDCBLA = -1;

	private bool ODECJLMEHOH;

	private bool MDGMOALONOI;

	private bool OHPBGKHMLLJ;

	private bool PIPNNCAOKHP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text MCKDIJJNMLD;

	private Text AEAEMNGPIFA;

	private Text CODCJAHHAHH;

	private Text MIFDJNKHAEC;

	private Text GKNELALDNGH;

	private Text LDIMAGLOLCN;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild LHOECMMNPEG;

	private ScrollListChild OJDGEMLJDJK;

	private ScrollListChild HFBHELMCPKC;

	private RectTransform CJFGBEHPGAK;

	private RectTransform AIIOHDDPDCC;

	private RectTransform NLFMHDOKNOG;

	private Image GBPKIOJKBPO;

	private RectTransform BIADDINIJDP;

	private Animator KNLOEPNJDIK;

	private Text HHDBLEFEADD;

	private RectTransform MJIKKGJDLLC;

	private RectTransform OLNINAMODGP;

	public void CDLKNDOACBC()
	{
		if (PIPNNCAOKHP)
		{
			MJIKKGJDLLC.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetInteger("Lock", 0);
		}
	}

	public void JKLMJBPAOMM(bool IDJOLHPECMD)
	{
		CJFGBEHPGAK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public NDKCOCJHDIA(Transform NMMILDIJDLE)
	{
		string oICLNGFHCKK = "StoreExchange/Btn_StoreChainGiftItem.prefab";
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false), NMMILDIJDLE);
		MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CAHJGFAJPKN()
	{
		if (PIPNNCAOKHP)
		{
			MJIKKGJDLLC.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetInteger("Lock", 1);
			PIPNNCAOKHP = false;
		}
	}

	public void PKBKGFGNFBL(LDLDDKKCPLH DMLAAAJAFLL, int JFDBEBMJNEE, int DDAKIDKHABM)
	{
		OLNOEJPJIAE CS_0024_003C_003E8__locals29 = new OLNOEJPJIAE();
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		CS_0024_003C_003E8__locals29.data = DMLAAAJAFLL;
		if (CS_0024_003C_003E8__locals29.data == null)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		bool flag = JPCDKDEOKMG != null && KNIPGLDCBLA != DDAKIDKHABM;
		JPCDKDEOKMG = CS_0024_003C_003E8__locals29.data;
		COACHGFPJNP = JFDBEBMJNEE;
		KNIPGLDCBLA = DDAKIDKHABM;
		LIBJHDKCLGM = CS_0024_003C_003E8__locals29.data.NDNLKANMBJF();
		DCLHIBHKHKB.text = LIBJHDKCLGM.LOFOELMBDBM.EFBNCCHMFCE;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.EMJCDDCPJAH(CS_0024_003C_003E8__locals29.data.HJANMMINPGN);
		NLFMHDOKNOG.KJKHOEOBEPE(LIBJHDKCLGM.ECCLNGMKJJM == 3);
		if (LIBJHDKCLGM.ECCLNGMKJJM == 3)
		{
			uint num = uint.Parse(LIBJHDKCLGM.AJNEJEFJBCG[0]);
			if (LIBJHDKCLGM.LCHJEDDDPLP == 0)
			{
				OverseaManager.StoreInfoOversea storeInfoOversea = CS_0024_003C_003E8__locals29.data.GKENPJEOBPA();
				if (storeInfoOversea != null)
				{
					ALECGJNLLNK.text = storeInfoOversea.displayPrice;
				}
				else
				{
					ALECGJNLLNK.text = CS_0024_003C_003E8__locals29.data.KNGMDNBHOLK();
				}
				HHDBLEFEADD.text = CS_0024_003C_003E8__locals29.data.NPAELKKBLIA();
			}
			else
			{
				ALECGJNLLNK.text = num.ToString();
				HHDBLEFEADD.text = LIBJHDKCLGM.IAFBGHFNOMM.ToString();
			}
			HHDBLEFEADD.KJKHOEOBEPE(JLDANEKNAAH: true);
			double num2 = num / LIBJHDKCLGM.IAFBGHFNOMM;
			MCKDIJJNMLD.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(106310L).NHIJNFCHPLL), (num2 * 10.0).ToString("0.0"));
		}
		else
		{
			if (LIBJHDKCLGM.LCHJEDDDPLP == 0)
			{
				ALECGJNLLNK.text = CS_0024_003C_003E8__locals29.data.NPAELKKBLIA();
			}
			else
			{
				ALECGJNLLNK.text = LIBJHDKCLGM.IAFBGHFNOMM.ToString();
			}
			HHDBLEFEADD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MDGMOALONOI = JFDBEBMJNEE > DDAKIDKHABM;
		OHPBGKHMLLJ = JFDBEBMJNEE < DDAKIDKHABM;
		ODECJLMEHOH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= JPCDKDEOKMG.DPNEGCDHJHI;
		CS_0024_003C_003E8__locals29.isDisable = MDGMOALONOI || OHPBGKHMLLJ || ODECJLMEHOH;
		if (OHPBGKHMLLJ)
		{
			MJIKKGJDLLC.KJKHOEOBEPE(JLDANEKNAAH: false);
			OLNINAMODGP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			MJIKKGJDLLC.KJKHOEOBEPE(MDGMOALONOI || ODECJLMEHOH);
			OLNINAMODGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals29._003C_003E4__this.KNLOEPNJDIK.SetInteger("Lock", (!CS_0024_003C_003E8__locals29.isDisable) ? 2 : 0);
		});
		if ((!CS_0024_003C_003E8__locals29.isDisable & flag) && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UICommonReceivePanel))
		{
			PIPNNCAOKHP = true;
		}
		AIIOHDDPDCC.KJKHOEOBEPE(CS_0024_003C_003E8__locals29.data.PAIJGOBEIGO && !CS_0024_003C_003E8__locals29.isDisable);
		string text = (string.IsNullOrEmpty(LIBJHDKCLGM.NFNPJJKCMFH) ? LIBJHDKCLGM.AGIAEBKPEIM : LIBJHDKCLGM.NFNPJJKCMFH);
		List<ScrollListChild> list = new List<ScrollListChild> { LHOECMMNPEG, OJDGEMLJDJK, HFBHELMCPKC };
		foreach (ScrollListChild item in list)
		{
			item.PNIJEOPHBEE();
		}
		List<MPCAEBJJGFD> list2 = new List<MPCAEBJJGFD>();
		string[] array = text.Substring(0, text.Length - 1).Split(',');
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			string[] array2 = array[num3].Split(':');
			int iMJMMNPMIEH = int.Parse(array2[0]);
			int iNBEPFFJIJG = int.Parse(array2[1]);
			list2.Add(new MPCAEBJJGFD
			{
				IMJMMNPMIEH = iMJMMNPMIEH,
				INBEPFFJIJG = iNBEPFFJIJG
			});
		}
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			MPCAEBJJGFD mPCAEBJJGFD = list2.get_Item(num4);
			if (num4 < list.Count)
			{
				Transform transform = list.get_Item(num4).JBJILGPFMHJ();
				transform.gameObject.SetActive(value: true);
				new MJHJCPICCOD(transform).OEFDOBHINHI((uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, 0L);
			}
		}
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals29._003C_003E4__this.OHPBGKHMLLJ || CS_0024_003C_003E8__locals29._003C_003E4__this.ODECJLMEHOH)
			{
				KHLHEMECDPM kHLHEMECDPM = CS_0024_003C_003E8__locals29.data.NDNLKANMBJF();
				if (kHLHEMECDPM != null && !string.IsNullOrEmpty(kHLHEMECDPM.HJANMMINPGN))
				{
					NLMJDPDDGON.HPFLJPDNFOK(kHLHEMECDPM.LOFOELMBDBM.EFBNCCHMFCE, kHLHEMECDPM.HJANMMINPGN, kHLHEMECDPM.JNKJGPLPKNN.EFBNCCHMFCE, kHLHEMECDPM.LLHOLOLDGHL, kHLHEMECDPM);
				}
				else
				{
					string text2 = CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.HJANMMINPGN;
					if (string.IsNullOrEmpty(text2) && CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP != 0 && HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP) != null)
					{
						text2 = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP).HJANMMINPGN;
					}
					NLMJDPDDGON.KKHPDLHPCMD(CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.LOFOELMBDBM, text2, CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.JNKJGPLPKNN, CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.LLHOLOLDGHL, HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG.PMPFKPHJBBP, GCKPICGHAPN: true));
				}
			}
			else
			{
				MNFAIDGAPKG.CIFHNBGDJJJ cIFHNBGDJJJ = new MNFAIDGAPKG.CIFHNBGDJJJ(CS_0024_003C_003E8__locals29._003C_003E4__this.JPCDKDEOKMG, 0L, null, PIENLHHAGHK: true);
				if (CS_0024_003C_003E8__locals29._003C_003E4__this.MDGMOALONOI)
				{
					cIFHNBGDJJJ.NIFGFLBFFHI = HOMJKCMHFCE.OEFJKLGKDEC(106309);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, cIFHNBGDJJJ);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, cIFHNBGDJJJ);
				}
			}
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GKNELALDNGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_2");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		LHOECMMNPEG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ImgItem1");
		OJDGEMLJDJK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ImgItem2");
		HFBHELMCPKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ImgItem3");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		AIIOHDDPDCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRecommend");
		NLFMHDOKNOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HHDBLEFEADD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount_2");
		MJIKKGJDLLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock1");
		OLNINAMODGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNone");
	}

	public void Update()
	{
		bool flag = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= JPCDKDEOKMG.DPNEGCDHJHI;
		if (ODECJLMEHOH != flag)
		{
			PKBKGFGNFBL(JPCDKDEOKMG, COACHGFPJNP, KNIPGLDCBLA);
		}
		ODECJLMEHOH = flag;
	}
}
