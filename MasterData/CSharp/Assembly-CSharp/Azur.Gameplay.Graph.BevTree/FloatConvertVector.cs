using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("float转Vector", 0)]
[Description("将float转换成Vector3")]
public class FloatConvertVector : CommonOneBaseAction
{
	[Name("输入X", 0)]
	public BBParameter<float> x;

	[Name("输入Y", 0)]
	public BBParameter<float> y;

	[Name("输入Z", 0)]
	public BBParameter<float> z;

	[Name("返回vector3", 0)]
	public BBParameter<Vector3> result;

	protected override bool OnPlay()
	{
		result.value = new Vector3(x.value, y.value, z.value);
		return true;
	}
}
