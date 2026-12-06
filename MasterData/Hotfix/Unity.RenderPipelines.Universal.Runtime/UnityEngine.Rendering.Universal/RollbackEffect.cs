using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Rollback Effect")]
public class RollbackEffect : VolumeComponent, IPostProcessComponent
{
	public BoolParameter isEnabled = new BoolParameter(value: false);

	public Vector3Parameter intensity = new Vector3Parameter(new Vector3(1f, 1f, 1f));

	public TextureParameter texture = new TextureParameter(null);

	public Vector4Parameter textureTiling = new Vector4Parameter(new Vector4(1f, 1f, 0f, 0f));

	public Vector2Parameter texturePanner = new Vector2Parameter(new Vector4(0f, 0f));

	public bool IsActive()
	{
		if (isEnabled.value)
		{
			return intensity.value.x > 0f;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
