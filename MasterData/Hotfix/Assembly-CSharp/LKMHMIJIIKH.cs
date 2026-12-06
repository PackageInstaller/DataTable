using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKMHMIJIIKH : HOLMEDLLFPI
{
	private NPEKFPFJCGP OENHPMBDGMN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button PBFFCJHLOLC;

	private Button CDCPCGOCFNH;

	private Button GAEHGJONGKE;

	private Button MNFCMEIFMCH;

	public override void MHEEICBDOEE()
	{
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(PBFFCJHLOLC).onClick = PBJEBIAIAGL;
		MHCKECCEIAH.DCCGIKDBLPO(CDCPCGOCFNH).onClick = MAMBPCEPLGM;
		MHCKECCEIAH.DCCGIKDBLPO(GAEHGJONGKE).onClick = AJNBNLIBHCG;
		MHCKECCEIAH.DCCGIKDBLPO(MNFCMEIFMCH).onClick = KLFPMFPDMBC;
	}

	private RectTransform JCLKPEFHEOA(Transform ILBHDFODPJI)
	{
		if (ILBHDFODPJI != null)
		{
			return ILBHDFODPJI.Find("Trans_RedPoint")?.GetComponent<RectTransform>();
		}
		return null;
	}

	public LKMHMIJIIKH(Transform IIHMKDNGOAA, NPEKFPFJCGP OENHPMBDGMN)
	{
		this.OENHPMBDGMN = OENHPMBDGMN;
		CABFAEFNFJI(IIHMKDNGOAA);
		DLOFEACKEEJ();
	}

	private void MAMBPCEPLGM(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponMainPanel);
	}

	private void PBJEBIAIAGL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovTalent, CKNCOAIPHIN: true))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideTalentPanelV2);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PBFFCJHLOLC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnPower");
		CDCPCGOCFNH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnWeapon");
		GAEHGJONGKE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSynthesis");
		MNFCMEIFMCH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStore");
	}

	private void AJNBNLIBHCG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel);
	}

	private void KLFPMFPDMBC(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel);
	}

	public override void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void ALOHINJCNFG()
	{
		JCLKPEFHEOA(PBFFCJHLOLC.transform).KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.CBADMFMKBPF());
		JCLKPEFHEOA(MNFCMEIFMCH.transform).KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.FCHHOIGGBJB());
		PBFFCJHLOLC.GetComponent<Animator>().SetBool("Lock", !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovTalent));
	}
}
