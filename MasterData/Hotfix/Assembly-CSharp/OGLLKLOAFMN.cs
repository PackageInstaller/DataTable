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

public class OGLLKLOAFMN : EHKDLBMHLFP
{
	private long ONKALIGICOJ;

	private uint JDELLKJPCJH;

	private List<uint> ONCNLGHBIDL = new List<uint>();

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private static readonly int KEAKGEEDIAJ = Animator.StringToHash("InfoChange");

	private uint DFHAEBGANPD;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private List<LBEJEGJLOIO> HGKJJODBDFJ = new List<LBEJEGJLOIO>();

	private List<OHCGPEBNNDP> GOFEHDHDGLO = new List<OHCGPEBNNDP>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LLPGKNLCPBO;

	private RectTransform GKDDENBLEGI;

	private RectTransform NNHFPDCPLPF;

	private Text MNPGFBDPMJC;

	private Text MDPHBEDHNFI;

	private Text BBJIHLLIGCI;

	private Text DAHMOOJFHIJ;

	private Image JLAOPHIJGLJ;

	private Image MFAHPGLGMLI;

	private Animator IIELBLPBLKC;

	private SuperGridScrollerController LIPALFIGGCF;

	private Button NMLEDDFACCG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private TextFit EANMNJCIKNF;

	private Text AECIONDGGKJ;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild BNOCANAFELJ;

	private ScrollListChild MLABGDADPNB;

	private ScrollRect CAIECOMPLCA;

	private Image FDICMEEPPGO;

	private Image OAOABINHPBB;

	private RectTransform PKIICNJLGHL;

	private RectTransform OPBNGIABCAH;

	private RectTransform ELKHEIFBIJJ;

	private RectTransform ECLICBCMDPP;

	private Animator IPIKCNCHHGC;

	private RectTransform BIKDNDBOLHC;

	private RectTransform GFGCHPBNPNO;

	private Image JEILPBOPCBA;

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PEFEECLIDJG()
	{
		LIPALFIGGCF.FNDPOPNPFMI = GKLOCCJHCMN;
		LIPALFIGGCF.PLPAJEHLGFB = LONFKADMIAH;
		Singleton<MessageSystemEx>.Instance.AddListener(1421u, MDMLFLPCAMO);
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BNACCIHFDLJ()
	{
		AODKIODEIAG dataById = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(DFHAEBGANPD);
		for (int i = 0; i < dataById.JFHGPAIMHEA.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.JFHGPAIMHEA[i];
			OHCGPEBNNDP oHCGPEBNNDP = new OHCGPEBNNDP(BNOCANAFELJ.GHHMGPGKEBD());
			oHCGPEBNNDP.PKBKGFGNFBL(iHCHOJFOAAJ);
			GOFEHDHDGLO.Add(oHCGPEBNNDP);
		}
	}

	private void FGNAEAMHKMI(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	[CompilerGenerated]
	private void OLDEGOFNKFI(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() == this)
			{
				ALPCPMDCBMP((int)DFHAEBGANPD);
				NNHFPDCPLPF.gameObject.SetActive(value: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(1422u, this);
			}
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PEFEECLIDJG();
		PKBKGFGNFBL();
		OJEBPCEDGBL();
		PPLLHILLAJP();
	}

	private void JDDOIGCDHFD()
	{
		for (int i = 0; i < HGKJJODBDFJ.Count; i++)
		{
			LBEJEGJLOIO lBEJEGJLOIO = HGKJJODBDFJ.get_Item(i);
			lBEJEGJLOIO.GHFBIPNAGJM(lBEJEGJLOIO.BLPHMPLFDJN() != DFHAEBGANPD);
			lBEJEGJLOIO.MAIFJPCNBGP();
		}
	}

	protected override long DMOHGDOLALP()
	{
		return ONKALIGICOJ;
	}

	protected override void FALCDMCOLAO()
	{
		ONCNLGHBIDL.Clear();
		FFOIIHJFIBC();
		OOGCGBKHKNN();
		JGHBAICNNJL();
		FHFFPEKHGMJ();
		base.FALCDMCOLAO();
	}

	private void PKBKGFGNFBL()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.LONBGCLCHFM.GetDataById(JDELLKJPCJH).NEFEJDJNENA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint item = repeatedField[i];
			ONCNLGHBIDL.Add(item);
		}
		LIPALFIGGCF.NDHGHLJMJKB = ONCNLGHBIDL.Count;
		LIPALFIGGCF.OOBMAFNFHCM();
	}

