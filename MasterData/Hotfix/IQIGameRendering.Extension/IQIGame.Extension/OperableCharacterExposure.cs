using IQIGame.Rendering;

namespace IQIGame.Extension;

[IQIGameSign("全局角色曝光", GameRender.PropertyType.None, 2, null)]
public class OperableCharacterExposure : OperableData
{
	[IQIGameSign("曝光", GameRender.PropertyType.Float, 2, "_GlobalCharacterExposure")]
	public float value;

	public override Operable.OperableDataType TYPE => Operable.OperableDataType.CharacterExposure;

	public override float ParamsFloat => value;
}
