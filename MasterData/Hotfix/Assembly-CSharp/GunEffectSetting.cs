using System;
using System.Collections.Generic;
using CommonFrameWork;
using Framework.Model;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GunEffectSetting : MonoBehaviour
{
	[Serializable]
	public class GunGradeEffectSetting
	{
		public GameObject node;

		public List<uint> grades;

		public GunGradeEffectSetting()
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

	public bool ShowLoveVowRing;

	public uint LoveLevel;

	private Transform LNADLKIJLON;

	private readonly Dictionary<string, GameObject> EIPOIKIBNDJ = new Dictionary<string, GameObject>(4);

	[SerializeField]
	public List<GunGradeEffectSetting> gunGradeSettings = new List<GunGradeEffectSetting>();

	private Dictionary<uint, GameObject> FNMNNJKHDIH = new Dictionary<uint, GameObject>();

	private ModelLgpBehaviour CMECDKOABMA;

	private Dictionary<uint, GameObject> GLAHIBBMMEP = new Dictionary<uint, GameObject>();

	private DMJKOKHDICF LJCIHKKFAPJ;

	private uint AJOLKBDEEKI;

	private uint OKGJEHCLDLK;

	private Dictionary<uint, uint> PHNGPPMMCFO;

	private Dictionary<uint, bool> NFHALBHLBBA = new Dictionary<uint, bool>();

	public Dictionary<uint, GameObject> GPFJMGJCMNG => GLAHIBBMMEP;

	private ModelLgpBehaviour LCBJAJEMICE
	{
		get
		{
			if (CMECDKOABMA == null)
			{
				CMECDKOABMA = GetComponent<ModelLgpBehaviour>();
			}
			if (CMECDKOABMA == null)
			{
				LoggerHelper.Error("Node Has No ModelLgpBehavior");
			}
			return CMECDKOABMA;
		}
	}

	private unsafe void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCF*/;
	}

	public bool EMIPNJANIAM()
	{
		foreach (KeyValuePair<uint, GameObject> item in GLAHIBBMMEP)
		{
			if (IGPFNNLGMIN.GLKMFILFADO.Contains(item.Key) && DDBAPCHLDAM(item.Key) && CACJOAGDKAN(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public void HDPIPHPJHBL(bool NMBFAHLNFFF, uint FPCNONMLGJO)
	{
		ShowLoveVowRing = NMBFAHLNFFF;
		LoveLevel = FPCNONMLGJO;
		DCNCHDLGFFJ(ECACABAAFDJ: false);
		if (!NMBFAHLNFFF)
		{
			return;
		}
		EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LoveLevel, ignoreEmpty: true);
		if (dataById != null)
		{
			string text = dataById.HNGNOKHMMBH;
			if (!MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				MAFNNAKKJGP(text);
			}
		}
	}

	public void MFAHLAKLAHL(bool LHAKAMMMCHM, long GLMHFKJLMDP = 0L, uint LCNCFIPHIMH = 0u)
	{
	}

	public void HIECHGDILOF(uint NDJODELPCEN, bool BLMAOJBOADE)
	{
		if (GLAHIBBMMEP != null && GLAHIBBMMEP.ContainsKey(NDJODELPCEN))
		{
			if (NFHALBHLBBA.ContainsKey(NDJODELPCEN))
			{
				NFHALBHLBBA.set_Item(NDJODELPCEN, BLMAOJBOADE);
			}
			else
			{
				NFHALBHLBBA.Add(NDJODELPCEN, BLMAOJBOADE);
			}
			GLAHIBBMMEP.get_Item(NDJODELPCEN).KJKHOEOBEPE(BLMAOJBOADE);
		}
	}

	public bool KEGNIBGAFJC()
	{
		if (SceneManager.GetActiveScene().name.ToLower().Contains("_dorm"))
		{
			return false;
		}
		return true;
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	public void APLCBLNHICP(Dictionary<uint, uint> HFIEPKCJAJE)
	{
		PHNGPPMMCFO = HFIEPKCJAJE;
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		if (HFIEPKCJAJE != null)
		{
			foreach (KeyValuePair<uint, uint> item in HFIEPKCJAJE)
			{
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item.Value);
				if (dataById.HPCJHAGGGNI == 1)
				{
					IGPFNNLGMIN.GLKMFILFADO.AddRange(dataById.LMCOACNPLMM);
				}
			}
		}
		foreach (uint item2 in IGPFNNLGMIN.GLKMFILFADO)
		{
			if (GLAHIBBMMEP.ContainsKey(item2))
			{
				continue;
			}
			MCKFAPHHOMD dataById2 = LKPKEOCIFAI.NIEBHCHFIKC.GetDataById(item2);
			Transform transform = LCBJAJEMICE.EDMBEPIGOKE((PIMILFHPNJI)dataById2.MMOIDFJDFAI);
			if (transform == null)
			{
				LoggerHelper.Error("Node Has No Lgp " + dataById2.MMOIDFJDFAI);
				continue;
			}
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/" + dataById2.FGKOPCBALLI + ".prefab";
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (gameObject != null)
			{
				gameObject.transform.parent = transform;
				gameObject.transform.MDCAEBBOIKK();
				GLAHIBBMMEP.Add(dataById2.IHCHOJFOAAJ, gameObject);
			}
		}
		foreach (KeyValuePair<uint, GameObject> item3 in GLAHIBBMMEP)
		{
			item3.Value.KJKHOEOBEPE(IGPFNNLGMIN.GLKMFILFADO.Contains(item3.Key) && DDBAPCHLDAM(item3.Key) && CACJOAGDKAN(item3.Key) && KEGNIBGAFJC());
			if (NFHALBHLBBA.ContainsKey(item3.Key))
			{
				item3.Value.KJKHOEOBEPE(NFHALBHLBBA.get_Item(item3.Key));
			}
		}
	}

	public bool CACJOAGDKAN(uint NIBHFBLELEO)
	{
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzGame);
		MCKFAPHHOMD dataById = LKPKEOCIFAI.NIEBHCHFIKC.GetDataById(NIBHFBLELEO);
		if (flag)
		{
			return dataById.CIMELEKPKIP == 1;
		}
		return true;
	}

	private bool DDBAPCHLDAM(uint NDJODELPCEN)
	{
		if (LJCIHKKFAPJ == DMJKOKHDICF.Hide)
		{
			return false;
		}
		if (!LobbyHelper.OKCKBGDBJJG())
		{
			return true;
		}
		OPKJEDGEICP dataById = LKPKEOCIFAI.HMCIGNJOGFG.GetDataById(NDJODELPCEN);
		if (dataById == null)
		{
			return false;
		}
		switch (LJCIHKKFAPJ)
		{
		case DMJKOKHDICF.CommanderSit:
			if (dataById.OCKLJMJCHDI == 1)
			{
				return dataById.IOFAJPKEEOD == 1;
			}
			return false;
		case DMJKOKHDICF.CommanderSitRM:
			if (dataById.OCKLJMJCHDI == 1)
			{
				return dataById.KNLFMADAHFF == 1;
			}
			return false;
		case DMJKOKHDICF.CommanderKneel:
			if (dataById.OCKLJMJCHDI == 1)
			{
				return dataById.AEDMIJNNGDF == 1;
			}
			return false;
		case DMJKOKHDICF.CommanderLie:
			if (dataById.OCKLJMJCHDI == 1)
			{
				return dataById.LBIPENLKFEB == 1;
			}
			return false;
		case DMJKOKHDICF.CommanderInteract:
			if (dataById.OCKLJMJCHDI == 1)
			{
				return dataById.FLOHJKMCIGE == 1;
			}
			return false;
		case DMJKOKHDICF.GunIdle:
			return dataById.HPCMDEHCCAF == 1;
		case DMJKOKHDICF.GunLongIdle:
			return dataById.PILAOJHEAFM == 1;
		case DMJKOKHDICF.GunSit:
			return dataById.ABCHPFAJBDB == 1;
		case DMJKOKHDICF.GunKneel:
			return dataById.NGIDABGNGFM == 1;
		case DMJKOKHDICF.GunLie:
			return dataById.DKMELDECHOH == 1;
		case DMJKOKHDICF.GunHappy:
			return dataById.AKNKHPHPPAL == 1;
		case DMJKOKHDICF.GunSad:
			return dataById.ANKMPBEMJDA == 1;
		case DMJKOKHDICF.GunAngry:
			return dataById.OOBDLCEDIDP == 1;
		case DMJKOKHDICF.GunShy:
			return dataById.MBBPNMKCKDH == 1;
		case DMJKOKHDICF.GunSurprise:
			return dataById.DJHHAGDIFJF == 1;
		case DMJKOKHDICF.GunConfused:
			return dataById.MBMNBEAAFKE == 1;
		case DMJKOKHDICF.GunComposite:
			return dataById.KLKPEAFABEL.Contains(OKGJEHCLDLK);
		default:
			return true;
		}
	}

	private void MAFNNAKKJGP(string IJGJIGMAEDK)
	{
		if (!CGKBNJNNEOM(IJGJIGMAEDK, out var KOAAKCPEGAG))
		{
			LoggerHelper.Error(" _SwitchRingFX 无法加载特效 Name = " + IJGJIGMAEDK);
		}
		else
		{
			KOAAKCPEGAG.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void LNALFBKLEBA(bool LHAKAMMMCHM)
	{
		if (GLAHIBBMMEP == null)
		{
			return;
		}
		if ((PHNGPPMMCFO != null) & LHAKAMMMCHM)
		{
			IGPFNNLGMIN.GLKMFILFADO.Clear();
			foreach (KeyValuePair<uint, uint> item in PHNGPPMMCFO)
			{
				HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item.Value);
				if (dataById != null && dataById.HPCJHAGGGNI == 1)
				{
					IGPFNNLGMIN.GLKMFILFADO.AddRange(dataById.LMCOACNPLMM);
				}
			}
		}
		foreach (KeyValuePair<uint, GameObject> item2 in GLAHIBBMMEP)
		{
			if (LHAKAMMMCHM)
			{
				item2.Value.KJKHOEOBEPE(IGPFNNLGMIN.GLKMFILFADO.Contains(item2.Key));
			}
			else
			{
				item2.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public void GLNEKDDNEHC(uint MFEDIPDEJIO = 0u)
	{
		foreach (GunGradeEffectSetting gunGradeSetting in gunGradeSettings)
		{
			gunGradeSetting.node.JMHGAPHAOEO(gunGradeSetting.grades.Contains(MFEDIPDEJIO));
		}
	}

	public void MFAHLAKLAHL(bool LHAKAMMMCHM, EOICOPLMKAL HFFBNOLPGEK)
	{
		GLNEKDDNEHC(HFFBNOLPGEK?.LLAAIHEOMDD ?? 0);
		if (!LHAKAMMMCHM)
		{
			MFAHLAKLAHL(LHAKAMMMCHM: false, 0L);
		}
		else if (HFFBNOLPGEK != null)
		{
			uint lCNCFIPHIMH = HFFBNOLPGEK.GOOJKACKHMK.PPELAJBDGDG;
			MFAHLAKLAHL(LHAKAMMMCHM: true, HFFBNOLPGEK.IHCHOJFOAAJ, lCNCFIPHIMH);
		}
		else
		{
			MFAHLAKLAHL(LHAKAMMMCHM: false, 0L);
		}
	}

	private void OnDisable()
	{
		DCNCHDLGFFJ(ECACABAAFDJ: false);
	}

	public void ELHLDJPIKND(Dictionary<uint, bool> FEBLCHFLKDI)
	{
		if (GLAHIBBMMEP == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, bool> item in FEBLCHFLKDI)
		{
			if (GLAHIBBMMEP.ContainsKey(item.Key))
			{
				GLAHIBBMMEP.get_Item(item.Key).KJKHOEOBEPE(item.Value);
				if (NFHALBHLBBA.ContainsKey(item.Key))
				{
					NFHALBHLBBA.set_Item(item.Key, item.Value);
				}
				else
				{
					NFHALBHLBBA.Add(item.Key, item.Value);
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<string, GameObject> item in EIPOIKIBNDJ)
		{
			GameObject value = item.Value;
			if (null != value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value);
			}
		}
		EIPOIKIBNDJ.Clear();
		foreach (KeyValuePair<uint, GameObject> item2 in FNMNNJKHDIH)
		{
			GameObject value2 = item2.Value;
			if (null != value2)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value2);
			}
		}
		FNMNNJKHDIH.Clear();
	}

	private unsafe void OnValidate()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCF*/;
	}

	private bool CGKBNJNNEOM(string IJGJIGMAEDK, out GameObject KOAAKCPEGAG)
	{
		if (!EIPOIKIBNDJ.ContainsKey(IJGJIGMAEDK))
		{
			EIPOIKIBNDJ.Add(IJGJIGMAEDK, null);
		}
		if (EIPOIKIBNDJ.TryGetValue(IJGJIGMAEDK, out KOAAKCPEGAG))
		{
			if (null == KOAAKCPEGAG)
			{
				if (LNADLKIJLON == null)
				{
					LNADLKIJLON = MMJCJHGDHGJ.ELKJBCBJPNG(gameObject.transform, "Char_Wrist_L");
				}
				if (LNADLKIJLON == null)
				{
					LNADLKIJLON = MMJCJHGDHGJ.ELKJBCBJPNG(gameObject.transform, "Wrist_L");
				}
				KOAAKCPEGAG = Singleton<JIHMNDGPNMF>.Instance.AOAHJMCFENH(IJGJIGMAEDK);
				if (KOAAKCPEGAG != null)
				{
					KOAAKCPEGAG.transform.parent = LNADLKIJLON.transform;
					KOAAKCPEGAG.transform.localPosition = Vector3.zero;
					KOAAKCPEGAG.transform.localRotation = Quaternion.identity;
					KOAAKCPEGAG.transform.localScale = Vector3.one;
					KOAAKCPEGAG.SetActive(value: false);
					EIPOIKIBNDJ.set_Item(IJGJIGMAEDK, KOAAKCPEGAG);
				}
			}
			return KOAAKCPEGAG != null;
		}
		return false;
	}

	private void DCNCHDLGFFJ(bool ECACABAAFDJ)
	{
		foreach (KeyValuePair<string, GameObject> item in EIPOIKIBNDJ)
		{
			item.Value?.SetActive(ECACABAAFDJ);
		}
	}

	public void ECNPHCPILKO()
	{
		NFHALBHLBBA.Clear();
	}

	public void GHDLKHFHMOC(uint GLMHFKJLMDP, DMJKOKHDICF CLLJHNBMIFP, uint INKCAOJAOPH = 0u)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		LJCIHKKFAPJ = CLLJHNBMIFP;
		OKGJEHCLDLK = INKCAOJAOPH;
		APLCBLNHICP(PHNGPPMMCFO);
	}
}
