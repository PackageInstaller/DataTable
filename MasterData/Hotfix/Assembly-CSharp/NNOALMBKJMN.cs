using System;
using System.Collections.Generic;
using GF.DarKov;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class NNOALMBKJMN : OGCPIJPJHII
{
	private GameObject JCHMDFLIJAF;

	private LineRenderer FFGOONKPOJE;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	private void BMMHOPGLOLO()
	{
		if (!(JCHMDFLIJAF != null))
		{
			JCHMDFLIJAF = new GameObject("DarKovGuideWorldPath");
			Transform transform = DarKovGameRoot.JEOOEMICLIC;
			if (transform != null)
			{
				JCHMDFLIJAF.transform.SetParent(transform, worldPositionStays: false);
			}
			JCHMDFLIJAF.transform.eulerAngles = new Vector3(90f, 0f, 0f);
			FFGOONKPOJE = JCHMDFLIJAF.AddComponent<LineRenderer>();
			FFGOONKPOJE.alignment = LineAlignment.Local;
			FFGOONKPOJE.material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eMoveLine);
			FFGOONKPOJE.widthMultiplier = 0.5f;
			FFGOONKPOJE.shadowCastingMode = ShadowCastingMode.Off;
			FFGOONKPOJE.receiveShadows = false;
			FFGOONKPOJE.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
			FFGOONKPOJE.sortingOrder = 999;
		}
	}

	public NNOALMBKJMN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void NCFGGHHJPFB()
	{
		if (JCHMDFLIJAF != null)
		{
			UnityEngine.Object.Destroy(JCHMDFLIJAF);
			JCHMDFLIJAF = null;
		}
		FFGOONKPOJE = null;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (!(FJOHFBDLKDH is NMABCGEHAMH { IJKEAFKNBND: not null } nMABCGEHAMH) || nMABCGEHAMH.IJKEAFKNBND.Length < 2)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		try
		{
			BMMHOPGLOLO();
			MGFEAEGINBI(nMABCGEHAMH);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} world path build failed err={1}", "[DarKovGuide]", arg));
			NCFGGHHJPFB();
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	public void BNMIMODLHDJ()
	{
		NCFGGHHJPFB();
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}

	private void MGFEAEGINBI(NMABCGEHAMH FJOHFBDLKDH)
	{
		IList<Vector3> list = FJOHFBDLKDH.IJKEAFKNBND;
		if (FJOHFBDLKDH.HFLNHJDDNMC)
		{
			list = AJOOKCLJMAP.BFFCPFJKDBG(FJOHFBDLKDH.IJKEAFKNBND, 10, 1.8f);
		}
		FFGOONKPOJE.positionCount = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			FFGOONKPOJE.SetPosition(i, list.get_Item(i));
		}
		Color color = (FJOHFBDLKDH.CLMHKIKNFKA ? Color.white : Color.gray);
		FFGOONKPOJE.startColor = color;
		FFGOONKPOJE.endColor = color;
	}
}
