using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[ExecuteAlways]
public class FootstepAreaMono : MonoBehaviour
{
	public Mesh mesh;

	public Material material;

	private List<FootstepAreaInfo> m_footstepAreaData = new List<FootstepAreaInfo>();

	private List<Matrix4x4> m_matrices = new List<Matrix4x4>();

	private List<MaterialPropertyBlock> m_propertyBlocks = new List<MaterialPropertyBlock>();

	private AssetHandle meshHandle;

	private AssetHandle matHandle;

	public void ClearData()
	{
		m_footstepAreaData?.Clear();
	}

	public void AddData(FootstepAreaInfo data)
	{
		m_footstepAreaData.Add(data);
	}

	public void ProcessDrawData()
	{
		m_matrices.Clear();
		m_propertyBlocks.Clear();
		if (m_footstepAreaData.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_footstepAreaData.Count; i++)
		{
			FootstepAreaInfo footstepAreaInfo = m_footstepAreaData.get_Item(i);
			if (footstepAreaInfo == null || footstepAreaInfo.runtimeCellInfos == null)
			{
				continue;
			}
			Vector3 blockPosition = FootstepAreaConstants.GetBlockPosition(footstepAreaInfo.blockID, FootstepAreaConstants.baseBlockSize);
			int num = FootstepAreaConstants.baseBlockSize.x / FootstepAreaConstants.xDefaultCount;
			int num2 = FootstepAreaConstants.baseBlockSize.y / FootstepAreaConstants.zDefaultCount;
			byte[] idIndices = footstepAreaInfo.idIndices;
			ushort[] heightDm = footstepAreaInfo.heightDm;
			RuntimeCellInfo[] runtimeCellInfos = footstepAreaInfo.runtimeCellInfos;
			for (int j = 0; j < runtimeCellInfos.Length; j++)
			{
				RuntimeCellInfo runtimeCellInfo = runtimeCellInfos[j];
				if (runtimeCellInfo.fL > 0 && footstepAreaInfo.footPalette != null)
				{
					for (int k = 0; k < runtimeCellInfo.fL; k++)
					{
						Color value = Color.black;
						string switchNameById = AudioManager.GetSwitchNameById(footstepAreaInfo.footPalette[idIndices[runtimeCellInfo.si + k]]);
						FootstepAreaConstants.TerrainColors.TryGetValue(switchNameById.ToLower(), out value);
						MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
						materialPropertyBlock.SetColor("_BaseColor", value);
						int num3 = j % FootstepAreaConstants.xDefaultCount;
						int num4 = j / FootstepAreaConstants.xDefaultCount;
						Vector3 s = new Vector3(FootstepAreaConstants.baseBlockSize.x / footstepAreaInfo.xCount, 0.3f, FootstepAreaConstants.baseBlockSize.y / footstepAreaInfo.zCount);
						Matrix4x4 item = Matrix4x4.TRS(new Vector3(blockPosition.x + (float)num * ((float)num3 + 0f), FootstepAreaConstants.DecodeHeightDm(heightDm[runtimeCellInfo.si + k], footstepAreaInfo.baseY), blockPosition.z + (float)num2 * ((float)num4 + 1f)), Quaternion.identity, s);
						m_matrices.Add(item);
						m_propertyBlocks.Add(materialPropertyBlock);
					}
				}
				if (runtimeCellInfo.gL <= 0 || footstepAreaInfo.grassPalette == null)
				{
					continue;
				}
				int num5 = runtimeCellInfo.si + runtimeCellInfo.fL;
				for (int l = 0; l < runtimeCellInfo.gL; l++)
				{
					Color red = Color.red;
					if (footstepAreaInfo.grassPalette[idIndices[num5 + l]] != 0)
					{
						MaterialPropertyBlock materialPropertyBlock2 = new MaterialPropertyBlock();
						materialPropertyBlock2.SetColor("_BaseColor", red);
						int num6 = j % FootstepAreaConstants.xDefaultCount;
						int num7 = j / FootstepAreaConstants.xDefaultCount;
						Vector3 s2 = new Vector3(FootstepAreaConstants.baseBlockSize.x / footstepAreaInfo.xCount, 0.3f, FootstepAreaConstants.baseBlockSize.y / footstepAreaInfo.zCount);
						s2 *= 0.8f;
						Matrix4x4 item2 = Matrix4x4.TRS(new Vector3(blockPosition.x + (float)num * ((float)num6 + 0f), FootstepAreaConstants.DecodeHeightDm(heightDm[num5 + l], footstepAreaInfo.baseY), blockPosition.z + (float)num2 * ((float)num7 + 1f)), Quaternion.identity, s2);
						m_matrices.Add(item2);
						m_propertyBlocks.Add(materialPropertyBlock2);
					}
				}
			}
		}
	}

	private void Awake()
	{
		AssetHandle assetHandle = AzurAssets.LoadAssetSync<Mesh>("Assets/Program/Sound/ast_footstepArea_cube.asset");
		if (assetHandle.Status == EOperationStatus.Succeed)
		{
			mesh = assetHandle.GetAssetObject<Mesh>();
		}
		AssetHandle assetHandle2 = AzurAssets.LoadAssetSync<Material>("Assets/Program/Sound/mat_footstepArea_cube.mat");
		if (assetHandle2.Status == EOperationStatus.Succeed)
		{
			material = assetHandle2.GetAssetObject<Material>();
		}
	}

	private void Update()
	{
		if (!(mesh != null) || !(material != null) || m_propertyBlocks.Count <= 0)
		{
			return;
		}
		int num = 1023;
		for (int i = 0; i < m_matrices.Count; i += num)
		{
			int num2 = Mathf.Min(num, m_matrices.Count - i);
			List<Matrix4x4> range = m_matrices.GetRange(i, num2);
			List<MaterialPropertyBlock> range2 = m_propertyBlocks.GetRange(i, num2);
			for (int j = 0; j < num2; j++)
			{
				Graphics.DrawMesh(mesh, range.get_Item(j), material, 0, null, 0, range2.get_Item(j));
			}
		}
	}

	private void OnDestroy()
	{
		meshHandle?.Release();
		matHandle?.Release();
	}
}
