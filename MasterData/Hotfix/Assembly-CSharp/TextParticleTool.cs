using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
[RequireComponent(typeof(ParticleSystem))]
public class TextParticleTool : MonoBehaviour
{
	private ParticleSystemRenderer EJCHGAFAONM;

	private void Awake()
	{
		EJCHGAFAONM = GetComponent<ParticleSystemRenderer>();
		EJCHGAFAONM.mesh = GetComponent<MeshFilter>().sharedMesh;
		EJCHGAFAONM.material = GetComponent<TextMeshPro>().fontSharedMaterial;
	}

	public TextParticleTool()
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
}
