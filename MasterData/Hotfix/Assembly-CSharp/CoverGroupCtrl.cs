using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CoverGroupCtrl : MonoBehaviour
{
	public int groupID = 1;

	private static int ABHBBNLFACB = Shader.PropertyToID("_InnerlineParam");

	private List<Material> AIKMBAEMMBH;

	private int MOIBLBIPOAH;

	private void HLCHDPBPGKL()
	{
		if (MOIBLBIPOAH == groupID)
		{
			return;
		}
		if (AIKMBAEMMBH == null)
		{
			AIKMBAEMMBH = new List<Material>();
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			if (componentsInChildren != null)
			{
				foreach (MeshRenderer meshRenderer in componentsInChildren)
				{
					if (meshRenderer.materials != null)
					{
						for (int j = 0; j < meshRenderer.materials.Length; j++)
						{
							if (!AIKMBAEMMBH.Contains(meshRenderer.materials[j]))
							{
								AIKMBAEMMBH.Add(meshRenderer.materials[j]);
							}
						}
					}
					if (meshRenderer.material != null && !AIKMBAEMMBH.Contains(meshRenderer.material))
					{
						AIKMBAEMMBH.Add(meshRenderer.material);
					}
				}
			}
		}
		MOIBLBIPOAH = groupID;
		Vector4 value = new Vector4(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z, groupID);
		for (int k = 0; k < AIKMBAEMMBH.Count; k++)
		{
			AIKMBAEMMBH.get_Item(k).SetVector(ABHBBNLFACB, value);
		}
	}

	public void Update()
	{
		if (Application.isPlaying)
		{
			HLCHDPBPGKL();
		}
	}

	private void OnDestroy()
	{
		if (AIKMBAEMMBH != null)
		{
			AIKMBAEMMBH.Clear();
			AIKMBAEMMBH = null;
		}
	}
}
