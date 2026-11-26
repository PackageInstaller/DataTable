using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudInput : FunctionInput
{
	[Header("云层参数")]
	public CustomLayerCloud_Input customLayerCloud = new CustomLayerCloud_Input();

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		CloudOutput cloudOutput = output as CloudOutput;
		customLayerCloud.Evaluate(cloudOutput.customLayerCloud, animTime);
	}
}
