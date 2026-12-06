using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class IEFEMBDAAII : NNMDFGDHBIO
{
	private class LHFFBGMFJLF
	{
		public readonly int HHDOMMMECFG;

		public int EMDGBDJKJKE;

		public HashSet<IHOLFPCHAGL> IIHCPMPNBFD;

		public HashSet<IHOLFPCHAGL> GGJODNCNCLG;

		public HashSet<IHOLFPCHAGL> LAINMCKJJHK;

		public HashSet<IHOLFPCHAGL> HHBMAOCGKEH;

		public HashSet<IHOLFPCHAGL> LEPJPIBFADD;

		public float HHHOBADEHJJ;

		public float HGLOOCAEAFK;

		public bool GPLALFMHHMK
		{
			get
			{
				HashSet<IHOLFPCHAGL> iIHCPMPNBFD = IIHCPMPNBFD;
				if (iIHCPMPNBFD == null || iIHCPMPNBFD.Count <= 0)
				{
					HashSet<IHOLFPCHAGL> gGJODNCNCLG = GGJODNCNCLG;
					if (gGJODNCNCLG == null || gGJODNCNCLG.Count <= 0)
					{
						HashSet<IHOLFPCHAGL> lAINMCKJJHK = LAINMCKJJHK;
						if (lAINMCKJJHK == null || lAINMCKJJHK.Count <= 0)
						{
							HashSet<IHOLFPCHAGL> hHBMAOCGKEH = HHBMAOCGKEH;
							if (hHBMAOCGKEH == null || hHBMAOCGKEH.Count <= 0)
							{
								HashSet<IHOLFPCHAGL> lEPJPIBFADD = LEPJPIBFADD;
								if (lEPJPIBFADD == null)
								{
									return false;
								}
								return lEPJPIBFADD.Count > 0;
							}
						}
					}
				}
				return true;
			}
		}

		public LHFFBGMFJLF(int BKAIJJNILGJ, int JJHIEGJDPCP)
		{
			HHDOMMMECFG = BKAIJJNILGJ;
			EMDGBDJKJKE = JJHIEGJDPCP;
		}

		public void BCAPDAOGDPO(HashSet<IHOLFPCHAGL> JPFCMHEDDEJ, IEFEMBDAAII NKJPCIIEFCH = null)
		{
			if (JPFCMHEDDEJ == null)
			{
				return;
			}
			foreach (IHOLFPCHAGL item in JPFCMHEDDEJ)
			{
				if (NKJPCIIEFCH != null && NKJPCIIEFCH.IAECDOKPFFL)
				{
					break;
				}
				item.BCAPDAOGDPO();
			}
		}

		public bool GPLFFFCJLOP(HashSet<IHOLFPCHAGL> JPFCMHEDDEJ)
		{
			if (JPFCMHEDDEJ != null)
			{
				return JPFCMHEDDEJ.Count > 0;
			}
			return false;
		}
	}

	private class MNFJBFBOMJF
	{
		public bool HGPDMFGKHNC;

		public readonly HashSet<int> FIEDCPEEAPO = new HashSet<int>();
	}

	private const float LHDCNEBHNKJ = 0.5f;

	private const float KBABIFDGFIE = 1f;

	private string PHGEBHDAJPD;

	private bool KPGAKHIKMJC;

	private readonly HashSet<object> GCCPKIMGMOB = new HashSet<object>();

	private bool LBOBOOFNJIE;

	private bool MPPODPFAKAE;

	private HashSet<LHFFBGMFJLF> FCJOBPPFALO = new HashSet<LHFFBGMFJLF>();

	private Dictionary<int, LHFFBGMFJLF> EBIJIPKNCIC = new Dictionary<int, LHFFBGMFJLF>(34);

	private bool DJILIAALAOC;

	private HashSet<IHOLFPCHAGL> BDFCOLAPMEF = new HashSet<IHOLFPCHAGL>();

	private HashSet<IHOLFPCHAGL> BMPEEOGNBIB = new HashSet<IHOLFPCHAGL>();

	private Dictionary<int, int> NBHCPINPHNB = new Dictionary<int, int>();

	private Dictionary<int, Action<KeyCode>> GMMMFHJDEEP = new Dictionary<int, Action<KeyCode>>();

	private readonly Dictionary<object, MNFJBFBOMJF> GNALPEAJBFK = new Dictionary<object, MNFJBFBOMJF>();

	private readonly Stack<MNFJBFBOMJF> LNLOILDAHPN = new Stack<MNFJBFBOMJF>();

	private readonly HashSet<int> FPFILLKMBGC = new HashSet<int>();

	private readonly HashSet<int> EKPFHPKMJIP = new HashSet<int>();

	private readonly HashSet<int> NCLODEKCBFL = new HashSet<int>();

	private readonly HashSet<int> HNPFIJDCDIF = new HashSet<int>();

	private bool NDMFCHKJGPK;

	private HashSet<LIJGIMLCPOL> NFEGMJAHBOH = new HashSet<LIJGIMLCPOL>();

	public const uint OBEACKFFOHN = 4u;

	public const uint GBEOAKKAFGF = 10u;

	private const uint AAMPMIOPAKM = 5u;

	private bool FNFAJOCLLPN;

	private float HDFKJOJEOAP;

	public bool MEHMJEPCHEE => GCCPKIMGMOB.Count > 0;

	private bool IAECDOKPFFL
	{
		get
		{
			if (HPCDKOOPMHD && LBOBOOFNJIE)
			{
				return MPPODPFAKAE;
			}
			return true;
		}
	}

	public bool BNDMGJOGHKI => FNFAJOCLLPN;

	public bool PGOIGIPOGLB => HDFKJOJEOAP > 0f;

	public float DAPLJLJOFGM => HDFKJOJEOAP;

	public int GEBPKIFPDIA => FPFILLKMBGC.Count;

	public bool HPCDKOOPMHD
	{
		get
		{
			if (KPGAKHIKMJC && !MEHMJEPCHEE)
			{
				return !EIHHPPAADKL.DGNIOFIBODL;
			}
			return false;
		}
	}

	private void HMJFKFNDNAE(MNFJBFBOMJF MODJLNFBHEH)
	{
		if (MODJLNFBHEH != null)
		{
			MODJLNFBHEH.FIEDCPEEAPO.Clear();
			LNLOILDAHPN.Push(MODJLNFBHEH);
		}
	}

	private bool GDCDAENMIPP(IHOLFPCHAGL MGECHKNIMJO)
	{
		int key = (int)MGECHKNIMJO.OMLJOLDNBOE;
		if (!EBIJIPKNCIC.TryGetValue(key, out var value))
		{
			return false;
		}
		HashSet<IHOLFPCHAGL> hashSet;
		switch (MGECHKNIMJO.PGLFKGMIOIB)
		{
		case OAFLPPPGJKF.Down:
			hashSet = value.IIHCPMPNBFD;
			break;
		case OAFLPPPGJKF.Hold:
			hashSet = value.GGJODNCNCLG;
			break;
		case OAFLPPPGJKF.Up:
			hashSet = value.LAINMCKJJHK;
			break;
		case OAFLPPPGJKF.Click:
			hashSet = value.HHBMAOCGKEH;
			break;
		case OAFLPPPGJKF.DoubleClick:
			hashSet = value.LEPJPIBFADD;
			break;
		default:
			return false;
		}
		if (hashSet == null)
		{
			return false;
		}
		if (!hashSet.Contains(MGECHKNIMJO))
		{
			return false;
		}
		hashSet.Remove(MGECHKNIMJO);
		if (!value.GPLALFMHHMK)
		{
			FCJOBPPFALO.Remove(value);
			EBIJIPKNCIC.Remove((int)MGECHKNIMJO.OMLJOLDNBOE);
		}
		return true;
	}

	public bool LAPPEDDDPGD(AMGPMBCLBIO BKAIJJNILGJ, out KeyCode CLPIBAHMDDP)
	{
		bool flag = NBHCPINPHNB.TryGetValue((int)BKAIJJNILGJ, out var value);
		if (!flag)
		{
			CLPIBAHMDDP = KeyCode.None;
			ICGIBJMKKJL.JDBICMFCDPD($"EInputKey:{BKAIJJNILGJ} not KeyCode");
			return flag;
		}
		CLPIBAHMDDP = (KeyCode)value;
		return flag;
	}

	private void BGMFCCHGGAN(AMGPMBCLBIO BKAIJJNILGJ)
	{
		bool flag = DHFJFIGDGJO(BKAIJJNILGJ, out var JJHIEGJDPCP);
		NBHCPINPHNB.Add((int)BKAIJJNILGJ, JJHIEGJDPCP);
		if (!flag)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"EInputKey:{BKAIJJNILGJ} not KeyCode");
		}
	}

	public void MFLKIGNCGGK(AMGPMBCLBIO BKAIJJNILGJ, Action<KeyCode> GPHEPPFMBNF, bool FIBBJGGLJBM = true)
	{
		if (GPHEPPFMBNF != null)
		{
			if (GMMMFHJDEEP.TryGetValue((int)BKAIJJNILGJ, out var value))
			{
				GMMMFHJDEEP.set_Item((int)BKAIJJNILGJ, (Action<KeyCode>)Delegate.Combine(value, GPHEPPFMBNF));
			}
			else
			{
				GMMMFHJDEEP.set_Item((int)BKAIJJNILGJ, GPHEPPFMBNF);
			}
			if (FIBBJGGLJBM)
			{
				LAPPEDDDPGD(BKAIJJNILGJ, out var CLPIBAHMDDP);
				GPHEPPFMBNF(CLPIBAHMDDP);
			}
		}
	}

	public void PEIGKHMIGHN(LIJGIMLCPOL EJONLELGCPD)
	{
		if (!NFEGMJAHBOH.Remove(EJONLELGCPD))
		{
			return;
		}
		foreach (IHOLFPCHAGL item in EJONLELGCPD.JKKGALGKGDB())
		{
			DMAIBPDOCDD.LCCKJLDEKND.HEEJBBBGNNC(item);
		}
	}

	private void NCNHJJJBPEH()
	{
		NCLODEKCBFL.Clear();
		NCLODEKCBFL.UnionWith(FPFILLKMBGC);
		FPFILLKMBGC.Clear();
		NDMFCHKJGPK = false;
		if (GNALPEAJBFK.Count == 0)
		{
			AJDEOKFJFKG();
			NJKPCMCMJMP();
			return;
		}
		bool flag = false;
		EKPFHPKMJIP.Clear();
		foreach (KeyValuePair<object, MNFJBFBOMJF> item in GNALPEAJBFK)
		{
			MNFJBFBOMJF value = item.Value;
			if (value.HGPDMFGKHNC)
			{
				if (!flag)
				{
					flag = true;
					EKPFHPKMJIP.UnionWith(value.FIEDCPEEAPO);
				}
				else
				{
					EKPFHPKMJIP.IntersectWith(value.FIEDCPEEAPO);
				}
			}
		}
		NDMFCHKJGPK = flag;
		if (flag)
		{
			foreach (KeyValuePair<int, int> item2 in NBHCPINPHNB)
			{
				if (!EKPFHPKMJIP.Contains(item2.Key))
				{
					FPFILLKMBGC.Add(item2.Key);
				}
			}
		}
		foreach (KeyValuePair<object, MNFJBFBOMJF> item3 in GNALPEAJBFK)
		{
			MNFJBFBOMJF value2 = item3.Value;
			if (value2.HGPDMFGKHNC)
			{
				continue;
			}
			foreach (int item4 in value2.FIEDCPEEAPO)
			{
				FPFILLKMBGC.Add(item4);
			}
		}
		AJDEOKFJFKG();
		NJKPCMCMJMP();
	}

	private bool LDDOGLDHDKO(int IEELGIJIDAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public override void BIAFEHHDHEF()
	{
		LODNKCGLIPG.MHFBCLFGHEA();
		switch (GameRoot.Instance.AdapterPlatform)
		{
		case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
			FIIGEBEMPIF();
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
			FIIGEBEMPIF();
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
			FIIGEBEMPIF();
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
			FIIGEBEMPIF();
			break;
		}
	}

	private void INGHAPOMALD(int BKAIJJNILGJ, int OINMKNKEEOP)
	{
		if (GMMMFHJDEEP.TryGetValue(BKAIJJNILGJ, out var value))
		{
			value?.Invoke((KeyCode)OINMKNKEEOP);
		}
	}

	public override void DMACILDKJIL()
	{
		KPGAKHIKMJC = true;
		LBOBOOFNJIE = Application.isFocused;
		Singleton<MessageSystemEx>.Instance.AddListener(43020u, FJBBAPEFNDN);
		LGCPDMJEJEE();
	}

	public void KBDIDMBGECK(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && GNALPEAJBFK.TryGetValue(AGFOOEIJDHF, out var value))
		{
			GNALPEAJBFK.Remove(AGFOOEIJDHF);
			HMJFKFNDNAE(value);
			NCNHJJJBPEH();
		}
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (IAECDOKPFFL || FCJOBPPFALO.Count == 0)
		{
			return;
		}
		DJILIAALAOC = true;
		foreach (LHFFBGMFJLF item in FCJOBPPFALO)
		{
			if (IAECDOKPFFL)
			{
				break;
			}
			if (FPFILLKMBGC.Count > 0 && FPFILLKMBGC.Contains(item.HHDOMMMECFG))
			{
				continue;
			}
			if (NGNLNBANIBH(item.EMDGBDJKJKE))
			{
				if (item.GPLFFFCJLOP(item.IIHCPMPNBFD))
				{
					item.BCAPDAOGDPO(item.IIHCPMPNBFD, this);
				}
				item.HHHOBADEHJJ = Time.realtimeSinceStartup;
			}
			if (NGOAAOOHPEI(item.EMDGBDJKJKE) && item.GPLFFFCJLOP(item.GGJODNCNCLG))
			{
				item.BCAPDAOGDPO(item.GGJODNCNCLG, this);
			}
			if (LDDOGLDHDKO(item.EMDGBDJKJKE))
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (item.GPLFFFCJLOP(item.LAINMCKJJHK))
				{
					item.BCAPDAOGDPO(item.LAINMCKJJHK, this);
				}
				if (item.GPLFFFCJLOP(item.HHBMAOCGKEH) && realtimeSinceStartup - item.HHHOBADEHJJ < 0.5f)
				{
					item.BCAPDAOGDPO(item.HHBMAOCGKEH, this);
				}
				if (item.GPLFFFCJLOP(item.LEPJPIBFADD) && realtimeSinceStartup - item.HGLOOCAEAFK < 1f)
				{
					item.BCAPDAOGDPO(item.LEPJPIBFADD, this);
				}
				item.HGLOOCAEAFK = realtimeSinceStartup;
			}
		}
		DJILIAALAOC = false;
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (IHOLFPCHAGL item2 in BDFCOLAPMEF)
			{
				LBHAOGONDPH(item2);
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count > 0)
		{
			foreach (IHOLFPCHAGL item3 in BMPEEOGNBIB)
			{
				GDCDAENMIPP(item3);
			}
			BMPEEOGNBIB.Clear();
		}
		foreach (LIJGIMLCPOL item4 in NFEGMJAHBOH)
		{
			if (IAECDOKPFFL)
			{
				break;
			}
			item4.FMCMKNOCGBK();
		}
	}

	public void DJJNDACEMIM(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && GCCPKIMGMOB.Add(AGFOOEIJDHF))
		{
			DMAIBPDOCDD.CBGABBGMDDL?.MAJIBFHNFPA();
			KNDLCMHBBGP(ALOGCAPCNGF.MainPanelBlocked);
		}
	}

	public bool NOGHPKHNJHP(KeyCode CLPIBAHMDDP)
	{
		if (Input.GetKeyDown(CLPIBAHMDDP))
		{
			return !EPMJKJDEDKB(CLPIBAHMDDP);
		}
		return false;
	}

	public bool JDNAOLFOEJO(KeyCode CLPIBAHMDDP)
	{
		if (Input.GetKey(CLPIBAHMDDP))
		{
			return !EPMJKJDEDKB(CLPIBAHMDDP);
		}
		return false;
	}

	public bool LFNNAENJADC(IHOLFPCHAGL MGECHKNIMJO)
	{
		if (DJILIAALAOC)
		{
			BDFCOLAPMEF.Add(MGECHKNIMJO);
			return false;
		}
		return LBHAOGONDPH(MGECHKNIMJO);
	}

	public bool HEEJBBBGNNC(IHOLFPCHAGL MGECHKNIMJO)
	{
		int key = (int)MGECHKNIMJO.OMLJOLDNBOE;
		if (!EBIJIPKNCIC.TryGetValue(key, out var _))
		{
			return false;
		}
		if (DJILIAALAOC)
		{
			BMPEEOGNBIB.Add(MGECHKNIMJO);
			return true;
		}
		return GDCDAENMIPP(MGECHKNIMJO);
	}

	private void FIIGEBEMPIF()
	{
		LKPKEOCIFAI.AGIEEKFHDMF.ForcePreLoadAll();
		foreach (LBADOFKCMAH item in LKPKEOCIFAI.AGIEEKFHDMF.GetList())
		{
			if (item.OHJLECHDIDJ == 2 || item.OHJLECHDIDJ == 3 || item.OHJLECHDIDJ == 4 || item.OHJLECHDIDJ == 5)
			{
				BGMFCCHGGAN((AMGPMBCLBIO)item.IHCHOJFOAAJ);
			}
		}
	}

	private void FJBBAPEFNDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is MHJIIPMGNOD.NCOFFCIKKAN { FBEPNMGECPC: not null } nCOFFCIKKAN) || nCOFFCIKKAN.FBEPNMGECPC.Count == 0)
		{
			return;
		}
		if (nCOFFCIKKAN.FBEPNMGECPC.ContainsKey(4u))
		{
			KOLKCLNKPHI(IJNPODADIJE(4u));
		}
		if (nCOFFCIKKAN.FBEPNMGECPC.ContainsKey(10u))
		{
			DBDABKNOCIE();
		}
		List<KeyValuePair<int, int>> list = null;
		foreach (KeyValuePair<int, int> item in NBHCPINPHNB)
		{
			int key = item.Key;
			int value = item.Value;
			uint num = Singleton<MHJIIPMGNOD>.Instance.BOAALBAAGOJ((uint)key);
			if (num == 0 || !nCOFFCIKKAN.FBEPNMGECPC.ContainsKey(num))
			{
				continue;
			}
			DHFJFIGDGJO((AMGPMBCLBIO)key, out var JJHIEGJDPCP);
			if (JJHIEGJDPCP != value)
			{
				if (list == null)
				{
					list = new List<KeyValuePair<int, int>>();
				}
				list.Add(new KeyValuePair<int, int>(key, JJHIEGJDPCP));
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item2 in list)
		{
			KGJPKGPIFBE(item2.Key, item2.Value);
		}
	}

	public override void HFDIIEGCJFF()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(43020u, FJBBAPEFNDN);
		KPGAKHIKMJC = false;
		GCCPKIMGMOB.Clear();
		EIHHPPAADKL.NIJCKENBIHJ();
		NIJCKENBIHJ();
	}

	private void DBDABKNOCIE()
	{
		int num;
		switch (Singleton<MHJIIPMGNOD>.Instance.MGPELAKFHJD(10u))
		{
		case 16u:
			num = 1;
			break;
		case 17u:
			num = 2;
			break;
		case 18u:
			num = 3;
			break;
		default:
			HDFKJOJEOAP = 0f;
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PBKDJDIEMAG.EPJJCDJLMMB;
		if (repeatedField.Count == 3)
		{
			num--;
		}
		else if (repeatedField.Count < 4)
		{
			HDFKJOJEOAP = 0f;
			return;
		}
		HDFKJOJEOAP = (float)repeatedField[num] / 1000f;
	}

	private bool EPMJKJDEDKB(KeyCode CLPIBAHMDDP)
	{
		if (GNALPEAJBFK.Count == 0)
		{
			return false;
		}
		if (!NDMFCHKJGPK)
		{
			return HNPFIJDCDIF.Contains((int)CLPIBAHMDDP);
		}
		return true;
	}

	public void DKMDNHCELLM(LIJGIMLCPOL EJONLELGCPD)
	{
		if (!NFEGMJAHBOH.Add(EJONLELGCPD))
		{
			return;
		}
		foreach (IHOLFPCHAGL item in EJONLELGCPD.JKKGALGKGDB())
		{
			DMAIBPDOCDD.LCCKJLDEKND.LFNNAENJADC(item);
		}
	}

	public string CAKMEOCKGCG(int JJHIEGJDPCP)
	{
		KeyCode keyCode = (KeyCode)JJHIEGJDPCP;
		return keyCode.ToString();
	}

	public override void GCJMMKHLHPN(bool LBOBOOFNJIE)
	{
		this.LBOBOOFNJIE = LBOBOOFNJIE;
		KNDLCMHBBGP(LBOBOOFNJIE ? ALOGCAPCNGF.FocusGained : ALOGCAPCNGF.FocusLost);
	}

	private void AJDEOKFJFKG()
	{
		if (FPFILLKMBGC.Count == 0)
		{
			return;
		}
		foreach (LHFFBGMFJLF item in FCJOBPPFALO)
		{
			if (FPFILLKMBGC.Contains(item.HHDOMMMECFG) && !NCLODEKCBFL.Contains(item.HHDOMMMECFG) && item.GPLFFFCJLOP(item.LAINMCKJJHK))
			{
				item.BCAPDAOGDPO(item.LAINMCKJJHK);
			}
		}
	}

	private void LGCPDMJEJEE()
	{
		KOLKCLNKPHI(IJNPODADIJE(4u));
		DBDABKNOCIE();
	}

	private bool NGOAAOOHPEI(int IEELGIJIDAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFB*/;
	}

	public void FKJBMNNPFEM()
	{
		foreach (KeyValuePair<object, MNFJBFBOMJF> item in GNALPEAJBFK)
		{
			HMJFKFNDNAE(item.Value);
		}
		GNALPEAJBFK.Clear();
		FPFILLKMBGC.Clear();
		HNPFIJDCDIF.Clear();
		NDMFCHKJGPK = false;
		NCLODEKCBFL.Clear();
	}

	private static bool IJNPODADIJE(uint DHLHHABHHHN)
	{
		return Singleton<MHJIIPMGNOD>.Instance.MGPELAKFHJD(DHLHHABHHHN) == 5;
	}

	private void KGJPKGPIFBE(int BKAIJJNILGJ, int OINMKNKEEOP)
	{
		NBHCPINPHNB.set_Item(BKAIJJNILGJ, OINMKNKEEOP);
		if (EBIJIPKNCIC.TryGetValue(BKAIJJNILGJ, out var value))
		{
			value.EMDGBDJKJKE = OINMKNKEEOP;
		}
		INGHAPOMALD(BKAIJJNILGJ, OINMKNKEEOP);
		NJKPCMCMJMP();
	}

	private void NJKPCMCMJMP()
	{
		HNPFIJDCDIF.Clear();
		foreach (int item in FPFILLKMBGC)
		{
			if (NBHCPINPHNB.TryGetValue(item, out var value))
			{
				HNPFIJDCDIF.Add(value);
			}
		}
	}

	public void AGNOJJCLJPN(bool NMBFAHLNFFF)
	{
		KPGAKHIKMJC = NMBFAHLNFFF;
		if (!NMBFAHLNFFF)
		{
			KNDLCMHBBGP(ALOGCAPCNGF.MainPanelDisabled);
		}
	}

	public bool NKGAJNAHHDA(KeyCode CLPIBAHMDDP)
	{
		if (HNPFIJDCDIF.Count > 0)
		{
			return HNPFIJDCDIF.Contains((int)CLPIBAHMDDP);
		}
		return false;
	}

	public override void MKIBMFGPFHB(bool MPPODPFAKAE)
	{
		this.MPPODPFAKAE = MPPODPFAKAE;
		KNDLCMHBBGP(MPPODPFAKAE ? ALOGCAPCNGF.ApplicationPaused : ALOGCAPCNGF.ApplicationResumed);
	}

	public void CBMFHHABKAD(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			GCCPKIMGMOB.Remove(AGFOOEIJDHF);
		}
	}

	private void KNDLCMHBBGP(ALOGCAPCNGF IMJEPJKHLDA)
	{
		foreach (LIJGIMLCPOL item in NFEGMJAHBOH)
		{
			item.NIJJGAKDMOE(IMJEPJKHLDA);
		}
	}

	public void OCGOJPKHKCH(object AGFOOEIJDHF, IList<AMGPMBCLBIO> LJPPCHPGGJF, bool DGDIOEGPNOP)
	{
		if (AGFOOEIJDHF != null)
		{
			if (!GNALPEAJBFK.TryGetValue(AGFOOEIJDHF, out var value))
			{
				value = ((LNLOILDAHPN.Count > 0) ? LNLOILDAHPN.Pop() : new MNFJBFBOMJF());
				GNALPEAJBFK.Add(AGFOOEIJDHF, value);
			}
			value.HGPDMFGKHNC = DGDIOEGPNOP;
			value.FIEDCPEEAPO.Clear();
			int num = 0;
			while (LJPPCHPGGJF != null && num < LJPPCHPGGJF.Count)
			{
				value.FIEDCPEEAPO.Add((int)LJPPCHPGGJF.get_Item(num));
				num++;
			}
			NCNHJJJBPEH();
		}
	}

	public void NIJCKENBIHJ()
	{
		EBIJIPKNCIC.Clear();
		FCJOBPPFALO.Clear();
		DJILIAALAOC = false;
		BDFCOLAPMEF.Clear();
		BMPEEOGNBIB.Clear();
		GMMMFHJDEEP.Clear();
		FKJBMNNPFEM();
	}

	public void PDINEENNJFO(AMGPMBCLBIO BKAIJJNILGJ, Action<KeyCode> GPHEPPFMBNF)
	{
		if (GPHEPPFMBNF == null)
		{
			return;
		}
		if (GMMMFHJDEEP.TryGetValue((int)BKAIJJNILGJ, out var value))
		{
			value = (Action<KeyCode>)Delegate.Remove(value, GPHEPPFMBNF);
			if (value == null)
			{
				GMMMFHJDEEP.Remove((int)BKAIJJNILGJ);
			}
			else
			{
				GMMMFHJDEEP.set_Item((int)BKAIJJNILGJ, value);
			}
		}
	}

	private bool DHFJFIGDGJO(AMGPMBCLBIO BKAIJJNILGJ, out int JJHIEGJDPCP)
	{
		List<uint> list = Singleton<MHJIIPMGNOD>.Instance.APDFNBMHHLJ((uint)BKAIJJNILGJ);
		if (list == null || list.Count == 0)
		{
			JJHIEGJDPCP = 0;
			return false;
		}
		JJHIEGJDPCP = (int)list.get_Item(0);
		return true;
	}

	private bool NGNLNBANIBH(int IEELGIJIDAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	private bool LBHAOGONDPH(IHOLFPCHAGL MGECHKNIMJO)
	{
		int num = (int)MGECHKNIMJO.OMLJOLDNBOE;
		if (!EBIJIPKNCIC.TryGetValue(num, out var value))
		{
			if (!NBHCPINPHNB.TryGetValue(num, out var value2))
			{
				return false;
			}
			value = new LHFFBGMFJLF(num, value2);
			FCJOBPPFALO.Add(value);
			EBIJIPKNCIC.Add(num, value);
		}
		switch (MGECHKNIMJO.PGLFKGMIOIB)
		{
		case OAFLPPPGJKF.Down:
			if (value.IIHCPMPNBFD == null)
			{
				value.IIHCPMPNBFD = new HashSet<IHOLFPCHAGL>();
			}
			if (value.IIHCPMPNBFD.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.IIHCPMPNBFD.Add(MGECHKNIMJO);
			break;
		case OAFLPPPGJKF.Hold:
			if (value.GGJODNCNCLG == null)
			{
				value.GGJODNCNCLG = new HashSet<IHOLFPCHAGL>();
			}
			if (value.GGJODNCNCLG.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.GGJODNCNCLG.Add(MGECHKNIMJO);
			break;
		case OAFLPPPGJKF.Up:
			if (value.LAINMCKJJHK == null)
			{
				value.LAINMCKJJHK = new HashSet<IHOLFPCHAGL>();
			}
			if (value.LAINMCKJJHK.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.LAINMCKJJHK.Add(MGECHKNIMJO);
			break;
		case OAFLPPPGJKF.Click:
			if (value.HHBMAOCGKEH == null)
			{
				value.HHBMAOCGKEH = new HashSet<IHOLFPCHAGL>();
			}
			if (value.HHBMAOCGKEH.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.HHBMAOCGKEH.Add(MGECHKNIMJO);
			break;
		case OAFLPPPGJKF.DoubleClick:
			if (value.LEPJPIBFADD == null)
			{
				value.LEPJPIBFADD = new HashSet<IHOLFPCHAGL>();
			}
			if (value.LEPJPIBFADD.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.LEPJPIBFADD.Add(MGECHKNIMJO);
			break;
		default:
			return false;
		}
		return true;
	}

	private void KOLKCLNKPHI(bool IMBDBDFDNLH)
	{
		if (FNFAJOCLLPN != IMBDBDFDNLH)
		{
			FNFAJOCLLPN = IMBDBDFDNLH;
		}
	}
}
