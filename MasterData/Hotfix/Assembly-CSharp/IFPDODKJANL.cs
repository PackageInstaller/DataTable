using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class IFPDODKJANL
{
	private List<IKILADIJJOL> AHBILENHHHA;

	private GameObject INHIAHGFODG;

	private Transform FAOHCPPIBIK;

	private List<FMFIMPKJNHH> BOIOLAJEGMJ;

	public IFPDODKJANL(GameObject JKJAHFAKHKB, Transform NMAAHBADPEI)
	{
		AHBILENHHHA = new List<IKILADIJJOL>();
		INHIAHGFODG = JKJAHFAKHKB;
		FAOHCPPIBIK = NMAAHBADPEI;
		BOIOLAJEGMJ = new List<FMFIMPKJNHH>(4);
	}

	public void JFCCBIJJGDD(bool JMIBAFKJDJF, NCNLJOAEJGK AHPBDLGGLLM, ref bool EMAENINLKNB, bool FKHACDIJPEH = true)
	{
		foreach (IKILADIJJOL item2 in AHBILENHHHA)
		{
			item2.AFKPNNBBFNP(IDJOLHPECMD: false);
		}
		EMAENINLKNB = false;
		if (!JMIBAFKJDJF)
		{
			return;
		}
		BOIOLAJEGMJ.Clear();
		foreach (KeyValuePair<long, List<FMFIMPKJNHH>> item3 in Singleton<INILNBIPACN>.Instance.BGJDPJODGNF)
		{
			if (item3.Value == null)
			{
				continue;
			}
			foreach (FMFIMPKJNHH item4 in item3.Value)
			{
				if (item4 == null || item4.LJKGFCNGNEG == null)
				{
					continue;
				}
				foreach (NCNLJOAEJGK item5 in item4.LJKGFCNGNEG)
				{
					if (item5.GPNEDNDNELJ == AHPBDLGGLLM.GPNEDNDNELJ)
					{
						BOIOLAJEGMJ.Add(item4);
						break;
					}
				}
			}
		}
		EMAENINLKNB = BOIOLAJEGMJ.Count > 0;
		for (int i = 0; i < AHBILENHHHA.Count; i++)
		{
			AHBILENHHHA.get_Item(i).AFKPNNBBFNP(JMIBAFKJDJF, (BOIOLAJEGMJ.Count > i) ? BOIOLAJEGMJ.get_Item(i) : null, GJNONNLBMBE: false, FKHACDIJPEH);
		}
		for (int j = AHBILENHHHA.Count; j < BOIOLAJEGMJ.Count; j++)
		{
			IKILADIJJOL item = new IKILADIJJOL(INHIAHGFODG, FAOHCPPIBIK);
			AHBILENHHHA.Add(item);
			AHBILENHHHA.get_Item(j).AFKPNNBBFNP(JMIBAFKJDJF, BOIOLAJEGMJ.get_Item(j), GJNONNLBMBE: false, FKHACDIJPEH);
		}
	}

	public void AFKPNNBBFNP(bool IDJOLHPECMD, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		foreach (IKILADIJJOL item in AHBILENHHHA)
		{
			item.NKHMEOPGCDC(IDJOLHPECMD, GJNONNLBMBE, HFHBKAIPEHN);
		}
	}
}
