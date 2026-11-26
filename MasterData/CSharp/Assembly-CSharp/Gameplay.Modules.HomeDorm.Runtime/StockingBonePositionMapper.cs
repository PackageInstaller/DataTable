using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gameplay.Modules.HomeDorm.Runtime;

[ExecuteAlways]
public class StockingBonePositionMapper : MonoBehaviour
{
	[Serializable]
	public class BoneData
	{
		[Tooltip("骨骼 Transform 数组（固定 4 个）")]
		public Transform[] boneTransforms = new Transform[4];

		[Tooltip("骨骼占比")]
		public float t;

		[Tooltip("缩放比例（应用到目标骨骼）")]
		public Vector3 scale = Vector3.one;
	}

	[Serializable]
	public class BonePositionMapperData
	{
		[SerializeField]
		public HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type;

		public float animationValue;

		[Header("髋骨位置")]
		public Transform HipPoint;

		[Header("膝盖位置")]
		public Transform KneePoint;

		[Header("脚踝位置")]
		public Transform AnklePoint;

		[Header("蕾丝边骨骼控制点")]
		public Transform[] secBones = new Transform[4];

		[Header("腿部骨骼数据列表")]
		[SerializeField]
		private List<BoneData> sourceBones = new List<BoneData>();

		[Header("丝袜骨骼数据列表")]
		[SerializeField]
		private List<BoneData> targetBones = new List<BoneData>();

		[HideInInspector]
		private BoneMappingConfig _config;

		public List<BoneData> SourceBones
		{
			get
			{
				return sourceBones;
			}
			set
			{
				sourceBones = value;
			}
		}

		public List<BoneData> TargetBones
		{
			get
			{
				return targetBones;
			}
			set
			{
				targetBones = value;
			}
		}

		public void Initialize(BoneMappingConfig config)
		{
			_config = config;
			sourceBones.Sort((BoneData a, BoneData b) => a.t.CompareTo(b.t));
			targetBones.Sort((BoneData a, BoneData b) => a.t.CompareTo(b.t));
		}

		public bool TryGetSourceBones(float t, out Transform[] bones)
		{
			if (TryGetSourceBoneData(t, out var data) && data.boneTransforms != null)
			{
				bones = data.boneTransforms;
				return true;
			}
			bones = null;
			return false;
		}

		public bool TryGetTargetBones(float t, out Transform[] bones)
		{
			if (TryGetTargetBoneData(t, out var data) && data.boneTransforms != null)
			{
				bones = data.boneTransforms;
				return true;
			}
			bones = null;
			return false;
		}

		public bool TryGetSourceBoneData(float t, out BoneData data)
		{
			if (!IsTargetValueEnable(sourceBones, t))
			{
				data = null;
				return false;
			}
			data = FindClosestIndexSorted(sourceBones, t);
			return true;
		}

		public bool TryGetTargetBoneData(float t, out BoneData data)
		{
			if (!IsTargetValueEnable(targetBones, t))
			{
				data = null;
				return false;
			}
			data = FindClosestIndexSorted(targetBones, t);
			return true;
		}

		public bool TryGetFormatTValue(float t, out float targetValue)
		{
			if (!IsTargetValueEnable(sourceBones, t))
			{
				targetValue = -1f;
				return false;
			}
			BoneData boneData = FindClosestIndexSorted(sourceBones, t, needFilter: true);
			targetValue = boneData.t;
			return true;
		}

		private bool IsTargetValueEnable(List<BoneData> list, float target)
		{
			if (list == null || list.Count == 0)
			{
				return false;
			}
			if (target < list.get_Item(0).t || target > list.get_Item(list.Count - 1).t)
			{
				return false;
			}
			return true;
		}

		private BoneData FindClosestIndexSorted(List<BoneData> list, float target, bool needFilter = false)
		{
			if (list == null || list.Count == 0)
			{
				return null;
			}
			if (needFilter && _config != null)
			{
				List<BoneData> list2 = ListPool<BoneData>.Get();
				list2.Clear();
				for (int i = 0; i < list.Count; i++)
				{
					StockingsBoneAnimData stockingsBoneAnimData = _config.BoneAnimsData.SafeGetData(i);
					if (stockingsBoneAnimData == null || stockingsBoneAnimData.canRecordPosition)
					{
						list2.Add(list.get_Item(i));
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				list = list2;
			}
			int num = 0;
			int num2 = list.Count - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num) / 2;
				if (list.get_Item(num3).t < target)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			BoneData boneData = null;
			if (num == 0)
			{
				boneData = list.get_Item(0);
			}
			else if (num == list.Count)
			{
				List<BoneData> list3 = list;
				boneData = list3.get_Item(list3.Count - 1);
			}
			else
			{
				int index = ((Mathf.Abs(list.get_Item(num).t - target) < Mathf.Abs(list.get_Item(num - 1).t - target)) ? num : (num - 1));
				boneData = list.get_Item(index);
			}
			if (needFilter)
			{
				ListPool<BoneData>.Release(list);
			}
			return boneData;
		}
	}

