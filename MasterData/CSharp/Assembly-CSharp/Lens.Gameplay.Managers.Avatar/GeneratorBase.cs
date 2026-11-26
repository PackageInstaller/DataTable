using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class GeneratorBase : MonoBehaviour
{
	public enum FitMethod
	{
		DecreaseResolution,
		BestFitSquare
	}

	public class AnimatorState
	{
		public bool wasCopied;

		public bool FreezeTime;

		private bool wasInitialized;

		private int[] stateHashes = new int[0];

		private float[] stateTimes = new float[0];

		private AnimatorControllerParameter[] parameters;

		private Dictionary<int, float> layerWeights = new Dictionary<int, float>();

		public void SaveAnimatorState(Animator animator, AvatarData avatarData)
		{
			if (animator == null)
			{
				wasCopied = false;
				return;
			}
			avatarData.FireAnimatorStateSavedEvent();
			if (animator.runtimeAnimatorController == null)
			{
				return;
			}
			int num = 0;
			if (animator.isInitialized)
			{
				num = animator.layerCount;
			}
			stateHashes = new int[num];
			stateTimes = new float[num];
			if (animator.isInitialized)
			{
				parameters = new AnimatorControllerParameter[animator.parameterCount];
				Array.Copy(animator.parameters, parameters, animator.parameterCount);
				AnimatorControllerParameter[] array = parameters;
				foreach (AnimatorControllerParameter animatorControllerParameter in array)
				{
					switch (animatorControllerParameter.type)
					{
					case AnimatorControllerParameterType.Bool:
						animatorControllerParameter.defaultBool = animator.GetBool(animatorControllerParameter.nameHash);
						break;
					case AnimatorControllerParameterType.Float:
						animatorControllerParameter.defaultFloat = animator.GetFloat(animatorControllerParameter.nameHash);
						break;
					case AnimatorControllerParameterType.Int:
						animatorControllerParameter.defaultInt = animator.GetInteger(animatorControllerParameter.nameHash);
						break;
					}
				}
			}
			layerWeights.Clear();
			for (int j = 0; j < num; j++)
			{
				AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(j);
				stateHashes[j] = currentAnimatorStateInfo.fullPathHash;
				float b = currentAnimatorStateInfo.normalizedTime + Time.deltaTime / currentAnimatorStateInfo.length;
				stateTimes[j] = Mathf.Max(0f, b);
				layerWeights.Add(j, animator.GetLayerWeight(j));
			}
			wasCopied = true;
		}

		public void RestoreAnimatorState(Animator animator, AvatarData avatarData)
		{
			if (!wasCopied || !animator)
			{
				return;
			}
			if (animator.layerCount == stateHashes.Length)
			{
				for (int i = 0; i < animator.layerCount; i++)
				{
					animator.Play(stateHashes[i], i, stateTimes[i]);
					if (i < layerWeights.Count)
					{
						animator.SetLayerWeight(i, layerWeights.get_Item(i));
					}
				}
			}
			if (parameters != null)
			{
				AnimatorControllerParameter[] array = parameters;
				foreach (AnimatorControllerParameter animatorControllerParameter in array)
				{
					if (!animator.IsParameterControlledByCurve(animatorControllerParameter.nameHash))
					{
						switch (animatorControllerParameter.type)
						{
						case AnimatorControllerParameterType.Bool:
							animator.SetBool(animatorControllerParameter.nameHash, animatorControllerParameter.defaultBool);
							break;
						case AnimatorControllerParameterType.Float:
							animator.SetFloat(animatorControllerParameter.nameHash, animatorControllerParameter.defaultFloat);
							break;
						case AnimatorControllerParameterType.Int:
							animator.SetInteger(animatorControllerParameter.nameHash, animatorControllerParameter.defaultInt);
							break;
						}
					}
				}
			}
			if (!animator.gameObject.activeInHierarchy)
			{
				return;
			}
			avatarData.FireAnimatorStateRestoredEvent();
			if (animator.isInitialized)
			{
				if (animator.enabled)
				{
					animator.Update(Time.deltaTime);
				}
				else
				{
					animator.Update(0f);
				}
			}
		}
	}

	public bool fitAtlas;

	[HideInInspector]
	public TextureMerge textureMerge;

	[Tooltip("Convert this to a normal texture.")]
	public bool convertRenderTexture;

	[Tooltip("Create Mipmaps for the generated texture. Checking this is a good idea.")]
	public bool convertMipMaps;

	[Tooltip("Initial size of the texture atlas (square)")]
	public int atlasResolution;

	[Tooltip("In Editor Initial size of the texture atlas (square)")]
	public int editorAtlasResolution = 1024;

	[Tooltip("How the textures are fit in the atlas if they are too large to fit normally")]
	public FitMethod AtlasOverflowFitMethod;

	[Tooltip("The percentage to shrink the textures if using DecreaseResolution fit method")]
	[Range(0.1f, 0.9f)]
	public float FitPercentageDecrease = 0.5f;

	[Tooltip("When true, the rescaled textures will use a higher mipmap when being downsampled. This will result in a more detailed texture.")]
	public bool SharperFitTextures = true;

	[Tooltip("The default overlay to display if a slot has meshData and no overlays assigned")]
	public OverlayDataAsset defaultOverlayAsset;

	[Tooltip("UMA will ignore items with this tag when rebuilding the skeleton.")]
	public string ignoreTag = "UMAIgnore";

	[NonSerialized]
	public bool FreezeTime;

	public bool SaveAndRestoreIgnoredItems;

	protected OverlayData _defaultOverlayData;

	public static HashSet<int> CreatedAvatars = new HashSet<int>();

	private static List<SkeletonBone> newBones = new List<SkeletonBone>();

	public OverlayData defaultOverlaydata => _defaultOverlayData;

	public abstract bool updatePending(AvatarData avatarToCheck);

	public abstract bool updateProcessing(AvatarData avatarToCheck);

	public abstract void remove(AvatarData avatarToRemove);

	public abstract void addDirty(AvatarData avatarToAdd);

	public abstract bool IsIdle();

	public abstract int QueueSize();

	public abstract void Work();

	public static GeneratorBase FindInstance()
	{
		GameObject gameObject = GameObject.Find("Generator");
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<GeneratorBase>();
	}

	public virtual void UpdateAvatar(AvatarData avatarData)
	{
		if (!avatarData)
		{
			return;
		}
		Transform transform = avatarData.transform;
		_ = transform.parent;
		Quaternion localRotation = transform.localRotation;
		Vector3 localPosition = transform.localPosition;
		Animator animator = avatarData.animator;
		transform.localRotation = Quaternion.identity;
		transform.localPosition = Vector3.zero;
		if (animator == null)
		{
			animator = avatarData.gameObject.GetComponent<Animator>();
			if (animator == null)
			{
				animator = avatarData.gameObject.AddComponent<Animator>();
			}
			SetAvatar(avatarData, animator);
			animator.runtimeAnimatorController = avatarData.animationController;
			avatarData.animator = animator;
			transform.localRotation = localRotation;
			transform.localPosition = localPosition;
			return;
		}
		AnimatorState animatorState = new AnimatorState();
		animatorState.SaveAnimatorState(animator, avatarData);
		if (!avatarData.KeepAvatar || animator.avatar == null)
		{
			AvatarUtils.DestroyAvatar(animator.avatar);
			SetAvatar(avatarData, animator);
		}
		transform.localRotation = localRotation;
		transform.localPosition = localPosition;
		if (animator.runtimeAnimatorController != null)
		{
			animatorState.RestoreAnimatorState(animator, avatarData);
		}
		if (avatarData.KeepAvatar)
		{
			animator.Rebind();
		}
	}

	public static void SetAvatar(AvatarData avatarData, Animator animator)
	{
		TPose tPose = avatarData.umaRecipe.raceData.TPose;
		switch (avatarData.umaRecipe.raceData.avatarTarget)
		{
		case RaceData.AvatarTarget.Humanoid:
			tPose.DeSerialize();
			animator.avatar = CreateAvatar(avatarData, tPose);
			break;
		case RaceData.AvatarTarget.Generic:
			animator.avatar = CreateGenericAvatar(avatarData);
			break;
		}
	}

	public static void DebugLogHumanAvatar(GameObject root, HumanDescription description)
	{
		if (Debug.isDebugBuild)
		{
			Debug.Log("***", root);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SkeletonBone[] skeleton = description.skeleton;
		for (int i = 0; i < skeleton.Length; i++)
		{
			SkeletonBone skeletonBone = skeleton[i];
			_ = Debug.isDebugBuild;
			dictionary.set_Item(skeletonBone.name, skeletonBone.name);
		}
		_ = Debug.isDebugBuild;
		HumanBone[] human = description.human;
		foreach (HumanBone humanBone in human)
		{
			if (dictionary.TryGetValue(humanBone.boneName, out var _))
			{
				if (!Debug.isDebugBuild)
				{
				}
			}
			else
			{
				_ = Debug.isDebugBuild;
			}
		}
		_ = Debug.isDebugBuild;
	}

	public static UnityEngine.Avatar CreateAvatar(AvatarData avatarData, TPose pose)
	{
		pose.DeSerialize();
		HumanDescription humanDescription = CreateHumanDescription(avatarData, pose);
		UnityEngine.Avatar avatar = AvatarBuilder.BuildHumanAvatar(avatarData.gameObject, humanDescription);
		CreatedAvatars.Add(avatar.GetInstanceID());
		avatar.name = avatarData.name;
		return avatar;
	}

	public static UnityEngine.Avatar CreateGenericAvatar(AvatarData avatarData)
	{
		UnityEngine.Avatar avatar = AvatarBuilder.BuildGenericAvatar(avatarData.gameObject, avatarData.umaRecipe.GetRace().genericRootMotionTransformName);
		avatar.name = avatarData.name;
		CreatedAvatars.Add(avatar.GetInstanceID());
		return avatar;
	}

	public static HumanDescription CreateHumanDescription(AvatarData avatarData, TPose pose)
	{
		HumanDescription result = new HumanDescription
		{
			armStretch = ((pose.armStretch == 0f) ? 0.05f : pose.armStretch),
			legStretch = ((pose.legStretch == 0f) ? 0.05f : pose.legStretch),
			feetSpacing = pose.feetSpacing,
			lowerArmTwist = ((pose.lowerArmTwist == 0f) ? 0.5f : pose.lowerArmTwist),
			lowerLegTwist = ((pose.lowerLegTwist == 0f) ? 0.5f : pose.lowerLegTwist),
			upperArmTwist = ((pose.upperArmTwist == 0f) ? 0.5f : pose.upperArmTwist),
			upperLegTwist = ((pose.upperLegTwist == 0f) ? 0.5f : pose.upperLegTwist),
			skeleton = pose.boneInfo,
			human = pose.humanInfo
		};
		SkeletonModifier(avatarData, ref result.skeleton, result.human);
		return result;
	}

	private void ModifySkeletonBone(ref SkeletonBone bone, Transform trans)
	{
		bone.position = trans.localPosition;
		bone.rotation = trans.localRotation;
		bone.scale = trans.localScale;
	}

	private static void SkeletonModifier(AvatarData avatarData, ref SkeletonBone[] bones, HumanBone[] human)
	{
		int i = 0;
		newBones.Clear();
		for (; !avatarData.skeleton.HasBone(AvatarUtils.StringToHash(bones[i].name)); i++)
		{
		}
		if (i > 0)
		{
			Transform transform = avatarData.transform;
			SkeletonBone item = bones[i - 2];
			item.position = transform.localPosition;
			item.rotation = transform.localRotation;
			item.scale = transform.localScale;
			item.name = transform.name;
			newBones.Add(item);
			Transform transform2 = avatarData.umaRoot.transform;
			item = bones[i - 1];
			item.position = transform2.localPosition;
			item.rotation = transform2.localRotation;
			item.scale = transform2.localScale;
			item.name = transform2.name;
			newBones.Add(item);
		}
		for (int j = i; j < bones.Length; j++)
		{
			SkeletonBone item2 = bones[j];
			int nameHash = AvatarUtils.StringToHash(item2.name);
			GameObject boneGameObject = avatarData.skeleton.GetBoneGameObject(nameHash);
			if (boneGameObject != null)
			{
				item2.position = boneGameObject.transform.localPosition;
				item2.scale = boneGameObject.transform.localScale;
				item2.rotation = avatarData.skeleton.GetTPoseCorrectedRotation(nameHash, item2.rotation);
				newBones.Add(item2);
			}
		}
		bones = newBones.ToArray();
	}
}
