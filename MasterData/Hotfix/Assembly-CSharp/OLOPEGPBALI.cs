using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using Framework.Runtime;
using Google.Protobuf;
using LogEngine;
using UnityEngine;

public class OLOPEGPBALI : global::MMAJNENNFBA<OLOPEGPBALI>
{
	public enum JIIHPOBAENM
	{
		Main = 1,
		DarkZone = 2,
		Chat = 4,
		DarKov = 5
	}

	private struct OLOKACCGOHN
	{
		public string NBPPJHMEIBG;

		public ushort HGEDIFPOMHF;
	}

	private class JBKBALIKCKP : MHENBDMLMAE
	{
		[CompilerGenerated]
		private uint KMILNENPPOD__BackingField;

		[CompilerGenerated]
		private uint CGCFBCFCNCG__BackingField;

		[CompilerGenerated]
		private float JBOABJFKBBF__BackingField;

		public uint DEAJBJJMFKF
		{
			[CompilerGenerated]
			get
			{
				return KMILNENPPOD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KMILNENPPOD__BackingField = value;
			}
		}

		public uint OHNMMOEDKCL
		{
			[CompilerGenerated]
			get
			{
				return CGCFBCFCNCG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				CGCFBCFCNCG__BackingField = value;
			}
		}

		public float FKDLGCDFAAF
		{
			[CompilerGenerated]
			get
			{
				return JBOABJFKBBF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JBOABJFKBBF__BackingField = value;
			}
		}

		public void Clear()
		{
			DEAJBJJMFKF = 0u;
			OHNMMOEDKCL = 0u;
			FKDLGCDFAAF = 0f;
		}

		public JBKBALIKCKP()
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

		public void PKBKGFGNFBL(uint FIAGLNEEPPH, uint KCLMEGHNBAH, float IFFKAFDGFLE)
		{
			DEAJBJJMFKF = FIAGLNEEPPH;
			OHNMMOEDKCL = KCLMEGHNBAH;
			FKDLGCDFAAF = IFFKAFDGFLE;
		}
	}

	private Dictionary<JIIHPOBAENM, JCKFIGDOFFE> JHKFMBBOLDB = new Dictionary<JIIHPOBAENM, JCKFIGDOFFE>();

	private Dictionary<JIIHPOBAENM, OLOKACCGOHN> OMOHOBECEFI = new Dictionary<JIIHPOBAENM, OLOKACCGOHN>();

	public const ushort JDHONGJOAEN = 0;

	private ushort IOEAFBBIPCP = 1;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF LIJKIMHDHEN;

	private HashSet<uint> DPCPOAJJFEL = new HashSet<uint>();

	private Queue<JBKBALIKCKP> GFGGBNPIAKO = new Queue<JBKBALIKCKP>(20);

	private HashSet<uint> OGKONBOLODD = new HashSet<uint>();

	private Dictionary<JIIHPOBAENM, EMPGHOMAFPH> DHOEKMAAAHC = new Dictionary<JIIHPOBAENM, EMPGHOMAFPH>();

	public void AJAJNEPOKBF(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		if (OMOHOBECEFI.ContainsKey(JIIHPOBAENM.DarKov))
		{
			OMOHOBECEFI.Remove(JIIHPOBAENM.DarKov);
		}
		OMOHOBECEFI.Add(JIIHPOBAENM.DarKov, new OLOKACCGOHN
		{
			NBPPJHMEIBG = KEPLOJABKMO,
			HGEDIFPOMHF = ECMOCKMILON
		});
	}

	public void BMDGBDEODEK(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		if (OMOHOBECEFI.ContainsKey(JIIHPOBAENM.DarkZone))
		{
			OMOHOBECEFI.Remove(JIIHPOBAENM.DarkZone);
		}
		OMOHOBECEFI.Add(JIIHPOBAENM.DarkZone, new OLOKACCGOHN
		{
			NBPPJHMEIBG = KEPLOJABKMO,
			HGEDIFPOMHF = ECMOCKMILON
		});
	}

