using UnityEngine;

public class HBGJDIEAING
{
	private GameObject AAFLPOEJELP;

	private Transform CGALHNDBCOK;

	public Vector3 OPADFCOKLIM
	{
		get
		{
			return CGALHNDBCOK.position;
		}
		set
		{
			CGALHNDBCOK.position = value;
		}
	}

	public Vector3 ANDDEMIPBPJ
	{
		get
		{
			return CGALHNDBCOK.localPosition;
		}
		set
		{
			CGALHNDBCOK.localPosition = value;
		}
	}

	public Vector3 NHOLIFGCJGI
	{
		get
		{
			return CGALHNDBCOK.eulerAngles;
		}
		set
		{
			CGALHNDBCOK.eulerAngles = value;
		}
	}

	public Vector3 EGIACEOBAOL
	{
		get
		{
			return CGALHNDBCOK.localEulerAngles;
		}
		set
		{
			CGALHNDBCOK.localEulerAngles = value;
		}
	}

	public Vector3 KOKKONFAHHP
	{
		get
		{
			return CGALHNDBCOK.right;
		}
		set
		{
			CGALHNDBCOK.right = value;
		}
	}

	public Vector3 PDOJHIHOJKC
	{
		get
		{
			return CGALHNDBCOK.up;
		}
		set
		{
			CGALHNDBCOK.up = value;
		}
	}

	public Vector3 KJHBGFCCFCE
	{
		get
		{
			return CGALHNDBCOK.forward;
		}
		set
		{
			CGALHNDBCOK.forward = value;
		}
	}

	public Quaternion LLKOLAIIBDB
	{
		get
		{
			return CGALHNDBCOK.rotation;
		}
		set
		{
			CGALHNDBCOK.rotation = value;
		}
	}

	public Quaternion GOKLEPHMCJB
	{
		get
		{
			return CGALHNDBCOK.localRotation;
		}
		set
		{
			CGALHNDBCOK.localRotation = value;
		}
	}

	public Vector3 LEHHNMHJKJO
	{
		get
		{
			return CGALHNDBCOK.localScale;
		}
		set
		{
			CGALHNDBCOK.localScale = value;
		}
	}

	public Transform NMMILDIJDLE
	{
		get
		{
			return CGALHNDBCOK.parent;
		}
		set
		{
			CGALHNDBCOK.parent = value;
		}
	}

	public Matrix4x4 ADPCADEBPLA => CGALHNDBCOK.worldToLocalMatrix;

	public Matrix4x4 NLKHINMHEHI => CGALHNDBCOK.localToWorldMatrix;

	public void CDGBJPIFIIN(Transform PDHMIFOADMN)
	{
		CGALHNDBCOK.SetParent(PDHMIFOADMN, worldPositionStays: true);
	}

	public void CDGBJPIFIIN(Transform NMMILDIJDLE, bool DEOFNMNBAKN)
	{
		CGALHNDBCOK.SetParent(NMMILDIJDLE, DEOFNMNBAKN);
	}

	public HBGJDIEAING(GameObject LLJMDMEOLKJ)
	{
		AAFLPOEJELP = LLJMDMEOLKJ;
		CGALHNDBCOK = LLJMDMEOLKJ.transform;
	}

	public void FPHNKDEMCDG(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		CGALHNDBCOK.SetPositionAndRotation(OPADFCOKLIM, LLKOLAIIBDB);
	}

	public void EBPDBGGJCOE(Vector3 EKLMGDOHCIM, Space NNBBCNJPFJK)
	{
		CGALHNDBCOK.Translate(EKLMGDOHCIM, NNBBCNJPFJK);
	}
}
