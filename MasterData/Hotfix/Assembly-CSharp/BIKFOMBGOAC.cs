using System;
using System.Collections.Generic;
using UnityEngine;

public class BIKFOMBGOAC
{
	private struct ELDGEKHHPKF
	{
		public Vector3 OEKBDIEELED;

		public Vector3 GHGMNJDNGLI;
	}

	private JEMOHMDKCNI JOPHHGNACBO;

	private Collider[] CLNDLKAIJKC = new Collider[32];

	private HashSet<Collider> IGGAJFBCBAM = new HashSet<Collider>();

	private HashSet<Collider> EOBJGMNELIA = new HashSet<Collider>();

	private List<Collider> FMGHJAFGBEO = new List<Collider>();

	private CameraOcclusion IFPMAHIOHMG;

	private bool LLDJKGMEMBE;

	private ELDGEKHHPKF[] APGGCJHEOBH;

	private bool MIIINMLFPAH
	{
		get
		{
			FOLIEOFGDCF fGHIOHCPJCF = JOPHHGNACBO.FGHIOHCPJCF;
			if (fGHIOHCPJCF == null || fGHIOHCPJCF.LADOMFNPHAO)
			{
				return false;
			}
			Type type = fGHIOHCPJCF.KOPOLCBDIDH?.LCLMCBHEGCJ;
			if (!(type == null))
			{
				if (type != typeof(AAONPFIMGLM))
				{
					return type != typeof(FCGCDNCLNIA);
				}
				return false;
			}
			return true;
		}
	}

	public void NIJCKENBIHJ()
	{
		OIMDFDKHIED();
		IGGAJFBCBAM.Clear();
	}

	private void EAEFIELJNGC(Vector3 OEKBDIEELED, Vector3 DKGMOEBPAEL, Quaternion LLKOLAIIBDB)
	{
	}

	public void IAOOLHKJEIM()
	{
		if (!MIIINMLFPAH || JOPHHGNACBO.JLJJLHALGAD == null || JOPHHGNACBO.HCGOICAFHMJ == null)
		{
			OIMDFDKHIED();
			LLDJKGMEMBE = true;
			return;
		}
		if (LLDJKGMEMBE)
		{
			APGGCJHEOBH = null;
			LLDJKGMEMBE = false;
		}
		Collider[] array = JOPHHGNACBO.HCGOICAFHMJ;
		if (!PBDKEHCFNNI(array))
		{
			return;
		}
		IGGAJFBCBAM.Clear();
		int mask = (1 << KBEBLHEANKM.GDFHLAADJHN) | (1 << KBEBLHEANKM.DACEOKOGHOD) | (1 << KBEBLHEANKM.KPDAGMPMJAM);
		foreach (Collider collider in array)
		{
			if (collider == null)
			{
				continue;
			}
			BoxCollider boxCollider = collider as BoxCollider;
			Vector3 vector;
			Vector3 vector2;
			Quaternion quaternion;
			if (boxCollider != null)
			{
				vector = boxCollider.transform.TransformPoint(boxCollider.center);
				vector2 = Vector3.Scale(boxCollider.size * 0.5f, boxCollider.transform.lossyScale);
				quaternion = boxCollider.transform.rotation;
			}
			else
			{
				Bounds bounds = collider.bounds;
				vector = bounds.center;
				vector2 = bounds.extents;
				quaternion = JOPHHGNACBO.MBBACMGANGM;
			}
			int num = Physics.OverlapBoxNonAlloc(vector, vector2, CLNDLKAIJKC, quaternion, mask);
			EAEFIELJNGC(vector, vector2, quaternion);
			for (int j = 0; j < num; j++)
			{
				Collider collider2 = CLNDLKAIJKC[j];
				GameObject gameObject = collider2.gameObject;
				if (gameObject == null || !gameObject.CompareTag("Transparent"))
				{
					continue;
				}
				BoxCollider boxCollider2 = collider2 as BoxCollider;
				if (!(boxCollider2 == null))
				{
					Vector3 size = boxCollider2.size;
					if ((!(size.x <= size.z * 2f) || !(size.z <= size.x * 2f)) && (!(size.x >= 0.9f) || !(size.z >= 0.9f)))
					{
						IGGAJFBCBAM.Add(collider2);
					}
				}
			}
			for (int k = 0; k < num; k++)
			{
				CLNDLKAIJKC[k] = null;
			}
		}
		BGFDBJHBHGH();
		HFPGCGAFOMA(array);
	}

