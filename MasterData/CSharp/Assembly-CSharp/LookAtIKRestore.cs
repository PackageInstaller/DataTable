using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Story;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;

[RequireComponent(typeof(LookAtIK))]
[ExecuteAlways]
public class LookAtIKRestore : MonoBehaviour
{
	public LookAtIK lookAtIK;

	public List<Transform> childBone = new List<Transform>();

	[Range(0f, 1f)]
	public float weight = 1f;

	private List<Matrix4x4> childTransform = new List<Matrix4x4>();

	public LookAtIKRestoreConfig restoreConfig;

	public string restoreConfigDataName;

	private BiologyAvatar biologyAvatar;

	[Header("手部约束配置")]
	private StoryCharacterLookAtAsset handConstraintConfig;

	private Transform leftHandBone;

	private Transform rightHandBone;

	private Transform headBone;

	private Matrix4x4 leftHandTransform;

	private Matrix4x4 rightHandTransform;

	private Vector3 leftHandHeadOffset;

	private Quaternion leftHandHeadRotationOffset;

	private Vector3 rightHandHeadOffset;

	private Quaternion rightHandHeadRotationOffset;

	private Vector3[] m_AnimLocalPos;

	private Quaternion[] m_AnimLocalRot;

	private Vector3[] m_LastWrittenPos;

	private Quaternion[] m_LastWrittenRot;

	public void SetHandConstraintConfig(StoryCharacterLookAtAsset config)
	{
		handConstraintConfig = config;
		leftHandBone = null;
		rightHandBone = null;
		headBone = null;
		if (config != null)
		{
			if (!config.leftHandConstraint && !config.rightHandConstraint)
			{
				handConstraintConfig = null;
			}
			else
			{
				FindHandBones();
			}
		}
	}

	public void ClearHandConstraint()
	{
		handConstraintConfig = null;
		leftHandBone = null;
		rightHandBone = null;
		headBone = null;
	}

	public void LoadRestoreConfig()
	{
		if (!(restoreConfig != null))
		{
			return;
		}
		biologyAvatar = GetComponentInChildren<BiologyAvatar>();
		if (biologyAvatar == null)
		{
			return;
		}
		Transform transform = biologyAvatar.transform;
		LookAtIKRestoreData lookAtIKRestoreData = restoreConfig.FindConfigData(restoreConfigDataName);
		if (lookAtIKRestoreData == null)
		{
			return;
		}
		foreach (string bonePath in lookAtIKRestoreData.bonePathList)
		{
			Transform transform2 = transform.Find(bonePath);
			if (!(transform2 == null) && !childBone.Contains(transform2))
			{
				childBone.Add(transform2);
				childTransform.Add(Matrix4x4.identity);
			}
		}
		weight = lookAtIKRestoreData.weight;
	}

	public void Clear()
	{
		childBone.Clear();
		childTransform.Clear();
		m_AnimLocalPos = null;
	}

