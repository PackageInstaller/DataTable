using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

internal class JBGLABAJHFF : OILMPPCEINN, GBGKODMIKAO, KFINOEEEPJJ, ODNDGNACLCE
{
	private class NNDBFKACIMK
	{
		private readonly Queue<DCDGFNLILCJ> LJPGLEGGOOL = new Queue<DCDGFNLILCJ>();

		private readonly JBGLABAJHFF EFFCDELKGKN;

		public readonly long GFOOCHEGJGC;

		private DCDGFNLILCJ PCABPNAEHJD;

		private DCDGFNLILCJ ONKEICNIOJF;

		private DCDGFNLILCJ ACGEEBHFAAC;

		public bool CHBHOPHEGHL()
		{
			if (ACGEEBHFAAC == null && !GFFCMAFOLLD() && ONKEICNIOJF == null)
			{
				return PCABPNAEHJD == null;
			}
			return false;
		}

		private void KMDEGGEEDPL()
		{
			ACGEEBHFAAC = LJPGLEGGOOL.Dequeue();
		}

		public NNDBFKACIMK(long FDNLLFPJDHD, JBGLABAJHFF FKEGMDANMDI)
		{
			GFOOCHEGJGC = FDNLLFPJDHD;
			EFFCDELKGKN = FKEGMDANMDI;
		}

		private void HKGJJAAIPFE(DCDGFNLILCJ FJIJPJEHALB)
		{
			LJPGLEGGOOL.Enqueue(FJIJPJEHALB);
			if (FOMPFFHJJJM())
			{
				ACGEEBHFAAC.Update();
				GDBBJCACCJM();
			}
		}

		private bool FOMPFFHJJJM()
		{
			GDBBJCACCJM();
			if (ACGEEBHFAAC == null && GFFCMAFOLLD() && EFFCDELKGKN.PFKNNPKMKEE(LJPGLEGGOOL.Peek().AGDLCHJMLEI, this))
			{
				KMDEGGEEDPL();
				ACGEEBHFAAC.DGFCIHCNDKP();
				return true;
			}
			return false;
		}

		public bool OBAOADEGCHK()
		{
			if (ACGEEBHFAAC != null && !ACGEEBHFAAC.GHMDAAPAMHM)
			{
				return false;
			}
			if (!GFFCMAFOLLD())
			{
				return true;
			}
			foreach (DCDGFNLILCJ item in LJPGLEGGOOL)
			{
				if (!item.GHMDAAPAMHM)
				{
					return true;
				}
			}
			return false;
		}

		public void Update()
		{
			GMOILGENFOO();
			do
			{
				FOMPFFHJJJM();
				if (ACGEEBHFAAC != null && !ACGEEBHFAAC.EJDNGDNKGOK())
				{
					ACGEEBHFAAC.Update();
				}
				GDBBJCACCJM();
			}
			while (ACGEEBHFAAC == null && GFFCMAFOLLD());
		}

		private bool GFFCMAFOLLD()
		{
			return LJPGLEGGOOL.Count > 0;
		}

		private void GDBBJCACCJM()
		{
			if (ACGEEBHFAAC != null && ACGEEBHFAAC.EJDNGDNKGOK())
			{
				EFFCDELKGKN.HFMFMJFHBNH(ACGEEBHFAAC.AGDLCHJMLEI, this);
				ACGEEBHFAAC = null;
			}
		}

		private void LFEOMGJAECE(BAEJBOKLMCG HPMLNBKMDLG)
		{
			PCABPNAEHJD = HPMLNBKMDLG;
			GMOILGENFOO();
		}

		public void NIJCKENBIHJ()
		{
			foreach (DCDGFNLILCJ item in LJPGLEGGOOL)
			{
				EFFCDELKGKN.EPJEPOJJONF(item.AGDLCHJMLEI, this);
				item.CMDIPCEEPHO();
			}
			LJPGLEGGOOL.Clear();
			ACGEEBHFAAC?.CMDIPCEEPHO();
			ACGEEBHFAAC = null;
			if (ONKEICNIOJF != null)
			{
				EFFCDELKGKN.EPJEPOJJONF(ONKEICNIOJF.AGDLCHJMLEI, this);
				ONKEICNIOJF?.CMDIPCEEPHO();
				ONKEICNIOJF = null;
			}
			PCABPNAEHJD = null;
		}

		private void GMOILGENFOO()
		{
			if (PCABPNAEHJD != null && EFFCDELKGKN.PFKNNPKMKEE(PCABPNAEHJD.AGDLCHJMLEI, this))
			{
				ONKEICNIOJF = PCABPNAEHJD;
				PCABPNAEHJD = null;
				ONKEICNIOJF.DGFCIHCNDKP();
			}
			ONKEICNIOJF?.Update();
			if (ONKEICNIOJF != null && ONKEICNIOJF.EJDNGDNKGOK())
			{
				EFFCDELKGKN.HFMFMJFHBNH(ONKEICNIOJF.AGDLCHJMLEI, this);
				ONKEICNIOJF = null;
			}
		}

