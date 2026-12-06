using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using Newtonsoft.Json;
using Playstation.SDKBridge;
using UnityEngine;

public class PDAFHONNGIH : Singleton<PDAFHONNGIH>
{
	[CompilerGenerated]
	private sealed class MDBONGJPKBE
	{
		public ulong uid;

		public FPMEMJGMAJF callback;

		internal void NMEKFIEFGEA()
		{
			CILKIPIMGIB dKMPBDOFJNA = new CILKIPIMGIB
			{
				EEKPIJAHOFK = uid
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, callback);
		}

		public MDBONGJPKBE()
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
	private sealed class EALLFCLKHIJ
	{
		public ulong uid;

		public bool deal;

		public FPMEMJGMAJF callback;

		public EALLFCLKHIJ()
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

		internal void IOAJGFOEPME()
		{
			CJLEDAHDJGJ dKMPBDOFJNA = new CJLEDAHDJGJ
			{
				EEKPIJAHOFK = uid,
				HHFEPPLICNN = deal
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, callback);
		}
	}

	[CompilerGenerated]
	private sealed class EJHKKDNNBLD
	{
		public JDAIIIBAGDO res;

		public EJHKKDNNBLD()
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

		internal bool KEMBLIMEGCO(RolePublicCmdData x)
		{
			return x.FMMHLGLPKKM == res.BJHIGAPDGBP;
		}
	}

	[CompilerGenerated]
	private sealed class KOHKFKBKEFO
	{
		public PDAFHONNGIH _003C_003E4__this;

		public ulong uid;

		public Action callback;

		internal void GFLFEFJEJHM()
		{
			if (!_003C_003E4__this.HBGMHKFELNF(uid))
			{
				callback?.Invoke();
			}
		}

		public KOHKFKBKEFO()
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

	private Dictionary<ulong, RolePublicCmdData> LILOPGIEALK = new Dictionary<ulong, RolePublicCmdData>();

	private List<RolePublicCmdData> KFEOKLFBPNK = new List<RolePublicCmdData>();

	private Dictionary<ulong, IMHKHKJKNML> FDBEKGKDNPM = new Dictionary<ulong, IMHKHKJKNML>();

	private string MBGIMGBDLCI = Application.persistentDataPath + "/ChatSaveDirectory/chatSaveDic";

	private Dictionary<ulong, string> GGKPNLILCHN = new Dictionary<ulong, string>();

	private uint MJJEBALPGKB;

	private uint CJOPIBDJGDB;

	private uint NBGHOHAAPPD;

	private bool CIHJDMAFLMB;

	public long CFOIBMABPBN;

	private bool GBILFBOOFIH;

	public static readonly int HPCFMDOFCAN = 300;

	private List<RolePublicCmdData> MJOEJBGJBKJ = new List<RolePublicCmdData>();

	private HashSet<ulong> CBHKCFOBDJO = new HashSet<ulong>();

	private HashSet<ulong> BGGHCMEHCDH = new HashSet<ulong>();

	private RolePublicCmdData LEFPGFNNHEK;

	private OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD KKIGOFOKMCE;

	public Dictionary<ulong, Dictionary<(uint, uint), CEAEFDODDFO>> HBPDHGLHDEB = new Dictionary<ulong, Dictionary<(uint, uint), CEAEFDODDFO>>();

	public Dictionary<ulong, long> PKIHEDIEOBN = new Dictionary<ulong, long>();

