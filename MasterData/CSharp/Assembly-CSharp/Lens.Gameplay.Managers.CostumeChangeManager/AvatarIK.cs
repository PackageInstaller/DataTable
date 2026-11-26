using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using RootMotion.FinalIK;
using Runtime;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class AvatarIK
{
	private PartIKConfig m_ikConfig;

	private AssetOperation m_ikConfigHandle;

	private GrounderIK m_grounderIK;

	public Func<int, Transform> getBoneHandler;

	private static bool s_IKOverride = true;

	private const int IKOnlyMask = 16777216;

	private readonly RaycastHit[] kColliderHits = new RaycastHit[10];

	public void UpdateIKConfig(string partName, GameObject root, bool isSync, int assetLoadPriority)
	{
		if (!m_grounderIK)
		{
			if (!root.TryGetComponent<GrounderIK>(out m_grounderIK))
			{
				return;
			}
			m_grounderIK.solver.Raycast = RaycastOverride;
		}
		if ((bool)m_ikConfig)
		{
			UpdateIKConfig(m_ikConfig);
			return;
		}
		string address = "Assets/ResourcesAssets/Character/IKConfig/ast_ik_" + partName + ".asset";
		if (!AssetManager.Instance.HasAsset(address))
		{
			return;
		}
		if (!m_ikConfigHandle.IsValid)
		{
			if (isSync)
			{
				m_ikConfigHandle = AssetManager.Instance.LoadAssetSync<PartIKConfig>(address, EAssetOperationModule.Battle);
				LoadCompletedPartIKConfig(m_ikConfigHandle);
			}
			else
			{
				m_ikConfigHandle = AssetManager.Instance.LoadAssetAsync<PartIKConfig>(address, EAssetOperationModule.Battle, LoadCompletedPartIKConfig, (LoadPriority)assetLoadPriority);
			}
		}
		else
		{
			LoadCompletedPartIKConfig(m_ikConfigHandle);
		}
	}

	public void UpdateIKConfig()
	{
		if ((bool)m_ikConfig)
		{
			UpdateIKConfig(m_ikConfig);
		}
	}

	private void LoadCompletedPartIKConfig(AssetOperation handle)
	{
		if (handle.IsDone)
		{
			UpdateIKConfig(handle.GetAsset<PartIKConfig>());
		}
	}

	private void UpdateIKConfig(PartIKConfig ikConfig)
	{
		if ((bool)m_grounderIK)
		{
			Apply(ikConfig, m_grounderIK, getBoneHandler);
		}
	}

	public static bool Apply(PartIKConfig config, GrounderIK grounder, Func<int, Transform> resolveBone)
	{
		if (!grounder)
		{
			return false;
		}
		if (!config)
		{
			grounder.leftClothChains.Clear();
			grounder.rightClothChains.Clear();
			grounder.middleClothChains.Clear();
			grounder.activeClothConstraint = false;
			grounder.SetClothWeightTarget(0f);
			return false;
		}
		ApplyTuning(config, grounder);
		bool flag = SetClothChainList(config.lEffectChains, grounder.leftClothChains, resolveBone, required: true);
		bool flag2 = SetClothChainList(config.rEffectChains, grounder.rightClothChains, resolveBone, required: true);
		SetClothChainList(config.mEffectChains, grounder.middleClothChains, resolveBone, required: false);
		bool flag3 = (grounder.activeClothConstraint = flag & flag2);
		if (flag3)
		{
			grounder.SetClothWeightTarget(1f);
		}
		else
		{
			grounder.SetClothWeightTarget(0f);
		}
		return flag3;
	}

	public static void ApplyTuning(PartIKConfig config, GrounderIK grounder)
	{
		if ((bool)config && (bool)grounder)
		{
			grounder.clothBendInfluence = config.clothBendInfluence;
			grounder.clothPitchDeadZone = config.clothPitchDeadZone;
			grounder.leftPostIkToClothScale = config.leftPostIkToClothScale;
			grounder.rightPostIkToClothScale = config.rightPostIkToClothScale;
			grounder.clothWeightFadeSpeed = ((config.clothWeightFadeSpeed > 0f) ? config.clothWeightFadeSpeed : 5f);
			grounder.middleBlendPower = ((config.middleBlendPower > 0f) ? config.middleBlendPower : 1f);
		}
	}

	private static bool SetClothChainList(PartIKConfig.ClothChainInfo[] chainInfos, List<GrounderIK.ClothBoneChain> list, Func<int, Transform> resolveBone, bool required)
	{
		list.Clear();
		if (chainInfos == null)
		{
			return !required;
		}
		foreach (PartIKConfig.ClothChainInfo clothChainInfo in chainInfos)
		{
			if (clothChainInfo?.bones == null || clothChainInfo.bones.Length == 0)
			{
				return false;
			}
			GrounderIK.ClothBoneChain clothBoneChain = new GrounderIK.ClothBoneChain();
			for (int j = 0; j < clothChainInfo.bones.Length; j++)
			{
				PartIKConfig.IKEffectBoneInfo iKEffectBoneInfo = clothChainInfo.bones[j];
				Transform transform = resolveBone?.Invoke(iKEffectBoneInfo.boneHash);
				if (!transform)
				{
					return false;
				}
				clothBoneChain.bones.Add(new GrounderIK.TransformWithFloat
				{
					transform = transform,
					angleOffsetEuler = iKEffectBoneInfo.angleOffsetEuler,
					segInfluence = iKEffectBoneInfo.segInfluence,
					preFrameEuler = Vector3.zero,
					appliedClothOffsetEuler = Vector3.zero
				});
			}
			list.Add(clothBoneChain);
		}
		return true;
	}

	public void Dispose(bool useForceUnload = false)
	{
		if (useForceUnload)
		{
			m_ikConfigHandle.Dispose(AssetManager.forceDisposeDelay);
		}
		else
		{
			m_ikConfigHandle.Dispose();
		}
		UpdateIKConfig(null);
	}

	[ConsoleCommandRuntime("g_character_ik_override", "切换角色的IK覆盖模式", "")]
	private static void IKOverrideSwitch()
	{
		s_IKOverride = !s_IKOverride;
	}

	public bool RaycastOverride(Vector3 origin, Vector3 direction, out RaycastHit nearestHit, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
	{
		Ray ray = new Ray(origin, direction);
		int layerMask2 = layerMask | 0x1000000;
		int num = Physics.RaycastNonAlloc(ray, kColliderHits, maxDistance, layerMask2, queryTriggerInteraction);
		nearestHit = default;
		if (num == 0)
		{
			return false;
		}
		if (s_IKOverride)
		{
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = kColliderHits[i];
				if ((bool)raycastHit.collider && raycastHit.collider.gameObject.layer == 24 && (!nearestHit.collider || raycastHit.distance < nearestHit.distance))
				{
					nearestHit = raycastHit;
				}
			}
		}
		if (!nearestHit.collider)
		{
			for (int j = 0; j < num; j++)
			{
				RaycastHit raycastHit2 = kColliderHits[j];
				if ((bool)raycastHit2.collider && (!nearestHit.collider || raycastHit2.distance < nearestHit.distance))
				{
					nearestHit = raycastHit2;
				}
			}
			return nearestHit.collider != null;
		}
		for (int k = 0; k < num; k++)
		{
			RaycastHit raycastHit3 = kColliderHits[k];
			if ((bool)raycastHit3.collider && !(raycastHit3.distance >= nearestHit.distance))
			{
				CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent(raycastHit3.collider);
				if (soundTagComponent != null && (soundTagComponent.isTerrain || (soundTagComponent.colliderType & EColliderDefinitionType.Terrain) != 0))
				{
					nearestHit = raycastHit3;
				}
			}
		}
		return nearestHit.collider != null;
	}
}
