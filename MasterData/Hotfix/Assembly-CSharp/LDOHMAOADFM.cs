using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public class LDOHMAOADFM : PNIJFNJEHDI
{
	private const uint DIGLOEKEKOM = 99993000u;

	private Dictionary<uint, Action<uint>> AGCMOMPDPLD = new Dictionary<uint, Action<uint>>();

	private Dictionary<uint, Action<uint>> LGDNBHHGMJK = new Dictionary<uint, Action<uint>>();

	private Dictionary<uint, List<IHHBMCADHEK>> LEKBFOGBBFF = new Dictionary<uint, List<IHHBMCADHEK>>();

	public static uint ONPCFJLBFBD = 100000u;

	private List<uint> DOEFCADDCAA = new List<uint>();

	public IHHBMCADHEK DENEADNFHLI;

	public GPDCPOHFKPD HBBPKJGBCEM;

	private bool BNJAKMCEBBJ;

	private INDMBFPAEKH HFAJPIDAPOB;

	private uint CCPMJLDEJJM;

	public GPDCPOHFKPD GMDCLLADOAM;

	private bool AEJNMJAPPMC;

	private INDMBFPAEKH HPJKMAFBPFC;

	private Dictionary<int, Dictionary<int, GameObject>> JJMNKKONLEA = new Dictionary<int, Dictionary<int, GameObject>>();

	private Dictionary<int, Dictionary<int, uint>> NGHKNGFGIFC = new Dictionary<int, Dictionary<int, uint>>();

	private void NIDGOCHJPKJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == 44015)
		{
			NCCPFCFLGFA(101u);
		}
		if (num == 44017 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMaylingConfig))
		{
			Singleton<INJOENDPKPA>.Instance.FNCCKCKLDPA();
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, NIDGOCHJPKJ);
	}

	private bool LOGOGHLKOGK(uint CLJKOPMDEHI)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.NAHEPDAHGII.EOHAPEACFNA.Contains(CLJKOPMDEHI))
		{
			return false;
		}
		return true;
	}

	private void CHICLJNEOAB(GPDCPOHFKPD OLFNFBHBBGC, uint CLJKOPMDEHI)
	{
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(CLJKOPMDEHI);
		if (dataById == null)
		{
			return;
		}
		if (!LEKBFOGBBFF.TryGetValue(CLJKOPMDEHI, out var value))
		{
			value = new List<IHHBMCADHEK>();
			LEKBFOGBBFF.Add(CLJKOPMDEHI, value);
		}
		for (int i = 0; i < dataById.FIPEMHKGJEO.Count; i++)
		{
			uint num = dataById.FIPEMHKGJEO[i];
			IHHBMCADHEK iHHBMCADHEK = null;
			switch (num)
			{
			case 622u:
				iHHBMCADHEK = new BJGNDEHOJJF();
				((BJGNDEHOJJF)iHHBMCADHEK).PKBKGFGNFBL(OLFNFBHBBGC);
				break;
			case 612u:
				iHHBMCADHEK = new CJHFNILCGBA();
				((CJHFNILCGBA)iHHBMCADHEK).PKBKGFGNFBL(OLFNFBHBBGC);
				if (CLJKOPMDEHI == LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM)
				{
					DENEADNFHLI = iHHBMCADHEK;
				}
				break;
			case 623u:
				iHHBMCADHEK = new KNLNEGEKAEH();
				((KNLNEGEKAEH)iHHBMCADHEK).PKBKGFGNFBL(OLFNFBHBBGC);
				break;
			case 629u:
				iHHBMCADHEK = new CKJFGCJGOKC();
				((CKJFGCJGOKC)iHHBMCADHEK).PKBKGFGNFBL(OLFNFBHBBGC);
				break;
			case 630u:
				iHHBMCADHEK = new HEENMLNPENK();
				((HEENMLNPENK)iHHBMCADHEK).PKBKGFGNFBL(OLFNFBHBBGC);
				break;
			}
			if (iHHBMCADHEK != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(iHHBMCADHEK);
				value.Add(iHHBMCADHEK);
			}
		}
	}

	public void FEFKAGIMGJC(GameObject BNBKLIAJHEB)
	{
		if (!JJMNKKONLEA.ContainsKey(BNBKLIAJHEB.GetHashCode()))
		{
			JJMNKKONLEA.Add(BNBKLIAJHEB.GetHashCode(), new Dictionary<int, GameObject>());
		}
		if (!NGHKNGFGIFC.ContainsKey(BNBKLIAJHEB.GetHashCode()))
		{
			NGHKNGFGIFC.Add(BNBKLIAJHEB.GetHashCode(), new Dictionary<int, uint>());
		}
		RepeatedField<uint> repeatedField = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK.DPOFEFNKBDA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			IDHAMFOJOPO(i, repeatedField[i], BNBKLIAJHEB);
		}
	}

	private void GOAOMIMGDNL(GPDCPOHFKPD OLFNFBHBBGC, INDMBFPAEKH GMOJBJGKKIG)
	{
		if (GMOJBJGKKIG.HKPFCJPBJHF.Length > 0)
		{
			OLFNFBHBBGC.KDKCAPJFFCL(GMOJBJGKKIG.DHFDLIIJLKP, GMOJBJGKKIG.HKPFCJPBJHF, GMOJBJGKKIG.AANMCCJCHEP, GMOJBJGKKIG.CDBNCCMKIHP);
		}
		else
		{
			OLFNFBHBBGC.IKHNGIPMLDD(GMOJBJGKKIG.DHFDLIIJLKP);
		}
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		MODICEEOPPK();
		LEKBFOGBBFF.Clear();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= MLFDDCJFJMM;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN -= GBMLOPPDCKN;
	}

	public void KKIEHJJHGON(GameObject NPDOCAAMBGK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	public void PBMFFGLCOGD(uint IHCHOJFOAAJ)
	{
		if (HBBPKJGBCEM != null)
		{
			if (HFAJPIDAPOB.IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return;
			}
			EKEPNILOMCD(CCPMJLDEJJM);
			CCPMJLDEJJM = 0u;
		}
		HFAJPIDAPOB = LKPKEOCIFAI.LFOLBPCKLGE.GetDataById(IHCHOJFOAAJ);
		if (HFAJPIDAPOB != null)
		{
			BNJAKMCEBBJ = true;
			CCPMJLDEJJM = HFAJPIDAPOB.DFIEAENAOEP;
			HBBPKJGBCEM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.NPC, LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.BPKHPPEIBDM.transform, 0u, new Vector3((float)HFAJPIDAPOB.CIFGCLAPDHI[0], (float)HFAJPIDAPOB.CIFGCLAPDHI[1], (float)HFAJPIDAPOB.CIFGCLAPDHI[2]), Quaternion.Euler((float)HFAJPIDAPOB.LLKOLAIIBDB[0], (float)HFAJPIDAPOB.LLKOLAIIBDB[1], (float)HFAJPIDAPOB.LLKOLAIIBDB[2]), CCPMJLDEJJM + 99993000, GIMELGPBOLL, IBGDHGAEIGC: false, OGDLOCNGFKM: true, 0u, null, IICBFEDAKPH: false, OMMCDCHEIBA: true, BDLNFNCOEOI: true, CCPMJLDEJJM);
		}
	}

	public void LGEHBJGCLAJ(GameObject BNBKLIAJHEB)
	{
		if (!JJMNKKONLEA.ContainsKey(BNBKLIAJHEB.GetHashCode()) || !NGHKNGFGIFC.ContainsKey(BNBKLIAJHEB.GetHashCode()))
		{
			return;
		}
		foreach (GameObject value in JJMNKKONLEA.get_Item(BNBKLIAJHEB.GetHashCode()).Values)
		{
			if (value != null)
			{
				KKIEHJJHGON(value);
			}
		}
		NGHKNGFGIFC.get_Item(BNBKLIAJHEB.GetHashCode()).Clear();
		NGHKNGFGIFC.Remove(BNBKLIAJHEB.GetHashCode());
		JJMNKKONLEA.get_Item(BNBKLIAJHEB.GetHashCode()).Clear();
		JJMNKKONLEA.Remove(BNBKLIAJHEB.GetHashCode());
	}

	private void GBMLOPPDCKN(uint AFLCEBKJOLG, bool GCKEDKNLKBF)
	{
		foreach (KeyValuePair<uint, Action<uint>> item in AGCMOMPDPLD)
		{
			item.Value(AFLCEBKJOLG);
		}
	}

	public void NCCPFCFLGFA(uint FGGOFDJBDKM)
	{
		if (!LOGOGHLKOGK(LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM) || HBBPKJGBCEM != null || BNJAKMCEBBJ || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMayling))
		{
			return;
		}
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM);
		if (dataById != null)
		{
			HFAJPIDAPOB = LKPKEOCIFAI.LFOLBPCKLGE.GetDataById(dataById.NCAGOAPHEGC[0]);
			if (HFAJPIDAPOB != null && HFAJPIDAPOB.DFIEAENAOEP == FGGOFDJBDKM)
			{
				CCPMJLDEJJM = FGGOFDJBDKM;
				BNJAKMCEBBJ = true;
				HBBPKJGBCEM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.NPC, LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.BPKHPPEIBDM.transform, 0u, new Vector3((float)HFAJPIDAPOB.CIFGCLAPDHI[0], (float)HFAJPIDAPOB.CIFGCLAPDHI[1], (float)HFAJPIDAPOB.CIFGCLAPDHI[2]), Quaternion.Euler((float)HFAJPIDAPOB.LLKOLAIIBDB[0], (float)HFAJPIDAPOB.LLKOLAIIBDB[1], (float)HFAJPIDAPOB.LLKOLAIIBDB[2]), FGGOFDJBDKM + 99993000, GIMELGPBOLL, IBGDHGAEIGC: false, OGDLOCNGFKM: true, 0u, null, IICBFEDAKPH: false, OMMCDCHEIBA: true, BDLNFNCOEOI: true, FGGOFDJBDKM);
			}
		}
	}

	private void GIMELGPBOLL(GPDCPOHFKPD OLFNFBHBBGC)
	{
		BNJAKMCEBBJ = false;
		CHICLJNEOAB(OLFNFBHBBGC, LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM);
		GOAOMIMGDNL(HBBPKJGBCEM, HFAJPIDAPOB);
		OLFNFBHBBGC.KDLNLJIGJOE(OLFNFBHBBGC.CJGMPBIJDOL == BMBAMAFMGMP.NPC && !Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF() && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/MayLingTopIcon");
	}

	private void IJCPLMOMKOC(GPDCPOHFKPD OLFNFBHBBGC)
	{
		BNJAKMCEBBJ = false;
		CHICLJNEOAB(OLFNFBHBBGC, LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO);
		GOAOMIMGDNL(GMDCLLADOAM, HPJKMAFBPFC);
		FEFKAGIMGJC(GMDCLLADOAM.LLJMDMEOLKJ);
	}

	public void IDHAMFOJOPO(int MFKPKHGPOCK, uint DFLCFELFHKC, GameObject BNBKLIAJHEB)
	{
		if (!JJMNKKONLEA.ContainsKey(BNBKLIAJHEB.GetHashCode()))
		{
			JJMNKKONLEA.Add(BNBKLIAJHEB.GetHashCode(), new Dictionary<int, GameObject>());
		}
		if (!NGHKNGFGIFC.ContainsKey(BNBKLIAJHEB.GetHashCode()))
		{
			NGHKNGFGIFC.Add(BNBKLIAJHEB.GetHashCode(), new Dictionary<int, uint>());
		}
		Dictionary<int, GameObject> dictionary = JJMNKKONLEA.get_Item(BNBKLIAJHEB.GetHashCode());
		Dictionary<int, uint> dictionary2 = NGHKNGFGIFC.get_Item(BNBKLIAJHEB.GetHashCode());
		if (!dictionary2.ContainsKey(MFKPKHGPOCK) || dictionary2.get_Item(MFKPKHGPOCK) != DFLCFELFHKC)
		{
			if (!dictionary2.ContainsKey(MFKPKHGPOCK) && !dictionary.ContainsKey(MFKPKHGPOCK))
			{
				dictionary2.Add(MFKPKHGPOCK, 0u);
				dictionary.Add(MFKPKHGPOCK, null);
			}
			if (dictionary.get_Item(MFKPKHGPOCK) != null)
			{
				KKIEHJJHGON(dictionary.get_Item(MFKPKHGPOCK));
				dictionary.set_Item(MFKPKHGPOCK, (GameObject)null);
			}
			if (DFLCFELFHKC != 0 && BNBKLIAJHEB != null)
			{
				EGOAJDKJOJL dataById = LKPKEOCIFAI.AGPBDGPDJKH.GetDataById(DFLCFELFHKC);
				Transform head = BNBKLIAJHEB.GetComponentInChildren<ModelBonesGroup>().Head;
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(dataById.MJFBLBIJOFG);
				LBJGHCCDLCI(gameObject, head, MFKPKHGPOCK);
				dictionary.set_Item(MFKPKHGPOCK, gameObject);
			}
			dictionary2.set_Item(MFKPKHGPOCK, DFLCFELFHKC);
		}
	}

	public void LBJGHCCDLCI(GameObject NPDOCAAMBGK, Transform FOOHJCGLNMM, int MFKPKHGPOCK)
	{
		if (NPDOCAAMBGK != null)
		{
			NPDOCAAMBGK.transform.SetParent(FOOHJCGLNMM);
			LEPPMJMDLIE dataById = LKPKEOCIFAI.GLIFOAKLKNO.GetDataById(MFKPKHGPOCK + 1);
			if (dataById != null)
			{
				NPDOCAAMBGK.transform.localPosition = new Vector3((float)dataById.OLFDGJNMBBB[0], (float)dataById.OLFDGJNMBBB[1], (float)dataById.OLFDGJNMBBB[2]);
				NPDOCAAMBGK.transform.localEulerAngles = new Vector3((float)dataById.MBENOFMFPCL[0], (float)dataById.MBENOFMFPCL[1], (float)dataById.MBENOFMFPCL[2]);
			}
		}
	}

	private void LLAFGECPEEC(uint CLJKOPMDEHI)
	{
		if (LEKBFOGBBFF.TryGetValue(CLJKOPMDEHI, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(value.get_Item(i));
			}
		}
	}

	public void EKEPNILOMCD(uint FGGOFDJBDKM)
	{
		if (HBBPKJGBCEM != null && HBBPKJGBCEM.IDCDOBMGOKG == FGGOFDJBDKM + 99993000)
		{
			BNJAKMCEBBJ = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.JNCJOOKMONO(HBBPKJGBCEM.IDCDOBMGOKG, HBBPKJGBCEM.GHOANJEJADK);
			LLAFGECPEEC(LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM);
			HBBPKJGBCEM = null;
			HFAJPIDAPOB = null;
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		BKLNOBHICGJ();
		LEKBFOGBBFF.Clear();
		AGCMOMPDPLD = new Dictionary<uint, Action<uint>>
		{
			{
				LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM,
				NCCPFCFLGFA
			},
			{
				LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO,
				GMDPLHOLAOB
			}
		};
		LGDNBHHGMJK = new Dictionary<uint, Action<uint>>
		{
			{
				LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM,
				EKEPNILOMCD
			},
			{
				LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO,
				HOKHOJMNIAO
			}
		};
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += MLFDDCJFJMM;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN += GBMLOPPDCKN;
		DOEFCADDCAA.Clear();
		LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
		foreach (LEHLFIHMDPK item2 in LKPKEOCIFAI.AKFPNKIJMND.GetList())
		{
			if (item2.JIIPDDKNOML == 2)
			{
				uint item = item2.PKIOIDKPECP;
				DOEFCADDCAA.Add(item);
			}
		}
	}

	private void HOKHOJMNIAO(uint FGGOFDJBDKM)
	{
		if (GMDCLLADOAM != null && GMDCLLADOAM.IDCDOBMGOKG == FGGOFDJBDKM + 99993000)
		{
			LGEHBJGCLAJ(GMDCLLADOAM.LLJMDMEOLKJ);
			AEJNMJAPPMC = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.JNCJOOKMONO(GMDCLLADOAM.IDCDOBMGOKG, GMDCLLADOAM.GHOANJEJADK);
			LLAFGECPEEC(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO);
			GMDCLLADOAM = null;
			HPJKMAFBPFC = null;
		}
	}

	public List<uint> MAFINMMFNBI()
	{
		List<uint> list = new List<uint>();
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMayling) && LOGOGHLKOGK(LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM))
		{
			list.Add(LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM);
		}
		if (LOGOGHLKOGK(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO))
		{
			list.Add(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO);
		}
		return list;
	}

	public void CAPALPFCPFO(bool IDJOLHPECMD)
	{
		HBBPKJGBCEM?.FJCKNDEFDKB(IDJOLHPECMD);
	}

	private void MLFDDCJFJMM(uint AFLCEBKJOLG, bool FKDDHFJGMLJ)
	{
		foreach (KeyValuePair<uint, Action<uint>> item in LGDNBHHGMJK)
		{
			item.Value(AFLCEBKJOLG);
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, NIDGOCHJPKJ);
	}

	public void KBMLGJFDGAN(uint IHCHOJFOAAJ)
	{
		if (HBBPKJGBCEM != null && HFAJPIDAPOB.IHCHOJFOAAJ == IHCHOJFOAAJ)
		{
			FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM);
			if (dataById == null)
			{
				EKEPNILOMCD(CCPMJLDEJJM);
				CCPMJLDEJJM = 0u;
			}
			else if (dataById.NCAGOAPHEGC[0] != IHCHOJFOAAJ)
			{
				EKEPNILOMCD(CCPMJLDEJJM);
				CCPMJLDEJJM = 0u;
				NCCPFCFLGFA(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			}
		}
	}

	private void GMDPLHOLAOB(uint FGGOFDJBDKM)
	{
		if (!LOGOGHLKOGK(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO) || !DOEFCADDCAA.Contains(FGGOFDJBDKM))
		{
			return;
		}
		uint curSelFlowerRoomId = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId;
		if (GMDCLLADOAM != null && GMDCLLADOAM.IDCDOBMGOKG != curSelFlowerRoomId + 99993000)
		{
			HOKHOJMNIAO(GMDCLLADOAM.IDCDOBMGOKG - 99993000);
		}
		if (GMDCLLADOAM != null || AEJNMJAPPMC)
		{
			return;
		}
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO);
		if (dataById == null || FGGOFDJBDKM != curSelFlowerRoomId)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < dataById.NCAGOAPHEGC.Count; i++)
		{
			HPJKMAFBPFC = LKPKEOCIFAI.LFOLBPCKLGE.GetDataById(dataById.NCAGOAPHEGC[i]);
			if (HPJKMAFBPFC.DFIEAENAOEP == FGGOFDJBDKM)
			{
				flag = true;
				break;
			}
		}
		if (flag && HPJKMAFBPFC != null)
		{
			AEJNMJAPPMC = true;
			GMDCLLADOAM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.NPC, LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.BPKHPPEIBDM.transform, 0u, new Vector3((float)HPJKMAFBPFC.CIFGCLAPDHI[0], (float)HPJKMAFBPFC.CIFGCLAPDHI[1], (float)HPJKMAFBPFC.CIFGCLAPDHI[2]), Quaternion.Euler((float)HPJKMAFBPFC.LLKOLAIIBDB[0], (float)HPJKMAFBPFC.LLKOLAIIBDB[1], (float)HPJKMAFBPFC.LLKOLAIIBDB[2]), FGGOFDJBDKM + 99993000, IJCPLMOMKOC, IBGDHGAEIGC: false, OGDLOCNGFKM: true, 0u, null, IICBFEDAKPH: false, OMMCDCHEIBA: true, BDLNFNCOEOI: true, FGGOFDJBDKM);
		}
	}
}
