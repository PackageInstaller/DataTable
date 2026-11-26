using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Extensions;
using Azur.Gameplay.Graph.Blueprint.RotateLight;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotateLight;

public class RotateLightBaseItem : IClass
{
	private List<int> m_CorrectIdList;

	private List<List<int>> m_TargetIDLists;

	public Transform m_LightStart;

	private LineRenderer m_LightLine;

	private bool m_LightActive;

	private bool m_HasLightTarget;

	private Quaternion m_TargetRotation;

	private Vector3 m_TargetPosition;

	private bool m_IsPointingToRelatedBase;

	private Vector3 m_RelatedBaseTargetPos;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int baseId { get; private set; }

	public int currentTargetId { get; private set; }

	public int rotateTargetIndex { get; private set; }

	public float rotateSpeed { get; private set; }

	public bool notOutBall { get; private set; }

	public bool notInBall { get; private set; }

	public bool disableOnCompleted { get; private set; }

	public bool startActive { get; private set; }

	public int initBallId { get; private set; }

	public int relatedBaseId { get; private set; }

	public float maxDis { get; private set; }

	public PlayableObjectSpawner spawner { get; private set; }

	public bool lightActive => m_LightActive;

	public IReadOnlyList<IReadOnlyList<int>> targetIDLists => m_TargetIDLists;

	public event Action<int, int> OnRotateComplate;

	public void OnReset()
	{
		UnregisterInstanceCallbacks();
		m_CorrectIdList?.Clear();
		m_TargetIDLists?.Clear();
		m_CorrectIdList = null;
		m_TargetIDLists = null;
		m_LightStart = null;
		m_LightLine = null;
		m_LightActive = false;
		m_HasLightTarget = false;
		m_IsPointingToRelatedBase = false;
		m_RelatedBaseTargetPos = Vector3.zero;
		spawner = null;
	}

	public RotateLightBaseItem Init(RotateLightBaseNodeArg nodeArg, PlayableObjectSpawner baseSpawner)
	{
		baseId = nodeArg.baseId.value;
		currentTargetId = nodeArg.defaultID.value;
		notOutBall = nodeArg.notOutBall.value;
		notInBall = nodeArg.notInBall?.value ?? false;
		disableOnCompleted = nodeArg.disableOnCompleted.value;
		startActive = nodeArg.startActive.value;
		initBallId = nodeArg.initBallId.value;
		relatedBaseId = nodeArg.relatedBaseId.value;
		spawner = baseSpawner;
		rotateSpeed = Mathf.Max(0.1f, nodeArg.rotateSpeed.value);
		maxDis = Mathf.Max(100f, nodeArg.maxDis.value);
		m_TargetIDLists = new List<List<int>>();
		foreach (BBParameter<List<int>> targetIDList in nodeArg.targetIDLists)
		{
			m_TargetIDLists.Add(targetIDList.value);
		}
		m_CorrectIdList = nodeArg.correctIdList.value;
		rotateTargetIndex = 0;
		m_HasLightTarget = false;
		RegisterInstanceCallbacks();
		return this;
	}

	private void RegisterInstanceCallbacks()
	{
		if (spawner != null)
		{
			spawner.RegisterInstanceCreateCallback(OnInstanceCreated, invokeCallbackIfCreated: true);
			spawner.RegisterInstanceDestroyCallback(OnInstanceDestroyed);
		}
	}

