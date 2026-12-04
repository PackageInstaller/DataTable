using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
public class CelLight : MonoBehaviour
{
	public enum LightType
	{
		Directional,
		Point
	}

	public LightType type;

	public Gradient color;

	public Color directionalColor = Color.white;

	public float intensity;

	public float range;

	public bool forcelyOpenLight = true;

	public Vector2 smoothRange = new Vector2(0f, 1f);

	private Light UnityLight;

	private void Awake()
	{
		UnityLight = GetComponent<Light>();
	}

	private void OnEnable()
	{
		GameRender.Instance.AddLight(this);
		if (Application.isPlaying && UnityLight != null)
		{
			UnityLight.enabled = forcelyOpenLight && GameRenderLOD.Instance.ShadowType == GameRender.ShadowType.HardShadows;
		}
	}

	private void OnDisable()
	{
		GameRender.Instance.RemoveLight(this);
	}
}
