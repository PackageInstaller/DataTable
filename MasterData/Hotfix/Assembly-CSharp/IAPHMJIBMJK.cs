using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class IAPHMJIBMJK : IDisposable
{
	public const float FPEHOHFKLAJ = 0.28f;

	private const int FMPJILBPGHL = 4096;

	private static readonly int[] KJHMCHNHHED = new int[36]
	{
		0, 2, 1, 0, 3, 2, 4, 5, 6, 4,
		6, 7, 0, 1, 5, 0, 5, 4, 1, 2,
		6, 1, 6, 5, 2, 3, 7, 2, 7, 6,
		3, 0, 4, 3, 4, 7
	};

	private readonly List<Mesh> PPGOGFKMGNE = new List<Mesh>();

	private readonly List<Vector3> JDEPPHKMMHG = new List<Vector3>(32768);

	private readonly List<Color32> FCCBAOGFLFI = new List<Color32>(32768);

	private readonly List<int> FFGKAHJEJMD = new List<int>(147456);

	private readonly HashSet<int> OFIOMFHMKCO = new HashSet<int>();

	private Material GBHHJDCNCLH;

	private string LLHDGHDKANO = "Ground Audio SBG";

	private float NCAKKBGLALN = 0.28f;

	[CompilerGenerated]
	private int ANJPFAFDHFM__BackingField;

	public int NGGLIFIJAKA
	{
		[CompilerGenerated]
		get
		{
			return ANJPFAFDHFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ANJPFAFDHFM__BackingField = value;
		}
	}

	public int AFOGJMJIIFD => PPGOGFKMGNE.Count;

	public IEnumerable<int> DDMIMMIPPII => OFIOMFHMKCO;

	private void AFLFFKMFHGN(AMCMIILEIBG FMBADHPHFKC)
	{
		if (FMBADHPHFKC.GHAONLKPBGJ > 0)
		{
			if (JDEPPHKMMHG.Count >= 32768)
			{
				LHHABEMBIGL();
			}
			Vector3 vector = FMBADHPHFKC.MICLJJNHJEA * 0.5f;
			Vector3 vector2 = FMBADHPHFKC.OEKBDIEELED - vector;
			Vector3 vector3 = FMBADHPHFKC.OEKBDIEELED + vector;
			int count = JDEPPHKMMHG.Count;
			JDEPPHKMMHG.Add(new Vector3(vector2.x, vector2.y, vector2.z));
			JDEPPHKMMHG.Add(new Vector3(vector3.x, vector2.y, vector2.z));
			JDEPPHKMMHG.Add(new Vector3(vector3.x, vector2.y, vector3.z));
			JDEPPHKMMHG.Add(new Vector3(vector2.x, vector2.y, vector3.z));
			JDEPPHKMMHG.Add(new Vector3(vector2.x, vector3.y, vector2.z));
			JDEPPHKMMHG.Add(new Vector3(vector3.x, vector3.y, vector2.z));
			JDEPPHKMMHG.Add(new Vector3(vector3.x, vector3.y, vector3.z));
			JDEPPHKMMHG.Add(new Vector3(vector2.x, vector3.y, vector3.z));
			Color color = LLHKOOAACDE.JLMICOGNMBA(FMBADHPHFKC.GHAONLKPBGJ);
			color.a = NCAKKBGLALN;
			Color32 item = color;
			for (int i = 0; i < 8; i++)
			{
				FCCBAOGFLFI.Add(item);
			}
			for (int j = 0; j < KJHMCHNHHED.Length; j++)
			{
				FFGKAHJEJMD.Add(count + KJHMCHNHHED[j]);
			}
			OFIOMFHMKCO.Add(FMBADHPHFKC.GHAONLKPBGJ);
			NGGLIFIJAKA++;
		}
	}

	public void NIJCKENBIHJ()
	{
		JLGMKNAPJBH();
		if (GBHHJDCNCLH != null)
		{
			OJAEFCNEGIK(GBHHJDCNCLH);
			GBHHJDCNCLH = null;
		}
	}

	private void JLGMKNAPJBH()
	{
		for (int i = 0; i < PPGOGFKMGNE.Count; i++)
		{
			OJAEFCNEGIK(PPGOGFKMGNE.get_Item(i));
		}
		PPGOGFKMGNE.Clear();
		JDEPPHKMMHG.Clear();
		FCCBAOGFLFI.Clear();
		FFGKAHJEJMD.Clear();
		OFIOMFHMKCO.Clear();
		NGGLIFIJAKA = 0;
	}

	public void LCDPGLOIAGK(IList<AMCMIILEIBG> KGNLDDNOGIA, string GIBBEEIIACE = null, float MHIGDFHOGEA = 0.28f)
	{
		JLGMKNAPJBH();
		if (KGNLDDNOGIA != null && KGNLDDNOGIA.Count != 0)
		{
			AJNNPCEBOHN(GIBBEEIIACE, MHIGDFHOGEA);
			for (int i = 0; i < KGNLDDNOGIA.Count; i++)
			{
				AFLFFKMFHGN(KGNLDDNOGIA.get_Item(i));
			}
			LHHABEMBIGL();
		}
	}

	public void GGNNEMEMGOE()
	{
		if (!(GBHHJDCNCLH == null) && PPGOGFKMGNE.Count != 0 && GBHHJDCNCLH.SetPass(0))
		{
			for (int i = 0; i < PPGOGFKMGNE.Count; i++)
			{
				Graphics.DrawMeshNow(PPGOGFKMGNE.get_Item(i), Matrix4x4.identity);
			}
		}
	}

	private void LHHABEMBIGL()
	{
		if (JDEPPHKMMHG.Count != 0)
		{
			Mesh mesh = new Mesh
			{
				name = LLHDGHDKANO + " " + PPGOGFKMGNE.Count,
				hideFlags = HideFlags.HideAndDontSave,
				indexFormat = IndexFormat.UInt32
			};
			mesh.SetVertices(JDEPPHKMMHG);
			mesh.SetColors(FCCBAOGFLFI);
			mesh.SetIndices(FFGKAHJEJMD, MeshTopology.Triangles, 0);
			PPGOGFKMGNE.Add(mesh);
			JDEPPHKMMHG.Clear();
			FCCBAOGFLFI.Clear();
			FFGKAHJEJMD.Clear();
		}
	}

	private static void OJAEFCNEGIK(UnityEngine.Object IMBDBDFDNLH)
	{
		if (!(IMBDBDFDNLH == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(IMBDBDFDNLH);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(IMBDBDFDNLH);
			}
		}
	}

	public void Dispose()
	{
		NIJCKENBIHJ();
	}

	public void CDGEKNILMGK(DFNLHMLANPI.MDIGICMJLCP JCMPGFFGENB, string GIBBEEIIACE = null, float MHIGDFHOGEA = 0.28f)
	{
		JLGMKNAPJBH();
		if (JCMPGFFGENB != null)
		{
			AJNNPCEBOHN(GIBBEEIIACE, MHIGDFHOGEA);
			JCMPGFFGENB.IGPDKNCEPKI(AFLFFKMFHGN);
			LHHABEMBIGL();
		}
	}

	private void AJNNPCEBOHN(string GIBBEEIIACE, float MHIGDFHOGEA)
	{
		LLHDGHDKANO = (string.IsNullOrEmpty(GIBBEEIIACE) ? "Ground Audio SBG" : GIBBEEIIACE);
		NCAKKBGLALN = Mathf.Clamp01(MHIGDFHOGEA);
		Shader shader = Shader.Find("Hidden/Internal-Colored");
		if (shader == null)
		{
			throw new InvalidOperationException("找不到 SBG 调试显示所需的 Hidden/Internal-Colored Shader。");
		}
		if (GBHHJDCNCLH == null)
		{
			GBHHJDCNCLH = new Material(shader)
			{
				name = "Ground Audio SBG Material",
				hideFlags = HideFlags.HideAndDontSave
			};
			GBHHJDCNCLH.SetInt("_SrcBlend", 5);
			GBHHJDCNCLH.SetInt("_DstBlend", 10);
			GBHHJDCNCLH.SetInt("_Cull", 0);
			GBHHJDCNCLH.SetInt("_ZWrite", 0);
			GBHHJDCNCLH.SetInt("_ZTest", 4);
		}
	}
}
