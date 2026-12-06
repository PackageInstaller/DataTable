using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class BNBBMLJDNKF : Singleton<BNBBMLJDNKF>
{
	[CompilerGenerated]
	private sealed class CKIPHGPCJJJ
	{
		public Action<bool> callback;

		public CKIPHGPCJJJ()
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

		internal void NNAGAHCPGIB(int errorCode)
		{
			callback?.Invoke(obj: true);
		}
	}

	[CompilerGenerated]
	private sealed class CKLACHHBEIC
	{
		public BNBBMLJDNKF _003C_003E4__this;

		public int showNum;

		public bool isInLobby;

		public CKLACHHBEIC()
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

		internal void CKJNHGPBMML(object o)
		{
			_003C_003E4__this.GKJPKLKJHDG = false;
		}

		internal void GFODMFLKBFP(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.GKJPKLKJHDG = false;
				_003C_003E4__this.KLFLDOFJOHH(showNum, isInLobby);
			}
		}
	}

	public static string NEPKCPIDLLK = "OpenCleanlinessDialog_";

	public uint DDBFNFMKLKJ;

	public uint APPDANDKMMN;

	public RepeatedField<uint> DMBONGBCKOO = new RepeatedField<uint>();

	public bool CBGPBGDJGCK;

	public bool JBMOFBKOPOJ;

	public uint JLDDNNBCCFK;

	public uint DCDBHHECLHC;

	private GDCCDHPGAEI FNDCFFLONFK;

	public KIFAHDCJPML ONGCIFPAPDF;

	public uint IEFEGJGGKMH;

	public KIFAHDCJPML DILCMLDDIIE;

	public MapField<uint, uint> GAIMCLBBLJO = new MapField<uint, uint>();

	public Dictionary<uint, List<uint>> FKLOFIFPNCB = new Dictionary<uint, List<uint>>();

	public Dictionary<uint, Dictionary<uint, List<uint>>> OAFCIAELJGI = new Dictionary<uint, Dictionary<uint, List<uint>>>();

	private bool GKJPKLKJHDG;

	private AJKNCHEJGEA LGBGNDHCIBG;

	public GDCCDHPGAEI FFBMNJKKICC => FNDCFFLONFK;

	public uint BBPJKNJOLPP
	{
		get
		{
			if (Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
			{
				return Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE.EGMMPPMFOHG;
			}
			return 0u;
		}
	}

	public void HIEEPMPIBJD()
	{
		FNDCFFLONFK = null;
		DDBFNFMKLKJ = 0u;
		APPDANDKMMN = 0u;
		DMBONGBCKOO.Clear();
		CBGPBGDJGCK = false;
		JBMOFBKOPOJ = false;
		IEFEGJGGKMH = 0u;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
	}

	public void HNBNEFLMJJM(uint GHBFIPLHELO, FPMEMJGMAJF JJKNCOLEFOO = null, uint PEHAAICBIDH = 0u, uint GLMHFKJLMDP = 0u)
	{
		LoggerHelper.Info($"===SendLobbyInteract= {GHBFIPLHELO}");
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.HHJLMCJMOFD(GHBFIPLHELO);
		if (bIEKJCNGBCH != null && GLMHFKJLMDP != 0)
		{
			GLMHFKJLMDP = bIEKJCNGBCH.EOICOPLMKAL.OMPKIALFHKL;
		}
		FBCILIBHKFG dKMPBDOFJNA = new FBCILIBHKFG
		{
			IEFEGJGGKMH = GHBFIPLHELO,
			MBFMPGDLIKN = PEHAAICBIDH,
			OMPKIALFHKL = GLMHFKJLMDP
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public List<CPCHHGOFGPK.DFADGOHHMJC> CEKCHDFLCKG(RepeatedField<PGCEMCDNEJI> CAHGFMMDNCF)
	{
		List<CPCHHGOFGPK.DFADGOHHMJC> list = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HJEOEEHIBHG.HODICPMNCEB;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (PGCEMCDNEJI item in CAHGFMMDNCF)
		{
			uint num = item.HFECNFHCGGM;
			uint num2 = item.MBDABOECGJH;
			int num3 = HOMJKCMHFCE.OMFPOKKFHHO(num).PAPJDGEPNMB;
			LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(num3);
			if ((item.MDDFBDBEDLO != 0 && item.MBDABOECGJH == 0) || !EEDEOLNDCFF.JMKDGFNBADF(item.HAJIHOIOLEO) || repeatedField.Contains((uint)num3))
			{
				continue;
			}
			bool flag = num3 == LGKMAACCKOO.WeaponSkin.GetHashCode() || num3 == LGKMAACCKOO.WeaponModSkin.GetHashCode();
			if (((num3 == LGKMAACCKOO.Gun.GetHashCode()) | flag) && num2 == 0)
			{
				foreach (KeyValuePair<uint, uint> item2 in item.MHKEFAALEGD)
				{
					uint key = item2.Key;
					uint value = item2.Value;
					if (dictionary.ContainsKey(key))
					{
						dictionary.get_Item(key) += value;
					}
					else
					{
						dictionary.set_Item(key, value);
					}
				}
			}
			else if (flag)
			{
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC.FFHELMIJJNE = item;
				list.Add(dFADGOHHMJC);
			}
			else if (num3 == LGKMAACCKOO.ClothesPart.GetHashCode())
			{
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC2 = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC2.FFHELMIJJNE = item;
				list.Add(dFADGOHHMJC2);
			}
			else if (item.EMFJIGCCBJK.Count > 0)
			{
				if (dictionary.ContainsKey(num))
				{
					dictionary.get_Item(num) += num2;
				}
				else
				{
					dictionary.set_Item(num, num2);
				}
			}
			else
			{
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC3 = new CPCHHGOFGPK.DFADGOHHMJC();
				dFADGOHHMJC3.FFHELMIJJNE = item;
				list.Add(dFADGOHHMJC3);
			}
		}
		foreach (KeyValuePair<uint, uint> item3 in dictionary)
		{
			CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC4 = new CPCHHGOFGPK.DFADGOHHMJC();
			PGCEMCDNEJI pGCEMCDNEJI = new PGCEMCDNEJI();
			pGCEMCDNEJI.HFECNFHCGGM = item3.Key;
			pGCEMCDNEJI.MBDABOECGJH = item3.Value;
			pGCEMCDNEJI.DADPFNOEOJC = 0uL;
			dFADGOHHMJC4.FFHELMIJJNE = pGCEMCDNEJI;
			list.Add(dFADGOHHMJC4);
		}
		list.Sort((CPCHHGOFGPK.DFADGOHHMJC itemData1, CPCHHGOFGPK.DFADGOHHMJC itemData2) => CPCHHGOFGPK.AOJFGOANAMF(itemData1, itemData2));
		return list;
	}

	public void KGLFJNAKECB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (ELCLECKEIGP.PCLGMFHGCAL() && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			GJLDCIGMILE();
		}
	}

	public bool ANBLLJCOING(uint IHCHOJFOAAJ)
	{
		if (Singleton<INJOENDPKPA>.Instance.BADHABIEAPK.TryGetValue(3u, out var value))
		{
			return !value.AILLJFKNAEJ.Contains(IHCHOJFOAAJ);
		}
		return true;
	}

	public void LLKLKJALOGI(uint LDDCMFNFCDN)
	{
		if (LDDCMFNFCDN > JLDDNNBCCFK && LDDCMFNFCDN == APPDANDKMMN)
		{
			JLDDNNBCCFK = LDDCMFNFCDN;
			DCDBHHECLHC = JLDDNNBCCFK;
		}
	}

	private void FILNEHBJNAC(ILOGNCEKKGC BPNAMLNEDMJ)
	{
		DDBFNFMKLKJ = BPNAMLNEDMJ.OHNDMNKIOLK;
		JLDDNNBCCFK = APPDANDKMMN;
		APPDANDKMMN = BPNAMLNEDMJ.JPFAJFADBGF;
		CBGPBGDJGCK = BPNAMLNEDMJ.CBGPBGDJGCK;
		Singleton<MessageSystemEx>.Instance.SendMessage(41306u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
		LoggerHelper.Info($"LobbyQuestHeatUpdateDelegate, HeatTodayLast={JLDDNNBCCFK} - HeatToday={APPDANDKMMN} FirstRewardClaimed={CBGPBGDJGCK}");
	}

	public bool BHDGIACLMKH()
	{
		if (JLDDNNBCCFK < LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM)
		{
			return JLDDNNBCCFK < APPDANDKMMN;
		}
		return false;
	}

	public bool KGCDBEOOLKF(uint KKLDDNLAGHN, uint GLMHFKJLMDP = 0u, Action<bool> JJKNCOLEFOO = null)
	{
		CKIPHGPCJJJ CS_0024_003C_003E8__locals5 = new CKIPHGPCJJJ();
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (KKLDDNLAGHN != 201)
		{
			if (APPDANDKMMN >= LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM)
			{
				CS_0024_003C_003E8__locals5.callback?.Invoke(obj: false);
				return false;
			}
			if (DDBFNFMKLKJ >= LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF && CBGPBGDJGCK)
			{
				CS_0024_003C_003E8__locals5.callback?.Invoke(obj: false);
				return false;
			}
		}
		if (LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(KKLDDNLAGHN, ignoreEmpty: true) == null)
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(obj: false);
			return false;
		}
		bool cBGPBGDJGCK = CBGPBGDJGCK;
		HNBNEFLMJJM(0u, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(obj: true);
		}, KKLDDNLAGHN, GLMHFKJLMDP);
		IEFEGJGGKMH = 0u;
		return !cBGPBGDJGCK;
	}

	public bool MPHKEOJLJEJ()
	{
		if (!CBGPBGDJGCK)
		{
			return true;
		}
		return false;
	}

	private void GLGEBHMPGHI(GDCCDHPGAEI BPNAMLNEDMJ)
	{
		FNDCFFLONFK = BPNAMLNEDMJ;
		if (BPNAMLNEDMJ != null)
		{
			GAIMCLBBLJO = BPNAMLNEDMJ.MAJIGHLDOIA;
			DDBFNFMKLKJ = BPNAMLNEDMJ.DDBFNFMKLKJ;
			APPDANDKMMN = BPNAMLNEDMJ.APPDANDKMMN;
			JLDDNNBCCFK = APPDANDKMMN;
			DCDBHHECLHC = JLDDNNBCCFK;
			DMBONGBCKOO = BPNAMLNEDMJ.DMBONGBCKOO;
			JBMOFBKOPOJ = APPDANDKMMN != 0;
			CBGPBGDJGCK = APPDANDKMMN != 0;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
			LoggerHelper.Info($"LobbyGetQuestnfoDelegate {DDBFNFMKLKJ} - HeatToday={APPDANDKMMN} - {DMBONGBCKOO.Count} FirstRewardClaimed={CBGPBGDJGCK}");
		}
	}

	public void GJLDCIGMILE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ENEKLDKHHPB dKMPBDOFJNA = new ENEKLDKHHPB();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public GDANBLNFMNO DGDGFEGHLPG(OJCKAPJJMJO ILIEJECHCID)
	{
		GDANBLNFMNO gDANBLNFMNO = GDANBLNFMNO.NotComplete;
		if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < ILIEJECHCID.KDJGOMNJJDG)
		{
			return GDANBLNFMNO.NotComplete;
		}
		if (Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(ILIEJECHCID.BJHIGAPDGBP))
		{
			return GDANBLNFMNO.Received;
		}
		return GDANBLNFMNO.CanReceive;
	}

	public bool GAPLGCECFMK(uint IKFDAONOKLM)
	{
		return DMBONGBCKOO.IndexOf(IKFDAONOKLM) > -1;
	}

	public void KHBCIGLABGJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ABFLNPLGFFJ dKMPBDOFJNA = new ABFLNPLGFFJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void HGMPFCGBHJJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
	}

	public int KIFHFCIAOHF()
	{
		int num = 0;
		foreach (OJCKAPJJMJO item in LKPKEOCIFAI.NICFBNOONBK.GetList())
		{
			if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ >= item.GJJAJOADEGG && !Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(item.BJHIGAPDGBP))
			{
				num++;
			}
		}
		return num;
	}

	public void HDNKEOHMGAC(int LPGHEPDPNJK = 3, bool FLKFODDFPPH = true)
	{
		CKLACHHBEIC CS_0024_003C_003E8__locals11 = new CKLACHHBEIC();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.showNum = LPGHEPDPNJK;
		CS_0024_003C_003E8__locals11.isInLobby = FLKFODDFPPH;
		if (CS_0024_003C_003E8__locals11.showNum == 1)
		{
			KLFLDOFJOHH(CS_0024_003C_003E8__locals11.showNum, CS_0024_003C_003E8__locals11.isInLobby);
		}
		else
		{
			if (GKJPKLKJHDG)
			{
				return;
			}
			GKJPKLKJHDG = true;
			LGBGNDHCIBG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object o) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.GKJPKLKJHDG = false;
			});
			Singleton<BKEHAFOPMIA>.Instance.AKKGDPEPKKC((int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.GKJPKLKJHDG = false;
					CS_0024_003C_003E8__locals11._003C_003E4__this.KLFLDOFJOHH(CS_0024_003C_003E8__locals11.showNum, CS_0024_003C_003E8__locals11.isInLobby);
				}
			});
		}
	}

	public bool HOAKKHDCGPE()
	{
		return PlayerPrefs.GetInt(NEPKCPIDLLK + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, 0) != 0;
	}

	public void IIOHJAAHGEH()
	{
		IEFEGJGGKMH = 0u;
	}

	public bool DHMFNHAFLIH(KIFAHDCJPML GLHOEMMHGDM, KLDJMLMACHB PEHAAICBIDH)
	{
		if (APPDANDKMMN >= LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM && CBGPBGDJGCK)
		{
			return false;
		}
		if (DDBFNFMKLKJ >= LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF && CBGPBGDJGCK)
		{
			return false;
		}
		if (GLHOEMMHGDM == null)
		{
			return false;
		}
		if (LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById((uint)PEHAAICBIDH, ignoreEmpty: true) == null)
		{
			return false;
		}
		bool cBGPBGDJGCK = CBGPBGDJGCK;
		HNBNEFLMJJM(GLHOEMMHGDM.ENJFAHGNLKK, (int errorCode) =>
		{
		}, (uint)PEHAAICBIDH);
		ONGCIFPAPDF = GLHOEMMHGDM;
		IEFEGJGGKMH = GLHOEMMHGDM.ENJFAHGNLKK;
		return !cBGPBGDJGCK;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/LobbyDailyQuest", ELLOEOPJNMO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GDCCDHPGAEI>(AFKDMDMGOAJ.MsgScLobbyGetQuestInfo, GLGEBHMPGHI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGIGDFHGLOC>(AFKDMDMGOAJ.MsgScLobbyQuestDailyUpdate, FHOCMLAEDAI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<COPDANBLAGP>(AFKDMDMGOAJ.MsgScLobbyQuestWeeklyUpdate, LFHHPIJPKNE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILOGNCEKKGC>(AFKDMDMGOAJ.MsgScLobbyQuestHeatUpdate, FILNEHBJNAC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HKHFKLLHCHA>(AFKDMDMGOAJ.MsgScLobbyGetWeeklyQuestReward, ELMLINCFPCE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MKLHGIHPKHL>(AFKDMDMGOAJ.MsgScLobbyInteract, EJJEKADEGFA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JEONPJEGIAP>(AFKDMDMGOAJ.MsgScLobbyGetAllWeeklyQuestReward, KHDJPNKECAD);
	}

	private bool PBKBONNMAJB(NNIAJFAHOHP JHHAGBEHFDJ, out HashSet<uint> MGDEDBFDMAA)
	{
		MGDEDBFDMAA = new HashSet<uint>();
		if (JHHAGBEHFDJ.ELICMKOKKFL == 201)
		{
			return true;
		}
		if (JHHAGBEHFDJ.ELICMKOKKFL == 623)
		{
			return false;
		}
		bool result = false;
		if (JHHAGBEHFDJ.PAPJDGEPNMB == 1)
		{
			if (JHHAGBEHFDJ.ALIEKLKFKJL != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((PIMBOIHDNAI)JHHAGBEHFDJ.ALIEKLKFKJL))
			{
				return false;
			}
			if (FKLOFIFPNCB.TryGetValue(JHHAGBEHFDJ.ELICMKOKKFL, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(value.get_Item(i));
					bool flag = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(dataById.PMCABJDFNDH);
					if (JHHAGBEHFDJ.FDKMFJFIDEI.Count > 0)
					{
						LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.PMCABJDFNDH);
						if (JHHAGBEHFDJ.FDKMFJFIDEI.Contains(dataById2.PKIOIDKPECP) & flag)
						{
							result = true;
							uint item = Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(value.get_Item(i));
							MGDEDBFDMAA.Add(item);
						}
					}
					else if (flag)
					{
						result = true;
						uint item2 = Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(value.get_Item(i));
						MGDEDBFDMAA.Add(item2);
					}
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	public List<uint> FAPLAKNLLPC(uint FGGOFDJBDKM, uint PEHAAICBIDH)
	{
		if (OAFCIAELJGI.TryGetValue(FGGOFDJBDKM, out var value) && value.TryGetValue(PEHAAICBIDH, out var value2))
		{
			return new List<uint>(value2);
		}
		return new List<uint>();
	}

	public void FGCJFGHOEJF()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41308u, 1);
	}

	public void ELOOLOGOIKK()
	{
		if (BHDGIACLMKH())
		{
			if (PDOCNHDPILG.EHHONDLGFJK() >= Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN)
			{
				LoggerHelper.Info($"<color=red>DailyQuest 重复打开活跃度tips {Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN} </color>");
			}
			else
			{
				PDOCNHDPILG.ELOOLOGOIKK();
			}
		}
	}

	public void EDAODDNDBGF()
	{
		JLDDNNBCCFK = APPDANDKMMN;
	}

	public bool FKCHJAMOABJ()
	{
		if (IEFEGJGGKMH == 0)
		{
			return false;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(IEFEGJGGKMH);
		if (dataById != null)
		{
			RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(dataById);
			if (repeatedField.IndexOf(603u) > -1 || repeatedField.IndexOf(602u) > -1 || repeatedField.IndexOf(601u) > -1)
			{
				return true;
			}
		}
		return false;
	}

	public void BCBDMPDBEMG()
	{
		PlayerPrefs.SetInt(NEPKCPIDLLK + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
	}

	private void KHDJPNKECAD(JEONPJEGIAP BPNAMLNEDMJ)
	{
		foreach (uint item in BPNAMLNEDMJ.PCILPNCKCPP)
		{
			DMBONGBCKOO.Add(item);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41307u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyHeatDaily");
	}

	public void HAEMMOPEOCF()
	{
		HNBNEFLMJJM(1023001u, null, 603u);
	}

	private void LFHHPIJPKNE(COPDANBLAGP BPNAMLNEDMJ)
	{
		DDBFNFMKLKJ = BPNAMLNEDMJ.OHNDMNKIOLK;
		DMBONGBCKOO = BPNAMLNEDMJ.DMBONGBCKOO;
		Singleton<MessageSystemEx>.Instance.SendMessage(41307u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
	}

	public void ODNPKJJGEEE(uint IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KNLFFDBALJE dKMPBDOFJNA = new KNLFFDBALJE
		{
			PCILPNCKCPP = IKFDAONOKLM
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool CCODOBPMPIB(uint JJKLPBJIONI)
	{
		bool result = false;
		if (LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(JJKLPBJIONI, ignoreEmpty: true) != null)
		{
			result = true;
		}
		return result;
	}

	private void EJJEKADEGFA(MKLHGIHPKHL BPNAMLNEDMJ)
	{
		JBMOFBKOPOJ = CBGPBGDJGCK;
		CBGPBGDJGCK = BPNAMLNEDMJ.CBGPBGDJGCK;
		if (CBGPBGDJGCK)
		{
			_ = JBMOFBKOPOJ;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(BPNAMLNEDMJ.IEFEGJGGKMH, ignoreEmpty: true);
		if (dataById != null)
		{
			BNBIEELLEML.BAPPFLKMIFO(dataById).IndexOf(603u);
			_ = -1;
		}
		LoggerHelper.Info($"LobbyInteractDelegate  FirstRewardClaimed={CBGPBGDJGCK}");
	}

	private void ELMLINCFPCE(HKHFKLLHCHA BPNAMLNEDMJ)
	{
		DMBONGBCKOO.Add(BPNAMLNEDMJ.PCILPNCKCPP);
		Singleton<MessageSystemEx>.Instance.SendMessage(41307u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyHeatDaily");
	}

	public int ELLOEOPJNMO(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = Singleton<BKEHAFOPMIA>.Instance.FKGOFJLHKNK(null);
		if (num > 0)
		{
			return num;
		}
		num = Singleton<BKEHAFOPMIA>.Instance.AHEPGJCCOMO(null);
		if (num > 0)
		{
			return num;
		}
		num = Singleton<BKEHAFOPMIA>.Instance.KOFFDGPKFJF(null);
		if (num > 0)
		{
			return num;
		}
		if (!HOAKKHDCGPE())
		{
			return 1;
		}
		return 0;
	}

	public List<NLGDJKKOALP> NMMACBGPABC()
	{
		List<NLGDJKKOALP> list = new List<NLGDJKKOALP>();
		LKPKEOCIFAI.LHPBCFMNOPJ.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.LHPBCFMNOPJ.Count; i++)
		{
			NNIAJFAHOHP nNIAJFAHOHP = LKPKEOCIFAI.LHPBCFMNOPJ[i];
			if (!nNIAJFAHOHP.MBIAKEALKEN || !PBKBONNMAJB(nNIAJFAHOHP, out var MGDEDBFDMAA))
			{
				continue;
			}
			uint num = nNIAJFAHOHP.KIMMPFJAFIM;
			PDGFKOJIODA bFNMHCFDELN = PDGFKOJIODA.None;
			if (num == BBPJKNJOLPP)
			{
				bFNMHCFDELN = PDGFKOJIODA.Doing;
			}
			else
			{
				GAIMCLBBLJO.TryGetValue(num, out var value);
				if (nNIAJFAHOHP.CCFNJIAIHMB == 0)
				{
					if (value != 0)
					{
						bFNMHCFDELN = PDGFKOJIODA.DoneOnce;
					}
				}
				else if (value >= LKPKEOCIFAI.LHPBCFMNOPJ[i].CCFNJIAIHMB)
				{
					bFNMHCFDELN = PDGFKOJIODA.Completed;
				}
				else if (value != 0)
				{
					bFNMHCFDELN = PDGFKOJIODA.DoneOnce;
				}
			}
			NLGDJKKOALP nLGDJKKOALP = new NLGDJKKOALP
			{
				BJHIGAPDGBP = num,
				BFNMHCFDELN = bFNMHCFDELN,
				ANBLLJCOING = ANBLLJCOING(num)
			};
			if (nNIAJFAHOHP.FDKMFJFIDEI.Count > 0)
			{
				nLGDJKKOALP.GEHOGGPABCP.AddRange(MGDEDBFDMAA);
			}
			else if (nNIAJFAHOHP.FDKMFJFIDEI.Count <= 0 && nNIAJFAHOHP.PAPJDGEPNMB == 1)
			{
				List<uint> list2 = new List<uint>();
				if (FKLOFIFPNCB.TryGetValue(nNIAJFAHOHP.ELICMKOKKFL, out var value2))
				{
					for (int j = 0; j < value2.Count; j++)
					{
						uint item = Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(value2.get_Item(j));
						if (!list2.Contains(item))
						{
							list2.Add(item);
						}
					}
				}
				nLGDJKKOALP.GEHOGGPABCP = list2;
			}
			list.Add(nLGDJKKOALP);
		}
		return (from data in list
			orderby data.BFNMHCFDELN switch
			{
				PDGFKOJIODA.Doing => 0, 
				PDGFKOJIODA.None => data.ANBLLJCOING ? 1 : 2, 
				PDGFKOJIODA.DoneOnce => 3, 
				PDGFKOJIODA.Completed => 4, 
				_ => 5, 
			}, LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(data.BJHIGAPDGBP)?.DFNKCDEELBF ?? 0 descending
			select data).ToList();
	}

	private void KLFLDOFJOHH(int LPGHEPDPNJK = 3, bool FLKFODDFPPH = true)
	{
		LGBGNDHCIBG?.OFCHJEBIIKP();
		LGBGNDHCIBG = null;
		JHICJLFNNHO jHICJLFNNHO = new JHICJLFNNHO();
		jHICJLFNNHO.PHOAAGHLDAN = LPGHEPDPNJK;
		jHICJLFNNHO.CPNLJKGNMAK = FLKFODDFPPH;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanlinessMainDialog, jHICJLFNNHO);
	}

	private void FHOCMLAEDAI(PGIGDFHGLOC BPNAMLNEDMJ)
	{
		JLDDNNBCCFK = APPDANDKMMN;
		APPDANDKMMN = BPNAMLNEDMJ.JPFAJFADBGF;
		if (APPDANDKMMN == 0)
		{
			JLDDNNBCCFK = APPDANDKMMN;
			DCDBHHECLHC = JLDDNNBCCFK;
		}
		else if (JLDDNNBCCFK > APPDANDKMMN)
		{
			JLDDNNBCCFK = APPDANDKMMN;
			DCDBHHECLHC = JLDDNNBCCFK;
		}
		CBGPBGDJGCK = BPNAMLNEDMJ.CBGPBGDJGCK;
		Singleton<MessageSystemEx>.Instance.SendMessage(41306u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest");
		LoggerHelper.Info($"LobbyQuestDailyUpdatDelegate {JLDDNNBCCFK} - HeatToday={APPDANDKMMN} FirstRewardClaimed={CBGPBGDJGCK}");
	}

	public bool EECPPKBPHHN(KIFAHDCJPML GLHOEMMHGDM = null)
	{
		if (CBGPBGDJGCK && !JBMOFBKOPOJ)
		{
			JBMOFBKOPOJ = CBGPBGDJGCK;
			return true;
		}
		return false;
	}

	public Dictionary<uint, List<uint>> GEGFOLHEAAP()
	{
		FKLOFIFPNCB.Clear();
		OAFCIAELJGI.Clear();
		LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.GCCFAOAADKO.Count; i++)
		{
			KIFAHDCJPML kIFAHDCJPML = LKPKEOCIFAI.GCCFAOAADKO[i];
			uint key = Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(kIFAHDCJPML.ENJFAHGNLKK);
			for (int j = 0; j < kIFAHDCJPML.FIPEMHKGJEO.Count; j++)
			{
				uint key2 = kIFAHDCJPML.FIPEMHKGJEO[j];
				if (!FKLOFIFPNCB.TryGetValue(key2, out var value))
				{
					value = new List<uint>();
					FKLOFIFPNCB.Add(key2, value);
				}
				value.Add(kIFAHDCJPML.ENJFAHGNLKK);
				if (!OAFCIAELJGI.TryGetValue(key, out var value2))
				{
					value2 = new Dictionary<uint, List<uint>>();
					OAFCIAELJGI.Add(key, value2);
				}
				if (!value2.TryGetValue(key2, out var value3))
				{
					value3 = new List<uint>();
					value2.Add(key2, value3);
				}
				value3.Add(kIFAHDCJPML.ENJFAHGNLKK);
			}
		}
		return FKLOFIFPNCB;
	}

	public bool HDJNFOGOACB(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 200 || KOKKEMABOMA == 201)
		{
			return true;
		}
		return false;
	}
}
