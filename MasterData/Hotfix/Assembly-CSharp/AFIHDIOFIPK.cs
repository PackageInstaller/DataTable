using System.Collections.Generic;
using UnityEngine;

public class AFIHDIOFIPK : LBLOGPKEDLI
{
	public int CEJCMABFANK = 1;

	private PHIKKEPADGA EJIGHHIBJJF = PHIKKEPADGA.eNum;

	private bool FICJLCALOEK;

	private List<(NCNLJOAEJGK, IKOFNGCNDLH)> PJPBBMNGHDA = new List<(NCNLJOAEJGK, IKOFNGCNDLH)>();

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void FIGBNJFFPAI(BDMBBEEBBJP JIDAPEJFCPB)
	{
		base.FIGBNJFFPAI(JIDAPEJFCPB);
		EJIGHHIBJJF = PHIKKEPADGA.eNum;
		PJPBBMNGHDA.Clear();
	}

	private bool FPJMBDMGJFI(PHIKKEPADGA ACCPPFCJFKG, int OOEDCAEDMPH = 1)
	{
		PJPBBMNGHDA.Clear();
		return DMAIBPDOCDD.JOFCDBFLMNO.BNNHIDJKPJK(MAOHHLJACDI.COAJIAIFHLN.FHLDLJFHCML, ACCPPFCJFKG, ref OOEDCAEDMPH, ref PJPBBMNGHDA);
	}

	private PHIKKEPADGA NALKNCJFAOK(Vector2 ACCPPFCJFKG)
	{
		PHIKKEPADGA pHIKKEPADGA = PHIKKEPADGA.eNum;
		if (Mathf.Abs(ACCPPFCJFKG.x) > Mathf.Abs(ACCPPFCJFKG.y))
		{
			if (ACCPPFCJFKG.x > 0f)
			{
				return PHIKKEPADGA.eLeft;
			}
			return PHIKKEPADGA.eRight;
		}
		if (ACCPPFCJFKG.y > 0f)
		{
			return PHIKKEPADGA.eDown;
		}
		return PHIKKEPADGA.eUp;
	}

	public override void HLJJBFMFKNL(BDMBBEEBBJP JIDAPEJFCPB)
	{
		base.HLJJBFMFKNL(JIDAPEJFCPB);
	}

	public override bool PHBHPOGLEHJ(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (FICJLCALOEK)
		{
			return false;
		}
		Vector3 vector = LHNLBNABPBD.COAJIAIFHLN.EHHBOIHKAOJ - MAOHHLJACDI.COAJIAIFHLN.EHHBOIHKAOJ;
		PHIKKEPADGA pHIKKEPADGA = NALKNCJFAOK(new Vector2(vector.x, vector.z));
		if (pHIKKEPADGA != EJIGHHIBJJF)
		{
			EJIGHHIBJJF = pHIKKEPADGA;
			FPJMBDMGJFI(EJIGHHIBJJF);
		}
		return PJPBBMNGHDA.Count > 0;
	}

	public override void ABBBNCGFAON()
	{
		int num = 3;
		FPJMBDMGJFI(EJIGHHIBJJF, num);
		if (PJPBBMNGHDA.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"not find move grids,dir:{EJIGHHIBJJF},depth:{num}");
		}
		else
		{
			PJPBBMNGHDA.get_Item(PJPBBMNGHDA.Count - 1);
		}
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
	}

	public void GHLJMLFGFCN(bool FICJLCALOEK)
	{
		this.FICJLCALOEK = FICJLCALOEK;
	}

	public AFIHDIOFIPK(BDMBBEEBBJP CLIKMHMGOEF)
		: base(CLIKMHMGOEF)
	{
	}
}
