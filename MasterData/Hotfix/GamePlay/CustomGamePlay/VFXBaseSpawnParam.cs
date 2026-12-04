using System;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[PreallocateVFXParam(80)]
public class VFXBaseSpawnParam : IResetable
{
	public uint VFXTypeId;

	public int VFXIndexId;

	public long VFXIndex;

	public float3 Position;

	public quaternion Rotation;

	public float3 Scale;

	public uint ReceiverEntityId;

	public uint SpawnerEntityId;

	public EEffectTeamType EffectTeamType;

	public Transform? Parent;

	public VFXBaseSpawnDebugInfo DebugInfo;

	public string SocketName;

	public float3 BiasPosition;

	public quaternion BiasRotation;

	public bool IsNeedParentSocket = true;

	private CachedActionList<IVFX> m_CompletedActionT;

	public event Action<IVFX> CompletedAction
	{
		add
		{
			if (m_CompletedActionT == null)
			{
				m_CompletedActionT = CachedActionList<IVFX>.CreateWithGlobalCache();
			}
			m_CompletedActionT.Add(value);
		}
		remove
		{
			m_CompletedActionT?.Remove(value);
		}
	}

	public void InvokeCompletionEvent(IVFX vfx)
	{
		if (m_CompletedActionT != null)
		{
			m_CompletedActionT.Invoke(vfx);
			m_CompletedActionT.Clear();
		}
	}

	public virtual void Reset()
	{
		VFXTypeId = 0u;
		VFXIndexId = 0;
		Position = float3.zero;
		Rotation = quaternion.identity;
		Scale = new float3(1f, 1f, 1f);
		ReceiverEntityId = (SpawnerEntityId = 0u);
		Parent = null;
		EffectTeamType = EEffectTeamType.Default;
		DebugInfo = default;
		BiasPosition = float3.zero;
		BiasRotation = quaternion.identity;
		IsNeedParentSocket = true;
		SocketName = string.Empty;
		if (m_CompletedActionT != null)
		{
			m_CompletedActionT.Clear();
		}
	}
}
