using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFGPCGCIAND : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum HHFOELJIOGD
	{
		Quest,
		Support
	}

	public struct IGHLHNANOEM
	{
		public uint HADLJHNHFNC;
	}

	private class CKHHFDHGAME : global::ILIPKMFINDP<HHFOELJIOGD>
	{
		private Text MDPHBEDHNFI;

		private RectTransform HDNOCBKKKCH;

		public CKHHFDHGAME(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			MDPHBEDHNFI = component.GMBACJEEACH<Text>("mText_Title");
			HDNOCBKKKCH = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			IIHMKDNGOAA.Find("Trans_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: true);
			LIECKMJFODD(HAGLNLAFGNA: false);
		}

		protected override void OHDNOGJGOEC(HHFOELJIOGD GGFKMNJJDLE)
		{
			switch (GGFKMNJJDLE)
			{
			case HHFOELJIOGD.Quest:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(260504);
				break;
			case HHFOELJIOGD.Support:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(260505);
				break;
			default:
				MDPHBEDHNFI.text = string.Empty;
				break;
			}
		}

		public void LIECKMJFODD(bool HAGLNLAFGNA)
		{
			HDNOCBKKKCH.KJKHOEOBEPE(HAGLNLAFGNA);
		}

		protected override void IBFLLHDMMKE()
		{
			base.IBFLLHDMMKE();
			Object.Destroy(OCJJGAOBAFC.gameObject);
		}
	}

	private uint LNELHJPOFHG;

	private HHFOELJIOGD EILMBDJGDED;

	private global::EPGIOMOOBAK<HHFOELJIOGD, GFGPCGCIAND> FOIDBCKBKLC;

	private Dictionary<HHFOELJIOGD, CKHHFDHGAME> OLPAMAACCFI = new Dictionary<HHFOELJIOGD, CKHHFDHGAME>();

	private long ODAHENDGBND;

	private AJKNCHEJGEA NNJFNFLHPEH;

	private AJKNCHEJGEA FJDOPBCEMOH;

	private bool NKHFFHGNOHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CDHJIHNJICA;

	private Text ILOKKLLPBCH;

	private Button LJGMIJIELDI;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild MLJPFJFFIIA;

	private RectTransform IMECOHEGFEF;

	private RectTransform LNPBCLBBDPO;

	private RectTransform HMAJJMHLANH;

	private VerticalLayoutGroup EDMNABLELLF;

	public void JMIMJLGFKGJ()
	{
		foreach (KeyValuePair<HHFOELJIOGD, CKHHFDHGAME> item in OLPAMAACCFI)
		{
			HHFOELJIOGD key = item.Key;
			CKHHFDHGAME value = item.Value;
			switch (key)
			{
			case HHFOELJIOGD.Quest:
				value.LIECKMJFODD(Singleton<IPEAKAMJFIH>.Instance.GOGEODBKPGJ(LNELHJPOFHG));
				break;
			case HHFOELJIOGD.Support:
				value.LIECKMJFODD(Singleton<IPEAKAMJFIH>.Instance.LGEJDPNIBMK());
				break;
			}
		}
		FOIDBCKBKLC.NAFEKOCCLMC<FGPECCPKFJI>(HHFOELJIOGD.Quest).JMIMJLGFKGJ();
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(42020u, BLNADMDHGNK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42021u, BLNADMDHGNK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, DKGLGKBNCFF);
	}

	[CompilerGenerated]
	private void GCBAMLPBDOD(object BPHHALPPCME)
	{
		ELGLELLDFOG();
	}

	public void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HKOJPDINBFE).onClick = (GameObject go) =>
		{
			CPCHHGOFGPK.DFPNIAJFIDH(41074);
		};
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ELGLELLDFOG(KOIOGLNOFPH: true);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BFMLDBBMELJ();
		PBLNLIHHNOA();
		PCPANOLKFGF();
		HJOMJBKODMC();
		BLNADMDHGNK();
		ELGLELLDFOG();
		OAGKKDKBHPC();
	}

	public GFGPCGCIAND(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		LNELHJPOFHG = ((IGHLHNANOEM)BLBAOLKJKLI.CEGOMBCLFEM).HADLJHNHFNC;
		ODAHENDGBND = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(LNELHJPOFHG)?.ONICPOLHFEP ?? 0;
	}

	private GFGPCGCIAND OAHHLCAIPAH(HHFOELJIOGD PAPJDGEPNMB)
	{
		return this;
	}

	public void BLNADMDHGNK(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		FOIDBCKBKLC.NAFEKOCCLMC<FGPECCPKFJI>(HHFOELJIOGD.Quest)?.OOBMAFNFHCM();
		FOIDBCKBKLC.NAFEKOCCLMC<EINGOIHFMKN>(HHFOELJIOGD.Support)?.OOBMAFNFHCM();
		JMIMJLGFKGJ();
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.GPNEDNDNELJ == 42020)
		{
			NKHFFHGNOHA = true;
			MMIIHANAGME();
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(42020u, BLNADMDHGNK);
		Singleton<MessageSystemEx>.Instance.AddListener(42021u, BLNADMDHGNK);
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, DKGLGKBNCFF);
	}

	public void BFMLDBBMELJ()
	{
		FOIDBCKBKLC = new global::EPGIOMOOBAK<HHFOELJIOGD, GFGPCGCIAND>();
		FOIDBCKBKLC.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
	}

	private void CPGFJPJHECE()
	{
		NNJFNFLHPEH?.OFCHJEBIIKP();
		NNJFNFLHPEH = null;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ELGLELLDFOG(KOIOGLNOFPH: true);
	}

	protected override void FALCDMCOLAO()
	{
		CPGFJPJHECE();
		MMIIHANAGME();
		ALFCODKNEDA();
		FOIDBCKBKLC.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		ELGLELLDFOG(KOIOGLNOFPH: true);
	}

	private void MALDCMAGMNB(HHFOELJIOGD BNNEPNCJAHK, HHFOELJIOGD FEEJEHECLHL)
	{
		EILMBDJGDED = FEEJEHECLHL;
	}

	[CompilerGenerated]
	private void JPADDFEJKEE(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MMIIHANAGME()
	{
		FJDOPBCEMOH?.OFCHJEBIIKP();
		FJDOPBCEMOH = null;
	}

	private void OAGKKDKBHPC()
	{
		CPGFJPJHECE();
		NNJFNFLHPEH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ODAHENDGBND - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPHHALPPCME) =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
			else
			{
				string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
				string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
				MessageBox.ShowMidBtn(title, content, null, null, (object o2) =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				});
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CDHJIHNJICA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumRow1");
		ILOKKLLPBCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumRow2");
		LJGMIJIELDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGo");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		MLJPFJFFIIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab");
		IMECOHEGFEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Quest");
		LNPBCLBBDPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Support");
		HMAJJMHLANH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PhaseContainer");
		EDMNABLELLF = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mVerticalLayoutGroup_PhaseContainer");
	}

	private global::ILIPKMFINDP<HHFOELJIOGD> LEDMDHLNKCJ(HHFOELJIOGD PAPJDGEPNMB)
	{
		CKHHFDHGAME cKHHFDHGAME = new CKHHFDHGAME(MLJPFJFFIIA.AGKMMNILDEP());
		OLPAMAACCFI.set_Item(PAPJDGEPNMB, cKHHFDHGAME);
		return cKHHFDHGAME;
	}

	public void PBLNLIHHNOA()
	{
		FOIDBCKBKLC.MLOGMAKDOEA(HHFOELJIOGD.Support);
		FOIDBCKBKLC.MLOGMAKDOEA(HHFOELJIOGD.Quest);
	}

	[CompilerGenerated]
	private void BGODNGDGGMJ(object BPHHALPPCME)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
		string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
		MessageBox.ShowMidBtn(title, content, null, null, (object o2) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FOIDBCKBKLC?.NAFEKOCCLMC<FGPECCPKFJI>(HHFOELJIOGD.Quest)?.LKOLLIOIEBI();
	}

	private void ELGLELLDFOG(bool KOIOGLNOFPH = false)
	{
		if (KOIOGLNOFPH)
		{
			NKHFFHGNOHA = false;
		}
		if (NKHFFHGNOHA)
		{
			MMIIHANAGME();
			return;
		}
		Singleton<IPEAKAMJFIH>.Instance.FCJANODCMOJ();
		MMIIHANAGME();
		FJDOPBCEMOH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, (object BPHHALPPCME) =>
		{
			ELGLELLDFOG();
		});
	}

	private void DKGLGKBNCFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = 4;
		/*Error near IL_0001: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private global::ONKMKGKDLOA<GFGPCGCIAND> PAJLEMDGHCA(HHFOELJIOGD PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			HHFOELJIOGD.Quest => (global::ONKMKGKDLOA<GFGPCGCIAND>)new FGPECCPKFJI(IMECOHEGFEF, LNELHJPOFHG, this), 
			HHFOELJIOGD.Support => new EINGOIHFMKN(LNPBCLBBDPO, LNELHJPOFHG, this), 
			_ => null, 
		};
	}
}
