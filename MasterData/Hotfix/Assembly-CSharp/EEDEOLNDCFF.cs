using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class EEDEOLNDCFF : Singleton<EEDEOLNDCFF>
{
	private readonly Dictionary<LGKMAACCKOO, Dictionary<uint, int>> ENCPBAHINKJ = new Dictionary<LGKMAACCKOO, Dictionary<uint, int>>();

	private readonly Dictionary<PHAOIGHLGCD, DMJIIBLMIAD> IIAPELHEENE = new Dictionary<PHAOIGHLGCD, DMJIIBLMIAD>();

	private readonly Dictionary<uint, EEMFKFAFAHK> DCGIHBJOLJA = new Dictionary<uint, EEMFKFAFAHK>();

	private readonly RepeatedField<PGCEMCDNEJI> OKEKLJNAKMO = new RepeatedField<PGCEMCDNEJI>();

	private readonly List<PGCEMCDNEJI> DDPJBBPADAG = new List<PGCEMCDNEJI>();

	private readonly List<PGCEMCDNEJI> JGMJBIADFFI = new List<PGCEMCDNEJI>();

	private readonly RepeatedField<PGCEMCDNEJI> JBDLKGDCNCD = new RepeatedField<PGCEMCDNEJI>();

	private readonly RepeatedField<PGCEMCDNEJI> FKACJDIMDFD = new RepeatedField<PGCEMCDNEJI>();

	public bool EEBEKJOMPBJ;

	private AJKNCHEJGEA LDOCLHFANED;

	private float GPGIKCIDPKD = -1f;

	private uint PLHDOIBPNOP = 101u;

	private uint CDCAPKLECOA;

	private long AAIENHNGENA;

	private MCMAIMLKOCP DMENHKGBOMP;

	private IJCLOBEPJKA BHMOJKJODNI = new IJCLOBEPJKA();

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NEGIFPOAPJH>(AFKDMDMGOAJ.MsgScItems, BEHBOCHLJNL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EFPLOAKMJLD>(AFKDMDMGOAJ.MsgScUpdateItem, MLLFIKFAJKP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LHFDNOCCNEK>(AFKDMDMGOAJ.MsgScResource, ICGHHNILJJJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GPMOEFLHAPK>(AFKDMDMGOAJ.MsgScResourceUpdate, FHFPHILBHHA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKHICLFKMEF>(AFKDMDMGOAJ.MsgScStaminaTypeResourceUpdate, ILEILIEIEPJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPNIDMHCNHF>(AFKDMDMGOAJ.MsgScDropCollect, LOABLKLGFMA);
		LPODCIIGHID.LAJFHCIHOJL<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, CJKEDOHHLPO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BOBPOHABOJL>(AFKDMDMGOAJ.MsgScItemDismantle, KLCJHBFBCPC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GENBGHGPBEH>(AFKDMDMGOAJ.MsgScComposeItems, NPNJEBOKPJK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KKNDKLKCAMN>(AFKDMDMGOAJ.MsgScLimitItemUpdate, OBACKPPFLGD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FHCGICMCCMP>(AFKDMDMGOAJ.MsgScDeleteTimeLimitItems, POCNCNPMHNJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PIALEGOGADO>(AFKDMDMGOAJ.MsgScUseItems, HEMLEHGFPDP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ALNODOGGFHM>(AFKDMDMGOAJ.MsgScUseRandomItems, JBGMLEALKMK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BCFIOJMFFJM>(AFKDMDMGOAJ.MsgScUseCustomizedGift, CGMHMJPFBOO);
	}

	public BBIPLPPPFFN HDOACDLEGAK(uint LHFGNPCLCDK)
	{
		return new BBIPLPPPFFN(LHFGNPCLCDK, DFIOKDOMPMO(LHFGNPCLCDK, KAFGHMIAFED: true, 0L));
	}

	public uint CNLLMEHHMLG()
	{
		if (ANKLOEAIFDO(8u))
		{
			return 1u;
		}
		if (ANKLOEAIFDO(105u))
		{
			return 1u;
		}
		if (ANKLOEAIFDO(106u))
		{
			return 1u;
		}
		if (ANKLOEAIFDO(107u))
		{
			return 1u;
		}
		if (ANKLOEAIFDO(110u))
		{
			return 1u;
		}
		return 0u;
	}

	public void LELPHBHGCBL(uint IHCHOJFOAAJ, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BDKLGDFPKIL bDKLGDFPKIL = new BDKLGDFPKIL();
		bDKLGDFPKIL.HFECNFHCGGM = IHCHOJFOAAJ;
		bDKLGDFPKIL.DLNMMODBIIJ = INBEPFFJIJG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bDKLGDFPKIL, JJKNCOLEFOO);
	}

	public int EBJOJIEOKKG()
	{
		return LEMMOOEPCDK(11u, 0L);
	}

	private void OBACKPPFLGD(KKNDKLKCAMN IHIJNGMLPPK)
	{
		foreach (KeyValuePair<uint, EEMFKFAFAHK> item in IHIJNGMLPPK.KCLHKINCMAJ)
		{
			DCGIHBJOLJA.set_Item(item.Key, item.Value);
			Singleton<MessageSystemEx>.Instance.SendMessage(5000u, item.Key);
		}
	}

	public int LEMMOOEPCDK(uint IHCHOJFOAAJ, long FPBPNJPKBFG = 0L)
	{
		return DFIOKDOMPMO(IHCHOJFOAAJ, KAFGHMIAFED: true, FPBPNJPKBFG);
	}

	private void KAEBMOBGAPN(IEnumerable<KeyValuePair<uint, int>> IMJEPJKHLDA)
	{
		foreach (KeyValuePair<uint, int> IMJEPJKHLDum in IMJEPJKHLDA)
		{
			KAEBMOBGAPN(IMJEPJKHLDum.Key, IMJEPJKHLDum.Value);
		}
	}

	public List<uint> DHGCAGKBNJA(RepeatedField<uint> HEEPPBCFPOM)
	{
		List<uint> list = new List<uint>();
		if (HEEPPBCFPOM.Count == 0)
		{
			return list;
		}
		foreach (uint item in HEEPPBCFPOM)
		{
			EBGLLDNOAOO dataById = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(item);
			if (dataById != null && CEIAEMGPIDL(dataById))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public EEMFKFAFAHK GJPKECJDIBM(uint KOKKEMABOMA)
	{
		DCGIHBJOLJA.TryGetValue(KOKKEMABOMA, out var value);
		return value;
	}

	public List<BBIPLPPPFFN> JBMMAIFHOCO(uint PAPJDGEPNMB)
	{
		List<BBIPLPPPFFN> list = new List<BBIPLPPPFFN>();
		if (LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(PAPJDGEPNMB) == null)
		{
			return list;
		}
		foreach (OIJFLKHENML item in LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(PAPJDGEPNMB).BJHIGAPDGBP.Select((uint id) => LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(id)).ToList())
		{
			if ((LKPKEOCIFAI.MBKHPJMFDEC.EPNBCNNBCHI == 0 && item.IHCHOJFOAAJ == 10) || PAPJDGEPNMB == 170)
			{
				continue;
			}
			BBIPLPPPFFN bBIPLPPPFFN = PHAIKAJIFAG(item.IHCHOJFOAAJ);
			if (bBIPLPPPFFN != null)
			{
				if (item.PEHPKKFOKGN == 1)
				{
					list.Add(bBIPLPPPFFN);
				}
				else if (item.PEHPKKFOKGN == 2 && bBIPLPPPFFN.KPLBBCMGMKJ > 0)
				{
					list.Add(bBIPLPPPFFN);
				}
			}
		}
		List<NOGBEPPBGOO> list2 = new List<NOGBEPPBGOO>();
		foreach (KeyValuePair<uint, EEMFKFAFAHK> item2 in DCGIHBJOLJA)
		{
			uint num = item2.Key;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			int num2 = dataById.PAPJDGEPNMB;
			if (PAPJDGEPNMB != num2)
			{
				continue;
			}
			if (dataById.PAPJDGEPNMB == 170)
			{
				num = 91701u;
			}
			EEMFKFAFAHK value = item2.Value;
			if (value.FFFCOPAFPOO == null)
			{
				continue;
			}
			foreach (long item3 in value.FFFCOPAFPOO.FHDHKCANPLA)
			{
				bool flag = false;
				foreach (NOGBEPPBGOO item4 in list2)
				{
					if (item4.CICBJAGANKJ == num && item4.BIDGPANPFIJ == item3)
					{
						item4.KPLBBCMGMKJ++;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list2.Add(new NOGBEPPBGOO(num, 1, item3));
				}
			}
		}
		list.AddRange(list2);
		return IPOILFBFANM(list);
	}

	private void JBGMLEALKMK(ALNODOGGFHM FJIJPJEHALB)
	{
	}

	private bool ANKLOEAIFDO(uint PAPJDGEPNMB)
	{
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		List<BBIPLPPPFFN> list = JBMMAIFHOCO(PAPJDGEPNMB);
		if (list != null && list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (!PlayerPrefs.HasKey("BoxRedPointViewed_" + uID + "_" + list.get_Item(i).CICBJAGANKJ))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool JMKDGFNBADF(CKDAPIHINHK PKLGFBLAPKA)
	{
		if (PKLGFBLAPKA != CKDAPIHINHK.LobbyTutorialReward && PKLGFBLAPKA != CKDAPIHINHK.LobbyInteractionReward && PKLGFBLAPKA != CKDAPIHINHK.LobbyInteractionFirstReward && PKLGFBLAPKA != CKDAPIHINHK.LobbyEventComplete)
		{
			return PKLGFBLAPKA == CKDAPIHINHK.LobbyPartyNodeReward;
		}
		return true;
	}

	public uint EMPEKMKALPI()
	{
		uint num = 0u;
		foreach (BBIPLPPPFFN item in JBMMAIFHOCO(38u))
		{
			int num2 = HOMJKCMHFCE.OMFPOKKFHHO(item.CICBJAGANKJ).FJOHFBDLKDH[0];
			EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num2);
			if (dataById.NJOJPMADGME.ContainsKey(item.CICBJAGANKJ) && item.KPLBBCMGMKJ >= dataById.NJOJPMADGME[item.CICBJAGANKJ])
			{
				num++;
			}
		}
		return num;
	}

	private void KLCJHBFBCPC(BOBPOHABOJL FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.OBEBGDFKDJC)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			if (oIJFLKHENML != null && ENCPBAHINKJ.TryGetValue((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB, out var value) && value.TryGetValue(item.Key, out var value2))
			{
				value.set_Item(item.Key, (int)(value2 - item.Value));
			}
		}
	}

	private void ILEILIEIEPJ(OKHICLFKMEF EDKLPMNODMD)
	{
		LFAPIEFAPKM(EDKLPMNODMD.HFECNFHCGGM, EDKLPMNODMD.BCOCAKLHABK);
		if (LDOCLHFANED != null)
		{
			LDOCLHFANED.OFCHJEBIIKP();
			LDOCLHFANED = null;
		}
		CCKOLJGGBHJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(9009u, null);
	}

	private void CJKEDOHHLPO(PCOILLAMMGA FJIJPJEHALB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageFinishLog, FJIJPJEHALB, null);
		OKEKLJNAKMO.Clear();
		foreach (PGCEMCDNEJI item in FJIJPJEHALB.ICEAAHMCNGM)
		{
			if (item.HFECNFHCGGM != 6)
			{
				if (Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK())
				{
					AIPHDIBFIIG(item);
					continue;
				}
				LKJPOGBONAJ(item);
			}
			BPMIENFKDEC(item, DGNIOLMHKBG: true);
		}
		if (OKEKLJNAKMO.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(10016u, this);
		}
	}

	public unsafe void BPMIENFKDEC(PGCEMCDNEJI KJJNNBEPGIA, bool DGNIOLMHKBG = false)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KJJNNBEPGIA.HFECNFHCGGM);
		if (dataById == null)
		{
			return;
		}
		if (dataById.PAPJDGEPNMB == 21)
		{
			DDPJBBPADAG.Add(KJJNNBEPGIA);
		}
		else if (dataById.PAPJDGEPNMB == 36 || dataById.PAPJDGEPNMB == 37 || dataById.PAPJDGEPNMB == 12 || dataById.PAPJDGEPNMB == 39)
		{
			if (DGNIOLMHKBG)
			{
				JDBNGLNILAF(GNPEIJIEMJM: true);
			}
			JGMJBIADFFI.Add(KJJNNBEPGIA);
			if (EEBEKJOMPBJ)
			{
				return;
			}
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
			{
				//IL_0040: Invalid comparison between Unknown and I4
				//IL_0051: Invalid comparison between Unknown and I4
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					if ((int)/*Error near IL_0042: Stack underflow*/ != *(ushort*)(nint)/*Error near IL_0040: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0046: Unknown opcode: 0xE5*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloca 102 (out-of-bounds)*/)
				{
					if ((int)/*Error near IL_0056: Stack underflow*/ < (int)((short[])/*Error near IL_0051: Stack underflow*/)[6])
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0057: Stack underflow*/^ /*Error near IL_0057: Stack underflow*/;
					/*Error near IL_0057: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0042: Stack underflow*/ != /*Error near IL_0042: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0046: Unknown opcode: 0xE5*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
				{
					_ = 6356039454187276603L;
					/*Error near IL_0046: Unknown opcode: 0xE5*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error near IL_000c: Unknown opcode: 0xED*/;
				}
				/*Error near IL_0065: Unknown opcode: 0xAC*/;
			});
		}
		else if (dataById.PAPJDGEPNMB == 27)
		{
			Singleton<NDAFDLEBNCO>.Instance.KCGPAGNGFOP(dataById);
		}
	}

	private void ICGHHNILJJJ(LHFDNOCCNEK KLPGHIAFNLC)
	{
		RepeatedField<int> repeatedField = KLPGHIAFNLC.MLMJBJBLFKG.AKPCEBHNNKF;
		if (repeatedField.Count > 0)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				KAEBMOBGAPN((uint)i, repeatedField[i]);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(5003u, null);
		}
		MapField<uint, DMJIIBLMIAD> mapField = KLPGHIAFNLC.MLMJBJBLFKG.ANMJCFHPMLC;
		if (mapField.Count > 0)
		{
			foreach (KeyValuePair<uint, DMJIIBLMIAD> item in mapField)
			{
				LFAPIEFAPKM(item.Key, item.Value);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(9007u, null);
			CCKOLJGGBHJ();
		}
		DCGIHBJOLJA.Clear();
		foreach (KeyValuePair<uint, EEMFKFAFAHK> item2 in KLPGHIAFNLC.MLMJBJBLFKG.IJOBDMJAJJO)
		{
			DCGIHBJOLJA.set_Item(item2.Key, item2.Value);
		}
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NEGIFPOAPJH>(AFKDMDMGOAJ.MsgScItems, BEHBOCHLJNL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EFPLOAKMJLD>(AFKDMDMGOAJ.MsgScUpdateItem, MLLFIKFAJKP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LHFDNOCCNEK>(AFKDMDMGOAJ.MsgScResource, ICGHHNILJJJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GPMOEFLHAPK>(AFKDMDMGOAJ.MsgScResourceUpdate, FHFPHILBHHA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OKHICLFKMEF>(AFKDMDMGOAJ.MsgScStaminaTypeResourceUpdate, ILEILIEIEPJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LPNIDMHCNHF>(AFKDMDMGOAJ.MsgScDropCollect, LOABLKLGFMA);
		LPODCIIGHID.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, CJKEDOHHLPO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BOBPOHABOJL>(AFKDMDMGOAJ.MsgScItemDismantle, KLCJHBFBCPC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GENBGHGPBEH>(AFKDMDMGOAJ.MsgScComposeItems, NPNJEBOKPJK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KKNDKLKCAMN>(AFKDMDMGOAJ.MsgScLimitItemUpdate, OBACKPPFLGD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FHCGICMCCMP>(AFKDMDMGOAJ.MsgScDeleteTimeLimitItems, POCNCNPMHNJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PIALEGOGADO>(AFKDMDMGOAJ.MsgScUseItems, HEMLEHGFPDP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ALNODOGGFHM>(AFKDMDMGOAJ.MsgScUseRandomItems, JBGMLEALKMK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BCFIOJMFFJM>(AFKDMDMGOAJ.MsgScUseCustomizedGift, CGMHMJPFBOO);
	}

	public int FLBDJCELNDJ()
	{
		return LEMMOOEPCDK(10u, 0L);
	}

	public List<BBIPLPPPFFN> FMENAMAHCJI(IEnumerable<uint> NMCHHCKKFKA)
	{
		List<BBIPLPPPFFN> list = new List<BBIPLPPPFFN>();
		foreach (uint item in NMCHHCKKFKA)
		{
			list.AddRange(JBMMAIFHOCO(item));
		}
		return IPOILFBFANM(list);
	}

	private bool DNCAMIMFAFL(uint DOIGOCDGIPI)
	{
		if (DOIGOCDGIPI != 10)
		{
			return DOIGOCDGIPI == 11;
		}
		return true;
	}

	[CompilerGenerated]
	private void MMEOBLGBBJL(object BPHHALPPCME)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(9007u, null);
		CCKOLJGGBHJ();
	}

	public void KJHPHEEFAOK()
	{
		OKEKLJNAKMO.Clear();
	}

	public List<uint> IHIKBMAALDO(uint KOKKEMABOMA)
	{
		List<uint> list = new List<uint>();
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return list;
		}
		if (string.IsNullOrEmpty(dataById.OANPEGLCBNJ))
		{
			return list;
		}
		string[] array = dataById.OANPEGLCBNJ.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result) && result != 0)
			{
				EBGLLDNOAOO dataById2 = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(result);
				if (dataById2 != null && CEIAEMGPIDL(dataById2))
				{
					list.Add(result);
				}
			}
		}
		return list;
	}

	[CompilerGenerated]
	private unsafe void PHDOFKCBLHJ(object BPHHALPPCME)
	{
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 102 (out-of-bounds)*/)
			{
				if (/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/)
				{
					if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
					{
						if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
						{
							/*Error near IL_000c: Unknown opcode: 0xED*/;
						}
						/*Error near IL_0065: Unknown opcode: 0xAC*/;
					}
					_ = 6356039454187276603L;
					/*Error near IL_0046: Unknown opcode: 0xE5*/;
				}
				if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0042: Stack underflow*/ != /*Error near IL_0042: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0046: Unknown opcode: 0xE5*/;
			}
			if ((int)/*Error near IL_0056: Stack underflow*/ < (int)((short[])/*Error near IL_0051: Stack underflow*/)[6])
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0057: Stack underflow*/^ /*Error near IL_0057: Stack underflow*/;
			/*Error near IL_0057: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0042: Stack underflow*/ != *(ushort*)(nint)/*Error near IL_0040: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0046: Unknown opcode: 0xE5*/;
	}

	private void CGMHMJPFBOO(BCFIOJMFFJM FJIJPJEHALB)
	{
	}

	public void OKAFHKBPNNN(uint KOKKEMABOMA, uint INBEPFFJIJG, uint KBOGGDOGLHB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGAKKNILOLF iGAKKNILOLF = new IGAKKNILOLF();
		iGAKKNILOLF.HFECNFHCGGM = KOKKEMABOMA;
		iGAKKNILOLF.MBDABOECGJH = INBEPFFJIJG;
		iGAKKNILOLF.EMKPKHOLMLI = KBOGGDOGLHB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iGAKKNILOLF, JJKNCOLEFOO);
	}

	public List<PGCEMCDNEJI> BGIGLKHBMCA()
	{
		return DDPJBBPADAG;
	}

	private int BEMKIIAOAKM(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return (int)(EMPEKMKALPI() + CNLLMEHHMLG()) + Singleton<PCJKIFLOMPO>.Instance.IBJLGPDJCPN() + (Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB() ? 1 : 0) + (Singleton<BNCAOIBMLMO>.Instance.JKMPGGLFHNO() ? 1 : 0);
	}

	public void HCFODKAHKFF()
	{
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		foreach (uint item in new List<uint> { 8u, 105u, 106u, 107u, 110u })
		{
			List<BBIPLPPPFFN> list = JBMMAIFHOCO(item);
			if (list == null || list.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (!PlayerPrefs.HasKey("BoxRedPointViewed_" + uID + "_" + list.get_Item(i).CICBJAGANKJ))
				{
					PlayerPrefs.SetInt("BoxRedPointViewed_" + uID + "_" + list.get_Item(i).CICBJAGANKJ, 1);
				}
			}
		}
	}

	public BBIPLPPPFFN PHAIKAJIFAG(uint KOKKEMABOMA)
	{
		int iNBEPFFJIJG = DFIOKDOMPMO(KOKKEMABOMA, KAFGHMIAFED: true, 0L);
		return new BBIPLPPPFFN(KOKKEMABOMA, iNBEPFFJIJG);
	}

	public void MPONALDLGGE(uint KOKKEMABOMA, List<uint> BBIDFCCAKMM, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IOBECPBBLBO iOBECPBBLBO = new IOBECPBBLBO();
		iOBECPBBLBO.BBIPLPPPFFN = KOKKEMABOMA;
		for (int i = 0; i < BBIDFCCAKMM.Count; i++)
		{
			iOBECPBBLBO.MLOGMAKDOEA.Add(BBIDFCCAKMM.get_Item(i));
		}
		iOBECPBBLBO.DLNMMODBIIJ = INBEPFFJIJG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iOBECPBBLBO, JJKNCOLEFOO);
	}

	public Dictionary<uint, int> ELBPONJNNOP(LGKMAACCKOO PAPJDGEPNMB)
	{
		if (ENCPBAHINKJ.ContainsKey(PAPJDGEPNMB))
		{
			return ENCPBAHINKJ.get_Item(PAPJDGEPNMB);
		}
		return new Dictionary<uint, int>();
	}

	public PGCEMCDNEJI[] DLFJKCNKGMB(bool LAPECPONGPF = true)
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		if (OKEKLJNAKMO != null)
		{
			foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM);
				if (oIJFLKHENML.PAPJDGEPNMB == 20 && item.MHKEFAALEGD.Count == 0 && (Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)oIJFLKHENML.PAPJDGEPNMB, (uint)oIJFLKHENML.FJOHFBDLKDH[0]) | LAPECPONGPF))
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	public int MCIMNHJEICE(uint IHCHOJFOAAJ)
	{
		return DFIOKDOMPMO(IHCHOJFOAAJ, KAFGHMIAFED: true, 0L);
	}

	public void KAEBMOBGAPN(uint KOKKEMABOMA, int INBEPFFJIJG)
	{
		if (KOKKEMABOMA == 0)
		{
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null && !dataById.NLBCEFGOJFL)
		{
			LGKMAACCKOO key = (LGKMAACCKOO)dataById.PAPJDGEPNMB;
			if (!ENCPBAHINKJ.ContainsKey(key))
			{
				Dictionary<uint, int> value = new Dictionary<uint, int> { { KOKKEMABOMA, INBEPFFJIJG } };
				ENCPBAHINKJ.Add(key, value);
			}
			else if (!ENCPBAHINKJ.get_Item(key).ContainsKey(KOKKEMABOMA))
			{
				ENCPBAHINKJ.get_Item(key).Add(KOKKEMABOMA, INBEPFFJIJG);
			}
			else
			{
				ENCPBAHINKJ.get_Item(key).set_Item(KOKKEMABOMA, INBEPFFJIJG);
			}
			long num = BHMOJKJODNI.MEOALDLGJKP(dataById.IHCHOJFOAAJ);
			if (num > 0)
			{
				LKAMGCHGNGH(num);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Repository", BEMKIIAOAKM);
		DNMBGNEOJPI();
	}

	private void LOABLKLGFMA(LPNIDMHCNHF FJIJPJEHALB)
	{
		if (CDCAPKLECOA == 0 || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - CDCAPKLECOA > 1)
		{
			CDCAPKLECOA = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			OKEKLJNAKMO.Clear();
		}
		JGMJBIADFFI.Clear();
		DDPJBBPADAG.Clear();
		if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD)
		{
			KCNOJELENCL dataById = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById(POIKMNKBCAF.BJFDOJOFELG.OOFIIEMNJEE);
			if (dataById == null)
			{
				return;
			}
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				NGMJHIMHDBK dataById2 = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(item);
				if (dataById2 == null || dataById2.ABJNGLFKMGK.Count == 0)
				{
					continue;
				}
				HashSet<KeyValuePair<uint, uint>> hashSet = new HashSet<KeyValuePair<uint, uint>>();
				foreach (PGCEMCDNEJI item2 in FJIJPJEHALB.BGOBEEDFHOL)
				{
					hashSet.Add(new KeyValuePair<uint, uint>(item2.HFECNFHCGGM, item2.MBDABOECGJH));
				}
				HashSet<KeyValuePair<uint, uint>> hashSet2 = dataById2.ABJNGLFKMGK.ToHashSet();
				if (hashSet.SetEquals(hashSet2))
				{
					LoggerHelper.Info($"[Tutorial] [Drop] 引导中 SC_DropCollect 丢弃:{FJIJPJEHALB}");
					return;
				}
			}
			foreach (PGCEMCDNEJI item3 in FJIJPJEHALB.BGOBEEDFHOL)
			{
				if (Singleton<BPEPFPEMNPD>.Instance.HGGFBLOAKBE(item3))
				{
					LoggerHelper.Info($"[Tutorial] [Drop] 引导中 SC_DropCollect 丢弃:{FJIJPJEHALB}");
					return;
				}
			}
		}
		bool flag = Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK();
		foreach (PGCEMCDNEJI item4 in FJIJPJEHALB.BGOBEEDFHOL)
		{
			if (item4.HFECNFHCGGM != 6)
			{
				if (flag)
				{
					KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					if (mCCHHLJGDBF != null && (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 30090 || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 42061))
					{
						LKJPOGBONAJ(item4);
					}
					else
					{
						LoggerHelper.Info($"[Tutorial] [Drop] 战斗场景中 SC_DropCollect 丢弃:{item4}");
					}
				}
				else
				{
					if (item4.HFECNFHCGGM == 101)
					{
						KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2 = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
						if (mCCHHLJGDBF2 != null && mCCHHLJGDBF2.LLODOHKONNJ.NHKPCEKHMKG == 583)
						{
							continue;
						}
					}
					if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL != OPAIOHOAACK.RichMan)
					{
						LKJPOGBONAJ(item4);
					}
				}
			}
			BPMIENFKDEC(item4);
		}
	}

	private void POCNCNPMHNJ(FHCGICMCCMP FJIJPJEHALB)
	{
		List<BBIPLPPPFFN> list = new List<BBIPLPPPFFN>(FJIJPJEHALB.OLDCFFCHHMK.Count);
		foreach (uint item in FJIJPJEHALB.OLDCFFCHHMK)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item);
			if (oIJFLKHENML != null && ENCPBAHINKJ.TryGetValue((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB, out var value) && value.ContainsKey(item))
			{
				list.Add(new BBIPLPPPFFN(item, value.get_Item(item)));
				value.Remove(item);
			}
		}
		if (list.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5016u, null, list);
		}
	}

	private void HEMLEHGFPDP(PIALEGOGADO FJIJPJEHALB)
	{
		if (FJIJPJEHALB.HFECNFHCGGM == 110010 || FJIJPJEHALB.HFECNFHCGGM == 110011)
		{
			Singleton<AFAFONNFOPA>.Instance.OCAFLBFPDHJ = true;
		}
	}

	public int ONDCOHOJDEC(uint IHCHOJFOAAJ)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ);
		int result = 0;
		if (dataById == null)
		{
			return result;
		}
		if (dataById.PAPJDGEPNMB == 1)
		{
			return MCIMNHJEICE(IHCHOJFOAAJ);
		}
		if (dataById.PAPJDGEPNMB == 2)
		{
			return HGFLMPLBCBD(IHCHOJFOAAJ);
		}
		return LEMMOOEPCDK(IHCHOJFOAAJ, 0L);
	}

	public unsafe void JDBNGLNILAF(bool GNPEIJIEMJM)
	{
		EEBEKJOMPBJ = GNPEIJIEMJM;
		if (EEBEKJOMPBJ)
		{
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			//IL_0040: Invalid comparison between Unknown and I4
			//IL_0051: Invalid comparison between Unknown and I4
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				if ((int)/*Error near IL_0042: Stack underflow*/ != *(ushort*)(nint)/*Error near IL_0040: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0046: Unknown opcode: 0xE5*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloca 102 (out-of-bounds)*/)
			{
				if ((int)/*Error near IL_0056: Stack underflow*/ < (int)((short[])/*Error near IL_0051: Stack underflow*/)[6])
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0057: Stack underflow*/^ /*Error near IL_0057: Stack underflow*/;
				/*Error near IL_0057: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0042: Stack underflow*/ != /*Error near IL_0042: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0046: Unknown opcode: 0xE5*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
			{
				_ = 6356039454187276603L;
				/*Error near IL_0046: Unknown opcode: 0xE5*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error near IL_000c: Unknown opcode: 0xED*/;
			}
			/*Error near IL_0065: Unknown opcode: 0xAC*/;
		});
	}

	private bool MLDNDGGFCAO(PGCEMCDNEJI LIFFKIBCIPL, PGCEMCDNEJI KJJNNBEPGIA)
	{
		if (LIFFKIBCIPL.HAJIHOIOLEO == KJJNNBEPGIA.HAJIHOIOLEO)
		{
			return false;
		}
		bool flag = JMKDGFNBADF(KJJNNBEPGIA.HAJIHOIOLEO);
		bool flag2 = JMKDGFNBADF(LIFFKIBCIPL.HAJIHOIOLEO);
		if (!flag && !flag2)
		{
			return false;
		}
		if (flag & flag2)
		{
			return false;
		}
		if (flag != flag2)
		{
			return true;
		}
		return false;
	}

	public List<KeyValuePair<uint, int>> EDPEIFHJPOI(LGKMAACCKOO PAPJDGEPNMB)
	{
		if (ENCPBAHINKJ.ContainsKey(PAPJDGEPNMB))
		{
			return ENCPBAHINKJ.get_Item(PAPJDGEPNMB).ToList();
		}
		return new List<KeyValuePair<uint, int>>();
	}

	public PGCEMCDNEJI[] KCNPJFEMCGF(bool LAPECPONGPF = true)
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		if (OKEKLJNAKMO != null)
		{
			foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM);
				if (oIJFLKHENML.PAPJDGEPNMB == 10 && item.MHKEFAALEGD.Count == 0)
				{
					bool flag = Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)oIJFLKHENML.PAPJDGEPNMB, (uint)oIJFLKHENML.FJOHFBDLKDH[0]);
					ODPMLOPLCLO dataById = LKPKEOCIFAI.DPBOFLCFKGI.GetDataById(item.HFECNFHCGGM, ignoreEmpty: true);
					if ((dataById == null || dataById.GIGDENHOILM != 1) && (flag | LAPECPONGPF))
					{
						list.Add(item);
					}
				}
			}
		}
		return list.ToArray();
	}

	public PGCEMCDNEJI[] FMFPFHBBBHB()
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		if (OKEKLJNAKMO != null)
		{
			foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
			{
				if (HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).PAPJDGEPNMB == 13)
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	public int NJCMLCPDGMK(uint KOKKEMABOMA)
	{
		if (HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA).PAPJDGEPNMB == 2)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			if (dataById.FJOHFBDLKDH != null && dataById.FJOHFBDLKDH.Count == 3)
			{
				return dataById.FJOHFBDLKDH[2];
			}
			return (int)PLNOKHGIEKN.DHHGAJOIBII(KOKKEMABOMA);
		}
		return -1;
	}

	public void ALOPDGAHIGG()
	{
		if (OKEKLJNAKMO == null)
		{
			return;
		}
		for (int num = OKEKLJNAKMO.Count - 1; num >= 0; num--)
		{
			if (!JMKDGFNBADF(OKEKLJNAKMO[num].HAJIHOIOLEO))
			{
				LoggerHelper.Info($"[LobbyTutorial] [DropCache] Remove NotLobbyInteract {OKEKLJNAKMO[num]}  Count:{OKEKLJNAKMO.Count}  FrameCount:{Time.frameCount}");
				OKEKLJNAKMO.Remove(OKEKLJNAKMO[num]);
			}
		}
	}

	public void GNGPMMMJHOH(uint DOIGOCDGIPI, uint LKJJDDCIOML, uint BDGFOHHAONG, uint OJIJOKCOINC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ALGIJMOHJGG aLGIJMOHJGG = new ALGIJMOHJGG();
		aLGIJMOHJGG.BJHIGAPDGBP = DOIGOCDGIPI;
		aLGIJMOHJGG.AGOJPOMBPDK = LKJJDDCIOML;
		aLGIJMOHJGG.JBIKOJNGKIP = BDGFOHHAONG;
		aLGIJMOHJGG.DLNMMODBIIJ = OJIJOKCOINC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aLGIJMOHJGG, JJKNCOLEFOO);
	}

	public bool KPEFDDKOFMJ(uint DOIGOCDGIPI)
	{
		if (HOMJKCMHFCE.OMFPOKKFHHO(DOIGOCDGIPI).PAPJDGEPNMB == 106)
		{
			if (DOIGOCDGIPI == 110008)
			{
				if (DOIGOCDGIPI == 110008)
				{
					return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Checkin);
				}
				return false;
			}
			return true;
		}
		return true;
	}

	public DMJIIBLMIAD LNALHECDFCN(uint KOKKEMABOMA)
	{
		IIAPELHEENE.TryGetValue((PHAOIGHLGCD)KOKKEMABOMA, out var value);
		return value;
	}

	private void LFAPIEFAPKM(uint KOKKEMABOMA, DMJIIBLMIAD ICICPLLKGMP)
	{
		if (KOKKEMABOMA != 0)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			if (dataById == null)
			{
				LoggerHelper.Error($"道具表为空! ItemId: {KOKKEMABOMA}");
			}
			else if (dataById.PAPJDGEPNMB != 2)
			{
				LoggerHelper.Error($"道具非Stamina类型! ItemId: {KOKKEMABOMA}");
			}
			else if (!IIAPELHEENE.ContainsKey((PHAOIGHLGCD)KOKKEMABOMA))
			{
				IIAPELHEENE.Add((PHAOIGHLGCD)KOKKEMABOMA, ICICPLLKGMP);
			}
			else
			{
				IIAPELHEENE.set_Item((PHAOIGHLGCD)KOKKEMABOMA, ICICPLLKGMP);
			}
		}
	}

	public void EBPOEFEHLFC()
	{
		if (OKEKLJNAKMO == null)
		{
			return;
		}
		foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
		{
			if (HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).PAPJDGEPNMB == 10)
			{
				OKEKLJNAKMO.Remove(item);
			}
		}
	}

	public void PEPILNHDAJK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		long num = 0L;
		PMCGBBLJINL pMCGBBLJINL = new PMCGBBLJINL();
		foreach (KeyValuePair<LGKMAACCKOO, Dictionary<uint, int>> item in ENCPBAHINKJ)
		{
			foreach (KeyValuePair<uint, int> item2 in item.Value)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.Key);
				long num2 = BHMOJKJODNI.MEOALDLGJKP(dataById.IHCHOJFOAAJ);
				if (num2 <= 0)
				{
					continue;
				}
				if (num2 <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					if (AELIKPICFPC((LGKMAACCKOO)dataById.PAPJDGEPNMB) && LEMMOOEPCDK(dataById.IHCHOJFOAAJ, 0L) > 0)
					{
						pMCGBBLJINL.OLDCFFCHHMK.Add(dataById.IHCHOJFOAAJ);
					}
				}
				else if (num == 0L || num > num2)
				{
					num = num2;
				}
			}
		}
		if (pMCGBBLJINL.OLDCFFCHHMK.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pMCGBBLJINL, JJKNCOLEFOO);
		}
		if (num > 0)
		{
			LKAMGCHGNGH(num);
		}
	}

	public void IDIMJIDMOAO(uint KOKKEMABOMA)
	{
		if (OKEKLJNAKMO == null)
		{
			return;
		}
		for (int num = OKEKLJNAKMO.Count - 1; num >= 0; num--)
		{
			if (JMKDGFNBADF(OKEKLJNAKMO[num].HAJIHOIOLEO) && OKEKLJNAKMO[num].HFECNFHCGGM == KOKKEMABOMA)
			{
				LoggerHelper.Info($"[LobbyTutorial] [DropCache] Remove LobbyInteract {OKEKLJNAKMO[num]}  Count:{OKEKLJNAKMO.Count}  FrameCount:{Time.frameCount}");
				OKEKLJNAKMO.Remove(OKEKLJNAKMO[num]);
			}
		}
	}

	private void FHFPHILBHHA(GPMOEFLHAPK EINBBLDAPBF)
	{
		KAEBMOBGAPN(EINBBLDAPBF.AKPCEBHNNKF);
		Singleton<MessageSystemEx>.Instance.SendMessage(2020u, null);
	}

	public bool PKGGOEBGEMP(uint DOIGOCDGIPI)
	{
		return AEPAJHMCKDM.PKGGOEBGEMP(DOIGOCDGIPI);
	}

	public EHCKIANMLHP LHIHDCMGHKL(uint IHCHOJFOAAJ)
	{
		return new EHCKIANMLHP(HDOACDLEGAK(IHCHOJFOAAJ));
	}

	public void DKCFIJDIGAH(IEnumerable<PGCEMCDNEJI> CHLBOGGCHEM)
	{
		FKACJDIMDFD.Clear();
		FKACJDIMDFD.AddRange(CHLBOGGCHEM);
	}

	public List<KeyValuePair<uint, int>> NNFGCJBDKME(LGKMAACCKOO PAPJDGEPNMB)
	{
		if (!ENCPBAHINKJ.ContainsKey(PAPJDGEPNMB))
		{
			return new List<KeyValuePair<uint, int>>();
		}
		return (from x in ENCPBAHINKJ.get_Item(PAPJDGEPNMB)
			where x.Value > 0
			select x).ToList();
	}

	public int LGGMKEAIIDB(uint KOKKEMABOMA, bool MDNIILLFDAD = false, long FPBPNJPKBFG = 0L)
	{
		int num = 0;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return 0;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 2)
		{
			return HGFLMPLBCBD(KOKKEMABOMA);
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 1)
		{
			return MCIMNHJEICE(KOKKEMABOMA);
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 4 || oIJFLKHENML.PAPJDGEPNMB == 11)
		{
			return LEMMOOEPCDK(KOKKEMABOMA, 0L);
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 20)
		{
			if (MDNIILLFDAD)
			{
				return Singleton<KOBBPNOHLFJ>.Instance.NFHIBJJKPID().Count;
			}
			return Singleton<KOBBPNOHLFJ>.Instance.MMBPLMEBFAA(Convert.ToUInt32(oIJFLKHENML.FJOHFBDLKDH[0])).Count;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 90 || oIJFLKHENML.PAPJDGEPNMB == 91 || oIJFLKHENML.PAPJDGEPNMB == 92 || oIJFLKHENML.PAPJDGEPNMB == 101 || oIJFLKHENML.PAPJDGEPNMB == 102 || oIJFLKHENML.PAPJDGEPNMB == 103)
		{
			return Singleton<EBNLCPEGKCN>.Instance.CHDFDGDMIHC(KOKKEMABOMA);
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 170)
		{
			int num2 = 0;
			{
				foreach (KeyValuePair<uint, EEMFKFAFAHK> item in DCGIHBJOLJA)
				{
					if (HOMJKCMHFCE.OMFPOKKFHHO(item.Key).PAPJDGEPNMB != 170 || item.Value.FFFCOPAFPOO == null)
					{
						continue;
					}
					foreach (long item2 in item.Value.FFFCOPAFPOO.FHDHKCANPLA)
					{
						if (item2 == FPBPNJPKBFG || FPBPNJPKBFG == 0L)
						{
							num2++;
						}
					}
				}
				return num2;
			}
		}
		return LEMMOOEPCDK(KOKKEMABOMA, 0L);
	}

	public void FAEKFPOOIHO(Dictionary<uint, uint> FJCKKPPFOEF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EKABJBMILHO eKABJBMILHO = new EKABJBMILHO();
		eKABJBMILHO.OLDCFFCHHMK.Add(FJCKKPPFOEF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eKABJBMILHO, JJKNCOLEFOO);
	}

	private void BJCJGLJDFKE(uint KOKKEMABOMA)
	{
		for (int num = FKACJDIMDFD.Count - 1; num >= 0; num--)
		{
			if (FKACJDIMDFD[num].HFECNFHCGGM == KOKKEMABOMA)
			{
				JBDLKGDCNCD.Add(FKACJDIMDFD[num]);
				FKACJDIMDFD.RemoveAt(num);
			}
		}
	}

	private bool CAHBNOLAGHC(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML != null && (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.WeaponPart.GetHashCode() || oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.RemouldingPattern.GetHashCode()))
		{
			return true;
		}
		return false;
	}

	public void PDNFCHDDDBL(uint KOKKEMABOMA, int CCFNJIAIHMB)
	{
		if (KOKKEMABOMA == 0)
		{
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null)
		{
			LGKMAACCKOO key = (LGKMAACCKOO)dataById.PAPJDGEPNMB;
			if (ENCPBAHINKJ.ContainsKey(key) && ENCPBAHINKJ.get_Item(key).ContainsKey(KOKKEMABOMA) && ENCPBAHINKJ.get_Item(key).get_Item(KOKKEMABOMA) >= CCFNJIAIHMB)
			{
				ENCPBAHINKJ.get_Item(key).get_Item(KOKKEMABOMA) -= CCFNJIAIHMB;
			}
		}
	}

	[CompilerGenerated]
	private unsafe void AEBIAAOMENH(object BPHHALPPCME)
	{
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 102 (out-of-bounds)*/)
			{
				if (/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/)
				{
					if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
					{
						if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
						{
							/*Error near IL_000c: Unknown opcode: 0xED*/;
						}
						/*Error near IL_0065: Unknown opcode: 0xAC*/;
					}
					_ = 6356039454187276603L;
					/*Error near IL_0046: Unknown opcode: 0xE5*/;
				}
				if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0042: Stack underflow*/ != /*Error near IL_0042: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0046: Unknown opcode: 0xE5*/;
			}
			if ((int)/*Error near IL_0056: Stack underflow*/ < (int)((short[])/*Error near IL_0051: Stack underflow*/)[6])
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0057: Stack underflow*/^ /*Error near IL_0057: Stack underflow*/;
			/*Error near IL_0057: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0042: Stack underflow*/ != *(ushort*)(nint)/*Error near IL_0040: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0046: Stack underflow*/ > /*Error near IL_0046: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0046: Unknown opcode: 0xE5*/;
	}

	private void NPNJEBOKPJK(GENBGHGPBEH FJIJPJEHALB)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(FJIJPJEHALB.HFECNFHCGGM);
		if (oIJFLKHENML != null)
		{
			GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB);
			if (LEMMOOEPCDK(FJIJPJEHALB.HFECNFHCGGM, 0L) + (int)FJIJPJEHALB.MBDABOECGJH <= dataById.CBEOGLFFEKK)
			{
				KAEBMOBGAPN(FJIJPJEHALB.HFECNFHCGGM, (int)FJIJPJEHALB.MBDABOECGJH);
			}
			foreach (KeyValuePair<uint, uint> item in oIJFLKHENML.FDENMFLKEEK)
			{
				if (item.Key != FJIJPJEHALB.EMKPKHOLMLI)
				{
					continue;
				}
				int num = (int)(item.Value * FJIJPJEHALB.MBDABOECGJH);
				OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(FJIJPJEHALB.EMKPKHOLMLI);
				if (ENCPBAHINKJ.TryGetValue((LGKMAACCKOO)oIJFLKHENML2.PAPJDGEPNMB, out var value))
				{
					if (value.TryGetValue(FJIJPJEHALB.EMKPKHOLMLI, out var value2))
					{
						value.set_Item(FJIJPJEHALB.EMKPKHOLMLI, value2 - num);
					}
					break;
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(5006u, oIJFLKHENML);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private bool CEIAEMGPIDL(EBGLLDNOAOO NEGNDLHIDBH)
	{
		uint result = 0u;
		if (NEGNDLHIDBH.EAHFEBDIEJH == string.Empty)
		{
			return true;
		}
		string[] array = NEGNDLHIDBH.EAHFEBDIEJH.Split(':');
		if (array.Length != 0)
		{
			uint.TryParse(array[0], out result);
		}
		if (result == 0)
		{
			return false;
		}
		JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(result);
		if (dataById == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(dataById.PLHCMMLOBOE))
		{
			return true;
		}
		string[] array2 = dataById.PLHCMMLOBOE.Split(':');
		if (array2.Length != 2)
		{
			return false;
		}
		int num = Convert.ToInt32(array2[0]);
		int num2 = Convert.ToInt32(array2[1]);
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		switch (num)
		{
		case 1:
		{
			PPFOGGEBJNC dataById4 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(num2);
			if (dataById4 == null)
			{
				return false;
			}
			if (dataById4.GINCOJIAGKC == 0L || (dataById4.GINCOJIAGKC > num3 && dataById4.ACFFDNHHDGH < num3))
			{
				return true;
			}
			break;
		}
		case 2:
		{
			FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num2);
			if (dataById3 == null)
			{
				return false;
			}
			if (dataById3.DPNEGCDHJHI == 0L || (dataById3.DPNEGCDHJHI > num3 && dataById3.PJGLDKEOBNI < num3))
			{
				return true;
			}
			break;
		}
		case 3:
		{
			KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num2);
			if (dataById2 == null)
			{
				return false;
			}
			if (dataById2.DPNEGCDHJHI == 0L || (dataById2.DPNEGCDHJHI > num3 && dataById2.MNHAHNPNCGH < num3))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	private void MLLFIKFAJKP(EFPLOAKMJLD IGEOLOFOELG)
	{
		BJCJGLJDFKE(IGEOLOFOELG.HFECNFHCGGM);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IGEOLOFOELG.HFECNFHCGGM);
		int num = 0;
		if (dataById.PAPJDGEPNMB == 180 && IGEOLOFOELG.HFECNFHCGGM == Singleton<LMAIIFAKIDH>.Instance.HPNIKAPKPNC())
		{
			num = LEMMOOEPCDK(IGEOLOFOELG.HFECNFHCGGM, 0L);
		}
		KAEBMOBGAPN(IGEOLOFOELG.HFECNFHCGGM, IGEOLOFOELG.MBDABOECGJH);
		Singleton<MessageSystemEx>.Instance.SendMessage(5000u, IGEOLOFOELG.HFECNFHCGGM);
		if (dataById.PAPJDGEPNMB == 11)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "Barracks");
		}
		else if (dataById.PAPJDGEPNMB == 38)
		{
			Singleton<KOBBPNOHLFJ>.Instance.LMGJOGHNPEP(dataById.IHCHOJFOAAJ);
		}
		else if (dataById.PAPJDGEPNMB == 22)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "UAV");
		}
		else if (dataById.PAPJDGEPNMB == 180 && IGEOLOFOELG.HFECNFHCGGM == Singleton<LMAIIFAKIDH>.Instance.HPNIKAPKPNC())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.FavorUpdate, IGEOLOFOELG.HFECNFHCGGM, num);
		}
		if (dataById.IHCHOJFOAAJ == 182)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "UAV");
		}
		if (dataById.IHCHOJFOAAJ == 121 || dataById.IHCHOJFOAAJ == 122 || dataById.IHCHOJFOAAJ == 123 || dataById.IHCHOJFOAAJ == 124 || dataById.IHCHOJFOAAJ == 2)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "UAV");
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void CLBLAEDAENK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEIBJCKHNMN dKMPBDOFJNA = new AEIBJCKHNMN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public List<BBIPLPPPFFN> FPNGLKMIJOJ()
	{
		List<BBIPLPPPFFN> list = null;
		foreach (KeyValuePair<LGKMAACCKOO, Dictionary<uint, int>> item in ENCPBAHINKJ)
		{
			foreach (KeyValuePair<uint, int> item2 in item.Value)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.Key);
				long num = BHMOJKJODNI.MEOALDLGJKP(dataById.IHCHOJFOAAJ);
				if (num <= 0 || num >= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					continue;
				}
				BBIPLPPPFFN bBIPLPPPFFN = PHAIKAJIFAG(dataById.IHCHOJFOAAJ);
				if (bBIPLPPPFFN.KPLBBCMGMKJ > 0)
				{
					if (list == null)
					{
						list = new List<BBIPLPPPFFN>();
					}
					list.Add(bBIPLPPPFFN);
				}
			}
		}
		return list;
	}

	private bool AELIKPICFPC(LGKMAACCKOO CDIPFANGEPI)
	{
		switch (CDIPFANGEPI)
		{
		case LGKMAACCKOO.Resource:
		case LGKMAACCKOO.Stamina:
		case LGKMAACCKOO.NormalItem:
		case LGKMAACCKOO.Ticket:
		case LGKMAACCKOO.Giftpick:
		case LGKMAACCKOO.PlayerAvatar:
		case LGKMAACCKOO.Medal:
		case LGKMAACCKOO.Title:
		case LGKMAACCKOO.Coupon:
		case LGKMAACCKOO.SkinExchange:
		case LGKMAACCKOO.BattlepassSaleoff:
			return true;
		default:
			return false;
		}
	}

	public List<PGCEMCDNEJI> NEOIGKAKKAA()
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		if (OKEKLJNAKMO != null)
		{
			foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
			{
				if (HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).PAPJDGEPNMB != 10 || item.MHKEFAALEGD.Count != 0)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void CCKOLJGGBHJ()
	{
		DMJIIBLMIAD dMJIIBLMIAD = LNALHECDFCN(PLHDOIBPNOP);
		if (dMJIIBLMIAD == null)
		{
			return;
		}
		if (GPGIKCIDPKD <= 0f)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(PLHDOIBPNOP, GCKPICGHAPN: true);
			if (oIJFLKHENML.FJOHFBDLKDH.Count > 0)
			{
				GPGIKCIDPKD = oIJFLKHENML.FJOHFBDLKDH[0];
			}
		}
		float num = (float)(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - dMJIIBLMIAD.IAOOMKHPKAL) % GPGIKCIDPKD;
		num = ((num > 0f) ? num : (GPGIKCIDPKD - 20f));
		float num2 = GPGIKCIDPKD - num;
		num2 = ((num2 <= 0f) ? GPGIKCIDPKD : num2);
		LDOCLHFANED = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2, (object BPHHALPPCME) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(9007u, null);
			CCKOLJGGBHJ();
		});
	}

	public int COKIBAFKLGD()
	{
		return LEMMOOEPCDK(101u, 0L);
	}

	public void MHHHDHOGPNL(List<uint> NAEGAPEOPEP, List<uint> JAJMANNGAIC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DLOHHEJHJGF dLOHHEJHJGF = new DLOHHEJHJGF();
		for (int i = 0; i < NAEGAPEOPEP.Count; i++)
		{
			dLOHHEJHJGF.OBEBGDFKDJC[NAEGAPEOPEP.get_Item(i)] = JAJMANNGAIC.get_Item(i);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dLOHHEJHJGF, JJKNCOLEFOO);
	}

	private void OCMMLHEJDDE(object NAPOICNDPCB)
	{
		AAIENHNGENA = 0L;
		DMENHKGBOMP = null;
		PEPILNHDAJK();
	}

	public List<BBIPLPPPFFN> IPOILFBFANM(List<BBIPLPPPFFN> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Sort((BBIPLPPPFFN a, BBIPLPPPFFN b) =>
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(a.CICBJAGANKJ);
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(b.CICBJAGANKJ);
			if (oIJFLKHENML.HDLBLNMJEIF == oIJFLKHENML2.HDLBLNMJEIF)
			{
				if (oIJFLKHENML.IHCHOJFOAAJ == oIJFLKHENML2.IHCHOJFOAAJ)
				{
					long num = AEPAJHMCKDM.MEOALDLGJKP(a);
					long num2 = AEPAJHMCKDM.MEOALDLGJKP(b);
					if (num == num2)
					{
						return 0;
					}
					if (num >= num2)
					{
						return -1;
					}
					return 1;
				}
				if (oIJFLKHENML.IHCHOJFOAAJ <= oIJFLKHENML2.IHCHOJFOAAJ)
				{
					return -1;
				}
				return 1;
			}
			return (oIJFLKHENML.HDLBLNMJEIF > oIJFLKHENML2.HDLBLNMJEIF) ? 1 : (-1);
		});
		return JPFCMHEDDEJ;
	}

	public int BCHDMGGDIOE()
	{
		return LEMMOOEPCDK(25u, 0L);
	}

	public int DFIOKDOMPMO(uint KOKKEMABOMA, bool KAFGHMIAFED = true, long FPBPNJPKBFG = 0L)
	{
		if (KOKKEMABOMA == 0)
		{
			return 0;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return 0;
		}
		LGKMAACCKOO lGKMAACCKOO = (LGKMAACCKOO)dataById.PAPJDGEPNMB;
		switch (lGKMAACCKOO)
		{
		case LGKMAACCKOO.Stamina:
			return HGFLMPLBCBD(KOKKEMABOMA);
		case LGKMAACCKOO.StaminaLimited:
		{
			int num = 0;
			if (FPBPNJPKBFG == 0L)
			{
				foreach (KeyValuePair<uint, EEMFKFAFAHK> item in DCGIHBJOLJA)
				{
					if (item.Key == KOKKEMABOMA)
					{
						EEMFKFAFAHK value4 = item.Value;
						if (value4.FFFCOPAFPOO != null)
						{
							num += value4.FFFCOPAFPOO.FHDHKCANPLA.Count;
						}
					}
				}
			}
			else
			{
				foreach (KeyValuePair<uint, EEMFKFAFAHK> item2 in DCGIHBJOLJA)
				{
					uint key = item2.Key;
					if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key).PAPJDGEPNMB != 170)
					{
						continue;
					}
					EEMFKFAFAHK value5 = item2.Value;
					if (value5.FFFCOPAFPOO == null)
					{
						continue;
					}
					foreach (long item3 in value5.FFFCOPAFPOO.FHDHKCANPLA)
					{
						if (FPBPNJPKBFG == item3)
						{
							num++;
						}
					}
				}
			}
			return num;
		}
		case LGKMAACCKOO.EsCoin:
		case LGKMAACCKOO.EsBoxUnlock:
			return Singleton<MHJIIPMGNOD>.Instance.DLCOCKKPLKJ(KOKKEMABOMA);
		default:
		{
			if (MHJIIPMGNOD.CMGHOEPFCMF(lGKMAACCKOO))
			{
				return Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(KOKKEMABOMA);
			}
			if (!ENCPBAHINKJ.ContainsKey(lGKMAACCKOO))
			{
				if (lGKMAACCKOO == LGKMAACCKOO.Wishcreate || lGKMAACCKOO == LGKMAACCKOO.WishMaterial || lGKMAACCKOO == LGKMAACCKOO.WishRecipe)
				{
					return Singleton<EBNLCPEGKCN>.Instance.CHDFDGDMIHC(KOKKEMABOMA);
				}
				return 0;
			}
			Dictionary<uint, int> dictionary = ENCPBAHINKJ.get_Item(lGKMAACCKOO);
			dictionary.TryGetValue(KOKKEMABOMA, out var value);
			if (KAFGHMIAFED && LKPKEOCIFAI.MBKHPJMFDEC.EPNBCNNBCHI == 0)
			{
				if (KOKKEMABOMA == 10 && dictionary.TryGetValue(11u, out var value2))
				{
					value += value2;
				}
				if (KOKKEMABOMA == 11 && dictionary.TryGetValue(10u, out var value3))
				{
					value += value3;
				}
			}
			return value;
		}
		}
	}

	public void MMCEIBJPFNN()
	{
		if (OKEKLJNAKMO == null)
		{
			return;
		}
		for (int num = OKEKLJNAKMO.Count - 1; num >= 0; num--)
		{
			if (JMKDGFNBADF(OKEKLJNAKMO[num].HAJIHOIOLEO))
			{
				LoggerHelper.Info($"[LobbyTutorial] [DropCache] Remove LobbyInteract {OKEKLJNAKMO[num]}  Count:{OKEKLJNAKMO.Count}  FrameCount:{Time.frameCount}");
				OKEKLJNAKMO.Remove(OKEKLJNAKMO[num]);
			}
		}
	}

	public NIBDDEKOMCL MFMBIPNGOFH(uint KOKKEMABOMA)
	{
		NIBDDEKOMCL dataById = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById;
		}
		return null;
	}

	public List<PGCEMCDNEJI> HEEFPLBGCEH()
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		if (OKEKLJNAKMO != null)
		{
			foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
			{
				if (HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).PAPJDGEPNMB == 20)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void BEHBOCHLJNL(NEGIFPOAPJH IGEOLOFOELG)
	{
		BHMOJKJODNI.KHKFPFFPBNB();
		KAEBMOBGAPN(IGEOLOFOELG.OLDCFFCHHMK);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void MABDAOOKAAK()
	{
		JBDLKGDCNCD.Clear();
		FKACJDIMDFD.Clear();
	}

	private void LKJPOGBONAJ(PGCEMCDNEJI KJJNNBEPGIA)
	{
		bool flag = DNCAMIMFAFL(KJJNNBEPGIA.HFECNFHCGGM) && LKPKEOCIFAI.MBKHPJMFDEC.EPNBCNNBCHI == 0;
		foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
		{
			bool flag2 = DNCAMIMFAFL(item.HFECNFHCGGM) & flag;
			if (((item.HFECNFHCGGM == KJJNNBEPGIA.HFECNFHCGGM && !CAHBNOLAGHC(KJJNNBEPGIA.HFECNFHCGGM) && !MLDNDGGFCAO(item, KJJNNBEPGIA)) | flag2) && KJJNNBEPGIA.MBDABOECGJH != 0)
			{
				item.MBDABOECGJH += KJJNNBEPGIA.MBDABOECGJH;
				return;
			}
		}
		OKEKLJNAKMO.Add(KJJNNBEPGIA);
	}

	public Dictionary<uint, uint> EMCNOCFMHCL()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (PGCEMCDNEJI item in JBDLKGDCNCD)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM);
			if (oIJFLKHENML != null && item.MBDABOECGJH != 0 && AEPAJHMCKDM.MBPEOOPJKMP(oIJFLKHENML.PAPJDGEPNMB))
			{
				if (dictionary.ContainsKey(item.HFECNFHCGGM))
				{
					dictionary.get_Item(item.HFECNFHCGGM) += item.MBDABOECGJH;
				}
				else
				{
					dictionary.set_Item(item.HFECNFHCGGM, item.MBDABOECGJH);
				}
			}
		}
		return dictionary;
	}

	private void LKAMGCHGNGH(long ONMNBCGFDLA)
	{
		if (AAIENHNGENA == 0L || AAIENHNGENA > ONMNBCGFDLA)
		{
			AAIENHNGENA = ONMNBCGFDLA;
			if (DMENHKGBOMP != null && !DMENHKGBOMP.CHBHOPHEGHL)
			{
				DMENHKGBOMP.OEIAOOGFNBJ(AAIENHNGENA, OCMMLHEJDDE, null);
			}
			else
			{
				DMENHKGBOMP = Singleton<GIFAMAJJIJH>.Instance.JFAHMKEFADA(AAIENHNGENA, OCMMLHEJDDE);
			}
		}
	}

	public void BCFPBHNMAOC()
	{
		JELBJONPGEB();
	}

	public int HGFLMPLBCBD(uint KOKKEMABOMA)
	{
		DMJIIBLMIAD dMJIIBLMIAD = LNALHECDFCN(KOKKEMABOMA);
		if (dMJIIBLMIAD == null)
		{
			return 0;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML.PAPJDGEPNMB == 2)
		{
			int num = NJCMLCPDGMK(KOKKEMABOMA);
			if (dMJIIBLMIAD.DNKINNAGKKE > num)
			{
				return dMJIIBLMIAD.DNKINNAGKKE;
			}
			if (oIJFLKHENML.FJOHFBDLKDH == null || oIJFLKHENML.FJOHFBDLKDH.Length != 3)
			{
				return dMJIIBLMIAD.DNKINNAGKKE;
			}
			int num2 = oIJFLKHENML.FJOHFBDLKDH[1];
			int num3 = oIJFLKHENML.FJOHFBDLKDH[0];
			long num4 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - dMJIIBLMIAD.IAOOMKHPKAL;
			long num5 = dMJIIBLMIAD.DNKINNAGKKE + num2 * GFMath.FloorToInt(num4 / num3);
			if (num5 > num)
			{
				num5 = num;
			}
			num5 = Math.Max(0L, num5);
			return (int)num5;
		}
		return 0;
	}

	public RepeatedField<PGCEMCDNEJI> JBNMOLFINJJ()
	{
		return OKEKLJNAKMO;
	}

	public void HIEEPMPIBJD()
	{
		IIAPELHEENE.Clear();
		ENCPBAHINKJ.Clear();
		DCGIHBJOLJA.Clear();
		OKEKLJNAKMO.Clear();
		MABDAOOKAAK();
		DDPJBBPADAG.Clear();
		if (LDOCLHFANED != null)
		{
			LDOCLHFANED.OFCHJEBIIKP();
			LDOCLHFANED = null;
		}
		if (DMENHKGBOMP != null)
		{
			DMENHKGBOMP.OFCHJEBIIKP();
			DMENHKGBOMP = null;
		}
		AAIENHNGENA = 0L;
	}

	private void AIPHDIBFIIG(PGCEMCDNEJI KJJNNBEPGIA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KJJNNBEPGIA.HFECNFHCGGM);
		if (dataById != null && dataById.PAPJDGEPNMB == 37)
		{
			BPMIENFKDEC(KJJNNBEPGIA);
		}
	}

	public bool JPMILICIOEE()
	{
		if (OKEKLJNAKMO != null)
		{
			foreach (PGCEMCDNEJI item in OKEKLJNAKMO)
			{
				if (JMKDGFNBADF(item.HAJIHOIOLEO))
				{
					return true;
				}
			}
		}
		return false;
	}
}
