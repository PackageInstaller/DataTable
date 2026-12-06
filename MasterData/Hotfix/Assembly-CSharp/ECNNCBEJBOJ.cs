using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECNNCBEJBOJ
{
	private LuaBindingNew CHGDHFKLIFB;

	public Text CNFALKDLMGL;

	public Text KDDEJLGCKKK;

	public Text AANHHLDAGAB;

	public Image BKOFHPKGICK;

	public Image ICDFDDCKKDB;

	public Transform MJENHDOCJHM;

	private Image NFKIPMMHEBM;

	private Text JLDMLCFOEPP;

	private Image LLDEJMLGAPJ;

	public Button KEPGEAFKCDO;

	public FEJPFCACMMI FBEKKMDJBPE;

	private Animator OKFLJFIDGIM;

	private Transform DKPHELJCFNE;

	private uint PMACBEPNEOJ;

	private void LFOBCGNGCPB()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101129u, FBEKKMDJBPE.BJHIGAPDGBP);
	}

	public ECNNCBEJBOJ(Transform KMJIHGABOMM)
	{
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		CNFALKDLMGL = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtItemName") as Transform);
		AANHHLDAGAB = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtStoreNum") as Transform);
		ICDFDDCKKDB = CHGDHFKLIFB.GMBACJEEACH<Image>("ImageQuality");
		MJENHDOCJHM = CHGDHFKLIFB.JOKJKBCBJAG("TransItem") as Transform;
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSupplyItem.prefab", MOAEJIFDJCF: false));
		gameObject.transform.SetParent(MJENHDOCJHM, worldPositionStays: false);
		LuaBindingNew component = gameObject.transform.GetComponent<LuaBindingNew>();
		NFKIPMMHEBM = component.JOKJKBCBJAG("mImg_Icon") as Image;
		LLDEJMLGAPJ = component.JOKJKBCBJAG("mImg_Rank") as Image;
		KEPGEAFKCDO = BJELBPNBMGF.HFDJAMHIMAA<Button>(CHGDHFKLIFB.JOKJKBCBJAG("BtnSupplyItem") as Transform);
		DKPHELJCFNE = component.JOKJKBCBJAG("Trans_Equiped") as Transform;
		OKFLJFIDGIM = BJELBPNBMGF.HFDJAMHIMAA<Animator>(KEPGEAFKCDO.transform);
	}

	public void PKBKGFGNFBL(FEJPFCACMMI JDPMMFNPPLD, uint ALCLHMKDCHH)
	{
		FBEKKMDJBPE = JDPMMFNPPLD;
		PMACBEPNEOJ = ALCLHMKDCHH;
		KEPGEAFKCDO.onClick.AddListener(LFOBCGNGCPB);
		CNFALKDLMGL.text = JPKBLHJDOAI.MEKONCAOKFG(JDPMMFNPPLD.MOLMKCBPIAH);
		AANHHLDAGAB.text = ALGMJBGGHAP(JDPMMFNPPLD.IHCHOJFOAAJ, JDPMMFNPPLD.IDLBBPIBMEO);
		NFKIPMMHEBM.sprite = APCFNMEIDEM.JDOODAFMHIC((int)JDPMMFNPPLD.IHCHOJFOAAJ);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(JDPMMFNPPLD.IHCHOJFOAAJ);
		if (oIJFLKHENML != null)
		{
			LLDEJMLGAPJ.sprite = APCFNMEIDEM.BJDNIBENKLM(oIJFLKHENML.LLHOLOLDGHL);
			ICDFDDCKKDB.color = HOMJKCMHFCE.IAIEOHLNIOJ(oIJFLKHENML.LLHOLOLDGHL);
		}
		NKKEJDKGIKJ(ALCLHMKDCHH != FBEKKMDJBPE.IHCHOJFOAAJ);
		DKPHELJCFNE.gameObject.SetActive(ALCLHMKDCHH == FBEKKMDJBPE.IHCHOJFOAAJ);
	}

	public void NKKEJDKGIKJ(bool LIGNLLAANKI)
	{
		KEPGEAFKCDO.interactable = LIGNLLAANKI;
	}

	public void PIFEODEPDGD(uint ALCLHMKDCHH)
	{
		AANHHLDAGAB.text = ALGMJBGGHAP(FBEKKMDJBPE.IHCHOJFOAAJ, FBEKKMDJBPE.IDLBBPIBMEO);
		DKPHELJCFNE.gameObject.SetActive(ALCLHMKDCHH == FBEKKMDJBPE.IHCHOJFOAAJ);
	}

	private string ALGMJBGGHAP(uint KOKKEMABOMA, bool JLKKIELGBJL)
	{
		if (JLKKIELGBJL)
		{
			return "∞";
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L);
		if (num == 0)
		{
			return "<color=#FF5E41>0</color>";
		}
		if (num > 999)
		{
			return "999+";
		}
		return num.ToString();
	}
}
