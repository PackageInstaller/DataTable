using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public sealed class Weather
{
	private class WeatherData
	{
		private Vector3 currentScale;

		private Vector3 offset;

		private float angle;

		private Material curtainMat;

		private MaterialPropertyBlock propertyBlock;

		public WeatherRuntime Data { get; private set; }

		public Matrix4x4[] Matrices { get; private set; }

		public float[] RandomSeed { get; private set; }

		public bool Enabled
		{
			get
			{
				if (Data != null && Data.enabled && Data.WeatherType != GameRender.WeatherType.None)
				{
					return CurtainMaterial != null;
				}
				return false;
			}
		}

		public Material CurtainMaterial
		{
			get
			{
				if (curtainMat == null)
				{
					curtainMat = GameRender.Instance.GetMaterial(GameRender.CurtainInstancingShader);
				}
				curtainMat.enableInstancing = true;
				return curtainMat;
			}
		}

		public MaterialPropertyBlock PropertyBlock
		{
			get
			{
				if (propertyBlock == null)
				{
					propertyBlock = new MaterialPropertyBlock();
				}
				return propertyBlock;
			}
		}

		public WeatherData(WeatherRuntime weather)
		{
			Data = weather;
			currentScale = default;
			offset = default;
			angle = 0f;
			Matrices = new Matrix4x4[TotalBatchCount];
			RandomSeed = new float[TotalBatchCount];
			propertyBlock = new MaterialPropertyBlock();
			curtainMat = GameRender.Instance.GetMaterial(GameRender.CurtainInstancingShader);
		}

		public void TryResetMaterix(float range, bool followCamera)
		{
			if (currentScale == Data.Scale && angle == Data.Angle)
			{
				return;
			}
			currentScale = Data.Scale;
			angle = Data.Angle;
			offset = Data.Offset;
			for (int i = 0; i < TotalBatchCount; i++)
			{
				Vector3 vector = new Vector3(Matrices[i].m03, Matrices[i].m13, Matrices[i].m23);
				if (vector == Vector3.zero)
				{
					RandomSeed[i] = Random.Range(0f, range);
					vector = ((!followCamera) ? new Vector3(Random.Range(0f - range, range), Random.Range(0f - range, range), Random.Range(0f - range, range)) : new Vector3(Random.Range(0f - range, range), range, Random.Range(0f, range)));
				}
				Quaternion q = Quaternion.Euler(0f, 0f, angle * 90f);
				float num = (followCamera ? (Mathf.Abs(vector.z) / Mathf.Max(1f, offset.z * 12f)) : 1f);
				float num2 = Random.Range(0.4f, 1f);
				Vector3 s = currentScale * num * num2;
				Matrix4x4 matrix4x = Matrix4x4.TRS(vector, q, s);
				Matrices[i] = matrix4x;
			}
		}
	}

	private static Weather instance;

	private List<WeatherRuntime> globalWeatherList = new List<WeatherRuntime>();

	private Dictionary<WeatherRuntime, WeatherData> localWeatherMap = new Dictionary<WeatherRuntime, WeatherData>();

	private Mesh weatherMesh;

	private Texture weatherRipple;

	public static readonly int OneceBatchCount = 510;

	public static readonly int TotalBatchCount = 1023;

	private WeatherData gloablWeatherData;

	private ProceduralSkybox proceduralSky;

	public static Weather Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new Weather();
			}
			return instance;
		}
	}

	public Vector3 CameraForward { get; private set; }

	private WeatherData GetGlobalWeather
	{
		get
		{
			if (globalWeatherList == null || globalWeatherList.Count < 1)
			{
				return null;
			}
			if (gloablWeatherData == null || gloablWeatherData.Data == null)
			{
				gloablWeatherData = new WeatherData(globalWeatherList.get_Item(0));
			}
			else if (gloablWeatherData.Data != globalWeatherList.get_Item(0))
			{
				gloablWeatherData = new WeatherData(globalWeatherList.get_Item(0));
			}
			return gloablWeatherData;
		}
	}

	public Vector3 SkyOrigEuler { get; private set; }

	public Quaternion SkyOrigRotation { get; private set; }

	private Weather()
	{
	}

	public void AddLocalWeather(WeatherRuntime weather)
	{
		localWeatherMap.set_Item(weather, new WeatherData(weather));
	}

	public void RemoveLocalWeather(WeatherRuntime weather)
	{
		if (localWeatherMap.ContainsKey(weather))
		{
			localWeatherMap.Remove(weather);
		}
	}

	public void SetGloabalWeather(WeatherRuntime weather)
	{
		if (!globalWeatherList.Contains(weather))
		{
			globalWeatherList.Add(weather);
		}
		globalWeatherList.Sort((WeatherRuntime x, WeatherRuntime y) => -x.priority.CompareTo(y.priority));
	}

	public void RemoveGlobalWeather(WeatherRuntime weather)
	{
		if (globalWeatherList.Contains(weather))
		{
			globalWeatherList.Remove(weather);
		}
		globalWeatherList.Sort((WeatherRuntime x, WeatherRuntime y) => -x.priority.CompareTo(y.priority));
		Shader.SetGlobalVector(GameRender.ShaderKeywords.WeatherParams, Vector4.zero);
		Shader.SetGlobalVector(GameRender.ShaderKeywords.WeatherFeatures, Vector4.zero);
		Shader.SetGlobalTexture(GameRender.ShaderKeywords.WeatherRipple, null);
	}

	public void SetWeather(GameRender.WeatherType type)
	{
		GetGlobalWeather?.Data?.SetWeather(type);
	}

	public void SetWeather(int type)
	{
		GetGlobalWeather?.Data?.SetWeather(type);
	}

	public GameObject GetGlobalWeatherGo()
	{
		return GetGlobalWeather?.Data.gameObject;
	}

	private Matrix4x4 CameraWorldMatrix(Transform camera, float z)
	{
		float num = camera.rotation.eulerAngles.x % 180f / 90f;
		Vector3 pos = camera.position - new Vector3(0f, 0f, z * num);
		Quaternion q = Quaternion.Euler(0f, camera.rotation.eulerAngles.y, 0f);
		Vector3 one = Vector3.one;
		return Matrix4x4.TRS(pos, q, one);
	}

	public void Execute(CommandBuffer cmd, CameraData cameraData, Mesh curtainMesh, Texture ripple)
	{
		weatherMesh = curtainMesh;
		weatherRipple = ripple;
		ExecuteGlobalWeather(cmd, cameraData);
		ExecuteLocalWeather(cmd);
		CameraForward = cameraData.camera.transform.forward;
	}

	private void ExecuteGlobalWeather(CommandBuffer cmd, CameraData cameraData)
	{
		if (GetGlobalWeather == null)
		{
			return;
		}
		GlobalWeather globalWeather = GetGlobalWeather.Data as GlobalWeather;
		if (!(globalWeather == null))
		{
			Vector3 normalized = new Vector3(globalWeather.WindDirectionX, globalWeather.WindDirectionY).normalized;
			float windIntensity = globalWeather.WindIntensity;
			float windLength = globalWeather.WindLength;
			float windSpeed = globalWeather.WindSpeed;
			cmd.SetGlobalVector(GameRender.ShaderKeywords.WindWaveParams, new Vector4(normalized.x, normalized.y, windIntensity, Mathf.Max(windLength, 0f)));
			cmd.SetGlobalFloat(GameRender.ShaderKeywords.WindSpeed, windSpeed);
			Vector3 vector = DrawWeatherCurtain(cmd, GetGlobalWeather, cameraData, Vector3.zero);
			float height = globalWeather.Height;
			float cover = globalWeather.Cover;
			cmd.SetGlobalVector(GameRender.ShaderKeywords.WeatherParams, new Vector4(vector.x, vector.y, 1f - height, globalWeather.Speed));
			cmd.SetGlobalVector(GameRender.ShaderKeywords.WeatherFeatures, new Vector4((float)globalWeather.WeatherType, cover, globalWeather.WindDirectionX, globalWeather.WindDirectionY));
			if (weatherRipple != null)
			{
				cmd.SetGlobalTexture(GameRender.ShaderKeywords.WeatherRipple, weatherRipple);
			}
		}
	}

	private void ExecuteLocalWeather(CommandBuffer cmd)
	{
		if (localWeatherMap == null || localWeatherMap.Count < 1)
		{
			return;
		}
		foreach (KeyValuePair<WeatherRuntime, WeatherData> item in localWeatherMap)
		{
			DrawWeatherCurtain(cmd, item.Value, null, item.Value.Data.transform.position);
		}
	}

	private Vector3 DrawWeatherCurtain(CommandBuffer cmd, WeatherData weather, CameraData? cameraData, Vector3 center)
	{
		if (weather == null || !weather.Enabled || weatherMesh == null)
		{
			return default;
		}
		float angle = weather.Data.Angle;
		float speed = weather.Data.Speed;
		Color color = weather.Data.color;
		Vector3 offset = weather.Data.Offset;
		int count = Mathf.Clamp(weather.Data.Density, 0, TotalBatchCount);
		float range = (cameraData.HasValue ? (cameraData.Value.camera.fieldOfView * 0.5f) : weather.Data.Range);
		weather.TryResetMaterix(range, center == Vector3.zero);
		Vector3 result = Quaternion.AngleAxis(angle * 90f, Vector3.forward) * Vector3.down;
		weather.PropertyBlock.SetVector(GameRender.ShaderKeywords.Params, new Vector4(10f - speed, weather.Data.Length, result.x, result.y));
		weather.PropertyBlock.SetFloatArray(GameRender.ShaderKeywords.RandomSeed, weather.RandomSeed);
		weather.PropertyBlock.SetColor(GameRender.ShaderKeywords.WeatherColor, color);
		weather.PropertyBlock.SetVector(GameRender.ShaderKeywords.Center, center);
		weather.PropertyBlock.SetVector(GameRender.ShaderKeywords.Offset, offset);
		Matrix4x4 value = (cameraData.HasValue ? CameraWorldMatrix(cameraData.Value.camera.transform, weather.Data.Offset.z) : Matrix4x4.identity);
		weather.PropertyBlock.SetMatrix(GameRender.ShaderKeywords.WeatherCameraMatrix, value);
		cmd.DrawMeshInstanced(weatherMesh, 0, weather.CurtainMaterial, 0, weather.Matrices, count, weather.PropertyBlock);
		return result;
	}

	public void SetProceduralSky(ProceduralSkybox skybox)
	{
		if (!skybox.Enabled)
		{
			Debug.LogError("当前天空盒属于不可开启状态，可能是未设置材质球或者未开启天空盒LOD开关");
			return;
		}
		proceduralSky = skybox;
		RenderSettings.skybox = proceduralSky.SkyboxMaterial;
		SkyOrigRotation = ((proceduralSky.mainLight != null) ? proceduralSky.mainLight.rotation : default(Quaternion));
		SkyOrigEuler = ((proceduralSky.mainLight != null) ? proceduralSky.mainLight.eulerAngles : default(Vector3));
	}

	public void ClearProceduralSky(ProceduralSkybox skybox)
	{
		if (proceduralSky == skybox)
		{
			if (proceduralSky.mainLight != null)
			{
				proceduralSky.mainLight.rotation = SkyOrigRotation;
			}
			proceduralSky = null;
		}
	}
}
