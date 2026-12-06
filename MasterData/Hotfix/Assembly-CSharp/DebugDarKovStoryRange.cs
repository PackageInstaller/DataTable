using UnityEngine;

public class DebugDarKovStoryRange : DarKovMonoDebugBase<DebugDarKovStoryRange>
{
	public enum LAEKKEKNKFH
	{
		圆形,
		阻断盒
	}

	private const uint DFOAGEFMILF = 999901u;

	public bool autoRefresh = true;

	public float refreshInterval = 0.5f;

	[Multiline(8)]
	public string statusText = string.Empty;

	public bool bypassAll;

	private float BPHIIJKBFCD;

	public LAEKKEKNKFH shape;

	public float testR1 = 8f;

	public float testReturn;

	public Vector3 testBoxSize = new Vector3(8f, 4f, 6f);

	public float testBoxMargin = 1.5f;

	public float autoMoveDistance = 12f;

	private ONNIAJEKIOP PGJFFFBFCOO;

	public bool NNOGNBAIFKC => shape == LAEKKEKNKFH.圆形;

	public bool GNJEHDKOJHH => shape == LAEKKEKNKFH.阻断盒;

	public void OJHGAFLCGFF()
	{
		statusText = MFEEOGCJDIG.DOIDMMLBOFG();
	}

	private void Update()
	{
		MFEEOGCJDIG.FPDDDPJFCOH = bypassAll;
		if (autoRefresh)
		{
			BPHIIJKBFCD += Time.unscaledDeltaTime;
			if (BPHIIJKBFCD >= Mathf.Max(0.1f, refreshInterval))
			{
				BPHIIJKBFCD = 0f;
				statusText = MFEEOGCJDIG.DOIDMMLBOFG();
			}
		}
		if (PGJFFFBFCOO != null)
		{
			IACFAEMGIAP iACFAEMGIAP = PGJFFFBFCOO.OKLKJLAPMGP(Time.deltaTime);
			if (iACFAEMGIAP == IACFAEMGIAP.Reached || iACFAEMGIAP == IACFAEMGIAP.Failed)
			{
				statusText += $"\nautoMoveTest={iACFAEMGIAP} reason={PGJFFFBFCOO.EHJKLDLPGOC}";
				PGJFFFBFCOO = null;
			}
		}
	}

	public void LMNGPCHCHHF()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			if (shape == LAEKKEKNKFH.圆形)
			{
				MFEEOGCJDIG.FEGHMOABNDB(this, 999901u, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, testR1, testReturn);
				return;
			}
			Quaternion quaternion = nOIBENINIII.COAJIAIFHLN.GKNDENADGJN;
			Vector3 oEKBDIEELED = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI + quaternion * Vector3.forward * (testBoxSize.z * 0.5f + 2f);
			MFEEOGCJDIG.OHABDMHGPGM(this, 999901u, oEKBDIEELED, quaternion, testBoxSize, testBoxMargin);
		}
	}

	public void JAHIKPMOPAB()
	{
		PGJFFFBFCOO?.OFCHJEBIIKP();
		PGJFFFBFCOO = null;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void OnDestroy()
	{
		PGJFFFBFCOO?.OFCHJEBIIKP();
		MFEEOGCJDIG.PDGGADDEDAF(this);
	}

	public override string NFOHNMBCPAM()
	{
		return "剧情范围约束";
	}

	public void AFBFADJKPMC()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			PGJFFFBFCOO?.OFCHJEBIIKP();
			PGJFFFBFCOO = new ONNIAJEKIOP(nOIBENINIII, CLGJBPHIDFJ.EPBGECLOGCC());
			Vector3 jAHKKHCNIIK = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI + nOIBENINIII.COAJIAIFHLN.GKNDENADGJN * Vector3.forward * autoMoveDistance;
			PGJFFFBFCOO.Start(jAHKKHCNIIK);
		}
	}

	public void HNIEMNKGGAO()
	{
		MFEEOGCJDIG.HNIEMNKGGAO();
	}

	public void NOLFHLKAOLH()
	{
		MFEEOGCJDIG.FPNPPHIPMGF(999901u, ECACABAAFDJ: true);
	}

	public void EJLEKPLJLPD()
	{
		MFEEOGCJDIG.EJLEKPLJLPD(999901u);
	}

	public void EAIDHNPIKMK()
	{
		MFEEOGCJDIG.FPNPPHIPMGF(999901u, ECACABAAFDJ: false);
	}
}
