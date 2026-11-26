using UnityEngine;

namespace Lens.Gameplay.Story;

[CreateAssetMenu(fileName = "FakeLightConfig", menuName = "Story/Fake Light Config", order = 1)]
public class FakeLightConfigAsset : ScriptableObject
{
	[Tooltip("灯光颜色")]
	public Color color = new Color(0f, 0f, 0f, 1f);

	[Tooltip("光照模式")]
	public CharacterFakeLightDir.EFakeLightMode fakeLightMode;

	[Tooltip("灯光旋转")]
	public Vector3 rotation = new Vector3(90f, 0f, 0f);

	public Quaternion GetRotationQuaternion()
	{
		return Quaternion.Euler(rotation);
	}

	public void SetFromQuaternion(Quaternion quat)
	{
		rotation = NormalizeEulerAngles(quat.eulerAngles);
	}

	private Vector3 NormalizeEulerAngles(Vector3 euler)
	{
		return new Vector3(NormalizeAngle(euler.x), NormalizeAngle(euler.y), NormalizeAngle(euler.z));
	}

	private float NormalizeAngle(float angle)
	{
		if (angle > 180f)
		{
			return angle - 360f;
		}
		return angle;
	}
}