	private struct StockingMatData
	{
		public Vector3 position;

		public Vector3 dir;

		public float t;
	}

	private struct MeshConfig
	{
		public string Path;

		public bool AlphaFade;

		public bool ClipFade;

		public bool IsSiwaTakeOff;
	}

	public BoneMappingConfig boneMappingConfig;

	[SerializeField]
	public List<BonePositionMapperData> datas = new List<BonePositionMapperData>();

	[NonSerialized]
	private Dictionary<HomeDormRoleStockingsController.E_HomeDormRoleStockingsType, BonePositionMapperData> m_dataDic = new Dictionary<HomeDormRoleStockingsController.E_HomeDormRoleStockingsType, BonePositionMapperData>();

	public bool IsFollowingEnable = true;

	private StockingMatData[] _stockingMatDatas = new StockingMatData[2];

	private SkinnedMeshRenderer[] _skinnedMeshRenderers = new SkinnedMeshRenderer[4];

	private MaterialPropertyBlock _props;

	private static readonly MeshConfig[] MeshConfigs = new MeshConfig[4]
	{
		new MeshConfig
		{
			Path = "mesh_cloth",
			AlphaFade = false,
			ClipFade = false,
			IsSiwaTakeOff = true
		},
		new MeshConfig
		{
			Path = "mesh_clothstock01",
			AlphaFade = false,
			ClipFade = true,
			IsSiwaTakeOff = true
		},
		new MeshConfig
		{
			Path = "mesh_clothstock02",
			AlphaFade = false,
			ClipFade = true,
			IsSiwaTakeOff = true
		},
		new MeshConfig
		{
			Path = "mesh_clothstock03",
			AlphaFade = true,
			ClipFade = false,
			IsSiwaTakeOff = true
		}
	};

	public bool TryGetMapperData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type, out BonePositionMapperData data)
	{
		return m_dataDic.TryGetValue(type, out data);
	}

