using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene;

public class TerrainRenderer : IDisposable
{
	private class ShaderConstants
	{
		public static readonly int WorldScale = Shader.PropertyToID("_WorldScale");

		public static readonly int CameraPositionWS = Shader.PropertyToID("_CameraPositionWS");

		public static readonly int WorldPosOffset = Shader.PropertyToID("_WorldPosOffset");

		public static readonly int CameraFrustumPlanes = Shader.PropertyToID("_CameraFrustumPlanes");

		public static readonly int ShadowCasterFrustumPlanes = Shader.PropertyToID("_ShadowCasterFrustumPlanes");

		public static readonly int FinalNodeList = Shader.PropertyToID("FinalNodeList");

		public static readonly int WorldLodParams = Shader.PropertyToID("WorldLodParams");

		public static readonly int NodeDescriptorsCPU = Shader.PropertyToID("NodeDescriptorsCPU");

		public static readonly int LodMap = Shader.PropertyToID("_LodMap");
	}

	private ComputeShader _computeShader;

	private TerrainAsset _asset;

	private ComputeBuffer _culledPatchBuffer;

	private ComputeBuffer _finalNodeListBuffer;

	private ComputeBuffer _patchIndirectArgs;

	private ComputeBuffer _indirectArgsBuffer;

	private RenderTexture _lodMap;

	private CommandBuffer _commandBuffer = new CommandBuffer();

	private Plane[] _cameraFrustumPlanes = new Plane[6];

	private Vector4[] _cameraFrustumPlanesV4 = new Vector4[6];

	private Plane[] _shadowCasterFrustumPlanes = new Plane[5];

	private Vector4[] _shadowCasterFrustumPlanesV4 = new Vector4[5];

	private Vector3[] _frustumCornersNear = new Vector3[4];

	private Vector3[] _frustumCornersFar = new Vector3[4];

	private Vector3[] _frustumCorners = new Vector3[8];

	private Vector3[] _frustumCornersWorldSpace = new Vector3[8];

	private int[] _planePointIndex = new int[5];

	private Vector3[] _planeNormal = new Vector3[5];

	private Quaternion _lightDirection;

	private int _maxNodeBufferSize = 256;

	private const int PatchStrideSize = 36;

	private Vector4 _nodeEvaluationC = new Vector4(1f, 0f, 0f, 0f);

	private float _hizDepthBias = 1f;

	private int _kernelOfBuildPatches;

	private int _kernelOfBuildLodMap;

	private Color[][] _minMaxHeightColors;

	private uint2[] _maxLodNodeArray;

	private Stack<uint2> _nodeStackA;

	private Stack<uint2> _nodeStackB;

	private uint3[] _finalNodeArray;

	private int _finalNodeCount;

	private Vector4[] _worldLODParams = new Vector4[6];

	private float _worldScale = 1f;

	private ComputeBuffer _nodeDescriptorsCPU;

	private uint2[] _nodeDescriptorsArray;

	private int[] _nodeIDOffsetLOD = new int[6];

	private float _shadowDistance;

	public Material Material { get; private set; }

	public float nodeEvalDistance
	{
		set
		{
			_nodeEvaluationC.x = value;
		}
	}

	public Quaternion lightDirection
	{
		set
		{
			_lightDirection = value;
		}
	}

	public bool isFrustumCullEnabled
	{
		set
		{
			if (value)
			{
				_computeShader.EnableKeyword("ENABLE_FRUS_CULL");
			}
			else
			{
				_computeShader.DisableKeyword("ENABLE_FRUS_CULL");
			}
		}
	}

	public bool isBackFaceCullEnabled
	{
		set
		{
			if (value)
			{
				_computeShader.EnableKeyword("ENABLE_BACK_FACE_CULL");
			}
			else
			{
				_computeShader.DisableKeyword("ENABLE_BACK_FACE_CULL");
			}
		}
	}

	public bool isShadowCasterInvertCullEnabled
	{
		set
		{
			if (value)
			{
				_computeShader.EnableKeyword("ENABLE_SHADOW_INV_FRUS_CULL");
			}
			else
			{
				_computeShader.DisableKeyword("ENABLE_SHADOW_INV_FRUS_CULL");
			}
		}
	}

	public bool isHizOcclusionCullingEnabled
	{
		set
		{
			if (value)
			{
				_computeShader.EnableKeyword("ENABLE_HIZ_CULL");
			}
			else
			{
				_computeShader.DisableKeyword("ENABLE_HIZ_CULL");
			}
		}
	}

