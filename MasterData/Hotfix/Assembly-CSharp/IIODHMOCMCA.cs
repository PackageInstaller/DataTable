using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class IIODHMOCMCA
{
	[CompilerGenerated]
	private readonly GEGBEOJGOOD LIANBACABLO__BackingField;

	[CompilerGenerated]
	private readonly Vector3 JELFOBLLCOA__BackingField;

	[CompilerGenerated]
	private readonly float OBOCEAMONDP__BackingField;

	[CompilerGenerated]
	private readonly Vector2 PFBFIJKMPOG__BackingField;

	[CompilerGenerated]
	private Vector3 BCOCMDLMOGB__BackingField;

	public GEGBEOJGOOD GHOLELMCPFC
	{
		[CompilerGenerated]
		get
		{
			return LIANBACABLO__BackingField;
		}
	}

	public Vector3 JNNLCMGPHAK
	{
		[CompilerGenerated]
		get
		{
			return JELFOBLLCOA__BackingField;
		}
	}

	public float ICHJGHBBPGO
	{
		[CompilerGenerated]
		get
		{
			return OBOCEAMONDP__BackingField;
		}
	}

	public Vector2 GNGBDDHDBMH
	{
		[CompilerGenerated]
		get
		{
			return PFBFIJKMPOG__BackingField;
		}
	}

	public Vector3 ONBKNMNFHBP
	{
		[CompilerGenerated]
		get
		{
			return BCOCMDLMOGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BCOCMDLMOGB__BackingField = value;
		}
	}

	public IIODHMOCMCA(GEGBEOJGOOD NLGPEGFIHJN, Vector3 KHILNMLJJBN, float GMDLIAICJED, Vector2 DKGMOEBPAEL, Vector3 MJKKFAGFKPA)
	{
		LIANBACABLO__BackingField = NLGPEGFIHJN;
		JELFOBLLCOA__BackingField = new Vector3(KHILNMLJJBN.x, 0f, KHILNMLJJBN.z);
		OBOCEAMONDP__BackingField = GMDLIAICJED;
		PFBFIJKMPOG__BackingField = DKGMOEBPAEL;
		FKPJNJPLCNG(MJKKFAGFKPA);
	}

	public Vector3 JLMICOGNMBA()
	{
		Vector3 vector = GHOLELMCPFC.NNIKPDKALCI;
		Vector3 vector2 = GHOLELMCPFC.GKNDENADGJN * ONBKNMNFHBP;
		return new Vector3(vector.x + vector2.x, vector.y + ICHJGHBBPGO, vector.z + vector2.z);
	}

	public void FKPJNJPLCNG(Vector3 OKEJNPGHLKM)
	{
		Vector3 vector = GHOLELMCPFC.NNIKPDKALCI;
		Vector3 iMBDBDFDNLH = Quaternion.Inverse(GHOLELMCPFC.GKNDENADGJN) * new Vector3(OKEJNPGHLKM.x - vector.x, 0f, OKEJNPGHLKM.z - vector.z);
		iMBDBDFDNLH.x = Mathf.Clamp(iMBDBDFDNLH.x, JNNLCMGPHAK.x - GNGBDDHDBMH.x, JNNLCMGPHAK.x + GNGBDDHDBMH.x);
		iMBDBDFDNLH.y = 0f;
		iMBDBDFDNLH.z = Mathf.Clamp(iMBDBDFDNLH.z, JNNLCMGPHAK.z - GNGBDDHDBMH.y, JNNLCMGPHAK.z + GNGBDDHDBMH.y);
		ONBKNMNFHBP = iMBDBDFDNLH;
	}
}
