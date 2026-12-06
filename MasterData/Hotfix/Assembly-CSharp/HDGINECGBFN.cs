using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDGINECGBFN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private INKNCPAOFIM HNDLBOPIKLK;

	private List<JHEPKEMFDEH> MAOHOFNBLIC;

	private GameObject DBNHNKNBIIN;

	private readonly List<OAOJHGDNMOF> GKFPNCPADKB = new List<OAOJHGDNMOF>();

	private int DBIEFABBKDE;

	private bool NDFKLDLEAMP;

	private GameObject GPOEMLBLEDJ;

	private GameObject IOHGIPCGLKN;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform KEHGLNKGCKO;

	private Image GBFOHBFDIOM;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (DBNHNKNBIIN != null)
		{
			Animator component = DBNHNKNBIIN.GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger("FadeOut");
			}
			else
			{
				Debug.LogError("animator == null in UICombatEXLevelPanel.OnHide()!");
			}
		}
		else
		{
			Debug.LogError("_bgObject == null in UICombatEXLevelPanel.OnHide()!");
		}
	}

	private void KPOGOABHMPI()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public HDGINECGBFN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KFKKOJBDCNC()
	{
		CPCHHGOFGPK.DFPNIAJFIDH(30008);
	}

	private void ONDNFIIFLAJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			MLHJJBCEHCP mLHJJBCEHCP = (MLHJJBCEHCP)MMCIMBBDCPD.CEGOMBCLFEM;
			if (mLHJJBCEHCP != null)
			{
				HNDLBOPIKLK = mLHJJBCEHCP.LEAMNFGOBPJ;
				MAOHOFNBLIC = mLHJJBCEHCP.HGIIJMECBLN;
			}
			else
			{
				Debug.LogError("param == null in UICombatEXLevelPanel.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UICombatEXLevelPanel.OnInit()!");
		}
		GPOEMLBLEDJ = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("CombatEX/" + HNDLBOPIKLK.FJODJPHEMMI + ".prefab", MOAEJIFDJCF: false);
		DBNHNKNBIIN = Object.Instantiate(GPOEMLBLEDJ, KEHGLNKGCKO);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(HNDLBOPIKLK.PDPCNIKKCKL);
		GBFOHBFDIOM.sprite = APCFNMEIDEM.DJPIJMGCPPB("CombatEX", HNDLBOPIKLK.OHLLIMACAID);
		foreach (JHEPKEMFDEH item in MAOHOFNBLIC)
		{
			OAOJHGDNMOF oAOJHGDNMOF = new OAOJHGDNMOF(FAALMOIFKAC.GHHMGPGKEBD());
			oAOJHGDNMOF.PKBKGFGNFBL(item);
			GKFPNCPADKB.Add(oAOJHGDNMOF);
		}
		NDFKLDLEAMP = true;
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONDNFIIFLAJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EOEFCKDNDBN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KPOGOABHMPI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CNIINIAEBBJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KFKKOJBDCNC();
		};
		OOBMAFNFHCM(null);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		GBFOHBFDIOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco");
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject PJIBLJBPEAO)
	{
		KFKKOJBDCNC();
	}

	[CompilerGenerated]
	private void NPONELLBBMF(GameObject PJIBLJBPEAO)
	{
		ONDNFIIFLAJ();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (NDFKLDLEAMP)
		{
			NDFKLDLEAMP = false;
			FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: false);
			FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject PJIBLJBPEAO)
	{
		KPOGOABHMPI();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (DBNHNKNBIIN != null)
		{
			Object.Destroy(DBNHNKNBIIN);
		}
		if (GPOEMLBLEDJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(GPOEMLBLEDJ);
			GPOEMLBLEDJ = null;
		}
		foreach (OAOJHGDNMOF item in GKFPNCPADKB)
		{
			item?.MHEEICBDOEE();
		}
		GKFPNCPADKB.Clear();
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

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DBIEFABBKDE = -1;
		bool flag = true;
		List<bool> list = new List<bool>();
		foreach (JHEPKEMFDEH item in MAOHOFNBLIC)
		{
			if (!flag)
			{
				break;
			}
			DBIEFABBKDE++;
			list.Add(item: false);
			if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.GICFPAGICGE).IGAHIEELFOG == 0L)
			{
				flag = false;
				if (PGCDLFJOLEL.OOCOIBFDPPE(Singleton<MNCPMBBNIBD>.Instance.CMLIMCMPJGG(item.GICFPAGICGE)) == 0)
				{
					list.set_Item(DBIEFABBKDE, true);
					PGCDLFJOLEL.JLMFMPLFJFL(Singleton<MNCPMBBNIBD>.Instance.CMLIMCMPJGG(item.GICFPAGICGE), 1);
				}
			}
		}
		for (int i = 0; i < GKFPNCPADKB.Count; i++)
		{
			GKFPNCPADKB.get_Item(i).OOBMAFNFHCM(i <= DBIEFABBKDE, i <= list.Count - 1 && list.get_Item(i), Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(MAOHOFNBLIC.get_Item(i).GICFPAGICGE).IGAHIEELFOG > 0);
		}
	}
}
