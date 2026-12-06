using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FJPOLKAFHJP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class ECFGKFKGIAI
	{
		[CompilerGenerated]
		private DDJFMGGEOIM FMFOAHGLFEB__BackingField;

		public DDJFMGGEOIM OJKEPGJDCOO
		{
			[CompilerGenerated]
			get
			{
				return FMFOAHGLFEB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FMFOAHGLFEB__BackingField = value;
			}
		}

		public ECFGKFKGIAI(DDJFMGGEOIM GFFOMHGJEHH)
		{
			OJKEPGJDCOO = GFFOMHGJEHH;
		}
	}

	private class LKCPMJHKMBH : global::IEHFMHJIOKH<BLBBEJCIHBF>
	{
		private Text ACHMCPDFFNM;

		private Text AMFPGGLMNAH;

		private Text DCMBJCNLOPN;

		private Image EOAAGAGMPAC;

		private Image MABCNGLGOGO;

		private RectTransform MMCHBCCBLJP;

		private RectTransform GMJGMENDLDL;

		private RectTransform MDJMMBLOMJP;

		private Button NMLEDDFACCG;

		private ScrollListChild FFCNHONAEAN;

		private Action<uint> IIDBKIDFILH;

		private readonly List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

		private string NLNGPFOFACK(uint IDAHIFJIBNO, uint JDDJFLGAFHK)
		{
			if (IDAHIFJIBNO >= JDDJFLGAFHK)
			{
				IDAHIFJIBNO = JDDJFLGAFHK;
				return $"<color=#d7bb69>{IDAHIFJIBNO}/{JDDJFLGAFHK}</color>";
			}
			return $"<color=#8B8B8B>{IDAHIFJIBNO}/{JDDJFLGAFHK}</color>";
		}

		protected override void IBFLLHDMMKE()
		{
			foreach (MJHJCPICCOD item in OEBGDILGMMH)
			{
				item.MHEEICBDOEE();
			}
			base.IBFLLHDMMKE();
		}

		private void MJOIPNPBIKH()
		{
			JPCDKDEOKMG.CIACOGHIOHE();
			IIDBKIDFILH?.Invoke(JPCDKDEOKMG.BADCBGPKNCM.BJHIGAPDGBP);
		}

		private void CNMMCKAONNL()
		{
			foreach (MJHJCPICCOD item2 in OEBGDILGMMH)
			{
				item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			JHCFGJPMEPJ jHCFGJPMEPJ = JPCDKDEOKMG.BADCBGPKNCM.AGIAEBKPEIM;
			int num = jHCFGJPMEPJ.OMLJOLDNBOE.Count - OEBGDILGMMH.Count;
			for (int i = 0; i < num; i++)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(FFCNHONAEAN.AGKMMNILDEP());
				OEBGDILGMMH.Add(item);
			}
			for (int j = 0; j < jHCFGJPMEPJ.OMLJOLDNBOE.Count; j++)
			{
				MJHJCPICCOD mJHJCPICCOD = OEBGDILGMMH.get_Item(j);
				uint num2 = jHCFGJPMEPJ.OMLJOLDNBOE[j];
				uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[j];
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
				mJHJCPICCOD.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}

		public override void OOBMAFNFHCM()
		{
			ACHMCPDFFNM.text = JPCDKDEOKMG.BADCBGPKNCM.LOFOELMBDBM;
			DCMBJCNLOPN.text = JPCDKDEOKMG.BADCBGPKNCM.JNKJGPLPKNN;
			uint num = JPCDKDEOKMG.BADCBGPKNCM.GPBFNMIBNGM;
			uint num2 = JPCDKDEOKMG.BADCBGPKNCM.GEHEJEKGCGI;
			AMFPGGLMNAH.text = NLNGPFOFACK(num, num2);
			float fillAmount = (float)num / (float)num2;
			EOAAGAGMPAC.fillAmount = fillAmount;
			MABCNGLGOGO.fillAmount = fillAmount;
			CNMMCKAONNL();
			IBPIDKMAADA();
		}

		public LKCPMJHKMBH(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
			ACHMCPDFFNM = component.GMBACJEEACH<Text>("mText_Tittle");
			AMFPGGLMNAH = component.GMBACJEEACH<Text>("mText_Progress");
			DCMBJCNLOPN = component.GMBACJEEACH<Text>("mText_Desc");
			EOAAGAGMPAC = component.GMBACJEEACH<Image>("mImage_Progress");
			MABCNGLGOGO = component.GMBACJEEACH<Image>("mImage_ProgressGlow");
			MMCHBCCBLJP = component.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
			GMJGMENDLDL = component.GMBACJEEACH<RectTransform>("mTrans_Finished");
			MDJMMBLOMJP = component.GMBACJEEACH<RectTransform>("mTrans_Receive");
			NMLEDDFACCG = component.GMBACJEEACH<Button>("mBtn_BtnReceive");
			NMLEDDFACCG.onClick.AddListener(MJOIPNPBIKH);
			FFCNHONAEAN = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_CommonItem");
		}

		public void AFGBBFNABCD(Action<uint> EKKHGACDHMG)
		{
			if (JPCDKDEOKMG is CKCHGMELCHC cKCHGMELCHC)
			{
				cKCHGMELCHC.BJPGHFMJBIP(EKKHGACDHMG);
			}
		}

		private void IBPIDKMAADA()
		{
			MMCHBCCBLJP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			MDJMMBLOMJP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			GMJGMENDLDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			bool flag = JPCDKDEOKMG.BADCBGPKNCM.PNPKGJGDIMB;
			bool flag2 = JPCDKDEOKMG.BADCBGPKNCM.CEBFNMDHFAA;
			AMFPGGLMNAH.transform.parent.PLEEIGGKEIJ<CanvasGroup>().alpha = (flag ? 1f : 0.5f);
			if (flag2)
			{
				GMJGMENDLDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			}
			else if (flag)
			{
				MDJMMBLOMJP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			}
			else
			{
				MMCHBCCBLJP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			}
		}
	}

	private Text MDJHMONOKAJ;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private RectTransform FFHPBNJDNHI;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController EHKJCGHNIBD;

	private RectTransform MICLBGHBGIH;

	private Button JPEDFMKLAKP;

	private DDJFMGGEOIM GFFOMHGJEHH;

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDJHMONOKAJ = componentInChildren.GMBACJEEACH<Text>("mText_LastTime");
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = componentInChildren.GMBACJEEACH<Button>("mBtn_Close1");
		FFHPBNJDNHI = componentInChildren.GMBACJEEACH<RectTransform>("mObj_Bg");
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EHKJCGHNIBD = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_MissionList");
		MICLBGHBGIH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_OneKey");
		JPEDFMKLAKP = componentInChildren.GMBACJEEACH<Button>("mBtn_OneKey");
	}

	[CompilerGenerated]
	private void FACCOAHPPCM(uint LMOJOLOLOCJ)
	{
		(GFFOMHGJEHH as GGJOBGPAADJ)?.JDFJOKBIIHK();
		EHKJCGHNIBD.OOBMAFNFHCM();
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		EHKJCGHNIBD.FNDPOPNPFMI = null;
		EHKJCGHNIBD.PLPAJEHLGFB = null;
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		GFFOMHGJEHH = ((ECFGKFKGIAI)MMCIMBBDCPD.CEGOMBCLFEM).OJKEPGJDCOO;
		base.FAGHHFMMNLH();
		EHKJCGHNIBD.FNDPOPNPFMI = KFPHNKPNIPP;
		EHKJCGHNIBD.PLPAJEHLGFB = IBKHNIKNMJB;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(JPEDFMKLAKP).onClick = ICJJMKJDJOB;
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(PBHNNFLPLEH.GMBACJEEACH().PFINJNBFBFG);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.PJGLDKEOBNI);
		DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById.DPNEGCDHJHI);
		dateTime.ToString("yyyy.MM.dd/HH:mm");
		dateTime2.ToString("yyyy.MM.dd/HH:mm");
		MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(381165);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem ABLHIIDOAOP)
	{
		if (ABLHIIDOAOP.DMLAAAJAFLL is LKCPMJHKMBH lKCPMJHKMBH)
		{
			BLBBEJCIHBF dMLAAAJAFLL = GFFOMHGJEHH.EPBOJBGFODO<BLBBEJCIHBF>(JFDBEBMJNEE);
			lKCPMJHKMBH.PKBKGFGNFBL(dMLAAAJAFLL);
			lKCPMJHKMBH.AFGBBFNABCD((uint LMOJOLOLOCJ) =>
			{
				(GFFOMHGJEHH as GGJOBGPAADJ)?.JDFJOKBIIHK();
				EHKJCGHNIBD.OOBMAFNFHCM();
			});
			lKCPMJHKMBH.OOBMAFNFHCM();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	[CompilerGenerated]
	private void BBIMNDBNEKH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private async void ICJJMKJDJOB(GameObject PJIBLJBPEAO)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < GFFOMHGJEHH.PLOJGEPEHHL; i++)
		{
			CKCHGMELCHC cKCHGMELCHC = GFFOMHGJEHH.EPBOJBGFODO<CKCHGMELCHC>(i);
			if (cKCHGMELCHC.BADCBGPKNCM.PNPKGJGDIMB && !cKCHGMELCHC.BADCBGPKNCM.CEBFNMDHFAA)
			{
				list.Add(cKCHGMELCHC.BADCBGPKNCM.BJHIGAPDGBP);
			}
		}
		if (list.Count <= 0 || !(await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Rouge, list, CancellationToken.None)).Item2.PDGJBGCPCDD())
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB2*/;
		}, EGNEOBEKBEO: true);
		await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	private void KFPHNKPNIPP(LoopGridViewItem ABLHIIDOAOP)
	{
		ABLHIIDOAOP.DMLAAAJAFLL = new LKCPMJHKMBH(ABLHIIDOAOP.HEBBAPGFALO);
	}

	protected override void CGECMKLPJAO()
	{
		EHKJCGHNIBD.FHFAPLPACHG(GFFOMHGJEHH.PLOJGEPEHHL);
		EHKJCGHNIBD.OOBMAFNFHCM();
		bool active = false;
		for (int i = 0; i < GFFOMHGJEHH.PLOJGEPEHHL; i++)
		{
			CKCHGMELCHC cKCHGMELCHC = GFFOMHGJEHH.EPBOJBGFODO<CKCHGMELCHC>(i);
			if (cKCHGMELCHC.BADCBGPKNCM.PNPKGJGDIMB && !cKCHGMELCHC.BADCBGPKNCM.CEBFNMDHFAA)
			{
				active = true;
				break;
			}
		}
		MICLBGHBGIH.gameObject.SetActive(active);
	}

	public FJPOLKAFHJP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}
}
