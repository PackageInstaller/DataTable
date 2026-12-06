using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using UnityEngine;

public class MHJIIPMGNOD : Singleton<MHJIIPMGNOD>
{
	public struct KHCACHCHBKD
	{
		public HEOKCNMKBJH DLKKBCBFDIO;

		public int DNKINNAGKKE;
	}

	public struct ELKIKLMPENG
	{
		public ALJEEHMLBKB DLKKBCBFDIO;

		public int AHJPDMPGKDO;

		public int DNKINNAGKKE;
	}

	public class LFIOCCOEFEO
	{
		public uint BLMGEAEGHLC;

		public uint DMPHBCMIKDG;

		public uint PJANDAKLMFD;

		public uint PLOJGEPEHHL;

		public LFIOCCOEFEO()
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

	public struct LIPHEECJHFF
	{
		public JIBNNNKHFIB LIIAEDJDEMG;

		public HJIDLMLOJGF PAPJDGEPNMB;

		public int DJAICNKPIGO;
	}

	public struct LMHMGKHOFLP
	{
		public JIBNNNKHFIB LIIAEDJDEMG;

		public HJIDLMLOJGF PAPJDGEPNMB;

		public int DJAICNKPIGO;

		public DDLLACOCJJM OIBJDGBHJKI;

		public bool FEIOFEHJEAA
		{
			get
			{
				if (LIIAEDJDEMG == null || LIIAEDJDEMG.BBIPLPPPFFN == null || LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
				{
					return false;
				}
				if (OIBJDGBHJKI == DDLLACOCJJM.DarkovStoreBaseshop)
				{
					return !Singleton<MHJIIPMGNOD>.Instance.GPMGMFNALJD(PAPJDGEPNMB, DJAICNKPIGO, OIBJDGBHJKI);
				}
				if (OIBJDGBHJKI == DDLLACOCJJM.DarkovStoreBlackmarket)
				{
					if (LIIAEDJDEMG.AEKKIFDNCHB)
					{
						return true;
					}
					CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA);
					if (dataById == null || dataById.CJBCNJBNFDK == null)
					{
						return true;
					}
					if (dataById.CJBCNJBNFDK.TryGetValue((uint)OIBJDGBHJKI, out var value))
					{
						return !value;
					}
					return true;
				}
				return !Singleton<MHJIIPMGNOD>.Instance.GPMGMFNALJD(PAPJDGEPNMB, DJAICNKPIGO, OIBJDGBHJKI);
			}
		}
	}

	public class EDHILMPLMFF
	{
		public HJIDLMLOJGF PAPJDGEPNMB;

		public ulong EBPECFDFKJL;

		public int DJAICNKPIGO;

		public uint CCFNJIAIHMB;

		public EDHILMPLMFF()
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

	public class JEAMNEOFEDK
	{
		public NJEDNGHNLKB BBIPLPPPFFN;

		public HJIDLMLOJGF MHKODMDMAPH;

		public int DMPHBCMIKDG;

		public uint OMPKIALFHKL;

		public JEAMNEOFEDK()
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

	public class GBFDIEAMEFD
	{
		public Dictionary<HJIDLMLOJGF, Dictionary<uint, int>> FBEPNMGECPC;

		public Dictionary<uint, int> AIFFEIFKNGC;

		public bool IIBJFOOIEIK;

		public GBFDIEAMEFD()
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

	public enum KJHOHHFCOOF
	{
		Claimed,
		NeedClaim,
		NotClaim
	}

	public class NCOFFCIKKAN
	{
		public Dictionary<uint, LCKPDPCMGEC> FBEPNMGECPC;

		public NCOFFCIKKAN()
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

	public class DDDEHDNEKGF
	{
		public uint IHCHOJFOAAJ;

		public NBFHGAPMCPO HNOBDDMAMNP;

		public uint BKAHDCCPEHL;

		public uint JIOKLLGBMKC;

		public DDDEHDNEKGF(uint IHCHOJFOAAJ)
		{
			this.IHCHOJFOAAJ = IHCHOJFOAAJ;
			HNOBDDMAMNP = LKPKEOCIFAI.OODILOLLFGA.GetDataById(IHCHOJFOAAJ);
			string[] array = HNOBDDMAMNP.ACFFDNHHDGH.Split(':');
			if (array.Length != 3)
			{
				Debug.LogError($"start时间格式错误，id = {IHCHOJFOAAJ}");
				return;
			}
			string[] array2 = HNOBDDMAMNP.GINCOJIAGKC.Split(':');
			if (array2.Length != 3)
			{
				Debug.LogError($"end时间格式错误，id = {IHCHOJFOAAJ}");
				return;
			}
			BKAHDCCPEHL = uint.Parse(array[0]) * 3600 + uint.Parse(array[1]) * 60 + uint.Parse(array[2]);
			JIOKLLGBMKC = uint.Parse(array2[0]) * 3600 + uint.Parse(array2[1]) * 60 + uint.Parse(array2[2]);
			if (JIOKLLGBMKC <= BKAHDCCPEHL)
			{
				JIOKLLGBMKC += 86400u;
			}
		}
	}

	public class BGLFKCHOBNP
	{
		public uint PAPNJOHELJJ;

		public string LOFOELMBDBM;

		public List<OOLIBLJFHCB> BPHFDIEDIIO = new List<OOLIBLJFHCB>();

		public List<OOLIBLJFHCB> OCEDEIMFGKC = new List<OOLIBLJFHCB>();

		public List<Tuple<uint, uint>> MCLEHHIPLCP = new List<Tuple<uint, uint>>();

		public List<Tuple<uint, uint>> DFLOOHBBPLP = new List<Tuple<uint, uint>>();

		public List<OIFKBPHABII> IAJFGBNONCO = new List<OIFKBPHABII>();

		public long OONONEFFMKM;

		public uint IBOKCCLBOHD;

		public PNJFNFMIEAA DCNCKLOKFJM
		{
			get
			{
				if (Singleton<JIOGEJPBIEP>.Instance.MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, PAPNJOHELJJ) == DIOOFOPGADF.Received)
				{
					return PNJFNFMIEAA.Received;
				}
				uint num = 0u;
				foreach (OOLIBLJFHCB item in BPHFDIEDIIO)
				{
					if (item.DCNCKLOKFJM != PNJFNFMIEAA.Received)
					{
						return PNJFNFMIEAA.NotComplete;
					}
					num++;
				}
				foreach (OOLIBLJFHCB item2 in OCEDEIMFGKC)
				{
					if (item2.DCNCKLOKFJM == PNJFNFMIEAA.Received)
					{
						num++;
					}
				}
				if (num >= IBOKCCLBOHD)
				{
					return PNJFNFMIEAA.CanReceive;
				}
				return PNJFNFMIEAA.NotComplete;
			}
		}
	}

	public class NJCKIIOFOJA
	{
		public uint FFJNBOFAEKN;

		public List<Tuple<uint, uint>> LKGMHDMNONG = new List<Tuple<uint, uint>>();

		public List<Tuple<uint, uint>> POCKFCPFDKL = new List<Tuple<uint, uint>>();

		public PNJFNFMIEAA DCNCKLOKFJM;
	}

	public class OOLIBLJFHCB
	{
		public uint JDHFDOCGBMJ;

		public uint JIIPEPEMJPO;

		public uint JJDBINEHHEK;

		public string LOFOELMBDBM;

		public string CKDEHPPKOEB;

		public uint HKIJBFKOHAJ;

		public bool PKIFBJAAECL;

		public List<Tuple<uint, uint>> JMMPEPIEJMM = new List<Tuple<uint, uint>>();

		public List<Tuple<uint, uint>> PJHKPEDMNDN = new List<Tuple<uint, uint>>();

		public bool OJBDOJMCDLO;

		public uint EDLOJDGCNOB
		{
			get
			{
				if (JDHFDOCGBMJ == 1)
				{
					if (Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(JIIPEPEMJPO))
					{
						return HKIJBFKOHAJ;
					}
					return Singleton<FOPPEEBGHKL>.Instance.DOIFPJFFCJD(JIIPEPEMJPO);
				}
				return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, JIIPEPEMJPO);
			}
		}

		public PNJFNFMIEAA DCNCKLOKFJM
		{
			get
			{
				if (JDHFDOCGBMJ == 1)
				{
					if (Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(JIIPEPEMJPO))
					{
						return PNJFNFMIEAA.Received;
					}
					if (EDLOJDGCNOB >= HKIJBFKOHAJ)
					{
						return PNJFNFMIEAA.CanReceive;
					}
					return PNJFNFMIEAA.NotComplete;
				}
				return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, JIIPEPEMJPO);
			}
		}

		public unsafe OOLIBLJFHCB(HADMJIALLOH OMHKNCEOJCI, bool OAONPMIMEJA = false)
		{
			if (OMHKNCEOJCI == null)
			{
				return;
			}
			JDHFDOCGBMJ = 1u;
			JIIPEPEMJPO = OMHKNCEOJCI.IHCHOJFOAAJ;
			JJDBINEHHEK = OMHKNCEOJCI.JJDBINEHHEK;
			LOFOELMBDBM = OMHKNCEOJCI.LOFOELMBDBM.EFBNCCHMFCE;
			CKDEHPPKOEB = OMHKNCEOJCI.BFMLOLHOLPC.EFBNCCHMFCE;
			OJBDOJMCDLO = OAONPMIMEJA;
			HKIJBFKOHAJ = (uint)(LKPKEOCIFAI.DPDEIFLOINK.GetDataById(OMHKNCEOJCI.EOEGAAFJLHM[0])?.CCFNJIAIHMB ?? 0);
			for (int i = 0; i < OMHKNCEOJCI.EBCBACLDIMF.OMLJOLDNBOE.Count; i++)
			{
				uint num = OMHKNCEOJCI.EBCBACLDIMF.OMLJOLDNBOE[i];
				uint item = OMHKNCEOJCI.EBCBACLDIMF.DNKINNAGKKE[i];
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				if (dataById == null)
				{
					continue;
				}
				GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.NLCEOGLCJCH);
				if (dataById2 != null)
				{
					if (dataById2.NAAFLGGJGPB || (long)dataById.NLCEOGLCJCH == 333)
					{
						PJHKPEDMNDN.Add(Tuple.Create(num, item));
					}
					else
					{
						JMMPEPIEJMM.Add(Tuple.Create(num, item));
					}
				}
			}
			PJHKPEDMNDN.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
			JMMPEPIEJMM.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
		}

		public unsafe OOLIBLJFHCB(INLKJLMALAA OMHKNCEOJCI)
		{
			if (OMHKNCEOJCI == null)
			{
				return;
			}
			JDHFDOCGBMJ = 2u;
			JIIPEPEMJPO = OMHKNCEOJCI.IHCHOJFOAAJ;
			JJDBINEHHEK = 3u;
			LOFOELMBDBM = OMHKNCEOJCI.LOFOELMBDBM.EFBNCCHMFCE;
			CKDEHPPKOEB = OMHKNCEOJCI.CKDEHPPKOEB.EFBNCCHMFCE;
			HKIJBFKOHAJ = OMHKNCEOJCI.HBKAGACFDJP;
			PKIFBJAAECL = OMHKNCEOJCI.AKJFLNJEBCF == 1;
			foreach (KeyValuePair<uint, uint> item in OMHKNCEOJCI.BLCHODPPAEG)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
				if (dataById == null)
				{
					continue;
				}
				GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.NLCEOGLCJCH);
				if (dataById2 != null)
				{
					if (dataById2.NAAFLGGJGPB || (long)dataById.NLCEOGLCJCH == 333)
					{
						PJHKPEDMNDN.Add(Tuple.Create(item.Key, item.Value));
					}
					else
					{
						JMMPEPIEJMM.Add(Tuple.Create(item.Key, item.Value));
					}
				}
			}
			PJHKPEDMNDN.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
			JMMPEPIEJMM.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
		}
	}

	public class OIFKBPHABII
	{
		public uint PLAJOGOEFKM;

		public string CKDEHPPKOEB = HOMJKCMHFCE.OEFJKLGKDEC(2019069);

		public bool PIOLGGEOKDC
		{
			get
			{
				if (PLAJOGOEFKM == 0)
				{
					return true;
				}
				BGLFKCHOBNP bGLFKCHOBNP = Singleton<MHJIIPMGNOD>.Instance.OGNFAAJGDMD(PLAJOGOEFKM);
				if (bGLFKCHOBNP != null && bGLFKCHOBNP.DCNCKLOKFJM == PNJFNFMIEAA.NotComplete)
				{
					return false;
				}
				return true;
			}
		}
	}

	public enum CGMHHCMEOLI
	{
		None,
		TimeUnlock,
		ConditionUnlock
	}

	[CompilerGenerated]
	private sealed class DKMIBGLKNGP
	{
		public uint gunId;

		public uint weaponId;

		internal int? LPAHDAKLPCI(KPNIDJECOML attrType)
		{
			return Singleton<MHJIIPMGNOD>.Instance.BABDDJBLGDI(attrType, gunId, weaponId);
		}

		public DKMIBGLKNGP()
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
	private sealed class COAPKGIKEBF
	{
		public int remain;

		public FPMEMJGMAJF callback;

		public FPMEMJGMAJF _003C_003E9__0;

		public COAPKGIKEBF()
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

		internal void BEDEOONMAFP(int ret)
		{
			remain--;
			if (remain <= 0)
			{
				callback?.Invoke(ret);
			}
		}
	}

	[CompilerGenerated]
	private sealed class PBIFNEAGFBN
	{
		public uint weaponType;

		public int slotIndex;

		internal bool EFLFGBHDMGG(uint cfgId)
		{
			return IGBDPHCLNIA(cfgId, weaponType, slotIndex);
		}

		public PBIFNEAGFBN()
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
	private sealed class CEAAHNFMJNH
	{
		public uint typeId;

		public CEAAHNFMJNH()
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

		internal bool IGJDIJJFNGK(uint cfgId)
		{
			return BOKNLDMMOML(cfgId, typeId);
		}
	}

	[CompilerGenerated]
	private sealed class DKBDGNKMHPL
	{
		public uint actionId;

		internal bool HLFHGLEPNJE(PHOLGLFPJLJ action)
		{
			return action.PLICOCCGIGE == actionId;
		}

		public DKBDGNKMHPL()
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
	private sealed class BGJDENJANDO
	{
		public uint ratingId;

		public BGJDENJANDO()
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

		internal bool AAKLHFFOEOL(IIGDHHJMJBH reward)
		{
			return reward.DDNHJMHGBNL == ratingId;
		}
	}

	[CompilerGenerated]
	private sealed class PGNDOANIPPO
	{
		public HashSet<uint> validIdSet;

		public PGNDOANIPPO()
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

		internal bool HGDIGKGDJDH(ESEndgameActionLocalState action)
		{
			if (action != null)
			{
				return !validIdSet.Contains(action.ActionId);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class POFMCLCCOME
	{
		public IDFNHLFDEMO difficulty;

		public POFMCLCCOME()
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

		internal bool CHBBKHMKLBA(ESEndgameDifficultyLocalState item)
		{
			if (item != null)
			{
				return item.Difficulty == (int)difficulty;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class MMGBOPMNJOD
	{
		public uint actionId;

		internal bool FAFLOAIBOEP(ESEndgameActionLocalState item)
		{
			if (item != null)
			{
				return item.ActionId == actionId;
			}
			return false;
		}

		public MMGBOPMNJOD()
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
	private sealed class FJBEKAHAHJH
	{
		public JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA slot;

		public FJBEKAHAHJH()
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

		internal void MOLOCLENANK(RepeatedField<JIBNNNKHFIB> targetSlots)
		{
			if (targetSlots == null)
			{
				LoggerHelper.Error($"收到物品交换协议，背包类型 {slot.NLCEOGLCJCH} 的格子索引 {slot.DMPHBCMIKDG} 超出本地数据结构范围");
				return;
			}
			if (slot.DMPHBCMIKDG >= targetSlots.Count)
			{
				for (int i = targetSlots.Count; i <= slot.DMPHBCMIKDG; i++)
				{
					targetSlots.Add(new JIBNNNKHFIB());
				}
			}
			JIBNNNKHFIB jIBNNNKHFIB = targetSlots[(int)slot.DMPHBCMIKDG];
			if (slot.BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				targetSlots[(int)slot.DMPHBCMIKDG] = new JIBNNNKHFIB();
			}
			else
			{
				targetSlots[(int)slot.DMPHBCMIKDG] = new JIBNNNKHFIB
				{
					BBIPLPPPFFN = slot.BBIPLPPPFFN
				};
			}
			targetSlots[(int)slot.DMPHBCMIKDG].AEKKIFDNCHB = jIBNNNKHFIB?.AEKKIFDNCHB ?? false;
		}
	}

	[CompilerGenerated]
	private sealed class BNHIOIONJHF
	{
		public uint oldGemId;

		public FPMEMJGMAJF callback;

		public AIGIEGOJEOJ msg;

		public FPMEMJGMAJF onSent;

		internal void CIDJPADBAKA(int ret)
		{
			if (ret == -1000001 && oldGemId != 0)
			{
				OHMMOCMKKKK(oldGemId);
			}
			callback?.Invoke(ret);
		}

		internal void OIMJLMEAPOF()
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)((short[])/*Error near IL_0002: Stack underflow*/)[6])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < ~(~/*Error near IL_000e: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0012: Stack underflow*/- /*Error near IL_0012: Stack underflow*/;
			/*Error near IL_0012: ldloc 3 (out-of-bounds)*/;
			/*Error near IL_0013: Read out of bounds.*/;
		}

		internal void AABHBALFJIA(object o)
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)((short[])/*Error near IL_0002: Stack underflow*/)[6])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < ~(~/*Error near IL_000e: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0012: Stack underflow*/- /*Error near IL_0012: Stack underflow*/;
			/*Error near IL_0012: ldloc 3 (out-of-bounds)*/;
			/*Error near IL_0013: Read out of bounds.*/;
		}

		public BNHIOIONJHF()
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
	private sealed class IKLCEHCCADK
	{
		public MHJIIPMGNOD _003C_003E4__this;

		public uint toSlotIndex;

		public HJIDLMLOJGF toType;

		public uint fromGunId;

		public uint toGunId;

		public FPMEMJGMAJF callback;

		public ulong fromWeaponUuid;

		public ulong toWeaponUuid;

		public IKLCEHCCADK()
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
	private sealed class GNLLFFMJBBC
	{
		public int tarBagIndex;

		public IKLCEHCCADK CS_0024_003C_003E8__locals1;

		internal void DEECGOKEOKL(int ret)
		{
			BMPCFFFHKGM.CFNBIAMEIEB = true;
			if (tarBagIndex >= 0)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.CKADFGECACF((uint)tarBagIndex, HJIDLMLOJGF.Bag, CS_0024_003C_003E8__locals1.toSlotIndex, CS_0024_003C_003E8__locals1.toType, CS_0024_003C_003E8__locals1.fromGunId, CS_0024_003C_003E8__locals1.toGunId, CS_0024_003C_003E8__locals1.callback, CS_0024_003C_003E8__locals1.fromWeaponUuid, CS_0024_003C_003E8__locals1.toWeaponUuid);
			}
			else
			{
				CS_0024_003C_003E8__locals1.callback?.Invoke(ret);
			}
			BMPCFFFHKGM.CFNBIAMEIEB = false;
		}

		public GNLLFFMJBBC()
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
	private sealed class PADMKAFEFDD
	{
		public FPMEMJGMAJF callback;

		internal void DNHHDGJGDHA(int code)
		{
			LoggerHelper.Info($"[DarkovStage] CS_GetDarkovInfo ack code={code}");
			callback?.Invoke(code);
		}

		public PADMKAFEFDD()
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
	private sealed class ALEMDBIPCON
	{
		public Dictionary<uint, LCKPDPCMGEC> flushedChanges;

		public FPMEMJGMAJF callback;

		internal void PEAAPEANABJ(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(43020u, new NCOFFCIKKAN
				{
					FBEPNMGECPC = flushedChanges
				});
			}
			callback?.Invoke(ret);
		}

		public ALEMDBIPCON()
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
	private sealed class NFGECMPKDOI
	{
		public DJMNMHIKDGE msg;

		internal bool MEICNDCHPBD(OOLIBLJFHCB quest)
		{
			return quest.JIIPEPEMJPO == msg.KFADGNCMBGM.BJJDGJBHGNC;
		}

		public NFGECMPKDOI()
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

	public Dictionary<uint, GDHAKPPDOJN> MJBCLIGOCKL = new Dictionary<uint, GDHAKPPDOJN>();

	[CompilerGenerated]
	private uint NGHOKAHFEBH__BackingField;

	private uint APNBFCPJJOB;

	private readonly HashSet<uint> FJJENKLCIBG = new HashSet<uint>();

	public Dictionary<uint, bool> PLNKADFPLOE = new Dictionary<uint, bool>();

	public const int EPIJCJJDKIL = 31;

	private EJAIBCHNOLL MBCOBLOPKFF = new EJAIBCHNOLL();

	private const string DGLLKLGHICC = "ESCraftSlotClicked_{0}_{1}_{2}";

	private const string JJKFIONKAFK = "ESScienceEntranceFuncClicked_{0}_{1}";

	private bool EKMFLOEBNPE;

	private long PEJDFGPKAPE;

	private AJKNCHEJGEA GMCFJMLKOJI;

	private bool OCMKKINFLFE;

	private bool BNOADFLPGDH;

	private bool IPKDEEPEKMI;

	private const string BELBLMAENKB = "ESExclusiveWeaponFirstObtainSeen_{0}_{1}";

	private const string MCBEODEJGGI = "ESExclusiveSkillFirstClickSeen_{0}_{1}";

	public const uint CNNFLALCBAK = 99u;

	public static Dictionary<int, int> FLHGAJAMAMA = new Dictionary<int, int>();

	public const uint HFOOJDFMAOC = 3u;

	private const string FHMHEAAIIEC = "ESHandbookGunClicked_{0}";

	private MapField<uint, EIOJAJFJBPG> NJJGIHHDAFL = new MapField<uint, EIOJAJFJBPG>();

	private const uint PBNKADNFBNN = 1u;

	private static string GDHGEBFCLEI = "ESStoreGoodRead{0}";

	private Action<bool> IJKBLNDKJIO;

	private AJKNCHEJGEA MHJBKJIOJNH;

	[CompilerGenerated]
	private EKOEKCAODMP FLNIBNJFOCC__BackingField;

	private uint KNBJBDJEJHG;

	private const uint FOIOAJMBDFP = 23u;

	private INCOCGJCMFI JDGMFANNKDN;

	private uint NEPIGKEELMD;

	private uint PIDBENAKBBD;

	private int FHEJLCFIHKO;

	private MapField<uint, INCOCGJCMFI> FHBNFMCDNFB = new MapField<uint, INCOCGJCMFI>();

	private uint LKIGHCGLHBM;

	private bool GKGFFBCAEPB;

	private const int BFEPLKGLLOA = 1;

	private const string JFKMKAADNBK = "ESEndgameSeasonState_{0}";

	private const string DFHDLFPHBBM = "ESEndgameLastEntryTab";

	private const string IGCOFOADDGM = "ESEndgameLastDifficulty";

	private const string OBADOCBPMCP = "ESEndgameActionDeclarationViewed";

	private const string GIBKCPPCODD = "ESEndgameUnlockViewed";

	private readonly Dictionary<uint, MCLOGLIHKEN> AJEFCEBBJOI = new Dictionary<uint, MCLOGLIHKEN>();

	private bool OEGHHANBNHD;

	private static Dictionary<uint, List<uint>> DOLBMBKMMDM;

	private static bool LBGANKBFILP;

	private Dictionary<uint, List<uint>> GNFLJHFGENJ = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, List<uint>> COOKBCIDKEH = new Dictionary<uint, List<uint>>();

	private bool NPIBNDEAIFK;

	public RepeatedField<JIBNNNKHFIB> HPEGFJANGJD = new RepeatedField<JIBNNNKHFIB>();

	public RepeatedField<NJEDNGHNLKB> CDLJNFDMLKC = new RepeatedField<NJEDNGHNLKB>();

	public RepeatedField<JIBNNNKHFIB> BIJLBGOACGE = new RepeatedField<JIBNNNKHFIB>();

	public RepeatedField<JIBNNNKHFIB> DBHFPEFLLHG = new RepeatedField<JIBNNNKHFIB>();

	public RepeatedField<JIBNNNKHFIB> CMDEEDLMOKE = new RepeatedField<JIBNNNKHFIB>();

	public RepeatedField<JIBNNNKHFIB> BHKAGMELBKC = new RepeatedField<JIBNNNKHFIB>();

	public RepeatedField<uint> IFNJPNDEELF = new RepeatedField<uint>();

	public MapField<uint, uint> GNMGEEOKGHE = new MapField<uint, uint>();

	public RepeatedField<uint> FPGCLNKFNBB = new RepeatedField<uint>();

	public MapField<uint, int> KMADLNNIJJK = new MapField<uint, int>();

	private const uint NHELPOIJNEJ = 3041001u;

	private static Dictionary<HJIDLMLOJGF, IIMIJKPMDCF> FDIDAOBCPIN = new Dictionary<HJIDLMLOJGF, IIMIJKPMDCF>
	{
		{
			HJIDLMLOJGF.Repo,
			IIMIJKPMDCF.PlayerStorage
		},
		{
			HJIDLMLOJGF.Bag,
			IIMIJKPMDCF.PlayerBag
		},
		{
			HJIDLMLOJGF.Equip,
			IIMIJKPMDCF.EquipBag
		},
		{
			HJIDLMLOJGF.Safe,
			IIMIJKPMDCF.PlayerLockBag
		},
		{
			HJIDLMLOJGF.Fast,
			IIMIJKPMDCF.PlayerHotbar
		},
		{
			HJIDLMLOJGF.WeaponMod,
			IIMIJKPMDCF.ModBag
		},
		{
			HJIDLMLOJGF.WeaponBullet,
			IIMIJKPMDCF.BulletBag
		},
		{
			HJIDLMLOJGF.Weapon,
			IIMIJKPMDCF.WeaponBag
		},
		{
			HJIDLMLOJGF.Season,
			IIMIJKPMDCF.SeasonRepository
		},
		{
			HJIDLMLOJGF.ExclusiveWeapon,
			IIMIJKPMDCF.ExclusiveWeaponBag
		},
		{
			HJIDLMLOJGF.AttachmentRepo,
			IIMIJKPMDCF.PlayerAttachmentStorage
		}
	};

	private static Dictionary<IIMIJKPMDCF, HJIDLMLOJGF> HDNKGOELKCG = new Dictionary<IIMIJKPMDCF, HJIDLMLOJGF>
	{
		{
			IIMIJKPMDCF.PlayerStorage,
			HJIDLMLOJGF.Repo
		},
		{
			IIMIJKPMDCF.PlayerBag,
			HJIDLMLOJGF.Bag
		},
		{
			IIMIJKPMDCF.EquipBag,
			HJIDLMLOJGF.Equip
		},
		{
			IIMIJKPMDCF.PlayerLockBag,
			HJIDLMLOJGF.Safe
		},
		{
			IIMIJKPMDCF.PlayerHotbar,
			HJIDLMLOJGF.Fast
		},
		{
			IIMIJKPMDCF.ModBag,
			HJIDLMLOJGF.WeaponMod
		},
		{
			IIMIJKPMDCF.BulletBag,
			HJIDLMLOJGF.WeaponBullet
		},
		{
			IIMIJKPMDCF.WeaponBag,
			HJIDLMLOJGF.Weapon
		},
		{
			IIMIJKPMDCF.SeasonRepository,
			HJIDLMLOJGF.Season
		},
		{
			IIMIJKPMDCF.ExclusiveWeaponBag,
			HJIDLMLOJGF.ExclusiveWeapon
		},
		{
			IIMIJKPMDCF.PlayerAttachmentStorage,
			HJIDLMLOJGF.AttachmentRepo
		}
	};

	public const string NHOFKBNLOHJ = "ESAttachmentEquipTip";

	private static string FCOLMEAKLFI = "ESDetailMode";

	private static Dictionary<uint, uint> JAMEIOCFMCH = new Dictionary<uint, uint>();

	[CompilerGenerated]
	private AICDBACFKLC FPOIEFFGCPN__BackingField;

	private Dictionary<uint, Dictionary<uint, uint>> JJKOMGEJBJN = new Dictionary<uint, Dictionary<uint, uint>>();

	private const string ELEDHFBIBOK = "ESOutsideMapLastStageId";

	private GNJGPOOLAJD GDJPOLDPMHH;

	private readonly HashSet<uint> AGDCLMPLBOO = new HashSet<uint>();

	[CompilerGenerated]
	private KIMLPPOMOIG PLNNELOHBCI__BackingField;

	private EGPMCHJIOEE KKODEPNADAE = new EGPMCHJIOEE();

	private readonly Dictionary<uint, LCKPDPCMGEC> BFFDDPIMCPH = new Dictionary<uint, LCKPDPCMGEC>();

	private Dictionary<uint, uint> KPFHANBKGAI;

	public const uint DKJCPDHPCGB = 1u;

	public Dictionary<uint, uint> IBGHGNDLIEE = new Dictionary<uint, uint>();

	private Dictionary<uint, Dictionary<uint, List<uint>>> HEHDHPJHILO = new Dictionary<uint, Dictionary<uint, List<uint>>>();

	private Dictionary<uint, Dictionary<uint, uint>> OCNJFKELEBI = new Dictionary<uint, Dictionary<uint, uint>>();

	private uint KPNACCFADJH;

	private bool GDOOFMLCGOM;

	[CompilerGenerated]
	private uint BJODCHAHAAJ__BackingField;

	private Dictionary<uint, GMPCEBHIIIA> IIBDCHBOFIP = new Dictionary<uint, GMPCEBHIIIA>();

	private List<ICBLPFMDILP> IGGECJGDCFC = new List<ICBLPFMDILP>();

	private BEIHPAEDLFI JKAJJJEJAKC = new BEIHPAEDLFI();

	private uint NGAMFJNPIPD;

	private uint CJMKOOAOHJF;

	public bool JJCOOJMGHFA;

	private RepeatedField<HFMAAHBEEMP> GFHMCAPENCP = new RepeatedField<HFMAAHBEEMP>();

	private HashSet<uint> JILJGEAKOOP = new HashSet<uint>();

	private MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH> HAFEHMPMHAA = new MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH>();

	private List<uint> IMJAFLCHPPM = new List<uint>();

	private List<OOLIBLJFHCB> OCNBGGLKAEN = new List<OOLIBLJFHCB>();

	private List<NJCKIIOFOJA> IOFIKJEOKMP = new List<NJCKIIOFOJA>();

	private uint GAHJAKLAMEO;

	private long CNKEFJEFPBB;

	private uint DAKEFFBFGDH;

	private List<BGLFKCHOBNP> BPCMPKHGLOK = new List<BGLFKCHOBNP>();

	private int NOJBALLCFDA;

	private const string BOMKBPJCOEN = "ESSeasonQuestStageUnlockSeen{0}";

	private const int MOBFHANDFMP = 5;

	private uint FEILMHJHAGD;

	private static Dictionary<uint, List<MKBFNLJLDMB>> LMGCBNBPFIO;

	public uint ENFICPLKPBP
	{
		[CompilerGenerated]
		get
		{
			return NGHOKAHFEBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGHOKAHFEBH__BackingField = value;
		}
	}

	public uint ACOMAGONNML
	{
		get
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (APNBFCPJJOB != 0 && !FJJENKLCIBG.Contains(APNBFCPJJOB))
			{
				NBKJEELCDOO dataById = LKPKEOCIFAI.EOKMMELMKFM.GetDataById(APNBFCPJJOB);
				if (dataById != null && num >= dataById.ACFFDNHHDGH && num < dataById.GINCOJIAGKC)
				{
					return APNBFCPJJOB;
				}
			}
			APNBFCPJJOB = 0u;
			LKPKEOCIFAI.EOKMMELMKFM.ForcePreLoadAll();
			foreach (NBKJEELCDOO item in LKPKEOCIFAI.EOKMMELMKFM.GetList())
			{
				if (!FJJENKLCIBG.Contains(item.IHCHOJFOAAJ) && num >= item.ACFFDNHHDGH && num < item.GINCOJIAGKC)
				{
					APNBFCPJJOB = item.IHCHOJFOAAJ;
				}
			}
			return APNBFCPJJOB;
		}
	}

	public NBKJEELCDOO NEEMGEAACGF
	{
		get
		{
			uint num = ACOMAGONNML;
			if (num != 0)
			{
				return LKPKEOCIFAI.EOKMMELMKFM.GetDataById(num);
			}
			return null;
		}
	}

	public EJAIBCHNOLL MHCJGEDPKFF => MBCOBLOPKFF;

	public EKOEKCAODMP JEJCMIEDHAP
	{
		[CompilerGenerated]
		get
		{
			return FLNIBNJFOCC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLNIBNJFOCC__BackingField = value;
		}
	}

	public uint KDOELMBKJIM
	{
		get
		{
			if (KNBJBDJEJHG == 0)
			{
				KNBJBDJEJHG = OADBFLLIAKH();
			}
			return KNBJBDJEJHG;
		}
		set
		{
			KNBJBDJEJHG = value;
		}
	}

	public AMONOMMLEJI LABKOPFMKLN => LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(KDOELMBKJIM);

	public INCOCGJCMFI LJBPFMHEAEN
	{
		get
		{
			return JDGMFANNKDN;
		}
		set
		{
			JDGMFANNKDN = value;
		}
	}

	public int IADIADKBHEO => FHBNFMCDNFB.Count;

	public uint NHKEKDGBFDO => NEPIGKEELMD;

	public uint DNBHMJFBEAG
	{
		get
		{
			return PIDBENAKBBD;
		}
		set
		{
			PIDBENAKBBD = value;
		}
	}

	public int JOHAKEGLHIA
	{
		get
		{
			return FHEJLCFIHKO;
		}
		set
		{
			FHEJLCFIHKO = value;
		}
	}

	public MapField<uint, INCOCGJCMFI> OBCABAACGPA => FHBNFMCDNFB;

	public bool JMNLNMDDEJF => LKIGHCGLHBM != 0;

	public AICDBACFKLC MOMMBKHJCOP
	{
		[CompilerGenerated]
		get
		{
			return FPOIEFFGCPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FPOIEFFGCPN__BackingField = value;
		}
	}

	public uint GFBACICECDP => MOMMBKHJCOP?.BAHBPMFMOFJ ?? 0;

	public uint HFNKKMCJFON => LKPKEOCIFAI.MEFKEKFNBPH.GetList().Max((CNOGLFDCHIJ data) => data.PJJHLCENELN);

	public KIMLPPOMOIG IELDJAOKDBD
	{
		[CompilerGenerated]
		get
		{
			return PLNNELOHBCI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLNNELOHBCI__BackingField = value;
		}
	}

	public uint IGPILHKFHDH => (uint)JNPNBDMGFKB.MJHMIHKLABF;

	public uint JICNCBDEDPC
	{
		[CompilerGenerated]
		get
		{
			return BJODCHAHAAJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJODCHAHAAJ__BackingField = value;
		}
	}

	public float EOFKBAMEDIH => (float)JICNCBDEDPC / 60f;

	public bool GADNPHHHGKK => Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovDaynightswitch);

	public bool LBHOKCBGFIC => Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP >= LKPKEOCIFAI.PBKDJDIEMAG.CODNKEIKINM;

	public Dictionary<uint, GMPCEBHIIIA> MKMFIENDKAH => IIBDCHBOFIP;

	public bool KGDONFEDDCM
	{
		get
		{
			NBKJEELCDOO nBKJEELCDOO = NEEMGEAACGF;
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (nBKJEELCDOO != null && nBKJEELCDOO.ANIENDFCGHA > 0 && num >= nBKJEELCDOO.ANIENDFCGHA)
			{
				return num < nBKJEELCDOO.GINCOJIAGKC;
			}
			return false;
		}
	}

	public bool GJCPNPKHDFI
	{
		get
		{
			if (OCNBGGLKAEN.Count > 0)
			{
				return CNKEFJEFPBB == HKDOGJLBAGM();
			}
			return false;
		}
	}

	public int OIDHMHODNDL()
	{
		int num = KEENIBCKMPG(AECCNIIGOJK.ShopPurchaseLevel);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 7)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	public MPHIDDEJKGE BIFEJCGDEGK(uint KPFLPOFNGKO)
	{
		return LCOMBKEKGLE.AGNLAMEMGOB(KPFLPOFNGKO, KNHKOEKDCBI());
	}

	public void NAHJAFNGBDI(INCOCGJCMFI PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AMONOMMLEJI aMONOMMLEJI = LABKOPFMKLN;
		if (aMONOMMLEJI != null)
		{
			uint mJBHKKOHIMM;
			switch (PAPJDGEPNMB)
			{
			case INCOCGJCMFI.AdvanceOne:
				mJBHKKOHIMM = aMONOMMLEJI.CABDPFHGBFC;
				break;
			case INCOCGJCMFI.AdvanceTwo:
				mJBHKKOHIMM = ((JDGMFANNKDN == INCOCGJCMFI.AdvanceOne) ? aMONOMMLEJI.LLDEJBHFFOD : aMONOMMLEJI.EFLLBMCNNLC);
				break;
			default:
				return;
			}
			Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(mJBHKKOHIMM, JJKNCOLEFOO);
		}
	}

	public static void CMKJPOAHDPB(IList<int> LJPPCHPGGJF, IList<int> MHJJIJFELHB, List<ELKIKLMPENG> IHGGDAAAJIO)
	{
		if (LJPPCHPGGJF == null || IHGGDAAAJIO == null)
		{
			return;
		}
		for (int i = 0; i < LJPPCHPGGJF.Count; i++)
		{
			int num = LJPPCHPGGJF.get_Item(i);
			int dNKINNAGKKE = ((MHJJIJFELHB != null && i < MHJJIJFELHB.Count) ? MHJJIJFELHB.get_Item(i) : 0);
			ALJEEHMLBKB dataById = LKPKEOCIFAI.OGGODCNPFGP.GetDataById((uint)num, ignoreEmpty: true);
			if (dataById != null)
			{
				IHGGDAAAJIO.Add(new ELKIKLMPENG
				{
					DLKKBCBFDIO = dataById,
					AHJPDMPGKDO = num,
					DNKINNAGKKE = dNKINNAGKKE
				});
			}
		}
		IHGGDAAAJIO.Sort(LEIKCHBNEDI);
	}

	public bool JENGMCLELLH()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.EngineerDepart, AECCNIIGOJK.UnlockDisassemble);
	}

	public static uint EKKGGPFIOBK(uint EICKOKPLAJM, uint ICOEGCCLOCN)
	{
		if (ICOEGCCLOCN != 0)
		{
			return ICOEGCCLOCN;
		}
		return LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.HPCACJFFBEO ?? 0;
	}

	public static void BKIOHJHGPHJ(NJEDNGHNLKB JFAPFGPBLIB, int MFKPKHGPOCK, NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (JFAPFGPBLIB?.PEHCALJNMGF?.AMOLAHHJGOH == null)
		{
			return;
		}
		RepeatedField<PDGMKLNKBLL> repeatedField = JFAPFGPBLIB.PEHCALJNMGF.AMOLAHHJGOH;
		if (MFKPKHGPOCK >= 0 && MFKPKHGPOCK < repeatedField.Count)
		{
			PDGMKLNKBLL pDGMKLNKBLL = repeatedField[MFKPKHGPOCK];
			if (pDGMKLNKBLL == null)
			{
				pDGMKLNKBLL = (repeatedField[MFKPKHGPOCK] = new PDGMKLNKBLL());
			}
			pDGMKLNKBLL.IMCLALOFABK = OIAPNLFMIFI ?? new NJEDNGHNLKB();
		}
	}

	private bool HIBCFBBOAFM(RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> CMCGAAJDJBI, Dictionary<uint, int> AIFFEIFKNGC = null, bool IIBJFOOIEIK = false)
	{
		if (CMCGAAJDJBI == null)
		{
			return false;
		}
		Dictionary<HJIDLMLOJGF, Dictionary<uint, int>> dictionary = new Dictionary<HJIDLMLOJGF, Dictionary<uint, int>>();
		foreach (JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA item in CMCGAAJDJBI)
		{
			if (item == null || !HDNKGOELKCG.ContainsKey(item.NLCEOGLCJCH))
			{
				return false;
			}
			HJIDLMLOJGF hJIDLMLOJGF = HDNKGOELKCG.get_Item(item.NLCEOGLCJCH);
			NJEDNGHNLKB nJEDNGHNLKB = LBHFJAEFBBA(hJIDLMLOJGF, item.DMPHBCMIKDG, item.BJHIGAPDGBP, out var LOILLEENKPO, item.ALPBFMIOKNP);
			if (!LOILLEENKPO)
			{
				continue;
			}
			if (!dictionary.ContainsKey(hJIDLMLOJGF))
			{
				dictionary.Add(hJIDLMLOJGF, new Dictionary<uint, int>());
			}
			Dictionary<uint, int> dictionary2 = dictionary.get_Item(hJIDLMLOJGF);
			NJEDNGHNLKB nJEDNGHNLKB2 = item.BBIPLPPPFFN;
			if (nJEDNGHNLKB2 == null)
			{
				nJEDNGHNLKB2 = new NJEDNGHNLKB();
			}
			if (nJEDNGHNLKB == null)
			{
				nJEDNGHNLKB = new NJEDNGHNLKB();
			}
			if (nJEDNGHNLKB2.LPPNHNIELOA != 0)
			{
				if (!dictionary2.ContainsKey(nJEDNGHNLKB2.LPPNHNIELOA))
				{
					dictionary2.Add(nJEDNGHNLKB2.LPPNHNIELOA, 0);
				}
				dictionary2.get_Item(nJEDNGHNLKB2.LPPNHNIELOA) += nJEDNGHNLKB2.PLOJGEPEHHL;
			}
			if (nJEDNGHNLKB.LPPNHNIELOA != 0)
			{
				if (!dictionary2.ContainsKey(nJEDNGHNLKB.LPPNHNIELOA))
				{
					dictionary2.Add(nJEDNGHNLKB.LPPNHNIELOA, 0);
				}
				dictionary2.get_Item(nJEDNGHNLKB.LPPNHNIELOA) -= nJEDNGHNLKB.PLOJGEPEHHL;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43009u, new GBFDIEAMEFD
		{
			FBEPNMGECPC = dictionary,
			AIFFEIFKNGC = AIFFEIFKNGC,
			IIBJFOOIEIK = IIBJFOOIEIK
		});
		return true;
	}

	public static bool OGKMKHOOCNA(LGKMAACCKOO PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == LGKMAACCKOO.BattlepassCommon4)
		{
			return true;
		}
		return CMGHOEPFCMF(PAPJDGEPNMB);
	}

	public static void AHCPHPEFOMB(uint GLMHFKJLMDP, List<KHCACHCHBKD> IHGGDAAAJIO, uint EICKOKPLAJM = 0u)
	{
		DKMIBGLKNGP CS_0024_003C_003E8__locals4 = new DKMIBGLKNGP();
		CS_0024_003C_003E8__locals4.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals4.weaponId = EICKOKPLAJM;
		if (IHGGDAAAJIO != null && Singleton<MHJIIPMGNOD>.Instance != null)
		{
			IJOJPIAOPKE(KKBNIOHGBJE(), (KPNIDJECOML attrType) => Singleton<MHJIIPMGNOD>.Instance.BABDDJBLGDI(attrType, CS_0024_003C_003E8__locals4.gunId, CS_0024_003C_003E8__locals4.weaponId), IHGGDAAAJIO);
		}
	}

	public AIGIEGOJEOJ CDEGOLPNNHN(uint IINNBMKKPKE, HJIDLMLOJGF IHGGHEGNJIJ, uint JAJJKBFPKMG, HJIDLMLOJGF DIHACOOEGDL, uint KLAHFONPIEI = 0u, uint CMIEGBLGPPE = 0u)
	{
		NJEDNGHNLKB bFOCBPJKLFC = LBHFJAEFBBA(IHGGHEGNJIJ, IINNBMKKPKE, KLAHFONPIEI, out var LOILLEENKPO, 0uL);
		NJEDNGHNLKB bFOCBPJKLFC2 = LBHFJAEFBBA(DIHACOOEGDL, JAJJKBFPKMG, CMIEGBLGPPE, out LOILLEENKPO, 0uL);
		int num = PMOHDODOMPL(bFOCBPJKLFC, KPNIDJECOML.MagazineSize);
		int num2 = PMOHDODOMPL(bFOCBPJKLFC, KPNIDJECOML.MagazineSizeBoostRatio);
		int num3 = PMOHDODOMPL(bFOCBPJKLFC2, KPNIDJECOML.MagazineSize);
		int num4 = PMOHDODOMPL(bFOCBPJKLFC2, KPNIDJECOML.MagazineSizeBoostRatio);
		List<uint> list = new List<uint>();
		if (IHGGHEGNJIJ == HJIDLMLOJGF.WeaponMod && KLAHFONPIEI != 0)
		{
			list.Add(KLAHFONPIEI);
		}
		if (DIHACOOEGDL == HJIDLMLOJGF.WeaponMod && CMIEGBLGPPE != 0 && !list.Contains(CMIEGBLGPPE))
		{
			list.Add(CMIEGBLGPPE);
		}
		AIGIEGOJEOJ aIGIEGOJEOJ = new AIGIEGOJEOJ();
		if (!KHMMCCGIBNB(aIGIEGOJEOJ, IINNBMKKPKE, IHGGHEGNJIJ, JAJJKBFPKMG, DIHACOOEGDL, KLAHFONPIEI, CMIEGBLGPPE, 0uL, 0uL))
		{
			return null;
		}
		int count = aIGIEGOJEOJ.GBNDMKJBCKO.Count;
		if (count == 0)
		{
			return aIGIEGOJEOJ;
		}
		foreach (uint item2 in list)
		{
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			if (IHGGHEGNJIJ == HJIDLMLOJGF.WeaponMod && KLAHFONPIEI == item2)
			{
				num5 += num;
				num7 += num2;
				num6 += num3;
				num8 += num4;
			}
			if (DIHACOOEGDL == HJIDLMLOJGF.WeaponMod && CMIEGBLGPPE == item2)
			{
				num5 += num3;
				num7 += num4;
				num6 += num;
				num8 += num2;
			}
			int num9 = num5 - num6;
			int num10 = num7 - num8;
			if (num9 == 0 && num10 == 0)
			{
				continue;
			}
			NJEDNGHNLKB nJEDNGHNLKB = EGMHLHNBHIH(item2)?.OKPIFHHGFAN;
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.PLOJGEPEHHL <= 0)
			{
				continue;
			}
			int num11 = BABDDJBLGDI(KPNIDJECOML.MagazineSize, item2);
			int num12 = LPCEFOMFJNP(num9, num10, item2);
			int num13 = nJEDNGHNLKB.PLOJGEPEHHL - (num11 - num12);
			if (num13 > 0)
			{
				if (NPAOEAOFLAK(nJEDNGHNLKB.LPPNHNIELOA, num13) < num13)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002047));
					return null;
				}
				if (KKBIBNOMDFF(aIGIEGOJEOJ, nJEDNGHNLKB, 0u, HJIDLMLOJGF.WeaponBullet, HJIDLMLOJGF.Bag, out var _, item2, num13) <= 0)
				{
					return null;
				}
			}
		}
		if (aIGIEGOJEOJ.GBNDMKJBCKO.Count > count)
		{
			for (int i = 0; i < count; i++)
			{
				JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK item = aIGIEGOJEOJ.GBNDMKJBCKO[0];
				aIGIEGOJEOJ.GBNDMKJBCKO.RemoveAt(0);
				aIGIEGOJEOJ.GBNDMKJBCKO.Add(item);
			}
		}
		return aIGIEGOJEOJ;
	}

	private void AKPGCPNLCMI(KJFAKADGBJN BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && BPNAMLNEDMJ.AFALBEJNOGK != null)
		{
			if (MJBCLIGOCKL.ContainsKey(BPNAMLNEDMJ.AFALBEJNOGK.OMPKIALFHKL))
			{
				MJBCLIGOCKL.set_Item(BPNAMLNEDMJ.AFALBEJNOGK.OMPKIALFHKL, BPNAMLNEDMJ.AFALBEJNOGK);
			}
			else
			{
				MJBCLIGOCKL.Add(BPNAMLNEDMJ.AFALBEJNOGK.OMPKIALFHKL, BPNAMLNEDMJ.AFALBEJNOGK);
			}
		}
	}

	public static bool LHKFKIOJJDH(NJEDNGHNLKB OIAPNLFMIFI, HJIDLMLOJGF KMGKMBGJOCK)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.JIJPHBCMPGO() == 0)
		{
			return false;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById == null || dataById.GFEEDLACBNG == 0)
		{
			return false;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById2 == null)
		{
			return false;
		}
		int num = OIAPNLFMIFI.JDCCMEEPBMJ();
		OIAPNLFMIFI.JIJPHBCMPGO();
		int num2 = (int)dataById.GFEEDLACBNG;
		int pNHEMMHBIFO = Mathf.CeilToInt((float)num / (float)num2 * 100f);
		switch (dataById2.NLCEOGLCJCH)
		{
		case 20:
		{
			AFNLIALJFKH dataById5 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById5 == null)
			{
				return false;
			}
			return MKBILNNBFLD(dataById5.DCECEBIHNBH, pNHEMMHBIFO)?.MOHIDHEEGKH ?? false;
		}
		case 306:
		{
			IJJCGHOAMOD dataById4 = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById4 == null)
			{
				return false;
			}
			return OLJNDIAADPP(dataById4.DCECEBIHNBH, pNHEMMHBIFO)?.MOHIDHEEGKH ?? false;
		}
		case 305:
		{
			KNAOGKHFFAI dataById3 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById3 == null)
			{
				return false;
			}
			return HHCOHDAFJNO(dataById3.DCECEBIHNBH, pNHEMMHBIFO)?.MOHIDHEEGKH ?? false;
		}
		default:
			return false;
		}
	}

	public static uint JADHHAAOBLP(uint EICKOKPLAJM)
	{
		return LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
	}

	public static int ICBGDMFOPCH()
	{
		return FOJPCDFINLB(337u);
	}

	public void KNNDPBHAFFD()
	{
		JJCOOJMGHFA = false;
		CJMKOOAOHJF = NGAMFJNPIPD;
		PGCDLFJOLEL.JLMFMPLFJFL("ESTutorialLevel", (int)NGAMFJNPIPD);
	}

	private void CLJNIOBOBFB(FJNJJCPOJEE IHIJNGMLPPK)
	{
		HFMAAHBEEMP hFMAAHBEEMP = JJJJKGMMKLN(IHIJNGMLPPK.GICFPAGICGE);
		hFMAAHBEEMP.HFHMDPPDHMH.Clear();
		hFMAAHBEEMP.HFHMDPPDHMH.AddRange(IHIJNGMLPPK.HFHMDPPDHMH);
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESHandbookRedRoot");
	}

	public static EJNIMGOPKGL IJPDNGCJAKA(uint EICKOKPLAJM, bool GCKPICGHAPN = false)
	{
		return LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EPINDELAGBF(EICKOKPLAJM), GCKPICGHAPN);
	}

	public GGKCKLIDHPP HIDCCMBLHGM(uint EGKGCKCLHHJ, uint JJDBINEHHEK)
	{
		LPPDEBKHGMP();
		if (OCNJFKELEBI.TryGetValue(EGKGCKCLHHJ, out var value) && value.TryGetValue(JJDBINEHHEK, out var value2))
		{
			return LKPKEOCIFAI.AAOENJNEJFK.GetDataById(value2);
		}
		return null;
	}

	public string MLCPPCMGLPD()
	{
		if (CJMKOOAOHJF == 0)
		{
			return "Icon_ES_Training_Num_None";
		}
		return "Icon_ES_Training_Num_" + CJMKOOAOHJF.ToString("D2");
	}

	private void PMLDIIGMKLI()
	{
		foreach (GGKNNFIEMNN item in LKPKEOCIFAI.CAIBGPKMLNG.GetList())
		{
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.ENPFPEFDJMK(item.AKLDKDNDKIP), BKHBIFFNAIN, 0u, BPKBEEDKILM: false, item);
		}
		foreach (EKJCPJOEHML item2 in LKPKEOCIFAI.JDPKBNDMLCP.GetList())
		{
			foreach (CMEANPILAEG item3 in PIFAFIEPHFI(item2.IHCHOJFOAAJ))
			{
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.EOAKKLMDILN(item2.IHCHOJFOAAJ, item3.IHCHOJFOAAJ), MOFLNKJDMPA, 0u, BPKBEEDKILM: false, item3);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESHandbookInternalRedRoot/ESHandbook_Data_Root", KOGHCJIHJBM);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESHandbookInternalRedRoot/ESHandbook_Skin_Root", OGOOAGMMFCM);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESHandbookInternalRedRoot/ESHandbook_Gun_Root", ENDJBAMKCEK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestWeeklyTab", JHHNMHDOANG);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestWeeklyTab/ProgressReward", BJDDGMGGNMH);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestSeasonTab", PBKKBCIJGBH);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestGunTab", LIADALJFOCE);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Science", BHPAKCJGNJM);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Science/StoreBuy", BEIJNABEKCB);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Science/StoreBuy/BuyTab", HIKEAMCOKMF);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Science/StoreExchange", LAEFAJCCIHL);
	}

	public bool DCFNGDNGEHF()
	{
		if (!LNHKANLMMFL())
		{
			return false;
		}
		AMONOMMLEJI aMONOMMLEJI = LABKOPFMKLN;
		if (aMONOMMLEJI == null)
		{
			return false;
		}
		for (uint num = 1u; num <= FHBNFMCDNFB.Count; num++)
		{
			if (!DMDBECJICJJ(BPLAIKECKJD: true, num))
			{
				return true;
			}
			if (JDGMFANNKDN != INCOCGJCMFI.Base && JDGMFANNKDN != INCOCGJCMFI.None && !DMDBECJICJJ(BPLAIKECKJD: false, num))
			{
				return true;
			}
		}
		if (FHBNFMCDNFB.Count >= aMONOMMLEJI.BNMOFKOHMOO && NEPIGKEELMD / aMONOMMLEJI.HNJKBGPGMCB >= 1)
		{
			return true;
		}
		return false;
	}

	private static int FDILKJPDBCJ(RepeatedField<JIBNNNKHFIB> NFKHNKCGMMP)
	{
		if (NFKHNKCGMMP == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			JIBNNNKHFIB jIBNNNKHFIB = NFKHNKCGMMP[i];
			if (jIBNNNKHFIB == null || jIBNNNKHFIB.BBIPLPPPFFN == null || jIBNNNKHFIB.BBIPLPPPFFN.PLOJGEPEHHL == 0 || jIBNNNKHFIB.BBIPLPPPFFN.LPPNHNIELOA == 0)
			{
				num++;
			}
		}
		return num;
	}

	private static uint OADBFLLIAKH()
	{
		MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(23L, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0u;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint result = 0u;
		long num2 = long.MaxValue;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item);
			if (dataById2 != null)
			{
				if (dataById2.PJGLDKEOBNI <= num && (dataById2.DPNEGCDHJHI <= 0 || num < dataById2.DPNEGCDHJHI))
				{
					return item;
				}
				if (dataById2.PJGLDKEOBNI > num && dataById2.PJGLDKEOBNI < num2)
				{
					num2 = dataById2.PJGLDKEOBNI;
					result = item;
				}
			}
		}
		return result;
	}

	public bool NAJEJFKNOED()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.TradeDepart, AECCNIIGOJK.UnlockShopSell);
	}

	public int FNMOHIGFMKN(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP)
	{
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null || gDHAKPPDOJN.OKPIFHHGFAN == null || gDHAKPPDOJN.OKPIFHHGFAN.PLOJGEPEHHL == 0)
		{
			return 0;
		}
		NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.OKPIFHHGFAN;
		PAJJGBBFOKH dataById = LKPKEOCIFAI.DDDOJDMMGOJ.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
		if (dataById == null)
		{
			return 0;
		}
		EBDDOFJKHPB dataById2 = LKPKEOCIFAI.GNMJOEHAKCA.GetDataById(dataById.BAPHFBHMPFA);
		if (dataById2 != null && dataById2.IBCKNHDOMOB != null && dataById2.IBCKNHDOMOB.ContainsKey((int)EFKLPICPEEE))
		{
			return dataById2.IBCKNHDOMOB[(int)EFKLPICPEEE];
		}
		return 0;
	}

	public static AOHIOLJFJNL OLJNDIAADPP(uint NLNIODAMACF, int PNHEMMHBIFO)
	{
		MAKNBBCPLMP dataById = LKPKEOCIFAI.LJAFJDAHGJK.GetDataById(NLNIODAMACF);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			AOHIOLJFJNL dataById2 = LKPKEOCIFAI.GBDNILCIOGC.GetDataById(num);
			if (dataById2 != null && dataById2.OBPDJBNFOKI.Count >= 2)
			{
				int num2 = dataById2.OBPDJBNFOKI[0];
				int num3 = dataById2.OBPDJBNFOKI[1];
				if (PNHEMMHBIFO >= num2 && PNHEMMHBIFO <= num3)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	private bool KOPJNPCNDOE()
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.KCAPEDKFILA;
		if (num != 0)
		{
			return Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(num);
		}
		return true;
	}

	public PHOLGLFPJLJ JHKGMPMLCAI(uint DLKLLFNPLPL)
	{
		DKBDGNKMHPL CS_0024_003C_003E8__locals3 = new DKBDGNKMHPL();
		CS_0024_003C_003E8__locals3.actionId = DLKLLFNPLPL;
		FLBDFPNCIFI dataById = LKPKEOCIFAI.NGIJFJJIBCI.GetDataById(CS_0024_003C_003E8__locals3.actionId, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		return JNFHFKHBFNE(dataById.DJGPNFNMKKD).PGKHFAIIAJA.Find((PHOLGLFPJLJ action) => action.PLICOCCGIGE == CS_0024_003C_003E8__locals3.actionId);
	}

	private void LIFLKBOAPBN()
	{
		KKODEPNADAE = new EGPMCHJIOEE();
		BFFDDPIMCPH.Clear();
		KPFHANBKGAI = null;
	}

	private static int CJEBNANDBPB(KHCACHCHBKD ACCGGGPIHAM, KHCACHCHBKD FMDHHEJLPML)
	{
		return FBEOIDDBBEE(ACCGGGPIHAM.DLKKBCBFDIO, FMDHHEJLPML.DLKKBCBFDIO);
	}

	public static void KOIDBCIOKCD(List<uint> BFPPAFHLKIA)
	{
		if (BFPPAFHLKIA == null)
		{
			return;
		}
		BFPPAFHLKIA.Clear();
		LKPKEOCIFAI.GEMJPDLAIME.ForcePreLoadAll();
		List<LKMMKJBBGOL> list = LKPKEOCIFAI.GEMJPDLAIME.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LKMMKJBBGOL lKMMKJBBGOL = list.get_Item(i);
			if (lKMMKJBBGOL != null && lKMMKJBBGOL.IHCHOJFOAAJ != 0 && LGAEPMNJFNC(lKMMKJBBGOL.IHCHOJFOAAJ))
			{
				BFPPAFHLKIA.Add(lKMMKJBBGOL.IHCHOJFOAAJ);
			}
		}
	}

	private void FAHIFNGDNJA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DBDLBIEMLOH>(AFKDMDMGOAJ.MsgScDarkovSetShowTime, LLLBKCNJFPF);
	}

	public KCMLJBAPMNI DLFIMGGFGFO(uint JBNLGMDCFFI, uint PAPNJOHELJJ)
	{
		foreach (ICBLPFMDILP item in DOBBAMGDGAL())
		{
			if (item.LIBJHDKCLGM.IHCHOJFOAAJ != JBNLGMDCFFI)
			{
				continue;
			}
			foreach (KCMLJBAPMNI item2 in item.CLHLBNJCDHJ)
			{
				if (item2.LIBJHDKCLGM.IHCHOJFOAAJ == PAPNJOHELJJ)
				{
					return item2;
				}
			}
		}
		return null;
	}

	private List<int> DBOJPAIHBEB(int INBEPFFJIJG)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < DBHFPEFLLHG.Count; i++)
		{
			if (list.Count >= INBEPFFJIJG)
			{
				break;
			}
			if (DBHFPEFLLHG[i].BBIPLPPPFFN == null || DBHFPEFLLHG[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || DBHFPEFLLHG[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public string MFOCMMHCBEA()
	{
		if (NGAMFJNPIPD == 0)
		{
			return "Icon_ES_Training_Num_None";
		}
		return "Icon_ES_Training_Num_" + NGAMFJNPIPD.ToString("D2");
	}

	public static uint COBDJMDLOJK(DDLLACOCJJM BBOFCFIEBEK, NJEDNGHNLKB OIAPNLFMIFI)
	{
		AKPIIEGOPBJ dataById = LKPKEOCIFAI.COHHGPNEFGO.GetDataById((uint)BBOFCFIEBEK);
		if (dataById == null)
		{
			return 0u;
		}
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return 0u;
		}
		CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById2 == null)
		{
			return 0u;
		}
		uint num = dataById2.EJCFNCOGHOE;
		double num2 = (double)dataById.MMPFNFILIOF / 1000.0;
		double num3 = dataById2.CHHIFEHHAJM;
		if (dataById2.GFEEDLACBNG != 0)
		{
			num3 = (double)num + ((double)dataById2.CHHIFEHHAJM - (double)num) * (double)OIAPNLFMIFI.JDCCMEEPBMJ() / (double)dataById2.GFEEDLACBNG;
		}
		if (dataById2.GJFCJGGJDFM != 0)
		{
			int num4 = ((OIAPNLFMIFI.NJDLDFPBDAJ != null) ? OIAPNLFMIFI.NJDLDFPBDAJ.MIHBFNAANKJ : 0);
			num3 = (double)num + ((double)dataById2.CHHIFEHHAJM - (double)num) * (double)(dataById2.GJFCJGGJDFM - num4) / (double)dataById2.GJFCJGGJDFM;
		}
		float num5 = (float)Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM(OBPBFIJDEHI.ItemSalePriceBoostRatio) / 1000f;
		double num6 = num3 * num2 * (double)num5;
		if (num6 > 0.0 && num6 < 1.0)
		{
			num6 = 1.0;
		}
		if (OIAPNLFMIFI.NMKNFHAPBBA != null && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
		{
			CMEANPILAEG dataById3 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0]);
			if (dataById3 != null)
			{
				double num7 = (double)dataById3.CHHIFEHHAJM * num2 * (double)num5;
				if (num7 > 0.0 && num7 < 1.0)
				{
					num7 = 1.0;
				}
				num6 += num7;
			}
		}
		return (uint)num6;
	}

	private static bool DJOAEJNDEEK(uint OHIMDGMPGPH)
	{
		CEAAHNFMJNH CS_0024_003C_003E8__locals2 = new CEAAHNFMJNH();
		CS_0024_003C_003E8__locals2.typeId = OHIMDGMPGPH;
		return EPLFPHMMFAL(318, (uint cfgId) => BOKNLDMMOML(cfgId, CS_0024_003C_003E8__locals2.typeId));
	}

	public static void BOFKIEFCKOD()
	{
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Formation");
	}

	private static void MCGFHAHPJIC(LFDFIFBFDOJ DMLAAAJAFLL, List<uint> PLDNADKNAIA)
	{
		GCCJCJCMNEM(DMLAAAJAFLL, MJIACLPNHCI: false, PLDNADKNAIA);
	}

	private void KFGNNBJPOGL(OAFKABBLHJP PDOJHIHOJKC)
	{
		MOMMBKHJCOP.LDGIGHCJCIM = PDOJHIHOJKC.LDGIGHCJCIM;
	}

	private unsafe void BOGGBGMEAAC()
	{
		IOFIKJEOKMP.Clear();
		NBKJEELCDOO dataById = LKPKEOCIFAI.EOKMMELMKFM.GetDataById(ACOMAGONNML);
		if (dataById == null)
		{
			return;
		}
		PLEBJIBEGFF dataById2 = LKPKEOCIFAI.GJHIFBKOPGP.GetDataById(dataById.ODAJFPAPPPK);
		if (dataById2 == null)
		{
			return;
		}
		LODHHNKPJDH dataById3 = LKPKEOCIFAI.DPPDHNLPJFO.GetDataById(dataById2.CNKCOOFDOBM);
		if (dataById3 == null)
		{
			return;
		}
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			GPIAEPLEIIB dataById4 = LKPKEOCIFAI.JOJDEBHCPEF.GetDataById(item);
			NJCKIIOFOJA nJCKIIOFOJA = new NJCKIIOFOJA
			{
				FFJNBOFAEKN = dataById4.EPGCFMFACNF
			};
			foreach (KeyValuePair<uint, uint> item2 in dataById4.EMPMEEGDDMO)
			{
				OIJFLKHENML dataById5 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.Key);
				if (dataById5 == null)
				{
					continue;
				}
				GPJHOIEDJGH dataById6 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById5.NLCEOGLCJCH);
				if (dataById6 != null)
				{
					if (dataById6.NAAFLGGJGPB)
					{
						nJCKIIOFOJA.LKGMHDMNONG.Add(Tuple.Create(item2.Key, item2.Value));
					}
					else
					{
						nJCKIIOFOJA.POCKFCPFDKL.Add(Tuple.Create(item2.Key, item2.Value));
					}
				}
			}
			nJCKIIOFOJA.LKGMHDMNONG.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
			nJCKIIOFOJA.POCKFCPFDKL.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
			IOFIKJEOKMP.Add(nJCKIIOFOJA);
		}
	}

	private static float FNOFDOFBMKM(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (!MGFEPLKMOAP(DMLAAAJAFLL, 0, out var AOFIBJHNADB))
		{
			return 0f;
		}
		if (!float.TryParse(AOFIBJHNADB, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0f;
		}
		return result;
	}

	public bool GOMGLAECLGF()
	{
		if (!GOMGLAECLGF(IDFNHLFDEMO.Normal))
		{
			return GOMGLAECLGF(IDFNHLFDEMO.Hard);
		}
		return true;
	}

	public long KKFNLCFCEFE()
	{
		return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(KDOELMBKJIM)?.DPNEGCDHJHI ?? 0;
	}

	public void DOMLCNCOEJG()
	{
		JDGMFANNKDN = INCOCGJCMFI.None;
		NEPIGKEELMD = 0u;
		PIDBENAKBBD = 0u;
		FHEJLCFIHKO = 0;
		FHBNFMCDNFB = new MapField<uint, INCOCGJCMFI>();
		LKIGHCGLHBM = 0u;
	}

	public Dictionary<uint, List<uint>> EPKJCGLALKO()
	{
		Dictionary<uint, List<uint>> dictionary = new Dictionary<uint, List<uint>>();
		List<LFIOCCOEFEO> list = BNPAIFLNOLA();
		for (int i = 0; i < list.Count; i++)
		{
			LFIOCCOEFEO lFIOCCOEFEO = list.get_Item(i);
			if (!dictionary.ContainsKey(lFIOCCOEFEO.BLMGEAEGHLC))
			{
				dictionary.set_Item(lFIOCCOEFEO.BLMGEAEGHLC, new List<uint>());
			}
			dictionary.get_Item(lFIOCCOEFEO.BLMGEAEGHLC).Add(lFIOCCOEFEO.DMPHBCMIKDG);
		}
		return dictionary;
	}

	[CompilerGenerated]
	private void MOMFKJICOJH(object BPHHALPPCME)
	{
		GMJODIAMIKG();
	}

	private void OOGDNOJKMNP(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		JJKOMGEJBJN.Clear();
		if (BPNAMLNEDMJ.CHFCNCABMBO == null || BPNAMLNEDMJ.CHFCNCABMBO.OLDCFFCHHMK == null || BPNAMLNEDMJ.CHFCNCABMBO.OLDCFFCHHMK.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, DAPOMGMJBBA.PDEOCJAHAOK.KGBKFMDOFCC> item in BPNAMLNEDMJ.CHFCNCABMBO.OLDCFFCHHMK)
		{
			uint key = item.Key;
			DAPOMGMJBBA.PDEOCJAHAOK.KGBKFMDOFCC value = item.Value;
			if (!JJKOMGEJBJN.TryGetValue(key, out var value2))
			{
				value2 = new Dictionary<uint, uint>();
				JJKOMGEJBJN.set_Item(key, value2);
			}
			foreach (KeyValuePair<uint, uint> item2 in value.DOAODKCFNLN)
			{
				uint key2 = item2.Key;
				uint value3 = item2.Value;
				value2.set_Item(key2, value3);
			}
		}
	}

	public bool FKNIONPPBME(uint DHIALHLNLFH)
	{
		return FEILMHJHAGD == DHIALHLNLFH;
	}

	public void FPBGBBLLDMO(uint ACOMAGONNML, uint DLKLLFNPLPL, IEnumerable<ESEndgameProtocolSelectionData> KIBAJBJAOOC)
	{
		if (DLKLLFNPLPL != 0)
		{
			ESEndgameSeasonLocalState eSEndgameSeasonLocalState = GAHCALHCGHH(ACOMAGONNML);
			ESEndgameActionLocalState eSEndgameActionLocalState = CAIKKLMBIOG(eSEndgameSeasonLocalState, DLKLLFNPLPL);
			if (eSEndgameActionLocalState == null)
			{
				eSEndgameActionLocalState = new ESEndgameActionLocalState
				{
					ActionId = DLKLLFNPLPL
				};
				eSEndgameSeasonLocalState.ActionStates.Add(eSEndgameActionLocalState);
			}
			eSEndgameActionLocalState.ProtocolSelections = LCOMBKEKGLE.LHGJKIFJPPG(KIBAJBJAOOC);
			ANDKGFIBEDP(eSEndgameSeasonLocalState);
		}
	}

	public bool GNPFAHIBKON(uint EICKOKPLAJM)
	{
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById?.EFFEMOKMGEH == null)
		{
			return false;
		}
		return ((IFNJPNDEELF != null) ? IFNJPNDEELF.Count : 0) == dataById.EFFEMOKMGEH.Count;
	}

	private void PFAPLGBDJHM(CODPFJBHMBH BPNAMLNEDMJ)
	{
		NEPIGKEELMD = BPNAMLNEDMJ.LDGIGHCJCIM;
		Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
	}

	public static float PAODLGIBDEG(KPNIDJECOML EFKLPICPEEE, int IMBDBDFDNLH)
	{
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById((long)EFKLPICPEEE);
		float result = PAODLGIBDEG(dataById, IMBDBDFDNLH, out var NDPOONIEMHK);
		if (NDPOONIEMHK != null)
		{
			return float.Parse(result.ToString($"F{NDPOONIEMHK.DKKBDOGNOON}"));
		}
		if (dataById.PODMOKGJGJN == 3)
		{
			return float.Parse(result.ToString());
		}
		return result;
	}

	public static int FMFEJKHHCAE(uint EICKOKPLAJM, KPNIDJECOML OLLFOONEOBL, uint DNMCDPDMKCM)
	{
		(KPNIDJECOML, Func<AFNLIALJFKH, uint>)[] fPDBAKAJCPC = LKPOBPIDKMI.FPDBAKAJCPC;
		if (FLHGAJAMAMA.Count == 0)
		{
			for (int i = 0; i < fPDBAKAJCPC.Length; i++)
			{
				FLHGAJAMAMA.set_Item((int)fPDBAKAJCPC[i].Item1, i);
			}
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM);
		if (dataById == null || !FLHGAJAMAMA.ContainsKey((int)OLLFOONEOBL))
		{
			return 0;
		}
		int num = FLHGAJAMAMA.get_Item((int)OLLFOONEOBL);
		if (num < 0 || num >= fPDBAKAJCPC.Length)
		{
			return 0;
		}
		int num2 = (int)fPDBAKAJCPC[num].Item2(dataById);
		CKDBDGAELKE dataById2 = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById2 != null && dataById2.PGGNNAMKGGK != 0)
		{
			IKFLEBEDLEM dataById3 = LKPKEOCIFAI.CFPPKNKGMPM.GetDataById(dataById2.PGGNNAMKGGK);
			if (dataById3 != null && dataById3.CLFEOJOAPDG != null && dataById3.CLFEOJOAPDG.TryGetValue((int)OLLFOONEOBL, out var value))
			{
				num2 += value;
			}
		}
		OMMCFKCOEDG dataById4 = LKPKEOCIFAI.LMDKGGNJGKN.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById4?.BJHIGAPDGBP != null)
		{
			for (int j = 0; j < dataById4.BJHIGAPDGBP.Count; j++)
			{
				LEEEKGHLBBM dataById5 = LKPKEOCIFAI.AOOPPGKFMBD.GetDataById(dataById4.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById5 != null && dataById5.CBLHHMLLKCE <= DNMCDPDMKCM && dataById5.POBPCNJCEME != null && dataById5.POBPCNJCEME.TryGetValue((uint)OLLFOONEOBL, out var value2))
				{
					num2 += (int)value2;
				}
			}
		}
		return num2;
	}

	public uint BILHNMNPLDC()
	{
		CJMKOOAOHJF = (uint)PGCDLFJOLEL.OOCOIBFDPPE("ESTutorialLevel");
		return CJMKOOAOHJF;
	}

	public bool BMDGFLHODPP(NJEDNGHNLKB JFAPFGPBLIB)
	{
		if (JFAPFGPBLIB == null || JFAPFGPBLIB.LPPNHNIELOA == 0 || JFAPFGPBLIB.PLOJGEPEHHL == 0)
		{
			return false;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(JFAPFGPBLIB.LPPNHNIELOA);
		if (dataById == null || dataById.GFEEDLACBNG == 0 || !dataById.GAFOOCCLNFN)
		{
			return false;
		}
		return JFAPFGPBLIB.MNJKNNPKNOP();
	}

	public static void CMKJPOAHDPB(Dictionary<int, int> IKFIGPANENK, List<ELKIKLMPENG> IHGGDAAAJIO)
	{
		if (IKFIGPANENK == null || IHGGDAAAJIO == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in IKFIGPANENK)
		{
			ALJEEHMLBKB dataById = LKPKEOCIFAI.OGGODCNPFGP.GetDataById((uint)item.Key, ignoreEmpty: true);
			if (dataById != null)
			{
				IHGGDAAAJIO.Add(new ELKIKLMPENG
				{
					DLKKBCBFDIO = dataById,
					AHJPDMPGKDO = item.Key,
					DNKINNAGKKE = item.Value
				});
			}
		}
		IHGGDAAAJIO.Sort(LEIKCHBNEDI);
	}

	public bool ICJANJDHNDM(uint PBKALMJHNED)
	{
		if (PBKALMJHNED != 0 && JKAJJJEJAKC != null)
		{
			return JKAJJJEJAKC.FGJEIPOIONN.Contains(PBKALMJHNED);
		}
		return false;
	}

	public bool CBADMFMKBPF()
	{
		LKPKEOCIFAI.AAOENJNEJFK.ForcePreLoadAll();
		foreach (GGKCKLIDHPP item in LKPKEOCIFAI.AAOENJNEJFK.GetList())
		{
			switch (ELJEGNEHKJD(item.EBJPGAIJMPF))
			{
			case IHCDJNCOPJI.CanEnable:
				return true;
			case IHCDJNCOPJI.CanUpgrade:
				return true;
			}
		}
		return false;
	}

	public static void EENILIIHNFG(NJEDNGHNLKB JFAPFGPBLIB, Dictionary<int, int> IHGGDAAAJIO)
	{
		if (JFAPFGPBLIB == null || IHGGDAAAJIO == null || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.PJHHGGHMJHD(JFAPFGPBLIB.MEGFONCMLPG, out var GLMHFKJLMDP);
		if (GLMHFKJLMDP == 0)
		{
			return;
		}
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN?.PPBLDKLONID == null)
		{
			return;
		}
		for (int i = 0; i < gDHAKPPDOJN.PPBLDKLONID.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.PPBLDKLONID[i];
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
			{
				continue;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById == null || dataById.ABPPMKJLBDD == 0)
			{
				continue;
			}
			FEFLNFPDAKK dataById2 = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.ABPPMKJLBDD, ignoreEmpty: true);
			if (dataById2?.CLFEOJOAPDG == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in dataById2.CLFEOJOAPDG)
			{
				IHGGDAAAJIO.TryGetValue(item.Key, out var value);
				IHGGDAAAJIO.set_Item(item.Key, value + item.Value);
			}
		}
	}

	public static bool APAEGMADBDC(uint EICKOKPLAJM)
	{
		if (!ICGJCKLCPBC(EICKOKPLAJM))
		{
			return false;
		}
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		uint num = ((nJEDNGHNLKB?.PEHCALJNMGF != null) ? nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE : 0u);
		return HPONNJLIEOG(EICKOKPLAJM, num + 1);
	}

	public void NHABFPCCDOO(uint EONGALBBLOO, int INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GECFKLDPECC gECFKLDPECC = new GECFKLDPECC
		{
			NLFJFHKMJDB = 1u
		};
		gECFKLDPECC.OKACMDJOLGO.Add(EONGALBBLOO, INBEPFFJIJG);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gECFKLDPECC, JJKNCOLEFOO);
	}

	public bool JJMPEJPHEAC(uint DHIALHLNLFH, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = HOMJKCMHFCE.OEFJKLGKDEC(2020010);
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(DHIALHLNLFH);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.KOLJLNPNGCI > GFBACICECDP)
		{
			MOCNOCHBIGD = HOMJKCMHFCE.OEFJKLGKDEC(2026019, dataById.KOLJLNPNGCI);
			return false;
		}
		if (dataById.AKCFCEBEBLD != 1)
		{
			return true;
		}
		LFFFNDMKMHG lFFFNDMKMHG = LBKIEKEGODH.DKLNOPHLLNM(DHIALHLNLFH, GFBACICECDP);
		if (lFFFNDMKMHG == null)
		{
			return false;
		}
		foreach (uint item in lFFFNDMKMHG.JGGPDFPGMML)
		{
			if (NNLPNAOJDOJ(JNILJMMOFNG(item)))
			{
				return true;
			}
		}
		return false;
	}

	public static uint EFLHGEEMCOH()
	{
		return LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM;
	}

	public static void ACPJDBGBKKN(Dictionary<int, int> IHGGDAAAJIO, IList<int> LJPPCHPGGJF, IList<int> MHJJIJFELHB)
	{
		if (IHGGDAAAJIO == null || LJPPCHPGGJF == null)
		{
			return;
		}
		for (int i = 0; i < LJPPCHPGGJF.Count; i++)
		{
			int key = LJPPCHPGGJF.get_Item(i);
			int num = ((MHJJIJFELHB != null && i < MHJJIJFELHB.Count) ? MHJJIJFELHB.get_Item(i) : 0);
			if (IHGGDAAAJIO.ContainsKey(key))
			{
				IHGGDAAAJIO.get_Item(key) += num;
			}
			else
			{
				IHGGDAAAJIO.set_Item(key, num);
			}
		}
	}

	public uint KGAGPANAILB(uint DAEFBIGCMIH, uint FMAOJIAPFAH)
	{
		DKMPKMOLOMC dataById = LKPKEOCIFAI.OEHMFIDAAKN.GetDataById(FMAOJIAPFAH, ignoreEmpty: true);
		if (dataById == null || dataById.KOLJLNPNGCI.Count == 0)
		{
			return 0u;
		}
		KLOPPJPPCHB kLOPPJPPCHB = KDKHHCLDEGE();
		if (kLOPPJPPCHB == null)
		{
			return 0u;
		}
		int num = 0;
		if (DAEFBIGCMIH == kLOPPJPPCHB.MKHDEPGKBNM)
		{
			num = 1;
		}
		else if (DAEFBIGCMIH == kLOPPJPPCHB.FLCEOPPHIDF)
		{
			num = 2;
		}
		if (num >= dataById.KOLJLNPNGCI.Count)
		{
			return 0u;
		}
		return dataById.KOLJLNPNGCI[num];
	}

	private void KNIFFEKLBLD(MIDKPFIDIFE BPNAMLNEDMJ)
	{
		foreach (BKBMMNHAGGG item in BPNAMLNEDMJ.PNGPILPPAPC)
		{
			if (item.JNEKBOOAMMN == IIMIJKPMDCF.PlayerStorage)
			{
				HPEGFJANGJD = item.HOHEIBLEKPC.CGEIPFNNNGC;
			}
			if (item.JNEKBOOAMMN == IIMIJKPMDCF.PlayerBag)
			{
				DBHFPEFLLHG = item.HOHEIBLEKPC.CGEIPFNNNGC;
			}
			if (item.JNEKBOOAMMN == IIMIJKPMDCF.PlayerAttachmentStorage)
			{
				BHKAGMELBKC = item.HOHEIBLEKPC.CGEIPFNNNGC;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43003u, null);
	}

	public List<NLMBNNKCAJH> PEDEECDGIAE(uint BPEDAFCKGKL, long AJFDAILEEDK, out long NPGNEPCLDJB)
	{
		List<NLMBNNKCAJH> list = new List<NLMBNNKCAJH>();
		LALCKIIAJOK dataById = LKPKEOCIFAI.GOCFKNLKICP.GetDataById(BPEDAFCKGKL, ignoreEmpty: true);
		if (dataById == null)
		{
			NPGNEPCLDJB = 0L;
			return list;
		}
		foreach (uint item in dataById.IMEGLDFKOOA)
		{
			NLMBNNKCAJH nLMBNNKCAJH = NMMGNCPCNAG(item);
			if (nLMBNNKCAJH != null)
			{
				list.Add(nLMBNNKCAJH);
			}
		}
		return LCOMBKEKGLE.LBFMGEAPNDF(list, AJFDAILEEDK, out NPGNEPCLDJB);
	}

	public uint BNKPJHNHEGJ(uint PAPNJOHELJJ)
	{
		return FMCLGMHBNGJ(GDFEHAAFFIP.JLADLNFPNMA.SideQuest, PAPNJOHELJJ);
	}

	public void GCIEDKHIALE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CDKPOFNNLJB dKMPBDOFJNA = new CDKPOFNNLJB();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private bool JCKNDHCJPBN(GDHAKPPDOJN CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN != null && CBJNHMPKKCN.OMPKIALFHKL != 0)
		{
			return CBJNHMPKKCN.PCPFALMGEFF;
		}
		return false;
	}

	public unsafe static uint HEGFHAEKGFA(uint EICKOKPLAJM)
	{
		//IL_0003: Invalid comparison between I4 and Unknown
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_000c: Invalid comparison between Unknown and F4
		//IL_0048: Invalid comparison between Unknown and I8
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015->IL0048: Incompatible stack heights: 0 vs 1
		//IL_0046->IL0046: Incompatible stack heights: 5 vs 0
		long num;
		if (4 == (int)/*Error near IL_0001: ldloca 43 (out-of-bounds)*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (!((float)/*Error near IL_000e: Stack underflow*/ < 0.00015935063f))
			{
				if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error near IL_0024: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
				{
					if ((int)/*Error near IL_0015: Stack underflow*/ < 4)
					{
						_ = 5;
						_ = null;
						/*Error near IL_0017: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
					goto IL_0048;
				}
				*(_003F*)(nint)/*Error near IL_0034: Stack underflow*/ = /*Error near IL_0034: Stack underflow*/;
				_ = /*Error near IL_0036: Stack underflow*/% /*Error near IL_0034: Stack underflow*/;
				_ = 7;
				_ = 6214177071082388277L;
				_ = 7;
				_ = 840512306;
			}
			num = (long)/*Error near IL_0048: Stack underflow*/;
		}
		else
		{
			if ((int)/*Error near IL_0047: Stack underflow*/ < 3)
			{
				/*Error: Invalid branch target*/;
			}
			num = (long)/*Error near IL_0048: Stack underflow*/;
		}
		goto IL_0048;
		IL_0048:
		if ((long)/*Error near IL_004d: Stack underflow*/ <= num)
		{
			/*Error: Invalid branch target*/;
		}
		return (uint)/*Error near IL_004e: Stack underflow*/;
	}

	private void LOEKLEPCMJD(DLGMEOIEEDO BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.KPHCPDGPJBC != KDOELMBKJIM)
		{
			return;
		}
		FHEJLCFIHKO = FHBNFMCDNFB.Count;
		LKIGHCGLHBM = BPNAMLNEDMJ.JOGOJKHFGPD;
		PIDBENAKBBD = NEPIGKEELMD;
		NEPIGKEELMD = BPNAMLNEDMJ.LDGIGHCJCIM;
		foreach (uint item in BPNAMLNEDMJ.FFKCGDEGCHJ)
		{
			if (!FHBNFMCDNFB.ContainsKey(item))
			{
				FHBNFMCDNFB[item] = INCOCGJCMFI.None;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1151u, this, FHEJLCFIHKO);
	}

	private int BEGHBAMPLDM(AECCNIIGOJK OMDPMFDBGBO, int MDCAKFABPFM)
	{
		int num = KEENIBCKMPG(OMDPMFDBGBO);
		if (num >= MDCAKFABPFM)
		{
			return 0;
		}
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0;
		}
		List<(uint, int)> list = new List<(uint, int)>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.GFGAGCCCFNG != 4 || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			int num2 = 0;
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == (uint)OMDPMFDBGBO)
				{
					num2 += dataById4.DGHEHAMJDCI;
				}
			}
			if (num2 != 0)
			{
				list.Add((dataById2.JJDBINEHHEK, num2));
			}
		}
		list.Sort(((uint level, int increase) a, (uint level, int increase) b) => a.level.CompareTo(b.level));
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			num += list.get_Item(num3).Item2;
			if (num >= MDCAKFABPFM)
			{
				return (int)list.get_Item(num3).Item1;
			}
		}
		if (list.Count <= 0)
		{
			return 0;
		}
		return (int)list.get_Item(list.Count - 1).Item1;
	}

	private int MOFLNKJDMPA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is CMEANPILAEG cMEANPILAEG))
		{
			return 0;
		}
		if (!DBOIDFOHEGI(cMEANPILAEG.IHCHOJFOAAJ))
		{
			return 0;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("DarkovHandbookItem_{0}", cMEANPILAEG.IHCHOJFOAAJ) == 1)
		{
			return 0;
		}
		return 1;
	}

	public NJEDNGHNLKB IDECKPPHHHJ(NJEDNGHNLKB JGFLCECCBDD, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		if (JGFLCECCBDD == null || MJBCLIGOCKL == null)
		{
			return null;
		}
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			GDHAKPPDOJN value = item.Value;
			if (value?.ACIDBBLGGGK == null)
			{
				continue;
			}
			for (int i = 0; i < value.ACIDBBLGGGK.Count; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB = value.ACIDBBLGGGK[i];
				if (nJEDNGHNLKB?.PEHCALJNMGF?.AMOLAHHJGOH == null)
				{
					continue;
				}
				RepeatedField<PDGMKLNKBLL> repeatedField = nJEDNGHNLKB.PEHCALJNMGF.AMOLAHHJGOH;
				for (int j = 0; j < repeatedField.Count; j++)
				{
					NJEDNGHNLKB nJEDNGHNLKB2 = repeatedField[j]?.IMCLALOFABK;
					if (nJEDNGHNLKB2 != null && (nJEDNGHNLKB2 == JGFLCECCBDD || (JGFLCECCBDD.MEGFONCMLPG != 0L && nJEDNGHNLKB2.MEGFONCMLPG == JGFLCECCBDD.MEGFONCMLPG)))
					{
						GLMHFKJLMDP = value.OMPKIALFHKL;
						return nJEDNGHNLKB;
					}
				}
			}
		}
		return null;
	}

	public int HFMGFOPCGAN()
	{
		return FDILKJPDBCJ(DBHFPEFLLHG) + FDILKJPDBCJ(HPEGFJANGJD);
	}

	public uint MBEJHPOHMJI(uint EGKGCKCLHHJ)
	{
		LPPDEBKHGMP();
		if (OCNJFKELEBI.TryGetValue(EGKGCKCLHHJ, out var value))
		{
			uint num = 0u;
			{
				foreach (uint key in value.Keys)
				{
					if (key > num)
					{
						num = key;
					}
				}
				return num;
			}
		}
		return 0u;
	}

	public bool GOMGLAECLGF(uint BOMMPOGHGMC)
	{
		if (BOMMPOGHGMC == 0)
		{
			return false;
		}
		foreach (LLBHOPHKGKI item in IFFCOCGLIKG(BOMMPOGHGMC))
		{
			if (item != null && item.NCJEBBJBGDG != 0 && Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovEndGame, item.NCJEBBJBGDG) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	private void BDIBGFNDBOP()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMBIAILLAHN>(AFKDMDMGOAJ.MsgScDarkovSeasonTalentEnable, GFEEBLCMOGM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KIOJMDPKADA>(AFKDMDMGOAJ.MsgScDarkovSeasonTalentReset, EGOMDIPNPHC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NKFIILJOLHB>(AFKDMDMGOAJ.MsgScDarkovGetTalentInfo, GHOJGPPFKNG);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Talent", JOPBIPANGKH);
	}

	public void IJCHMLNINLL()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("ESEndgameActionDeclarationViewed", 1);
	}

	private static int PCNGICBDDIL(NJEDNGHNLKB OIAPNLFMIFI, uint NJHEHDGKPHI, KPNIDJECOML EFKLPICPEEE)
	{
		if (!ACEFIFCAKAN(OIAPNLFMIFI, out var KLMJCDOJJGP))
		{
			return 10000;
		}
		return EBKBOJBMFAJ(MKBILNNBFLD(NJHEHDGKPHI, KLMJCDOJJGP)?.KNDCNDBDGCM, EFKLPICPEEE);
	}

	public int NPAOEAOFLAK(uint PNNMKIICJPD, int HNKNKLJCIFN)
	{
		if (HNKNKLJCIFN <= 0)
		{
			return 0;
		}
		return HNKNKLJCIFN - KMBELCPKFHL(HJIDLMLOJGF.Bag, PNNMKIICJPD, HNKNKLJCIFN, HJIDLMLOJGF.None, 0u, HBGEGBEDIFP: false, null);
	}

	public void HIEEPMPIBJD()
	{
		APNBFCPJJOB = 0u;
		FJJENKLCIBG.Clear();
		GKNFLGMKJFM();
		MJBCLIGOCKL.Clear();
		JAMEIOCFMCH.Clear();
		MENPBJFENPL();
		EJILMCMOIKE();
		LIFLKBOAPBN();
		DKDNAAMCFDL();
		IDDAMDMEFFO();
		DOMLCNCOEJG();
		AKAPPNFHKEC();
		HJNNDKNDLLP();
		INEHIKICDAG();
		ENFICPLKPBP = 0u;
		ECACMPBHMNK();
		NNCINNIKPPH();
		OCMKKINFLFE = false;
		BNOADFLPGDH = false;
		IPKDEEPEKMI = false;
		JBMNFEPOEJD();
		PLNKADFPLOE.Clear();
	}

	public int FEAOCDEHOKE(int EFKLPICPEEE, ENBIDFHBFPL FGJJLGHOHLK)
	{
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in IBGHGNDLIEE)
		{
			uint key = item.Key;
			uint value = item.Value;
			GGKCKLIDHPP gGKCKLIDHPP = HIDCCMBLHGM(key, value);
			if (gGKCKLIDHPP == null || gGKCKLIDHPP.HFBGFMCKKFO != (uint)FGJJLGHOHLK || string.IsNullOrEmpty(gGKCKLIDHPP.ICMBLMOGINJ))
			{
				continue;
			}
			string[] array = gGKCKLIDHPP.ICMBLMOGINJ.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				uint num2 = uint.Parse(array2[0]);
				if (EFKLPICPEEE == num2)
				{
					num += int.Parse(array2[1]);
				}
			}
		}
		return num;
	}

	public uint AEJFFPJNPCN(uint DHIALHLNLFH, uint CNIAKPFKFJF = 1u)
	{
		uint num = 0u;
		foreach (GFPGADKMNJM item in LKPKEOCIFAI.HIDHLEPJIGK.GetList())
		{
			num += KFAHNIHDHOB(DHIALHLNLFH, item.IHCHOJFOAAJ, CNIAKPFKFJF);
		}
		return num;
	}

	public bool CLGBPJCBLPP()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.TradeDepart, AECCNIIGOJK.UnlockBlackMarket);
	}

	private void GONFJMBOGMD(NAOGMDCJBAI BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.KFADGNCMBGM != null)
		{
			if (MBCOBLOPKFF == null)
			{
				MBCOBLOPKFF = new EJAIBCHNOLL();
			}
			uint key = BPNAMLNEDMJ.KFADGNCMBGM.BLMGEAEGHLC;
			uint iMBDBDFDNLH = BPNAMLNEDMJ.KFADGNCMBGM.CBLHHMLLKCE;
			if (!MBCOBLOPKFF.ILJDJBABADG.ContainsKey(key))
			{
				MBCOBLOPKFF.ILJDJBABADG.Add(key, new EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD());
			}
			MBCOBLOPKFF.ILJDJBABADG[key].CBLHHMLLKCE = iMBDBDFDNLH;
			LPBMJHFBMLO();
		}
	}

	public static uint DNMPPLHLLNJ(NJEDNGHNLKB JFAPFGPBLIB)
	{
		uint GLMHFKJLMDP = 0u;
		if (JFAPFGPBLIB != null && Singleton<MHJIIPMGNOD>.Instance != null)
		{
			Singleton<MHJIIPMGNOD>.Instance.PJHHGGHMJHD(JFAPFGPBLIB.MEGFONCMLPG, out GLMHFKJLMDP);
		}
		return GLMHFKJLMDP;
	}

	public uint PMILOEKDMMM()
	{
		NGAMFJNPIPD = 0u;
		List<ICBLPFMDILP> list = DOBBAMGDGAL();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).ANCLLGMIGPE)
			{
				NGAMFJNPIPD++;
			}
		}
		return NGAMFJNPIPD;
	}

	public bool GCKAMHBDKMH(BGLFKCHOBNP FGFDEEDIBAO)
	{
		if (FGFDEEDIBAO == null)
		{
			return false;
		}
		bool num = FGFDEEDIBAO.OONONEFFMKM == 0L || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= FGFDEEDIBAO.OONONEFFMKM;
		bool flag = FGFDEEDIBAO.IAJFGBNONCO.Count == 0 || FGFDEEDIBAO.IAJFGBNONCO.TrueForAll((OIFKBPHABII c) => c.PIOLGGEOKDC);
		return num & flag;
	}

	public int KCINAPMMKFK(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP)
	{
		PLEGIPINOAN dataById = LKPKEOCIFAI.KNCIDPGPNNP.GetDataById(GLMHFKJLMDP);
		if (dataById != null && dataById.IBCKNHDOMOB != null && dataById.IBCKNHDOMOB.ContainsKey((int)EFKLPICPEEE))
		{
			return dataById.IBCKNHDOMOB[(int)EFKLPICPEEE];
		}
		return 0;
	}

	public static int LBGHGBKNGLC(uint HBOCKPNAHOP, uint EICKOKPLAJM)
	{
		if (HBOCKPNAHOP == 0 || EICKOKPLAJM == 0)
		{
			return -1;
		}
		CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(HBOCKPNAHOP, ignoreEmpty: true);
		if (dataById == null)
		{
			return -1;
		}
		bool flag = Singleton<MHJIIPMGNOD>.Instance != null && Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		int num = (flag ? NLFJOMJLAKP() : ICBGDMFOPCH());
		for (int i = 0; i < num; i++)
		{
			DBBJEGLKHPI dBBJEGLKHPI = (flag ? FFIMEKEICML(i) : OLDKLNCCHJC(i));
			if (dBBJEGLKHPI != null && dBBJEGLKHPI.JFDCJHCLCCB == dataById.NLCEOGLCJCH)
			{
				return i;
			}
		}
		return -1;
	}

	private static float PAODLGIBDEG(HEOKCNMKBJH JHHNMIIPFND, int IMBDBDFDNLH, out KNFGAKFOFMD NDPOONIEMHK)
	{
		NDPOONIEMHK = null;
		if (JHHNMIIPFND.BGBEDIHHILC != 0)
		{
			KCIDPLIPGAM dataById = LKPKEOCIFAI.CHMNIHHINMI.GetDataById(JHHNMIIPFND.BGBEDIHHILC);
			if (dataById == null)
			{
				return IMBDBDFDNLH;
			}
			int num = int.MaxValue;
			int num2 = Mathf.Abs(IMBDBDFDNLH);
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				KNFGAKFOFMD dataById2 = LKPKEOCIFAI.EDEOIMKPDOF.GetDataById(item);
				if (dataById2.LFCJNICELOF < num && num2 >= dataById2.LFCJNICELOF)
				{
					num = dataById2.LFCJNICELOF;
					NDPOONIEMHK = dataById2;
				}
			}
			if (NDPOONIEMHK != null)
			{
				float num3 = (float)(NDPOONIEMHK.NLEPJEHDPIN * (double)IMBDBDFDNLH);
				float num4 = Mathf.Pow(10f, NDPOONIEMHK.DKKBDOGNOON);
				num3 *= num4;
				if (NDPOONIEMHK.HOLGLJJKALN == 0)
				{
					num3 = Mathf.Floor(num3);
				}
				if (NDPOONIEMHK.HOLGLJJKALN == 1)
				{
					num3 = Mathf.Ceil(num3);
				}
				if (NDPOONIEMHK.HOLGLJJKALN == 2)
				{
					num3 = Mathf.Round(num3);
				}
				return num3 / num4;
			}
		}
		if (JHHNMIIPFND.PODMOKGJGJN == 3)
		{
			return (float)IMBDBDFDNLH / 1000f;
		}
		return IMBDBDFDNLH;
	}

	public bool JENHBCEPDHA()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.TradeDepart, AECCNIIGOJK.UnlockShopExchange);
	}

	public static DBBJEGLKHPI ACMMJKJJDCO(uint EICKOKPLAJM, int MFKPKHGPOCK)
	{
		if (Singleton<MHJIIPMGNOD>.Instance != null && Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM))
		{
			return FFIMEKEICML(MFKPKHGPOCK);
		}
		return OLDKLNCCHJC(MFKPKHGPOCK);
	}

	private void ECKBMFJLKIK(NJEDNGHNLKB OIAPNLFMIFI, uint MFKPKHGPOCK, IIMIJKPMDCF IHGGHEGNJIJ, IIMIJKPMDCF DIHACOOEGDL, uint FOCBHGIOMOO, FPMEMJGMAJF JJKNCOLEFOO = null, ulong KDPAHBCGJBA = 0uL)
	{
		if (OIAPNLFMIFI != null)
		{
			AIGIEGOJEOJ aIGIEGOJEOJ = new AIGIEGOJEOJ();
			uint GLMHFKJLMDP = 0u;
			if (IHGGHEGNJIJ == IIMIJKPMDCF.BulletBag)
			{
				BEMJNNJGAPI(OIAPNLFMIFI.MEGFONCMLPG, out GLMHFKJLMDP);
			}
			if (IHGGHEGNJIJ == IIMIJKPMDCF.ModBag)
			{
				GPALFHLABGM(OIAPNLFMIFI.MEGFONCMLPG, out GLMHFKJLMDP);
			}
			if (IHGGHEGNJIJ == IIMIJKPMDCF.ExclusiveWeaponBag && KDPAHBCGJBA != 0L)
			{
				PJHHGGHMJHD(KDPAHBCGJBA, out GLMHFKJLMDP);
			}
			int num = 0;
			NJEDNGHNLKB nJEDNGHNLKB = LBHFJAEFBBA(HDNKGOELKCG.get_Item(DIHACOOEGDL), FOCBHGIOMOO, 0u, out var _, 0uL);
			if (nJEDNGHNLKB != null)
			{
				num = nJEDNGHNLKB.PLOJGEPEHHL;
			}
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = IHGGHEGNJIJ,
				BJHIGAPDGBP = GLMHFKJLMDP,
				DMPHBCMIKDG = MFKPKHGPOCK,
				BBIPLPPPFFN = null
			};
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA2 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = DIHACOOEGDL,
				BJHIGAPDGBP = GLMHFKJLMDP,
				DMPHBCMIKDG = FOCBHGIOMOO,
				BBIPLPPPFFN = new NJEDNGHNLKB(OIAPNLFMIFI)
			};
			nHLDMJHKJBA2.BBIPLPPPFFN.PLOJGEPEHHL += num;
			if (IHGGHEGNJIJ == IIMIJKPMDCF.ExclusiveWeaponBag)
			{
				nHLDMJHKJBA.ALPBFMIOKNP = KDPAHBCGJBA;
			}
			aIGIEGOJEOJ.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
			{
				JIGEFNHJBBE = nHLDMJHKJBA,
				KHCFIGIJBHG = nHLDMJHKJBA2
			});
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aIGIEGOJEOJ, JJKNCOLEFOO);
		}
	}

	private bool JCCLMMJNFGD(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null || !DMLAAAJAFLL.KGLHBNLBMMA)
		{
			return false;
		}
		if (DMLAAAJAFLL.FOMFAONJJPG != null && DMLAAAJAFLL.FOMFAONJJPG.Count > 0 && !DMLAAAJAFLL.FOMFAONJJPG.Contains(IGPILHKFHDH))
		{
			return false;
		}
		return true;
	}

	public bool LNHKANLMMFL()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.CommonBattlepass))
		{
			return false;
		}
		if (KDOELMBKJIM == 0)
		{
			return false;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(KDOELMBKJIM);
		if (dataById == null)
		{
			return true;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (dataById.PJGLDKEOBNI > 0 && num < dataById.PJGLDKEOBNI)
		{
			return false;
		}
		if (dataById.DPNEGCDHJHI > 0 && num >= dataById.DPNEGCDHJHI)
		{
			return false;
		}
		return true;
	}

	public bool HOKCELLBIOB(uint AIHEPMBNIJA, uint MFKPKHGPOCK, uint MAHPLAAOBNC, uint CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (MAHPLAAOBNC == 0 || CCFNJIAIHMB == 0)
		{
			return false;
		}
		CCFNJIAIHMB = HMPDJKAFNBM(MAHPLAAOBNC, CCFNJIAIHMB);
		if (CCFNJIAIHMB == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005056));
			return false;
		}
		AECJGEGPCJB(MAHPLAAOBNC, CCFNJIAIHMB, AIHEPMBNIJA, MFKPKHGPOCK, JJKNCOLEFOO);
		return true;
	}

	public void AECJGEGPCJB(uint MAHPLAAOBNC, uint CDNEHIJFFOK, uint AIHEPMBNIJA, uint MFKPKHGPOCK, bool NGFAJNGIJAP, IList<BMJKLEPDHBI> LPAGBDHPLJP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (MAHPLAAOBNC == 0 || CDNEHIJFFOK == 0)
		{
			return;
		}
		FMEPHNJOJHB fMEPHNJOJHB = new FMEPHNJOJHB();
		fMEPHNJOJHB.FJCFHFDOOOA.Add(MAHPLAAOBNC, CDNEHIJFFOK);
		fMEPHNJOJHB.BLMGEAEGHLC = AIHEPMBNIJA;
		fMEPHNJOJHB.DMPHBCMIKDG = MFKPKHGPOCK;
		fMEPHNJOJHB.EKKPNEIPDPF = NGFAJNGIJAP;
		if (LPAGBDHPLJP != null)
		{
			for (int i = 0; i < LPAGBDHPLJP.Count; i++)
			{
				if (LPAGBDHPLJP.get_Item(i) != null)
				{
					fMEPHNJOJHB.OLDCFFCHHMK.Add(LPAGBDHPLJP.get_Item(i));
				}
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fMEPHNJOJHB, JJKNCOLEFOO);
	}

	public int OJLJBNJHAOD(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		int num = 0;
		if (eOICOPLMKAL != null)
		{
			num = eOICOPLMKAL.LLAAIHEOMDD;
		}
		if (num <= 0)
		{
			return 0;
		}
		int num2 = 0;
		foreach (OFILAKCDFLK item in Singleton<LOFJLNJOJHC>.Instance.OIFNDOOCJNP(GLMHFKJLMDP))
		{
			if (item.HBAJGBJBAAD <= num && !MFOJJCADFLK.FNGCCMMKDEK(item.LFBJLGIOOEE))
			{
				List<int> list = item.LFBJLGIOOEE.Split(':').Select(int.Parse).ToList();
				if (list.get_Item(0) == (uint)EFKLPICPEEE)
				{
					num2 += list.get_Item(1);
				}
			}
		}
		return num2;
	}

	public void HAMICPGNMGA(int JFDBEBMJNEE)
	{
		List<BGLFKCHOBNP> list = HPEKGLGNNMO();
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < list.Count)
		{
			NOJBALLCFDA = JFDBEBMJNEE;
		}
	}

	public uint GDDOJNIIHEH()
	{
		return GAHJAKLAMEO;
	}

	public bool BHMPNGPGICN(NJEDNGHNLKB OIAPNLFMIFI, int PNPNFAEBNEB = -1)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (JCMPNMEFOMK(OIAPNLFMIFI))
		{
			return false;
		}
		if (PNPNFAEBNEB < 0)
		{
			PNPNFAEBNEB = LPNOCCPNNDP();
		}
		return dataById.LLHOLOLDGHL <= PNPNFAEBNEB;
	}

	private bool HDNNKIIMNBP(int INBEPFFJIJG)
	{
		int i = 0;
		int num = 0;
		for (; i < FPGCLNKFNBB.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (FPGCLNKFNBB[i] == 0)
			{
				num++;
			}
			if (num >= INBEPFFJIJG)
			{
				return true;
			}
		}
		return false;
	}

	public static NJEDNGHNLKB FLMOFCJKOJJ(NJEDNGHNLKB JFAPFGPBLIB, int MFKPKHGPOCK)
	{
		if (JFAPFGPBLIB?.PEHCALJNMGF?.AMOLAHHJGOH == null)
		{
			return null;
		}
		RepeatedField<PDGMKLNKBLL> repeatedField = JFAPFGPBLIB.PEHCALJNMGF.AMOLAHHJGOH;
		if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= repeatedField.Count)
		{
			return null;
		}
		return repeatedField[MFKPKHGPOCK]?.IMCLALOFABK;
	}

	public void AILFBLLJDFL(uint PDOCBNHMHML, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JHEINFDKLAP dKMPBDOFJNA = new JHEINFDKLAP
		{
			KLEOLNBFPKC = PDOCBNHMHML
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void NNCINNIKPPH()
	{
		IGGECJGDCFC.Clear();
		JKAJJJEJAKC = new BEIHPAEDLFI();
		NGAMFJNPIPD = 0u;
		CJMKOOAOHJF = 0u;
		JJCOOJMGHFA = false;
	}

	private int KOGHCJIHJBM(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<OOLIBLJFHCB> HJEIFCACHHG()
	{
		return OCNBGGLKAEN;
	}

	private void LEDEICLMFHD(bool ILKBHDKLKEH)
	{
		OEGHHANBNHD = ILKBHDKLKEH;
	}

	private void JFMMJMKGKMP(FPDCOIFGKJM NEHNOEADFOB)
	{
		JICNCBDEDPC = NEHNOEADFOB.OJAMJHDEFBP;
		CGPGFKACLEO(NEHNOEADFOB.GABPGNPJIBD);
	}

	public uint DBGMOCLLBFF(uint DAEFBIGCMIH, uint FMAOJIAPFAH)
	{
		LPPDEBKHGMP();
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in IBGHGNDLIEE)
		{
			uint key = item.Key;
			uint value = item.Value;
			for (uint num2 = 1u; num2 <= value; num2++)
			{
				GGKCKLIDHPP gGKCKLIDHPP = HIDCCMBLHGM(key, num2);
				if (gGKCKLIDHPP != null && gGKCKLIDHPP.DPLHHPDKJNG == DAEFBIGCMIH && gGKCKLIDHPP.MOODIJJGNPB == FMAOJIAPFAH)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void KDLLEBNGFLN(IIMIJKPMDCF PAPJDGEPNMB = IIMIJKPMDCF.PlayerStorage)
	{
		if (PAPJDGEPNMB != IIMIJKPMDCF.SeasonRepository || NCBJOCHMNJC())
		{
			GDICIEEAMAJ gDICIEEAMAJ = new GDICIEEAMAJ();
			gDICIEEAMAJ.JNEKBOOAMMN = PAPJDGEPNMB;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gDICIEEAMAJ);
		}
	}

	public static HJIDLMLOJGF KKCOHOJLAKF(uint PNNMKIICJPD)
	{
		if (!HEJCPDLFALK(PNNMKIICJPD))
		{
			return HJIDLMLOJGF.Repo;
		}
		return HJIDLMLOJGF.AttachmentRepo;
	}

	public static uint EIHLHHBPEFB()
	{
		uint num = ((Singleton<LOFJLNJOJHC>.Instance != null) ? Singleton<LOFJLNJOJHC>.Instance.KLEOLNBFPKC : 0u);
		if (num == 0)
		{
			return CNBFDPIIPJP();
		}
		return num;
	}

	public bool ABOCJAKLKMH(uint AIHEPMBNIJA, uint MFKPKHGPOCK)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("ESCraftSlotClicked_{0}_{1}_{2}", 0, ACOMAGONNML, AIHEPMBNIJA, MFKPKHGPOCK) == 1;
	}

	public bool ADPLAGHFIDB(uint DLLNHEHNJLO)
	{
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (JCCLMMJNFGD(dataById2) && dataById2.GPDNFJGLPFL != 1 && KDMBPDOHGFE(dataById2))
			{
				return true;
			}
		}
		return false;
	}

	public void PBNIBOALCGD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LINLPJHACMO dKMPBDOFJNA = new LINLPJHACMO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool NCBJOCHMNJC()
	{
		NBKJEELCDOO nBKJEELCDOO = NEEMGEAACGF;
		if (nBKJEELCDOO == null)
		{
			return false;
		}
		ODNPKGAOBJL dataById = LKPKEOCIFAI.DMBIJIJNKBF.GetDataById(nBKJEELCDOO.FAICCHNDOPN, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		return dataById.AONOBFFFPFK < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	public void GMJODIAMIKG(bool KOIOGLNOFPH = false)
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (KOIOGLNOFPH || num - PEJDFGPKAPE >= 1)
		{
			PEJDFGPKAPE = num;
			bool flag = FJBLAIHPLAM();
			if (flag != EKMFLOEBNPE)
			{
				EKMFLOEBNPE = flag;
				LPBMJHFBMLO();
			}
		}
	}

	private static bool BOKNLDMMOML(uint PNNMKIICJPD, uint OHIMDGMPGPH)
	{
		if (4 < 4)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (7 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (7u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001b: Read out of bounds.*/;
	}

	public static uint CNBFDPIIPJP()
	{
		LKPKEOCIFAI.MNPEKGHPONG.ForcePreLoadAll();
		List<KMFHNLHHFJK> list = LKPKEOCIFAI.MNPEKGHPONG.GetList();
		if (list == null)
		{
			return 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null && list.get_Item(i).BGCNNINBNOJ)
			{
				return list.get_Item(i).IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public static bool AEKIOCECBGL(uint GLMHFKJLMDP, uint EICKOKPLAJM, int MFKPKHGPOCK)
	{
		if (GLMHFKJLMDP == 0 || MFKPKHGPOCK < 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null)
		{
			return false;
		}
		RepeatedField<NJEDNGHNLKB> repeatedField = gDHAKPPDOJN.PPBLDKLONID;
		if (repeatedField != null && MFKPKHGPOCK < repeatedField.Count && repeatedField[MFKPKHGPOCK] != null && repeatedField[MFKPKHGPOCK].LPPNHNIELOA != 0)
		{
			return false;
		}
		return GBFEPBKKFGA(CEFCNKCHDGL(EICKOKPLAJM), MFKPKHGPOCK);
	}

	public static uint HNMIJFMKPCO(uint JCLIANGLPBP)
	{
		if (JCLIANGLPBP == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.HOPDEKKEICI.GetDataById(JCLIANGLPBP, ignoreEmpty: true)?.FABHGKBLCDP ?? 0;
	}

	public NJEDNGHNLKB MCCIABBBANE(uint EICKOKPLAJM)
	{
		uint gLMHFKJLMDP = EOCCLCPLHGG(EICKOKPLAJM);
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(gLMHFKJLMDP);
		if (gDHAKPPDOJN == null || gDHAKPPDOJN.ACIDBBLGGGK == null)
		{
			return null;
		}
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA == EICKOKPLAJM)
			{
				return nJEDNGHNLKB;
			}
		}
		return null;
	}

	public bool NHBLGEACCKK()
	{
		uint num = EHOLMGBGPDD();
		if (num != 0)
		{
			return MAMFEAPPODC(num);
		}
		return false;
	}

	public uint FMCLGMHBNGJ(uint PAPNJOHELJJ)
	{
		return FMCLGMHBNGJ(GDFEHAAFFIP.JLADLNFPNMA.MainQuest, PAPNJOHELJJ);
	}

	[CompilerGenerated]
	private void IBENMMHCIAN(object BPHHALPPCME)
	{
		if (!Singleton<FFCPJMPJBKK>.Instance.ENKLPCMNOBP)
		{
			IJKBLNDKJIO = null;
		}
		else
		{
			IJKBLNDKJIO?.Invoke(obj: false);
			IJKBLNDKJIO = null;
		}
		MHJBKJIOJNH = null;
	}

	public static void AHCPHPEFOMB(NJEDNGHNLKB JFAPFGPBLIB, List<KHCACHCHBKD> IHGGDAAAJIO)
	{
		uint eICKOKPLAJM = JFAPFGPBLIB?.LPPNHNIELOA ?? 0;
		AHCPHPEFOMB(DNMPPLHLLNJ(JFAPFGPBLIB), IHGGDAAAJIO, eICKOKPLAJM);
	}

	public KJHOHHFCOOF APLLMGLFJHI(int CHDODKIDOAP)
	{
		if (MOMMBKHJCOP.MIJJPJNFIFC.Contains((uint)CHDODKIDOAP))
		{
			return KJHOHHFCOOF.Claimed;
		}
		if (DNGPEKOHODC.BPFMKFIILKJ((int)MOMMBKHJCOP.LDGIGHCJCIM).level >= CHDODKIDOAP)
		{
			return KJHOHHFCOOF.NeedClaim;
		}
		return KJHOHHFCOOF.NotClaim;
	}

	public IHCDJNCOPJI ELJEGNEHKJD(uint EGKGCKCLHHJ)
	{
		uint num = (IBGHGNDLIEE.TryGetValue(EGKGCKCLHHJ, out var value) ? value : 0u);
		uint jJDBINEHHEK = num + 1;
		GGKCKLIDHPP gGKCKLIDHPP = HIDCCMBLHGM(EGKGCKCLHHJ, jJDBINEHHEK);
		if (gGKCKLIDHPP == null)
		{
			return IHCDJNCOPJI.Enabled;
		}
		if (gGKCKLIDHPP.MOODIJJGNPB > 1 && DBGMOCLLBFF(gGKCKLIDHPP.DPLHHPDKJNG, gGKCKLIDHPP.MOODIJJGNPB - 1) < gGKCKLIDHPP.MBPJJANHNBI)
		{
			return IHCDJNCOPJI.Locked;
		}
		if (!EBLBEJIEJGK(gGKCKLIDHPP))
		{
			return IHCDJNCOPJI.Locked;
		}
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(EFLHGEEMCOH(), 0L) < gGKCKLIDHPP.ANDJIDGGKCO)
		{
			return IHCDJNCOPJI.Unlocked;
		}
		foreach (KeyValuePair<uint, uint> item in gGKCKLIDHPP.IMEAODHGMCO)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L) < item.Value)
			{
				return IHCDJNCOPJI.Unlocked;
			}
		}
		if (num != 0)
		{
			return IHCDJNCOPJI.CanUpgrade;
		}
		return IHCDJNCOPJI.CanEnable;
	}

	public static string CBLFCCPEIII(KPNIDJECOML EFKLPICPEEE, int IMBDBDFDNLH)
	{
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById((long)EFKLPICPEEE);
		float num = PAODLGIBDEG(dataById, IMBDBDFDNLH, out var NDPOONIEMHK);
		if (NDPOONIEMHK != null)
		{
			return string.Format(NDPOONIEMHK.BBKGLKJHKAJ, num.ToString($"F{NDPOONIEMHK.DKKBDOGNOON}"));
		}
		if (dataById.PODMOKGJGJN == 3)
		{
			return num.ToString();
		}
		return IMBDBDFDNLH.ToString();
	}

	public static void MHGHCBFCGMA(uint EONGALBBLOO, int LMOJOLOLOCJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(string.Format(GDHGEBFCLEI, EONGALBBLOO), LMOJOLOLOCJ);
		KPOGAKMKAEJ();
	}

	public void OCKOGAJFMDP(uint AIHEPMBNIJA, uint JJDBINEHHEK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (AIHEPMBNIJA != 0 && JJDBINEHHEK != 0)
		{
			NKLAHAEICOM dKMPBDOFJNA = new NKLAHAEICOM
			{
				BLMGEAEGHLC = AIHEPMBNIJA,
				CBLHHMLLKCE = JJDBINEHHEK
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void ODKEKAFBDLN(uint DLLNHEHNJLO, DEGGELNAKJC GDOKHMHOCKH)
	{
		if (GDOKHMHOCKH == DEGGELNAKJC.NoviceMode || GDOKHMHOCKH == DEGGELNAKJC.DefaultMode)
		{
			bool mJIACLPNHCI = GDOKHMHOCKH == DEGGELNAKJC.NoviceMode;
			HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
			if (dataById?.FNOENKPNKHI != null)
			{
				for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
				{
					LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
					if (JCCLMMJNFGD(dataById2) && dataById2.GPDNFJGLPFL != 1)
					{
						FEGKAMGCANJ(dataById2, mJIACLPNHCI);
					}
				}
			}
		}
		LFDFIFBFDOJ lFDFIFBFDOJ = MMGHBCIHJDH(DLLNHEHNJLO);
		if (lFDFIFBFDOJ != null)
		{
			NCPEGIEHKOO(lFDFIFBFDOJ.LCBPLJMNEAE, (uint)GDOKHMHOCKH);
		}
	}

	private bool PHDDGLIBPBJ(List<uint> APOCEFEPLFD, uint IHACEAKINNP = 0u)
	{
		if (APOCEFEPLFD == null)
		{
			return false;
		}
		for (int i = 0; i < APOCEFEPLFD.Count; i++)
		{
			uint eONGALBBLOO = APOCEFEPLFD.get_Item(i);
			if (EGABEDKDBBE(eONGALBBLOO, IHACEAKINNP) && NDDICFEMDKO(eONGALBBLOO))
			{
				return true;
			}
		}
		return false;
	}

	public uint EHOLMGBGPDD()
	{
		return NEEMGEAACGF?.EPIJCEOKLOE ?? 0;
	}

	public void OBOGFFEAAHA(uint AIHEPMBNIJA, uint MFKPKHGPOCK)
	{
		if (!ABOCJAKLKMH(AIHEPMBNIJA, MFKPKHGPOCK))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESCraftSlotClicked_{0}_{1}_{2}", 1, ACOMAGONNML, AIHEPMBNIJA, MFKPKHGPOCK);
			LPBMJHFBMLO();
		}
	}

	private int OGOOAGMMFCM(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!PADHGDBCHKO())
		{
			return 0;
		}
		return 1;
	}

	private string MBOKFAKLNCK()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	public void HIIELLJHGEL(EMAGBGFDKFD BPNAMLNEDMJ)
	{
		NJJGIHHDAFL = BPNAMLNEDMJ.AHAJGMLIJFK;
		KPOGAKMKAEJ();
	}

	public int IFHPINAPFGI()
	{
		int num = KEENIBCKMPG(AECCNIIGOJK.BlackMarketPurchaseLevel);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 8)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	public EIOJAJFJBPG DHPNGEOECGD(uint EONGALBBLOO)
	{
		if (NJJGIHHDAFL != null && NJJGIHHDAFL.ContainsKey(EONGALBBLOO))
		{
			return NJJGIHHDAFL[EONGALBBLOO];
		}
		return null;
	}

	public void DDFMPJILLDJ(List<JEAMNEOFEDK> OELHINFKENC, FPMEMJGMAJF JJKNCOLEFOO = null, bool MBCEIHEMABI = false)
	{
		if (OELHINFKENC == null || OELHINFKENC.Count == 0)
		{
			return;
		}
		ECDJHOAFJDO eCDJHOAFJDO = new ECDJHOAFJDO();
		eCDJHOAFJDO.KFBHHCLAJPL = MBCEIHEMABI;
		foreach (JEAMNEOFEDK item in OELHINFKENC)
		{
			if (item != null)
			{
				HJIDLMLOJGF mHKODMDMAPH = item.MHKODMDMAPH;
				NJEDNGHNLKB bBIPLPPPFFN = item.BBIPLPPPFFN;
				if (!FDIDAOBCPIN.ContainsKey(mHKODMDMAPH))
				{
					LoggerHelper.Error($"维修失败，未找到物品类型 {mHKODMDMAPH} 对应的协议类型");
					return;
				}
				IIMIJKPMDCF iIMIJKPMDCF = FDIDAOBCPIN.get_Item(mHKODMDMAPH);
				FCBECNFKIKO fCBECNFKIKO = new FCBECNFKIKO
				{
					ALPBFMIOKNP = bBIPLPPPFFN.MEGFONCMLPG,
					JNEKBOOAMMN = iIMIJKPMDCF
				};
				switch (iIMIJKPMDCF)
				{
				case IIMIJKPMDCF.PlayerBag:
				case IIMIJKPMDCF.PlayerLockBag:
				case IIMIJKPMDCF.PlayerStorage:
				case IIMIJKPMDCF.EquipBag:
					fCBECNFKIKO.OKKHGPNOABG = new FCBECNFKIKO.JHNDFCDKFIM.ACLNNLOAONN
					{
						DMPHBCMIKDG = (uint)item.DMPHBCMIKDG
					};
					break;
				case IIMIJKPMDCF.ModBag:
				case IIMIJKPMDCF.BulletBag:
				case IIMIJKPMDCF.WeaponBag:
					fCBECNFKIKO.PFHOELLBLBF = new FCBECNFKIKO.JHNDFCDKFIM.HGLOEMNHMBF
					{
						OMPKIALFHKL = item.OMPKIALFHKL
					};
					break;
				default:
					LoggerHelper.Error($"维修失败，物品类型 {mHKODMDMAPH} 不合法，只有背包、仓库、装备、武器栏配件、子弹可以维修");
					return;
				}
				eCDJHOAFJDO.OLDCFFCHHMK.Add(fCBECNFKIKO);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eCDJHOAFJDO, JJKNCOLEFOO);
	}

	public static DBBJEGLKHPI OLDKLNCCHJC(int MFKPKHGPOCK)
	{
		return JPFFELKJCBD(337u, MFKPKHGPOCK);
	}

	public bool GBKOAHHCDKF(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH();
		if (repeatedField == null)
		{
			return false;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (repeatedField[i] == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	public bool GPMGMFNALJD(HJIDLMLOJGF KMGKMBGJOCK, int MFKPKHGPOCK, DDLLACOCJJM BBOFCFIEBEK)
	{
		JIBNNNKHFIB jIBNNNKHFIB = null;
		switch (KMGKMBGJOCK)
		{
		case HJIDLMLOJGF.Bag:
			if (MFKPKHGPOCK >= 0 && MFKPKHGPOCK < DBHFPEFLLHG.Count)
			{
				jIBNNNKHFIB = DBHFPEFLLHG[MFKPKHGPOCK];
			}
			break;
		case HJIDLMLOJGF.Repo:
			if (MFKPKHGPOCK >= 0 && MFKPKHGPOCK < HPEGFJANGJD.Count)
			{
				jIBNNNKHFIB = HPEGFJANGJD[MFKPKHGPOCK];
			}
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			if (MFKPKHGPOCK >= 0 && MFKPKHGPOCK < BHKAGMELBKC.Count)
			{
				jIBNNNKHFIB = BHKAGMELBKC[MFKPKHGPOCK];
			}
			break;
		}
		if (jIBNNNKHFIB == null || jIBNNNKHFIB.BBIPLPPPFFN == null || jIBNNNKHFIB.BBIPLPPPFFN.LPPNHNIELOA == 0 || jIBNNNKHFIB.BBIPLPPPFFN.PLOJGEPEHHL == 0)
		{
			return false;
		}
		if (KMGKMBGJOCK == HJIDLMLOJGF.Bag && jIBNNNKHFIB.AEKKIFDNCHB)
		{
			return false;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(jIBNNNKHFIB.BBIPLPPPFFN.LPPNHNIELOA);
		if (dataById == null || dataById.CJBCNJBNFDK == null)
		{
			return false;
		}
		if (dataById.CJBCNJBNFDK.ContainsKey((uint)BBOFCFIEBEK))
		{
			return dataById.CJBCNJBNFDK[(uint)BBOFCFIEBEK];
		}
		return false;
	}

	public static bool HEJCPDLFALK(uint PNNMKIICJPD)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(PNNMKIICJPD, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById.NLCEOGLCJCH == 318;
		}
		return false;
	}

	public void EJLEILFFBII(INCOCGJCMFI PAPJDGEPNMB, uint PIFGLNEJFNH, HBDLCJFLECG AKBHANODDHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HFNIDAJPCFH hFNIDAJPCFH = new HFNIDAJPCFH();
		hFNIDAJPCFH.KPHCPDGPJBC = KDOELMBKJIM;
		hFNIDAJPCFH.NLCEOGLCJCH = PAPJDGEPNMB;
		hFNIDAJPCFH.BPFEPODOAGF = PIFGLNEJFNH;
		hFNIDAJPCFH.MJCJGJMKAGE = AKBHANODDHK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hFNIDAJPCFH, JJKNCOLEFOO);
	}

	public EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD FDLPCOMEKOB(uint AIHEPMBNIJA)
	{
		if (MBCOBLOPKFF == null || !MBCOBLOPKFF.ILJDJBABADG.ContainsKey(AIHEPMBNIJA))
		{
			return null;
		}
		return MBCOBLOPKFF.ILJDJBABADG[AIHEPMBNIJA];
	}

	public NJEDNGHNLKB EBHGMHPHHAE(uint GLMHFKJLMDP, out int JFDBEBMJNEE)
	{
		JFDBEBMJNEE = 0;
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null)
		{
			return null;
		}
		NJEDNGHNLKB result = null;
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == gDHAKPPDOJN.HHKIACNNHCK)
			{
				result = nJEDNGHNLKB;
				JFDBEBMJNEE = i;
				break;
			}
		}
		return result;
	}

	public bool EDIENMNGDAH(uint JBNLGMDCFFI)
	{
		if (JKAJJJEJAKC.JCOOMJPBNFA == null)
		{
			return false;
		}
		return JKAJJJEJAKC.JCOOMJPBNFA.Contains(JBNLGMDCFFI);
	}

	public uint MLCJBLNKCKC()
	{
		if (!uint.TryParse(PGCDLFJOLEL.IEHPKLPNECJ("ESOutsideMapLastStageId"), out var result))
		{
			return 0u;
		}
		return result;
	}

	private bool PFKJFCKBADP(GDHAKPPDOJN CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN?.ACIDBBLGGGK == null)
		{
			return false;
		}
		for (int i = 0; i < CBJNHMPKKCN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB jFAPFGPBLIB = CBJNHMPKKCN.ACIDBBLGGGK[i];
			if (HIGPAADNEAO(CBJNHMPKKCN.OMPKIALFHKL, jFAPFGPBLIB) && BMDGFLHODPP(jFAPFGPBLIB))
			{
				return true;
			}
		}
		return false;
	}

	public List<uint> CDHPDPCALMA(JJAAHPHAONG KHAEHLHDBBO)
	{
		if (!NPIBNDEAIFK)
		{
			BCKEKLDFDEC();
		}
		NPIBNDEAIFK = true;
		return GNFLJHFGENJ.get_Item((uint)KHAEHLHDBBO);
	}

	private void AJJCDCHEKLP(PIPEDMEPKNP BPNAMLNEDMJ)
	{
		MOMMBKHJCOP.BAHBPMFMOFJ = BPNAMLNEDMJ.BAHBPMFMOFJ;
		Singleton<MessageSystemEx>.Instance.SendMessage(1194u, null);
	}

	private void BGONBDBAGCL(MABNGKLPDLC BPNAMLNEDMJ)
	{
		MHJBKJIOJNH?.OFCHJEBIIKP();
		if (!Singleton<FFCPJMPJBKK>.Instance.ENKLPCMNOBP)
		{
			IJKBLNDKJIO = null;
		}
		else if (BPNAMLNEDMJ.KKHNMJJKGIK != null && BPNAMLNEDMJ.KKHNMJJKGIK.IMNCAHHPCAH != 0L)
		{
			PKLBCKGIENB pKLBCKGIENB = new PKLBCKGIENB();
			pKLBCKGIENB.DMLAAAJAFLL = BPNAMLNEDMJ.KKHNMJJKGIK;
			pKLBCKGIENB.JJKNCOLEFOO = () =>
			{
				IJKBLNDKJIO?.Invoke(obj: true);
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonOpenDialog, pKLBCKGIENB);
		}
		else
		{
			IJKBLNDKJIO?.Invoke(obj: false);
		}
	}

	public List<uint> IIPOMDOIJCC(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		List<uint> list = new List<uint>();
		MCGFHAHPJIC(DMLAAAJAFLL, list);
		return list;
	}

	public IDFNHLFDEMO NJCFDNEEOFE()
	{
		int num = PGCDLFJOLEL.OOCOIBFDPPE("ESEndgameLastDifficulty", 1);
		if (!Enum.IsDefined(typeof(IDFNHLFDEMO), num))
		{
			return IDFNHLFDEMO.Normal;
		}
		return (IDFNHLFDEMO)num;
	}

	private void GKNFLGMKJFM()
	{
		CNKEFJEFPBB = 0L;
		IMJAFLCHPPM.Clear();
		OCNBGGLKAEN.Clear();
		IOFIKJEOKMP.Clear();
		BPCMPKHGLOK.Clear();
		NOJBALLCFDA = 0;
	}

	private static DBBJEGLKHPI JPFFELKJCBD(uint GNCKGCBBFDG, int MFKPKHGPOCK)
	{
		JBLPGMOENHM dataById = LKPKEOCIFAI.MNDJMELFPBA.GetDataById(GNCKGCBBFDG, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null || MFKPKHGPOCK < 0)
		{
			return null;
		}
		uint num = (uint)(MFKPKHGPOCK + 1);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			DBBJEGLKHPI dataById2 = LKPKEOCIFAI.IBOPGLANAGK.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.DCPIPPLDOFG == num)
			{
				return dataById2;
			}
		}
		return null;
	}

	public int LEMMOOEPCDK(uint KOKKEMABOMA)
	{
		int num = DHGPIGMPLNA(KOKKEMABOMA);
		foreach (JIBNNNKHFIB item in DBHFPEFLLHG)
		{
			if (item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA == KOKKEMABOMA)
			{
				num += item.BBIPLPPPFFN.PLOJGEPEHHL;
			}
		}
		foreach (JIBNNNKHFIB item2 in BHKAGMELBKC)
		{
			if (item2.BBIPLPPPFFN != null && item2.BBIPLPPPFFN.LPPNHNIELOA == KOKKEMABOMA)
			{
				num += item2.BBIPLPPPFFN.PLOJGEPEHHL;
			}
		}
		return num;
	}

	public List<MKGFCAGOKMA> HFNGOLOHAJC(IEnumerable<uint> HMCKGIABEOB)
	{
		List<MKGFCAGOKMA> list = new List<MKGFCAGOKMA>();
		if (HMCKGIABEOB == null)
		{
			return list;
		}
		foreach (uint item in HMCKGIABEOB)
		{
			MKGFCAGOKMA mKGFCAGOKMA = KPBMLNLBHOJ(item);
			if (mKGFCAGOKMA != null)
			{
				list.Add(mKGFCAGOKMA);
			}
		}
		return list;
	}

	private void ECACMPBHMNK()
	{
		NFAIGNKEFFH.CMHFCBLMKEL("OutsideCacheClear unlocked=[" + ((JKAJJJEJAKC != null) ? string.Join(",", JKAJJJEJAKC.FGJEIPOIONN) : "MissingStageRecord") + "]");
		GDJPOLDPMHH = null;
		FEILMHJHAGD = 0u;
		JKAJJJEJAKC?.FGJEIPOIONN.Clear();
	}

	public void HPMKBJACNKJ()
	{
		BOKEHEGMPMK();
		JCHDAGNCFFF dKMPBDOFJNA = new JCHDAGNCFFF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	private static int LEIKCHBNEDI(ELKIKLMPENG ACCGGGPIHAM, ELKIKLMPENG FMDHHEJLPML)
	{
		return ACCGGGPIHAM.AHJPDMPGKDO.CompareTo(FMDHHEJLPML.AHJPDMPGKDO);
	}

	public void ANBHBIGIPMG(uint KANBFHACCCK)
	{
		if (!PLNKADFPLOE.ContainsKey(KANBFHACCCK))
		{
			MFIHOMCPLKC mFIHOMCPLKC = new MFIHOMCPLKC();
			mFIHOMCPLKC.DMHCKOJOPNN = KANBFHACCCK;
			PLNKADFPLOE.Add(KANBFHACCCK, value: false);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mFIHOMCPLKC);
		}
	}

	public static uint DFJHENCNELA(uint FBEDDILEGCN)
	{
		if (FBEDDILEGCN == 0)
		{
			return 0u;
		}
		JBLPGMOENHM dataById = LKPKEOCIFAI.MNDJMELFPBA.GetDataById(323L, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return 0u;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			DBBJEGLKHPI dataById2 = LKPKEOCIFAI.IBOPGLANAGK.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.JFDCJHCLCCB == FBEDDILEGCN)
			{
				return dataById2.DCPIPPLDOFG;
			}
		}
		return 0u;
	}

	private static ESEndgameActionLocalState CAIKKLMBIOG(ESEndgameSeasonLocalState DCNCKLOKFJM, uint DLKLLFNPLPL)
	{
		MMGBOPMNJOD CS_0024_003C_003E8__locals2 = new MMGBOPMNJOD();
		CS_0024_003C_003E8__locals2.actionId = DLKLLFNPLPL;
		return DCNCKLOKFJM.ActionStates.Find((ESEndgameActionLocalState item) => item != null && item.ActionId == CS_0024_003C_003E8__locals2.actionId);
	}

	public static AFGHFJBCMNJ HHCOHDAFJNO(uint NLNIODAMACF, int PNHEMMHBIFO)
	{
		FAJCNDCKCCA dataById = LKPKEOCIFAI.KCEMLCBOLPA.GetDataById(NLNIODAMACF);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			AFGHFJBCMNJ dataById2 = LKPKEOCIFAI.DDAELCMFCIE.GetDataById(num);
			if (dataById2 != null && dataById2.OBPDJBNFOKI.Count >= 2)
			{
				int num2 = dataById2.OBPDJBNFOKI[0];
				int num3 = dataById2.OBPDJBNFOKI[1];
				if (PNHEMMHBIFO >= num2 && PNHEMMHBIFO <= num3)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	private void KNCGDAAEALB(BMJECBJCIBN BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.HHCCPINIOMA == null)
		{
			return;
		}
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(BPNAMLNEDMJ.OMPKIALFHKL);
		if (gDHAKPPDOJN?.ACIDBBLGGGK == null)
		{
			return;
		}
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null)
			{
				if (BPNAMLNEDMJ.HHCCPINIOMA.MEGFONCMLPG != 0L && nJEDNGHNLKB.MEGFONCMLPG == BPNAMLNEDMJ.HHCCPINIOMA.MEGFONCMLPG)
				{
					gDHAKPPDOJN.ACIDBBLGGGK[i] = BPNAMLNEDMJ.HHCCPINIOMA;
					BOFKIEFCKOD();
					break;
				}
				if (nJEDNGHNLKB.LPPNHNIELOA == BPNAMLNEDMJ.HHCCPINIOMA.LPPNHNIELOA)
				{
					gDHAKPPDOJN.ACIDBBLGGGK[i] = BPNAMLNEDMJ.HHCCPINIOMA;
					BOFKIEFCKOD();
					break;
				}
			}
		}
	}

	public void BNFAMALJOFN(uint PEPBEAFNFPJ, IList<uint> DINJHJCCOKC)
	{
		if (PEPBEAFNFPJ == 0)
		{
			return;
		}
		LCKPDPCMGEC.MHMAOJFGFPO.MIMOAGKABLL mIMOAGKABLL = new LCKPDPCMGEC.MHMAOJFGFPO.MIMOAGKABLL();
		if (DINJHJCCOKC != null)
		{
			for (int i = 0; i < DINJHJCCOKC.Count; i++)
			{
				mIMOAGKABLL.NGPLBKNLJNP.Add(DINJHJCCOKC.get_Item(i));
			}
		}
		MJFDKALPODN(PEPBEAFNFPJ, new LCKPDPCMGEC
		{
			DGIENFPNLBA = mIMOAGKABLL
		});
	}

	private static void PJLNFNOFKBP(JHCFGJPMEPJ JLECDBHCKEP, Dictionary<uint, uint> EDHNICGGLIA)
	{
		if (JLECDBHCKEP?.OMLJOLDNBOE == null || EDHNICGGLIA == null)
		{
			return;
		}
		for (int i = 0; i < JLECDBHCKEP.OMLJOLDNBOE.Count; i++)
		{
			uint num = JLECDBHCKEP.OMLJOLDNBOE[i];
			uint num2 = ((i < JLECDBHCKEP.DNKINNAGKKE.Count) ? JLECDBHCKEP.DNKINNAGKKE[i] : 0u);
			if (num != 0 && num2 != 0)
			{
				if (EDHNICGGLIA.TryGetValue(num, out var value))
				{
					EDHNICGGLIA.set_Item(num, value + num2);
				}
				else
				{
					EDHNICGGLIA.set_Item(num, num2);
				}
			}
		}
	}

	public NJEDNGHNLKB GOKEFAKLJPN(out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		RepeatedField<uint> repeatedField = Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH();
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return null;
		}
		foreach (uint item in repeatedField)
		{
			NJEDNGHNLKB nJEDNGHNLKB = JKAFAGFHFFG(item);
			if (nJEDNGHNLKB != null)
			{
				GLMHFKJLMDP = item;
				return nJEDNGHNLKB;
			}
		}
		return null;
	}

	private static int KGOKILAGIJJ(int IMBDBDFDNLH, int MKHOIJGNIIM)
	{
		if (IMBDBDFDNLH == 0 || MKHOIJGNIIM >= 10000)
		{
			return IMBDBDFDNLH;
		}
		if (MKHOIJGNIIM <= 0)
		{
			return 0;
		}
		return (int)((long)IMBDBDFDNLH * (long)MKHOIJGNIIM / 10000);
	}

	public void MHNAADEACOL(IGNCAKKCKNK IEILGMKCPBD)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("ESEndgameLastEntryTab", (int)IEILGMKCPBD);
	}

	public bool LMDNJJFOCDF(uint CDIPFANGEPI, uint CLAJAFLEIKJ)
	{
		uint num = 0u;
		foreach (JIBNNNKHFIB item in DBHFPEFLLHG)
		{
			if (item != null && item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				OIJFLKHENML oIJFLKHENML = item.BBIPLPPPFFN.DGCLFFFHGPI();
				if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == (int)CDIPFANGEPI)
				{
					num += (uint)item.BBIPLPPPFFN.PLOJGEPEHHL;
				}
			}
		}
		foreach (JIBNNNKHFIB item2 in BIJLBGOACGE)
		{
			if (item2 != null && item2.BBIPLPPPFFN != null && item2.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				OIJFLKHENML oIJFLKHENML2 = item2.BBIPLPPPFFN.DGCLFFFHGPI();
				if (oIJFLKHENML2 != null && oIJFLKHENML2.PAPJDGEPNMB == (int)CDIPFANGEPI)
				{
					num += (uint)item2.BBIPLPPPFFN.PLOJGEPEHHL;
				}
			}
		}
		return num >= CLAJAFLEIKJ;
	}

	public List<ICBLPFMDILP> DOBBAMGDGAL()
	{
		if (IGGECJGDCFC.Count != 0)
		{
			return IGGECJGDCFC;
		}
		LKPKEOCIFAI.JABLJEJJOMF.ForcePreLoadAll();
		foreach (GPHNCAAAFNL item2 in LKPKEOCIFAI.JABLJEJJOMF.GetList())
		{
			ICBLPFMDILP item = new ICBLPFMDILP(item2);
			IGGECJGDCFC.Add(item);
		}
		return IGGECJGDCFC;
	}

	public bool GIIMOGIEEOA(uint PEPBEAFNFPJ)
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(PEPBEAFNFPJ, ignoreEmpty: true);
		if (dataById == null || dataById.GPDNFJGLPFL == 1)
		{
			return false;
		}
		LFDFIFBFDOJ lFDFIFBFDOJ = MMGHBCIHJDH(dataById.GOKKOCDHCGC);
		if (lFDFIFBFDOJ == null)
		{
			return false;
		}
		bool flag = HJLHIMOICON(lFDFIFBFDOJ);
		if (flag && KLFPHKLJFPM(lFDFIFBFDOJ) == 12)
		{
			return false;
		}
		if ((!flag || KLFPHKLJFPM(lFDFIFBFDOJ) != 10) && !ADPLAGHFIDB(dataById.GOKKOCDHCGC))
		{
			return false;
		}
		NCPEGIEHKOO(lFDFIFBFDOJ.LCBPLJMNEAE, 12u);
		return true;
	}

	public static void KPOGAKMKAEJ()
	{
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Science/StoreBuy");
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Science/StoreExchange");
	}

	public bool JAMMEFDNGOG(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		List<uint> list = EGDOBHKGKPO(DMLAAAJAFLL);
		List<uint> list2 = IIPOMDOIJCC(DMLAAAJAFLL);
		if (list.Count != list2.Count)
		{
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != list2.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	public static bool LMPKJCMNIEN(uint EICKOKPLAJM, int MFKPKHGPOCK, out uint KFNNAIHCEID)
	{
		KFNNAIHCEID = 0u;
		if (Singleton<MHJIIPMGNOD>.Instance != null && Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM))
		{
			return true;
		}
		DBBJEGLKHPI dBBJEGLKHPI = OLDKLNCCHJC(MFKPKHGPOCK);
		if (dBBJEGLKHPI == null)
		{
			return true;
		}
		KFNNAIHCEID = dBBJEGLKHPI.JPDFGOCPFHJ;
		if (KFNNAIHCEID == 0)
		{
			return true;
		}
		return JADHHAAOBLP(EICKOKPLAJM) >= KFNNAIHCEID;
	}

	public GMPCEBHIIIA EKDPDIHDOJH(uint PAPNJOHELJJ)
	{
		if (IIBDCHBOFIP != null && IIBDCHBOFIP.ContainsKey(PAPNJOHELJJ))
		{
			return IIBDCHBOFIP.get_Item(PAPNJOHELJJ);
		}
		return null;
	}

	private void IJJAEMKGFDG(BKKECIELPEI BPNAMLNEDMJ)
	{
	}

	private bool EGABEDKDBBE(uint EONGALBBLOO, uint IHACEAKINNP = 0u)
	{
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (IHACEAKINNP != 0 && dataById.FDGABANLGJB != IHACEAKINNP)
		{
			return false;
		}
		if (dataById.FDGABANLGJB == 1)
		{
			return PAELEOGPPFH();
		}
		if (dataById.FDGABANLGJB == 2)
		{
			return JENHBCEPDHA();
		}
		return true;
	}

	public static bool CCJIODPFGED(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM) || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			return false;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(EOCCLCPLHGG(EICKOKPLAJM)) == null)
		{
			return false;
		}
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		RepeatedField<uint> repeatedField = dataById?.BBPAAABFDGM;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			if (num != 0)
			{
				uint num2 = 0u;
				if (dataById.MHDKLCMDDBA != null && i < dataById.MHDKLCMDDBA.Count)
				{
					num2 = dataById.MHDKLCMDDBA[i];
				}
				if ((num2 == 0 || Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(num2)) && DACFBMGGIJH(num))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CFPCCABNKKG(uint ACOMAGONNML, ICollection<uint> LKCLOGFLEMJ)
	{
		PGNDOANIPPO CS_0024_003C_003E8__locals3 = new PGNDOANIPPO();
		if (LKCLOGFLEMJ == null)
		{
			return;
		}
		ESEndgameSeasonLocalState eSEndgameSeasonLocalState = GAHCALHCGHH(ACOMAGONNML);
		CS_0024_003C_003E8__locals3.validIdSet = new HashSet<uint>(LKCLOGFLEMJ);
		bool flag = eSEndgameSeasonLocalState.ActionStates.RemoveAll((ESEndgameActionLocalState action) => action == null || !CS_0024_003C_003E8__locals3.validIdSet.Contains(action.ActionId)) > 0;
		foreach (ESEndgameDifficultyLocalState difficultyState in eSEndgameSeasonLocalState.DifficultyStates)
		{
			if (difficultyState != null && difficultyState.LastActionId != 0 && !CS_0024_003C_003E8__locals3.validIdSet.Contains(difficultyState.LastActionId))
			{
				difficultyState.LastActionId = 0u;
				flag = true;
			}
		}
		if (flag)
		{
			ANDKGFIBEDP(eSEndgameSeasonLocalState);
		}
	}

	private static void GCCJCJCMNEM(LFDFIFBFDOJ DMLAAAJAFLL, bool MJIACLPNHCI, List<uint> PLDNADKNAIA)
	{
		if (DMLAAAJAFLL == null || PLDNADKNAIA == null)
		{
			return;
		}
		RepeatedField<string> repeatedField = (MJIACLPNHCI ? DMLAAAJAFLL.PMLFNBOKDLB : DMLAAAJAFLL.BJDMOALHPPO);
		if (repeatedField == null)
		{
			return;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (string.IsNullOrEmpty(repeatedField[i]) || !uint.TryParse(repeatedField[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result == 0)
			{
				continue;
			}
			LBADOFKCMAH dataById = LKPKEOCIFAI.AGIEEKFHDMF.GetDataById(result, ignoreEmpty: true);
			if (dataById?.EGOIPEKFEBE != null)
			{
				for (int j = 0; j < dataById.EGOIPEKFEBE.Count; j++)
				{
					PLDNADKNAIA.Add(dataById.EGOIPEKFEBE[j]);
				}
			}
		}
	}

	public void NCPEGIEHKOO(uint PEPBEAFNFPJ, uint ABPJPIICEOF)
	{
		MJFDKALPODN(PEPBEAFNFPJ, new LCKPDPCMGEC
		{
			CBJOFFMMNJP = ABPJPIICEOF
		});
	}

	private bool GCGMGECDLOD(uint PEPBEAFNFPJ, out LCKPDPCMGEC IMBDBDFDNLH)
	{
		IMBDBDFDNLH = null;
		if (BFFDDPIMCPH.TryGetValue(PEPBEAFNFPJ, out IMBDBDFDNLH) && IMBDBDFDNLH != null)
		{
			return true;
		}
		if (KKODEPNADAE?.BMMIPJLLCPI == null)
		{
			return false;
		}
		if (!KKODEPNADAE.BMMIPJLLCPI.TryGetValue(IGPILHKFHDH, out var value))
		{
			return false;
		}
		if (value.EEJDOMEICDN.TryGetValue(PEPBEAFNFPJ, out IMBDBDFDNLH))
		{
			return IMBDBDFDNLH != null;
		}
		return false;
	}

	public static bool MOAPFFLLMNO(uint GLMHFKJLMDP, uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			return false;
		}
		if (!MKOKKLPLEBE(GLMHFKJLMDP, EICKOKPLAJM))
		{
			return HHDKILJEIHN(EICKOKPLAJM);
		}
		return true;
	}

	public int MOGFKNMFFIL()
	{
		return NOJBALLCFDA;
	}

	public List<uint> JLFEIPAJGDB(uint AAIGONMHGFF)
	{
		if (!NPIBNDEAIFK)
		{
			BCKEKLDFDEC();
		}
		NPIBNDEAIFK = true;
		if (!COOKBCIDKEH.ContainsKey(AAIGONMHGFF))
		{
			return new List<uint>();
		}
		return COOKBCIDKEH.get_Item(AAIGONMHGFF);
	}

	public static HJMPGCNIDCM LLBMBJJKAPH(uint CJMOHNKPPKA)
	{
		LKPKEOCIFAI.FKDBJCJJPKG.ForcePreLoadAll();
		List<HJMPGCNIDCM> list = LKPKEOCIFAI.FKDBJCJJPKG.GetList();
		if (list == null)
		{
			return null;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).BMEIDPOBFAE == CJMOHNKPPKA)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public int IFOGBKOGMBJ(EBOAPJKHDLL GGACIOJMJKF)
	{
		uint num = AKHNMLFBABO((uint)GGACIOJMJKF);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0;
		}
		int num2 = 0;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.GFGAGCCCFNG != (uint)GGACIOJMJKF || dataById2.JJDBINEHHEK == 0 || dataById2.JJDBINEHHEK > num)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 9)
				{
					num2 += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num2;
	}

	public string JIFIKPFAHFG(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP = 0u, uint EICKOKPLAJM = 0u)
	{
		int iMBDBDFDNLH = BABDDJBLGDI(EFKLPICPEEE, GLMHFKJLMDP, EICKOKPLAJM);
		return CBLFCCPEIII(EFKLPICPEEE, iMBDBDFDNLH);
	}

	private uint HMPDJKAFNBM(uint MAHPLAAOBNC, uint CCFNJIAIHMB)
	{
		int num = ONHPBKPIILK(MAHPLAAOBNC);
		uint num2 = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true)?.BGJNPHKFLGP ?? 0;
		if (num2 != 0 && num > num2)
		{
			num = (int)num2;
		}
		if (num <= 0)
		{
			return 0u;
		}
		if (CCFNJIAIHMB > (uint)num)
		{
			return (uint)num;
		}
		return CCFNJIAIHMB;
	}

	private DKCPKIGDKBA MAMCOIKKKBO()
	{
		if (KKODEPNADAE == null)
		{
			KKODEPNADAE = new EGPMCHJIOEE();
		}
		uint key = IGPILHKFHDH;
		if (!KKODEPNADAE.BMMIPJLLCPI.TryGetValue(key, out var value))
		{
			value = new DKCPKIGDKBA();
			KKODEPNADAE.BMMIPJLLCPI[key] = value;
		}
		return value;
	}

	private void INEHIKICDAG()
	{
		OEGHHANBNHD = false;
		AJEFCEBBJOI.Clear();
	}

	private static int FBEOIDDBBEE(HEOKCNMKBJH ACCGGGPIHAM, HEOKCNMKBJH FMDHHEJLPML)
	{
		int num = FMDHHEJLPML.OGFJNHJINCJ.CompareTo(ACCGGGPIHAM.OGFJNHJINCJ);
		if (num != 0)
		{
			return num;
		}
		return ACCGGGPIHAM.IHCHOJFOAAJ.CompareTo(FMDHHEJLPML.IHCHOJFOAAJ);
	}

	public void ALKKJNFADCG(uint IHCHOJFOAAJ, uint MGGLMBMIOLE, FPMEMJGMAJF PJOEPJLIBJB)
	{
		MEAKBNLNGNP mEAKBNLNGNP = new MEAKBNLNGNP();
		mEAKBNLNGNP.FFEKGHBPMJC = IHCHOJFOAAJ;
		mEAKBNLNGNP.NEHAAJCANMG = ACOMAGONNML;
		mEAKBNLNGNP.FEGGCIHBOAC = MGGLMBMIOLE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mEAKBNLNGNP, PJOEPJLIBJB);
	}

	public LFDFIFBFDOJ MMGHBCIHJDH(uint DLLNHEHNJLO)
	{
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (JCCLMMJNFGD(dataById2) && dataById2.GPDNFJGLPFL == 1)
			{
				return dataById2;
			}
		}
		return null;
	}

	public void JOMPIFGDLHP(uint PLBJLNMMDCI)
	{
		DAKEFFBFGDH = PLBJLNMMDCI;
		KBADIFGHFIC();
		Singleton<MessageSystemEx>.Instance.SendMessage(GKOJEFOGDGD.OnQuestUpdate, null, null);
	}

	public bool LKEMHKLCCBF(uint AIHEPMBNIJA)
	{
		int num = IFOGBKOGMBJ((EBOAPJKHDLL)AIHEPMBNIJA);
		for (int i = 0; i < num; i++)
		{
			if (!ABOCJAKLKMH(AIHEPMBNIJA, (uint)i))
			{
				return true;
			}
		}
		return false;
	}

	private bool AIDIJDOBGIH(uint FKJJGPHLCDO)
	{
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 1 && dataById4.BLBAOLKJKLI == FKJJGPHLCDO)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HPONNJLIEOG(uint EICKOKPLAJM, uint BCKJAFJBHIA)
	{
		OMMCFKCOEDG dataById = LKPKEOCIFAI.LMDKGGNJGKN.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return false;
		}
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		uint num = ((nJEDNGHNLKB?.PEHCALJNMGF != null) ? nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE : 0u);
		uint num2 = 0u;
		Dictionary<uint, uint> eDHNICGGLIA = new Dictionary<uint, uint>();
		bool flag = false;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			LEEEKGHLBBM dataById2 = LKPKEOCIFAI.AOOPPGKFMBD.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.JJDBINEHHEK > num && dataById2.JJDBINEHHEK <= BCKJAFJBHIA)
			{
				flag = true;
				PJLNFNOFKBP(dataById2.CAGJEAGFFID, eDHNICGGLIA);
				if (dataById2.ADHCFGNDGDI?.DNKINNAGKKE != null && dataById2.ADHCFGNDGDI.DNKINNAGKKE.Count > 0)
				{
					num2 += dataById2.ADHCFGNDGDI.DNKINNAGKKE[0];
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		return BBHCOLBNPCP(eDHNICGGLIA, num2);
	}

	public static List<HEOKCNMKBJH> KKBNIOHGBJE()
	{
		(KPNIDJECOML, Func<AFNLIALJFKH, uint>)[] fPDBAKAJCPC = LKPOBPIDKMI.FPDBAKAJCPC;
		List<HEOKCNMKBJH> list = new List<HEOKCNMKBJH>(fPDBAKAJCPC.Length);
		for (int i = 0; i < fPDBAKAJCPC.Length; i++)
		{
			HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById((uint)fPDBAKAJCPC[i].Item1, ignoreEmpty: true);
			if (dataById != null)
			{
				list.Add(dataById);
			}
		}
		list.Sort(FBEOIDDBBEE);
		return list;
	}

	private static bool ONIDGPPAAKI(RepeatedField<JIBNNNKHFIB> NFKHNKCGMMP, int CDIPFANGEPI, Func<uint, bool> EPJFKFADHLN)
	{
		if (NFKHNKCGMMP == null)
		{
			return false;
		}
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = NFKHNKCGMMP[i]?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0)
			{
				OIJFLKHENML oIJFLKHENML = nJEDNGHNLKB.DGCLFFFHGPI();
				if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == CDIPFANGEPI && EPJFKFADHLN(nJEDNGHNLKB.LPPNHNIELOA))
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint KFAHNIHDHOB(uint DHIALHLNLFH, uint BAPKAPHGAGH, uint CNIAKPFKFJF = 1u)
	{
		return (uint)LBKIEKEGODH.NEKBICIOECD(DHIALHLNLFH, BAPKAPHGAGH, (int)CNIAKPFKFJF);
	}

	public bool FCHHOIGGBJB(uint IHACEAKINNP = 0u)
	{
		List<uint> GAHIGFNBIKF = new List<uint>();
		List<uint> JLEGFMMMJAD = new List<uint>();
		List<uint> IOJGKFDLPHD = new List<uint>();
		Singleton<MHJIIPMGNOD>.Instance.CCONJEFHOBD(out GAHIGFNBIKF, out JLEGFMMMJAD, out IOJGKFDLPHD);
		if (PHDDGLIBPBJ(GAHIGFNBIKF, IHACEAKINNP) || PHDDGLIBPBJ(JLEGFMMMJAD, IHACEAKINNP) || PHDDGLIBPBJ(IOJGKFDLPHD, IHACEAKINNP))
		{
			return true;
		}
		return false;
	}

	private static float IFDPJFFBKMO(uint PNNMKIICJPD, string IMJEPJKHLDA)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(PNNMKIICJPD, ignoreEmpty: true);
		if (dataById == null)
		{
			LoggerHelper.Error($"[ESWeight] EsItem config not found, cfgId={PNNMKIICJPD}, source={IMJEPJKHLDA}, weight counted as 0");
			return 0f;
		}
		return dataById.HKBKMKOIBMD;
	}

	private static ESEndgameDifficultyLocalState HGAFJLIFGPD(ESEndgameSeasonLocalState DCNCKLOKFJM, IDFNHLFDEMO CNIAKPFKFJF)
	{
		POFMCLCCOME CS_0024_003C_003E8__locals2 = new POFMCLCCOME();
		CS_0024_003C_003E8__locals2.difficulty = CNIAKPFKFJF;
		return DCNCKLOKFJM.DifficultyStates.Find((ESEndgameDifficultyLocalState item) => item != null && item.Difficulty == (int)CS_0024_003C_003E8__locals2.difficulty);
	}

	public GameObject IECJAGFCBJG(Transform NMMILDIJDLE)
	{
		if (NMMILDIJDLE == null)
		{
			return null;
		}
		NBKJEELCDOO nBKJEELCDOO = NEEMGEAACGF;
		if (nBKJEELCDOO == null || string.IsNullOrEmpty(nBKJEELCDOO.BJPHPFFLPPA))
		{
			return null;
		}
		return Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(nBKJEELCDOO.BJPHPFFLPPA + "/ESSeasonOpenLoadingItem.prefab", NMMILDIJDLE);
	}

	public void JPCJLIBCEOC(ulong FJLPDJOIEAI, out HJIDLMLOJGF KMGKMBGJOCK, out int MFKPKHGPOCK)
	{
		KMGKMBGJOCK = HJIDLMLOJGF.None;
		MFKPKHGPOCK = -1;
		int num = JHGMGIMELIM(FJLPDJOIEAI);
		if (num != -1)
		{
			KMGKMBGJOCK = HJIDLMLOJGF.Safe;
			MFKPKHGPOCK = num;
			return;
		}
		int num2 = BHGCGHDILMH(FJLPDJOIEAI);
		if (num2 != -1)
		{
			KMGKMBGJOCK = HJIDLMLOJGF.Bag;
			MFKPKHGPOCK = num2;
		}
	}

	private void GHOJGPPFKNG(NKFIILJOLHB BPNAMLNEDMJ)
	{
		IBGHGNDLIEE.Clear();
		foreach (KeyValuePair<uint, FEGLFGINAAH> item in BPNAMLNEDMJ.IELGFHKONKJ)
		{
			if (item.Key != ACOMAGONNML)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in item.Value.BFHKBDDBDKM)
			{
				IBGHGNDLIEE.Add(item2.Key, item2.Value);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43006u, null);
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Talent");
	}

	public void BOKEHEGMPMK()
	{
		if (!GKGFFBCAEPB)
		{
			GKGFFBCAEPB = true;
			IKCCLPHECNH();
		}
	}

	public static void IJGNHADINMP(NJEDNGHNLKB OIAPNLFMIFI, out Dictionary<uint, uint> BNJNHANLNJH, out uint KPPCEACPGBN, bool MBCEIHEMABI = false)
	{
		BNJNHANLNJH = new Dictionary<uint, uint>();
		KPPCEACPGBN = 0u;
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.JIJPHBCMPGO() == 0)
		{
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById == null || dataById.GFEEDLACBNG == 0)
		{
			return;
		}
		double num = 1.0;
		num = 1.0 - (double)OIAPNLFMIFI.JDCCMEEPBMJ() / (double)OIAPNLFMIFI.JIJPHBCMPGO();
		JNILPBDCFEI jNILPBDCFEI = OIICNCMFOFJ(OIAPNLFMIFI.LPPNHNIELOA, (uint)Mathf.FloorToInt((float)num * 100f));
		if (jNILPBDCFEI == null)
		{
			return;
		}
		if (!MBCEIHEMABI)
		{
			double KPPCEACPGBN2 = 0.0;
			if (jNILPBDCFEI.COJBKELKCPM.OMLJOLDNBOE.Count > 0)
			{
				KPPCEACPGBN2 = (double)jNILPBDCFEI.COJBKELKCPM.DNKINNAGKKE[0] * num;
			}
			if (jNILPBDCFEI.JJOAFLLOEGC.OMLJOLDNBOE.Count > 0)
			{
				KPPCEACPGBN2 += (double)jNILPBDCFEI.JJOAFLLOEGC.DNKINNAGKKE[0];
			}
			IAHAAICCHDJ(ref KPPCEACPGBN2);
			KPPCEACPGBN = (uint)Math.Floor(KPPCEACPGBN2);
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = (MBCEIHEMABI ? jNILPBDCFEI.JMDHKDODJOH : jNILPBDCFEI.NBGJBKAKGMN);
		JHCFGJPMEPJ jHCFGJPMEPJ2 = (MBCEIHEMABI ? jNILPBDCFEI.EKGPBJLPFDI : jNILPBDCFEI.IFAKIAKMOCG);
		if (jHCFGJPMEPJ != null)
		{
			for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
			{
				uint key = jHCFGJPMEPJ.OMLJOLDNBOE[i];
				uint num2 = (uint)Mathf.FloorToInt((float)((double)jHCFGJPMEPJ.DNKINNAGKKE[i] * num));
				if (!BNJNHANLNJH.ContainsKey(key))
				{
					BNJNHANLNJH.set_Item(key, num2);
				}
				else
				{
					BNJNHANLNJH.get_Item(key) += num2;
				}
			}
		}
		if (jHCFGJPMEPJ2 == null)
		{
			return;
		}
		for (int j = 0; j < jHCFGJPMEPJ2.OMLJOLDNBOE.Count; j++)
		{
			uint key2 = jHCFGJPMEPJ2.OMLJOLDNBOE[j];
			uint num3 = jHCFGJPMEPJ2.DNKINNAGKKE[j];
			if (!BNJNHANLNJH.ContainsKey(key2))
			{
				BNJNHANLNJH.set_Item(key2, num3);
			}
			else
			{
				BNJNHANLNJH.get_Item(key2) += num3;
			}
		}
	}

	public List<NJCKIIOFOJA> OFMMEOABMPN()
	{
		if (IOFIKJEOKMP.Count == 0)
		{
			BOGGBGMEAAC();
			KBADIFGHFIC();
		}
		return IOFIKJEOKMP;
	}

	private void COGKHJNJMKD(HBEOMMJEFHP BPNAMLNEDMJ)
	{
		GNMGEEOKGHE = BPNAMLNEDMJ.ACCKFBHMHNN;
	}

	private bool PPAFKLKMNNL(int INBEPFFJIJG)
	{
		int i = 0;
		int num = 0;
		for (; i < DBHFPEFLLHG.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (DBHFPEFLLHG[i].BBIPLPPPFFN == null || DBHFPEFLLHG[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || DBHFPEFLLHG[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				num++;
			}
			if (num >= INBEPFFJIJG)
			{
				return true;
			}
		}
		return false;
	}

	private bool NPPCCIIMBKJ(LPFDAOHDINO GLOMABFJPLO)
	{
		return GLOMABFJPLO switch
		{
			LPFDAOHDINO.Repair => BPHKMBEEBCD(), 
			LPFDAOHDINO.Disassemble => JENGMCLELLH(), 
			LPFDAOHDINO.Buy => OOMGDALMDOJ(), 
			_ => false, 
		};
	}

	public void LBLKOGKECJK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ALEMDBIPCON CS_0024_003C_003E8__locals5 = new ALEMDBIPCON();
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (BFFDDPIMCPH.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals5.flushedChanges = new Dictionary<uint, LCKPDPCMGEC>(BFFDDPIMCPH.Count);
		IFOKLJIECJB iFOKLJIECJB = new IFOKLJIECJB
		{
			APCHGALNNDA = IGPILHKFHDH
		};
		foreach (KeyValuePair<uint, LCKPDPCMGEC> item in BFFDDPIMCPH)
		{
			if (!PCKPNJCMMPC(item.Key))
			{
				iFOKLJIECJB.KIOODIGHIOJ[item.Key] = item.Value;
				CS_0024_003C_003E8__locals5.flushedChanges.set_Item(item.Key, item.Value);
			}
		}
		BFFDDPIMCPH.Clear();
		if (iFOKLJIECJB.KIOODIGHIOJ.Count == 0)
		{
			return;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iFOKLJIECJB, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(43020u, new NCOFFCIKKAN
				{
					FBEPNMGECPC = CS_0024_003C_003E8__locals5.flushedChanges
				});
			}
			CS_0024_003C_003E8__locals5.callback?.Invoke(ret);
		});
	}

	private void PKCNCNNCKBJ(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		AJEFCEBBJOI.Clear();
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		LEDEICLMFHD(BPNAMLNEDMJ.EFOIMHNAKMF);
		LGCMJAFPENO lGCMJAFPENO = JNFHFKHBFNE(ACOMAGONNML);
		foreach (KeyValuePair<uint, uint> item in BPNAMLNEDMJ.DDLLAJJCKPI)
		{
			MPHIDDEJKGE mPHIDDEJKGE = BIFEJCGDEGK(item.Value);
			foreach (PHOLGLFPJLJ item2 in lGCMJAFPENO.PGKHFAIIAJA)
			{
				if (item2.GICFPAGICGE == item.Key)
				{
					AJEFCEBBJOI.set_Item(item2.PLICOCCGIGE, new MCLOGLIHKEN
					{
						PLICOCCGIGE = item2.PLICOCCGIGE,
						OJFCKKAHFIA = (mPHIDDEJKGE?.DDNHJMHGBNL ?? 0),
						BFABGBLGGKE = item.Value
					});
				}
			}
		}
	}

	private void JENDEMPFNDH(JFBPEICECDB BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.KFADGNCMBGM != null)
		{
			Singleton<LOFJLNJOJHC>.Instance.NIBHNHHAANA(BPNAMLNEDMJ.KFADGNCMBGM.KLEOLNBFPKC);
		}
	}

	public static uint JCNKCJOKEDO(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return 0u;
		}
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN?.ACIDBBLGGGK == null)
		{
			return 0u;
		}
		uint num = 0u;
		uint num2 = 0u;
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && !Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(nJEDNGHNLKB.LPPNHNIELOA))
			{
				PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
				if (dataById != null && dataById.CIABAKDFDMN == GLMHFKJLMDP && (num == 0 || dataById.BMEIDPOBFAE >= num2))
				{
					num2 = dataById.BMEIDPOBFAE;
					num = nJEDNGHNLKB.LPPNHNIELOA;
				}
			}
		}
		return num;
	}

	public NJEDNGHNLKB JKAFAGFHFFG(uint GLMHFKJLMDP)
	{
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null || gDHAKPPDOJN.ACIDBBLGGGK == null)
		{
			return null;
		}
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && OIDHIDBPFNI(nJEDNGHNLKB.LPPNHNIELOA))
			{
				return nJEDNGHNLKB;
			}
		}
		return null;
	}

	public static void EBBLGNNJMOO(uint EICKOKPLAJM)
	{
		if (PHGDEAIPMMI(EICKOKPLAJM))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESExclusiveWeaponFirstObtainSeen_{0}_{1}", 1, Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, EICKOKPLAJM);
			BOFKIEFCKOD();
		}
	}

	public static bool EHKDFGMHFMF(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		uint num = JCNKCJOKEDO(GLMHFKJLMDP);
		if (num == 0)
		{
			LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById != null)
			{
				num = dataById.JLIBOCHGJIE;
			}
		}
		if (num != 0 && KMPBPBKIIOO(num))
		{
			return true;
		}
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD();
		uint num3 = Singleton<MHJIIPMGNOD>.Instance.GFAKONEELAL();
		if (num2 != 0 && num3 == GLMHFKJLMDP)
		{
			if (num2 != num && KMPBPBKIIOO(num2))
			{
				return true;
			}
			if (PHGDEAIPMMI(num2))
			{
				return true;
			}
			if (CCJIODPFGED(num2))
			{
				return true;
			}
		}
		return false;
	}

	private int HIKEAMCOKMF(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!FCHHOIGGBJB(1u))
		{
			return 0;
		}
		return 1;
	}

	public void BJJNDLHCCIH(IEBOKFLGDDF IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK?.KFADGNCMBGM == null)
		{
			return;
		}
		if (MBCOBLOPKFF == null)
		{
			MBCOBLOPKFF = new EJAIBCHNOLL();
		}
		uint key = IHIJNGMLPPK.KFADGNCMBGM.BLMGEAEGHLC;
		uint num = IHIJNGMLPPK.KFADGNCMBGM.DMPHBCMIKDG;
		if (MBCOBLOPKFF.ILJDJBABADG.ContainsKey(key))
		{
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = MBCOBLOPKFF.ILJDJBABADG[key];
			if (num < lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				lENOPOHNOGD.CGEIPFNNNGC[(int)num] = new EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG();
				LPBMJHFBMLO();
			}
		}
	}

	public ICBLPFMDILP JFIJLHPNHHD(uint JBNLGMDCFFI)
	{
		foreach (ICBLPFMDILP item in DOBBAMGDGAL())
		{
			if (item.LIBJHDKCLGM.IHCHOJFOAAJ == JBNLGMDCFFI)
			{
				return item;
			}
		}
		return null;
	}

	public void GGPNBADIGDA(uint MFKPKHGPOCK, HJIDLMLOJGF PAPJDGEPNMB, uint FPMDDOFEMNJ, HJIDLMLOJGF NIBPJNFAFLJ, FPMEMJGMAJF JJKNCOLEFOO = null, bool LMHPDDMLPBM = false)
	{
		BNHIOIONJHF CS_0024_003C_003E8__locals11 = new BNHIOIONJHF();
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		NJEDNGHNLKB nJEDNGHNLKB = LBHFJAEFBBA(PAPJDGEPNMB, MFKPKHGPOCK, 0u, out var LOILLEENKPO, 0uL);
		if (!LOILLEENKPO || nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0 || nJEDNGHNLKB.PLOJGEPEHHL == 0)
		{
			LoggerHelper.Error($"插件装备失败，源格子没有物品，类型 {PAPJDGEPNMB}，索引 {MFKPKHGPOCK}");
			return;
		}
		NJEDNGHNLKB nJEDNGHNLKB2 = LBHFJAEFBBA(NIBPJNFAFLJ, FPMDDOFEMNJ, 0u, out var LOILLEENKPO2, 0uL);
		if (!LOILLEENKPO2 || nJEDNGHNLKB2 == null || nJEDNGHNLKB2.LPPNHNIELOA == 0 || nJEDNGHNLKB2.PLOJGEPEHHL == 0 || nJEDNGHNLKB2.NMKNFHAPBBA == null)
		{
			LoggerHelper.Error($"插件装备失败，目标格子没有物品，类型 {NIBPJNFAFLJ}，索引 {FPMDDOFEMNJ}");
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
		if (dataById == null || (long)dataById.NLCEOGLCJCH != 316)
		{
			LoggerHelper.Error($"插件装备失败，源格子物品配置错误，CfgId {nJEDNGHNLKB.LPPNHNIELOA}");
			return;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nJEDNGHNLKB2.LPPNHNIELOA);
		if (dataById2 == null || (long)dataById2.NLCEOGLCJCH != 305)
		{
			LoggerHelper.Error($"插件装备失败，目标格子物品配置错误，CfgId {nJEDNGHNLKB2.LPPNHNIELOA}");
			return;
		}
		if (!FDIDAOBCPIN.ContainsKey(PAPJDGEPNMB) || !FDIDAOBCPIN.ContainsKey(NIBPJNFAFLJ))
		{
			LoggerHelper.Error($"插件装备失败，格子类型错误，源格子类型 {PAPJDGEPNMB}，目标格子类型 {NIBPJNFAFLJ}");
			return;
		}
		PIFPDLFAIHL dataById3 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
		if (dataById3 == null)
		{
			return;
		}
		KNAOGKHFFAI dataById4 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(nJEDNGHNLKB2.LPPNHNIELOA);
		if (dataById4 == null)
		{
			return;
		}
		HNIMGGOKOGD dataById5 = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById4.NLCEOGLCJCH);
		if (dataById5 == null || dataById5.CHOGLLNJEDP != dataById3.NLCEOGLCJCH)
		{
			LoggerHelper.Error($"插件装备失败，目标装备类型 {dataById5?.CHOGLLNJEDP} 不满足插件要求的装备类型 {dataById3.NLCEOGLCJCH}");
			return;
		}
		IIMIJKPMDCF iMBDBDFDNLH = FDIDAOBCPIN.get_Item(PAPJDGEPNMB);
		IIMIJKPMDCF iMBDBDFDNLH2 = FDIDAOBCPIN.get_Item(NIBPJNFAFLJ);
		NJEDNGHNLKB nJEDNGHNLKB3 = new NJEDNGHNLKB(nJEDNGHNLKB2);
		if (nJEDNGHNLKB3.NMKNFHAPBBA.PNJDHEGNJDL.Count == 0)
		{
			nJEDNGHNLKB3.NMKNFHAPBBA.PNJDHEGNJDL.Add(0u);
		}
		nJEDNGHNLKB3.NMKNFHAPBBA.PNJDHEGNJDL[0] = nJEDNGHNLKB.LPPNHNIELOA;
		CS_0024_003C_003E8__locals11.msg = new AIGIEGOJEOJ();
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH3 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
		{
			NLCEOGLCJCH = iMBDBDFDNLH,
			DMPHBCMIKDG = MFKPKHGPOCK,
			BBIPLPPPFFN = null
		};
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH4 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
		{
			NLCEOGLCJCH = iMBDBDFDNLH2,
			DMPHBCMIKDG = FPMDDOFEMNJ,
			BBIPLPPPFFN = nJEDNGHNLKB3
		};
		CS_0024_003C_003E8__locals11.msg.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
		{
			JIGEFNHJBBE = iMBDBDFDNLH3,
			KHCFIGIJBHG = iMBDBDFDNLH4
		});
		bool flag = nJEDNGHNLKB2.NMKNFHAPBBA.PNJDHEGNJDL.Count != 0 && nJEDNGHNLKB2.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0;
		CS_0024_003C_003E8__locals11.oldGemId = (flag ? nJEDNGHNLKB2.NMKNFHAPBBA.PNJDHEGNJDL[0] : 0u);
		CS_0024_003C_003E8__locals11.onSent = (int ret) =>
		{
			if (ret == -1000001 && CS_0024_003C_003E8__locals11.oldGemId != 0)
			{
				OHMMOCMKKKK(CS_0024_003C_003E8__locals11.oldGemId);
			}
			CS_0024_003C_003E8__locals11.callback?.Invoke(ret);
		};
		if (LMHPDDMLPBM)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(CS_0024_003C_003E8__locals11.msg, CS_0024_003C_003E8__locals11.onSent);
			return;
		}
		if (flag)
		{
			OIJFLKHENML dataById6 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals11.oldGemId, ignoreEmpty: true);
			MessageBox.CEBEEOFFCCD("ESAttachmentEquipTip", HOMJKCMHFCE.OEFJKLGKDEC(2012011, (dataById6 != null) ? dataById6.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty), () =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)((short[])/*Error near IL_0002: Stack underflow*/)[6])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ < ~(~/*Error near IL_000e: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0012: Stack underflow*/- /*Error near IL_0012: Stack underflow*/;
				/*Error near IL_0012: ldloc 3 (out-of-bounds)*/;
				/*Error near IL_0013: Read out of bounds.*/;
			}, null, GAMGJNIMBJF: true);
			return;
		}
		MessageBox.FJCKNDEFDKB(null, HOMJKCMHFCE.OEFJKLGKDEC(2012004), null, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)((short[])/*Error near IL_0002: Stack underflow*/)[6])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < ~(~/*Error near IL_000e: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0012: Stack underflow*/- /*Error near IL_0012: Stack underflow*/;
			/*Error near IL_0012: ldloc 3 (out-of-bounds)*/;
			/*Error near IL_0013: Read out of bounds.*/;
		}, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
	}

	public static Sprite GILPHDGMGHH(DBBJEGLKHPI DCLLAGDHOLF)
	{
		if (DCLLAGDHOLF == null || string.IsNullOrEmpty(DCLLAGDHOLF.BAJOLIPDNKG))
		{
			return null;
		}
		return APCFNMEIDEM.CBCCOEEJCOB(DCLLAGDHOLF.BAJOLIPDNKG);
	}

	private bool GABLGKJKJDF(PHOLGLFPJLJ EKKHGACDHMG)
	{
		if (EKKHGACDHMG == null || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < EKKHGACDHMG.MLAEDLJIODF)
		{
			return false;
		}
		return GFBACICECDP >= EKKHGACDHMG.NENHDKGDBID;
	}

	private static bool PPAMCKIGPKN(uint EICKOKPLAJM)
	{
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		PPGOHCILCML pPGOHCILCML = CGNBCNILFLP(dataById?.CIABAKDFDMN ?? 0, num + 1);
		if (pPGOHCILCML == null)
		{
			return false;
		}
		uint oHPOBJEJKKA = 0u;
		if (pPGOHCILCML.ADHCFGNDGDI?.DNKINNAGKKE != null && pPGOHCILCML.ADHCFGNDGDI.DNKINNAGKKE.Count > 0)
		{
			oHPOBJEJKKA = pPGOHCILCML.ADHCFGNDGDI.DNKINNAGKKE[0];
		}
		Dictionary<uint, uint> eDHNICGGLIA = new Dictionary<uint, uint>();
		PJLNFNOFKBP(pPGOHCILCML.CAGJEAGFFID, eDHNICGGLIA);
		return BBHCOLBNPCP(eDHNICGGLIA, oHPOBJEJKKA);
	}

	public int FNDJBJHHHLD(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null || DMLAAAJAFLL.GMIPMGAEFIL == null || DMLAAAJAFLL.GMIPMGAEFIL.Count == 0)
		{
			return 0;
		}
		uint num = KLFPHKLJFPM(DMLAAAJAFLL);
		for (int i = 0; i < DMLAAAJAFLL.GMIPMGAEFIL.Count; i++)
		{
			if (DMLAAAJAFLL.GMIPMGAEFIL[i] == num)
			{
				return i;
			}
		}
		if (num < DMLAAAJAFLL.GMIPMGAEFIL.Count)
		{
			return (int)num;
		}
		return 0;
	}

	private static bool ACEFIFCAKAN(NJEDNGHNLKB OIAPNLFMIFI, out int KLMJCDOJJGP)
	{
		KLMJCDOJJGP = 100;
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return false;
		}
		if (OIAPNLFMIFI.CGAPMPDELHE == null && OIAPNLFMIFI.NMKNFHAPBBA == null && OIAPNLFMIFI.PEHCALJNMGF == null)
		{
			return false;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null || dataById.GFEEDLACBNG == 0)
		{
			return false;
		}
		int num = (int)dataById.GFEEDLACBNG;
		if (num == 0)
		{
			return false;
		}
		KLMJCDOJJGP = Mathf.CeilToInt((float)OIAPNLFMIFI.JDCCMEEPBMJ() / (float)num * 100f);
		return true;
	}

	private void AKAPPNFHKEC()
	{
		IELDJAOKDBD = null;
		AGDCLMPLBOO.Clear();
	}

	public List<uint> EGDOBHKGKPO(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		List<uint> list = new List<uint>();
		if (DMLAAAJAFLL == null)
		{
			return list;
		}
		if (GCGMGECDLOD(DMLAAAJAFLL.LCBPLJMNEAE, out var IMBDBDFDNLH) && IMBDBDFDNLH.IBIIBPHPJPB == LCKPDPCMGEC.FMIKMODLPGJ.ShortcutKeys && IMBDBDFDNLH.DGIENFPNLBA?.NGPLBKNLJNP != null)
		{
			for (int i = 0; i < IMBDBDFDNLH.DGIENFPNLBA.NGPLBKNLJNP.Count; i++)
			{
				list.Add(IMBDBDFDNLH.DGIENFPNLBA.NGPLBKNLJNP[i]);
			}
			return list;
		}
		MCGFHAHPJIC(DMLAAAJAFLL, list);
		return list;
	}

	public static void MHGKKOPCKBL(List<uint> OGFBNDOECKG)
	{
		if (OGFBNDOECKG == null)
		{
			return;
		}
		OGFBNDOECKG.Clear();
		LKPKEOCIFAI.MNPEKGHPONG.ForcePreLoadAll();
		List<KMFHNLHHFJK> list = LKPKEOCIFAI.MNPEKGHPONG.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			KMFHNLHHFJK kMFHNLHHFJK = list.get_Item(i);
			if (kMFHNLHHFJK != null && (BMEDDPJLDFH(kMFHNLHHFJK) || kMFHNLHHFJK.DJKLINDEHIN))
			{
				OGFBNDOECKG.Add(kMFHNLHHFJK.IHCHOJFOAAJ);
			}
		}
	}

	public int PMOHDODOMPL(NJEDNGHNLKB BFOCBPJKLFC, KPNIDJECOML EFKLPICPEEE)
	{
		if (BFOCBPJKLFC == null || BFOCBPJKLFC.LPPNHNIELOA == 0)
		{
			return 0;
		}
		IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(BFOCBPJKLFC.LPPNHNIELOA);
		if (dataById == null)
		{
			return 0;
		}
		FEFLNFPDAKK dataById2 = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.ABPPMKJLBDD);
		if (dataById2 != null && dataById2.IBCKNHDOMOB.ContainsKey((int)EFKLPICPEEE))
		{
			int mKHOIJGNIIM = BCGEKJCMHKH(BFOCBPJKLFC, dataById.DCECEBIHNBH, EFKLPICPEEE);
			return KGOKILAGIJJ(dataById2.IBCKNHDOMOB[(int)EFKLPICPEEE], mKHOIJGNIIM);
		}
		return 0;
	}

	private static uint NALKLIMJHCJ(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		uint num = LAEIBOLIDDF(DMLAAAJAFLL);
		if (DMLAAAJAFLL?.GMIPMGAEFIL == null || DMLAAAJAFLL.GMIPMGAEFIL.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < DMLAAAJAFLL.GMIPMGAEFIL.Count; i++)
		{
			if (DMLAAAJAFLL.GMIPMGAEFIL[i] == num)
			{
				return num;
			}
		}
		if (num < DMLAAAJAFLL.GMIPMGAEFIL.Count)
		{
			return DMLAAAJAFLL.GMIPMGAEFIL[(int)num];
		}
		return DMLAAAJAFLL.GMIPMGAEFIL[0];
	}

	public uint DIDNONGJHMA()
	{
		uint num = 0u;
		foreach (JIBNNNKHFIB item in DBHFPEFLLHG)
		{
			num += item.BBIPLPPPFFN.NDMCPDABGCC();
		}
		foreach (JIBNNNKHFIB item2 in BIJLBGOACGE)
		{
			num += item2.BBIPLPPPFFN.NDMCPDABGCC();
		}
		foreach (NJEDNGHNLKB item3 in CDLJNFDMLKC)
		{
			num += item3.NDMCPDABGCC();
			if (item3.NMKNFHAPBBA != null && item3.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && item3.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
			{
				uint num2 = item3.NMKNFHAPBBA.PNJDHEGNJDL[0];
				CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(num2);
				num += dataById.NBCBPAOLOCN;
			}
		}
		foreach (uint item4 in Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH())
		{
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(item4);
			if (gDHAKPPDOJN == null)
			{
				continue;
			}
			foreach (NJEDNGHNLKB item5 in gDHAKPPDOJN.PPBLDKLONID)
			{
				num += item5.NDMCPDABGCC();
			}
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.OKPIFHHGFAN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.PLOJGEPEHHL > 0)
			{
				num += nJEDNGHNLKB.NDMCPDABGCC();
			}
			NJEDNGHNLKB jFAPFGPBLIB = EBHGMHPHHAE(item4, out var _);
			int num3 = GMLIHOJGGNB(jFAPFGPBLIB);
			for (int i = 0; i < num3; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB2 = FLMOFCJKOJJ(jFAPFGPBLIB, i);
				if (nJEDNGHNLKB2 != null && nJEDNGHNLKB2.LPPNHNIELOA != 0)
				{
					num += nJEDNGHNLKB2.NDMCPDABGCC();
				}
			}
		}
		return num;
	}

	public uint JDKKCIDFKKF(int JFDBEBMJNEE)
	{
		for (uint num = 2u; num <= 3; num++)
		{
			uint num2 = (GNMGEEOKGHE.ContainsKey(num) ? GNMGEEOKGHE[num] : 0u);
			List<MKBFNLJLDMB> list = FEDIFFBFFOP(num);
			if (num2 + JFDBEBMJNEE < list.Count)
			{
				return list.get_Item((int)(num2 + JFDBEBMJNEE)).IHCHOJFOAAJ;
			}
			JFDBEBMJNEE = (int)(JFDBEBMJNEE - (list.Count - num2));
		}
		return 0u;
	}

	public void MAOJEJBBIJA(uint JBNLGMDCFFI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KKOAIGBJMPG kKOAIGBJMPG = new KKOAIGBJMPG();
		kKOAIGBJMPG.HLGOBEKGCCA = JBNLGMDCFFI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kKOAIGBJMPG, JJKNCOLEFOO);
	}

	public int GPALFHLABGM(ulong FJLPDJOIEAI, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			GDHAKPPDOJN value = item.Value;
			if (value == null || value.PPBLDKLONID == null)
			{
				continue;
			}
			for (int i = 0; i < value.PPBLDKLONID.Count; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB = value.PPBLDKLONID[i];
				if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == FJLPDJOIEAI)
				{
					GLMHFKJLMDP = value.OMPKIALFHKL;
					return i;
				}
			}
		}
		return -1;
	}

	public bool NEJBDBNDGDJ()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("ESEndgameActionDeclarationViewed") == 1;
	}

	private void LPPDEBKHGMP()
	{
		if (!GDOOFMLCGOM)
		{
			GDOOFMLCGOM = true;
			PDOOFGOGJGE();
		}
	}

	public bool FPNNAOADHGL()
	{
		if (!PDCKDNMAHOJ(LPFDAOHDINO.Repair) && !PDCKDNMAHOJ(LPFDAOHDINO.Disassemble))
		{
			return PDCKDNMAHOJ(LPFDAOHDINO.Buy);
		}
		return true;
	}

	public static int OMPHPKNLEAE(NJEDNGHNLKB OIAPNLFMIFI, int KJIHJJBIAOP, int HPIPLBANFCC)
	{
		if (OIAPNLFMIFI == null || HPIPLBANFCC == 0 || KJIHJJBIAOP == 0)
		{
			return HPIPLBANFCC;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.LPPNHNIELOA);
		if (oIJFLKHENML == null)
		{
			return HPIPLBANFCC;
		}
		int mKHOIJGNIIM = 10000;
		if (oIJFLKHENML.PAPJDGEPNMB == 305)
		{
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null)
			{
				mKHOIJGNIIM = GKMCNMJLBAN(OIAPNLFMIFI, dataById.DCECEBIHNBH, (KPNIDJECOML)KJIHJJBIAOP);
			}
		}
		else if (oIJFLKHENML.PAPJDGEPNMB == 306)
		{
			IJJCGHOAMOD dataById2 = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById2 != null)
			{
				mKHOIJGNIIM = BCGEKJCMHKH(OIAPNLFMIFI, dataById2.DCECEBIHNBH, (KPNIDJECOML)KJIHJJBIAOP);
			}
		}
		return KGOKILAGIJJ(HPIPLBANFCC, mKHOIJGNIIM);
	}

	private int BKHBIFFNAIN(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is GGKNNFIEMNN gGKNNFIEMNN))
		{
			return 0;
		}
		int num = 0;
		CEOGPBEHIGH dataById = LKPKEOCIFAI.EDGCJJOPEAB.GetDataById(gGKNNFIEMNN.AKLDKDNDKIP);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (HKHOPHKBBJC(item) == PNJFNFMIEAA.CanReceive)
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool HJLHIMOICON(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && GCGMGECDLOD(DMLAAAJAFLL.LCBPLJMNEAE, out var IMBDBDFDNLH))
		{
			return IMBDBDFDNLH.IBIIBPHPJPB == LCKPDPCMGEC.FMIKMODLPGJ.OptionId;
		}
		return false;
	}

	public static bool PADHGDBCHKO()
	{
		if (!LOLOGPEIPDN())
		{
			return NMPJCDFNHNJ();
		}
		return true;
	}

	public bool JIGEIHJECAC(uint DHIALHLNLFH, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = "";
		AMCLFFAAJHO dataById = LKPKEOCIFAI.OJHKALIICCA.GetDataById(ACOMAGONNML);
		if (dataById == null)
		{
			return true;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById.ACFFDNHHDGH)
		{
			MOCNOCHBIGD = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2020107), NJLJGIPKOMP.DPNHHMCGAOC(dataById.ACFFDNHHDGH));
			return false;
		}
		uint result = 0u;
		string[] array = dataById.AJKJLCIDBCL.Split(':');
		if (array.Length == 2 && array[0] == "12")
		{
			string[] array2 = array[1].Split('-');
			if (array2.Length == 2)
			{
				uint.TryParse(array2[0], out result);
			}
		}
		if (result != 0 && !Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(result))
		{
			HADMJIALLOH dataById2 = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(result);
			MOCNOCHBIGD = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2020108), dataById2?.LOFOELMBDBM.EFBNCCHMFCE ?? "");
			return false;
		}
		return true;
	}

	private void GGIBELJDILD()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FPKKDJBNLOE>(AFKDMDMGOAJ.MsgScDarkovGetSetting, EJFOGFCEPEA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MKLELFJMLDG>(AFKDMDMGOAJ.MsgScDarkovSetSetting, JFINGHFKGOP);
	}

	private void IFOACMFMFAO(EIMLCDNCGCF BIHIMCJHPMB)
	{
		if (BIHIMCJHPMB == null)
		{
			return;
		}
		JDGMFANNKDN = BIHIMCJHPMB.OFCHBADIANN;
		NEPIGKEELMD = BIHIMCJHPMB.LDGIGHCJCIM;
		LKIGHCGLHBM = BIHIMCJHPMB.JOGOJKHFGPD;
		FHBNFMCDNFB.Clear();
		foreach (KeyValuePair<uint, uint> item in BIHIMCJHPMB.NLDIEBOKMDP)
		{
			FHBNFMCDNFB[item.Key] = (INCOCGJCMFI)item.Value;
		}
	}

	public bool DHPCFFFNGJD(uint DAGPNEBGFIN, uint PPMNMOGCDIH, out uint FMCENGIPMGM, out string DNJPLCHAPBJ)
	{
		FMCENGIPMGM = 0u;
		DNJPLCHAPBJ = string.Empty;
		if (DAGPNEBGFIN == 0 || PPMNMOGCDIH == 0)
		{
			return false;
		}
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(DAGPNEBGFIN, ignoreEmpty: true);
		if (dataById?.BJDMOALHPPO == null || dataById.BJDMOALHPPO.Count == 0)
		{
			return false;
		}
		uint num = LEOJKEKFGBB(dataById);
		LBADOFKCMAH dataById2 = LKPKEOCIFAI.AGIEEKFHDMF.GetDataById(num, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return false;
		}
		uint num2 = dataById2.OHJLECHDIDJ;
		LKPKEOCIFAI.AGIEEKFHDMF.ForcePreLoadAll();
		List<LBADOFKCMAH> list = LKPKEOCIFAI.AGIEEKFHDMF.GetList();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LBADOFKCMAH lBADOFKCMAH = list.get_Item(i);
			if (lBADOFKCMAH == null || lBADOFKCMAH.OHJLECHDIDJ != num2 || lBADOFKCMAH.IHCHOJFOAAJ == num)
			{
				continue;
			}
			List<uint> list2 = APDFNBMHHLJ(lBADOFKCMAH.IHCHOJFOAAJ);
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) == PPMNMOGCDIH)
				{
					FMCENGIPMGM = lBADOFKCMAH.IHCHOJFOAAJ;
					DNJPLCHAPBJ = ((lBADOFKCMAH.MLIFPOFBLAD != null) ? lBADOFKCMAH.MLIFPOFBLAD.EFBNCCHMFCE : string.Empty);
					return true;
				}
			}
		}
		return false;
	}

	public List<int> CHOBOKFPGMJ(HJIDLMLOJGF PAPJDGEPNMB, int PCLAANFNHBN)
	{
		List<int> result = new List<int>();
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Repo:
			result = JFMPLHKALAF(PCLAANFNHBN);
			break;
		case HJIDLMLOJGF.Bag:
			result = DBOJPAIHBEB(PCLAANFNHBN);
			break;
		case HJIDLMLOJGF.Safe:
			result = KFPLPONMDCB(PCLAANFNHBN);
			break;
		case HJIDLMLOJGF.Season:
			result = PAENOOKFNKG(PCLAANFNHBN);
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			result = DJLBDLLACDG(PCLAANFNHBN);
			break;
		case HJIDLMLOJGF.Fast:
			result = PFODCPFFLGI(PCLAANFNHBN);
			break;
		}
		return result;
	}

	private static bool GBFEPBKKFGA(uint LKJJDDCIOML, int MFKPKHGPOCK)
	{
		PBIFNEAGFBN CS_0024_003C_003E8__locals4 = new PBIFNEAGFBN();
		CS_0024_003C_003E8__locals4.weaponType = LKJJDDCIOML;
		CS_0024_003C_003E8__locals4.slotIndex = MFKPKHGPOCK;
		return EPLFPHMMFAL(306, (uint cfgId) => IGBDPHCLNIA(cfgId, CS_0024_003C_003E8__locals4.weaponType, CS_0024_003C_003E8__locals4.slotIndex));
	}

	private void EANCPPMMBBO()
	{
	}

	private void FEGKAMGCANJ(LFDFIFBFDOJ DMLAAAJAFLL, bool MJIACLPNHCI)
	{
		if (DMLAAAJAFLL.DFALODJPFCH == 1)
		{
			PIPJGENOOGJ(DMLAAAJAFLL.LCBPLJMNEAE, MJIACLPNHCI ? MAKMGCCJDMC(DMLAAAJAFLL) : FNOFDOFBMKM(DMLAAAJAFLL));
		}
		else if (DMLAAAJAFLL.DFALODJPFCH == 2)
		{
			NCPEGIEHKOO(DMLAAAJAFLL.LCBPLJMNEAE, MJIACLPNHCI ? NALKLIMJHCJ(DMLAAAJAFLL) : DDODMMPJLPG(DMLAAAJAFLL));
		}
		else if (DMLAAAJAFLL.DFALODJPFCH == 3 && !PCKPNJCMMPC(DMLAAAJAFLL.LCBPLJMNEAE))
		{
			List<uint> list = new List<uint>();
			GCCJCJCMNEM(DMLAAAJAFLL, MJIACLPNHCI, list);
			BNFAMALJOFN(DMLAAAJAFLL.LCBPLJMNEAE, list);
		}
	}

	public static void IJOJPIAOPKE(IList<HEOKCNMKBJH> BGEBNFNDGLK, Func<KPNIDJECOML, int?> IOACKHAMFAJ, List<KHCACHCHBKD> IHGGDAAAJIO)
	{
		if (BGEBNFNDGLK == null || IOACKHAMFAJ == null || IHGGDAAAJIO == null)
		{
			return;
		}
		for (int i = 0; i < BGEBNFNDGLK.Count; i++)
		{
			HEOKCNMKBJH hEOKCNMKBJH = BGEBNFNDGLK.get_Item(i);
			if (hEOKCNMKBJH != null && !hEOKCNMKBJH.MBDCKNPMEJK)
			{
				int? num = IOACKHAMFAJ((KPNIDJECOML)hEOKCNMKBJH.BJHIGAPDGBP);
				if (num.HasValue && BLIHCIBNHFD(hEOKCNMKBJH, num.Value))
				{
					IHGGDAAAJIO.Add(new KHCACHCHBKD
					{
						DLKKBCBFDIO = hEOKCNMKBJH,
						DNKINNAGKKE = num.Value
					});
				}
			}
		}
	}

	private static List<MKBFNLJLDMB> FEDIFFBFFOP(uint PAPJDGEPNMB)
	{
		ODPMHKIPACK();
		return LMGCBNBPFIO.get_Item(PAPJDGEPNMB);
	}

	public int MFEAKPAKGLK(ulong FJLPDJOIEAI)
	{
		for (int i = 0; i < FPGCLNKFNBB.Count; i++)
		{
			if (FPGCLNKFNBB[i] == FJLPDJOIEAI)
			{
				return i;
			}
		}
		return -1;
	}

	public bool LJJHEOOGLID(uint AIHEPMBNIJA, uint MFKPKHGPOCK)
	{
		return KAMDHNBNPIH(new Dictionary<uint, List<uint>> { 
		{
			AIHEPMBNIJA,
			new List<uint> { MFKPKHGPOCK }
		} });
	}

	private static float MAKMGCCJDMC(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL?.PMLFNBOKDLB == null || DMLAAAJAFLL.PMLFNBOKDLB.Count == 0 || string.IsNullOrEmpty(DMLAAAJAFLL.PMLFNBOKDLB[0]))
		{
			return 0f;
		}
		if (!float.TryParse(DMLAAAJAFLL.PMLFNBOKDLB[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0f;
		}
		return result;
	}

	private void JFINGHFKGOP(MKLELFJMLDG BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.JAOPCPGBOCD != null)
		{
			KKODEPNADAE = BPNAMLNEDMJ.JAOPCPGBOCD;
		}
	}

	public uint AKHNMLFBABO(uint AIHEPMBNIJA)
	{
		return FDLPCOMEKOB(AIHEPMBNIJA)?.CBLHHMLLKCE ?? 0;
	}

	public bool KAMDHNBNPIH(Dictionary<uint, List<uint>> JECBGEOBEFN)
	{
		if (JECBGEOBEFN == null || JECBGEOBEFN.Count == 0)
		{
			return true;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, List<uint>> item in JECBGEOBEFN)
		{
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = FDLPCOMEKOB(item.Key);
			if (lENOPOHNOGD == null || item.Value == null)
			{
				continue;
			}
			for (int i = 0; i < item.Value.Count; i++)
			{
				uint num = item.Value.get_Item(i);
				if (num >= lENOPOHNOGD.CGEIPFNNNGC.Count)
				{
					continue;
				}
				EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)num];
				if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
				{
					continue;
				}
				BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(bJOFKALNDIG.PJANDAKLMFD, ignoreEmpty: true);
				if (dataById == null)
				{
					continue;
				}
				uint num2 = bJOFKALNDIG.OHFFKFNEOPP;
				if (num2 != 0)
				{
					if (dictionary.ContainsKey(dataById.HFECNFHCGGM))
					{
						dictionary.get_Item(dataById.HFECNFHCGGM) += num2;
					}
					else
					{
						dictionary.set_Item(dataById.HFECNFHCGGM, num2);
					}
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return true;
		}
		return HFMECIPLIPH(dictionary);
	}

	private void DBDMLCMCNCB(NNDHMCGLOCL IHIJNGMLPPK)
	{
		IMJAFLCHPPM.Clear();
		foreach (KeyValuePair<uint, MKBLPBHKKOK.CFGNNNFCJLL.OLODDNJKKEK.FDIAIMNFDBK.BOONAANMPMJ> item in IHIJNGMLPPK.NMDMIFEDCHK.EOPKFCBMNLG)
		{
			IMJAFLCHPPM.AddRange(item.Value.ACKBJCHJADL);
		}
		AGDPHBOENHA(IMJAFLCHPPM);
		CNKEFJEFPBB = HKDOGJLBAGM();
		GAHJAKLAMEO = IHIJNGMLPPK.NMDMIFEDCHK.FMGBEOFMIDM;
		JOMPIFGDLHP(IHIJNGMLPPK.NMDMIFEDCHK.DOKPKGPNOMB);
	}

	public void EAADHCANEMA(GFBMOEAPICE GCOGANNPGLI)
	{
		if (GCOGANNPGLI == null)
		{
			return;
		}
		foreach (GFBMOEAPICE.MCIKDKGAHPM.AKFOLKCHNMI item in GCOGANNPGLI.GNDLPDGPEAF)
		{
			foreach (GFBMOEAPICE.MCIKDKGAHPM.EONHDCEJMOJ item2 in item.OEODGACFJPM)
			{
				if (!item2.HHNLCPGAEGH && item2.KJFMCPPHGKL != 0)
				{
					if (!JJKOMGEJBJN.TryGetValue(GCOGANNPGLI.BLJAOABPEEF, out var value))
					{
						value = new Dictionary<uint, uint>();
						JJKOMGEJBJN.set_Item(GCOGANNPGLI.BLJAOABPEEF, value);
					}
					value.TryGetValue(item2.KJFMCPPHGKL, out var value2);
					value.set_Item(item2.KJFMCPPHGKL, value2 + 1);
				}
			}
		}
	}

	private void MJFDKALPODN(uint PEPBEAFNFPJ, LCKPDPCMGEC IJMFHBICFGE)
	{
		if (PEPBEAFNFPJ != 0 && IJMFHBICFGE != null)
		{
			BFFDDPIMCPH.set_Item(PEPBEAFNFPJ, IJMFHBICFGE);
			MAMCOIKKKBO().EEJDOMEICDN[PEPBEAFNFPJ] = IJMFHBICFGE;
		}
	}

	private void PDOOFGOGJGE()
	{
		LKPKEOCIFAI.AAOENJNEJFK.ForcePreLoadAll();
		HEHDHPJHILO.Clear();
		OCNJFKELEBI.Clear();
		KPNACCFADJH = 0u;
		foreach (GGKCKLIDHPP item in LKPKEOCIFAI.AAOENJNEJFK.GetList())
		{
			if (!HEHDHPJHILO.TryGetValue(item.DPLHHPDKJNG, out var value))
			{
				value = new Dictionary<uint, List<uint>>();
				HEHDHPJHILO.set_Item(item.DPLHHPDKJNG, value);
			}
			if (!value.TryGetValue(item.MOODIJJGNPB, out var value2))
			{
				value2 = new List<uint>();
				value.set_Item(item.MOODIJJGNPB, value2);
			}
			if (!value2.Contains(item.FFEKGHBPMJC))
			{
				value2.Add(item.FFEKGHBPMJC);
			}
			if (!OCNJFKELEBI.TryGetValue(item.FFEKGHBPMJC, out var value3))
			{
				value3 = new Dictionary<uint, uint>();
				OCNJFKELEBI.set_Item(item.FFEKGHBPMJC, value3);
			}
			value3.set_Item(item.JGJGOCGDKLI, item.BJHIGAPDGBP);
			if (item.MOODIJJGNPB > KPNACCFADJH)
			{
				KPNACCFADJH = item.MOODIJJGNPB;
			}
		}
		foreach (Dictionary<uint, List<uint>> value4 in HEHDHPJHILO.Values)
		{
			foreach (List<uint> value5 in value4.Values)
			{
				value5.Sort();
			}
		}
	}

	public int LPNOCCPNNDP()
	{
		return OOIPOLEAMIG(AECCNIIGOJK.DismantleEquipQuality);
	}

	private void OECEPCEKPAH(MJBAIIGACNI BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.KPHCPDGPJBC != KDOELMBKJIM)
		{
			return;
		}
		LKIGHCGLHBM = BPNAMLNEDMJ.JOGOJKHFGPD;
		if (BPNAMLNEDMJ.MJCJGJMKAGE == HBDLCJFLECG.GetTypeAll)
		{
			for (uint num = 1u; num <= BPNAMLNEDMJ.BPFEPODOAGF; num++)
			{
				uint num2 = (uint)(FHBNFMCDNFB.TryGetValue(num, out var value) ? value : INCOCGJCMFI.None);
				FHBNFMCDNFB[num] = (INCOCGJCMFI)(num2 | 1);
				if (JDGMFANNKDN != INCOCGJCMFI.Base)
				{
					FHBNFMCDNFB[num] |= INCOCGJCMFI.AdvanceOne;
				}
			}
		}
		else if (BPNAMLNEDMJ.MJCJGJMKAGE == HBDLCJFLECG.GetTypeNone && BPNAMLNEDMJ.BPFEPODOAGF != 0)
		{
			uint num3 = ((BPNAMLNEDMJ.NLCEOGLCJCH == INCOCGJCMFI.Base) ? 1u : 2u);
			uint num4 = (uint)(FHBNFMCDNFB.TryGetValue(BPNAMLNEDMJ.BPFEPODOAGF, out var value2) ? value2 : INCOCGJCMFI.None);
			FHBNFMCDNFB[BPNAMLNEDMJ.BPFEPODOAGF] = (INCOCGJCMFI)(num4 | num3);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
	}

	private uint INPMGONIEFA(uint KOKKEMABOMA, uint DMPPOHIHHBJ)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null || dataById2 == null)
		{
			return DMPPOHIHHBJ;
		}
		uint num = dataById.GFEMJCHPHMD;
		uint num2 = DMPPOHIHHBJ;
		foreach (JIBNNNKHFIB item in HPEGFJANGJD)
		{
			if (item != null && item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.PLOJGEPEHHL != 0 && item.BBIPLPPPFFN.LPPNHNIELOA == KOKKEMABOMA && item.BBIPLPPPFFN.PLOJGEPEHHL < num)
			{
				uint num3 = num - (uint)item.BBIPLPPPFFN.PLOJGEPEHHL;
				if (num3 >= num2)
				{
					return 0u;
				}
				num2 -= num3;
			}
		}
		foreach (JIBNNNKHFIB item2 in DBHFPEFLLHG)
		{
			if (item2 != null && item2.BBIPLPPPFFN != null && item2.BBIPLPPPFFN.PLOJGEPEHHL != 0 && item2.BBIPLPPPFFN.LPPNHNIELOA == KOKKEMABOMA && item2.BBIPLPPPFFN.PLOJGEPEHHL < num)
			{
				uint num4 = num - (uint)item2.BBIPLPPPFFN.PLOJGEPEHHL;
				if (num4 >= num2)
				{
					return 0u;
				}
				num2 -= num4;
			}
		}
		return num2;
	}

	private List<int> PFODCPFFLGI(int INBEPFFJIJG)
	{
		List<int> list = new List<int>();
		int i = 0;
		int num = 0;
		for (; i < FPGCLNKFNBB.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (FPGCLNKFNBB[i] == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public void OPPOJGKANGI()
	{
		JEJCMIEDHAP = EKOEKCAODMP.None;
	}

	public bool HFDKPBIHBOM(LPFDAOHDINO GLOMABFJPLO)
	{
		if (GLOMABFJPLO == LPFDAOHDINO.None)
		{
			return true;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("ESScienceEntranceFuncClicked_{0}_{1}", 0, ACOMAGONNML, (int)GLOMABFJPLO) == 1;
	}

	public bool GOMGLAECLGF(IDFNHLFDEMO CNIAKPFKFJF)
	{
		LGCMJAFPENO lGCMJAFPENO = JNFHFKHBFNE(ACOMAGONNML);
		if (lGCMJAFPENO == null || lGCMJAFPENO.PGKHFAIIAJA == null)
		{
			return false;
		}
		foreach (PHOLGLFPJLJ item in lGCMJAFPENO.PGKHFAIIAJA)
		{
			if (item != null && item.MMDABBJGEAC == CNIAKPFKFJF && GABLGKJKJDF(item) && GOMGLAECLGF(item.OPDLOFANENP))
			{
				return true;
			}
		}
		return false;
	}

	private NJEDNGHNLKB ICPKJLLPABA(AIGIEGOJEOJ IHIJNGMLPPK, IIMIJKPMDCF NFJKOGCIEFC, uint MFKPKHGPOCK)
	{
		for (int num = IHIJNGMLPPK.GBNDMKJBCKO.Count - 1; num >= 0; num--)
		{
			JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = IHIJNGMLPPK.GBNDMKJBCKO[num];
			if (iCMJFEEAAKK.KHCFIGIJBHG != null && iCMJFEEAAKK.KHCFIGIJBHG.NLCEOGLCJCH == NFJKOGCIEFC && iCMJFEEAAKK.KHCFIGIJBHG.DMPHBCMIKDG == MFKPKHGPOCK && iCMJFEEAAKK.KHCFIGIJBHG.BBIPLPPPFFN != null)
			{
				return iCMJFEEAAKK.KHCFIGIJBHG.BBIPLPPPFFN;
			}
		}
		return null;
	}

	private bool OFGIPMJDEMI(int INBEPFFJIJG)
	{
		int i = 0;
		int num = 0;
		for (; i < BHKAGMELBKC.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (BHKAGMELBKC[i].BBIPLPPPFFN == null || BHKAGMELBKC[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || BHKAGMELBKC[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				num++;
			}
			if (num >= INBEPFFJIJG)
			{
				return true;
			}
		}
		return false;
	}

	private void JBMNFEPOEJD()
	{
		if (GMCFJMLKOJI != null)
		{
			GMCFJMLKOJI.CMDIPCEEPHO();
			GMCFJMLKOJI = null;
		}
	}

	public void FIKHIPDICKI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovAtlas))
		{
			GCLNFLKHPCP dKMPBDOFJNA = new GCLNFLKHPCP();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
		else
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
	}

	public List<IIGDHHJMJBH> GHCCPALIIPM(uint BDOHBHKHIGO)
	{
		List<IIGDHHJMJBH> list = new List<IIGDHHJMJBH>();
		for (int i = 0; i < LKPKEOCIFAI.FPKFFKFHJDH.Count; i++)
		{
			COKFLEMBHPL dataByIndex = LKPKEOCIFAI.FPKFFKFHJDH.GetDataByIndex(i);
			if (dataByIndex == null || dataByIndex.IJHFJNJANJL != BDOHBHKHIGO)
			{
				continue;
			}
			IIGDHHJMJBH iIGDHHJMJBH = new IIGDHHJMJBH
			{
				EEIHHPDOLBF = dataByIndex.IHCHOJFOAAJ,
				OCEIGDEEDEI = dataByIndex.IJHFJNJANJL,
				DDNHJMHGBNL = dataByIndex.HBKGOOCHOOC
			};
			foreach (KeyValuePair<uint, uint> item in dataByIndex.AGIAEBKPEIM)
			{
				iIGDHHJMJBH.CDLGLPAMBLK.set_Item(item.Key, item.Value);
			}
			list.Add(iIGDHHJMJBH);
		}
		list.Sort((IIGDHHJMJBH left, IIGDHHJMJBH right) =>
		{
			int num = left.DDNHJMHGBNL.CompareTo(right.DDNHJMHGBNL);
			return (num == 0) ? left.EEIHHPDOLBF.CompareTo(right.EEIHHPDOLBF) : num;
		});
		return list;
	}

	private bool HFHDPCGJOLH(int INBEPFFJIJG)
	{
		int i = 0;
		int num = 0;
		for (; i < BIJLBGOACGE.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (BIJLBGOACGE[i].BBIPLPPPFFN == null || BIJLBGOACGE[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || BIJLBGOACGE[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				num++;
			}
			if (num >= INBEPFFJIJG)
			{
				return true;
			}
		}
		return false;
	}

	public uint MGPELAKFHJD(uint PEPBEAFNFPJ)
	{
		if (PEPBEAFNFPJ == 0)
		{
			return 0u;
		}
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(PEPBEAFNFPJ, ignoreEmpty: true);
		return KLFPHKLJFPM(dataById);
	}

	public uint HBOOPOFGGDN(uint EONGALBBLOO)
	{
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO);
		EIOJAJFJBPG eIOJAJFJBPG = DHPNGEOECGD(EONGALBBLOO);
		if (dataById == null || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
		{
			return 0u;
		}
		int num = int.MaxValue;
		if (dataById.JEOOIECEMAO != 0)
		{
			num = (int)dataById.JEOOIECEMAO;
			if (eIOJAJFJBPG != null)
			{
				num -= (int)eIOJAJFJBPG.PLOJGEPEHHL;
			}
			if (num < 0)
			{
				num = 0;
			}
		}
		if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
		{
			for (int i = 0; i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count; i++)
			{
				uint iHCHOJFOAAJ = dataById.CBGNFEICFLJ.OMLJOLDNBOE[i];
				int num2 = EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[i]);
				if (num2 > 0)
				{
					int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) / num2;
					if (num != int.MaxValue)
					{
						num = ((num < num3) ? num : num3);
					}
					else
					{
						num = num3;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; j++)
			{
				uint iHCHOJFOAAJ2 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[j];
				int num4 = EODNJKFNEJK(dataById, dataById.IDJKLDNOAAA.DNKINNAGKKE[j]);
				if (num4 > 0)
				{
					int num5 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ2, 0L) / num4;
					if (num != int.MaxValue)
					{
						num = ((num < num5) ? num : num5);
					}
					else
					{
						num = num5;
					}
				}
			}
		}
		return (uint)num;
	}

	public int FCIBECHBKDC(KPNIDJECOML EFKLPICPEEE)
	{
		int num = 0;
		foreach (NJEDNGHNLKB item in CDLJNFDMLKC)
		{
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(item.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.ABPPMKJLBDD);
			if (dataById2 == null)
			{
				LoggerHelper.Error("装备" + dataById.IHCHOJFOAAJ + "没配属性");
				continue;
			}
			int mKHOIJGNIIM = GKMCNMJLBAN(item, dataById.DCECEBIHNBH, EFKLPICPEEE);
			if (dataById2.IBCKNHDOMOB.ContainsKey((int)EFKLPICPEEE))
			{
				num += KGOKILAGIJJ(dataById2.IBCKNHDOMOB[(int)EFKLPICPEEE], mKHOIJGNIIM);
			}
			if (item.NMKNFHAPBBA == null || item.NMKNFHAPBBA.PNJDHEGNJDL.Count <= 0 || item.NMKNFHAPBBA.PNJDHEGNJDL[0] == 0)
			{
				continue;
			}
			uint num2 = item.NMKNFHAPBBA.PNJDHEGNJDL[0];
			PIFPDLFAIHL dataById3 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(num2);
			if (dataById3 != null)
			{
				LNMKPLPEMGN dataById4 = LKPKEOCIFAI.BKLMFAHACEH.GetDataById(dataById3.NCOHJEOJKMJ);
				if (dataById4 != null && dataById4.IBCKNHDOMOB.ContainsKey((int)EFKLPICPEEE))
				{
					num += dataById4.IBCKNHDOMOB[(int)EFKLPICPEEE];
				}
			}
		}
		return num;
	}

	public void KNHAGJBONPO(uint GLMHFKJLMDP, uint OEOOHIJOIDC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CKBADIAOKAG dKMPBDOFJNA = new CKBADIAOKAG
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			CMNLKANEFNO = OEOOHIJOIDC
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static NBFHGAPMCPO PIDGDOOLADI(uint LMPKNNDBFFF)
	{
		LKPKEOCIFAI.OODILOLLFGA.ForcePreLoadAll();
		List<NBFHGAPMCPO> list = LKPKEOCIFAI.OODILOLLFGA.GetList();
		List<DDDEHDNEKGF> list2 = new List<DDDEHDNEKGF>();
		foreach (NBFHGAPMCPO item2 in list)
		{
			DDDEHDNEKGF item = new DDDEHDNEKGF(item2.BJHIGAPDGBP);
			list2.Add(item);
		}
		list2 = list2.OrderBy((DDDEHDNEKGF x) => x.BKAHDCCPEHL).ToList();
		if (LMPKNNDBFFF < list2.get_Item(0).BKAHDCCPEHL)
		{
			return list2.get_Item(list2.Count - 1).HNOBDDMAMNP;
		}
		foreach (DDDEHDNEKGF item3 in list2)
		{
			if (LMPKNNDBFFF >= item3.BKAHDCCPEHL && LMPKNNDBFFF < item3.JIOKLLGBMKC)
			{
				return item3.HNOBDDMAMNP;
			}
		}
		return list2.get_Item(0).HNOBDDMAMNP;
	}

	public static bool JFGIPNGHGNL(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		if (!FIDPJOBHOFA(EICKOKPLAJM))
		{
			return false;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.IPBNPGAANND(EICKOKPLAJM))
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("ESHandbookGunClicked_{0}", 0, EICKOKPLAJM) != 1;
	}

	public bool OBKJJLBHDCN()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovTutorial))
		{
			return false;
		}
		List<ICBLPFMDILP> list = DOBBAMGDGAL();
		if (list.Count > 0 && list.get_Item(0).FNLGCMJABCJ)
		{
			return true;
		}
		return false;
	}

	private void DNHFOBIIKJG(EBFFMEDCNHO BPNAMLNEDMJ)
	{
		MBCOBLOPKFF = BPNAMLNEDMJ.GNFCOGGNDKE ?? new EJAIBCHNOLL();
	}

	public int HCIEEBMHHDD(out CGMHHCMEOLI MOCNOCHBIGD)
	{
		MOCNOCHBIGD = CGMHHCMEOLI.None;
		List<BGLFKCHOBNP> list = HPEKGLGNNMO();
		if (list.Count == 0)
		{
			return NOJBALLCFDA;
		}
		if (JGFMGPFLJJI(out var PFNPEEJGDCC, out MOCNOCHBIGD))
		{
			return PFNPEEJGDCC;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (JEPFKIDAJAB(list.get_Item(i)))
			{
				NOJBALLCFDA = i;
				return NOJBALLCFDA;
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (GCKAMHBDKMH(list.get_Item(num)))
			{
				NOJBALLCFDA = num;
				return NOJBALLCFDA;
			}
		}
		return NOJBALLCFDA;
	}

	public void PHJCIONBFBC(Action<bool> JJKNCOLEFOO)
	{
		IJKBLNDKJIO = JJKNCOLEFOO;
		BIDFAJJEBJJ dKMPBDOFJNA = new BIDFAJJEBJJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		MHJBKJIOJNH?.OFCHJEBIIKP();
		MHJBKJIOJNH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object BPHHALPPCME) =>
		{
			if (!Singleton<FFCPJMPJBKK>.Instance.ENKLPCMNOBP)
			{
				IJKBLNDKJIO = null;
			}
			else
			{
				IJKBLNDKJIO?.Invoke(obj: false);
				IJKBLNDKJIO = null;
			}
			MHJBKJIOJNH = null;
		});
	}

	public static void CGKPFLCJPNO(NJEDNGHNLKB JFAPFGPBLIB, Dictionary<int, int> IHGGDAAAJIO)
	{
		if (JFAPFGPBLIB == null || IHGGDAAAJIO == null)
		{
			return;
		}
		int num = GMLIHOJGGNB(JFAPFGPBLIB);
		for (int i = 0; i < num; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = FLMOFCJKOJJ(JFAPFGPBLIB, i);
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
			{
				continue;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null && dataById.NCOHJEOJKMJ != 0)
			{
				CMPBBPJLIAE dataById2 = LKPKEOCIFAI.FIDKHGMPMFN.GetDataById(dataById.NCOHJEOJKMJ, ignoreEmpty: true);
				if (dataById2?.CLFEOJOAPDG != null)
				{
					foreach (KeyValuePair<int, int> item in dataById2.CLFEOJOAPDG)
					{
						IHGGDAAAJIO.TryGetValue(item.Key, out var value);
						IHGGDAAAJIO.set_Item(item.Key, value + item.Value);
					}
				}
			}
			GMEBKEBIJED.APAPPMJPGKH(nJEDNGHNLKB, IHGGDAAAJIO);
		}
	}

	public uint KLFPHKLJFPM(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return 0u;
		}
		if (GCGMGECDLOD(DMLAAAJAFLL.LCBPLJMNEAE, out var IMBDBDFDNLH) && IMBDBDFDNLH.IBIIBPHPJPB == LCKPDPCMGEC.FMIKMODLPGJ.OptionId)
		{
			return IMBDBDFDNLH.CBJOFFMMNJP;
		}
		if (DMLAAAJAFLL.GPDNFJGLPFL == 1)
		{
			return KEEBNCNGNOH(DMLAAAJAFLL);
		}
		return LEOJKEKFGBB(DMLAAAJAFLL);
	}

	public static bool PHGDEAIPMMI(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM) || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("ESExclusiveWeaponFirstObtainSeen_{0}_{1}", 0, Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, EICKOKPLAJM) != 1;
	}

	public static uint BOCFAOLPCHD(NJEDNGHNLKB JFAPFGPBLIB, int MFKPKHGPOCK)
	{
		return FLMOFCJKOJJ(JFAPFGPBLIB, MFKPKHGPOCK)?.LPPNHNIELOA ?? 0;
	}

	public int DLCOCKKPLKJ(uint KOKKEMABOMA)
	{
		if (KMADLNNIJJK.TryGetValue(KOKKEMABOMA, out var value))
		{
			return value;
		}
		return 0;
	}

	public void JFEJEFFOKKG()
	{
		GDICIEEAMAJ gDICIEEAMAJ = new GDICIEEAMAJ();
		gDICIEEAMAJ.JNEKBOOAMMN = IIMIJKPMDCF.PlayerBag;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gDICIEEAMAJ);
	}

	private void HEJBMIPKCPF()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JIODKMJPAPH>(AFKDMDMGOAJ.MsgScDarkovLevelReward, JHGKOAGFNFE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OAFKABBLHJP>(AFKDMDMGOAJ.MsgScDarkovLevelExpUp, KFGNNBJPOGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PIPEDMEPKNP>(AFKDMDMGOAJ.MsgScDarkovWorldLevelUp, AJJCDCHEKLP);
	}

	public bool NAOPGHGDBLK()
	{
		foreach (ICBLPFMDILP item in DOBBAMGDGAL())
		{
			if ((item.ANCLLGMIGPE && !item.EDLALKJILIH) || item.JOPCNEPMNCK)
			{
				return true;
			}
		}
		return false;
	}

	public void DGGKIIMBBGH(uint NIIFDJDJMNP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IHNPGDHGJDA iHNPGDHGJDA = new IHNPGDHGJDA();
		iHNPGDHGJDA.KAAJGHLDADN = NIIFDJDJMNP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iHNPGDHGJDA, JJKNCOLEFOO);
	}

	public IGNCAKKCKNK NOHIEJGCJMO()
	{
		int num = PGCDLFJOLEL.OOCOIBFDPPE("ESEndgameLastEntryTab", 0);
		if (!Enum.IsDefined(typeof(IGNCAKKCKNK), num))
		{
			return IGNCAKKCKNK.Normal;
		}
		return (IGNCAKKCKNK)num;
	}

	public List<ESEndgameProtocolSelectionData> JCIMDIPECGO(uint ACOMAGONNML, uint DLKLLFNPLPL)
	{
		ESEndgameActionLocalState eSEndgameActionLocalState = CAIKKLMBIOG(GAHCALHCGHH(ACOMAGONNML), DLKLLFNPLPL);
		if (eSEndgameActionLocalState != null)
		{
			return LCOMBKEKGLE.LHGJKIFJPPG(eSEndgameActionLocalState.ProtocolSelections);
		}
		return new List<ESEndgameProtocolSelectionData>();
	}

	public GDHAKPPDOJN EGMHLHNBHIH(uint GLMHFKJLMDP)
	{
		if (MJBCLIGOCKL.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		return null;
	}

	private static void CKMLPPFAKAC()
	{
		if (LBGANKBFILP)
		{
			return;
		}
		LBGANKBFILP = true;
		DOLBMBKMMDM = new Dictionary<uint, List<uint>>();
		LKPKEOCIFAI.JOADBBHMNJO.ForcePreLoadAll();
		foreach (HEOKCNMKBJH item in LKPKEOCIFAI.JOADBBHMNJO.GetList())
		{
			if (item.ACKECFPDCGA != 0)
			{
				if (!DOLBMBKMMDM.ContainsKey(item.ACKECFPDCGA))
				{
					DOLBMBKMMDM.Add(item.ACKECFPDCGA, new List<uint>());
				}
				DOLBMBKMMDM.get_Item(item.ACKECFPDCGA).Add(item.IHCHOJFOAAJ);
			}
			if (item.JPFGBKBFIJJ != 0)
			{
				if (!DOLBMBKMMDM.ContainsKey(item.IHCHOJFOAAJ))
				{
					DOLBMBKMMDM.Add(item.IHCHOJFOAAJ, new List<uint>());
				}
				List<uint> list = DOLBMBKMMDM.get_Item(item.IHCHOJFOAAJ);
				if (!list.Contains(item.JPFGBKBFIJJ))
				{
					list.Add(item.JPFGBKBFIJJ);
				}
			}
		}
	}

	private uint KEEBNCNGNOH(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (!ADPLAGHFIDB(DMLAAAJAFLL.GOKKOCDHCGC))
		{
			return 11u;
		}
		return 12u;
	}

	private void LLLBKCNJFPF(DBDLBIEMLOH LMPKNNDBFFF)
	{
		JICNCBDEDPC = LMPKNNDBFFF.KAAJGHLDADN;
		CGPGFKACLEO(LMPKNNDBFFF.GABPGNPJIBD);
	}

	public int LPCEFOMFJNP(int NHMLJJNKIOG, int PLBFCKEJFMO, uint GLMHFKJLMDP)
	{
		if (NHMLJJNKIOG == 0 && PLBFCKEJFMO == 0)
		{
			return 0;
		}
		int num = BABDDJBLGDI(KPNIDJECOML.MagazineSize, GLMHFKJLMDP);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = BABDDJBLGDI(KPNIDJECOML.MagazineSizeBoostRatio, GLMHFKJLMDP);
		int num3 = ((num2 > 0) ? ((int)((float)num * 1000f / (float)(1000 + num2))) : num);
		if (num2 > 0)
		{
			for (int i = 0; i < 4; i++)
			{
				int num4 = num3 + (int)((float)(num3 * num2) / 1000f);
				if (num4 == num)
				{
					break;
				}
				num3 += ((num4 < num) ? 1 : (-1));
				if (num3 < 0)
				{
					num3 = 0;
					break;
				}
			}
		}
		int num5 = Mathf.Max(0, num3 - NHMLJJNKIOG);
		int num6 = Mathf.Max(0, num2 - PLBFCKEJFMO);
		int num7 = num5 + (int)((float)(num5 * num6) / 1000f);
		return num - num7;
	}

	public bool OJBOENGFADN(out bool EMLLKFEBLLM)
	{
		EMLLKFEBLLM = true;
		List<NJCKIIOFOJA> list = OFMMEOABMPN();
		if (list == null)
		{
			return false;
		}
		bool result = false;
		foreach (NJCKIIOFOJA item in list)
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				result = true;
			}
			if (item.DCNCKLOKFJM != PNJFNFMIEAA.Received)
			{
				EMLLKFEBLLM = false;
			}
		}
		return result;
	}

	public List<LLBHOPHKGKI> IFFCOCGLIKG(uint BOMMPOGHGMC)
	{
		List<LLBHOPHKGKI> list = new List<LLBHOPHKGKI>();
		FACMDGPPBHF dataById = LKPKEOCIFAI.CIFEPBHBAEM.GetDataById(BOMMPOGHGMC, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.NCJEBBJBGDG)
		{
			ECAAGDCNFMG dataById2 = LKPKEOCIFAI.OFNPDJHEANI.GetDataById(item, ignoreEmpty: true);
			if (dataById2 == null)
			{
				continue;
			}
			LLBHOPHKGKI lLBHOPHKGKI = new LLBHOPHKGKI
			{
				NCJEBBJBGDG = dataById2.BGDKPFLMGCN,
				OPDLOFANENP = dataById2.HMDIKCIHKDD,
				MOLMKCBPIAH = (dataById2.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty),
				CBKAMNBKFLA = (dataById2.CKDEHPPKOEB?.EFBNCCHMFCE ?? string.Empty)
			};
			foreach (KeyValuePair<uint, uint> item2 in dataById2.BLCHODPPAEG)
			{
				lLBHOPHKGKI.CDLGLPAMBLK.set_Item(item2.Key, item2.Value);
			}
			list.Add(lLBHOPHKGKI);
		}
		return list;
	}

	private void MCCIOFMBJBP(PDJIDGOAKOK BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.HHCCPINIOMA == null)
		{
			return;
		}
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(BPNAMLNEDMJ.OMPKIALFHKL);
		if (gDHAKPPDOJN?.ACIDBBLGGGK == null)
		{
			return;
		}
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null && BPNAMLNEDMJ.HHCCPINIOMA.MEGFONCMLPG != 0L && nJEDNGHNLKB.MEGFONCMLPG == BPNAMLNEDMJ.HHCCPINIOMA.MEGFONCMLPG)
			{
				gDHAKPPDOJN.ACIDBBLGGGK[i] = BPNAMLNEDMJ.HHCCPINIOMA;
				break;
			}
		}
	}

	public int NNHPEEOGHCB()
	{
		return FDILKJPDBCJ(BHKAGMELBKC);
	}

	public void JDFNGCLGHGO(LPFDAOHDINO GLOMABFJPLO)
	{
		if (GLOMABFJPLO != LPFDAOHDINO.None && !HFDKPBIHBOM(GLOMABFJPLO))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESScienceEntranceFuncClicked_{0}_{1}", 1, ACOMAGONNML, (int)GLOMABFJPLO);
			LPBMJHFBMLO();
		}
	}

	public uint MPKEECDGHAO(uint ACOMAGONNML, IDFNHLFDEMO CNIAKPFKFJF)
	{
		return HGAFJLIFGPD(GAHCALHCGHH(ACOMAGONNML), CNIAKPFKFJF)?.LastActionId ?? 0;
	}

	public int OAEMLGFKEAM(uint CGPGLOBFACN, uint DFDGINAKJLM)
	{
		if (JJKOMGEJBJN.TryGetValue(CGPGLOBFACN, out var value) && value.TryGetValue(DFDGINAKJLM, out var value2))
		{
			return (int)value2;
		}
		return 0;
	}

	public int KHCMJNPFGDN()
	{
		return OOIPOLEAMIG(AECCNIIGOJK.RepairableEquipQuality);
	}

	public static uint DNMPPLHLLNJ(uint EJLEHCEDFAD)
	{
		if (Singleton<MHJIIPMGNOD>.Instance == null || EJLEHCEDFAD == 0)
		{
			return 0u;
		}
		return DNMPPLHLLNJ(Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EJLEHCEDFAD));
	}

	public void JDHBLKGAENH(uint AIHEPMBNIJA, uint MFKPKHGPOCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JDHBLKGAENH(AIHEPMBNIJA, MFKPKHGPOCK, 0u, JJKNCOLEFOO);
	}

	private int KMBELCPKFHL(HJIDLMLOJGF PAPJDGEPNMB, uint PNNMKIICJPD, int HNKNKLJCIFN, HJIDLMLOJGF IHGGHEGNJIJ, uint IINNBMKKPKE, bool HBGEGBEDIFP, AIGIEGOJEOJ CPMIFMKMEFG)
	{
		if (HNKNKLJCIFN <= 0)
		{
			return 0;
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Fast)
		{
			if (!KHJMCCNEHPD(HJIDLMLOJGF.Fast, 1))
			{
				return HNKNKLJCIFN;
			}
			return 0;
		}
		RepeatedField<JIBNNNKHFIB> repeatedField = null;
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Repo:
			repeatedField = HPEGFJANGJD;
			break;
		case HJIDLMLOJGF.Bag:
			repeatedField = DBHFPEFLLHG;
			break;
		case HJIDLMLOJGF.Safe:
			repeatedField = BIJLBGOACGE;
			break;
		case HJIDLMLOJGF.Season:
			repeatedField = CMDEEDLMOKE;
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			repeatedField = BHKAGMELBKC;
			break;
		default:
			return HNKNKLJCIFN;
		}
		if (repeatedField == null)
		{
			return HNKNKLJCIFN;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(PNNMKIICJPD);
		GPJHOIEDJGH gPJHOIEDJGH = ((dataById == null) ? null : LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.NLCEOGLCJCH));
		CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(PNNMKIICJPD);
		bool flag = gPJHOIEDJGH != null && gPJHOIEDJGH.KHBIBKFEMNE != 0 && dataById2 != null;
		int num = (int)(flag ? dataById2.GFEMJCHPHMD : 0);
		int num2 = HNKNKLJCIFN;
		bool flag2 = IHGGHEGNJIJ == PAPJDGEPNMB;
		IIMIJKPMDCF value = IIMIJKPMDCF.PlayerBag;
		bool flag3 = CPMIFMKMEFG != null && FDIDAOBCPIN.TryGetValue(PAPJDGEPNMB, out value);
		if (!HBGEGBEDIFP & flag)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (num2 <= 0)
				{
					break;
				}
				if (flag2 && i == (int)IINNBMKKPKE)
				{
					continue;
				}
				NJEDNGHNLKB nJEDNGHNLKB = (flag3 ? ICPKJLLPABA(CPMIFMKMEFG, value, (uint)i) : null);
				if (nJEDNGHNLKB == null)
				{
					nJEDNGHNLKB = repeatedField[i]?.BBIPLPPPFFN;
				}
				if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA == PNNMKIICJPD && nJEDNGHNLKB.PLOJGEPEHHL > 0)
				{
					int num3 = ((num == 0) ? num2 : (num - nJEDNGHNLKB.PLOJGEPEHHL));
					if (num3 > 0)
					{
						num2 -= Mathf.Min(num3, num2);
					}
				}
			}
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (num2 <= 0)
			{
				break;
			}
			if (!flag2 || j != (int)IINNBMKKPKE)
			{
				NJEDNGHNLKB nJEDNGHNLKB2 = (flag3 ? ICPKJLLPABA(CPMIFMKMEFG, value, (uint)j) : null);
				if (nJEDNGHNLKB2 == null)
				{
					nJEDNGHNLKB2 = repeatedField[j]?.BBIPLPPPFFN;
				}
				if (nJEDNGHNLKB2 == null || nJEDNGHNLKB2.LPPNHNIELOA == 0 || nJEDNGHNLKB2.PLOJGEPEHHL <= 0)
				{
					int num4 = ((flag && num > 0) ? Mathf.Min(num, num2) : num2);
					num2 -= num4;
				}
			}
		}
		return num2;
	}

	public void NIMDFIGOHKG(FPMEMJGMAJF PJOEPJLIBJB = null)
	{
		JLPOHJKIHPF dKMPBDOFJNA = new JLPOHJKIHPF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, PJOEPJLIBJB);
	}

	private void FFNHECDNNDJ(BIMIAFGEODJ BPNAMLNEDMJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
	}

	public unsafe void CCONJEFHOBD(out List<uint> GAHIGFNBIKF, out List<uint> JLEGFMMMJAD, out List<uint> IOJGKFDLPHD)
	{
		GAHIGFNBIKF = new List<uint>();
		JLEGFMMMJAD = new List<uint>();
		IOJGKFDLPHD = new List<uint>();
		if (NJJGIHHDAFL == null || NJJGIHHDAFL.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>(NJJGIHHDAFL.Keys);
		list.Sort((uint a, uint b) =>
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Invalid comparison between Unknown and I4
			//IL_0080: Invalid comparison between Unknown and I4
			//IL_00c4: Invalid comparison between Unknown and Obj
			//IL_0055: Invalid comparison between Unknown and I4
			//IL_00c4: Invalid comparison between Unknown and Obj
			//IL_009f: Invalid comparison between I4 and Unknown
			//IL_00aa: Invalid comparison between Unknown and F8
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f->IL008f: Incompatible stack heights: 1 vs 0
			*(IntPtr*)(nint)/*Error near IL_0002: Stack underflow*/ = (IntPtr)3;
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error near IL_0004: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003e: Stack underflow*/ > (int)checked((byte)unchecked(/*Error near IL_003b: Stack underflow*/ / /*Error near IL_003b: Stack underflow*/)))
			{
				if (/*Error near IL_0043: Stack underflow*/ > /*Error near IL_0043: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ == /*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004c: Stack underflow*/ < 5)
				{
					if (/*Error near IL_0051: Stack underflow*/ > /*Error near IL_0051: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0053: Stack underflow*/ > /*Error near IL_0053: Stack underflow*/)
					{
						*(_003F*)(nint)/*Error near IL_0054: Stack underflow*/ = /*Error near IL_0054: Stack underflow*/;
						if ((int)/*Error near IL_0057: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0055: Stack underflow*/))
						{
							if (/*Error near IL_005c: Stack underflow*/ >= /*Error near IL_005c: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_005e: Stack underflow*/ > /*Error near IL_005e: Stack underflow*/)
							{
								_ = /*Error near IL_005f: Stack underflow*/& /*Error near IL_005f: Stack underflow*/;
								/*Error near IL_005f: Metadata token must be either a methoddef, memberref or methodspec*/;
							}
							if (5 != (int)/*Error near IL_009d: ldarga 54 (out-of-bounds)*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((double)/*Error near IL_00ac: Stack underflow*/ > 3.6746659292925006E-163)
							{
								/*Error: Invalid branch target*/;
							}
							_ = (int)/*Error near IL_00ad: Stack underflow*/;
							/*Error near IL_00ad: Unknown opcode: 0xFE37*/;
						}
						_ = 1834694930;
					}
					if (/*Error near IL_0091: Stack underflow*/ <= /*Error near IL_0091: Stack underflow*/)
					{
						if ((int)/*Error near IL_0096: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0096: Invalid branch target*/;
					}
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_00c6: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c8: Stack underflow*/ <= /*Error near IL_00c8: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				else
				{
					if ((int)/*Error near IL_0082: Stack underflow*/ <= (int)(short)/*Error near IL_0080: Stack underflow*/)
					{
						/*Error near IL_0082: Invalid branch target*/;
					}
					if (/*Error near IL_00ba: Stack underflow*/ != /*Error near IL_00ba: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					OIJFLKHENML oIJFLKHENML = default;
					if (4 != (nint)oIJFLKHENML)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c3: Stack underflow*/ >= /*Error near IL_00c3: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_00c6: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c8: Stack underflow*/ <= /*Error near IL_00c8: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if (/*Error near IL_00cd: Stack underflow*/ > /*Error near IL_00cd: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00cf: Stack underflow*/ > /*Error near IL_00cf: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00d0: Stack underflow*/ == /*Error near IL_00d0: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}
			_ = /*Error near IL_0072: Stack underflow*// /*Error near IL_0072: Stack underflow*/;
			/*Error near IL_0072: Unknown opcode: 0xB1*/;
		});
		for (int num = 0; num < list.Count; num++)
		{
			uint num2 = list.get_Item(num);
			EIOJAJFJBPG eIOJAJFJBPG = NJJGIHHDAFL[num2];
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num2);
			if (eIOJAJFJBPG != null && dataById != null && eIOJAJFJBPG.BFNMHCFDELN != NIPEJKACGFG.DarkovStoreGoodsRemoved)
			{
				if (EBOPINCBBOF(num2) && dataById.MANKKAENDCP != 2)
				{
					IOJGKFDLPHD.Add(num2);
				}
				else if (EAHPIHENJMJ(num2))
				{
					GAHIGFNBIKF.Add(num2);
				}
				else
				{
					JLEGFMMMJAD.Add(num2);
				}
			}
		}
	}

	private void IKCCLPHECNH()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLJMLNDCKCA>(AFKDMDMGOAJ.MsgScGetBattlepassInfoCommon, HEEHELCNAKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MJBAIIGACNI>(AFKDMDMGOAJ.MsgScGetBattlepassRewardCommon, OECEPCEKPAH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DLGMEOIEEDO>(AFKDMDMGOAJ.MsgScBattlepassLvUpCommon, LOEKLEPCMJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OHFPLPILKNK>(AFKDMDMGOAJ.MsgScBattlepassStatusChangeCommon, GAGGLOCKAJN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BIMIAFGEODJ>(AFKDMDMGOAJ.MsgScBattlepassCommonAcquire, FFNHECDNNDJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NMAGABFAJCI>(AFKDMDMGOAJ.MsgScBattlepassFirstInCommon, FPBIMOALOCI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CODPFJBHMBH>(AFKDMDMGOAJ.MsgScBattlepassGetExtraRewardCommon, PFAPLGBDJHM);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_BPReward", IIIBFKMHBBA);
	}

	public void DAOCLDLFCEF(uint DHIALHLNLFH)
	{
		if (!ABBJGIEOBAC(DHIALHLNLFH))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESOutsideMapHardViewed_{0}", 1, DHIALHLNLFH);
		}
	}

	public List<CMEANPILAEG> PIFAFIEPHFI(uint OHIMDGMPGPH)
	{
		List<CMEANPILAEG> list = new List<CMEANPILAEG>();
		EKJCPJOEHML dataById = LKPKEOCIFAI.JDPKBNDMLCP.GetDataById(OHIMDGMPGPH);
		if (dataById != null)
		{
			foreach (uint item in dataById.NLAJOEIEOBF)
			{
				OFKKIJKFKDA dataById2 = LKPKEOCIFAI.EGFIDGNJPGB.GetDataById((int)item);
				if (dataById2 == null)
				{
					continue;
				}
				foreach (uint item2 in dataById2.BJHIGAPDGBP)
				{
					CMEANPILAEG dataById3 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(item2);
					if (dataById3 != null && dataById3.HAGLEMFLOIA)
					{
						list.Add(dataById3);
					}
				}
			}
		}
		return list;
	}

	private static int KEENIBCKMPG(AECCNIIGOJK OMDPMFDBGBO)
	{
		return (int)(LKPKEOCIFAI.OIFFAPJPFLA.GetDataById((uint)OMDPMFDBGBO, ignoreEmpty: true)?.EMOKBDNACKN ?? 0);
	}

	public List<NLMBNNKCAJH> PEDEECDGIAE(uint BPEDAFCKGKL)
	{
		long NPGNEPCLDJB;
		return PEDEECDGIAE(BPEDAFCKGKL, out NPGNEPCLDJB);
	}

	public long ENDEDDLALGD()
	{
		return HKDOGJLBAGM() - 604800;
	}

	private void IDDAMDMEFFO()
	{
		MBCOBLOPKFF = new EJAIBCHNOLL();
	}

	public bool EBOPINCBBOF(uint EONGALBBLOO)
	{
		if (!NJJGIHHDAFL.ContainsKey(EONGALBBLOO) || NJJGIHHDAFL[EONGALBBLOO] == null)
		{
			return false;
		}
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO);
		if (dataById == null || dataById.JEOOIECEMAO == 0)
		{
			return false;
		}
		return NJJGIHHDAFL[EONGALBBLOO].PLOJGEPEHHL >= dataById.JEOOIECEMAO;
	}

	private int GJIEPDFPCDD(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!(CBJNHMPKKCN.LCHDHKPOFMB is HLFHJEOKGDE { JGKEJECDMNF: not false } hLFHJEOKGDE))
		{
			return 0;
		}
		if (!JIGEIHJECAC(hLFHJEOKGDE.IHCHOJFOAAJ, out var _))
		{
			return 0;
		}
		if (ABBJGIEOBAC(hLFHJEOKGDE.IHCHOJFOAAJ))
		{
			return 0;
		}
		return 1;
	}

	public int LFJNAMPPNPN(int MDCAKFABPFM)
	{
		return BEGHBAMPLDM(AECCNIIGOJK.RepairableEquipQuality, MDCAKFABPFM);
	}

	public void PHLDJPJEFPJ(FPMEMJGMAJF JJKNCOLEFOO)
	{
		PADMKAFEFDD CS_0024_003C_003E8__locals2 = new PADMKAFEFDD();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		LoggerHelper.Info("[DarkovStage] request CS_GetDarkovInfo");
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new FEPJKEOGFLA(), (int code) =>
		{
			LoggerHelper.Info($"[DarkovStage] CS_GetDarkovInfo ack code={code}");
			CS_0024_003C_003E8__locals2.callback?.Invoke(code);
		});
	}

	private void EGOMDIPNPHC(KIOJMDPKADA BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<uint, uint> item in BPNAMLNEDMJ.IHJLAOCLBBM)
		{
			IBGHGNDLIEE.Remove(item.Key);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43006u, null);
	}

	private void EJILMCMOIKE()
	{
		IBGHGNDLIEE.Clear();
	}

	public bool FJBLAIHPLAM()
	{
		if (MBCOBLOPKFF?.ILJDJBABADG == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD> item in MBCOBLOPKFF.ILJDJBABADG)
		{
			if (FNJHNNGFJHA(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool BMEDDPJLDFH(KMFHNLHHFJK DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		if (DMLAAAJAFLL.BGCNNINBNOJ)
		{
			return true;
		}
		return Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(336u, DMLAAAJAFLL.IHCHOJFOAAJ);
	}

	private static uint CIBODAIAOBD(LFDFIFBFDOJ DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		if (!MGFEPLKMOAP(DMLAAAJAFLL, JFDBEBMJNEE, out var AOFIBJHNADB))
		{
			return 0u;
		}
		if (!uint.TryParse(AOFIBJHNADB, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0u;
		}
		return result;
	}

	public void FPDNDOMGIBL(List<EDHILMPLMFF> BLBAOLKJKLI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (BLBAOLKJKLI == null || BLBAOLKJKLI.Count == 0)
		{
			return;
		}
		GLMKKIGNJAC gLMKKIGNJAC = new GLMKKIGNJAC
		{
			NLFJFHKMJDB = 1u
		};
		foreach (EDHILMPLMFF item in BLBAOLKJKLI)
		{
			if (item != null && FDIDAOBCPIN.ContainsKey(item.PAPJDGEPNMB))
			{
				IIMIJKPMDCF iMBDBDFDNLH = FDIDAOBCPIN.get_Item(item.PAPJDGEPNMB);
				gLMKKIGNJAC.OLDCFFCHHMK.Add(new BMJKLEPDHBI
				{
					NLCEOGLCJCH = iMBDBDFDNLH,
					ALPBFMIOKNP = item.EBPECFDFKJL,
					DMPHBCMIKDG = (uint)item.DJAICNKPIGO,
					PLOJGEPEHHL = item.CCFNJIAIHMB
				});
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gLMKKIGNJAC, JJKNCOLEFOO);
	}

	private int BJDDGMGGNMH(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		foreach (NJCKIIOFOJA item in OFMMEOABMPN())
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				num++;
			}
		}
		return num;
	}

	public void GGNAHOIANCI(Dictionary<uint, List<uint>> JECBGEOBEFN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (JECBGEOBEFN == null || JECBGEOBEFN.Count == 0)
		{
			return;
		}
		if (!KAMDHNBNPIH(JECBGEOBEFN))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018049));
			return;
		}
		HHLBNDOKNHB hHLBNDOKNHB = new HHLBNDOKNHB();
		foreach (KeyValuePair<uint, List<uint>> item in JECBGEOBEFN)
		{
			if (item.Value != null && item.Value.Count != 0)
			{
				HHLBNDOKNHB.GBJNJMKBLKK.PKGHAMPOGAJ pKGHAMPOGAJ = new HHLBNDOKNHB.GBJNJMKBLKK.PKGHAMPOGAJ();
				for (int i = 0; i < item.Value.Count; i++)
				{
					pKGHAMPOGAJ.DMPHBCMIKDG.Add(item.Value.get_Item(i));
				}
				hHLBNDOKNHB.JIELACDLNAL.Add(item.Key, pKGHAMPOGAJ);
			}
		}
		if (hHLBNDOKNHB.JIELACDLNAL.Count != 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hHLBNDOKNHB, JJKNCOLEFOO);
		}
	}

	public void CKADFGECACF(uint IINNBMKKPKE, HJIDLMLOJGF IHGGHEGNJIJ, uint JAJJKBFPKMG, HJIDLMLOJGF DIHACOOEGDL, uint KLAHFONPIEI = 0u, uint CMIEGBLGPPE = 0u, FPMEMJGMAJF JJKNCOLEFOO = null, ulong MFKACECIIND = 0uL, ulong IPIFFJOOBBO = 0uL)
	{
		IKLCEHCCADK iKLCEHCCADK = new IKLCEHCCADK();
		iKLCEHCCADK._003C_003E4__this = this;
		iKLCEHCCADK.toSlotIndex = JAJJKBFPKMG;
		iKLCEHCCADK.toType = DIHACOOEGDL;
		iKLCEHCCADK.fromGunId = KLAHFONPIEI;
		iKLCEHCCADK.toGunId = CMIEGBLGPPE;
		iKLCEHCCADK.callback = JJKNCOLEFOO;
		iKLCEHCCADK.fromWeaponUuid = MFKACECIIND;
		iKLCEHCCADK.toWeaponUuid = IPIFFJOOBBO;
		if (IHGGHEGNJIJ != HJIDLMLOJGF.Bag && IHGGHEGNJIJ != HJIDLMLOJGF.Fast && iKLCEHCCADK.toType == HJIDLMLOJGF.Fast)
		{
			GNLLFFMJBBC CS_0024_003C_003E8__locals17 = new GNLLFFMJBBC();
			CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1 = iKLCEHCCADK;
			NJEDNGHNLKB oIAPNLFMIFI = LBHFJAEFBBA(IHGGHEGNJIJ, IINNBMKKPKE, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.fromGunId, out var _, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.fromWeaponUuid);
			CS_0024_003C_003E8__locals17.tarBagIndex = -1;
			CS_0024_003C_003E8__locals17.tarBagIndex = CFCAHOGICMM(oIAPNLFMIFI, IINNBMKKPKE, IHGGHEGNJIJ, HJIDLMLOJGF.Bag, HBGEGBEDIFP: true, (int ret) =>
			{
				BMPCFFFHKGM.CFNBIAMEIEB = true;
				if (CS_0024_003C_003E8__locals17.tarBagIndex >= 0)
				{
					CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1._003C_003E4__this.CKADFGECACF((uint)CS_0024_003C_003E8__locals17.tarBagIndex, HJIDLMLOJGF.Bag, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.toSlotIndex, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.toType, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.fromGunId, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.toGunId, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.callback, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.fromWeaponUuid, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.toWeaponUuid);
				}
				else
				{
					CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.callback?.Invoke(ret);
				}
				BMPCFFFHKGM.CFNBIAMEIEB = false;
			}, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.fromWeaponUuid, FACMABGMPMI: false);
		}
		else
		{
			AIGIEGOJEOJ aIGIEGOJEOJ = new AIGIEGOJEOJ();
			if (!KHMMCCGIBNB(aIGIEGOJEOJ, IINNBMKKPKE, IHGGHEGNJIJ, iKLCEHCCADK.toSlotIndex, iKLCEHCCADK.toType, iKLCEHCCADK.fromGunId, iKLCEHCCADK.toGunId, iKLCEHCCADK.fromWeaponUuid, iKLCEHCCADK.toWeaponUuid))
			{
				iKLCEHCCADK.callback?.Invoke(-1000002);
			}
			else if (aIGIEGOJEOJ.GBNDMKJBCKO.Count == 0)
			{
				iKLCEHCCADK.callback?.Invoke(-1000001);
			}
			else
			{
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aIGIEGOJEOJ, iKLCEHCCADK.callback);
			}
		}
	}

	private void BCKEKLDFDEC()
	{
		LKPKEOCIFAI.CIOGNEAICBB.ForcePreLoadAll();
		foreach (GFCBPIEBHMJ item in LKPKEOCIFAI.CIOGNEAICBB.GetList())
		{
			if (item.AAIBFNNFLFD == 1)
			{
				if (!GNFLJHFGENJ.ContainsKey(item.BLBAOLKJKLI))
				{
					GNFLJHFGENJ.Add(item.BLBAOLKJKLI, new List<uint>());
				}
				GNFLJHFGENJ.get_Item(item.BLBAOLKJKLI).Add(item.IHCHOJFOAAJ);
			}
			else if (item.AAIBFNNFLFD == 2)
			{
				if (!COOKBCIDKEH.ContainsKey(item.BLBAOLKJKLI))
				{
					COOKBCIDKEH.Add(item.BLBAOLKJKLI, new List<uint>());
				}
				COOKBCIDKEH.get_Item(item.BLBAOLKJKLI).Add(item.IHCHOJFOAAJ);
			}
		}
		foreach (KeyValuePair<uint, List<uint>> item2 in GNFLJHFGENJ)
		{
			item2.Value.Sort((uint x, uint y) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				if (checked(/*Error near IL_0002: Stack underflow*/ * 8) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				return (int)/*OpCode not supported: Nop*/;
			});
		}
		foreach (KeyValuePair<uint, List<uint>> item3 in COOKBCIDKEH)
		{
			item3.Value.Sort((uint x, uint y) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				if (checked(/*Error near IL_0002: Stack underflow*/ * 8) == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				return (int)/*OpCode not supported: Nop*/;
			});
		}
	}

	private List<int> KFPLPONMDCB(int INBEPFFJIJG)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < BIJLBGOACGE.Count; i++)
		{
			if (list.Count >= INBEPFFJIJG)
			{
				break;
			}
			if (BIJLBGOACGE[i].BBIPLPPPFFN == null || BIJLBGOACGE[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || BIJLBGOACGE[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	private int BEIJNABEKCB(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!FCHHOIGGBJB())
		{
			return 0;
		}
		return 1;
	}

	public static uint EOCCLCPLHGG(uint EICKOKPLAJM)
	{
		if (JAMEIOCFMCH.Count == 0)
		{
			LKPKEOCIFAI.GEMJPDLAIME.ForcePreLoadAll();
			List<LKMMKJBBGOL> list = LKPKEOCIFAI.GEMJPDLAIME.GetList();
			if (list != null)
			{
				foreach (LKMMKJBBGOL item in list)
				{
					if (item != null && item.JLIBOCHGJIE != 0 && !JAMEIOCFMCH.ContainsKey(item.JLIBOCHGJIE))
					{
						JAMEIOCFMCH.Add(item.JLIBOCHGJIE, item.BJHIGAPDGBP);
					}
				}
			}
			LKPKEOCIFAI.JIAIFKPNJCI.ForcePreLoadAll();
			List<PPGOHCILCML> list2 = LKPKEOCIFAI.JIAIFKPNJCI.GetList();
			if (list2 != null)
			{
				foreach (PPGOHCILCML item2 in list2)
				{
					if (item2 != null && item2.BJHIGAPDGBP != 0 && item2.CIABAKDFDMN != 0 && !JAMEIOCFMCH.ContainsKey(item2.BJHIGAPDGBP))
					{
						JAMEIOCFMCH.Add(item2.BJHIGAPDGBP, item2.CIABAKDFDMN);
					}
				}
			}
			LKPKEOCIFAI.LJMPJECCEHB.ForcePreLoadAll();
			List<CKDBDGAELKE> list3 = LKPKEOCIFAI.LJMPJECCEHB.GetList();
			if (list3 != null)
			{
				foreach (CKDBDGAELKE item3 in list3)
				{
					if (item3 != null && item3.HOHEFNPLCLH != 0 && item3.OMPKIALFHKL != 0 && !JAMEIOCFMCH.ContainsKey(item3.HOHEFNPLCLH))
					{
						JAMEIOCFMCH.Add(item3.HOHEFNPLCLH, item3.OMPKIALFHKL);
					}
				}
			}
		}
		if (JAMEIOCFMCH.ContainsKey(EICKOKPLAJM))
		{
			return JAMEIOCFMCH.get_Item(EICKOKPLAJM);
		}
		return 0u;
	}

	public uint OAPODAMGPEK(IEnumerable<uint> HMCKGIABEOB)
	{
		return LCOMBKEKGLE.JCMKFHABCOP(HFNGOLOHAJC(HMCKGIABEOB));
	}

	public void LMGJCOBOKPB(uint JIIPEPEMJPO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LHEJDMDKJHM lHEJDMDKJHM = new LHEJDMDKJHM();
		lHEJDMDKJHM.BJJDGJBHGNC = JIIPEPEMJPO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lHEJDMDKJHM, JJKNCOLEFOO);
	}

	private void LIFFLDJPGPG(DJMNMHIKDGE IHIJNGMLPPK)
	{
		NFGECMPKDOI CS_0024_003C_003E8__locals8 = new NFGECMPKDOI();
		CS_0024_003C_003E8__locals8.msg = IHIJNGMLPPK;
		int num = OCNBGGLKAEN.FindIndex((OOLIBLJFHCB quest) => quest.JIIPEPEMJPO == CS_0024_003C_003E8__locals8.msg.KFADGNCMBGM.BJJDGJBHGNC);
		int num2 = IMJAFLCHPPM.IndexOf(CS_0024_003C_003E8__locals8.msg.KFADGNCMBGM.BJJDGJBHGNC);
		if (num < 0 || num2 < 0 || !GJCPNPKHDFI)
		{
			PAHAEPDGOPE();
			Singleton<FOPPEEBGHKL>.Instance.BJIDIKFBHHG();
			return;
		}
		Singleton<FOPPEEBGHKL>.Instance.MEGDLAAOIAC(CS_0024_003C_003E8__locals8.msg.KFADGNCMBGM.BJJDGJBHGNC, CS_0024_003C_003E8__locals8.msg.ACKBJCHJADL);
		IMJAFLCHPPM.set_Item(num2, CS_0024_003C_003E8__locals8.msg.ACKBJCHJADL.BJJDGJBHGNC);
		OCNBGGLKAEN.set_Item(num, new OOLIBLJFHCB(LKPKEOCIFAI.KJPEADEJLAH.GetDataById(CS_0024_003C_003E8__locals8.msg.ACKBJCHJADL.BJJDGJBHGNC), OAONPMIMEJA: true));
		Singleton<MessageSystemEx>.Instance.SendMessage(GKOJEFOGDGD.OnQuestUpdate, CS_0024_003C_003E8__locals8.msg.KFADGNCMBGM.BJJDGJBHGNC, OCNBGGLKAEN.get_Item(num));
	}

	private void CFEFMGADMJA()
	{
		if (GMCFJMLKOJI == null)
		{
			GMCFJMLKOJI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				GMJODIAMIKG();
			}, null, 0);
		}
	}

	public void FKGCJFPJDIC(List<uint> EGEPAPIPAOE, List<int> GPGIEEMPIEN)
	{
		EGEPAPIPAOE?.Clear();
		GPGIEEMPIEN?.Clear();
		if (EGEPAPIPAOE == null || GPGIEEMPIEN == null || MJBCLIGOCKL == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			if (JCKNDHCJPBN(item.Value) && PFKJFCKBADP(item.Value))
			{
				list.Add(item.Key);
			}
		}
		list.Sort(FCGIOAMHCNP);
		for (int i = 0; i < list.Count; i++)
		{
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(list.get_Item(i));
			if (gDHAKPPDOJN?.ACIDBBLGGGK == null)
			{
				continue;
			}
			for (int j = 0; j < gDHAKPPDOJN.ACIDBBLGGGK.Count; j++)
			{
				NJEDNGHNLKB jFAPFGPBLIB = gDHAKPPDOJN.ACIDBBLGGGK[j];
				if (HIGPAADNEAO(gDHAKPPDOJN.OMPKIALFHKL, jFAPFGPBLIB) && BMDGFLHODPP(jFAPFGPBLIB))
				{
					EGEPAPIPAOE.Add(list.get_Item(i));
					GPGIEEMPIEN.Add(j);
				}
			}
		}
	}

	public List<JEAMNEOFEDK> LACCHNIEKBJ(HJIDLMLOJGF PAPJDGEPNMB)
	{
		List<JEAMNEOFEDK> list = new List<JEAMNEOFEDK>();
		RepeatedField<JIBNNNKHFIB> repeatedField = null;
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Repo:
			repeatedField = HPEGFJANGJD;
			break;
		case HJIDLMLOJGF.Bag:
			repeatedField = DBHFPEFLLHG;
			break;
		case HJIDLMLOJGF.Safe:
			repeatedField = BIJLBGOACGE;
			break;
		case HJIDLMLOJGF.Equip:
		{
			for (int i = 0; i < CDLJNFDMLKC.Count; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB = CDLJNFDMLKC[i];
				if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.PLOJGEPEHHL != 0)
				{
					CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
					if (dataById != null && dataById.GFEEDLACBNG != 0 && dataById.GAFOOCCLNFN && nJEDNGHNLKB.MNJKNNPKNOP())
					{
						list.Add(new JEAMNEOFEDK
						{
							BBIPLPPPFFN = nJEDNGHNLKB,
							MHKODMDMAPH = HJIDLMLOJGF.Equip,
							DMPHBCMIKDG = i
						});
					}
				}
			}
			return list;
		}
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			JIBNNNKHFIB jIBNNNKHFIB = repeatedField[j];
			if (jIBNNNKHFIB != null && jIBNNNKHFIB.BBIPLPPPFFN != null && jIBNNNKHFIB.BBIPLPPPFFN.LPPNHNIELOA != 0 && jIBNNNKHFIB.BBIPLPPPFFN.PLOJGEPEHHL != 0)
			{
				CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(jIBNNNKHFIB.BBIPLPPPFFN.LPPNHNIELOA);
				if (dataById2 != null && dataById2.GFEEDLACBNG != 0 && dataById2.GAFOOCCLNFN && jIBNNNKHFIB.BBIPLPPPFFN.MNJKNNPKNOP())
				{
					list.Add(new JEAMNEOFEDK
					{
						BBIPLPPPFFN = jIBNNNKHFIB.BBIPLPPPFFN,
						MHKODMDMAPH = PAPJDGEPNMB,
						DMPHBCMIKDG = j
					});
				}
			}
		}
		return list;
	}

	public static string POGBFONKPDI(uint EICKOKPLAJM)
	{
		EJNIMGOPKGL eJNIMGOPKGL = IJPDNGCJAKA(EICKOKPLAJM);
		if (eJNIMGOPKGL == null)
		{
			return string.Empty;
		}
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById == null)
		{
			return eJNIMGOPKGL.IJAPOAHAAJM;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HPCACJFFBEO);
		if (dataById2 == null)
		{
			return eJNIMGOPKGL.IJAPOAHAAJM;
		}
		return dataById2.HJANMMINPGN;
	}

	private void FBMGAKBPDML(BDFBNECNILC IHIJNGMLPPK)
	{
		foreach (HFMAAHBEEMP item in IHIJNGMLPPK.NAFMLNDGLNP)
		{
			int num = -1;
			for (int i = 0; i < GFHMCAPENCP.Count; i++)
			{
				if (GFHMCAPENCP[i].GICFPAGICGE == item.GICFPAGICGE)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				GFHMCAPENCP[num] = item;
			}
			else
			{
				GFHMCAPENCP.Add(item);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESHandbookRedRoot");
		CJMKOOAOHJF = BILHNMNPLDC();
		NGAMFJNPIPD = PMILOEKDMMM();
		LoggerHelper.Info($"lastTutorialLevel={CJMKOOAOHJF}, curTutorialLevel={NGAMFJNPIPD}");
		Singleton<MessageSystemEx>.Instance.SendMessage(GKOJEFOGDGD.OnExplorationUpdate, null, null);
	}

	private int HHEDCNFGFHG(NJEDNGHNLKB JFAPFGPBLIB, KPNIDJECOML EFKLPICPEEE)
	{
		if (JFAPFGPBLIB == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		CGKPFLCJPNO(JFAPFGPBLIB, dictionary);
		if (!dictionary.TryGetValue((int)EFKLPICPEEE, out var value))
		{
			return 0;
		}
		return value;
	}

	public static uint IHHBGFCPHOO(uint LJIKGLFJAPD)
	{
		if (LJIKGLFJAPD == 0)
		{
			return 0u;
		}
		int num = Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM(OBPBFIJDEHI.MonetaryPaymentPriceBoostRatio);
		if (num <= 0)
		{
			return 0u;
		}
		uint num2 = (uint)((ulong)(LJIKGLFJAPD * num) / 1000uL);
		if (num2 == 0)
		{
			num2 = 1u;
		}
		return num2;
	}

	private void AGDPHBOENHA(List<uint> BNNFDFJMDGK)
	{
		OCNBGGLKAEN.Clear();
		foreach (uint item in BNNFDFJMDGK)
		{
			OCNBGGLKAEN.Add(new OOLIBLJFHCB(LKPKEOCIFAI.KJPEADEJLAH.GetDataById(item)));
		}
		OCNBGGLKAEN.Sort((OOLIBLJFHCB a, OOLIBLJFHCB b) =>
		{
			if (a.JJDBINEHHEK != b.JJDBINEHHEK)
			{
				if (a.JJDBINEHHEK <= b.JJDBINEHHEK)
				{
					return 1;
				}
				return -1;
			}
			return (a.JIIPEPEMJPO <= b.JIIPEPEMJPO) ? 1 : (-1);
		});
	}

	private void PGNOEODJJHC(GDHAKPPDOJN AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP.OKPIFHHGFAN == null)
		{
			AHIMLLJCLLP.OKPIFHHGFAN = new NJEDNGHNLKB();
		}
		if (AHIMLLJCLLP.PPBLDKLONID.Count < 4)
		{
			for (int i = AHIMLLJCLLP.PPBLDKLONID.Count; i < 4; i++)
			{
				AHIMLLJCLLP.PPBLDKLONID.Add(new NJEDNGHNLKB());
			}
		}
		for (int j = AHIMLLJCLLP.ACIDBBLGGGK.Count; j < 2; j++)
		{
			AHIMLLJCLLP.ACIDBBLGGGK.Add(new NJEDNGHNLKB());
		}
	}

	public static Sprite GILPHDGMGHH(uint EICKOKPLAJM, int MFKPKHGPOCK)
	{
		return GILPHDGMGHH(ACMMJKJJDCO(EICKOKPLAJM, MFKPKHGPOCK));
	}

	public int ODAMEDJPNPL(int EFKLPICPEEE, uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		int num = 0;
		if (eOICOPLMKAL != null)
		{
			num = eOICOPLMKAL.LLAAIHEOMDD;
		}
		if (num <= 0)
		{
			return 0;
		}
		int num2 = 0;
		foreach (OFILAKCDFLK item in Singleton<LOFJLNJOJHC>.Instance.OIFNDOOCJNP(GLMHFKJLMDP))
		{
			if (item.HBAJGBJBAAD <= num && !MFOJJCADFLK.FNGCCMMKDEK(item.LFBJLGIOOEE))
			{
				List<int> list = item.LFBJLGIOOEE.Split(':').Select(int.Parse).ToList();
				if (list.get_Item(0) == EFKLPICPEEE)
				{
					num2 += list.get_Item(1);
				}
			}
		}
		return num2;
	}

	private void GFEEBLCMOGM(BMBIAILLAHN BPNAMLNEDMJ)
	{
		IBGHGNDLIEE.set_Item(BPNAMLNEDMJ.FFEKGHBPMJC, BPNAMLNEDMJ.FEGGCIHBOAC);
		Singleton<MessageSystemEx>.Instance.SendMessage(43006u, null);
	}

	private static int EEKGBBGIIIF(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL?.GMIPMGAEFIL == null || DMLAAAJAFLL.GMIPMGAEFIL.Count == 0)
		{
			return 0;
		}
		uint num = DDODMMPJLPG(DMLAAAJAFLL);
		for (int i = 0; i < DMLAAAJAFLL.GMIPMGAEFIL.Count; i++)
		{
			if (DMLAAAJAFLL.GMIPMGAEFIL[i] == num)
			{
				return i;
			}
		}
		return 0;
	}

	public NLPOGECFGFG JNILJMMOFNG(uint MBIFJJHEJMF)
	{
		if (MBIFJJHEJMF < 10000000 || MBIFJJHEJMF > 99999999 || GFBACICECDP > 9)
		{
			return null;
		}
		uint num = MBIFJJHEJMF / 10000 * 100000 + GFBACICECDP * 10000 + MBIFJJHEJMF % 10000;
		return LKPKEOCIFAI.AELAIPDMBEE.GetDataById(num, ignoreEmpty: true);
	}

	public static bool NMPJCDFNHNJ()
	{
		LKPKEOCIFAI.MNPEKGHPONG.ForcePreLoadAll();
		List<KMFHNLHHFJK> list = LKPKEOCIFAI.MNPEKGHPONG.GetList();
		if (list == null)
		{
			return false;
		}
		uint num = CNBFDPIIPJP();
		for (int i = 0; i < list.Count; i++)
		{
			KMFHNLHHFJK kMFHNLHHFJK = list.get_Item(i);
			if (kMFHNLHHFJK != null && kMFHNLHHFJK.IHCHOJFOAAJ != num && BMEDDPJLDFH(kMFHNLHHFJK) && Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(336u, kMFHNLHHFJK.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	private void EEDJDLGGMLF(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		IELDJAOKDBD = BPNAMLNEDMJ.MNNKBJFLKEN;
		AGDCLMPLBOO.Clear();
		JPKHEEDPKOP jPKHEEDPKOP = BPNAMLNEDMJ.GOGEHHKEBLD;
		if (jPKHEEDPKOP != null)
		{
			foreach (uint item in jPKHEEDPKOP.PMDMOCKKHGI)
			{
				AGDCLMPLBOO.Add(item);
			}
		}
		LoggerHelper.Info("[DarkovStage] sync preStageFinished=[" + string.Join(",", AGDCLMPLBOO) + "]" + $" playing roomId={((IELDJAOKDBD != null) ? IELDJAOKDBD.IDCDOBMGOKG : 0)}" + $" mapId={((IELDJAOKDBD != null) ? IELDJAOKDBD.OBABGIKACIM : 0u)}" + " state=" + ((IELDJAOKDBD != null) ? IELDJAOKDBD.BFNMHCFDELN.ToString() : "none"));
	}

	public bool EHGBHMKDMAE(uint BNLNDANPBEH)
	{
		foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.NNLNCDFHMCM)
		{
			if (item == 0)
			{
				continue;
			}
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(item);
			if (gDHAKPPDOJN == null)
			{
				continue;
			}
			NJEDNGHNLKB nJEDNGHNLKB = EBHGMHPHHAE(item, out var _);
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
			{
				continue;
			}
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
			if (dataById == null)
			{
				continue;
			}
			uint num = dataById.AJGGBAGJJCI;
			uint num2 = 0u;
			if (gDHAKPPDOJN.OKPIFHHGFAN != null && gDHAKPPDOJN.OKPIFHHGFAN.LPPNHNIELOA != 0)
			{
				num2 += (uint)gDHAKPPDOJN.OKPIFHHGFAN.PLOJGEPEHHL;
			}
			foreach (JIBNNNKHFIB item2 in DBHFPEFLLHG)
			{
				if (item2 == null || item2.BBIPLPPPFFN == null || item2.BBIPLPPPFFN.LPPNHNIELOA == 0)
				{
					continue;
				}
				OIJFLKHENML oIJFLKHENML = item2.BBIPLPPPFFN.DGCLFFFHGPI();
				if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 307)
				{
					PAJJGBBFOKH dataById2 = LKPKEOCIFAI.DDDOJDMMGOJ.GetDataById(item2.BBIPLPPPFFN.LPPNHNIELOA);
					if (dataById2 != null && dataById2.PAPJDGEPNMB == num)
					{
						num2 += (uint)item2.BBIPLPPPFFN.PLOJGEPEHHL;
					}
				}
			}
			foreach (JIBNNNKHFIB item3 in BIJLBGOACGE)
			{
				if (item3 == null || item3.BBIPLPPPFFN == null || item3.BBIPLPPPFFN.LPPNHNIELOA == 0)
				{
					continue;
				}
				OIJFLKHENML oIJFLKHENML2 = item3.BBIPLPPPFFN.DGCLFFFHGPI();
				if (oIJFLKHENML2 != null && oIJFLKHENML2.PAPJDGEPNMB == 307)
				{
					PAJJGBBFOKH dataById3 = LKPKEOCIFAI.DDDOJDMMGOJ.GetDataById(item3.BBIPLPPPFFN.LPPNHNIELOA);
					if (dataById3 != null && dataById3.PAPJDGEPNMB == num)
					{
						num2 += (uint)item3.BBIPLPPPFFN.PLOJGEPEHHL;
					}
				}
			}
			if (num2 < BNLNDANPBEH)
			{
				return false;
			}
		}
		return true;
	}

	public static uint LEOJKEKFGBB(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		return CIBODAIAOBD(DMLAAAJAFLL, 0);
	}

	public void JDIDJGGLFBO()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(BBBKLGLJFPA(), 1);
	}

	public void EHMNELLJJOC(uint AIHEPMBNIJA, uint MFKPKHGPOCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD != null && MFKPKHGPOCK < lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
			if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bJOFKALNDIG.OLHCEDOOEKK)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
				return;
			}
		}
		JGGLNHBCIOP dKMPBDOFJNA = new JGGLNHBCIOP
		{
			BLMGEAEGHLC = AIHEPMBNIJA,
			DMPHBCMIKDG = MFKPKHGPOCK
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool MFFCOKMOGLC(NJEDNGHNLKB OIAPNLFMIFI, int PNPNFAEBNEB = -1)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.NLCEOGLCJCH == 337 || dataById.NLCEOGLCJCH == 323)
		{
			return true;
		}
		if (PNPNFAEBNEB < 0)
		{
			PNPNFAEBNEB = KHCMJNPFGDN();
		}
		return dataById.LLHOLOLDGHL <= PNPNFAEBNEB;
	}

	public static bool GOKHBIEJLKM()
	{
		if (Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		return JFGIPNGHGNL(Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD());
	}

	public uint PIOHALLEBPM()
	{
		return PIOHALLEBPM(GFBACICECDP);
	}

	public void CJGBMPKPBGJ(List<EDHILMPLMFF> BLBAOLKJKLI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (BLBAOLKJKLI == null || BLBAOLKJKLI.Count == 0)
		{
			return;
		}
		ACPFEKJDBDA aCPFEKJDBDA = new ACPFEKJDBDA();
		foreach (EDHILMPLMFF item in BLBAOLKJKLI)
		{
			if (item != null && FDIDAOBCPIN.ContainsKey(item.PAPJDGEPNMB))
			{
				IIMIJKPMDCF iMBDBDFDNLH = FDIDAOBCPIN.get_Item(item.PAPJDGEPNMB);
				aCPFEKJDBDA.OLDCFFCHHMK.Add(new BMJKLEPDHBI
				{
					NLCEOGLCJCH = iMBDBDFDNLH,
					ALPBFMIOKNP = item.EBPECFDFKJL,
					DMPHBCMIKDG = (uint)item.DJAICNKPIGO,
					PLOJGEPEHHL = item.CCFNJIAIHMB
				});
			}
		}
		if (aCPFEKJDBDA.OLDCFFCHHMK.Count != 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aCPFEKJDBDA, JJKNCOLEFOO);
		}
	}

	public void AONIKJNFCMK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HKMFJHHMOAK dKMPBDOFJNA = new HKMFJHHMOAK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private static bool PCKPNJCMMPC(uint PEPBEAFNFPJ)
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(PEPBEAFNFPJ, ignoreEmpty: true);
		if (dataById == null || dataById.DFALODJPFCH != 3)
		{
			return false;
		}
		if (dataById.BJDMOALHPPO == null || dataById.BJDMOALHPPO.Count == 0)
		{
			return false;
		}
		LBADOFKCMAH dataById2 = LKPKEOCIFAI.AGIEEKFHDMF.GetDataById(LEOJKEKFGBB(dataById), ignoreEmpty: true);
		if (dataById2 != null)
		{
			return !dataById2.MMPEEBPDGOB;
		}
		return false;
	}

	public List<NLMBNNKCAJH> PEDEECDGIAE(uint BPEDAFCKGKL, out long NPGNEPCLDJB)
	{
		return PEDEECDGIAE(BPEDAFCKGKL, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), out NPGNEPCLDJB);
	}

	private static int EBKBOJBMFAJ(JHCFGJPMEPJ EIPDNCBDFGK, KPNIDJECOML EFKLPICPEEE)
	{
		if (EIPDNCBDFGK == null)
		{
			return 10000;
		}
		for (int i = 0; i < EIPDNCBDFGK.OMLJOLDNBOE.Count; i++)
		{
			if (EIPDNCBDFGK.OMLJOLDNBOE[i] == (uint)EFKLPICPEEE)
			{
				uint num = EIPDNCBDFGK.DNKINNAGKKE[i];
				if (num < 10000)
				{
					return (int)num;
				}
				return 10000;
			}
		}
		return 10000;
	}

	public static void MKKJAEMBPBB(IList<int> LJPPCHPGGJF, IList<int> MHJJIJFELHB, List<KHCACHCHBKD> IHGGDAAAJIO)
	{
		if (LJPPCHPGGJF != null && MHJJIJFELHB != null && IHGGDAAAJIO != null)
		{
			int num = ((LJPPCHPGGJF.Count < MHJJIJFELHB.Count) ? LJPPCHPGGJF.Count : MHJJIJFELHB.Count);
			for (int i = 0; i < num; i++)
			{
				BEIODNBKGJK(IHGGDAAAJIO, LJPPCHPGGJF.get_Item(i), MHJJIJFELHB.get_Item(i));
			}
		}
	}

	public void GLBEKLHCKCA(PPGGBLMKBLO BPNAMLNEDMJ)
	{
	}

	public bool DMDBECJICJJ(bool BPLAIKECKJD, uint JJDBINEHHEK)
	{
		if (FHBNFMCDNFB.TryGetValue(JJDBINEHHEK, out var value))
		{
			uint num = (BPLAIKECKJD ? 1u : 2u);
			return ((uint)value & num) != 0;
		}
		return false;
	}

	public void NKLNOAPGDGF(uint GLMHFKJLMDP, uint CLEJHENANDK, uint JJDBINEHHEK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (GLMHFKJLMDP != 0 && CLEJHENANDK != 0 && JJDBINEHHEK != 0)
		{
			IEOIDELKOIF dKMPBDOFJNA = new IEOIDELKOIF
			{
				OMPKIALFHKL = GLMHFKJLMDP,
				HBOMEDFIFIM = CLEJHENANDK,
				CBLHHMLLKCE = JJDBINEHHEK
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public static void LMALPLIFEDJ(List<KHCACHCHBKD> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ != null && JPFCMHEDDEJ.Count > 1)
		{
			JPFCMHEDDEJ.Sort(CJEBNANDBPB);
		}
	}

	private bool PJAMEOLNECJ(int INBEPFFJIJG)
	{
		int i = 0;
		int num = 0;
		for (; i < HPEGFJANGJD.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (HPEGFJANGJD[i].BBIPLPPPFFN == null || HPEGFJANGJD[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || HPEGFJANGJD[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				num++;
			}
			if (num >= INBEPFFJIJG)
			{
				return true;
			}
		}
		return false;
	}

	public bool MAMFEAPPODC(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0)
		{
			return false;
		}
		return MCCIABBBANE(EICKOKPLAJM) != null;
	}

	public bool NPMDDBAIDMP()
	{
		NDAJDHIJCNO nDAJDHIJCNO = new NDAJDHIJCNO();
		nDAJDHIJCNO.AEKKIFDNCHB = true;
		NDAJDHIJCNO nDAJDHIJCNO2 = new NDAJDHIJCNO();
		nDAJDHIJCNO2.AEKKIFDNCHB = false;
		foreach (int item in OMNKJEGBDFA.DBFOLCPHKGI)
		{
			if (DBHFPEFLLHG[item].AEKKIFDNCHB)
			{
				nDAJDHIJCNO2.DMPHBCMIKDG.Add((uint)item);
			}
			else
			{
				nDAJDHIJCNO.DMPHBCMIKDG.Add((uint)item);
			}
		}
		if (nDAJDHIJCNO.DMPHBCMIKDG.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nDAJDHIJCNO);
		}
		if (nDAJDHIJCNO2.DMPHBCMIKDG.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nDAJDHIJCNO2);
		}
		if (nDAJDHIJCNO.DMPHBCMIKDG.Count <= 0)
		{
			return nDAJDHIJCNO2.DMPHBCMIKDG.Count > 0;
		}
		return true;
	}

	private unsafe static int NPOJCIKILAE(uint PNNMKIICJPD)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0047: Invalid comparison between Unknown and I8
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected I8, but got Unknown
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0047: Invalid comparison between Unknown and I4
		*(sbyte*)(nint)/*Error near IL_0002: Stack underflow*/ = 4;
		if ((int)/*Error near IL_0005: Stack underflow*/ >= 8)
		{
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(long*)(nint)/*Error near IL_000a: Stack underflow*/ = /*Error near IL_0009: Stack underflow*/& /*Error near IL_0009: Stack underflow*/;
			if ((int)/*Error near IL_000d: Stack underflow*/ < -1)
			{
				/*Error near IL_000d: Invalid branch target*/;
			}
			if ((int)/*Error near IL_004c: Stack underflow*/ >= 49)
			{
				/*Error: Invalid branch target*/;
			}
			if (8u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)/*Error near IL_004e: Stack underflow*/;
			/*Error near IL_0050: Read out of bounds.*/;
		}
		if ((long)/*Error near IL_004c: Stack underflow*/ >= 3539615143718754870L)
		{
			/*Error: Invalid branch target*/;
		}
		if (8u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (int)/*Error near IL_004e: Stack underflow*/;
		/*Error near IL_0050: Read out of bounds.*/;
	}

	public List<BGLFKCHOBNP> HPEKGLGNNMO()
	{
		if (BPCMPKHGLOK.Count == 0)
		{
			JFOMENLJJMG();
		}
		return BPCMPKHGLOK;
	}

	public static JNILPBDCFEI OIICNCMFOFJ(uint KOKKEMABOMA, uint JMJELFENENG)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA);
		if (dataById == null || dataById.KEPEHMDCEGK == 0)
		{
			return null;
		}
		EAKGKPMFPCK dataById2 = LKPKEOCIFAI.GAIINOEBCBO.GetDataById(dataById.KEPEHMDCEGK);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById2.BJHIGAPDGBP[i];
			JNILPBDCFEI dataById3 = LKPKEOCIFAI.FPAJDPOAHND.GetDataById(num);
			if (dataById3 != null && dataById3.OJGDEFDBBPK <= JMJELFENENG && dataById3.JOKHMGKEFND >= JMJELFENENG)
			{
				return dataById3;
			}
		}
		return null;
	}

	public static bool LGAEPMNJFNC(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		IEDPEDKKNKN dataById = LKPKEOCIFAI.OMGIPFGHBNP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (LKPKEOCIFAI.MGADKEJCHOL.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true) != null)
			{
				return true;
			}
		}
		return false;
	}

	public static float IFDPJFFBKMO(NJEDNGHNLKB OIAPNLFMIFI, string IMJEPJKHLDA)
	{
		if (OIAPNLFMIFI == null)
		{
			return 0f;
		}
		float num = IFDPJFFBKMO(OIAPNLFMIFI.LPPNHNIELOA, IMJEPJKHLDA);
		if (OIAPNLFMIFI.NMKNFHAPBBA != null && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
		{
			num += IFDPJFFBKMO(OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0], IMJEPJKHLDA + " plugin");
		}
		return num;
	}

	public static bool CMGHOEPFCMF(LGKMAACCKOO PAPJDGEPNMB)
	{
		return LKPKEOCIFAI.KLPCFEOOLAF.GetDataById((uint)PAPJDGEPNMB, ignoreEmpty: true)?.NAAFLGGJGPB ?? false;
	}

	public void GFIHNLHJEDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MODMGCAIJNL>(AFKDMDMGOAJ.MsgScDarkovTrainReward, MJHLLKGDKNK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BDFBNECNILC>(AFKDMDMGOAJ.MsgScDarkovGetExploration, FBMGAKBPDML);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FJNJJCPOJEE>(AFKDMDMGOAJ.MsgScDarkovExplorationReward, CLJNIOBOBFB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JPOJDHFJHEG>(AFKDMDMGOAJ.MsgScDarkovGetGallery, CAAICODMIAJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NNDHMCGLOCL>(AFKDMDMGOAJ.MsgScDarkovGetWeekQuest, DBDMLCMCNCB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DJMNMHIKDGE>(AFKDMDMGOAJ.MsgScDarkovRefreshWeekQuest, LIFFLDJPGPG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENOKMIHNDLJ>(AFKDMDMGOAJ.MsgScDarkovReceiveWeekQuestPointReward, GJBPMFJPJJO);
	}

	public void PJHHGGHMJHD(ulong FJLPDJOIEAI, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		if (FJLPDJOIEAI == 0L)
		{
			return;
		}
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			GDHAKPPDOJN value = item.Value;
			if (value == null || value.ACIDBBLGGGK == null)
			{
				continue;
			}
			for (int i = 0; i < value.ACIDBBLGGGK.Count; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB = value.ACIDBBLGGGK[i];
				if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == FJLPDJOIEAI)
				{
					GLMHFKJLMDP = value.OMPKIALFHKL;
					return;
				}
			}
		}
	}

	public BIFCLHKFPCP CFLALOKCIJH(uint NDMOMPFKHIF)
	{
		NHEDPIOIFEJ dataById = LKPKEOCIFAI.AAFMCJKHFAD.GetDataById(NDMOMPFKHIF, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		BIFCLHKFPCP bIFCLHKFPCP = new BIFCLHKFPCP();
		bIFCLHKFPCP.IDCIHIKILCP = dataById.IHCHOJFOAAJ;
		bIFCLHKFPCP.JKCJOPHJBNE.AddRange(dataById.JAAMHKCHIEB);
		return bIFCLHKFPCP;
	}

	public bool HIGPAADNEAO(uint GLMHFKJLMDP, NJEDNGHNLKB JFAPFGPBLIB)
	{
		if (JFAPFGPBLIB == null || JFAPFGPBLIB.MEGFONCMLPG == 0L)
		{
			return false;
		}
		if (!GBKOAHHCDKF(GLMHFKJLMDP))
		{
			return true;
		}
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null)
		{
			return true;
		}
		return JFAPFGPBLIB.MEGFONCMLPG != gDHAKPPDOJN.HHKIACNNHCK;
	}

	private static LEEEKGHLBBM IPECLABDEOJ(uint EICKOKPLAJM, uint JJDBINEHHEK)
	{
		OMMCFKCOEDG dataById = LKPKEOCIFAI.LMDKGGNJGKN.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			LEEEKGHLBBM dataById2 = LKPKEOCIFAI.AOOPPGKFMBD.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.JJDBINEHHEK == JJDBINEHHEK)
			{
				return dataById2;
			}
		}
		return null;
	}

	public void PCEDHGKBDBF()
	{
		FEPJKEOGFLA dKMPBDOFJNA = new FEPJKEOGFLA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public int KKBIBNOMDFF(AIGIEGOJEOJ IHIJNGMLPPK, NJEDNGHNLKB OIAPNLFMIFI, uint MFKPKHGPOCK, HJIDLMLOJGF PAPJDGEPNMB, HJIDLMLOJGF JIIFFIHLOPH, out int PBNEILBFMGF, uint GLMHFKJLMDP = 0u, int MNKENMOJKFI = 0)
	{
		PBNEILBFMGF = -1;
		if (IHIJNGMLPPK == null)
		{
			LoggerHelper.Error($"转移失败，协议对象为空，目标类型 {JIIFFIHLOPH}");
			return 0;
		}
		if (JIIFFIHLOPH != HJIDLMLOJGF.Repo && JIIFFIHLOPH != HJIDLMLOJGF.Bag && JIIFFIHLOPH != HJIDLMLOJGF.Safe && JIIFFIHLOPH != HJIDLMLOJGF.Fast && JIIFFIHLOPH != HJIDLMLOJGF.Season)
		{
			LoggerHelper.Error($"转移失败，目标格子类型 {JIIFFIHLOPH} 不合法");
			return 0;
		}
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.PLOJGEPEHHL <= 0)
		{
			return 0;
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Fast)
		{
			return 0;
		}
		if (!FDIDAOBCPIN.ContainsKey(PAPJDGEPNMB) || !FDIDAOBCPIN.ContainsKey(JIIFFIHLOPH))
		{
			return 0;
		}
		IIMIJKPMDCF iIMIJKPMDCF = FDIDAOBCPIN.get_Item(PAPJDGEPNMB);
		IIMIJKPMDCF nFJKOGCIEFC = FDIDAOBCPIN.get_Item(JIIFFIHLOPH);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		GPJHOIEDJGH gPJHOIEDJGH = ((dataById == null) ? null : LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.NLCEOGLCJCH));
		CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		bool flag = gPJHOIEDJGH != null && gPJHOIEDJGH.KHBIBKFEMNE != 0 && dataById2 != null;
		int num = (int)(flag ? dataById2.GFEMJCHPHMD : 0);
		RepeatedField<JIBNNNKHFIB> repeatedField = null;
		switch (JIIFFIHLOPH)
		{
		case HJIDLMLOJGF.Repo:
			repeatedField = HPEGFJANGJD;
			break;
		case HJIDLMLOJGF.Bag:
			repeatedField = DBHFPEFLLHG;
			break;
		case HJIDLMLOJGF.Safe:
			repeatedField = BIJLBGOACGE;
			break;
		case HJIDLMLOJGF.Season:
			repeatedField = CMDEEDLMOKE;
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			repeatedField = BHKAGMELBKC;
			break;
		}
		if (GLMHFKJLMDP == 0)
		{
			if (iIMIJKPMDCF == IIMIJKPMDCF.BulletBag)
			{
				BEMJNNJGAPI(OIAPNLFMIFI.MEGFONCMLPG, out GLMHFKJLMDP);
			}
			if (iIMIJKPMDCF == IIMIJKPMDCF.ModBag)
			{
				GPALFHLABGM(OIAPNLFMIFI.MEGFONCMLPG, out GLMHFKJLMDP);
			}
		}
		ulong kDPAHBCGJBA = ((iIMIJKPMDCF != IIMIJKPMDCF.ExclusiveWeaponBag) ? 0 : (EBHGMHPHHAE(GLMHFKJLMDP, out var _)?.MEGFONCMLPG ?? 0));
		int num2 = ((MNKENMOJKFI > 0) ? Mathf.Min(MNKENMOJKFI, OIAPNLFMIFI.PLOJGEPEHHL) : OIAPNLFMIFI.PLOJGEPEHHL);
		int num3 = OIAPNLFMIFI.PLOJGEPEHHL - num2;
		int num4 = num2;
		bool flag2 = PAPJDGEPNMB == JIIFFIHLOPH;
		if (flag && repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (num4 <= 0)
				{
					break;
				}
				if ((flag2 && i == (int)MFKPKHGPOCK) || NPNHLABIIIJ(IHIJNGMLPPK, nFJKOGCIEFC, i))
				{
					continue;
				}
				NJEDNGHNLKB nJEDNGHNLKB = repeatedField[i]?.BBIPLPPPFFN;
				if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA != OIAPNLFMIFI.LPPNHNIELOA || nJEDNGHNLKB.PLOJGEPEHHL <= 0)
				{
					continue;
				}
				int num5 = ((num == 0) ? num4 : (num - nJEDNGHNLKB.PLOJGEPEHHL));
				if (num5 > 0)
				{
					int num6 = Mathf.Min(num5, num4);
					num4 -= num6;
					if (PBNEILBFMGF < 0)
					{
						PBNEILBFMGF = i;
					}
					AOBIHKHPHJA(IHIJNGMLPPK, OIAPNLFMIFI, iIMIJKPMDCF, MFKPKHGPOCK, nFJKOGCIEFC, (uint)i, nJEDNGHNLKB, nJEDNGHNLKB.PLOJGEPEHHL + num6, num4 + num3, GLMHFKJLMDP, kDPAHBCGJBA);
				}
			}
		}
		if (num4 > 0 && JIIFFIHLOPH == HJIDLMLOJGF.Fast)
		{
			for (int j = 0; j < FPGCLNKFNBB.Count; j++)
			{
				if (num4 <= 0)
				{
					break;
				}
				if (FPGCLNKFNBB[j] == 0 && !NPNHLABIIIJ(IHIJNGMLPPK, nFJKOGCIEFC, j))
				{
					if (PBNEILBFMGF < 0)
					{
						PBNEILBFMGF = j;
					}
					AOBIHKHPHJA(IHIJNGMLPPK, OIAPNLFMIFI, iIMIJKPMDCF, MFKPKHGPOCK, nFJKOGCIEFC, (uint)j, OIAPNLFMIFI, OIAPNLFMIFI.PLOJGEPEHHL, OIAPNLFMIFI.PLOJGEPEHHL, GLMHFKJLMDP, kDPAHBCGJBA);
					num4 = 0;
					break;
				}
			}
		}
		else if (num4 > 0 && repeatedField != null)
		{
			for (int k = 0; k < repeatedField.Count; k++)
			{
				if (num4 <= 0)
				{
					break;
				}
				if ((flag2 && k == (int)MFKPKHGPOCK) || NPNHLABIIIJ(IHIJNGMLPPK, nFJKOGCIEFC, k))
				{
					continue;
				}
				NJEDNGHNLKB nJEDNGHNLKB2 = repeatedField[k]?.BBIPLPPPFFN;
				if (nJEDNGHNLKB2 == null || nJEDNGHNLKB2.LPPNHNIELOA == 0 || nJEDNGHNLKB2.PLOJGEPEHHL <= 0)
				{
					int num7 = ((flag && num > 0) ? Mathf.Min(num, num4) : num4);
					num4 -= num7;
					if (PBNEILBFMGF < 0)
					{
						PBNEILBFMGF = k;
					}
					AOBIHKHPHJA(IHIJNGMLPPK, OIAPNLFMIFI, iIMIJKPMDCF, MFKPKHGPOCK, nFJKOGCIEFC, (uint)k, null, num7, num4 + num3, GLMHFKJLMDP, kDPAHBCGJBA);
				}
			}
		}
		int num8 = num2 - num4;
		if (num8 <= 0)
		{
			if (PAPJDGEPNMB != HJIDLMLOJGF.Season || JIIFFIHLOPH != HJIDLMLOJGF.Bag)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2001033));
			}
			LoggerHelper.Error($"转移失败，目标格子不足，目标类型 {JIIFFIHLOPH}，物品 {OIAPNLFMIFI.LPPNHNIELOA} 数量 {OIAPNLFMIFI.PLOJGEPEHHL}");
			return 0;
		}
		return num8;
	}

	public static string DHJJLAPENIP(uint EKAICMDIJDF, uint CJMOHNKPPKA)
	{
		PPGOHCILCML pPGOHCILCML = CGNBCNILFLP(EKAICMDIJDF, CJMOHNKPPKA);
		if (pPGOHCILCML == null)
		{
			return string.Empty;
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(pPGOHCILCML.BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById == null || dataById.KNBHFLHNPHF == 0)
		{
			return string.Empty;
		}
		AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.KNBHFLHNPHF, ignoreEmpty: true);
		if (dataById2?.LOFOELMBDBM == null)
		{
			return string.Empty;
		}
		return dataById2.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public void CLOCHLILJIE(uint IHCHOJFOAAJ, FPMEMJGMAJF PJOEPJLIBJB)
	{
		ABKGHKIOIIH aBKGHKIOIIH = new ABKGHKIOIIH();
		if (IHCHOJFOAAJ != 0)
		{
			aBKGHKIOIIH.AFCJNMJPIJP.Add(IHCHOJFOAAJ);
		}
		aBKGHKIOIIH.NEHAAJCANMG = ACOMAGONNML;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aBKGHKIOIIH, PJOEPJLIBJB);
	}

	private void GJBPMFJPJJO(ENOKMIHNDLJ IHIJNGMLPPK)
	{
		JOMPIFGDLHP(IHIJNGMLPPK.DOKPKGPNOMB);
	}

	public bool JGFMGPFLJJI(out int PFNPEEJGDCC, out CGMHHCMEOLI MOCNOCHBIGD)
	{
		PFNPEEJGDCC = -1;
		MOCNOCHBIGD = CGMHHCMEOLI.None;
		List<BGLFKCHOBNP> list = HPEKGLGNNMO();
		for (int i = 1; i < list.Count; i++)
		{
			BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(i);
			if (!GCKAMHBDKMH(bGLFKCHOBNP) || PGCDLFJOLEL.OOCOIBFDPPE("ESSeasonQuestStageUnlockSeen{0}", 0, bGLFKCHOBNP.PAPNJOHELJJ) != 0)
			{
				continue;
			}
			PGCDLFJOLEL.JLMFMPLFJFL("ESSeasonQuestStageUnlockSeen{0}", 1, bGLFKCHOBNP.PAPNJOHELJJ);
			if (PFNPEEJGDCC < 0)
			{
				PFNPEEJGDCC = i;
				bool flag = bGLFKCHOBNP.IAJFGBNONCO.Exists((OIFKBPHABII condition) => condition.PLAJOGOEFKM != 0);
				MOCNOCHBIGD = ((!flag) ? CGMHHCMEOLI.TimeUnlock : CGMHHCMEOLI.ConditionUnlock);
			}
		}
		return PFNPEEJGDCC >= 0;
	}

	public bool GJAGAPGPKMB()
	{
		if (MJBCLIGOCKL == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			if (JCKNDHCJPBN(item.Value) && PFKJFCKBADP(item.Value))
			{
				return true;
			}
		}
		return false;
	}

	public int LPJPKHAHJGG(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP)
	{
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null || gDHAKPPDOJN.PPBLDKLONID == null)
		{
			return 0;
		}
		int num = 0;
		foreach (NJEDNGHNLKB item in gDHAKPPDOJN.PPBLDKLONID)
		{
			if (item == null || item.LPPNHNIELOA == 0)
			{
				continue;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(item.LPPNHNIELOA);
			if (dataById != null)
			{
				FEFLNFPDAKK dataById2 = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.ABPPMKJLBDD);
				if (dataById2 != null && dataById2.IBCKNHDOMOB.ContainsKey((int)EFKLPICPEEE))
				{
					int mKHOIJGNIIM = BCGEKJCMHKH(item, dataById.DCECEBIHNBH, EFKLPICPEEE);
					num += KGOKILAGIJJ(dataById2.IBCKNHDOMOB[(int)EFKLPICPEEE], mKHOIJGNIIM);
				}
			}
		}
		return num;
	}

	private int PBKKBCIJGBH(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		foreach (BGLFKCHOBNP item in HPEKGLGNNMO())
		{
			if (JEPFKIDAJAB(item))
			{
				num++;
			}
		}
		return num;
	}

	public static int GNLAFLMOCNE(uint EONGALBBLOO)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(string.Format(GDHGEBFCLEI, EONGALBBLOO), 0);
	}

	public void OPCDIIKCBLI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FDNIPKNOGMP dKMPBDOFJNA = new FDNIPKNOGMP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int EFBJLNAANFP()
	{
		return (JINCIAMEFLL() + KKBLCNCAMHF()) / 2;
	}

	public bool JCMPNMEFOMK(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return true;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		if (dataById.NLCEOGLCJCH != 337)
		{
			return dataById.NLCEOGLCJCH == 323;
		}
		return true;
	}

	private static int GKMCNMJLBAN(NJEDNGHNLKB OIAPNLFMIFI, uint NJHEHDGKPHI, KPNIDJECOML EFKLPICPEEE)
	{
		if (!ACEFIFCAKAN(OIAPNLFMIFI, out var KLMJCDOJJGP))
		{
			return 10000;
		}
		return EBKBOJBMFAJ(HHCOHDAFJNO(NJHEHDGKPHI, KLMJCDOJJGP)?.KNDCNDBDGCM, EFKLPICPEEE);
	}

	public static int GMLIHOJGGNB(NJEDNGHNLKB JFAPFGPBLIB)
	{
		return JFAPFGPBLIB?.PEHCALJNMGF?.AMOLAHHJGOH?.Count ?? 0;
	}

	public void CLBHPKAMGDC(uint DLLNHEHNJLO)
	{
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null || dataById.FNOENKPNKHI.Count == 0)
		{
			return;
		}
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (JCCLMMJNFGD(dataById2))
			{
				if (dataById2.DFALODJPFCH == 1)
				{
					PIPJGENOOGJ(dataById2.LCBPLJMNEAE, FNOFDOFBMKM(dataById2));
				}
				else if (dataById2.DFALODJPFCH == 2)
				{
					NCPEGIEHKOO(dataById2.LCBPLJMNEAE, DDODMMPJLPG(dataById2));
				}
				else if (dataById2.DFALODJPFCH == 3 && !PCKPNJCMMPC(dataById2.LCBPLJMNEAE))
				{
					List<uint> list = new List<uint>();
					MCGFHAHPJIC(dataById2, list);
					BNFAMALJOFN(dataById2.LCBPLJMNEAE, list);
				}
			}
		}
	}

	public void EFDJAFGIPDE(NJEDNGHNLKB OIAPNLFMIFI, uint MFKPKHGPOCK, HJIDLMLOJGF PAPJDGEPNMB, int CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (PAPJDGEPNMB != HJIDLMLOJGF.Repo && PAPJDGEPNMB != HJIDLMLOJGF.Bag && PAPJDGEPNMB != HJIDLMLOJGF.Safe && PAPJDGEPNMB != HJIDLMLOJGF.Season)
		{
			LoggerHelper.Error($"拆分失败，源格子类型 {PAPJDGEPNMB} 不合法，只有仓库、背包、保险箱、赛季保险箱可以拆分");
		}
		else
		{
			if (OIAPNLFMIFI == null || CCFNJIAIHMB == 0)
			{
				return;
			}
			if (!FDIDAOBCPIN.ContainsKey(PAPJDGEPNMB))
			{
				LoggerHelper.Error($"转移失败，未找到物品类型 {PAPJDGEPNMB} 对应的协议类型");
				return;
			}
			HJIDLMLOJGF hJIDLMLOJGF = PAPJDGEPNMB;
			if (PAPJDGEPNMB == HJIDLMLOJGF.Safe)
			{
				hJIDLMLOJGF = HJIDLMLOJGF.Bag;
			}
			List<int> list = CHOBOKFPGMJ(hJIDLMLOJGF, 1);
			if (list.Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2001033));
				LoggerHelper.Error($"拆分失败，目标格子不足，类型 {hJIDLMLOJGF} 需要1个格子");
			}
			else
			{
				DDHCCOBFODA(OIAPNLFMIFI, MFKPKHGPOCK, FDIDAOBCPIN.get_Item(PAPJDGEPNMB), (uint)list.get_Item(0), CCFNJIAIHMB, JJKNCOLEFOO);
			}
		}
	}

	public uint GFAKONEELAL()
	{
		uint num = EHOLMGBGPDD();
		if (num == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.LJMPJECCEHB.GetDataById(num, ignoreEmpty: true)?.OMPKIALFHKL ?? 0;
	}

	public bool EBLBEJIEJGK(GGKCKLIDHPP MCMPKCNFHJM)
	{
		uint num = KGAGPANAILB(MCMPKCNFHJM.DPLHHPDKJNG, MCMPKCNFHJM.MOODIJJGNPB);
		if (num != 0)
		{
			return num <= GFBACICECDP;
		}
		return true;
	}

	public static PBAGCMJFFDJ PGOLDNCBFOK(Action<Action> BDBJCJBNBEL, Action GABHIJJKEOE = null)
	{
		return new PBAGCMJFFDJ(GABHIJJKEOE)
		{
			FEMADMMMNOC = true,
			DMOKPDBFEEI = BDBJCJBNBEL
		};
	}

	public int ONHPBKPIILK(uint MAHPLAAOBNC)
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC);
		if (dataById == null)
		{
			return 0;
		}
		int num = int.MaxValue;
		for (int i = 0; i < dataById.MOFGFHODELK.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.MOFGFHODELK.OMLJOLDNBOE[i];
			uint num2 = dataById.MOFGFHODELK.DNKINNAGKKE[i];
			uint num3 = (uint)Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) / num2;
			if (num != int.MaxValue)
			{
				num = ((num < num3) ? num : ((int)num3));
			}
			else
			{
				num = (int)num3;
			}
		}
		for (int j = 0; j < dataById.LJGDCPCHKKO.OMLJOLDNBOE.Count; j++)
		{
			uint iHCHOJFOAAJ2 = dataById.LJGDCPCHKKO.OMLJOLDNBOE[j];
			uint num4 = dataById.LJGDCPCHKKO.DNKINNAGKKE[j];
			uint num5 = (uint)Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ2, 0L) / num4;
			if (num != int.MaxValue)
			{
				num = ((num < num5) ? num : ((int)num5));
			}
			else
			{
				num = (int)num5;
			}
		}
		return num;
	}

	public int AIGDBKEPGIH(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return 0;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		return LFJNAMPPNPN(dataById.LLHOLOLDGHL);
	}

	private static bool MGFEPLKMOAP(LFDFIFBFDOJ DMLAAAJAFLL, int JFDBEBMJNEE, out string AOFIBJHNADB)
	{
		AOFIBJHNADB = null;
		if (DMLAAAJAFLL?.BJDMOALHPPO == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= DMLAAAJAFLL.BJDMOALHPPO.Count)
		{
			return false;
		}
		AOFIBJHNADB = DMLAAAJAFLL.BJDMOALHPPO[JFDBEBMJNEE];
		return !string.IsNullOrEmpty(AOFIBJHNADB);
	}

	public int CFCAHOGICMM(NJEDNGHNLKB OIAPNLFMIFI, uint MFKPKHGPOCK, HJIDLMLOJGF PAPJDGEPNMB, HJIDLMLOJGF JIIFFIHLOPH, bool HBGEGBEDIFP = false, FPMEMJGMAJF JJKNCOLEFOO = null, ulong KDPAHBCGJBA = 0uL, bool FACMABGMPMI = true)
	{
		if (JIIFFIHLOPH != HJIDLMLOJGF.Repo && JIIFFIHLOPH != HJIDLMLOJGF.Bag && JIIFFIHLOPH != HJIDLMLOJGF.Safe && JIIFFIHLOPH != HJIDLMLOJGF.Fast && JIIFFIHLOPH != HJIDLMLOJGF.Season && JIIFFIHLOPH != HJIDLMLOJGF.AttachmentRepo)
		{
			LoggerHelper.Error($"转移失败，目标格子类型 {JIIFFIHLOPH} 不合法");
			JJKNCOLEFOO?.Invoke(-1000002);
			return -1;
		}
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.PLOJGEPEHHL <= 0)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return -1;
		}
		HJIDLMLOJGF hJIDLMLOJGF = PAPJDGEPNMB;
		uint num = MFKPKHGPOCK;
		if (hJIDLMLOJGF == HJIDLMLOJGF.Fast)
		{
			HJIDLMLOJGF KMGKMBGJOCK = HJIDLMLOJGF.None;
			int MFKPKHGPOCK2 = -1;
			JPCJLIBCEOC(OIAPNLFMIFI.MEGFONCMLPG, out KMGKMBGJOCK, out MFKPKHGPOCK2);
			if (MFKPKHGPOCK2 == -1 || !FDIDAOBCPIN.ContainsKey(KMGKMBGJOCK))
			{
				LoggerHelper.Error($"转移失败，背包或保险箱中未找到快捷栏物品 {OIAPNLFMIFI.MEGFONCMLPG}");
				JJKNCOLEFOO?.Invoke(-1000002);
				return -1;
			}
			hJIDLMLOJGF = KMGKMBGJOCK;
			num = (uint)MFKPKHGPOCK2;
		}
		if (!FDIDAOBCPIN.ContainsKey(hJIDLMLOJGF) || !FDIDAOBCPIN.ContainsKey(JIIFFIHLOPH))
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return 0;
		}
		IIMIJKPMDCF iIMIJKPMDCF = FDIDAOBCPIN.get_Item(hJIDLMLOJGF);
		IIMIJKPMDCF nFJKOGCIEFC = FDIDAOBCPIN.get_Item(JIIFFIHLOPH);
		uint GLMHFKJLMDP = 0u;
		if (iIMIJKPMDCF == IIMIJKPMDCF.BulletBag)
		{
			BEMJNNJGAPI(OIAPNLFMIFI.MEGFONCMLPG, out GLMHFKJLMDP);
		}
		if (iIMIJKPMDCF == IIMIJKPMDCF.ModBag)
		{
			GPALFHLABGM(OIAPNLFMIFI.MEGFONCMLPG, out GLMHFKJLMDP);
		}
		if (iIMIJKPMDCF == IIMIJKPMDCF.ExclusiveWeaponBag && KDPAHBCGJBA != 0L)
		{
			PJHHGGHMJHD(KDPAHBCGJBA, out GLMHFKJLMDP);
		}
		if (iIMIJKPMDCF == IIMIJKPMDCF.ExclusiveWeaponBag && KDPAHBCGJBA == 0L)
		{
			KDPAHBCGJBA = EBHGMHPHHAE(GLMHFKJLMDP, out var _)?.MEGFONCMLPG ?? 0;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		GPJHOIEDJGH gPJHOIEDJGH = ((dataById == null) ? null : LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.NLCEOGLCJCH));
		CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		bool flag = gPJHOIEDJGH != null && gPJHOIEDJGH.KHBIBKFEMNE != 0 && dataById2 != null;
		int num2 = (int)(flag ? dataById2.GFEMJCHPHMD : 0);
		RepeatedField<JIBNNNKHFIB> repeatedField = null;
		switch (JIIFFIHLOPH)
		{
		case HJIDLMLOJGF.Repo:
			repeatedField = HPEGFJANGJD;
			break;
		case HJIDLMLOJGF.Bag:
			repeatedField = DBHFPEFLLHG;
			break;
		case HJIDLMLOJGF.Safe:
			repeatedField = BIJLBGOACGE;
			break;
		case HJIDLMLOJGF.Season:
			repeatedField = CMDEEDLMOKE;
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			repeatedField = BHKAGMELBKC;
			break;
		}
		if (!CIGKLEIKNEM(JIIFFIHLOPH, OIAPNLFMIFI.LPPNHNIELOA, OIAPNLFMIFI.PLOJGEPEHHL, hJIDLMLOJGF, num, HBGEGBEDIFP))
		{
			if (PAPJDGEPNMB != HJIDLMLOJGF.Season || JIIFFIHLOPH != HJIDLMLOJGF.Bag)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2001033));
			}
			LoggerHelper.Error($"转移失败，目标格子不足，目标类型 {JIIFFIHLOPH}，物品 {OIAPNLFMIFI.LPPNHNIELOA} 数量 {OIAPNLFMIFI.PLOJGEPEHHL}");
			JJKNCOLEFOO?.Invoke(-1000002);
			return -1;
		}
		int num3 = OIAPNLFMIFI.PLOJGEPEHHL;
		int num4 = -1;
		bool flag2 = hJIDLMLOJGF == JIIFFIHLOPH;
		AIGIEGOJEOJ aIGIEGOJEOJ = new AIGIEGOJEOJ();
		if ((!HBGEGBEDIFP & flag) && repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (num3 <= 0)
				{
					break;
				}
				if (flag2 && i == (int)num)
				{
					continue;
				}
				NJEDNGHNLKB nJEDNGHNLKB = repeatedField[i]?.BBIPLPPPFFN;
				if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA != OIAPNLFMIFI.LPPNHNIELOA || nJEDNGHNLKB.PLOJGEPEHHL <= 0)
				{
					continue;
				}
				int num5 = ((num2 == 0) ? num3 : (num2 - nJEDNGHNLKB.PLOJGEPEHHL));
				if (num5 > 0)
				{
					int num6 = Mathf.Min(num5, num3);
					num3 -= num6;
					if (num4 < 0)
					{
						num4 = i;
					}
					AOBIHKHPHJA(aIGIEGOJEOJ, OIAPNLFMIFI, iIMIJKPMDCF, num, nFJKOGCIEFC, (uint)i, nJEDNGHNLKB, nJEDNGHNLKB.PLOJGEPEHHL + num6, num3, GLMHFKJLMDP, KDPAHBCGJBA);
				}
			}
		}
		if (num3 > 0 && JIIFFIHLOPH == HJIDLMLOJGF.Fast)
		{
			for (int j = 0; j < FPGCLNKFNBB.Count; j++)
			{
				if (num3 <= 0)
				{
					break;
				}
				if (FPGCLNKFNBB[j] == 0)
				{
					if (num4 < 0)
					{
						num4 = j;
					}
					AOBIHKHPHJA(aIGIEGOJEOJ, OIAPNLFMIFI, iIMIJKPMDCF, num, nFJKOGCIEFC, (uint)j, OIAPNLFMIFI, OIAPNLFMIFI.PLOJGEPEHHL, OIAPNLFMIFI.PLOJGEPEHHL, GLMHFKJLMDP, KDPAHBCGJBA);
					num3 = 0;
					break;
				}
			}
		}
		else if (num3 > 0 && repeatedField != null)
		{
			for (int k = 0; k < repeatedField.Count; k++)
			{
				if (num3 <= 0)
				{
					break;
				}
				if (flag2 && k == (int)num)
				{
					continue;
				}
				NJEDNGHNLKB nJEDNGHNLKB2 = repeatedField[k]?.BBIPLPPPFFN;
				if (nJEDNGHNLKB2 == null || nJEDNGHNLKB2.LPPNHNIELOA == 0 || nJEDNGHNLKB2.PLOJGEPEHHL <= 0)
				{
					int num7 = ((flag && num2 > 0) ? Mathf.Min(num2, num3) : num3);
					num3 -= num7;
					if (num4 < 0)
					{
						num4 = k;
					}
					AOBIHKHPHJA(aIGIEGOJEOJ, OIAPNLFMIFI, iIMIJKPMDCF, num, nFJKOGCIEFC, (uint)k, null, num7, num3, GLMHFKJLMDP, KDPAHBCGJBA);
					if (num7 == OIAPNLFMIFI.PLOJGEPEHHL && aIGIEGOJEOJ.GBNDMKJBCKO.Count > 0)
					{
						aIGIEGOJEOJ.GBNDMKJBCKO[aIGIEGOJEOJ.GBNDMKJBCKO.Count - 1].KHCFIGIJBHG.BBIPLPPPFFN.MEGFONCMLPG = OIAPNLFMIFI.MEGFONCMLPG;
					}
				}
			}
		}
		if (FACMABGMPMI)
		{
			BMPCFFFHKGM.KALNDCABCFF(JIIFFIHLOPH, num4);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aIGIEGOJEOJ, JJKNCOLEFOO);
		return num4;
	}

	public bool OMCJADAOCOF(bool EEMBCJOEPCI = false)
	{
		if (!EEMBCJOEPCI && !DKCBJHGFHBG())
		{
			return false;
		}
		if (!EEMBCJOEPCI && !KOPJNPCNDOE())
		{
			return false;
		}
		return EDNNJBFJNFH().Count > 0;
	}

	private bool BFCNDPBKJNM(EBOAPJKHDLL GGACIOJMJKF, AECCNIIGOJK OMDPMFDBGBO)
	{
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById((uint)OMDPMFDBGBO, ignoreEmpty: true);
		if (dataById != null && dataById.EMOKBDNACKN == 1)
		{
			return true;
		}
		uint num = AKHNMLFBABO((uint)GGACIOJMJKF);
		HCOGKGGKCIM dataById2 = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById3 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById2.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById3 == null || dataById3.GFGAGCCCFNG != (uint)GGACIOJMJKF || dataById3.JJDBINEHHEK > num)
			{
				continue;
			}
			LLAIJEBBHED dataById4 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById3.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById4 == null || dataById4.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById4.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById5 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById4.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById5 != null && dataById5.BLKGMOMMADI == (uint)OMDPMFDBGBO)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void ICNBJBPAKFJ(NGNAGFKIDEN DCMFMMPBBHK)
	{
		FJJENKLCIBG.Add(DCMFMMPBBHK.NEHAAJCANMG);
		APNBFCPJJOB = 0u;
		GKNFLGMKJFM();
		EJILMCMOIKE();
		if (!Singleton<FFCPJMPJBKK>.Instance.ENKLPCMNOBP)
		{
			return;
		}
		MessageBox.ShowTopMessageBox(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2019073), null, (object BPHHALPPCME) =>
		{
			if (ACOMAGONNML != 0)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 41171)
				{
					PHJCIONBFBC(null);
				}
				else
				{
					Singleton<FFCPJMPJBKK>.Instance.LCAPOJKKDMC();
				}
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			}
		}, null, -100, showCancelButton: false);
	}

	private static uint DDODMMPJLPG(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		uint num = LEOJKEKFGBB(DMLAAAJAFLL);
		if (DMLAAAJAFLL?.GMIPMGAEFIL == null || DMLAAAJAFLL.GMIPMGAEFIL.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < DMLAAAJAFLL.GMIPMGAEFIL.Count; i++)
		{
			if (DMLAAAJAFLL.GMIPMGAEFIL[i] == num)
			{
				return num;
			}
		}
		if (num < DMLAAAJAFLL.GMIPMGAEFIL.Count)
		{
			return DMLAAAJAFLL.GMIPMGAEFIL[(int)num];
		}
		return DMLAAAJAFLL.GMIPMGAEFIL[0];
	}

	public bool LJFPDCMDCPM(string FCMKJABEDAA, FPMEMJGMAJF JJKNCOLEFOO)
	{
		LABFGEOOEEJ dKMPBDOFJNA = new LABFGEOOEEJ
		{
			NGKDJOAJPGD = (FCMKJABEDAA ?? string.Empty)
		};
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO) != 0;
	}

	public float OBDDNNCPEAO(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return 0f;
		}
		if (GCGMGECDLOD(DMLAAAJAFLL.LCBPLJMNEAE, out var IMBDBDFDNLH) && IMBDBDFDNLH.IBIIBPHPJPB == LCKPDPCMGEC.FMIKMODLPGJ.SliderValue)
		{
			return IMBDBDFDNLH.IOFPLEMOBGJ;
		}
		return FNOFDOFBMKM(DMLAAAJAFLL);
	}

	private static bool IGBDPHCLNIA(uint PNNMKIICJPD, uint LKJJDDCIOML, int MFKPKHGPOCK)
	{
		IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(PNNMKIICJPD, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		CEOHFCPIPCK dataById2 = LKPKEOCIFAI.HPIIFCLODME.GetDataById(dataById.PAPJDGEPNMB, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return false;
		}
		if (LKJJDDCIOML != 0 && dataById2.JPMFEGCIKGD != null && !dataById2.JPMFEGCIKGD.Contains(LKJJDDCIOML))
		{
			return false;
		}
		return NPOJCIKILAE(PNNMKIICJPD) == MFKPKHGPOCK;
	}

	public List<LFIOCCOEFEO> BNPAIFLNOLA()
	{
		List<LFIOCCOEFEO> list = new List<LFIOCCOEFEO>();
		if (MBCOBLOPKFF?.ILJDJBABADG == null)
		{
			return list;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (KeyValuePair<uint, EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD> item in MBCOBLOPKFF.ILJDJBABADG)
		{
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD value = item.Value;
			if (value?.CGEIPFNNNGC == null)
			{
				continue;
			}
			for (int i = 0; i < value.CGEIPFNNNGC.Count; i++)
			{
				EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = value.CGEIPFNNNGC[i];
				if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0 && num >= bJOFKALNDIG.OLHCEDOOEKK)
				{
					list.Add(new LFIOCCOEFEO
					{
						BLMGEAEGHLC = item.Key,
						DMPHBCMIKDG = (uint)i,
						PJANDAKLMFD = bJOFKALNDIG.PJANDAKLMFD,
						PLOJGEPEHHL = bJOFKALNDIG.PLOJGEPEHHL
					});
				}
			}
		}
		return list;
	}

	public static string DFJOIDMBNGL(JJAAHPHAONG EPCMFJADIGC)
	{
		return EPCMFJADIGC switch
		{
			JJAAHPHAONG.BASIC => HOMJKCMHFCE.OEFJKLGKDEC(2015003), 
			JJAAHPHAONG.GUARD => HOMJKCMHFCE.OEFJKLGKDEC(2015004), 
			JJAAHPHAONG.SURVIVE => HOMJKCMHFCE.OEFJKLGKDEC(2015005), 
			JJAAHPHAONG.ATTACK => HOMJKCMHFCE.OEFJKLGKDEC(2015006), 
			JJAAHPHAONG.ACTION => HOMJKCMHFCE.OEFJKLGKDEC(2015007), 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(2015008), 
		};
	}

	public int JCOMLMOEGEJ()
	{
		return FDILKJPDBCJ(DBHFPEFLLHG) + FDILKJPDBCJ(BHKAGMELBKC);
	}

	public NJEDNGHNLKB CLGJNBLDHPJ(ulong FJLPDJOIEAI)
	{
		foreach (JIBNNNKHFIB item in DBHFPEFLLHG)
		{
			NJEDNGHNLKB nJEDNGHNLKB = item.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == FJLPDJOIEAI)
			{
				return item.BBIPLPPPFFN;
			}
		}
		return null;
	}

	private string BBBKLGLJFPA()
	{
		return "ESSuppliesReminder_" + MBOKFAKLNCK();
	}

	public List<int> NGHJOCJGGNM(RepeatedField<uint> CDIPFANGEPI)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < HPEGFJANGJD.Count; i++)
		{
			JIBNNNKHFIB jIBNNNKHFIB = HPEGFJANGJD[i];
			if (jIBNNNKHFIB != null && jIBNNNKHFIB.BBIPLPPPFFN != null && jIBNNNKHFIB.BBIPLPPPFFN.DGCLFFFHGPI() != null && CDIPFANGEPI.Contains((uint)jIBNNNKHFIB.BBIPLPPPFFN.DGCLFFFHGPI().PAPJDGEPNMB))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public bool HJPBNGGMFPG()
	{
		for (int i = 1; i <= 5; i++)
		{
			if (LKEMHKLCCBF((uint)i))
			{
				return true;
			}
		}
		return false;
	}

	private int LAEFAJCCIHL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!FCHHOIGGBJB(2u))
		{
			return 0;
		}
		return 1;
	}

	private void DKDNAAMCFDL()
	{
		MOMMBKHJCOP = null;
	}

	public static void NPPHPHFGKCL(List<uint> BFPPAFHLKIA)
	{
		if (BFPPAFHLKIA == null)
		{
			return;
		}
		BFPPAFHLKIA.Clear();
		LKPKEOCIFAI.GEMJPDLAIME.ForcePreLoadAll();
		List<LKMMKJBBGOL> list = LKPKEOCIFAI.GEMJPDLAIME.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LKMMKJBBGOL lKMMKJBBGOL = list.get_Item(i);
			if (lKMMKJBBGOL != null && lKMMKJBBGOL.IHCHOJFOAAJ != 0)
			{
				BFPPAFHLKIA.Add(lKMMKJBBGOL.IHCHOJFOAAJ);
			}
		}
	}

	public static int MMFFBDCCLGP(uint HBOCKPNAHOP)
	{
		if (HBOCKPNAHOP == 0)
		{
			return -1;
		}
		CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(HBOCKPNAHOP);
		if (dataById == null)
		{
			return -1;
		}
		uint num = DFJHENCNELA(dataById.NLCEOGLCJCH);
		if (num == 0)
		{
			return -1;
		}
		return (int)(num - 1);
	}

	public List<uint> APDFNBMHHLJ(uint HPKGCLIPCCO)
	{
		List<uint> list = new List<uint>();
		if (HPKGCLIPCCO == 0)
		{
			return list;
		}
		uint num = BOAALBAAGOJ(HPKGCLIPCCO);
		if (num != 0)
		{
			LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				return EGDOBHKGKPO(dataById);
			}
		}
		LBADOFKCMAH dataById2 = LKPKEOCIFAI.AGIEEKFHDMF.GetDataById(HPKGCLIPCCO, ignoreEmpty: true);
		if (dataById2?.EGOIPEKFEBE != null)
		{
			for (int i = 0; i < dataById2.EGOIPEKFEBE.Count; i++)
			{
				list.Add(dataById2.EGOIPEKFEBE[i]);
			}
		}
		return list;
	}

	private void MENPBJFENPL()
	{
		HPEGFJANGJD.Clear();
		DBHFPEFLLHG.Clear();
		BHKAGMELBKC.Clear();
		OMNKJEGBDFA.NOOKOPFNHOD = false;
		BMPCFFFHKGM.BALFHKCEIBG = false;
	}

	private void IAKKIBOGOCH(AHPDLPHBPAK NACIJHEKJAI)
	{
		if (!PLNKADFPLOE.ContainsKey(NACIJHEKJAI.DMHCKOJOPNN))
		{
			PLNKADFPLOE.Add(NACIJHEKJAI.DMHCKOJOPNN, value: false);
		}
		else
		{
			PLNKADFPLOE.set_Item(NACIJHEKJAI.DMHCKOJOPNN, false);
		}
	}

	public LGCMJAFPENO JNFHFKHBFNE(uint CFEGNDKFNFP)
	{
		LGCMJAFPENO lGCMJAFPENO = new LGCMJAFPENO
		{
			NEHAAJCANMG = CFEGNDKFNFP
		};
		lGCMJAFPENO.MNLCHFBMCBC.Add(2025031u);
		HDFKDGAHIDN dataById = LKPKEOCIFAI.KJJLHJIONOL.GetDataById(CFEGNDKFNFP, ignoreEmpty: true);
		if (dataById != null)
		{
			lGCMJAFPENO.HBBIOEEFDPG = dataById.AONOBFFFPFK;
			lGCMJAFPENO.NENHDKGDBID = dataById.CNIAKPFKFJF;
		}
		MJJODONJACA dataById2 = LKPKEOCIFAI.GJOIKHGDLOC.GetDataById(CFEGNDKFNFP, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return lGCMJAFPENO;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			FLBDFPNCIFI dataById3 = LKPKEOCIFAI.NGIJFJJIBCI.GetDataById(item, ignoreEmpty: true);
			if (dataById3 != null && LCOMBKEKGLE.NFJNLKMNHOM(dataById3.PAPJDGEPNMB, out var CNIAKPFKFJF))
			{
				lGCMJAFPENO.PGKHFAIIAJA.Add(new PHOLGLFPJLJ
				{
					NEHAAJCANMG = dataById3.DJGPNFNMKKD,
					PLICOCCGIGE = dataById3.IHCHOJFOAAJ,
					GICFPAGICGE = dataById3.AKLDKDNDKIP,
					HLGPKKIFLBD = dataById3.OFCGONAHHGK,
					MMDABBJGEAC = CNIAKPFKFJF,
					IEHIOEDNFAH = dataById3.HDLBLNMJEIF,
					BJJDGJBHGNC = dataById3.JBCIIOFOBAC,
					APAOOIPBMEJ = dataById3.DCANLPFNPMH,
					OCEIGDEEDEI = dataById3.IJHFJNJANJL,
					OPDLOFANENP = dataById3.HMDIKCIHKDD,
					EHEDLMNGBFM = lGCMJAFPENO.HBBIOEEFDPG,
					NENHDKGDBID = lGCMJAFPENO.NENHDKGDBID,
					MJBBHAODICB = dataById3.AONOBFFFPFK
				});
			}
		}
		LCOMBKEKGLE.MEJLEPDGOOD(lGCMJAFPENO.PGKHFAIIAJA);
		return lGCMJAFPENO;
	}

	public bool OOMGDALMDOJ()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.TradeDepart, AECCNIIGOJK.UnlockShop);
	}

	private void CLCCMCBNDHJ(GKPCHNNGFGP BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.NLFJFHKMJDB == 1)
		{
			NJJGIHHDAFL = BPNAMLNEDMJ.AHAJGMLIJFK;
			KPOGAKMKAEJ();
		}
	}

	public uint FKIHFILOCGI(uint PAPNJOHELJJ)
	{
		return FMCLGMHBNGJ(GDFEHAAFFIP.JLADLNFPNMA.GunQuest, PAPNJOHELJJ);
	}

	public GameObject FMAMLBCNBHD(Transform NMMILDIJDLE)
	{
		if (NMMILDIJDLE == null)
		{
			return null;
		}
		NBKJEELCDOO nBKJEELCDOO = NEEMGEAACGF;
		if (nBKJEELCDOO == null || string.IsNullOrEmpty(nBKJEELCDOO.BJPHPFFLPPA))
		{
			return null;
		}
		return Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(nBKJEELCDOO.BJPHPFFLPPA + "/ESComSeasonTitleItem.prefab", NMMILDIJDLE);
	}

	public static FEEHJGJCFAJ MKBILNNBFLD(uint NLNIODAMACF, int PNHEMMHBIFO)
	{
		HJHIBHOGABO dataById = LKPKEOCIFAI.GLDJANJHGJC.GetDataById(NLNIODAMACF);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			FEEHJGJCFAJ dataById2 = LKPKEOCIFAI.NLCKGKLFOJJ.GetDataById(num);
			if (dataById2 != null && dataById2.OBPDJBNFOKI.Count >= 2)
			{
				int num2 = dataById2.OBPDJBNFOKI[0];
				int num3 = dataById2.OBPDJBNFOKI[1];
				if (PNHEMMHBIFO >= num2 && PNHEMMHBIFO <= num3)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	private List<int> DJLBDLLACDG(int INBEPFFJIJG)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < BHKAGMELBKC.Count; i++)
		{
			if (list.Count >= INBEPFFJIJG)
			{
				break;
			}
			if (BHKAGMELBKC[i].BBIPLPPPFFN == null || BHKAGMELBKC[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || BHKAGMELBKC[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public void AHMDKBMNLNB()
	{
		DAJDBDKINPM dAJDBDKINPM = new DAJDBDKINPM();
		dAJDBDKINPM.NLCEOGLCJCH = BCGFFKHOBFD.GetTalentInfoTypeAll;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dAJDBDKINPM);
	}

	public static string NDPFIJAONAH(OBPBFIJDEHI EFKLPICPEEE, int IMBDBDFDNLH)
	{
		ALJEEHMLBKB dataById = LKPKEOCIFAI.OGGODCNPFGP.GetDataById((uint)EFKLPICPEEE, ignoreEmpty: true);
		if (dataById == null)
		{
			return IMBDBDFDNLH.ToString();
		}
		if (dataById.PODMOKGJGJN == 3)
		{
			return IMBDBDFDNLH / 10 + "%";
		}
		return IMBDBDFDNLH.ToString();
	}

	private void FPBIMOALOCI(NMAGABFAJCI BPNAMLNEDMJ)
	{
	}

	private void CLEEEIJCHNM(CPCCJBKKJIB BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.HHCCPINIOMA == null || BPNAMLNEDMJ.HHCCPINIOMA.MEGFONCMLPG == 0L)
		{
			return;
		}
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(BPNAMLNEDMJ.OMPKIALFHKL);
		if (gDHAKPPDOJN?.ACIDBBLGGGK == null)
		{
			return;
		}
		for (int i = 0; i < gDHAKPPDOJN.ACIDBBLGGGK.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.ACIDBBLGGGK[i];
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == BPNAMLNEDMJ.HHCCPINIOMA.MEGFONCMLPG)
			{
				gDHAKPPDOJN.ACIDBBLGGGK[i] = BPNAMLNEDMJ.HHCCPINIOMA;
				BOFKIEFCKOD();
				break;
			}
		}
	}

	public PNJFNFMIEAA HKHOPHKBBJC(uint IKFDAONOKLM)
	{
		FDAIFEJKFKN dataById = LKPKEOCIFAI.ICBIMCMNNAP.GetDataById(IKFDAONOKLM);
		if (dataById == null)
		{
			return PNJFNFMIEAA.NotComplete;
		}
		HFMAAHBEEMP hFMAAHBEEMP = JJJJKGMMKLN(dataById.AKLDKDNDKIP);
		if (hFMAAHBEEMP.HFHMDPPDHMH.Contains(dataById.IFBNBJDBGCH))
		{
			return PNJFNFMIEAA.Received;
		}
		if (hFMAAHBEEMP.LPCLHAAFECG >= dataById.IFBNBJDBGCH)
		{
			return PNJFNFMIEAA.CanReceive;
		}
		return PNJFNFMIEAA.NotComplete;
	}

	private unsafe void MLIOFGEFBLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.AAKHFCJBCFP(KOPMICJCOBG.Darkov))
		{
			return;
		}
		if (DMAIBPDOCDD.MHCICDPBNPD != null && DMAIBPDOCDD.MHCICDPBNPD.MLKLIBDEEHN)
		{
			MessageBox.ShowTopMessageBox(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(780054), null, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, null, -100, showCancelButton: false);
		}
		else if (Singleton<FFCPJMPJBKK>.Instance.ENKLPCMNOBP)
		{
			MessageBox.ShowTopMessageBox(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(780054), null, (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, -100, showCancelButton: false);
		}
	}

	public int BABDDJBLGDI(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP = 0u, uint EICKOKPLAJM = 0u)
	{
		DJFBOPHHNGG dataById = LKPKEOCIFAI.BHCFFGJEHOI.GetDataById((int)LKPKEOCIFAI.PBKDJDIEMAG.ADJNKFMJJDD);
		PLEGIPINOAN dataById2 = LKPKEOCIFAI.KNCIDPGPNNP.GetDataById((int)LKPKEOCIFAI.PBKDJDIEMAG.GBDFMBLNLGA);
		int num = 0;
		if (dataById.MNHPMADHOGL.ContainsKey((int)EFKLPICPEEE))
		{
			num += dataById.MNHPMADHOGL[(int)EFKLPICPEEE];
		}
		if (dataById2.MNHPMADHOGL.ContainsKey((int)EFKLPICPEEE))
		{
			num += dataById2.MNHPMADHOGL[(int)EFKLPICPEEE];
		}
		num += FCIBECHBKDC(EFKLPICPEEE);
		HEOKCNMKBJH dataById3 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById((uint)EFKLPICPEEE, ignoreEmpty: true);
		if (GLMHFKJLMDP != 0 && (dataById3 == null || !dataById3.ICMBLMOGINJ))
		{
			num += KCINAPMMKFK(EFKLPICPEEE, GLMHFKJLMDP);
			num += LPJPKHAHJGG(EFKLPICPEEE, GLMHFKJLMDP);
			num += AIJJMFELFJM(EFKLPICPEEE, GLMHFKJLMDP, EICKOKPLAJM);
			num += FNMOHIGFMKN(EFKLPICPEEE, GLMHFKJLMDP);
			num += OJLJBNJHAOD(EFKLPICPEEE, GLMHFKJLMDP);
		}
		else
		{
			foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.NNLNCDFHMCM)
			{
				if (item != 0)
				{
					num += KCINAPMMKFK(EFKLPICPEEE, item);
					num += LPJPKHAHJGG(EFKLPICPEEE, item);
					num += AIJJMFELFJM(EFKLPICPEEE, item, (item == GLMHFKJLMDP) ? EICKOKPLAJM : 0u);
					num += FNMOHIGFMKN(EFKLPICPEEE, item);
					num += OJLJBNJHAOD(EFKLPICPEEE, item);
				}
			}
		}
		num += FEAOCDEHOKE((int)EFKLPICPEEE, ENBIDFHBFPL.Attr);
		if (KPNIDJECOML.BodyArmorLevel == EFKLPICPEEE)
		{
			num = (int)(num / LKPKEOCIFAI.PBKDJDIEMAG.NPDJGHMDJEF);
		}
		CKMLPPFAKAC();
		if (DOLBMBKMMDM.TryGetValue((uint)EFKLPICPEEE, out var value))
		{
			foreach (uint item2 in value)
			{
				HEOKCNMKBJH dataById4 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(item2, ignoreEmpty: true);
				if (dataById4 != null && dataById4.PODMOKGJGJN == 3)
				{
					int num2 = BABDDJBLGDI((KPNIDJECOML)item2, GLMHFKJLMDP, EICKOKPLAJM);
					num += (int)((float)(num * num2) / 1000f);
				}
			}
		}
		return num;
	}

	public static bool CIECHCFBJJM(uint EICKOKPLAJM, int MFKPKHGPOCK)
	{
		if (EICKOKPLAJM == 0 || MFKPKHGPOCK < 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			return false;
		}
		if (!LMPKJCMNIEN(EICKOKPLAJM, MFKPKHGPOCK, out var _))
		{
			return false;
		}
		if (BOCFAOLPCHD(Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM), MFKPKHGPOCK) != 0)
		{
			return false;
		}
		uint num = ACMMJKJJDCO(EICKOKPLAJM, MFKPKHGPOCK)?.JFDCJHCLCCB ?? 0;
		if (num == 0)
		{
			return false;
		}
		return DJOAEJNDEEK(num);
	}

	public int KKBLCNCAMHF()
	{
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC[1];
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
		if (dataById == null)
		{
			return 0;
		}
		MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.ABPPMKJLBDD);
		return OMPHPKNLEAE(nJEDNGHNLKB, 3013, dataById2.IBCKNHDOMOB[3013]);
	}

	private void MJHLLKGDKNK(MODMGCAIJNL IHIJNGMLPPK)
	{
		if (!JKAJJJEJAKC.JCOOMJPBNFA.Contains(IHIJNGMLPPK.HLGOBEKGCCA))
		{
			JKAJJJEJAKC.JCOOMJPBNFA.Add(IHIJNGMLPPK.HLGOBEKGCCA);
		}
	}

	public List<LIPHEECJHFF> IJDACKEDNOL(HJIDLMLOJGF PAPJDGEPNMB, uint MBJOODGIDIG)
	{
		RepeatedField<JIBNNNKHFIB> repeatedField = new RepeatedField<JIBNNNKHFIB>();
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Bag:
			repeatedField = DBHFPEFLLHG;
			break;
		case HJIDLMLOJGF.Repo:
			repeatedField = HPEGFJANGJD;
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			repeatedField = BHKAGMELBKC;
			break;
		}
		List<LIPHEECJHFF> list = new List<LIPHEECJHFF>();
		if (MBJOODGIDIG == 0)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i] != null && repeatedField[i].BBIPLPPPFFN != null && repeatedField[i].BBIPLPPPFFN.BBNIHFNPDFO() != null && repeatedField[i].BBIPLPPPFFN.BBNIHFNPDFO().JJCIMPDFNFE && !JCMPNMEFOMK(repeatedField[i].BBIPLPPPFFN))
				{
					list.Add(new LIPHEECJHFF
					{
						LIIAEDJDEMG = repeatedField[i],
						DJAICNKPIGO = i,
						PAPJDGEPNMB = PAPJDGEPNMB
					});
				}
			}
			return list;
		}
		GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(MBJOODGIDIG);
		if (dataById == null)
		{
			return list;
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			JIBNNNKHFIB jIBNNNKHFIB = repeatedField[j];
			if (jIBNNNKHFIB != null && jIBNNNKHFIB.BBIPLPPPFFN != null && jIBNNNKHFIB.BBIPLPPPFFN.DGCLFFFHGPI() != null && repeatedField[j].BBIPLPPPFFN.BBNIHFNPDFO() != null && repeatedField[j].BBIPLPPPFFN.BBNIHFNPDFO().JJCIMPDFNFE && !JCMPNMEFOMK(jIBNNNKHFIB.BBIPLPPPFFN) && dataById.GAIODEHAMFI.Contains((uint)jIBNNNKHFIB.BBIPLPPPFFN.DGCLFFFHGPI().NLCEOGLCJCH))
			{
				list.Add(new LIPHEECJHFF
				{
					LIIAEDJDEMG = jIBNNNKHFIB,
					DJAICNKPIGO = j,
					PAPJDGEPNMB = PAPJDGEPNMB
				});
			}
		}
		return list;
	}

	public float IJIJINFCJOK()
	{
		return (float)BABDDJBLGDI(KPNIDJECOML.LoadWeight) / 1000f;
	}

	public static Sprite MMGPHDFJIFE(uint LMPKNNDBFFF)
	{
		string text = "Icon_ESTime_Day";
		NBFHGAPMCPO nBFHGAPMCPO = PIDGDOOLADI(LMPKNNDBFFF);
		if (nBFHGAPMCPO == null)
		{
			text = "Icon_ESTime_Day";
		}
		else if (nBFHGAPMCPO.IHCHOJFOAAJ == 1)
		{
			text = "Icon_ESTime_Day";
		}
		else if (nBFHGAPMCPO.IHCHOJFOAAJ == 2)
		{
			text = "Icon_ESTime_Sunrise";
		}
		else if (nBFHGAPMCPO.IHCHOJFOAAJ == 3)
		{
			text = "Icon_ESTime_Night";
		}
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/Main/" + text + ".png");
	}

	[CompilerGenerated]
	private void BMNDKLIGMNK()
	{
		IJKBLNDKJIO?.Invoke(obj: true);
	}

	public int NNDOEBGABDM(OBPBFIJDEHI EFKLPICPEEE)
	{
		switch (EFKLPICPEEE)
		{
		case OBPBFIJDEHI.BackpackCapacity:
			return DBHFPEFLLHG.Count;
		case OBPBFIJDEHI.StorageCapacity:
			return HPEGFJANGJD.Count;
		case OBPBFIJDEHI.SafeBagCapacity:
			return BIJLBGOACGE.Count;
		default:
		{
			ALJEEHMLBKB dataById = LKPKEOCIFAI.OGGODCNPFGP.GetDataById((uint)EFKLPICPEEE, ignoreEmpty: true);
			if (dataById == null)
			{
				return 0;
			}
			return dataById.EMOKBDNACKN + FEAOCDEHOKE((int)EFKLPICPEEE, ENBIDFHBFPL.SystemAttr) + BIAMBHJEOAG(EFKLPICPEEE) + ONBGOHJAEEO(EFKLPICPEEE) + LJDPCLHBEIC((int)EFKLPICPEEE);
		}
		}
	}

	private void AOBIHKHPHJA(AIGIEGOJEOJ IHIJNGMLPPK, NJEDNGHNLKB OIAPNLFMIFI, IIMIJKPMDCF EGEFDIGHKJM, uint IINNBMKKPKE, IIMIJKPMDCF NFJKOGCIEFC, uint FPMDDOFEMNJ, NJEDNGHNLKB KEBDILCCKKF, int ALCMOPKPHGB, int FOAHCCMACGD, uint GLMHFKJLMDP, ulong KDPAHBCGJBA)
	{
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
		{
			NLCEOGLCJCH = EGEFDIGHKJM,
			BJHIGAPDGBP = GLMHFKJLMDP,
			DMPHBCMIKDG = IINNBMKKPKE,
			BBIPLPPPFFN = ((FOAHCCMACGD > 0) ? new NJEDNGHNLKB(OIAPNLFMIFI)
			{
				PLOJGEPEHHL = FOAHCCMACGD
			} : null)
		};
		NJEDNGHNLKB iMBDBDFDNLH = ((KEBDILCCKKF != null && KEBDILCCKKF.LPPNHNIELOA == OIAPNLFMIFI.LPPNHNIELOA && KEBDILCCKKF.PLOJGEPEHHL > 0) ? new NJEDNGHNLKB(KEBDILCCKKF)
		{
			PLOJGEPEHHL = ALCMOPKPHGB
		} : new NJEDNGHNLKB(OIAPNLFMIFI)
		{
			PLOJGEPEHHL = ALCMOPKPHGB,
			MEGFONCMLPG = ((FOAHCCMACGD == 0 && ALCMOPKPHGB == OIAPNLFMIFI.PLOJGEPEHHL) ? OIAPNLFMIFI.MEGFONCMLPG : 0)
		});
		JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH2 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
		{
			NLCEOGLCJCH = NFJKOGCIEFC,
			BJHIGAPDGBP = GLMHFKJLMDP,
			DMPHBCMIKDG = FPMDDOFEMNJ,
			BBIPLPPPFFN = iMBDBDFDNLH
		};
		if (EGEFDIGHKJM == IIMIJKPMDCF.ExclusiveWeaponBag)
		{
			nHLDMJHKJBA.ALPBFMIOKNP = KDPAHBCGJBA;
		}
		IHIJNGMLPPK.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
		{
			JIGEFNHJBBE = nHLDMJHKJBA,
			KHCFIGIJBHG = iMBDBDFDNLH2
		});
	}

	public BGLFKCHOBNP OGNFAAJGDMD(uint PAPNJOHELJJ)
	{
		if (BPCMPKHGLOK.Count == 0)
		{
			JFOMENLJJMG();
		}
		foreach (BGLFKCHOBNP item in BPCMPKHGLOK)
		{
			if (item.PAPNJOHELJJ == PAPNJOHELJJ)
			{
				return item;
			}
		}
		return null;
	}

	private List<int> PAENOOKFNKG(int INBEPFFJIJG)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < CMDEEDLMOKE.Count; i++)
		{
			if (list.Count >= INBEPFFJIJG)
			{
				break;
			}
			if (CMDEEDLMOKE[i].BBIPLPPPFFN == null || CMDEEDLMOKE[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || CMDEEDLMOKE[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public MKGFCAGOKMA KPBMLNLBHOJ(uint NDJODELPCEN)
	{
		AEJLJDHDADO dataById = LKPKEOCIFAI.EIBGHMCFHNP.GetDataById(NDJODELPCEN, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		return new MKGFCAGOKMA
		{
			IMEGLDFKOOA = dataById.BNFMHENLBAC,
			GIJACPNFDLI = dataById.AOILIMPLLND,
			EAHIBFKIJCH = (dataById.GHBEIHIBKEA?.EFBNCCHMFCE ?? string.Empty),
			OOPCDMFNNIE = dataById.MDNEEDICPKH
		};
	}

	private static uint CEFCNKCHDGL(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.PAPJDGEPNMB ?? 0;
	}

	public int ONBGOHJAEEO(OBPBFIJDEHI EFKLPICPEEE)
	{
		int num = 0;
		foreach (NJEDNGHNLKB item in CDLJNFDMLKC)
		{
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(item.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			MapField<int, int> mapField = dataById.ICJKJHLFIFG;
			if (mapField.ContainsKey((int)EFKLPICPEEE))
			{
				num += mapField[(int)EFKLPICPEEE];
			}
			if (item.NMKNFHAPBBA == null || item.NMKNFHAPBBA.PNJDHEGNJDL.Count <= 0 || item.NMKNFHAPBBA.PNJDHEGNJDL[0] == 0)
			{
				continue;
			}
			uint num2 = item.NMKNFHAPBBA.PNJDHEGNJDL[0];
			PIFPDLFAIHL dataById2 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(num2);
			if (dataById2 != null)
			{
				MapField<int, int> mapField2 = dataById2.FIOLKIMJMCH;
				if (mapField2.ContainsKey((int)EFKLPICPEEE))
				{
					num += mapField2[(int)EFKLPICPEEE];
				}
			}
		}
		return num;
	}

	public static bool IHMOBOBAHDN(uint EICKOKPLAJM)
	{
		if (!JFGIPNGHGNL(EICKOKPLAJM))
		{
			return false;
		}
		PGCDLFJOLEL.JLMFMPLFJFL("ESHandbookGunClicked_{0}", 1, EICKOKPLAJM);
		return true;
	}

	public float OENEAACKELA()
	{
		float num = 0f;
		foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH())
		{
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(item);
			if (gDHAKPPDOJN == null)
			{
				continue;
			}
			foreach (NJEDNGHNLKB item2 in gDHAKPPDOJN.PPBLDKLONID)
			{
				if (item2.LPPNHNIELOA != 0)
				{
					num += IFDPJFFBKMO(item2.LPPNHNIELOA, $"gun {gDHAKPPDOJN.OMPKIALFHKL} weapon mod");
				}
			}
			NJEDNGHNLKB nJEDNGHNLKB = EBHGMHPHHAE(gDHAKPPDOJN.OMPKIALFHKL, out var _);
			if (nJEDNGHNLKB == null)
			{
				LoggerHelper.Error($"[ESWeight] gun {gDHAKPPDOJN.OMPKIALFHKL} current weapon not found, CurrentWeaponId={gDHAKPPDOJN.HHKIACNNHCK}, weapon count={gDHAKPPDOJN.ACIDBBLGGGK.Count}");
			}
			else
			{
				num += IFDPJFFBKMO(nJEDNGHNLKB.LPPNHNIELOA, $"gun {gDHAKPPDOJN.OMPKIALFHKL} current weapon");
			}
			NJEDNGHNLKB nJEDNGHNLKB2 = gDHAKPPDOJN.OKPIFHHGFAN;
			if (nJEDNGHNLKB2 != null && nJEDNGHNLKB2.PLOJGEPEHHL > 0)
			{
				num += (float)nJEDNGHNLKB2.PLOJGEPEHHL * IFDPJFFBKMO(nJEDNGHNLKB2.LPPNHNIELOA, $"gun {gDHAKPPDOJN.OMPKIALFHKL} bullet");
			}
			int num2 = GMLIHOJGGNB(nJEDNGHNLKB);
			for (int i = 0; i < num2; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB3 = FLMOFCJKOJJ(nJEDNGHNLKB, i);
				if (nJEDNGHNLKB3 != null && nJEDNGHNLKB3.LPPNHNIELOA != 0)
				{
					num += IFDPJFFBKMO(nJEDNGHNLKB3.LPPNHNIELOA, $"gun {gDHAKPPDOJN.OMPKIALFHKL} weapon attachment {i}");
				}
			}
		}
		foreach (JIBNNNKHFIB item3 in DBHFPEFLLHG)
		{
			if (item3.BBIPLPPPFFN != null && item3.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				num = (uint)(IFDPJFFBKMO(item3.BBIPLPPPFFN, "bag slot") * (float)item3.BBIPLPPPFFN.PLOJGEPEHHL + num);
			}
		}
		foreach (JIBNNNKHFIB item4 in BIJLBGOACGE)
		{
			if (item4.BBIPLPPPFFN != null && item4.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				num = (uint)(IFDPJFFBKMO(item4.BBIPLPPPFFN, "safe slot") * (float)item4.BBIPLPPPFFN.PLOJGEPEHHL + num);
			}
		}
		foreach (NJEDNGHNLKB item5 in CDLJNFDMLKC)
		{
			if (item5.LPPNHNIELOA != 0)
			{
				num += IFDPJFFBKMO(item5, "equip");
			}
		}
		return num / 1000f;
	}

	public static void CHBGNCFKLDH(int LMOJOLOLOCJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(FCOLMEAKLFI, LMOJOLOLOCJ);
	}

	private void CGPGFKACLEO(MapField<uint, GMPCEBHIIIA> LJLOEDHEDKP)
	{
		IIBDCHBOFIP = new Dictionary<uint, GMPCEBHIIIA>(LJLOEDHEDKP);
	}

	public void MOHLALPOHCA(uint GLMHFKJLMDP, uint CLEJHENANDK, uint CMIJCFHPPEM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (GLMHFKJLMDP != 0 && CLEJHENANDK != 0 && CMIJCFHPPEM != 0)
		{
			PKHJBKFHCKP dKMPBDOFJNA = new PKHJBKFHCKP
			{
				OMPKIALFHKL = GLMHFKJLMDP,
				HBOMEDFIFIM = CLEJHENANDK,
				BOEJKPDMCBH = CMIJCFHPPEM
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	private void PGCLKAMBJCD(BBPMNNEOFFF BPNAMLNEDMJ)
	{
		foreach (uint item in BPNAMLNEDMJ.DMPHBCMIKDG)
		{
			DBHFPEFLLHG[(int)item].AEKKIFDNCHB = BPNAMLNEDMJ.AEKKIFDNCHB;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43003u, null);
	}

	public static int FMFEJKHHCAE(uint EICKOKPLAJM, KPNIDJECOML OLLFOONEOBL)
	{
		uint dNMCDPDMKCM = 0u;
		NJEDNGHNLKB nJEDNGHNLKB = ((Singleton<MHJIIPMGNOD>.Instance != null) ? Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM) : null);
		if (nJEDNGHNLKB?.PEHCALJNMGF != null)
		{
			dNMCDPDMKCM = nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE;
		}
		return FMFEJKHHCAE(EICKOKPLAJM, OLLFOONEOBL, dNMCDPDMKCM);
	}

	public static bool INFLEAOIFIE(uint JJDBINEHHEK)
	{
		CNOGLFDCHIJ dataById = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(JJDBINEHHEK, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.AONOBFFFPFK > 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById.AONOBFFFPFK)
		{
			return false;
		}
		if (DNGPEKOHODC.BPFMKFIILKJ((int)(Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP?.LDGIGHCJCIM ?? 0)).level < MLKCGDPEICP(JJDBINEHHEK))
		{
			return false;
		}
		foreach (FDHODBAEACD item in PDJCJKCBEOC.EDFCNHEAMJA(dataById.KEMDNDCFJPE))
		{
			if (!item.CHBHOPHEGHL)
			{
				return false;
			}
		}
		return true;
	}

	public int BIAMBHJEOAG(OBPBFIJDEHI EFKLPICPEEE)
	{
		int num = 0;
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 14 && dataById4.BLBAOLKJKLI == (uint)EFKLPICPEEE)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	public static int JCMKJCILGKJ()
	{
		int num = 0;
		LKPKEOCIFAI.MNPEKGHPONG.ForcePreLoadAll();
		List<KMFHNLHHFJK> list = LKPKEOCIFAI.MNPEKGHPONG.GetList();
		if (list == null)
		{
			return 0;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (BMEDDPJLDFH(list.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	private void FNCMHNEGKCE(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA LIIAEDJDEMG)
	{
		FJBEKAHAHJH CS_0024_003C_003E8__locals66 = new FJBEKAHAHJH();
		CS_0024_003C_003E8__locals66.slot = LIIAEDJDEMG;
		if (CS_0024_003C_003E8__locals66.slot == null)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN == null)
		{
			CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN = new NJEDNGHNLKB();
		}
		Action<RepeatedField<JIBNNNKHFIB>> action = (RepeatedField<JIBNNNKHFIB> targetSlots) =>
		{
			if (targetSlots == null)
			{
				LoggerHelper.Error($"收到物品交换协议，背包类型 {CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH} 的格子索引 {CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG} 超出本地数据结构范围");
			}
			else
			{
				if (CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG >= targetSlots.Count)
				{
					for (int i = targetSlots.Count; i <= CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG; i++)
					{
						targetSlots.Add(new JIBNNNKHFIB());
					}
				}
				JIBNNNKHFIB jIBNNNKHFIB = targetSlots[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG];
				if (CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN.PLOJGEPEHHL == 0)
				{
					targetSlots[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = new JIBNNNKHFIB();
				}
				else
				{
					targetSlots[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = new JIBNNNKHFIB
					{
						BBIPLPPPFFN = CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN
					};
				}
				targetSlots[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG].AEKKIFDNCHB = jIBNNNKHFIB?.AEKKIFDNCHB ?? false;
			}
		};
		switch (CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH)
		{
		case IIMIJKPMDCF.PlayerStorage:
			action(HPEGFJANGJD);
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.Repo,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			break;
		case IIMIJKPMDCF.PlayerBag:
			action(DBHFPEFLLHG);
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.Bag,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			break;
		case IIMIJKPMDCF.PlayerLockBag:
			action(BIJLBGOACGE);
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.Safe,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			break;
		case IIMIJKPMDCF.SeasonRepository:
			action(CMDEEDLMOKE);
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.Season,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			break;
		case IIMIJKPMDCF.PlayerAttachmentStorage:
			action(BHKAGMELBKC);
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.AttachmentRepo,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			break;
		case IIMIJKPMDCF.EquipBag:
			if (CDLJNFDMLKC == null || CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG >= CDLJNFDMLKC.Count)
			{
				LoggerHelper.Error($"收到物品交换协议，背包类型 {CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH} 的格子索引 {CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG} 超出本地数据结构范围");
				return;
			}
			BMPCFFFHKGM.EGPAGFFCFKB(CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN, CDLJNFDMLKC[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG], 0u, HJIDLMLOJGF.Equip);
			if (CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN == null || CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				CDLJNFDMLKC[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = new NJEDNGHNLKB();
			}
			else
			{
				CDLJNFDMLKC[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN;
			}
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.Equip,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			break;
		case IIMIJKPMDCF.ModBag:
		{
			uint gLMHFKJLMDP3 = CS_0024_003C_003E8__locals66.slot.BJHIGAPDGBP;
			GDHAKPPDOJN gDHAKPPDOJN2 = EGMHLHNBHIH(gLMHFKJLMDP3);
			if (gDHAKPPDOJN2 != null)
			{
				if (gDHAKPPDOJN2.PPBLDKLONID == null || CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG >= gDHAKPPDOJN2.PPBLDKLONID.Count)
				{
					LoggerHelper.Error($"收到物品交换协议，背包类型 {CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH} 的格子索引 {CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG} 超出本地数据结构范围");
					return;
				}
				BMPCFFFHKGM.EGPAGFFCFKB(CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN, gDHAKPPDOJN2.PPBLDKLONID[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG], CS_0024_003C_003E8__locals66.slot.BJHIGAPDGBP, HJIDLMLOJGF.WeaponMod);
				if (CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN == null || CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN.PLOJGEPEHHL == 0)
				{
					gDHAKPPDOJN2.PPBLDKLONID[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = new NJEDNGHNLKB();
				}
				else
				{
					gDHAKPPDOJN2.PPBLDKLONID[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN;
				}
			}
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.WeaponMod,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG,
				GLMHFKJLMDP = gLMHFKJLMDP3
			});
			break;
		}
		case IIMIJKPMDCF.BulletBag:
		{
			uint gLMHFKJLMDP2 = CS_0024_003C_003E8__locals66.slot.BJHIGAPDGBP;
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(gLMHFKJLMDP2);
			if (gDHAKPPDOJN != null)
			{
				gDHAKPPDOJN.OKPIFHHGFAN = CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN;
				if (!CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN.ACICCCDGLIF())
				{
					gDHAKPPDOJN.PHLPGAHHLCH = CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN.LPPNHNIELOA;
				}
			}
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.WeaponBullet,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG,
				GLMHFKJLMDP = gLMHFKJLMDP2
			});
			break;
		}
		case IIMIJKPMDCF.WeaponBag:
		{
			uint gLMHFKJLMDP4 = CS_0024_003C_003E8__locals66.slot.BJHIGAPDGBP;
			GDHAKPPDOJN gDHAKPPDOJN3 = EGMHLHNBHIH(gLMHFKJLMDP4);
			if (gDHAKPPDOJN3 != null && gDHAKPPDOJN3.ACIDBBLGGGK != null && CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG < gDHAKPPDOJN3.ACIDBBLGGGK.Count)
			{
				gDHAKPPDOJN3.ACIDBBLGGGK[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN;
			}
			break;
		}
		case IIMIJKPMDCF.PlayerHotbar:
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.Fast,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG
			});
			FPGCLNKFNBB[(int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG] = ((CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN != null) ? CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN.LPPNHNIELOA : 0u);
			break;
		case IIMIJKPMDCF.ExclusiveWeaponBag:
		{
			uint gLMHFKJLMDP = CS_0024_003C_003E8__locals66.slot.BJHIGAPDGBP;
			NJEDNGHNLKB nJEDNGHNLKB = EMBGEEPIBNJ(CS_0024_003C_003E8__locals66.slot.ALPBFMIOKNP);
			if (nJEDNGHNLKB != null)
			{
				NJEDNGHNLKB nELMLHEJKBA = nJEDNGHNLKB.Clone();
				BKIOHJHGPHJ(nJEDNGHNLKB, (int)CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG, CS_0024_003C_003E8__locals66.slot.BBIPLPPPFFN);
				BMPCFFFHKGM.EGPAGFFCFKB(nJEDNGHNLKB, nELMLHEJKBA, gLMHFKJLMDP, HJIDLMLOJGF.ExclusiveWeapon);
			}
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.ExclusiveWeapon,
				MFKPKHGPOCK = CS_0024_003C_003E8__locals66.slot.DMPHBCMIKDG,
				GLMHFKJLMDP = gLMHFKJLMDP
			});
			break;
		}
		default:
			LoggerHelper.Error($"收到物品交换协议，未找到背包类型 {CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH} 对应的本地数据结构");
			return;
		}
		if (CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH == IIMIJKPMDCF.ModBag || CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH == IIMIJKPMDCF.ExclusiveWeaponBag || CS_0024_003C_003E8__locals66.slot.NLCEOGLCJCH == IIMIJKPMDCF.WeaponBag)
		{
			BOFKIEFCKOD();
		}
	}

	public bool CIGKLEIKNEM(HJIDLMLOJGF NIBPJNFAFLJ, uint PNNMKIICJPD, int CCFNJIAIHMB, HJIDLMLOJGF IHGGHEGNJIJ = HJIDLMLOJGF.None, uint IINNBMKKPKE = 0u, bool HBGEGBEDIFP = false, AIGIEGOJEOJ CPMIFMKMEFG = null)
	{
		if (CCFNJIAIHMB > 0)
		{
			return KMBELCPKFHL(NIBPJNFAFLJ, PNNMKIICJPD, CCFNJIAIHMB, IHGGHEGNJIJ, IINNBMKKPKE, HBGEGBEDIFP, CPMIFMKMEFG) == 0;
		}
		return false;
	}

	private static void ANDKGFIBEDP(ESEndgameSeasonLocalState DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM != null)
		{
			PGCDLFJOLEL.IAJOODHADFC("ESEndgameSeasonState_{0}", JsonMapper.ToJson(DCNCKLOKFJM), DCNCKLOKFJM.SeasonId);
		}
	}

	public void ALOJNCDACGF(uint PAPNJOHELJJ, FJMFBIAHIAA HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA == null)
		{
			return;
		}
		LGCMJAFPENO lGCMJAFPENO = JNFHFKHBFNE(ACOMAGONNML);
		MPHIDDEJKGE mPHIDDEJKGE = BIFEJCGDEGK(HBPIDIGCCAA.HGACCPNPPFC);
		foreach (PHOLGLFPJLJ item in lGCMJAFPENO.PGKHFAIIAJA)
		{
			if (item.GICFPAGICGE == PAPNJOHELJJ)
			{
				AJEFCEBBJOI.set_Item(item.PLICOCCGIGE, new MCLOGLIHKEN
				{
					PLICOCCGIGE = item.PLICOCCGIGE,
					OJFCKKAHFIA = (mPHIDDEJKGE?.DDNHJMHGBNL ?? 0),
					BFABGBLGGKE = HBPIDIGCCAA.HGACCPNPPFC
				});
			}
		}
	}

	public void IMKFDLJAKED(List<uint> JMPAMAHIFAE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JKEGENCFPEL jKEGENCFPEL = new JKEGENCFPEL();
		jKEGENCFPEL.FNBBNBMIJLN.AddRange(JMPAMAHIFAE);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jKEGENCFPEL, JJKNCOLEFOO);
	}

	public uint BOAALBAAGOJ(uint HPKGCLIPCCO)
	{
		if (HPKGCLIPCCO == 0)
		{
			return 0u;
		}
		NHIKFHDJFLP();
		if (!KPFHANBKGAI.TryGetValue(HPKGCLIPCCO, out var value))
		{
			return 0u;
		}
		return value;
	}

	public static uint NILCCHAOFPE(uint FBEDDILEGCN)
	{
		LKPKEOCIFAI.DPENCAIPCFP.ForcePreLoadAll();
		foreach (HNIMGGOKOGD item in LKPKEOCIFAI.DPENCAIPCFP.GetList())
		{
			if (item.BHMNLFMPAIH && item.CHOGLLNJEDP == FBEDDILEGCN)
			{
				return item.JFDCJHCLCCB;
			}
		}
		return 0u;
	}

	public uint BNODLDNNBII()
	{
		LPPDEBKHGMP();
		return KPNACCFADJH;
	}

	public bool POOFJNIPMIG(uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ != 0)
		{
			return AGDCLMPLBOO.Contains(PAPNJOHELJJ);
		}
		return false;
	}

	public static bool ICGJCKLCPBC(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			return false;
		}
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		uint num = ((nJEDNGHNLKB?.PEHCALJNMGF != null) ? nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE : 0) + 1;
		uint num2 = HEGFHAEKGFA(EICKOKPLAJM);
		if (num2 != 0 && num > num2)
		{
			return false;
		}
		return IPECLABDEOJ(EICKOKPLAJM, num) != null;
	}

	private void JHGKOAGFNFE(JIODKMJPAPH AGIAEBKPEIM)
	{
		MOMMBKHJCOP.MIJJPJNFIFC.Clear();
		MOMMBKHJCOP.MIJJPJNFIFC.AddRange(AGIAEBKPEIM.JIMCCNFDDHO);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESMainPanelRedRoot/ESMainPanel_Level");
	}

	public bool PDCKDNMAHOJ(LPFDAOHDINO GLOMABFJPLO)
	{
		if (GLOMABFJPLO == LPFDAOHDINO.None)
		{
			return false;
		}
		if (!NPPCCIIMBKJ(GLOMABFJPLO))
		{
			return false;
		}
		return !HFDKPBIHBOM(GLOMABFJPLO);
	}

	private void JAKBGLMADGO(DNNBFDANGFI BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.KFADGNCMBGM != null)
		{
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(BPNAMLNEDMJ.KFADGNCMBGM.OMPKIALFHKL);
			if (gDHAKPPDOJN != null)
			{
				gDHAKPPDOJN.CMNLKANEFNO = BPNAMLNEDMJ.KFADGNCMBGM.CMNLKANEFNO;
			}
		}
	}

	public bool OJFHACJPLFB()
	{
		return OEGHHANBNHD;
	}

	private void OHLPPJFBBJM(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		PLNKADFPLOE.Clear();
		PLNKADFPLOE = new Dictionary<uint, bool>(BPNAMLNEDMJ.PLNKADFPLOE);
	}

	public bool NDDICFEMDKO(uint EONGALBBLOO)
	{
		if (EBOPINCBBOF(EONGALBBLOO))
		{
			return false;
		}
		if (!NJJGIHHDAFL.ContainsKey(EONGALBBLOO) || NJJGIHHDAFL[EONGALBBLOO] == null)
		{
			return false;
		}
		if (NJJGIHHDAFL[EONGALBBLOO].PLOJGEPEHHL != 0)
		{
			return false;
		}
		return GNLAFLMOCNE(EONGALBBLOO) == 0;
	}

	public long HKDOGJLBAGM()
	{
		return DKPKAKAEJLO.OPEFBNNOOIO(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), 5, 0, DayOfWeek.Monday);
	}

	public void BEMJNNJGAPI(ulong FJLPDJOIEAI, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			GDHAKPPDOJN value = item.Value;
			if (value != null && value.OKPIFHHGFAN != null && value.OKPIFHHGFAN.MEGFONCMLPG == FJLPDJOIEAI)
			{
				GLMHFKJLMDP = value.OMPKIALFHKL;
				break;
			}
		}
	}

	public void GIACNKOJFBI(IFGMMEOPIIF IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK?.KFADGNCMBGM != null && IHIJNGMLPPK.DMNFLGOJGPC != null && !IHIJNGMLPPK.KFADGNCMBGM.EKKPNEIPDPF)
		{
			if (MBCOBLOPKFF == null)
			{
				MBCOBLOPKFF = new EJAIBCHNOLL();
			}
			uint key = IHIJNGMLPPK.KFADGNCMBGM.BLMGEAEGHLC;
			uint num = IHIJNGMLPPK.KFADGNCMBGM.DMPHBCMIKDG;
			if (!MBCOBLOPKFF.ILJDJBABADG.ContainsKey(key))
			{
				MBCOBLOPKFF.ILJDJBABADG.Add(key, new EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD());
			}
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = MBCOBLOPKFF.ILJDJBABADG[key];
			while (lENOPOHNOGD.CGEIPFNNNGC.Count <= num)
			{
				lENOPOHNOGD.CGEIPFNNNGC.Add(new EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG());
			}
			lENOPOHNOGD.CGEIPFNNNGC[(int)num] = IHIJNGMLPPK.DMNFLGOJGPC;
			LPBMJHFBMLO();
		}
	}

	public void JDDNKMJFFLL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!PAELEOGPPFH() && !JENHBCEPDHA())
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			return;
		}
		ENKLLBLBIHP dKMPBDOFJNA = new ENKLLBLBIHP
		{
			NLFJFHKMJDB = 1u
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public NJEDNGHNLKB LBHFJAEFBBA(HJIDLMLOJGF KMGKMBGJOCK, uint MFKPKHGPOCK, uint GLMHFKJLMDP, out bool LOILLEENKPO, ulong KDPAHBCGJBA = 0uL)
	{
		LOILLEENKPO = false;
		switch (KMGKMBGJOCK)
		{
		case HJIDLMLOJGF.Repo:
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= HPEGFJANGJD.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return HPEGFJANGJD[(int)MFKPKHGPOCK].BBIPLPPPFFN;
		case HJIDLMLOJGF.Season:
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= CMDEEDLMOKE.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return CMDEEDLMOKE[(int)MFKPKHGPOCK].BBIPLPPPFFN;
		case HJIDLMLOJGF.AttachmentRepo:
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= BHKAGMELBKC.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return BHKAGMELBKC[(int)MFKPKHGPOCK].BBIPLPPPFFN;
		case HJIDLMLOJGF.Bag:
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= DBHFPEFLLHG.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return DBHFPEFLLHG[(int)MFKPKHGPOCK].BBIPLPPPFFN;
		case HJIDLMLOJGF.Safe:
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= BIJLBGOACGE.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return BIJLBGOACGE[(int)MFKPKHGPOCK].BBIPLPPPFFN;
		case HJIDLMLOJGF.Fast:
			return new NJEDNGHNLKB
			{
				LPPNHNIELOA = FPGCLNKFNBB[(int)MFKPKHGPOCK]
			};
		case HJIDLMLOJGF.Equip:
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= CDLJNFDMLKC.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return CDLJNFDMLKC[(int)MFKPKHGPOCK];
		case HJIDLMLOJGF.WeaponMod:
		{
			GDHAKPPDOJN gDHAKPPDOJN2 = EGMHLHNBHIH(GLMHFKJLMDP);
			if (gDHAKPPDOJN2 == null || gDHAKPPDOJN2.PPBLDKLONID == null || MFKPKHGPOCK >= gDHAKPPDOJN2.PPBLDKLONID.Count)
			{
				return null;
			}
			LOILLEENKPO = true;
			return gDHAKPPDOJN2.PPBLDKLONID[(int)MFKPKHGPOCK];
		}
		case HJIDLMLOJGF.WeaponBullet:
		{
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(GLMHFKJLMDP);
			if (gDHAKPPDOJN == null)
			{
				return null;
			}
			LOILLEENKPO = true;
			return gDHAKPPDOJN.OKPIFHHGFAN;
		}
		case HJIDLMLOJGF.Weapon:
		{
			GDHAKPPDOJN gDHAKPPDOJN3 = EGMHLHNBHIH(GLMHFKJLMDP);
			if (gDHAKPPDOJN3 == null)
			{
				return null;
			}
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= gDHAKPPDOJN3.ACIDBBLGGGK.Count)
			{
				return null;
			}
			return gDHAKPPDOJN3.ACIDBBLGGGK[(int)MFKPKHGPOCK];
		}
		case HJIDLMLOJGF.ExclusiveWeapon:
		{
			NJEDNGHNLKB nJEDNGHNLKB = EMBGEEPIBNJ(KDPAHBCGJBA);
			if (nJEDNGHNLKB == null)
			{
				return null;
			}
			if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= GMLIHOJGGNB(nJEDNGHNLKB))
			{
				return null;
			}
			LOILLEENKPO = true;
			return FLMOFCJKOJJ(nJEDNGHNLKB, (int)MFKPKHGPOCK);
		}
		default:
			return null;
		}
	}

	public AIGIEGOJEOJ FKLKMAAIHDH(int NHMLJJNKIOG, int PLBFCKEJFMO, uint GLMHFKJLMDP)
	{
		AIGIEGOJEOJ aIGIEGOJEOJ = new AIGIEGOJEOJ();
		if (NHMLJJNKIOG == 0 && PLBFCKEJFMO == 0)
		{
			return aIGIEGOJEOJ;
		}
		NJEDNGHNLKB nJEDNGHNLKB = EGMHLHNBHIH(GLMHFKJLMDP)?.OKPIFHHGFAN;
		if (nJEDNGHNLKB == null || nJEDNGHNLKB.PLOJGEPEHHL <= 0)
		{
			return aIGIEGOJEOJ;
		}
		int num = BABDDJBLGDI(KPNIDJECOML.MagazineSize, GLMHFKJLMDP);
		int num2 = LPCEFOMFJNP(NHMLJJNKIOG, PLBFCKEJFMO, GLMHFKJLMDP);
		int num3 = nJEDNGHNLKB.PLOJGEPEHHL - (num - num2);
		if (num3 <= 0)
		{
			return aIGIEGOJEOJ;
		}
		if (NPAOEAOFLAK(nJEDNGHNLKB.LPPNHNIELOA, num3) < num3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002047));
			return null;
		}
		if (KKBIBNOMDFF(aIGIEGOJEOJ, nJEDNGHNLKB, 0u, HJIDLMLOJGF.WeaponBullet, HJIDLMLOJGF.Bag, out var _, GLMHFKJLMDP, num3) <= 0)
		{
			return null;
		}
		return aIGIEGOJEOJ;
	}

	public void OHFJCOIAHCL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DMBDMDMBDOJ dKMPBDOFJNA = new DMBDMDMBDOJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int ICKOGBCPFMG(uint PNNMKIICJPD)
	{
		int num = 0;
		foreach (JIBNNNKHFIB item in DBHFPEFLLHG)
		{
			if (item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA == PNNMKIICJPD)
			{
				num += item.BBIPLPPPFFN.PLOJGEPEHHL;
			}
		}
		return num;
	}

	private void GKBIEBJIOFG(FPDCOIFGKJM NEHNOEADFOB)
	{
		HPEGFJANGJD = NEHNOEADFOB.HJPKPEDKABM.HJPKPEDKABM.CGEIPFNNNGC;
		DBHFPEFLLHG = NEHNOEADFOB.HOHEIBLEKPC.HOHEIBLEKPC.CGEIPFNNNGC;
		BIJLBGOACGE = NEHNOEADFOB.HOHEIBLEKPC.MFAMKIKPLOC.CGEIPFNNNGC;
		FPGCLNKFNBB = NEHNOEADFOB.HOHEIBLEKPC.DDMKPDCCCLL.GMNOFFPKLPG;
		CDLJNFDMLKC = NEHNOEADFOB.HOHEIBLEKPC.OLDCFFCHHMK;
		CMDEEDLMOKE = NEHNOEADFOB.CPFACOEBHLF?.MOAOKKHEJPD?.CGEIPFNNNGC ?? new RepeatedField<JIBNNNKHFIB>();
		GNMGEEOKGHE = NEHNOEADFOB.CPFACOEBHLF?.ACCKFBHMHNN ?? new MapField<uint, uint>();
		BHKAGMELBKC = NEHNOEADFOB.HJPKPEDKABM?.OILNIHACCOB?.CGEIPFNNNGC ?? new RepeatedField<JIBNNNKHFIB>();
		IFNJPNDEELF = NEHNOEADFOB.HOHEIBLEKPC.LENNGJOLFLO;
		KMADLNNIJJK = NEHNOEADFOB.HOHEIBLEKPC.CPNDFIDKOMJ;
	}

	public NJEDNGHNLKB EMBGEEPIBNJ(ulong EBPECFDFKJL)
	{
		if (EBPECFDFKJL == 0L || MJBCLIGOCKL == null)
		{
			return null;
		}
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in MJBCLIGOCKL)
		{
			GDHAKPPDOJN value = item.Value;
			if (value?.ACIDBBLGGGK == null)
			{
				continue;
			}
			for (int i = 0; i < value.ACIDBBLGGGK.Count; i++)
			{
				NJEDNGHNLKB nJEDNGHNLKB = value.ACIDBBLGGGK[i];
				if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == EBPECFDFKJL)
				{
					return nJEDNGHNLKB;
				}
			}
		}
		return null;
	}

	public bool DBOIDFOHEGI(uint KOKKEMABOMA)
	{
		return JILJGEAKOOP.Contains(KOKKEMABOMA);
	}

	public KLOPPJPPCHB KDKHHCLDEGE()
	{
		return LKPKEOCIFAI.JOFPKCKMIEM.GetDataById(ACOMAGONNML);
	}

	public int LJDPCLHBEIC(int EFKLPICPEEE)
	{
		int num = 0;
		foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.NNLNCDFHMCM)
		{
			if (item != 0)
			{
				num += ODAMEDJPNPL(EFKLPICPEEE, item);
			}
		}
		return num;
	}

	public static void AOGMNDJBIKK(NJEDNGHNLKB KCDOBDOGAND, Dictionary<int, int> EFBPHGAFBCK, Dictionary<int, int> MPPPFMIOGIL)
	{
		if (KCDOBDOGAND?.NMKNFHAPBBA == null || KCDOBDOGAND.NMKNFHAPBBA.PNJDHEGNJDL.Count == 0)
		{
			return;
		}
		uint num = KCDOBDOGAND.NMKNFHAPBBA.PNJDHEGNJDL[0];
		if (num == 0)
		{
			return;
		}
		PIFPDLFAIHL dataById = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		if (EFBPHGAFBCK != null && dataById.NCOHJEOJKMJ != 0)
		{
			LNMKPLPEMGN dataById2 = LKPKEOCIFAI.BKLMFAHACEH.GetDataById(dataById.NCOHJEOJKMJ, ignoreEmpty: true);
			if (dataById2?.CLFEOJOAPDG != null)
			{
				foreach (KeyValuePair<int, int> item in dataById2.CLFEOJOAPDG)
				{
					EFBPHGAFBCK.TryGetValue(item.Key, out var value);
					EFBPHGAFBCK.set_Item(item.Key, value + item.Value);
				}
			}
		}
		if (MPPPFMIOGIL != null && dataById.AEAIPJMGEFN?.OMLJOLDNBOE != null)
		{
			ACPJDBGBKKN(MPPPFMIOGIL, dataById.AEAIPJMGEFN.OMLJOLDNBOE, dataById.AEAIPJMGEFN.DNKINNAGKKE);
		}
	}

	private void OFMFJKEBBAM(EBGMADJCEIF BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.JMHCNFGHNCJ == null || BPNAMLNEDMJ.JMHCNFGHNCJ.Count == 0)
		{
			return;
		}
		for (int i = 0; i < BPNAMLNEDMJ.JMHCNFGHNCJ.Count; i++)
		{
			EBGMADJCEIF.PCMIMKKCPGI.KJCDOEMJJID kJCDOEMJJID = BPNAMLNEDMJ.JMHCNFGHNCJ[i];
			if (kJCDOEMJJID != null)
			{
				OJEIHFMHNKL(kJCDOEMJJID.JNEKBOOAMMN, kJCDOEMJJID.HOHEIBLEKPC);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43003u, null);
	}

	public IIGDHHJMJBH PGEINCDMCKH(uint BDOHBHKHIGO, uint HAPFHKNFGLG)
	{
		BGJDENJANDO CS_0024_003C_003E8__locals2 = new BGJDENJANDO();
		CS_0024_003C_003E8__locals2.ratingId = HAPFHKNFGLG;
		return GHCCPALIIPM(BDOHBHKHIGO).Find((IIGDHHJMJBH reward) => reward.DDNHJMHGBNL == CS_0024_003C_003E8__locals2.ratingId);
	}

	private int JHHNMHDOANG(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		foreach (NJCKIIOFOJA item in OFMMEOABMPN())
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				num++;
			}
		}
		foreach (OOLIBLJFHCB item2 in HJEIFCACHHG())
		{
			if (item2.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				num++;
			}
		}
		return num;
	}

	public void AECJGEGPCJB(uint MAHPLAAOBNC, uint CDNEHIJFFOK, uint AIHEPMBNIJA, uint MFKPKHGPOCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AECJGEGPCJB(MAHPLAAOBNC, CDNEHIJFFOK, AIHEPMBNIJA, MFKPKHGPOCK, NGFAJNGIJAP: false, JJKNCOLEFOO);
	}

	public void LKAPLJEPIBA(uint JIIPEPEMJPO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HLDACAIIHBP hLDACAIIHBP = new HLDACAIIHBP();
		hLDACAIIHBP.BJJDGJBHGNC = JIIPEPEMJPO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hLDACAIIHBP, JJKNCOLEFOO);
	}

	public static bool MIJALFNJPFD(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			return false;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM))
		{
			return false;
		}
		if (ICGJCKLCPBC(EICKOKPLAJM))
		{
			return false;
		}
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		return CGNBCNILFLP(dataById?.CIABAKDFDMN ?? 0, num + 1) != null;
	}

	public void PAHAEPDGOPE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DCCMMBAAOGM dKMPBDOFJNA = new DCCMMBAAOGM();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static uint EPINDELAGBF(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0)
		{
			return 0u;
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM);
		if (dataById != null && dataById.HPHLNJKNOOL != 0)
		{
			return dataById.HPHLNJKNOOL;
		}
		return 0u;
	}

	public bool EFJDBPHBNPF(uint GLMHFKJLMDP)
	{
		GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN == null || gDHAKPPDOJN.ACIDBBLGGGK == null)
		{
			return false;
		}
		foreach (NJEDNGHNLKB item in gDHAKPPDOJN.ACIDBBLGGGK)
		{
			if (item != null && item.MEGFONCMLPG == gDHAKPPDOJN.HHKIACNNHCK && BMDGFLHODPP(item))
			{
				return true;
			}
		}
		return false;
	}

	private int IIIBFKMHBBA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (KDOELMBKJIM == 0 && LNHKANLMMFL())
		{
			return 0;
		}
		if (!DCFNGDNGEHF())
		{
			return 0;
		}
		return 1;
	}

	public static uint MLKCGDPEICP(uint JJDBINEHHEK)
	{
		return LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(JJDBINEHHEK - 1, ignoreEmpty: true)?.GAAMDLMPNJA ?? 0;
	}

	public static bool LKJEFAANEIB(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		uint num = 0u;
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out var _);
		if (nJEDNGHNLKB != null)
		{
			num = nJEDNGHNLKB.LPPNHNIELOA;
		}
		if (num == 0)
		{
			num = JCNKCJOKEDO(GLMHFKJLMDP);
		}
		if (num == 0)
		{
			LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById != null)
			{
				num = dataById.JLIBOCHGJIE;
			}
		}
		for (int i = 0; i < 4; i++)
		{
			if (AEKIOCECBGL(GLMHFKJLMDP, num, i))
			{
				return true;
			}
		}
		if (num != 0 && HHDKILJEIHN(num))
		{
			return true;
		}
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD();
		uint num3 = Singleton<MHJIIPMGNOD>.Instance.GFAKONEELAL();
		if (num2 != 0 && num3 == GLMHFKJLMDP && num2 != num && HHDKILJEIHN(num2))
		{
			return true;
		}
		return false;
	}

	public static int NLFJOMJLAKP()
	{
		return FOJPCDFINLB(323u);
	}

	private void FOLJOBBKFCH(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		MJBCLIGOCKL.Clear();
		foreach (GDHAKPPDOJN item in BPNAMLNEDMJ.NNLNCDFHMCM)
		{
			if (item != null && item.OMPKIALFHKL != 0 && !MJBCLIGOCKL.ContainsKey(item.OMPKIALFHKL))
			{
				MJBCLIGOCKL.Add(item.OMPKIALFHKL, item);
				PGNOEODJJHC(item);
			}
		}
		MOHJEIPBDLK(BPNAMLNEDMJ);
		ENFICPLKPBP = BPNAMLNEDMJ.ENFICPLKPBP;
		GKBIEBJIOFG(BPNAMLNEDMJ);
		GFBNAIFIJHJ(BPNAMLNEDMJ);
		JFMMJMKGKMP(BPNAMLNEDMJ);
		IODPCBNMLFK(BPNAMLNEDMJ);
		EEDJDLGGMLF(BPNAMLNEDMJ);
		PKCNCNNCKBJ(BPNAMLNEDMJ);
		OHLPPJFBBJM(BPNAMLNEDMJ);
		Singleton<LOFJLNJOJHC>.Instance.MJLINAJIDNJ(BPNAMLNEDMJ);
		HJGIFEABGPB();
		BOFKIEFCKOD();
		OOGDNOJKMNP(BPNAMLNEDMJ);
	}

	public bool BPHKMBEEBCD()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.EngineerDepart, AECCNIIGOJK.UnlockRepair);
	}

	public void NPJCDKOHJAJ(uint ACOMAGONNML)
	{
		PGCDLFJOLEL.JPCNGMNFEIE("ESEndgameSeasonState_{0}", ACOMAGONNML);
	}

	public static bool LOLOGPEIPDN()
	{
		LKPKEOCIFAI.MGADKEJCHOL.ForcePreLoadAll();
		List<KMNNAKMEPGJ> list = LKPKEOCIFAI.MGADKEJCHOL.GetList();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			KMNNAKMEPGJ kMNNAKMEPGJ = list.get_Item(i);
			if (kMNNAKMEPGJ != null && DMNLNFKPPFN(kMNNAKMEPGJ.IHCHOJFOAAJ))
			{
				uint num = HNMIJFMKPCO(kMNNAKMEPGJ.IHCHOJFOAAJ);
				if (num != 0 && Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(335u, num))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static long MNBEBIHGHMP()
	{
		long result = 0L;
		if (Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML != 0)
		{
			return result;
		}
		LKPKEOCIFAI.EOKMMELMKFM.ForcePreLoadAll();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		NBKJEELCDOO nBKJEELCDOO = null;
		foreach (NBKJEELCDOO item in LKPKEOCIFAI.EOKMMELMKFM.GetList())
		{
			if (item.ACFFDNHHDGH > num && (nBKJEELCDOO == null || item.ACFFDNHHDGH < nBKJEELCDOO.ACFFDNHHDGH))
			{
				nBKJEELCDOO = item;
			}
		}
		return nBKJEELCDOO?.ACFFDNHHDGH ?? 0;
	}

	public bool IHCOPNCPBOP()
	{
		RepeatedField<uint> repeatedField = Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH();
		if (repeatedField.Count == 0)
		{
			return false;
		}
		foreach (uint item in repeatedField)
		{
			if (EFJDBPHBNPF(item))
			{
				return true;
			}
		}
		return false;
	}

	private int OOIPOLEAMIG(AECCNIIGOJK OMDPMFDBGBO)
	{
		int num = KEENIBCKMPG(OMDPMFDBGBO);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == (uint)OMDPMFDBGBO)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	private bool DKCBJHGFHBG()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(BBBKLGLJFPA()) == 0;
	}

	public bool HFMECIPLIPH(Dictionary<uint, uint> BDLAGMNBAEL)
	{
		if (HPEGFJANGJD == null || DBHFPEFLLHG == null)
		{
			return false;
		}
		uint num = 0u;
		foreach (JIBNNNKHFIB item in HPEGFJANGJD)
		{
			if (item == null || item.BBIPLPPPFFN == null || item.BBIPLPPPFFN.PLOJGEPEHHL == 0 || item.BBIPLPPPFFN.LPPNHNIELOA == 0)
			{
				num++;
			}
		}
		foreach (JIBNNNKHFIB item2 in DBHFPEFLLHG)
		{
			if (item2 == null || item2.BBIPLPPPFFN == null || item2.BBIPLPPPFFN.PLOJGEPEHHL == 0 || item2.BBIPLPPPFFN.LPPNHNIELOA == 0)
			{
				num++;
			}
		}
		foreach (KeyValuePair<uint, uint> item3 in BDLAGMNBAEL)
		{
			uint key = item3.Key;
			uint value = item3.Value;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			if (dataById == null)
			{
				return false;
			}
			GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById.NLCEOGLCJCH);
			if (dataById2 == null)
			{
				return false;
			}
			if (!dataById2.PBGCNPNCGLD)
			{
				continue;
			}
			CMEANPILAEG dataById3 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(key);
			if (dataById3 == null || dataById3.GFEMJCHPHMD == 0)
			{
				return false;
			}
			if (dataById2.KHBIBKFEMNE == 0)
			{
				if (value > num)
				{
					return false;
				}
				num -= value;
				continue;
			}
			value = INPMGONIEFA(key, value);
			uint num2 = value / dataById3.GFEMJCHPHMD;
			if (value % dataById3.GFEMJCHPHMD != 0)
			{
				num2++;
			}
			if (num2 > num)
			{
				return false;
			}
			num -= num2;
		}
		return true;
	}

	public static void DJLFDDEIIHA(GFCBPIEBHMJ NDPOONIEMHK, uint GLMHFKJLMDP, out string LOFOELMBDBM, out string IGKBHMDFKCK)
	{
		LOFOELMBDBM = "";
		IGKBHMDFKCK = "";
		if (NDPOONIEMHK.OEFMDGGFIAA != 0)
		{
			HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(NDPOONIEMHK.OEFMDGGFIAA);
			LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.NALBOGJHKLA);
			string text = "";
			text = ((NDPOONIEMHK.MICAMJLDEFP.Count <= 0) ? Singleton<MHJIIPMGNOD>.Instance.JIFIKPFAHFG((KPNIDJECOML)dataById.IHCHOJFOAAJ, GLMHFKJLMDP) : Singleton<MHJIIPMGNOD>.Instance.JIFIKPFAHFG((KPNIDJECOML)NDPOONIEMHK.MICAMJLDEFP[0], GLMHFKJLMDP));
			IGKBHMDFKCK = string.Format(NDPOONIEMHK.LIOCHCFHAII, text, text);
			return;
		}
		if (NDPOONIEMHK.IHCHOJFOAAJ == 202)
		{
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(2015009);
			IGKBHMDFKCK = string.Format(NDPOONIEMHK.LIOCHCFHAII, CBLFCCPEIII(KPNIDJECOML.BodyArmorLevel, Singleton<MHJIIPMGNOD>.Instance.JINCIAMEFLL()));
		}
		if (NDPOONIEMHK.IHCHOJFOAAJ == 203)
		{
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(2015010);
			IGKBHMDFKCK = string.Format(NDPOONIEMHK.LIOCHCFHAII, CBLFCCPEIII(KPNIDJECOML.BodyArmorLevel, Singleton<MHJIIPMGNOD>.Instance.KKBLCNCAMHF()));
		}
	}

	private static ESEndgameSeasonLocalState HMIBMABDDAK(uint ACOMAGONNML)
	{
		return new ESEndgameSeasonLocalState
		{
			Version = 1,
			SeasonId = ACOMAGONNML
		};
	}

	public static DBBJEGLKHPI FFIMEKEICML(int MFKPKHGPOCK)
	{
		return JPFFELKJCBD(323u, MFKPKHGPOCK);
	}

	public bool NNLPNAOJDOJ(NLPOGECFGFG AELKCIIBIFL)
	{
		if (AELKCIIBIFL == null)
		{
			return false;
		}
		uint result = 0u;
		string[] array = AELKCIIBIFL.ALIEKLKFKJL.Split(':');
		if (array.Length == 2 && array[0] == "12")
		{
			string[] array2 = array[1].Split('-');
			if (array2.Length == 2)
			{
				uint.TryParse(array2[0], out result);
			}
		}
		if (result != 0)
		{
			return Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(result);
		}
		return true;
	}

	public bool CGNLFBIEPBE(uint DAMMIMMIHNO)
	{
		if (DAMMIMMIHNO == 0)
		{
			return false;
		}
		return PLNKADFPLOE.ContainsKey(DAMMIMMIHNO);
	}

	public void HJNNDKNDLLP()
	{
		GFHMCAPENCP.Clear();
		JILJGEAKOOP.Clear();
	}

	private static void IAHAAICCHDJ(ref double KPPCEACPGBN)
	{
		int num = ((Singleton<MHJIIPMGNOD>.Instance != null) ? Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM(OBPBFIJDEHI.RepairCostReduce) : 0);
		if (num > 0)
		{
			KPPCEACPGBN *= (double)num / 1000.0;
		}
	}

	public static int EODNJKFNEJK(EFIPACGJHDK HLCGDJBKPIK, uint JJGBLLGOOIJ)
	{
		if (HLCGDJBKPIK != null && HLCGDJBKPIK.HGDBDGCDPJF == 1)
		{
			return (int)IHHBGFCPHOO(JJGBLLGOOIJ);
		}
		return (int)JJGBLLGOOIJ;
	}

	public bool MLOBILMLLLL()
	{
		if (JJCOOJMGHFA)
		{
			return false;
		}
		return CJMKOOAOHJF < NGAMFJNPIPD;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FPDCOIFGKJM>(AFKDMDMGOAJ.MsgScGetDarkovInfo, FOLJOBBKFCH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KOICACENBEC>(AFKDMDMGOAJ.MsgScDarkovItemExchange, IKIPGFFCCAC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DLIHDNJMPFL>(AFKDMDMGOAJ.MsgScDarkovItemUpdate, NLNHCEKJPAD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BKKECIELPEI>(AFKDMDMGOAJ.MsgScDarkovRepairItem, IJJAEMKGFDG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BBPMNNEOFFF>(AFKDMDMGOAJ.MsgScDarkovBagSetLock, PGCLKAMBJCD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MIDKPFIDIFE>(AFKDMDMGOAJ.MsgScDarkovAutoFillStorage, KNIFFEKLBLD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HBEOMMJEFHP>(AFKDMDMGOAJ.MsgScDarkovUnlockRepositorySlot, COGKHJNJMKD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ADFJMKFEEJD>(AFKDMDMGOAJ.MsgScDarkovSortBag, BEIOIJLMNIN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EBGMADJCEIF>(AFKDMDMGOAJ.MsgScDarkovBagUpdate, OFMFJKEBBAM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GKPCHNNGFGP>(AFKDMDMGOAJ.MsgScGetDarkovStoreInfo, CLCCMCBNDHJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EMAGBGFDKFD>(AFKDMDMGOAJ.MsgScDarkovStoreBuy, HIIELLJHGEL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PPGGBLMKBLO>(AFKDMDMGOAJ.MsgScDarkovStoreSell, GLBEKLHCKCA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KJFAKADGBJN>(AFKDMDMGOAJ.MsgScDarkovGunSetWeapon, AKPGCPNLCMI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DNNBFDANGFI>(AFKDMDMGOAJ.MsgScDarkovGunSetWeaponSkin, JAKBGLMADGO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JFBPEICECDB>(AFKDMDMGOAJ.MsgScDarkovGunSetKillEffect, JENDEMPFNDH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CPCCJBKKJIB>(AFKDMDMGOAJ.MsgScDarkovGunWeaponUpgrade, CLEEEIJCHNM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMJECBJCIBN>(AFKDMDMGOAJ.MsgScDarkovGunWeaponLevelUp, KNCGDAAEALB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PDJIDGOAKOK>(AFKDMDMGOAJ.MsgScDarkovGunWeaponSelectSkill, MCCIOFMBJBP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFGMMEOPIIF>(AFKDMDMGOAJ.MsgScDarkovCraftItem, GIACNKOJFBI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BEEAOCNEDAG>(AFKDMDMGOAJ.MsgScDarkovCraftItemPick, NJNHGKEHLKD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IEBOKFLGDDF>(AFKDMDMGOAJ.MsgScDarkovCraftItemCancel, BJJNDLHCCIH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MJAOCIMFCHI>(AFKDMDMGOAJ.MsgScDarkovCraftItemSpeed, CFDHPHDEJIC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CFKIMGDDKPE>(AFKDMDMGOAJ.MsgScDarkovDismantleItem, LEFBIDFFALA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EBFFMEDCNHO>(AFKDMDMGOAJ.MsgScDarkovGetTechInfo, DNHFOBIIKJG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NAOGMDCJBAI>(AFKDMDMGOAJ.MsgScDarkovTechUpgrade, GONFJMBOGMD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MABNGKLPDLC>(AFKDMDMGOAJ.MsgScDarkovGetLastSeasonItems, BGONBDBAGCL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NADFLOMKIBN>(AFKDMDMGOAJ.MsgScDarkovGetReconnectInfo, FBOPEGAJKJK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NGNAGFKIDEN>(AFKDMDMGOAJ.MsgScDarkovSeasonClose, ICNBJBPAKFJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHPDLPHBPAK>(AFKDMDMGOAJ.MsgScDarkovReadAvg, IAKKIBOGOCH);
		EANCPPMMBBO();
		BDIBGFNDBOP();
		GGIBELJDILD();
		HEJBMIPKCPF();
		FAHIFNGDNJA();
		GFIHNLHJEDO();
		CFEFMGADMJA();
		Singleton<MessageSystemEx>.Instance.AddListener(GKOJEFOGDGD.AddCloseFunctions, MLIOFGEFBLH);
	}

	public int KBCCIBLDPNP(NJEDNGHNLKB OIAPNLFMIFI, uint MFKPKHGPOCK, HJIDLMLOJGF PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null, ulong KDPAHBCGJBA = 0uL)
	{
		if (OIAPNLFMIFI == null)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return -1;
		}
		if (!FDIDAOBCPIN.ContainsKey(PAPJDGEPNMB))
		{
			LoggerHelper.Error($"转移失败，未找到物品类型 {PAPJDGEPNMB} 对应的协议类型");
			JJKNCOLEFOO?.Invoke(-1000002);
			return -1;
		}
		HJIDLMLOJGF hJIDLMLOJGF = HJIDLMLOJGF.None;
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Equip:
		case HJIDLMLOJGF.Fast:
		case HJIDLMLOJGF.Safe:
		case HJIDLMLOJGF.Bag:
		case HJIDLMLOJGF.WeaponMod:
		case HJIDLMLOJGF.WeaponBullet:
		case HJIDLMLOJGF.ExclusiveWeapon:
			hJIDLMLOJGF = KKCOHOJLAKF(OIAPNLFMIFI.LPPNHNIELOA);
			break;
		case HJIDLMLOJGF.Repo:
		case HJIDLMLOJGF.Season:
		case HJIDLMLOJGF.AttachmentRepo:
			hJIDLMLOJGF = HJIDLMLOJGF.Bag;
			break;
		default:
			LoggerHelper.Error($"转移失败，未找到物品类型 {PAPJDGEPNMB} 对应的目标类型");
			JJKNCOLEFOO?.Invoke(-1000002);
			return -1;
		}
		if (CIGKLEIKNEM(hJIDLMLOJGF, OIAPNLFMIFI.LPPNHNIELOA, OIAPNLFMIFI.PLOJGEPEHHL, PAPJDGEPNMB, MFKPKHGPOCK))
		{
			return CFCAHOGICMM(OIAPNLFMIFI, MFKPKHGPOCK, PAPJDGEPNMB, hJIDLMLOJGF, HBGEGBEDIFP: false, JJKNCOLEFOO, KDPAHBCGJBA);
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Season && CIGKLEIKNEM(HJIDLMLOJGF.Repo, OIAPNLFMIFI.LPPNHNIELOA, OIAPNLFMIFI.PLOJGEPEHHL, PAPJDGEPNMB, MFKPKHGPOCK))
		{
			return CFCAHOGICMM(OIAPNLFMIFI, MFKPKHGPOCK, PAPJDGEPNMB, HJIDLMLOJGF.Repo, HBGEGBEDIFP: false, JJKNCOLEFOO, KDPAHBCGJBA);
		}
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2001033));
		JJKNCOLEFOO?.Invoke(-1000002);
		return -1;
	}

	public int DHGPIGMPLNA(uint KOKKEMABOMA)
	{
		int num = 0;
		foreach (JIBNNNKHFIB item in HPEGFJANGJD)
		{
			if (item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA == KOKKEMABOMA)
			{
				num += item.BBIPLPPPFFN.PLOJGEPEHHL;
			}
		}
		return num;
	}

	private void GAGGLOCKAJN(OHFPLPILKNK BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.KPHCPDGPJBC == KDOELMBKJIM)
		{
			JDGMFANNKDN = BPNAMLNEDMJ.OFCHBADIANN;
			LKIGHCGLHBM = BPNAMLNEDMJ.JOGOJKHFGPD;
			Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
		}
	}

	public int JAKNNKIEINK(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return 0;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		return GBEMDACKKKO(dataById.LLHOLOLDGHL);
	}

	private void DDHCCOBFODA(NJEDNGHNLKB OIAPNLFMIFI, uint MFKPKHGPOCK, IIMIJKPMDCF NLCEOGLCJCH, uint FPMDDOFEMNJ, int CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OIAPNLFMIFI != null)
		{
			AIGIEGOJEOJ aIGIEGOJEOJ = new AIGIEGOJEOJ();
			IIMIJKPMDCF iMBDBDFDNLH = NLCEOGLCJCH;
			if (NLCEOGLCJCH == IIMIJKPMDCF.PlayerLockBag)
			{
				iMBDBDFDNLH = IIMIJKPMDCF.PlayerBag;
			}
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = NLCEOGLCJCH,
				DMPHBCMIKDG = MFKPKHGPOCK,
				BBIPLPPPFFN = new NJEDNGHNLKB(OIAPNLFMIFI)
			};
			if (nHLDMJHKJBA.BBIPLPPPFFN != null)
			{
				nHLDMJHKJBA.BBIPLPPPFFN.PLOJGEPEHHL -= CCFNJIAIHMB;
			}
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA2 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = iMBDBDFDNLH,
				DMPHBCMIKDG = FPMDDOFEMNJ,
				BBIPLPPPFFN = new NJEDNGHNLKB(OIAPNLFMIFI)
			};
			if (nHLDMJHKJBA2.BBIPLPPPFFN != null)
			{
				nHLDMJHKJBA2.BBIPLPPPFFN.MEGFONCMLPG = 0uL;
				nHLDMJHKJBA2.BBIPLPPPFFN.PLOJGEPEHHL = CCFNJIAIHMB;
			}
			aIGIEGOJEOJ.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
			{
				JIGEFNHJBBE = nHLDMJHKJBA,
				KHCFIGIJBHG = nHLDMJHKJBA2
			});
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aIGIEGOJEOJ, JJKNCOLEFOO);
		}
	}

	public List<uint> DFMCGCKOEMD(uint GFGAGCCCFNG)
	{
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById(GFGAGCCCFNG, ignoreEmpty: true);
		if (dataById == null || dataById.BMBDJDKOKOD.Count == 0)
		{
			return new List<uint>();
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < dataById.BMBDJDKOKOD.Count; i++)
		{
			uint num = dataById.BMBDJDKOKOD[i];
			GNPCKBEKLEH dataById2 = LKPKEOCIFAI.LEKDBJJNJGP.GetDataById(num, ignoreEmpty: true);
			if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			int num2 = NDOANJGCHHI(num);
			for (int j = 0; j < dataById2.BJHIGAPDGBP.Count; j++)
			{
				uint num3 = dataById2.BJHIGAPDGBP[j];
				BFOOMNDFDBJ dataById3 = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(num3, ignoreEmpty: true);
				if (dataById3 != null)
				{
					OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById3.HFECNFHCGGM, ignoreEmpty: true);
					if (dataById4 != null && dataById4.IILPPJKCLIO <= num2)
					{
						hashSet.Add(num3);
					}
				}
			}
		}
		List<uint> list = new List<uint>(hashSet);
		list.Sort((uint a, uint b) =>
		{
			BFOOMNDFDBJ dataById5 = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(a);
			BFOOMNDFDBJ dataById6 = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(b);
			return (dataById5 != null && dataById6 != null) ? dataById6.IEHIOEDNFAH.CompareTo(dataById5.IEHIOEDNFAH) : 0;
		});
		return list;
	}

	public static bool MKOKKLPLEBE(uint GLMHFKJLMDP, uint EICKOKPLAJM)
	{
		if (GLMHFKJLMDP == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		for (int i = 0; i < 4; i++)
		{
			if (AEKIOCECBGL(GLMHFKJLMDP, EICKOKPLAJM, i))
			{
				return true;
			}
		}
		return false;
	}

	private static int FOJPCDFINLB(uint GNCKGCBBFDG)
	{
		JBLPGMOENHM dataById = LKPKEOCIFAI.MNDJMELFPBA.GetDataById(GNCKGCBBFDG, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return 0;
		}
		return dataById.BJHIGAPDGBP.Count;
	}

	public void OBDPFDJLIFB(AIGIEGOJEOJ IHIJNGMLPPK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (IHIJNGMLPPK == null || IHIJNGMLPPK.GBNDMKJBCKO.Count == 0)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
		else
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(IHIJNGMLPPK, JJKNCOLEFOO);
		}
	}

	public bool LLPAOHPIEGN(uint JIIPEPEMJPO, out KeyValuePair<uint, uint> HJIEKEMOAPE)
	{
		HJIEKEMOAPE = default;
		if (!KGDONFEDDCM || Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, JIIPEPEMJPO) != PNJFNFMIEAA.NotComplete)
		{
			return false;
		}
		INLKJLMALAA dataById = LKPKEOCIFAI.IGLIPDPOIAO.GetDataById(JIIPEPEMJPO);
		if (dataById == null || dataById.ONBLODDJJLE.Count != 1 || !GCKAMHBDKMH(OGNFAAJGDMD(dataById.KCIPJFKDOHH)))
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in dataById.ONBLODDJJLE)
		{
			HJIEKEMOAPE = item;
		}
		if (HJIEKEMOAPE.Key != 0)
		{
			return HJIEKEMOAPE.Value != 0;
		}
		return false;
	}

	private void FBOPEGAJKJK(NADFLOMKIBN CBJNHMPKKCN)
	{
		JEJCMIEDHAP = CBJNHMPKKCN.JEJCMIEDHAP;
	}

	private ESEndgameSeasonLocalState GAHCALHCGHH(uint ACOMAGONNML)
	{
		if (!PGCDLFJOLEL.DJBIKILEOPP("ESEndgameSeasonState_{0}", ACOMAGONNML))
		{
			return HMIBMABDDAK(ACOMAGONNML);
		}
		try
		{
			ESEndgameSeasonLocalState eSEndgameSeasonLocalState = JsonMapper.ToObject<ESEndgameSeasonLocalState>(PGCDLFJOLEL.IEHPKLPNECJ("ESEndgameSeasonState_{0}", ACOMAGONNML));
			if (eSEndgameSeasonLocalState == null || eSEndgameSeasonLocalState.Version != 1 || eSEndgameSeasonLocalState.SeasonId != ACOMAGONNML)
			{
				PGCDLFJOLEL.JPCNGMNFEIE("ESEndgameSeasonState_{0}", ACOMAGONNML);
				return HMIBMABDDAK(ACOMAGONNML);
			}
			eSEndgameSeasonLocalState.DifficultyStates = eSEndgameSeasonLocalState.DifficultyStates ?? new List<ESEndgameDifficultyLocalState>();
			eSEndgameSeasonLocalState.ActionStates = eSEndgameSeasonLocalState.ActionStates ?? new List<ESEndgameActionLocalState>();
			return eSEndgameSeasonLocalState;
		}
		catch (Exception)
		{
			PGCDLFJOLEL.JPCNGMNFEIE("ESEndgameSeasonState_{0}", ACOMAGONNML);
			return HMIBMABDDAK(ACOMAGONNML);
		}
	}

	public static int HOHLDNCCMCF(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return 0;
		}
		uint num = HJNKFNMOLIA(OIAPNLFMIFI);
		int num2 = OIAPNLFMIFI.JIJPHBCMPGO();
		int num3 = num2 - (int)num;
		double num4 = LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG;
		int num5 = (int)Math.Floor((double)num2 * num4);
		int num6 = (int)Math.Floor((double)num3 * num4);
		return num5 - num6;
	}

	public static void GIGNLPAPOJP(uint CMIJCFHPPEM)
	{
		if (DACFBMGGIJH(CMIJCFHPPEM))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESExclusiveSkillFirstClickSeen_{0}_{1}", 1, Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, CMIJCFHPPEM);
			BOFKIEFCKOD();
		}
	}

	public RepeatedField<JIBNNNKHFIB> DMLEMHBMCKE(RepeatedField<uint> CDIPFANGEPI)
	{
		RepeatedField<JIBNNNKHFIB> repeatedField = new RepeatedField<JIBNNNKHFIB>();
		foreach (JIBNNNKHFIB item in DBHFPEFLLHG)
		{
			if (item != null && item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.DGCLFFFHGPI() != null && CDIPFANGEPI.Contains((uint)item.BBIPLPPPFFN.DGCLFFFHGPI().PAPJDGEPNMB))
			{
				repeatedField.Add(item);
			}
		}
		return repeatedField;
	}

	public void CKADFGECACF(KDICHLANMMG CJMLJBGOFMJ, CKCFMAAMCKC BEGNFFPGCIH)
	{
		CKADFGECACF(CJMLJBGOFMJ.MFKPKHGPOCK, CJMLJBGOFMJ.KMGKMBGJOCK, (uint)BEGNFFPGCIH.MFKPKHGPOCK, BEGNFFPGCIH.KMGKMBGJOCK, CJMLJBGOFMJ.GLMHFKJLMDP, BEGNFFPGCIH.GLMHFKJLMDP, null, CJMLJBGOFMJ.KDPAHBCGJBA, BEGNFFPGCIH.KDPAHBCGJBA);
	}

	private static bool BBHCOLBNPCP(Dictionary<uint, uint> EDHNICGGLIA, uint OHPOBJEJKKA)
	{
		uint iHCHOJFOAAJ = EFLHGEEMCOH();
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < OHPOBJEJKKA)
		{
			return false;
		}
		if (EDHNICGGLIA == null)
		{
			return true;
		}
		foreach (KeyValuePair<uint, uint> EDHNICGGLIum in EDHNICGGLIA)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(EDHNICGGLIum.Key) < EDHNICGGLIum.Value)
			{
				return false;
			}
		}
		return true;
	}

	public static uint HJNKFNMOLIA(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.JIJPHBCMPGO() == 0)
		{
			return 0u;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById == null)
		{
			return 0u;
		}
		double num = 1.0 - (double)OIAPNLFMIFI.JDCCMEEPBMJ() / (double)OIAPNLFMIFI.JIJPHBCMPGO();
		int num2 = OIAPNLFMIFI.JIJPHBCMPGO();
		JNILPBDCFEI jNILPBDCFEI = OIICNCMFOFJ(OIAPNLFMIFI.LPPNHNIELOA, (uint)Mathf.FloorToInt((float)num * 100f));
		if (jNILPBDCFEI == null)
		{
			return 0u;
		}
		double FCBBILOONDD = (double)jNILPBDCFEI.DCAPICNPBAJ * num;
		OBBNLKFKPIH(ref FCBBILOONDD);
		double num3 = num2 - dataById.NGMKDKFFFFL;
		if (num2 >= dataById.NGMKDKFFFFL && num3 < FCBBILOONDD)
		{
			FCBBILOONDD = num3;
		}
		return (uint)Math.Floor(FCBBILOONDD);
	}

	private void IODPCBNMLFK(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		JKAJJJEJAKC = BPNAMLNEDMJ.MEFJMGAHFDG;
		if (JKAJJJEJAKC == null)
		{
			JKAJJJEJAKC = new BEIHPAEDLFI();
		}
		NFAIGNKEFFH.CMHFCBLMKEL(string.Format("OutsideServerSnapshot protocol=SC_GetDarkovInfo stageRecordPresent={0} unlockedCount={1} unlocked=[{2}]", BPNAMLNEDMJ.MEFJMGAHFDG != null, JKAJJJEJAKC.FGJEIPOIONN.Count, string.Join(",", JKAJJJEJAKC.FGJEIPOIONN)));
		PMLDIIGMKLI();
	}

	public void PIPJGENOOGJ(uint PEPBEAFNFPJ, float PHHLOJFMDGM)
	{
		MJFDKALPODN(PEPBEAFNFPJ, new LCKPDPCMGEC
		{
			IOFPLEMOBGJ = PHHLOJFMDGM
		});
	}

	private void HEEHELCNAKG(LLJMLNDCKCA BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.KHEHBPFHPHK == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, EIMLCDNCGCF> item in BPNAMLNEDMJ.KHEHBPFHPHK.KHEHBPFHPHK)
		{
			uint key = item.Key;
			if (LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(key).PAPJDGEPNMB == 101)
			{
				KDOELMBKJIM = key;
				IFOACMFMFAO(item.Value);
				FHEJLCFIHKO = FHBNFMCDNFB.Count;
				PIDBENAKBBD = NEPIGKEELMD;
				Singleton<MessageSystemEx>.Instance.SendMessage(1151u, this, FHEJLCFIHKO);
				break;
			}
		}
	}

	public int AIJJMFELFJM(KPNIDJECOML EFKLPICPEEE, uint GLMHFKJLMDP, uint EICKOKPLAJM = 0u)
	{
		NJEDNGHNLKB nJEDNGHNLKB;
		int iMBDBDFDNLH;
		if (EICKOKPLAJM != 0)
		{
			iMBDBDFDNLH = FMFEJKHHCAE(EICKOKPLAJM, EFKLPICPEEE);
			nJEDNGHNLKB = MCCIABBBANE(EICKOKPLAJM);
		}
		else
		{
			nJEDNGHNLKB = EBHGMHPHHAE(GLMHFKJLMDP, out var _);
			if (nJEDNGHNLKB == null)
			{
				return 0;
			}
			uint dNMCDPDMKCM = ((nJEDNGHNLKB.PEHCALJNMGF != null) ? nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE : 0u);
			iMBDBDFDNLH = FMFEJKHHCAE(nJEDNGHNLKB.LPPNHNIELOA, EFKLPICPEEE, dNMCDPDMKCM);
		}
		int mKHOIJGNIIM = 10000;
		if (nJEDNGHNLKB != null)
		{
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null)
			{
				mKHOIJGNIIM = PCNGICBDDIL(nJEDNGHNLKB, dataById.DCECEBIHNBH, EFKLPICPEEE);
			}
		}
		iMBDBDFDNLH = KGOKILAGIJJ(iMBDBDFDNLH, mKHOIJGNIIM);
		return iMBDBDFDNLH + HHEDCNFGFHG(nJEDNGHNLKB, EFKLPICPEEE);
	}

	private bool KLOCHIDFHFA(int INBEPFFJIJG)
	{
		int i = 0;
		int num = 0;
		for (; i < CMDEEDLMOKE.Count; i++)
		{
			if (num >= INBEPFFJIJG)
			{
				break;
			}
			if (CMDEEDLMOKE[i].BBIPLPPPFFN == null || CMDEEDLMOKE[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || CMDEEDLMOKE[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				num++;
			}
			if (num >= INBEPFFJIJG)
			{
				return true;
			}
		}
		return false;
	}

	public static int KKGLIFKBFLI()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(FCOLMEAKLFI, 1);
	}

	public void AECJGEGPCJB(uint MAHPLAAOBNC, uint CDNEHIJFFOK, uint AIHEPMBNIJA, uint MFKPKHGPOCK, bool NGFAJNGIJAP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AECJGEGPCJB(MAHPLAAOBNC, CDNEHIJFFOK, AIHEPMBNIJA, MFKPKHGPOCK, NGFAJNGIJAP, null, JJKNCOLEFOO);
	}

	public MCLOGLIHKEN LFDCPPBAELM(uint DLKLLFNPLPL)
	{
		if (!AJEFCEBBJOI.TryGetValue(DLKLLFNPLPL, out var value))
		{
			return null;
		}
		return value.MIAONEDPMMA();
	}

	public bool IPBNPGAANND(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM != 0 && HAFEHMPMHAA != null)
		{
			return HAFEHMPMHAA.ContainsKey(EICKOKPLAJM);
		}
		return false;
	}

	public void IJGDKIPMPLC(uint PAPNJOHELJJ)
	{
		PGCDLFJOLEL.IAJOODHADFC("ESOutsideMapLastStageId", PAPNJOHELJJ.ToString());
	}

	public static bool DACFBMGGIJH(uint CMIJCFHPPEM)
	{
		if (CMIJCFHPPEM == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("ESExclusiveSkillFirstClickSeen_{0}_{1}", 0, Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, CMIJCFHPPEM) != 1;
	}

	private static bool EPLFPHMMFAL(int CDIPFANGEPI, Func<uint, bool> EPJFKFADHLN)
	{
		if (!ONIDGPPAAKI(Singleton<MHJIIPMGNOD>.Instance.DBHFPEFLLHG, CDIPFANGEPI, EPJFKFADHLN))
		{
			return ONIDGPPAAKI(Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD, CDIPFANGEPI, EPJFKFADHLN);
		}
		return true;
	}

	private void CAAICODMIAJ(JPOJDHFJHEG IHIJNGMLPPK)
	{
		JILJGEAKOOP.Clear();
		if (IHIJNGMLPPK.GMNOFFPKLPG != null)
		{
			foreach (uint item in IHIJNGMLPPK.GMNOFFPKLPG)
			{
				JILJGEAKOOP.Add(item);
			}
		}
		HAFEHMPMHAA = IHIJNGMLPPK.ACIDBBLGGGK ?? new MapField<uint, DLEAJKHDAKD.CPJBHCHJAMI.CEGBEJMACKH>();
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESHandbookInternalRedRoot");
	}

	public static bool OLMEPMHNHED(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		IEDPEDKKNKN dataById = LKPKEOCIFAI.OMGIPFGHBNP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.MGADKEJCHOL.GetDataById(num, ignoreEmpty: true) != null && DMNLNFKPPFN(num))
			{
				uint num2 = HNMIJFMKPCO(num);
				if (num2 != 0 && Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(335u, num2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<KJFMPCDFPCC> EDNNJBFJNFH()
	{
		List<KJFMPCDFPCC> list = new List<KJFMPCDFPCC>();
		foreach (KJFMPCDFPCC item in LKPKEOCIFAI.EOKFJMEMGKJ.GetList())
		{
			if (item.AIBPIBLBJCO == 1)
			{
				if (item.BCJEDBBAJND == 307)
				{
					if (!EHGBHMKDMAE(item.ACLPHDJLBDE))
					{
						list.Add(item);
					}
				}
				else if (!LMDNJJFOCDF(item.BCJEDBBAJND, item.ACLPHDJLBDE))
				{
					list.Add(item);
				}
			}
			else if (item.AIBPIBLBJCO == 2)
			{
				float num = Singleton<MHJIIPMGNOD>.Instance.OENEAACKELA();
				float num2 = Singleton<MHJIIPMGNOD>.Instance.IJIJINFCJOK();
				KDGEDELEBBG kDGEDELEBBG = HOJPBNKMMHA.HEOEBJJNEKH(num / num2);
				if (kDGEDELEBBG != null && kDGEDELEBBG.IHCHOJFOAAJ >= item.BCJEDBBAJND)
				{
					list.Add(item);
				}
			}
			else if (item.AIBPIBLBJCO == 3 && !JKOJHLCBEJN(item.ACLPHDJLBDE))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static int BCGEKJCMHKH(NJEDNGHNLKB OIAPNLFMIFI, uint NJHEHDGKPHI, KPNIDJECOML EFKLPICPEEE)
	{
		if (!ACEFIFCAKAN(OIAPNLFMIFI, out var KLMJCDOJJGP))
		{
			return 10000;
		}
		AOHIOLJFJNL aOHIOLJFJNL = OLJNDIAADPP(NJHEHDGKPHI, KLMJCDOJJGP);
		if (aOHIOLJFJNL == null)
		{
			return 10000;
		}
		if (aOHIOLJFJNL.AAEODOHDBLA != null && aOHIOLJFJNL.AAEODOHDBLA.TryGetValue((uint)EFKLPICPEEE, out var value))
		{
			if (value < 10000)
			{
				return (int)value;
			}
			return 10000;
		}
		if (aOHIOLJFJNL.KNDCNDBDGCM < 10000)
		{
			return (int)aOHIOLJFJNL.KNDCNDBDGCM;
		}
		return 10000;
	}

	public bool PCNEGGFMMDD(uint LJMJIMEPIIC)
	{
		if (LJMJIMEPIIC < 0 || LJMJIMEPIIC >= CDLJNFDMLKC.Count)
		{
			return false;
		}
		if (CDLJNFDMLKC[(int)LJMJIMEPIIC] != null && CDLJNFDMLKC[(int)LJMJIMEPIIC].LPPNHNIELOA != 0)
		{
			return CDLJNFDMLKC[(int)LJMJIMEPIIC].PLOJGEPEHHL > 0;
		}
		return false;
	}

	public int BHGCGHDILMH(ulong FJLPDJOIEAI)
	{
		for (int i = 0; i < DBHFPEFLLHG.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = DBHFPEFLLHG[i].BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == FJLPDJOIEAI)
			{
				return i;
			}
		}
		return -1;
	}

	public int LODPIPDAJLE(uint GLMHFKJLMDP)
	{
		return BABDDJBLGDI(KPNIDJECOML.MagazineSize, GLMHFKJLMDP);
	}

	private void HJGIFEABGPB()
	{
		if (!OCMKKINFLFE)
		{
			OCMKKINFLFE = true;
			BNOADFLPGDH = NHBLGEACCKK();
		}
	}

	public bool EAHPIHENJMJ(uint EONGALBBLOO)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (checked(/*Error near IL_0002: Stack underflow*/ * 6) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid branch target*/;
	}

	public bool FNJHNNGFJHA(uint AIHEPMBNIJA)
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD?.CGEIPFNNNGC == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < lENOPOHNOGD.CGEIPFNNNGC.Count; i++)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[i];
			if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0 && num >= bJOFKALNDIG.OLHCEDOOEKK)
			{
				return true;
			}
		}
		return false;
	}

	public void CFDHPHDEJIC(MJAOCIMFCHI IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK?.KFADGNCMBGM != null && IHIJNGMLPPK.DMNFLGOJGPC != null)
		{
			if (MBCOBLOPKFF == null)
			{
				MBCOBLOPKFF = new EJAIBCHNOLL();
			}
			uint key = IHIJNGMLPPK.KFADGNCMBGM.BLMGEAEGHLC;
			uint num = IHIJNGMLPPK.KFADGNCMBGM.DMPHBCMIKDG;
			if (!MBCOBLOPKFF.ILJDJBABADG.ContainsKey(key))
			{
				MBCOBLOPKFF.ILJDJBABADG.Add(key, new EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD());
			}
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = MBCOBLOPKFF.ILJDJBABADG[key];
			while (lENOPOHNOGD.CGEIPFNNNGC.Count <= num)
			{
				lENOPOHNOGD.CGEIPFNNNGC.Add(new EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG());
			}
			lENOPOHNOGD.CGEIPFNNNGC[(int)num] = IHIJNGMLPPK.DMNFLGOJGPC;
			LPBMJHFBMLO();
		}
	}

	private static uint LAEIBOLIDDF(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL?.PMLFNBOKDLB == null || DMLAAAJAFLL.PMLFNBOKDLB.Count == 0 || string.IsNullOrEmpty(DMLAAAJAFLL.PMLFNBOKDLB[0]))
		{
			return 0u;
		}
		if (!uint.TryParse(DMLAAAJAFLL.PMLFNBOKDLB[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0u;
		}
		return result;
	}

	private List<int> JFMPLHKALAF(int INBEPFFJIJG)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < HPEGFJANGJD.Count; i++)
		{
			if (list.Count >= INBEPFFJIJG)
			{
				break;
			}
			if (HPEGFJANGJD[i].BBIPLPPPFFN == null || HPEGFJANGJD[i].BBIPLPPPFFN.LPPNHNIELOA == 0 || HPEGFJANGJD[i].BBIPLPPPFFN.PLOJGEPEHHL == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public NLMBNNKCAJH NMMGNCPCNAG(uint BABCFHJNDPB)
	{
		AELHBFOHMIA dataById = LKPKEOCIFAI.EPBDKEHHBHN.GetDataById(BABCFHJNDPB, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		NLMBNNKCAJH nLMBNNKCAJH = new NLMBNNKCAJH
		{
			IMEGLDFKOOA = dataById.BNFMHENLBAC,
			APAOOIPBMEJ = dataById.DCANLPFNPMH,
			MOLMKCBPIAH = (dataById.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty),
			CBKAMNBKFLA = (dataById.CKDEHPPKOEB?.EFBNCCHMFCE ?? string.Empty),
			NKFCKCIHLJD = dataById.LPHCCKHCJCC,
			GPCAEFFCAME = dataById.HJANMMINPGN,
			HKAONPKOOLC = dataById.PKOMOJECBMG,
			MLAEDLJIODF = dataById.AONOBFFFPFK
		};
		OHEEHDILKCE dataById2 = LKPKEOCIFAI.PJJKJFJBJCE.GetDataById(BABCFHJNDPB, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return nLMBNNKCAJH;
		}
		foreach (uint item in dataById2.GIJACPNFDLI)
		{
			MKGFCAGOKMA mKGFCAGOKMA = KPBMLNLBHOJ(item);
			if (mKGFCAGOKMA != null)
			{
				nLMBNNKCAJH.NNJELAHPNIH.Add(mKGFCAGOKMA);
			}
		}
		return nLMBNNKCAJH;
	}

	private void NLNHCEKJPAD(DLIHDNJMPFL BPNAMLNEDMJ)
	{
		Dictionary<uint, int> dictionary = null;
		if (BPNAMLNEDMJ.FJKBHHMLMHD != null && BPNAMLNEDMJ.FJKBHHMLMHD.Count > 0)
		{
			dictionary = new Dictionary<uint, int>();
			foreach (KeyValuePair<uint, int> item in BPNAMLNEDMJ.FJKBHHMLMHD)
			{
				int num = (KMADLNNIJJK.ContainsKey(item.Key) ? KMADLNNIJJK[item.Key] : 0);
				int num2 = item.Value - num;
				if (num2 != 0)
				{
					dictionary.set_Item(item.Key, num2);
				}
				if (KMADLNNIJJK.ContainsKey(item.Key))
				{
					KMADLNNIJJK[item.Key] = item.Value;
				}
				else
				{
					KMADLNNIJJK.Add(item.Key, item.Value);
				}
			}
		}
		bool flag = false;
		bool flag2 = BPNAMLNEDMJ.EELOAIHMKKI != null && BPNAMLNEDMJ.EELOAIHMKKI.Count > 0;
		if (BPNAMLNEDMJ.KEIGMLBEOIO != null)
		{
			flag = HIBCFBBOAFM(BPNAMLNEDMJ.KEIGMLBEOIO, dictionary, flag2);
			foreach (JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA item2 in BPNAMLNEDMJ.KEIGMLBEOIO)
			{
				if (item2 != null)
				{
					FNCMHNEGKCE(item2);
				}
			}
		}
		if (!flag && dictionary != null && dictionary.Count > 0 && !flag2)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43009u, new GBFDIEAMEFD
			{
				FBEPNMGECPC = new Dictionary<HJIDLMLOJGF, Dictionary<uint, int>>(),
				AIFFEIFKNGC = dictionary
			});
		}
		if (BPNAMLNEDMJ.LENNGJOLFLO != null && BPNAMLNEDMJ.LENNGJOLFLO.Count > 0)
		{
			IFNJPNDEELF = BPNAMLNEDMJ.LENNGJOLFLO;
		}
		if (BPNAMLNEDMJ.EELOAIHMKKI.Count > 0)
		{
			foreach (GFBMOEAPICE item3 in BPNAMLNEDMJ.EELOAIHMKKI)
			{
				EAADHCANEMA(item3);
			}
			EPNGHJICFMM.ODLBAOGDIBO(BPNAMLNEDMJ.EELOAIHMKKI);
		}
		if ((BPNAMLNEDMJ.KEIGMLBEOIO != null || BPNAMLNEDMJ.FJKBHHMLMHD != null) && (BPNAMLNEDMJ.KEIGMLBEOIO.Count > 0 || BPNAMLNEDMJ.FJKBHHMLMHD.Count > 0))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43003u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(43012u, null);
			CKCFMAAMCKC.CNPOILEOFHF.Clear();
		}
	}

	private void BEIOIJLMNIN(ADFJMKFEEJD BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ?.HOHEIBLEKPC != null)
		{
			if (BPNAMLNEDMJ.JNEKBOOAMMN == IIMIJKPMDCF.PlayerBag)
			{
				DBHFPEFLLHG = BPNAMLNEDMJ.HOHEIBLEKPC.CGEIPFNNNGC;
			}
			else if (BPNAMLNEDMJ.JNEKBOOAMMN == IIMIJKPMDCF.PlayerStorage)
			{
				HPEGFJANGJD = BPNAMLNEDMJ.HOHEIBLEKPC.CGEIPFNNNGC;
			}
			else if (BPNAMLNEDMJ.JNEKBOOAMMN == IIMIJKPMDCF.SeasonRepository)
			{
				CMDEEDLMOKE = BPNAMLNEDMJ.HOHEIBLEKPC.CGEIPFNNNGC;
			}
			else if (BPNAMLNEDMJ.JNEKBOOAMMN == IIMIJKPMDCF.PlayerAttachmentStorage)
			{
				BHKAGMELBKC = BPNAMLNEDMJ.HOHEIBLEKPC.CGEIPFNNNGC;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(43003u, null);
		}
	}

	public void IBANJKIKMJL(uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NFPJJIKNDIC nFPJJIKNDIC = new NFPJJIKNDIC();
		nFPJJIKNDIC.GICFPAGICGE = PAPNJOHELJJ;
		CEOGPBEHIGH dataById = LKPKEOCIFAI.EDGCJJOPEAB.GetDataById(PAPNJOHELJJ);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (HKHOPHKBBJC(item) == PNJFNFMIEAA.CanReceive)
				{
					FDAIFEJKFKN dataById2 = LKPKEOCIFAI.ICBIMCMNNAP.GetDataById(item);
					nFPJJIKNDIC.MCLEDFNPEPE.Add(dataById2.IFBNBJDBGCH);
				}
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nFPJJIKNDIC, JJKNCOLEFOO);
	}

	private static void ODPMHKIPACK()
	{
		if (LMGCBNBPFIO != null || Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF == null)
		{
			return;
		}
		LKPKEOCIFAI.OCDJGEHEFAB.ForcePreLoadAll();
		LMGCBNBPFIO = new Dictionary<uint, List<MKBFNLJLDMB>>();
		foreach (MKBFNLJLDMB item in LKPKEOCIFAI.OCDJGEHEFAB.GetList())
		{
			if (item.KCIPJFKDOHH == Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF?.FAICCHNDOPN)
			{
				if (!LMGCBNBPFIO.ContainsKey(item.PAPJDGEPNMB))
				{
					LMGCBNBPFIO.Add(item.PAPJDGEPNMB, new List<MKBFNLJLDMB>());
				}
				LMGCBNBPFIO.get_Item(item.PAPJDGEPNMB).Add(item);
			}
		}
		foreach (KeyValuePair<uint, List<MKBFNLJLDMB>> item2 in LMGCBNBPFIO)
		{
			item2.Value.Sort((MKBFNLJLDMB a, MKBFNLJLDMB b) => (int)(a.IHCHOJFOAAJ - b.IHCHOJFOAAJ));
		}
	}

	public static uint LGANPNBEHKP()
	{
		JNILPBDCFEI dataById = LKPKEOCIFAI.FPAJDPOAHND.GetDataById(10101L);
		if (dataById == null || dataById.COJBKELKCPM.OMLJOLDNBOE.Count == 0)
		{
			return 3041001u;
		}
		return dataById.COJBKELKCPM.OMLJOLDNBOE[0];
	}

	public List<LMHMGKHOFLP> AKKJDHMIBKJ(HJIDLMLOJGF PAPJDGEPNMB, uint MBJOODGIDIG)
	{
		RepeatedField<JIBNNNKHFIB> repeatedField = new RepeatedField<JIBNNNKHFIB>();
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Bag:
			repeatedField = DBHFPEFLLHG;
			break;
		case HJIDLMLOJGF.Repo:
			repeatedField = HPEGFJANGJD;
			break;
		case HJIDLMLOJGF.AttachmentRepo:
			repeatedField = BHKAGMELBKC;
			break;
		}
		List<LMHMGKHOFLP> list = new List<LMHMGKHOFLP>();
		if (MBJOODGIDIG == 0)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				list.Add(new LMHMGKHOFLP
				{
					LIIAEDJDEMG = repeatedField[i],
					DJAICNKPIGO = i,
					PAPJDGEPNMB = PAPJDGEPNMB,
					OIBJDGBHJKI = DDLLACOCJJM.DarkovStoreBaseshop
				});
			}
			return list;
		}
		GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(MBJOODGIDIG);
		if (dataById == null)
		{
			return list;
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			JIBNNNKHFIB jIBNNNKHFIB = repeatedField[j];
			if (jIBNNNKHFIB != null && jIBNNNKHFIB.BBIPLPPPFFN != null && jIBNNNKHFIB.BBIPLPPPFFN.DGCLFFFHGPI() != null && dataById.GAIODEHAMFI.Contains((uint)jIBNNNKHFIB.BBIPLPPPFFN.DGCLFFFHGPI().NLCEOGLCJCH))
			{
				list.Add(new LMHMGKHOFLP
				{
					LIIAEDJDEMG = jIBNNNKHFIB,
					DJAICNKPIGO = j,
					PAPJDGEPNMB = PAPJDGEPNMB,
					OIBJDGBHJKI = DDLLACOCJJM.DarkovStoreBaseshop
				});
			}
		}
		return list;
	}

	public static bool BLIHCIBNHFD(HEOKCNMKBJH AKKNEEMKEAG, int HIIEBLHKJGL)
	{
		if (AKKNEEMKEAG == null)
		{
			return false;
		}
		return AKKNEEMKEAG.KKPPGNAGBME switch
		{
			0u => false, 
			2u => HIIEBLHKJGL != 0, 
			_ => true, 
		};
	}

	private void LEFBIDFFALA(CFKIMGDDKPE BPNAMLNEDMJ)
	{
	}

	private int LIADALJFOCE(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool FIDPJOBHOFA(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM != 0 && Singleton<MHJIIPMGNOD>.Instance != null)
		{
			return Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD() == EICKOKPLAJM;
		}
		return false;
	}

	private int JOPBIPANGKH(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovTalent))
		{
			return 0;
		}
		if (!CBADMFMKBPF())
		{
			return 0;
		}
		return 1;
	}

	private void MOHJEIPBDLK(FPDCOIFGKJM CBJNHMPKKCN)
	{
		GDJPOLDPMHH = CBJNHMPKKCN.ECCEOLGDNBA?.Clone();
		FEILMHJHAGD = GDJPOLDPMHH?.OBABGIKACIM ?? 0;
	}

	public bool GPIKMKLCHKE(uint DLLNHEHNJLO)
	{
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null || dataById.FNOENKPNKHI.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.KGLHBNLBMMA && (dataById2.FOMFAONJJPG == null || dataById2.FOMFAONJJPG.Count <= 0 || dataById2.FOMFAONJJPG.Contains(IGPILHKFHDH)) && KDMBPDOHGFE(dataById2))
			{
				return true;
			}
		}
		return false;
	}

	public uint CPCEONDMPAK(uint OHIMDGMPGPH, out uint CKOJMDAONBB)
	{
		CKOJMDAONBB = 0u;
		List<CMEANPILAEG> list = PIFAFIEPHFI(OHIMDGMPGPH);
		if (list == null)
		{
			return 0u;
		}
		CKOJMDAONBB = (uint)list.Count;
		uint num = 0u;
		foreach (CMEANPILAEG item in list)
		{
			if (DBOIDFOHEGI(item.IHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public static void CIPIGCNMMOO(List<uint> BFPPAFHLKIA)
	{
		if (BFPPAFHLKIA == null)
		{
			return;
		}
		BFPPAFHLKIA.Clear();
		if (Singleton<MHJIIPMGNOD>.Instance?.MJBCLIGOCKL == null)
		{
			return;
		}
		LKPKEOCIFAI.GEMJPDLAIME.ForcePreLoadAll();
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in Singleton<MHJIIPMGNOD>.Instance.MJBCLIGOCKL)
		{
			if (item.Key != 0 && item.Value != null && item.Value.PCPFALMGEFF && LKPKEOCIFAI.GEMJPDLAIME.GetDataById(item.Key, ignoreEmpty: true) != null)
			{
				BFPPAFHLKIA.Add(item.Key);
			}
		}
	}

	public static bool KMPBPBKIIOO(uint EICKOKPLAJM)
	{
		if (!APAEGMADBDC(EICKOKPLAJM))
		{
			return GPNOPFPDLFD(EICKOKPLAJM);
		}
		return true;
	}

	private void LPBMJHFBMLO()
	{
		EKMFLOEBNPE = FJBLAIHPLAM();
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Science");
		KPOGAKMKAEJ();
	}

	public bool DDOBCEDNFMO(uint MAHPLAAOBNC)
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC);
		if (dataById == null || dataById.NBGJBKAKGMN == null || dataById.NBGJBKAKGMN.OMLJOLDNBOE.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.NBGJBKAKGMN.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.NBGJBKAKGMN.OMLJOLDNBOE[i];
			uint num = dataById.NBGJBKAKGMN.DNKINNAGKKE[i];
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < num)
			{
				return false;
			}
		}
		for (int j = 0; j < dataById.COJBKELKCPM.OMLJOLDNBOE.Count; j++)
		{
			uint iHCHOJFOAAJ2 = dataById.COJBKELKCPM.OMLJOLDNBOE[j];
			uint num2 = dataById.COJBKELKCPM.DNKINNAGKKE[j];
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ2, 0L) < num2)
			{
				return false;
			}
		}
		return true;
	}

	private int FCGIOAMHCNP(uint AEAHKABGCPH, uint ANMGKJAKFLC)
	{
		_ = 3;
		/*Error near IL_0001: Read out of bounds.*/;
	}

	public bool LIBEKIPLHKN()
	{
		if (IPKDEEPEKMI)
		{
			return false;
		}
		if (!OCMKKINFLFE)
		{
			return false;
		}
		if (BNOADFLPGDH)
		{
			return false;
		}
		if (!NHBLGEACCKK())
		{
			return false;
		}
		IPKDEEPEKMI = true;
		return true;
	}

	public bool JKOJHLCBEJN(uint IMBDBDFDNLH)
	{
		foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.NNLNCDFHMCM)
		{
			if (item == 0)
			{
				continue;
			}
			NJEDNGHNLKB nJEDNGHNLKB = EBHGMHPHHAE(item, out var _);
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
			{
				continue;
			}
			if ((float)nJEDNGHNLKB.JDCCMEEPBMJ() / (float)nJEDNGHNLKB.JIJPHBCMPGO() * 1000f < (float)IMBDBDFDNLH)
			{
				return false;
			}
			GDHAKPPDOJN gDHAKPPDOJN = EGMHLHNBHIH(item);
			if (gDHAKPPDOJN == null)
			{
				continue;
			}
			foreach (NJEDNGHNLKB item2 in gDHAKPPDOJN.PPBLDKLONID)
			{
				if (item2 != null && item2.LPPNHNIELOA != 0 && (float)item2.JDCCMEEPBMJ() / (float)item2.JIJPHBCMPGO() * 1000f < (float)IMBDBDFDNLH)
				{
					return false;
				}
			}
		}
		foreach (NJEDNGHNLKB item3 in CDLJNFDMLKC)
		{
			if (item3 != null && item3.LPPNHNIELOA != 0 && (float)item3.JDCCMEEPBMJ() / (float)item3.JIJPHBCMPGO() * 1000f < (float)IMBDBDFDNLH)
			{
				return false;
			}
		}
		return true;
	}

	public bool KDMBPDOHGFE(LFDFIFBFDOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		if (DMLAAAJAFLL.GPDNFJGLPFL == 1 && !HJLHIMOICON(DMLAAAJAFLL))
		{
			return false;
		}
		if (DMLAAAJAFLL.DFALODJPFCH == 1)
		{
			return !Mathf.Approximately(OBDDNNCPEAO(DMLAAAJAFLL), FNOFDOFBMKM(DMLAAAJAFLL));
		}
		if (DMLAAAJAFLL.DFALODJPFCH == 2)
		{
			return FNDJBJHHHLD(DMLAAAJAFLL) != EEKGBBGIIIF(DMLAAAJAFLL);
		}
		if (DMLAAAJAFLL.DFALODJPFCH == 3)
		{
			return JAMMEFDNGOG(DMLAAAJAFLL);
		}
		return false;
	}

	public bool OIDHIDBPFNI(uint EICKOKPLAJM)
	{
		return LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true) != null;
	}

	public NJEDNGHNLKB FGEMFNHIKKF(uint HBOCKPNAHOP, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		RepeatedField<uint> repeatedField = Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH();
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return null;
		}
		foreach (uint item in repeatedField)
		{
			NJEDNGHNLKB nJEDNGHNLKB = EBHGMHPHHAE(item, out var _);
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0)
			{
				int num = LBGHGBKNGLC(HBOCKPNAHOP, nJEDNGHNLKB.LPPNHNIELOA);
				if (num >= 0 && LMPKJCMNIEN(nJEDNGHNLKB.LPPNHNIELOA, num, out var _))
				{
					GLMHFKJLMDP = item;
					return nJEDNGHNLKB;
				}
			}
		}
		return null;
	}

	public bool IHBLALMOPHI(uint PAPNJOHELJJ, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = default;
		if (GDJPOLDPMHH == null || GDJPOLDPMHH.OBABGIKACIM != PAPNJOHELJJ || GDJPOLDPMHH.BEGGJMADLDC == null)
		{
			return false;
		}
		OPADFCOKLIM = NBFEICPABGC.GHLNHNCEAKO(GDJPOLDPMHH.BEGGJMADLDC);
		return true;
	}

	private void GFBNAIFIJHJ(FPDCOIFGKJM NEHNOEADFOB)
	{
		MOMMBKHJCOP = NEHNOEADFOB.MOMMBKHJCOP;
	}

	public static void BEIODNBKGJK(List<KHCACHCHBKD> IHGGDAAAJIO, int KJIHJJBIAOP, int HIIEBLHKJGL)
	{
		if (IHGGDAAAJIO != null)
		{
			HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(KJIHJJBIAOP);
			if (BLIHCIBNHFD(dataById, HIIEBLHKJGL))
			{
				IHGGDAAAJIO.Add(new KHCACHCHBKD
				{
					DLKKBCBFDIO = dataById,
					DNKINNAGKKE = HIIEBLHKJGL
				});
			}
		}
	}

	public List<uint> NDMPBICLBCI(uint DAEFBIGCMIH, uint FMAOJIAPFAH)
	{
		LPPDEBKHGMP();
		if (HEHDHPJHILO.TryGetValue(DAEFBIGCMIH, out var value) && value.TryGetValue(FMAOJIAPFAH, out var value2))
		{
			return value2;
		}
		return null;
	}

	public HFMAAHBEEMP JJJJKGMMKLN(uint DHIALHLNLFH)
	{
		foreach (HFMAAHBEEMP item in GFHMCAPENCP)
		{
			if (item.GICFPAGICGE == DHIALHLNLFH)
			{
				return item;
			}
		}
		HFMAAHBEEMP hFMAAHBEEMP = new HFMAAHBEEMP
		{
			GICFPAGICGE = DHIALHLNLFH
		};
		GFHMCAPENCP.Add(hFMAAHBEEMP);
		return hFMAAHBEEMP;
	}

	private unsafe void JFOMENLJJMG()
	{
		BPCMPKHGLOK.Clear();
		DALIDLPANEE dataById = LKPKEOCIFAI.EAGDPGCHIJC.GetDataById(ACOMAGONNML);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			PLNKMEBFFJG dataById2 = LKPKEOCIFAI.PBPHPICAKIO.GetDataById(item);
			BGLFKCHOBNP bGLFKCHOBNP = new BGLFKCHOBNP
			{
				PAPNJOHELJJ = dataById2.IHCHOJFOAAJ,
				LOFOELMBDBM = dataById2.LOFOELMBDBM.EFBNCCHMFCE,
				OONONEFFMKM = dataById2.AONOBFFFPFK,
				IBOKCCLBOHD = dataById2.BLCHODPPAEG
			};
			bGLFKCHOBNP.IAJFGBNONCO.Add(new OIFKBPHABII
			{
				PLAJOGOEFKM = dataById2.FHGHOBHELNK
			});
			BNIKMFGACHL dataById3 = LKPKEOCIFAI.PNONNGNALOK.GetDataById(item);
			if (dataById3 != null)
			{
				foreach (uint item2 in dataById3.BJHIGAPDGBP)
				{
					OOLIBLJFHCB oOLIBLJFHCB = new OOLIBLJFHCB(LKPKEOCIFAI.IGLIPDPOIAO.GetDataById(item2));
					if (oOLIBLJFHCB.PKIFBJAAECL)
					{
						bGLFKCHOBNP.BPHFDIEDIIO.Add(oOLIBLJFHCB);
					}
					else
					{
						bGLFKCHOBNP.OCEDEIMFGKC.Add(oOLIBLJFHCB);
					}
				}
			}
			foreach (KeyValuePair<uint, uint> item3 in dataById2.DNEINOAIOND)
			{
				OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item3.Key);
				if (dataById4 == null)
				{
					continue;
				}
				GPJHOIEDJGH dataById5 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById4.NLCEOGLCJCH);
				if (dataById5 != null)
				{
					if (dataById5.NAAFLGGJGPB || (long)dataById4.NLCEOGLCJCH == 333)
					{
						bGLFKCHOBNP.MCLEHHIPLCP.Add(Tuple.Create(item3.Key, item3.Value));
					}
					else
					{
						bGLFKCHOBNP.DFLOOHBBPLP.Add(Tuple.Create(item3.Key, item3.Value));
					}
				}
			}
			bGLFKCHOBNP.MCLEHHIPLCP.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
			bGLFKCHOBNP.DFLOOHBBPLP.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Invalid branch target*/;
			});
			BPCMPKHGLOK.Add(bGLFKCHOBNP);
		}
	}

	public bool PAELEOGPPFH()
	{
		return BFCNDPBKJNM(EBOAPJKHDLL.TradeDepart, AECCNIIGOJK.UnlockShopBuy);
	}

	[CompilerGenerated]
	private void LACJPAMMGKK(object BPHHALPPCME)
	{
		if (ACOMAGONNML != 0)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 41171)
			{
				PHJCIONBFBC(null);
			}
			else
			{
				Singleton<FFCPJMPJBKK>.Instance.LCAPOJKKDMC();
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	public static bool DMNLNFKPPFN(uint JCLIANGLPBP)
	{
		if (JCLIANGLPBP == 0)
		{
			return true;
		}
		uint num = HNMIJFMKPCO(JCLIANGLPBP);
		if (num == 0)
		{
			return false;
		}
		return Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(335u, num);
	}

	private bool NPNHLABIIIJ(AIGIEGOJEOJ IHIJNGMLPPK, IIMIJKPMDCF NFJKOGCIEFC, int MFKPKHGPOCK)
	{
		for (int i = 0; i < IHIJNGMLPPK.GBNDMKJBCKO.Count; i++)
		{
			JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = IHIJNGMLPPK.GBNDMKJBCKO[i];
			if (iCMJFEEAAKK.KHCFIGIJBHG != null && iCMJFEEAAKK.KHCFIGIJBHG.NLCEOGLCJCH == NFJKOGCIEFC && iCMJFEEAAKK.KHCFIGIJBHG.DMPHBCMIKDG == (uint)MFKPKHGPOCK && iCMJFEEAAKK.KHCFIGIJBHG.BBIPLPPPFFN != null)
			{
				return true;
			}
		}
		return false;
	}

	public RepeatedField<JIBNNNKHFIB> IHECJPBOJHC(RepeatedField<uint> CDIPFANGEPI)
	{
		RepeatedField<JIBNNNKHFIB> repeatedField = new RepeatedField<JIBNNNKHFIB>();
		foreach (JIBNNNKHFIB item in HPEGFJANGJD)
		{
			if (item != null && item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.DGCLFFFHGPI() != null && CDIPFANGEPI.Contains((uint)item.BBIPLPPPFFN.DGCLFFFHGPI().PAPJDGEPNMB))
			{
				repeatedField.Add(item);
			}
		}
		return repeatedField;
	}

	public int GBEMDACKKKO(int MDCAKFABPFM)
	{
		return BEGHBAMPLDM(AECCNIIGOJK.DismantleEquipQuality, MDCAKFABPFM);
	}

	public int DBDIECLFJLL(uint FKJJGPHLCDO)
	{
		int num = KEENIBCKMPG(AECCNIIGOJK.Yield);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 5 && dataById4.BLBAOLKJKLI == FKJJGPHLCDO)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	public static bool GPNOPFPDLFD(uint EICKOKPLAJM)
	{
		if (!MIJALFNJPFD(EICKOKPLAJM))
		{
			return false;
		}
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		PPGOHCILCML pPGOHCILCML = CGNBCNILFLP(dataById.CIABAKDFDMN, dataById.BMEIDPOBFAE + 1);
		if (pPGOHCILCML == null)
		{
			return false;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP < pPGOHCILCML.LAMPLBOGMBP)
		{
			return false;
		}
		return PPAMCKIGPKN(EICKOKPLAJM);
	}

	public bool KHMMCCGIBNB(AIGIEGOJEOJ IHIJNGMLPPK, uint IINNBMKKPKE, HJIDLMLOJGF IHGGHEGNJIJ, uint JAJJKBFPKMG, HJIDLMLOJGF DIHACOOEGDL, uint KLAHFONPIEI = 0u, uint CMIEGBLGPPE = 0u, ulong MFKACECIIND = 0uL, ulong IPIFFJOOBBO = 0uL)
	{
		if (IHIJNGMLPPK == null)
		{
			LoggerHelper.Error($"交换失败，协议对象为空，{IHGGHEGNJIJ}->{DIHACOOEGDL}");
			return false;
		}
		int JFDBEBMJNEE;
		if (IHGGHEGNJIJ == HJIDLMLOJGF.ExclusiveWeapon && MFKACECIIND == 0L)
		{
			MFKACECIIND = EBHGMHPHHAE(KLAHFONPIEI, out JFDBEBMJNEE)?.MEGFONCMLPG ?? 0;
		}
		if (DIHACOOEGDL == HJIDLMLOJGF.ExclusiveWeapon && IPIFFJOOBBO == 0L)
		{
			IPIFFJOOBBO = EBHGMHPHHAE(CMIEGBLGPPE, out JFDBEBMJNEE)?.MEGFONCMLPG ?? 0;
		}
		NJEDNGHNLKB nJEDNGHNLKB = null;
		if (FDIDAOBCPIN.ContainsKey(IHGGHEGNJIJ))
		{
			nJEDNGHNLKB = ICPKJLLPABA(IHIJNGMLPPK, FDIDAOBCPIN.get_Item(IHGGHEGNJIJ), IINNBMKKPKE);
		}
		if (nJEDNGHNLKB == null)
		{
			nJEDNGHNLKB = LBHFJAEFBBA(IHGGHEGNJIJ, IINNBMKKPKE, KLAHFONPIEI, out var _, MFKACECIIND);
		}
		if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
		{
			LoggerHelper.Error($"交换失败，源格子没有物品，类型 {IHGGHEGNJIJ} 索引 {IINNBMKKPKE}");
			return false;
		}
		BMPCFFFHKGM.KALNDCABCFF(DIHACOOEGDL, (int)JAJJKBFPKMG);
		if (!FDIDAOBCPIN.ContainsKey(IHGGHEGNJIJ) || !FDIDAOBCPIN.ContainsKey(DIHACOOEGDL))
		{
			LoggerHelper.Error($"交换失败，未找到物品类型 {IHGGHEGNJIJ}->{DIHACOOEGDL} 对应的协议类型");
			return false;
		}
		NJEDNGHNLKB nJEDNGHNLKB2 = LBHFJAEFBBA(DIHACOOEGDL, JAJJKBFPKMG, CMIEGBLGPPE, out var _, IPIFFJOOBBO);
		nJEDNGHNLKB = new NJEDNGHNLKB(nJEDNGHNLKB);
		if (nJEDNGHNLKB2 != null)
		{
			nJEDNGHNLKB2 = new NJEDNGHNLKB(nJEDNGHNLKB2);
		}
		int num = (int)nJEDNGHNLKB.BBNIHFNPDFO().EMEGDAPLNAB;
		if (DIHACOOEGDL == HJIDLMLOJGF.WeaponBullet)
		{
			num = LODPIPDAJLE(CMIEGBLGPPE);
		}
		int count = IHIJNGMLPPK.GBNDMKJBCKO.Count;
		if (nJEDNGHNLKB2 != null && nJEDNGHNLKB.LPPNHNIELOA == nJEDNGHNLKB2.LPPNHNIELOA && num > 1)
		{
			if (nJEDNGHNLKB2.PLOJGEPEHHL >= num)
			{
				return true;
			}
			int num2 = Mathf.Min(num - nJEDNGHNLKB2.PLOJGEPEHHL, nJEDNGHNLKB.PLOJGEPEHHL);
			nJEDNGHNLKB.PLOJGEPEHHL -= num2;
			if (nJEDNGHNLKB.PLOJGEPEHHL == 0)
			{
				nJEDNGHNLKB = null;
			}
			nJEDNGHNLKB2.PLOJGEPEHHL += num2;
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = FDIDAOBCPIN.get_Item(IHGGHEGNJIJ),
				BJHIGAPDGBP = KLAHFONPIEI,
				DMPHBCMIKDG = IINNBMKKPKE,
				BBIPLPPPFFN = nJEDNGHNLKB
			};
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH2 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = FDIDAOBCPIN.get_Item(DIHACOOEGDL),
				BJHIGAPDGBP = CMIEGBLGPPE,
				DMPHBCMIKDG = JAJJKBFPKMG,
				BBIPLPPPFFN = nJEDNGHNLKB2
			};
			IHIJNGMLPPK.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
			{
				JIGEFNHJBBE = iMBDBDFDNLH,
				KHCFIGIJBHG = iMBDBDFDNLH2
			});
		}
		else if (DIHACOOEGDL == HJIDLMLOJGF.WeaponBullet)
		{
			nJEDNGHNLKB2 = new NJEDNGHNLKB();
			nJEDNGHNLKB2.LPPNHNIELOA = nJEDNGHNLKB.LPPNHNIELOA;
			nJEDNGHNLKB2.PLOJGEPEHHL = Mathf.Min(num, nJEDNGHNLKB.PLOJGEPEHHL);
			nJEDNGHNLKB2.MEGFONCMLPG = nJEDNGHNLKB.MEGFONCMLPG;
			nJEDNGHNLKB.MEGFONCMLPG = 0uL;
			nJEDNGHNLKB.PLOJGEPEHHL -= num;
			if (nJEDNGHNLKB.PLOJGEPEHHL <= 0)
			{
				nJEDNGHNLKB = null;
			}
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH3 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = FDIDAOBCPIN.get_Item(IHGGHEGNJIJ),
				BJHIGAPDGBP = KLAHFONPIEI,
				DMPHBCMIKDG = IINNBMKKPKE,
				BBIPLPPPFFN = nJEDNGHNLKB
			};
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA iMBDBDFDNLH4 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = FDIDAOBCPIN.get_Item(DIHACOOEGDL),
				BJHIGAPDGBP = CMIEGBLGPPE,
				DMPHBCMIKDG = JAJJKBFPKMG,
				BBIPLPPPFFN = nJEDNGHNLKB2
			};
			IHIJNGMLPPK.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
			{
				JIGEFNHJBBE = iMBDBDFDNLH3,
				KHCFIGIJBHG = iMBDBDFDNLH4
			});
		}
		else
		{
			if (DIHACOOEGDL == HJIDLMLOJGF.Fast)
			{
				NJEDNGHNLKB nJEDNGHNLKB3 = nJEDNGHNLKB;
				NJEDNGHNLKB nJEDNGHNLKB4 = nJEDNGHNLKB2;
				nJEDNGHNLKB2 = nJEDNGHNLKB3;
				nJEDNGHNLKB = nJEDNGHNLKB4;
			}
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = FDIDAOBCPIN.get_Item(IHGGHEGNJIJ),
				BJHIGAPDGBP = KLAHFONPIEI,
				DMPHBCMIKDG = IINNBMKKPKE,
				BBIPLPPPFFN = ((nJEDNGHNLKB2 == null || nJEDNGHNLKB2.MEGFONCMLPG != 0) ? nJEDNGHNLKB2 : null)
			};
			JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA nHLDMJHKJBA2 = new JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA
			{
				NLCEOGLCJCH = FDIDAOBCPIN.get_Item(DIHACOOEGDL),
				BJHIGAPDGBP = CMIEGBLGPPE,
				DMPHBCMIKDG = JAJJKBFPKMG,
				BBIPLPPPFFN = ((nJEDNGHNLKB == null || nJEDNGHNLKB.MEGFONCMLPG != 0) ? nJEDNGHNLKB : null)
			};
			if (IHGGHEGNJIJ == HJIDLMLOJGF.ExclusiveWeapon || DIHACOOEGDL == HJIDLMLOJGF.ExclusiveWeapon)
			{
				nHLDMJHKJBA.BBIPLPPPFFN = nJEDNGHNLKB2;
				nHLDMJHKJBA2.BBIPLPPPFFN = nJEDNGHNLKB;
			}
			IHIJNGMLPPK.GBNDMKJBCKO.Add(new JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK
			{
				JIGEFNHJBBE = nHLDMJHKJBA,
				KHCFIGIJBHG = nHLDMJHKJBA2
			});
		}
		for (int i = count; i < IHIJNGMLPPK.GBNDMKJBCKO.Count; i++)
		{
			JMHJIGNADOP.FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = IHIJNGMLPPK.GBNDMKJBCKO[i];
			if (IHGGHEGNJIJ == HJIDLMLOJGF.ExclusiveWeapon)
			{
				iCMJFEEAAKK.JIGEFNHJBBE.ALPBFMIOKNP = MFKACECIIND;
			}
			if (DIHACOOEGDL == HJIDLMLOJGF.ExclusiveWeapon)
			{
				iCMJFEEAAKK.KHCFIGIJBHG.ALPBFMIOKNP = IPIFFJOOBBO;
			}
		}
		return true;
	}

	private void IKIPGFFCCAC(KOICACENBEC BPNAMLNEDMJ)
	{
	}

	public bool KHJMCCNEHPD(HJIDLMLOJGF PAPJDGEPNMB, int PCLAANFNHBN)
	{
		return PAPJDGEPNMB switch
		{
			HJIDLMLOJGF.Repo => PJAMEOLNECJ(PCLAANFNHBN), 
			HJIDLMLOJGF.Bag => PPAFKLKMNNL(PCLAANFNHBN), 
			HJIDLMLOJGF.Safe => HFHDPCGJOLH(PCLAANFNHBN), 
			HJIDLMLOJGF.Season => KLOCHIDFHFA(PCLAANFNHBN), 
			HJIDLMLOJGF.AttachmentRepo => OFGIPMJDEMI(PCLAANFNHBN), 
			HJIDLMLOJGF.Fast => HDNNKIIMNBP(PCLAANFNHBN), 
			_ => false, 
		};
	}

	public int JHGMGIMELIM(ulong FJLPDJOIEAI)
	{
		for (int i = 0; i < BIJLBGOACGE.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = BIJLBGOACGE[i].BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.MEGFONCMLPG == FJLPDJOIEAI)
			{
				return i;
			}
		}
		return -1;
	}

	private void NHIKFHDJFLP()
	{
		if (KPFHANBKGAI != null)
		{
			return;
		}
		KPFHANBKGAI = new Dictionary<uint, uint>();
		LKPKEOCIFAI.KKKBDMEEBAJ.ForcePreLoadAll();
		List<LFDFIFBFDOJ> list = LKPKEOCIFAI.KKKBDMEEBAJ.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			LFDFIFBFDOJ lFDFIFBFDOJ = list.get_Item(i);
			if (lFDFIFBFDOJ == null || lFDFIFBFDOJ.DFALODJPFCH != 3 || lFDFIFBFDOJ.BJDMOALHPPO == null)
			{
				continue;
			}
			for (int j = 0; j < lFDFIFBFDOJ.BJDMOALHPPO.Count; j++)
			{
				uint num = CIBODAIAOBD(lFDFIFBFDOJ, j);
				if (num != 0)
				{
					KPFHANBKGAI.set_Item(num, lFDFIFBFDOJ.LCBPLJMNEAE);
				}
			}
		}
	}

	public void GGNAHOIANCI(uint AIHEPMBNIJA, uint MFKPKHGPOCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GGNAHOIANCI(new Dictionary<uint, List<uint>> { 
		{
			AIHEPMBNIJA,
			new List<uint> { MFKPKHGPOCK }
		} }, JJKNCOLEFOO);
	}

	public uint GDHBEAKCFOL(uint DHIALHLNLFH, uint BAPKAPHGAGH)
	{
		JJJJKGMMKLN(DHIALHLNLFH).CFKPKJKGIBH.TryGetValue(BAPKAPHGAGH, out var value);
		return value;
	}

	public int NDOANJGCHHI(uint FKJJGPHLCDO)
	{
		FINNKCHDOKA dataById = LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(FKJJGPHLCDO, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		if (!AIDIJDOBGIH(FKJJGPHLCDO))
		{
			return 0;
		}
		int num = (int)dataById.ALKPMKDPIGE;
		HCOGKGGKCIM dataById2 = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById3 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById2.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById3 == null || dataById3.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById3.GFGAGCCCFNG);
			if (dataById3.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById4 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById3.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById4 == null || dataById4.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById4.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById5 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById4.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById5 != null && dataById5.BLKGMOMMADI == 2 && dataById5.BLBAOLKJKLI == FKJJGPHLCDO)
				{
					num += dataById5.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	public long ENOEFHFPBPA(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || HAFEHMPMHAA == null)
		{
			return 0L;
		}
		if (!HAFEHMPMHAA.TryGetValue(EICKOKPLAJM, out var value) || value == null)
		{
			return 0L;
		}
		return value.INMGBMFGAOF;
	}

	public void BPDFIIHCEOA()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("ESEndgameUnlockViewed", 1);
	}

	public int PNKKOOECFOC(uint FKJJGPHLCDO)
	{
		int num = KEENIBCKMPG(AECCNIIGOJK.CraftSpeed);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 3 && dataById4.BLBAOLKJKLI == FKJJGPHLCDO)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	public void MOMHEEOGFPE(uint INBEPFFJIJG, bool IJHECKOLGMO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AMONOMMLEJI aMONOMMLEJI = LABKOPFMKLN;
		if (aMONOMMLEJI != null)
		{
			uint num = (IJHECKOLGMO ? aMONOMMLEJI.GADMGIBMMOA : aMONOMMLEJI.EBBEGHBFHKI);
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
			if (dataById != null)
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(num, dataById.IAFBGHFNOMM, INBEPFFJIJG, null, JJKNCOLEFOO);
			}
		}
	}

	public bool APCIJDBBNPL()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("ESEndgameUnlockViewed") == 1;
	}

	public bool ABBJGIEOBAC(uint DHIALHLNLFH)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("ESOutsideMapHardViewed_{0}", DHIALHLNLFH) == 1;
	}

	public uint IJFIOIGKJII(uint DHIALHLNLFH)
	{
		uint num = 0u;
		foreach (GFPGADKMNJM item in LKPKEOCIFAI.HIDHLEPJIGK.GetList())
		{
			num += GDHBEAKCFOL(DHIALHLNLFH, item.IHCHOJFOAAJ);
		}
		return num;
	}

	public static string LEOLMKJOLIN(uint LMPKNNDBFFF)
	{
		uint num = LMPKNNDBFFF / 3600;
		uint num2 = LMPKNNDBFFF % 3600 / 60;
		return $"{num:D2}:{num2:D2}";
	}

	public uint PIOHALLEBPM(uint GPOJNFLOMPO)
	{
		if (GPOJNFLOMPO == 0)
		{
			return LKPKEOCIFAI.PBKDJDIEMAG.PCMMOEJPPCC;
		}
		return LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(GPOJNFLOMPO)?.GAAMDLMPNJA ?? 0;
	}

	public static bool HHDKILJEIHN(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0 || Singleton<MHJIIPMGNOD>.Instance == null)
		{
			return false;
		}
		int num = (Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM) ? NLFJOMJLAKP() : ICBGDMFOPCH());
		for (int i = 0; i < num; i++)
		{
			if (CIECHCFBJJM(EICKOKPLAJM, i))
			{
				return true;
			}
		}
		return false;
	}

	public int JINCIAMEFLL()
	{
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC[0];
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
		if (dataById == null)
		{
			return 0;
		}
		MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.ABPPMKJLBDD);
		return OMPHPKNLEAE(nJEDNGHNLKB, 3013, dataById2.IBCKNHDOMOB[3013]);
	}

	public bool JJMPEJPHEAC(uint DHIALHLNLFH)
	{
		string MOCNOCHBIGD;
		return JJMPEJPHEAC(DHIALHLNLFH, out MOCNOCHBIGD);
	}

	public void FDHIKLLIHJB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovAtlas))
		{
			IJOIBMPEBBD dKMPBDOFJNA = new IJOIBMPEBBD();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
		else
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
	}

	public void HMKGLBHGAGP(uint DEGGDILNMHF)
	{
		MKBFNLJLDMB dataById = LKPKEOCIFAI.OCDJGEHEFAB.GetDataById(DEGGDILNMHF);
		ODHCFMIKDAH oDHCFMIKDAH = new ODHCFMIKDAH();
		oDHCFMIKDAH.EOODMNGPLBG = dataById.PAPJDGEPNMB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oDHCFMIKDAH);
	}

	private static void OHMMOCMKKKK(uint LLOIBMFGLAE)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LLOIBMFGLAE, ignoreEmpty: true);
		if (dataById != null)
		{
			string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2012013), dataById.LOFOELMBDBM.EFBNCCHMFCE);
			BMPCFFFHKGM.ACMHJPFHBAC(BMPCFFFHKGM.GPEFLADAKEG.NormalText, text);
			PDOCNHDPILG.DBMKKEFBMDF(text);
		}
	}

	public static PPGOHCILCML CGNBCNILFLP(uint EKAICMDIJDF, uint CJMOHNKPPKA)
	{
		NHMAOOLKLMK dataById = LKPKEOCIFAI.OHPJOJFJNIA.GetDataById(EKAICMDIJDF, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			PPGOHCILCML dataById2 = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.BMEIDPOBFAE == CJMOHNKPPKA)
			{
				return dataById2;
			}
		}
		return null;
	}

	public void EKKMKFIDOHG(uint GLMHFKJLMDP, uint CLEJHENANDK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (GLMHFKJLMDP != 0 && CLEJHENANDK != 0)
		{
			AHIDLDIJBNE dKMPBDOFJNA = new AHIDLDIJBNE
			{
				OMPKIALFHKL = GLMHFKJLMDP,
				HBOMEDFIFIM = CLEJHENANDK
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	private void KBADIFGHFIC()
	{
		List<NJCKIIOFOJA> iOFIKJEOKMP = IOFIKJEOKMP;
		for (int i = 0; i < iOFIKJEOKMP.Count; i++)
		{
			if (DAKEFFBFGDH >= iOFIKJEOKMP.get_Item(i).FFJNBOFAEKN)
			{
				iOFIKJEOKMP.get_Item(i).DCNCKLOKFJM = PNJFNFMIEAA.Received;
			}
			else if (GAHJAKLAMEO >= iOFIKJEOKMP.get_Item(i).FFJNBOFAEKN)
			{
				iOFIKJEOKMP.get_Item(i).DCNCKLOKFJM = PNJFNFMIEAA.CanReceive;
			}
			else
			{
				iOFIKJEOKMP.get_Item(i).DCNCKLOKFJM = PNJFNFMIEAA.NotComplete;
			}
		}
	}

	private static void OBBNLKFKPIH(ref double FCBBILOONDD)
	{
		int num = ((Singleton<MHJIIPMGNOD>.Instance != null) ? Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM(OBPBFIJDEHI.RepairDurabilityLossReduce) : 0);
		if (num > 0)
		{
			FCBBILOONDD *= (double)num / 1000.0;
		}
	}

	public void KPHOFOBKEFJ(uint ACOMAGONNML, IDFNHLFDEMO CNIAKPFKFJF, uint DLKLLFNPLPL)
	{
		ESEndgameSeasonLocalState eSEndgameSeasonLocalState = GAHCALHCGHH(ACOMAGONNML);
		ESEndgameDifficultyLocalState eSEndgameDifficultyLocalState = HGAFJLIFGPD(eSEndgameSeasonLocalState, CNIAKPFKFJF);
		if (eSEndgameDifficultyLocalState == null)
		{
			eSEndgameDifficultyLocalState = new ESEndgameDifficultyLocalState
			{
				Difficulty = (int)CNIAKPFKFJF
			};
			eSEndgameSeasonLocalState.DifficultyStates.Add(eSEndgameDifficultyLocalState);
		}
		eSEndgameDifficultyLocalState.LastActionId = DLKLLFNPLPL;
		ANDKGFIBEDP(eSEndgameSeasonLocalState);
	}

	public void NJNHGKEHLKD(BEEAOCNEDAG IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK?.KFADGNCMBGM == null)
		{
			return;
		}
		if (MBCOBLOPKFF == null)
		{
			MBCOBLOPKFF = new EJAIBCHNOLL();
		}
		foreach (KeyValuePair<uint, HHLBNDOKNHB.GBJNJMKBLKK.PKGHAMPOGAJ> item in IHIJNGMLPPK.KFADGNCMBGM.JIELACDLNAL)
		{
			uint key = item.Key;
			if (!MBCOBLOPKFF.ILJDJBABADG.ContainsKey(key))
			{
				continue;
			}
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = MBCOBLOPKFF.ILJDJBABADG[key];
			if (item.Value == null)
			{
				continue;
			}
			foreach (uint item2 in item.Value.DMPHBCMIKDG)
			{
				if (item2 < lENOPOHNOGD.CGEIPFNNNGC.Count)
				{
					lENOPOHNOGD.CGEIPFNNNGC[(int)item2] = new EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG();
				}
			}
		}
		LPBMJHFBMLO();
	}

	public void JDHBLKGAENH(uint AIHEPMBNIJA, uint MFKPKHGPOCK, uint PCGGPJCJDNJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD != null && MFKPKHGPOCK < lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
			if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bJOFKALNDIG.OLHCEDOOEKK)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
				return;
			}
		}
		IEFHHKKHKGA dKMPBDOFJNA = new IEFHHKKHKGA
		{
			BLMGEAEGHLC = AIHEPMBNIJA,
			DMPHBCMIKDG = MFKPKHGPOCK,
			ANDJIDGGKCO = PCGGPJCJDNJ
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void NKACLGCOPKD(IDFNHLFDEMO CNIAKPFKFJF)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("ESEndgameLastDifficulty", (int)CNIAKPFKFJF);
	}

	public void EMMECKFFDGK(uint GLMHFKJLMDP, ulong EBPECFDFKJL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		INFBLPJJBME dKMPBDOFJNA = new INFBLPJJBME
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			JGOJNADJAOO = EBPECFDFKJL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private int ENDJBAMKCEK(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!GOKHBIEJLKM())
		{
			return 0;
		}
		return 1;
	}

	public bool HOKCELLBIOB(List<LFIOCCOEFEO> OEJEPAACCLK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		COAPKGIKEBF CS_0024_003C_003E8__locals7 = new COAPKGIKEBF();
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		if (OEJEPAACCLK == null || OEJEPAACCLK.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < OEJEPAACCLK.Count; i++)
		{
			LFIOCCOEFEO lFIOCCOEFEO = OEJEPAACCLK.get_Item(i);
			if (lFIOCCOEFEO.PJANDAKLMFD != 0 && lFIOCCOEFEO.PLOJGEPEHHL != 0)
			{
				lFIOCCOEFEO.PLOJGEPEHHL = HMPDJKAFNBM(lFIOCCOEFEO.PJANDAKLMFD, lFIOCCOEFEO.PLOJGEPEHHL);
				if (lFIOCCOEFEO.PLOJGEPEHHL == 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005056));
					return false;
				}
			}
		}
		CS_0024_003C_003E8__locals7.remain = 0;
		for (int j = 0; j < OEJEPAACCLK.Count; j++)
		{
			LFIOCCOEFEO lFIOCCOEFEO2 = OEJEPAACCLK.get_Item(j);
			if (lFIOCCOEFEO2.PJANDAKLMFD == 0 || lFIOCCOEFEO2.PLOJGEPEHHL == 0)
			{
				continue;
			}
			CS_0024_003C_003E8__locals7.remain++;
			AECJGEGPCJB(lFIOCCOEFEO2.PJANDAKLMFD, lFIOCCOEFEO2.PLOJGEPEHHL, lFIOCCOEFEO2.BLMGEAEGHLC, lFIOCCOEFEO2.DMPHBCMIKDG, (int ret) =>
			{
				CS_0024_003C_003E8__locals7.remain--;
				if (CS_0024_003C_003E8__locals7.remain <= 0)
				{
					CS_0024_003C_003E8__locals7.callback?.Invoke(ret);
				}
			});
		}
		if (CS_0024_003C_003E8__locals7.remain == 0)
		{
			return false;
		}
		return true;
	}

	public static string GIPBLBPMDGA(uint LMPKNNDBFFF)
	{
		uint num = LMPKNNDBFFF / 3600;
		uint num2 = LMPKNNDBFFF % 3600 / 60;
		uint num3 = LMPKNNDBFFF % 60;
		return $"{num:D2}:{num2:D2}:{num3:D2}";
	}

	public List<MPHIDDEJKGE> KNHKOEKDCBI()
	{
		List<MPHIDDEJKGE> list = new List<MPHIDDEJKGE>();
		for (int i = 0; i < LKPKEOCIFAI.CLDMPGPPDGO.Count; i++)
		{
			ILFGMIDOFMI dataByIndex = LKPKEOCIFAI.CLDMPGPPDGO.GetDataByIndex(i);
			if (dataByIndex != null)
			{
				list.Add(new MPHIDDEJKGE
				{
					DDNHJMHGBNL = dataByIndex.HBKGOOCHOOC,
					DEKOOBFMHFD = dataByIndex.HBFIKJJPAHL,
					DDBGCAIMJOJ = (dataByIndex.JJOBIFGBEMI?.EFBNCCHMFCE ?? string.Empty),
					GPCAEFFCAME = dataByIndex.HJANMMINPGN
				});
			}
		}
		list.Sort((MPHIDDEJKGE left, MPHIDDEJKGE right) => left.DEKOOBFMHFD.CompareTo(right.DEKOOBFMHFD));
		return list;
	}

	public int OKHHEJOOBPL(uint AIHEPMBNIJA)
	{
		int num = KEENIBCKMPG(AECCNIIGOJK.AllProductCraftSpeed);
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.JJDBINEHHEK == 0)
			{
				continue;
			}
			uint num2 = AKHNMLFBABO(dataById2.GFGAGCCCFNG);
			if (dataById2.JJDBINEHHEK > num2)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == 4 && dataById4.BLBAOLKJKLI == AIHEPMBNIJA)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	private int BHPAKCJGNJM(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		for (int i = 1; i <= 5; i++)
		{
			if (PDJCJKCBEOC.MAEJABEIJJM((uint)i))
			{
				num++;
			}
		}
		if (FJBLAIHPLAM())
		{
			num++;
		}
		if (HJPBNGGMFPG())
		{
			num++;
		}
		if (FPNNAOADHGL())
		{
			num++;
		}
		return num;
	}

	private uint FMCLGMHBNGJ(GDFEHAAFFIP.JLADLNFPNMA PAPJDGEPNMB, uint PAPNJOHELJJ)
	{
		uint num = 0u;
		foreach (GDFEHAAFFIP item in Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH)
		{
			if (item.NLCEOGLCJCH != PAPJDGEPNMB || (!item.GJHJEKPILND() && item.BFNMHCFDELN != GDFEHAAFFIP.OALJIMKFGNN.InProgress))
			{
				continue;
			}
			bool flag = true;
			foreach (HGMFEIEDOKA item2 in item.LJAGHNDEDCH)
			{
				if (!item2.ANCLLGMIGPE() && item2.HNOBDDMAMNP.BKKAPDGPHJN == PAPNJOHELJJ)
				{
					num++;
				}
				if (!item2.ANCLLGMIGPE())
				{
					flag = false;
				}
			}
			if (!flag)
			{
				continue;
			}
			int num2 = int.MaxValue;
			foreach (HGMFEIEDOKA item3 in item.BFANOJMOAPK)
			{
				if (item3.MLCNICPDMMA > num2)
				{
					break;
				}
				if (!item3.ANCLLGMIGPE() && item3.HNOBDDMAMNP.BKKAPDGPHJN == PAPNJOHELJJ)
				{
					num++;
				}
				if (!item3.ANCLLGMIGPE())
				{
					num2 = item3.MLCNICPDMMA;
				}
			}
		}
		return num;
	}

	private void OJEIHFMHNKL(IIMIJKPMDCF NMPOIDPIJLB, HOPJKOJOIEB PKLKEAKBAFM)
	{
		if (PKLKEAKBAFM != null)
		{
			switch (NMPOIDPIJLB)
			{
			case IIMIJKPMDCF.PlayerBag:
				DBHFPEFLLHG = PKLKEAKBAFM.CGEIPFNNNGC;
				break;
			case IIMIJKPMDCF.PlayerStorage:
				HPEGFJANGJD = PKLKEAKBAFM.CGEIPFNNNGC;
				break;
			case IIMIJKPMDCF.PlayerLockBag:
				BIJLBGOACGE = PKLKEAKBAFM.CGEIPFNNNGC;
				break;
			case IIMIJKPMDCF.SeasonRepository:
				CMDEEDLMOKE = PKLKEAKBAFM.CGEIPFNNNGC;
				break;
			case IIMIJKPMDCF.PlayerAttachmentStorage:
				BHKAGMELBKC = PKLKEAKBAFM.CGEIPFNNNGC;
				break;
			}
		}
	}

	public bool JEPFKIDAJAB(BGLFKCHOBNP FGFDEEDIBAO)
	{
		if (FGFDEEDIBAO == null)
		{
			return false;
		}
		if (FGFDEEDIBAO.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
		{
			return true;
		}
		foreach (OOLIBLJFHCB item in FGFDEEDIBAO.BPHFDIEDIIO)
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		foreach (OOLIBLJFHCB item2 in FGFDEEDIBAO.OCEDEIMFGKC)
		{
			if (item2.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	private void EJFOGFCEPEA(FPKKDJBNLOE BPNAMLNEDMJ)
	{
		KKODEPNADAE = BPNAMLNEDMJ?.JAOPCPGBOCD ?? new EGPMCHJIOEE();
		BFFDDPIMCPH.Clear();
	}
}
