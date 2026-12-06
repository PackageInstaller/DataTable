using LogEngine;
using UnityEngine;

namespace DarkSpace;

public class DzFogWall : MonoBehaviour
{
	public GameObject left;

	public GameObject right;

	public GameObject up;

	public GameObject bottom;

	public GameObject ceil;

	private Material[] CKDPHGHHBOG;

	private Material PJHHCAFEBNB(GameObject PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO != null)
		{
			MeshRenderer componentInChildren = PJIBLJBPEAO.GetComponentInChildren<MeshRenderer>();
			if (componentInChildren != null)
			{
				return componentInChildren.material;
			}
		}
		else
		{
			LoggerHelper.Error("Fog wall has empty gameObject!");
		}
		return null;
	}

	public DzFogWall()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GCOIBHGFMOC()
	{
		Material[] cKDPHGHHBOG = CKDPHGHHBOG;
		if (cKDPHGHHBOG != null && cKDPHGHHBOG.Length != 0)
		{
			Material[] cKDPHGHHBOG2 = CKDPHGHHBOG;
			for (int i = 0; i < cKDPHGHHBOG2.Length; i++)
			{
				Object.Destroy(cKDPHGHHBOG2[i]);
			}
			CKDPHGHHBOG = null;
		}
	}

	public Material[] NIDCEEDEBIH()
	{
		if (CKDPHGHHBOG == null)
		{
			CKDPHGHHBOG = new Material[5];
			CKDPHGHHBOG[0] = PJHHCAFEBNB(left);
			CKDPHGHHBOG[1] = PJHHCAFEBNB(right);
			CKDPHGHHBOG[2] = PJHHCAFEBNB(up);
			CKDPHGHHBOG[3] = PJHHCAFEBNB(bottom);
			CKDPHGHHBOG[4] = PJHHCAFEBNB(ceil);
		}
		return CKDPHGHHBOG;
	}
}
