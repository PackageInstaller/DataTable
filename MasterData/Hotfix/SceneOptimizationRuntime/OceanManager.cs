using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OceanManager : MonoBehaviour
{
	private class RegionTileData
	{
		public Vector2Int[] tilePositionsXZ;

		public int tileSize;

		public float waterHeight;

		public Vector2[] fillPlanePositionsXZ;

		public Vector2[] fillPlaneScalesXZ;
	}

	public int m_LODCount = 4;

	public Material m_OceanMaterial;

	public Material m_SpectrumUpdateMaterial;

	public Mesh m_InstanceMesh;

	[SerializeField]
	private GerstnerWaveDataAsset m_WaveData;

	[SerializeField]
	private List<OceanRegion> m_WaterRegions = new List<OceanRegion>();

	private Vector2 m_TileSize = new Vector2(1f, 1f);

	private EX_SpectrumUpdatePass m_SpectrumUpdatePass;

	private EX_OceanInstancedRenderPass m_DrawOceanInstancePass;

	private bool m_Inited;

	private Matrix4x4[] m_MatrixArray;

	private int m_InstanceCount;

	private List<RegionTileData> m_RegionTileDataList;

	private void Start()
	{
		Init();
	}

	private bool Init()
	{
		m_SpectrumUpdatePass = new EX_SpectrumUpdatePass(m_SpectrumUpdateMaterial, m_OceanMaterial);
		m_DrawOceanInstancePass = new EX_OceanInstancedRenderPass(RenderPassEvent.AfterRenderingTransparents, m_InstanceMesh, m_OceanMaterial);
		PrecomputeTilePositions();
		SetupGerstnerWaveParameters();
		m_Inited = true;
		return true;
	}

	private void PackWaveParameters(GerstnerWaveDataAsset.WaveComponent[] waves, int startIndex, out Vector4 k, out Vector4 amplitude, out Vector4 dirX, out Vector4 dirZ, out Vector4 omega, out Vector4 phase, out Vector4 chopAmplitude, out Vector4 amplitude2, out Vector4 chopAmplitude2, out Vector4 phase2)
	{
		k = new Vector4((waves.Length > startIndex) ? waves[startIndex].twoPiOverWavelength : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].twoPiOverWavelength : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].twoPiOverWavelength : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].twoPiOverWavelength : 0f);
		amplitude = new Vector4((waves.Length > startIndex) ? waves[startIndex].amplitude : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].amplitude : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].amplitude : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].amplitude : 0f);
		dirX = new Vector4((waves.Length > startIndex) ? waves[startIndex].waveDirectionX : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].waveDirectionX : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].waveDirectionX : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].waveDirectionX : 0f);
		dirZ = new Vector4((waves.Length > startIndex) ? waves[startIndex].waveDirectionZ : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].waveDirectionZ : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].waveDirectionZ : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].waveDirectionZ : 0f);
		omega = new Vector4((waves.Length > startIndex) ? waves[startIndex].omega : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].omega : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].omega : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].omega : 0f);
		phase = new Vector4((waves.Length > startIndex) ? waves[startIndex].phase : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].phase : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].phase : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].phase : 0f);
		chopAmplitude = new Vector4((waves.Length > startIndex) ? waves[startIndex].chopAmplitude : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].chopAmplitude : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].chopAmplitude : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].chopAmplitude : 0f);
		amplitude2 = new Vector4((waves.Length > startIndex) ? waves[startIndex].amplitude2 : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].amplitude2 : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].amplitude2 : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].amplitude2 : 0f);
		chopAmplitude2 = new Vector4((waves.Length > startIndex) ? waves[startIndex].chopAmplitude2 : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].chopAmplitude2 : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].chopAmplitude2 : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].chopAmplitude2 : 0f);
		phase2 = new Vector4((waves.Length > startIndex) ? waves[startIndex].phase2 : 0f, (waves.Length > startIndex + 1) ? waves[startIndex + 1].phase2 : 0f, (waves.Length > startIndex + 2) ? waves[startIndex + 2].phase2 : 0f, (waves.Length > startIndex + 3) ? waves[startIndex + 3].phase2 : 0f);
	}

	private void SetWaveGroupToShader(int groupIndex, Vector4 k, Vector4 amplitude, Vector4 dirX, Vector4 dirZ, Vector4 omega, Vector4 phase, Vector4 chopAmplitude, Vector4 amplitude2, Vector4 chopAmplitude2, Vector4 phase2)
	{
		Shader.SetGlobalVector($"_GerstnerK{groupIndex}", k);
		Shader.SetGlobalVector($"_GerstnerAmplitude{groupIndex}", amplitude);
		Shader.SetGlobalVector($"_GerstnerDirX{groupIndex}", dirX);
		Shader.SetGlobalVector($"_GerstnerDirZ{groupIndex}", dirZ);
		Shader.SetGlobalVector($"_GerstnerOmega{groupIndex}", omega);
		Shader.SetGlobalVector($"_GerstnerPhase{groupIndex}", phase);
		Shader.SetGlobalVector($"_GerstnerChopAmplitude{groupIndex}", chopAmplitude);
		Shader.SetGlobalVector($"_GerstnerAmplitude2_{groupIndex}", amplitude2);
		Shader.SetGlobalVector($"_GerstnerChopAmplitude2_{groupIndex}", chopAmplitude2);
		Shader.SetGlobalVector($"_GerstnerPhase2_{groupIndex}", phase2);
	}

	private void SetupGerstnerWaveParameters()
	{
		if (m_WaveData == null || m_OceanMaterial == null)
		{
			return;
		}
		try
		{
			if (m_WaveData.cascades == null || m_WaveData.cascades.Length < 2)
			{
				return;
			}
			GerstnerWaveDataAsset.WaveComponent[] cascadeWaves = m_WaveData.GetCascadeWaves(0);
			int num = 0;
			if (cascadeWaves != null)
			{
				num = Mathf.Min(8, cascadeWaves.Length);
			}
			GerstnerWaveDataAsset.WaveComponent[] cascadeWaves2 = m_WaveData.GetCascadeWaves(1);
			int num2 = 0;
			if (cascadeWaves2 != null)
			{
				num2 = Mathf.Min(8, cascadeWaves2.Length);
			}
			if (num != 0 || num2 != 0)
			{
				if (num > 0)
				{
					PackWaveParameters(cascadeWaves, 0, out var k, out var amplitude, out var dirX, out var dirZ, out var omega, out var phase, out var chopAmplitude, out var amplitude2, out var chopAmplitude2, out var phase2);
					SetWaveGroupToShader(0, k, amplitude, dirX, dirZ, omega, phase, chopAmplitude, amplitude2, chopAmplitude2, phase2);
					PackWaveParameters(cascadeWaves, 4, out var k2, out var amplitude3, out var dirX2, out var dirZ2, out var omega2, out var phase3, out var chopAmplitude3, out var amplitude4, out var chopAmplitude4, out var phase4);
					SetWaveGroupToShader(1, k2, amplitude3, dirX2, dirZ2, omega2, phase3, chopAmplitude3, amplitude4, chopAmplitude4, phase4);
				}
				if (num2 > 0)
				{
					PackWaveParameters(cascadeWaves2, 0, out var k3, out var amplitude5, out var dirX3, out var dirZ3, out var omega3, out var phase5, out var chopAmplitude5, out var amplitude6, out var chopAmplitude6, out var phase6);
					SetWaveGroupToShader(2, k3, amplitude5, dirX3, dirZ3, omega3, phase5, chopAmplitude5, amplitude6, chopAmplitude6, phase6);
					PackWaveParameters(cascadeWaves2, 4, out var k4, out var amplitude7, out var dirX4, out var dirZ4, out var omega4, out var phase7, out var chopAmplitude7, out var amplitude8, out var chopAmplitude8, out var phase8);
					SetWaveGroupToShader(3, k4, amplitude7, dirX4, dirZ4, omega4, phase7, chopAmplitude7, amplitude8, chopAmplitude8, phase8);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void PrecomputeTilePositions()
	{
		if (m_WaterRegions == null || m_WaterRegions.Count == 0)
		{
			m_RegionTileDataList = new List<RegionTileData>();
			return;
		}
		int num = m_LODCount - 1;
		float f = m_TileSize.x * Mathf.Pow(2f, num);
		m_RegionTileDataList = new List<RegionTileData>();
		foreach (OceanRegion waterRegion in m_WaterRegions)
		{
			Bounds mainBounds = waterRegion.mainBounds;
			int num2 = Mathf.FloorToInt(mainBounds.min.x);
			int num3 = Mathf.FloorToInt(mainBounds.min.z);
			int num4 = Mathf.CeilToInt(mainBounds.max.x);
			int num5 = Mathf.CeilToInt(mainBounds.max.z);
			int num6 = Mathf.RoundToInt(f);
			List<Vector2Int> list = new List<Vector2Int>();
			int num7 = int.MaxValue;
			int num8 = int.MaxValue;
			int num9 = int.MinValue;
			int num10 = int.MinValue;
			for (int i = num2; i < num4; i += num6)
			{
				for (int j = num3; j < num5; j += num6)
				{
					int num11 = i + num6 / 2;
					int num12 = j + num6 / 2;
					Vector3 point = new Vector3(num11, mainBounds.center.y, num12);
					if (mainBounds.Contains(point))
					{
						list.Add(new Vector2Int(num11, num12));
						int num13 = num6 / 2;
						num7 = Mathf.Min(num7, num11 - num13);
						num8 = Mathf.Min(num8, num12 - num13);
						num9 = Mathf.Max(num9, num11 + num13);
						num10 = Mathf.Max(num10, num12 + num13);
					}
				}
			}
			RegionTileData regionTileData = new RegionTileData
			{
				tilePositionsXZ = list.ToArray(),
				tileSize = num6,
				waterHeight = mainBounds.center.y
			};
			if (list.Count > 0)
			{
				Bounds mainBounds2 = new Bounds(new Vector3((float)(num7 + num9) * 0.5f, mainBounds.center.y, (float)(num8 + num10) * 0.5f), new Vector3(num9 - num7, mainBounds.size.y, num10 - num8));
				CalculateFillPlanes(regionTileData, mainBounds2, waterRegion.extendedBounds);
			}
			else
			{
				regionTileData.fillPlanePositionsXZ = new Vector2[0];
				regionTileData.fillPlaneScalesXZ = new Vector2[0];
			}
			m_RegionTileDataList.Add(regionTileData);
		}
	}

	private void CalculateFillPlanes(RegionTileData tileData, Bounds mainBounds, Bounds extendedBounds)
	{
		float x = extendedBounds.min.x;
		float x2 = extendedBounds.max.x;
		float z = extendedBounds.min.z;
		float z2 = extendedBounds.max.z;
		float x3 = mainBounds.min.x;
		float x4 = mainBounds.max.x;
		float z3 = mainBounds.min.z;
		float z4 = mainBounds.max.z;
		List<Vector2> list = new List<Vector2>();
		List<Vector2> list2 = new List<Vector2>();
		if (x < x3)
		{
			float x5 = (x + x3) * 0.5f;
			float y = (z + z2) * 0.5f;
			float x6 = x3 - x;
			float y2 = z2 - z;
			list.Add(new Vector2(x5, y));
			list2.Add(new Vector2(x6, y2));
		}
		if (x2 > x4)
		{
			float x7 = (x4 + x2) * 0.5f;
			float y3 = (z + z2) * 0.5f;
			float x8 = x2 - x4;
			float y4 = z2 - z;
			list.Add(new Vector2(x7, y3));
			list2.Add(new Vector2(x8, y4));
		}
		if (z2 > z4)
		{
			float x9 = (x3 + x4) * 0.5f;
			float y5 = (z4 + z2) * 0.5f;
			float x10 = x4 - x3;
			float y6 = z2 - z4;
			list.Add(new Vector2(x9, y5));
			list2.Add(new Vector2(x10, y6));
		}
		if (z < z3)
		{
			float x11 = (x3 + x4) * 0.5f;
			float y7 = (z + z3) * 0.5f;
			float x12 = x4 - x3;
			float y8 = z3 - z;
			list.Add(new Vector2(x11, y7));
			list2.Add(new Vector2(x12, y8));
		}
		tileData.fillPlanePositionsXZ = list.ToArray();
		tileData.fillPlaneScalesXZ = list2.ToArray();
	}

	private void Update()
	{
		if (m_Inited)
		{
			UpdateMatrixArray();
			m_DrawOceanInstancePass.Setup(m_InstanceCount, m_MatrixArray);
			RenderPipelineManager.beginCameraRendering += EnqueueDrawOceanPass;
		}
	}

	private void UpdateMatrixArray()
	{
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		Vector3 position = main.transform.position;
		new Vector2(Mathf.Round(position.x), Mathf.Round(position.z));
		if (m_RegionTileDataList == null || m_RegionTileDataList.Count == 0)
		{
			m_InstanceCount = 0;
			m_MatrixArray = null;
			return;
		}
		List<Matrix4x4> list = new List<Matrix4x4>();
		foreach (RegionTileData regionTileData in m_RegionTileDataList)
		{
			for (int i = 0; i < regionTileData.tilePositionsXZ.Length; i++)
			{
				Vector2Int vector2Int = regionTileData.tilePositionsXZ[i];
				Matrix4x4 item = Matrix4x4.TRS(new Vector3(vector2Int.x, regionTileData.waterHeight, vector2Int.y), Quaternion.identity, new Vector3(regionTileData.tileSize, 1f, regionTileData.tileSize));
				list.Add(item);
			}
			for (int j = 0; j < regionTileData.fillPlanePositionsXZ.Length; j++)
			{
				Vector2 vector = regionTileData.fillPlanePositionsXZ[j];
				Vector2 vector2 = regionTileData.fillPlaneScalesXZ[j];
				Matrix4x4 item2 = Matrix4x4.TRS(new Vector3(vector.x, regionTileData.waterHeight, vector.y), Quaternion.identity, new Vector3(vector2.x, 1f, vector2.y));
				list.Add(item2);
			}
		}
		m_InstanceCount = list.Count;
		m_MatrixArray = list.ToArray();
	}

	private void EnqueueDrawOceanPass(ScriptableRenderContext context, Camera camera)
	{
		if (camera.cameraType != CameraType.Game)
		{
			return;
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		if (universalAdditionalCameraData.renderType == CameraRenderType.Base && universalAdditionalCameraData.ex_RenderType == EX_CameraRenderType.Scene)
		{
			if (m_SpectrumUpdatePass != null)
			{
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(m_SpectrumUpdatePass);
			}
			universalAdditionalCameraData.scriptableRenderer.EnqueuePass(m_DrawOceanInstancePass);
			RenderPipelineManager.beginCameraRendering -= EnqueueDrawOceanPass;
		}
	}
}
