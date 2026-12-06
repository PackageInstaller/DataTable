using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using MICASDK;
using UnityEngine;

public class GKIBAODEDHB : Singleton<GKIBAODEDHB>
{
	[CompilerGenerated]
	private sealed class DKACEAEDHBI
	{
		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF panelUI;

		public FPMEMJGMAJF callback;

		public DKACEAEDHBI()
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

		internal void KFMHDENDHOH(int netRes)
		{
			panelUI?.DLODMMBEMDK(NGADOECMJMP: true);
			callback?.Invoke(netRes);
		}
	}

	[CompilerGenerated]
	private sealed class CCKBBCNHIGC
	{
		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF panelUI;

		public FPMEMJGMAJF callback;

		public CCKBBCNHIGC()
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

		internal void MMJJAFCKJBJ(int netRes)
		{
			panelUI?.DLODMMBEMDK(NGADOECMJMP: true);
			callback?.Invoke(netRes);
		}
	}

	private AFMCFBKAKGL AGEJHIALINK = new AFMCFBKAKGL();

	private SortedDictionary<uint, KFBHDPPAPPF> LMBAAMLBDJD = new SortedDictionary<uint, KFBHDPPAPPF>();

	private Dictionary<uint, uint> KDLEKBJIAKG = new Dictionary<uint, uint>();

	private RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> IEDFDJEEAME = new RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();

	private RepeatedField<PGCEMCDNEJI> POEDINDGEEO = new RepeatedField<PGCEMCDNEJI>();

	private MapField<uint, int> PNMBIMFKCLE = new MapField<uint, int>();

	private List<uint> FODGMNNHHIG = new List<uint> { 0u, 0u, 0u };

	private RepeatedField<OHKNLEMCBDI> MEILHHFDHCN = new RepeatedField<OHKNLEMCBDI>();

	private List<Dictionary<uint, uint>> MPPDMLILOPO = new List<Dictionary<uint, uint>>();

	[CompilerGenerated]
	private int PFHMFNPLEDG__BackingField;

	public List<Dictionary<uint, uint>> CLAJAPBKPNB
	{
		get
		{
			return MPPDMLILOPO;
		}
		set
		{
			MPPDMLILOPO = value;
		}
	}

	public List<uint> HHIDOPLLENM
	{
		get
		{
			return FODGMNNHHIG;
		}
		set
		{
			FODGMNNHHIG = value;
		}
	}

	public MapField<uint, int> GCJPJIEABIH
	{
		get
		{
			return PNMBIMFKCLE;
		}
		set
		{
			PNMBIMFKCLE = value;
		}
	}

	public RepeatedField<PGCEMCDNEJI> CDLGLPAMBLK
	{
		get
		{
			return POEDINDGEEO;
		}
		set
		{
			POEDINDGEEO = value;
		}
	}

	public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP MMDABBJGEAC => DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>()?.MMDABBJGEAC ?? KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Easy;

	public Dictionary<uint, long> KLFGNAACHHI => DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>()?.MHDJJFBJMPM;

	public SortedDictionary<uint, KFBHDPPAPPF> BIIAPJBKBKE
	{
		get
		{
			return LMBAAMLBDJD;
		}
		set
		{
			LMBAAMLBDJD = value;
		}
	}

	public Dictionary<uint, uint> NIDOOKDEMKK
	{
		get
		{
			return KDLEKBJIAKG;
		}
		set
		{
			KDLEKBJIAKG = value;
		}
	}

	public int KHDOMIMNGLK
	{
		[CompilerGenerated]
		get
		{
			return PFHMFNPLEDG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFHMFNPLEDG__BackingField = value;
		}
	}

	public int FFNKGMIJENG()
	{
		List<FKCIOIHBONG> list = LKPKEOCIFAI.BHDLOBOADPJ.GetList();
		list.Sort(PCLEDGPKGNI);
		for (int i = 0; i < list.Count; i++)
		{
			FKCIOIHBONG oHEJDMOBHPN = list.get_Item(i);
			if (KKGDPAAFLLI(oHEJDMOBHPN) == 1)
			{
				return 1;
			}
		}
		return 0;
	}

