using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJEBFKPKAJC
{
	public class CHIFFEONFIL
	{
		public int JGHOMMNALCB;

		public string GOLAOIABNFD;

		public string NGKDJOAJPGD;

		public bool PCPFALMGEFF;

		public uint MIGCHIKPBIL;

		public CHIFFEONFIL()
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

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private Action<int> JKEHPFJFLLO;

	private Action<int> KEJHDNDKIOL;

	private CHIFFEONFIL NEEBPPIPBBP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text JLANDIPLNBF;

	private GFButton FFMKONOGMHJ;

	private GFButton EKLHLCICAGO;

	private Animator EOBHELMIIEL;

	private RectTransform BOEJPKGECMD;

	private Text ACLHCGKPDJD;

	private RectTransform MNBKLIMKJNE;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void MPJLIKCKPBC(Action<int> IGPMOLLBNLE, Action<int> GJLMBIAACPN)
	{
		JKEHPFJFLLO = IGPMOLLBNLE;
		KEJHDNDKIOL = GJLMBIAACPN;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		FFMKONOGMHJ.interactable = !AEGBDPPNNHC;
		BOEJPKGECMD.gameObject.SetActive(!AEGBDPPNNHC);
	}

	public AJEBFKPKAJC(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
	}

	public void NNDINMBJKLO(string OEHBJHOIKDN)
	{
		MNBKLIMKJNE.gameObject.SetActive(!string.IsNullOrEmpty(OEHBJHOIKDN));
		ACLHCGKPDJD.text = OEHBJHOIKDN;
	}

	public void PKBKGFGNFBL(CHIFFEONFIL DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		if (NEEBPPIPBBP != null)
		{
			EOBHELMIIEL.SetBool("Lock", !NEEBPPIPBBP.PCPFALMGEFF);
			if (NEEBPPIPBBP.PCPFALMGEFF)
			{
				MDPHBEDHNFI.text = NEEBPPIPBBP.GOLAOIABNFD;
				JLANDIPLNBF.text = NEEBPPIPBBP.NGKDJOAJPGD;
			}
			else
			{
				MDPHBEDHNFI.text = NEEBPPIPBBP.GOLAOIABNFD;
				JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(382008);
			}
		}
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		if (NEEBPPIPBBP == null)
		{
			return;
		}
		if (NEEBPPIPBBP.PCPFALMGEFF)
		{
			JKEHPFJFLLO?.Invoke(NEEBPPIPBBP?.JGHOMMNALCB ?? (-1));
			return;
		}
		ANBOEHADODB dataById = LKPKEOCIFAI.KIIFNJAKODL.GetDataById(NEEBPPIPBBP.MIGCHIKPBIL);
		if (dataById != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(dataById.CBJDALBBPGD.EFBNCCHMFCE);
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (NEEBPPIPBBP != null && NEEBPPIPBBP.PCPFALMGEFF)
		{
			KEJHDNDKIOL?.Invoke(NEEBPPIPBBP?.JGHOMMNALCB ?? (-1));
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		BOEJPKGECMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cast");
		ACLHCGKPDJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OptionDes");
		MNBKLIMKJNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OptionDes");
	}
}
