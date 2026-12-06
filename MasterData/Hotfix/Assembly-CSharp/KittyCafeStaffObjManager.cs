using System.Collections.Generic;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class KittyCafeStaffObjManager : MonoBehaviour
{
	private List<uint> GEJPGPBOKGB = new List<uint>();

	public const int StaffSpotArticleType = 3;

	public const int MaxCatCount = 3;

	private bool EBKKOCIEIMF;

	private bool GIPIEKABMIK;

	private GameObject MKNEBOECPAG;

	private Dictionary<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE> PKPAKPPODCL = new Dictionary<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE>();

	private int KAFKFHKKFFN;

	private uint FEPFKAGJCAB;

	private List<string> IKFMNCCBFCG = new List<string> { "Cat_01", "Cat_02", "Cat_03" };

	private List<string> LGODCMDOGJE = new List<string> { "Ui_Staff_01", "Ui_Staff_02", "Ui_Staff_03" };

	private string GLCCPIFDJEF = "activity_cafe_kittystaff";

	private Dictionary<uint, List<Transform>> NIEPPKIKEJM = new Dictionary<uint, List<Transform>>();

	private Dictionary<uint, List<Transform>> GKJDAEJBNBK = new Dictionary<uint, List<Transform>>();

	private Dictionary<uint, List<Transform>> ANAJKELPEAE = new Dictionary<uint, List<Transform>>();

	private Dictionary<uint, List<Transform>> DCHKEJNNPKO = new Dictionary<uint, List<Transform>>();

	private Dictionary<uint, Dictionary<int, MFHHPFBJNNE>> BMDPJBBEOCL = new Dictionary<uint, Dictionary<int, MFHHPFBJNNE>>();

	private Dictionary<uint, Dictionary<int, KAFBGFFKCBA>> KGEKCLLKCKA = new Dictionary<uint, Dictionary<int, KAFBGFFKCBA>>();

	private Dictionary<uint, List<uint>> IGNFLDMEPDM = new Dictionary<uint, List<uint>>();

	private string IDMPAILODGJ = "";

	private KAFBGFFKCBA HJDCOMJPJGI;

	private Transform NFGDFKNNAAM;

	private MFHHPFBJNNE ACKPJNBGFEP;

	private int HCLDMFKCKJP = -1;

	private uint ANIAPNAPAHH;

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[1];

	private int PFHPAGKFFLD = -1;

	public int OFFIFMGLMGL => KAFKFHKKFFN;

	public Dictionary<uint, Dictionary<int, KAFBGFFKCBA>> LIPBPKKNMCH => KGEKCLLKCKA;

	public Dictionary<uint, List<uint>> DHDHEPFNCHH => IGNFLDMEPDM;

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public void HDEEKGGDAHK()
	{
	}

	public void KJGKENPKIBL()
	{
		foreach (KeyValuePair<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE> item in PKPAKPPODCL)
		{
			if (Singleton<LMAIIFAKIDH>.Instance.HHMBKKOJOKC((uint)item.Key))
			{
				item.Value.ALPMEPIIDAI();
			}
		}
	}

	public void NFECGDBJBJP()
	{
		foreach (uint item in GEJPGPBOKGB)
		{
			if (!KGEKCLLKCKA.ContainsKey(item))
			{
				continue;
			}
			foreach (KeyValuePair<int, KAFBGFFKCBA> item2 in KGEKCLLKCKA.get_Item(item))
			{
				item2.Value.KODLAMEIPEG();
			}
		}
	}

	public void JDPNFJIFNHE(Dictionary<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE> GBABNONMIIO, bool FJLFIANPFOD = false)
	{
		EKLHGMJHNBA();
		foreach (KeyValuePair<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE> item in GBABNONMIIO)
		{
			LMAIIFAKIDH.GHEONPMNLGE key = item.Key;
			NNGBDOIDJFE value = item.Value;
			if (value != null && value.JDLGPEPNBAJ.ODOOGKNMLHD != 0)
			{
				int jFDBEBMJNEE = DCOLELAPOLL(key);
				JDPNFJIFNHE(jFDBEBMJNEE, value.IEFEGJGGKMH, value.JDLGPEPNBAJ, FJLFIANPFOD);
			}
		}
	}

	public List<uint> NOKBOAGLEMF()
	{
		List<uint> list = new List<uint>();
		foreach (uint item in GEJPGPBOKGB)
		{
			if (!KGEKCLLKCKA.ContainsKey(item))
			{
				continue;
			}
			foreach (KeyValuePair<int, KAFBGFFKCBA> item2 in KGEKCLLKCKA.get_Item(item))
			{
				if (item2.Value.INEEANLOGDM != null && item2.Value.INEEANLOGDM.JHPBPHNNDNB && item2.Value.FDNLGHNFDLP())
				{
					list.Add(item2.Value.ODOOGKNMLHD);
				}
			}
		}
		return list;
	}

	private int DCOLELAPOLL(LMAIIFAKIDH.GHEONPMNLGE GELGOBKOBBK)
	{
		return (int)(GELGOBKOBBK - 1);
	}

	public (int, MFHHPFBJNNE) DPDJKKMIPOF(Vector3 GPAMMKPMLML)
	{
		int num = ECMFMFJOJHE(GPAMMKPMLML);
		if (num < 0)
		{
			return (-1, null);
		}
		return (num, HIDGMLDIDAE(num));
	}

	public void HDHBPLBCFEH()
	{
		GEJPGPBOKGB.Clear();
		EBKKOCIEIMF = false;
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.AllArticleLoadEnd, EFBEFCKMDAH);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnArticleUpgraded, GFAIGAMKDGM);
		}
	}

	public void PIAIIPACHOK()
	{
	}

	public void DBACAELENFL()
	{
		EKLHGMJHNBA();
		ANAJKELPEAE.Clear();
		NIEPPKIKEJM.Clear();
		GKJDAEJBNBK.Clear();
		KGEKCLLKCKA.Clear();
		HJDCOMJPJGI?.GCOIBHGFMOC();
		HJDCOMJPJGI = null;
		EBKKOCIEIMF = false;
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.AllArticleLoadEnd, EFBEFCKMDAH);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnArticleUpgraded, GFAIGAMKDGM);
		}
	}

	public void FCLPKGHNPHG(bool HAGLNLAFGNA)
	{
		foreach (KeyValuePair<int, MFHHPFBJNNE> item in BMDPJBBEOCL.get_Item(FEPFKAGJCAB))
		{
			item.Value.BODIFNDGEAL(HAGLNLAFGNA);
		}
	}

	public void FLGKOIJPAOH(int IIABNEPOPIF)
	{
		if (IIABNEPOPIF == KAFKFHKKFFN)
		{
			JDPNFJIFNHE(0u, FJLFIANPFOD: false, IIABNEPOPIF);
		}
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(KAFKFHKKFFN) && BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(KAFKFHKKFFN) != null)
		{
			BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(KAFKFHKKFFN).OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(IIABNEPOPIF) && BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(IIABNEPOPIF) != null)
		{
			BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(IIABNEPOPIF).OCJHPGDFPFE(AEGBDPPNNHC: true);
		}
		KAFKFHKKFFN = IIABNEPOPIF;
		if (PKPAKPPODCL.ContainsKey((LMAIIFAKIDH.GHEONPMNLGE)(KAFKFHKKFFN + 1)))
		{
			PKPAKPPODCL.get_Item((LMAIIFAKIDH.GHEONPMNLGE)(KAFKFHKKFFN + 1)).ALPMEPIIDAI();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnSelectedSpotChanged, KAFKFHKKFFN, null);
	}

	public void OLHPBNNFBOL(Dictionary<LMAIIFAKIDH.GHEONPMNLGE, uint> OCMFEAGGFIH)
	{
		ActivityKittyCafeModelManager modelManager = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager;
		foreach (KeyValuePair<LMAIIFAKIDH.GHEONPMNLGE, uint> item in OCMFEAGGFIH)
		{
			modelManager.OHGCDGODBKN(item.Value);
		}
	}

	public MFHHPFBJNNE HIDGMLDIDAE(int JFDBEBMJNEE)
	{
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(JFDBEBMJNEE))
		{
			return BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE);
		}
		return null;
	}

	private int KIDDBJIOPDE(Vector3 OPADFCOKLIM)
	{
		for (int i = 0; i < NIEPPKIKEJM.get_Item(FEPFKAGJCAB).Count; i++)
		{
			Transform transform = NIEPPKIKEJM.get_Item(FEPFKAGJCAB).get_Item(i);
			bool flag = false;
			BoxCollider componentInChildren = transform.GetComponentInChildren<BoxCollider>();
			if (!(componentInChildren == null) && GKJDAEJBNBK.get_Item(FEPFKAGJCAB).Contains(transform) && ((transform.name == "activity_cafe_kittystaff_01") ? PIFHKNACJGK(OPADFCOKLIM, componentInChildren) : ((transform.name == "activity_cafe_kittystaff_02") ? PIFHKNACJGK(OPADFCOKLIM, componentInChildren) : ((!(transform.name == "activity_cafe_kittystaff_03")) ? PIFHKNACJGK(OPADFCOKLIM, componentInChildren) : PIFHKNACJGK(OPADFCOKLIM, componentInChildren)))))
			{
				return i;
			}
		}
		return -1;
	}

	public KAFBGFFKCBA NDEJJOKFJNM(uint PJMBHGEABBN, out int JFDBEBMJNEE)
	{
		JFDBEBMJNEE = -1;
		foreach (KeyValuePair<uint, Dictionary<int, KAFBGFFKCBA>> item in KGEKCLLKCKA)
		{
			if (item.Value.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (item.Value.ContainsKey(i))
				{
					KAFBGFFKCBA kAFBGFFKCBA = item.Value.get_Item(i);
					if (kAFBGFFKCBA != null && kAFBGFFKCBA.INEEANLOGDM != null && kAFBGFFKCBA.INEEANLOGDM.JHPBPHNNDNB && kAFBGFFKCBA.ODOOGKNMLHD == PJMBHGEABBN)
					{
						JFDBEBMJNEE = i;
						return kAFBGFFKCBA;
					}
				}
			}
		}
		return null;
	}

	public void GINODNNHDCA()
	{
		foreach (uint item in GEJPGPBOKGB)
		{
			CAICGHJDGCO(FEPFKAGJCAB = item);
		}
	}

	public int GKOFAEMBNIE(Vector3 GPAMMKPMLML)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(GPAMMKPMLML), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.HFBHJCMDEBI + 1) == 0)
		{
			return -1;
		}
		RaycastHit raycastHit = BLPLCHDGCKA[0];
		for (int i = 0; i < ANAJKELPEAE.get_Item(FEPFKAGJCAB).Count; i++)
		{
			Transform transform = ANAJKELPEAE.get_Item(FEPFKAGJCAB).get_Item(i);
			if (transform.childCount >= 1)
			{
				Transform child = transform.GetChild(0);
				if (!(raycastHit.transform != child))
				{
					return i;
				}
			}
		}
		return -1;
	}

	public KAFBGFFKCBA LPNPICPBPKB(uint PJMBHGEABBN)
	{
		foreach (uint item in GEJPGPBOKGB)
		{
			if (!KGEKCLLKCKA.ContainsKey(item))
			{
				continue;
			}
			foreach (KeyValuePair<int, KAFBGFFKCBA> item2 in KGEKCLLKCKA.get_Item(item))
			{
				if (item2.Value.ODOOGKNMLHD == PJMBHGEABBN)
				{
					return item2.Value;
				}
			}
		}
		return null;
	}

	private void KBLIICDJFNJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GINODNNHDCA();
	}

	public void JDPNFJIFNHE(int JFDBEBMJNEE, LMAIIFAKIDH.GHEONPMNLGE GELGOBKOBBK, AODFIJKINIM KAKAJIGLLGO, bool FJLFIANPFOD = false)
	{
		uint num = KAKAJIGLLGO.ODOOGKNMLHD;
		if (KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey(JFDBEBMJNEE) && KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).ODOOGKNMLHD == num && num != 0)
		{
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: true);
			return;
		}
		KAFBGFFKCBA kAFBGFFKCBA = null;
		if (JFDBEBMJNEE < ANAJKELPEAE.get_Item(FEPFKAGJCAB).Count)
		{
			kAFBGFFKCBA = new KAFBGFFKCBA(ANAJKELPEAE.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE));
			kAFBGFFKCBA.DFLNNKMJFGI(KAKAJIGLLGO);
			kAFBGFFKCBA.DBONFOLFCIL(FEPFKAGJCAB, IGNFLDMEPDM.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE));
			kAFBGFFKCBA.GCOMOJDHOPL(NLAEDIPELKB.OILHDHGNPHB(FEPFKAGJCAB));
		}
		if (KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey(JFDBEBMJNEE) && KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE) != null && KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).FDNLGHNFDLP())
		{
			if (HCLDMFKCKJP >= 0)
			{
				KAFBGFFKCBA kAFBGFFKCBA2 = null;
				if (HCLDMFKCKJP < ANAJKELPEAE.get_Item(ANIAPNAPAHH).Count)
				{
					kAFBGFFKCBA2 = new KAFBGFFKCBA(ANAJKELPEAE.get_Item(ANIAPNAPAHH).get_Item(HCLDMFKCKJP));
					kAFBGFFKCBA2.DFLNNKMJFGI(KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).AMGPAOMPLHG);
					kAFBGFFKCBA2.DBONFOLFCIL(ANIAPNAPAHH, IGNFLDMEPDM.get_Item(ANIAPNAPAHH).get_Item(HCLDMFKCKJP));
					kAFBGFFKCBA2.GCOMOJDHOPL(NLAEDIPELKB.OILHDHGNPHB(FEPFKAGJCAB));
				}
				KGEKCLLKCKA.get_Item(ANIAPNAPAHH).get_Item(HCLDMFKCKJP).GCOIBHGFMOC();
				KGEKCLLKCKA.get_Item(ANIAPNAPAHH).set_Item(HCLDMFKCKJP, kAFBGFFKCBA2);
				KGEKCLLKCKA.get_Item(ANIAPNAPAHH).get_Item(HCLDMFKCKJP).BODIFNDGEAL(JMIBAFKJDJF: true);
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).GCOIBHGFMOC();
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).set_Item(JFDBEBMJNEE, kAFBGFFKCBA);
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: true);
			}
			else
			{
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).GCOIBHGFMOC();
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).set_Item(JFDBEBMJNEE, kAFBGFFKCBA);
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: true);
			}
		}
		else
		{
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).GCOIBHGFMOC();
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).set_Item(JFDBEBMJNEE, kAFBGFFKCBA);
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: true);
		}
		if (KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).ODOOGKNMLHD == 0)
		{
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnStaffChanged, null, null);
	}

	public void OAOHKDOOFGE(bool BDGCBLJMKAI)
	{
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).Count == 0)
		{
			return;
		}
		if (BDGCBLJMKAI)
		{
			if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(KAFKFHKKFFN))
			{
				DFFJBJFEIKH(KAFKFHKKFFN, AEGBDPPNNHC: false);
				KAFKFHKKFFN++;
				DFFJBJFEIKH(KAFKFHKKFFN, AEGBDPPNNHC: true);
			}
		}
		else if (KAFKFHKKFFN != 0)
		{
			DFFJBJFEIKH(KAFKFHKKFFN, AEGBDPPNNHC: false);
			KAFKFHKKFFN--;
			DFFJBJFEIKH(KAFKFHKKFFN, AEGBDPPNNHC: true);
		}
	}

	public void MGEFHHJIPGP(Vector3 OPADFCOKLIM)
	{
		if (HJDCOMJPJGI == null)
		{
			return;
		}
		OPADFCOKLIM.z = -1f;
		HJDCOMJPJGI.INEEANLOGDM.BKAIIPJBKLL(OPADFCOKLIM);
		int num = KIDDBJIOPDE(OPADFCOKLIM);
		if (PFHPAGKFFLD == num)
		{
			return;
		}
		PFHPAGKFFLD = num;
		LoggerHelper.Info("_tmpCatSelectedSpot : " + PFHPAGKFFLD);
		LoggerHelper.Info("staffSpotIndex : " + num);
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, MFHHPFBJNNE> item in BMDPJBBEOCL.get_Item(FEPFKAGJCAB))
		{
			item.Value.JDNEABLJOJE(JEJHGNMCAML: false);
		}
		if (num != -1)
		{
			BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(PFHPAGKFFLD).JDNEABLJOJE(JEJHGNMCAML: true);
		}
	}

	public void OPHOBEECLBC()
	{
	}

	public void BGGNPPHALKA(int JFDBEBMJNEE)
	{
		if (KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey(JFDBEBMJNEE) && KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE) != null)
		{
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).GCOIBHGFMOC();
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).Remove(JFDBEBMJNEE);
		}
	}

	public Dictionary<uint, uint> GILPJFIKNKD()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (uint item in GEJPGPBOKGB)
		{
			if (!KGEKCLLKCKA.ContainsKey(item))
			{
				continue;
			}
			foreach (KeyValuePair<int, KAFBGFFKCBA> item2 in KGEKCLLKCKA.get_Item(item))
			{
				if (item2.Value.INEEANLOGDM != null && item2.Value.INEEANLOGDM.JHPBPHNNDNB && item2.Value.FDNLGHNFDLP() && !dictionary.ContainsKey(item2.Value.JMPIDLEGGNB))
				{
					dictionary.Add(item2.Value.JMPIDLEGGNB, item2.Value.ODOOGKNMLHD);
				}
			}
		}
		return dictionary;
	}

	public int ECMFMFJOJHE(Vector3 GPAMMKPMLML)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(GPAMMKPMLML), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.HFBHJCMDEBI) == 0)
		{
			return -1;
		}
		RaycastHit raycastHit = BLPLCHDGCKA[0];
		for (int i = 0; i < NIEPPKIKEJM.get_Item(FEPFKAGJCAB).Count; i++)
		{
			Transform transform = NIEPPKIKEJM.get_Item(FEPFKAGJCAB).get_Item(i);
			Transform transform2 = null;
			transform2 = ((!GKJDAEJBNBK.get_Item(FEPFKAGJCAB).Contains(transform)) ? transform : transform);
			if (!(raycastHit.transform != transform2))
			{
				return i;
			}
		}
		return -1;
	}

	public void BLKFLKMDMDO()
	{
	}

	public void ELFLDCHCOHB(uint MJLLEPHPENL)
	{
		if (GEJPGPBOKGB.Contains(MJLLEPHPENL))
		{
			FEPFKAGJCAB = MJLLEPHPENL;
			PKPAKPPODCL = Singleton<LMAIIFAKIDH>.Instance.GGHGKMNNMKM(MJLLEPHPENL);
		}
	}

	public void CAICGHJDGCO(uint MJLLEPHPENL)
	{
		EKLHGMJHNBA(MJLLEPHPENL);
		Dictionary<LMAIIFAKIDH.GHEONPMNLGE, uint> dictionary = new Dictionary<LMAIIFAKIDH.GHEONPMNLGE, uint>();
		PKPAKPPODCL = Singleton<LMAIIFAKIDH>.Instance.GGHGKMNNMKM(MJLLEPHPENL);
		foreach (KeyValuePair<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE> item in PKPAKPPODCL)
		{
			int num = (int)(item.Key - 1);
			AODFIJKINIM aODFIJKINIM = item.Value.JDLGPEPNBAJ;
			if (num < ANAJKELPEAE.get_Item(FEPFKAGJCAB).Count)
			{
				KAFBGFFKCBA kAFBGFFKCBA = new KAFBGFFKCBA(ANAJKELPEAE.get_Item(FEPFKAGJCAB).get_Item(num));
				kAFBGFFKCBA.DFLNNKMJFGI(aODFIJKINIM);
				kAFBGFFKCBA.AGBEMIJEJDB(NMBFAHLNFFF: false);
				uint iEHCKDJIKOF = ((num < IGNFLDMEPDM.get_Item(FEPFKAGJCAB).Count) ? IGNFLDMEPDM.get_Item(FEPFKAGJCAB).get_Item(num) : 0u);
				kAFBGFFKCBA.DBONFOLFCIL(FEPFKAGJCAB, iEHCKDJIKOF);
				kAFBGFFKCBA.GCOMOJDHOPL(NLAEDIPELKB.OILHDHGNPHB(FEPFKAGJCAB));
				kAFBGFFKCBA.BODIFNDGEAL(JMIBAFKJDJF: true);
				if (aODFIJKINIM.ODOOGKNMLHD == 0)
				{
					kAFBGFFKCBA.BODIFNDGEAL(JMIBAFKJDJF: false);
				}
				KGEKCLLKCKA.get_Item(FEPFKAGJCAB).set_Item(num, kAFBGFFKCBA);
				dictionary.set_Item(item.Key, aODFIJKINIM.ODOOGKNMLHD);
			}
		}
		OLHPBNNFBOL(dictionary);
	}

	private bool PIFHKNACJGK(Vector3 OPADFCOKLIM, BoxCollider MOEMLEJGACD)
	{
		Vector3 vector = OPADFCOKLIM;
		Bounds bounds = MOEMLEJGACD.bounds;
		if (vector.x >= bounds.min.x && vector.x <= bounds.max.x && vector.y >= bounds.min.y)
		{
			return vector.y <= bounds.max.y;
		}
		return false;
	}

	public void CNPBKPOBKKB()
	{
	}

	public void KAPJLLPOLPK()
	{
		KAFKFHKKFFN = 0;
		for (int i = 0; i < BMDPJBBEOCL.get_Item(FEPFKAGJCAB).Count; i++)
		{
			if (!KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey(i))
			{
				KAFKFHKKFFN = i;
				break;
			}
			if (!KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(i).FDNLGHNFDLP())
			{
				KAFKFHKKFFN = i;
				break;
			}
		}
		DFFJBJFEIKH(KAFKFHKKFFN, AEGBDPPNNHC: true);
	}

	private void GFAIGAMKDGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EFBEFCKMDAH(DKMPBDOFJNA);
	}

	public void FPDOBGLFOBB(uint MJLLEPHPENL)
	{
		if (!KGEKCLLKCKA.TryGetValue(MJLLEPHPENL, out var value))
		{
			return;
		}
		foreach (KeyValuePair<int, KAFBGFFKCBA> item in value)
		{
			item.Value.AGBEMIJEJDB(NMBFAHLNFFF: true);
		}
	}

	public void NBMJJIPKDCL(Dictionary<LMAIIFAKIDH.GHEONPMNLGE, uint> OCMFEAGGFIH)
	{
		OLHPBNNFBOL(OCMFEAGGFIH);
		EKLHGMJHNBA();
		ActivityKittyCafeModelManager modelManager = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager;
		foreach (KeyValuePair<LMAIIFAKIDH.GHEONPMNLGE, uint> item in OCMFEAGGFIH)
		{
			LMAIIFAKIDH.GHEONPMNLGE num = item.Key - 1;
			uint value = item.Value;
			if ((int)num < ANAJKELPEAE.get_Item(FEPFKAGJCAB).Count && value != 0)
			{
				modelManager.CNFGIIALCEB(value);
			}
		}
	}

	public void JBKMJICJMAN(uint MJLLEPHPENL)
	{
		if (!BMDPJBBEOCL.ContainsKey(MJLLEPHPENL))
		{
			BMDPJBBEOCL.Add(MJLLEPHPENL, new Dictionary<int, MFHHPFBJNNE>());
		}
		else
		{
			foreach (KeyValuePair<int, MFHHPFBJNNE> item in BMDPJBBEOCL.get_Item(MJLLEPHPENL))
			{
				item.Value.GCOIBHGFMOC();
			}
		}
		BMDPJBBEOCL.get_Item(MJLLEPHPENL).Clear();
		if (NIEPPKIKEJM.TryGetValue(MJLLEPHPENL, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				BMDPJBBEOCL.get_Item(MJLLEPHPENL).set_Item(i, new MFHHPFBJNNE(value.get_Item(i), DCHKEJNNPKO.get_Item(MJLLEPHPENL).get_Item(i)));
			}
		}
	}

	public KAFBGFFKCBA AEPDFFICABF(Vector3 GPAMMKPMLML)
	{
		int num = GKOFAEMBNIE(GPAMMKPMLML);
		if (num < 0)
		{
			return null;
		}
		return POKJDKOMJCO(num);
	}

	public List<MFHHPFBJNNE> FFCODNBGLKA()
	{
		List<MFHHPFBJNNE> list = new List<MFHHPFBJNNE>();
		for (int i = 0; i < 3; i++)
		{
			if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(i))
			{
				list.Add(BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(i));
			}
		}
		return list;
	}

	public void EKLHGMJHNBA(uint MJLLEPHPENL = 0u)
	{
		if (MJLLEPHPENL == 0)
		{
			foreach (uint item in GEJPGPBOKGB)
			{
				if (KGEKCLLKCKA.ContainsKey(item))
				{
					foreach (KeyValuePair<int, KAFBGFFKCBA> item2 in KGEKCLLKCKA.get_Item(item))
					{
						item2.Value.GCOIBHGFMOC();
					}
					KGEKCLLKCKA.get_Item(item).Clear();
				}
			}
			return;
		}
		if (!KGEKCLLKCKA.ContainsKey(MJLLEPHPENL))
		{
			return;
		}
		foreach (KeyValuePair<int, KAFBGFFKCBA> item3 in KGEKCLLKCKA.get_Item(MJLLEPHPENL))
		{
			item3.Value.GCOIBHGFMOC();
		}
		KGEKCLLKCKA.get_Item(MJLLEPHPENL).Clear();
	}

	public KAFBGFFKCBA POKJDKOMJCO(int JFDBEBMJNEE)
	{
		if (KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey(JFDBEBMJNEE))
		{
			return KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE);
		}
		return null;
	}

	private void EFBEFCKMDAH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EKLHGMJHNBA();
		NIEPPKIKEJM.Clear();
		GKJDAEJBNBK.Clear();
		ANAJKELPEAE.Clear();
		KGEKCLLKCKA.Clear();
		IGNFLDMEPDM.Clear();
		DCHKEJNNPKO.Clear();
		GEJPGPBOKGB.Clear();
		foreach (uint item in LKPKEOCIFAI.GEPANKBOLHN.GetDataById(3L).KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (dataById != null && Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(item) && !GEJPGPBOKGB.Contains(dataById.MEADJEFAKLH))
			{
				GEJPGPBOKGB.Add(dataById.MEADJEFAKLH);
			}
		}
		foreach (uint item2 in GEJPGPBOKGB)
		{
			AAIBBMNPFKM(item2);
			JBKMJICJMAN(item2);
			FEPFKAGJCAB = item2;
			PKPAKPPODCL = Singleton<LMAIIFAKIDH>.Instance.GGHGKMNNMKM(item2);
			CAICGHJDGCO(FEPFKAGJCAB);
		}
		KAFKFHKKFFN = 0;
		NFECGDBJBJP();
	}

	public void OCHEEHEMFOP(bool DOPNDNCHIAB)
	{
	}

	public void FLONJOAHHBM(AODFIJKINIM CCAMOBPHDGO)
	{
		bool flag = false;
		if (HJDCOMJPJGI == null)
		{
			flag = true;
		}
		else if (HJDCOMJPJGI.AMGPAOMPLHG.ODOOGKNMLHD != CCAMOBPHDGO.ODOOGKNMLHD)
		{
			flag = true;
		}
		if (flag)
		{
			if (HJDCOMJPJGI != null)
			{
				HJDCOMJPJGI.GCOIBHGFMOC();
			}
			HJDCOMJPJGI = new KAFBGFFKCBA(MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.transform);
			HJDCOMJPJGI.DFLNNKMJFGI(CCAMOBPHDGO);
		}
	}

	public void CKEBAMJEEBO(Vector3 GPAMMKPMLML)
	{
	}

	public void JDPNFJIFNHE(uint KAKAJIGLLGO, bool FJLFIANPFOD = false, int GELGOBKOBBK = -1)
	{
		int num = ((GELGOBKOBBK == -1) ? PFHPAGKFFLD : GELGOBKOBBK);
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(num) && num >= 0)
		{
			JDPNFJIFNHE(num, (LMAIIFAKIDH.GHEONPMNLGE)(num + 1), new AODFIJKINIM(KAKAJIGLLGO), FJLFIANPFOD);
		}
	}

	public void HIMGLOBHPPI()
	{
	}

	public int HHEJEDKIAJJ(uint PJMBHGEABBN)
	{
		foreach (KeyValuePair<int, KAFBGFFKCBA> item in KGEKCLLKCKA.get_Item(FEPFKAGJCAB))
		{
			if (item.Value.ODOOGKNMLHD == PJMBHGEABBN && item.Value.INEEANLOGDM.JHPBPHNNDNB)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public void EFMIHFBCBBP()
	{
	}

	public void LCOHFEMFHJC(bool AEGBDPPNNHC)
	{
		foreach (uint item in GEJPGPBOKGB)
		{
			foreach (KeyValuePair<int, MFHHPFBJNNE> item2 in BMDPJBBEOCL.get_Item(item))
			{
				item2.Value.OCJHPGDFPFE(AEGBDPPNNHC);
			}
		}
	}

	public void CGHHBJJFPDF(int JLILOHMHILB, uint JKKNJPCCJMJ)
	{
		HCLDMFKCKJP = JLILOHMHILB;
		ANIAPNAPAHH = JKKNJPCCJMJ;
	}

	public Transform GIDAGEDOODM()
	{
		if (ANAJKELPEAE.get_Item(FEPFKAGJCAB).Count > KAFKFHKKFFN)
		{
			return ANAJKELPEAE.get_Item(FEPFKAGJCAB).get_Item(KAFKFHKKFFN);
		}
		return null;
	}

	public void BFNAMCGKHPL()
	{
		if (Singleton<LMAIIFAKIDH>.Instance == null)
		{
			return;
		}
		MapField<uint, uint> mapField = new MapField<uint, uint>();
		foreach (KeyValuePair<uint, Dictionary<int, KAFBGFFKCBA>> item in KGEKCLLKCKA)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (item.Value.ContainsKey(i) && item.Value.get_Item(i).FDNLGHNFDLP())
				{
					uint key = IGNFLDMEPDM.get_Item(item.Key).get_Item(i);
					mapField.Add(key, item.Value.get_Item(i).ODOOGKNMLHD);
				}
			}
		}
		Singleton<LMAIIFAKIDH>.Instance.AMFNICMDHAM(mapField);
	}

	public Vector3 KLGAAIEIPLK(uint PJMBHGEABBN)
	{
		foreach (uint item in GEJPGPBOKGB)
		{
			PKPAKPPODCL = Singleton<LMAIIFAKIDH>.Instance.GGHGKMNNMKM(item);
			foreach (KeyValuePair<LMAIIFAKIDH.GHEONPMNLGE, NNGBDOIDJFE> item2 in PKPAKPPODCL)
			{
				int num = (int)(item2.Key - 1);
				AODFIJKINIM aODFIJKINIM = item2.Value.JDLGPEPNBAJ;
				if (PJMBHGEABBN == aODFIJKINIM.ODOOGKNMLHD && num < ANAJKELPEAE.get_Item(item).Count)
				{
					Transform transform = ANAJKELPEAE.get_Item(item).get_Item(num);
					if (transform != null)
					{
						return transform.position;
					}
				}
			}
		}
		return Vector3.zero;
	}

	public KAFBGFFKCBA CPKGGHJKGHF(LMAIIFAKIDH.GHEONPMNLGE JFDBEBMJNEE)
	{
		if (KGEKCLLKCKA.ContainsKey(FEPFKAGJCAB) && KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey((int)(JFDBEBMJNEE - 1)))
		{
			return KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item((int)(JFDBEBMJNEE - 1));
		}
		return null;
	}

	public void DFFJBJFEIKH(int JFDBEBMJNEE, bool AEGBDPPNNHC)
	{
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB) != null)
		{
			foreach (KeyValuePair<int, MFHHPFBJNNE> item in BMDPJBBEOCL.get_Item(FEPFKAGJCAB))
			{
				item.Value.GGMBBFPLMHH();
			}
		}
		if (BMDPJBBEOCL.get_Item(FEPFKAGJCAB) == null || !BMDPJBBEOCL.get_Item(FEPFKAGJCAB).ContainsKey(JFDBEBMJNEE))
		{
			return;
		}
		BMDPJBBEOCL.get_Item(FEPFKAGJCAB).get_Item(JFDBEBMJNEE).OCJHPGDFPFE(AEGBDPPNNHC);
		if (AEGBDPPNNHC)
		{
			if (PKPAKPPODCL.ContainsKey((LMAIIFAKIDH.GHEONPMNLGE)(KAFKFHKKFFN + 1)))
			{
				PKPAKPPODCL.get_Item((LMAIIFAKIDH.GHEONPMNLGE)(JFDBEBMJNEE + 1)).ALPMEPIIDAI();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnSelectedSpotChanged, JFDBEBMJNEE, null);
		}
	}

	public void NDNOLLAODDM(bool HAGLNLAFGNA)
	{
		if (HJDCOMJPJGI == null)
		{
			return;
		}
		HJDCOMJPJGI.BODIFNDGEAL(HAGLNLAFGNA);
		if (HAGLNLAFGNA)
		{
			return;
		}
		PFHPAGKFFLD = -1;
		foreach (KeyValuePair<int, MFHHPFBJNNE> item in BMDPJBBEOCL.get_Item(FEPFKAGJCAB))
		{
			item.Value.JDNEABLJOJE(JEJHGNMCAML: false);
		}
	}

	public void NKEGLMEHJNH(uint MJLLEPHPENL, int JFDBEBMJNEE, bool JMIBAFKJDJF)
	{
		if (KGEKCLLKCKA.get_Item(MJLLEPHPENL).ContainsKey(JFDBEBMJNEE) && KGEKCLLKCKA.get_Item(MJLLEPHPENL).get_Item(JFDBEBMJNEE) != null)
		{
			KGEKCLLKCKA.get_Item(MJLLEPHPENL).get_Item(JFDBEBMJNEE).BODIFNDGEAL(JMIBAFKJDJF);
		}
	}

	public void BGGNPPHALKA(LMAIIFAKIDH.GHEONPMNLGE GELGOBKOBBK)
	{
		int key = DCOLELAPOLL(GELGOBKOBBK);
		if (KGEKCLLKCKA.get_Item(FEPFKAGJCAB).ContainsKey(key) && KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(key) != null)
		{
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).get_Item(key).GCOIBHGFMOC();
			KGEKCLLKCKA.get_Item(FEPFKAGJCAB).Remove(key);
		}
	}

	private void AAIBBMNPFKM(uint MJLLEPHPENL)
	{
		NIEPPKIKEJM.Add(MJLLEPHPENL, new List<Transform>());
		GKJDAEJBNBK.Add(MJLLEPHPENL, new List<Transform>());
		ANAJKELPEAE.Add(MJLLEPHPENL, new List<Transform>());
		KGEKCLLKCKA.Add(MJLLEPHPENL, new Dictionary<int, KAFBGFFKCBA>());
		IGNFLDMEPDM.Add(MJLLEPHPENL, new List<uint>());
		DCHKEJNNPKO.Add(MJLLEPHPENL, new List<Transform>());
		ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FDNIBPPDOOK(MJLLEPHPENL);
		if (activityKittycafe2ArticleModel == null || activityKittycafe2ArticleModel.PKCMHEJCJNC.GPDDACIFEMK != 3)
		{
			return;
		}
		Transform iIHMKDNGOAA = activityKittycafe2ArticleModel.AKDDMOLDNOI().GBNCDMBLKMC().transform;
		POJJAPLJFGN dataById = LKPKEOCIFAI.NFKCCCEGIBN.GetDataById(MJLLEPHPENL);
		if (dataById == null || dataById.KJDGFOJPJCL == null || dataById.KJDGFOJPJCL.Length == 0)
		{
			return;
		}
		JAJFPFMAKBI jAJFPFMAKBI = null;
		foreach (uint item in dataById.KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById2 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(dataById2.OAECAMNLCID))
			{
				jAJFPFMAKBI = dataById2;
			}
		}
		if (jAJFPFMAKBI == null)
		{
			return;
		}
		iIHMKDNGOAA = MMJCJHGDHGJ.ELKJBCBJPNG(iIHMKDNGOAA, jAJFPFMAKBI.NFAFOKCJINK);
		foreach (string item2 in IKFMNCCBFCG)
		{
			Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(iIHMKDNGOAA, item2);
			if (transform == null)
			{
				continue;
			}
			ANAJKELPEAE.get_Item(MJLLEPHPENL).Add(transform);
			Transform transform2 = MMJCJHGDHGJ.ELKJBCBJPNG(iIHMKDNGOAA, "Outline");
			if (transform2 == null)
			{
				continue;
			}
			OCPKOJOMJJE.IBHLNCGFODE(transform2.gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			switch (item2)
			{
			case "Cat_01":
			{
				Transform transform4 = MMJCJHGDHGJ.ELKJBCBJPNG(transform2, "activity_kittycafe2_01");
				if (!(transform4 == null))
				{
					NIEPPKIKEJM.get_Item(MJLLEPHPENL).Add(transform4);
					GKJDAEJBNBK.get_Item(MJLLEPHPENL).Add(transform4);
					IGNFLDMEPDM.get_Item(MJLLEPHPENL).Add(jAJFPFMAKBI.AIPMEHDLOGA[0]);
				}
				break;
			}
			case "Cat_02":
			{
				Transform transform5 = MMJCJHGDHGJ.ELKJBCBJPNG(transform2, "activity_kittycafe2_02");
				if (!(transform5 == null))
				{
					NIEPPKIKEJM.get_Item(MJLLEPHPENL).Add(transform5);
					GKJDAEJBNBK.get_Item(MJLLEPHPENL).Add(transform5);
					IGNFLDMEPDM.get_Item(MJLLEPHPENL).Add(jAJFPFMAKBI.AIPMEHDLOGA[1]);
				}
				break;
			}
			case "Cat_03":
			{
				Transform transform3 = MMJCJHGDHGJ.ELKJBCBJPNG(transform2, "activity_kittycafe2_03");
				if (!(transform3 == null))
				{
					NIEPPKIKEJM.get_Item(MJLLEPHPENL).Add(transform3);
					GKJDAEJBNBK.get_Item(MJLLEPHPENL).Add(transform3);
					IGNFLDMEPDM.get_Item(MJLLEPHPENL).Add(jAJFPFMAKBI.AIPMEHDLOGA[2]);
				}
				break;
			}
			}
		}
		for (int i = 0; i < LGODCMDOGJE.Count; i++)
		{
			Transform transform6 = MMJCJHGDHGJ.ELKJBCBJPNG(iIHMKDNGOAA, LGODCMDOGJE.get_Item(i));
			if (!(transform6 == null))
			{
				DCHKEJNNPKO.get_Item(MJLLEPHPENL).Add(transform6);
			}
		}
	}
}