	private void AGFEANLPLFF(GHMNLDHPMEL BPNAMLNEDMJ)
	{
		IEDFDJEEAME = BPNAMLNEDMJ.GOCDFGIIOJO;
		POEDINDGEEO = BPNAMLNEDMJ.OJAKCAPLHAF;
		MEILHHFDHCN = BPNAMLNEDMJ.OOBBOHNBMHJ;
		foreach (HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO item in IEDFDJEEAME)
		{
			if (LMBAAMLBDJD.ContainsKey(item.NAKPBDEJJHN))
			{
				LMBAAMLBDJD.Remove(item.NAKPBDEJJHN);
			}
			if (KDLEKBJIAKG.ContainsKey(item.OMPKIALFHKL))
			{
				KDLEKBJIAKG.Remove(item.OMPKIALFHKL);
			}
		}
		for (int i = 0; i < MEILHHFDHCN.Count; i++)
		{
			foreach (KeyValuePair<uint, uint> item2 in MEILHHFDHCN[i].BFKOPJHPBJG)
			{
				if (PNMBIMFKCLE.ContainsKey(item2.Key))
				{
					PNMBIMFKCLE[item2.Key] += (int)item2.Value;
				}
				else
				{
					PNMBIMFKCLE.Add(item2.Key, (int)item2.Value);
				}
			}
		}
		BMEKEACHKEL(MMDABBJGEAC);
	}

