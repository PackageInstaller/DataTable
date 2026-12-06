using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOAEPCGAHPE : GBLPLBHLLMP
{
	[CompilerGenerated]
	private sealed class LJPDEOGCIOO
	{
		public BOAEPCGAHPE _003C_003E4__this;

		public bool isBase;

		public bool isUnlock;

		public bool isGet;

		public Action<MJHJCPICCOD> _003C_003E9__0;

		internal void IOPIKLCJBMM(MJHJCPICCOD commonItem)
		{
			_003C_003E4__this.CFHIPHDPNFF(commonItem, isBase, isUnlock, isGet);
		}

		public LJPDEOGCIOO()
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

	private int GHCOJMKOEPB;

	private int IBDBBODLIML;

	private bool EEMDMIHPKBH = true;

	private int DLDJNOBKMAF;

	private int MCLCJHCMAOK;

	private OKHABBCCACK FOLBNEGFAKJ;

	private int CPEOCHIFMLN = -1;

	private MJHJCPICCOD OMEPAANIMOH;

	private MJHJCPICCOD OEOEAENPJGB;

	private long DFBNGFMIFPP;

	private GBLPLBHLLMP MGBBHPBPDEO;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABFJBFIIGFE;

	private Text MDJHMONOKAJ;

	private Text GAPBBEOBNKF;

	private Text ACGLEOGCEBB;

	private Text CKDJEBDLJBA;

	private GFButton HODGBGKGAPM;

	private GFButton BBFLFFAIFLJ;

	private GFButton FJAFPNNICOK;

	private Image GJMJBJBOALH;

	private SuperGridScrollerController CHEFBCECBOF;

	private Button PPHOJFFLOEO;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild PAMIIGOGPCF;

	private ScrollListChild DAFMOAMKMKH;

	private RectTransform LDEBAOJPBDI;

	private Text LEMECBFMLJF;

	private Animator IIELBLPBLKC;

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as OECCNIENLFO).PKBKGFGNFBL(JFDBEBMJNEE, 1);
		IBDBBODLIML = JFDBEBMJNEE;
		EEMDMIHPKBH = IBDBBODLIML > GHCOJMKOEPB;
		PHAFGBGLBPJ(JFDBEBMJNEE);
		GHCOJMKOEPB = JFDBEBMJNEE;
	}

	private void KGDGPBMKNGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MDKCNBMHKMB(CPEOCHIFMLN);
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<CNDEDCDMLAG>.Instance.CEACAKHIHKN);
		if (Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO != Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB)
		{
			if (Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP < Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH)
			{
				UITweenManager.IHLDOMCGNIF(GJMJBJBOALH, (float)Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH, (float)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH, 0.5f, 1, () =>
				{
					Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP = Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA;
				});
			}
			else
			{
				ENHJEFJOCBK();
			}
		}
		else
		{
			ENHJEFJOCBK();
		}
	}

	private void JPDNIKPEAHJ(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void JFDGPGHLCKL()
	{
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	public void CCCEDIBMMAM()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		CKDJEBDLJBA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShowLV");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Unlock");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		FJAFPNNICOK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Paid");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		CHEFBCECBOF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVList_GrpRightList");
		PPHOJFFLOEO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GetAll");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		PAMIIGOGPCF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_ItemCom");
		DAFMOAMKMKH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_ItemPaid");
		LDEBAOJPBDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecailRewardRoot");
		LEMECBFMLJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExpHint");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1151u, DBKJAAJLLAO);
		Singleton<MessageSystemEx>.Instance.AddListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.AddListener(1184u, CONFGLFGPBC);
	}

	public void EKPALGJNNIE()
	{
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	private void MDKCNBMHKMB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return;
		}
		CPEOCHIFMLN = JFDBEBMJNEE;
		if (JFDBEBMJNEE >= Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO - 2)
		{
			LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		OKHABBCCACK dataById = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + MCLCJHCMAOK);
		if (dataById != null)
		{
			bool mHDDDGAGCPM = dataById.FOIDCGONOKG == 1;
			CKDJEBDLJBA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), $"{MCLCJHCMAOK:D2}");
			if (FOLBNEGFAKJ != null)
			{
				OMEPAANIMOH = MECOOOGCJOH(PAMIIGOGPCF.transform, OMEPAANIMOH, FOLBNEGFAKJ.INIJCFJPPFG, GMBJCDEDILC: true, mHDDDGAGCPM);
				OEOEAENPJGB = MECOOOGCJOH(DAFMOAMKMKH.transform, OEOEAENPJGB, FOLBNEGFAKJ.LCMNOPGILLF, GMBJCDEDILC: false, mHDDDGAGCPM);
			}
		}
	}

	private void DBKJAAJLLAO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<CNDEDCDMLAG>.Instance.CEACAKHIHKN);
		ENHJEFJOCBK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OECCNIENLFO iMBDBDFDNLH = new OECCNIENLFO(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void FJCKNDEFDKB(bool OFMJFDHMOBG)
	{
		OOBMAFNFHCM(OFMJFDHMOBG);
	}

	private void KJPNPFONFML(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void CONFGLFGPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(CHEFBCECBOF == null))
		{
			CHEFBCECBOF.NDHGHLJMJKB = (int)(Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO + 1);
			MDKCNBMHKMB(CPEOCHIFMLN);
			ENHJEFJOCBK();
			CHEFBCECBOF.CHMBEHKCGJE((int)(Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB - 3));
		}
	}

	private void LBAOLIPKPGO(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public BOAEPCGAHPE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = LBAOLIPKPGO;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = KJPNPFONFML;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = JPOLPEHODEC;
		MHCKECCEIAH.DCCGIKDBLPO(FJAFPNNICOK).onClick = JPDNIKPEAHJ;
		CHEFBCECBOF.FNDPOPNPFMI = KFPHNKPNIPP;
		CHEFBCECBOF.PLPAJEHLGFB = IBKHNIKNMJB;
		CHEFBCECBOF.PJLNOJGLAJF += (List<LoopGridViewItem> obj) =>
		{
			PKBHHGBHEAG.IEHPBGPBNPG = 0;
		};
		BKLNOBHICGJ();
	}

	private void CGECMKLPJAO()
	{
		DFBNGFMIFPP = Singleton<CNDEDCDMLAG>.Instance.ONICPOLHFEP;
		ENHJEFJOCBK();
		CHEFBCECBOF.OOBMAFNFHCM();
		CHEFBCECBOF.NDHGHLJMJKB = (int)(Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO + 1);
		BBFLFFAIFLJ.gameObject.SetActive(Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB != Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO);
		int num = (int)Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
		if (num < Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PCMMOEJPPCC)
		{
			num -= 3;
		}
		if (PKBHHGBHEAG.KOPKKHABKOA == GGNNICINCMJ.FristShow || PKBHHGBHEAG.KOPKKHABKOA == GGNNICINCMJ.ClickTab || PKBHHGBHEAG.KOPKKHABKOA == GGNNICINCMJ.LevelUp)
		{
			CHEFBCECBOF.CHMBEHKCGJE(num);
		}
		OEGLCICNAOB oEGLCICNAOB = Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF;
		HODGBGKGAPM.gameObject.JMHGAPHAOEO(oEGLCICNAOB == OEGLCICNAOB.Normal);
		PPHOJFFLOEO.gameObject.JMHGAPHAOEO(Singleton<CNDEDCDMLAG>.Instance.CEACAKHIHKN);
		FJAFPNNICOK.interactable = oEGLCICNAOB == OEGLCICNAOB.Normal;
		ABFJBFIIGFE.gameObject.JMHGAPHAOEO(oEGLCICNAOB == OEGLCICNAOB.Normal);
	}

	public void AKPGFBCHOBE()
	{
	}

	private MJHJCPICCOD MECOOOGCJOH(Transform NMMILDIJDLE, MJHJCPICCOD IIAFALNHEHI, MapField<uint, uint> AGIAEBKPEIM, bool GMBJCDEDILC, bool MHDDDGAGCPM)
	{
		LJPDEOGCIOO CS_0024_003C_003E8__locals15 = new LJPDEOGCIOO();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.isBase = GMBJCDEDILC;
		if (IIAFALNHEHI == null)
		{
			IIAFALNHEHI = new MJHJCPICCOD(NMMILDIJDLE, OCGOGGDCOFE: true);
		}
		CS_0024_003C_003E8__locals15.isUnlock = Singleton<CNDEDCDMLAG>.Instance.FLAKMCGMODO(CS_0024_003C_003E8__locals15.isBase, (uint)MCLCJHCMAOK);
		CS_0024_003C_003E8__locals15.isGet = !Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(CS_0024_003C_003E8__locals15.isBase, (uint)MCLCJHCMAOK);
		foreach (KeyValuePair<uint, uint> item in AGIAEBKPEIM)
		{
			uint key = item.Key;
			uint value = item.Value;
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(key, GCKPICGHAPN: true);
			IIAFALNHEHI.AGBIEHDPONB(oEDJAIAEONJ, (int)value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			IIAFALNHEHI.PPCLPDHBEPJ((MJHJCPICCOD commonItem) =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.CFHIPHDPNFF(commonItem, CS_0024_003C_003E8__locals15.isBase, CS_0024_003C_003E8__locals15.isUnlock, CS_0024_003C_003E8__locals15.isGet);
			});
			IIAFALNHEHI.NEKENOLFAJM(!CS_0024_003C_003E8__locals15.isUnlock);
			IIAFALNHEHI.LIECKMJFODD(CS_0024_003C_003E8__locals15.isUnlock && !CS_0024_003C_003E8__locals15.isGet);
			if (!CS_0024_003C_003E8__locals15.isUnlock)
			{
				IIAFALNHEHI.MMGENNMKPJJ();
			}
			IIAFALNHEHI.EMEKLHGJJBL(MHDDDGAGCPM);
			IIAFALNHEHI.FJMNGEOGJKF(CS_0024_003C_003E8__locals15.isGet);
			IIAFALNHEHI.NKIFDEBDADN(NMBFAHLNFFF: false);
		}
		return IIAFALNHEHI;
	}

	private void JPOLPEHODEC(GameObject PJIBLJBPEAO)
	{
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>();
		PKBHHGBHEAG.EJJLNKCOOKD(dictionary, dictionary2);
		if (Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF == OEGLCICNAOB.Normal)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRegressBpReceiveDialog);
		}
		else if (dictionary.Count > 0 || dictionary2.Count > 0)
		{
			PKBHHGBHEAG.BIKEAGGNKOO = PNNKLEKEGNE.BpOneKey;
			LPNFGIFOKLH.FCILEIKPBAI fCILEIKPBAI = new LPNFGIFOKLH.FCILEIKPBAI
			{
				JGADINCEKHB = new List<LPNFGIFOKLH.FDENLHEFCDH>()
			};
			foreach (KeyValuePair<int, uint> item3 in dictionary)
			{
				LPNFGIFOKLH.FDENLHEFCDH item = new LPNFGIFOKLH.FDENLHEFCDH
				{
					HFECNFHCGGM = item3.Value,
					BAGOAGCKDPI = true,
					CBLHHMLLKCE = item3.Key
				};
				fCILEIKPBAI.JGADINCEKHB.Add(item);
			}
			foreach (KeyValuePair<int, uint> item4 in dictionary2)
			{
				LPNFGIFOKLH.FDENLHEFCDH item2 = new LPNFGIFOKLH.FDENLHEFCDH
				{
					HFECNFHCGGM = item4.Value,
					BAGOAGCKDPI = false,
					CBLHHMLLKCE = item4.Key
				};
				fCILEIKPBAI.JGADINCEKHB.Add(item2);
			}
			fCILEIKPBAI.EKNGGLBKLLF = MPOCKPGKCOG;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonRewardBoxDialog, fCILEIKPBAI);
		}
		else
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF, Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB, HBDLCJFLECG.GetTypeAll);
		}
	}

	private void CFHIPHDPNFF(MJHJCPICCOD KDHJIKGODKG, bool GMBJCDEDILC, bool FGHPJNKLJLD, bool FJGDAJNAHEN)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ);
		if (!FGHPJNKLJLD || FJGDAJNAHEN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(KDHJIKGODKG.JPCDKDEOKMG, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)KDHJIKGODKG.BDAJNBJMNKM(), null, LEOJMAMPPDH: true);
		}
		else if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
		{
			LPNFGIFOKLH.FCILEIKPBAI fCILEIKPBAI = new LPNFGIFOKLH.FCILEIKPBAI
			{
				JGADINCEKHB = new List<LPNFGIFOKLH.FDENLHEFCDH>
				{
					new LPNFGIFOKLH.FDENLHEFCDH
					{
						HFECNFHCGGM = KDHJIKGODKG.JPCDKDEOKMG.IHCHOJFOAAJ,
						BAGOAGCKDPI = GMBJCDEDILC,
						CBLHHMLLKCE = MCLCJHCMAOK
					}
				},
				EKNGGLBKLLF = CNDEDCDMLAG.GFBLANFBDCP
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonRewardBoxDialog, fCILEIKPBAI);
		}
		else if (GMBJCDEDILC)
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(OEGLCICNAOB.Normal, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone);
		}
		else
		{
			Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone);
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1151u, DBKJAAJLLAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1183u, KGDGPBMKNGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1184u, CONFGLFGPBC);
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	public void OOBMAFNFHCM(bool DBBDAAEOGJN)
	{
		CGECMKLPJAO();
	}

	private void MPOCKPGKCOG(List<LPNFGIFOKLH.ONMNEJFKIOG> JPFCMHEDDEJ)
	{
		BFNGAIJDAAE bFNGAIJDAAE = new BFNGAIJDAAE();
		bFNGAIJDAAE.BPFEPODOAGF = Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
		bFNGAIJDAAE.JGPLIONLMGG = HBDLCJFLECG.GetTypeAll;
		foreach (LPNFGIFOKLH.ONMNEJFKIOG item2 in JPFCMHEDDEJ)
		{
			KOBCEEDIILF kOBCEEDIILF = new KOBCEEDIILF();
			uint[] aAEFJDFEPPA = item2.AAEFJDFEPPA;
			foreach (uint item in aAEFJDFEPPA)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item);
			}
			if (item2.BAGOAGCKDPI)
			{
				bFNGAIJDAAE.DJNBHOBFNNP.Add((uint)item2.CBLHHMLLKCE, kOBCEEDIILF);
			}
			else
			{
				bFNGAIJDAAE.MGLGBMPGPFO.Add((uint)item2.CBLHHMLLKCE, kOBCEEDIILF);
			}
		}
		Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(bFNGAIJDAAE);
	}

	private void PHAFGBGLBPJ(int JFDBEBMJNEE)
	{
		int num = 0;
		num = (PKBHHGBHEAG.DFOKDAMPGLB = ((!EEMDMIHPKBH) ? (IBDBBODLIML + JDDFHDLEILD.transform.childCount - 1) : IBDBBODLIML));
		FOLBNEGFAKJ = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + num, ignoreEmpty: true);
		while ((FOLBNEGFAKJ == null || (FOLBNEGFAKJ != null && FOLBNEGFAKJ.PAPJDGEPNMB == 1)) && num <= Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			num++;
			FOLBNEGFAKJ = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + num);
		}
		MCLCJHCMAOK = num;
		if (MCLCJHCMAOK > Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			MCLCJHCMAOK = (int)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO;
			FOLBNEGFAKJ = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + MCLCJHCMAOK, ignoreEmpty: true);
		}
		LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MDKCNBMHKMB(JFDBEBMJNEE);
	}

	public void LKOLLIOIEBI()
	{
		if (MDJHMONOKAJ != null && !HNPDKPBBNJF.HKAJBNMPFNJ(MDJHMONOKAJ))
		{
			string text = NJLJGIPKOMP.DPNHHMCGAOC(DFBNGFMIFPP);
			if (text == "")
			{
				MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(192120);
			}
			else
			{
				MDJHMONOKAJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192026), text);
			}
		}
	}

	private void ENHJEFJOCBK()
	{
		ACGLEOGCEBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ACGLEOGCEBB.text = "<color=#F0AF14>" + Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA + "</color>/" + Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		GJMJBJBOALH.fillAmount = (float)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB == Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			ACGLEOGCEBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			GJMJBJBOALH.fillAmount = 1f;
		}
		if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB != 0)
		{
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB:D2}";
		}
		else
		{
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
		}
		Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP = Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA;
	}
}
