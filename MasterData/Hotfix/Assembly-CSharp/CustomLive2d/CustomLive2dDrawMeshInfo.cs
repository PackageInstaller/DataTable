using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dDrawMeshInfo : MonoBehaviour
{
	private CustomLive2dRenderer ECMMFALLJHN;

	private void Update()
	{
		if (ECMMFALLJHN == null)
		{
			ECMMFALLJHN = GetComponent<CustomLive2dRenderer>();
		}
		if (ECMMFALLJHN != null)
		{
			Vector3[] vertices = ECMMFALLJHN.CKLOPAMBPEE.vertices;
			string text = "";
			Vector3[] array = vertices;
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i];
				text += $" {vector.x}  {vector.y} : ";
			}
			Debug.Log(text);
		}
	}

	public CustomLive2dDrawMeshInfo()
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
