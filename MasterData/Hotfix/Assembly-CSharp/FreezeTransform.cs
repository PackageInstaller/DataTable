using UnityEngine;
using UnityEngine.Animations;

public class FreezeTransform : MonoBehaviour
{
	public Vector3 worldPosition;

	public Axis axis;

	private void OnTransformParentChanged()
	{
		if (axis != Axis.None)
		{
			Vector3 position = transform.position;
			if ((axis & Axis.X) != 0)
			{
				position.x = worldPosition.x;
			}
			if ((axis & Axis.Y) != 0)
			{
				position.y = worldPosition.y;
			}
			if ((axis & Axis.Z) != 0)
			{
				position.z = worldPosition.z;
			}
			transform.position = position;
		}
	}

	public FreezeTransform()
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
