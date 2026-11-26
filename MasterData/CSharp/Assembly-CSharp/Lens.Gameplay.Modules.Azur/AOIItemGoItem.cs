using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Text;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemGoItem : AOIItemBase, ILoadPriorityAccessor, IExcludeDataAccessor, IWorldInstanceCreatedCallback
{
	private int m_InstanceId;

	private bool m_NeedLoadInLoading;

	private IWorldInstanceCreatedCallback m_DefaultCallback;

	private bool m_IsAirWall;

	public EAOIExcludeType excludeType
	{
		get
		{
			if (m_AOIBaseInfo.createSource != EAOIItemCreateSource.Playable)
			{
				return EAOIExcludeType.None;
			}
			return EAOIExcludeType.Playable;
		}
	}

	public int excludeId
	{
		get
		{
			if (m_AOIBaseInfo.createSource != EAOIItemCreateSource.Playable)
			{
				return 0;
			}
			return m_AOIBaseInfo.createSourceExpandData;
		}
	}

	public LoadPriority loadPriority { get; private set; }

	public IDynamicLoadPriorityProvider dynamicLoadPriorityProvider { get; private set; }

	public override void OnReset()
	{
		m_NeedLoadInLoading = false;
		m_DefaultCallback = null;
		loadPriority = LoadPriority.Low;
		dynamicLoadPriorityProvider = null;
		base.OnReset();
	}

	public override bool IsEntityCreated()
	{
		return m_InstanceId > 0;
	}

	public override bool NeedLoadedInLoading(List<int> worldMapWhiteList)
	{
		return m_NeedLoadInLoading;
	}

	public override int GetLogicId()
	{
		if (m_UserData.guid > 0)
		{
			return m_UserData.guid;
		}
		return m_UserData.spawnerId;
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_NeedLoadInLoading = true;
		m_DefaultCallback = m_UserData.callback;
		m_UserData.callback = this;
		loadPriority = m_UserData.loadPriority;
		dynamicLoadPriorityProvider = m_UserData.dynamicLoadPriorityProvider;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_UserData.spawnerId);
		m_IsAirWall = data.objectType == 71 || data.objectType == 70;
	}

	protected override void OnItemInRange()
	{
		if (m_InstanceId <= 0)
		{
			LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(-1f);
			if (m_IsAirWall)
			{
				m_UserData.forceSyncLoad = ACF.HasFlag(Macro.forceSyncLoadAssetMask, 1);
			}
			else
			{
				m_UserData.forceSyncLoad = false;
			}
			AzurWorld.WorldInstanceMgr.TryCreateInstance<WorldInstance>(m_UserData, out m_InstanceId, finalLoadPriority);
		}
	}

	private void OnInstanceComplete(IWorldInstance instanceComp)
	{
		WorldInstance worldInstance = instanceComp as WorldInstance;
		if (!(worldInstance == null))
		{
			worldInstance.gameObject.name = ZString.Format("{0}-{1}", m_UserData.guid, m_UserData.spawnerId);
			worldInstance.SetAOIDist(m_Dist3D, m_Dist2D);
			m_DefaultCallback?.OnWorldInstanceCreated(instanceComp);
		}
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnInstanceComplete(worldInstance);
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		if (m_InstanceId > 0)
		{
			AzurWorld.WorldInstanceMgr.DestroyInstance(m_InstanceId);
			m_InstanceId = 0;
		}
	}

	protected override void OnDistUpdateChange()
	{
		if (m_InstanceId > 0 && AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(m_InstanceId, out var instanceComp))
		{
			instanceComp.SetAOIDist(m_Dist3D, m_Dist2D);
		}
	}
}
