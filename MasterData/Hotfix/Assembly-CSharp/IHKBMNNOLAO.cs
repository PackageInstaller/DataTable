using System.Collections.Generic;
using LogEngine;

public class IHKBMNNOLAO
{
	private Dictionary<int, EBPKBHDNPAA> EFCHJPADDBP = new Dictionary<int, EBPKBHDNPAA>();

	private Dictionary<int, EHOJMFPOCAE> BHMDFOEIFLG = new Dictionary<int, EHOJMFPOCAE>();

	private PJJAFEOKILO DDDPMPIAIPL;

	private int BCAJCIBMMHC;

	private int OBLIBAIKLNE = -1;

	private void NKMKAMAAGBN()
	{
		for (int i = 0; i < BCAJCIBMMHC; i++)
		{
			if (!EFCHJPADDBP.TryGetValue(i, out var _))
			{
				EBPKBHDNPAA value2 = DDDPMPIAIPL.HMOGIPGGFNK(i, JANJCJEIHJC);
				EFCHJPADDBP.set_Item(i, value2);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<int, EBPKBHDNPAA> item in EFCHJPADDBP)
		{
			item.Value.MHEEICBDOEE();
		}
		EFCHJPADDBP.Clear();
		foreach (KeyValuePair<int, EHOJMFPOCAE> item2 in BHMDFOEIFLG)
		{
			item2.Value.MHEEICBDOEE();
		}
		BHMDFOEIFLG.Clear();
		OBLIBAIKLNE = -1;
	}

	public IHKBMNNOLAO(PJJAFEOKILO GMKEFGLJEAF, int LCKOBLPKNNA, int HALGAOADLMP)
	{
		if (GMKEFGLJEAF == null)
		{
			LoggerHelper.Error("UITabGroup Error Imp Is Null");
			return;
		}
		if (LCKOBLPKNNA <= 0)
		{
			LoggerHelper.Error("UITabGroup Error TabCount Less Than 0");
			return;
		}
		if (HALGAOADLMP < 0)
		{
			LoggerHelper.Error("UITabGroup Error DefaultSelectTab less Than 0");
			return;
		}
		DDDPMPIAIPL = GMKEFGLJEAF;
		BCAJCIBMMHC = LCKOBLPKNNA;
		OBLIBAIKLNE = HALGAOADLMP;
		NKMKAMAAGBN();
		JANJCJEIHJC(OBLIBAIKLNE);
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (!DDDPMPIAIPL.PGHPBNJJMKG(JFDBEBMJNEE))
		{
			return;
		}
		foreach (KeyValuePair<int, EBPKBHDNPAA> item in EFCHJPADDBP)
		{
			item.Value.FDCCAGAIPBJ(item.Key == JFDBEBMJNEE);
		}
		int oBLIBAIKLNE = OBLIBAIKLNE;
		IGKPPHCOPJM(OBLIBAIKLNE)?.FJCKNDEFDKB(JMIBAFKJDJF: false);
		OBLIBAIKLNE = JFDBEBMJNEE;
		EHOJMFPOCAE eHOJMFPOCAE = IGKPPHCOPJM(OBLIBAIKLNE);
		if (eHOJMFPOCAE != null)
		{
			eHOJMFPOCAE.FJCKNDEFDKB(JMIBAFKJDJF: true);
			eHOJMFPOCAE.OOBMAFNFHCM();
		}
		if (EFCHJPADDBP.TryGetValue(OBLIBAIKLNE, out var value))
		{
			EFCHJPADDBP.TryGetValue(oBLIBAIKLNE, out var value2);
			DDDPMPIAIPL.LFOBCGNGCPB(OBLIBAIKLNE, value, value2);
		}
	}

	private EHOJMFPOCAE IGKPPHCOPJM(int OFIODIIEEBC)
	{
		if (OFIODIIEEBC < 0)
		{
			return null;
		}
		if (BHMDFOEIFLG.TryGetValue(OFIODIIEEBC, out var value))
		{
			return value;
		}
		value = DDDPMPIAIPL.ALLDAOKAPFO(OFIODIIEEBC);
		if (value == null)
		{
			LoggerHelper.Error("UITabGroup CreateContent Error Tab Index:" + OFIODIIEEBC);
			return null;
		}
		BHMDFOEIFLG.set_Item(OFIODIIEEBC, value);
		return value;
	}
}
