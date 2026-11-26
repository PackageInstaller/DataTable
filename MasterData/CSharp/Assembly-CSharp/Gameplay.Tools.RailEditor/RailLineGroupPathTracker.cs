using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[DisallowMultipleComponent]
[ExecuteAlways]
public class RailLineGroupPathTracker : MonoBehaviour
{
	[SerializeField]
	private RailEditorLineGroup m_RailGroup;

	[SerializeField]
	private Transform m_Target;

	[SerializeField]
	[Min(1f)]
	private float m_SmoothSpeed = 8f;

	[SerializeField]
	[Min(0f)]
	private int m_Resolution;

	private int m_CurrentRailIndex;

	private float m_CurrentDis;

	private List<(RailEditorLine line, int id)> m_OrderedRails;

	private int m_StartDelayFrames;

	private bool m_UseDirectSet;

	public RailEditorLineGroup RailGroup
	{
		get
		{
			return m_RailGroup;
		}
		set
		{
			m_RailGroup = value;
		}
	}

	public Transform Target
	{
		get
		{
			return m_Target;
		}
		set
		{
			m_Target = value;
		}
	}

	public bool IsPreviewing { get; private set; }

	public void TeleportToStartPoint()
	{
		m_OrderedRails = GetRailsOrdered();
		if (m_OrderedRails == null || m_OrderedRails.Count == 0)
		{
			return;
		}
		RailLineRenderer railLineRenderer = m_OrderedRails.get_Item(m_CurrentRailIndex).Item1?.GetComponent<RailLineRenderer>();
		if (railLineRenderer == null || railLineRenderer.PathLength <= 0f)
		{
			return;
		}
		float fadeByDis = railLineRenderer.GetFadeByDis(0f);
		Vector3 position = railLineRenderer.GetPosition(fadeByDis);
		Quaternion rotation = railLineRenderer.GetRotation(fadeByDis);
		if (m_Target == null)
		{
			if (AzurWorld.playerMgr.myPlayerId == -1)
			{
				return;
			}
			SetPlayerEntityGravityStatus(status: false);
			EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(0);
			m_Target = heroEntity.GetEntity<AliveEntity>().transform.GetRawTransform();
		}
		m_Target.SetPositionAndRotation(position, rotation);
	}

	public void StartPreview()
	{
		if (m_RailGroup == null || m_Target == null)
		{
			return;
		}
		m_OrderedRails = GetRailsOrdered();
		if (m_OrderedRails == null || m_OrderedRails.Count == 0)
		{
			return;
		}
		foreach (var orderedRail in m_OrderedRails)
		{
			orderedRail.line?.MarkVisualDirty();
		}
		m_CurrentRailIndex = 0;
		m_CurrentDis = 0f;
		m_StartDelayFrames = 2;
		m_UseDirectSet = true;
		IsPreviewing = true;
	}

	public void StartPlayerPreview()
	{
		if (m_RailGroup == null)
		{
			return;
		}
		m_OrderedRails = GetRailsOrdered();
		if (m_OrderedRails == null || m_OrderedRails.Count == 0)
		{
			return;
		}
		SetPlayerEntityGravityStatus(status: false);
		if (AzurWorld.playerMgr.myPlayerId == -1)
		{
			return;
		}
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(0);
		m_Target = heroEntity.GetEntity<AliveEntity>().transform.GetRawTransform();
		foreach (var orderedRail in m_OrderedRails)
		{
			orderedRail.line?.MarkVisualDirty();
		}
		m_CurrentRailIndex = 0;
		m_CurrentDis = 0f;
		m_StartDelayFrames = 2;
		m_UseDirectSet = true;
		IsPreviewing = true;
	}

	public void SetPlayerEntityGravityStatus(bool status)
	{
		if (AzurWorld.playerMgr != null && AzurWorld.playerMgr.myPlayerId != -1)
		{
			EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(0);
			heroEntity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(status);
			heroEntity.GetEntity<AliveEntity>().data.SetEntityType(status ? EEntityType.Hero : EEntityType.NPC);
			if (heroEntity.GetEntity<AliveEntity>().characterMovement != null)
			{
				heroEntity.GetEntity<AliveEntity>().characterMovement.constrainToGround = status;
				heroEntity.GetEntity<AliveEntity>().characterMovement.detectCollisions = status;
			}
		}
	}

	public void SetPlayerEntityPositionAndRotation(Vector3 tangentVelocity, Quaternion newRotation, float deltaTime)
	{
		if (AzurWorld.playerMgr != null && AzurWorld.playerMgr.myPlayerId != -1)
		{
			CharacterMovement characterMovement = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(0).GetEntity<AliveEntity>().characterMovement;
			if (characterMovement != null)
			{
				characterMovement.Move(tangentVelocity, deltaTime);
			}
		}
	}

	public void SetPlayerEntityPositionAndRotation(Vector3 newPosition, Quaternion newRotation)
	{
		if (AzurWorld.playerMgr != null && AzurWorld.playerMgr.myPlayerId != -1)
		{
			EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(0);
			if (heroEntity.GetEntity<AliveEntity>().characterMovement != null)
			{
				heroEntity.GetEntity<AliveEntity>().characterMovement.SetPositionAndRotation(newPosition, newRotation);
			}
		}
	}

