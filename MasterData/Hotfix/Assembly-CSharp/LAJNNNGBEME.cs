using System.Collections.Generic;
using System.Linq;

public class LAJNNNGBEME
{
	private List<OKPPDCFBCPF> AEMFLJIIOAN = new List<OKPPDCFBCPF>();

	public (uint, uint) NMMOFKDAEKN(MGEBOGFNPFB CBEPNEGIIAF, MGEBOGFNPFB LCFJLLIAECH, MGEBOGFNPFB DENHEJBBCAO, List<uint> LCMBOHOCHGI = null)
	{
		return PMCBOAKGGAF(CBEPNEGIIAF.HFECNFHCGGM, LCFJLLIAECH.HFECNFHCGGM, DENHEJBBCAO.HFECNFHCGGM, LCMBOHOCHGI);
	}

	public (uint, uint) PMCBOAKGGAF(uint GLPACFLIAAM, uint AMCAOEBPKFH, uint OPOGGCJMMOM, List<uint> LCMBOHOCHGI = null)
	{
		uint num = 0u;
		uint num2 = 0u;
		for (int num3 = AEMFLJIIOAN.Count - 1; num3 >= 0; num3--)
		{
			OKPPDCFBCPF oKPPDCFBCPF = AEMFLJIIOAN.get_Item(num3);
			oKPPDCFBCPF.DNDMIMPPCHN(0, GLPACFLIAAM);
			oKPPDCFBCPF.DNDMIMPPCHN(1, AMCAOEBPKFH);
			oKPPDCFBCPF.DNDMIMPPCHN(2, OPOGGCJMMOM);
			if (oKPPDCFBCPF.JNACOHCKEBH())
			{
				num = ((oKPPDCFBCPF.ODOOGKNMLHD > num) ? oKPPDCFBCPF.ODOOGKNMLHD : num);
			}
			if (oKPPDCFBCPF.JIIADLNHLOA(LCMBOHOCHGI))
			{
				oKPPDCFBCPF.GKICMAOENOG();
				num2 = ((oKPPDCFBCPF.ODOOGKNMLHD > num2) ? oKPPDCFBCPF.ODOOGKNMLHD : num2);
			}
			oKPPDCFBCPF.GKICMAOENOG();
		}
		return (num2, num);
	}

	public (List<MGEBOGFNPFB>, List<MGEBOGFNPFB>, List<MGEBOGFNPFB>) NHKGIEDPLDE(List<MGEBOGFNPFB> JMCOPOKPMNJ, List<MGEBOGFNPFB> CIIBFIBPNHG, List<MGEBOGFNPFB> IMHHGIFPDDB, List<uint> LCMBOHOCHGI = null)
	{
		if (LCMBOHOCHGI == null)
		{
			LCMBOHOCHGI = new List<uint>();
		}
		List<MGEBOGFNPFB> list = new List<MGEBOGFNPFB>();
		List<MGEBOGFNPFB> list2 = new List<MGEBOGFNPFB>();
		List<MGEBOGFNPFB> list3 = new List<MGEBOGFNPFB>();
		foreach (MGEBOGFNPFB item in JMCOPOKPMNJ)
		{
			foreach (MGEBOGFNPFB item2 in CIIBFIBPNHG)
			{
				foreach (MGEBOGFNPFB item3 in IMHHGIFPDDB)
				{
					for (int num = AEMFLJIIOAN.Count - 1; num >= 0; num--)
					{
						OKPPDCFBCPF oKPPDCFBCPF = AEMFLJIIOAN.get_Item(num);
						oKPPDCFBCPF.DNDMIMPPCHN(0, item.HFECNFHCGGM);
						oKPPDCFBCPF.DNDMIMPPCHN(1, item2.HFECNFHCGGM);
						oKPPDCFBCPF.DNDMIMPPCHN(2, item3.HFECNFHCGGM);
						if (oKPPDCFBCPF.JIIADLNHLOA(LCMBOHOCHGI))
						{
							if (!list.Contains(item))
							{
								list.Add(item);
							}
							if (!list2.Contains(item2))
							{
								list2.Add(item2);
							}
							if (!list3.Contains(item3))
							{
								list3.Add(item3);
							}
							oKPPDCFBCPF.GKICMAOENOG();
							break;
						}
						oKPPDCFBCPF.GKICMAOENOG();
					}
				}
			}
		}
		return (list, list2, list3);
	}