	public void GenerateDataFromConfig()
	{
		if (!(boneMappingConfig == null))
		{
			datas.Clear();
			m_dataDic.Clear();
			datas.Add(GenerateMapperData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType.LeftLeg, boneMappingConfig.leftLeg));
			datas.Add(GenerateMapperData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType.RightLeg, boneMappingConfig.rightLeg));
		}
	}

	private BonePositionMapperData GenerateMapperData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type, StockingsLegBoneGroup groupConfig)
	{
		BonePositionMapperData bonePositionMapperData = new BonePositionMapperData();
		bonePositionMapperData.type = type;
		List<BoneData> list = new List<BoneData>(groupConfig.sourceBones.Count);
		List<BoneData> list2 = new List<BoneData>(groupConfig.targetBones.Count);
		foreach (StockingsBoneData sourceBone in groupConfig.sourceBones)
		{
			BoneData boneData = new BoneData();
			boneData.t = sourceBone.t;
			boneData.scale = sourceBone.scale;
			for (int i = 0; i < sourceBone.boneTransforms.Length; i++)
			{
				string text = sourceBone.boneTransforms[i];
				Transform transform = base.transform.Find(text);
				if (transform == null)
				{
					MJLog.LogError("boneTransform not found: {0}", text);
				}
				else
				{
					boneData.boneTransforms[i] = transform;
				}
			}
			list.Add(boneData);
		}
		foreach (StockingsBoneData targetBone in groupConfig.targetBones)
		{
			BoneData boneData2 = new BoneData();
			boneData2.t = targetBone.t;
			boneData2.scale = targetBone.scale;
			for (int j = 0; j < targetBone.boneTransforms.Length; j++)
			{
				string text2 = targetBone.boneTransforms[j];
				Transform transform2 = base.transform.Find(text2);
				if (transform2 == null)
				{
					MJLog.LogError("boneTransform not found: {0}", text2);
				}
				else
				{
					boneData2.boneTransforms[j] = transform2;
				}
			}
			list2.Add(boneData2);
		}
		for (int k = 0; k < groupConfig.secBones.Length; k++)
		{
			string text3 = groupConfig.secBones[k];
			Transform transform3 = base.transform.Find(text3);
			if (transform3 == null)
			{
				MJLog.LogError("boneTransform not found: {0}", text3);
			}
			else
			{
				bonePositionMapperData.secBones[k] = transform3;
			}
		}
		bonePositionMapperData.SourceBones = list;
		bonePositionMapperData.TargetBones = list2;
		string[] array = HomeDormRoleStockingsController.HomeDormRoleStockingsData.bonePathMap.get_Item(type);
		bonePositionMapperData.HipPoint = base.transform.Find(array[0]);
		bonePositionMapperData.KneePoint = base.transform.Find(array[1]);
		bonePositionMapperData.AnklePoint = base.transform.Find(array[2]);
		return bonePositionMapperData;
	}

	private void Start()
	{
		if (datas.Count == 0)
		{
			GenerateDataFromConfig();
		}
		foreach (BonePositionMapperData data in datas)
		{
			data.Initialize(boneMappingConfig);
			m_dataDic.set_Item(data.type, data);
		}
		if (_props == null)
		{
			_props = new MaterialPropertyBlock();
		}
		for (int i = 0; i < MeshConfigs.Length; i++)
		{
			MeshConfig meshConfig = MeshConfigs[i];
			Transform transform = base.transform.Find(meshConfig.Path);
			if (!(transform == null))
			{
				SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
				_skinnedMeshRenderers[i] = component;
				if (Application.isPlaying)
				{
					CoreUtils.SetKeyword(component.material, "_SIWA_TAKEOFF_ON", meshConfig.IsSiwaTakeOff);
				}
				else
				{
					CoreUtils.SetKeyword(component.sharedMaterial, "_SIWA_TAKEOFF_ON", meshConfig.IsSiwaTakeOff);
				}
			}
		}
	}

	private void Update()
	{
		if (datas.Count == 0 || datas.get_Item(0).HipPoint == null)
		{
			return;
		}
		UpdateStockingData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType.LeftLeg);
		UpdateStockingData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType.RightLeg);
		if (_props == null)
		{
			_props = new MaterialPropertyBlock();
		}
		float num = Mathf.Clamp01((datas.get_Item(0).animationValue - 1f) * 10f);
		float num2 = Mathf.Clamp01((datas.get_Item(1).animationValue - 1f) * 10f);
		for (int i = 0; i < _skinnedMeshRenderers.Length; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = _skinnedMeshRenderers[i];
			if (skinnedMeshRenderer == null)
			{
				continue;
			}
			MeshConfig meshConfig = MeshConfigs[i];
			skinnedMeshRenderer.AZGetPropertyBlock("siwa", _props);
			if (meshConfig.AlphaFade)
			{
				if (datas.get_Item(0).animationValue == 0f && datas.get_Item(1).animationValue == 0f)
				{
					_props.SetFloat("_SiwaTakeOffAlphaFade", 0f);
				}
				else
				{
					_props.SetFloat("_SiwaTakeOffAlphaFade", 1f);
				}
			}
			if (meshConfig.ClipFade)
			{
				if (num > 0f || num2 > 0f)
				{
					_props.SetFloat("_SiwaTakeOffClipFade", 1f);
				}
				else
				{
					_props.SetFloat("_SiwaTakeOffClipFade", 0f);
				}
			}
			_props.SetVector("_SiwaPosition", new Vector4(_stockingMatDatas[0].t, _stockingMatDatas[1].t, 1f - num, 1f - num2));
			_props.SetVector("_LeftHipPoint", datas.get_Item(0).HipPoint.position);
			_props.SetVector("_LeftKneePoint", datas.get_Item(0).KneePoint.position);
			_props.SetVector("_LeftAnklePoint", datas.get_Item(0).AnklePoint.position);
			_props.SetVector("_RightHipPoint", datas.get_Item(1).HipPoint.position);
			_props.SetVector("_RightKneePoint", datas.get_Item(1).KneePoint.position);
			_props.SetVector("_RightAnklePoint", datas.get_Item(1).AnklePoint.position);
			skinnedMeshRenderer.AZSetPropertyBlock("siwa", _props);
		}
	}

	private void LateUpdate()
	{
		if (!IsFollowingEnable)
		{
			return;
		}
		foreach (BonePositionMapperData data2 in datas)
		{
			float num = Mathf.Clamp01(data2.animationValue);
			bool flag = data2.TryGetSourceBoneData(num, out var data);
			Transform[] array = (flag ? data.boneTransforms : null);
			if (flag)
			{
				for (int i = 0; i < 4; i++)
				{
					data2.secBones[i].localPosition = data.boneTransforms[i].localPosition;
					data2.secBones[i].localRotation = data.boneTransforms[i].localRotation;
				}
			}
			for (int j = 0; j < data2.SourceBones.Count; j++)
			{
				BoneData boneData = data2.SourceBones.get_Item(j);
				BoneData boneData2 = data2.TargetBones.get_Item(j);
				float t = boneData.t;
				Transform[] boneTransforms = boneData.boneTransforms;
				Transform[] boneTransforms2 = boneData2.boneTransforms;
				if (boneTransforms2 == null)
				{
					continue;
				}
				if (t >= num)
				{
					for (int k = 0; k < 4; k++)
					{
						if (boneTransforms[k] != null && boneTransforms2[k] != null)
						{
							boneTransforms2[k].localPosition = boneTransforms[k].localPosition;
							boneTransforms2[k].localRotation = boneTransforms[k].localRotation;
							boneTransforms2[k].localScale = boneTransforms[k].localScale;
						}
					}
					continue;
				}
				if (flag)
				{
					for (int l = 0; l < 4; l++)
					{
						if (boneTransforms[l] != null && boneTransforms2[l] != null && l < array.Length && array[l] != null)
						{
							boneTransforms2[l].localPosition = array[l].localPosition;
							boneTransforms2[l].localRotation = array[l].localRotation;
							boneTransforms2[l].localScale = boneData2.scale;
						}
					}
					continue;
				}
				for (int m = 0; m < 4; m++)
				{
					if (boneTransforms[m] != null && boneTransforms2[m] != null)
					{
						boneTransforms2[m].localPosition = boneTransforms[m].localPosition;
						boneTransforms2[m].localRotation = boneTransforms[m].localRotation;
						boneTransforms2[m].localScale = boneTransforms[m].localScale;
					}
				}
			}
		}
	}

	private void UpdateStockingData(HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type)
	{
		BonePositionMapperData bonePositionMapperData = datas.get_Item((int)type);
		StockingMatData stockingMatData = _stockingMatDatas[(int)type];
		int num = 0;
		stockingMatData.position = Vector4.zero;
		stockingMatData.dir = Vector4.zero;
		Transform[] secBones = bonePositionMapperData.secBones;
		foreach (Transform transform in secBones)
		{
			if (transform != null)
			{
				stockingMatData.position += transform.transform.position;
				stockingMatData.dir += transform.transform.right;
				num++;
			}
		}
		stockingMatData.position /= (float)num;
		stockingMatData.dir = stockingMatData.dir.normalized;
		stockingMatData.t = CalculateLegParameter(bonePositionMapperData.HipPoint.position, bonePositionMapperData.KneePoint.position, bonePositionMapperData.AnklePoint.position, stockingMatData.position);
		_stockingMatDatas[(int)type] = stockingMatData;
	}

	public static Vector4 ClosestPointOnLineSegment(Vector3 start, Vector3 end, Vector3 pointPos)
	{
		Vector3 vector = end - start;
		Vector3 lhs = pointPos - start;
		float magnitude = vector.magnitude;
		if (magnitude < Mathf.Epsilon)
		{
			return new Vector4(0f, 0f, 0f, 0f);
		}
		Vector3 rhs = vector / magnitude;
		float num = Vector3.Dot(lhs, rhs);
		if (num <= 0f)
		{
			return new Vector4(rhs.x, rhs.y, rhs.z, 0f);
		}
		if (num >= magnitude)
		{
			return new Vector4(rhs.x, rhs.y, rhs.z, magnitude);
		}
		return new Vector4(rhs.x, rhs.y, rhs.z, num);
	}

	public static float CalculateLegParameter(Vector3 hipPoint, Vector3 kneePoint, Vector3 anklePoint, Vector3 pointPos)
	{
		Vector3 vector = hipPoint - kneePoint;
		Vector3 lhs = kneePoint - anklePoint;
		Vector3 vector2 = hipPoint - anklePoint;
		Vector3 lhs2 = pointPos - anklePoint;
		float magnitude = vector.magnitude;
		float magnitude2 = lhs.magnitude;
		float num = magnitude + magnitude2;
		Vector3 normalized = vector2.normalized;
		float num2 = Vector3.Dot(lhs, normalized);
		if (Vector3.Dot(lhs2, normalized) <= num2)
		{
			return ClosestPointOnLineSegment(anklePoint, kneePoint, pointPos).w / num;
		}
		return (ClosestPointOnLineSegment(kneePoint, hipPoint, pointPos).w + magnitude2) / num;
	}
}