	public List<RolePublicCmdData> CNAHBKLIKJN
	{
		get
		{
			List<RolePublicCmdData> list = new List<RolePublicCmdData>();
			foreach (RolePublicCmdData item in KFEOKLFBPNK)
			{
				if (!GJKJMMODDDK(item.FMMHLGLPKKM))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public uint AIDDBICJOLL => MJJEBALPGKB;

	public uint EMIMDEMAGFC => CJOPIBDJGDB;

	public bool NPLBILNJJGI => CIHJDMAFLMB;

	public List<RolePublicCmdData> BBADABAHFIK
	{
		get
		{
			List<RolePublicCmdData> list = new List<RolePublicCmdData>();
			foreach (RolePublicCmdData item in MJOEJBGJBKJ)
			{
				if (KBEBLHEANKM.JMCMDBIOGOP())
				{
					if (HBGMHKFELNF(item.FMMHLGLPKKM, KHGIGPAOPDF: false))
					{
						continue;
					}
					if (PlaystationSDKBridge.IMEHFOJFKKB.DMMNFHPBLFB == PlaystationSDKBridge.CIGDAPFDIIF.Failed || !GBILFBOOFIH || !Singleton<CFJIDOGOJDE>.Instance.DOLAKHIFEFI)
					{
						if (item.IICAHBOKHMA)
						{
							list.Add(item);
						}
					}
					else if (!GJKJMMODDDK(item.FMMHLGLPKKM))
					{
						list.Add(item);
					}
				}
				else if (!GJKJMMODDDK(item.FMMHLGLPKKM))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD APEFOGHMJJG => KKIGOFOKMCE;

	public int CMMAHDKKNMI
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
			{
				if (item.Value.GDNMDEGNDEK)
				{
					num++;
				}
			}
			return num;
		}
	}

	private void IHLHDNAJBLH(AALLEKMBHIK DCAPJGFNDFA)
	{
		KFEOKLFBPNK.Clear();
		foreach (CAEGLBFAMDG item2 in DCAPJGFNDFA.KKBPJCNCIOH)
		{
			RolePublicCmdData item = new RolePublicCmdData(item2, 0L);
			KFEOKLFBPNK.Add(item);
		}
		PDCNBKLPHGM();
		KOAGDNIMJKF();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/SocialHub", PEMPKIHFMBL);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Guild/ChatEntryInGuild", BJPEKLCCDGF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MAPJBDJLACE>(AFKDMDMGOAJ.MsgScFriends, LBLCDFHALFN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IIIMBHCMNBI>(AFKDMDMGOAJ.MsgScFriendSettingInfo, JKAMEAGGEBE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NJBALGIONOL>(AFKDMDMGOAJ.MsgScFriendApply, KEFAKEGMFEK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AALLEKMBHIK>(AFKDMDMGOAJ.MsgScFriendApplyList, IHLHDNAJBLH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EPPNHGIOJJG>(AFKDMDMGOAJ.MsgScRefreshFriends, OFBGANOMILN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FNECDBEPICN>(AFKDMDMGOAJ.MsgScFriendRecommend, BKOMMKHBKEA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FKIHGIBOGKE>(AFKDMDMGOAJ.MsgScFriendAdd, IDCCJKFMHPK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLHHKJGIBFM>(AFKDMDMGOAJ.MsgScFriendApplicationAdd, EDAPDEFEBJE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JDAIIIBAGDO>(AFKDMDMGOAJ.MsgScFriendApplicationDel, OLKLKBHPNGG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PCKJEKMCMIK>(AFKDMDMGOAJ.MsgScFriendApproveApplication, LLCONCGHJOO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GAKAPKDEFLB>(AFKDMDMGOAJ.MsgScOtherUserBrief, LNBEBKHIJKO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JBDEAEIHEAO>(AFKDMDMGOAJ.MsgScOtherUserDisplayBoard, KODNKEMJPCP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LDNCLHPJHMK>(AFKDMDMGOAJ.MsgScFriendDelete, PLANMEOKGIM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ELMOGMLNJGP>(AFKDMDMGOAJ.MsgScFriendSetMark, KLOGFGECHHE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPFBDAHHGLH>(AFKDMDMGOAJ.MsgScGetGamePlayStatus, LJADCAPGCPF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FKEILDBMOGJ>(AFKDMDMGOAJ.MsgScAssistantDetail, JKLAHFHDDOH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CIEONBHEBHI>(AFKDMDMGOAJ.MsgScChat, IBOGCNKPECO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FBAMBFDDILG>(AFKDMDMGOAJ.MsgScChatFriendList, IBLIJNKLKGJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JIAKCMEFCOB>(AFKDMDMGOAJ.MsgScChatDetail, DIMEKHGPNGA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DLFOHPFIMEJ>(AFKDMDMGOAJ.MsgScSocialSetFriendLimit, NFOIBFPHHAO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MDALNCPBJMM>(AFKDMDMGOAJ.MsgScSocialSetMaxFriendLimit, LCIDFEAJIED);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NABJDAGLEAG>(AFKDMDMGOAJ.MsgScSocialDailyInviteTimesRefresh, EGAAAFJDCOG);
	}

	private JAHFLAFPBBB LMJEJNMMEIC(ulong FJLPDJOIEAI, int JFDBEBMJNEE)
	{
		List<string> list = new List<string> { "哈哈", "你好", "你好吗", "谢谢", "再见" };
		List<long> list2 = new List<long> { 1715439434L, 1717439434L, 1717739434L, 1717744354L, 1717744364L, 1717749434L };
		JAHFLAFPBBB jAHFLAFPBBB = new JAHFLAFPBBB
		{
			BJHIGAPDGBP = (uint)((int)FJLPDJOIEAI * 100) + JFDBEBMJNEE,
			CLMHKIKNFKA = (UnityEngine.Random.Range(0, 2) == 0),
			LCBBKGPGDGG = ((JFDBEBMJNEE == -1) ? DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() : list2.get_Item(JFDBEBMJNEE))
		};
		int num = UnityEngine.Random.Range(0, 3);
		jAHFLAFPBBB.FDGEILFLDCM = ((num == 0) ? string.Empty : list.get_Item(UnityEngine.Random.Range(0, list.Count)));
		jAHFLAFPBBB.DLAFENEMMBH = ((num == 0) ? ((uint)UnityEngine.Random.Range(5, 15)) : 0u);
		return jAHFLAFPBBB;
	}

	public void EEBAJCCAOGH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DDKJGIALMCB dKMPBDOFJNA = new DDKJGIALMCB();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public unsafe List<RolePublicCmdData> IGIGDLOGLDD(bool KPDHEALJFLN = false)
	{
		List<RolePublicCmdData> list = new List<RolePublicCmdData>();
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			list.Add(item.Value);
		}
		if (!KPDHEALJFLN)
		{
			return list.OrderByDescending((RolePublicCmdData s) => s.GDNMDEGNDEK).ThenByDescending((Func<RolePublicCmdData, bool>)((RolePublicCmdData s) =>
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			})).ThenByDescending((Func<RolePublicCmdData, long>)((RolePublicCmdData s) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}))
				.ThenBy((RolePublicCmdData s) => s.FMMHLGLPKKM)
				.ToList();
		}
		return (from s in list.Where((RolePublicCmdData s) =>
			{
				_ = -5;
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			})
			orderby s.GDNMDEGNDEK descending
			select s).ThenByDescending((Func<RolePublicCmdData, bool>)((RolePublicCmdData s) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ThenByDescending((Func<RolePublicCmdData, long>)((RolePublicCmdData s) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		})).ThenBy((RolePublicCmdData s) => s.FMMHLGLPKKM)
			.ToList();
	}

	private void IBOGCNKPECO(CIEONBHEBHI DCAPJGFNDFA)
	{
		if (FDBEKGKDNPM.ContainsKey(DCAPJGFNDFA.EEKPIJAHOFK))
		{
			FDBEKGKDNPM.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).FJLPDJOIEAI = DCAPJGFNDFA.EEKPIJAHOFK;
			FDBEKGKDNPM.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).HAILLDEDAFC(DCAPJGFNDFA.FDGEILFLDCM);
		}
		else
		{
			IMHKHKJKNML iMHKHKJKNML = new IMHKHKJKNML(new DPBKGPPDIGP
			{
				EEKPIJAHOFK = DCAPJGFNDFA.EEKPIJAHOFK
			});
			iMHKHKJKNML.FJLPDJOIEAI = DCAPJGFNDFA.EEKPIJAHOFK;
			FDBEKGKDNPM.Add(DCAPJGFNDFA.EEKPIJAHOFK, iMHKHKJKNML);
			FDBEKGKDNPM.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).HAILLDEDAFC(DCAPJGFNDFA.FDGEILFLDCM);
		}
		if (!GGKPNLILCHN.ContainsKey(DCAPJGFNDFA.EEKPIJAHOFK))
		{
			GGKPNLILCHN.Add(DCAPJGFNDFA.EEKPIJAHOFK, MBGIMGBDLCI + DCAPJGFNDFA.EEKPIJAHOFK);
		}
		if (FDBEKGKDNPM.ContainsKey(DCAPJGFNDFA.EEKPIJAHOFK))
		{
			GNKBCFKMOFE(DCAPJGFNDFA.EEKPIJAHOFK);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(250000u, DCAPJGFNDFA.EEKPIJAHOFK, DCAPJGFNDFA.FDGEILFLDCM.BJHIGAPDGBP);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Social");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Guild/ChatEntryInGuild");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/ChatNew/Friend");
	}

	private void LNBEBKHIJKO(GAKAPKDEFLB DCAPJGFNDFA)
	{
		if (!DCAPJGFNDFA.JICBBPKPFFC)
		{
			LEFPGFNNHEK = null;
		}
		else
		{
			LEFPGFNNHEK = new RolePublicCmdData(DCAPJGFNDFA.ELNACDAMPEL, 0L);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(210001u, null);
	}

	public bool PHILIMIFOPO(ulong FJLPDJOIEAI)
	{
		if (GJKJMMODDDK(FJLPDJOIEAI))
		{
			return false;
		}
		return !CBHKCFOBDJO.Contains(FJLPDJOIEAI);
	}

	public List<RolePublicCmdData> OKKOJDFINHK()
	{
		List<RolePublicCmdData> list = new List<RolePublicCmdData>();
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			list.Add(item.Value);
		}
		return (from s in list.Where((RolePublicCmdData s) =>
			{
				_ = -5;
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			})
			orderby s.GDNMDEGNDEK descending, s.PAHMNOCIJAG descending, s.FMMHLGLPKKM
			select s).ToList();
	}

	private void PDCNBKLPHGM()
	{
		HashSet<ulong> hashSet = new HashSet<ulong>();
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			if (!Singleton<CFJIDOGOJDE>.Instance.IANGCKNKCFN(item.Value.FMMHLGLPKKM) && !Singleton<CFJIDOGOJDE>.Instance.JLGBLDIJNLE(item.Value.FMMHLGLPKKM))
			{
				hashSet.Add(item.Value.FMMHLGLPKKM);
			}
		}
		foreach (RolePublicCmdData item2 in KFEOKLFBPNK)
		{
			if (!Singleton<CFJIDOGOJDE>.Instance.IANGCKNKCFN(item2.FMMHLGLPKKM) && !Singleton<CFJIDOGOJDE>.Instance.JLGBLDIJNLE(item2.FMMHLGLPKKM))
			{
				hashSet.Add(item2.FMMHLGLPKKM);
			}
		}
		Singleton<CFJIDOGOJDE>.Instance.JOOODGLFGJA(hashSet.ToList());
	}

	public void HFKEADNCEJE()
	{
		GGKPNLILCHN.Clear();
		Debug.LogWarning("地址 " + Application.persistentDataPath);
		if (!Directory.Exists(Application.persistentDataPath + "/ChatSaveDirectory"))
		{
			Directory.CreateDirectory(Application.persistentDataPath + "/ChatSaveDirectory");
		}
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			GGKPNLILCHN.Add(item.Key, $"{MBGIMGBDLCI}_{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{item.Key}");
		}
	}

	private void LBLCDFHALFN(MAPJBDJLACE DCAPJGFNDFA)
	{
		LILOPGIEALK.Clear();
		foreach (DHJNJLCNCHG value in DCAPJGFNDFA.GMIPJNKIHKE.Values)
		{
			if (value != null && value.ELNACDAMPEL != null)
			{
				RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(value.ELNACDAMPEL, 0L);
				_ = rolePublicCmdData.EAIDKDPDABO;
				if (DCAPJGFNDFA.MMPAFOKEPGG.ContainsKey(rolePublicCmdData.FMMHLGLPKKM))
				{
					rolePublicCmdData.GDNMDEGNDEK = DCAPJGFNDFA.MMPAFOKEPGG[rolePublicCmdData.FMMHLGLPKKM];
				}
				if (DCAPJGFNDFA.ANHJMBINIJB.ContainsKey(rolePublicCmdData.FMMHLGLPKKM))
				{
					rolePublicCmdData.IOAGMPDHOMG = DCAPJGFNDFA.ANHJMBINIJB[rolePublicCmdData.FMMHLGLPKKM];
				}
				LILOPGIEALK.Add(value.BJHIGAPDGBP, rolePublicCmdData);
				LILOPGIEALK.get_Item(value.BJHIGAPDGBP).GPNEDNDNELJ = value.BJHIGAPDGBP;
			}
		}
		HFKEADNCEJE();
		EEBAJCCAOGH();
		AHDKNCALDFG();
		PDCNBKLPHGM();
		KOAGDNIMJKF();
	}

	public void LJNPEEBHBEH()
	{
		JGLEFNKPDLF();
		HFKEADNCEJE();
		KFLKEMGMPPK();
		AHDKNCALDFG();
	}

	public void DMFOEKINOFG(ulong FJLPDJOIEAI, ulong CBJDHFJAMCL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KMEGEGMGDGG kMEGEGMGDGG = new KMEGEGMGDGG();
		kMEGEGMGDGG.EEKPIJAHOFK = FJLPDJOIEAI;
		PIMOMFDLNMO pIMOMFDLNMO = new PIMOMFDLNMO();
		pIMOMFDLNMO.JKGLMHDDPKA = CBJDHFJAMCL;
		kMEGEGMGDGG.OIILDDECAEB = pIMOMFDLNMO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kMEGEGMGDGG, JJKNCOLEFOO);
	}

	private void KFLKEMGMPPK()
	{
		for (uint num = 1001u; num < 1040; num++)
		{
			int num2 = UnityEngine.Random.Range(0, 7);
			if (num2 == 0)
			{
				continue;
			}
			for (int i = 0; i < num2; i++)
			{
				if (FDBEKGKDNPM.ContainsKey(num))
				{
					FDBEKGKDNPM.get_Item((ulong)num).HAILLDEDAFC(LMJEJNMMEIC(num, i));
					continue;
				}
				IMHKHKJKNML iMHKHKJKNML = new IMHKHKJKNML(new DPBKGPPDIGP
				{
					EEKPIJAHOFK = num,
					FJCKNDEFDKB = true
				});
				iMHKHKJKNML.FJLPDJOIEAI = num;
				FDBEKGKDNPM.Add(num, iMHKHKJKNML);
				FDBEKGKDNPM.get_Item((ulong)num).HAILLDEDAFC(LMJEJNMMEIC(num, i));
			}
			GNKBCFKMOFE(num);
		}
	}

	public void PCFFNMINEBI(ulong FJLPDJOIEAI)
	{
		if (FDBEKGKDNPM.ContainsKey(FJLPDJOIEAI))
		{
			FDBEKGKDNPM.get_Item(FJLPDJOIEAI).HAILLDEDAFC(LMJEJNMMEIC(FJLPDJOIEAI, -1));
		}
		else
		{
			IMHKHKJKNML iMHKHKJKNML = new IMHKHKJKNML(new DPBKGPPDIGP
			{
				EEKPIJAHOFK = FJLPDJOIEAI,
				FJCKNDEFDKB = true
			});
			iMHKHKJKNML.FJLPDJOIEAI = FJLPDJOIEAI;
			FDBEKGKDNPM.Add(FJLPDJOIEAI, iMHKHKJKNML);
			FDBEKGKDNPM.get_Item(FJLPDJOIEAI).HAILLDEDAFC(LMJEJNMMEIC(FJLPDJOIEAI, -1));
		}
		if (!GGKPNLILCHN.ContainsKey(FJLPDJOIEAI))
		{
			GGKPNLILCHN.Add(FJLPDJOIEAI, $"{MBGIMGBDLCI}_{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{FJLPDJOIEAI}");
		}
		if (FDBEKGKDNPM.ContainsKey(FJLPDJOIEAI))
		{
			GNKBCFKMOFE(FJLPDJOIEAI);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(250000u, FJLPDJOIEAI);
	}

	public bool GJKJMMODDDK(ulong FJLPDJOIEAI)
	{
		return LILOPGIEALK.ContainsKey(FJLPDJOIEAI);
	}

	public EOICOPLMKAL GGMBJMLIHEO(ulong FJLPDJOIEAI, int GLMHFKJLMDP, uint JONOLPJOCKG = 0u)
	{
		if (FJLPDJOIEAI == 0L)
		{
			return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		}
		CEAEFDODDFO cEAEFDODDFO = LBPHPCGLMPA(FJLPDJOIEAI, (uint)GLMHFKJLMDP, JONOLPJOCKG);
		if (cEAEFDODDFO != null)
		{
			EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
			eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO, FLFEPEIKMCB: true);
			return eOICOPLMKAL;
		}
		return null;
	}

	public void GLKNGEKIANE(FPMEMJGMAJF JJKNCOLEFOO = null, bool CCMPLDOODKP = false)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(23000) == 1)
		{
			JNEJEIGOGOL jNEJEIGOGOL = new JNEJEIGOGOL();
			jNEJEIGOGOL.NHBEPGONGBM = CCMPLDOODKP;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jNEJEIGOGOL, JJKNCOLEFOO);
		}
	}

	private void LLCONCGHJOO(PCKJEKMCMIK DCAPJGFNDFA)
	{
		switch (DCAPJGFNDFA.KMJFHKHIHJC)
		{
		case HIKCHJBEJBA.Pass:
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(391076));
			break;
		case HIKCHJBEJBA.SelfMax:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391077));
			break;
		case HIKCHJBEJBA.FriendMax:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391078));
			break;
		case HIKCHJBEJBA.Reject:
		case HIKCHJBEJBA.Approving:
		case HIKCHJBEJBA.Error:
			break;
		}
	}

	private void OFBGANOMILN(EPPNHGIOJJG DCAPJGFNDFA)
	{
		Dictionary<ulong, RolePublicCmdData> dictionary = new Dictionary<ulong, RolePublicCmdData>();
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			dictionary.Add(item.Key, item.Value);
		}
		LILOPGIEALK.Clear();
		foreach (DHJNJLCNCHG value in DCAPJGFNDFA.GMIPJNKIHKE.Values)
		{
			if (value != null && value.ELNACDAMPEL != null)
			{
				RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(value.ELNACDAMPEL, 0L);
				if (DCAPJGFNDFA.MMPAFOKEPGG.ContainsKey(rolePublicCmdData.FMMHLGLPKKM))
				{
					rolePublicCmdData.GDNMDEGNDEK = DCAPJGFNDFA.MMPAFOKEPGG[rolePublicCmdData.FMMHLGLPKKM];
				}
				if (DCAPJGFNDFA.ANHJMBINIJB.ContainsKey(rolePublicCmdData.FMMHLGLPKKM))
				{
					rolePublicCmdData.IOAGMPDHOMG = DCAPJGFNDFA.ANHJMBINIJB[rolePublicCmdData.FMMHLGLPKKM];
				}
				if (dictionary.ContainsKey(value.BJHIGAPDGBP))
				{
					rolePublicCmdData.PAHMNOCIJAG = dictionary.get_Item(value.BJHIGAPDGBP).PAHMNOCIJAG;
					rolePublicCmdData.NOCMOPPGCKH = dictionary.get_Item(value.BJHIGAPDGBP).NOCMOPPGCKH;
				}
				LILOPGIEALK.Add(value.BJHIGAPDGBP, rolePublicCmdData);
				LILOPGIEALK.get_Item(value.BJHIGAPDGBP).GPNEDNDNELJ = value.BJHIGAPDGBP;
			}
		}
		KOAGDNIMJKF();
	}

	private void EDAPDEFEBJE(LLHHKJGIBFM DCAPJGFNDFA)
	{
		RolePublicCmdData item = new RolePublicCmdData(DCAPJGFNDFA.AGIBHKEALKF, 0L);
		int num = LKPKEOCIFAI.NFHGNKKDPII.KGOFJFCKDPC;
		if (KFEOKLFBPNK.Count == num)
		{
			KFEOKLFBPNK.RemoveAt(0);
		}
		KFEOKLFBPNK.Add(item);
		Singleton<MessageSystemEx>.Instance.SendMessage(210007u, null);
		KOAGDNIMJKF();
	}

	public async Task<global::GCIKIDGGLHL<FJBLBPKDBBC>> MHOODLGFGDN(ulong FJLPDJOIEAI, bool ECACABAAFDJ)
	{
		if (HBGMHKFELNF(FJLPDJOIEAI))
		{
			ECACABAAFDJ = false;
		}
		global::GCIKIDGGLHL<FJBLBPKDBBC> result = await OGOCIJPIFPC.JCFDFAPAGLN<FJBLBPKDBBC, DFLCOGPLIHL>(new DFLCOGPLIHL
		{
			EEKPIJAHOFK = FJLPDJOIEAI,
			CLMHKIKNFKA = ECACABAAFDJ
		});
		if (result.FFLPOHGNOJL())
		{
			OFLEABBLEGM(FJLPDJOIEAI, ECACABAAFDJ);
		}
		return result;
	}

	public string ECPBNDKAHNG(long LMPKNNDBFFF)
	{
		if (LMPKNNDBFFF == 0L)
		{
			return string.Empty;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - LMPKNNDBFFF;
		if (num < 3600)
		{
			long num2 = ((num / 60 < 1) ? 1 : (num / 60));
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(391034), num2.ToString());
		}
		if (num < 86400)
		{
			long num3 = num / 3600;
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(391035), num3.ToString());
		}
		long num4 = num / 86400;
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(391036), num4.ToString());
	}

	public void AKHHAFHKOAA(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JMEFEKAOIEE jMEFEKAOIEE = new JMEFEKAOIEE();
		jMEFEKAOIEE.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jMEFEKAOIEE, JJKNCOLEFOO);
	}

	public uint LFNBOPJIKAK()
	{
		return (uint)KFEOKLFBPNK.Count;
	}

	public int BJPEKLCCDGF(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0004: Stack underflow*/ != (/*Error near IL_0002: Stack underflow*/ | 3))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MAPJBDJLACE>(AFKDMDMGOAJ.MsgScFriends, LBLCDFHALFN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IIIMBHCMNBI>(AFKDMDMGOAJ.MsgScFriendSettingInfo, JKAMEAGGEBE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NJBALGIONOL>(AFKDMDMGOAJ.MsgScFriendApply, KEFAKEGMFEK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AALLEKMBHIK>(AFKDMDMGOAJ.MsgScFriendApplyList, IHLHDNAJBLH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EPPNHGIOJJG>(AFKDMDMGOAJ.MsgScRefreshFriends, OFBGANOMILN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FNECDBEPICN>(AFKDMDMGOAJ.MsgScFriendRecommend, BKOMMKHBKEA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FKIHGIBOGKE>(AFKDMDMGOAJ.MsgScFriendAdd, IDCCJKFMHPK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LLHHKJGIBFM>(AFKDMDMGOAJ.MsgScFriendApplicationAdd, EDAPDEFEBJE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PCKJEKMCMIK>(AFKDMDMGOAJ.MsgScFriendApproveApplication, LLCONCGHJOO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JDAIIIBAGDO>(AFKDMDMGOAJ.MsgScFriendApplicationDel, OLKLKBHPNGG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GAKAPKDEFLB>(AFKDMDMGOAJ.MsgScOtherUserBrief, LNBEBKHIJKO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JBDEAEIHEAO>(AFKDMDMGOAJ.MsgScOtherUserDisplayBoard, KODNKEMJPCP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LDNCLHPJHMK>(AFKDMDMGOAJ.MsgScFriendDelete, PLANMEOKGIM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ELMOGMLNJGP>(AFKDMDMGOAJ.MsgScFriendSetMark, KLOGFGECHHE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LPFBDAHHGLH>(AFKDMDMGOAJ.MsgScGetGamePlayStatus, LJADCAPGCPF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FKEILDBMOGJ>(AFKDMDMGOAJ.MsgScAssistantDetail, JKLAHFHDDOH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CIEONBHEBHI>(AFKDMDMGOAJ.MsgScChat, IBOGCNKPECO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FBAMBFDDILG>(AFKDMDMGOAJ.MsgScChatFriendList, IBLIJNKLKGJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JIAKCMEFCOB>(AFKDMDMGOAJ.MsgScChatDetail, DIMEKHGPNGA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DLFOHPFIMEJ>(AFKDMDMGOAJ.MsgScSocialSetFriendLimit, NFOIBFPHHAO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MDALNCPBJMM>(AFKDMDMGOAJ.MsgScSocialSetMaxFriendLimit, LCIDFEAJIED);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NABJDAGLEAG>(AFKDMDMGOAJ.MsgScSocialDailyInviteTimesRefresh, EGAAAFJDCOG);
	}

	public RolePublicCmdData OHMLAGNBGHO(ulong FJLPDJOIEAI)
	{
		if (FJLPDJOIEAI != 0)
		{
			if (LILOPGIEALK.ContainsKey(FJLPDJOIEAI))
			{
				return LILOPGIEALK.get_Item(FJLPDJOIEAI);
			}
			return null;
		}
		return null;
	}

	public IMHKHKJKNML AJPNIECPAKE(ulong FJLPDJOIEAI)
	{
		if (FDBEKGKDNPM.ContainsKey(FJLPDJOIEAI))
		{
			return FDBEKGKDNPM.get_Item(FJLPDJOIEAI);
		}
		return null;
	}

	private void KGAKMCEBEII(ulong FJLPDJOIEAI, Action JJKNCOLEFOO)
	{
		KOHKFKBKEFO CS_0024_003C_003E8__locals9 = new KOHKFKBKEFO();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.uid = FJLPDJOIEAI;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			CS_0024_003C_003E8__locals9.callback?.Invoke();
		}
		else
		{
			if (PlaystationSDKBridge.IMEHFOJFKKB.LILELAOEFJL(CS_0024_003C_003E8__locals9.uid))
			{
				return;
			}
			Singleton<CFJIDOGOJDE>.Instance.JOOODGLFGJA(CS_0024_003C_003E8__locals9.uid, () =>
			{
				if (!CS_0024_003C_003E8__locals9._003C_003E4__this.HBGMHKFELNF(CS_0024_003C_003E8__locals9.uid))
				{
					CS_0024_003C_003E8__locals9.callback?.Invoke();
				}
			});
		}
	}

	private void LJADCAPGCPF(LPFBDAHHGLH DCAPJGFNDFA)
	{
		_ = DCAPJGFNDFA.GFEFOPKIKNI.MFNIJKLGHCN;
	}

	public void PIFKFEODILB(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool num2 = !PKIHEDIEOBN.ContainsKey(FJLPDJOIEAI) || num - PKIHEDIEOBN.get_Item(FJLPDJOIEAI) > 1;
		if (!PKIHEDIEOBN.ContainsKey(FJLPDJOIEAI))
		{
			PKIHEDIEOBN.Add(FJLPDJOIEAI, num);
		}
		else
		{
			PKIHEDIEOBN.set_Item(FJLPDJOIEAI, (long)num);
		}
		if (num2)
		{
			DJMNEKDHNBD dJMNEKDHNBD = new DJMNEKDHNBD();
			dJMNEKDHNBD.EEKPIJAHOFK = FJLPDJOIEAI;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dJMNEKDHNBD, JJKNCOLEFOO);
		}
		else
		{
			KGNAFEIODDO(FJLPDJOIEAI, JJKNCOLEFOO);
		}
	}

	private void IBLIJNKLKGJ(FBAMBFDDILG DCAPJGFNDFA)
	{
		foreach (DPBKGPPDIGP item in DCAPJGFNDFA.MAIGBCOPHLC)
		{
			if (LILOPGIEALK.ContainsKey(item.EEKPIJAHOFK))
			{
				LILOPGIEALK.get_Item(item.EEKPIJAHOFK).PAHMNOCIJAG = DKPKAKAEJLO.MCCCOHMANDK(item.LPBBOMOBDHP) / 1000;
				LILOPGIEALK.get_Item(item.EEKPIJAHOFK).NOCMOPPGCKH = item.LGIAFDGFPIH;
			}
		}
	}

	public bool BKHNKLLMEEC(ulong FJLPDJOIEAI)
	{
		return OHMLAGNBGHO(FJLPDJOIEAI)?.GDNMDEGNDEK ?? false;
	}

	public bool CGNCLIGNPLI(ulong FJLPDJOIEAI)
	{
		bool flag = BGGHCMEHCDH.Contains(FJLPDJOIEAI);
		if (flag)
		{
			BGGHCMEHCDH.Remove(FJLPDJOIEAI);
		}
		return flag;
	}

	public bool GDDINOJELIL(bool MKLNFGLDDGM = false)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			if (MKLNFGLDDGM && !Singleton<CFJIDOGOJDE>.Instance.DOLAKHIFEFI)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(60085));
			}
			return Singleton<CFJIDOGOJDE>.Instance.DOLAKHIFEFI;
		}
		return true;
	}

	private void EGAAAFJDCOG(NABJDAGLEAG FJIJPJEHALB)
	{
		NBGHOHAAPPD = 0u;
	}

	public void DENIIDMALBA(ulong FJLPDJOIEAI, string FJNMJHHEEME, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LLKPMAMKJPO lLKPMAMKJPO = new LLKPMAMKJPO();
		lLKPMAMKJPO.EEKPIJAHOFK = FJLPDJOIEAI;
		lLKPMAMKJPO.IOAGMPDHOMG = FJNMJHHEEME;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lLKPMAMKJPO, JJKNCOLEFOO);
	}

	public void GFMKGLAKLJA(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OFFEAPMBBPC oFFEAPMBBPC = new OFFEAPMBBPC();
		oFFEAPMBBPC.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oFFEAPMBBPC, JJKNCOLEFOO);
		if (!BGGHCMEHCDH.Contains(FJLPDJOIEAI))
		{
			BGGHCMEHCDH.Add(FJLPDJOIEAI);
		}
	}

	public int NOIPJGKFKCK()
	{
		if (LILOPGIEALK != null)
		{
			return LILOPGIEALK.Count;
		}
		return 0;
	}

	public void KOAGDNIMJKF()
	{
		if (!GDDINOJELIL())
		{
			return;
		}
		HashSet<ulong> hashSet = new HashSet<ulong>();
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			if (Singleton<CFJIDOGOJDE>.Instance.IANGCKNKCFN(item.Value.FMMHLGLPKKM))
			{
				hashSet.Add(item.Value.FMMHLGLPKKM);
			}
			if (Singleton<CFJIDOGOJDE>.Instance.JLGBLDIJNLE(item.Value.FMMHLGLPKKM))
			{
				hashSet.Add(item.Value.FMMHLGLPKKM);
			}
		}
		foreach (RolePublicCmdData item2 in KFEOKLFBPNK)
		{
			if (Singleton<CFJIDOGOJDE>.Instance.IANGCKNKCFN(item2.FMMHLGLPKKM))
			{
				hashSet.Add(item2.FMMHLGLPKKM);
			}
			if (Singleton<CFJIDOGOJDE>.Instance.JLGBLDIJNLE(item2.FMMHLGLPKKM))
			{
				hashSet.Add(item2.FMMHLGLPKKM);
			}
		}
		Singleton<CFJIDOGOJDE>.Instance.HMEKKOMIJDN(hashSet.ToList());
	}

	public CEAEFDODDFO LBPHPCGLMPA(ulong FJLPDJOIEAI, uint GLMHFKJLMDP, uint JONOLPJOCKG = 0u)
	{
		if (!HBPDHGLHDEB.ContainsKey(FJLPDJOIEAI) || !HBPDHGLHDEB.get_Item(FJLPDJOIEAI).ContainsKey((GLMHFKJLMDP, JONOLPJOCKG)))
		{
			return null;
		}
		return HBPDHGLHDEB.get_Item(FJLPDJOIEAI).get_Item((GLMHFKJLMDP, JONOLPJOCKG));
	}

	private void DIMEKHGPNGA(JIAKCMEFCOB DCAPJGFNDFA)
	{
		if (FDBEKGKDNPM.ContainsKey(DCAPJGFNDFA.EEKPIJAHOFK))
		{
			FDBEKGKDNPM.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).JOMGMCKELHP(DCAPJGFNDFA.CJKEJCJKAIA);
			FDBEKGKDNPM.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).CGIJCHIFFBK(DCAPJGFNDFA.OAEKDPPHBAH, GBDIEGOIIHH: false);
		}
		else
		{
			FDBEKGKDNPM.Add(DCAPJGFNDFA.EEKPIJAHOFK, new IMHKHKJKNML(DCAPJGFNDFA.CJKEJCJKAIA));
			FDBEKGKDNPM.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).CGIJCHIFFBK(DCAPJGFNDFA.OAEKDPPHBAH);
		}
		GNKBCFKMOFE(DCAPJGFNDFA.EEKPIJAHOFK);
	}

	private void OLKLKBHPNGG(JDAIIIBAGDO DCAPJGFNDFA)
	{
		EJHKKDNNBLD CS_0024_003C_003E8__locals3 = new EJHKKDNNBLD();
		CS_0024_003C_003E8__locals3.res = DCAPJGFNDFA;
		if (CS_0024_003C_003E8__locals3.res.BJHIGAPDGBP == 0L)
		{
			KFEOKLFBPNK.Clear();
		}
		else
		{
			RolePublicCmdData rolePublicCmdData = KFEOKLFBPNK.Find((RolePublicCmdData x) => x.FMMHLGLPKKM == CS_0024_003C_003E8__locals3.res.BJHIGAPDGBP);
			if (rolePublicCmdData != null)
			{
				KFEOKLFBPNK.Remove(rolePublicCmdData);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(210007u, null);
	}

	private void PLANMEOKGIM(LDNCLHPJHMK DCAPJGFNDFA)
	{
		if (LILOPGIEALK.ContainsKey(DCAPJGFNDFA.EEKPIJAHOFK))
		{
			LILOPGIEALK.Remove(DCAPJGFNDFA.EEKPIJAHOFK);
		}
		GDJHPKIHGDG(DCAPJGFNDFA.EEKPIJAHOFK);
		Singleton<MessageSystemEx>.Instance.SendMessage(210004u, DCAPJGFNDFA.EEKPIJAHOFK);
	}

	public void LCJJNBGJJHD(ulong FJLPDJOIEAI)
	{
		AJPNIECPAKE(FJLPDJOIEAI)?.AHIEABPIIEP();
		RolePublicCmdData rolePublicCmdData = OHMLAGNBGHO(FJLPDJOIEAI);
		if (rolePublicCmdData != null)
		{
			rolePublicCmdData.NOCMOPPGCKH = 0u;
		}
	}

	private void JGLEFNKPDLF()
	{
		LILOPGIEALK.Clear();
		List<uint> list = new List<uint> { 21010u, 21004u, 21029u, 21053u, 21052u };
		for (uint num = 1001u; num < 1040; num++)
		{
			FAKAOGGEFPN fAKAOGGEFPN = new FAKAOGGEFPN();
			fAKAOGGEFPN.EEKPIJAHOFK = num;
			fAKAOGGEFPN.OFCHBADIANN = new FAKAOGGEFPN.CGIHJFDIONO.GMOMDMKIGBE();
			fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG = num % 3 == 0;
			if (fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG)
			{
				fAKAOGGEFPN.OFCHBADIANN.GFHAIGNPKOP = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			}
			else
			{
				fAKAOGGEFPN.OFCHBADIANN.GFHAIGNPKOP = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - UnityEngine.Random.Range(60, 999999);
			}
			fAKAOGGEFPN.MOLMKCBPIAH = $"测试玩家{num}";
			RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(fAKAOGGEFPN, 0L);
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				rolePublicCmdData.IOAGMPDHOMG = $"备注{num}";
			}
			rolePublicCmdData.GDNMDEGNDEK = num % 13 == 0;
			rolePublicCmdData.GDCAAELMKBE = list.get_Item(UnityEngine.Random.Range(0, list.Count));
			LILOPGIEALK.Add(num, rolePublicCmdData);
		}
	}

	public void HIEEPMPIBJD()
	{
		LILOPGIEALK.Clear();
		KFEOKLFBPNK.Clear();
		MJOEJBGJBKJ.Clear();
		FDBEKGKDNPM.Clear();
		GGKPNLILCHN.Clear();
		CBHKCFOBDJO.Clear();
		BGGHCMEHCDH.Clear();
		CFOIBMABPBN = 0L;
		HBPDHGLHDEB.Clear();
		PKIHEDIEOBN.Clear();
		LEFPGFNNHEK = null;
		KKIGOFOKMCE = null;
	}

	private int PEMPKIHFMBL(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return (int)(GACMIMEGKLM(BAHIPICAEKI: true) + LFNBOPJIKAK());
	}

	public void GDJHPKIHGDG(ulong FJLPDJOIEAI)
	{
		string path = "";
		if (GGKPNLILCHN.ContainsKey(FJLPDJOIEAI))
		{
			path = GGKPNLILCHN.get_Item(FJLPDJOIEAI);
		}
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	public bool CNMIBNLGAMB(out int EGALDDHOONF)
	{
		EGALDDHOONF = 0;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - CFOIBMABPBN > LKPKEOCIFAI.NFHGNKKDPII.FKBHOLOAKNL / 1000)
		{
			return true;
		}
		EGALDDHOONF = (int)Mathf.Max(1f, LKPKEOCIFAI.NFHGNKKDPII.FKBHOLOAKNL / 1000 - (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - CFOIBMABPBN));
		return false;
	}

	private void HCCGNPAILDB(List<RolePublicCmdData> BIAJNPDPDKJ, FKEILDBMOGJ DCAPJGFNDFA)
	{
		if (BIAJNPDPDKJ.Count <= 0)
		{
			return;
		}
		foreach (RolePublicCmdData item in BIAJNPDPDKJ)
		{
			if (item.FMMHLGLPKKM == DCAPJGFNDFA.EEKPIJAHOFK)
			{
				item.EAIDKDPDABO = DCAPJGFNDFA.EAIDKDPDABO;
				break;
			}
		}
	}

	public void FANABCAICIM(ulong FJLPDJOIEAI, int IHGGHEGNJIJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OEJMNKBBAAH oEJMNKBBAAH = new OEJMNKBBAAH();
		oEJMNKBBAAH.EEKPIJAHOFK = FJLPDJOIEAI;
		if (IHGGHEGNJIJ == 1 || IHGGHEGNJIJ == 2)
		{
			oEJMNKBBAAH.JIGEFNHJBBE = (OEJMNKBBAAH.IKFBONMKGFC.ECOPAOADMPD)IHGGHEGNJIJ;
		}
		else
		{
			oEJMNKBBAAH.JIGEFNHJBBE = OEJMNKBBAAH.IKFBONMKGFC.ECOPAOADMPD.None;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oEJMNKBBAAH, JJKNCOLEFOO);
	}

	private void IDCCJKFMHPK(FKIHGIBOGKE DCAPJGFNDFA)
	{
		DHJNJLCNCHG dHJNJLCNCHG = DCAPJGFNDFA.MAIGBCOPHLC;
		RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(dHJNJLCNCHG.ELNACDAMPEL, 0L);
		rolePublicCmdData.GDNMDEGNDEK = false;
		rolePublicCmdData.IOAGMPDHOMG = string.Empty;
		LILOPGIEALK.Add(dHJNJLCNCHG.BJHIGAPDGBP, rolePublicCmdData);
		LILOPGIEALK.get_Item(rolePublicCmdData.FMMHLGLPKKM).GPNEDNDNELJ = dHJNJLCNCHG.BJHIGAPDGBP;
		Singleton<MessageSystemEx>.Instance.SendMessage(210003u, null);
		KOAGDNIMJKF();
	}

	public void FHOPDEEMBEG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(23001) == 1)
		{
			BEKOMCBPAHN dKMPBDOFJNA = new BEKOMCBPAHN();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public uint GACMIMEGKLM(bool BAHIPICAEKI = false)
	{
		if (BAHIPICAEKI && !Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.ChatNewMsg))
		{
			return 0u;
		}
		foreach (KeyValuePair<ulong, RolePublicCmdData> item in LILOPGIEALK)
		{
			if (!Singleton<CFJIDOGOJDE>.Instance.BEPJMFLGGND(item.Value.FMMHLGLPKKM) && item.Value.NOCMOPPGCKH != 0)
			{
				return 1u;
			}
		}
		return 0u;
	}

	public void AHDKNCALDFG()
	{
		foreach (KeyValuePair<ulong, string> item in GGKPNLILCHN)
		{
			ulong key = item.Key;
			string path = "";
			if (GGKPNLILCHN.ContainsKey(key))
			{
				path = GGKPNLILCHN.get_Item(key);
			}
			if (File.Exists(path))
			{
				IMHKHKJKNML value = JsonConvert.DeserializeObject<IMHKHKJKNML>(File.ReadAllText(path));
				FDBEKGKDNPM.set_Item(key, value);
			}
		}
	}

	public void DMFOEKINOFG(ulong FJLPDJOIEAI, uint OLINKMKKBIH, string DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!string.IsNullOrEmpty(DKMPBDOFJNA) || OLINKMKKBIH != 0)
		{
			KMEGEGMGDGG kMEGEGMGDGG = new KMEGEGMGDGG();
			kMEGEGMGDGG.EEKPIJAHOFK = FJLPDJOIEAI;
			kMEGEGMGDGG.DLAFENEMMBH = OLINKMKKBIH;
			kMEGEGMGDGG.FDGEILFLDCM = DKMPBDOFJNA;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kMEGEGMGDGG, JJKNCOLEFOO);
		}
	}

	public void GNKBCFKMOFE(ulong FJLPDJOIEAI)
	{
		string text = "";
		if (GGKPNLILCHN.ContainsKey(FJLPDJOIEAI))
		{
			text = GGKPNLILCHN.get_Item(FJLPDJOIEAI);
		}
		if (text != "")
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			if (!File.Exists(text))
			{
				string contents = JsonConvert.SerializeObject(FDBEKGKDNPM.get_Item(FJLPDJOIEAI));
				File.WriteAllText(text, contents);
			}
		}
	}

	private void KLOGFGECHHE(ELMOGMLNJGP DCAPJGFNDFA)
	{
		if (LILOPGIEALK.ContainsKey(DCAPJGFNDFA.EEKPIJAHOFK))
		{
			LILOPGIEALK.get_Item(DCAPJGFNDFA.EEKPIJAHOFK).IOAGMPDHOMG = DCAPJGFNDFA.IOAGMPDHOMG;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(210005u, DCAPJGFNDFA.EEKPIJAHOFK);
	}

	public void OFLEABBLEGM(ulong FJLPDJOIEAI, bool ECACABAAFDJ)
	{
		if (LILOPGIEALK.ContainsKey(FJLPDJOIEAI))
		{
			LILOPGIEALK.get_Item(FJLPDJOIEAI).GDNMDEGNDEK = ECACABAAFDJ;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(210008u, FJLPDJOIEAI);
	}

	public void EMABCMGIAMI(ulong FJLPDJOIEAI, bool BKMJLFJOHCN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EALLFCLKHIJ CS_0024_003C_003E8__locals9 = new EALLFCLKHIJ();
		CS_0024_003C_003E8__locals9.uid = FJLPDJOIEAI;
		CS_0024_003C_003E8__locals9.deal = BKMJLFJOHCN;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		if (!CS_0024_003C_003E8__locals9.deal || !HBGMHKFELNF(CS_0024_003C_003E8__locals9.uid))
		{
			KGAKMCEBEII(CS_0024_003C_003E8__locals9.uid, () =>
			{
				CJLEDAHDJGJ dKMPBDOFJNA = new CJLEDAHDJGJ
				{
					EEKPIJAHOFK = CS_0024_003C_003E8__locals9.uid,
					HHFEPPLICNN = CS_0024_003C_003E8__locals9.deal
				};
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, CS_0024_003C_003E8__locals9.callback);
			});
		}
	}

	private void JKAMEAGGEBE(IIIMBHCMNBI DCAPJGFNDFA)
	{
		MJJEBALPGKB = DCAPJGFNDFA.ANDCJEEHMGA;
		CJOPIBDJGDB = DCAPJGFNDFA.EKJELDGNEGF;
		CIHJDMAFLMB = DCAPJGFNDFA.LHLMJBHDLLJ;
	}

	private bool HBGMHKFELNF(ulong FJLPDJOIEAI, bool KHGIGPAOPDF = true)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		if (Singleton<CFJIDOGOJDE>.Instance.IANGCKNKCFN(FJLPDJOIEAI))
		{
			if (KHGIGPAOPDF)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(60084));
			}
			return true;
		}
		if (Singleton<CFJIDOGOJDE>.Instance.JLGBLDIJNLE(FJLPDJOIEAI))
		{
			if (KHGIGPAOPDF)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(60086));
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void GJEJPHACALM()
	{
		GBILFBOOFIH = true;
	}

	private void KEFAKEGMFEK(NJBALGIONOL DCAPJGFNDFA)
	{
		MJJEBALPGKB = DCAPJGFNDFA.HMEDAKMGFPC;
		CBHKCFOBDJO.Add(DCAPJGFNDFA.GOOBACAAFPH);
	}

	public void HCGNIFBJPLO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HDGEDDGDFJD dKMPBDOFJNA = new HDGEDDGDFJD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void JKEDDAEJHDC()
	{
		PFPPDLFLCOF dKMPBDOFJNA = new PFPPDLFLCOF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public void KGNAFEIODDO(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NGFLBOHECEO nGFLBOHECEO = new NGFLBOHECEO();
		nGFLBOHECEO.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nGFLBOHECEO, JJKNCOLEFOO);
	}

	private void LCIDFEAJIED(MDALNCPBJMM FJIJPJEHALB)
	{
		CIHJDMAFLMB = FJIJPJEHALB.FJMEDBFNJHF;
	}

	private void JKLAHFHDDOH(FKEILDBMOGJ DCAPJGFNDFA)
	{
		if (!HBPDHGLHDEB.TryGetValue(DCAPJGFNDFA.EEKPIJAHOFK, out var value))
		{
			value = new Dictionary<(uint, uint), CEAEFDODDFO>();
			HBPDHGLHDEB.Add(DCAPJGFNDFA.EEKPIJAHOFK, value);
		}
		else
		{
			value.Clear();
		}
		foreach (JNGHCLDEGDI item in DCAPJGFNDFA.EAIDKDPDABO)
		{
			CEAEFDODDFO value2 = AccountNetCmdHandler.GIPNMGBCHHP<CEAEFDODDFO>(item.JCGCHEIDNIM.ToByteArray());
			value.Add((item.LKOCAJICBBD.BJHIGAPDGBP, item.LKOCAJICBBD.BOFNDDFNGMD), value2);
		}
		HCCGNPAILDB(IGIGDLOGLDD(), DCAPJGFNDFA);
		HCCGNPAILDB(BBADABAHFIK, DCAPJGFNDFA);
		HCCGNPAILDB(Singleton<BGOLELMCJCK>.Instance.BHGLLEALBOH, DCAPJGFNDFA);
	}

	public void PMDAMFDBFMA(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JHLKLGGMPKH jHLKLGGMPKH = new JHLKLGGMPKH();
		jHLKLGGMPKH.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jHLKLGGMPKH, JJKNCOLEFOO);
	}

	private void BKOMMKHBKEA(FNECDBEPICN DCAPJGFNDFA)
	{
		MJOEJBGJBKJ.Clear();
		GBILFBOOFIH = false;
		foreach (CAEGLBFAMDG item in DCAPJGFNDFA.GMIPJNKIHKE)
		{
			RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(item, 0L);
			if (!HBGMHKFELNF(rolePublicCmdData.FMMHLGLPKKM, KHGIGPAOPDF: false))
			{
				MJOEJBGJBKJ.Add(rolePublicCmdData);
			}
		}
		CFOIBMABPBN = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		JKHMEMMHPHA();
	}

	public bool KANDPMCOBNL(int IEILGMKCPBD = 0)
	{
		if (!GDDINOJELIL())
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(60085));
			return false;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFriendPanel, IEILGMKCPBD);
		return true;
	}

	private void JKHMEMMHPHA()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		foreach (RolePublicCmdData item in MJOEJBGJBKJ)
		{
			list.Add(item.FMMHLGLPKKM);
		}
		PlaystationSDKBridge.IMEHFOJFKKB.FIJILDBFJND(list, () =>
		{
			GBILFBOOFIH = true;
		});
	}

	public void PFDFKEBDBFC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(23001) == 1)
		{
			GPOJCOOFAJD dKMPBDOFJNA = new GPOJCOOFAJD();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public RolePublicCmdData NIADJDKFAME()
	{
		if (LEFPGFNNHEK != null)
		{
			if (LEFPGFNNHEK.OJMMBKNFBDC == null)
			{
				return null;
			}
			return LEFPGFNNHEK;
		}
		return null;
	}

	private void NFOIBFPHHAO(DLFOHPFIMEJ FJIJPJEHALB)
	{
		CJOPIBDJGDB = FJIJPJEHALB.EKJELDGNEGF;
	}

	private void KODNKEMJPCP(JBDEAEIHEAO DCAPJGFNDFA)
	{
		if (!DCAPJGFNDFA.JICBBPKPFFC)
		{
			KKIGOFOKMCE = null;
		}
		else
		{
			KKIGOFOKMCE = DCAPJGFNDFA.BJLHMOBMAMJ;
		}
	}

	public void HNPHMJEHIEO(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MDBONGJPKBE CS_0024_003C_003E8__locals6 = new MDBONGJPKBE();
		CS_0024_003C_003E8__locals6.uid = FJLPDJOIEAI;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		if (NBGHOHAAPPD >= LKPKEOCIFAI.NFHGNKKDPII.KEJACCIPJGG)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(631037));
		}
		else if (GDDINOJELIL(MKLNFGLDDGM: true) && !HBGMHKFELNF(CS_0024_003C_003E8__locals6.uid))
		{
			KGAKMCEBEII(CS_0024_003C_003E8__locals6.uid, () =>
			{
				CILKIPIMGIB dKMPBDOFJNA = new CILKIPIMGIB
				{
					EEKPIJAHOFK = CS_0024_003C_003E8__locals6.uid
				};
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, CS_0024_003C_003E8__locals6.callback);
			});
		}
	}
}
