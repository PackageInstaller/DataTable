using System.IO;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class TerrainStreaming
{
	private WrapData<ScriptableObject> renderingAsset;

	private WrapData<ScriptableObject> streamData;

	private TerrainRenderer renderer;

	private TerrainStream stream;

	private Light mainLight;

	public bool Active
	{
		get
		{
			if (renderer != null)
			{
				return stream != null;
			}
			return false;
		}
	}

	public void Initialize(string sceneName, Camera camera)
	{
		string path = Path.Combine("Scene", sceneName, "Terrain");
		string filePath = Path.Combine(path, "ast_terrain_rendering.asset");
		string filePath2 = Path.Combine(path, "ast_terrain_streaming.asset");
		renderingAsset = WorldSource.GetScriptObject(filePath);
		streamData = WorldSource.GetScriptObject(filePath2);
		renderingAsset.AddRef();
		streamData.AddRef();
		InitLight();
		WaitInit(sceneName, camera).Forget();
	}

	public void Clear()
	{
		renderer?.Dispose();
		stream?.Dispose();
		renderer = null;
		stream = null;
		renderingAsset?.RemoveRef();
		streamData?.RemoveRef();
	}

	public void SetDirty()
	{
		InitLight();
	}

	public void LateUpdate(Camera camera)
	{
		if (Active)
		{
			Quaternion lightRotaion = (mainLight ? mainLight.transform.rotation : Quaternion.identity);
			stream.Camera = camera;
			if (stream.Update())
			{
				FlushMaterial();
			}
			renderer.Draw(camera, lightRotaion);
		}
	}

	public void Update(Camera camera)
	{
	}

	private async UniTaskVoid WaitInit(string sceneName, Camera camera)
	{
		while (renderingAsset.IsNull() || streamData.IsNull())
		{
			await Task.Yield();
		}
		TerrainAsset asset = renderingAsset.GetValue() as TerrainAsset;
		renderer = new TerrainRenderer(asset);
		renderer.isFrustumCullEnabled = true;
		renderer.isShadowCasterInvertCullEnabled = true;
		renderer.isBackFaceCullEnabled = false;
		renderer.UpdateTerrainMaterialProeprties();
		TerrainStreamData data = streamData.GetValue() as TerrainStreamData;
		stream = new TerrainStream(data, sceneName, camera);
		stream.Init();
	}

	private void InitLight()
	{
		Light[] lights = Light.GetLights(LightType.Directional, 0);
		mainLight = ((lights.Length != 0) ? lights[0] : null);
	}

	private void FlushMaterial()
	{
		if (renderer != null && stream != null && (bool)renderer.Material)
		{
			Vector3 cameraOriginPosition = stream.CameraOriginPosition;
			Vector3 fixedableSize = stream.FixedableSize;
			RenderTexture packTexture = stream.GetPackTexture(TerrainStream.TextureType.SplatWeight);
			RenderTexture packTexture2 = stream.GetPackTexture(TerrainStream.TextureType.SplatID);
			RenderTexture packTexture3 = stream.GetPackTexture(TerrainStream.TextureType.IDEdge);
			RenderTexture packTexture4 = stream.GetPackTexture(TerrainStream.TextureType.Normal);
			RenderTexture packTexture5 = stream.GetPackTexture(TerrainStream.TextureType.Height);
			renderer.Material.SetVector("_Terrain_Origin", cameraOriginPosition);
			renderer.Material.SetVector("_Terrain_Size", fixedableSize);
			renderer.Material.SetTexture("_SplatWeightMap", packTexture);
			renderer.Material.SetTexture("_SplatIDMap", packTexture2);
			renderer.Material.SetTexture("_SplatIDEdgeMap", packTexture3);
			renderer.Material.SetTexture("_HeightMap", packTexture5);
			renderer.Material.SetTexture("_NormalMap", packTexture4);
		}
	}
}
