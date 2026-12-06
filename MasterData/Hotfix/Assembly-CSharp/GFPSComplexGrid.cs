using System;
using System.Collections.Generic;
using UnityEngine;

public class GFPSComplexGrid : HIDInputMono, NEPDHHCDMOM
{
	[SerializeField]
	public NavigableGridBase parentGrid;

	public bool enableOnAwake;

	public List<NavigableGridBase> grids;

	[SerializeField]
	[JDIMOFDFJIA]
	private StarGraphContainer mNavGraph;

	[SerializeField]
	[HideInInspector]
	[JDIMOFDFJIA]
	private List<NavigableGridBase> graphGrid;

	private bool GBLMKMDAMDO;

	public bool OAICPJBLIIA => mNavGraph.HPIFEMHEEMJ();

	public List<NavigableGridBase> IECEEGOPECM
	{
		get
		{
			if (OAICPJBLIIA)
			{
				return graphGrid;
			}
			return grids;
		}
	}

	private bool OHHODPHBFNP(NavigableGridBase JCMPGFFGENB, Vector2Int AEBBPCIEGDJ)
	{
		if (JCMPGFFGENB == null)
		{
			if (parentGrid != null)
			{
				return GamepadInputModule.current.PBMNLFJMBPH(parentGrid, AEBBPCIEGDJ.x, AEBBPCIEGDJ.y);
			}
			return false;
		}
		DPCKJMCEGGE dPCKJMCEGGE = GJCJPNHOAME(AEBBPCIEGDJ);
		NavigableGridBase navigableGridBase = null;
		switch (dPCKJMCEGGE)
		{
		case DPCKJMCEGGE.Down:
			navigableGridBase = JCMPGFFGENB.OPBAFLIGHLF(0, -1, AHDLLAGEJOC);
			break;
		case DPCKJMCEGGE.Left:
			navigableGridBase = JCMPGFFGENB.OPBAFLIGHLF(1, 0, AHDLLAGEJOC);
			break;
		case DPCKJMCEGGE.Right:
			navigableGridBase = JCMPGFFGENB.OPBAFLIGHLF(-1, 0, AHDLLAGEJOC);
			break;
		case DPCKJMCEGGE.Up:
			navigableGridBase = JCMPGFFGENB.OPBAFLIGHLF(0, 1, AHDLLAGEJOC);
			break;
		case DPCKJMCEGGE.None:
			return false;
		}
		if (navigableGridBase != null && AHDLLAGEJOC(navigableGridBase))
		{
			JCMPGFFGENB.KOLCIKCIKPF(JLDANEKNAAH: false);
			navigableGridBase.KOLCIKCIKPF(JLDANEKNAAH: true);
			return true;
		}
		if (parentGrid != null)
		{
			return GamepadInputModule.current.PBMNLFJMBPH(parentGrid, AEBBPCIEGDJ.x, AEBBPCIEGDJ.y);
		}
		return false;
	}

	public bool OEMJMBAPGAO()
	{
		return true;
	}

	private void HCGNMGOHKDK()
	{
		if (!GBLMKMDAMDO)
		{
			return;
		}
		GBLMKMDAMDO = false;
		foreach (NavigableGridBase item in IECEEGOPECM)
		{
			if (item != null)
			{
				item.OnMoveToEdge = (PAKGHMDNCPM)Delegate.Remove(item.OnMoveToEdge, new PAKGHMDNCPM(JCFJIFHKECA));
				if (item.InUse)
				{
					item.KOLCIKCIKPF(JLDANEKNAAH: false);
				}
			}
		}
	}

	public GFPSComplexGrid()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	protected override void AADOHGMEKHM()
	{
		if (!GBLMKMDAMDO)
		{
			return;
		}
		foreach (NavigableGridBase item in IECEEGOPECM)
		{
			if (item != null && AHDLLAGEJOC(item))
			{
				item.KOLCIKCIKPF(JLDANEKNAAH: true);
				break;
			}
		}
	}

	private int AENLAOFLCOP(NavigableGridBase IEELGIJIDAL)
	{
		for (int i = 0; i < IECEEGOPECM.Count; i++)
		{
			if (IECEEGOPECM.get_Item(i) != null && IECEEGOPECM.get_Item(i) == IEELGIJIDAL)
			{
				return i;
			}
		}
		return -1;
	}

	public void NNLKHHJJKAF(StarGraphContainer AGPJGJBJACB, List<NavigableGridBase> KKBNCGLBBOB)
	{
		if (KKBNCGLBBOB.Count != grids.Count)
		{
			return;
		}
		for (int i = 0; i < KKBNCGLBBOB.Count; i++)
		{
			if (KKBNCGLBBOB.get_Item(i) != grids.get_Item(i))
			{
				return;
			}
		}
		mNavGraph = AGPJGJBJACB;
		graphGrid = new List<NavigableGridBase>();
		graphGrid.AddRange(grids);
	}

