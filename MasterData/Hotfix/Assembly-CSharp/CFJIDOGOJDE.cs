using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using Playstation.SDKBridge;
using UnityEngine;

public class CFJIDOGOJDE : Singleton<CFJIDOGOJDE>
{
	public class JPHOBLCLMGF
	{
		public int JHLJLGFPGNA = 10;

		public Queue<ulong> GDHJBJNOFIN = new Queue<ulong>();

		private AJKNCHEJGEA PLJKNBCBDBA;

		[CompilerGenerated]
		private void KMNPKEGOFIC(object BPHHALPPCME)
		{
			KHFOAGGNFNC();
		}

		public void OFCHJEBIIKP()
		{
			if (PLJKNBCBDBA != null)
			{
				PLJKNBCBDBA.OFCHJEBIIKP();
				PLJKNBCBDBA = null;
			}
		}

		public void Start()
		{
			foreach (ulong item in PlaystationSDKBridge.IMEHFOJFKKB.LNOGCGEPFIJ)
			{
				GDHJBJNOFIN.Enqueue(item);
			}
			PLJKNBCBDBA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
			{
				KHFOAGGNFNC();
			}, null, -1);
		}

		private void KHFOAGGNFNC()
		{
			List<ulong> list = new List<ulong>();
			for (int i = 0; i < JHLJLGFPGNA; i++)
			{
				if (GDHJBJNOFIN.Count <= 0)
				{
					break;
				}
				list.Add(GDHJBJNOFIN.Dequeue());
			}
			if (list.Count > 0)
			{
				Singleton<CFJIDOGOJDE>.Instance.IAMIBMECHBD(list);
				return;
			}
			PLJKNBCBDBA.OFCHJEBIIKP();
			PLJKNBCBDBA = null;
		}
	}

	[CompilerGenerated]
	private sealed class PHPDELDCPOE
	{
		public Action callback;

		public PHPDELDCPOE()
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

		internal void NLBJMNLHIGK()
		{
			callback?.Invoke();
		}
	}

	private HashSet<ulong> HLBLOBGPKKI = new HashSet<ulong>();

	private Dictionary<ulong, RolePublicCmdData> MIOMIMFHMJI = new Dictionary<ulong, RolePublicCmdData>();

	private Dictionary<ulong, RolePublicCmdData> MFEIABAPBKD = new Dictionary<ulong, RolePublicCmdData>();

	private LFAEKIIHHCM AFNJEFMEBMJ = LFAEKIIHHCM.MyBlacks;

	private bool DGBDNCKNDGK;

	private JPHOBLCLMGF ELHPCOMOKDF;

	public Dictionary<ulong, RolePublicCmdData> OCKACJEAJPL => MFEIABAPBKD;

	public bool DOLAKHIFEFI => AFNJEFMEBMJ == LFAEKIIHHCM.None;

	public List<RolePublicCmdData> IPDDLMEFDMH
	{
		get
		{
			List<RolePublicCmdData> list = new List<RolePublicCmdData>();
			foreach (KeyValuePair<ulong, RolePublicCmdData> item in MIOMIMFHMJI)
			{
				if (HLBLOBGPKKI.Contains(item.Key))
				{
					list.Add(item.Value);
				}
			}
			return list;
		}
	}

	public int MPALLDJAEIL => HLBLOBGPKKI.Count;

	public bool IANGCKNKCFN(ulong FJLPDJOIEAI)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		return HLBLOBGPKKI.Contains(FJLPDJOIEAI);
	}

	public void IAMIBMECHBD(List<ulong> EONMAAMGEMG)
	{
		ENFFIDOLDDG eNFFIDOLDDG = new ENFFIDOLDDG();
		eNFFIDOLDDG.EEKPIJAHOFK.Add(EONMAAMGEMG);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eNFFIDOLDDG);
	}

	private void NMKCCDEACHG(NOIBPIDKCII DMGDPNGGNIO)
	{
		foreach (KeyValuePair<ulong, CAEGLBFAMDG> item in DMGDPNGGNIO.FDADICAIGDD)
		{
			if (!MFEIABAPBKD.TryGetValue(item.Key, out var value))
			{
				RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(item.Value, 0L);
				if (item.Value != null && rolePublicCmdData.FMMHLGLPKKM != 0L)
				{
					MFEIABAPBKD.Add(item.Key, rolePublicCmdData);
				}
			}
			else if (value == null)
			{
				RolePublicCmdData rolePublicCmdData2 = new RolePublicCmdData(item.Value, 0L);
				if (item.Value != null && rolePublicCmdData2.FMMHLGLPKKM != 0L)
				{
					MFEIABAPBKD.set_Item(item.Key, rolePublicCmdData2);
				}
			}
		}
	}

	public void HMEKKOMIJDN(List<ulong> FMMAPFLDJAD)
	{
		if (FMMAPFLDJAD != null && FMMAPFLDJAD.Count != 0)
		{
			KNEFHLNBHCF kNEFHLNBHCF = new KNEFHLNBHCF();
			kNEFHLNBHCF.EEKPIJAHOFK.AddRange(FMMAPFLDJAD);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kNEFHLNBHCF);
		}
	}

	public void JOOODGLFGJA(ulong FJLPDJOIEAI, Action JJKNCOLEFOO)
	{
		PHPDELDCPOE CS_0024_003C_003E8__locals2 = new PHPDELDCPOE();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		PlaystationSDKBridge.IMEHFOJFKKB.FIJILDBFJND(new List<ulong> { FJLPDJOIEAI }, () =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	private void OJPAKPJCBFH(OKIMHKFPOFC IHIJNGMLPPK)
	{
		HLBLOBGPKKI.Remove(IHIJNGMLPPK.EEKPIJAHOFK);
		PDOCNHDPILG.LMNJKPJOPIG(60087);
		Singleton<MessageSystemEx>.Instance.SendMessage(210009u, null);
	}

	public void FPMCBGEONOP()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			AFNJEFMEBMJ |= LFAEKIIHHCM.MyBlacks;
			PlaystationSDKBridge.IMEHFOJFKKB.KOMEEIJAPKB(() =>
			{
				AFNJEFMEBMJ &= ~LFAEKIIHHCM.MyBlacks;
				OBIFDIBMGIB();
			});
		}
	}

	public void OMFKEKFPFAL(ulong FJLPDJOIEAI)
	{
		OJEGHHLKLKI oJEGHHLKLKI = new OJEGHHLKLKI();
		oJEGHHLKLKI.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oJEGHHLKLKI);
	}

	public bool BEPJMFLGGND(ulong FJLPDJOIEAI)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		if (!IANGCKNKCFN(FJLPDJOIEAI))
		{
			return JLGBLDIJNLE(FJLPDJOIEAI);
		}
		return true;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NICBJEDJPPC>(AFKDMDMGOAJ.MsgScSocialBlackList, POICOIPNMKF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKIMHKFPOFC>(AFKDMDMGOAJ.MsgScSocialBlackRemove, OJPAKPJCBFH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GEJOCGAKCCG>(AFKDMDMGOAJ.MsgScSocialBlackSet, NNOPHHKODHJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NOIBPIDKCII>(AFKDMDMGOAJ.MsgScOtherUserBriefList, NMKCCDEACHG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MIOMHHELOFO>(AFKDMDMGOAJ.MsgScThirdPartSocialBlackSync, BNKFNIFANFK);
	}

	private void POICOIPNMKF(NICBJEDJPPC IHIJNGMLPPK)
	{
		HLBLOBGPKKI.Clear();
		MIOMIMFHMJI.Clear();
		foreach (KeyValuePair<ulong, CAEGLBFAMDG> item in IHIJNGMLPPK.COFNEJPNEJO)
		{
			HLBLOBGPKKI.Add(item.Key);
			MIOMIMFHMJI.Add(item.Key, new RolePublicCmdData(item.Value, 0L));
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(210009u, IHIJNGMLPPK.COFNEJPNEJO);
	}

	private void NNOPHHKODHJ(GEJOCGAKCCG IHIJNGMLPPK)
	{
		HLBLOBGPKKI.Add(IHIJNGMLPPK.EEKPIJAHOFK);
		DGBDNCKNDGK = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(210009u, null);
	}

	public void INBCJIDGFJL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OLHOIBCGPHF dKMPBDOFJNA = new OLHOIBCGPHF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NICBJEDJPPC>(AFKDMDMGOAJ.MsgScSocialBlackList, POICOIPNMKF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OKIMHKFPOFC>(AFKDMDMGOAJ.MsgScSocialBlackRemove, OJPAKPJCBFH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GEJOCGAKCCG>(AFKDMDMGOAJ.MsgScSocialBlackSet, NNOPHHKODHJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MIOMHHELOFO>(AFKDMDMGOAJ.MsgScThirdPartSocialBlackSync, BNKFNIFANFK);
	}

	public void BNKFNIFANFK(MIOMHHELOFO IHIJNGMLPPK)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (KeyValuePair<ulong, OOBABDMOAKP> item in IHIJNGMLPPK.COFNEJPNEJO)
		{
			if (item.Value == OOBABDMOAKP.Success)
			{
				stringBuilder.Append($"黑名单处理成功: {item.Key}");
				continue;
			}
			flag = true;
			stringBuilder.Append($"黑名单处理失败: {item.Key} {item.Value}");
		}
		if (flag)
		{
			Debug.LogError(stringBuilder.ToString());
		}
		else
		{
			Debug.Log(stringBuilder.ToString());
		}
	}

	public bool JLGBLDIJNLE(ulong FJLPDJOIEAI)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		if (!PlaystationSDKBridge.IMEHFOJFKKB.IANGCKNKCFN(FJLPDJOIEAI))
		{
			return PlaystationSDKBridge.IMEHFOJFKKB.LILELAOEFJL(FJLPDJOIEAI);
		}
		return true;
	}

	public void KJCGKELMEKK(ulong FJLPDJOIEAI)
	{
		ICBLLCIKPIB iCBLLCIKPIB = new ICBLLCIKPIB();
		iCBLLCIKPIB.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iCBLLCIKPIB);
	}

	[CompilerGenerated]
	private void HPDBJPOOHCC()
	{
		AFNJEFMEBMJ &= ~LFAEKIIHHCM.MyBlacks;
		OBIFDIBMGIB();
	}

	public void JOOODGLFGJA(List<ulong> FJLPDJOIEAI)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			AFNJEFMEBMJ |= LFAEKIIHHCM.BlackedMe;
			PlaystationSDKBridge.IMEHFOJFKKB.FIJILDBFJND(FJLPDJOIEAI, () =>
			{
				AFNJEFMEBMJ &= ~LFAEKIIHHCM.BlackedMe;
				OLODKPOABEL();
			});
		}
	}

	[CompilerGenerated]
	private void NFGBKEAHLNH()
	{
		AFNJEFMEBMJ &= ~LFAEKIIHHCM.BlackedMe;
		OLODKPOABEL();
	}

	private void OLODKPOABEL()
	{
		Singleton<PDAFHONNGIH>.Instance.KOAGDNIMJKF();
	}

	public void OBIFDIBMGIB()
	{
		ELHPCOMOKDF = new JPHOBLCLMGF();
		ELHPCOMOKDF.Start();
		Singleton<PDAFHONNGIH>.Instance.KOAGDNIMJKF();
	}

	public bool BMLLMAJGLNL()
	{
		if (DGBDNCKNDGK)
		{
			Singleton<CFJIDOGOJDE>.Instance.INBCJIDGFJL();
			DGBDNCKNDGK = false;
			return true;
		}
		return false;
	}
}