	public void IPDPEINOLBE<T>(MFFGIPINBBC KCLMEGHNBAH, Action<T> BAGFIFOMEOC) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.Chat)?.GGBAEPMBPOH(KCLMEGHNBAH, BAGFIFOMEOC);
	}

	public async Task<BFCJMANMJJF> OGFHOPDKPGI<T>(T DKMPBDOFJNA) where T : IMessage<T>, DJNHOCIIBMF
	{
		return await OGFHOPDKPGI(DKMPBDOFJNA, JIIHPOBAENM.Main);
	}

	public void OHJKACCJALD(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		IPAddress iJFEJPCDBKJ = JHPJFMOGIBC.DMPICIMAGNL(KEPLOJABKMO);
		KIBDCFHAHFG(JIIHPOBAENM.Main)?.FLKEPOJDCPL(iJFEJPCDBKJ, ECMOCKMILON);
	}

	public void OPMEMALNPAK()
	{
		EMPGHOMAFPH eMPGHOMAFPH = JPPGHLDOFDA(JIIHPOBAENM.Main);
		CLPMDIPOBIA(eMPGHOMAFPH);
		eMPGHOMAFPH?.ENGADFKMDHK();
	}

	public async Task<BFCJMANMJJF> FHDDIKPKBJI<T>(T DKMPBDOFJNA) where T : IMessage<T>, DJNHOCIIBMF
	{
		return await OGFHOPDKPGI(DKMPBDOFJNA, JIIHPOBAENM.DarKov);
	}

	private void GDONGIBINAC(uint FIAGLNEEPPH, uint KCLMEGHNBAH)
	{
		if (FIAGLNEEPPH != 0 && !DPCPOAJJFEL.Contains(KCLMEGHNBAH))
		{
			JBKBALIKCKP jBKBALIKCKP = global::CBJBMMNFNCJ<JBKBALIKCKP>.BPNNBLKPKGL();
			jBKBALIKCKP.PKBKGFGNFBL(FIAGLNEEPPH, KCLMEGHNBAH, Time.time);
			GFGGBNPIAKO.Enqueue(jBKBALIKCKP);
		}
	}

	public bool EKJLCHBMCCL()
	{
		Socket socket = JPPGHLDOFDA(JIIHPOBAENM.DarKov)?.BBAPNGNAPKN;
		if (socket == null || !socket.Connected)
		{
			return false;
		}
		try
		{
			socket.Shutdown(SocketShutdown.Both);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	private void KBGPAOGBAHA(string KEPLOJABKMO, ushort ECMOCKMILON, JIIHPOBAENM GFHCGLKGAOF)
	{
		IPAddress iJFEJPCDBKJ = JHPJFMOGIBC.DMPICIMAGNL(KEPLOJABKMO);
		JCKFIGDOFFE jCKFIGDOFFE = KIBDCFHAHFG(GFHCGLKGAOF);
		if (jCKFIGDOFFE == null)
		{
			jCKFIGDOFFE = FGFAEGGHEHI(GFHCGLKGAOF);
			if (JHKFMBBOLDB.ContainsKey(GFHCGLKGAOF))
			{
				JHKFMBBOLDB.Remove(GFHCGLKGAOF);
			}
			JHKFMBBOLDB.Add(GFHCGLKGAOF, jCKFIGDOFFE);
		}
		EMPGHOMAFPH eMPGHOMAFPH = JPPGHLDOFDA(GFHCGLKGAOF);
		if (eMPGHOMAFPH == null)
		{
			eMPGHOMAFPH = Singleton<IMNEKPAMOBK>.Instance.DOILNDICIJM(GFHCGLKGAOF.ToString(), EGBMLAMKGJF.Tcp, jCKFIGDOFFE);
			if (DHOEKMAAAHC.ContainsKey(GFHCGLKGAOF))
			{
				DHOEKMAAAHC.Remove(GFHCGLKGAOF);
			}
			DHOEKMAAAHC.Add(GFHCGLKGAOF, eMPGHOMAFPH);
		}
		jCKFIGDOFFE?.PBDCKMCGLBN(iJFEJPCDBKJ, ECMOCKMILON);
	}

	public JCKFIGDOFFE KIBDCFHAHFG(JIIHPOBAENM GFHCGLKGAOF)
	{
		if (JHKFMBBOLDB.TryGetValue(GFHCGLKGAOF, out var value))
		{
			return value;
		}
		return null;
	}

	private JCKFIGDOFFE MEABIBCGAAA(JIIHPOBAENM GFHCGLKGAOF)
	{
		JCKFIGDOFFE jCKFIGDOFFE = KIBDCFHAHFG(GFHCGLKGAOF);
		if (jCKFIGDOFFE == null)
		{
			jCKFIGDOFFE = FGFAEGGHEHI(GFHCGLKGAOF);
			if (JHKFMBBOLDB.ContainsKey(GFHCGLKGAOF))
			{
				JHKFMBBOLDB.Remove(GFHCGLKGAOF);
			}
			JHKFMBBOLDB.Add(GFHCGLKGAOF, jCKFIGDOFFE);
		}
		return jCKFIGDOFFE;
	}

	public void KEMKLMMMDIH<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> MGBCKFCODLG) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.DarkZone)?.LAJFHCIHOJL(KCLMEGHNBAH, MGBCKFCODLG);
	}

	public ushort PEPKIHGIEPB<T>(T DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (JPPGHLDOFDA(JIIHPOBAENM.Chat) != null)
		{
			ushort num = COOFLLDOHIE(DKMPBDOFJNA, JIIHPOBAENM.Chat);
			if (num != 0)
			{
				KIBDCFHAHFG(JIIHPOBAENM.Chat)?.MBKCLLKMMFP(num, JJKNCOLEFOO);
			}
			return num;
		}
		LoggerHelper.Error($"{JIIHPOBAENM.Chat} Channel未建立，错误发送消息:{DKMPBDOFJNA}");
		return 0;
	}

	public void PAGAPJEDNJB()
	{
		EMPGHOMAFPH eMPGHOMAFPH = JPPGHLDOFDA(JIIHPOBAENM.DarkZone);
		CLPMDIPOBIA(eMPGHOMAFPH);
		eMPGHOMAFPH?.ENGADFKMDHK();
		if (OMOHOBECEFI.ContainsKey(JIIHPOBAENM.DarkZone))
		{
			OMOHOBECEFI.Remove(JIIHPOBAENM.DarkZone);
		}
		KIBDCFHAHFG(JIIHPOBAENM.DarkZone)?.NIJCKENBIHJ();
	}

	public void EEBLCNOFIEA(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		IPAddress iJFEJPCDBKJ = JHPJFMOGIBC.DMPICIMAGNL(KEPLOJABKMO);
		KIBDCFHAHFG(JIIHPOBAENM.DarkZone)?.FLKEPOJDCPL(iJFEJPCDBKJ, ECMOCKMILON);
	}

	private void CLPMDIPOBIA(EMPGHOMAFPH AJNPHCGIAKE)
	{
		EventComponent eventComponent = EBCIGDFPNIH.HFDJAMHIMAA<EventComponent>();
		KPCLJDLNPFC iLCDDLDDHCM = KPCLJDLNPFC.CPHAJOBJLKL(AJNPHCGIAKE);
		eventComponent?.JFBKJIEIOFE(this, iLCDDLDDHCM);
	}

	public void LAJFHCIHOJL<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> MGBCKFCODLG) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.Main)?.LAJFHCIHOJL(KCLMEGHNBAH, MGBCKFCODLG);
	}

	public void DEFAPKIAIML<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> MGBCKFCODLG) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.DarKov)?.LAJFHCIHOJL(KCLMEGHNBAH, MGBCKFCODLG);
	}

	public async Task<(TRes, OOBABDMOAKP)> ALFBHIOOCCK<TRes, TReq>(TReq DKMPBDOFJNA) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		return await OGFHOPDKPGI<TRes, TReq>(DKMPBDOFJNA, JIIHPOBAENM.DarkZone);
	}

	public void DBOPODNCDBJ<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> BAGFIFOMEOC) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.DarKov)?.GGBAEPMBPOH(KCLMEGHNBAH, BAGFIFOMEOC);
	}

	public ushort KOBCNEKLFNO<T>(T DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (JPPGHLDOFDA(JIIHPOBAENM.DarKov) != null)
		{
			ushort num = COOFLLDOHIE(DKMPBDOFJNA, JIIHPOBAENM.DarKov);
			if (num != 0)
			{
				KIBDCFHAHFG(JIIHPOBAENM.DarKov)?.MBKCLLKMMFP(num, JJKNCOLEFOO);
			}
			return num;
		}
		LoggerHelper.Error($"{JIIHPOBAENM.DarKov} Channel未建立，错误发送消息:{DKMPBDOFJNA}");
		return 0;
	}

	public void LFMHPNIOJLC(HashSet<uint> PEKBOGKCOAM)
	{
		if (PEKBOGKCOAM != null)
		{
			OGKONBOLODD = PEKBOGKCOAM;
		}
	}

	public async Task<BFCJMANMJJF> DJADACEHMKP<TResult, TRequest>(TRequest DKMPBDOFJNA, JIIHPOBAENM GFHCGLKGAOF, global::EDJMHAOGPIK<TResult> FMKIJGNLLMM) where TResult : IMessage where TRequest : IMessage<TRequest>, DJNHOCIIBMF
	{
		if (JPPGHLDOFDA(GFHCGLKGAOF) != null)
		{
			ushort num = COOFLLDOHIE(DKMPBDOFJNA, GFHCGLKGAOF);
			if (num != 0)
			{
				KIBDCFHAHFG(GFHCGLKGAOF)?.NICECNJKCOB(num, FMKIJGNLLMM);
				return await FMKIJGNLLMM.NBEIDALGGAH();
			}
			return BFCJMANMJJF.IJBBEDPNIMC;
		}
		LoggerHelper.Error($"MainChannel未建立，错误发送消息:{DKMPBDOFJNA}");
		return BFCJMANMJJF.IJBBEDPNIMC;
	}

	public async Task<BFCJMANMJJF> ALFBHIOOCCK<T>(T DKMPBDOFJNA) where T : IMessage<T>, DJNHOCIIBMF
	{
		return await OGFHOPDKPGI(DKMPBDOFJNA, JIIHPOBAENM.DarkZone);
	}

	public void JDGJLMEJDHG(uint FIAGLNEEPPH)
	{
		if (FIAGLNEEPPH != 0)
		{
			while (GFGGBNPIAKO.Count > 0 && GFGGBNPIAKO.Peek().DEAJBJJMFKF <= FIAGLNEEPPH)
			{
				global::CBJBMMNFNCJ<JBKBALIKCKP>.ReleaseGlobal(GFGGBNPIAKO.Dequeue());
			}
		}
	}

	private void HEJLGDPOJBA()
	{
		if (GFGGBNPIAKO.Count == 0)
		{
			if (LIJKIMHDHEN != null)
			{
				Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(LIJKIMHDHEN);
				LIJKIMHDHEN = null;
			}
			else if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIComNetworkWaitDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComNetworkWaitDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo, KOIOGLNOFPH: true);
			}
			return;
		}
		bool flag = false;
		foreach (JBKBALIKCKP item in GFGGBNPIAKO)
		{
			float num = Time.time - item.FKDLGCDFAAF;
			if (num > 1f && num < 3f)
			{
				LoggerHelper.Info($"WeakNet   {num}   ReqId  {item.DEAJBJJMFKF}  {item.OHNMMOEDKCL} ");
				flag = true;
				break;
			}
			if (num < 1f)
			{
				break;
			}
		}
		if (flag && LIJKIMHDHEN == null)
		{
			if (Singleton<KOOODOBOGBA>.Instance.NFACCGKJABF(LODPNJFOIBN.UIComNetworkWaitDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo) is KOOODOBOGBA.CEPFGOGEGON.EMKDEAHEJOG eMKDEAHEJOG)
			{
				LIJKIMHDHEN = eMKDEAHEJOG.GDFBCGBFABO;
			}
		}
		else if (!flag && LIJKIMHDHEN != null)
		{
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(LIJKIMHDHEN);
			LIJKIMHDHEN = null;
		}
	}

	public async Task<(TRes, OOBABDMOAKP)> OGFHOPDKPGI<TRes, TReq>(TReq DKMPBDOFJNA, JIIHPOBAENM GFHCGLKGAOF) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		return (await DJADACEHMKP(DKMPBDOFJNA, GFHCGLKGAOF, new global::EDJMHAOGPIK<TRes>())).KOBMOFCIPGB<TRes>();
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		KNGJKMNGOEG();
		OGOCIJPIFPC.AOLIBMFIGEL();
	}

	public async Task<(TRes, OOBABDMOAKP)> FHDDIKPKBJI<TRes, TReq>(TReq DKMPBDOFJNA) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		return await OGFHOPDKPGI<TRes, TReq>(DKMPBDOFJNA, JIIHPOBAENM.DarKov);
	}

	private ushort GKCJLKPFHGF()
	{
		ushort iOEAFBBIPCP = IOEAFBBIPCP;
		IOEAFBBIPCP++;
		if (IOEAFBBIPCP == 0)
		{
			IOEAFBBIPCP = 1;
		}
		return iOEAFBBIPCP;
	}

	public void GBGNBECGKGF<T>(MFFGIPINBBC KCLMEGHNBAH, Action<T> MGBCKFCODLG) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.Chat)?.LAJFHCIHOJL(KCLMEGHNBAH, MGBCKFCODLG);
	}

	private JCKFIGDOFFE FGFAEGGHEHI(JIIHPOBAENM GFHCGLKGAOF)
	{
		switch (GFHCGLKGAOF)
		{
		case JIIHPOBAENM.Main:
			return new DNNLEAECOIL();
		case JIIHPOBAENM.DarkZone:
			return new BMNLFLNNJEL();
		case JIIHPOBAENM.Chat:
			return new LIDEEFCBJNF();
		case JIIHPOBAENM.DarKov:
			return new FPFHOOOKBPN();
		default:
		{
			JCKFIGDOFFE result = null;
			if (false)
			{
				return result;
			}
			return null;
		}
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		if (OMOHOBECEFI.Count > 0)
		{
			foreach (KeyValuePair<JIIHPOBAENM, OLOKACCGOHN> item in OMOHOBECEFI)
			{
				KBGPAOGBAHA(item.Value.NBPPJHMEIBG, item.Value.HGEDIFPOMHF, item.Key);
			}
			OMOHOBECEFI.Clear();
		}
		foreach (KeyValuePair<JIIHPOBAENM, JCKFIGDOFFE> item2 in JHKFMBBOLDB)
		{
			item2.Value?.Update(Time.deltaTime, Time.unscaledDeltaTime);
		}
		HEJLGDPOJBA();
	}

	public void GGBAEPMBPOH<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> BAGFIFOMEOC) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.Main)?.GGBAEPMBPOH(KCLMEGHNBAH, BAGFIFOMEOC);
	}

	private ushort COOFLLDOHIE<T>(T DKMPBDOFJNA, JIIHPOBAENM GFHCGLKGAOF) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (OGKONBOLODD.Contains(DKMPBDOFJNA.KGGCAEPMFHB()))
		{
			return 0;
		}
		if (JPPGHLDOFDA(GFHCGLKGAOF) != null)
		{
			KIONAMLKAFB kIONAMLKAFB = global::CBJBMMNFNCJ<KIONAMLKAFB>.BPNNBLKPKGL();
			ushort num = GKCJLKPFHGF();
			kIONAMLKAFB.LPGHBBNLIFA(num, DKMPBDOFJNA);
			KIBDCFHAHFG(GFHCGLKGAOF)?.GIDEHOJLNNB(kIONAMLKAFB);
			GDONGIBINAC(num, DKMPBDOFJNA.KGGCAEPMFHB());
			return num;
		}
		LoggerHelper.Error($" {GFHCGLKGAOF} channel未建立，错误发送消息:{DKMPBDOFJNA.GetType()}{DKMPBDOFJNA}");
		return 0;
	}

	private void KNGJKMNGOEG()
	{
		PGJGFICIBHM();
		foreach (KeyValuePair<JIIHPOBAENM, EMPGHOMAFPH> item in DHOEKMAAAHC)
		{
			item.Value?.GCOIBHGFMOC();
		}
		DHOEKMAAAHC.Clear();
	}

	public override void ClearSysData()
	{
		base.ClearSysData();
		foreach (KeyValuePair<JIIHPOBAENM, JCKFIGDOFFE> item in JHKFMBBOLDB)
		{
			item.Value?.NIJCKENBIHJ();
		}
		KAIIHEKOJOK();
		OGOCIJPIFPC.HIEEPMPIBJD();
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		PBKLKAOPBMA();
		OGOCIJPIFPC.CLOLOIGJNFF();
	}

	public void EGNEBCCOODI(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
		IPAddress iJFEJPCDBKJ = JHPJFMOGIBC.DMPICIMAGNL(KEPLOJABKMO);
		KIBDCFHAHFG(JIIHPOBAENM.DarKov)?.FLKEPOJDCPL(iJFEJPCDBKJ, ECMOCKMILON);
	}

	public void AKILLEPJHPG(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		if (OMOHOBECEFI.ContainsKey(JIIHPOBAENM.Chat))
		{
			OMOHOBECEFI.Remove(JIIHPOBAENM.Chat);
		}
		OMOHOBECEFI.Add(JIIHPOBAENM.Chat, new OLOKACCGOHN
		{
			NBPPJHMEIBG = KEPLOJABKMO,
			HGEDIFPOMHF = ECMOCKMILON
		});
	}

	public void FNLJCPIAHAA<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> BAGFIFOMEOC) where T : IMessage, new()
	{
		MEABIBCGAAA(JIIHPOBAENM.DarkZone)?.GGBAEPMBPOH(KCLMEGHNBAH, BAGFIFOMEOC);
	}

	public void PGJGFICIBHM()
	{
		foreach (KeyValuePair<JIIHPOBAENM, EMPGHOMAFPH> item in DHOEKMAAAHC)
		{
			CLPMDIPOBIA(item.Value);
			item.Value.ENGADFKMDHK();
		}
		OMOHOBECEFI.Clear();
		KAIIHEKOJOK();
	}

	private void KAIIHEKOJOK()
	{
		GFGGBNPIAKO.Clear();
	}

	public async Task<BFCJMANMJJF> OGFHOPDKPGI<T>(T DKMPBDOFJNA, JIIHPOBAENM GFHCGLKGAOF) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (JPPGHLDOFDA(GFHCGLKGAOF) != null)
		{
			ushort num = COOFLLDOHIE(DKMPBDOFJNA, GFHCGLKGAOF);
			if (num != 0)
			{
				DNFPBNCFJND dNFPBNCFJND = new DNFPBNCFJND();
				KIBDCFHAHFG(GFHCGLKGAOF)?.NICECNJKCOB(num, dNFPBNCFJND);
				return await dNFPBNCFJND.NBEIDALGGAH();
			}
			return BFCJMANMJJF.IJBBEDPNIMC;
		}
		LoggerHelper.Error($"MainChannel未建立，错误发送消息:{DKMPBDOFJNA}");
		return BFCJMANMJJF.IJBBEDPNIMC;
	}

	public void DGLJBNPAMDH(string KEPLOJABKMO, ushort ECMOCKMILON)
	{
		KBGPAOGBAHA(KEPLOJABKMO, ECMOCKMILON, JIIHPOBAENM.Main);
	}

	public void GHEBOBABACM()
	{
		EMPGHOMAFPH eMPGHOMAFPH = JPPGHLDOFDA(JIIHPOBAENM.DarKov);
		CLPMDIPOBIA(eMPGHOMAFPH);
		eMPGHOMAFPH?.ENGADFKMDHK();
		if (OMOHOBECEFI.ContainsKey(JIIHPOBAENM.DarKov))
		{
			OMOHOBECEFI.Remove(JIIHPOBAENM.DarKov);
		}
		KIBDCFHAHFG(JIIHPOBAENM.DarKov)?.NIJCKENBIHJ();
	}

	public ushort PJJDODHEOAJ<T>(T DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (JPPGHLDOFDA(JIIHPOBAENM.Main) != null)
		{
			ushort num = COOFLLDOHIE(DKMPBDOFJNA, JIIHPOBAENM.Main);
			if (num != 0)
			{
				KIBDCFHAHFG(JIIHPOBAENM.Main)?.MBKCLLKMMFP(num, JJKNCOLEFOO);
			}
			return num;
		}
		LoggerHelper.Error($"{JIIHPOBAENM.Main} Channel未建立，错误发送消息:{DKMPBDOFJNA}");
		return 0;
	}

	private EMPGHOMAFPH JPPGHLDOFDA(JIIHPOBAENM GFHCGLKGAOF)
	{
		if (DHOEKMAAAHC.TryGetValue(GFHCGLKGAOF, out var value))
		{
			return value;
		}
		return null;
	}

	public bool AAGNOLEPHPC(JIIHPOBAENM GFHCGLKGAOF)
	{
		JCKFIGDOFFE jCKFIGDOFFE = KIBDCFHAHFG(GFHCGLKGAOF);
		if (jCKFIGDOFFE == null)
		{
			LoggerHelper.Error($"没有此类型的NetChannelType:{GFHCGLKGAOF}");
			return false;
		}
		return jCKFIGDOFFE.EDIPEPHAHKE();
	}

	public async Task<(TRes, OOBABDMOAKP)> OGFHOPDKPGI<TRes, TReq>(TReq DKMPBDOFJNA) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		return await OGFHOPDKPGI<TRes, TReq>(DKMPBDOFJNA, JIIHPOBAENM.Main);
	}

	private void PBKLKAOPBMA()
	{
		foreach (KJDIHLDLGKG value in Enum.GetValues(typeof(KJDIHLDLGKG)))
		{
			if (!DPCPOAJJFEL.Contains((uint)value))
			{
				DPCPOAJJFEL.Add((uint)value);
			}
		}
	}

	public ushort AAGCOHCJPID<T>(T DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		if (JPPGHLDOFDA(JIIHPOBAENM.DarkZone) != null)
		{
			ushort num = COOFLLDOHIE(DKMPBDOFJNA, JIIHPOBAENM.DarkZone);
			if (num != 0)
			{
				KIBDCFHAHFG(JIIHPOBAENM.DarkZone)?.MBKCLLKMMFP(num, JJKNCOLEFOO);
			}
			return num;
		}
		LoggerHelper.Error($"{JIIHPOBAENM.DarkZone} Channel未建立，错误发送消息:{DKMPBDOFJNA}");
		return 0;
	}
}
