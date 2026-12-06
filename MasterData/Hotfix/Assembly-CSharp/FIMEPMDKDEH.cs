using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIMEPMDKDEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MKCPKDMJPON
	{
		public EAELIEJPMAJ item;

		public FIMEPMDKDEH _003C_003E4__this;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__1;

		public MKCPKDMJPON()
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

		internal void LAGPDEMEJKP()
		{
			_003C_003E4__this.OGALCECGAJI = false;
		}

		internal void MLKIMKIACOL(object obj)
		{
			Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
			LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
			LoungeHelper.MPLBKIPOCNF();
			Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(item.BICOPMKOPIK.IHCHOJFOAAJ);
			LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
			_003C_003E4__this.ALBLAOEAAAC = item;
			_003C_003E4__this.ALBLAOEAAAC.KBHKCIHMBBK(GFDABLKFBKG: true);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.4f, () =>
			{
				_003C_003E4__this.OGALCECGAJI = false;
			});
		}

		internal void NLMKDICBGAJ()
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object obj) =>
			{
				Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
				LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
				LoungeHelper.MPLBKIPOCNF();
				Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(item.BICOPMKOPIK.IHCHOJFOAAJ);
				LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
				_003C_003E4__this.ALBLAOEAAAC = item;
				_003C_003E4__this.ALBLAOEAAAC.KBHKCIHMBBK(GFDABLKFBKG: true);
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.4f, () =>
				{
					_003C_003E4__this.OGALCECGAJI = false;
				});
			});
		}
	}

	private bool OGALCECGAJI;

	private EOICOPLMKAL EPKCNLCKBAA;

	private EAELIEJPMAJ ALBLAOEAAAC;

	private List<EAELIEJPMAJ> JBFGGFOGHIG = new List<EAELIEJPMAJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private GFButton KCJKGAOLOFC;

	private Text DCLHIBHKHKB;

	private ScrollListChild FAALMOIFKAC;

	private TouchPad BHHFJBGELOA;

	private Image GEJDEBKKECA;

	private ScrollRect ODDKEKFADEO;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1980u, CJCELFOMMJN);
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = true;
		foreach (EAELIEJPMAJ item in JBFGGFOGHIG)
		{
			item.MHEEICBDOEE();
		}
		JBFGGFOGHIG.Clear();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME)
		{
			Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = false;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
			{
				Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: true);
			}, Ease.InOutSine);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1980u, CJCELFOMMJN);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void BLNADMDHGNK()
	{
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		if (EPKCNLCKBAA != null && EPKCNLCKBAA.OMPKIALFHKL != Singleton<CBKFICBBIIB>.Instance.LLDAKPCFNLF)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(EPKCNLCKBAA.HALJHAMNNMJ);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			GEJDEBKKECA.color = Singleton<CBKFICBBIIB>.Instance.KFBALINEKEE(dataById.KKGGKKJLEFG);
		}
		uint num = Singleton<CBKFICBBIIB>.Instance.MHEAOAACHEJ();
		HGJGOLEJDJI dataById2 = LKPKEOCIFAI.EDPEDOKNIHC.GetDataById(EPKCNLCKBAA.BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count <= 0)
		{
			return;
		}
		int num2 = 0;
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById2.BJHIGAPDGBP[i];
			LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(num3);
			EAELIEJPMAJ eAELIEJPMAJ = null;
			if (JBFGGFOGHIG.Count > i)
			{
				eAELIEJPMAJ = JBFGGFOGHIG.get_Item(i);
			}
			else
			{
				eAELIEJPMAJ = new EAELIEJPMAJ(FAALMOIFKAC.GHHMGPGKEBD());
				JBFGGFOGHIG.Add(eAELIEJPMAJ);
			}
			eAELIEJPMAJ.BAIMCHGAJMC((EAELIEJPMAJ MDLJCPCEJCM) =>
			{
				KGCDJMMLHPB(MDLJCPCEJCM);
			});
			eAELIEJPMAJ.PKBKGFGNFBL(num3, EPKCNLCKBAA.OMPKIALFHKL);
			if (num == num3)
			{
				num2 = i;
				ALBLAOEAAAC = eAELIEJPMAJ;
				ALBLAOEAAAC.KBHKCIHMBBK(GFDABLKFBKG: true);
			}
		}
		if (num2 == dataById2.BJHIGAPDGBP.Count - 1)
		{
			ODDKEKFADEO.DOVerticalNormalizedPos(0f, 0.3f);
		}
	}

	public FIMEPMDKDEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		KCJKGAOLOFC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Visual");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BHHFJBGELOA = EBPOFLJGDIC.GMBACJEEACH<TouchPad>("mTouchPad_TouchPad");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void KGCDJMMLHPB(EAELIEJPMAJ OIAPNLFMIFI)
	{
		MKCPKDMJPON CS_0024_003C_003E8__locals7 = new MKCPKDMJPON();
		CS_0024_003C_003E8__locals7.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (OGALCECGAJI)
		{
			return;
		}
		if (ALBLAOEAAAC != null)
		{
			ALBLAOEAAAC.KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		OGALCECGAJI = true;
		Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object obj) =>
			{
				Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
				LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
				LoungeHelper.MPLBKIPOCNF();
				Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(CS_0024_003C_003E8__locals7.item.BICOPMKOPIK.IHCHOJFOAAJ);
				LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
				CS_0024_003C_003E8__locals7._003C_003E4__this.ALBLAOEAAAC = CS_0024_003C_003E8__locals7.item;
				CS_0024_003C_003E8__locals7._003C_003E4__this.ALBLAOEAAAC.KBHKCIHMBBK(GFDABLKFBKG: true);
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.4f, () =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.OGALCECGAJI = false;
				});
			});
		});
	}

	private void CJCELFOMMJN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void JBNJBLFMEFK(EAELIEJPMAJ MDLJCPCEJCM)
	{
		KGCDJMMLHPB(MDLJCPCEJCM);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		BLNADMDHGNK();
	}

	public unsafe void EAIELJDFLDI()
	{
		NLHEFBAELJH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
			Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA = false;
			OBBAHOMKLNP();
		});
		MKFMPMFFOLA.HNHNMLLJGOI((GameObject go) =>
		{
			LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
			Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA = false;
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
		});
		KCJKGAOLOFC.HNHNMLLJGOI((GameObject go) =>
		{
			if (/*Error near IL_0004: Stack underflow*/ != /*Error: ldloc 64 (out-of-bounds)*/)
			{
				if (/*Error near IL_0036: Stack underflow*/ > /*Error near IL_0036: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0036: starg 29 (out-of-bounds)*/;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: starg 79 (out-of-bounds)*/;
			if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(float*)4;
			/*Error near IL_0018: Invalid branch target*/;
		});
		BHHFJBGELOA.PointerDownHandler = (PointerEventData eventData) =>
		{
			Singleton<IMKEPHDNLPG>.Instance.CPIKNGNMFGK(eventData);
		};
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = false;
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.PDLJLNELPNK();
		LoungeHelper.OKCIGDAPKMO.enabled = true;
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
		if (Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME)
		{
			Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f);
		}
	}

	protected override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		if (LNNJAJPDCIK)
		{
			LoungeHelper.OKCIGDAPKMO.JMCKOMCKCMH(ENJJOABNCPO: true);
			LoungeHelper.OKCIGDAPKMO.isDebug = false;
			Singleton<CBKFICBBIIB>.Instance.HNAMHMKIOGL = true;
			LoungeHelper.ILNFNOGCAIG(DOPNDNCHIAB: false);
			Singleton<CBKFICBBIIB>.Instance.LKNDMLLFEOM(ONMEDFCHEMJ: false);
		}
	}

	[CompilerGenerated]
	private void IFGPIPOMHKP(GameObject PJIBLJBPEAO)
	{
		LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
		Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA = false;
		OBBAHOMKLNP();
	}
}
