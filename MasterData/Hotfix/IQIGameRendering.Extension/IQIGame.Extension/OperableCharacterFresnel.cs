using UnityEngine;

namespace IQIGame.Extension;

public class OperableCharacterFresnel : OperableData
{
	public float smoothX;

	public float smoothY = 1f;

	public float intensity;

	public Color fresnelColor;

	public bool directional = true;

	public override Operable.OperableDataType TYPE => Operable.OperableDataType.CharacterFresnel;

	public override Vector4 ParamsVector => new Vector4(smoothX, smoothY, intensity, directional ? 1 : 0);

	public override Color ParamsColor => fresnelColor;
}
