using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class CharacterLookAtMixerPlayable : PlayableBehaviour
{
	private static readonly string[] Bones_HeadToSpineChain = new string[5] { "Head", "Neck", "Spine2", "Spine1", "Spine" };

	private static readonly string[] Bones_Eyes = new string[2] { "LeftEyePivot", "RightEyePivot" };

	public const string Name_Target_Head = "target_head";

	public const string Name_Target_Eyes = "target_eye";

	private static Dictionary<int, CharacterLookAtMixerPlayable> s_controllingMap = new Dictionary<int, CharacterLookAtMixerPlayable>();

	private bool m_isLookingAt;

	public CharacterLookAtPlayable lookAtData;

	private bool m_initialSetupDone;

	private Transform m_charaParent;

	private Transform m_charaRoot;

	private readonly List<AimConstraint> m_tempAimConstraints = new List<AimConstraint>();

	private readonly Dictionary<string, AimConstraint> m_aimConstraintMap = new Dictionary<string, AimConstraint>();

	private FacialExpression m_facialExpression;

	private static readonly Dictionary<string, Transform> s_tempBoneMap = new Dictionary<string, Transform>();

	private static List<Component> s_tempComponents = new List<Component>();

	public static void BuildConstraints(Transform charaParent)
	{
	}

	public static void DestroyConstraints(Transform charaParent)
	{
		Transform bindCharacterRoot = GetBindCharacterRoot(charaParent);
		if (bindCharacterRoot == null)
		{
			Debug.LogError("charaRoot is null");
			return;
		}
		AimConstraint[] componentsInChildren = bindCharacterRoot.GetComponentsInChildren<AimConstraint>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			DestroyObject(componentsInChildren[i]);
		}
		Transform transform = charaParent.Find("target_head");
		if ((bool)transform)
		{
			DestroyObject(transform.gameObject);
		}
		Transform transform2 = charaParent.Find("target_eye");
		if ((bool)transform2)
		{
			DestroyObject(transform2.gameObject);
		}
	}

	private static Transform GetBindCharacterRoot(Transform root)
	{
		Transform result = null;
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!child.name.Equals("target_eye") && !child.name.Equals("target_head"))
			{
				result = child;
			}
		}
		return result;
	}

	private static bool _AssignBone(Transform referenceNode, string boneName, string relativePath)
	{
		Transform transform = (string.IsNullOrEmpty(relativePath) ? referenceNode : referenceNode.Find(relativePath));
		if ((bool)transform)
		{
			s_tempBoneMap.set_Item(boneName, transform);
			return true;
		}
		Debug.Log("[_AssignBone] Cannot find bone " + relativePath + " in " + referenceNode.name, referenceNode);
		return false;
	}

	private static Transform _GetBone(string key)
	{
		s_tempBoneMap.TryGetValue(key, out var value);
		return value;
	}

	private static AimConstraint _CreateBodyAimConstraint(Transform bone)
	{
		return _CreateAimConstraint(bone, Vector3.up, Vector3.left, AimConstraint.WorldUpType.SceneUp);
	}

	private static AimConstraint _CreateEyeAimConstraint(Transform bone)
	{
		return _CreateAimConstraint(bone, Vector3.forward, Vector3.up, AimConstraint.WorldUpType.SceneUp);
	}

	private static AimConstraint _CreateAimConstraint(Transform bone, Vector3 aimVector, Vector3 upVector, AimConstraint.WorldUpType worldUpType)
	{
		if (!bone)
		{
			return null;
		}
		AimConstraint orAddComponent = bone.gameObject.GetOrAddComponent<AimConstraint>();
		orAddComponent.weight = 0f;
		orAddComponent.aimVector = aimVector;
		orAddComponent.upVector = upVector;
		orAddComponent.worldUpType = worldUpType;
		orAddComponent.rotationAtRest = bone.localEulerAngles;
		orAddComponent.rotationOffset = Vector3.zero;
		orAddComponent.locked = true;
		orAddComponent.constraintActive = true;
		return orAddComponent;
	}

	private static Transform _CreateAimTarget(Transform parent, string targetName, Vector3 position, Color gizmoColor)
	{
		Transform transform = parent.Find(targetName);
		if (!transform)
		{
			transform = new GameObject(targetName).transform;
			transform.SetParent(parent);
			transform.localPosition = position;
			transform.localRotation = Quaternion.identity;
		}
		transform.gameObject.GetOrAddComponent<CharacterLookAtTarget>().gizmoColor = gizmoColor;
		return transform;
	}

	private static void _SetAimTarget(AimConstraint constraint, Transform target)
	{
		if ((bool)constraint)
		{
			for (int num = constraint.sourceCount - 1; num >= 0; num--)
			{
				constraint.RemoveSource(num);
			}
			if ((bool)target)
			{
				constraint.AddSource(new ConstraintSource
				{
					sourceTransform = target,
					weight = 1f
				});
			}
		}
	}

	private void Initialize(Transform charaParent, bool force = false)
	{
		if (m_initialSetupDone && !force)
		{
			return;
		}
		m_initialSetupDone = true;
		m_aimConstraintMap.Clear();
		m_facialExpression = null;
		m_charaParent = charaParent;
		if (!m_charaParent)
		{
			return;
		}
		m_charaRoot = GetBindCharacterRoot(charaParent);
		if (!m_charaRoot)
		{
			return;
		}
		GetControl();
		Transform target = m_charaRoot.parent.Find("target_head");
		Transform target2 = m_charaRoot.parent.Find("target_eye");
		Transform transform = null;
		for (int i = 0; i < Bones_HeadToSpineChain.Length; i++)
		{
			string text = Bones_HeadToSpineChain[i];
			transform = ((i == 0) ? FindInChildren(m_charaRoot, text) : transform.parent);
			if (!transform)
			{
				break;
			}
			AimConstraint aimConstraint = transform.GetComponent<AimConstraint>();
			if (!aimConstraint)
			{
				aimConstraint = _CreateBodyAimConstraint(transform);
				_SetAimTarget(aimConstraint, target);
			}
			m_aimConstraintMap.set_Item(text, aimConstraint);
		}
		Transform root = _GetBone(Bones_HeadToSpineChain[0]);
		for (int j = 0; j < Bones_Eyes.Length; j++)
		{
			string text2 = Bones_Eyes[j];
			Transform transform2 = FindInChildren(root, text2);
			if ((bool)transform2)
			{
				AimConstraint aimConstraint2 = transform2.GetComponent<AimConstraint>();
				if (!aimConstraint2)
				{
					aimConstraint2 = _CreateEyeAimConstraint(transform2);
					_SetAimTarget(aimConstraint2, target2);
				}
				m_aimConstraintMap.set_Item(text2, aimConstraint2);
			}
		}
	}

	private AimConstraint GetAimConstraint(string key)
	{
		m_aimConstraintMap.TryGetValue(key, out var value);
		return value;
	}

	private void SetLookAt(CharacterLookAtPlayable data)
	{
		if (data == null)
		{
			for (int i = 0; i < Bones_HeadToSpineChain.Length; i++)
			{
				string key = Bones_HeadToSpineChain[i];
				AimConstraint aimConstraint = GetAimConstraint(key);
				if ((bool)aimConstraint)
				{
					aimConstraint.weight = 0f;
					aimConstraint.constraintActive = false;
				}
			}
			for (int j = 0; j < Bones_Eyes.Length; j++)
			{
				string key2 = Bones_Eyes[j];
				AimConstraint aimConstraint2 = GetAimConstraint(key2);
				if ((bool)aimConstraint2)
				{
					aimConstraint2.weight = 0f;
					aimConstraint2.constraintActive = false;
				}
			}
			if ((bool)m_facialExpression && !m_facialExpression.enabled)
			{
				m_facialExpression.enabled = true;
			}
			return;
		}
		for (int k = 0; k < Bones_HeadToSpineChain.Length; k++)
		{
			string key3 = Bones_HeadToSpineChain[k];
			AimConstraint aimConstraint3 = GetAimConstraint(key3);
			if ((bool)aimConstraint3)
			{
				if (k == 0)
				{
					aimConstraint3.weight = data.headWeight;
				}
				else
				{
					float time = 1f - (float)(k - 1) / (float)(Bones_HeadToSpineChain.Length - 2);
					float num = data.spineWeightCurve.Evaluate(time);
					aimConstraint3.weight = data.bodyWeight * num;
				}
				aimConstraint3.constraintActive = aimConstraint3.weight > 0f;
			}
		}
		for (int l = 0; l < Bones_Eyes.Length; l++)
		{
			string key4 = Bones_Eyes[l];
			AimConstraint aimConstraint4 = GetAimConstraint(key4);
			if ((bool)aimConstraint4)
			{
				aimConstraint4.weight = data.eyesWeight * ((l == 0) ? data.lEyeSubWeight : data.rEyeSubWeight);
				aimConstraint4.constraintActive = aimConstraint4.weight > 0f;
			}
		}
		if ((bool)m_facialExpression && data.eyesWeight > 0f && m_facialExpression.enabled)
		{
			m_facialExpression.enabled = false;
		}
	}

	public void EnableLookAt(Playable playable)
	{
		if (!m_isLookingAt && HasControl())
		{
			m_isLookingAt = true;
			SetLookAt(lookAtData);
		}
	}

	public void DisableLookAt(Playable playable)
	{
		if (m_isLookingAt && HasControl())
		{
			m_isLookingAt = false;
			SetLookAt(null);
		}
	}

	private void GetControl()
	{
		if ((bool)m_charaParent)
		{
			int instanceID = m_charaParent.GetInstanceID();
			if (s_controllingMap.TryGetValue(instanceID, out var value))
			{
				if (value != this)
				{
					s_controllingMap.set_Item(instanceID, this);
				}
			}
			else
			{
				s_controllingMap.Add(instanceID, this);
			}
		}
		if ((bool)m_charaRoot)
		{
			DynamicCharacterAvatar component = m_charaRoot.GetComponent<DynamicCharacterAvatar>();
			if ((bool)component && !component.isComplete)
			{
				component.CharacterUpdated.RemoveAction(OnAvatar_CharacterChanged);
				component.CharacterUpdated.AddAction(OnAvatar_CharacterChanged);
			}
		}
	}

	private void ReleaseControl()
	{
		if ((bool)m_charaParent)
		{
			int instanceID = m_charaParent.GetInstanceID();
			if (s_controllingMap.TryGetValue(instanceID, out var value) && value == this)
			{
				s_controllingMap.Remove(instanceID);
			}
		}
		if ((bool)m_charaRoot)
		{
			DynamicCharacterAvatar component = m_charaRoot.GetComponent<DynamicCharacterAvatar>();
			if ((bool)component)
			{
				component.CharacterUpdated.RemoveAction(OnAvatar_CharacterChanged);
			}
		}
	}

	private void OnAvatar_CharacterChanged(AvatarData data)
	{
		if ((bool)m_charaParent)
		{
			Initialize(m_charaParent, force: true);
			SetLookAt(m_isLookingAt ? lookAtData : null);
		}
	}

	private bool HasControl()
	{
		if (!m_charaParent)
		{
			return false;
		}
		int instanceID = m_charaParent.GetInstanceID();
		if (s_controllingMap.TryGetValue(instanceID, out var value))
		{
			return value == this;
		}
		return false;
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		DisableLookAt(playable);
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		ReleaseControl();
		m_aimConstraintMap.Clear();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		Initialize(playerData as Transform);
		int inputCount = playable.GetInputCount();
		ScriptPlayable<CharacterLookAtPlayable> playable2 = ScriptPlayable<CharacterLookAtPlayable>.Null;
		for (int i = 0; i < inputCount; i++)
		{
			if (playable.GetInputWeight(i) > 0f)
			{
				playable2 = (ScriptPlayable<CharacterLookAtPlayable>)playable.GetInput(i);
				break;
			}
		}
		if (playable2.IsNull())
		{
			DisableLookAt(playable);
			return;
		}
		lookAtData = playable2.GetBehaviour();
		if (lookAtData != null)
		{
			EnableLookAt(playable);
		}
	}

	private static void ClearComponents(GameObject go, Type compType)
	{
		if (!go)
		{
			return;
		}
		go.GetComponents(compType, s_tempComponents);
		foreach (Component s_tempComponent in s_tempComponents)
		{
			DestroyObject(s_tempComponent);
		}
	}

	private static void DestroyObject(UnityEngine.Object obj)
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(obj);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	private static Transform FindInChildren(Transform root, string name)
	{
		if (root == null || string.IsNullOrEmpty(name))
		{
			return root;
		}
		Transform transform = root.Find(name);
		if ((bool)transform)
		{
			return transform;
		}
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child.childCount > 0)
			{
				Transform transform2 = FindInChildren(child, name);
				if ((bool)transform2)
				{
					return transform2;
				}
			}
		}
		return null;
	}
}
