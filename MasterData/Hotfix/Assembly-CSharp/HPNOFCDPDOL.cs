using System.Collections.Generic;
using CommonFrameWork;
using GF2.MNCandyCatch;
using UnityEngine;

public class HPNOFCDPDOL
{
	private List<CandyCatchFoodItem> ACBALLPLKNE = new List<CandyCatchFoodItem>();

	private Queue<CandyCatchFoodItem> KANMMPFNDKO = new Queue<CandyCatchFoodItem>();

	private List<CandyCatchTipsItem> KALJDOGEGGF = new List<CandyCatchTipsItem>();

	private Queue<CandyCatchTipsItem> LDDGFAMEFHE = new Queue<CandyCatchTipsItem>();

	private Dictionary<HHKNBGNFBKK, List<GameObject>> LLAOJNKCCMJ = new Dictionary<HHKNBGNFBKK, List<GameObject>>();

	private Dictionary<HHKNBGNFBKK, Queue<GameObject>> GJOJJBOJKEH = new Dictionary<HHKNBGNFBKK, Queue<GameObject>>();

	public void CNHPINCKJDG(CandyCatchTipsItem OIAPNLFMIFI)
	{
		LDDGFAMEFHE.Enqueue(OIAPNLFMIFI);
	}

	public void GGEDAFGGFOG(bool MPPODPFAKAE)
	{
		foreach (CandyCatchFoodItem item in ACBALLPLKNE)
		{
			item.GGEDAFGGFOG(MPPODPFAKAE);
		}
	}

	public void GCOIBHGFMOC()
	{
		KANMMPFNDKO.Clear();
		KANMMPFNDKO = null;
		foreach (CandyCatchFoodItem item in ACBALLPLKNE)
		{
			item.GCOIBHGFMOC();
		}
		ACBALLPLKNE.Clear();
		ACBALLPLKNE = null;
		GJOJJBOJKEH.Clear();
		GJOJJBOJKEH = null;
		foreach (KeyValuePair<HHKNBGNFBKK, List<GameObject>> item2 in LLAOJNKCCMJ)
		{
			foreach (GameObject item3 in item2.Value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item3);
			}
		}
		LLAOJNKCCMJ.Clear();
		LLAOJNKCCMJ = null;
	}

	public void NFAEEEELIDE(HHKNBGNFBKK PAPJDGEPNMB, GameObject BPNAMLNEDMJ = null)
	{
		if (!GJOJJBOJKEH.ContainsKey(PAPJDGEPNMB) || !LLAOJNKCCMJ.ContainsKey(PAPJDGEPNMB))
		{
			return;
		}
		if (BPNAMLNEDMJ != null)
		{
			BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			GJOJJBOJKEH.get_Item(PAPJDGEPNMB).Enqueue(BPNAMLNEDMJ);
			return;
		}
		Queue<GameObject> queue = GJOJJBOJKEH.get_Item(PAPJDGEPNMB);
		foreach (GameObject item in LLAOJNKCCMJ.get_Item(PAPJDGEPNMB))
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
			queue.Enqueue(item);
		}
	}

	public CandyCatchFoodItem OCHGHHONGBB()
	{
		if (KANMMPFNDKO.Count == 0)
		{
			CandyCatchFoodItem candyCatchFoodItem = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LAKBOGLJOCL.GDMLJBHOALH).AddComponent<CandyCatchFoodItem>();
			ACBALLPLKNE.Add(candyCatchFoodItem);
			return candyCatchFoodItem;
		}
		return KANMMPFNDKO.Dequeue();
	}

	public void AIJCDHLONON()
	{
		LDDGFAMEFHE.Clear();
		LDDGFAMEFHE = null;
		foreach (CandyCatchTipsItem item in KALJDOGEGGF)
		{
			item.GCOIBHGFMOC();
		}
		KALJDOGEGGF.Clear();
		KALJDOGEGGF = null;
	}

	public CandyCatchTipsItem OCBIFLEAPMB()
	{
		if (LDDGFAMEFHE.Count == 0)
		{
			CandyCatchTipsItem candyCatchTipsItem = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LAKBOGLJOCL.LDMEGPNJFHA).AddComponent<CandyCatchTipsItem>();
			KALJDOGEGGF.Add(candyCatchTipsItem);
			return candyCatchTipsItem;
		}
		return LDDGFAMEFHE.Dequeue();
	}

	public GameObject DKIJBNAAINI(HHKNBGNFBKK PAPJDGEPNMB)
	{
		if (!GJOJJBOJKEH.ContainsKey(PAPJDGEPNMB))
		{
			GJOJJBOJKEH.Add(PAPJDGEPNMB, new Queue<GameObject>());
			LLAOJNKCCMJ.Add(PAPJDGEPNMB, new List<GameObject>());
		}
		Queue<GameObject> queue = GJOJJBOJKEH.get_Item(PAPJDGEPNMB);
		if (queue.Count == 0)
		{
			string lJOKKHADJFE = "";
			switch (PAPJDGEPNMB)
			{
			case HHKNBGNFBKK.ItemDisappear:
				lJOKKHADJFE = LAKBOGLJOCL.MBOJKPPANLM;
				break;
			case HHKNBGNFBKK.DoubleDrop:
				lJOKKHADJFE = LAKBOGLJOCL.PGKKHONJMNJ;
				break;
			case HHKNBGNFBKK.Invincibility:
				lJOKKHADJFE = LAKBOGLJOCL.FLBIIKILNCP;
				break;
			case HHKNBGNFBKK.Invincibility2:
				lJOKKHADJFE = LAKBOGLJOCL.ECKABFLEEIL;
				break;
			case HHKNBGNFBKK.Magnet:
				lJOKKHADJFE = LAKBOGLJOCL.FPLIFHPKCHC;
				break;
			case HHKNBGNFBKK.Debuff:
				lJOKKHADJFE = LAKBOGLJOCL.LDJKBMEGKCI;
				break;
			}
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			LLAOJNKCCMJ.get_Item(PAPJDGEPNMB).Add(gameObject);
			return gameObject;
		}
		return queue.Dequeue();
	}

	public void CNHOFICPCMD(CandyCatchFoodItem OIAPNLFMIFI)
	{
		KANMMPFNDKO.Enqueue(OIAPNLFMIFI);
	}
}
