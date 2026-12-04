using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public abstract class PerfectCullingBakingBehaviour : MonoBehaviour
{
	public enum EOutOfBoundsBehaviour
	{
		ClampToNearestCell,
		Cull,
		IgnoreDoNothing
	}

	[Tooltip("Try to find a non-empty cell if we hit an empty one?")]
	public bool searchForNonEmptyCells;

	[Tooltip("What should happen if we encounter an empty cell? Cull everything or make everything visible?")]
	public EEmptyCellCullBehaviour emptyCellCullBehaviour;

	[Tooltip("Should this volume be culled if the camera is not inside it or should the camera position be clamped to the nearest cell?")]
	public EOutOfBoundsBehaviour outOfBoundsBehaviour;

	private IActiveSamplingProvider[] m_activeSamplingProviders;

	[SerializeField]
	public PerfectCullingBakeGroup[] bakeGroups = Array.Empty<PerfectCullingBakeGroup>();

	[SerializeField]
	public List<Renderer> additionalOccluders = new List<Renderer>();

	[NonSerialized]
	public int TotalVertexCount;

	private bool[] m_renderersState;

	public virtual PerfectCullingBakeData BakeData { get; }

	public IActiveSamplingProvider[] QuerySamplingProviders()
	{
		return GetComponentsInChildren<IActiveSamplingProvider>();
	}

	public void InitializeAllSamplingProviders()
	{
		m_activeSamplingProviders = GetComponentsInChildren<IActiveSamplingProvider>();
		DefaultSamplingProvider.InitializeSamplingProvider();
		IActiveSamplingProvider[] activeSamplingProviders = m_activeSamplingProviders;
		for (int i = 0; i < activeSamplingProviders.Length; i++)
		{
			activeSamplingProviders[i].InitializeSamplingProvider();
		}
	}

	public bool SamplingProvidersIsPositionActive(Vector3 pos)
	{
		switch (DefaultSamplingProvider.IsSamplingPositionActive(this, pos))
		{
		case DefaultSamplingProvider.Result.IncludeCell:
			return true;
		case DefaultSamplingProvider.Result.ExcludeCell:
			return false;
		default:
		{
			IActiveSamplingProvider[] activeSamplingProviders = m_activeSamplingProviders;
			for (int i = 0; i < activeSamplingProviders.Length; i++)
			{
				if (!activeSamplingProviders[i].IsSamplingPositionActive(this, pos))
				{
					return false;
				}
			}
			return true;
		}
		}
	}

	public virtual void Start()
	{
		TotalVertexCount = 0;
		m_renderersState = new bool[bakeGroups.Length];
		PerfectCullingBakeGroup[] array = bakeGroups;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Init();
		}
	}

	public void QueueToggleAllRenderers(bool state)
	{
		if (m_renderersState != null)
		{
			for (int i = 0; i < bakeGroups.Length; i++)
			{
				m_renderersState[i] = state;
			}
		}
	}

	public void QueueToggleRenderer(int index, bool state, out PerfectCullingBakeGroup modifiedBakeGroup)
	{
		m_renderersState[index] = state;
		modifiedBakeGroup = bakeGroups[index];
	}

	public void ExecuteQueue(bool forceNullCheck = false)
	{
		for (int i = 0; i < bakeGroups.Length; i++)
		{
			bakeGroups[i].Toggle(m_renderersState[i], forceNullCheck);
		}
	}

	public virtual void SetBakeData(PerfectCullingBakeData bakeData)
	{
		throw new NotImplementedException();
	}

	public virtual List<Vector3> GetSamplingPositions(Space space = Space.Self)
	{
		throw new NotImplementedException();
	}

	public virtual void GetIndicesForWorldPos(Vector3 worldPos, List<ushort> indices)
	{
		throw new NotImplementedException();
	}

	public virtual int GetIndexForWorldPos(Vector3 worldPos, out bool isOutOfBounds)
	{
		throw new NotImplementedException();
	}

	public virtual void GetIndicesForIndex(int index, List<ushort> indices)
	{
		BakeData.SampleAtIndex(index, indices);
	}

	public virtual bool PreBake()
	{
		throw new NotImplementedException();
	}

	public virtual void PostBake()
	{
		throw new NotImplementedException();
	}

	public virtual int GetBakeHash()
	{
		throw new NotImplementedException();
	}

	public virtual void CullAdditionalOccluders(ref HashSet<Renderer> additionalOccluders)
	{
		throw new NotImplementedException();
	}
}
