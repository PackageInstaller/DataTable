using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGDICKICMJB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum EKHKIOMNBGF
	{
		Detail,
		RewardPreview
	}

	public struct AJFNKDPIKGL
	{
		public uint HADLJHNHFNC;

		public EKHKIOMNBGF FEFPCADDDLG;
	}

	private class LLHMNDDOODM : global::ILIPKMFINDP<EKHKIOMNBGF>
	{
		private Text MDPHBEDHNFI;

		protected override void OHDNOGJGOEC(EKHKIOMNBGF GGFKMNJJDLE)
		{
			switch (GGFKMNJJDLE)
			{
			case EKHKIOMNBGF.Detail:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(570201);
				break;
			case EKHKIOMNBGF.RewardPreview:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(570202);
				break;
			default:
				MDPHBEDHNFI.text = string.Empty;
				break;
			}
		}

		protected override void IBFLLHDMMKE()
		{
			base.IBFLLHDMMKE();
			UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
		}

		public LLHMNDDOODM(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			MDPHBEDHNFI = component.GMBACJEEACH<Text>("mText_Name");
		}
	}

	private uint LNELHJPOFHG;

	private EKHKIOMNBGF FAABFBMLKKJ;

	private EKHKIOMNBGF BELJDONAFAE;

	private long ODAHENDGBND;

	private AJKNCHEJGEA AJJGJKBEIHD;

	private global::EPGIOMOOBAK<EKHKIOMNBGF, HGDICKICMJB> FOIDBCKBKLC;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GNFLDJCOPLC;

	private RectTransform MGPBMNGNBDG;

	private ScrollListChild MLJPFJFFIIA;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private void PCIKKIOHMNI()
	{
		if (AJJGJKBEIHD != null)
		{
			AJJGJKBEIHD.OFCHJEBIIKP();
			AJJGJKBEIHD = null;
		}
	}

	public HGDICKICMJB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		AJFNKDPIKGL aJFNKDPIKGL = (AJFNKDPIKGL)BLBAOLKJKLI.CEGOMBCLFEM;
		LNELHJPOFHG = aJFNKDPIKGL.HADLJHNHFNC;
		BELJDONAFAE = aJFNKDPIKGL.FEFPCADDDLG;
		ODAHENDGBND = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(LNELHJPOFHG)?.ONICPOLHFEP ?? 0;
	}

	private void MALDCMAGMNB(EKHKIOMNBGF BNNEPNCJAHK, EKHKIOMNBGF FEEJEHECLHL)
	{
		FAABFBMLKKJ = FEEJEHECLHL;
	}

	private void COEDOFKFFCO()
	{
		FOIDBCKBKLC = new global::EPGIOMOOBAK<EKHKIOMNBGF, HGDICKICMJB>();
		FOIDBCKBKLC.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
	}

	private HGDICKICMJB OAHHLCAIPAH(EKHKIOMNBGF PAPJDGEPNMB)
	{
		return this;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EDOLEJLGAEK();
		COEDOFKFFCO();
		OAGKKDKBHPC();
		EKHKIOMNBGF bELJDONAFAE = BELJDONAFAE;
		foreach (EKHKIOMNBGF value in Enum.GetValues(typeof(EKHKIOMNBGF)))
		{
			if (!value.Equals(bELJDONAFAE))
			{
				FOIDBCKBKLC.MLOGMAKDOEA(value);
			}
		}
		FOIDBCKBKLC.MLOGMAKDOEA(bELJDONAFAE);
	}

	private global::ILIPKMFINDP<EKHKIOMNBGF> LEDMDHLNKCJ(EKHKIOMNBGF PAPJDGEPNMB)
	{
		return new LLHMNDDOODM(MLJPFJFFIIA.AGKMMNILDEP());
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GNFLDJCOPLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDetails");
		MGPBMNGNBDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardPreview");
		MLJPFJFFIIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	[CompilerGenerated]
	private void BKLMAMEINFL(object BPHHALPPCME)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
			OBBAHOMKLNP();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
			OBBAHOMKLNP();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FOIDBCKBKLC.GCOIBHGFMOC();
		PCIKKIOHMNI();
	}

	[CompilerGenerated]
	private void CPDEAFEGPIO(GameObject BPHHALPPCME)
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		PCIKKIOHMNI();
	}

	private void OAGKKDKBHPC()
	{
		PCIKKIOHMNI();
		AJJGJKBEIHD = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ODAHENDGBND - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPHHALPPCME) =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
				OBBAHOMKLNP();
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				OBBAHOMKLNP();
			}
		});
	}

	[CompilerGenerated]
	private void JMCCOOLKADJ(GameObject BPHHALPPCME)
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OAGKKDKBHPC();
	}

	private void EDOLEJLGAEK()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
	}

	private global::ONKMKGKDLOA<HGDICKICMJB> PAJLEMDGHCA(EKHKIOMNBGF PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			EKHKIOMNBGF.Detail => (global::ONKMKGKDLOA<HGDICKICMJB>)new MODABKJJKCF(GNFLDJCOPLC, LNELHJPOFHG, this), 
			EKHKIOMNBGF.RewardPreview => new AOILNLODMFK(MGPBMNGNBDG, LNELHJPOFHG, this), 
			_ => null, 
		};
	}
}
