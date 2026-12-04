using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelNormalEntity : LevelPlayRealityEntity
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiate_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public LevelNormalEntity _003C_003E4__this;

		public Transform holder;

		private EntityLoadState _003Cstate_003E5__2;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelNormalEntity levelNormalEntity = _003C_003E4__this;
			EntityLoadState result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				EntityLoadState result;
				switch (num)
				{
				default:
					awaiter2 = ((LevelPlayRealityEntity)levelNormalEntity).LoadAndInstantiate(holder).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0081;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015e;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d4;
					}
					IL_01d4:
					awaiter.GetResult();
					break;
					IL_0081:
					result = awaiter2.GetResult();
					_003Cstate_003E5__2 = result;
					if (_003Cstate_003E5__2 != EntityLoadState.Error && !(levelNormalEntity._objectEntity?.gameObject == null) && levelNormalEntity.dynEntity != null)
					{
						LevelEntityConfig levelEntityConfig = levelNormalEntity.dynEntity.levelEntityConfig;
						if (levelNormalEntity.dynEntity.cfgLevelEntity.ShowViewRange && levelEntityConfig.viewRange > 0 && levelEntityConfig.viewAngle > 0)
						{
							awaiter = levelNormalEntity.LoadViewRangeDisplay(levelEntityConfig.viewRange, levelEntityConfig.viewAngle).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_015e;
						}
						if (!levelNormalEntity.dynEntity.cfgLevelEntity.ShowDirection)
						{
							break;
						}
						awaiter = levelNormalEntity.LoadDirectionDisplay().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01d4;
					}
					result2 = EntityLoadState.Error;
					goto end_IL_000e;
					IL_015e:
					awaiter.GetResult();
					break;
				}
				var (num2, validBubbleIds) = levelNormalEntity._uiViewCom.waitShowBubble;
				levelNormalEntity._uiViewCom.waitShowBubble = default;
				if (num2 != 0)
				{
					levelNormalEntity.regionCtrl.entityAdditionalViewCtrl.StartEntityBubble(levelNormalEntity, num2, validBubbleIds).Forget();
				}
				result2 = _003Cstate_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private byte? _oldInteractType;

	private Entity _viewRangeEntity;

	private MaterialPropertyBlock _viewRangeMatBlock;

	private Entity _directionEntity;

	private EntityHeadIndicatorComponent _headIndicatorCom;

	private LevelMoveComponent _moveCom;

	private EntityUIViewComponent _uiViewCom;

	public override uint MaxStore => 100u;

	public DynLevelEntity dynEntity { get; protected set; }

	public override float x => dynEntity.x;

	public override float y => dynEntity.y;

	public override float z => dynEntity.z;

	public override int dirEuler => dynEntity.dirEuler;

	public override byte interactType => dynEntity.interactType;

	public override CfgPhysicalEntity cfgEntity => dynEntity.cfgLevelEntity;

	public override bool active => dynEntity.active;

	public override BVHBounds2D bvhBounds { get; set; }

	public override string name => dynEntity.name;

	public override int viewRange => dynEntity.levelEntityConfig.viewRange;

	public override int viewAngle => dynEntity.levelEntityConfig.viewAngle;

	public override int bodyBlockRadius => dynEntity.levelEntityConfig.obstacle?.maxDisToCenter ?? 0;

	public override bool hasBuildinInteract => HasInteractServiceInConfig();

	public override bool isMoving => _moveCom.isAutoMove;

	public override bool isCheckPoint => dynEntity.levelEntityConfig.paramMap.ContainsKey(EntityDynamicParamType.CheckPoint);

	public override bool isCheckPointActive => dynEntity.isCheckPointActive;

	public override bool isObstacleActive => dynEntity.isObstacleActive;

	public override bool isAvailable => true;

	public override int defaultAnimActionCid => dynEntity.curAnimationCid;

	public override int roomId => dynEntity.GetRoomId();

	public override bool isMannualTrackable
	{
		get
		{
			if (mapUIEntityCid == 0)
			{
				if (_headIndicatorCom != null)
				{
					return _headIndicatorCom.isQuestRelative;
				}
				return false;
			}
			return true;
		}
	}

	private void Init(DynLevelEntity dynEntity)
	{
		this.dynEntity = dynEntity;
	}

	public static LevelNormalEntity CreateEntity(DynLevelEntity dynEntity)
	{
		LevelNormalEntity levelNormalEntity = ClassPool<LevelNormalEntity>.Get();
		levelNormalEntity.Init(dynEntity);
		levelNormalEntity.OnEntityCreate();
		return levelNormalEntity;
	}

	public override DynLevelEntity GetDynLevelEntity()
	{
		return dynEntity;
	}

	public override LevelBuffHolder GetBuffHolder()
	{
		return dynEntity.buffHolder;
	}

	public override void EntityAddComponents()
	{
		_moveCom = AddComponentWithPool<LevelMoveComponent>(ETComponentType.EntityMove);
		_uiViewCom = AddComponentWithPool<EntityUIViewComponent>(ETComponentType.EntityUIView);
		AddComponentWithPool<LevelAnimationComponent>(ETComponentType.EntityAnimation);
		AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		AddComponentWithPool<LevelEntityAudioComponent>(ETComponentType.EntityAudio);
		AddComponentWithPool<LevelBuffDisplayComponent>(ETComponentType.EntityBuffDisplay);
		_headIndicatorCom = AddComponentWithPool<EntityHeadIndicatorComponent>(ETComponentType.EntityHeadIndicator);
	}

	public override string GetEntityLoadPath()
	{
		return PathConstant.GetEntityLevelPrefabPath(dynEntity.cfgLevelEntity.EntityAsset);
	}

	public override void SyncEntityPos(Vector3Logic curPos, Vector3Logic pathPoint1, Vector3Logic? pathPoint2, float speedRatio, EntityMoveDirType dirType, LevelMoveReason reason)
	{
		base.SyncEntityPos(curPos, pathPoint1, pathPoint2, speedRatio, dirType, reason);
		Vector3 vector;
		Vector3 pathPoint3;
		Vector3? pathPoint4;
		if (reason == LevelMoveReason.TakeElevator)
		{
			vector = GameMathUtil.LogicPos2UnityPos(dynEntity.x, dynEntity.y, dynEntity.z);
			pathPoint3 = GameMathUtil.LogicPos2UnityPos(pathPoint1);
			pathPoint4 = ((!pathPoint2.HasValue) ? ((Vector3?)null) : new Vector3?(GameMathUtil.LogicPos2UnityPos(pathPoint2.Value)));
		}
		else
		{
			vector = LevelPlayUtil.GetAdjustedPosByGround(dynEntity.x, dynEntity.y, dynEntity.z);
			pathPoint3 = LevelPlayUtil.GetAdjustedPosByGround(pathPoint1);
			pathPoint4 = ((!pathPoint2.HasValue) ? ((Vector3?)null) : new Vector3?(LevelPlayUtil.GetAdjustedPosByGround(pathPoint2.Value)));
		}
		LevelMoveComponent moveComponent = this.GetMoveComponent();
		switch (reason)
		{
		case LevelMoveReason.TakeElevator:
			moveComponent.SetSmoothMoveTarget(vector, speedRatio, dirType);
			break;
		case LevelMoveReason.Move:
			moveComponent.AutoMoveOnPath(vector, pathPoint3, pathPoint4, speedRatio, dirType);
			break;
		default:
			moveComponent.TransferLocation(vector);
			break;
		}
	}

	public override void SetEntityActive(bool active)
	{
		dynEntity.SetActive(active);
		gameObject?.SetActive(active);
		base.SetEntityActive(active);
	}

	public override bool ContainTag(ushort tagId)
	{
		return dynEntity.tags.Contains(tagId);
	}

	public void SetInteractType(byte type)
	{
		_oldInteractType = dynEntity.interactType;
		dynEntity.SetInteractType(type);
		OnInteractTypeChange();
	}

	public void RecoverInteractType()
	{
		if (_oldInteractType.HasValue)
		{
			dynEntity.SetInteractType(_oldInteractType.Value);
			_oldInteractType = null;
			OnInteractTypeChange();
		}
	}

	public void OnInteractTypeChange()
	{
		_headIndicatorCom.OnInteractTypeChanged();
	}

	public override void RefreshQuestState()
	{
		base.RefreshQuestState();
		_headIndicatorCom.Refresh();
	}

	public void OnIndicatorChange()
	{
		_headIndicatorCom.RefreshInteractFocus();
	}

	public async UniTaskVoid ReloadAsset()
	{
		Transform parent = transform.parent;
		TryHideEntity();
		await LoadAndInstantiate(parent);
	}

	protected override void TryHideEntity()
	{
		if (_viewRangeEntity != null)
		{
			_viewRangeEntity.transform.parent = null;
			_viewRangeEntity.gameObject.transform.localScale = Vector3.one;
			if (_viewRangeMatBlock != null)
			{
				_viewRangeMatBlock.SetFloat("_Arc", 1f);
				_viewRangeEntity.gameObject.GetComponent<MeshRenderer>().SetPropertyBlock(_viewRangeMatBlock);
				_viewRangeMatBlock = null;
			}
			ManagerCenter.Entity.HideEntity(_viewRangeEntity);
			_viewRangeEntity = null;
		}
		if (_directionEntity != null)
		{
			ManagerCenter.Entity.HideEntity(_directionEntity);
			_directionEntity = null;
		}
		base.TryHideEntity();
	}

	[AsyncStateMachine(typeof(_003CLoadAndInstantiate_003Ed__73))]
	public override UniTask<EntityLoadState> LoadAndInstantiate(Transform holder)
	{
		_003CLoadAndInstantiate_003Ed__73 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.holder = holder;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask LoadDirectionDisplay()
	{
		_directionEntity = ManagerCenter.Entity.Get(APICommon.GetEntityDirPrefab(), 17);
		EntityLoadState entityLoadState = await _directionEntity.Load();
		if (entityLoadState == EntityLoadState.CompleteByLoad || entityLoadState == EntityLoadState.CompleteFromPool)
		{
			_directionEntity.gameObject.transform.SetParent(transform, worldPositionStays: false);
		}
	}

	private async UniTask LoadViewRangeDisplay(int viewRange, int viewAngle)
	{
		_viewRangeEntity = ManagerCenter.Entity.Get(APICommon.GetEntityViewRangePrefab(), 17);
		if (await _viewRangeEntity.Load() != EntityLoadState.Error)
		{
			_viewRangeEntity.gameObject.transform.SetParent(transform, worldPositionStays: false);
			_viewRangeEntity.gameObject.transform.localScale = Vector3.one * GameMathUtil.LogicValue2Float(viewRange);
			if (_viewRangeMatBlock == null)
			{
				_viewRangeMatBlock = new MaterialPropertyBlock();
			}
			_viewRangeMatBlock.SetFloat("_Arc", (float)viewAngle / 360f);
			_viewRangeEntity.gameObject.GetComponent<MeshRenderer>().SetPropertyBlock(_viewRangeMatBlock);
		}
	}

	public override void ApplyAction(int actionCid)
	{
		base.ApplyAction(actionCid);
		dynEntity.curAnimationCid = actionCid;
		this.GetAnimationComponent()?.StartAnimAction(actionCid);
	}

	public override void SetCustomMapUIEntityCid(int mapUIEntityCid)
	{
		dynEntity.SetCustomMapUIEntityCid(mapUIEntityCid);
	}

	public override int GetDefaultSpeed()
	{
		return dynEntity.cfgLevelEntity.DefaultSpeed;
	}

	public override int ResolveDefaultAnimActionCid()
	{
		int num = base.ResolveDefaultAnimActionCid();
		if (dynEntity.curAnimationCid != num)
		{
			dynEntity.curAnimationCid = num;
		}
		return num;
	}

	public override void OnPoolReset()
	{
		TryHideEntity();
		base.OnPoolReset();
		dynEntity = null;
		_oldInteractType = null;
		bvhBounds = default;
		_viewRangeMatBlock = null;
		_headIndicatorCom = null;
		_moveCom = null;
		_uiViewCom = null;
	}
}
