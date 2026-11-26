using System;
using Azur.Gameplay.World.Service;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class WorldItemServerInstanceComponent : AzurUnitComponent
{
	internal sealed class CreateRequest : INeedSvrConfirmCreate, IClass
	{
		private WorldItemServerInstanceComponent m_Owner;

		private int m_Sid;

		private ulong m_Guid;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Initialize(WorldItemServerInstanceComponent owner, int sid, ulong guid)
		{
			m_Owner = owner;
			m_Sid = sid;
			m_Guid = guid;
		}

		public void OnReset()
		{
			m_Owner = null;
			m_Sid = 0;
			m_Guid = 0uL;
		}

		public void Release()
		{
			AzurWorld.AOI?.TryCancelWorldItemCreate(m_Guid, this);
			m_Owner = null;
			ClassManager.Free(this);
		}

		public int GetSID()
		{
			if (m_Owner == null || !m_Owner.m_IsActive)
			{
				return 0;
			}
			return m_Sid;
		}

		public void SendResult(ulong requestGuid, int errorCode, object msgData)
		{
			if (m_Owner != null && m_Owner.m_NetworkRequest.classObj == this)
			{
				m_Owner.ClearNetworkRequest();
			}
		}
	}

	private bool m_IsActive;

	private bool m_WantsInstance;

	private ulong m_AppliedAgentUid;

	private ClassHandler<CreateRequest> m_NetworkRequest;

	public WorldItemServerCreateContext CreateContext { get; private set; }

	public ulong RequestGuid => CreateContext.GetRequestGuid();

	public bool HasServerInstance
	{
		get
		{
			MultipleAoiRecord record;
			return TryGetServerRecord(out record);
		}
	}

	public ulong ServerAgentUid
	{
		get
		{
			if (!TryGetServerRecord(out var record))
			{
				return 0uL;
			}
			return record.agentUid;
		}
	}

	public ulong EntityUuid
	{
		get
		{
			if (!TryGetServerRecord(out var record))
			{
				return 0uL;
			}
			return record.entityGuid;
		}
	}

	private WorldItem Owner => m_Target as WorldItem;

	public bool RequiresServerConfirmation
	{
		get
		{
			if (!m_IsActive || !CreateContext.IsValid || AzurWorld.AOI == null || !AzurWorld.AOI.IsServerItemSyncEnabled)
			{
				return false;
			}
			return true;
		}
	}

	public event Action InstanceStateChanged;

	protected override void OnCreate()
	{
		CreateContext = (m_Target as WorldItem)?.ServerCreateContext ?? default(WorldItemServerCreateContext);
		m_IsActive = true;
		m_WantsInstance = false;
		m_AppliedAgentUid = 0uL;
		RegisterOwner();
	}

	protected override void OnDispose()
	{
		ReleaseServerInstance();
		AzurWorld.service?.UnregisterServerItem(RequestGuid, this);
		ClearNetworkRequest();
		m_IsActive = false;
		m_AppliedAgentUid = 0uL;
		CreateContext = default;
		InstanceStateChanged = null;
	}

	private void RegisterOwner()
	{
		if (m_IsActive && CreateContext.IsValid)
		{
			AzurWorld.service?.RegisterServerItem(RequestGuid, this);
		}
	}

	private bool TryGetServerRecord(out MultipleAoiRecord record)
	{
		record = null;
		if (m_IsActive && CreateContext.IsValid && AzurWorld.service != null)
		{
			return AzurWorld.service.TryGetServerItemRecord(RequestGuid, CreateContext.ObjType, out record);
		}
		return false;
	}

	private void ClearNetworkRequest()
	{
		CreateRequest classObj = m_NetworkRequest.classObj;
		m_NetworkRequest.Reset();
		classObj?.Release();
	}

	public void RequestServerInstance()
	{
		RegisterOwner();
		if (RequiresServerConfirmation && Owner != null && !m_WantsInstance)
		{
			m_WantsInstance = true;
			ClearNetworkRequest();
			CreateRequest createRequest = ClassManager.Get<CreateRequest>();
			createRequest.Initialize(this, Owner.DefaultAOIContainerId, RequestGuid);
			m_NetworkRequest = new ClassHandler<CreateRequest>(createRequest);
			WorldAOIMgr.AddCreateWorldObj(RequestGuid, createRequest);
		}
	}

	public bool EnsureServerInstance(out ulong entityUuid)
	{
		entityUuid = 0uL;
		if (m_WantsInstance && TryGetServerRecord(out var record))
		{
			entityUuid = record.entityGuid;
			OnServerAppear(record);
			return true;
		}
		return false;
	}

	public void OnServerAppear(MultipleAoiRecord record)
	{
		if (m_IsActive && record.entityGuid == RequestGuid && record.objType == CreateContext.ObjType && record.agentUid != 0L)
		{
			bool flag = m_AppliedAgentUid != 0;
			m_AppliedAgentUid = record.agentUid;
			if (!flag)
			{
				InstanceStateChanged?.Invoke();
			}
		}
	}

	public void OnServerDisappear(ulong agentUid)
	{
		if (m_IsActive && (m_AppliedAgentUid == 0L || m_AppliedAgentUid == agentUid))
		{
			bool flag = m_AppliedAgentUid != 0;
			m_AppliedAgentUid = 0uL;
			if (flag)
			{
				InstanceStateChanged?.Invoke();
			}
		}
	}

	public void ReleaseServerInstance()
	{
		if (m_IsActive && m_WantsInstance)
		{
			m_WantsInstance = false;
			ClearNetworkRequest();
			WorldAOIMgr.EnqueueDeleteWorldObj(RequestGuid);
		}
	}

	internal void OnServerSceneCleared()
	{
		ClearNetworkRequest();
		m_WantsInstance = false;
		m_AppliedAgentUid = 0uL;
	}
}