	public bool OHPBDFKGHNG(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)MMDABBJGEAC);
		return eOICOPLMKAL.JJDBINEHHEK >= dataById.DHACAOLMDJO;
	}

	public float MKDLFEBBAJJ()
	{
		MapField<uint, int> mapField = Singleton<GKIBAODEDHB>.Instance.GCJPJIEABIH;
		KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP gOBLANCAJHP = MMDABBJGEAC;
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)gOBLANCAJHP);
		float num = 0f;
		foreach (KeyValuePair<uint, int> item in mapField)
		{
			DDCBKGMAOOF dataById2 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item.Key);
			if (dataById2 != null && dataById.KCJGFLMKDJP.Contains(dataById2.OCHMKGPNKPK))
			{
				num += (float)(int)(item.Value * dataById2.DEFOAMHMDLH);
			}
		}
		return num;
	}

	private int PCLEDGPKGNI(FKCIOIHBONG MDLJCPCEJCM, FKCIOIHBONG JNMGEKPDOCF)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCB*/;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HHHELBLCCEO>(AFKDMDMGOAJ.MsgScDarkZoneGetContract, DHCPIDFPLLO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OIMOFEIOHOD>(AFKDMDMGOAJ.MsgScDarkZoneSetContract, LOEGILPIEAD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GHMNLDHPMEL>(AFKDMDMGOAJ.MsgScDarkZoneEndContract, AGFEANLPLFF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CPMCPDJBPBJ>(AFKDMDMGOAJ.MsgScDarkZoneSetWeeklyDifficulty, IHAGCOODCCI);
	}

	public int COENPFOBBFM()
	{
		int result = 0;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (KeyValuePair<uint, KFBHDPPAPPF> item in LMBAAMLBDJD)
		{
			long num2 = item.Value.OLFFCCHBKAN;
			FKCIOIHBONG dataById = LKPKEOCIFAI.BHDLOBOADPJ.GetDataById(item.Key);
			if (num - num2 >= dataById.DMBKLALGHNG && EEPMANICDLF(item.Key))
			{
				return 1;
			}
		}
		return result;
	}

	public int KKGDPAAFLLI(FKCIOIHBONG OHEJDMOBHPN)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
		bool flag = KHDOMIMNGLK >= OHEJDMOBHPN.IDHNKHMOEHN;
		bool flag2 = PlayerPrefs.GetInt(text + KOMNJBFFJKB.MJNHOFBCLBJ + OHEJDMOBHPN.BJHIGAPDGBP, 0) == 0;
		if (!(flag & flag2))
		{
			return 0;
		}
		return 1;
	}

	public void JCKHLCPOAKJ(List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> PEIEIOMAKFM, FPMEMJGMAJF JJKNCOLEFOO = null, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF PKOOLHKPPFB = null)
	{
		DKACEAEDHBI CS_0024_003C_003E8__locals5 = new DKACEAEDHBI();
		CS_0024_003C_003E8__locals5.panelUI = PKOOLHKPPFB;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		HGMNOFCHBOL hGMNOFCHBOL = new HGMNOFCHBOL();
		CS_0024_003C_003E8__locals5.panelUI?.DLODMMBEMDK(NGADOECMJMP: false);
		for (int i = 0; i < PEIEIOMAKFM.Count; i++)
		{
			hGMNOFCHBOL.GOCDFGIIOJO.Add(PEIEIOMAKFM.get_Item(i));
		}
		if (hGMNOFCHBOL.GOCDFGIIOJO.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hGMNOFCHBOL, (int netRes) =>
			{
				CS_0024_003C_003E8__locals5.panelUI?.DLODMMBEMDK(NGADOECMJMP: true);
				CS_0024_003C_003E8__locals5.callback?.Invoke(netRes);
			});
		}
	}

	public bool EEPMANICDLF(uint GKNKCDJLHBA)
	{
		FKCIOIHBONG dataById = LKPKEOCIFAI.BHDLOBOADPJ.GetDataById(GKNKCDJLHBA);
		IHPHEHGDGIB dataById2 = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)MMDABBJGEAC);
		string[] array = dataById.OOBBOHNBMHJ.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			int result = 0;
			int.TryParse(array2[0], out result);
			FNPOJOAHKIE dataById3 = LKPKEOCIFAI.BBPJLGJMCCI.GetDataById(result);
			if (dataById3 == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, int> item in dataById3.OIHOGHDOJED)
			{
				uint key = item.Key;
				HPIMDIDCABE dataById4 = LKPKEOCIFAI.GBBFIPMHLKB.GetDataById(key);
				for (int j = 0; j < dataById4.BJHIGAPDGBP.Count; j++)
				{
					uint num = dataById4.BJHIGAPDGBP[j];
					DDCBKGMAOOF dataById5 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(num);
					if (dataById2.KCJGFLMKDJP.Contains(dataById5.OCHMKGPNKPK))
					{
						if (!PNMBIMFKCLE.TryGetValue(num, out var value))
						{
							return true;
						}
						if (value < dataById5.OHFFKFNEOPP)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public void LICBGBJFOBC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PKODOEABINN dKMPBDOFJNA = new PKODOEABINN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void BMEKEACHKEL(KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP CNIAKPFKFJF)
	{
		FODGMNNHHIG.Clear();
		FODGMNNHHIG.Add(0u);
		FODGMNNHHIG.Add(0u);
		FODGMNNHHIG.Add(0u);
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)CNIAKPFKFJF);
		if (dataById == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item in PNMBIMFKCLE)
		{
			DDCBKGMAOOF dataById2 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item.Key);
			if (dataById2 != null && dataById.KCJGFLMKDJP.Contains(dataById2.OCHMKGPNKPK))
			{
				switch (dataById2.BDHJCNLOHKE)
				{
				case 1u:
					FODGMNNHHIG.get_Item(0) += (uint)item.Value;
					break;
				case 2u:
					FODGMNNHHIG.get_Item(1) += (uint)item.Value;
					break;
				case 3u:
					FODGMNNHHIG.get_Item(2) += (uint)item.Value;
					break;
				}
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		AGEJHIALINK = new AFMCFBKAKGL();
		LMBAAMLBDJD.Clear();
		IEDFDJEEAME.Clear();
		POEDINDGEEO.Clear();
		PNMBIMFKCLE.Clear();
		FODGMNNHHIG.Clear();
		MEILHHFDHCN.Clear();
		MPPDMLILOPO.Clear();
	}

	public Vector3 DNAPMHGODMK()
	{
		if (GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.WIN)
		{
			return GFInput.mousePosition;
		}
		if (GFInput.touchCount > 0)
		{
			return GFInput.touches[0].position;
		}
		return Vector3.zero;
	}

	private void LOEGILPIEAD(OIMOFEIOHOD BPNAMLNEDMJ)
	{
		for (int i = 0; i < BPNAMLNEDMJ.GNFCOGGNDKE.EGKJMDMJCGL.Count; i++)
		{
			KFBHDPPAPPF kFBHDPPAPPF = BPNAMLNEDMJ.GNFCOGGNDKE.EGKJMDMJCGL[i];
			uint key = kFBHDPPAPPF.NAKPBDEJJHN;
			uint key2 = kFBHDPPAPPF.OMPKIALFHKL;
			if (LMBAAMLBDJD.ContainsKey(key))
			{
				LMBAAMLBDJD.set_Item(key, kFBHDPPAPPF);
			}
			else
			{
				LMBAAMLBDJD.Add(key, kFBHDPPAPPF);
			}
			if (KDLEKBJIAKG.ContainsKey(kFBHDPPAPPF.OMPKIALFHKL))
			{
				KDLEKBJIAKG.set_Item(key2, kFBHDPPAPPF.NAKPBDEJJHN);
			}
			else
			{
				KDLEKBJIAKG.Add(kFBHDPPAPPF.OMPKIALFHKL, kFBHDPPAPPF.NAKPBDEJJHN);
			}
		}
	}

	public void BKGLAJBNEGB(AFMCFBKAKGL BDJMPIDAPMD)
	{
		if (BDJMPIDAPMD != null)
		{
			MEILHHFDHCN = BDJMPIDAPMD.MINHIOFOBFF;
		}
	}

	public bool GNAFHFGIAGH(uint GKNKCDJLHBA)
	{
		FKCIOIHBONG dataById = LKPKEOCIFAI.BHDLOBOADPJ.GetDataById(GKNKCDJLHBA);
		if (!LMBAAMLBDJD.TryGetValue(GKNKCDJLHBA, out var value))
		{
			return false;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - value.OLFFCCHBKAN >= dataById.DMBKLALGHNG;
	}

	public float JAPKKKCPNGC(int MMDABBJGEAC)
	{
		MapField<uint, int> mapField = Singleton<GKIBAODEDHB>.Instance.GCJPJIEABIH;
		float num = 0f;
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById(MMDABBJGEAC);
		if (dataById == null)
		{
			return 0f;
		}
		foreach (KeyValuePair<uint, int> item in mapField)
		{
			DDCBKGMAOOF dataById2 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item.Key);
			if (dataById2 != null && dataById.KCJGFLMKDJP.Contains(dataById2.OCHMKGPNKPK))
			{
				num += (float)(int)(item.Value * dataById2.DEFOAMHMDLH);
			}
		}
		float num2 = IEGCBBKDGGE();
		if (num > num2)
		{
			num = num2;
		}
		return (int)(num / num2 * 100f);
	}

	public uint BOKOBBLJPIO(uint GLMHFKJLMDP)
	{
		if (!KDLEKBJIAKG.TryGetValue(GLMHFKJLMDP, out var value) || value == 0)
		{
			return 0u;
		}
		if (!LMBAAMLBDJD.TryGetValue(value, out var value2) || value2 == null)
		{
			return 0u;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		FKCIOIHBONG dataById = LKPKEOCIFAI.BHDLOBOADPJ.GetDataById(value);
		if (num - value2.OLFFCCHBKAN >= dataById.CNHNFJHFNBG)
		{
			return 2u;
		}
		return 1u;
	}

	public void LJDFBGGCKFN(List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> PEIEIOMAKFM, FPMEMJGMAJF JJKNCOLEFOO = null, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF PKOOLHKPPFB = null)
	{
		CCKBBCNHIGC CS_0024_003C_003E8__locals5 = new CCKBBCNHIGC();
		CS_0024_003C_003E8__locals5.panelUI = PKOOLHKPPFB;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		BCLDAHOCDHL bCLDAHOCDHL = new BCLDAHOCDHL();
		CS_0024_003C_003E8__locals5.panelUI?.DLODMMBEMDK(NGADOECMJMP: false);
		for (int i = 0; i < PEIEIOMAKFM.Count; i++)
		{
			bCLDAHOCDHL.GOCDFGIIOJO.Add(PEIEIOMAKFM.get_Item(i));
		}
		if (bCLDAHOCDHL.GOCDFGIIOJO.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bCLDAHOCDHL, (int netRes) =>
			{
				CS_0024_003C_003E8__locals5.panelUI?.DLODMMBEMDK(NGADOECMJMP: true);
				CS_0024_003C_003E8__locals5.callback?.Invoke(netRes);
			});
		}
	}

	private void IHAGCOODCCI(CPMCPDJBPBJ BPNAMLNEDMJ)
	{
		BMEKEACHKEL(BPNAMLNEDMJ.MMDABBJGEAC);
	}

	public void GIMCAIKCAAC(uint GKNKCDJLHBA)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() + KOMNJBFFJKB.MJNHOFBCLBJ + GKNKCDJLHBA, 1);
	}

	public void DHCPIDFPLLO(HHHELBLCCEO BPNAMLNEDMJ)
	{
		AGEJHIALINK = BPNAMLNEDMJ.GNFCOGGNDKE;
		LMBAAMLBDJD.Clear();
		KDLEKBJIAKG.Clear();
		for (int i = 0; i < AGEJHIALINK.EGKJMDMJCGL.Count; i++)
		{
			LMBAAMLBDJD.Add(AGEJHIALINK.EGKJMDMJCGL[i].NAKPBDEJJHN, AGEJHIALINK.EGKJMDMJCGL[i]);
			KDLEKBJIAKG.Add(AGEJHIALINK.EGKJMDMJCGL[i].OMPKIALFHKL, AGEJHIALINK.EGKJMDMJCGL[i].NAKPBDEJJHN);
		}
	}

	public bool ODJDMGEJNIG(uint GLMHFKJLMDP)
	{
		if (KDLEKBJIAKG.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value != 0;
		}
		return false;
	}

	public void MLMJFMGEMHM(int CNIAKPFKFJF)
	{
		MPPDMLILOPO.Clear();
		MPPDMLILOPO.Add(new Dictionary<uint, uint>());
		MPPDMLILOPO.Add(new Dictionary<uint, uint>());
		MPPDMLILOPO.Add(new Dictionary<uint, uint>());
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById(CNIAKPFKFJF);
		foreach (KeyValuePair<uint, int> item in PNMBIMFKCLE)
		{
			DDCBKGMAOOF dataById2 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item.Key);
			if (dataById2 == null || !dataById.KCJGFLMKDJP.Contains(dataById2.OCHMKGPNKPK))
			{
				continue;
			}
			int value = item.Value;
			for (int i = 0; i < dataById2.NLDIEBOKMDP.OMLJOLDNBOE.Count; i++)
			{
				uint key = dataById2.NLDIEBOKMDP.OMLJOLDNBOE[i];
				uint num = dataById2.NLDIEBOKMDP.DNKINNAGKKE[i];
				Dictionary<uint, uint> dictionary = MPPDMLILOPO.get_Item((int)(dataById2.BDHJCNLOHKE - 1));
				if (dictionary.ContainsKey(key))
				{
					dictionary.get_Item(key) += (uint)(int)(num * value);
				}
				else
				{
					dictionary.Add(key, (uint)(num * value));
				}
			}
		}
	}

	public void FNIOHCBMLJJ(Dictionary<uint, int> DDFHJBPLMJN)
	{
		PNMBIMFKCLE.Clear();
		foreach (KeyValuePair<uint, int> item in DDFHJBPLMJN)
		{
			PNMBIMFKCLE.Add(item.Key, item.Value);
		}
		BMEKEACHKEL(MMDABBJGEAC);
	}

	public float IEGCBBKDGGE()
	{
		KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP gOBLANCAJHP = MMDABBJGEAC;
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)gOBLANCAJHP);
		float num = 0f;
		if (dataById != null)
		{
			for (int i = 0; i < dataById.KCJGFLMKDJP.Count; i++)
			{
				LGHIFBBMNPM dataById2 = LKPKEOCIFAI.CNLOECNBJBM.GetDataById(dataById.KCJGFLMKDJP[i]);
				for (int j = 0; j < dataById2.BJHIGAPDGBP.Count; j++)
				{
					DDCBKGMAOOF dataById3 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(dataById2.BJHIGAPDGBP[j]);
					if (dataById.CMKKMLNGLIA.Contains(dataById3.KJAMBGNNONE))
					{
						num += (float)(int)(dataById3.OHFFKFNEOPP * dataById3.DEFOAMHMDLH);
					}
				}
			}
		}
		return num;
	}
}
