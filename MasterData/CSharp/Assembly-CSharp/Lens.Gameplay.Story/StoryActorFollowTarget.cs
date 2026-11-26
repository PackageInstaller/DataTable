using System.Collections.Generic;
using Lens.Gameplay.Story.ResStream;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.Story;

[ExecuteInEditMode]
public class StoryActorFollowTarget : MonoBehaviour, IStreamRefHolder
{
	[HideInInspector]
	public string TargetPath;

	public StoryActor TargetActor;

	public Transform TargetTran;

	public bool positionFollow = true;

	public Vector3 positionOffset;

	public bool rotationFollow = true;

	public Vector3 rotationOffset;

	public UpdateMethod updateMode;

	private Transform m_Tran;

	private bool m_IsLoaded;

	public EStreamRefHolder HolderKind => EStreamRefHolder.StoryActorFollowTarget;

	public void Awake()
	{
		m_Tran = transform;
		UpdateTransform();
	}

	private void InitTarget()
	{
		if (!m_IsLoaded)
		{
			if (TargetActor == null)
			{
				m_IsLoaded = false;
			}
			else if (TargetActor.IsLoadCompleted && TargetActor.GetEntityGo != null)
			{
				TargetTran = TargetActor.GetEntityGo.transform.Find(TargetPath);
				_ = TargetTran == null;
				m_IsLoaded = true;
			}
		}
	}

	public void UpdateTransform()
	{
		if (TargetTran == null)
		{
			InitTarget();
		}
		if (TargetTran != null && m_Tran != null)
		{
			if (rotationFollow)
			{
				m_Tran.rotation = TargetTran.rotation * Quaternion.Euler(rotationOffset);
			}
			if (positionFollow)
			{
				m_Tran.position = TargetTran.position + m_Tran.rotation * positionOffset;
			}
		}
	}

	public static string GetTransformRelativePath(Transform parent, Transform child)
	{
		if (child == parent)
		{
			return string.Empty;
		}
		string text = child.name;
		while (child.parent != null && child.parent != parent)
		{
			child = child.parent;
			text = child.name + "/" + text;
		}
		return text;
	}

	public void SetActorAndTrans(CharacterActor actor, Transform targetTrans)
	{
		TargetTran = targetTrans;
		TargetActor = actor;
		if (actor != null)
		{
			TargetPath = GetTransformRelativePath(TargetActor.GetEntityGo.transform, TargetTran);
		}
	}

	private void Update()
	{
		if (updateMode == UpdateMethod.Update)
		{
			UpdateTransform();
		}
	}

	private void LateUpdate()
	{
		if (updateMode == UpdateMethod.LateUpdate)
		{
			UpdateTransform();
		}
	}

	private void FixedUpdate()
	{
		if (updateMode == UpdateMethod.FixedUpdate)
		{
			UpdateTransform();
		}
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!(TargetActor == null))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = TargetActor.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (slot == 0)
		{
			StoryActor component = newTarget.GetComponent<StoryActor>();
			if (!(component == null))
			{
				TargetActor = component;
				TargetTran = null;
				m_IsLoaded = false;
			}
		}
	}
}
