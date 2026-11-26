using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class AttachEffectPlayable : PlayableBehaviour
{
	public class AttachInfo
	{
		public Transform effect;

		public string attachNodePath;

		public Transform attachNode;

		public Vector3 attachPosition = Vector3.zero;

		public Vector3 attachRotation = Vector3.zero;

		public Vector3 attachScale = Vector3.one;

		public bool isDynamicEffect;

		public List<DynamicEffectConfig> weaponSkinConfigs;

		public EffectPool.EffectHandleRef dynamicEffectHandleRef;

		public Transform dynamicEffectTransform;

		public string currentDynamicPath;

		public Transform originalEffect;

		public string pendingEffectPath;
	}

	public Transform timelineRoot;

	public Transform unitParent;

	public Transform effectParent;

	public List<AttachInfo> attachInfos;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		AttachEffects();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		RestoreEffects();
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		ReleaseDynamicEffects();
	}

	public void ReleaseDynamicEffects()
	{
		if (attachInfos == null)
		{
			return;
		}
		foreach (AttachInfo attachInfo in attachInfos)
		{
			FreeCachedDynamic(attachInfo);
			attachInfo.pendingEffectPath = null;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying || attachInfos == null)
		{
			return;
		}
		foreach (AttachInfo attachInfo in attachInfos)
		{
			UpdateEffectTransformInEditing(attachInfo);
		}
	}

	public void Initialize(GameObject owner, List<AttachInfo> infos, Transform effectParentNode, Transform unitParentNode, Transform timelineRootNode = null)
	{
		attachInfos = infos;
		effectParent = effectParentNode;
		unitParent = unitParentNode;
		timelineRoot = timelineRootNode;
		SetupAttachNode();
	}

	private void SetupAttachNode()
	{
		if (attachInfos == null)
		{
			return;
		}
		Transform transform = GetAttachRoot(unitParent, timelineRoot);
		if ((bool)transform && transform.childCount > 0)
		{
			Transform child = transform.GetChild(0);
			if (child.name.StartsWith("pre_"))
			{
				transform = child;
			}
		}
		if (transform == null)
		{
			return;
		}
		foreach (AttachInfo attachInfo in attachInfos)
		{
			if (string.IsNullOrEmpty(attachInfo.attachNodePath))
			{
				attachInfo.attachNode = transform;
			}
			else
			{
				attachInfo.attachNode = transform.Find(attachInfo.attachNodePath);
			}
		}
	}

	private void AttachEffects()
	{
		if (attachInfos == null)
		{
			return;
		}
		foreach (AttachInfo attachInfo in attachInfos)
		{
			if (!string.IsNullOrEmpty(attachInfo.pendingEffectPath))
			{
				if (attachInfo.dynamicEffectTransform != null && attachInfo.currentDynamicPath == attachInfo.pendingEffectPath)
				{
					SwitchToDynamic(attachInfo);
				}
				else
				{
					FreeCachedDynamic(attachInfo);
					CreateDynamicEffect(attachInfo);
				}
			}
			else if (attachInfo.dynamicEffectTransform != null)
			{
				FreeCachedDynamic(attachInfo);
			}
			Transform effect = attachInfo.effect;
			if ((bool)effect && (bool)attachInfo.attachNode)
			{
				if (Application.isPlaying)
				{
					effect.SetParent(attachInfo.attachNode);
					effect.localPosition = attachInfo.attachPosition;
					effect.localEulerAngles = attachInfo.attachRotation;
					effect.localScale = attachInfo.attachScale;
				}
				else
				{
					UpdateEffectTransformInEditing(attachInfo);
				}
				if (!effect.gameObject.activeSelf)
				{
					effect.gameObject.SetActive(value: true);
				}
			}
		}
	}

	private void CreateDynamicEffect(AttachInfo info)
	{
		string pendingEffectPath = info.pendingEffectPath;
		EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(pendingEffectPath, isAsync: false, null);
		if (!effectHandleRef.IsValid() || !effectHandleRef.effectHandle.IsDone)
		{
			return;
		}
		GameObject gameObject = effectHandleRef.effectHandle.effectGo?.gameObject;
		if (!(gameObject == null))
		{
			if (info.effect != null)
			{
				int layer = info.effect.gameObject.layer;
				effectHandleRef.effectHandle.effectGo?.SetLayer(layer);
			}
			info.dynamicEffectHandleRef = effectHandleRef;
			info.dynamicEffectTransform = gameObject.transform;
			info.currentDynamicPath = pendingEffectPath;
			SwitchToDynamic(info);
		}
	}

	private static void SwitchToDynamic(AttachInfo info)
	{
		if (info.originalEffect == null)
		{
			info.originalEffect = info.effect;
		}
		if (info.originalEffect != null)
		{
			info.originalEffect.gameObject.SetActive(value: false);
		}
		info.effect = info.dynamicEffectTransform;
	}

	private static void FreeCachedDynamic(AttachInfo info)
	{
		if (info.dynamicEffectHandleRef.IsValid())
		{
			EffectManager.FreeEffectHandleRef(info.dynamicEffectHandleRef, -1);
		}
		info.dynamicEffectHandleRef = default;
		info.dynamicEffectTransform = null;
		info.currentDynamicPath = null;
		if (info.originalEffect != null)
		{
			info.effect = info.originalEffect;
			info.originalEffect = null;
		}
	}

	private static void UpdateEffectTransformInEditing(AttachInfo info)
	{
		if (info != null)
		{
			Transform effect = info.effect;
			if ((bool)effect && (bool)info.attachNode)
			{
				Matrix4x4 localToWorldMatrix = info.attachNode.localToWorldMatrix;
				Quaternion quaternion = Quaternion.Euler(info.attachRotation);
				Matrix4x4 worldRotationAndScale = GetWorldRotationAndScale(quaternion, info.attachScale, info.attachNode);
				Vector3 position = localToWorldMatrix.MultiplyPoint(info.attachPosition);
				Quaternion rotation = localToWorldMatrix.rotation * quaternion;
				effect.position = position;
				effect.rotation = rotation;
				SetWorldRotationAndScale(effect, worldRotationAndScale);
			}
		}
	}

	private void RestoreEffects()
	{
		if (attachInfos == null)
		{
			return;
		}
		foreach (AttachInfo attachInfo in attachInfos)
		{
			if (attachInfo.originalEffect != null)
			{
				if (attachInfo.dynamicEffectTransform != null)
				{
					if (Application.isPlaying)
					{
						attachInfo.dynamicEffectTransform.SetParent(effectParent);
					}
					attachInfo.dynamicEffectTransform.gameObject.SetActive(value: false);
				}
				attachInfo.effect = attachInfo.originalEffect;
				attachInfo.originalEffect = null;
			}
			Transform effect = attachInfo.effect;
			if ((bool)effect)
			{
				if (Application.isPlaying)
				{
					effect.SetParent(effectParent);
				}
				effect.gameObject.SetActive(value: false);
			}
		}
	}

	public static Transform GetAttachRoot(Transform unitParent, Transform timelineRoot)
	{
		Transform result = null;
		if ((bool)unitParent)
		{
			unitParent = unitParent.parent.Find(unitParent.name);
		}
		if ((bool)unitParent)
		{
			if (unitParent.childCount > 0)
			{
				result = unitParent.GetChild(0);
			}
		}
		else
		{
			result = timelineRoot;
		}
		return result;
	}

	private static Matrix4x4 GetWorldRotationAndScale(Transform tf)
	{
		return GetWorldRotationAndScale(tf.localRotation, tf.localScale, tf.parent);
	}

	private static Matrix4x4 GetWorldRotationAndScale(Quaternion localRotation, Vector3 localScale, Transform parent)
	{
		Matrix4x4 matrix4x = Matrix4x4.Scale(localScale);
		Matrix4x4 matrix4x2 = Matrix4x4.Rotate(localRotation);
		if ((bool)parent)
		{
			return GetWorldRotationAndScale(parent.localRotation, parent.localScale, parent.parent) * matrix4x2 * matrix4x;
		}
		return matrix4x2 * matrix4x;
	}

	private static void SetWorldRotationAndScale(Transform toSet, Matrix4x4 scaleMtr)
	{
		Matrix4x4 inverse = GetWorldRotationAndScale(toSet.localRotation, Vector3.one, toSet.parent).inverse;
		inverse *= scaleMtr;
		Vector3 one = Vector3.one;
		one.x = inverse.m00;
		one.y = inverse.m11;
		one.z = inverse.m22;
		toSet.localScale = one;
	}
}
