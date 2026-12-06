using Ara;
using UnityEngine;

[RequireComponent(typeof(AraTrail))]
public class BakeTrail : MonoBehaviour
{
	private AraTrail CAMPELKPAMJ;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			JBPDPMGLHEL();
		}
	}

	private void JBPDPMGLHEL()
	{
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		if (meshFilter != null && meshRenderer != null)
		{
			meshFilter.mesh = Object.Instantiate(CAMPELKPAMJ.CEMFPDKCEDH);
			meshRenderer.materials = CAMPELKPAMJ.materials;
			Object.Destroy(this);
			Object.Destroy(CAMPELKPAMJ);
		}
		else
		{
			Debug.LogError("[BakeTrail]: Could not bake the trail because the object already had a MeshRenderer.");
		}
	}

	public BakeTrail()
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

	private void Awake()
	{
		CAMPELKPAMJ = GetComponent<AraTrail>();
	}
}
