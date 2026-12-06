using System.Collections.Generic;

public abstract class PJBGCFIAKBK
{
	private Dictionary<uint, GKCAJHOMOPH> GAHPBKKGPOD = new Dictionary<uint, GKCAJHOMOPH>();

	private CHACOCIIHJA PDMBLEHJGPC = new CHACOCIIHJA();

	private HashSet<uint> AKBGHBODFMJ = new HashSet<uint>();

	private HashSet<uint> PPFLKKFAFDM = new HashSet<uint>();

	private HashSet<uint> MKHEMKBPBHL = new HashSet<uint>();

	public abstract AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC NHAJGCNJCGO { get; }

	protected bool OOEIPPGMLKA<TQuest>(ref List<TQuest> KLCBNCGKNPH) where TQuest : GKCAJHOMOPH
	{
		if (KLCBNCGKNPH == null)
		{
			return false;
		}
		KLCBNCGKNPH.Clear();
		foreach (KeyValuePair<uint, GKCAJHOMOPH> item2 in GAHPBKKGPOD)
		{
			GKCAJHOMOPH value = item2.Value;
			if (value != null && value.BFNMHCFDELN == BAICNJEFMEH.Active && (!(this is IOKHNIIABBP iOKHNIIABBP) || iOKHNIIABBP.MIKMBKCGIDC(value)) && value is TQuest item)
			{
				KLCBNCGKNPH.Add(item);
			}
		}
		return KLCBNCGKNPH.Count > 0;
	}

	protected virtual void KBJIKMKBKNJ()
	{
	}

	public void GJOFPCJDLCK()
	{
		PDMBLEHJGPC.HBLIAAAFPEH();
		AKBGHBODFMJ.Clear();
		PPFLKKFAFDM.Clear();
		MKHEMKBPBHL.Clear();
		foreach (KeyValuePair<uint, GKCAJHOMOPH> item in GAHPBKKGPOD)
		{
			PDMBLEHJGPC.FJOGMKANJJG(item.Value);
		}
	}

	protected void JINHHPBBPFF(GKCAJHOMOPH JBMFNALODFH)
	{
	}

	protected virtual void CKDIBEAAFOJ()
	{
	}

	protected virtual void ILMDCBKNHNM(in HashSet<uint> NOHAIDDOILG, bool DKCEDKKJCEL)
	{
	}

	protected virtual void NJNAJNENEIJ(in HashSet<uint> DHHEIGGBJFD, bool DKCEDKKJCEL)
	{
	}

	public void NIJCKENBIHJ()
	{
		GAHPBKKGPOD.Clear();
	}

	public void PIDHEGPFBLJ()
	{
		foreach (KeyValuePair<uint, GKCAJHOMOPH> item in GAHPBKKGPOD)
		{
			PDMBLEHJGPC.JBMNACFLGAA(item.Value);
		}
		PDMBLEHJGPC.IDEGEKFCDGP(ref AKBGHBODFMJ, ref PPFLKKFAFDM, ref MKHEMKBPBHL);
		LHAMABNDHMG(DLELKBBMBDA: false);
	}

	public bool IHJJNKCGHEL<T>(uint JIIPEPEMJPO, out T JBMFNALODFH) where T : GKCAJHOMOPH
	{
		if (GAHPBKKGPOD.TryGetValue(JIIPEPEMJPO, out var value) && value is T val)
		{
			JBMFNALODFH = val;
			return true;
		}
		JBMFNALODFH = default;
		return false;
	}

	protected virtual void CCHJCIGJJDH(in HashSet<uint> HKNAGINKEPN, bool DKCEDKKJCEL)
	{
	}

	protected virtual void DGDDGJEIPNK(bool DKCEDKKJCEL)
	{
	}

	private void LHAMABNDHMG(bool DLELKBBMBDA)
	{
		bool flag = false;
		if (PPFLKKFAFDM != null && PPFLKKFAFDM.Count > 0)
		{
			NJNAJNENEIJ(in PPFLKKFAFDM, DLELKBBMBDA);
			flag = true;
		}
		if (AKBGHBODFMJ != null && AKBGHBODFMJ.Count > 0)
		{
			CCHJCIGJJDH(in AKBGHBODFMJ, DLELKBBMBDA);
			flag = true;
		}
		if (MKHEMKBPBHL != null && MKHEMKBPBHL.Count > 0)
		{
			ILMDCBKNHNM(in MKHEMKBPBHL, DLELKBBMBDA);
			flag = true;
		}
		if (flag)
		{
			BNKCAOJEJLI(DLELKBBMBDA);
		}
	}

