using UnityEngine;

namespace IQIGame.Extension;

public class OperableCharacter : OperableData
{
	public float RadiusGrass = 0.5f;

	public float RadiusAlpha = 4f;

	public Vector3 offset;

	public override Operable.OperableDataType TYPE => Operable.OperableDataType.CharacterRadius;

	public override Vector4 ParamsVector => new Vector4(transform.position.x + offset.x, transform.position.y + offset.y, transform.position.z + offset.z, RadiusGrass);

	public override float ParamsFloat => RadiusAlpha;

	public Vector4 GetParams()
	{
		return ParamsVector;
	}
}