	private void UnregisterInstanceCallbacks()
	{
		if (spawner != null)
		{
			spawner.UnregisterInstanceCreateCallback(OnInstanceCreated);
			spawner.UnregisterInstanceDestroyCallback(OnInstanceDestroyed);
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComp)
	{
		m_LightLine = null;
		m_LightStart = null;
		LineRenderer lightLine = GetLightLine();
		if (!lightLine)
		{
			return;
		}
		if (m_LightActive)
		{
			lightLine.enabled = true;
			if (m_IsPointingToRelatedBase)
			{
				lightLine.SetPosition(1, m_RelatedBaseTargetPos);
				if ((bool)m_LightStart)
				{
					m_LightStart.rotation = Quaternion.LookRotation(m_RelatedBaseTargetPos - m_LightStart.position);
				}
			}
			else if (m_HasLightTarget)
			{
				lightLine.SetPosition(1, m_TargetPosition);
				if ((bool)m_LightStart)
				{
					m_LightStart.rotation = Quaternion.LookRotation(m_TargetPosition - m_LightStart.position);
				}
			}
		}
		else
		{
			lightLine.enabled = false;
		}
	}

	private void OnInstanceDestroyed(AzurUnitInstanceComponentBase instanceComp)
	{
		m_LightLine = null;
		m_LightStart = null;
	}

	public EBaseDirFlag GetBaseDirFlag()
	{
		int num = Math.Min(rotateTargetIndex, targetIDLists.Count - 1);
		EBaseDirFlag eBaseDirFlag = EBaseDirFlag.None;
		if (num < 0)
		{
			return eBaseDirFlag;
		}
		if (targetIDLists.get_Item(num).First() != currentTargetId)
		{
			eBaseDirFlag |= EBaseDirFlag.Left;
		}
		if (targetIDLists.get_Item(num).Last() != currentTargetId)
		{
			eBaseDirFlag |= EBaseDirFlag.Right;
		}
		return eBaseDirFlag;
	}

	public void RotateOffset(int offset)
	{
		int num = Math.Min(rotateTargetIndex, targetIDLists.Count - 1);
		if (num >= 0)
		{
			IReadOnlyList<int> readOnlyList = targetIDLists.get_Item(num);
			int num2 = readOnlyList.FindIndex(currentTargetId);
			num2 += offset;
			if (num2 >= 0 && num2 < readOnlyList.Count)
			{
				currentTargetId = readOnlyList.get_Item(num2);
			}
		}
	}

	public void RefreshRotateTargetIndex(List<List<int>> correctIdLists, List<bool> correctResultMarks)
	{
		int num = 0;
		for (int i = 0; i < correctIdLists.Count; i++)
		{
			if (correctResultMarks.get_Item(i))
			{
				List<int> list = correctIdLists.get_Item(i);
				if (m_CorrectIdList != null && num < m_CorrectIdList.Count && list.Contains(m_CorrectIdList.get_Item(num)))
				{
					num++;
				}
			}
		}
		rotateTargetIndex = num;
	}

	private LineRenderer GetLightLine()
	{
		if ((bool)m_LightLine)
		{
			return m_LightLine;
		}
		if (!spawner.TryGetWorldEntity(out var entityHandle))
		{
			return null;
		}
		ItemModelControl itemModelControl = entityHandle.GetEntity<AliveEntity>()?.model as ItemModelControl;
		if (itemModelControl == null)
		{
			return null;
		}
		m_LightLine = itemModelControl.otherComponents.Find((Component comp) => comp is LineRenderer) as LineRenderer;
		m_LightStart = itemModelControl.otherComponents.Find((Component comp) => comp is Transform) as Transform;
		if (m_LightLine == null || m_LightStart == null)
		{
			return null;
		}
		m_LightLine.positionCount = 2;
		m_LightLine.SetPosition(0, m_LightStart.position);
		m_LightLine.SetPosition(1, m_LightStart.position);
		return m_LightLine;
	}

	public Vector3 GetLineStartPos()
	{
		if (m_LightStart == null)
		{
			return spawner.Pos;
		}
		return m_LightStart.position;
	}

	public bool ExecRotate(EntityHandle targetEntity)
	{
		if (!GetLightLine())
		{
			return false;
		}
		if (!m_LightStart)
		{
			return false;
		}
		AliveData data = targetEntity.GetData<AliveData>();
		if (data == null)
		{
			return false;
		}
		Vector3 position = data.transform.position;
		if (targetEntity.GetEntity<AliveEntity>()?.model is ItemModelControl itemModelControl && itemModelControl.otherComponents.Count > 0)
		{
			position = itemModelControl.otherComponents.First().transform.position;
		}
		m_TargetRotation = Quaternion.LookRotation(position - m_LightStart.position);
		m_TargetPosition = position;
		return true;
	}

	public bool RotateTick(float deltaTime)
	{
		if (!m_LightStart)
		{
			return false;
		}
		Quaternion quaternion = Quaternion.RotateTowards(m_LightStart.rotation, m_TargetRotation, rotateSpeed * deltaTime);
		m_LightStart.rotation = quaternion;
		if (Quaternion.Angle(quaternion, m_TargetRotation) < 0.1f)
		{
			m_LightStart.rotation = m_TargetRotation;
			if ((bool)m_LightLine)
			{
				m_LightLine.SetPosition(1, m_TargetPosition);
			}
			UpdateLightDir();
			return true;
		}
		UpdateLightDir();
		return false;
	}

	private void UpdateLightDir()
	{
		LineRenderer lightLine = GetLightLine();
		if (!lightLine || !m_LightStart)
		{
			return;
		}
		if (m_IsPointingToRelatedBase)
		{
			lightLine.SetPosition(1, m_RelatedBaseTargetPos);
			return;
		}
		Vector3 forward = m_LightStart.forward;
		int num = -5;
		num &= ~(1 << LayerMask.NameToLayer("Character"));
		if (!Physics.Raycast(m_LightStart.position + forward * 3f, forward, out var hitInfo, maxDis, num, QueryTriggerInteraction.Ignore))
		{
			hitInfo.point = m_LightStart.position + forward * maxDis;
		}
		lightLine.SetPosition(1, hitInfo.point);
	}

	public void SetLightActive(bool active, EntityHandle targetEntity)
	{
		m_LightActive = active;
		LineRenderer lightLine = GetLightLine();
		if (!lightLine)
		{
			return;
		}
		lightLine.enabled = active;
		if (!active)
		{
			return;
		}
		AliveData data = targetEntity.GetData<AliveData>();
		if (data != null)
		{
			Vector3 position = data.transform.position;
			if (targetEntity.GetEntity<AliveEntity>()?.model is ItemModelControl itemModelControl && itemModelControl.otherComponents.Count > 0)
			{
				position = itemModelControl.otherComponents.First().transform.position;
			}
			m_TargetPosition = position;
			m_HasLightTarget = true;
			lightLine.SetPosition(1, position);
			if ((bool)m_LightStart)
			{
				m_LightStart.rotation = Quaternion.LookRotation(lightLine.GetPosition(1) - lightLine.GetPosition(0));
			}
		}
	}

	public void SetLightTargetToRelatedBase(Vector3 relatedBaseWorldPos)
	{
		m_IsPointingToRelatedBase = true;
		m_RelatedBaseTargetPos = relatedBaseWorldPos;
		LineRenderer lightLine = GetLightLine();
		if ((bool)lightLine && m_LightActive)
		{
			lightLine.SetPosition(1, relatedBaseWorldPos);
			if ((bool)m_LightStart)
			{
				m_LightStart.rotation = Quaternion.LookRotation(relatedBaseWorldPos - m_LightStart.position);
			}
		}
	}

	public void RevertLightFromRelatedBase(EntityHandle originalTargetEntity)
	{
		m_IsPointingToRelatedBase = false;
		m_RelatedBaseTargetPos = Vector3.zero;
		if (!m_LightActive || originalTargetEntity == null)
		{
			return;
		}
		AliveData data = originalTargetEntity.GetData<AliveData>();
		if (data == null)
		{
			return;
		}
		Vector3 position = data.transform.position;
		if (originalTargetEntity.GetEntity<AliveEntity>()?.model is ItemModelControl itemModelControl && itemModelControl.otherComponents.Count > 0)
		{
			position = itemModelControl.otherComponents.First().transform.position;
		}
		m_TargetPosition = position;
		m_HasLightTarget = true;
		LineRenderer lightLine = GetLightLine();
		if ((bool)lightLine)
		{
			lightLine.SetPosition(1, position);
			if ((bool)m_LightStart)
			{
				m_LightStart.rotation = Quaternion.LookRotation(position - m_LightStart.position);
			}
		}
	}

	public bool IsCompleted()
	{
		return rotateTargetIndex >= targetIDLists.Count;
	}
}
