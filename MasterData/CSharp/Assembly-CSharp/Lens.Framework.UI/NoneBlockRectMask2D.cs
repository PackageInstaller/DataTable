using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class NoneBlockRectMask2D : RectMask2D
{
	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		return true;
	}
}
