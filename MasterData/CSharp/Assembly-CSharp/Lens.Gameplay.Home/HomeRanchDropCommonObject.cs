using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Home;

public class HomeRanchDropCommonObject : HomeObjectBase, IHomeAOI, IFrameUpdate, IComparable<IHomeAOI>
{
	private const string DROP_PREFAB_PATH = "FieldItemSpecial/HomeDrop/pre_home_crop_upbagdrop.prefab";

	private uint InstanceTargetId;

	private DropItem DropItemCommon;

	private int m_ModelVersion;

	private bool m_IsLoading;

	private bool m_IsDisposed;

	private int m_TimerId;

	public override EHomeObjectType HomeObjectType => EHomeObjectType.RanchDrop;

	public HomeRanchDropCommonData DropData { get; private set; }

	public EAOIGroupType GroupType => EAOIGroupType.RanchDrop;

	public EAOIEntityType EntityType => EAOIEntityType.RanchDrop;

	public int ObjectId { get; set; }

	public Vector3 Position => GetPosition();

	public Vector2Int CellPosition { get; set; }

	public bool IsInAOIRange { get; set; }

	public int LastUpdateFrame { get; set; }

	public IAOIHandler AOIHandler { get; set; }

	public float DistanceToPlayer { get; set; }

	public int MaxDistanceAOI
	{
		get
		{
			if (AppConfigManager.IsPcPlatform)
			{
				return 900;
			}
			return 600;
		}
		set
		{
		}
	}

	public EAOILodLevel LodLevel { get; set; }

	protected override void OnInit()
	{
		OnUnLoadModel();
		m_IsDisposed = false;
		IsInAOIRange = false;
		AOIHandler = null;
		ObjectId = 0;
		CellPosition = default;
		LastUpdateFrame = 0;
		DistanceToPlayer = 0f;
		m_TimerId = 0;
		LodLevel = EAOILodLevel.None;
	}

	public Vector3 GetPosition()
	{
		return DropData.Pos;
	}

	public override void OnSetData(IHomeObjectData data)
	{
		if (data is HomeRanchDropCommonData dropData)
		{
			DropData = dropData;
		}
	}

	internal void OnLoadModel()
	{
		if (m_IsDisposed || m_IsLoading || InstanceTargetId != 0)
		{
			return;
		}
		m_IsLoading = true;
		int modelVersion = ++m_ModelVersion;
		LoadPriority priority = AssetLoadPriority.GetPriority("Home_Ranch_Falls");
		uint instanceTargetId = PrefabManager.Instance.InstantiateAsync("FieldItemSpecial/HomeDrop/pre_home_crop_upbagdrop.prefab", EAssetOperationModule.None, (uint instanceId, GameObject obj) =>
		{
			if (m_IsDisposed || m_ModelVersion != modelVersion)
			{
				PrefabManager.Instance.Destroy(instanceId);
			}
			else
			{
				m_IsLoading = false;
				InstanceTargetId = instanceId;
				if (obj == null)
				{
					OnDropRecycle(null);
				}
				else
				{
					obj.transform.SetParent(AzurWorld.HomeMgr.root.transform);
					DropItemCommon = obj.GetComponent<DropItem>();
					if (DropItemCommon == null)
					{
						MJLog.LogError("牧场演出袋子缺少 DropItem: {0}", "FieldItemSpecial/HomeDrop/pre_home_crop_upbagdrop.prefab", ELogModule.Home);
						OnDropRecycle(obj);
					}
					else
					{
						obj.transform.position = DropData.Pos;
						if (m_TimerId != 0)
						{
							TimerMgr.instance.Stop(m_TimerId);
							m_TimerId = 0;
						}
						m_TimerId = TimerMgr.instance.Once((float _) =>
						{
							DropItemCommon.UnLockFollow();
							DropItemCommon.noFollow = true;
							DropItemCommon.SetDropItemData(0.1f, 0f, DropData.Pos, UnityEngine.Random.Range(0f, 360f), null, (GameObject go) =>
							{
								if (!m_IsDisposed && m_ModelVersion == modelVersion && DropItemCommon != null && DropItemCommon.gameObject == go)
								{
									OnDropRecycle(go);
								}
							});
						}, DropData.RecycleDuration, "HomeRanchDropCommonObject");
					}
				}
			}
		}, AzurWorld.HomeMgr.DynaNode, priority);
		if (!m_IsDisposed && m_ModelVersion == modelVersion)
		{
			InstanceTargetId = instanceTargetId;
		}
	}

	private void OnDropRecycle(GameObject go)
	{
		HomeRanchDropCommonData dropData = DropData;
		dropData.RecycleCallback?.Invoke(dropData.DropGuid, this);
	}

	protected void OnUnLoadModel()
	{
		m_ModelVersion++;
		m_IsLoading = false;
		DropItemCommon = null;
		if (m_TimerId != 0)
		{
			TimerMgr.instance.Stop(m_TimerId);
		}
		m_TimerId = 0;
		if (InstanceTargetId != 0)
		{
			PrefabManager.Instance.Destroy(InstanceTargetId);
		}
		InstanceTargetId = 0u;
	}

	protected override void OnDispose()
	{
		m_IsDisposed = true;
		OnUnLoadModel();
		DropData = default;
		IsInAOIRange = false;
		AOIHandler = null;
	}

	public void UpdateFrame(int frameIndex)
	{
	}

	public int CompareTo(IHomeAOI other)
	{
		return DistanceToPlayer.CompareTo(other.DistanceToPlayer);
	}

	public void OnInitAOIRange()
	{
	}

	public void OnEnterAOIRange()
	{
		OnLoadModel();
	}

	public void OnExitAOIRange()
	{
	}

	public void OnCellChanged(Vector2Int oldCell, Vector2Int newCell)
	{
	}

	public void OnLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
	}
}
