using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MCNormalEntityransformAgent : NullableTransformAgent
{
	public override Vector3 position
	{
		get
		{
			if (!(Value != null))
			{
				return entity.unityPosOfData;
			}
			return Value.position;
		}
		set
		{
			entity.UpdatePosToData(value);
			if (!(Value == null))
			{
				Value.position = value;
			}
		}
	}

	public override Vector3 dataPos
	{
		get
		{
			if (!(Value != null))
			{
				return entity.unityPosOfData;
			}
			return Value.position;
		}
	}

	public override void LookAt(Vector3 worldPosition)
	{
		Vector3 vector = worldPosition - position;
		if (!(vector.sqrMagnitude < 1E-06f))
		{
			Quaternion quaternion = Quaternion.LookRotation(vector, Vector3.up);
			((MainCityBaseEntity)entity).dynEntity.ClientSetDir(quaternion.eulerAngles);
			rotation = quaternion;
		}
	}
}
