using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroScenePlayerAvatar : TViewEntity
{
	public const string AvatarPrefabPath = "Res/03_Prefabs/Common/Misc/VirtualPlayerAvatar.prefab";

	private NullableTransformAgent _transform;

	private EventAnimator _animator;

	private Entity _objectEntity;

	public GetFirstHeroMoveComponent moveComponent { get; private set; }

	public override TransformAgent transform => _transform;

	public override CfgPhysicalEntity cfgEntity => TableCenter.physicalEntity.Get(10010101);

	public override bool isMoving => Singleton<GetFirstHeroModule>.Instance.mainController.gamepadCtrl.isMoving;

	public override int id => 0;

	public override int mcid => 0;

	public override int mapUIEntityCid => 0;

	public override string name => string.Empty;

	public override int viewRange => 0;

	public override int viewAngle => 360;

	public override int bodyBlockRadius => 30;

	public override float defaultMeterSpeed => 3f;

	public override Vector3 unityPosOfData => transform.position;

	public override Quaternion unityRotationOfData => transform.rotation;

	public override TNavigationController navigationCtrl => null;

	public override IReadOnlyList<int> offeredQuests => null;

	public override bool hasBuildinInteract => false;

	public override bool isPlayerAvatarEntity => true;

	public override bool isAvailable => true;

	public EntityBindPointComponent bindPointComponent { get; private set; }

	public async UniTask Load(Transform holder)
	{
		if (_transform == null)
		{
			_transform = ClassPool.Get<NullableTransformAgent>();
			_animator = ClassPool<EventAnimator>.Get();
			moveComponent = AddComponentWithPool<GetFirstHeroMoveComponent>(ETComponentType.EntityMove);
			bindPointComponent = AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		}
		if (_objectEntity != null)
		{
			LogGame.LogError("实体模型已加载，重复加载");
			return;
		}
		string entityLoadPath = GetEntityLoadPath();
		_objectEntity = ManagerCenter.Entity.Get(entityLoadPath, (int)GetGroupType());
		EntityLoadState entityLoadState = await _objectEntity.Load();
		if (entityLoadState != EntityLoadState.Error && !(_objectEntity.gameObject == null) && _transform != null)
		{
			Transform transform = _objectEntity.gameObject.transform;
			EntityDriver component = transform.GetComponent<EntityDriver>();
			if (component != null)
			{
				component.defaultAudioSheet = cfgEntity.DefaultAudioSheet;
			}
			_transform.Value = transform;
			transform.SetParent(holder, worldPositionStays: false);
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, entityLoadState);
			moveComponent.StickCloseToGround();
		}
	}

	public override string GetEntityLoadPath()
	{
		return "Res/03_Prefabs/Common/Misc/VirtualPlayerAvatar.prefab";
	}

	public override AnimatorAgent GetAnimator()
	{
		return _animator;
	}

	public override void UpdatePosToData(Vector3 position)
	{
	}

	public override EntityPoolGroupType GetGroupType()
	{
		return EntityPoolGroupType.SmallPetEntity;
	}

	public override void Dispose()
	{
		if (_objectEntity != null)
		{
			ManagerCenter.Entity.HideEntity(_objectEntity);
			_objectEntity = null;
		}
		base.Dispose();
	}

	protected override void OnDispose()
	{
		bindPointComponent = null;
		if (_transform != null)
		{
			ClassPool.Put(_transform);
			_transform = null;
		}
		if (_animator != null)
		{
			ClassPool.Put(_animator);
			_animator = null;
		}
	}
}