	private void DODBIFONNGP()
	{
		bool activeSelf = NNHFPDCPLPF.gameObject.activeSelf;
		IPIKCNCHHGC.SetBool(GGKJCGLJEKO, !activeSelf);
		for (int i = 0; i < GOFEHDHDGLO.Count; i++)
		{
			GOFEHDHDGLO.get_Item(i).DDENIJADGMB();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ALPCPMDCBMP((int)DFHAEBGANPD);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = FHFNGGGOEKD;
		MHCKECCEIAH.DCCGIKDBLPO(PKIICNJLGHL).onClick = PBLCOEJHDJB;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = CFGCMHLILLK;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FGNAEAMHKMI;
	}

	private void MDMLFLPCAMO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint aMABELLALMJ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		IIELBLPBLKC.SetTrigger(GGKJCGLJEKO);
		ALPCPMDCBMP((int)aMABELLALMJ);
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

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<OAFHAKMMDCN>.Instance.CLINNMFEKDI(DFHAEBGANPD, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() == this)
					{
						ALPCPMDCBMP((int)DFHAEBGANPD);
						NNHFPDCPLPF.gameObject.SetActive(value: true);
						Singleton<MessageSystemEx>.Instance.SendMessage(1422u, this);
					}
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void PPLLHILLAJP()
	{
		if (Singleton<OAFHAKMMDCN>.Instance.KGJJGCJAIEM < 0)
		{
			ALPCPMDCBMP((int)ONCNLGHBIDL.get_Item(0));
		}
		else
		{
			ALPCPMDCBMP(Singleton<OAFHAKMMDCN>.Instance.KGJJGCJAIEM);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void KBPOFCIDGEE()
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() == this)
		{
			ALPCPMDCBMP((int)DFHAEBGANPD);
			NNHFPDCPLPF.gameObject.SetActive(value: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(1422u, this);
		}
	}

	private unsafe void CFGCMHLILLK(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((short)Unsafe.Read<object>(unchecked((void*)7))))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ <= 1)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Unknown opcode: 0xB0*/;
	}