	public ComputeBuffer patchIndirectArgs => _patchIndirectArgs;

	public ComputeBuffer culledPatchBuffer => _culledPatchBuffer;

	public uint3[] finalNodeArray => _finalNodeArray;

	public int finalNodeCount => _finalNodeCount;

	public int boundsHeightRedundance
	{
		set
		{
			_computeShader.SetInt("_BoundsHeightRedundance", value);
		}
	}

	public float patchAngleRedundance
	{
		set
		{
			_computeShader.SetFloat("_PatchAngleRedundance", value);
		}
	}

	public Vector3 worldPosOffset
	{
		set
		{
			_computeShader.SetVector(ShaderConstants.WorldPosOffset, value);
		}
	}

	public bool enableSeamDebug
	{
		set
		{
			if (value)
			{
				_computeShader.EnableKeyword("ENABLE_SEAM");
			}
			else
			{
				_computeShader.DisableKeyword("ENABLE_SEAM");
			}
		}
	}

	public float hizDepthBias
	{
		get
		{
			return _hizDepthBias;
		}
		set
		{
			_hizDepthBias = value;
			_computeShader.SetFloat("_HizDepthBias", Mathf.Clamp(value, 0.01f, 1000f));
		}
	}

	public static RenderTexture CreateLODMap(int sizeX, int sizeY)
	{
		RenderTextureDescriptor desc = new RenderTextureDescriptor(sizeX, sizeY, RenderTextureFormat.R8, 0, 1);
		desc.autoGenerateMips = false;
		desc.enableRandomWrite = true;
		RenderTexture renderTexture = AssetManager.Instance.NewRenderTexture("TerrainRenderer", desc);
		renderTexture.filterMode = FilterMode.Point;
		renderTexture.Create();
		return renderTexture;
	}

	public TerrainRenderer(TerrainAsset asset)
	{
		_asset = asset;
		_maxLodNodeArray = new uint2[16];
		_nodeStackA = new Stack<uint2>();
		_nodeStackB = new Stack<uint2>();
		_finalNodeArray = new uint3[_maxNodeBufferSize];
		_nodeDescriptorsArray = new uint2[21840];
		_nodeDescriptorsCPU = new ComputeBuffer(21840, 8);
		_minMaxHeightColors = new Color[6][];
		for (int i = 0; i < 6; i++)
		{
			_minMaxHeightColors[i] = _asset.minMaxHeightMap.GetPixels(i + 3);
		}
		InitMaxLODNodeListDatas();
		_worldScale = _asset.terrainBlockSize / _asset.heightBlockResolution / 0.5f;
		_shadowDistance = 300f;
		_computeShader = asset.computeShader;
		_commandBuffer.name = "TerrainBuild";
		_culledPatchBuffer = new ComputeBuffer(_maxNodeBufferSize * 64, 36, ComputeBufferType.Append);
		_patchIndirectArgs = new ComputeBuffer(5, 4, ComputeBufferType.DrawIndirect);
		_patchIndirectArgs.SetData(new uint[5]
		{
			TerrainAsset.patchMesh.GetIndexCount(0),
			0u,
			0u,
			0u,
			0u
		});
		_indirectArgsBuffer = new ComputeBuffer(3, 4, ComputeBufferType.DrawIndirect);
		_indirectArgsBuffer.SetData(new uint[3] { 1u, 1u, 1u });
		_finalNodeListBuffer = new ComputeBuffer(_maxNodeBufferSize, 12, ComputeBufferType.Append);
		_lodMap = CreateLODMap(128, 128);
		InitKernels();
		InitWorldParams();
		boundsHeightRedundance = 5;
		hizDepthBias = 1f;
	}

	private void InitMaxLODNodeListDatas()
	{
		int num = 0;
		for (uint num2 = 0u; num2 < 4; num2++)
		{
			for (uint num3 = 0u; num3 < 4; num3++)
			{
				_maxLodNodeArray[num] = new uint2(num2, num3);
				num++;
			}
		}
	}

	private void InitKernels()
	{
		_kernelOfBuildPatches = _computeShader.FindKernel("BuildPatches");
		_kernelOfBuildLodMap = _computeShader.FindKernel("BuildLodMap");
		BindComputeShader(_kernelOfBuildLodMap);
		BindComputeShader(_kernelOfBuildPatches);
	}

