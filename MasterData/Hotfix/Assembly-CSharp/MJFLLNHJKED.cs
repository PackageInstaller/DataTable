using System.Collections.Generic;
using GF.DarKov;

public class MJFLLNHJKED : CDCBCGHKMJO, BPEBKOFHFCC
{
	public List<LPNPEIINLJM> JLFONNACCLH = new List<LPNPEIINLJM>();

	private readonly List<JLGPFKGLGEP> OILCFAFGGOD = new List<JLGPFKGLGEP>();

	public void HEMFGMIPNJM()
	{
		foreach (LPNPEIINLJM item in JLFONNACCLH)
		{
			if (item.DMKHCGCPAEM("Dying") != null || item.DMKHCGCPAEM("Dead") != null)
			{
				item.OBOONDNMPED("Alive");
			}
		}
	}

	public void EMCJFDNKDHH()
	{
		IDJGIDNHPDE();
	}

	private void IDJGIDNHPDE()
	{
		for (int i = 0; i < OILCFAFGGOD.Count; i++)
		{
			JLGPFKGLGEP jLGPFKGLGEP = OILCFAFGGOD.get_Item(i);
			if (jLGPFKGLGEP != null)
			{
				PBLADMDKJOF.GNCHLMIOCBK(jLGPFKGLGEP);
			}
		}
		OILCFAFGGOD.Clear();
	}

	public void NPDMGKJOMDO(StateMachineData JBCKIICAEIB, List<LayerData> AKPDMDMOEBL, NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG, JGEFLPEOMLG FLFNHADCIIH, string FNGABBONPCG)
	{
		IDJGIDNHPDE();
		List<string> list = new List<string>();
		for (int i = 0; i < AKPDMDMOEBL.Count && i <= 0; i++)
		{
			LayerData layerData = AKPDMDMOEBL.get_Item(i);
			LPNPEIINLJM lPNPEIINLJM = LPNPEIINLJM.CPHAJOBJLKL($"Monster_{layerData.layerIndex}", PPLAHPHGFCH: true);
			List<StateData> states = layerData.states;
			if (states == null || states.Count == 0)
			{
				ICGIBJMKKJL.HCACLDKOOCC("States Data Error!");
				continue;
			}
			List<DMEOEJHJLLG> list2 = new List<DMEOEJHJLLG>();
			foreach (StateData item2 in states)
			{
				EGNPCLBGOLB item = new EGNPCLBGOLB(item2);
				list2.Add(item);
			}
			foreach (DMEOEJHJLLG item3 in list2)
			{
				item3.NPDMGKJOMDO(AGFOOEIJDHF, JMPFMEIHELG);
				lPNPEIINLJM.LPFJMIANNDB(item3);
			}
			lPNPEIINLJM.FAAHPBHDGBB = FLFNHADCIIH;
			JLFONNACCLH.Add(lPNPEIINLJM);
			list.Add(FNGABBONPCG ?? layerData.defaultState);
			DODAHCJEJCF(JBCKIICAEIB, layerData, i, AGFOOEIJDHF, lPNPEIINLJM, JMPFMEIHELG);
		}
		for (int j = 0; j < list.Count; j++)
		{
			JLFONNACCLH.get_Item(j).Start(list.get_Item(j));
		}
	}

	public bool AONFCODHGAC(string BJJOMCGHLOM, string DKCCNFHJBNO)
	{
		foreach (LPNPEIINLJM item in JLFONNACCLH)
		{
			if (item.AONFCODHGAC(BJJOMCGHLOM, DKCCNFHJBNO))
			{
				return true;
			}
		}
		return false;
	}

	public void NPDMGKJOMDO(StateMachineData JBCKIICAEIB, List<LayerData> AKPDMDMOEBL, NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG, JGEFLPEOMLG FLFNHADCIIH)
	{
		NPDMGKJOMDO(JBCKIICAEIB, AKPDMDMOEBL, AGFOOEIJDHF, JMPFMEIHELG, FLFNHADCIIH, null);
	}

	public void Update(float PHLIBECGKMO)
	{
		foreach (LPNPEIINLJM item in JLFONNACCLH)
		{
			item.Update(PHLIBECGKMO);
		}
	}

	private void DODAHCJEJCF(StateMachineData JBCKIICAEIB, LayerData LJMABNJLPNL, int DBCJOJGIAGB, NOIBENINIII AGFOOEIJDHF, LPNPEIINLJM FFFGAJGEOLP, IKGIAKKDHIC JMPFMEIHELG)
	{
		JLGPFKGLGEP jLGPFKGLGEP = new JLGPFKGLGEP();
		jLGPFKGLGEP.HDGMELGEJNK = ((AGFOOEIJDHF != null) ? AGFOOEIJDHF.DIMLPEDMIBI.PECNJHLPLBO.ToString() : "CharacterFSM");
		jLGPFKGLGEP.JBCKIICAEIB = JBCKIICAEIB;
		jLGPFKGLGEP.DBCJOJGIAGB = DBCJOJGIAGB;
		jLGPFKGLGEP.ILCCKGIIDBC = ((LJMABNJLPNL != null) ? LJMABNJLPNL.layerName : ("Layer " + DBCJOJGIAGB));
		jLGPFKGLGEP.NIGICIKGEGD = FFFGAJGEOLP;
		jLGPFKGLGEP.NGJKNODBONP = JMPFMEIHELG;
		jLGPFKGLGEP.AGFOOEIJDHF = AGFOOEIJDHF;
		PBLADMDKJOF.HBADCEFODGB(jLGPFKGLGEP);
		OILCFAFGGOD.Add(jLGPFKGLGEP);
	}
}
