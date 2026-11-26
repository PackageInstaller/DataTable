using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[ExecuteInEditMode]
public class DormProcessActorFollowTarget : MonoBehaviour
{
	[HideInInspector]
	public string TargetPath;

	public DormProcessActor TargetActor;

	public Transform TargetTran;

	public bool positionFollow = true;

	public Vector3 positionOffset;

	public bool rotationFollow = true;

	public Vector3 rotationOffset;

	public UpdateMethod updateMode;

	private Transform m_Tran;

	private bool m_IsLoaded;

	public void Awake()
	{
		m_Tran = transform;
		UpdateTransform();
	}

	public void InitTarget()
	{
		if (!m_IsLoaded)
		{
			if (TargetActor == null || string.IsNullOrEmpty(TargetPath))
			{
				m_IsLoaded = false;
			}
			else if (TargetActor.IsLoadCompleted)
			{
				TargetTran = TargetActor.GetEntityGo.transform.Find(TargetPath);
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
}