	public void StopPreview()
	{
		SetPlayerEntityGravityStatus(status: true);
		IsPreviewing = false;
		m_RailGroup.IsPreviewing = false;
		Object.Destroy(this);
	}

	private void LateUpdate()
	{
		if (!IsPreviewing || m_RailGroup == null || m_Target == null || m_OrderedRails == null)
		{
			return;
		}
		if (m_StartDelayFrames > 0)
		{
			m_StartDelayFrames--;
			return;
		}
		while (m_CurrentRailIndex < m_OrderedRails.Count)
		{
			RailEditorLine item = m_OrderedRails.get_Item(m_CurrentRailIndex).Item1;
			RailLineRenderer railLineRenderer = item?.GetComponent<RailLineRenderer>();
			if (railLineRenderer == null || railLineRenderer.PathLength <= 0f)
			{
				m_CurrentRailIndex++;
				m_CurrentDis = 0f;
				m_UseDirectSet = true;
				continue;
			}
			float pathLength = railLineRenderer.PathLength;
			float fadeByDis = railLineRenderer.GetFadeByDis(m_CurrentDis, m_Resolution);
			float speedForT = GetSpeedForT(item, fadeByDis);
			m_CurrentDis += Time.fixedDeltaTime * speedForT;
			if (m_CurrentDis >= pathLength)
			{
				m_CurrentRailIndex++;
				m_CurrentDis = 0f;
				m_UseDirectSet = true;
				continue;
			}
			fadeByDis = railLineRenderer.GetFadeByDis(m_CurrentDis);
			Vector3 position = railLineRenderer.GetPosition(fadeByDis);
			Quaternion rotation = railLineRenderer.GetRotation(fadeByDis);
			if (m_UseDirectSet)
			{
				m_Target.position = position;
				m_Target.rotation = rotation;
				m_UseDirectSet = false;
			}
			else
			{
				float t = 1f - Mathf.Exp((0f - m_SmoothSpeed) * Time.deltaTime);
				Vector3 position2 = Vector3.Lerp(m_Target.position, position, t);
				m_Target.position = position2;
				m_Target.rotation = Quaternion.Slerp(m_Target.rotation, rotation, t);
			}
			return;
		}
		StopPreview();
	}

	private float GetSpeedForT(RailEditorLine rail, float t)
	{
		List<RailEditorControlPoints> controlPointsOrdered = GetControlPointsOrdered(rail);
		if (controlPointsOrdered == null || controlPointsOrdered.Count == 0)
		{
			return Mathf.Max(0.01f, rail.speed);
		}
		float result = Mathf.Max(0.01f, rail.speed);
		int index;
		if (rail.isClosed)
		{
			index = (int)(t * (float)controlPointsOrdered.Count) % controlPointsOrdered.Count;
		}
		else
		{
			int num = Mathf.Max(1, controlPointsOrdered.Count - 1);
			index = Mathf.Min(Mathf.FloorToInt(t * (float)num), num - 1);
			index = Mathf.Clamp(index, 0, controlPointsOrdered.Count - 1);
		}
		float num2 = controlPointsOrdered.get_Item(index)?.speed ?? 0f;
		if (!(num2 > 0f))
		{
			return result;
		}
		return num2;
	}

	private static List<RailEditorControlPoints> GetControlPointsOrdered(RailEditorLine rail)
	{
		if (rail == null)
		{
			return null;
		}
		List<(int, RailEditorControlPoints)> list = new List<(int, RailEditorControlPoints)>();
		for (int i = 0; i < rail.transform.childCount; i++)
		{
			Transform child = rail.transform.GetChild(i);
			if (!(child == null))
			{
				RailEditorControlPoints component = child.GetComponent<RailEditorControlPoints>();
				if (!(component == null) && int.TryParse(child.name, out var result))
				{
					list.Add((result, component));
				}
			}
		}
		list.Sort(((int id, RailEditorControlPoints cp) a, (int id, RailEditorControlPoints cp) b) => a.id.CompareTo(b.id));
		List<RailEditorControlPoints> list2 = new List<RailEditorControlPoints>(list.Count);
		foreach (var item2 in list)
		{
			RailEditorControlPoints item = item2.Item2;
			list2.Add(item);
		}
		return list2;
	}

	private List<(RailEditorLine line, int id)> GetRailsOrdered()
	{
		if (m_RailGroup == null)
		{
			return null;
		}
		List<(RailEditorLine, int)> list = new List<(RailEditorLine, int)>();
		for (int i = 0; i < m_RailGroup.transform.childCount; i++)
		{
			Transform child = m_RailGroup.transform.GetChild(i);
			if (!(child == null))
			{
				RailEditorLine component = child.GetComponent<RailEditorLine>();
				if (!(component == null) && int.TryParse(child.name, out var result))
				{
					list.Add((component, result));
				}
			}
		}
		list.Sort(((RailEditorLine line, int id) a, (RailEditorLine line, int id) b) => a.id.CompareTo(b.id));
		return list;
	}
}
