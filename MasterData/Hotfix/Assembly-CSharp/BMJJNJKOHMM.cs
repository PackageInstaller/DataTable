using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;

public class BMJJNJKOHMM : Singleton<BMJJNJKOHMM>
{
	private Dictionary<uint, HEPPGHDNINF> GCHNPDHGJJC = new Dictionary<uint, HEPPGHDNINF>();

	private Dictionary<uint, bool> AHICDKLNOKG = new Dictionary<uint, bool>();

	private Dictionary<uint, bool> PLPEGMBDHMD = new Dictionary<uint, bool>();

	private Dictionary<uint, uint> NHEICEILKKE = new Dictionary<uint, uint>();

	private void DKNDKEJIJOD(MNMFKFHAJAM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.DPMHBEEGHBA)
		{
			foreach (uint item in IHIJNGMLPPK.BJHIGAPDGBP)
			{
				PLPEGMBDHMD.set_Item(item, true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(41606u, null);
			return;
		}
		foreach (uint item2 in IHIJNGMLPPK.BJHIGAPDGBP)
		{
			AHICDKLNOKG.set_Item(item2, true);
		}
	}

	public void HIEEPMPIBJD()
	{
	}

	public void EKKFPACFJGE(List<string> AKOKPKEKPIM, List<int> IAJKNAHHNHI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NKOOOAOOAIB nKOOOAOOAIB = new NKOOOAOOAIB
		{
			DPMHBEEGHBA = false
		};
		List<uint> list = JKPLHNMLFKI(AKOKPKEKPIM);
		nKOOOAOOAIB.BJHIGAPDGBP.AddRange(list);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nKOOOAOOAIB, JJKNCOLEFOO);
		NKOOOAOOAIB nKOOOAOOAIB2 = new NKOOOAOOAIB
		{
			DPMHBEEGHBA = true
		};
		List<uint> values = IKJKCIJBNGO(list, IAJKNAHHNHI);
		nKOOOAOOAIB2.BJHIGAPDGBP.AddRange(values);
		for (int i = 0; i < list.Count; i++)
		{
			uint key = list.get_Item(i);
			if (i < IAJKNAHHNHI.Count)
			{
				NHEICEILKKE.set_Item(key, (uint)IAJKNAHHNHI.get_Item(i));
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nKOOOAOOAIB2, JJKNCOLEFOO);
	}

	public bool FIJFECHLGDD(uint IHCHOJFOAAJ)
	{
		AHICDKLNOKG.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public uint NMAABJDIGLD(uint BHOGADKFOCF, uint PAPNJOHELJJ)
	{
		HOCIAPJBGFO dataById = LKPKEOCIFAI.ECFLMDEMPIA.GetDataById(BHOGADKFOCF);
		for (int i = 0; i < dataById.MEKILAIFELI.Count; i++)
		{
			uint num = dataById.MEKILAIFELI[i];
			if (PAPNJOHELJJ == num && i < dataById.MEKILAIFELI.Count - 1)
			{
				return dataById.MEKILAIFELI[i + 1];
			}
		}
		return 0u;
	}

	public void ADJOPEAABBE()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EBPNKPLKEOL>(AFKDMDMGOAJ.MsgScGetLobbbyAvgDuoInfo, PJBGILLPPPK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MNMFKFHAJAM>(AFKDMDMGOAJ.MsgScLobbyWatchAvgDuo, DKNDKEJIJOD);
	}

	private void PJBGILLPPPK(EBPNKPLKEOL IHIJNGMLPPK)
	{
		GCHNPDHGJJC.Clear();
		AHICDKLNOKG.Clear();
		PLPEGMBDHMD.Clear();
		foreach (KeyValuePair<uint, bool> item in IHIJNGMLPPK.JKFBANODKOO)
		{
			AHICDKLNOKG.Add(item.Key, value: true);
		}
		foreach (KeyValuePair<uint, bool> item2 in IHIJNGMLPPK.IGNKLCHJPIE)
		{
			PLPEGMBDHMD.Add(item2.Key, value: true);
		}
		List<HOCIAPJBGFO> list = LKPKEOCIFAI.ECFLMDEMPIA.GetList();
		NHEICEILKKE.Clear();
		foreach (HOCIAPJBGFO item3 in list)
		{
			HEPPGHDNINF hEPPGHDNINF = new HEPPGHDNINF
			{
				PGOIBKFGLIA = item3.DJAJFGJAAFC
			};
			for (int i = 0; i < item3.BDJKFGJJKEC.Count; i++)
			{
				uint num = item3.BDJKFGJJKEC[i];
				HJMOHGOFPAN dataById = LKPKEOCIFAI.OOADFNOPMBA.GetDataById(num);
				bool flag = IHIJNGMLPPK.JKFBANODKOO.ContainsKey(num) || i == 0;
				HEPPGHDNINF.ICIAMANHJCM iCIAMANHJCM = new HEPPGHDNINF.ICIAMANHJCM
				{
					PGOIBKFGLIA = item3.DJAJFGJAAFC,
					IGEOKNILOCF = flag,
					GICFPAGICGE = num
				};
				if (flag)
				{
					AHICDKLNOKG.set_Item(num, true);
				}
				uint num2 = 0u;
				foreach (uint item4 in dataById.DJKANHEFDDG)
				{
					bool flag2 = IHIJNGMLPPK.IGNKLCHJPIE.ContainsKey(item4);
					iCIAMANHJCM.ACAEJANJGBG.Add(item4, flag2);
					if (flag2 && IHIJNGMLPPK.IGNKLCHJPIE[item4])
					{
						NHEICEILKKE.set_Item(num, num2);
					}
					num2++;
				}
				if (num2 == 0)
				{
					NHEICEILKKE.set_Item(num, num2);
				}
				hEPPGHDNINF.ELOKLGCOAEB.Add(num, iCIAMANHJCM);
			}
			GCHNPDHGJJC.Add(item3.DJAJFGJAAFC, hEPPGHDNINF);
		}
	}

	public HEPPGHDNINF KMAKJNJGHJJ(uint IHCHOJFOAAJ)
	{
		GCHNPDHGJJC.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public static List<uint> DFHBADPIPPG(KIFAHDCJPML JNDFOMBONDE)
	{
		List<uint> list = new List<uint>();
		uint num = BNBIEELLEML.HHDLIAPMGCE(JNDFOMBONDE, KLDJMLMACHB.IsoDualInteraction);
		EFMNBKOPFBF dataById = LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num);
		if (dataById == null)
		{
			return list;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(repeatedField[i], HOMJKCMHFCE.AMIMOHLAOML.LobbyIsoDualInteraction))
			{
				list.Add(repeatedField[i]);
			}
		}
		return list;
	}

	public bool DNEBAMBOAPE(uint IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.OOADFNOPMBA.GetDataById(IHCHOJFOAAJ)?.OIELIJDHPAP ?? false;
	}

	private List<uint> JKPLHNMLFKI(List<string> IMBANOKEADL)
	{
		List<uint> list = new List<uint>();
		LKPKEOCIFAI.OOADFNOPMBA.ForcePreLoadAll();
		List<HJMOHGOFPAN> list2 = LKPKEOCIFAI.OOADFNOPMBA.GetList();
		foreach (string item in IMBANOKEADL)
		{
			foreach (HJMOHGOFPAN item2 in list2)
			{
				if (item2.AHCFNPDFKIC.Equals(item))
				{
					list.Add(item2.IHCHOJFOAAJ);
					break;
				}
			}
		}
		return list;
	}

	public bool NKFINFALILP(uint IHCHOJFOAAJ)
	{
		PLPEGMBDHMD.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public void LCBOOAFNCKO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EBPNKPLKEOL>(AFKDMDMGOAJ.MsgScGetLobbbyAvgDuoInfo, PJBGILLPPPK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MNMFKFHAJAM>(AFKDMDMGOAJ.MsgScLobbyWatchAvgDuo, DKNDKEJIJOD);
	}

	public List<uint> PPEFCBHADIC(int BHOGADKFOCF)
	{
		List<uint> list = new List<uint>();
		HOCIAPJBGFO dataById = LKPKEOCIFAI.ECFLMDEMPIA.GetDataById(BHOGADKFOCF);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.MEKILAIFELI)
		{
			if (NHEICEILKKE.TryGetValue(item, out var value))
			{
				list.Add(value);
			}
			else
			{
				list.Add(0u);
			}
		}
		return list;
	}

	public void KFIABAFBAFE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IHBENMLCJFP dKMPBDOFJNA = new IHBENMLCJFP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private List<uint> IKJKCIJBNGO(List<uint> DCMHALEJPEH, List<int> BOKDONDBEBP)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < DCMHALEJPEH.Count; i++)
		{
			HJMOHGOFPAN dataById = LKPKEOCIFAI.OOADFNOPMBA.GetDataById(DCMHALEJPEH.get_Item(i));
			if (BOKDONDBEBP.Count > i)
			{
				list.Add(dataById.DJKANHEFDDG[BOKDONDBEBP.get_Item(i)]);
			}
		}
		return list;
	}

	public bool MAEHBIDPLCO(uint FCPGFIFHLFO)
	{
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
		if (kOALNCOOKKG == null)
		{
			return false;
		}
		foreach (KODADNOCELN item in kOALNCOOKKG.MDDAAOBADCH)
		{
			uint num = BNBIEELLEML.HHDLIAPMGCE(item.JNDFOMBONDE, KLDJMLMACHB.IsoDualInteraction);
			EFMNBKOPFBF dataById = LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.BJHIGAPDGBP)
			{
				if (PGCDLFJOLEL.OOCOIBFDPPE(NGNCPDILFCJ.NKOPJAHAIPA + item2, 0) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
