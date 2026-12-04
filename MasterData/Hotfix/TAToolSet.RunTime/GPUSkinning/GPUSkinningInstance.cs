using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GPUSkinning;

[DisallowMultipleComponent]
public class GPUSkinningInstance : MonoBehaviour
{
	private static List<GPUSkinningInstance> s_Instances = new List<GPUSkinningInstance>();

	private static bool s_IsRenderingRegistered = false;

	private static readonly int s_MaxInstanceArrayLength = 511;

	private static Dictionary<(Mesh, Material), (List<int>, List<Matrix4x4[]>)> s_DrawBakeGPUInstancesTable;

	private static Dictionary<(Mesh, Material), (List<int>, List<Matrix4x4[]>)> s_DrawDynamicGPUInstancesTable;

	private static Dictionary<Material, Material> s_DrawInstancesMaterialsTable;

	public GPUSkinningRenderState LateRenderState;

	public GPUSkinningRenderState CurrentRenderState;

	public Dictionary<GPUSkinningRenderState, List<(Mesh, Material)>> TuplesWithRenderType;

	public GPUSkinningAnimData animData;

	public Transform[] bingPointTrans;

	public int animationBone;

	public int animationCurrentFrame;

	public int animationNextFrame;

	public float animationBlendProcess;

	public float animationDuration = 1f;

	public float animationTimer = 1f;

	public float animationSpeed = 1f;

	public bool isForceOffRender;

	private bool isGPUDataInValid;

	private static int m_Layer = -1;

	private void Start()
	{
		RefreshMaterialProperties();
	}

	public void Initialize()
	{
		if (m_Layer == -1)
		{
			m_Layer = LayerMask.NameToLayer("GamePlay/Layer_Monster");
		}
		s_Instances.Add(this);
		RegisterInstanceIfNeeded();
		RegisterRenderingIfNeeded();
	}

	public void Terminate()
	{
		isGPUDataInValid = false;
		s_Instances.Remove(this);
		UnregisterInstanceIfNeeded();
		UnregisterRenderingIfNeeded();
	}

	private void OnEnable()
	{
		Initialize();
	}

	private void OnDisable()
	{
		Terminate();
	}

	public void UpdateAnimationFrame(float deltaTime)
	{
		animationBone = animData.totalBoneNum;
		animationTimer += deltaTime;
		if (animationTimer >= animationDuration / animationSpeed)
		{
			animationCurrentFrame++;
			if (animationCurrentFrame >= animData.totalFrame - 1)
			{
				animationCurrentFrame = 0;
			}
			animationTimer -= animationDuration;
		}
	}

	private void RefreshMaterialProperties()
	{
		_ = animData == null;
	}

	private void RegisterInstanceIfNeeded()
	{
		if (s_DrawInstancesMaterialsTable == null)
		{
			s_DrawInstancesMaterialsTable = new Dictionary<Material, Material>();
		}
		if (s_DrawBakeGPUInstancesTable == null)
		{
			s_DrawBakeGPUInstancesTable = new Dictionary<(Mesh, Material), (List<int>, List<Matrix4x4[]>)>();
		}
		if (s_DrawDynamicGPUInstancesTable == null)
		{
			s_DrawDynamicGPUInstancesTable = new Dictionary<(Mesh, Material), (List<int>, List<Matrix4x4[]>)>();
		}
		if (!(animData != null))
		{
			return;
		}
		if (TryGetComponent<SkinnedMeshRenderer>(out var component) && component.sharedMaterials != null)
		{
			for (int i = 0; i < component.sharedMaterials.Length; i++)
			{
				Material material = component.sharedMaterials[i];
				Material material2;
				if (!s_DrawInstancesMaterialsTable.ContainsKey(material))
				{
					material2 = new Material(material);
					s_DrawInstancesMaterialsTable.Add(material, material2);
					material2.enableInstancing = true;
					material2.EnableKeyword("_USEGPUSKINNING");
					material2.SetTexture("_AnimationTex", animData.animTex);
				}
				else
				{
					material2 = s_DrawInstancesMaterialsTable.get_Item(material);
				}
				Mesh mesh = animData.mesh;
				(Mesh, Material) tuple = (mesh, material2);
				if (TuplesWithRenderType == null)
				{
					TuplesWithRenderType = new Dictionary<GPUSkinningRenderState, List<(Mesh, Material)>>();
				}
				TuplesWithRenderType.TryAdd(GPUSkinningRenderState.Original, new List<(Mesh, Material)>());
				TuplesWithRenderType.get_Item(GPUSkinningRenderState.Original).Add(tuple);
				s_DrawBakeGPUInstancesTable.TryAdd(tuple, (new List<int>(), new List<Matrix4x4[]>()));
				if (s_DrawBakeGPUInstancesTable.get_Item(tuple).Item1.Count <= 0)
				{
					s_DrawBakeGPUInstancesTable.get_Item(tuple).Item1.Add(0);
				}
				if (s_DrawBakeGPUInstancesTable.get_Item(tuple).Item2.Count <= 0)
				{
					s_DrawBakeGPUInstancesTable.get_Item(tuple).Item2.Add(new Matrix4x4[s_MaxInstanceArrayLength]);
				}
			}
		}
		if (TuplesWithRenderType == null)
		{
			isGPUDataInValid = true;
		}
	}

