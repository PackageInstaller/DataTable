using System;
using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

internal sealed class FLMKADIIKNM
{
	private readonly ScrollListChild GCKPICKEBLK;

	private readonly Func<Vector3, Vector2> JKLKFELDALK;

	private readonly List<HNKLGPMJLGF> LMONCBPPNJA = new List<HNKLGPMJLGF>();

	private float OGFPLCMENDL = 1f;

	private bool MDHKHJMLLIM = true;

	public void NIJCKENBIHJ()
	{
		LMONCBPPNJA.Clear();
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		MDHKHJMLLIM = KGLHBNLBMMA;
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).FCHGPGONDMM(KGLHBNLBMMA);
		}
	}

	public void LDLOOKIHCMO(DarkovMapNameConfig DMLAAAJAFLL)
	{
		if (!(GCKPICKEBLK == null) && JKLKFELDALK != null && DMLAAAJAFLL != null)
		{
			Transform transform = GCKPICKEBLK.JBJILGPFMHJ();
			if (!(transform == null))
			{
				HNKLGPMJLGF hNKLGPMJLGF = new HNKLGPMJLGF((transform as RectTransform) ?? transform.GetComponent<RectTransform>());
				hNKLGPMJLGF.MHCBHMHCEJC(DMLAAAJAFLL.name);
				hNKLGPMJLGF.IKFEKJOELCN(JKLKFELDALK(new Vector3(DMLAAAJAFLL.worldPosition.x, 0f, DMLAAAJAFLL.worldPosition.y)));
				hNKLGPMJLGF.FEENCLBGFPF(OGFPLCMENDL);
				hNKLGPMJLGF.FCHGPGONDMM(MDHKHJMLLIM);
				transform.gameObject.name = $"MapName_{DMLAAAJAFLL.id}_{DMLAAAJAFLL.name}";
				LMONCBPPNJA.Add(hNKLGPMJLGF);
			}
		}
	}

	public void FEENCLBGFPF(float NLEPJEHDPIN)
	{
		OGFPLCMENDL = NLEPJEHDPIN;
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).FEENCLBGFPF(NLEPJEHDPIN);
		}
	}

	public void GCOIBHGFMOC()
	{
		NIJCKENBIHJ();
	}

	public FLMKADIIKNM(ScrollListChild OKPCKJFLLPD, Func<Vector3, Vector2> GGJHKFGJJLN)
	{
		GCKPICKEBLK = OKPCKJFLLPD;
		JKLKFELDALK = GGJHKFGJJLN;
		GCKPICKEBLK?.PNIJEOPHBEE();
	}
}