	private void OnEnable()
	{
		lookAtIK = GetComponent<LookAtIK>();
		for (int i = childTransform.Count; i < childBone.Count; i++)
		{
			childTransform.Add(Matrix4x4.identity);
		}
		IKSolverLookAt solver = lookAtIK.solver;
		solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(PreUpdate));
		IKSolverLookAt solver2 = lookAtIK.solver;
		solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(PostUpdate));
		FindHandBones();
	}

	private void OnDisable()
	{
		IKSolverLookAt solver = lookAtIK.solver;
		solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(PreUpdate));
		IKSolverLookAt solver2 = lookAtIK.solver;
		solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(PostUpdate));
	}

	private void SyncRuntimeBuffers()
	{
		int count = childBone.Count;
		for (int i = childTransform.Count; i < count; i++)
		{
			childTransform.Add(Matrix4x4.identity);
		}
		if (m_AnimLocalPos != null && m_AnimLocalPos.Length == count)
		{
			return;
		}
		m_AnimLocalPos = new Vector3[count];
		m_AnimLocalRot = new Quaternion[count];
		m_LastWrittenPos = new Vector3[count];
		m_LastWrittenRot = new Quaternion[count];
		for (int j = 0; j < count; j++)
		{
			Transform transform = childBone.get_Item(j);
			if (!(transform == null))
			{
				m_AnimLocalPos[j] = transform.localPosition;
				m_AnimLocalRot[j] = transform.localRotation;
				m_LastWrittenPos[j] = transform.localPosition;
				m_LastWrittenRot[j] = transform.localRotation;
			}
		}
	}

	private void PreUpdate()
	{
		SyncRuntimeBuffers();
		for (int i = 0; i < childBone.Count; i++)
		{
			Transform transform = childBone.get_Item(i);
			if (!(transform == null))
			{
				if (transform.localPosition != m_LastWrittenPos[i])
				{
					m_AnimLocalPos[i] = transform.localPosition;
				}
				else
				{
					transform.localPosition = m_AnimLocalPos[i];
				}
				if (transform.localRotation != m_LastWrittenRot[i])
				{
					m_AnimLocalRot[i] = transform.localRotation;
				}
				else
				{
					transform.localRotation = m_AnimLocalRot[i];
				}
				childTransform.set_Item(i, transform.localToWorldMatrix);
			}
		}
		if (handConstraintConfig == null)
		{
			return;
		}
		if (!handConstraintConfig.leftHandConstraint)
		{
			leftHandBone = null;
		}
		if (!handConstraintConfig.rightHandConstraint)
		{
			rightHandBone = null;
		}
		if (leftHandBone == null && rightHandBone == null)
		{
			headBone = null;
			handConstraintConfig = null;
		}
		if (handConstraintConfig == null)
		{
			return;
		}
		if (handConstraintConfig.leftHandConstraint)
		{
			if (handConstraintConfig.leftHandHip && leftHandBone != null)
			{
				leftHandTransform = leftHandBone.localToWorldMatrix;
			}
			if (headBone != null && handConstraintConfig.leftHandHead && leftHandBone != null)
			{
				leftHandHeadOffset = headBone.InverseTransformPoint(leftHandBone.position);
				leftHandHeadRotationOffset = Quaternion.Inverse(headBone.rotation) * leftHandBone.rotation;
			}
		}
		if (handConstraintConfig.rightHandConstraint)
		{
			if (handConstraintConfig.rightHandHip && rightHandBone != null)
			{
				rightHandTransform = rightHandBone.localToWorldMatrix;
			}
			if (headBone != null && handConstraintConfig.rightHandHead && rightHandBone != null)
			{
				rightHandHeadOffset = headBone.InverseTransformPoint(rightHandBone.position);
				rightHandHeadRotationOffset = Quaternion.Inverse(headBone.rotation) * rightHandBone.rotation;
			}
		}
	}

	private void PostUpdate()
	{
		int count = childBone.Count;
		if (m_AnimLocalPos == null || m_AnimLocalPos.Length != count)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			Transform transform = childBone.get_Item(i);
			if (!(transform == null))
			{
				transform.position = Vector3.Lerp(childTransform.get_Item(i).GetPosition(), transform.position, weight);
				transform.rotation = Quaternion.Slerp(childTransform.get_Item(i).rotation, transform.rotation, weight);
				m_LastWrittenPos[i] = transform.localPosition;
				m_LastWrittenRot[i] = transform.localRotation;
			}
		}
		if (handConstraintConfig == null)
		{
			return;
		}
		if (handConstraintConfig.leftHandConstraint && leftHandBone != null)
		{
			if (handConstraintConfig.leftHandHip)
			{
				leftHandBone.position = Vector3.Lerp(leftHandTransform.GetPosition(), leftHandBone.position, handConstraintConfig.leftHandWeight);
				leftHandBone.rotation = Quaternion.Slerp(leftHandTransform.rotation, leftHandBone.rotation, handConstraintConfig.leftHandWeight);
			}
			if (handConstraintConfig.leftHandHead && headBone != null)
			{
				Vector3 a = headBone.TransformPoint(leftHandHeadOffset);
				Quaternion a2 = headBone.rotation * leftHandHeadRotationOffset;
				leftHandBone.position = Vector3.Lerp(a, leftHandBone.position, handConstraintConfig.leftHandWeight);
				leftHandBone.rotation = Quaternion.Slerp(a2, leftHandBone.rotation, handConstraintConfig.leftHandWeight);
			}
		}
		if (handConstraintConfig.rightHandConstraint && rightHandBone != null)
		{
			if (handConstraintConfig.rightHandHip)
			{
				rightHandBone.position = Vector3.Lerp(rightHandTransform.GetPosition(), rightHandBone.position, handConstraintConfig.rightHandWeight);
				rightHandBone.rotation = Quaternion.Slerp(rightHandTransform.rotation, rightHandBone.rotation, handConstraintConfig.rightHandWeight);
			}
			if (handConstraintConfig.rightHandHead && headBone != null)
			{
				Vector3 a3 = headBone.TransformPoint(rightHandHeadOffset);
				Quaternion a4 = headBone.rotation * rightHandHeadRotationOffset;
				rightHandBone.position = Vector3.Lerp(a3, rightHandBone.position, handConstraintConfig.rightHandWeight);
				rightHandBone.rotation = Quaternion.Slerp(a4, rightHandBone.rotation, handConstraintConfig.rightHandWeight);
			}
		}
	}

	private void FindHandBones()
	{
		if (handConstraintConfig == null)
		{
			return;
		}
		bool num = handConstraintConfig.leftHandConstraint && (handConstraintConfig.leftHandHip || handConstraintConfig.leftHandHead);
		bool flag = handConstraintConfig.rightHandConstraint && (handConstraintConfig.rightHandHip || handConstraintConfig.rightHandHead);
		if (num | flag)
		{
			leftHandBone = FindBoneByName(transform, "LeftHand");
			rightHandBone = FindBoneByName(transform, "RightHand");
			if ((handConstraintConfig.leftHandConstraint && handConstraintConfig.leftHandHead) || (handConstraintConfig.rightHandConstraint && handConstraintConfig.rightHandHead))
			{
				headBone = FindBoneByName(transform, "Head");
			}
		}
	}

	private Transform FindBoneByName(Transform root, string boneName)
	{
		if (root == null || string.IsNullOrEmpty(boneName))
		{
			return null;
		}
		if (root.name == boneName)
		{
			return root;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform transform = FindBoneByName(root.GetChild(i), boneName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
