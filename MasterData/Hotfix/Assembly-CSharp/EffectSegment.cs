using Framework.Helper;
using UnityEngine;

public abstract class EffectSegment : MonoBehaviour
{
	public abstract void Init(CommonEffect effect);

	public abstract void Tick(float deltaTime);

	protected bool IsVisible()
	{
		if (MonoSingleton<GameMain>.Valid())
		{
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			if (mainCamera != null)
			{
				Vector3 vector = mainCamera.WorldToViewportPoint(transform.position);
				if (vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f)
				{
					return vector.y < 1f;
				}
				return false;
			}
		}
		return false;
	}
}
