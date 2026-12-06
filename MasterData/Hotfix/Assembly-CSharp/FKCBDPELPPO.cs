using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class FKCBDPELPPO : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private MICMKHPPDJB OKHFMEEJMFC;

	private Transform NODBNCNPNGA;

	private Transform KOJLMPLAMDA;

	private Transform KLEPKOHNOND;

	private Transform HNBAPFDFCMI;

	private Button HKJOMOODLKA;

	private Button MJNHLDNNKIE;

	private Button IABLPDBKEGO;

	private Button DEAKCHBCLBB;

	private Transform FFLBFEINBEA;

	private Transform BLAJNJGKNBP;

	private Transform PMFBOPKPPJK;

	private Transform FAIBHJDMFIL;

	private Transform GAJAEPOGBCO;

	private Transform GDPDEIFHJOK;

	private Text MLJPIOJGMFI;

	private Text KPHBMEPGEGM;

	private List<FHNNBCNJOHJ> HKFMDFNAKAJ = new List<FHNNBCNJOHJ>();

	private AFIHDDICFAF NGAFKDFIMCP;

	private List<GameObject> AODFCEEKLOG = new List<GameObject>();

	protected override void FAGHHFMMNLH()
	{
		HKJOMOODLKA = BJELBPNBMGF.HFDJAMHIMAA<Button>(KMJIHGABOMM, "Root/GrpDialog/GrpTop/GrpClose/Btn_Close");
		MJNHLDNNKIE = BJELBPNBMGF.HFDJAMHIMAA<Button>(KMJIHGABOMM, "Root/GrpBg/Btn_Close");
		NODBNCNPNGA = KMJIHGABOMM.Find("Root/GrpDialog/GrpCenter/GrpRight/Trans_GrpBuff/GrpSkillBuff/GrpSkill/Viewport/Content");
		PMFBOPKPPJK = KMJIHGABOMM.Find("Root/GrpDialog/GrpCenter/GrpRight/Trans_GrpBuff");
		FAIBHJDMFIL = KMJIHGABOMM.Find("Root/GrpDialog/GrpCenter/GrpRight/Trans_GrpAffix");
		GAJAEPOGBCO = KMJIHGABOMM.Find("Root/GrpDialog/GrpCenter/GrpLeft/GrpLeftTabList/Viewport/Content");
		GDPDEIFHJOK = KMJIHGABOMM.Find("Root/GrpDialog/GrpCenter/GrpRight/Trans_GrpAffix/Viewport/Content");
		MLJPIOJGMFI = BJELBPNBMGF.HFDJAMHIMAA<Text>(KMJIHGABOMM, "Root/GrpDialog/GrpCenter/GrpRight/Trans_GrpBuff/GrpSkillDescribe/GrpSkillDescribe/Viewport/Content/Text_SkillName");
		KPHBMEPGEGM = BJELBPNBMGF.HFDJAMHIMAA<Text>(KMJIHGABOMM, "Root/GrpDialog/GrpCenter/GrpRight/Trans_GrpBuff/GrpSkillDescribe/GrpSkillDescribe/Viewport/Content/Text_Description");
		HKJOMOODLKA.onClick.AddListener(FHFEILPGCAP);
		MJNHLDNNKIE.onClick.AddListener(FHFEILPGCAP);
		Singleton<MessageSystemEx>.Instance.AddListener(1084u, DFKMFODFANI);
		NKMKAMAAGBN();
		LPGHBBNLIFA();
	}

	private void LPGHBBNLIFA()
	{
		if (MDOEPDEILIN != null)
		{
			NGAFKDFIMCP = (AFIHDDICFAF)MDOEPDEILIN;
			if (NGAFKDFIMCP.NCKJEFLCKJB == 1)
			{
				EEAAJJGAECL();
				OKHFMEEJMFC = MICMKHPPDJB.Buff;
			}
			if (NGAFKDFIMCP.NCKJEFLCKJB == 2)
			{
				FJFAHFEMFED();
				OKHFMEEJMFC = MICMKHPPDJB.Enchantment;
			}
		}
	}

	public FKCBDPELPPO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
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

	private void EEAAJJGAECL()
	{
		if (OKHFMEEJMFC == MICMKHPPDJB.Buff)
		{
			return;
		}
		MLJPIOJGMFI.text = "";
		KPHBMEPGEGM.text = "";
		FAIBHJDMFIL.gameObject.SetActive(value: false);
		PMFBOPKPPJK.gameObject.SetActive(value: true);
		FGKNDLHGOIJ();
		MMJCJHGDHGJ.CFNPGNKOOJG(NODBNCNPNGA);
		OKHFMEEJMFC = MICMKHPPDJB.Buff;
		IABLPDBKEGO.interactable = false;
		DEAKCHBCLBB.interactable = true;
		List<uint> kNHKCIKNFBP = NGAFKDFIMCP.KNHKCIKNFBP;
		if (kNHKCIKNFBP == null || (kNHKCIKNFBP != null && kNHKCIKNFBP.Count == 0))
		{
			return;
		}
		for (int i = 0; i < kNHKCIKNFBP.Count; i++)
		{
			FHNNBCNJOHJ fHNNBCNJOHJ = new FHNNBCNJOHJ();
			fHNNBCNJOHJ.LPGHBBNLIFA(NODBNCNPNGA);
			uint num = kNHKCIKNFBP.get_Item(i);
			Singleton<KILGDGPEMBF>.Instance.NFOPBPGIPPJ(num);
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
			if (dataById != null)
			{
				fHNNBCNJOHJ.PKBKGFGNFBL(dataById);
			}
			HKFMDFNAKAJ.Add(fHNNBCNJOHJ);
		}
		if (HKFMDFNAKAJ.Count > 0)
		{
			HKFMDFNAKAJ.get_Item(0).EOMCDHBNGEH();
		}
	}

	private void FJFAHFEMFED()
	{
		if (OKHFMEEJMFC == MICMKHPPDJB.Enchantment)
		{
			return;
		}
		IABLPDBKEGO.interactable = true;
		DEAKCHBCLBB.interactable = false;
		OKHFMEEJMFC = MICMKHPPDJB.Enchantment;
		FAIBHJDMFIL.gameObject.SetActive(value: true);
		PMFBOPKPPJK.gameObject.SetActive(value: false);
		for (int num = AODFCEEKLOG.Count - 1; num >= 0; num--)
		{
			KBEBLHEANKM.BGEOHDGJPOC(AODFCEEKLOG.get_Item(num));
		}
		AODFCEEKLOG.Clear();
		List<uint> lAMKDAJGJKH = NGAFKDFIMCP.LAMKDAJGJKH;
		if (lAMKDAJGJKH == null || ((lAMKDAJGJKH != null) & (lAMKDAJGJKH.Count == 0)))
		{
			return;
		}
		for (int i = 0; i < lAMKDAJGJKH.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("SimCombat/SimCombatMythicAffixItemSV2.prefab"));
			gameObject.transform.SetParent(GDPDEIFHJOK, worldPositionStays: false);
			gameObject.gameObject.SetActive(value: true);
			AODFCEEKLOG.Add(gameObject.gameObject);
			uint num2 = lAMKDAJGJKH.get_Item(i);
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num2);
			if (dataById != null)
			{
				BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpTextTittle/GrpTextName/Text_SkillName").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
				BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "Text_Description").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CBKAMNBKFLA);
			}
		}
	}

	private void FHFEILPGCAP()
	{
		Transform transform = KMJIHGABOMM.Find("Root");
		float fadeOutTime = transform.GetComponent<AniTime>().m_FadeOutTime;
		transform.GetComponent<Animator>()?.SetTrigger("ComDialog_FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(fadeOutTime, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICombatMythicInformationPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		});
	}

	private void NKMKAMAAGBN()
	{
		GameObject original = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("SimCombat/SimCombatMythicLeftTabItemV2.prefab");
		GameObject gameObject = Object.Instantiate(original, GAJAEPOGBCO);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpNor/GrpText/Text_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(103043);
		DEAKCHBCLBB = gameObject.GetComponent<Button>();
		DEAKCHBCLBB.onClick.AddListener(FJFAHFEMFED);
		GameObject gameObject2 = Object.Instantiate(original, GAJAEPOGBCO);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject2.transform, "GrpNor/GrpText/Text_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(103042);
		IABLPDBKEGO = gameObject2.GetComponent<Button>();
		IABLPDBKEGO.onClick.AddListener(EEAAJJGAECL);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FGKNDLHGOIJ();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1084u, DFKMFODFANI);
	}

	private void DFKMFODFANI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is string[] array)
		{
			MLJPIOJGMFI.text = array[0];
			KPHBMEPGEGM.text = array[1];
		}
	}

	private void FGKNDLHGOIJ()
	{
		foreach (FHNNBCNJOHJ item in HKFMDFNAKAJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.HKHNLOMKDMN);
		}
		HKFMDFNAKAJ.Clear();
	}
}