		public void AODNOCGAJNE(DCDGFNLILCJ FJIJPJEHALB)
		{
			if (FJIJPJEHALB != null)
			{
				if (!FJIJPJEHALB.NCHPFOOOJIJ())
				{
					NKPCJIMOOLG.NHADPLDNKPF($"角色{FJIJPJEHALB.GPBNJHGOAIM()}已经标记为死亡,收到意外指令{FJIJPJEHALB.GetType()}");
					FJIJPJEHALB.HOBJOPKIAIN(JEOCDBIGPGD: false);
				}
				else if (FJIJPJEHALB.NNIFNFOKFHF())
				{
					NKPCJIMOOLG.HCACLDKOOCC($"角色{FJIJPJEHALB.GPBNJHGOAIM()}处于后台模式中，模型未加载无法执行任何动作,收到意外指令{FJIJPJEHALB.GetType()}");
					FJIJPJEHALB.HOBJOPKIAIN(JEOCDBIGPGD: false);
				}
				else if (FJIJPJEHALB is BAEJBOKLMCG hPMLNBKMDLG)
				{
					LFEOMGJAECE(hPMLNBKMDLG);
				}
				else
				{
					HKGJJAAIPFE(FJIJPJEHALB);
				}
			}
		}

		public string NKCAAIDLKAG()
		{
			if (ACGEEBHFAAC != null && !ACGEEBHFAAC.EJDNGDNKGOK())
			{
				return "running:" + ACGEEBHFAAC.GetType().Name;
			}
			if (GFFCMAFOLLD())
			{
				return $"pending:{LJPGLEGGOOL.Count}, head:{LJPGLEGGOOL.Peek().GetType().Name}";
			}
			if (ONKEICNIOJF != null)
			{
				return "deadCmd:" + ONKEICNIOJF.GetType().Name;
			}
			if (PCABPNAEHJD != null)
			{
				return "deadCmdReady:" + PCABPNAEHJD.GetType().Name;
			}
			return "unknown";
		}
	}

	[CompilerGenerated]
	private sealed class HOMKPLKNOPK
	{
		public long roleId;

		public HOMKPLKNOPK()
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

		internal bool LCKJKABHKHH(NNDBFKACIMK t)
		{
			return roleId == t.GFOOCHEGJGC;
		}
	}

	private readonly Dictionary<BMMAPBPDKFG, List<NNDBFKACIMK>> NFCOJONKNJF = new Dictionary<BMMAPBPDKFG, List<NNDBFKACIMK>>();

	private readonly List<NNDBFKACIMK> OEFEOGMJJCO = new List<NNDBFKACIMK>();

	private readonly List<DCDGFNLILCJ> BDJNHAJHFIC = new List<DCDGFNLILCJ>();

	[CompilerGenerated]
	private INNEPKDCCGK OPMHKOOAIGF__BackingField;

	private bool HCDLPBOPLND = true;

	private bool MABFEEPJCKJ;

	public INNEPKDCCGK LBAGFFMFJLC
	{
		[CompilerGenerated]
		get
		{
			return OPMHKOOAIGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPMHKOOAIGF__BackingField = value;
		}
	}

	public bool CHBHOPHEGHL()
	{
		return HCDLPBOPLND;
	}

