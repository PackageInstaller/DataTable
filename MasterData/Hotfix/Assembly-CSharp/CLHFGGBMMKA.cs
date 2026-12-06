using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLHFGGBMMKA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint APNBFCPJJOB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Image FOBCCEGPHCE;

	private Button MFOACPGPPMN;

	private Button MDOKDHOMPNJ;

	[CompilerGenerated]
	private void GDCAPBDIOMM(GameObject NAPOICNDPCB)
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

	public CLHFGGBMMKA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		APNBFCPJJOB = ((MMCIMBBDCPD.CEGOMBCLFEM is uint num) ? num : Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML);
		BGKPBIPLNAN dataById = LKPKEOCIFAI.IPJACOGDCJK.GetDataById(APNBFCPJJOB, ignoreEmpty: true);
		FOBCCEGPHCE.sprite = (string.IsNullOrEmpty(dataById?.LHOAEBAOEJL) ? null : APCFNMEIDEM.GDMELPKDEOD(dataById.LHOAEBAOEJL));
		FOBCCEGPHCE.enabled = FOBCCEGPHCE.sprite != null;
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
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
		});
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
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
		});
		MFOACPGPPMN.HNHNMLLJGOI((GameObject NAPOICNDPCB) =>
		{
			if (APNBFCPJJOB == Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML && Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM != 0 && Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovPackageDialogV2) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FKFHEBLJJDJ>(LODPNJFOIBN.UILobbyEditESTrophiePanel)?.EELJGMNNLFN(APNBFCPJJOB);
			}
		});
	}

	[CompilerGenerated]
	private void IBONEAKJIPI(GameObject NAPOICNDPCB)
	{
		if (APNBFCPJJOB == Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML && Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM != 0 && Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovPackageDialogV2) != null)
		{
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FKFHEBLJJDJ>(LODPNJFOIBN.UILobbyEditESTrophiePanel)?.EELJGMNNLFN(APNBFCPJJOB);
		}
	}

	[CompilerGenerated]
	private void OMPIFFLLIOJ(GameObject NAPOICNDPCB)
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
}
