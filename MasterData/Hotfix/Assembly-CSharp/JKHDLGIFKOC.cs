using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKHDLGIFKOC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<DEBKMBDPCJP> HGHBHHPFFHA = new List<DEBKMBDPCJP>();

	private List<IIDCJNIMILN> JOKJFONIIOO = new List<IIDCJNIMILN>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Text PHJDJEPOBIK;

	private ScrollListChild FAALMOIFKAC;

	private Button ENIHGNMFCMH;

	private Button BMABEEFDNCA;

	[CompilerGenerated]
	private void GAFHCADKMJN(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DLEGKMCFJBB>();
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

	private void MPGCJECNNOP()
	{
		PHJDJEPOBIK.text = BPFLPDBCAJM.IMEHFOJFKKB.GPCIMFOKOFB.ToString();
		JOKJFONIIOO.Clear();
		for (int i = 0; i < BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.IDECMBCPBOA.Length; i++)
		{
			IIDCJNIMILN dataById = LKPKEOCIFAI.BNIOHAPKDHB.GetDataById(BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.IDECMBCPBOA[i]);
			JOKJFONIIOO.Add(dataById);
		}
		for (int j = 0; j < JOKJFONIIOO.Count; j++)
		{
			DEBKMBDPCJP dEBKMBDPCJP = new DEBKMBDPCJP(FAALMOIFKAC.GHHMGPGKEBD());
			dEBKMBDPCJP.PKBKGFGNFBL(JOKJFONIIOO.get_Item(j), BPFLPDBCAJM.IMEHFOJFKKB.GPCIMFOKOFB >= JOKJFONIIOO.get_Item(j).HBKAGACFDJP);
			HGHBHHPFFHA.Add(dEBKMBDPCJP);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (DEBKMBDPCJP item in HGHBHHPFFHA)
		{
			item.MHEEICBDOEE();
		}
		HGHBHHPFFHA.Clear();
		HGHBHHPFFHA = null;
	}

	[CompilerGenerated]
	private void DNMIABBLEEO(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DFPDLEICCNG>(IGGDOFFBCIN.UserFinish);
	}

	public JKHDLGIFKOC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<EOIDIGOHMNL>();
		MPGCJECNNOP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EAIELJDFLDI()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DLEGKMCFJBB>();
		});
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DLEGKMCFJBB>();
		});
		ENIHGNMFCMH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DLEGKMCFJBB>();
		});
		BMABEEFDNCA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DFPDLEICCNG>(IGGDOFFBCIN.UserFinish);
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void ADFFBKCILNH(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DLEGKMCFJBB>();
	}

	[CompilerGenerated]
	private void ANMAFNFHLGI(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DLEGKMCFJBB>();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		PHJDJEPOBIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NewScore");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		BMABEEFDNCA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_End");
	}
}