	private void UnregisterInstanceIfNeeded()
	{
		if (animData != null && TryGetComponent<SkinnedMeshRenderer>(out var component) && component.sharedMaterials != null)
		{
			Material[] sharedMaterials = component.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				sharedMaterials[i].DisableKeyword("_USEGPUSKINNING");
			}
		}
	}

	public void ChangeRenderState(GPUSkinningRenderState newState)
	{
		LateRenderState = CurrentRenderState;
		CurrentRenderState = newState;
	}

	public void AddNewRenderStateTuple(GPUSkinningRenderState newState)
	{
		if (isGPUDataInValid || TuplesWithRenderType.ContainsKey(newState))
		{
			return;
		}
		TuplesWithRenderType.Add(newState, new List<(Mesh, Material)>());
		List<(Mesh, Material)> list = TuplesWithRenderType.get_Item(GPUSkinningRenderState.Original);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			(Mesh, Material) tuple = list.get_Item(i);
			Material material = new Material(tuple.Item2);
			if (newState == GPUSkinningRenderState.Dissolve)
			{
				material.EnableKeyword("_DISSOLVE_ON");
				material.SetFloat("_DissolveIntensity", 0.2f);
			}
			(Mesh, Material) tuple2 = (tuple.Item1, material);
			TuplesWithRenderType.get_Item(newState).Add(tuple2);
			s_DrawBakeGPUInstancesTable.TryAdd(tuple2, (new List<int>(), new List<Matrix4x4[]>()));
			if (s_DrawBakeGPUInstancesTable.get_Item(tuple2).Item1.Count <= 0)
			{
				s_DrawBakeGPUInstancesTable.get_Item(tuple2).Item1.Add(0);
			}
			if (s_DrawBakeGPUInstancesTable.get_Item(tuple2).Item2.Count <= 0)
			{
				s_DrawBakeGPUInstancesTable.get_Item(tuple2).Item2.Add(new Matrix4x4[s_MaxInstanceArrayLength]);
			}
		}
	}

	private static void RegisterRenderingIfNeeded()
	{
		if (!s_IsRenderingRegistered && s_Instances.Count > 0)
		{
			RenderPipelineManager.beginFrameRendering += DrawGPUSkinningInstances;
			s_IsRenderingRegistered = true;
		}
	}

	private static void UnregisterRenderingIfNeeded()
	{
		if (s_IsRenderingRegistered && s_Instances.Count == 0)
		{
			RenderPipelineManager.beginFrameRendering -= DrawGPUSkinningInstances;
			s_IsRenderingRegistered = false;
		}
	}

	private static void DrawGPUSkinningInstances(ScriptableRenderContext context, Camera[] cameras)
	{
		if (s_Instances.Count != 0)
		{
			GetBakeGPUInstanceData();
			FreshBingPointTran();
			DrawBakeGPUInstance();
		}
	}

	private static void FreshBingPointTran()
	{
		for (int i = 0; i < s_Instances.Count; i++)
		{
			GPUSkinningInstance gPUSkinningInstance = s_Instances.get_Item(i);
			if (gPUSkinningInstance == null || gPUSkinningInstance.bingPointTrans == null || gPUSkinningInstance.bingPointTrans.Length < gPUSkinningInstance.animData.bingPointCount)
			{
				continue;
			}
			for (int j = 0; j < gPUSkinningInstance.animData.bingPointCount; j++)
			{
				if ((bool)gPUSkinningInstance.bingPointTrans[j])
				{
					Transform obj = gPUSkinningInstance.bingPointTrans[j];
					int num = gPUSkinningInstance.animData.bingPointAnim.Length / gPUSkinningInstance.animData.bingPointCount * j;
					(Vector3 position, Quaternion rotation, Vector3 scale) tuple = ExtractLerpTransform(gPUSkinningInstance, num + gPUSkinningInstance.animationCurrentFrame, num + gPUSkinningInstance.animationNextFrame);
					Vector3 item = tuple.position;
					Quaternion item2 = tuple.rotation;
					Vector3 item3 = tuple.scale;
					obj.position = item;
					obj.rotation = item2;
					obj.localScale = item3;
				}
			}
		}
	}

	private static (Vector3 position, Quaternion rotation, Vector3 scale) ExtractLerpTransform(GPUSkinningInstance instance, int currentFrame, int nextFrame)
	{
		int max = instance.animData.bingPointAnim.Length - 1;
		currentFrame = Mathf.Clamp(currentFrame, 0, max);
		nextFrame = Mathf.Clamp(nextFrame, 0, max);
		(Vector3 position, Quaternion rotation, Vector3 scale) tuple = ExtractTransform(instance.transform.localToWorldMatrix * instance.animData.bingPointAnim[currentFrame]);
		Vector3 item = tuple.position;
		Quaternion item2 = tuple.rotation;
		Vector3 item3 = tuple.scale;
		(Vector3 position, Quaternion rotation, Vector3 scale) tuple2 = ExtractTransform(instance.transform.localToWorldMatrix * instance.animData.bingPointAnim[nextFrame]);
		Vector3 item4 = tuple2.position;
		Quaternion item5 = tuple2.rotation;
		Vector3 item6 = tuple2.scale;
		Vector3 item7 = Vector3.Lerp(item, item4, instance.animationBlendProcess);
		Quaternion item8 = Quaternion.Slerp(item2, item5, instance.animationBlendProcess);
		Vector3 item9 = Vector3.Lerp(item3, item6, instance.animationBlendProcess);
		return (position: item7, rotation: item8, scale: item9);
	}

	private static (Vector3 position, Quaternion rotation, Vector3 scale) ExtractTransform(Matrix4x4 matrix)
	{
		Vector3 item = matrix.GetColumn(3);
		Vector3 item2 = new Vector3(matrix.GetColumn(0).magnitude, matrix.GetColumn(1).magnitude, matrix.GetColumn(2).magnitude);
		Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one);
		matrix4x.SetColumn(0, matrix.GetColumn(0) / item2.x);
		matrix4x.SetColumn(1, matrix.GetColumn(1) / item2.y);
		matrix4x.SetColumn(2, matrix.GetColumn(2) / item2.z);
		Quaternion rotation = matrix4x.rotation;
		return (position: item, rotation: rotation, scale: item2);
	}

	private static void GetBakeGPUInstanceData()
	{
		foreach (KeyValuePair<(Mesh, Material), (List<int>, List<Matrix4x4[]>)> item in s_DrawBakeGPUInstancesTable)
		{
			(List<int>, List<Matrix4x4[]>) value = item.Value;
			for (int i = 0; i < value.Item1.Count; i++)
			{
				value.Item1.set_Item(i, 0);
			}
		}
		int num = 0;
		for (int j = 0; j < s_Instances.Count; j++)
		{
			GPUSkinningInstance gPUSkinningInstance = s_Instances.get_Item(j);
			if (gPUSkinningInstance.isForceOffRender)
			{
				continue;
			}
			if (gPUSkinningInstance.isGPUDataInValid)
			{
				break;
			}
			gPUSkinningInstance.TuplesWithRenderType.TryGetValue(gPUSkinningInstance.CurrentRenderState, out var value2);
			if (value2 == null)
			{
				continue;
			}
			for (int k = 0; k < value2.Count; k++)
			{
				(Mesh, Material) key = value2.get_Item(k);
				if (s_DrawBakeGPUInstancesTable.ContainsKey(key) && num < s_DrawBakeGPUInstancesTable.get_Item(key).Item1.Count)
				{
					int num2 = s_DrawBakeGPUInstancesTable.get_Item(key).Item1.get_Item(num);
					if (s_DrawBakeGPUInstancesTable.get_Item(key).Item2.Count <= 0)
					{
						s_DrawBakeGPUInstancesTable.get_Item(key).Item2.Add(new Matrix4x4[s_MaxInstanceArrayLength]);
					}
					if (num2 >= s_MaxInstanceArrayLength)
					{
						s_DrawBakeGPUInstancesTable.get_Item(key).Item1.Add(0);
						s_DrawBakeGPUInstancesTable.get_Item(key).Item2.Add(new Matrix4x4[s_MaxInstanceArrayLength]);
						num++;
						num2 = 0;
					}
					Matrix4x4 localToWorldMatrix = gPUSkinningInstance.transform.localToWorldMatrix;
					localToWorldMatrix.m30 = gPUSkinningInstance.animationBone;
					localToWorldMatrix.m31 = gPUSkinningInstance.animationCurrentFrame;
					localToWorldMatrix.m32 = gPUSkinningInstance.animationNextFrame;
					localToWorldMatrix.m33 = gPUSkinningInstance.animationBlendProcess;
					s_DrawBakeGPUInstancesTable.get_Item(key).Item2.get_Item(num)[num2] = localToWorldMatrix;
					s_DrawBakeGPUInstancesTable.get_Item(key).Item1.get_Item(num)++;
				}
			}
		}
	}

	private static void DrawBakeGPUInstance()
	{
		if (s_DrawBakeGPUInstancesTable == null)
		{
			return;
		}
		foreach (KeyValuePair<(Mesh, Material), (List<int>, List<Matrix4x4[]>)> item3 in s_DrawBakeGPUInstancesTable)
		{
			(Mesh, Material) key = item3.Key;
			(List<int>, List<Matrix4x4[]>) value = item3.Value;
			if (!(null != key.Item1) || !(null != key.Item2))
			{
				continue;
			}
			Mesh item = key.Item1;
			Material item2 = key.Item2;
			for (int i = 0; i < value.Item1.Count; i++)
			{
				int count = value.Item1.get_Item(i);
				Matrix4x4[] array = value.Item2.get_Item(i);
				if (array != null)
				{
					int subMeshCount = item.subMeshCount;
					for (int j = 0; j < subMeshCount; j++)
					{
						Graphics.DrawMeshInstanced(item, j, item2, array, count, null, ShadowCastingMode.On, receiveShadows: true, m_Layer);
					}
				}
			}
		}
	}

	private static void DrawDynamicGPUInstance()
	{
		if (s_DrawDynamicGPUInstancesTable == null)
		{
			return;
		}
		foreach (KeyValuePair<(Mesh, Material), (List<int>, List<Matrix4x4[]>)> item in s_DrawDynamicGPUInstancesTable)
		{
			(Mesh, Material) key = item.Key;
			(List<int>, List<Matrix4x4[]>) value = item.Value;
			var (mesh, material) = key;
			if (!(null != mesh) || !(null != material))
			{
				continue;
			}
			for (int i = 0; i < value.Item1.Count; i++)
			{
				int count = value.Item1.get_Item(i);
				Matrix4x4[] matrices = value.Item2.get_Item(i);
				int subMeshCount = mesh.subMeshCount;
				for (int j = 0; j < subMeshCount; j++)
				{
					Graphics.DrawMeshInstanced(mesh, j, material, matrices, count, null, ShadowCastingMode.On, receiveShadows: true, m_Layer);
				}
			}
		}
	}
}
