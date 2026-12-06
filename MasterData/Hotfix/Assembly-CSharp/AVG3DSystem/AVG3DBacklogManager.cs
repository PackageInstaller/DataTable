using System.Collections.Generic;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DBacklogManager : MonoBehaviour
{
	private int IJHEOJGALIH = 999;

	[SerializeField]
	private bool ignoreLog;

	[SerializeField]
	private BacklogEvent onAddPage = new BacklogEvent();

	[SerializeField]
	private BacklogEvent onAddData = new BacklogEvent();

	private List<JAGEOLPKACM> CBMMNDIEDFD = new List<JAGEOLPKACM>();

	public int MLPNFLFBGAI => IJHEOJGALIH;

	public bool PMMBEDMGIHJ
	{
		get
		{
			return ignoreLog;
		}
		set
		{
			ignoreLog = value;
		}
	}

	public BacklogEvent ABOLCFCCJJN => onAddPage;

	public BacklogEvent FBGPMLPLDHI => onAddData;

	public List<JAGEOLPKACM> OIODMFDJHFN => CBMMNDIEDFD;

	public JAGEOLPKACM EHCNIBKEEPD
	{
		get
		{
			if (OIODMFDJHFN.Count <= 0)
			{
				return null;
			}
			return OIODMFDJHFN.get_Item(OIODMFDJHFN.Count - 1);
		}
	}

	public void BOOANDLFHCI()
	{
		NIJCKENBIHJ();
	}

	public void NIJCKENBIHJ()
	{
		CBMMNDIEDFD.Clear();
	}

	private void NAGNGPDDKAC(JAGEOLPKACM GFNKLLBLKLK)
	{
		if (!PMMBEDMGIHJ)
		{
			CBMMNDIEDFD.Add(GFNKLLBLKLK);
			if (CBMMNDIEDFD.Count > MLPNFLFBGAI)
			{
				CBMMNDIEDFD.RemoveAt(0);
			}
		}
	}

	internal void FPAAPFGMIGH(JAGEOLPKACM.KPDKNBKNDDK NACEJAFNOJL)
	{
		onAddData.Invoke(this);
		if (!PMMBEDMGIHJ)
		{
			BBODBGHAFBE();
			JAGEOLPKACM jAGEOLPKACM = EHCNIBKEEPD;
			if (jAGEOLPKACM != null)
			{
				NACEJAFNOJL.PLGMAJGIDGG = JAGEOLPKACM.LDKKHJJFLMH.Selection;
				jAGEOLPKACM.AKHINCPIMIJ(NACEJAFNOJL);
			}
			AJDOBNKHDIJ();
		}
	}

	internal void PLNOCFLKOKC(EANCBNDDOBC KHANCEHNAEE)
	{
		onAddData.Invoke(this);
		if (!PMMBEDMGIHJ)
		{
			EHCNIBKEEPD?.AKHINCPIMIJ(KHANCEHNAEE);
		}
	}

	internal void BBODBGHAFBE()
	{
		onAddPage.Invoke(this);
		if (!PMMBEDMGIHJ)
		{
			NAGNGPDDKAC(new JAGEOLPKACM());
		}
	}

	internal void AJDOBNKHDIJ()
	{
		JAGEOLPKACM jAGEOLPKACM = EHCNIBKEEPD;
		if (jAGEOLPKACM != null && jAGEOLPKACM.ACICCCDGLIF)
		{
			CBMMNDIEDFD.RemoveAt(CBMMNDIEDFD.Count - 1);
		}
	}
}