	public bool HJHIIDJJEMF(uint IHCHOJFOAAJ)
	{
		return GAHPBKKGPOD.Remove(IHCHOJFOAAJ);
	}

	public void CPHAJOBJLKL()
	{
		CKDIBEAAFOJ();
	}

	public void OJPJAOGNPLN(GKCAJHOMOPH JBMFNALODFH)
	{
		GAHPBKKGPOD.Add(JBMFNALODFH.ILPFBONJBCK, JBMFNALODFH);
	}

	public bool OOPICNIJPEC(GKCAJHOMOPH JBMFNALODFH)
	{
		if (!HHBNFDNAFBE(JBMFNALODFH))
		{
			return false;
		}
		GAHPBKKGPOD.Add(JBMFNALODFH.ILPFBONJBCK, JBMFNALODFH);
		return true;
	}

	protected virtual bool HLLEEDEAOPA(GKCAJHOMOPH JBMFNALODFH)
	{
		return true;
	}

	public void ALJNGBEKILL()
	{
		if (GAHPBKKGPOD == null || GAHPBKKGPOD.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, GKCAJHOMOPH> item in GAHPBKKGPOD)
		{
			GKCAJHOMOPH value = item.Value;
			ICGIBJMKKJL.HCACLDKOOCC("QuestMark = {0}  questID = {1} content = {2} ", GetType(), value.ILPFBONJBCK, value.ToString());
		}
	}

	public void DJADMAPAEAJ()
	{
		foreach (KeyValuePair<uint, GKCAJHOMOPH> item in GAHPBKKGPOD)
		{
			PDMBLEHJGPC.JBMNACFLGAA(item.Value);
		}
		PDMBLEHJGPC.IDEGEKFCDGP(ref AKBGHBODFMJ, ref PPFLKKFAFDM, ref MKHEMKBPBHL);
		LHAMABNDHMG(DLELKBBMBDA: true);
	}

	public bool MKMDPCLEGDN(AOGHKBBKKJA GHKBODMCNCP)
	{
		if (NHAJGCNJCGO != GHKBODMCNCP.GKKGIDAEMFK)
		{
			return false;
		}
		GKCAJHOMOPH value = null;
		bool flag = false;
		if (GAHPBKKGPOD.TryGetValue(GHKBODMCNCP.BJHIGAPDGBP, out value))
		{
			flag = value.COLDJCAAFOG(GHKBODMCNCP, MPKKEBMHDEP: false);
			if (flag)
			{
				JINHHPBBPFF(value);
			}
		}
		else
		{
			value = BDNMKOMGJCE.FOCLMAONKKE(GHKBODMCNCP);
			if (HHBNFDNAFBE(value))
			{
				OJPJAOGNPLN(value);
				flag = true;
			}
		}
		return flag;
	}

	public void BGEOHDGJPOC()
	{
		KBJIKMKBKNJ();
	}

	public bool HHBNFDNAFBE(GKCAJHOMOPH JBMFNALODFH)
	{
		if (!HLLEEDEAOPA(JBMFNALODFH))
		{
			return false;
		}
		if (GAHPBKKGPOD.ContainsKey(JBMFNALODFH.ILPFBONJBCK))
		{
			return false;
		}
		return true;
	}

	protected void BNKCAOJEJLI(bool DKCEDKKJCEL)
	{
		DGDDGJEIPNK(DKCEDKKJCEL);
	}

	protected bool NHPMNIHINJM<TQuest>(ref List<TQuest> KLCBNCGKNPH) where TQuest : GKCAJHOMOPH
	{
		if (KLCBNCGKNPH == null)
		{
			return false;
		}
		KLCBNCGKNPH.Clear();
		foreach (KeyValuePair<uint, GKCAJHOMOPH> item2 in GAHPBKKGPOD)
		{
			GKCAJHOMOPH value = item2.Value;
			if (value != null && (!(this is IOKHNIIABBP iOKHNIIABBP) || iOKHNIIABBP.MIKMBKCGIDC(value)) && value is TQuest item)
			{
				KLCBNCGKNPH.Add(item);
			}
		}
		return KLCBNCGKNPH.Count > 0;
	}
}
