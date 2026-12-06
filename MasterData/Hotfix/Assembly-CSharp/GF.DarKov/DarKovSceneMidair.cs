using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public class DarKovSceneMidair : MonoBehaviour
{
	public enum FMHKEEHPIGC
	{
		Mesh,
		Custom
	}

	[Serializable]
	public class Shape
	{
		public JJHIGFGHGMP Type;

		public Vector3 Center;

		public Vector3 Size;

		public Shape()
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

		public bool JHCOLMBGLMM()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public FMHKEEHPIGC type;

	public List<Shape> shapes = new List<Shape>();

	private Mesh GFODHDLNLKL;

	private Vector3[] HPBAPHLCLHM;

	private int[] NOELGNFPMHO;

	private bool GGPCNLGBNII;

	private bool AHHMLLKOCAH;

	private GBKHGKCNLLH PJJNOGMNMOP;

	private GBKHGKCNLLH.DDMOFGMNPKJ KHLHPLBANHB;

	private void OnDestroy()
	{
		if (KHLHPLBANHB != null && KHLHPLBANHB.BJHIGAPDGBP != 0)
		{
			PJJNOGMNMOP?.GGNIPKNAHKJ(KHLHPLBANHB.BJHIGAPDGBP, 7u);
			PJJNOGMNMOP?.FIBAAEDGHFC(KHLHPLBANHB.BJHIGAPDGBP);
			KHLHPLBANHB = null;
		}
	}

	private void DBEABLMAIIB(bool ECACABAAFDJ)
	{
		if (KHLHPLBANHB != null && KHLHPLBANHB.BJHIGAPDGBP != 0 && PJJNOGMNMOP != null)
		{
			AHHMLLKOCAH = ECACABAAFDJ;
			if (AHHMLLKOCAH)
			{
				PJJNOGMNMOP.CHEOANDAGAM(KHLHPLBANHB.BJHIGAPDGBP, 7u);
			}
			else
			{
				PJJNOGMNMOP.GGNIPKNAHKJ(KHLHPLBANHB.BJHIGAPDGBP, 7u);
			}
		}
	}

	private void Update()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		if (GGPCNLGBNII && !AHHMLLKOCAH)
		{
			DBEABLMAIIB(ECACABAAFDJ: true);
		}
	}

	private void OnEnable()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		DBEABLMAIIB(ECACABAAFDJ: true);
	}

	private void OnDisable()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		DBEABLMAIIB(ECACABAAFDJ: false);
	}

	private void Awake()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
	}

	private void LPGHBBNLIFA()
	{
		PJJNOGMNMOP = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (PJJNOGMNMOP == null)
		{
			return;
		}
		GGPCNLGBNII = true;
		if (type == FMHKEEHPIGC.Mesh)
		{
			MeshFilter component = GetComponent<MeshFilter>();
			if (component != null)
			{
				GFODHDLNLKL = component.sharedMesh;
			}
			if (GFODHDLNLKL != null)
			{
				HPBAPHLCLHM = new Vector3[GFODHDLNLKL.vertices.Length];
				for (int i = 0; i < HPBAPHLCLHM.Length; i++)
				{
					HPBAPHLCLHM[i] = transform.TransformPoint(GFODHDLNLKL.vertices[i]);
				}
				NOELGNFPMHO = GFODHDLNLKL.triangles;
				KHLHPLBANHB = new GBKHGKCNLLH.DDMOFGMNPKJ();
				GBKHGKCNLLH.EDABHKFNKOM eDABHKFNKOM = new GBKHGKCNLLH.EDABHKFNKOM();
				eDABHKFNKOM.NLCEOGLCJCH = JJHIGFGHGMP.Mesh;
				eDABHKFNKOM.LLNFIDOBHCG = Vector3.zero;
				eDABHKFNKOM.OCIPEFDNGOB = GFODHDLNLKL.bounds.size;
				eDABHKFNKOM.IKKDMMPBHEL = HPBAPHLCLHM;
				eDABHKFNKOM.MCBGDPLNCDF = NOELGNFPMHO;
				KHLHPLBANHB.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[1] { eDABHKFNKOM };
				KHLHPLBANHB.BMPKMJAHGJB = GFODHDLNLKL.bounds.center;
				KHLHPLBANHB.MBBACMGANGM = Quaternion.identity;
			}
		}
		else if (shapes != null)
		{
			KHLHPLBANHB = new GBKHGKCNLLH.DDMOFGMNPKJ();
			KHLHPLBANHB.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[shapes.Count];
			for (int j = 0; j < shapes.Count; j++)
			{
				GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = new GBKHGKCNLLH.ICBOBKCDFBF();
				iCBOBKCDFBF.NLCEOGLCJCH = shapes.get_Item(j).Type;
				iCBOBKCDFBF.LLNFIDOBHCG = shapes.get_Item(j).Center;
				iCBOBKCDFBF.OCIPEFDNGOB = shapes.get_Item(j).Size;
				KHLHPLBANHB.HCGOICAFHMJ[j] = iCBOBKCDFBF;
			}
			KHLHPLBANHB.BMPKMJAHGJB = transform.position;
			KHLHPLBANHB.MBBACMGANGM = transform.rotation;
		}
		if (KHLHPLBANHB != null)
		{
			PJJNOGMNMOP.HAPGGBKAPNI(KHLHPLBANHB);
		}
	}
}
