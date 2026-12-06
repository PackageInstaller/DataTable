using System.Collections.Generic;

public class FSMMgr : SingleTon<FSMMgr>
{
	private HashSet<KMIMFPHGMLC> KIGICALECNN;

	private new void Awake()
	{
		base.Awake();
		KIGICALECNN = new HashSet<KMIMFPHGMLC>();
		LMGCDCNJKDJ();
		KIGICALECNN.Add(new JOPANDLIPGF());
	}

	private void LMGCDCNJKDJ()
	{
		foreach (KMIMFPHGMLC item in KIGICALECNN)
		{
			item.GDFIIIIBNKO();
		}
	}

	public void OFAEGKBMGNN<T>(int PAPJDGEPNMB) where T : KMIMFPHGMLC
	{
		foreach (KMIMFPHGMLC item in KIGICALECNN)
		{
			if (item is T)
			{
				item.OPECIDLDCFA(PAPJDGEPNMB);
				break;
			}
		}
	}
}