	public (List<MGEBOGFNPFB>, List<MGEBOGFNPFB>, List<MGEBOGFNPFB>) PJBCNLGJFNM(List<MGEBOGFNPFB> JMCOPOKPMNJ, List<MGEBOGFNPFB> CIIBFIBPNHG, List<MGEBOGFNPFB> IMHHGIFPDDB, List<uint> LCMBOHOCHGI = null)
	{
		return KHFOJJBLJKK(JMCOPOKPMNJ, CIIBFIBPNHG, IMHHGIFPDDB, LCMBOHOCHGI);
	}

	public LAJNNNGBEME()
	{
		LKPKEOCIFAI.EIFHGFHBLIO.ForcePreLoadAll();
		foreach (ENFFKNKIJEO item in LKPKEOCIFAI.EIFHGFHBLIO.GetList())
		{
			foreach (int item2 in item.EBJEIPFAGED)
			{
				foreach (int item3 in item.CGCMNHEMJLI)
				{
					foreach (int item4 in item.AGPEINOMNOO)
					{
						AEMFLJIIOAN.Add(new OKPPDCFBCPF(item2, item3, item4, item.BJHIGAPDGBP));
					}
				}
			}
		}
	}

	public (List<MGEBOGFNPFB>, List<MGEBOGFNPFB>, List<MGEBOGFNPFB>) KHFOJJBLJKK(List<MGEBOGFNPFB> JMCOPOKPMNJ, List<MGEBOGFNPFB> CIIBFIBPNHG, List<MGEBOGFNPFB> IMHHGIFPDDB, List<uint> LCMBOHOCHGI = null)
	{
		if (LCMBOHOCHGI == null)
		{
			LCMBOHOCHGI = new List<uint>();
		}
		List<MGEBOGFNPFB> list = new List<MGEBOGFNPFB>();
		List<MGEBOGFNPFB> list2 = new List<MGEBOGFNPFB>();
		List<MGEBOGFNPFB> list3 = new List<MGEBOGFNPFB>();
		List<uint> list4 = JMCOPOKPMNJ.Select((MGEBOGFNPFB a) => a.HFECNFHCGGM).ToList();
		List<uint> list5 = CIIBFIBPNHG.Select((MGEBOGFNPFB a) => a.HFECNFHCGGM).ToList();
		List<uint> list6 = IMHHGIFPDDB.Select((MGEBOGFNPFB a) => a.HFECNFHCGGM).ToList();
		for (int num = AEMFLJIIOAN.Count - 1; num >= 0; num--)
		{
			OKPPDCFBCPF oKPPDCFBCPF = AEMFLJIIOAN.get_Item(num);
			int num2 = oKPPDCFBCPF.PNEHGJGMHPK.get_Item(0);
			int num3 = oKPPDCFBCPF.PNEHGJGMHPK.get_Item(1);
			int num4 = oKPPDCFBCPF.PNEHGJGMHPK.get_Item(2);
			uint oDOOGKNMLHD = oKPPDCFBCPF.ODOOGKNMLHD;
			if (num2 != 0 && num3 == 0 && num4 == 0 && !LCMBOHOCHGI.Contains(oDOOGKNMLHD))
			{
				if (list4.Contains((uint)num2))
				{
					MGEBOGFNPFB item = JMCOPOKPMNJ.get_Item(list4.IndexOf((uint)num2));
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			else if (num2 != 0 && num3 == -1 && num4 == 0 && !LCMBOHOCHGI.Contains(oDOOGKNMLHD))
			{
				if (list4.Contains((uint)num2) && list5.Count != 1)
				{
					MGEBOGFNPFB item2 = JMCOPOKPMNJ.get_Item(list4.IndexOf((uint)num2));
					if (!list.Contains(item2))
					{
						list.Add(item2);
					}
					list2 = CIIBFIBPNHG;
				}
			}
			else if (num2 != 0 && num3 != -1 && num4 == 0 && !LCMBOHOCHGI.Contains(oDOOGKNMLHD))
			{
				if (list4.Contains((uint)num2) && list5.Contains((uint)num3))
				{
					MGEBOGFNPFB item3 = JMCOPOKPMNJ.get_Item(list4.IndexOf((uint)num2));
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
					MGEBOGFNPFB item4 = CIIBFIBPNHG.get_Item(list5.IndexOf((uint)num3));
					if (!list2.Contains(item4))
					{
						list2.Add(item4);
					}
				}
			}
			else if (num2 != 0 && num3 == -1 && num4 != 0 && !LCMBOHOCHGI.Contains(oDOOGKNMLHD))
			{
				if (list4.Contains((uint)num2) && list5.Count != 1 && list6.Contains((uint)num4))
				{
					MGEBOGFNPFB item5 = JMCOPOKPMNJ.get_Item(list4.IndexOf((uint)num2));
					if (!list.Contains(item5))
					{
						list.Add(item5);
					}
					MGEBOGFNPFB item6 = IMHHGIFPDDB.get_Item(list6.IndexOf((uint)num4));
					if (!list3.Contains(item6))
					{
						list3.Add(item6);
					}
					list2 = CIIBFIBPNHG;
				}
			}
			else if (num2 != 0 && num3 != 0 && num4 == 0 && !LCMBOHOCHGI.Contains(oDOOGKNMLHD) && list4.Contains((uint)num2) && list5.Contains((uint)num3))
			{
				MGEBOGFNPFB item7 = JMCOPOKPMNJ.get_Item(list4.IndexOf((uint)num2));
				if (!list.Contains(item7))
				{
					list.Add(item7);
				}
				MGEBOGFNPFB item8 = CIIBFIBPNHG.get_Item(list5.IndexOf((uint)num3));
				if (!list2.Contains(item8))
				{
					list2.Add(item8);
				}
			}
			if (list.Count + list2.Count + list3.Count == JMCOPOKPMNJ.Count + CIIBFIBPNHG.Count + IMHHGIFPDDB.Count)
			{
				return (list, list2, list3);
			}
		}
		return (list, list2, list3);
	}

	public bool KIKPHFPONPM(List<MGEBOGFNPFB> JMCOPOKPMNJ, List<MGEBOGFNPFB> CIIBFIBPNHG, List<MGEBOGFNPFB> IMHHGIFPDDB, List<uint> LCMBOHOCHGI = null)
	{
		foreach (MGEBOGFNPFB item in JMCOPOKPMNJ)
		{
			foreach (MGEBOGFNPFB item2 in CIIBFIBPNHG)
			{
				foreach (MGEBOGFNPFB item3 in IMHHGIFPDDB)
				{
					foreach (OKPPDCFBCPF item4 in AEMFLJIIOAN)
					{
						item4.DNDMIMPPCHN(0, item.HFECNFHCGGM);
						item4.DNDMIMPPCHN(1, item2.HFECNFHCGGM);
						item4.DNDMIMPPCHN(2, item3.HFECNFHCGGM);
						if (item4.JIIADLNHLOA(LCMBOHOCHGI))
						{
							return true;
						}
						item4.GKICMAOENOG();
					}
				}
			}
		}
		return false;
	}

	public (uint, uint) HBOHBPEJLMJ(uint GLPACFLIAAM, uint AMCAOEBPKFH, uint OPOGGCJMMOM, List<uint> LCMBOHOCHGI = null)
	{
		return PMCBOAKGGAF(GLPACFLIAAM, AMCAOEBPKFH, OPOGGCJMMOM, LCMBOHOCHGI);
	}
}
