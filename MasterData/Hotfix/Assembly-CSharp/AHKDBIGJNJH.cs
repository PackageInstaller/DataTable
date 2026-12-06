using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class AHKDBIGJNJH : IDisposable
{
	private static readonly Dictionary<CanvasGroup, AHKDBIGJNJH> DBGEBDECNEP = new Dictionary<CanvasGroup, AHKDBIGJNJH>();

	private readonly CanvasGroup ILKJMGLLLAJ;

	private readonly CanvasGroup PMPBDDFOKEE;

	private bool PCPEIAGPNHD;

	private float EBGCJAJCLHK;

	private float CKJCCGMMLNK;

	public void Dispose()
	{
		CIHOBLAFLGL();
	}

	private void IJMKFODMLGC()
	{
		if (PCPEIAGPNHD)
		{
			AHKDBIGJNJH value;
			if (ILKJMGLLLAJ == null || PMPBDDFOKEE == null)
			{
				CIHOBLAFLGL();
			}
			else if (DBGEBDECNEP.TryGetValue(ILKJMGLLLAJ, out value) && value == this)
			{
				ILKJMGLLLAJ.alpha = 1f;
				PMPBDDFOKEE.alpha = 1f;
			}
		}
	}

	public void CIHOBLAFLGL()
	{
		if (!PCPEIAGPNHD)
		{
			return;
		}
		PCPEIAGPNHD = false;
		Canvas.willRenderCanvases -= IJMKFODMLGC;
		if (DBGEBDECNEP.TryGetValue(ILKJMGLLLAJ, out var value) && value == this)
		{
			DBGEBDECNEP.Remove(ILKJMGLLLAJ);
			if (ILKJMGLLLAJ != null)
			{
				ILKJMGLLLAJ.alpha = EBGCJAJCLHK;
			}
			if (PMPBDDFOKEE != null)
			{
				PMPBDDFOKEE.alpha = CKJCCGMMLNK;
			}
		}
	}

	public void DPKIFEBIKEK()
	{
		if (!PCPEIAGPNHD && !(ILKJMGLLLAJ == null) && !(PMPBDDFOKEE == null))
		{
			if (DBGEBDECNEP.TryGetValue(ILKJMGLLLAJ, out var value))
			{
				value.CIHOBLAFLGL();
			}
			EBGCJAJCLHK = ILKJMGLLLAJ.alpha;
			CKJCCGMMLNK = PMPBDDFOKEE.alpha;
			DBGEBDECNEP.set_Item(ILKJMGLLLAJ, this);
			PCPEIAGPNHD = true;
			Canvas.willRenderCanvases += IJMKFODMLGC;
			IJMKFODMLGC();
		}
	}

	public AHKDBIGJNJH(CanvasGroup FHPEIBHNCNJ, CanvasGroup GMMOMGEMNBG)
	{
		ILKJMGLLLAJ = FHPEIBHNCNJ;
		PMPBDDFOKEE = GMMOMGEMNBG;
	}
}
