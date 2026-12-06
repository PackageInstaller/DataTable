using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraSpaceConstraints : MonoBehaviour
{
	public List<Vector3> border;

	private Transform EDHPDHPJKCE;

	public double HeightConstraints;

	public bool DebugLog;

	private int LNAJLNFMFLE;

	public void IIJBCACEADA(Transform OFMMBJAKPIN)
	{
		if (LNAJLNFMFLE > 0)
		{
			return;
		}
		if (border != null && border.Count > 2)
		{
			Vector3 position = OFMMBJAKPIN.position;
			float x = position.x;
			float z = position.z;
			_ = DebugLog;
			if (!GLOHNDDICHG.HIOOBCPCLOH(x, z, border))
			{
				_ = DebugLog;
				float num = float.MaxValue;
				Vector2 vector = Vector2.zero;
				for (int i = 0; i < border.Count; i++)
				{
					Vector3 vector2 = border.get_Item((i + 1) % border.Count);
					Vector3 vector3 = border.get_Item(i);
					Vector2 vector4 = GLOHNDDICHG.NLHPNPKBKCC(x, z, vector3.x, vector3.z, vector2.x, vector2.z);
					float num2 = (vector4.x - x) * (vector4.x - x) + (vector4.y - z) * (vector4.y - z);
					if (num2 < num)
					{
						vector = vector4;
						num = num2;
					}
				}
				position.x = vector.x;
				position.z = vector.y;
				OFMMBJAKPIN.position = position;
				_ = DebugLog;
			}
		}
		if ((double)EDHPDHPJKCE.position.y > HeightConstraints)
		{
			Vector3 position2 = OFMMBJAKPIN.position;
			position2.y = (float)HeightConstraints;
			transform.position = position2;
		}
	}

	private void Awake()
	{
		EDHPDHPJKCE = transform;
		HeightConstraints = double.MaxValue;
	}

	public void MHDBAOKJGKF()
	{
		if (LNAJLNFMFLE > 0)
		{
			LNAJLNFMFLE--;
		}
		_ = DebugLog;
	}

	private void OnDrawGizmos()
	{
		for (int i = 0; i < border.Count; i++)
		{
			Debug.DrawLine(border.get_Item(i), border.get_Item((i + 1) % border.Count), Color.red);
		}
	}

	public void NFKDIADNMBF()
	{
		LNAJLNFMFLE++;
		_ = DebugLog;
	}

	private void LateUpdate()
	{
		_ = DebugLog;
		IIJBCACEADA(EDHPDHPJKCE);
	}

	public CameraSpaceConstraints()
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
