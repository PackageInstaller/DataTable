using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class JIOGEJPBIEP : Singleton<JIOGEJPBIEP>
{
	[CompilerGenerated]
	private sealed class OCGJLFBNBOL
	{
		public JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP questType;

		public uint[] uniqueID;

		internal void HBGFNNFDPGL(int ret)
		{
			if (ret == -1000001)
			{
				switch (questType)
				{
				case JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide:
					Singleton<MessageSystemEx>.Instance.SendMessage(301076u, uniqueID);
					break;
				case JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily:
					Singleton<MessageSystemEx>.Instance.SendMessage(301082u, uniqueID);
					break;
				}
			}
		}

		public OCGJLFBNBOL()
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

	private Dictionary<uint, JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP> DHNILBAENPG = new Dictionary<uint, JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP>();

	private Dictionary<uint, DHBLIJOFKJI> NHCDLIALELE = new Dictionary<uint, DHBLIJOFKJI>();

	private Dictionary<uint, JMJIHBDNBHF> FCHNDJDGJJI = new Dictionary<uint, JMJIHBDNBHF>();

	public DIOOFOPGADF MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return MEJECKHFAJK((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public PNJFNFMIEAA LEALLLBDBLN(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (PJJEOBAKIAN(JDHFDOCGBMJ, HDBFGMFFHOE))
		{
			if (PFFEHNLGLAG(JDHFDOCGBMJ, HDBFGMFFHOE))
			{
				return PNJFNFMIEAA.Received;
			}
			return PNJFNFMIEAA.CanReceive;
		}
		return PNJFNFMIEAA.NotComplete;
	}

	public void IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ICODLFMKOMH iCODLFMKOMH = new ICODLFMKOMH();
		iCODLFMKOMH.AICJDAFFBNB.Add(HDBFGMFFHOE);
		iCODLFMKOMH.NLCEOGLCJCH = JDHFDOCGBMJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iCODLFMKOMH, JJKNCOLEFOO);
	}

	private void FIFNNPNIBEE(uint AIPHNELEOAM, uint FGBALLEPPIP, bool NAPGHCBGDBO = true)
	{
		JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP eCDGNHPHMDP = OMKJDKKIGHH(AIPHNELEOAM);
		if (eCDGNHPHMDP != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Max && NAPGHCBGDBO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(6002u, (uint)eCDGNHPHMDP, FGBALLEPPIP);
		}
	}

	private void LFADCHIMMAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DHNILBAENPG.Count != 0 && DKMPBDOFJNA != null && DKMPBDOFJNA.PGLIFEADPLM is uint && DKMPBDOFJNA.NGKDJOAJPGD is uint)
		{
			uint aIPHNELEOAM = (uint)DKMPBDOFJNA.PGLIFEADPLM;
			uint fGBALLEPPIP = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			FIFNNPNIBEE(aIPHNELEOAM, fGBALLEPPIP);
		}
	}

	public bool LPOHEMKCKOI(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return LPOHEMKCKOI((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public bool CLLAIBHOJJE(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (!FCHNDJDGJJI.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return false;
		}
		if (value.BFAPDIMJEMH == null)
		{
			return false;
		}
		if (value.BFAPDIMJEMH.TryGetValue(HDBFGMFFHOE, out var value2))
		{
			return value2;
		}
		return false;
	}

	public void HIEEPMPIBJD()
	{
		FCHNDJDGJJI.Clear();
		DHNILBAENPG.Clear();
		NHCDLIALELE.Clear();
	}

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP OMKJDKKIGHH(DHBLIJOFKJI AIPHNELEOAM)
	{
		return OMKJDKKIGHH((uint)AIPHNELEOAM);
	}

	public bool PFFEHNLGLAG(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (!FCHNDJDGJJI.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return false;
		}
		if (value.CDLGLPAMBLK == null)
		{
			return false;
		}
		if (value.CDLGLPAMBLK.TryGetValue(HDBFGMFFHOE, out var value2))
		{
			return value2;
		}
		return false;
	}

	private void NMAOJDGEGIJ(HPJMEBEPMPE FJIJPJEHALB)
	{
		FCHNDJDGJJI.TryGetValue((uint)FJIJPJEHALB.NLCEOGLCJCH, out var value);
		if (value == null)
		{
			return;
		}
		foreach (uint item in FJIJPJEHALB.AICJDAFFBNB)
		{
			value.BFAPDIMJEMH[item] = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(6005u, (uint)FJIJPJEHALB.NLCEOGLCJCH, item);
		}
	}

	private void ABBJJKOPFGF(LBGPOBDBGOB FJIJPJEHALB)
	{
		NMENMPMGIGE(FJIJPJEHALB.ACKBJCHJADL.BMFAOGJCOKA);
		if (DHNILBAENPG.Count != 0)
		{
			return;
		}
		DHNILBAENPG = new Dictionary<uint, JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP>(FJIJPJEHALB.GMLEIJNCMHN.Count);
		NHCDLIALELE = new Dictionary<uint, DHBLIJOFKJI>(FJIJPJEHALB.GMLEIJNCMHN.Count);
		foreach (NIHMOGFKEDC item in FJIJPJEHALB.GMLEIJNCMHN)
		{
			uint key = (uint)item.IIBBFIKLKGA;
			if (DHNILBAENPG.ContainsKey(key))
			{
				Debug.LogError($"QuestType与CounterType不允许一对多，请联系服务器修改 CounterType：{item.IIBBFIKLKGA}");
				continue;
			}
			DHNILBAENPG.set_Item(key, item.NOHIKMGOGFI);
			NHCDLIALELE.set_Item((uint)item.NOHIKMGOGFI, item.IIBBFIKLKGA);
		}
		CGKPLHBFNCB();
		Singleton<MessageSystemEx>.Instance.SendMessage(6001u, null);
	}

	public long AELAFLKDHGL(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return AELAFLKDHGL((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public MapField<uint, bool> GOOBPODMGPE(uint PAPJDGEPNMB)
	{
		if (!FCHNDJDGJJI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return null;
		}
		return value.CDLGLPAMBLK;
	}

	public uint MFFAEPKEHON(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (NHCDLIALELE.Count == 0)
		{
			return 0u;
		}
		if (!NHCDLIALELE.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return 0u;
		}
		return Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(value, HDBFGMFFHOE);
	}

	public bool PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return PJJEOBAKIAN((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public MapField<uint, bool> GOOBPODMGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB)
	{
		return GOOBPODMGPE((uint)PAPJDGEPNMB);
	}

	public bool PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return PFFEHNLGLAG((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public MapField<uint, bool> FHHMMPJPLKD(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB)
	{
		return FHHMMPJPLKD((uint)PAPJDGEPNMB);
	}

	private void NMENMPMGIGE(IList<JMJIHBDNBHF> AIEDCBONKPD)
	{
		for (int i = 0; i < AIEDCBONKPD.Count; i++)
		{
			JMJIHBDNBHF jMJIHBDNBHF = AIEDCBONKPD.get_Item(i);
			if (FCHNDJDGJJI.TryGetValue((uint)jMJIHBDNBHF.NLCEOGLCJCH, out var value))
			{
				foreach (KeyValuePair<uint, bool> item in jMJIHBDNBHF.CDLGLPAMBLK)
				{
					if (value.CDLGLPAMBLK.ContainsKey(item.Key))
					{
						value.CDLGLPAMBLK[item.Key] = item.Value;
					}
					else
					{
						value.CDLGLPAMBLK.Add(item.Key, item.Value);
					}
				}
				foreach (KeyValuePair<uint, bool> item2 in jMJIHBDNBHF.BFAPDIMJEMH)
				{
					if (value.BFAPDIMJEMH.ContainsKey(item2.Key))
					{
						value.BFAPDIMJEMH[item2.Key] = item2.Value;
					}
					else
					{
						value.BFAPDIMJEMH.Add(item2.Key, item2.Value);
					}
				}
				foreach (KeyValuePair<uint, long> item3 in jMJIHBDNBHF.MFOLMFBDLOD)
				{
					if (value.MFOLMFBDLOD.ContainsKey(item3.Key))
					{
						value.MFOLMFBDLOD[item3.Key] = item3.Value;
					}
					else
					{
						value.MFOLMFBDLOD.Add(item3.Key, item3.Value);
					}
				}
			}
			else
			{
				FCHNDJDGJJI.Add((uint)jMJIHBDNBHF.NLCEOGLCJCH, jMJIHBDNBHF.Clone());
			}
		}
		if (DHNILBAENPG.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(6009u, null);
		}
	}

	public void IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint[] HDBFGMFFHOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ICODLFMKOMH iCODLFMKOMH = new ICODLFMKOMH();
		iCODLFMKOMH.AICJDAFFBNB.Add(HDBFGMFFHOE);
		iCODLFMKOMH.NLCEOGLCJCH = JDHFDOCGBMJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iCODLFMKOMH, JJKNCOLEFOO);
	}

	public bool CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return CLLAIBHOJJE((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP OMKJDKKIGHH(uint AIPHNELEOAM)
	{
		if (DHNILBAENPG.Count == 0)
		{
			return JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Max;
		}
		if (!DHNILBAENPG.TryGetValue(AIPHNELEOAM, out var value))
		{
			return JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Max;
		}
		return value;
	}

	private void MIPHCHDNJDO(JPNCHDIOACL FJIJPJEHALB)
	{
		NMENMPMGIGE(FJIJPJEHALB.BMFAOGJCOKA);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LBGPOBDBGOB>(AFKDMDMGOAJ.MsgScQuestCount, ABBJJKOPFGF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JPNCHDIOACL>(AFKDMDMGOAJ.MsgScCountSection, MIPHCHDNJDO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MIGHMIEDADD>(AFKDMDMGOAJ.MsgScCommonQuestCountUpdate, GENIPJILJNJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LPGDNOPPGHE>(AFKDMDMGOAJ.MsgScCommonQuestCountReset, PLONHBEDBGN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NAEOBIENDAJ>(AFKDMDMGOAJ.MsgScQuestStatusReset, POALEPHNDCC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DAABGJAHEON>(AFKDMDMGOAJ.MsgScCommonQuestTakeReward, ICBMBPOMKHG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HPJMEBEPMPE>(AFKDMDMGOAJ.MsgScCommonQuestTakePhaseReward, NMAOJDGEGIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6000u, LFADCHIMMAL);
	}

	private void CGKPLHBFNCB()
	{
		Dictionary<uint, Dictionary<uint, ulong>> dictionary = Singleton<BKOLMKMKCJA>.Instance.DLHOKMEOPLC;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, Dictionary<uint, ulong>> item in dictionary)
		{
			uint key = item.Key;
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, ulong> item2 in item.Value)
			{
				uint key2 = item2.Key;
				_ = item2.Value;
				FIFNNPNIBEE(key, key2);
			}
		}
	}

	public DIOOFOPGADF MEJECKHFAJK(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (LPOHEMKCKOI(JDHFDOCGBMJ, HDBFGMFFHOE))
		{
			if (CLLAIBHOJJE(JDHFDOCGBMJ, HDBFGMFFHOE))
			{
				return DIOOFOPGADF.Received;
			}
			return DIOOFOPGADF.CanReceive;
		}
		return DIOOFOPGADF.NotComplete;
	}

	public MapField<uint, bool> FHHMMPJPLKD(uint PAPJDGEPNMB)
	{
		if (!FCHNDJDGJJI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return null;
		}
		return value.BFAPDIMJEMH;
	}

	public bool PJJEOBAKIAN(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (!FCHNDJDGJJI.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return false;
		}
		if (value.CDLGLPAMBLK == null)
		{
			return false;
		}
		if (value.CDLGLPAMBLK.TryGetValue(HDBFGMFFHOE, out var _))
		{
			return true;
		}
		return false;
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<OLOPEGPBALI>.Instance.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main))
		{
			OLOPEGPBALI.JIIHPOBAENM jIIHPOBAENM = (OLOPEGPBALI.JIIHPOBAENM)DKMPBDOFJNA.PGLIFEADPLM;
			if (jIIHPOBAENM != OLOPEGPBALI.JIIHPOBAENM.Main)
			{
				_ = 2;
				return;
			}
			HMCHLCOPJCB();
			Singleton<BKOLMKMKCJA>.Instance.GHNKODOKPCA();
		}
	}

	public int JHGJPHCBHMA(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		int result = 0;
		if (!FCHNDJDGJJI.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return result;
		}
		if (value.CDLGLPAMBLK == null)
		{
			return result;
		}
		if (value.CDLGLPAMBLK.TryGetValue(HDBFGMFFHOE, out var value2))
		{
			result = ((!value2) ? 1 : 2);
		}
		return result;
	}

	public long AELAFLKDHGL(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (!FCHNDJDGJJI.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return 0L;
		}
		if (value.MFOLMFBDLOD == null)
		{
			return 0L;
		}
		if (value.MFOLMFBDLOD.TryGetValue(HDBFGMFFHOE, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	private void ICBMBPOMKHG(DAABGJAHEON FJIJPJEHALB)
	{
		if (!FCHNDJDGJJI.TryGetValue((uint)FJIJPJEHALB.NLCEOGLCJCH, out var value) || value == null)
		{
			return;
		}
		foreach (uint item in FJIJPJEHALB.BJJDGJBHGNC)
		{
			value.CDLGLPAMBLK[item] = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(6004u, (uint)FJIJPJEHALB.NLCEOGLCJCH, item);
		}
		if (FJIJPJEHALB.NLCEOGLCJCH == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.GunExamine)
		{
			EOICOPLMKAL eOICOPLMKAL = null;
			foreach (uint item2 in FJIJPJEHALB.BJJDGJBHGNC)
			{
				HLOLDIMHKNO dataById = LKPKEOCIFAI.HMBFEIMKDHC.GetDataById(item2);
				if (eOICOPLMKAL == null)
				{
					eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.NLNIODAMACF);
				}
				eOICOPLMKAL.PIIIILFOBAM(item2);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6011u, (uint)FJIJPJEHALB.NLCEOGLCJCH, FJIJPJEHALB);
	}

	public uint MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return MFFAEPKEHON((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public PNJFNFMIEAA LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		return LEALLLBDBLN((uint)JDHFDOCGBMJ, HDBFGMFFHOE);
	}

	public void KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint[] HDBFGMFFHOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OCGJLFBNBOL CS_0024_003C_003E8__locals7 = new OCGJLFBNBOL();
		CS_0024_003C_003E8__locals7.questType = JDHFDOCGBMJ;
		CS_0024_003C_003E8__locals7.uniqueID = HDBFGMFFHOE;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret == -1000001)
			{
				switch (CS_0024_003C_003E8__locals7.questType)
				{
				case JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide:
					Singleton<MessageSystemEx>.Instance.SendMessage(301076u, CS_0024_003C_003E8__locals7.uniqueID);
					break;
				case JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily:
					Singleton<MessageSystemEx>.Instance.SendMessage(301082u, CS_0024_003C_003E8__locals7.uniqueID);
					break;
				}
			}
		}));
		EJIAJELHDEC eJIAJELHDEC = new EJIAJELHDEC();
		eJIAJELHDEC.BJJDGJBHGNC.Add(CS_0024_003C_003E8__locals7.uniqueID);
		eJIAJELHDEC.NLCEOGLCJCH = CS_0024_003C_003E8__locals7.questType;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJIAJELHDEC, JJKNCOLEFOO);
	}

	public void KJPKCHKOFOC(uint JDHFDOCGBMJ, uint HDBFGMFFHOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KJPKCHKOFOC((JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP)JDHFDOCGBMJ, HDBFGMFFHOE, JJKNCOLEFOO);
	}

	private void POALEPHNDCC(NAEOBIENDAJ BPNAMLNEDMJ)
	{
		FCHNDJDGJJI.TryGetValue((uint)BPNAMLNEDMJ.NLCEOGLCJCH, out var value);
		if (value != null)
		{
			foreach (uint item in BPNAMLNEDMJ.AILLJFKNAEJ)
			{
				value.MFOLMFBDLOD?.Remove(item);
				value.CDLGLPAMBLK?.Remove(item);
				value.BFAPDIMJEMH?.Remove(item);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6009u, null);
	}

	public void HMCHLCOPJCB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IPFHBEKMDHK dKMPBDOFJNA = new IPFHBEKMDHK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void GENIPJILJNJ(MIGHMIEDADD FJIJPJEHALB)
	{
		if (DHNILBAENPG.Count == 0)
		{
			return;
		}
		if (!FCHNDJDGJJI.TryGetValue((uint)FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH, out var value))
		{
			value = FJIJPJEHALB.BMFAOGJCOKA;
			FCHNDJDGJJI.set_Item((uint)FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH, value);
		}
		foreach (KeyValuePair<uint, long> item in FJIJPJEHALB.BMFAOGJCOKA.MFOLMFBDLOD)
		{
			value.MFOLMFBDLOD[item.Key] = item.Value;
		}
		foreach (KeyValuePair<uint, bool> item2 in FJIJPJEHALB.BMFAOGJCOKA.CDLGLPAMBLK)
		{
			try
			{
				value.CDLGLPAMBLK[item2.Key] = item2.Value;
				JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP eCDGNHPHMDP = FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH;
				if (eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement)
				{
					uint key = item2.Key;
					DBLBIMMFHMH dBLBIMMFHMH = Singleton<MGBNOPPFPEK>.Instance.DMHEKKHNCIP(key);
					if (dBLBIMMFHMH != null)
					{
						LoggerHelper.Info($"[Tutorial] [解锁成就] Id:{key}    {dBLBIMMFHMH.JHEKKJEKJGB}      FrameCount: {Time.frameCount}");
					}
				}
				if (eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.GunExamine)
				{
					HLOLDIMHKNO dataById = LKPKEOCIFAI.HMBFEIMKDHC.GetDataById(item2.Key);
					Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.NLNIODAMACF).PIIIILFOBAM(item2.Key);
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(6003u, (uint)FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH, item2.Key);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex);
				LoggerHelper.Error(ex.StackTrace);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6009u, null);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBGPOBDBGOB>(AFKDMDMGOAJ.MsgScQuestCount, ABBJJKOPFGF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JPNCHDIOACL>(AFKDMDMGOAJ.MsgScCountSection, MIPHCHDNJDO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MIGHMIEDADD>(AFKDMDMGOAJ.MsgScCommonQuestCountUpdate, GENIPJILJNJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPGDNOPPGHE>(AFKDMDMGOAJ.MsgScCommonQuestCountReset, PLONHBEDBGN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NAEOBIENDAJ>(AFKDMDMGOAJ.MsgScQuestStatusReset, POALEPHNDCC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DAABGJAHEON>(AFKDMDMGOAJ.MsgScCommonQuestTakeReward, ICBMBPOMKHG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HPJMEBEPMPE>(AFKDMDMGOAJ.MsgScCommonQuestTakePhaseReward, NMAOJDGEGIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.AddListener(6000u, LFADCHIMMAL);
	}

	public void KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EJIAJELHDEC eJIAJELHDEC = new EJIAJELHDEC();
		eJIAJELHDEC.BJJDGJBHGNC.Add(HDBFGMFFHOE);
		eJIAJELHDEC.NLCEOGLCJCH = JDHFDOCGBMJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJIAJELHDEC, JJKNCOLEFOO);
	}

	private void PLONHBEDBGN(LPGDNOPPGHE FJIJPJEHALB)
	{
		if (DHNILBAENPG.Count == 0 || !FCHNDJDGJJI.TryGetValue((uint)FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH, out var value))
		{
			return;
		}
		value.CDLGLPAMBLK.Clear();
		value.BFAPDIMJEMH.Clear();
		foreach (KeyValuePair<uint, bool> item in FJIJPJEHALB.BMFAOGJCOKA.CDLGLPAMBLK)
		{
			value.CDLGLPAMBLK.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, bool> item2 in FJIJPJEHALB.BMFAOGJCOKA.BFAPDIMJEMH)
		{
			value.BFAPDIMJEMH.Add(item2.Key, item2.Value);
		}
		if (FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily)
		{
			Singleton<MGPGAIFINMN>.Instance.DPGJBJNNIGD();
		}
		if (FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassWeekly || FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassWeekly)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1154u, null, null);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6007u, (uint)FJIJPJEHALB.BMFAOGJCOKA.NLCEOGLCJCH);
		Singleton<MessageSystemEx>.Instance.SendMessage(1930u, null);
		Singleton<KOOODOBOGBA>.Instance.BCANDBBGAKC();
	}

	public bool LPOHEMKCKOI(uint JDHFDOCGBMJ, uint HDBFGMFFHOE)
	{
		if (!FCHNDJDGJJI.TryGetValue(JDHFDOCGBMJ, out var value))
		{
			return false;
		}
		if (value.BFAPDIMJEMH == null)
		{
			return false;
		}
		if (value.BFAPDIMJEMH.TryGetValue(HDBFGMFFHOE, out var _))
		{
			return true;
		}
		return false;
	}
}
