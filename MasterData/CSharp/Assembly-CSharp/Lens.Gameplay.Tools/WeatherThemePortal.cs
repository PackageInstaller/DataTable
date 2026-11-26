using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class WeatherThemePortal : MonoBehaviour
{
	public int weatherThemeIn;

	public int weatherThemeOut;

	public int debugInt;

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject == EntityManager.ControllingEntity?.entity?.data.transform.gameObject)
		{
			Vector3 lhs = Vector3.Normalize(other.transform.position - transform.position);
			Vector3 forward = transform.forward;
			float num = Vector3.Dot(lhs, forward);
			if (num < 0f)
			{
				RealWeather.SetWeather(weatherThemeIn);
				debugInt = 1;
			}
			else if (num > 0f)
			{
				RealWeather.SetWeather(weatherThemeOut);
				debugInt = 2;
			}
		}
	}

	public void SetCustomTrigger()
	{
		CustomCollider customCollider = gameObject.GetComponent<CustomCollider>();
		if (customCollider == null)
		{
			customCollider = gameObject.AddComponent<CustomCollider>();
		}
		customCollider.isTrigger = true;
		customCollider.ColliderTypeByPlatform = Lens.Gameplay.Managers.WorldScene.EColliderType.Box;
	}
}
