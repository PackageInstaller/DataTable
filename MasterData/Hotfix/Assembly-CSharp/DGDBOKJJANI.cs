using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DGDBOKJJANI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JANNKCPLNDB
	{
		public DGDBOKJJANI _003C_003E4__this;

		public MAILIGGMICF playerData;

		public JANNKCPLNDB()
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

		internal void MKANFGKHCMJ(string s, Object o, object arg3)
		{
			if (o != null)
			{
				_003C_003E4__this.MPKNKOHEBDC = (GameObject)o;
				GFSpineUI component = _003C_003E4__this.MPKNKOHEBDC.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				SkeletonGraphic component2 = _003C_003E4__this.MPKNKOHEBDC.GetComponent<SkeletonGraphic>();
				if ((bool)component2)
				{
					component2.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(playerData.HKABJEGPDIO) ? "default" : playerData.HKABJEGPDIO);
					component2.Initialize(overwrite: true);
				}
				component.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
				MHCKECCEIAH.CDGBJPIFIIN(_003C_003E4__this.MPKNKOHEBDC, _003C_003E4__this.KDNGDCHEIHO.gameObject);
			}
		}
	}

	private PGBHGMCMELG IEHJGDFOIFB;

	private bool BMCFMHIODMP;

	private GameObject MPKNKOHEBDC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button KOAFIKLDLFD;

	private Button OIGMNCDGCGA;

	private Image FDDLDACIDGD;

	private Text ALECGJNLLNK;

	private RectTransform NCADDPDPBJK;

	private RectTransform ENKBDMKNPLC;

	private RectTransform KDNGDCHEIHO;

	private Text DCLHIBHKHKB;

	private RectTransform JCJMIEOKEAI;

	private Text KMHNCLFGFCE;

	private Text GHPKNKCOMNF;

	private Text KADOAFBFPNH;

	private RectTransform HFIFOOHKIBM;

	private ScrollListChild BEABFPADPHP;

	private Text BAFADPFODIL;

	private GFButton JIDEFFKBLJA;

	private Text MDPHBEDHNFI;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform BHNFPHEOOOF;

	private void FBPAOGFHBPE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyShootBuyDialog);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public DGDBOKJJANI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as PGBHGMCMELG;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KOAFIKLDLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLeft");
		OIGMNCDGCGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRight");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NCADDPDPBJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GunSpine");
		ENKBDMKNPLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chapter");
		KDNGDCHEIHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineChr");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JCJMIEOKEAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hp");
		KMHNCLFGFCE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShootSpeed");
		GHPKNKCOMNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MoveSpeed");
		KADOAFBFPNH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attack");
		HFIFOOHKIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute");
		BEABFPADPHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Chapter");
		BAFADPFODIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterBuy");
		JIDEFFKBLJA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CostItem");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		BHNFPHEOOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Have");
	}

	private void HFMAGMNKDOP(GameObject PJIBLJBPEAO)
	{
		uint num = 0u;
		num = ((IEHJGDFOIFB.JPGEEKBDADE != ENPFCNDIMII.Gun) ? LKPKEOCIFAI.EBHOKKADIEN.GetDataById(IEHJGDFOIFB.BJHIGAPDGBP).LGIBKMJCLAD.First().Key : LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(IEHJGDFOIFB.BJHIGAPDGBP).LGIBKMJCLAD.First().Key);
		NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(num, GCKPICGHAPN: true), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void JDJNJAKOPIP(GameObject PJIBLJBPEAO)
	{
		if (!BMCFMHIODMP)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(252007));
			return;
		}
		MODIPILGDDB kBNNPFBJMDN = ((IEHJGDFOIFB.JPGEEKBDADE != ENPFCNDIMII.Gun) ? MODIPILGDDB.PayStage : MODIPILGDDB.PayGun);
		Singleton<BFCFEOIOHLE>.Instance.EHCDGPHLPLH(Singleton<BMDIPEFJKEB>.Instance.CNOHJEEMEFI, kBNNPFBJMDN, IEHJGDFOIFB.BJHIGAPDGBP, (int code) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyShootBuyDialog);
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(KOAFIKLDLFD).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(OIGMNCDGCGA).onClick = JDJNJAKOPIP;
		MHCKECCEIAH.DCCGIKDBLPO(JIDEFFKBLJA).onClick = HFMAGMNKDOP;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LOGBAKNKMNM()
	{
		AEJKHIPKDNJ.gameObject.JMHGAPHAOEO(!IEHJGDFOIFB.OBIJECNIPDF);
		BHNFPHEOOOF.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.OBIJECNIPDF);
		MDPHBEDHNFI.text = (IEHJGDFOIFB.OBIJECNIPDF ? HOMJKCMHFCE.OEFJKLGKDEC(800017) : HOMJKCMHFCE.OEFJKLGKDEC(800006));
		NCADDPDPBJK.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.JPGEEKBDADE == ENPFCNDIMII.Gun);
		ENKBDMKNPLC.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.JPGEEKBDADE == ENPFCNDIMII.Chapter);
		if (IEHJGDFOIFB.JPGEEKBDADE == ENPFCNDIMII.Gun)
		{
			MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(IEHJGDFOIFB.BJHIGAPDGBP);
			OEMIGOBGELC(dataById);
			DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			JCJMIEOKEAI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			for (int i = 0; i < dataById.FNLEFMLEHNK; i++)
			{
				Object.Instantiate(JCJMIEOKEAI, JCJMIEOKEAI.parent).gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			HFIFOOHKIBM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			for (int j = 0; j < dataById.OBMPCABEPHF.Count; j++)
			{
				LuaBindingNew component = Object.Instantiate(HFIFOOHKIBM, HFIFOOHKIBM.parent).GetComponent<LuaBindingNew>();
				Text text = component.GMBACJEEACH<Text>("mText_Attribute");
				Image image = component.GMBACJEEACH<Image>("mImg_Color");
				ICEKBIKCAMH dataById2 = LKPKEOCIFAI.NKGAIFNBNEN.GetDataById(dataById.LCHEENAAGGA[j]);
				text.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				image.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById2.LFPLAOOIIHC);
				component.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			KMHNCLFGFCE.text = dataById.BHPOIKAKNJE.EFBNCCHMFCE;
			GHPKNKCOMNF.text = dataById.GNFKMFKDMGO.EFBNCCHMFCE;
			KADOAFBFPNH.text = dataById.MKDONAPKNPG.EFBNCCHMFCE;
			uint key = dataById.LGIBKMJCLAD.First().Key;
			uint value = dataById.LGIBKMJCLAD.First().Value;
			FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(key);
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(key, MDNIILLFDAD: false, 0L);
			if (num >= value)
			{
				BMCFMHIODMP = true;
				ALECGJNLLNK.text = $"{num}/{value}";
			}
			else
			{
				BMCFMHIODMP = false;
				ALECGJNLLNK.text = $"<color=#FF5E41>{num}</color>/{value}";
			}
		}
		else
		{
			ELEDCBFONGL eLEDCBFONGL = new ELEDCBFONGL(BEABFPADPHP.GHHMGPGKEBD());
			eLEDCBFONGL.PKBKGFGNFBL(IEHJGDFOIFB.BJHIGAPDGBP, null, IEHJGDFOIFB.JGHOMMNALCB, AKJFLNJEBCF: true);
			eLEDCBFONGL.GHFBIPNAGJM(JJBLGHEKMCD: false);
			JBHMEOLFPDG dataById3 = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(IEHJGDFOIFB.BJHIGAPDGBP);
			BAFADPFODIL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800007), dataById3.MOLMKCBPIAH.EFBNCCHMFCE);
			uint key2 = dataById3.LGIBKMJCLAD.First().Key;
			uint value2 = dataById3.LGIBKMJCLAD.First().Value;
			FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(key2);
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(key2, MDNIILLFDAD: false, 0L);
			if (num2 >= value2)
			{
				BMCFMHIODMP = true;
				ALECGJNLLNK.text = $"{num2}/{value2}";
			}
			else
			{
				BMCFMHIODMP = false;
				ALECGJNLLNK.text = $"<color=#FF5E41>{num2}</color>/{value2}";
			}
		}
	}

	private void OEMIGOBGELC(MAILIGGMICF IOMJJOIODFH)
	{
		JANNKCPLNDB CS_0024_003C_003E8__locals10 = new JANNKCPLNDB();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.playerData = IOMJJOIODFH;
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals10.playerData.ENLMGGLOEFO, (string s, Object o, object arg3) =>
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.MPKNKOHEBDC = (GameObject)o;
				GFSpineUI component = CS_0024_003C_003E8__locals10._003C_003E4__this.MPKNKOHEBDC.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				SkeletonGraphic component2 = CS_0024_003C_003E8__locals10._003C_003E4__this.MPKNKOHEBDC.GetComponent<SkeletonGraphic>();
				if ((bool)component2)
				{
					component2.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals10.playerData.HKABJEGPDIO) ? "default" : CS_0024_003C_003E8__locals10.playerData.HKABJEGPDIO);
					component2.Initialize(overwrite: true);
				}
				component.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
				MHCKECCEIAH.CDGBJPIFIIN(CS_0024_003C_003E8__locals10._003C_003E4__this.MPKNKOHEBDC, CS_0024_003C_003E8__locals10._003C_003E4__this.KDNGDCHEIHO.gameObject);
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MPKNKOHEBDC);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LOGBAKNKMNM();
	}
}