	public bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		return true;
	}

	private bool JCFJIFHKECA(NavigableGridBase JCMPGFFGENB, Vector2Int AEBBPCIEGDJ)
	{
		if (OAICPJBLIIA)
		{
			return FLKFCADOIAB(JCMPGFFGENB, AEBBPCIEGDJ);
		}
		return OHHODPHBFNP(JCMPGFFGENB, AEBBPCIEGDJ);
	}

	public void MNJJCCIDLDM()
	{
		HCGNMGOHKDK();
	}

	private bool FLKFCADOIAB(NavigableGridBase JCMPGFFGENB, Vector2Int AEBBPCIEGDJ)
	{
		if (JCMPGFFGENB == null)
		{
			if (parentGrid != null)
			{
				return GamepadInputModule.current.PBMNLFJMBPH(parentGrid, AEBBPCIEGDJ.x, AEBBPCIEGDJ.y);
			}
			return false;
		}
		DPCKJMCEGGE dPCKJMCEGGE = GJCJPNHOAME(AEBBPCIEGDJ);
		List<int> head = mNavGraph.Head;
		List<StarGraphContainer.Edge> edges = mNavGraph.Edges;
		if (dPCKJMCEGGE == DPCKJMCEGGE.None)
		{
			return false;
		}
		if (head != null && head.Count != 0 && edges != null)
		{
			int num = AENLAOFLCOP(JCMPGFFGENB);
			if (num != -1)
			{
				for (int num2 = head.get_Item(num); num2 != -1; num2 = edges.get_Item(num2).next)
				{
					if (edges.get_Item(num2).weight == (int)dPCKJMCEGGE)
					{
						int to = edges.get_Item(num2).to;
						if (AHDLLAGEJOC(to))
						{
							JCMPGFFGENB.KOLCIKCIKPF(JLDANEKNAAH: false);
							graphGrid.get_Item(to).KOLCIKCIKPF(JLDANEKNAAH: true);
							return true;
						}
					}
				}
			}
		}
		if (parentGrid != null)
		{
			return GamepadInputModule.current.PBMNLFJMBPH(parentGrid, AEBBPCIEGDJ.x, AEBBPCIEGDJ.y);
		}
		return false;
	}

	private void CMKIOFBFGIB()
	{
		if (GBLMKMDAMDO)
		{
			return;
		}
		GBLMKMDAMDO = true;
		bool flag = false;
		foreach (NavigableGridBase item in IECEEGOPECM)
		{
			if (item != null && AHDLLAGEJOC(item))
			{
				item.OnMoveToEdge = (PAKGHMDNCPM)Delegate.Combine(item.OnMoveToEdge, new PAKGHMDNCPM(JCFJIFHKECA));
				if (!flag)
				{
					item.KOLCIKCIKPF(JLDANEKNAAH: true);
					flag = true;
				}
			}
		}
	}

	private bool AHDLLAGEJOC(NavigableGridBase JCMPGFFGENB)
	{
		if (JCMPGFFGENB != null && JCMPGFFGENB.NABPOBPJCIO() && JCMPGFFGENB.isManualActive && JCMPGFFGENB.actionGroup != NDLPBGGFIIO.APACANAFENH.None)
		{
			return true;
		}
		return false;
	}

	protected override void ENJOHBDDLGM()
	{
		if (enableOnAwake)
		{
			CMKIOFBFGIB();
		}
	}

	private void IOBMJCHIKOP()
	{
		if (grids == null)
		{
			return;
		}
		foreach (NavigableGridBase grid in grids)
		{
			grid.isManualActive = true;
		}
	}

	public bool MNCIHCNFOFJ()
	{
		return true;
	}

	private DPCKJMCEGGE GJCJPNHOAME(Vector2 AEBBPCIEGDJ)
	{
		if (AEBBPCIEGDJ.x > 0f)
		{
			return DPCKJMCEGGE.Right;
		}
		if (AEBBPCIEGDJ.x < 0f)
		{
			return DPCKJMCEGGE.Left;
		}
		if (AEBBPCIEGDJ.y > 0f)
		{
			return DPCKJMCEGGE.Up;
		}
		if (AEBBPCIEGDJ.y < 0f)
		{
			return DPCKJMCEGGE.Down;
		}
		return DPCKJMCEGGE.None;
	}

	private bool AHDLLAGEJOC(int JFDBEBMJNEE)
	{
		NavigableGridBase jCMPGFFGENB = IECEEGOPECM.get_Item(JFDBEBMJNEE);
		return AHDLLAGEJOC(jCMPGFFGENB);
	}

	protected override void PMMCMFCDMEI()
	{
		foreach (NavigableGridBase item in IECEEGOPECM)
		{
			if (item != null && item.InUse)
			{
				item.KOLCIKCIKPF(JLDANEKNAAH: false);
			}
		}
	}

	private bool OHILALGBPAP(NavigableGridBase JCMPGFFGENB, Vector2Int AEBBPCIEGDJ)
	{
		if (!GBLMKMDAMDO)
		{
			return true;
		}
		for (int i = 0; i < IECEEGOPECM.Count; i++)
		{
			if (IECEEGOPECM.get_Item(i) != null && IECEEGOPECM.get_Item(i).InUse)
			{
				return IECEEGOPECM.get_Item(i).actionGroup != NDLPBGGFIIO.APACANAFENH.LeftStick;
			}
		}
		return true;
	}

	public void FPDCOEECBLH()
	{
		if (parentGrid != null)
		{
			parentGrid.OnMoveToEdge = OHILALGBPAP;
		}
		CMKIOFBFGIB();
	}
}
