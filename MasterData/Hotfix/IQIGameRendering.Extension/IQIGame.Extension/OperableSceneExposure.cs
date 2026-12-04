using IQIGame.Rendering;

namespace IQIGame.Extension;

[IQIGameSign("全局场景曝光", GameRender.PropertyType.None, 2, null)]
public class OperableSceneExposure : OperableData
{
	[IQIGameSign("曝光", GameRender.PropertyType.Float, 2, "_GlobalSceneExposure")]
	public float value;

	public override Operable.OperableDataType TYPE => Operable.OperableDataType.SceneExposure;

	public override float ParamsFloat => value;
}
