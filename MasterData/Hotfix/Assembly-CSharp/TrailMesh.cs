using System.Collections.Generic;
using UnityEngine;

public class TrailMesh : MonoBehaviour
{
	public float genDistance = 0.3f;

	public float genWidth = 0.15f;

	protected Mesh LNPDDBJNCAF;

	protected Renderer IDLCFGBIHFG;

	private Vector3 JNOHFLGLJCG = Vector3.zero;

	private Vector3 PHKENMAAPMM = Vector3.zero;

	private Vector3 AEMGJEHNOEH = Vector3.zero;

	private bool ALDCFOGJFEH;

	private float MAFDCEJAJJL;

	private List<Vector3> IKBKFDNFDCD = new List<Vector3>();

	private List<Vector2> GABGHHDDKEH = new List<Vector2>();

	private List<int> LLAGNKMCAOP = new List<int>();

	private List<Color> HDCNFOHFMIO = new List<Color>();

	public int PLOJGEPEHHL => IKBKFDNFDCD.Count / 2;

	public void NIJCKENBIHJ()
	{
		JNOHFLGLJCG = Vector3.zero;
		PHKENMAAPMM = Vector3.zero;
		AEMGJEHNOEH = Vector3.zero;
		MAFDCEJAJJL = 0f;
		IKBKFDNFDCD.Clear();
		GABGHHDDKEH.Clear();
		LLAGNKMCAOP.Clear();
		HDCNFOHFMIO.Clear();
		if (LNPDDBJNCAF != null)
		{
			LNPDDBJNCAF.Clear();
		}
		ALDCFOGJFEH = false;
	}

	public void GPAHFGCPCKK(Color OCENJLDGBOM)
	{
		for (int i = 0; i < HDCNFOHFMIO.Count; i++)
		{
			HDCNFOHFMIO.set_Item(i, OCENJLDGBOM);
		}
		ALDCFOGJFEH = true;
	}

	public void GPAHFGCPCKK(int JFDBEBMJNEE, Color OCENJLDGBOM)
	{
		if (HDCNFOHFMIO.Count <= 0 || JFDBEBMJNEE < -1)
		{
			return;
		}
		if (JFDBEBMJNEE == -1)
		{
			HDCNFOHFMIO.set_Item(HDCNFOHFMIO.Count - 1, OCENJLDGBOM);
			HDCNFOHFMIO.set_Item(HDCNFOHFMIO.Count - 2, OCENJLDGBOM);
		}
		else
		{
			JFDBEBMJNEE *= 2;
			if (JFDBEBMJNEE >= HDCNFOHFMIO.Count - 1)
			{
				return;
			}
			HDCNFOHFMIO.set_Item(JFDBEBMJNEE, OCENJLDGBOM);
			HDCNFOHFMIO.set_Item(JFDBEBMJNEE + 1, OCENJLDGBOM);
		}
		ALDCFOGJFEH = true;
	}

	public void LPGHBBNLIFA(Vector3 IKFIGPANENK)
	{
		IDLCFGBIHFG = GetComponent<Renderer>();
		MeshFilter component = transform.GetComponent<MeshFilter>();
		if (component != null)
		{
			LNPDDBJNCAF = new Mesh();
			component.mesh = LNPDDBJNCAF;
		}
		IKBKFDNFDCD.Capacity = 50;
		GABGHHDDKEH.Capacity = 50;
		LLAGNKMCAOP.Capacity = 50;
		HDCNFOHFMIO.Capacity = 50;
		JNOHFLGLJCG = IKFIGPANENK;
		PHKENMAAPMM = JNOHFLGLJCG;
	}

	public bool NFPCBJLKFBL()
	{
		if (IDLCFGBIHFG != null)
		{
			return IDLCFGBIHFG.enabled;
		}
		return false;
	}

