using System;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class MeshData : PoolClass<MeshData>
{
	public AssetHandle meshHandle;

	public Mesh colliderMesh;

	public Collider collider;

	public ColliderConfigData2SOData colliderSOData;

	public Action callback;

	public MeshDataLoadType meshDataLoadType;

	public int colliderID = -1;

	public int loadRequestId;

	public int currentLodMeshId;

	public int refCount;

	public ref ColliderInfo2Runtime colliderInfo2 => ref colliderSOData.GetColliderInfo(colliderID);

	protected override void OnRelease()
	{
		colliderID = 0;
		loadRequestId++;
		currentLodMeshId = 0;
		meshHandle = null;
		colliderMesh = null;
		collider = null;
		callback = null;
		refCount = 0;
		colliderSOData = null;
		meshDataLoadType = MeshDataLoadType.None;
	}
}