	private void BindComputeShader(int kernelIndex)
	{
		if (kernelIndex == _kernelOfBuildLodMap)
		{
			_computeShader.SetTexture(kernelIndex, ShaderConstants.LodMap, _lodMap);
			_computeShader.SetBuffer(kernelIndex, ShaderConstants.NodeDescriptorsCPU, _nodeDescriptorsCPU);
			_computeShader.SetTexture(kernelIndex, "MinMaxHeightTexture", _asset.minMaxHeightMap);
		}
		else if (kernelIndex == _kernelOfBuildPatches)
		{
			_computeShader.SetTexture(kernelIndex, ShaderConstants.LodMap, _lodMap);
			_computeShader.SetTexture(kernelIndex, "MinMaxHeightTexture", _asset.minMaxHeightMap);
			_computeShader.SetTexture(kernelIndex, "PatchAngleTexture", _asset.minMaxHeightMap);
			_computeShader.SetBuffer(kernelIndex, ShaderConstants.FinalNodeList, _finalNodeListBuffer);
			_computeShader.SetBuffer(kernelIndex, "CulledPatchList", _culledPatchBuffer);
		}
	}

	private void InitWorldParams()
	{
		float z = _asset.worldSize.z;
		int num = 4;
		int num2 = 4;
		for (int num3 = 5; num3 >= 0; num3--)
		{
			float x = z / (float)num2;
			int num4 = (int)Mathf.Pow(2f, num3);
			_worldLODParams[num3] = new Vector4(x, num, num2, num4);
			num *= 2;
			num2 *= 2;
		}
		_computeShader.SetVectorArray(ShaderConstants.WorldLodParams, _worldLODParams);
		int[] array = new int[24];
		int num5 = 0;
		for (int num6 = 5; num6 >= 0; num6--)
		{
			array[num6 * 4] = num5;
			_nodeIDOffsetLOD[num6] = num5;
			num5 += (int)(_worldLODParams[num6].y * _worldLODParams[num6].z);
		}
		_computeShader.SetInts("NodeIDOffsetOfLOD", array);
	}

	public void Dispose()
	{
		_culledPatchBuffer.Dispose();
		_patchIndirectArgs.Dispose();
		_finalNodeListBuffer.Dispose();
		_indirectArgsBuffer.Dispose();
		_nodeDescriptorsCPU.Dispose();
		AssetManager.Instance.DestroyNewAsset(_lodMap);
	}

	private void ClearBufferCounter()
	{
		_commandBuffer.SetBufferCounterValue(_finalNodeListBuffer, 0u);
		_commandBuffer.SetBufferCounterValue(_culledPatchBuffer, 0u);
	}

	public void LogPatchArgs()
	{
		uint[] data = new uint[5];
		_patchIndirectArgs.GetData(data);
	}

	private void UpdateCameraFrustumPlanes(Camera camera)
	{
		GeometryUtility.CalculateFrustumPlanes(camera, _cameraFrustumPlanes);
		for (int i = 0; i < _cameraFrustumPlanes.Length; i++)
		{
			Vector4 vector = _cameraFrustumPlanes[i].normal;
			vector.w = _cameraFrustumPlanes[i].distance;
			_cameraFrustumPlanesV4[i] = vector;
		}
		_computeShader.SetVectorArray(ShaderConstants.CameraFrustumPlanes, _cameraFrustumPlanesV4);
	}

