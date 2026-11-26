using System;
using System.Collections.Generic;
using System.IO;
using Lens.Framework.Animancer;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Tools.CustomBoneEffect;
using Lens.Gameplay.Tools.MagicaCloth;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class WardrobeRootMono : BaseRootMono
{
	public string modelGuid;

	public string partName;

	public string raceName;

	public string partType;

	public GameObject model;

	[HideInInspector]
	public ConfigAnimancerComponent animancer;

	[HideInInspector]
	[NonReorderable]
	public ExportEffectData.TranNode rootNodes = new ExportEffectData.TranNode();

	[HideInInspector]
	[NonReorderable]
	public CustomDictionary<int, ExportEffectData.TranNode> nodeDicts = new CustomDictionary<int, ExportEffectData.TranNode>();

	[HideInInspector]
	public CustomDictionary<int, Lens.Gameplay.Tools.MagicaCloth.ColliderComponent> colliders = new CustomDictionary<int, Lens.Gameplay.Tools.MagicaCloth.ColliderComponent>();

	public static string magicaClothBasePath = "Assets/ResourcesAssets/Character/MagicaCloth";

	[HideInInspector]
	public CustomDictionary<int, MagicaCloth2.ColliderComponent> magica2Colliders = new CustomDictionary<int, MagicaCloth2.ColliderComponent>();

	public static string magicaCloth2BasePath = "Assets/ResourcesAssets/Character/MagicaCloth2";

	public void UpdateModel(string raceName, string partName, string wardrobeType, GameObject modelPrefab, bool isMagica2 = true)
	{
	}

	protected Transform FindTran(string tranName, Transform parent)
	{
		if (parent.name == tranName)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindTran(tranName, parent.GetChild(i));
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public void ClearWardrobe()
	{
		partName = "";
		partType = "";
		rootNodes = null;
		nodeDicts.Clear();
		if (!model.IsNull())
		{
			UnityEngine.Object.DestroyImmediate(model);
		}
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			UnityEngine.Object.DestroyImmediate(transform.GetChild(num).gameObject);
		}
		model = null;
		animancer = null;
	}

	public void PlayClip(AnimationClip[] clip, AnimationClip offsetClip, Action action)
	{
		StopAllAni();
		if (animancer.IsNull())
		{
			return;
		}
		animancer.Layers.Capacity = clip.Length + 1;
		int offsetLayerIndex = clip.Length;
		for (int i = 0; i < clip.Length; i++)
		{
			AnimancerState orCreate = animancer.States.GetOrCreate(clip[i]);
			orCreate.LayerIndex = i;
			orCreate.Weight = 1f;
			orCreate.NormalizedTime = 0f;
			animancer.Layers.get_Item(i).Play(orCreate);
			if (orCreate.IsLooping)
			{
				continue;
			}
			int index = i;
			orCreate.Events.endEvent.callback = () =>
			{
				animancer.Layers.get_Item(index).Stop();
				animancer.Layers.get_Item(index).DestroyStates();
				if (index == 0)
				{
					animancer.Layers.get_Item(offsetLayerIndex).Stop();
					animancer.Layers.get_Item(offsetLayerIndex).DestroyStates();
					action?.Invoke();
				}
			};
		}
		if (offsetClip != null)
		{
			AnimancerState orCreate2 = animancer.States.GetOrCreate(offsetClip);
			orCreate2.LayerIndex = offsetLayerIndex;
			orCreate2.Weight = 1f;
			orCreate2.NormalizedTime = 0f;
			animancer.Layers.get_Item(offsetLayerIndex).IsAdditive = true;
			animancer.Layers.get_Item(offsetLayerIndex).Play(orCreate2);
		}
	}

	public void StopAllAni()
	{
		if (!animancer.IsNull())
		{
			for (int num = animancer.Layers.Count - 1; num >= 0; num--)
			{
				animancer.Layers.get_Item(num).Stop();
				animancer.Layers.get_Item(num).DestroyStates();
			}
		}
	}

	public override void UpdateMagicBoneCloth(BoneClothComponentAsset data)
	{
		GameObject gameObject = new GameObject(data.nodeName);
		int num = 0;
		if (num < transform.childCount)
		{
			gameObject.transform.SetParent(transform.GetChild(num));
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
		}
		MagicaBoneCloth orAddComponent = gameObject.GetOrAddComponent<MagicaBoneCloth>();
		orAddComponent.ClothData = data.clothData;
		orAddComponent.MeshData = data.meshData;
		orAddComponent.ClothSelection = data.selectionData;
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		if (data.useTranHashList != null)
		{
			for (int i = 0; i < data.useTranHashList.Length; i++)
			{
				foreach (ExportEffectData.TranNode value2 in nodeDicts.Values)
				{
					if (Animator.StringToHash(value2.tran.name) == data.useTranHashList[i])
					{
						list.Add(value2.tran);
						break;
					}
				}
			}
		}
		if (data.rootTranHashList != null)
		{
			for (int j = 0; j < data.rootTranHashList.Length; j++)
			{
				foreach (ExportEffectData.TranNode value3 in nodeDicts.Values)
				{
					if (Animator.StringToHash(value3.tran.name) == data.rootTranHashList[j])
					{
						list2.Add(value3.tran);
						break;
					}
				}
			}
		}
		if (data.worldInfluenceHash != 0)
		{
			foreach (ExportEffectData.TranNode value4 in nodeDicts.Values)
			{
				if (Animator.StringToHash(value4.tran.name) == data.worldInfluenceHash)
				{
					data.clothParams.SetInfluenceTarget(value4.tran);
					break;
				}
			}
		}
		orAddComponent.AddBoneAndTransInfo(list2, list);
		if (data.colliderHashList != null)
		{
			for (int k = 0; k < data.colliderHashList.Length; k++)
			{
				WardrobeRootMono[] wardrobeMonoList = AvatarWindowMonoManager.GetWardrobeMonoList();
				for (int l = 0; l < wardrobeMonoList.Length; l++)
				{
					if (wardrobeMonoList[l].colliders.TryGetValue(data.colliderHashList[k], out var value))
					{
						orAddComponent.TeamData.ColliderList.Add(value);
					}
				}
			}
		}
		orAddComponent.Params = data.clothParams;
		orAddComponent.ClothTarget.Connection = data.connectionMode;
		orAddComponent.ClothTarget.SameSurfaceAngle = data.sameSurfaceAngle;
		orAddComponent.UpdateMode = PhysicsTeam.TeamUpdateMode.Normal;
		orAddComponent.BlendWeight = data.userBlendWeight;
		orAddComponent.magicClothType = data.magicClothType;
		data.clothParams = data.clothParams;
		data.cullingMode = data.cullingMode;
		data.skinningMode = data.skinningMode;
		try
		{
			orAddComponent.CreateVerifyData();
		}
		catch (Exception ex)
		{
			Debug.LogError("配置 UpdateMagicBoneCloth " + orAddComponent.name + " 有问题:" + ex);
		}
	}

	public override void UpdateMagicBoneSpring(BoneSpringComponentAsset data)
	{
		GameObject gameObject = new GameObject(data.nodeName);
		int num = 0;
		if (num < transform.childCount)
		{
			gameObject.transform.SetParent(transform.GetChild(num));
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
		}
		MagicaBoneSpring orAddComponent = gameObject.GetOrAddComponent<MagicaBoneSpring>();
		orAddComponent.ClothData = data.clothData;
		orAddComponent.MeshData = data.meshData;
		orAddComponent.magicClothType = data.magicClothType;
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		if (data.useTranHashList != null)
		{
			for (int i = 0; i < data.useTranHashList.Length; i++)
			{
				foreach (ExportEffectData.TranNode value in nodeDicts.Values)
				{
					if (Animator.StringToHash(value.tran.name) == data.useTranHashList[i])
					{
						list.Add(value.tran);
						break;
					}
				}
			}
		}
		if (data.rootTranHashList != null)
		{
			for (int j = 0; j < data.rootTranHashList.Length; j++)
			{
				foreach (ExportEffectData.TranNode value2 in nodeDicts.Values)
				{
					if (Animator.StringToHash(value2.tran.name) == data.rootTranHashList[j])
					{
						list2.Add(value2.tran);
						break;
					}
				}
			}
		}
		if (data.worldInfluenceHash != 0)
		{
			foreach (ExportEffectData.TranNode value3 in nodeDicts.Values)
			{
				if (Animator.StringToHash(value3.tran.name) == data.worldInfluenceHash)
				{
					data.clothParams.SetInfluenceTarget(value3.tran);
					break;
				}
			}
		}
		orAddComponent.AddBoneAndTransInfo(list2, list);
		orAddComponent.Params = data.clothParams;
		orAddComponent.UpdateMode = data.updateMode;
		orAddComponent.BlendWeight = data.userBlendWeight;
		data.clothParams = data.clothParams;
		data.cullingMode = data.cullingMode;
		try
		{
			orAddComponent.CreateVerifyData();
		}
		catch (Exception ex)
		{
			Debug.LogError("配置 UpdateMagicBoneSpring " + orAddComponent.name + " 有问题:" + ex);
		}
	}

	public override void UpdateCapsuleCollider(CapsuleColliderComponentAsset data)
	{
		GameObject gameObject = new GameObject(data.nodeName);
		for (int i = 0; i < transform.childCount; i++)
		{
			foreach (ExportEffectData.TranNode value in nodeDicts.Values)
			{
				if (Animator.StringToHash(value.tran.name) == data.parentNameHash)
				{
					gameObject.transform.SetParent(value.tran);
					gameObject.transform.localPosition = data.pos;
					gameObject.transform.localRotation = data.qua;
					break;
				}
			}
		}
		Lens.Gameplay.Tools.MagicaCloth.MagicaCapsuleCollider orAddComponent = gameObject.GetOrAddComponent<Lens.Gameplay.Tools.MagicaCloth.MagicaCapsuleCollider>();
		orAddComponent.Center = data.center;
		orAddComponent.AxisMode = data.axis;
		orAddComponent.Length = data.length;
		orAddComponent.StartRadius = data.startRadius;
		orAddComponent.EndRadius = data.endRadius;
		colliders.Add(data.nodeHash, orAddComponent);
	}

	public override void UpdateSphereCollider(SphereColliderComponentAsset data)
	{
		GameObject gameObject = new GameObject(data.nodeName);
		for (int i = 0; i < transform.childCount; i++)
		{
			foreach (ExportEffectData.TranNode value in nodeDicts.Values)
			{
				if (Animator.StringToHash(value.tran.name) == data.parentNameHash)
				{
					gameObject.transform.SetParent(value.tran);
					gameObject.transform.localPosition = data.pos;
					gameObject.transform.localRotation = data.qua;
					break;
				}
			}
		}
		Lens.Gameplay.Tools.MagicaCloth.MagicaSphereCollider orAddComponent = gameObject.GetOrAddComponent<Lens.Gameplay.Tools.MagicaCloth.MagicaSphereCollider>();
		orAddComponent.Center = data.center;
		orAddComponent.Radius = data.radius;
		colliders.Add(data.nodeHash, orAddComponent);
	}

	public override void UpdatePlaneCollider(PlaneColliderComponentAsset data)
	{
		GameObject gameObject = new GameObject(data.nodeName);
		for (int i = 0; i < transform.childCount; i++)
		{
			foreach (ExportEffectData.TranNode value in nodeDicts.Values)
			{
				if (Animator.StringToHash(value.tran.name) == data.parentNameHash)
				{
					gameObject.transform.SetParent(value.tran);
					gameObject.transform.localPosition = data.pos;
					gameObject.transform.localRotation = data.qua;
					break;
				}
			}
		}
		Lens.Gameplay.Tools.MagicaCloth.MagicaPlaneCollider orAddComponent = gameObject.GetOrAddComponent<Lens.Gameplay.Tools.MagicaCloth.MagicaPlaneCollider>();
		orAddComponent.Center = data.center;
		colliders.Add(data.nodeHash, orAddComponent);
	}

	public void HashArrayToTransformNoAlloc(int[] hashList, List<Transform> list)
	{
		this.HashArrayToTransformNoAlloc<Transform>(hashList, list);
	}

	public void HashArrayToTransformNoAlloc<T>(int[] hashList, List<T> list) where T : Component
	{
		if (hashList == null)
		{
			return;
		}
		for (int i = 0; i < hashList.Length; i++)
		{
			foreach (ExportEffectData.TranNode value in nodeDicts.Values)
			{
				if (Animator.StringToHash(value.tran.name) == hashList[i])
				{
					list.Add(value.tran.GetComponent<T>());
					break;
				}
			}
		}
	}

	public Transform HashToTransform(int hash)
	{
		if (hash == 0)
		{
			return null;
		}
		foreach (ExportEffectData.TranNode value in nodeDicts.Values)
		{
			if (Animator.StringToHash(value.tran.name) == hash)
			{
				return value.tran.transform;
			}
		}
		return null;
	}

	public override MagicaClothAsset GetMagicaClothAsset()
	{
		Path.Combine(magicaClothBasePath, "ast_" + raceName + "_" + partName + ".asset");
		return null;
	}

	public override void UpdateMagicClothComponent(MagicaCloth2ComponentAsset data)
	{
		GameObject gameObject = new GameObject(data.nodeName);
		int num = 0;
		if (num < transform.childCount)
		{
			gameObject.transform.Reset(transform.GetChild(num));
		}
		MagicaCloth2Utility.AssembleMagicaCloth2Component(gameObject, data, HashToTransform, GetHashCollider);
	}

	public MagicaCloth2.ColliderComponent GetHashCollider(int hash)
	{
		WardrobeRootMono[] wardrobeMonoList = AvatarWindowMonoManager.GetWardrobeMonoList();
		for (int i = 0; i < wardrobeMonoList.Length; i++)
		{
			if (wardrobeMonoList[i].magica2Colliders.TryGetValue(hash, out var value))
			{
				return value;
			}
		}
		return null;
	}

	public override void UpdateCapsuleCollider(MagicaCloth2CapsuleColliderAsset data)
	{
		MagicaCloth2.MagicaCapsuleCollider magicaCapsuleCollider = MagicaCloth2Utility.AssembleCapsuleCollider(new GameObject(data.nodeName), data, HashToTransform);
		if ((bool)magicaCapsuleCollider)
		{
			magica2Colliders.Add(data.nodeHash, magicaCapsuleCollider);
		}
	}

	public override void UpdateSphereCollider(MagicaCloth2SphereColliderAsset data)
	{
		MagicaCloth2.MagicaSphereCollider magicaSphereCollider = MagicaCloth2Utility.AssembleSphereCollider(new GameObject(data.nodeName), data, HashToTransform);
		if ((bool)magicaSphereCollider)
		{
			magica2Colliders.Add(data.nodeHash, magicaSphereCollider);
		}
	}

	public override void UpdatePlaneCollider(MagicaCloth2PlaneColliderAsset data)
	{
		MagicaCloth2.MagicaPlaneCollider magicaPlaneCollider = MagicaCloth2Utility.AssemblePlaneCollider(new GameObject(data.nodeName), data, HashToTransform);
		if ((bool)magicaPlaneCollider)
		{
			magica2Colliders.Add(data.nodeHash, magicaPlaneCollider);
		}
	}

	public override MagicaCloth2Asset GetMagicaCloth2Asset()
	{
		Path.Combine(magicaCloth2BasePath, "ast_" + raceName + "_" + partName + ".asset");
		return null;
	}
}
