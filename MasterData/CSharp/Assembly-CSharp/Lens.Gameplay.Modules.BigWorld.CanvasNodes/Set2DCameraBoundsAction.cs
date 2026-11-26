using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Description("设置2.5D相机边界")]
[Name("设置2.5D相机边界", 0)]
public class Set2DCameraBoundsAction : ActionTask
{
	[Name("true添加，false移除", 0)]
	public BBParameter<bool> isAdd;

	[Name("边界", 0)]
	public BBParameter<Vector3> bound;

	protected override void OnExecute()
	{
		base.OnExecute();
		bool value = isAdd.value;
		Vector3 value2 = bound.value;
		if (value)
		{
			Fake2DCameraTacticsManager.AddBoundsPoint(value2);
		}
		else
		{
			Fake2DCameraTacticsManager.RemoveBoundsPoint(value2);
		}
	}
}
