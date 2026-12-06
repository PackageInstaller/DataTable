using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class HOMJKCMHFCE : LKPKEOCIFAI
{
	public enum AMIMOHLAOML
	{
		Chapter = 1,
		PPT_Pages = 2,
		PPT_Group = 3,
		Gun = 4,
		Character = 5,
		Weapon = 6,
		WeaponSkin = 7,
		WeaponModSkin = 8,
		IdcardTitle = 9,
		IdcardMedal = 10,
		PlayerAvatarHead = 11,
		PlayerAvatarHeadFrame = 12,
		ChapterAvg = 13,
		ChapterCg = 14,
		CharacterAvg = 15,
		CharacterDaily = 16,
		CommandBackground = 17,
		Handmade = 18,
		HandmadeWallPaper = 19,
		SquadTalent = 22,
		Clothes = 23,
		AchievementChallenge = 24,
		LoveVow = 25,
		SuitGun = 26,
		PlayerCard = 27,
		LoadingPic = 28,
		ChatEmojiGroup = 29,
		LoveArchive = 30,
		TalentKey = 31,
		SpTalentKey = 32,
		LobbyCommander = 33,
		LobbyOutfit = 34,
		LobbyAsmrGun = 35,
		LobbyAsmrScene = 36,
		ItemCompose = 37,
		LobbyCommanderClothesId = 38,
		LobbyCommanderClothes = 39,
		LobbyRoom = 40,
		SuitTab = 41,
		GunIdTransform = 46,
		LobbyOutfitTheme = 44,
		LobbyOutfitCombo = 45,
		LobbyPlant = 49,
		LobbyCookDish = 50,
		LobbyCustomWall = 51,
		EventEndlessTower = 52,
		LobbySticker = LobbyCustomWall,
		LobbyEventConfig = 43,
		LobbyIsoDualInteraction = 53,
		ModPower = 54,
		LobbyFurnitureEdit = 55,
		RepositoryCategory = 56,
		SupportTeam = 57,
		LobbyIntertype = 59,
		ShopSideTag = 60,
		PlayerTheme = 62,
		TalentCopy = 66,
		OutfitCollectionLevel = 67,
		LobbyNpcControl = 68,
		StoreDetachableSuit = 69,
		SpecialSkillBattleConfig = 70,
		SpecialSkillGunGrade = 71,
		Lobby = 999
	}

	[CompilerGenerated]
	private sealed class LPNKGHPGHAD
	{
		public uint partId;

		internal bool HPDLDALJHME(OIJFLKHENML o)
		{
			if (o.FJOHFBDLKDH.Count > 0)
			{
				return o.FJOHFBDLKDH[0] == partId;
			}
			return false;
		}

		public LPNKGHPGHAD()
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

	[CompilerGenerated]
	private sealed class HKIMCFPNLGM
	{
		public uint oldlevel;

		public uint curlevel;

		public HKIMCFPNLGM()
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

		internal bool OMOHOCIENPO(OMFMIFFICBG data)
		{
			if (data.IHCHOJFOAAJ > oldlevel)
			{
				return data.IHCHOJFOAAJ <= curlevel;
			}
			return false;
		}
	}

	public static Dictionary<string, List<string>> PDLLBGPLKOA = null;

	public static Dictionary<string, uint> OGMBJHNEOOK = null;

	public static Dictionary<string, string> LIBHFKENOAD = null;

	public static Dictionary<string, string> GOAJMAPPBIK = null;

	public static Dictionary<string, List<LIPMGECAFGP>> GPHCLBLLDJJ = null;

	public static Dictionary<DevelopProperty, DevelopProperty> FPPICBDIDKG = null;

	private static string[] FAOEFKOMGGJ;

	public static int OIDMMJOJGPK = 4;

	public static int HLCJNPPBFKJ = 6;

	private static int[] KNNMCMLFDFB;

	private static List<MOKNKCBOKAM> IIJCNCJCIOE;

	public static bool IIJOLHNKJPO(int KFHKDLHKMLC, out string PLDNADKNAIA)
	{
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(KFHKDLHKMLC);
		if (dataById == null)
		{
			Debug.LogErrorFormat("can not find hint data by id = {0}", KFHKDLHKMLC);
			PLDNADKNAIA = "undefined";
			return false;
		}
		PLDNADKNAIA = JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL);
		return true;
	}

	public static HBNAENDIDKG NMLFEMACNPN(long EFGNEKBGPIA)
	{
		return LKPKEOCIFAI.BFDPMJGGGML.GetDataById(EFGNEKBGPIA);
	}

	public static string DGJGEBMFMHM(int NLJDJMCBOCC)
	{
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.LGEEMLIMADG;
		if (NLJDJMCBOCC > 0 && NLJDJMCBOCC <= repeatedField.Length)
		{
			return repeatedField[NLJDJMCBOCC - 1];
		}
		LoggerHelper.Error("figure 超过索引范围figure_type_name:" + NLJDJMCBOCC);
		return string.Empty;
	}

	public static List<AFCKECHJEKA> ABBDJGLAEJA(uint FKCONNJNMAI)
	{
		List<AFCKECHJEKA> list = new List<AFCKECHJEKA>();
		foreach (uint item in LKPKEOCIFAI.MFAEGLHOIMK.GetDataById(FKCONNJNMAI).BJHIGAPDGBP)
		{
			AFCKECHJEKA dataById = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(item);
			list.Add(dataById);
		}
		return list;
	}

	public static string OHCJMPDJEOL(int KGGNEFGAJGJ, uint FFKOCPJABGH, uint NJEEJDIOPKA, uint DFJFDCAAIDB, uint IHPOKEPBKPG = 0u)
	{
		string result = $"文本ID{KGGNEFGAJGJ},活动ID{FFKOCPJABGH},归属类型{NJEEJDIOPKA},typeIDKey{DFJFDCAAIDB}|||typeIDValue{IHPOKEPBKPG}配置并未找到，检查表格";
		FPCBPEPCOAD dataById = LKPKEOCIFAI.CDCNHPNHLJM.GetDataById(KGGNEFGAJGJ);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				string text = DDHKPADPAKE(item, FFKOCPJABGH, NJEEJDIOPKA, DFJFDCAAIDB, IHPOKEPBKPG);
				if (text.Length > 0)
				{
					result = text;
					break;
				}
			}
		}
		return result;
	}

	public static List<CNIHEGJDDHA> DDIKJJEAFPH(uint FKCONNJNMAI, bool EPDPIGGHLGA = true, bool LBOHAHPMCJI = false)
	{
		List<CNIHEGJDDHA> list = new List<CNIHEGJDDHA>();
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(FKCONNJNMAI, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		HFHNELNBBGO dataById2 = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById.EKHBJHLEMNL, ignoreEmpty: true);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return list;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			CNIHEGJDDHA dataById3 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item);
			if (EPDPIGGHLGA || !dataById3.HJHNKAMINNI)
			{
				list.Add(dataById3);
			}
		}
		if (LBOHAHPMCJI)
		{
			list.Sort((CNIHEGJDDHA a, CNIHEGJDDHA b) => a.GKMELDANOLP.x.CompareTo(b.GKMELDANOLP.x));
		}
		return list;
	}

	public static List<NGAJBFHJENP> GGIAHDKKBIE(int KOEJJNLNBKM)
	{
		List<NGAJBFHJENP> list = new List<NGAJBFHJENP>();
		if (KOEJJNLNBKM > 0)
		{
			OHNLHMJNNAO dataById = LKPKEOCIFAI.ADOBICCAPAE.GetDataById(KOEJJNLNBKM);
			if (dataById != null)
			{
				for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
				{
					if (!LCKCNCHCODK(dataById.BJHIGAPDGBP[i], AMIMOHLAOML.PPT_Pages))
					{
						continue;
					}
					NGAJBFHJENP dataById2 = LKPKEOCIFAI.KBEEGKICCFM.GetDataById(dataById.BJHIGAPDGBP[i]);
					if (dataById2.OIDEFMDNNDI == 1 && dataById2.IDFIBFNELBG != 0)
					{
						if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById2.IDFIBFNELBG))
						{
							list.Add(dataById2);
						}
					}
					else
					{
						list.Add(dataById2);
					}
				}
			}
		}
		return list;
	}

	public static List<DOJMNCEFIOO> DCOIBGMJNJP()
	{
		List<DOJMNCEFIOO> list = new List<DOJMNCEFIOO>();
		foreach (int item in LKPKEOCIFAI.NFHGNKKDPII.ACKMNIGOJKP)
		{
			DOJMNCEFIOO dataById = LKPKEOCIFAI.GFJAIFMDLKN.GetDataById(item);
			if (dataById != null)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	public static string POIJLFGLNJB(int LLHOLOLDGHL)
	{
		return LKPKEOCIFAI.NFHGNKKDPII.BGHMIHEDLMC[LLHOLOLDGHL - 1];
	}

	public static bool GKFEFILPIFB(string HDNMIECPCJN, out List<string> OKJFAENFLCA)
	{
		if (PDLLBGPLKOA == null)
		{
			OKJFAENFLCA = null;
			return false;
		}
		return PDLLBGPLKOA.TryGetValue(HDNMIECPCJN, out OKJFAENFLCA);
	}

	public static HHJMIOFNAOC JPIBJONFMDH(long AKLDKDNDKIP)
	{
		return LKPKEOCIFAI.EKAILJAPOFG.GetDataById(AKLDKDNDKIP);
	}

	public static DevelopProperty NJFDELLOGCM(string PDEEOEDOEGA)
	{
		DevelopProperty developProperty = PDEEOEDOEGA.FGGNFGFHFCG();
		if (FPPICBDIDKG == null || FPPICBDIDKG.Count == 0)
		{
			GOHJCHJAHHE();
		}
		if (FPPICBDIDKG != null && FFGJHANDLLH(developProperty))
		{
			return developProperty;
		}
		if (FPPICBDIDKG != null && FPPICBDIDKG.ContainsKey(developProperty))
		{
			return FPPICBDIDKG.get_Item(developProperty);
		}
		return DevelopProperty.None;
	}

	public static RepeatedField<uint> NOILIBKKKNN(RepeatedField<uint> JPFCMHEDDEJ)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		List<KIGIFPPMDJM> list = new List<KIGIFPPMDJM>();
		if (JPFCMHEDDEJ == null)
		{
			return repeatedField;
		}
		foreach (uint item2 in JPFCMHEDDEJ)
		{
			KIGIFPPMDJM item = BCAMEMFLENF(item2);
			list.Add(item);
		}
		list.Sort(OLEBHCLNFGB);
		foreach (KIGIFPPMDJM item3 in list)
		{
			repeatedField.Add(item3.IHCHOJFOAAJ);
		}
		return repeatedField;
	}

	public static uint PEPPIOCCJGI(uint JJDBINEHHEK)
	{
		uint num = 0u;
		for (int i = 1; i <= JJDBINEHHEK; i++)
		{
			num += LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(i).GOLBJICPKEE;
		}
		return num;
	}

	public static JAJHFFPJOEK EECFEHJGKIO(long KFLKPOOCGCK)
	{
		return LKPKEOCIFAI.KBHMPIFNBBO.GetDataById(KFLKPOOCGCK);
	}

	public static int IKELHHGOCCL()
	{
		return LKPKEOCIFAI.NFHGNKKDPII.OFNBMBJEICJ + (int)LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(Singleton<AccountNetCmdHandler>.Instance.GetLevel()).NBLKFGBEEOP;
	}

	public static int HAMKNFPLKAN()
	{
		return MMOCNEJGECP(101u);
	}

	public static Dictionary<int, NMMFOOOJLPO> LODGMLEPMMK()
	{
		List<NMMFOOOJLPO> list = new List<NMMFOOOJLPO>();
		Dictionary<int, NMMFOOOJLPO> dictionary = new Dictionary<int, NMMFOOOJLPO>();
		list = LKPKEOCIFAI.MBHBOCGBPBH.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			dictionary.Add((int)list.get_Item(i).BJHIGAPDGBP, list.get_Item(i));
		}
		return dictionary;
	}

	public static ELCJBMGILCA JBPLKBONFMA(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.JAONADGBNCC.GetDataById(IHCHOJFOAAJ);
	}

	private static void GOHJCHJAHHE()
	{
		FPPICBDIDKG = new Dictionary<DevelopProperty, DevelopProperty>();
		foreach (KeyValuePair<string, string> item in LKPKEOCIFAI.NFHGNKKDPII.NICNALNPMCG)
		{
			if (item.Value.FOAONKGEGFK(out var EFKLPICPEEE) && item.Key.FOAONKGEGFK(out var EFKLPICPEEE2))
			{
				FPPICBDIDKG.Add(EFKLPICPEEE, EFKLPICPEEE2);
			}
		}
		for (int i = 0; i < LKPKEOCIFAI.GFJAIFMDLKN.Count; i++)
		{
			if (LKPKEOCIFAI.GFJAIFMDLKN[i].PEHPKKFOKGN == 2 && LKPKEOCIFAI.GFJAIFMDLKN[i].MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE3) && !FPPICBDIDKG.ContainsKey(EFKLPICPEEE3) && !FPPICBDIDKG.ContainsValue(EFKLPICPEEE3))
			{
				FPPICBDIDKG.Add(EFKLPICPEEE3, EFKLPICPEEE3);
			}
		}
	}

	public static Color MFJGPCKNGOP(float PDIBIOFNJBG)
	{
		if (PDIBIOFNJBG > 1f || PDIBIOFNJBG < 0f)
		{
			LoggerHelper.Error("传入非法血量百分比!");
		}
		float num = (float)LKPKEOCIFAI.NFHGNKKDPII.PNDMODCEIPF * 0.01f;
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.PKJDGOEFOJK;
		if (repeatedField.Length != 2)
		{
			LoggerHelper.Error("GlobalConfig:gun_HP_color");
			return Color.white;
		}
		return BJELBPNBMGF.JPDCCPKBBJJ(repeatedField[(!(PDIBIOFNJBG > num)) ? 1 : 0]);
	}

	public static string BBNCNOBBFPB()
	{
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903506L);
		if (dataById == null)
		{
			return "undefined";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL);
	}

	public static string ECLCIHEANOP(int KAAFGNGLFGL)
	{
		return LKPKEOCIFAI.NFHGNKKDPII.LCIJBGPGDLL[KAAFGNGLFGL];
	}

	public static List<MOKNKCBOKAM> MBIKCDFHDDL()
	{
		if (IIJCNCJCIOE == null)
		{
			IIJCNCJCIOE = new List<MOKNKCBOKAM>();
			IIJCNCJCIOE.Add(new MOKNKCBOKAM(1u, 271168, MOKNKCBOKAM.IHFIGNMPEAH.Preheat, 1));
			IIJCNCJCIOE.Add(new MOKNKCBOKAM(2u, 271169, MOKNKCBOKAM.IHFIGNMPEAH.Preheat, 2));
			IIJCNCJCIOE.Add(new MOKNKCBOKAM(3u, 271168, MOKNKCBOKAM.IHFIGNMPEAH.Open | MOKNKCBOKAM.IHFIGNMPEAH.Close, 3));
			IIJCNCJCIOE.Add(new MOKNKCBOKAM(4u, 271128, MOKNKCBOKAM.IHFIGNMPEAH.Open, 5));
			IIJCNCJCIOE.Add(new MOKNKCBOKAM(5u, 271127, MOKNKCBOKAM.IHFIGNMPEAH.Open, 4));
			IIJCNCJCIOE.Add(new MOKNKCBOKAM(6u, 271126, MOKNKCBOKAM.IHFIGNMPEAH.Open | MOKNKCBOKAM.IHFIGNMPEAH.Close, 6));
		}
		return IIJCNCJCIOE;
	}

	public static Color NABMEGLJPOM(int JFDBEBMJNEE)
	{
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.HLENAJPIJEF;
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < repeatedField.Length)
		{
			float num = Mathf.Pow(2f, 0.3f);
			Color color = BJELBPNBMGF.JPDCCPKBBJJ(repeatedField[JFDBEBMJNEE]);
			return new Color(color.r * num, color.g * num, color.b * num, color.a);
		}
		return Color.white;
	}

	public unsafe static List<MJFKAMLINCE> LFKCGGJPEFO(uint KOEJJNLNBKM)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
			{
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				if (Unsafe.Read<object>((void*)26) != null)
				{
					if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0016: Stack underflow*/ = /*Error near IL_0016: Stack underflow*/;
					if (/*Error near IL_0018: Stack underflow*/ == /*Error near IL_0018: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					return (List<MJFKAMLINCE>)/*Error near IL_0023: Stack underflow*/;
				}
				/*Error near IL_0045: Unknown opcode: 0xC4*/;
			}
			/*Error near IL_004a: Unknown opcode: 0xEC*/;
		}
		if (/*Error near IL_0047: Stack underflow*/ <= /*Error near IL_0047: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_004c: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004c: Read out of bounds.*/;
	}

	public static int CMFFJKMCHAM()
	{
		return LKPKEOCIFAI.NFHGNKKDPII.ECHICDPKJGC;
	}

	public static Color LGPFJOOHFKF()
	{
		string text = LKPKEOCIFAI.NFHGNKKDPII.CMJLEAJJKDF;
		if (text != null)
		{
			return BJELBPNBMGF.JPDCCPKBBJJ(text);
		}
		return Color.white;
	}

	public static bool LCKCNCHCODK(uint IHCHOJFOAAJ, AMIMOHLAOML HMMLLPHOBMN)
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById((long)HMMLLPHOBMN, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Length == 0)
		{
			return true;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			CEIALKKAAJD dataById2 = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null && dataById2.BIOFALBEGEH == IHCHOJFOAAJ)
			{
				return num >= dataById2.ACFFDNHHDGH;
			}
		}
		return true;
	}

	public static OGOKBIACALD OIOFBCGBDGL(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.KOFLFMKIHNI.GetDataById(IHCHOJFOAAJ);
	}

	public static List<MFPBCEEADJK> MFBPKLAOAOC()
	{
		return LKPKEOCIFAI.FAANMFFIKHM.GetDataById(2L).GILKJABBCCK?.Select((Func<uint, MFPBCEEADJK>)((uint data) =>
		{
			//IL_0002: Expected F8, but got I4
			((double[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 4.0;
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 842965079;
			/*Error near IL_000c: Invalid branch target*/;
		})).Where((MFPBCEEADJK d) =>
		{
			if (d == null)
			{
				return false;
			}
			return d.IHCHOJFOAAJ != 50 || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(14502) == 1;
		}).ToList();
	}

	public static PPFOGGEBJNC LEODJLJAABK(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(IHCHOJFOAAJ);
	}

	public static OOEDOMCFFAM IOBCAFADCGJ(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IHCHOJFOAAJ);
	}

	public static void GCEDJELACFP()
	{
		LPHFNACMGDH.DOKFPOFDHCF(FFHMEDHDOCG.DDEILPGDLMM());
		LKPKEOCIFAI.CJBBBNEDPJE = LKPKEOCIFAI.KHLLALNFDBM[0];
	}

	public static string GAMHMHCHDPP(uint IHCHOJFOAAJ, int CEGHICPICDK)
	{
		if (IHCHOJFOAAJ == 0)
		{
			IHCHOJFOAAJ = 1u;
		}
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return string.Empty;
		}
		if (CEGHICPICDK == 0)
		{
			return dataById.EDGOODOJAGM;
		}
		return dataById.LLJOIFLDBMJ;
	}

	public static bool FFGJHANDLLH(DevelopProperty ADDHGEFIMJO)
	{
		if (FPPICBDIDKG == null || FPPICBDIDKG.Count == 0)
		{
			GOHJCHJAHHE();
		}
		if (FPPICBDIDKG != null)
		{
			return FPPICBDIDKG.ContainsValue(ADDHGEFIMJO);
		}
		return false;
	}

	public static List<NFDIPPMGKBL> JGMJGFMGHIE(int KOEJJNLNBKM)
	{
		List<NFDIPPMGKBL> result = new List<NFDIPPMGKBL>();
		if (KOEJJNLNBKM > 0)
		{
			HLCBAELCICB dataById = LKPKEOCIFAI.IPKJEBFCGHN.GetDataById(KOEJJNLNBKM);
			if (dataById != null)
			{
				result = dataById.BJHIGAPDGBP.Select((uint id) => LKPKEOCIFAI.LHFNCOPOHED.GetDataById(id)).ToList();
			}
		}
		return result;
	}

	public static OIJFLKHENML OMFPOKKFHHO(long IHCHOJFOAAJ, bool GCKPICGHAPN = false)
	{
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ, GCKPICGHAPN);
	}

	public static LNAPIEODEEL AHPLILOIMNG(int NEJIDECLNML)
	{
		return LKPKEOCIFAI.OMKFEMGCJLE.GetDataById(NEJIDECLNML, ignoreEmpty: true);
	}

	public static FFBFKPPJGHO KNAKPPBNCCC(uint CMJCEJMNODO)
	{
		return LKPKEOCIFAI.MLLACCOOFLN.GetDataById(CMJCEJMNODO);
	}

	public static string EDKGPLALFMI(ulong INBEPFFJIJG)
	{
		switch (GameRoot.Instance.LanguageType)
		{
		case DMKMMCGGAKC.CN:
			if (INBEPFFJIJG >= 100000000)
			{
				INBEPFFJIJG /= 100000000;
				return OEFJKLGKDEC(570144, INBEPFFJIJG);
			}
			if (INBEPFFJIJG >= 10000)
			{
				INBEPFFJIJG /= 10000;
				return OEFJKLGKDEC(570145, INBEPFFJIJG);
			}
			return INBEPFFJIJG.ToString();
		default:
			if (INBEPFFJIJG >= 10000000000L)
			{
				INBEPFFJIJG /= 1000000000;
				return OEFJKLGKDEC(570211, INBEPFFJIJG);
			}
			if (INBEPFFJIJG >= 10000000)
			{
				INBEPFFJIJG /= 1000000;
				return OEFJKLGKDEC(570212, INBEPFFJIJG);
			}
			if (INBEPFFJIJG >= 10000)
			{
				INBEPFFJIJG /= 1000;
				return OEFJKLGKDEC(570213, INBEPFFJIJG);
			}
			return INBEPFFJIJG.ToString();
		}
	}

	public static string PACHNIIIBDB(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			IHCHOJFOAAJ = 1u;
		}
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.HJANMMINPGN;
	}

	public static int COBHLJHHCCG()
	{
		return LKPKEOCIFAI.NFHGNKKDPII.BAOEPAKCDLP;
	}

	public static int JFPKFJBPMFL(uint IHCHOJFOAAJ)
	{
		return (int)(LKPKEOCIFAI.DPBOFLCFKGI.GetDataById(IHCHOJFOAAJ)?.LFDNCLDHJIK ?? 0);
	}

	public static int[] AOHKGJJBKGN()
	{
		if (KNNMCMLFDFB == null)
		{
			KNNMCMLFDFB = new int[6] { 1, 2, 3, 4, 5, 6 };
		}
		return KNNMCMLFDFB;
	}

	public static List<HNOIJIAPLAD> ILFOIOJCABM()
	{
		return (from x in LKPKEOCIFAI.KDDGNMEDEIO.GetList()
			orderby x.DDEBGGPJONC
			select x).ToList();
	}

	public static HOOKCBGHHLC FHDAGNCLMFK(int IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IHCHOJFOAAJ);
	}

	private static void IEKBBGOGGPM()
	{
		GPHCLBLLDJJ = new Dictionary<string, List<LIPMGECAFGP>>();
		foreach (LIPMGECAFGP item in LKPKEOCIFAI.JEGHAGAEJBG.GetList())
		{
			if (!GPHCLBLLDJJ.ContainsKey(item.EDHHFIMBJMN))
			{
				List<LIPMGECAFGP> value = new List<LIPMGECAFGP>();
				GPHCLBLLDJJ.Add(item.EDHHFIMBJMN, value);
			}
			GPHCLBLLDJJ.get_Item(item.EDHHFIMBJMN).Add(item);
		}
	}

	public static List<MPCAEBJJGFD> BJBPIAFOFIA()
	{
		return FKPHOLEIBBK(LKPKEOCIFAI.NFHGNKKDPII.MBOFHLGFAOJ);
	}

	public static string BEHKFDPNLND(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			IHCHOJFOAAJ = LKPKEOCIFAI.HJEOEEHIBHG.NLAOMNEIFFE;
		}
		ILEOMOLBNLL dataById = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.HJANMMINPGN;
	}

	public static string IJPKCGHDAFL(string BAALFJFKOCA, string FCMKJABEDAA)
	{
		return "<color=#" + BAALFJFKOCA + ">" + FCMKJABEDAA + "</color>";
	}

	public static List<MFPBCEEADJK> GAMLNBGKLPL()
	{
		return ((IEnumerable<uint>)LKPKEOCIFAI.FAANMFFIKHM.GetDataById(4L).GILKJABBCCK).Select((Func<uint, MFPBCEEADJK>)((uint data) =>
		{
			//IL_0002: Expected F8, but got I4
			((double[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 4.0;
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 842965079;
			/*Error near IL_000c: Invalid branch target*/;
		})).ToList();
	}

	public static List<CNIHEGJDDHA> IKFINAFLAEE(uint FKCONNJNMAI)
	{
		List<CNIHEGJDDHA> list = new List<CNIHEGJDDHA>();
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(FKCONNJNMAI);
		foreach (uint item in LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById.EKHBJHLEMNL).BJHIGAPDGBP)
		{
			CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item);
			if (dataById2.PAPJDGEPNMB == 1 || dataById2.PAPJDGEPNMB == 4)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public static string DBMCOLALFDA(float PDIBIOFNJBG)
	{
		if (PDIBIOFNJBG < 0f)
		{
			LoggerHelper.Error("传入非法疲劳度百分比!");
		}
		PDIBIOFNJBG = 100f * PDIBIOFNJBG;
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.LENJHLMFCPE;
		RepeatedField<string> repeatedField2 = LKPKEOCIFAI.NFHGNKKDPII.EHEFBGNHIEH;
		if (repeatedField2.Length != repeatedField.Length)
		{
			LoggerHelper.Error("GlobalConfig:gun_fatigue_change.Length!=gun_fatigue_icon.Length");
			return string.Empty;
		}
		for (int i = 0; i < repeatedField2.Length; i++)
		{
			if (i == 0)
			{
				if (PDIBIOFNJBG > -0.1f && PDIBIOFNJBG <= float.Parse(repeatedField[0]))
				{
					return repeatedField2[0];
				}
				continue;
			}
			if (i < repeatedField.Length - 1 && PDIBIOFNJBG > float.Parse(repeatedField[i - 1]) && PDIBIOFNJBG <= float.Parse(repeatedField[i]))
			{
				return repeatedField2[i];
			}
			if (i == repeatedField.Length - 1)
			{
				return repeatedField2[i];
			}
		}
		return string.Empty;
	}

	public static DOJMNCEFIOO JPIJOIMLAHE(string JGMDFMCLNFD, int PAPJDGEPNMB = 0)
	{
		if (string.IsNullOrEmpty(JGMDFMCLNFD))
		{
			return null;
		}
		string text = JGMDFMCLNFD.FGGNFGFHFCG().OCIGKCMKFJN();
		if (string.IsNullOrEmpty(text))
		{
			text = JGMDFMCLNFD;
		}
		for (int i = 0; i < LKPKEOCIFAI.GFJAIFMDLKN.Count; i++)
		{
			if (text == LKPKEOCIFAI.GFJAIFMDLKN[i].MGAHHAMNLIM)
			{
				if (PAPJDGEPNMB == 0)
				{
					return LKPKEOCIFAI.GFJAIFMDLKN[i];
				}
				if (PAPJDGEPNMB == LKPKEOCIFAI.GFJAIFMDLKN[i].PAPJDGEPNMB)
				{
					return LKPKEOCIFAI.GFJAIFMDLKN[i];
				}
			}
		}
		return null;
	}

	public static PBBJJBLMJEA MKJIFAPPOEC(int DFPCKPOIFBK)
	{
		new PBBJJBLMJEA();
		return LKPKEOCIFAI.BCCOCJHLDCL.GetDataById(DFPCKPOIFBK);
	}

	public static GKKGPDNIMGM HGOHFDNKCJF(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.DLAABDDFDDB.GetDataById(IHCHOJFOAAJ);
	}

	public static uint JHBGDONHHHG(int MGGLMBMIOLE)
	{
		if (MGGLMBMIOLE > LKPKEOCIFAI.NIPHNODMKOI.Count)
		{
			return 0u;
		}
		return LKPKEOCIFAI.NIPHNODMKOI.GetDataById(MGGLMBMIOLE)?.CMKDHMDGECO ?? 0;
	}

	public static void GCEDJELACFP(string BLGLBIDGNHI)
	{
		LPHFNACMGDH.DOKFPOFDHCF(BLGLBIDGNHI);
		LKPKEOCIFAI.CJBBBNEDPJE = LKPKEOCIFAI.KHLLALNFDBM[0];
	}

	public static string CEKDGPMKOLP(int IPHIGCPAMGO, string JEDEDILFJAK)
	{
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(IPHIGCPAMGO);
		if (dataById == null)
		{
			Debug.LogErrorFormat("can not find hint data by id = {0}", IPHIGCPAMGO);
			return "undefined";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL).Replace("{0}", JEDEDILFJAK);
	}

	public static int MKLHIFDIEGK(LGKMAACCKOO CDIPFANGEPI)
	{
		return (int)CDIPFANGEPI;
	}

	public static int CEMLOEDPMBN(string LOFOELMBDBM)
	{
		int num = 0;
		foreach (HNDJLMLNGGM item in LKPKEOCIFAI.PNHOAAHJBCH.GetList())
		{
			if (new DirectoryInfo(item.NKLOIHCAJOG).Name.Equals(LOFOELMBDBM))
			{
				num = item.FDKMFJFIDEI;
			}
		}
		if (num == 0)
		{
			LoggerHelper.Error("StageSceneMatch表中未找到" + LOFOELMBDBM + "的对应ID");
		}
		return num;
	}

	public static LIPMGECAFGP LEDNLJBAAIO(string MGAHHAMNLIM, int BDICPGCEOAG = 0)
	{
		if (GPHCLBLLDJJ == null)
		{
			IEKBBGOGGPM();
		}
		List<LIPMGECAFGP> value = null;
		if (GPHCLBLLDJJ.TryGetValue(MGAHHAMNLIM, out value))
		{
			foreach (LIPMGECAFGP item in value)
			{
				if (BDICPGCEOAG >= item.LKIIHEEPJCJ[0] && BDICPGCEOAG < item.LKIIHEEPJCJ[1])
				{
					return item;
				}
			}
		}
		return null;
	}

	public static int HDMLANBLDBK()
	{
		/*Error: Read out of bounds.*/;
	}

	public static string GAMHMHCHDPP(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			IHCHOJFOAAJ = 1u;
		}
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.KMBJOJKBPFM;
	}

	public static MPCAEBJJGFD NJMNJBNAHGC(MapField<uint, uint> DKJCEEAMMEC)
	{
		MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = DKJCEEAMMEC.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<uint, uint> current = enumerator.Current;
				mPCAEBJJGFD.IMJMMNPMIEH = (int)current.Key;
				mPCAEBJJGFD.INBEPFFJIJG = (int)current.Value;
			}
		}
		return mPCAEBJJGFD;
	}

	public static MPCAEBJJGFD LKNNCLKCGAG(MapField<uint, uint> KHNCFBJADBL)
	{
		return new MPCAEBJJGFD
		{
			INBEPFFJIJG = (int)KHNCFBJADBL.Values.First(),
			IMJMMNPMIEH = (int)KHNCFBJADBL.Keys.First()
		};
	}

	public static string MLEHGIHHCMN(PIMBOIHDNAI HLIPHBIPNJE)
	{
		if (HLIPHBIPNJE == PIMBOIHDNAI.None)
		{
			return "";
		}
		MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById((uint)HLIPHBIPNJE);
		if (dataById == null)
		{
			return "";
		}
		List<uint> list = dataById.FJPEDDJOIPP.ToList();
		if (list != null)
		{
			List<uint> list2 = list;
			int count = list.Count;
			if (dataById.KAABCJHOAGA == 1)
			{
				for (int i = 0; i < count; i++)
				{
					uint num = list2.get_Item(i);
					IOCMAIHBBPM dataById2 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(num, ignoreEmpty: true);
					if (dataById2 != null)
					{
						uint fGBALLEPPIP = (uint)((uint)((int)HLIPHBIPNJE * 10) + i);
						if (Singleton<MEHBJMAHEFM>.Instance.IBHMCIPOBGC(DHBLIJOFKJI.CounterSystemUnlockDetail, fGBALLEPPIP) < dataById2.HBKAGACFDJP)
						{
							return dataById2.BFMLOLHOLPC.EFBNCCHMFCE;
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					uint num2 = list2.get_Item(j);
					if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(num2))
					{
						LMJGDLHMDPO dataById3 = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num2, ignoreEmpty: true);
						if (dataById3 != null)
						{
							return dataById3.BFMLOLHOLPC.EFBNCCHMFCE;
						}
					}
				}
			}
		}
		return "";
	}

	public static uint LGIDPHPFDFI()
	{
		return LKPKEOCIFAI.HJEOEEHIBHG.PNNHILLLLCK;
	}

	public static List<CNELBGNBNPF> JAJHKDPGGGK(uint DLLNHEHNJLO)
	{
		return (from id in LKPKEOCIFAI.KJJANCDELBN.GetDataById(DLLNHEHNJLO).BJHIGAPDGBP
			select LKPKEOCIFAI.HNPEAAGFNKJ.GetDataById(id) into d
			orderby d.HMHPLNEPPHP
			select d).ToList();
	}

	public static string OEFJKLGKDEC(int KFHKDLHKMLC, params object[] FJOHFBDLKDH)
	{
		if (!IIJOLHNKJPO(KFHKDLHKMLC, out var PLDNADKNAIA))
		{
			return PLDNADKNAIA;
		}
		if (FJOHFBDLKDH == null)
		{
			return PLDNADKNAIA;
		}
		return PLDNADKNAIA.LDCKJACLBFO(FJOHFBDLKDH);
	}

	public static HNOIJIAPLAD AFEFBLCNOHI(long IHCHOJFOAAJ, bool GCKPICGHAPN = false)
	{
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(IHCHOJFOAAJ, GCKPICGHAPN);
	}

	public static PCODPEIDJAH JCJLGIDCOMG(long IHCHOJFOAAJ, bool GCKPICGHAPN = false)
	{
		return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ, GCKPICGHAPN);
	}

	public static List<AAINJJBBNDM> ILEKNGDBEPF()
	{
		return new List<AAINJJBBNDM>();
	}

	public static List<CDLPODLFJMG> LHJJACOADAD()
	{
		return LKPKEOCIFAI.BGNBEBPNFMK.FindAll((CDLPODLFJMG data) => data.IHCHOJFOAAJ != 0);
	}

	public static string PACHNIIIBDB(uint IHCHOJFOAAJ, int CEGHICPICDK)
	{
		if (IHCHOJFOAAJ == 0)
		{
			IHCHOJFOAAJ = 1u;
		}
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return string.Empty;
		}
		if (CEGHICPICDK == 0)
		{
			return dataById.GPCAEFFCAME;
		}
		return dataById.MFMFGAJBGHI;
	}

	public static string HKJJKJPLCPG(PCODPEIDJAH.BLPNHEGMNEP PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			PCODPEIDJAH.BLPNHEGMNEP.eAR => "AR", 
			PCODPEIDJAH.BLPNHEGMNEP.eHG => "HG", 
			PCODPEIDJAH.BLPNHEGMNEP.eMG => "MG", 
			PCODPEIDJAH.BLPNHEGMNEP.eRF => "RF", 
			PCODPEIDJAH.BLPNHEGMNEP.eSG => "SG", 
			PCODPEIDJAH.BLPNHEGMNEP.eSMG => "SMG", 
			_ => "UNDEFINED", 
		};
	}

	public static string GOBNOELEJPL(uint NJJEMCMAGFN)
	{
		return LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(NJJEMCMAGFN).GIJKEOCDPIN;
	}

	public static bool GKLOAOJNCFH(string PDEEOEDOEGA)
	{
		return LKPKEOCIFAI.NFHGNKKDPII.NICNALNPMCG.ContainsKey(PDEEOEDOEGA);
	}

	public static Color KDDAPGCONGI(int LLHOLOLDGHL, float NCAKKBGLALN = 1f)
	{
		Color result = BJELBPNBMGF.JPDCCPKBBJJ("3191ab");
		switch (LLHOLOLDGHL)
		{
		case 2:
			result = BJELBPNBMGF.JPDCCPKBBJJ("7967ba");
			break;
		case 3:
			result = BJELBPNBMGF.JPDCCPKBBJJ("df9e00");
			break;
		}
		result.a = NCAKKBGLALN;
		return result;
	}

	public static Color PNEJDDLEGMC(float PDIBIOFNJBG)
	{
		if (PDIBIOFNJBG < 0f)
		{
			LoggerHelper.Error("传入非法血量百分比!");
		}
		PDIBIOFNJBG = 100f * PDIBIOFNJBG;
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.LENJHLMFCPE;
		RepeatedField<string> repeatedField2 = LKPKEOCIFAI.NFHGNKKDPII.PLPGGOBGFBC;
		if (repeatedField2.Length != repeatedField.Length)
		{
			LoggerHelper.Error("GlobalConfig:gun_fatigue_change.Length!=gun_fatigue_color.Length");
			return Color.white;
		}
		for (int i = 0; i < repeatedField2.Length; i++)
		{
			if (i == 0)
			{
				if (PDIBIOFNJBG > -0.1f && PDIBIOFNJBG <= float.Parse(repeatedField[0]))
				{
					return BJELBPNBMGF.JPDCCPKBBJJ(repeatedField2[0]);
				}
				continue;
			}
			if (i < repeatedField.Length - 1 && PDIBIOFNJBG > float.Parse(repeatedField[i - 1]) && PDIBIOFNJBG <= float.Parse(repeatedField[i]))
			{
				return BJELBPNBMGF.JPDCCPKBBJJ(repeatedField2[i]);
			}
			if (i == repeatedField.Length - 1)
			{
				return BJELBPNBMGF.JPDCCPKBBJJ(repeatedField2[i]);
			}
		}
		return Color.white;
	}

	public static DDHFNMNJJGP DMGLMKFNMCJ(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.IBILICICALL.GetDataById(IHCHOJFOAAJ);
	}

	public static ELCJBMGILCA NNMFPIDBIOA(long MHNEDBJJAJC, HHJMIOFNAOC GGOAFPJADHM)
	{
		foreach (uint item in GGOAFPJADHM.DKHBAMEPIEI)
		{
			ELCJBMGILCA eLCJBMGILCA = JBPLKBONFMA(item);
			if (eLCJBMGILCA.GEEGCDFMLFE == MHNEDBJJAJC)
			{
				return eLCJBMGILCA;
			}
		}
		return null;
	}

	public static ONKIIIMJEGC DMJKMMFOEBE(int IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.CKBCJJPJGON.GetDataById(IHCHOJFOAAJ);
	}

	private static int OLEBHCLNFGB(KIGIFPPMDJM ACCGGGPIHAM, KIGIFPPMDJM FMDHHEJLPML)
	{
		bool flag = Singleton<NDAFDLEBNCO>.Instance.GFHFEAGIPOA(ACCGGGPIHAM.IHCHOJFOAAJ);
		bool flag2 = Singleton<NDAFDLEBNCO>.Instance.GFHFEAGIPOA(FMDHHEJLPML.IHCHOJFOAAJ);
		if (!flag && flag2)
		{
			return -1;
		}
		if (flag && !flag2)
		{
			return 1;
		}
		if (ACCGGGPIHAM.LLHOLOLDGHL > FMDHHEJLPML.LLHOLOLDGHL)
		{
			return -1;
		}
		if (ACCGGGPIHAM.LLHOLOLDGHL < FMDHHEJLPML.LLHOLOLDGHL)
		{
			return 1;
		}
		if (ACCGGGPIHAM.DNODFMAFGGN > FMDHHEJLPML.DNODFMAFGGN)
		{
			return -1;
		}
		return 1;
	}

	public static CLHFHGJABNF PJCFELKGNKN(uint IHCHOJFOAAJ)
	{
		PCODPEIDJAH pCODPEIDJAH = JCJLGIDCOMG(IHCHOJFOAAJ);
		if (pCODPEIDJAH == null)
		{
			return null;
		}
		return LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(pCODPEIDJAH.HFEHAIICHFN);
	}

	public static string DDHKPADPAKE(uint PBMHFLOLDOE, uint FFKOCPJABGH, uint NJEEJDIOPKA, uint DFJFDCAAIDB, uint IHPOKEPBKPG = 0u)
	{
		string result = string.Empty;
		KDAIJJDKMGP dataById = LKPKEOCIFAI.LHMAGNHJMCJ.GetDataById(PBMHFLOLDOE);
		if (dataById != null && dataById.FEDOOBAEPIJ.Count > 0 && dataById.FCOKPLKDGLF == FFKOCPJABGH && dataById.MLMEHAOFLAP == NJEEJDIOPKA && dataById.FEDOOBAEPIJ[0] == DFJFDCAAIDB)
		{
			RepeatedField<uint> repeatedField = dataById.FEDOOBAEPIJ;
			int count = repeatedField.Count;
			if (dataById.MLMEHAOFLAP == 2 && count >= 2)
			{
				if (IHPOKEPBKPG == repeatedField[1])
				{
					result = dataById.EFAOABPGIJN.EFBNCCHMFCE;
				}
			}
			else
			{
				result = dataById.EFAOABPGIJN.EFBNCCHMFCE;
			}
		}
		return result;
	}

	public static KHLHEMECDPM GOKPJIPOHFK(uint COPPHGMFDAO)
	{
		return LKPKEOCIFAI.GFPDNAOJING.GetDataById(COPPHGMFDAO);
	}

	public static IKKCCJCFCFN ENONBGBEMIM(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.EKFJKHHFABH.GetDataById(IHCHOJFOAAJ);
	}

	public static List<MPCAEBJJGFD> EDGPCLKDPIE(uint OJNOLOMDKEH, uint AMHDFBIEKLH)
	{
		HKIMCFPNLGM CS_0024_003C_003E8__locals4 = new HKIMCFPNLGM();
		CS_0024_003C_003E8__locals4.oldlevel = OJNOLOMDKEH;
		CS_0024_003C_003E8__locals4.curlevel = AMHDFBIEKLH;
		List<OMFMIFFICBG> list = LKPKEOCIFAI.PCCIAPPBHLG.FindAll((OMFMIFFICBG data) => data.IHCHOJFOAAJ > CS_0024_003C_003E8__locals4.oldlevel && data.IHCHOJFOAAJ <= CS_0024_003C_003E8__locals4.curlevel);
		List<MPCAEBJJGFD> list2 = new List<MPCAEBJJGFD>();
		for (int num = 0; num < list.Count; num++)
		{
			OMFMIFFICBG oMFMIFFICBG = list.get_Item(num);
			foreach (uint key in oMFMIFFICBG.AKBNDKPFJAK.Keys)
			{
				MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.IMJMMNPMIEH = (int)key;
				mPCAEBJJGFD.INBEPFFJIJG = (int)oMFMIFFICBG.AKBNDKPFJAK[key];
				list2.Add(mPCAEBJJGFD);
			}
		}
		return list2;
	}

	public static AAINJJBBNDM IFCIMEJJAJK(int DPDELLKILGP)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(DPDELLKILGP);
		if (dataById == null)
		{
			LoggerHelper.Error("检查配置表 不存在ChapterData  ID：" + DPDELLKILGP);
		}
		return dataById;
	}

	[Obsolete]
	public static List<AAINJJBBNDM> HDKMJEACGKO()
	{
		List<AAINJJBBNDM> list = PNJEHNMBAKO();
		List<AAINJJBBNDM> list2 = new List<AAINJJBBNDM>();
		foreach (AAINJJBBNDM item in list)
		{
			if (LKPKEOCIFAI.FAANMFFIKHM.GetDataById(1L).GILKJABBCCK.Contains(item.IHCHOJFOAAJ))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public static Color AIPKAHDHFMP(Color BPHHALPPCME, int LLHOLOLDGHL)
	{
		Color color = BNKHNBLJLLJ(LLHOLOLDGHL);
		return new Color(color.r, color.g, color.b, BPHHALPPCME.a);
	}

	public static string GKBGOKLDAPC(uint AALAACBPIGA, int JJDBINEHHEK)
	{
		LKPNLJGDFAE dataById = LKPKEOCIFAI.DHEFIGIJJIA.GetDataById(AALAACBPIGA + JJDBINEHHEK);
		if (dataById == null)
		{
			LoggerHelper.Error("未找到SkillGroupData[skill_group_id:" + AALAACBPIGA + "]");
			return string.Empty;
		}
		uint num = dataById.AFOODPIFHKD[0];
		HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
		if (dataById2 == null)
		{
			LoggerHelper.Error("未找到BattleSkillData[Level:" + JJDBINEHHEK + ",skill_group_id:" + AALAACBPIGA + "]");
			return string.Empty;
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dataById2.JNKJGPLPKNN);
	}

	public static List<LEJOEJPJMAG> KPIJFKNLEFA(uint ABJMLBBDLJF)
	{
		List<LEJOEJPJMAG> list = new List<LEJOEJPJMAG>();
		for (int i = 0; i < LKPKEOCIFAI.IHKEIKILILA.Count; i++)
		{
			LEJOEJPJMAG lEJOEJPJMAG = LKPKEOCIFAI.IHKEIKILILA[i];
			if (lEJOEJPJMAG.KOPEKKOAHAD == ABJMLBBDLJF)
			{
				list.Add(lEJOEJPJMAG);
			}
		}
		return list;
	}

	public static List<CNIHEGJDDHA> PAIBOIGOGEJ(int FKCONNJNMAI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(FKCONNJNMAI);
		return (from i in LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById.EKHBJHLEMNL).BJHIGAPDGBP
			where Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(i)
			select LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(i)).ToList();
	}

	public static Color BNKHNBLJLLJ(int LLHOLOLDGHL, float NCAKKBGLALN = 1f)
	{
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.IKCKCEMHCDB;
		if (LLHOLOLDGHL > 0 && LLHOLOLDGHL <= repeatedField.Length)
		{
			Color color = BJELBPNBMGF.JPDCCPKBBJJ(repeatedField[LLHOLOLDGHL - 1]);
			return new Color(color.r, color.g, color.b, NCAKKBGLALN);
		}
		LoggerHelper.Error("Gun_Quality_Color2 超过了星级范围：" + LLHOLOLDGHL);
		return new Color(1f, 1f, 1f, NCAKKBGLALN);
	}

	public static Color IAIEOHLNIOJ(int LLHOLOLDGHL)
	{
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.CDJLJBBKHIE;
		if (LLHOLOLDGHL > 0 && LLHOLOLDGHL <= repeatedField.Length)
		{
			return BJELBPNBMGF.JPDCCPKBBJJ(repeatedField[LLHOLOLDGHL - 1]);
		}
		LoggerHelper.Error("gun_quality_color1 超过了星级范围：" + LLHOLOLDGHL);
		return Color.white;
	}

	public static uint EKAOHEEGACI()
	{
		return LKPKEOCIFAI.HJEOEEHIBHG.NDONOKHLHFI;
	}

	public static List<AAINJJBBNDM> PNJEHNMBAKO()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(1L).GILKJABBCCK;
		List<AAINJJBBNDM> list = new List<AAINJJBBNDM>();
		foreach (uint item in repeatedField)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item, ignoreEmpty: true);
			if (dataById != null)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	public static string PPBEJNMIIDP()
	{
		return LKPKEOCIFAI.NFHGNKKDPII.IFLNKJFPLGA;
	}

	public static Dictionary<int, LGBEIKFFNKC> NIKDPPJINPB()
	{
		Dictionary<int, LGBEIKFFNKC> dictionary = new Dictionary<int, LGBEIKFFNKC>();
		List<LGBEIKFFNKC> list = LKPKEOCIFAI.MMAOPCOBAPB.GetList();
		for (int i = 0; i <= list.Count - 1; i++)
		{
			dictionary.Add(i, list.get_Item(i));
		}
		return dictionary;
	}

	public static string OEFJKLGKDEC(int IPHIGCPAMGO)
	{
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(IPHIGCPAMGO);
		if (dataById == null)
		{
			Debug.LogErrorFormat("can not find hint data by id = {0}", IPHIGCPAMGO);
			return "undefined";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL);
	}

	public static string LNCBOBIOIBP(int PAPJDGEPNMB)
	{
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.LCIJBGPGDLL;
		if (PAPJDGEPNMB < repeatedField.Length)
		{
			return repeatedField[PAPJDGEPNMB];
		}
		return string.Empty;
	}

	public static AAINJJBBNDM BMDMPIDFNIO(int DPDELLKILGP)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(DPDELLKILGP);
		if (dataById != null && dataById.PJJHLCENELN != 0)
		{
			return LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.PJJHLCENELN);
		}
		return null;
	}

	public static string PPAMHHLELJI(long IHCHOJFOAAJ)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.JNKJGPLPKNN;
	}

	public static OIJFLKHENML PELKDABGKEF(uint CJJKMPMJOGB)
	{
		LPNKGHPGHAD CS_0024_003C_003E8__locals2 = new LPNKGHPGHAD();
		CS_0024_003C_003E8__locals2.partId = CJJKMPMJOGB;
		return LKPKEOCIFAI.DPHDHBBCJBE.Find((OIJFLKHENML o) => o.FJOHFBDLKDH.Count > 0 && o.FJOHFBDLKDH[0] == CS_0024_003C_003E8__locals2.partId);
	}

	public static List<AMHABFANAKA> JCHDCDNMEND()
	{
		return LKPKEOCIFAI.OLDIKGIMAAI.GetList();
	}

	public static MLKDHFOFLBM PKIEEGAPBNI(PIMBOIHDNAI HLIPHBIPNJE)
	{
		if (HLIPHBIPNJE == PIMBOIHDNAI.None)
		{
			return null;
		}
		return LKPKEOCIFAI.KLJENOKHPAH.GetDataById((uint)HLIPHBIPNJE);
	}

	public static MODJOHAABAE FHAJDAMIMMG(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(IHCHOJFOAAJ);
	}

	public static NFJCABGNJFB NDOBIKLDOGM(long IHCHOJFOAAJ)
	{
		if (LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true) != null)
		{
			return LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		}
		if (LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true) != null)
		{
			return LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		}
		if (LKPKEOCIFAI.HGJKMAIPONL.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true) != null)
		{
			return LKPKEOCIFAI.HGJKMAIPONL.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		}
		return null;
	}

	private static int LBJDLKHACOD(FMFINNOHMEA CNAGAKJDLJI, FMFINNOHMEA BHLKHKIFDAG)
	{
		if (CNAGAKJDLJI.CKGCAOMHEGM > BHLKHKIFDAG.CKGCAOMHEGM)
		{
			return 1;
		}
		if (CNAGAKJDLJI.CKGCAOMHEGM < BHLKHKIFDAG.CKGCAOMHEGM)
		{
			return -1;
		}
		return 0;
	}

	public static PBFHMIAFLMF NIDOADCNDKH(int IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.KFHLCPMNANK.GetDataById(IHCHOJFOAAJ);
	}

	public static CNIHEGJDDHA EMLOPPOHFDH(uint FKCONNJNMAI)
	{
		List<CNIHEGJDDHA> list = DDIKJJEAFPH(FKCONNJNMAI);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	public static KIGIFPPMDJM BCAMEMFLENF(long IHCHOJFOAAJ, bool FHJLLIHHFIA = false)
	{
		return LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(IHCHOJFOAAJ, FHJLLIHHFIA);
	}

	public static uint EIKGADHLCDF(long MHNEDBJJAJC, HHJMIOFNAOC GGOAFPJADHM)
	{
		foreach (uint item in GGOAFPJADHM.DKHBAMEPIEI)
		{
			ELCJBMGILCA eLCJBMGILCA = JBPLKBONFMA(item);
			if (eLCJBMGILCA.GEEGCDFMLFE == MHNEDBJJAJC)
			{
				return eLCJBMGILCA.PLPJIDFANEB;
			}
		}
		return 0u;
	}

	public static List<MPCAEBJJGFD> FKPHOLEIBBK(string JBLKLPGMHHM)
	{
		string cPFMCLAGOKB = JBLKLPGMHHM;
		if (JBLKLPGMHHM.EndsWith(";"))
		{
			cPFMCLAGOKB = JBLKLPGMHHM.Substring(0, JBLKLPGMHHM.Length - 1);
		}
		List<string> list = KBEBLHEANKM.IJKDHGLCMOM(cPFMCLAGOKB);
		List<MPCAEBJJGFD> list2 = new List<MPCAEBJJGFD>();
		for (int i = 0; i < list.Count; i++)
		{
			int[] array = CICBDNJLIBA.KPHHGDBFBEB(list.get_Item(i), ':');
			if (array.Length == 2)
			{
				MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.INBEPFFJIJG = array[1];
				mPCAEBJJGFD.IMJMMNPMIEH = array[0];
				list2.Add(mPCAEBJJGFD);
			}
			else
			{
				LoggerHelper.Error("奖励配置错误 " + JBLKLPGMHHM);
			}
		}
		return list2;
	}

	public static bool NDOHMJFCIEA(uint KOKKEMABOMA)
	{
		if (!LCKCNCHCODK(KOKKEMABOMA, AMIMOHLAOML.ItemCompose))
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA).NALNEPHBGGI)
		{
			if (LCKCNCHCODK(item.Key, AMIMOHLAOML.ItemCompose))
			{
				return true;
			}
		}
		return false;
	}

	public static HOOKCBGHHLC PLBHLKBCGFK(uint AALAACBPIGA, int JJDBINEHHEK)
	{
		uint num = LKPKEOCIFAI.DHEFIGIJJIA.GetDataById(AALAACBPIGA + JJDBINEHHEK).AFOODPIFHKD[0];
		return LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
	}

	public static List<NGMJHIMHDBK> CHPPJINHKDA(int KOEJJNLNBKM)
	{
		List<NGMJHIMHDBK> list = new List<NGMJHIMHDBK>();
		if (KOEJJNLNBKM <= 0)
		{
			return list;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById(KOEJJNLNBKM).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			NGMJHIMHDBK dataById = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(repeatedField[i]);
			list.Add(dataById);
		}
		return list;
	}

	public static List<DOJMNCEFIOO> PJINIDGHPHA()
	{
		List<DOJMNCEFIOO> list = new List<DOJMNCEFIOO>();
		foreach (DOJMNCEFIOO item in LKPKEOCIFAI.GFJAIFMDLKN.GetList())
		{
			if (item.CJNEODFGAGP != 0)
			{
				list.Add(item);
			}
		}
		return list.OrderBy((DOJMNCEFIOO x) => x.CJNEODFGAGP).ToList();
	}

	public static APGPNMKLKHB PHJGHEGGGIH(long IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.EHNKCMGGJDG.GetDataById(IHCHOJFOAAJ);
	}

	public unsafe static List<MJFKAMLINCE> JIPHFKJPDDG(uint KOEJJNLNBKM)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
			{
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				if (Unsafe.Read<object>((void*)26) != null)
				{
					if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0016: Stack underflow*/ = /*Error near IL_0016: Stack underflow*/;
					if (/*Error near IL_0018: Stack underflow*/ == /*Error near IL_0018: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					return (List<MJFKAMLINCE>)/*Error near IL_0023: Stack underflow*/;
				}
				/*Error near IL_0045: Unknown opcode: 0xC4*/;
			}
			/*Error near IL_004a: Unknown opcode: 0xEC*/;
		}
		if (/*Error near IL_0047: Stack underflow*/ <= /*Error near IL_0047: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_004c: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004c: Read out of bounds.*/;
	}

	public static int MMOCNEJGECP(uint IHCHOJFOAAJ)
	{
		return (int)PLNOKHGIEKN.DHHGAJOIBII(IHCHOJFOAAJ);
	}

	public static void JPDHPBOICCI(string BLGLBIDGNHI)
	{
		try
		{
			LKPKEOCIFAI.GCOIBHGFMOC();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("InitTableExtendPath error = " + ex.ToString());
		}
		LPHFNACMGDH.OOJIKNBAODI(BLGLBIDGNHI);
	}

	public static Color LDKHHABDDDF()
	{
		string text = LKPKEOCIFAI.NFHGNKKDPII.DILMOPMAMBE;
		if (text != null)
		{
			return BJELBPNBMGF.JPDCCPKBBJJ(text);
		}
		return Color.white;
	}

	public static void OGBDKFPOIJN()
	{
		PDLLBGPLKOA?.Clear();
		OGMBJHNEOOK?.Clear();
		LIBHFKENOAD?.Clear();
		GOAJMAPPBIK?.Clear();
		PDLLBGPLKOA = new Dictionary<string, List<string>>((int)LKPKEOCIFAI.HOMCOAOACPP.Count);
		OGMBJHNEOOK = new Dictionary<string, uint>((int)LKPKEOCIFAI.HOMCOAOACPP.Count);
		LIBHFKENOAD = new Dictionary<string, string>((int)LKPKEOCIFAI.HOMCOAOACPP.Count);
		GOAJMAPPBIK = new Dictionary<string, string>((int)LKPKEOCIFAI.HOMCOAOACPP.Count);
		for (int i = 0; i < LKPKEOCIFAI.HOMCOAOACPP.Count; i++)
		{
			List<string> list = new List<string>(LKPKEOCIFAI.HOMCOAOACPP[i].OALBLBHCHJH.Count);
			foreach (uint item in LKPKEOCIFAI.HOMCOAOACPP[i].OALBLBHCHJH)
			{
				PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(item);
				if (dataById != null)
				{
					list.Add(dataById.BBDOLBLPCNO);
				}
			}
			string text = LKPKEOCIFAI.HOMCOAOACPP[i].HDNMIECPCJN;
			if (!string.IsNullOrEmpty(text))
			{
				if (PDLLBGPLKOA.ContainsKey(text))
				{
					LoggerHelper.Error("[CriAtom Audio] audio_bgm中填写了重复的panel名称！interface:" + text);
					continue;
				}
				PDLLBGPLKOA.set_Item(text, list);
				OGMBJHNEOOK.set_Item(text, LKPKEOCIFAI.HOMCOAOACPP[i].OFEAMDIDEMG);
				LIBHFKENOAD.set_Item(text, LKPKEOCIFAI.HOMCOAOACPP[i].JKHGACPNEMP);
				GOAJMAPPBIK.set_Item(text, LKPKEOCIFAI.HOMCOAOACPP[i].ELNHEKLHDIE);
			}
		}
	}
}
