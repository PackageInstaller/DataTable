using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class LineMeshImage : Image
{
	protected readonly Vector2[] COBPEPLOCMB = new Vector2[4]
	{
		new Vector2(0f, 1f),
		new Vector2(0f, 0f),
		new Vector2(1f, 0f),
		new Vector2(1f, 1f)
	};

	public int lineWidth = 4;

	public int lineInterval = 2000;

	public Vector2 offset = Vector2.zero;

	public int circularFineness = 90;

	public Color lockColor = Color.gray;

	public Color unlockColor = Color.white;

	public Color activeColor = Color.yellow;

	protected Dictionary<uint, int[]> CODHNAKNLPJ = new Dictionary<uint, int[]>();

	protected int[] BLFBFDAOION;

	protected Mesh GFODHDLNLKL;

	protected Vector2 NNPJDFNAOIN;

	protected Vector2 DHNKFEFOKPG;

	private Vector3[] HMHFFMODGHC;

	public virtual void GCOIBHGFMOC()
	{
		if (GFODHDLNLKL != null)
		{
			UnityEngine.Object.Destroy(GFODHDLNLKL);
			GFODHDLNLKL = null;
		}
	}

	protected void IHAFKJNCJBN(Vector2 CONEILLICCH, Vector2 JCECOLIPJCB, int APAHEBLHJCE, ref List<Vector3> JDEPPHKMMHG, ref List<int> IGAIOFCCAMM, ref List<Vector2> GOKNMDIDKNB, ref List<int> CONNKNNDLDE)
	{
	}

	private void GHJIPGMJLMI(Vector2[] MGGAMAAKFEI, ref int JFDBEBMJNEE, ref List<Vector3> JDEPPHKMMHG, ref List<int> IGAIOFCCAMM, ref List<Vector2> GOKNMDIDKNB, ref List<int> CONNKNNDLDE)
	{
		JDEPPHKMMHG.Add(MGGAMAAKFEI[0]);
		JDEPPHKMMHG.Add(MGGAMAAKFEI[1]);
		JDEPPHKMMHG.Add(MGGAMAAKFEI[2]);
		JDEPPHKMMHG.Add(MGGAMAAKFEI[3]);
		CONNKNNDLDE.Add(JFDBEBMJNEE);
		CONNKNNDLDE.Add(JFDBEBMJNEE + 1);
		CONNKNNDLDE.Add(JFDBEBMJNEE + 2);
		CONNKNNDLDE.Add(JFDBEBMJNEE + 3);
		IGAIOFCCAMM.Add(JFDBEBMJNEE);
		IGAIOFCCAMM.Add(JFDBEBMJNEE + 1);
		IGAIOFCCAMM.Add(JFDBEBMJNEE + 2);
		IGAIOFCCAMM.Add(JFDBEBMJNEE);
		IGAIOFCCAMM.Add(JFDBEBMJNEE + 2);
		IGAIOFCCAMM.Add(JFDBEBMJNEE + 3);
		GOKNMDIDKNB.Add(COBPEPLOCMB[0]);
		GOKNMDIDKNB.Add(COBPEPLOCMB[1]);
		GOKNMDIDKNB.Add(COBPEPLOCMB[2]);
		GOKNMDIDKNB.Add(COBPEPLOCMB[3]);
		JFDBEBMJNEE += 4;
	}

	public void NJOOMHGLGBB(Dictionary<uint, LBLPOMDEOLH> ONLDONDECLP, Vector2 MAFGBGEHLBJ)
	{
		NNPJDFNAOIN = MAFGBGEHLBJ;
		DHNKFEFOKPG = MAFGBGEHLBJ.JGKGLCOAAKH();
		CODHNAKNLPJ.Clear();
		List<Vector3> JDEPPHKMMHG = new List<Vector3>();
		List<int> IGAIOFCCAMM = new List<int>();
		List<Vector2> GOKNMDIDKNB = new List<Vector2>();
		foreach (KeyValuePair<uint, LBLPOMDEOLH> item in ONLDONDECLP)
		{
			DKONLPHNGEO(item.Key, item.Value.GKAJGGPDEPI, item.Value.CIHOBLAFLGL, item.Value.BFPDEPBEOAK, item.Value.LIDDOLDHPIM, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB);
		}
		BLFBFDAOION = new int[JDEPPHKMMHG.Count];
		foreach (uint key in ONLDONDECLP.Keys)
		{
			OKMOELLOJLH(key, ONLDONDECLP.get_Item(key).BFNMHCFDELN);
		}
		ELBIEBKNEJL(JDEPPHKMMHG.ToArray(), IGAIOFCCAMM.ToArray(), GOKNMDIDKNB.ToArray());
	}

	protected void DKONLPHNGEO(uint IHCHOJFOAAJ, Vector2Int CONEILLICCH, Vector2Int JCECOLIPJCB, int GDOKHMHOCKH, int APAHEBLHJCE, ref List<Vector3> JDEPPHKMMHG, ref List<int> IGAIOFCCAMM, ref List<Vector2> GOKNMDIDKNB)
	{
		if (JDEPPHKMMHG == null)
		{
			JDEPPHKMMHG = new List<Vector3>();
		}
		if (IGAIOFCCAMM == null)
		{
			IGAIOFCCAMM = new List<int>();
		}
		if (GOKNMDIDKNB == null)
		{
			GOKNMDIDKNB = new List<Vector2>();
		}
		List<int> CONNKNNDLDE = new List<int>();
		switch ((NodeTree.KPEDMFNMDCN)GDOKHMHOCKH)
		{
		case NodeTree.KPEDMFNMDCN.StraightLine:
			EGJFJFLCCEN(CONEILLICCH, JCECOLIPJCB, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB, ref CONNKNNDLDE);
			break;
		case NodeTree.KPEDMFNMDCN.Polyline:
			ILLALOEAKFJ(CONEILLICCH, JCECOLIPJCB, APAHEBLHJCE, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB, ref CONNKNNDLDE);
			break;
		case NodeTree.KPEDMFNMDCN.BezierCurve:
			IHAFKJNCJBN(CONEILLICCH, JCECOLIPJCB, APAHEBLHJCE, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB, ref CONNKNNDLDE);
			break;
		case NodeTree.KPEDMFNMDCN.QuarterCircle:
			GHHOGDDOMBB(CONEILLICCH, JCECOLIPJCB, APAHEBLHJCE, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB, ref CONNKNNDLDE);
			break;
		}
		CODHNAKNLPJ.Add(IHCHOJFOAAJ, CONNKNNDLDE.ToArray());
	}

	protected void EGJFJFLCCEN(Vector2 CONEILLICCH, Vector2 JCECOLIPJCB, ref List<Vector3> JDEPPHKMMHG, ref List<int> IGAIOFCCAMM, ref List<Vector2> GOKNMDIDKNB, ref List<int> CONNKNNDLDE)
	{
		int JFDBEBMJNEE = JDEPPHKMMHG.Count;
		Vector2 vector = JCECOLIPJCB - CONEILLICCH;
		Vector2 normalized = vector.normalized;
		int num = 1;
		if (vector.sqrMagnitude > (float)(lineInterval * lineInterval))
		{
			vector.BDOIKGFFFLP(lineInterval);
			num = (int)((float)lineInterval / vector.magnitude) + 1;
		}
		Vector2 vector2 = normalized.JGKGLCOAAKH() * lineWidth / 2f;
		while (num > 0)
		{
			num--;
			Vector2 vector3 = ((num != 0) ? (CONEILLICCH + vector) : JCECOLIPJCB);
			GHJIPGMJLMI(new Vector2[4]
			{
				CONEILLICCH + vector2,
				CONEILLICCH - vector2,
				vector3 - vector2,
				vector3 + vector2
			}, ref JFDBEBMJNEE, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB, ref CONNKNNDLDE);
		}
	}

	protected void ELBIEBKNEJL(Vector3[] JDEPPHKMMHG, int[] IGAIOFCCAMM, Vector2[] GOKNMDIDKNB)
	{
		if (GFODHDLNLKL != null)
		{
			UnityEngine.Object.Destroy(GFODHDLNLKL);
		}
		GFODHDLNLKL = new Mesh();
		HMHFFMODGHC = new Vector3[JDEPPHKMMHG.Length];
		if (offset != Vector2.zero)
		{
			for (int i = 0; i < JDEPPHKMMHG.Length; i++)
			{
				HMHFFMODGHC[i] = JDEPPHKMMHG[i];
				JDEPPHKMMHG[i] += (Vector3)offset;
			}
		}
		GFODHDLNLKL.vertices = JDEPPHKMMHG;
		GFODHDLNLKL.triangles = IGAIOFCCAMM;
		GFODHDLNLKL.normals = new Vector3[JDEPPHKMMHG.Length];
		for (int j = 0; j < GFODHDLNLKL.normals.Length; j++)
		{
			GFODHDLNLKL.normals[j] = Vector3.back;
		}
		GFODHDLNLKL.uv = GOKNMDIDKNB;
		GFODHDLNLKL.RecalculateNormals();
		UpdateGeometry();
	}

	public void DOJDDKKIOHO(uint AGCAAHLEGIB, int DCNCKLOKFJM)
	{
		OKMOELLOJLH(AGCAAHLEGIB, DCNCKLOKFJM);
		UpdateGeometry();
	}

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		if (GFODHDLNLKL != null)
		{
			IMKMEEMFBJP.Clear();
			int[] triangles = GFODHDLNLKL.triangles;
			Vector3[] vertices = GFODHDLNLKL.vertices;
			Vector3[] normals = GFODHDLNLKL.normals;
			Vector2[] uv = GFODHDLNLKL.uv;
			for (int i = 0; i < vertices.Length; i++)
			{
				IMKMEEMFBJP.AddVert(new UIVertex
				{
					position = vertices[i],
					uv0 = uv[i],
					normal = normals[i],
					color = BLFBFDAOION[i] switch
					{
						0 => unlockColor, 
						1 => activeColor, 
						_ => lockColor, 
					}
				});
			}
			for (int j = 0; j < triangles.Length; j += 3)
			{
				IMKMEEMFBJP.AddTriangle(triangles[j], triangles[j + 1], triangles[j + 2]);
			}
		}
	}

	protected void GHHOGDDOMBB(Vector2 CONEILLICCH, Vector2 JCECOLIPJCB, int APAHEBLHJCE, ref List<Vector3> JDEPPHKMMHG, ref List<int> IGAIOFCCAMM, ref List<Vector2> GOKNMDIDKNB, ref List<int> CONNKNNDLDE)
	{
		int JFDBEBMJNEE = JDEPPHKMMHG.Count;
		Vector2 vector = JCECOLIPJCB - CONEILLICCH;
		if (!(Mathf.Abs(Mathf.Abs(vector.x) - Mathf.Abs(vector.y)) > 0.01f))
		{
			float num = Mathf.Abs(vector.x);
			Vector2 vector2;
			int num2;
			if (APAHEBLHJCE < 50)
			{
				vector2 = NNPJDFNAOIN * CONEILLICCH + DHNKFEFOKPG * JCECOLIPJCB;
				num2 = (int)Mathf.Sign((CONEILLICCH - vector2).y);
			}
			else
			{
				vector2 = NNPJDFNAOIN * JCECOLIPJCB + DHNKFEFOKPG * CONEILLICCH;
				num2 = (int)Mathf.Sign((JCECOLIPJCB - vector2).y);
			}
			float num3 = (CONEILLICCH - vector2).NLLPELMBOHJ();
			int num4 = circularFineness;
			float num5 = 90f / (float)num4;
			Vector2 vector3 = CONEILLICCH;
			Vector2 iMBDBDFDNLH = new Vector2(Mathf.Cos((num3 - 90f) * ((float)Math.PI / 180f)), Mathf.Sin((num3 - 90f) * ((float)Math.PI / 180f)));
			while (num4 > 0)
			{
				num4--;
				float num6 = num3 - (float)(circularFineness - num4) * num5 * (float)num2;
				Vector2 vector4 = ((num4 != 0) ? (vector2 + new Vector2(Mathf.Cos(num6 * ((float)Math.PI / 180f)), Mathf.Sin(num6 * ((float)Math.PI / 180f))) * num) : JCECOLIPJCB);
				Vector2 vector5 = new Vector2(Mathf.Cos((num6 - 90f) * ((float)Math.PI / 180f)), Mathf.Sin((num6 - 90f) * ((float)Math.PI / 180f)));
				GHJIPGMJLMI(new Vector2[4]
				{
					vector3 + iMBDBDFDNLH.JGKGLCOAAKH() * lineWidth / 2f,
					vector3 - iMBDBDFDNLH.JGKGLCOAAKH() * lineWidth / 2f,
					vector4 - vector5.JGKGLCOAAKH() * lineWidth / 2f,
					vector4 + vector5.JGKGLCOAAKH() * lineWidth / 2f
				}, ref JFDBEBMJNEE, ref JDEPPHKMMHG, ref IGAIOFCCAMM, ref GOKNMDIDKNB, ref CONNKNNDLDE);
				vector3 = vector4;
				iMBDBDFDNLH = vector5;
			}
		}
	}

	public void JMEKAKGMLLA(Dictionary<uint, int> CMEGDKFJNDL)
	{
		foreach (KeyValuePair<uint, int> item in CMEGDKFJNDL)
		{
			OKMOELLOJLH(item.Key, item.Value);
		}
		UpdateGeometry();
	}

	protected void OKMOELLOJLH(uint AGCAAHLEGIB, int DCNCKLOKFJM)
	{
		if (CODHNAKNLPJ.TryGetValue(AGCAAHLEGIB, out var value))
		{
			int[] array = value;
			foreach (int num in array)
			{
				BLFBFDAOION[num] = DCNCKLOKFJM;
			}
		}
	}

	public void MLDNPDDHNDA()
	{
		if (HMHFFMODGHC == null)
		{
			return;
		}
		Vector3[] array = new Vector3[HMHFFMODGHC.Length];
		if (offset != Vector2.zero)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = HMHFFMODGHC[i] + (Vector3)offset;
			}
		}
		GFODHDLNLKL.vertices = array;
		GFODHDLNLKL.RecalculateNormals();
		UpdateGeometry();
	}

	protected void ILLALOEAKFJ(Vector2 CONEILLICCH, Vector2 JCECOLIPJCB, int APAHEBLHJCE, ref List<Vector3> JDEPPHKMMHG, ref List<int> IGAIOFCCAMM, ref List<Vector2> GOKNMDIDKNB, ref List<int> CONNKNNDLDE)
	{
	}

	public virtual void LPGHBBNLIFA()
	{
	}
}
