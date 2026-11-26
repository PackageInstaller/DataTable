using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Story;

[ExecuteInEditMode]
public class StoryHideItemAreaConfig : MonoBehaviour
{
	public enum EHideAreaType
	{
		Cylinder,
		Sphere
	}

	[Header("区域模式")]
	public EHideAreaType hideAreaType;

	[Header("区域半径")]
	public float radius;

	[Header("区域高度")]
	[Tooltip("仅在圆柱模式下有效,数值小于等于0时意味着无限高")]
	public float height;

	public bool IsInHideArea(Vector3 point)
	{
		float num = Vector3.Distance(point, transform.position);
		float num2 = Vector2.Distance(point.ToVector2XZ(), transform.position.ToVector2XZ());
		float num3 = Mathf.Abs(point.y - transform.position.y);
		switch (hideAreaType)
		{
		case EHideAreaType.Cylinder:
			if (height > 0f)
			{
				if (num2 <= radius)
				{
					return num3 <= height / 2f;
				}
				return false;
			}
			return num2 <= radius;
		case EHideAreaType.Sphere:
			return num <= radius;
		default:
			return num2 <= radius;
		}
	}
}