	private void PBLCOEJHDJB(GameObject PJIBLJBPEAO)
	{
		LLPGKNLCPBO.gameObject.SetActive(!LLPGKNLCPBO.gameObject.activeSelf);
		NNHFPDCPLPF.gameObject.SetActive(!NNHFPDCPLPF.gameObject.activeSelf);
		IIELBLPBLKC.SetTrigger(KEAKGEEDIAJ);
		DODBIFONNGP();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		LBEJEGJLOIO lBEJEGJLOIO = new LBEJEGJLOIO(BPNAMLNEDMJ.transform);
		HGKJJODBDFJ.Add(lBEJEGJLOIO);
		BPNAMLNEDMJ.DMLAAAJAFLL = lBEJEGJLOIO;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LLPGKNLCPBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ongoing");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		NNHFPDCPLPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complished");
		MNPGFBDPMJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chr");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BBJIHLLIGCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title1");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		MFAHPGLGMLI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Sign");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		LIPALFIGGCF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVList_GrpList");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Info");
		AECIONDGGKJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info1");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		BNOCANAFELJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpAccessList");
		MLABGDADPNB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content1");
		CAIECOMPLCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		FDICMEEPPGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Bg");
		OAOABINHPBB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Bg1");
		PKIICNJLGHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Switch");
		OPBNGIABCAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReply");
		ELKHEIFBIJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMission");
		ECLICBCMDPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recived");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Switch");
		BIKDNDBOLHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvatar");
		GFGCHPBNPNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinAvatar");
		JEILPBOPCBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinAvatar");
	}

	private void LONFKADMIAH(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		uint iHCHOJFOAAJ = ONCNLGHBIDL.get_Item(AJHOHMNKFJH);
		LBEJEGJLOIO lBEJEGJLOIO = (LBEJEGJLOIO)MHKAFCPGLBK.DMLAAAJAFLL;
		lBEJEGJLOIO.PKBKGFGNFBL(iHCHOJFOAAJ, AJHOHMNKFJH == ONCNLGHBIDL.Count - 1, JDELLKJPCJH);
		lBEJEGJLOIO.GHFBIPNAGJM(lBEJEGJLOIO.BLPHMPLFDJN() != DFHAEBGANPD);
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1421u, MDMLFLPCAMO);
	}

	private void OKCIDFPCPOB()
	{
		MLABGDADPNB.transform.localPosition = Vector3.zero;
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(DFHAEBGANPD).NLDIEBOKMDP);
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(MLABGDADPNB.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI((uint)list.get_Item(i).IMJMMNPMIEH, list.get_Item(i).INBEPFFJIJG, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
	}

	private void OOGCGBKHKNN()
	{
		for (int num = GOFEHDHDGLO.Count - 1; num >= 0; num--)
		{
			GOFEHDHDGLO.get_Item(num).MHEEICBDOEE();
		}
		GOFEHDHDGLO.Clear();
	}

	private void JGHBAICNNJL()
	{
		for (int num = HGKJJODBDFJ.Count - 1; num >= 0; num--)
		{
			HGKJJODBDFJ.get_Item(num).MHEEICBDOEE();
		}
		HGKJJODBDFJ.Clear();
	}

	public OGLLKLOAFMN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			KMLKAKGBHCJ kMLKAKGBHCJ = (KMLKAKGBHCJ)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = kMLKAKGBHCJ.HADLJHNHFNC;
			ONKALIGICOJ = kMLKAKGBHCJ.ONICPOLHFEP;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void ALPCPMDCBMP(int AMABELLALMJ)
	{
		Singleton<OAFHAKMMDCN>.Instance.KGJJGCJAIEM = AMABELLALMJ;
		DFHAEBGANPD = (uint)AMABELLALMJ;
		CAIECOMPLCA.verticalNormalizedPosition = 1f;
		Singleton<OAFHAKMMDCN>.Instance.LJJGBDOMKJG(JDELLKJPCJH, DFHAEBGANPD);
		JDDOIGCDHFD();
		AODKIODEIAG dataById = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(DFHAEBGANPD);
		EANMNJCIKNF.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.IALEONHLMBI);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JPLNIBLBCOI);
		MNPGFBDPMJC.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		BIKDNDBOLHC.KJKHOEOBEPE(JLDANEKNAAH: false);
		GFGCHPBNPNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (dataById.NMFABOJBEAO != string.Empty)
		{
			GFGCHPBNPNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			JEILPBOPCBA.sprite = APCFNMEIDEM.CEDEKFNOHFJ(dataById.NMFABOJBEAO);
		}
		else
		{
			BIKDNDBOLHC.KJKHOEOBEPE(JLDANEKNAAH: true);
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.CEDEKFNOHFJ(dataById.OHLLIMACAID);
		}
		OOGCGBKHKNN();
		BNACCIHFDLJ();
		FFOIIHJFIBC();
		OKCIDFPCPOB();
		bool flag = Singleton<OAFHAKMMDCN>.Instance.DLCODAEPGOI(DFHAEBGANPD);
		bool flag2 = Singleton<OAFHAKMMDCN>.Instance.PDMMNBBILFB(DFHAEBGANPD);
		if (flag2)
		{
			NMLEDDFACCG.transform.parent.gameObject.SetActive(value: false);
			ECLICBCMDPP.gameObject.SetActive(value: true);
		}
		else
		{
			NMLEDDFACCG.transform.parent.gameObject.SetActive(flag);
			ECLICBCMDPP.gameObject.SetActive(value: false);
		}
		GKDDENBLEGI.gameObject.SetActive(!flag);
		LLPGKNLCPBO.gameObject.SetActive(!flag2);
		NNHFPDCPLPF.gameObject.SetActive(flag2);
		PKIICNJLGHL.gameObject.SetActive(flag2);
		DODBIFONNGP();
		AECIONDGGKJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JBCBCEFCIMI);
		BBJIHLLIGCI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.AFCIHDJEGDC);
		DAHMOOJFHIJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CJADEOHLBJK);
		OHACBPLNIHN oHACBPLNIHN = new OHACBPLNIHN(dataById.GFENACAENJO, 0u, 1u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.WishLog, null, oHACBPLNIHN);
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
}
