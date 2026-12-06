using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class PFKELJOCMCF
{
	private CKNMMJLCHHH GBJKDPOFEOM;

	[CompilerGenerated]
	private RectTransform AOGPEIMFLNB__BackingField;

	public RectTransform KFNAJMNOBDL
	{
		[CompilerGenerated]
		get
		{
			return AOGPEIMFLNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AOGPEIMFLNB__BackingField = value;
		}
	}

	public void COLDJCAAFOG(Vector2 DCAIBMNLHCH, Vector2 FNOHINBDLFJ)
	{
		if ((FNOHINBDLFJ - DCAIBMNLHCH).sqrMagnitude <= 0.0001f)
		{
			BNMIMODLHDJ();
		}
		else
		{
			GBJKDPOFEOM?.FJCKNDEFDKB(DCAIBMNLHCH, FNOHINBDLFJ);
		}
	}

	public PFKELJOCMCF(RectTransform DDCLBGMMECA)
	{
		KFNAJMNOBDL = ((DDCLBGMMECA != null) ? (DDCLBGMMECA.parent as RectTransform) : null);
		GBJKDPOFEOM = new CKNMMJLCHHH(DDCLBGMMECA, KFNAJMNOBDL);
	}

	public void GCOIBHGFMOC()
	{
		GBJKDPOFEOM?.GCOIBHGFMOC();
		GBJKDPOFEOM = null;
		KFNAJMNOBDL = null;
	}

	public void BNMIMODLHDJ()
	{
		GBJKDPOFEOM?.BNMIMODLHDJ();
	}
}