	private void NEKAHPNJACM(DCDGFNLILCJ IPGDKGJKDNO)
	{
		NNDBFKACIMK nNDBFKACIMK = DCEFHFBPCKK(IPGDKGJKDNO.GPBNJHGOAIM());
		if (nNDBFKACIMK != null)
		{
			nNDBFKACIMK.AODNOCGAJNE(IPGDKGJKDNO);
			return;
		}
		nNDBFKACIMK = new NNDBFKACIMK(IPGDKGJKDNO.GPBNJHGOAIM(), this);
		nNDBFKACIMK.AODNOCGAJNE(IPGDKGJKDNO);
		if (MABFEEPJCKJ)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"在动作执行中途添加了新的command:{IPGDKGJKDNO} 操作不合法 请检查");
		}
		else
		{
			OEFEOGMJJCO.Add(nNDBFKACIMK);
		}
	}

	private NNDBFKACIMK DCEFHFBPCKK(long MGCHOMNCHKJ)
	{
		HOMKPLKNOPK CS_0024_003C_003E8__locals2 = new HOMKPLKNOPK();
		CS_0024_003C_003E8__locals2.roleId = MGCHOMNCHKJ;
		return OEFEOGMJJCO.FirstOrDefault((NNDBFKACIMK t) => CS_0024_003C_003E8__locals2.roleId == t.GFOOCHEGJGC);
	}

	public void BDECHJFFIKO(DCDGFNLILCJ FJIJPJEHALB)
	{
		if (FJIJPJEHALB != null)
		{
			FJIJPJEHALB.DGFCIHCNDKP();
			BDJNHAJHFIC.Add(FJIJPJEHALB);
		}
	}

	public void CDAODFOACIO(long MGCHOMNCHKJ)
	{
		DCEFHFBPCKK(MGCHOMNCHKJ)?.NIJCKENBIHJ();
	}

	public string KLOOONCFGJK()
	{
		if (HCDLPBOPLND)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (NNDBFKACIMK item in OEFEOGMJJCO)
		{
			if (item != null && !item.CHBHOPHEGHL())
			{
				stringBuilder.Append($"[MakerID:{item.GFOOCHEGJGC} {item.NKCAAIDLKAG()}] ");
			}
		}
		return stringBuilder.ToString();
	}

	public void JHEMINPNMKO()
	{
		if (OEFEOGMJJCO != null && OEFEOGMJJCO.Count > 0)
		{
			OEFEOGMJJCO.Clear();
		}
		foreach (KeyValuePair<BMMAPBPDKFG, List<NNDBFKACIMK>> item in NFCOJONKNJF)
		{
			global::CBJBMMNFNCJ<List<NNDBFKACIMK>>.ReleaseGlobal(item.Value);
		}
		NFCOJONKNJF.Clear();
		HCDLPBOPLND = true;
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		this.LBAGFFMFJLC = LBAGFFMFJLC;
	}

	public void PMGDPILBKOB(DCDGFNLILCJ IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO != null)
		{
			NEKAHPNJACM(IPGDKGJKDNO);
			HCDLPBOPLND = false;
		}
	}

	public bool KGMBFFGHNDI(long MGCHOMNCHKJ)
	{
		return DCEFHFBPCKK(MGCHOMNCHKJ)?.CHBHOPHEGHL() ?? true;
	}

	public void Update()
	{
		bool hCDLPBOPLND = true;
		MABFEEPJCKJ = true;
		foreach (NNDBFKACIMK item in OEFEOGMJJCO)
		{
			item.Update();
			if (!item.CHBHOPHEGHL())
			{
				hCDLPBOPLND = false;
			}
		}
		HCDLPBOPLND = hCDLPBOPLND;
		MABFEEPJCKJ = false;
		GEIDDGEIJOB();
	}

	private void GEIDDGEIJOB()
	{
		for (int i = 0; i < BDJNHAJHFIC.Count; i++)
		{
			if (!BDJNHAJHFIC.get_Item(i).EJDNGDNKGOK())
			{
				BDJNHAJHFIC.get_Item(i).Update();
				continue;
			}
			BDJNHAJHFIC.RemoveAt(i);
			i--;
		}
	}

	private void EPJEPOJJONF(BMMAPBPDKFG AGDLCHJMLEI, NNDBFKACIMK LHNLBNABPBD)
	{
		if (AGDLCHJMLEI != BMMAPBPDKFG.None && NFCOJONKNJF.TryGetValue(AGDLCHJMLEI, out var value) && value.Contains(LHNLBNABPBD))
		{
			value.Remove(LHNLBNABPBD);
		}
	}

	private void HFMFMJFHBNH(BMMAPBPDKFG AGDLCHJMLEI, NNDBFKACIMK LHNLBNABPBD)
	{
		if (AGDLCHJMLEI != BMMAPBPDKFG.None)
		{
			if (NFCOJONKNJF.TryGetValue(AGDLCHJMLEI, out var value) && value.get_Item(0) == LHNLBNABPBD)
			{
				value.RemoveAt(0);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("错误的释放调用");
			}
		}
	}

	public void AGOCBNJKFCJ()
	{
		foreach (NNDBFKACIMK item in OEFEOGMJJCO)
		{
			item.NIJCKENBIHJ();
		}
	}

	public bool CFDDIJBHHKN()
	{
		foreach (NNDBFKACIMK item in OEFEOGMJJCO)
		{
			if (!item.OBAOADEGCHK())
			{
				return false;
			}
		}
		return true;
	}

	public void Release()
	{
		foreach (KeyValuePair<BMMAPBPDKFG, List<NNDBFKACIMK>> item in NFCOJONKNJF)
		{
			global::CBJBMMNFNCJ<List<NNDBFKACIMK>>.ReleaseGlobal(item.Value);
		}
		NFCOJONKNJF.Clear();
		OEFEOGMJJCO.Clear();
		BDJNHAJHFIC.Clear();
	}

	private bool PFKNNPKMKEE(BMMAPBPDKFG AGDLCHJMLEI, NNDBFKACIMK LHNLBNABPBD)
	{
		if (AGDLCHJMLEI == BMMAPBPDKFG.None)
		{
			return true;
		}
		if (!NFCOJONKNJF.TryGetValue(AGDLCHJMLEI, out var value))
		{
			value = global::CBJBMMNFNCJ<List<NNDBFKACIMK>>.BPNNBLKPKGL();
			NFCOJONKNJF.Add(AGDLCHJMLEI, value);
		}
		if (!value.Contains(LHNLBNABPBD))
		{
			value.Add(LHNLBNABPBD);
		}
		return value.get_Item(0) == LHNLBNABPBD;
	}
}