	public void NGCHFNCHCDB(Vector3 HPLDOAMNJOF)
	{
		if (Mathf.Abs(HPLDOAMNJOF.y - PHKENMAAPMM.y) > 1f)
		{
			CLHIIDGCGJM(new Vector3(PHKENMAAPMM.x, HPLDOAMNJOF.y, PHKENMAAPMM.z));
		}
		CLHIIDGCGJM(HPLDOAMNJOF);
	}

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		if (IDLCFGBIHFG != null)
		{
			IDLCFGBIHFG.enabled = IDJOLHPECMD;
		}
	}

	public void FPNPPHIPMGF(bool OKNHELJJGAC)
	{
		gameObject.SetActive(OKNHELJJGAC);
	}

	protected void JBJHDNECKOH(int CCFNJIAIHMB = 1)
	{
		int num = CCFNJIAIHMB * 2;
		int num2 = IKBKFDNFDCD.Count - num;
		if (IKBKFDNFDCD.Count <= num2 + 2)
		{
			NIJCKENBIHJ();
		}
		else
		{
			IKBKFDNFDCD.RemoveRange(num2, num);
			GABGHHDDKEH.RemoveRange(num2, num);
			LLAGNKMCAOP.RemoveRange(LLAGNKMCAOP.Count - num * 3, num * 3);
			HDCNFOHFMIO.RemoveRange(num2, num);
		}
		ALDCFOGJFEH = true;
	}

	public void ELBIEBKNEJL()
	{
		if (ALDCFOGJFEH)
		{
			LNPDDBJNCAF.Clear();
			LNPDDBJNCAF.SetVertices(IKBKFDNFDCD);
			LNPDDBJNCAF.SetUVs(0, GABGHHDDKEH);
			LNPDDBJNCAF.SetTriangles(LLAGNKMCAOP, 0);
			LNPDDBJNCAF.SetColors(HDCNFOHFMIO);
			ALDCFOGJFEH = false;
		}
	}

	private void CLHIIDGCGJM(Vector3 HPLDOAMNJOF)
	{
		Vector3 normalized = (HPLDOAMNJOF - PHKENMAAPMM).normalized;
		if (IKBKFDNFDCD.Count == 0 || AEMGJEHNOEH != normalized)
		{
			CLHIIDGCGJM(PHKENMAAPMM, normalized, DPNFINANOOP: false);
		}
		Vector3 vector = HPLDOAMNJOF - PHKENMAAPMM;
		int num = Mathf.Max(Mathf.RoundToInt(vector.magnitude / genDistance), 1);
		Vector3 vector2 = PHKENMAAPMM;
		float num2 = ((num > 0) ? (vector.magnitude / (float)num) : genDistance);
		for (int i = 0; i < num; i++)
		{
			if (i == num - 1)
			{
				vector2 = HPLDOAMNJOF;
			}
			else
			{
				vector2 += normalized * num2;
			}
			MAFDCEJAJJL++;
			CLHIIDGCGJM(vector2, normalized, DPNFINANOOP: true);
		}
		PHKENMAAPMM = vector2;
		AEMGJEHNOEH = normalized;
		ALDCFOGJFEH = true;
	}

	private void CLHIIDGCGJM(Vector3 JMAALCJHEJF, Vector3 ACCPPFCJFKG, bool DPNFINANOOP)
	{
		Vector3 vector = ((Mathf.Abs(Vector3.Dot(ACCPPFCJFKG.normalized, transform.up)) > 0.999f) ? Vector3.Cross(AEMGJEHNOEH, transform.up).normalized : Vector3.Cross(ACCPPFCJFKG.normalized, transform.up).normalized) * genWidth * 0.5f;
		Vector3 item = JMAALCJHEJF - vector;
		item.y = JMAALCJHEJF.y + 0.01f;
		Vector3 item2 = JMAALCJHEJF + vector;
		item2.y = JMAALCJHEJF.y + 0.01f;
		IKBKFDNFDCD.Add(item);
		IKBKFDNFDCD.Add(item2);
		GABGHHDDKEH.Add(new Vector2(MAFDCEJAJJL, 0f));
		GABGHHDDKEH.Add(new Vector2(MAFDCEJAJJL, 1f));
		HDCNFOHFMIO.Add(Color.white);
		HDCNFOHFMIO.Add(Color.white);
		int num = IKBKFDNFDCD.Count - 4;
		if (DPNFINANOOP && num >= 0)
		{
			LLAGNKMCAOP.Add(num);
			LLAGNKMCAOP.Add(num + 1);
			LLAGNKMCAOP.Add(num + 2);
			LLAGNKMCAOP.Add(num + 1);
			LLAGNKMCAOP.Add(num + 3);
			LLAGNKMCAOP.Add(num + 2);
		}
	}

	public void CFDLMAIHGCA()
	{
		for (int i = 1; i < GABGHHDDKEH.Count; i++)
		{
			GABGHHDDKEH.set_Item(i, new Vector2(GABGHHDDKEH.get_Item(i).x, 0f - GABGHHDDKEH.get_Item(i).y));
		}
		ALDCFOGJFEH = true;
	}
}
