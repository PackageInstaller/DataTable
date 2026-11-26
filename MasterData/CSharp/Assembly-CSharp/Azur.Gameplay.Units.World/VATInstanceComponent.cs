using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

[Obsolete]
public class VATInstanceComponent : AzurUnitComponent
{
	private VATInstance m_Instance;

	private int m_VATInstanceId;

	public VATInstance Instance => m_Instance;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_VATInstanceId = 0;
		m_Instance = null;
	}

	public void OnInstanceDestroy()
	{
		m_Instance = null;
		m_VATInstanceId = 0;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public void Init(int worldInstanceId, ulong worldUnitId)
	{
		m_VATInstanceId = worldInstanceId;
		if (!AzurWorld.WorldInstanceMgr.TryGetWorldInstance<VATInstance>(m_VATInstanceId, out var instanceComp))
		{
			MJLog.LogError("VATInstanceComponent初始化失败, 没有找到对应ID的Instance: VATInstanceId: {0}", m_VATInstanceId, ELogModule.VAT);
			return;
		}
		m_Instance = instanceComp;
		m_Instance.SetWorldUnitId(worldUnitId);
		m_Instance.InitRVOController(EColliderDefinitionType.Npc);
	}

	public bool TryGetPosition(out Vector3 pos)
	{
		pos = Vector3.zero;
		if (!m_Instance)
		{
			return false;
		}
		pos = m_Instance.transform.position;
		return true;
	}
}
