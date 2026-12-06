using System.Collections.Generic;
using CommonFrameWork;
using InputSystem;
using UnityEngine;

public class PEBFFCKKHDF : PFBMJGNNMAN
{
	private class HAOJAMILDBG
	{
		public readonly int EMDGBDJKJKE;

		public HashSet<OHIMIDAKCFI> IIHCPMPNBFD;

		public HashSet<OHIMIDAKCFI> GGJODNCNCLG;

		public HashSet<OHIMIDAKCFI> LAINMCKJJHK;

		public HashSet<OHIMIDAKCFI> HHBMAOCGKEH;

		public HashSet<OHIMIDAKCFI> LEPJPIBFADD;

		public float HHHOBADEHJJ;

		public float HGLOOCAEAFK;

		public bool GPLALFMHHMK
		{
			get
			{
				HashSet<OHIMIDAKCFI> iIHCPMPNBFD = IIHCPMPNBFD;
				if (iIHCPMPNBFD == null || iIHCPMPNBFD.Count <= 0)
				{
					HashSet<OHIMIDAKCFI> gGJODNCNCLG = GGJODNCNCLG;
					if (gGJODNCNCLG == null || gGJODNCNCLG.Count <= 0)
					{
						HashSet<OHIMIDAKCFI> lAINMCKJJHK = LAINMCKJJHK;
						if (lAINMCKJJHK == null || lAINMCKJJHK.Count <= 0)
						{
							HashSet<OHIMIDAKCFI> hHBMAOCGKEH = HHBMAOCGKEH;
							if (hHBMAOCGKEH == null || hHBMAOCGKEH.Count <= 0)
							{
								HashSet<OHIMIDAKCFI> lEPJPIBFADD = LEPJPIBFADD;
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

		public bool GPLFFFCJLOP(HashSet<OHIMIDAKCFI> JPFCMHEDDEJ)
		{
			if (JPFCMHEDDEJ != null)
			{
				return JPFCMHEDDEJ.Count > 0;
			}
			return false;
		}

		public HAOJAMILDBG(int JJHIEGJDPCP)
		{
			EMDGBDJKJKE = JJHIEGJDPCP;
		}

		public void BCAPDAOGDPO(HashSet<OHIMIDAKCFI> JPFCMHEDDEJ)
		{
			if (JPFCMHEDDEJ == null)
			{
				return;
			}
			foreach (OHIMIDAKCFI item in JPFCMHEDDEJ)
			{
				item.BCAPDAOGDPO();
			}
		}
	}

	private const float LHDCNEBHNKJ = 0.5f;

	private const float KBABIFDGFIE = 1f;

	private string PHGEBHDAJPD;

	private bool KPGAKHIKMJC;

	private HashSet<MKNPJGMILJF> GELHKMGECEJ;

	private HashSet<HAOJAMILDBG> FCJOBPPFALO = new HashSet<HAOJAMILDBG>();

	private Dictionary<int, HAOJAMILDBG> EBIJIPKNCIC = new Dictionary<int, HAOJAMILDBG>(39);

	private bool DJILIAALAOC;

	private HashSet<OHIMIDAKCFI> BDFCOLAPMEF = new HashSet<OHIMIDAKCFI>();

	private HashSet<OHIMIDAKCFI> BMPEEOGNBIB = new HashSet<OHIMIDAKCFI>();

	public bool HEEJBBBGNNC(OHIMIDAKCFI MGECHKNIMJO)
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

	public override void GHPCAEGMIMN()
	{
		KPGAKHIKMJC = true;
	}

	private bool NGNLNBANIBH(int IEELGIJIDAL)
	{
		foreach (MKNPJGMILJF item in GELHKMGECEJ)
		{
			if (item.NGNLNBANIBH(IEELGIJIDAL))
			{
				return true;
			}
		}
		return false;
	}

	public void FILELEMODPE<T>(string LOFOELMBDBM) where T : ScriptableObject, MKNPJGMILJF
	{
		string text = $"Assets/ConfigPrefab/Config/{LOFOELMBDBM}.asset";
		T val = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(text);
		if (val == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("无法加载{0}", text);
			return;
		}
		val.HCNACLAIJAB();
		if (GELHKMGECEJ == null)
		{
			GELHKMGECEJ = new HashSet<MKNPJGMILJF>();
		}
		GELHKMGECEJ.Add(val);
	}

	public string CAKMEOCKGCG(int JJHIEGJDPCP)
	{
		if (GELHKMGECEJ != null && GELHKMGECEJ.Count > 0)
		{
			using HashSet<MKNPJGMILJF>.Enumerator enumerator = GELHKMGECEJ.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current.CAKMEOCKGCG(JJHIEGJDPCP);
			}
		}
		return "";
	}

	private void GBHJEKIGIJP<T>(string LOFOELMBDBM) where T : ScriptableObject, MKNPJGMILJF
	{
		string text = $"Assets/ConfigPrefab/Config/{LOFOELMBDBM}.asset";
		T val = DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<T>(text);
		if (val == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("无法加载{0}", text);
			return;
		}
		val.HCNACLAIJAB();
		if (GELHKMGECEJ == null)
		{
			GELHKMGECEJ = new HashSet<MKNPJGMILJF>();
		}
		GELHKMGECEJ.Add(val);
	}

	private bool LBHAOGONDPH(OHIMIDAKCFI MGECHKNIMJO)
	{
		int key = (int)MGECHKNIMJO.OMLJOLDNBOE;
		if (!EBIJIPKNCIC.TryGetValue(key, out var value))
		{
			int value2 = 0;
			using (HashSet<MKNPJGMILJF>.Enumerator enumerator = GELHKMGECEJ.GetEnumerator())
			{
				while (enumerator.MoveNext() && !enumerator.Current.LBFFHNJPLAD.TryGetValue(key, out value2))
				{
				}
			}
			if (value2 == 0)
			{
				return false;
			}
			value = new HAOJAMILDBG(value2);
			FCJOBPPFALO.Add(value);
			EBIJIPKNCIC.Add(key, value);
		}
		switch (MGECHKNIMJO.PGLFKGMIOIB)
		{
		case HCBCJBILGHI.Down:
			if (value.IIHCPMPNBFD == null)
			{
				value.IIHCPMPNBFD = new HashSet<OHIMIDAKCFI>();
			}
			if (value.IIHCPMPNBFD.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.IIHCPMPNBFD.Add(MGECHKNIMJO);
			break;
		case HCBCJBILGHI.Hold:
			if (value.GGJODNCNCLG == null)
			{
				value.GGJODNCNCLG = new HashSet<OHIMIDAKCFI>();
			}
			if (value.GGJODNCNCLG.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.GGJODNCNCLG.Add(MGECHKNIMJO);
			break;
		case HCBCJBILGHI.Up:
			if (value.LAINMCKJJHK == null)
			{
				value.LAINMCKJJHK = new HashSet<OHIMIDAKCFI>();
			}
			if (value.LAINMCKJJHK.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.LAINMCKJJHK.Add(MGECHKNIMJO);
			break;
		case HCBCJBILGHI.Click:
			if (value.HHBMAOCGKEH == null)
			{
				value.HHBMAOCGKEH = new HashSet<OHIMIDAKCFI>();
			}
			if (value.HHBMAOCGKEH.Contains(MGECHKNIMJO))
			{
				return false;
			}
			value.HHBMAOCGKEH.Add(MGECHKNIMJO);
			break;
		case HCBCJBILGHI.DoubleClick:
			if (value.LEPJPIBFADD == null)
			{
				value.LEPJPIBFADD = new HashSet<OHIMIDAKCFI>();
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

	private bool GDCDAENMIPP(OHIMIDAKCFI MGECHKNIMJO)
	{
		int key = (int)MGECHKNIMJO.OMLJOLDNBOE;
		if (!EBIJIPKNCIC.TryGetValue(key, out var value))
		{
			return false;
		}
		HashSet<OHIMIDAKCFI> hashSet;
		switch (MGECHKNIMJO.PGLFKGMIOIB)
		{
		case HCBCJBILGHI.Down:
			hashSet = value.IIHCPMPNBFD;
			break;
		case HCBCJBILGHI.Hold:
			hashSet = value.GGJODNCNCLG;
			break;
		case HCBCJBILGHI.Up:
			hashSet = value.LAINMCKJJHK;
			break;
		case HCBCJBILGHI.Click:
			hashSet = value.HHBMAOCGKEH;
			break;
		case HCBCJBILGHI.DoubleClick:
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

	public void NIJCKENBIHJ()
	{
		EBIJIPKNCIC.Clear();
		FCJOBPPFALO.Clear();
		DJILIAALAOC = false;
		BDFCOLAPMEF.Clear();
		BMPEEOGNBIB.Clear();
	}

	public override void FLEEKHBILKG()
	{
		if (GELHKMGECEJ == null)
		{
			string lOFOELMBDBM = LODNKCGLIPG.MHFBCLFGHEA();
			switch (GameRoot.Instance.AdapterPlatform)
			{
			case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
				GBHJEKIGIJP<KeyConverter_PC>(lOFOELMBDBM);
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
			case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
				GBHJEKIGIJP<KeyConverter_Gamepad>(lOFOELMBDBM);
				break;
			}
		}
	}

	private bool NGOAAOOHPEI(int IEELGIJIDAL)
	{
		foreach (MKNPJGMILJF item in GELHKMGECEJ)
		{
			if (item.NGOAAOOHPEI(IEELGIJIDAL))
			{
				return true;
			}
		}
		return false;
	}

	public bool LFNNAENJADC(OHIMIDAKCFI MGECHKNIMJO)
	{
		if (GELHKMGECEJ == null)
		{
			return false;
		}
		if (DJILIAALAOC)
		{
			BDFCOLAPMEF.Add(MGECHKNIMJO);
			return false;
		}
		return LBHAOGONDPH(MGECHKNIMJO);
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (!KPGAKHIKMJC || GELHKMGECEJ == null || FCJOBPPFALO.Count == 0)
		{
			return;
		}
		DJILIAALAOC = true;
		foreach (HAOJAMILDBG item in FCJOBPPFALO)
		{
			if (NGNLNBANIBH(item.EMDGBDJKJKE))
			{
				if (item.GPLFFFCJLOP(item.IIHCPMPNBFD))
				{
					item.BCAPDAOGDPO(item.IIHCPMPNBFD);
				}
				item.HHHOBADEHJJ = Time.realtimeSinceStartup;
			}
			if (NGOAAOOHPEI(item.EMDGBDJKJKE) && item.GPLFFFCJLOP(item.GGJODNCNCLG))
			{
				item.BCAPDAOGDPO(item.GGJODNCNCLG);
			}
			if (LDDOGLDHDKO(item.EMDGBDJKJKE))
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (item.GPLFFFCJLOP(item.LAINMCKJJHK))
				{
					item.BCAPDAOGDPO(item.LAINMCKJJHK);
				}
				if (item.GPLFFFCJLOP(item.HHBMAOCGKEH) && realtimeSinceStartup - item.HHHOBADEHJJ < 0.5f)
				{
					item.BCAPDAOGDPO(item.HHBMAOCGKEH);
				}
				if (item.GPLFFFCJLOP(item.LEPJPIBFADD) && realtimeSinceStartup - item.HGLOOCAEAFK < 1f)
				{
					item.BCAPDAOGDPO(item.LEPJPIBFADD);
				}
				item.HGLOOCAEAFK = realtimeSinceStartup;
			}
		}
		DJILIAALAOC = false;
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (OHIMIDAKCFI item2 in BDFCOLAPMEF)
			{
				LBHAOGONDPH(item2);
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count <= 0)
		{
			return;
		}
		foreach (OHIMIDAKCFI item3 in BMPEEOGNBIB)
		{
			GDCDAENMIPP(item3);
		}
		BMPEEOGNBIB.Clear();
	}

	private bool LDDOGLDHDKO(int IEELGIJIDAL)
	{
		foreach (MKNPJGMILJF item in GELHKMGECEJ)
		{
			if (item.LDDOGLDHDKO(IEELGIJIDAL))
			{
				return true;
			}
		}
		return false;
	}

	public override void NICOKPIEMHN()
	{
		KPGAKHIKMJC = false;
		NIJCKENBIHJ();
		if (GELHKMGECEJ != null)
		{
			DMAIBPDOCDD.GJAFHCNKCGF.DEAGFOOGAHP(PHGEBHDAJPD);
			GELHKMGECEJ = null;
		}
	}
}
