using UnityEngine;

namespace MagicLightProbes;

[ExecuteInEditMode]
public class MLPPortal : MonoBehaviour
{
	public float yStep;

	public float zStep;

	public int yCounter;

	public int zCounter;

	public bool calculate;

	private void Update()
	{
		if (calculate)
		{
			calculate = false;
			BFCHODMHPBD(Vector3.zero);
		}
	}

	private void JJPFPJLCHNP(Vector3 ACCPPFCJFKG)
	{
		Vector3 vector = ((!(ACCPPFCJFKG == Vector3.zero)) ? ACCPPFCJFKG : Vector3.forward);
		if (zCounter < (int)(360f / yStep))
		{
			zCounter++;
			Debug.DrawRay(transform.position, vector, Color.blue, 1E+09f);
			JJPFPJLCHNP(Quaternion.AngleAxis(0f - zStep, Vector3.left) * vector);
		}
	}

	private void BFCHODMHPBD(Vector3 ACCPPFCJFKG)
	{
		Vector3 vector = ((!(ACCPPFCJFKG == Vector3.zero)) ? ACCPPFCJFKG : Vector3.forward);
		if (yCounter < (int)(360f / yStep))
		{
			yCounter++;
			Debug.DrawRay(transform.position, vector, Color.blue, 1E+09f);
			BFCHODMHPBD(Quaternion.AngleAxis(0f - yStep, Vector3.up) * vector);
			JJPFPJLCHNP(Vector3.zero);
		}
	}

	private void Start()
	{
	}

	public MLPPortal()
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