	private void BGFDBJHBHGH()
	{
		if (IFPMAHIOHMG == null && Camera.main != null)
		{
			IFPMAHIOHMG = Camera.main.GetComponent<CameraOcclusion>();
		}
		FMGHJAFGBEO.Clear();
		foreach (Collider eOBJGMNELIum in EOBJGMNELIA)
		{
			if (!IGGAJFBCBAM.Contains(eOBJGMNELIum))
			{
				FMGHJAFGBEO.Add(eOBJGMNELIum);
			}
		}
		if (FMGHJAFGBEO.Count > 0)
		{
			IFPMAHIOHMG?.PFGHMFEIOND(FMGHJAFGBEO, NMBFAHLNFFF: false);
		}
		FMGHJAFGBEO.Clear();
		foreach (Collider item in IGGAJFBCBAM)
		{
			if (!EOBJGMNELIA.Contains(item))
			{
				FMGHJAFGBEO.Add(item);
			}
		}
		if (FMGHJAFGBEO.Count > 0)
		{
			IFPMAHIOHMG?.PFGHMFEIOND(FMGHJAFGBEO, NMBFAHLNFFF: true);
		}
		HashSet<Collider> iGGAJFBCBAM = IGGAJFBCBAM;
		HashSet<Collider> eOBJGMNELIA = EOBJGMNELIA;
		EOBJGMNELIA = iGGAJFBCBAM;
		IGGAJFBCBAM = eOBJGMNELIA;
	}

	private void HFPGCGAFOMA(Collider[] HCPEGCJLEOB)
	{
		if (APGGCJHEOBH == null || APGGCJHEOBH.Length != HCPEGCJLEOB.Length)
		{
			APGGCJHEOBH = new ELDGEKHHPKF[HCPEGCJLEOB.Length];
		}
		for (int i = 0; i < HCPEGCJLEOB.Length; i++)
		{
			if (!(HCPEGCJLEOB[i] == null))
			{
				Bounds bounds = HCPEGCJLEOB[i].bounds;
				APGGCJHEOBH[i].OEKBDIEELED = bounds.center;
				APGGCJHEOBH[i].GHGMNJDNGLI = bounds.extents;
			}
		}
	}

	public BIKFOMBGOAC(JEMOHMDKCNI IPNOBKJIFPP)
	{
		JOPHHGNACBO = IPNOBKJIFPP;
	}

	private bool PBDKEHCFNNI(Collider[] HCPEGCJLEOB)
	{
		if (APGGCJHEOBH == null || APGGCJHEOBH.Length != HCPEGCJLEOB.Length)
		{
			return true;
		}
		for (int i = 0; i < HCPEGCJLEOB.Length; i++)
		{
			if (!(HCPEGCJLEOB[i] == null))
			{
				Bounds bounds = HCPEGCJLEOB[i].bounds;
				if ((bounds.center - APGGCJHEOBH[i].OEKBDIEELED).sqrMagnitude > 0.01f)
				{
					return true;
				}
				if ((bounds.extents - APGGCJHEOBH[i].GHGMNJDNGLI).sqrMagnitude > 0.0001f)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OIMDFDKHIED()
	{
		if (EOBJGMNELIA.Count == 0)
		{
			return;
		}
		if (IFPMAHIOHMG == null && Camera.main != null)
		{
			IFPMAHIOHMG = Camera.main.GetComponent<CameraOcclusion>();
		}
		if (IFPMAHIOHMG != null)
		{
			FMGHJAFGBEO.Clear();
			foreach (Collider eOBJGMNELIum in EOBJGMNELIA)
			{
				FMGHJAFGBEO.Add(eOBJGMNELIum);
			}
			IFPMAHIOHMG.PFGHMFEIOND(FMGHJAFGBEO, NMBFAHLNFFF: false);
		}
		EOBJGMNELIA.Clear();
	}
}
