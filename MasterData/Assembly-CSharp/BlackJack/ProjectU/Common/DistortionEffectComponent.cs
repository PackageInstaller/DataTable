using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class DistortionEffectComponent : MonoBehaviour
{
	protected void OnEnable()
	{
		DistortionRender distortionRender = _0024ztb();
		if (distortionRender != null)
		{
			distortionRender.AddDistortionEffect(gameObject);
		}
	}

	protected void OnDisable()
	{
		DistortionRender distortionRender = _0024ztb();
		if (distortionRender != null)
		{
			distortionRender.RemoveDistortionEffect(gameObject);
		}
	}

	private DistortionRender _0024ztb()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("MainCamera");
		if (gameObject != null && gameObject.GetComponent<Camera>() == null)
		{
			gameObject = null;
		}
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetOrAddComponent<DistortionRender>();
	}
}
