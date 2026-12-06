using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.LookAt;

public sealed class CubismLookParameter : MonoBehaviour
{
	[SerializeField]
	public OCFLBEFELKJ Axis;

	[SerializeField]
	public float Factor;

	private void Reset()
	{
		CubismParameter component = GetComponent<CubismParameter>();
		if (!(component == null))
		{
			if (component.name.EndsWith("Y"))
			{
				Axis = OCFLBEFELKJ.Y;
			}
			else if (component.name.EndsWith("Z"))
			{
				Axis = OCFLBEFELKJ.Z;
			}
			else
			{
				Axis = OCFLBEFELKJ.X;
			}
			Factor = component.NNHADHECPMA;
		}
	}

	public CubismLookParameter()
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

	internal float MIDKEMCMNKA(Vector3 PNDIHHGHMII)
	{
		float num = ((Axis == OCFLBEFELKJ.X) ? PNDIHHGHMII.x : PNDIHHGHMII.y);
		if (Axis == OCFLBEFELKJ.Z)
		{
			num = PNDIHHGHMII.z;
		}
		return num * Factor;
	}
}
