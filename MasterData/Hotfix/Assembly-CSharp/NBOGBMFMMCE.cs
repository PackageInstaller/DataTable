using System;
using UnityEngine;

public sealed class NBOGBMFMMCE : GLADPLIGBDG
{
	private readonly float EMIJKBAFHJO;

	private float OHPCAKGDMDJ;

	private Vector3 GAOPDDANJBN;

	private bool ACAHMMEAMCL;

	public override CNEANJAGBHH PGLFKGMIOIB => CNEANJAGBHH.OnMoveDistance;

	public override bool IOGKIIDMBLJ => true;

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (DNCPDCJEAIG == null || DNCPDCJEAIG.COAJIAIFHLN == null)
		{
			return;
		}
		Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
		if (!ACAHMMEAMCL)
		{
			GAOPDDANJBN = vector;
			ACAHMMEAMCL = true;
			return;
		}
		OHPCAKGDMDJ += Vector3.Distance(vector, GAOPDDANJBN);
		GAOPDDANJBN = vector;
		if (OHPCAKGDMDJ >= EMIJKBAFHJO)
		{
			OHPCAKGDMDJ = 0f;
			GCCONEJODBG();
			Debug.LogError("===Triggered");
		}
	}

	internal override void CHJEEGJPFMN()
	{
		ACAHMMEAMCL = false;
	}

	public NBOGBMFMMCE(float JCKBGBFEPEA, Action JJKNCOLEFOO)
		: base(JJKNCOLEFOO)
	{
		EMIJKBAFHJO = Mathf.Max(0.0001f, JCKBGBFEPEA);
	}
}
