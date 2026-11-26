using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class RainSetting : FunctionSetting
{
	[Min(0f)]
	[Tooltip("表面从湿润到干燥的时间")]
	public float wetToDryTime;

	[Min(0f)]
	public int particlesCount = 10000;

	public Vector3 spawnRange = new Vector3(30f, 30f, 30f);

	public Vector3 direction = Vector3.down;

	[Range(0f, 1f)]
	public float swing = 0.1f;

	[Range(0f, 1f)]
	public float movement = 0.5f;

	public Vector2 speedRange = new Vector2(20f, 30f);

	public Vector2 particleSize = new Vector2(0.005f, 0.5f);

	public Vector2 particleSizeRange = new Vector2(0.2f, 2f);

	[Min(0f)]
	public float fadeNearDistance = 10f;

	[Min(0f)]
	public float fadeFarDistance = 1000f;

	[Disable]
	public Vector3 topdownCamPos;

	[Disable]
	public float topdownCamSize = 100f;

	[SerializeField]
	[DefaultReference("Assets/Arts/Scene/Common/PWeather/Rain/ast_rainData.asset", typeof(RainData))]
	public RainData rainData;

	public Camera captureCamera;

	public override void Update(GameObject controller, WeatherTimes weatherTimes)
	{
	}
}
