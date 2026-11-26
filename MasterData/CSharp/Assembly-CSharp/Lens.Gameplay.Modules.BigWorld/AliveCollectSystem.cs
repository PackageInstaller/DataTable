using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Gameplay.Tools.CutStoneTool.Runtime;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveCollectSystem : ISystem, IClass, IUpdate, ITransmit, IDeading
{
	private const string ASSET_PATH = "Config/CollectAnimation/ast_{0}_{1}.asset";

	private static bool s_enableGizmos;

	private EntityHandle m_entity;

	private List<AssetOperation> m_loadedAssets = new List<AssetOperation>();

	private CutStoneAsset m_cutStoneAsset;

	private Vector3 m_simulatePosition;

	private Quaternion m_simulateRotation;

	private Vector3 m_simulateScale;

	private Matrix4x4 m_destinationMatrix;

	private float deltaTime = 1f / 60f;

	private readonly RaycastHit[] results = new RaycastHit[8];

	private Vector3 lastPosition;

	private List<Vector3> m_path = new List<Vector3>();

	private Vector3 m_hitPoint = Vector3.zero;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AliveCollectSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public static void SwitchGizmos()
	{
		s_enableGizmos = !s_enableGizmos;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		InputManager.AddKeyListener(EInputKeyType.EMainBack, OnMainBack);
	}

	private void OnMainBack(bool ispress)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (s_enableGizmos)
		{
			for (int i = 0; i < m_path.Count - 1; i++)
			{
				VisualizeDebugManager.DrawLine(m_path.get_Item(i), m_path.get_Item(i + 1), Color.red);
			}
			VisualizeDebugManager.DrawSphere(m_hitPoint, 0.1f, 24, Color.blue);
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.StartMoveToCutStone:
		{
			AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
			m_hitPoint = Vector3.zero;
			StartMoveToCutStoneArgs startMoveToCutStoneArgs = args as StartMoveToCutStoneArgs;
			Vector3 destination = startMoveToCutStoneArgs.destination;
			int stoneId = startMoveToCutStoneArgs.stoneId;
			EntityHandle entity3 = EntityManager.GetEntity(stoneId);
			entity2.data.collectProperty?.SetCollectEntityId(stoneId);
			entity2.data.collectProperty?.SetTargetGuid(entity3.GetEntity<WorldEntity>()?.GetWorldGuid() ?? 0);
			entity2.data.collectProperty?.SetCollectType(startMoveToCutStoneArgs.collectType);
			entity2.data.collectProperty?.SetWeaponId(startMoveToCutStoneArgs.weaponId);
			entity2.data.collectProperty?.SetDestination(destination);
			entity2.data.collectProperty?.SetCollectComplete(collectComplete: false);
			AliveEntity entity4 = entity3.GetEntity<AliveEntity>();
			bool slidingMove = Vector3.Distance(destination, entity4.transform.position) >= Vector3.Distance(entity4.transform.position, entity2.transform.position);
			entity2.data.collectProperty?.SetSlidingMove(slidingMove);
			_ = startMoveToCutStoneArgs.slidingMove;
			using SetAIDestinationArgs setAIDestinationArgs = ClassManager.Get<SetAIDestinationArgs>();
			setAIDestinationArgs.destination = destination;
			setAIDestinationArgs.slidingMove = slidingMove;
			setAIDestinationArgs.arriveCallback = ArriveCallback;
			setAIDestinationArgs.failCallback = FailCallback;
			entity2.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
			BuildCollectPath(entity2, entity4, destination, startMoveToCutStoneArgs.collectType);
			ComputeHitPoint();
			break;
		}
		case ETransmitType.HitCollectionStepChange:
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			ComputeHitPoint();
			entity.handler.hitCollectionStepChangeHandler?.Invoke();
			break;
		}
		case ETransmitType.HitCollectionEnd:
			m_entity.GetEntity<AliveEntity>().data.ClearFreshBonesCallBack();
			break;
		}
	}

	private void FailCallback()
	{
		m_entity.GetEntity<AliveEntity>()?.data?.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
	}

	private void ArriveCallback()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		using WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>();
		weaponActiveTransmitArgs.hideEffect = false;
		weaponActiveTransmitArgs.show = false;
		weaponActiveTransmitArgs.weaponIndex = 0;
		entity.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
		entity.state.SetTrigger(entity.state.globalData.CutStone);
		entity.state.SetBool(entity.state.globalData.Run, v: false);
		entity.state.SetBool(entity.state.globalData.FastRun, v: false);
		entity.data.animator.SetBool(AnimParamHash.Running, value: false);
		entity.data.animator.SetBool(AnimParamHash.FastRunning, value: false);
	}

	public void OnDeading()
	{
	}

	public void OnReset()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMainBack, OnMainBack);
		for (int i = 0; i < m_loadedAssets.Count; i++)
		{
			m_loadedAssets.get_Item(i).Dispose();
		}
		m_loadedAssets.Clear();
	}

	private void OnLoadAssetSync(string path, Action<UnityEngine.Object, AssetOperation> handler)
	{
		_ = Macro.log;
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<UnityEngine.Object>(path, EAssetOperationModule.Battle);
		if (!assetOperation.Success && Macro.log)
		{
			Debug.LogError("load object failed:" + path);
		}
		m_loadedAssets.Add(assetOperation);
		handler?.Invoke(assetOperation.GetAsset<UnityEngine.Object>(), assetOperation);
	}

	private void BuildCollectPath(AliveEntity aliveEntity, AliveEntity stoneAliveEntity, Vector3 destination, ECollectType collectType)
	{
		string arg = "";
		switch (collectType)
		{
		case ECollectType.CutStone:
			arg = "Strike_Loop";
			break;
		case ECollectType.CutTree:
			arg = "Slash_Loop";
			break;
		}
		string path = $"Config/CollectAnimation/ast_{aliveEntity.data.configId}_{arg}.asset";
		OnLoadAssetSync(path, (UnityEngine.Object o, AssetOperation h) =>
		{
			m_cutStoneAsset = o as CutStoneAsset;
		});
		m_simulatePosition = destination;
		m_simulateRotation = Quaternion.LookRotation(stoneAliveEntity.transform.position - destination);
		m_destinationMatrix = Matrix4x4.TRS(m_simulatePosition, m_simulateRotation, aliveEntity.transform.localScale);
		m_path.Clear();
		if (m_cutStoneAsset != null)
		{
			for (int num = 0; num < m_cutStoneAsset.l2wMatrixs.Count; num++)
			{
				Matrix4x4 matrix4x = m_cutStoneAsset.l2wMatrixs.get_Item(num);
				Matrix4x4 matrix4x2 = m_destinationMatrix * matrix4x * m_cutStoneAsset.hitPointLocalToWorldMatrix;
				Vector3 item = new Vector3(matrix4x2.m03, matrix4x2.m13, matrix4x2.m23);
				m_path.Add(item);
			}
		}
	}

	private void ComputeHitPoint()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.collectProperty?.SetHaveHitPoint(haveHitPoint: false);
		for (int i = 0; i < m_path.Count - 1; i++)
		{
			if (i <= 1)
			{
				continue;
			}
			Vector3 vector = m_path.get_Item(i + 1);
			Vector3 vector2 = m_path.get_Item(i);
			float maxDistance = Vector3.Distance(vector2, vector);
			int num = 0;
			if (m_cutStoneAsset.collectType == ECollectType.CutStone && i == m_cutStoneAsset.hitPointAnimationFrameIndex)
			{
				maxDistance = 2f;
				num = Physics.SphereCastNonAlloc(vector2, 0.1f, Vector3.down, results, maxDistance, 512);
			}
			else
			{
				num = Physics.SphereCastNonAlloc(vector2, 0.1f, (vector - vector2).normalized, results, maxDistance, 512);
			}
			if (num <= 0)
			{
				continue;
			}
			for (int j = 0; j < num; j++)
			{
				RaycastHit raycastHit = results[j];
				if (raycastHit.collider.isTrigger)
				{
					continue;
				}
				PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(raycastHit.collider);
				if (entityFromCollider.entityHandle != null && entityFromCollider.entityHandle.entity.data.entityId == entity.data.collectProperty.collectEntityId)
				{
					Vector3 hitPoint = raycastHit.point;
					if (raycastHit.point == Vector3.zero)
					{
						hitPoint = entityFromCollider.entityHandle.entity.transform.position;
					}
					m_hitPoint = hitPoint;
					entity.data.collectProperty?.SetHaveHitPoint(haveHitPoint: true);
					entity.data.collectProperty?.SetHitPoint(hitPoint);
					return;
				}
			}
		}
	}
}
