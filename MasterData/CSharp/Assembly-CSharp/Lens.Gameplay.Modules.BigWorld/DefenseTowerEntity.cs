using System.Threading;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Pathfinding;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DefenseTowerEntity : KiBoVersusBaseEntity
{
	public new TowerData data;

	public new TowerHandler handler;

	public override string className => "DefenseTowerEntity";

	public override TDPet config => data.config;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as TowerData;
		this.handler = (TowerHandler)handler;
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitMoveType();
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void ResetAttr(bool refreshSkillData)
	{
		base.ResetAttr(refreshSkillData);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.model[0].GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		await base.InitCom(_token);
		GameObject gameObject = model.gameObject;
		if (gameObject != null)
		{
			gameObject.name = data.campType.ToString() + $"DefenseTower-{data.configId}-{data.entityId}";
		}
		AzurWorld.Instance.SetEntityAttachToNode(BindHandle, "[Node-BattleField]");
		for (int i = 0; i < data.config.moveType.Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)data.config.moveType.get_Item(i));
		}
		data.controlProperty.SetDefaultMoveType((ControlProperty.EMoveType)data.config.defaultMoveType);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token);
		await AddSystem(ClassManager.Get<TowerControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveSkillSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
		await AddSystem(ClassManager.Get<FloatingBarSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		await base.InitSystem(_token);
		NavmeshCut navmeshCut = data.transform.gameObject.GetComponent<NavmeshCut>();
		if ((Object)(object)navmeshCut == null)
		{
			navmeshCut = data.transform.gameObject.AddComponent<NavmeshCut>();
		}
		if (model is ICollider collider)
		{
			CapsuleCollider capsuleCollider = collider.GetCollider(null) as CapsuleCollider;
			navmeshCut.center = capsuleCollider.center;
			navmeshCut.type = NavmeshCut.MeshType.Capsule;
			navmeshCut.useRotationAndScale = true;
			navmeshCut.circleRadius = characterMovement.radius;
			navmeshCut.height = characterMovement.height;
		}
		UpdateNetworkState();
		RefreshKiBoControlState();
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
	}

	protected override void OnChangePlayerNetworkStateHandler()
	{
		base.OnChangePlayerNetworkStateHandler();
	}

	private void RefreshKiBoControlState()
	{
		AddSkillSystem();
		if (!data.isMainControl)
		{
			RemoveSystem<AliveGraphSystem>();
			ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
			return;
		}
		ServiceProxy.Instance.Get<AttributeService>().RegisterEntityWatchers(_bindHandle);
		if (GetSystem<AliveGraphSystem>() == null)
		{
			AddSystem(ClassManager.Get<AliveGraphSystem>());
		}
	}

	public override void DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType == ESyncServerDataType.EntityLevel)
		{
			SyncLevelData syncLevelData = serverData as SyncLevelData;
			data.SetLevel(syncLevelData.level);
		}
	}

	public override void OnDead()
	{
		base.OnDead();
	}
}
