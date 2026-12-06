using System;
using System.Collections.Generic;
using CommonFrameWork;

public class LKAAHHHFGCK : Singleton<LKAAHHHFGCK>
{
	private Dictionary<uint, EOPCAFGGBCC> DMHDANJOHDC = new Dictionary<uint, EOPCAFGGBCC>();

	public T BIEGNCPDFID<T>(uint BEODMDBHFFG) where T : class, EOPCAFGGBCC
	{
		FANEILFFFKO(BEODMDBHFFG);
		if (DMHDANJOHDC.TryGetValue(BEODMDBHFFG, out var value) && value is T result)
		{
			return result;
		}
		return null;
	}

	public List<uint> JBNIMKGENIO()
	{
		List<uint> list = new List<uint>();
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.AnniversaryWelfare))
		{
			return list;
		}
		long count = LKPKEOCIFAI.EGDBLNPADIB.Count;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < count; i++)
		{
			OLNBBCAONFF dataByIndex = LKPKEOCIFAI.EGDBLNPADIB.GetDataByIndex(i);
			if (num >= dataByIndex.ACFFDNHHDGH && num < dataByIndex.EIDLLAIHCCC)
			{
				list.Add(dataByIndex.BJHIGAPDGBP);
			}
		}
		if (list.Count > 0)
		{
			list.Sort((uint x, uint y) =>
			{
				OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(x);
				OLNBBCAONFF dataById2 = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(y);
				return dataById.OFEAMDIDEMG.CompareTo(dataById2.OFEAMDIDEMG);
			});
		}
		return list;
	}

	public void LPGHBBNLIFA()
	{
	}

	public void MOEEIJKEIHH(uint BEODMDBHFFG, Action LBICNHFEIDA = null)
	{
		if (DIBBLDJLJMG() == BEODMDBHFFG)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		}
		if (BEODMDBHFFG == LMJGNPFOAGK.OEILEEOHFNO)
		{
			EOICJMJAIJO eOICJMJAIJO = new EOICJMJAIJO();
			eOICJMJAIJO.JFPNLPHGMGC = LBICNHFEIDA;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stWelfarePanel, eOICJMJAIJO);
		}
		else if (BEODMDBHFFG == LNDFCONBBBG.OEILEEOHFNO)
		{
			EOICJMJAIJO eOICJMJAIJO2 = new EOICJMJAIJO();
			eOICJMJAIJO2.JFPNLPHGMGC = LBICNHFEIDA;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISummerActivityWelfarePanel, eOICJMJAIJO2);
		}
		else if (BEODMDBHFFG == GKDBHGODLOK.OEILEEOHFNO)
		{
			EOICJMJAIJO eOICJMJAIJO3 = new EOICJMJAIJO();
			eOICJMJAIJO3.JFPNLPHGMGC = LBICNHFEIDA;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAlvaWelfarePanel, eOICJMJAIJO3);
		}
		else
		{
			BIEGNCPDFID<EOPCAFGGBCC>(BEODMDBHFFG)?.MOEEIJKEIHH(LBICNHFEIDA);
		}
	}

	public void HIEEPMPIBJD()
	{
		foreach (KeyValuePair<uint, EOPCAFGGBCC> item in DMHDANJOHDC)
		{
			item.Value.NIJCKENBIHJ();
		}
		DMHDANJOHDC.Clear();
	}

	public uint DIBBLDJLJMG()
	{
		List<uint> list = JBNIMKGENIO();
		if (list.Count == 0)
		{
			return 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (LKPKEOCIFAI.EGDBLNPADIB.GetDataById(list.get_Item(i)).KDFPLBNMEPH > 0)
			{
				continue;
			}
			EOPCAFGGBCC eOPCAFGGBCC = BIEGNCPDFID<EOPCAFGGBCC>(list.get_Item(i));
			if (eOPCAFGGBCC == null || !eOPCAFGGBCC.FPICHOPJCDE())
			{
				int num = PGCDLFJOLEL.OOCOIBFDPPE("DailyAnniversary", 0);
				if (num <= 0)
				{
					return list.get_Item(i);
				}
				if (DKPKAKAEJLO.EIJPPNMLCKK(num, 5, 0) <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					return list.get_Item(i);
				}
				return 0u;
			}
		}
		return 0u;
	}

	private void FANEILFFFKO(uint BEODMDBHFFG)
	{
		if (!DMHDANJOHDC.ContainsKey(BEODMDBHFFG))
		{
			EOPCAFGGBCC value = HDNHBLBHCDL.MBJEKCKOAJM(BEODMDBHFFG);
			DMHDANJOHDC.Add(BEODMDBHFFG, value);
		}
	}

	public bool BNBPICGOBLD(uint BEODMDBHFFG)
	{
		if (BEODMDBHFFG == LMJGNPFOAGK.OEILEEOHFNO)
		{
			return LMJGNPFOAGK.HIIEBPJCGFN();
		}
		if (BEODMDBHFFG == LNDFCONBBBG.OEILEEOHFNO)
		{
			return LNDFCONBBBG.HIIEBPJCGFN();
		}
		if (BEODMDBHFFG == GKDBHGODLOK.OEILEEOHFNO)
		{
			return GKDBHGODLOK.HIIEBPJCGFN();
		}
		return BIEGNCPDFID<EOPCAFGGBCC>(BEODMDBHFFG)?.HIIEBPJCGFN() ?? false;
	}
}