	public void UpdateShadowCasterFrustumPlane(Camera camera)
	{
		float nearClipPlane = camera.nearClipPlane;
		float farClipPlane = camera.farClipPlane;
		farClipPlane = Mathf.Min(_shadowDistance, farClipPlane);
		camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), nearClipPlane, Camera.MonoOrStereoscopicEye.Mono, _frustumCornersNear);
		camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), farClipPlane, Camera.MonoOrStereoscopicEye.Mono, _frustumCornersFar);
		Array.Clear(_frustumCorners, 0, 8);
		Array.Clear(_frustumCornersWorldSpace, 0, 8);
		_frustumCornersNear.CopyTo(_frustumCorners, 0);
		_frustumCornersFar.CopyTo(_frustumCorners, 4);
		Matrix4x4 transpose = Matrix4x4.Rotate(_lightDirection).transpose;
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		float num3 = float.PositiveInfinity;
		float num4 = float.NegativeInfinity;
		float num5 = float.NegativeInfinity;
		_planeNormal[0] = _lightDirection * Vector3.right;
		_planeNormal[1] = _lightDirection * Vector3.left;
		_planeNormal[2] = _lightDirection * Vector3.up;
		_planeNormal[3] = _lightDirection * Vector3.down;
		_planeNormal[4] = _lightDirection * Vector3.back;
		for (int i = 0; i < 8; i++)
		{
			_frustumCornersWorldSpace[i] = camera.transform.TransformPoint(_frustumCorners[i]);
			Vector3 vector = transpose.MultiplyPoint(_frustumCornersWorldSpace[i] - camera.transform.position);
			if (vector.x < num)
			{
				num = vector.x;
				_planePointIndex[0] = i;
			}
			if (vector.x > num2)
			{
				num2 = vector.x;
				_planePointIndex[1] = i;
			}
			if (vector.y < num3)
			{
				num3 = vector.y;
				_planePointIndex[2] = i;
			}
			if (vector.y > num4)
			{
				num4 = vector.y;
				_planePointIndex[3] = i;
			}
			if (vector.z > num5)
			{
				num5 = vector.z;
				_planePointIndex[4] = i;
			}
		}
		for (int j = 0; j < 5; j++)
		{
			_shadowCasterFrustumPlanes[j].SetNormalAndPosition(_planeNormal[j], _frustumCornersWorldSpace[_planePointIndex[j]]);
			Vector4 vector2 = _shadowCasterFrustumPlanes[j].normal;
			vector2.w = _shadowCasterFrustumPlanes[j].distance;
			_shadowCasterFrustumPlanesV4[j] = vector2;
		}
		_computeShader.SetVectorArray(ShaderConstants.ShadowCasterFrustumPlanes, _shadowCasterFrustumPlanesV4);
	}

	private Vector2 GetNodeMinMaxHeight(uint2 nodeLoc, int lod)
	{
		uint num = (uint)_asset.minMaxHeightMap.width / (uint)(2 << lod + 2);
		uint num2 = nodeLoc.x + nodeLoc.y * num;
		Color color = _minMaxHeightColors[lod][num2];
		return new Vector2(color.r, color.g);
	}

	private Vector2 GetNodePositionXZ(uint2 nodeLoc, uint mip)
	{
		float x = _worldLODParams[mip].x;
		float num = ((float)nodeLoc.x - (_worldLODParams[mip].y - 1f) * 0.5f) * x;
		return new Vector2(y: ((float)nodeLoc.y - (_worldLODParams[mip].z - 1f) * 0.5f) * x * _worldScale + _asset.worldPosOffset.z, x: num * _worldScale + _asset.worldPosOffset.x);
	}

	private uint GetNodeId(uint2 nodeLoc, uint mip)
	{
		return (uint)(_nodeIDOffsetLOD[mip] + (int)(nodeLoc.x * (uint)_worldLODParams[mip].z)) + nodeLoc.y;
	}

	private bool MinMaxHeightIllegal(Vector2 minMaxHeight)
	{
		if ((double)minMaxHeight.x <= -1020.0)
		{
			return (double)minMaxHeight.y <= -1020.0;
		}
		return false;
	}

	private bool2 EvaluateNode(uint2 nodeLoc, uint lod, Vector3 cameraPos)
	{
		Vector2 nodeMinMaxHeight = GetNodeMinMaxHeight(nodeLoc, (int)lod);
		Vector2 nodePositionXZ = GetNodePositionXZ(nodeLoc, lod);
		Vector3 a = new Vector3(nodePositionXZ.x, nodeMinMaxHeight.x, nodePositionXZ.y);
		Vector3 a2 = new Vector3(nodePositionXZ.x, nodeMinMaxHeight.y, nodePositionXZ.y);
		Vector3 a3 = new Vector3(nodePositionXZ.x, (nodeMinMaxHeight.x + nodeMinMaxHeight.y) * 0.5f, nodePositionXZ.y);
		float val = Vector3.Distance(a, cameraPos);
		float a4 = Vector3.Distance(a2, cameraPos);
		float b = Vector3.Distance(a3, cameraPos);
		float num = Math.Min(val, Mathf.Min(a4, b));
		float x = _worldLODParams[lod].x;
		bool y = num / (x * _nodeEvaluationC.x) < 1f;
		return new bool2(!MinMaxHeightIllegal(nodeMinMaxHeight), y);
	}

	public void Dispatch(Camera camera)
	{
		_commandBuffer.Clear();
		ClearBufferCounter();
		UpdateCameraFrustumPlanes(camera);
		UpdateShadowCasterFrustumPlane(camera);
		Stack<uint2> val = _nodeStackA;
		Stack<uint2> val2 = _nodeStackB;
		val.Clear();
		val2.Clear();
		int num = 0;
		for (int num2 = 5; num2 >= 0; num2--)
		{
			int num3 = 0;
			uint2 zero = uint2.zero;
			num3 = ((num2 != 5) ? val.Count : _maxLodNodeArray.Length);
			for (int i = 0; i < num3; i++)
			{
				zero = ((num2 != 5) ? val.Pop() : _maxLodNodeArray[i]);
				uint nodeId = GetNodeId(zero, (uint)num2);
				_nodeDescriptorsArray[nodeId] = new uint2(0u, 0u);
				bool2 bool5 = EvaluateNode(zero, (uint)num2, camera.transform.position);
				bool y = bool5.y;
				bool x = bool5.x;
				_nodeDescriptorsArray[nodeId].x = (x ? 1u : 0u);
				if (x)
				{
					if (y && num2 > 0)
					{
						val2.Push(zero * 2u);
						val2.Push(zero * 2u + new uint2(1u, 0u));
						val2.Push(zero * 2u + new uint2(0u, 1u));
						val2.Push(zero * 2u + new uint2(1u, 1u));
						_nodeDescriptorsArray[nodeId].y = 1u;
					}
					else
					{
						_finalNodeArray[num] = new uint3(zero.x, zero.y, (uint)num2);
						num++;
						_nodeDescriptorsArray[nodeId].y = 0u;
					}
				}
			}
			Stack<uint2> val3 = val;
			val = val2;
			val2 = val3;
		}
		_finalNodeCount = num;
		_nodeDescriptorsCPU.SetData(_nodeDescriptorsArray);
		_finalNodeListBuffer.SetData(_finalNodeArray);
		_commandBuffer.SetBufferCounterValue(_finalNodeListBuffer, (uint)_finalNodeCount);
		_commandBuffer.SetBufferCounterValue(_nodeDescriptorsCPU, (uint)_nodeDescriptorsArray.Length);
		_commandBuffer.SetComputeFloatParam(_computeShader, ShaderConstants.WorldScale, _worldScale);
		_commandBuffer.SetComputeVectorParam(_computeShader, ShaderConstants.CameraPositionWS, camera.transform.position);
		_commandBuffer.DispatchCompute(_computeShader, _kernelOfBuildLodMap, 16, 16, 1);
		_commandBuffer.CopyCounterValue(_finalNodeListBuffer, _indirectArgsBuffer, 0u);
		_commandBuffer.DispatchCompute(_computeShader, _kernelOfBuildPatches, _indirectArgsBuffer, 0u);
		_commandBuffer.CopyCounterValue(_culledPatchBuffer, _patchIndirectArgs, 4u);
		Graphics.ExecuteCommandBuffer(_commandBuffer);
	}

	public void UpdateTerrainMaterialProeprties()
	{
		if (!Material)
		{
			Material material = AssetManager.Instance.NewMaterial("TerrainRenderer", Shader.Find("Lens Render Pipeline/Terrain/Neo"));
			material.SetTexture("_AlbedoTextureArray", _asset.terrainLayerAlbedoMapArray);
			material.SetTexture("_NormalTextureArray", _asset.terrainLayerNormalMapArray);
			material.SetTexture("_MaskTextureArray", _asset.terrainLayerMaskMapArray);
			material.SetBuffer("PatchList", culledPatchBuffer);
			Material = material;
		}
		Material.SetVector("_WorldSize", _asset.worldSize * (_asset.terrainBlockSize / _asset.heightBlockResolution) / 0.5f);
		Material.SetFloat("_WorldScale", _asset.terrainBlockSize / _asset.heightBlockResolution / 0.5f);
		Material.SetFloat("_WorldBlockSize", _asset.terrainBlockSize);
	}

	public void Draw(Camera camera, Quaternion lightRotaion)
	{
		_lightDirection = lightRotaion;
		Dispatch(camera);
		UpdateTerrainMaterialProeprties();
		Graphics.DrawMeshInstancedIndirect(TerrainAsset.patchMesh, 0, Material, new Bounds(Vector3.zero, Vector3.one * 24000f), patchIndirectArgs);
	}
}
