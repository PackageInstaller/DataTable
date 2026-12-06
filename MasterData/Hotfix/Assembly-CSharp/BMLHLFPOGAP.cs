using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class BMLHLFPOGAP
{
	private sealed class PCKFEDOOBDG
	{
		public int IHCHOJFOAAJ;

		public int HKHNMHDEDPD;

		public float IPMJDLGHFKD;

		public bool OALCPDCKBIL;

		public readonly global::HPFAEOBHMDM<GBILFDIJNJE> DOLAENHIDMG = new global::HPFAEOBHMDM<GBILFDIJNJE>();
	}

	private sealed class EBEJPNAPLMJ
	{
		public int IHCHOJFOAAJ;

		public int HKHNMHDEDPD;

		public float KLCPEBDGJAM;

		public bool OALCPDCKBIL;

		public readonly HashSet<int> FPIDHNENFLG = new HashSet<int>();

		public readonly global::HPFAEOBHMDM<GBILFDIJNJE> DOLAENHIDMG = new global::HPFAEOBHMDM<GBILFDIJNJE>();
	}

	[CompilerGenerated]
	private sealed class BFEIBBFMDPG
	{
		public BMLHLFPOGAP _003C_003E4__this;

		public Dictionary<GroundAlignedGridCircleData, PCKFEDOOBDG> previousProjections;

		public Dictionary<int, EBEJPNAPLMJ> previousGroups;

		public Dictionary<GroundAlignedGridCircleData, int> previousSelection;

		public HashSet<GroundAlignedGridCircleData> previousActive;

		public HashSet<int> previousPublished;

		public int previousId;

		public long previousBytes;

		public int previousConfiguration;

		public int previousDivisions;

		public NNGKAHNNNLD previousData;

		public IPAKMNKCNOA previousState;

		public NNKMACOLLNF previousMode;

		public FMAFIBGNGHD previousSettings;

		public OKINAGCOKEO previousMapping;

		public bool previousSameCollider;

		public float previousPadding;

		public float previousAbove;

		public float previousBelow;

		public float previousTolerance;

		public BFEIBBFMDPG()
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

		internal void IHFEBMOMLLM()
		{
			_003C_003E4__this.OMJOEPGJJNN.Clear();
			foreach (KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG> item in previousProjections)
			{
				_003C_003E4__this.OMJOEPGJJNN.Add(item.Key, item.Value);
			}
			_003C_003E4__this.FDHAKJMAHMA.Clear();
			foreach (KeyValuePair<int, EBEJPNAPLMJ> item2 in previousGroups)
			{
				_003C_003E4__this.FDHAKJMAHMA.Add(item2.Key, item2.Value);
			}
			_003C_003E4__this.LFINFBDFFJP.Clear();
			foreach (KeyValuePair<GroundAlignedGridCircleData, int> item3 in previousSelection)
			{
				_003C_003E4__this.LFINFBDFFJP.Add(item3.Key, item3.Value);
			}
			_003C_003E4__this.ECACABAAFDJ.Clear();
			_003C_003E4__this.ECACABAAFDJ.UnionWith(previousActive);
			_003C_003E4__this.PJDPKABKHLA = previousPublished;
			_003C_003E4__this.KMFOOIGAJMG = previousId;
			_003C_003E4__this.FPHPGIFPFOJ = previousBytes;
			_003C_003E4__this.PJBPLKGEOLJ = previousConfiguration;
			_003C_003E4__this.IGGPKDNEDOE = previousDivisions;
			_003C_003E4__this.DMLAAAJAFLL = previousData;
			_003C_003E4__this.DCNCKLOKFJM = previousState;
			_003C_003E4__this.GDOKHMHOCKH = previousMode;
			_003C_003E4__this.JLGHAFBMMJN = previousSettings;
			_003C_003E4__this.PJAICFJAHNK = previousMapping;
			_003C_003E4__this.JCFJCJAGCOM = previousSameCollider;
			_003C_003E4__this.LIAJHOKAFPH = previousPadding;
			_003C_003E4__this.ECFPBBKADOG = previousAbove;
			_003C_003E4__this.GKMAKFGNCGJ = previousBelow;
			_003C_003E4__this.KBNMCGEJAHA = previousTolerance;
		}
	}

	private const long IDLIJLKLEFF = 67108864L;

	private readonly Dictionary<GroundAlignedGridCircleData, PCKFEDOOBDG> OMJOEPGJJNN = new Dictionary<GroundAlignedGridCircleData, PCKFEDOOBDG>();

	private readonly Dictionary<GroundAlignedGridCircleData, int> LFINFBDFFJP = new Dictionary<GroundAlignedGridCircleData, int>();

	private readonly Dictionary<int, EBEJPNAPLMJ> FDHAKJMAHMA = new Dictionary<int, EBEJPNAPLMJ>();

	private readonly HashSet<GroundAlignedGridCircleData> ECACABAAFDJ = new HashSet<GroundAlignedGridCircleData>();

	private HashSet<int> PJDPKABKHLA = new HashSet<int>();

	private NNGKAHNNNLD DMLAAAJAFLL;

	private NNKMACOLLNF GDOKHMHOCKH;

	private FMAFIBGNGHD JLGHAFBMMJN;

	private bool JCFJCJAGCOM;

	private readonly BDFCJMGMGOP OGOBNHLIPGC = new BDFCJMGMGOP();

	private IPAKMNKCNOA DCNCKLOKFJM;

	private OKINAGCOKEO PJAICFJAHNK;

	private float LIAJHOKAFPH;

	private float ECFPBBKADOG;

	private float GKMAKFGNCGJ;

	private float KBNMCGEJAHA;

	private int IGGPKDNEDOE;

	private int PJBPLKGEOLJ;

	private int KMFOOIGAJMG = 1;

	[CompilerGenerated]
	private long POJCOACEMEL__BackingField;

	[CompilerGenerated]
	private long FHAIPMOFELE__BackingField;

	[CompilerGenerated]
	private long DDIEHHKNJBC__BackingField;

	public long PBOCHGGEOKP => KCLJIOEJFDO + MEHICCNBKEM;

	public long KCLJIOEJFDO
	{
		[CompilerGenerated]
		get
		{
			return POJCOACEMEL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POJCOACEMEL__BackingField = value;
		}
	}

	public long MEHICCNBKEM
	{
		[CompilerGenerated]
		get
		{
			return FHAIPMOFELE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHAIPMOFELE__BackingField = value;
		}
	}

	public long FPHPGIFPFOJ
	{
		[CompilerGenerated]
		get
		{
			return DDIEHHKNJBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DDIEHHKNJBC__BackingField = value;
		}
	}

	private void NLPCLMNHIHD(global::HPFAEOBHMDM<GBILFDIJNJE> MFEGNJHOFCM, JOECGLAHBAP JJHIEGJDPCP, bool LOILLEENKPO)
	{
		HDGBCMKEAAP(MFEGNJHOFCM.LPKBNGGFJKN(JJHIEGJDPCP, LOILLEENKPO));
	}

	internal bool GKHKAMHDFMA(GroundAlignedGridCircleData LAPECPONGPF, GroundAlignedGridCircleData HDONKAAPFGN, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		if (!OMJOEPGJJNN.TryGetValue(JEAKIKJNOOK(LAPECPONGPF), out var value) || !OMJOEPGJJNN.TryGetValue(JEAKIKJNOOK(HDONKAAPFGN), out var value2))
		{
			return false;
		}
		if (value.OALCPDCKBIL || value2.OALCPDCKBIL)
		{
			if (value.OALCPDCKBIL && value2.OALCPDCKBIL)
			{
				return value.IPMJDLGHFKD.Equals(value2.IPMJDLGHFKD);
			}
			return false;
		}
		if (value == value2)
		{
			return true;
		}
		bool flag = false;
		foreach (KeyValuePair<JOECGLAHBAP, GBILFDIJNJE> item in value.DOLAENHIDMG)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (value2.DOLAENHIDMG.PJLPKNLMIEL(item.Key, out var IMBDBDFDNLH))
			{
				if (!PONPNCPPAJO(item.Value, IMBDBDFDNLH))
				{
					return false;
				}
				flag |= item.Value.LOILLEENKPO && IMBDBDFDNLH.LOILLEENKPO;
			}
		}
		return flag;
	}

	public void CBBPFDEHAMP(HashSet<int> HGNACOMJFAP)
	{
		PJDPKABKHLA = new HashSet<int>(HGNACOMJFAP);
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, EBEJPNAPLMJ> item in FDHAKJMAHMA)
		{
			if (!HGNACOMJFAP.Contains(item.Key))
			{
				list.Add(item.Key);
			}
			else
			{
				hashSet.UnionWith(item.Value.FPIDHNENFLG);
			}
		}
		foreach (int item2 in list)
		{
			FDHAKJMAHMA.Remove(item2);
		}
		List<GroundAlignedGridCircleData> list2 = new List<GroundAlignedGridCircleData>();
		foreach (KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG> item3 in OMJOEPGJJNN)
		{
			if (!ECACABAAFDJ.Contains(item3.Key) && !hashSet.Contains(item3.Value.IHCHOJFOAAJ))
			{
				list2.Add(item3.Key);
			}
		}
		foreach (GroundAlignedGridCircleData item4 in list2)
		{
			OMJOEPGJJNN.Remove(item4);
		}
		FLKBLNEPLMJ();
	}

	public bool AOKBEHJAIEF(int NIHLECCPOBD, out GroundAlignedGridCircleData LJCDACMECBD)
	{
		foreach (KeyValuePair<GroundAlignedGridCircleData, int> item in LFINFBDFFJP)
		{
			if (item.Value == NIHLECCPOBD)
			{
				LJCDACMECBD = item.Key;
				return true;
			}
		}
		LJCDACMECBD = default;
		return false;
	}

	private bool JONILJCICEL(EBEJPNAPLMJ NLNIODAMACF, PCKFEDOOBDG PJANIOEBMFA)
	{
		if (NLNIODAMACF.OALCPDCKBIL != PJANIOEBMFA.OALCPDCKBIL)
		{
			return false;
		}
		if (NLNIODAMACF.OALCPDCKBIL)
		{
			return NLNIODAMACF.KLCPEBDGJAM.Equals(PJANIOEBMFA.IPMJDLGHFKD);
		}
		foreach (KeyValuePair<JOECGLAHBAP, GBILFDIJNJE> item in PJANIOEBMFA.DOLAENHIDMG)
		{
			if (NLNIODAMACF.DOLAENHIDMG.PJLPKNLMIEL(item.Key, out var IMBDBDFDNLH) && !PONPNCPPAJO(IMBDBDFDNLH, item.Value))
			{
				return false;
			}
		}
		return true;
	}

	private int PEABLHJKDDM()
	{
		if (KMFOOIGAJMG == int.MaxValue)
		{
			throw new InvalidOperationException("Baked projection ID capacity exceeded.");
		}
		return KMFOOIGAJMG++;
	}

	public void OKKCCPOEPCF(NNGKAHNNNLD IMBDBDFDNLH, IPAKMNKCNOA AKHBJBLINBK, int KMIPOIEIBOB, OKINAGCOKEO JCMPGFFGENB, int IAIMKCNADCE, float EDIOFOLGGMC, float PDALIMMJEJG, float NELLDIAGKLO, float DFDFAIFCBBA, NNKMACOLLNF CMEHLJEMOKO, FMAFIBGNGHD MDLMCKJAMEG, bool DBLKBNHBINM)
	{
		if (DMLAAAJAFLL != IMBDBDFDNLH || DCNCKLOKFJM != AKHBJBLINBK || PJBPLKGEOLJ != KMIPOIEIBOB)
		{
			NIJCKENBIHJ();
			DMLAAAJAFLL = IMBDBDFDNLH;
			DCNCKLOKFJM = AKHBJBLINBK;
			PJBPLKGEOLJ = KMIPOIEIBOB;
			PJAICFJAHNK = JCMPGFFGENB;
			GDOKHMHOCKH = CMEHLJEMOKO;
			JLGHAFBMMJN = MDLMCKJAMEG;
			JLGHAFBMMJN.BCCIDFAAACE = 0f;
			JCFJCJAGCOM = DBLKBNHBINM;
			IGGPKDNEDOE = IAIMKCNADCE;
			LIAJHOKAFPH = EDIOFOLGGMC;
			ECFPBBKADOG = PDALIMMJEJG;
			GKMAKFGNCGJ = NELLDIAGKLO;
			KBNMCGEJAHA = DFDFAIFCBBA;
		}
	}

	private bool PONPNCPPAJO(GBILFDIJNJE ACCGGGPIHAM, GBILFDIJNJE FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.LOILLEENKPO == FMDHHEJLPML.LOILLEENKPO)
		{
			if (ACCGGGPIHAM.LOILLEENKPO)
			{
				if (ACCGGGPIHAM.IGFIFGLIPDK.Equals(FMDHHEJLPML.IGFIFGLIPDK) && ACCGGGPIHAM.OCNBOFBKLEH.Equals(FMDHHEJLPML.OCNBOFBKLEH))
				{
					if (JCFJCJAGCOM)
					{
						return ACCGGGPIHAM.CPOBKKEACHD == FMDHHEJLPML.CPOBKKEACHD;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool KLHCJCNOCMH(Bounds? DFADCJIPDON)
	{
		List<KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG>> list = new List<KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG>>();
		foreach (KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG> item in OMJOEPGJJNN)
		{
			if (item.Value.OALCPDCKBIL)
			{
				continue;
			}
			foreach (KeyValuePair<JOECGLAHBAP, GBILFDIJNJE> item2 in item.Value.DOLAENHIDMG)
			{
				if (!DFADCJIPDON.HasValue || LAAOEEPHKCE(item2.Key, DFADCJIPDON.Value))
				{
					list.Add(item);
					break;
				}
			}
		}
		foreach (KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG> item3 in list)
		{
			PCKFEDOOBDG value = item3.Value;
			HDGBCMKEAAP(512L);
			PCKFEDOOBDG pCKFEDOOBDG = new PCKFEDOOBDG
			{
				IHCHOJFOAAJ = PEABLHJKDDM(),
				HKHNMHDEDPD = value.HKHNMHDEDPD,
				IPMJDLGHFKD = value.IPMJDLGHFKD,
				OALCPDCKBIL = value.OALCPDCKBIL
			};
			foreach (KeyValuePair<JOECGLAHBAP, GBILFDIJNJE> item4 in value.DOLAENHIDMG)
			{
				if (DFADCJIPDON.HasValue && !LAAOEEPHKCE(item4.Key, DFADCJIPDON.Value))
				{
					NLPCLMNHIHD(pCKFEDOOBDG.DOLAENHIDMG, item4.Key, item4.Value.LOILLEENKPO);
					pCKFEDOOBDG.DOLAENHIDMG.FEFCMDCNIAL(item4.Key, item4.Value, item4.Value.LOILLEENKPO);
				}
			}
			LCDPGLOIAGK(item3.Key, pCKFEDOOBDG);
			OMJOEPGJJNN.set_Item(item3.Key, pCKFEDOOBDG);
		}
		FLKBLNEPLMJ();
		return list.Count != 0;
	}

	public void EFOFNHDAKPN(IEnumerable<GroundAlignedGridCircleData> LAPECPONGPF, IEnumerable<GroundAlignedGridCircleData> HDONKAAPFGN)
	{
		ECACABAAFDJ.Clear();
		LFINFBDFFJP.Clear();
		foreach (GroundAlignedGridCircleData item in LAPECPONGPF)
		{
			ECACABAAFDJ.Add(JEAKIKJNOOK(item));
		}
		foreach (GroundAlignedGridCircleData item2 in HDONKAAPFGN)
		{
			ECACABAAFDJ.Add(JEAKIKJNOOK(item2));
		}
		CBBPFDEHAMP(PJDPKABKHLA);
		List<GroundAlignedGridCircleData> list = new List<GroundAlignedGridCircleData>(ECACABAAFDJ);
		list.Sort(KFFFOLPGEBE);
		List<EBEJPNAPLMJ> list2 = new List<EBEJPNAPLMJ>();
		List<EBEJPNAPLMJ> list3 = new List<EBEJPNAPLMJ>();
		foreach (GroundAlignedGridCircleData item3 in list)
		{
			if (!OMJOEPGJJNN.TryGetValue(item3, out var value))
			{
				HDGBCMKEAAP(512L);
				value = LCDPGLOIAGK(item3);
				OMJOEPGJJNN.Add(item3, value);
			}
			EBEJPNAPLMJ eBEJPNAPLMJ = null;
			foreach (EBEJPNAPLMJ item4 in list2)
			{
				if (JONILJCICEL(item4, value))
				{
					eBEJPNAPLMJ = item4;
					break;
				}
			}
			if (eBEJPNAPLMJ == null)
			{
				HDGBCMKEAAP(512L);
				eBEJPNAPLMJ = new EBEJPNAPLMJ
				{
					HKHNMHDEDPD = value.HKHNMHDEDPD,
					KLCPEBDGJAM = value.IPMJDLGHFKD,
					OALCPDCKBIL = value.OALCPDCKBIL
				};
				list2.Add(eBEJPNAPLMJ);
			}
			eBEJPNAPLMJ.FPIDHNENFLG.Add(value.IHCHOJFOAAJ);
			foreach (KeyValuePair<JOECGLAHBAP, GBILFDIJNJE> item5 in value.DOLAENHIDMG)
			{
				if (!eBEJPNAPLMJ.DOLAENHIDMG.HJIKLJHBBCE(item5.Key))
				{
					NLPCLMNHIHD(eBEJPNAPLMJ.DOLAENHIDMG, item5.Key, item5.Value.LOILLEENKPO);
					eBEJPNAPLMJ.DOLAENHIDMG.FEFCMDCNIAL(item5.Key, item5.Value, item5.Value.LOILLEENKPO);
				}
			}
			list3.Add(eBEJPNAPLMJ);
		}
		foreach (EBEJPNAPLMJ item6 in list2)
		{
			foreach (EBEJPNAPLMJ value2 in FDHAKJMAHMA.Values)
			{
				if (item6.FPIDHNENFLG.SetEquals(value2.FPIDHNENFLG))
				{
					item6.IHCHOJFOAAJ = value2.IHCHOJFOAAJ;
					break;
				}
			}
			if (item6.IHCHOJFOAAJ == 0)
			{
				item6.IHCHOJFOAAJ = PEABLHJKDDM();
				FDHAKJMAHMA.Add(item6.IHCHOJFOAAJ, item6);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			LFINFBDFFJP.Add(list.get_Item(i), list3.get_Item(i).IHCHOJFOAAJ);
		}
		FLKBLNEPLMJ();
	}

	private PCKFEDOOBDG LCDPGLOIAGK(GroundAlignedGridCircleData LJCDACMECBD, PCKFEDOOBDG GMKLNBIHENN = null)
	{
		PCKFEDOOBDG pCKFEDOOBDG = GMKLNBIHENN ?? new PCKFEDOOBDG
		{
			IHCHOJFOAAJ = PEABLHJKDDM(),
			HKHNMHDEDPD = LKMDGFLPPJO.AJJBODJNKHA(LJCDACMECBD),
			IPMJDLGHFKD = ((GDOKHMHOCKH == NNKMACOLLNF.BakedHeightfield && LJCDACMECBD.hasProjectionHeight) ? LJCDACMECBD.projectionWorldY : (LJCDACMECBD.hasExpectedHeight ? LJCDACMECBD.expectedWorldY : PJAICFJAHNK.KEEEHFNDALF.y))
		};
		float expectedWorldY = LJCDACMECBD.expectedWorldY;
		if (GDOKHMHOCKH == NNKMACOLLNF.BakedHeightfield && DCNCKLOKFJM == IPAKMNKCNOA.Missing)
		{
			pCKFEDOOBDG.OALCPDCKBIL = !LJCDACMECBD.hasExpectedHeight || Mathf.Abs(pCKFEDOOBDG.IPMJDLGHFKD - expectedWorldY) <= KBNMCGEJAHA;
			return pCKFEDOOBDG;
		}
		if (GDOKHMHOCKH == NNKMACOLLNF.BakedHeightfield && (DCNCKLOKFJM != IPAKMNKCNOA.Ready || DMLAAAJAFLL == null))
		{
			return pCKFEDOOBDG;
		}
		Vector2 vector = LKMDGFLPPJO.PCLBFGODHND(LJCDACMECBD, PJAICFJAHNK);
		double num = ((double)LJCDACMECBD.radius + (double)LIAJHOKAFPH) / (double)PJAICFJAHNK.GNPBLFGJKDM;
		double num2 = 2147483647.0 / (double)IGGPKDNEDOE - 2.0;
		if (!NNGKAHNNNLD.INHPOOJPCNB(vector.x) || !NNGKAHNNNLD.INHPOOJPCNB(vector.y) || double.IsNaN(num) || num < 0.0 || (double)Math.Abs(vector.x) + num > num2 || (double)Math.Abs(vector.y) + num > num2)
		{
			throw new InvalidOperationException("Baked query coordinates exceed the supported range.");
		}
		int num3 = (int)Math.Ceiling((double)vector.x - num - 0.5) - 1;
		int num4 = (int)Math.Floor((double)vector.x + num + 0.5) + 1;
		int num5 = (int)Math.Ceiling((double)vector.y - num - 0.5) - 1;
		int num6 = (int)Math.Floor((double)vector.y + num + 0.5) + 1;
		double num7 = (double)((long)num4 - (long)num3 + 1) * (double)IGGPKDNEDOE + 1.0;
		double num8 = (double)((long)num6 - (long)num5 + 1) * (double)IGGPKDNEDOE + 1.0;
		if (num7 * num8 * 128.0 > 67108864.0)
		{
			throw new InvalidOperationException("Baked Support query range exceeds its 64 MiB estimate.");
		}
		for (int i = num5; i <= num6; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				if (!LKMDGFLPPJO.IKFMELHJMKH(LJCDACMECBD, PJAICFJAHNK, (float)j - 0.5f, (float)i - 0.5f, (float)j + 0.5f, (float)i + 0.5f, LIAJHOKAFPH))
				{
					continue;
				}
				for (int k = 0; k <= IGGPKDNEDOE; k++)
				{
					for (int l = 0; l <= IGGPKDNEDOE; l++)
					{
						JOECGLAHBAP jJHIEGJDPCP = NIDHHLGKNAO(j * IGGPKDNEDOE + l, i * IGGPKDNEDOE + k);
						if (pCKFEDOOBDG.DOLAENHIDMG.HJIKLJHBBCE(jJHIEGJDPCP))
						{
							continue;
						}
						Vector3 vector2 = FBNBHJHDFJH.OOMFCJKACDF(new Vector2Int(j, i), IGGPKDNEDOE, l, k, PJAICFJAHNK, pCKFEDOOBDG.IPMJDLGHFKD);
						GBILFDIJNJE iMBDBDFDNLH;
						if (GDOKHMHOCKH == NNKMACOLLNF.BakedHeightfield)
						{
							NNGKAHNNNLD.PDMMJFLGCHA pDMMJFLGCHA = DMLAAAJAFLL.EHMPPDHGAEJ(vector2.x, vector2.z, pCKFEDOOBDG.IPMJDLGHFKD, ECFPBBKADOG, GKMAKFGNCGJ, LJCDACMECBD.hasExpectedHeight, expectedWorldY, KBNMCGEJAHA, out var NNGMBKLMHNC);
							if (NNGMBKLMHNC)
							{
								MEHICCNBKEM++;
							}
							else
							{
								KCLJIOEJFDO++;
							}
							Vector3 nNFGGLHEJEH = vector2;
							nNFGGLHEJEH.y = pDMMJFLGCHA.KLCPEBDGJAM;
							iMBDBDFDNLH = new GBILFDIJNJE
							{
								LOILLEENKPO = pDMMJFLGCHA.LOILLEENKPO,
								NEBBDNDPPHF = vector2,
								NNFGGLHEJEH = nNFGGLHEJEH,
								IGFIFGLIPDK = pDMMJFLGCHA.KLCPEBDGJAM,
								OCNBOFBKLEH = pDMMJFLGCHA.EDMLKCMJGCP
							};
						}
						else
						{
							iMBDBDFDNLH = OGOBNHLIPGC.JGKBJNMGBKI(new DJFEGKEOLEE
							{
								JJHIEGJDPCP = jJHIEGJDPCP,
								NEBBDNDPPHF = vector2,
								OKDABHFINID = LJCDACMECBD.hasExpectedHeight,
								JAIEDBHFIBL = expectedWorldY
							}, JLGHAFBMMJN);
						}
						NLPCLMNHIHD(pCKFEDOOBDG.DOLAENHIDMG, jJHIEGJDPCP, iMBDBDFDNLH.LOILLEENKPO);
						pCKFEDOOBDG.DOLAENHIDMG.FEFCMDCNIAL(jJHIEGJDPCP, iMBDBDFDNLH, iMBDBDFDNLH.LOILLEENKPO);
					}
				}
			}
		}
		return pCKFEDOOBDG;
	}

	public GBILFDIJNJE JGKBJNMGBKI(DJFEGKEOLEE FAMFIJKJMEL, float MKEMAJFGGCH)
	{
		GBILFDIJNJE result = new GBILFDIJNJE
		{
			JJHIEGJDPCP = FAMFIJKJMEL.JJHIEGJDPCP,
			NEBBDNDPPHF = FAMFIJKJMEL.NEBBDNDPPHF,
			NNFGGLHEJEH = FAMFIJKJMEL.NEBBDNDPPHF,
			OCNBOFBKLEH = Vector3.up
		};
		if (!FDHAKJMAHMA.TryGetValue(FAMFIJKJMEL.JJHIEGJDPCP.NIHLECCPOBD, out var value))
		{
			return result;
		}
		GBILFDIJNJE IMBDBDFDNLH;
		if (value.OALCPDCKBIL)
		{
			Vector3 nEBBDNDPPHF = FAMFIJKJMEL.NEBBDNDPPHF;
			nEBBDNDPPHF.y = value.KLCPEBDGJAM;
			IMBDBDFDNLH = new GBILFDIJNJE
			{
				LOILLEENKPO = true,
				IGFIFGLIPDK = value.KLCPEBDGJAM,
				NNFGGLHEJEH = nEBBDNDPPHF,
				OCNBOFBKLEH = Vector3.up
			};
		}
		else if (!value.DOLAENHIDMG.PJLPKNLMIEL(NIDHHLGKNAO(FAMFIJKJMEL.JJHIEGJDPCP.MKDADJAHLFC, FAMFIJKJMEL.JJHIEGJDPCP.CMDHCAPOEDJ), out IMBDBDFDNLH) || !IMBDBDFDNLH.LOILLEENKPO)
		{
			return result;
		}
		Vector3 nNFGGLHEJEH = IMBDBDFDNLH.NNFGGLHEJEH;
		result.NNFGGLHEJEH = nNFGGLHEJEH + IMBDBDFDNLH.OCNBOFBKLEH * MKEMAJFGGCH;
		result.OCNBOFBKLEH = IMBDBDFDNLH.OCNBOFBKLEH;
		result.IGFIFGLIPDK = IMBDBDFDNLH.IGFIFGLIPDK;
		result.CPOBKKEACHD = IMBDBDFDNLH.CPOBKKEACHD;
		result.JGKGMNMJIMK = IMBDBDFDNLH.JGKGMNMJIMK;
		result.LOILLEENKPO = true;
		return result;
	}

	private void HDGBCMKEAAP(long CBGJPGEAHKH)
	{
		FPHPGIFPFOJ += CBGJPGEAHKH;
		if (FPHPGIFPFOJ > 67108864)
		{
			throw new InvalidOperationException("Baked query cache exceeds its 64 MiB estimate.");
		}
	}

	public GBILFDIJNJE JGKBJNMGBKI(GroundAlignedGridCircleData LJCDACMECBD, int MDLJCPCEJCM, int DMDHHKAKIGL, float MKEMAJFGGCH)
	{
		JOECGLAHBAP jJHIEGJDPCP = new JOECGLAHBAP(MDLJCPCEJCM, DMDHHKAKIGL, IGGPKDNEDOE, 0, JLMICOGNMBA(LJCDACMECBD));
		Vector3 nEBBDNDPPHF = PJAICFJAHNK.ECODGCKNFCL((float)MDLJCPCEJCM / (float)IGGPKDNEDOE - 0.5f, (float)DMDHHKAKIGL / (float)IGGPKDNEDOE - 0.5f, PJAICFJAHNK.KEEEHFNDALF.y);
		return JGKBJNMGBKI(new DJFEGKEOLEE
		{
			JJHIEGJDPCP = jJHIEGJDPCP,
			NEBBDNDPPHF = nEBBDNDPPHF
		}, MKEMAJFGGCH);
	}

	public Action FMGMCEJGNEJ()
	{
		BFEIBBFMDPG bFEIBBFMDPG = new BFEIBBFMDPG();
		bFEIBBFMDPG._003C_003E4__this = this;
		bFEIBBFMDPG.previousProjections = new Dictionary<GroundAlignedGridCircleData, PCKFEDOOBDG>(OMJOEPGJJNN);
		bFEIBBFMDPG.previousGroups = new Dictionary<int, EBEJPNAPLMJ>(FDHAKJMAHMA);
		bFEIBBFMDPG.previousSelection = new Dictionary<GroundAlignedGridCircleData, int>(LFINFBDFFJP);
		bFEIBBFMDPG.previousActive = new HashSet<GroundAlignedGridCircleData>(ECACABAAFDJ);
		bFEIBBFMDPG.previousPublished = new HashSet<int>(PJDPKABKHLA);
		bFEIBBFMDPG.previousId = KMFOOIGAJMG;
		bFEIBBFMDPG.previousConfiguration = PJBPLKGEOLJ;
		bFEIBBFMDPG.previousDivisions = IGGPKDNEDOE;
		bFEIBBFMDPG.previousBytes = FPHPGIFPFOJ;
		bFEIBBFMDPG.previousData = DMLAAAJAFLL;
		bFEIBBFMDPG.previousState = DCNCKLOKFJM;
		bFEIBBFMDPG.previousMode = GDOKHMHOCKH;
		bFEIBBFMDPG.previousSettings = JLGHAFBMMJN;
		bFEIBBFMDPG.previousMapping = PJAICFJAHNK;
		bFEIBBFMDPG.previousSameCollider = JCFJCJAGCOM;
		bFEIBBFMDPG.previousPadding = LIAJHOKAFPH;
		bFEIBBFMDPG.previousAbove = ECFPBBKADOG;
		bFEIBBFMDPG.previousBelow = GKMAKFGNCGJ;
		bFEIBBFMDPG.previousTolerance = KBNMCGEJAHA;
		return () =>
		{
			bFEIBBFMDPG._003C_003E4__this.OMJOEPGJJNN.Clear();
			foreach (KeyValuePair<GroundAlignedGridCircleData, PCKFEDOOBDG> item in bFEIBBFMDPG.previousProjections)
			{
				bFEIBBFMDPG._003C_003E4__this.OMJOEPGJJNN.Add(item.Key, item.Value);
			}
			bFEIBBFMDPG._003C_003E4__this.FDHAKJMAHMA.Clear();
			foreach (KeyValuePair<int, EBEJPNAPLMJ> item2 in bFEIBBFMDPG.previousGroups)
			{
				bFEIBBFMDPG._003C_003E4__this.FDHAKJMAHMA.Add(item2.Key, item2.Value);
			}
			bFEIBBFMDPG._003C_003E4__this.LFINFBDFFJP.Clear();
			foreach (KeyValuePair<GroundAlignedGridCircleData, int> item3 in bFEIBBFMDPG.previousSelection)
			{
				bFEIBBFMDPG._003C_003E4__this.LFINFBDFFJP.Add(item3.Key, item3.Value);
			}
			bFEIBBFMDPG._003C_003E4__this.ECACABAAFDJ.Clear();
			bFEIBBFMDPG._003C_003E4__this.ECACABAAFDJ.UnionWith(bFEIBBFMDPG.previousActive);
			bFEIBBFMDPG._003C_003E4__this.PJDPKABKHLA = bFEIBBFMDPG.previousPublished;
			bFEIBBFMDPG._003C_003E4__this.KMFOOIGAJMG = bFEIBBFMDPG.previousId;
			bFEIBBFMDPG._003C_003E4__this.FPHPGIFPFOJ = bFEIBBFMDPG.previousBytes;
			bFEIBBFMDPG._003C_003E4__this.PJBPLKGEOLJ = bFEIBBFMDPG.previousConfiguration;
			bFEIBBFMDPG._003C_003E4__this.IGGPKDNEDOE = bFEIBBFMDPG.previousDivisions;
			bFEIBBFMDPG._003C_003E4__this.DMLAAAJAFLL = bFEIBBFMDPG.previousData;
			bFEIBBFMDPG._003C_003E4__this.DCNCKLOKFJM = bFEIBBFMDPG.previousState;
			bFEIBBFMDPG._003C_003E4__this.GDOKHMHOCKH = bFEIBBFMDPG.previousMode;
			bFEIBBFMDPG._003C_003E4__this.JLGHAFBMMJN = bFEIBBFMDPG.previousSettings;
			bFEIBBFMDPG._003C_003E4__this.PJAICFJAHNK = bFEIBBFMDPG.previousMapping;
			bFEIBBFMDPG._003C_003E4__this.JCFJCJAGCOM = bFEIBBFMDPG.previousSameCollider;
			bFEIBBFMDPG._003C_003E4__this.LIAJHOKAFPH = bFEIBBFMDPG.previousPadding;
			bFEIBBFMDPG._003C_003E4__this.ECFPBBKADOG = bFEIBBFMDPG.previousAbove;
			bFEIBBFMDPG._003C_003E4__this.GKMAKFGNCGJ = bFEIBBFMDPG.previousBelow;
			bFEIBBFMDPG._003C_003E4__this.KBNMCGEJAHA = bFEIBBFMDPG.previousTolerance;
		};
	}

	private bool LAAOEEPHKCE(JOECGLAHBAP JJHIEGJDPCP, Bounds DFADCJIPDON)
	{
		Vector3 vector = PJAICFJAHNK.ECODGCKNFCL((float)JJHIEGJDPCP.MKDADJAHLFC / (float)IGGPKDNEDOE - 0.5f, (float)JJHIEGJDPCP.CMDHCAPOEDJ / (float)IGGPKDNEDOE - 0.5f, PJAICFJAHNK.KEEEHFNDALF.y);
		if (vector.x >= DFADCJIPDON.min.x && vector.x <= DFADCJIPDON.max.x && vector.z >= DFADCJIPDON.min.z)
		{
			return vector.z <= DFADCJIPDON.max.z;
		}
		return false;
	}

	private static int KFFFOLPGEBE(GroundAlignedGridCircleData ACCGGGPIHAM, GroundAlignedGridCircleData FMDHHEJLPML)
	{
		int num = ACCGGGPIHAM.center.x.CompareTo(FMDHHEJLPML.center.x);
		if (num != 0)
		{
			return num;
		}
		num = ACCGGGPIHAM.center.y.CompareTo(FMDHHEJLPML.center.y);
		if (num != 0)
		{
			return num;
		}
		num = ACCGGGPIHAM.radius.CompareTo(FMDHHEJLPML.radius);
		if (num != 0)
		{
			return num;
		}
		num = ACCGGGPIHAM.hasExpectedHeight.CompareTo(FMDHHEJLPML.hasExpectedHeight);
		if (num != 0)
		{
			return num;
		}
		if (ACCGGGPIHAM.hasExpectedHeight)
		{
			num = ACCGGGPIHAM.expectedWorldY.CompareTo(FMDHHEJLPML.expectedWorldY);
			if (num != 0)
			{
				return num;
			}
		}
		num = ACCGGGPIHAM.hasProjectionHeight.CompareTo(FMDHHEJLPML.hasProjectionHeight);
		if (num != 0)
		{
			return num;
		}
		if (!ACCGGGPIHAM.hasProjectionHeight)
		{
			return 0;
		}
		return ACCGGGPIHAM.projectionWorldY.CompareTo(FMDHHEJLPML.projectionWorldY);
	}

	private void FLKBLNEPLMJ()
	{
		long num = 0L;
		foreach (PCKFEDOOBDG value in OMJOEPGJJNN.Values)
		{
			num += value.DOLAENHIDMG.INKPDMNODOG;
		}
		foreach (EBEJPNAPLMJ value2 in FDHAKJMAHMA.Values)
		{
			num += value2.DOLAENHIDMG.INKPDMNODOG;
		}
		FPHPGIFPFOJ = num + (long)(OMJOEPGJJNN.Count + FDHAKJMAHMA.Count) * 512L + (long)LFINFBDFFJP.Count * 128L;
		if (FPHPGIFPFOJ > 67108864)
		{
			throw new InvalidOperationException("Baked query cache exceeds its 64 MiB estimate.");
		}
	}

	private static GroundAlignedGridCircleData JEAKIKJNOOK(GroundAlignedGridCircleData LJCDACMECBD)
	{
		LJCDACMECBD.circleId = 0;
		LJCDACMECBD.materialId = 0;
		return LJCDACMECBD;
	}

	public void NIJCKENBIHJ()
	{
		OMJOEPGJJNN.Clear();
		FDHAKJMAHMA.Clear();
		LFINFBDFFJP.Clear();
		ECACABAAFDJ.Clear();
		DMLAAAJAFLL = null;
		PJDPKABKHLA.Clear();
		FPHPGIFPFOJ = 0L;
	}

	public int JLMICOGNMBA(GroundAlignedGridCircleData LJCDACMECBD)
	{
		if (!LFINFBDFFJP.TryGetValue(JEAKIKJNOOK(LJCDACMECBD), out var value))
		{
			return -1;
		}
		return value;
	}

	private static JOECGLAHBAP NIDHHLGKNAO(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		return new JOECGLAHBAP(MDLJCPCEJCM, DMDHHKAKIGL, 1, 0);
	}
}
