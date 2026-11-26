using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.CostProfiler;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.HomeDorm;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.HUD2;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Lens.Gameplay.UI;
using Protocal.Cs;
using RVOFix;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using XLua;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityManager : Singleton<EntityManager>
{
	public struct CreateKiBoBossData
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public int level;

		public int enemyPackId;

		public ECampType campType;

		public EPlayerNetworkState networkState;

		public ulong uuid;
	}

	public struct CreateBaseTowerData
	{
		public ulong uid;

		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public int level;

		public int towerGroupId;

		public ulong sourcePetGuid;

		public InjectData.PetData towerData;

		public EPlayerNetworkState playerNetworkState;
	}

	public struct CreateDefenseTowerData
	{
		public int configID;

		public int level;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public int defenseGroupId;

		public ulong uid;

		public ulong sourcePetGuid;

		public InjectData.PetData towerData;

		public EPlayerNetworkState playerNetworkState;
	}

	public struct KiBoSpHpInfo
	{
		public float maxHp;

		public float maxSp;

		public float curHp;

		public float curSp;
	}

	public struct CreateKiBoEntityData
	{
		public ulong uid;

		public ulong source_pet_guid;

		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public InjectData.PetData petData;

		public ulong del_guid;

		public uint kiboSimulatorSolt;

		public EntityHandle master;

		public ulong masterGuid;

		public EPlayerNetworkState playerNetworkState;

		public KiBoCardProperty.State state;

		public int GetSpecialParam()
		{
			if (petData == null)
			{
				return 0;
			}
			return petData.specialParam;
		}

		public int GetWearSkinId()
		{
			if (petData == null)
			{
				return 0;
			}
			return petData.wearSkinId;
		}
	}

	public struct CreateRobotKiBoData
	{
		public int petID;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public int level;

		public bool useSimulatorData;

		public int kiboSimulatorSolt;

		public ulong source_pet_guid;

		public List<AttrInfo> injectAttrs;

		public KiBoCardProperty.State state;
	}

	public struct KiBoAIFriendInfo
	{
		public int configID;

		public Vector3 pos;

		public Quaternion rot;

		public ulong uid;

		public int level;

		public EPlayerNetworkState playerNetworkState;

		public ECampType campType;
	}

	public struct CreateKiBoPetSummonData
	{
		public ulong uuid;

		public int petID;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public EPlayerNetworkState playerNetworkState;

		public int level;

		public int skillid;

		public long skillTrackId;

		public int elementId;
	}

	public struct CreateKiBoMonsterSummonData
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public int level;

		public int enemyPackId;

		public ECampType campType;

		public EPlayerNetworkState networkState;

		public ulong uuid;

		public int skillid;

		public long skillTrackId;

		public int elementId;

		public bool flashParam;
	}

	public struct CreateBattleFieldData
	{
		public string path;

		public EBattleType battleType;
	}

	public struct CreateControllableData
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public List<AttrInfo> injectAttrs;

		public int lv;

		public ECampType campType;

		public ulong guid;

		public bool useServerHpLogic;

		public EEntityScene defaultScene;

		public bool createWithEffect;

		public bool isWorldMonster;

		public EnemyUnit belongUnit;

		public int aiId;

		public int blueprintId;

		public int worldFsmId;

		public FightObjType fightType;

		public int specialParam;

		public int enemyPackId;
	}

	public struct CreateDefaultAvatarData
	{
		public int heroConfigId;

		public Vector3 position;

		public Quaternion rotation;

		public AvatarData avatarData;
	}

	public class ModEntityWrapper : IClass
	{
		public EntityHandle entityHandle;

		public int frameCount;

		public int updateInterval;

		public int rndValue;

		uint IClass.objIndex { get; set; }

		int IClass.version { get; set; }

		void IClass.OnReset()
		{
			entityHandle = null;
			updateInterval = 0;
			rndValue = 0;
			frameCount = 0;
		}

		public void Constructor(EntityHandle _entityHandle)
		{
			entityHandle = _entityHandle;
			RefreshInterval(Macro.OPEN_ModEntity);
		}

		public void RefreshInterval(int multi)
		{
			int num = updateInterval;
			updateInterval = multi;
			if (updateInterval > 1)
			{
				rndValue = UnityEngine.Random.Range(0, updateInterval);
			}
			if (num > 0 && updateInterval < num)
			{
				frameCount = -rndValue - 1;
			}
		}

		public bool Check()
		{
			frameCount++;
			if (updateInterval > 0)
			{
				return (frameCount + rndValue) % updateInterval == 0;
			}
			return false;
		}

		public void OnUpdate()
		{
			if (entityHandle.entity.data.controlMode == BaseData.ControlMode.NormalControl)
			{
				entityHandle.entity.OnUpdate();
			}
		}
	}

	public class FrameUpdateData
	{
		public class EntityCursor
		{
			public int entityIdx;

			public int systemIdx;
		}

		public EFrameUpdatePriority priority = EFrameUpdatePriority.MAX;

		public int m_baseBatchSize = 1;

		public int m_frameInterval = 1;

		public readonly List<EntityHandle> m_frameUpdateList = new List<EntityHandle>();

		public CancellationTokenSource cts_StartFrameUpdate;

		public int frameCount;

		public readonly LiteStopwatch stopwatch = new LiteStopwatch();

		public float batchSize;

		public int prepareEntityIdx;

		public readonly EntityCursor entityCursor = new EntityCursor();

		public float entityDeltaTime;

		public void StartFrame()
		{
			frameCount = Time.frameCount;
			stopwatch.Start();
		}

		public void ConinueFrame()
		{
			stopwatch.Start();
		}
	}

	public class DelayFrameUpdateChangeList : IClass
	{
		public EntityHandle entity;

		public EFrameUpdatePriority oldPriority = EFrameUpdatePriority.MAX;

		public EFrameUpdatePriority newPriority = EFrameUpdatePriority.MAX;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			entity = null;
			oldPriority = EFrameUpdatePriority.MAX;
			newPriority = EFrameUpdatePriority.MAX;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UpdateStateConditions : IJobParallelFor
	{
		public void Execute(int index)
		{
			Singleton<EntityManager>.p_instance.m_entityList.get_Item(index).entity.OnUpdateStateConditionsParallel();
		}
	}

	private struct MonitorPreloadData
	{
		public string stackStr;

		public int frameCount;
	}

	private struct EntityMonitorOutputData
	{
		public int entityId;

		public string stackStr;

		public int createPreloadFrameCount;

		public int removePreloadFrameCount;

		public int createEntityFrameCount;

		public int removeEntityFrameCount;
	}

	private struct MonitorOutputData
	{
		public List<EntityMonitorOutputData> entityPreloadAndNotCreateList;

		public List<EntityMonitorOutputData> entityPreloadAndRemoveList;

		public List<EntityMonitorOutputData> entityPreloadAndCreateList;

		public List<EntityMonitorOutputData> entityCreateAndRemoveList;
	}

	public struct CreateGmData
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;
	}

	public struct CreateHomePetData
	{
		public ulong petGuid;

		public int configID;

		public int specialParam;

		public bool flashParam;

		public int wearPetSkinId;

		public int starColorId;
	}

	public struct IndependentInfo
	{
		public ulong sourceId;

		public Vector3 bornPos;

		public int configId;

		public int skillId;

		public Quaternion rotation;

		public int skillTrackId;

		public int startFrame;

		public CustomBattleVerifyInfo verifyInfo;
	}

	public struct CreateItemData
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public List<AttrInfo> injectAttrs;

		public ECampType campType;

		public EntityHandle owner;

		public int level;

		public int skillLevel;

		public EPlayerNetworkState networkState;

		public int skillid;

		public long skillTrackId;

		public int elementId;
	}

	public enum KiBoBattleMode
	{
		SinglePlayerPVE,
		CoopPlayerPVE,
		PVP
	}

	public struct CreateKiBoFieldData
	{
		public string path;

		public KiBoBattleMode mode;
	}

	public struct CreateKiBoRingNpcData
	{
		public ulong uuid;

		public int spawnId;

		public Vector3 pos;

		public Quaternion rot;

		public ECampType campType;

		public string customAIPath;

		public int unitPropertyId;
	}

	public struct CreateKiBoNpcData
	{
		public int spawnId;

		public Vector3 pos;

		public Quaternion rot;
	}

	public struct CreateHenShiData
	{
		public int enemyId;

		public string[] stateNames;
	}

	public struct CreateMonsterData
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public List<AttrInfo> injectAttrs;

		public int lv;

		public ECampType campType;

		public int spawnerId;

		public bool isSummon;

		public float corpseTime;

		public bool hideViewWhenCreate;

		public EntityVisibleData.EEntityVisibleSourceType hideViewSource;

		public List<AttScale> attScale;

		public EPlayerNetworkState networkState;

		public EntityHandle owner;

		public int waveId;

		public int subWaveId;

		public int guid;

		public EEntityScene defaultScene;

		public bool createWithEffect;

		public bool isWorldMonster;

		public EnemyUnit belongUnit;

		public int aiId;

		public int blueprintId;

		public int worldFsmId;

		public int enemyPackId;

		public FightObjType fightType;

		public int specialTypeParam;

		public int specialColorParam;

		public int colorfulId;

		public List<int> randPropSkills;

		public int uncatchableType;

		public bool isAOIManaged;

		public bool isPreloadCreate;
	}

	public struct CreateMountPetInfo
	{
		public InjectData.PetData petData;

		public int petType;
	}

	public struct CreateMountVehicleInfo
	{
		public InjectData.VehicleData vehicleData;
	}

	public struct CreateMountData
	{
		public ulong uid;

		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public EMountType mountType;

		public WorldMapPlayerMountStatusType mountStatus;

		public int riderEntityId;

		public bool isPreload;

		public EPlayerNetworkState playerNetworkState;

		public bool isForce;

		private CreateMountPetInfo mountPetInfo;

		private CreateMountVehicleInfo mountVehicleInfo;

		public int level { get; private set; }

		public List<AttrInfo> attrs { get; private set; }

		public List<InjectData.SkillInfo> mountSkills { get; private set; }

		public int petType { get; private set; }

		public bool flashParam { get; private set; }

		public int specialColorParam { get; private set; }

		public int starColorId { get; private set; }

		public int wearSkinId { get; private set; }

		private void Init()
		{
			level = 1;
			attrs = new List<AttrInfo>();
			mountSkills = new List<InjectData.SkillInfo>();
			flashParam = false;
			specialColorParam = 0;
			starColorId = 0;
			wearSkinId = 0;
		}

		public void SetMountInfo(CreateMountPetInfo info)
		{
			mountPetInfo = info;
			petType = info.petType;
			if (info.petData == null)
			{
				Init();
				return;
			}
			level = info.petData.level;
			attrs = info.petData.attrs;
			mountSkills = info.petData.mountSkills;
			flashParam = info.petData.flashParam;
			specialColorParam = info.petData.colorParam;
			starColorId = info.petData.starColorId;
			wearSkinId = info.petData.wearSkinId;
		}

		public void SetMountInfo(CreateMountVehicleInfo info)
		{
			mountVehicleInfo = info;
			Init();
		}
	}

	public struct CreatePetData
	{
		public ulong uid;

		public long playerUid;

		public int configID;

		public Vector3 position;

		public bool requirePuzzleGround;

		public Quaternion rotation;

		public InjectData.PetData petData;

		public int petType;

		public bool mounted;

		public WorldMapPlayerMountStatusType mountStatus;

		public int heroEntityId;

		public bool isPreload;

		public bool isHenshin;

		public List<int> skillIdList;

		public int heroId;

		public EPlayerNetworkState playerNetworkState;

		public bool startInBackground;

		public SceneMode onlineMode;

		public bool isForce;

		public int GetSpecialColorParam()
		{
			if (petData == null)
			{
				return 0;
			}
			return petData.colorParam;
		}

		public int GetStarColorId()
		{
			if (petData == null)
			{
				return 0;
			}
			return petData.starColorId;
		}

		public int GetWearSkinId()
		{
			if (petData == null)
			{
				return 0;
			}
			return petData.wearSkinId;
		}
	}

	public struct CreatePhotoEntityData
	{
		public int unitId;

		public int specialParam;

		public string name;

		public bool flashParam;

		public bool isSituation;

		public int petConfigId;

		public int skinId;

		public int starColorId;

		public EUIEntityEntranceType entityEntranceType;
	}

	public struct CreatePlaythroughData
	{
		public string path;
	}

	public struct SummonInfo
	{
		public ESummonedEntityType summonType;

		public Vector3 bornPos;

		public Quaternion rotation;

		public int level;

		public ECampType campType;

		public ESummonInheritType summonInheritType;

		public ESummonCountType summonCountType;

		public int summonUnitId;

		public int skillId;

		public int elementId;

		public int counterId;

		public CustomBattleVerifyInfo verifyInfo;

		public bool isSkillBornShow;

		public int skillTrackId;

		public bool followOwnerControl;
	}

	public enum ESummonGenerateType
	{
		PreGenerate,
		DirectlyGenerate
	}

	public struct CreateUIHeroEntityData
	{
		public int unitId;

		public string modelPath;

		public int heroConfigId;

		public long playerId;

		public AvatarData avatarData;

		public string name;

		public AnimatorControllerType animatorType;

		public EUIEntityEntranceType entityEntranceType;
	}

	public struct CreateUIPetEntityData
	{
		public int unitId;

		public int petConfigId;

		public string modelPath;

		public string name;

		public int specialParam;

		public bool flashParam;

		public int skinId;

		public int starColorId;

		public AnimatorControllerType animatorType;

		public EUIEntityEntranceType entityEntranceType;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass339_0<T> where T : Entity
	{
		public bool idRegistered;

		public BaseData data;

		public bool listRegistered;

		public EntityHandle handle;

		public bool collecterRegistered;

		public bool modRegistered;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateEntity_003Ed__172<T> : IAsyncStateMachine where T : Entity
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityHandle> _003C_003Et__builder;

		public CancellationToken? _token;

		public BaseData data;

		public BaseHandler handler;

		private EntityHandle _003Chandle_003E5__2;

		private T _003Centity_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityHandle result;
			try
			{
				if (num != 0)
				{
					_003Chandle_003E5__2 = null;
					_003Centity_003E5__3 = null;
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						_token?.ThrowIfCancellationRequested();
						_003Chandle_003E5__2 = new EntityHandle();
						_003Centity_003E5__3 = ClassManager.Get<T>();
						if (_003Centity_003E5__3 is AliveEntity aliveEntity)
						{
							_ = aliveEntity.className;
						}
						_003Centity_003E5__3.Ctor(data, handler);
						_003Chandle_003E5__2.entity = _003Centity_003E5__3;
						awaiter = _003Centity_003E5__3.Initialize(_003Chandle_003E5__2, _token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					if (_003Centity_003E5__3 is AliveEntity aliveEntity2 && (!(_003Centity_003E5__3 is PetEntity petEntity) || petEntity.data.PetType != 3) && (!(_003Centity_003E5__3 is HeroEntity heroEntity) || (!heroEntity.data.isPhotoHero && !heroEntity.data.isClientOnly)))
					{
						Singleton<EntityManager>.p_instance.m_EntityUUIDDic.set_Item(aliveEntity2.data.UUID, _003Chandle_003E5__2);
					}
					Singleton<EntityManager>.p_instance.m_entityIdDic.Add(data.entityId, _003Chandle_003E5__2);
					Singleton<EntityManager>.p_instance.m_entityList.Add(_003Chandle_003E5__2);
					if (_003Centity_003E5__3 is PetEntity || _003Centity_003E5__3 is MountEntity)
					{
						Singleton<EntityManager>.p_instance.m_petCollecter.Add(_003Chandle_003E5__2);
					}
					if (Macro.OPEN_ModEntity > 0)
					{
						ModEntityWrapper modEntityWrapper = ClassManager.Get<ModEntityWrapper>();
						modEntityWrapper.Constructor(_003Chandle_003E5__2);
						Singleton<EntityManager>.p_instance.m_modEntityList.Add(modEntityWrapper);
					}
					_003Centity_003E5__3.OnBorn();
					entityBirthHandler?.Invoke(_003Chandle_003E5__2);
					T val = _003Centity_003E5__3;
					val.onFrameUpdatePriorityChange = (Entity.DGEntityPriority)System.Delegate.Combine(val.onFrameUpdatePriorityChange, new Entity.DGEntityPriority(OnEntityFrameUpdatePriorityChange));
					_003Centity_003E5__3.FrameUpdatePriority = ((_003Centity_003E5__3.forceFrameUpdatePriority != EFrameUpdatePriority.MAX) ? _003Centity_003E5__3.forceFrameUpdatePriority : EFrameUpdatePriority.High);
					T val2 = _003Centity_003E5__3;
					val2.onModUpdatePriorityChange = (Entity.DGModUpdatePriority)System.Delegate.Combine(val2.onModUpdatePriorityChange, new Entity.DGModUpdatePriority(OnEntityModUpdatePriorityChange));
					if (data is AliveData aliveData && aliveData.summonProperty.IsSummon())
					{
						aliveData.summonProperty.summonAgent.Init(_003Chandle_003E5__2);
					}
					Singleton<EntityManager>.p_instance.AddEntityTypeDegradeItem(_003Centity_003E5__3);
					result = _003Chandle_003E5__2;
				}
				catch (OperationCanceledException)
				{
					_003Chandle_003E5__2?.Dispose();
					bool num2 = _003Centity_003E5__3 != null && _003Centity_003E5__3.data == data;
					_003Centity_003E5__3?.CreateFailRelease();
					if (!num2)
					{
						if (data != null)
						{
							ClassManager.Free(data);
						}
						if (handler != null)
						{
							ClassManager.Free(handler);
						}
					}
					throw;
				}
				catch (Exception ex2)
				{
					MJLog.LogError("{0}：[{1}]-[{2}]-[{3}] 创建失败._token:{4}", data.entityType, data.configId, data.entityId, data.configName, _token.HasValue ? _token.Value.IsCancellationRequested.ToString() : "null", ELogModule.Entity);
					MJLog.LogError(ex2.ToString());
					if (data.entityType == EEntityType.Hero)
					{
						ClientErrorCodeManager.Throw(EClientErrorCode.PlayerCreateFailed, $"CreateEntity failed: Hero configId:{data.configId}", _pasue: true);
					}
					else if (data.entityType == EEntityType.Pet)
					{
						ClientErrorCodeManager.Throw(EClientErrorCode.PetCreateFailed, $"CreateEntity failed: Pet configId:{data.configId}", _pasue: true);
					}
					_003Chandle_003E5__2?.Dispose();
					bool num3 = _003Centity_003E5__3 != null && _003Centity_003E5__3.data == data;
					_003Centity_003E5__3?.CreateFailRelease();
					if (!num3)
					{
						if (data != null)
						{
							ClassManager.Free(data);
						}
						if (handler != null)
						{
							ClassManager.Free(handler);
						}
					}
					result = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Chandle_003E5__2 = null;
				_003Centity_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Chandle_003E5__2 = null;
			_003Centity_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerateItemEntityHandle_003Ed__424 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityHandle> _003C_003Et__builder;

		public ItemData itemData;

		public ItemHandler handler;

		private UniTask<EntityHandle>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityHandle result;
			try
			{
				UniTask<EntityHandle>.Awaiter awaiter;
				EntityHandle entityHandle;
				switch (num)
				{
				default:
					entityHandle = null;
					switch ((EItemEntityType)itemData.itemConfig.itemType)
					{
					case EItemEntityType.SkillCast:
						break;
					case EItemEntityType.MishaRecoverBall:
						goto IL_011a;
					case EItemEntityType.ShadowGhost:
						goto IL_0197;
					case EItemEntityType.FollowedItem:
						goto IL_0214;
					case EItemEntityType.CoffinItem:
						goto IL_0291;
					case EItemEntityType.BossCoffinItem:
						goto IL_030e;
					case EItemEntityType.TalismanPaperItem:
						goto IL_038b;
					case EItemEntityType.GraveStoneItem:
						goto IL_0408;
					case EItemEntityType.BossCapricornItem:
						goto IL_0485;
					case EItemEntityType.CannonItem:
						goto IL_0502;
					case EItemEntityType.ElfItem:
						goto IL_0580;
					case EItemEntityType.IceFeatherItem:
						goto IL_05fe;
					case EItemEntityType.TornadoItem:
						goto IL_067c;
					default:
						goto IL_06f7;
					}
					awaiter = CreateEntity<CommonSkillItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_010d;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010d;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018a;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0207;
				case 3:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0284;
				case 4:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0301;
				case 5:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_037e;
				case 6:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03fb;
				case 7:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0478;
				case 8:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04f5;
				case 9:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0573;
				case 10:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05f1;
				case 11:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_066f;
				case 12:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06ed;
				case 13:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0765;
					}
					IL_06f7:
					awaiter = CreateEntity<ItemEntity>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 13);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0765;
					IL_0301:
					entityHandle = awaiter.GetResult();
					break;
					IL_0765:
					entityHandle = awaiter.GetResult();
					break;
					IL_067c:
					awaiter = CreateEntity<TornadoItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_06ed;
					IL_0214:
					awaiter = CreateEntity<FollowedItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0284;
					IL_06ed:
					entityHandle = awaiter.GetResult();
					break;
					IL_05fe:
					awaiter = CreateEntity<IceFeatherItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_066f;
					IL_0291:
					awaiter = CreateEntity<CoffinItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0301;
					IL_066f:
					entityHandle = awaiter.GetResult();
					break;
					IL_0580:
					awaiter = CreateEntity<ElfItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 10);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_05f1;
					IL_0284:
					entityHandle = awaiter.GetResult();
					break;
					IL_05f1:
					entityHandle = awaiter.GetResult();
					break;
					IL_0502:
					awaiter = CreateEntity<CannonItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0573;
					IL_0197:
					awaiter = CreateEntity<ShadowGhostItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0207;
					IL_0573:
					entityHandle = awaiter.GetResult();
					break;
					IL_0485:
					awaiter = CreateEntity<BossCapricornItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_04f5;
					IL_018a:
					entityHandle = awaiter.GetResult();
					break;
					IL_04f5:
					entityHandle = awaiter.GetResult();
					break;
					IL_0408:
					awaiter = CreateEntity<GraveStoneItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0478;
					IL_0207:
					entityHandle = awaiter.GetResult();
					break;
					IL_0478:
					entityHandle = awaiter.GetResult();
					break;
					IL_038b:
					awaiter = CreateEntity<TalismanPaperItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_03fb;
					IL_011a:
					awaiter = CreateEntity<MiShaRecoverBall>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_018a;
					IL_03fb:
					entityHandle = awaiter.GetResult();
					break;
					IL_030e:
					awaiter = CreateEntity<BossCoffinItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_037e;
					IL_010d:
					entityHandle = awaiter.GetResult();
					break;
					IL_037e:
					entityHandle = awaiter.GetResult();
					break;
				}
				itemData.summonProperty?.summonAgent?.Init(entityHandle);
				result = entityHandle;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreCreateMonsterEntity_003Ed__339<T> : IAsyncStateMachine where T : Entity
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityHandle> _003C_003Et__builder;

		public BaseData data;

		public CancellationToken? _token;

		public BaseHandler handler;

		private _003C_003Ec__DisplayClass339_0<T> _003C_003E8__1;

		private T _003Centity_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityHandle result;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1.data = data;
					_003C_003E8__1.handle = null;
					_003Centity_003E5__2 = null;
					_003C_003E8__1.idRegistered = false;
					_003C_003E8__1.listRegistered = false;
					_003C_003E8__1.collecterRegistered = false;
					_003C_003E8__1.modRegistered = false;
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						_token?.ThrowIfCancellationRequested();
						_003C_003E8__1.handle = new EntityHandle();
						_003Centity_003E5__2 = ClassManager.Get<T>();
						if (_003Centity_003E5__2 is AliveEntity aliveEntity)
						{
							_ = aliveEntity.className;
						}
						_003Centity_003E5__2.Ctor(_003C_003E8__1.data, handler);
						_003C_003E8__1.handle.entity = _003Centity_003E5__2;
						awaiter = _003Centity_003E5__2.Initialize(_003C_003E8__1.handle, _token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					Singleton<EntityManager>.p_instance.m_entityIdDic.Add(_003C_003E8__1.data.entityId, _003C_003E8__1.handle);
					_003C_003E8__1.idRegistered = true;
					Singleton<EntityManager>.p_instance.m_entityList.Add(_003C_003E8__1.handle);
					_003C_003E8__1.listRegistered = true;
					if (_003Centity_003E5__2 is PetEntity || _003Centity_003E5__2 is MountEntity)
					{
						Singleton<EntityManager>.p_instance.m_petCollecter.Add(_003C_003E8__1.handle);
						_003C_003E8__1.collecterRegistered = true;
					}
					if (Macro.OPEN_ModEntity > 0)
					{
						ModEntityWrapper modEntityWrapper = ClassManager.Get<ModEntityWrapper>();
						modEntityWrapper.Constructor(_003C_003E8__1.handle);
						Singleton<EntityManager>.p_instance.m_modEntityList.Add(modEntityWrapper);
						_003C_003E8__1.modRegistered = true;
					}
					entityBirthHandler?.Invoke(_003C_003E8__1.handle);
					T val = _003Centity_003E5__2;
					val.onFrameUpdatePriorityChange = (Entity.DGEntityPriority)System.Delegate.Combine(val.onFrameUpdatePriorityChange, new Entity.DGEntityPriority(OnEntityFrameUpdatePriorityChange));
					_003Centity_003E5__2.FrameUpdatePriority = ((_003Centity_003E5__2.forceFrameUpdatePriority != EFrameUpdatePriority.MAX) ? _003Centity_003E5__2.forceFrameUpdatePriority : EFrameUpdatePriority.High);
					T val2 = _003Centity_003E5__2;
					val2.onModUpdatePriorityChange = (Entity.DGModUpdatePriority)System.Delegate.Combine(val2.onModUpdatePriorityChange, new Entity.DGModUpdatePriority(OnEntityModUpdatePriorityChange));
					if (_003C_003E8__1.data is AliveData aliveData && aliveData.summonProperty.IsSummon())
					{
						aliveData.summonProperty.summonAgent.Init(_003C_003E8__1.handle);
					}
					Singleton<EntityManager>.p_instance.AddEntityTypeDegradeItem(_003Centity_003E5__2);
					result = _003C_003E8__1.handle;
				}
				catch (OperationCanceledException)
				{
					_003CPreCreateMonsterEntity_003Eg__RollbackRegistrations_007C339_0(ref _003C_003E8__1);
					_003C_003E8__1.handle?.Dispose();
					bool num2 = _003Centity_003E5__2 != null && _003Centity_003E5__2.data == _003C_003E8__1.data;
					_003Centity_003E5__2?.CreateFailRelease();
					if (!num2)
					{
						if (_003C_003E8__1.data != null)
						{
							ClassManager.Free(_003C_003E8__1.data);
						}
						if (handler != null)
						{
							ClassManager.Free(handler);
						}
					}
					throw;
				}
				catch (Exception ex2)
				{
					MJLog.LogError("{0}：[{1}]-[{2}]-[{3}] 创建失败._token:{4}", _003C_003E8__1.data.entityType, _003C_003E8__1.data.configId, _003C_003E8__1.data.entityId, _003C_003E8__1.data.configName, _token.HasValue ? _token.Value.IsCancellationRequested.ToString() : "null", ELogModule.Entity);
					MJLog.LogError(ex2.ToString());
					if (_003C_003E8__1.data.entityType == EEntityType.Hero)
					{
						ClientErrorCodeManager.Throw(EClientErrorCode.PlayerCreateFailed, $"CreateEntity failed: Hero configId:{_003C_003E8__1.data.configId}", _pasue: true);
					}
					else if (_003C_003E8__1.data.entityType == EEntityType.Pet)
					{
						ClientErrorCodeManager.Throw(EClientErrorCode.PetCreateFailed, $"CreateEntity failed: Pet configId:{_003C_003E8__1.data.configId}", _pasue: true);
					}
					_003CPreCreateMonsterEntity_003Eg__RollbackRegistrations_007C339_0(ref _003C_003E8__1);
					_003C_003E8__1.handle?.Dispose();
					bool num3 = _003Centity_003E5__2 != null && _003Centity_003E5__2.data == _003C_003E8__1.data;
					_003Centity_003E5__2?.CreateFailRelease();
					if (!num3)
					{
						ClassManager.Free(_003C_003E8__1.data);
						if (handler != null)
						{
							ClassManager.Free(handler);
						}
					}
					result = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = default;
				_003Centity_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = default;
			_003Centity_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreGenerateItemEntityHandle_003Ed__423 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityHandle> _003C_003Et__builder;

		public ItemData itemData;

		public ItemHandler handler;

		private UniTask<EntityHandle>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityHandle result;
			try
			{
				UniTask<EntityHandle>.Awaiter awaiter;
				EntityHandle entityHandle;
				switch (num)
				{
				default:
					entityHandle = null;
					switch ((EItemEntityType)itemData.itemConfig.itemType)
					{
					case EItemEntityType.SkillCast:
						break;
					case EItemEntityType.MishaRecoverBall:
						goto IL_011a;
					case EItemEntityType.ShadowGhost:
						goto IL_0197;
					case EItemEntityType.FollowedItem:
						goto IL_0214;
					case EItemEntityType.CoffinItem:
						goto IL_0291;
					case EItemEntityType.BossCoffinItem:
						goto IL_030e;
					case EItemEntityType.TalismanPaperItem:
						goto IL_038b;
					case EItemEntityType.GraveStoneItem:
						goto IL_0408;
					case EItemEntityType.BossCapricornItem:
						goto IL_0485;
					case EItemEntityType.CannonItem:
						goto IL_0502;
					case EItemEntityType.ElfItem:
						goto IL_05b6;
					case EItemEntityType.IceFeatherItem:
						goto IL_0634;
					case EItemEntityType.TornadoItem:
						goto IL_06b2;
					default:
						goto IL_072d;
					}
					awaiter = PreGenerateSummonEntity<CommonSkillItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_010d;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010d;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018a;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0207;
				case 3:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0284;
				case 4:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0301;
				case 5:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_037e;
				case 6:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03fb;
				case 7:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0478;
				case 8:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04f5;
				case 9:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05a9;
				case 10:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0627;
				case 11:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06a5;
				case 12:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0723;
				case 13:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_079b;
					}
					IL_072d:
					awaiter = PreGenerateSummonEntity<ItemEntity>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 13);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_079b;
					IL_0291:
					awaiter = PreGenerateSummonEntity<CoffinItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0301;
					IL_079b:
					entityHandle = awaiter.GetResult();
					break;
					IL_06b2:
					awaiter = PreGenerateSummonEntity<TornadoItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0723;
					IL_018a:
					entityHandle = awaiter.GetResult();
					break;
					IL_0723:
					entityHandle = awaiter.GetResult();
					break;
					IL_0634:
					awaiter = PreGenerateSummonEntity<IceFeatherItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_06a5;
					IL_0301:
					entityHandle = awaiter.GetResult();
					break;
					IL_06a5:
					entityHandle = awaiter.GetResult();
					break;
					IL_05b6:
					awaiter = PreGenerateSummonEntity<ElfItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 10);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0627;
					IL_0214:
					awaiter = PreGenerateSummonEntity<FollowedItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0284;
					IL_0627:
					entityHandle = awaiter.GetResult();
					break;
					IL_0502:
					if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
					{
						awaiter = PreGenerateSummonEntity<CannonItem>(itemData, handler).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_05a9;
					}
					MJLog.LogError("配置错误,多人模式下不允许创建肉鸽专用的召唤炮台{0}!!!!!!!!!!!!!!!!!", itemData.itemConfig.id, ELogModule.BattleLogic);
					result = null;
					goto end_IL_0007;
					IL_010d:
					entityHandle = awaiter.GetResult();
					break;
					IL_0284:
					entityHandle = awaiter.GetResult();
					break;
					IL_0197:
					awaiter = PreGenerateSummonEntity<ShadowGhostItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0207;
					IL_05a9:
					entityHandle = awaiter.GetResult();
					break;
					IL_0485:
					awaiter = PreGenerateSummonEntity<BossCapricornItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_04f5;
					IL_037e:
					entityHandle = awaiter.GetResult();
					break;
					IL_04f5:
					entityHandle = awaiter.GetResult();
					break;
					IL_0408:
					awaiter = PreGenerateSummonEntity<GraveStoneItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0478;
					IL_0207:
					entityHandle = awaiter.GetResult();
					break;
					IL_0478:
					entityHandle = awaiter.GetResult();
					break;
					IL_038b:
					awaiter = PreGenerateSummonEntity<TalismanPaperItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_03fb;
					IL_011a:
					awaiter = PreGenerateSummonEntity<MiShaRecoverBall>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_018a;
					IL_03fb:
					entityHandle = awaiter.GetResult();
					break;
					IL_030e:
					awaiter = PreGenerateSummonEntity<BossCoffinItem>(itemData, handler).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_037e;
				}
				if (entityHandle == null)
				{
					result = null;
				}
				else
				{
					itemData.summonProperty?.summonAgent?.Init(entityHandle);
					result = entityHandle;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreGenerateSummonEntity_003Ed__456<T> : IAsyncStateMachine where T : Entity
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityHandle> _003C_003Et__builder;

		public CancellationToken? _token;

		public BaseData data;

		public BaseHandler handler;

		private EntityHandle _003Chandle_003E5__2;

		private T _003Centity_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityHandle result;
			try
			{
				if (num != 0)
				{
					try
					{
						_token?.ThrowIfCancellationRequested();
					}
					catch (OperationCanceledException)
					{
						if (data != null)
						{
							ClassManager.Free(data);
						}
						if (handler != null)
						{
							ClassManager.Free(handler);
						}
						throw;
					}
					_003Chandle_003E5__2 = new EntityHandle();
					_003Centity_003E5__3 = ClassManager.Get<T>();
					if (_003Centity_003E5__3 is AliveEntity aliveEntity)
					{
						_ = aliveEntity.className;
					}
					_003Centity_003E5__3.Ctor(data, handler);
					_003Chandle_003E5__2.entity = _003Centity_003E5__3;
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = _003Centity_003E5__3.Initialize(_003Chandle_003E5__2, _token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					_003Chandle_003E5__2.Dispose();
					_003Centity_003E5__3.CreateFailRelease();
					throw;
				}
				ulong num2 = ((data is AliveData aliveData) ? aliveData.summonProperty.verifyInfo.battleIndex : 0);
				if (Singleton<EntityManager>.p_instance.m_entityIdDic.ContainsKey(data.entityId) || (num2 != 0 && Singleton<EntityManager>.p_instance.m_preFailedBattleIndex.Contains(num2)))
				{
					if (num2 != 0)
					{
						Singleton<EntityManager>.p_instance.m_preFailedBattleIndex.Remove(num2);
					}
					_003Chandle_003E5__2.Dispose();
					_003Centity_003E5__3.CreateFailRelease();
					result = null;
				}
				else
				{
					Singleton<EntityManager>.p_instance.m_entityIdDic.Add(data.entityId, _003Chandle_003E5__2);
					Singleton<EntityManager>.p_instance.m_entityList.Add(_003Chandle_003E5__2);
					if (Macro.OPEN_ModEntity > 0)
					{
						ModEntityWrapper modEntityWrapper = ClassManager.Get<ModEntityWrapper>();
						modEntityWrapper.Constructor(_003Chandle_003E5__2);
						Singleton<EntityManager>.p_instance.m_modEntityList.Add(modEntityWrapper);
					}
					if (_003Centity_003E5__3.hasBeforeUpdates)
					{
						Singleton<EntityManager>.p_instance.m_entityBeforeUpdateList.Add(_003Chandle_003E5__2);
					}
					if (data is AliveData aliveData2)
					{
						aliveData2.summonProperty.summonAgent.Init(_003Chandle_003E5__2);
						ulong battleIndex = aliveData2.summonProperty.verifyInfo.battleIndex;
						if (Singleton<EntityManager>.p_instance.m_preBattleIndexToUUID.TryGetValue(battleIndex, out var value))
						{
							aliveData2.UUID = value;
							Singleton<EntityManager>.p_instance.m_EntityUUIDDic.Add(aliveData2.UUID, _003Chandle_003E5__2);
							Singleton<EntityManager>.p_instance.m_preBattleIndexToUUID.Remove(battleIndex);
							aliveData2.SetPlayerNetworkState(ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(value));
							_003Centity_003E5__3.OnBorn();
						}
						else
						{
							aliveData2.banishProperty.SetCanBeCollided("SummonCreate", MixBool.ETriState.False);
							aliveData2.banishProperty.SetCanBeSelected(b: false);
							if (battleIndex != 0)
							{
								Singleton<EntityManager>.p_instance.m_preSummons.Add(battleIndex, _003Chandle_003E5__2);
							}
						}
					}
					entityBirthHandler?.Invoke(_003Chandle_003E5__2);
					T val = _003Centity_003E5__3;
					val.onFrameUpdatePriorityChange = (Entity.DGEntityPriority)System.Delegate.Combine(val.onFrameUpdatePriorityChange, new Entity.DGEntityPriority(OnEntityFrameUpdatePriorityChange));
					_003Centity_003E5__3.FrameUpdatePriority = ((_003Centity_003E5__3.forceFrameUpdatePriority != EFrameUpdatePriority.MAX) ? _003Centity_003E5__3.forceFrameUpdatePriority : EFrameUpdatePriority.High);
					T val2 = _003Centity_003E5__3;
					val2.onModUpdatePriorityChange = (Entity.DGModUpdatePriority)System.Delegate.Combine(val2.onModUpdatePriorityChange, new Entity.DGModUpdatePriority(OnEntityModUpdatePriorityChange));
					result = _003Chandle_003E5__2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Chandle_003E5__2 = null;
				_003Centity_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Chandle_003E5__2 = null;
			_003Centity_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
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

	private static string[] OUTLINE_PATHS = new string[3] { "Effect/Common/Nestcoop/pre_nestcoop_huge_owner_water.prefab", "Effect/Common/Nestcoop/pre_nestcoop_huge_owner_lv2.prefab", "Effect/Common/Nestcoop/pre_nestcoop_huge_owner_lv3.prefab" };

	private List<EntityHandle> m_kiBoEntityList = new List<EntityHandle>(100);

	private Dictionary<int, EntityHandle> m_kiBoEntityDic = new Dictionary<int, EntityHandle>(100);

	private Dictionary<ulong, EntityHandle> m_kiBoEntityUUIDDic = new Dictionary<ulong, EntityHandle>(100);

	private List<EntityHandle> m_battleFields = new List<EntityHandle>(4);

	private Dictionary<int, EntityHandle> m_battleFieldrDic = new Dictionary<int, EntityHandle>(4);

	private static Transform s_bullet_root;

	private static Transform s_bullet_parent_root;

	private Dictionary<ulong, EntityHandle> m_remoteBullets = new Dictionary<ulong, EntityHandle>(128);

	private List<BulletData> m_batchCreateBulletInfos = new List<BulletData>(16);

	private const int BulletParentPoolMaxSize = 150;

	private CacheQueue<GameObject> m_bulletParents = new CacheQueue<GameObject>("bulletParent", ExternalManager.Destroy, 150);

	private List<BulletData> m_catchBullets = new List<BulletData>(8);

	private static List<EntityHandle> s_CachedBullets = new List<EntityHandle>();

	private List<EntityHandle> m_controllableList = new List<EntityHandle>(30);

	private Dictionary<int, EntityHandle> m_controllableIdDic = new Dictionary<int, EntityHandle>(30);

	private Dictionary<ulong, EntityHandle> m_controllableUUIDDic = new Dictionary<ulong, EntityHandle>();

	private List<EntityHandle> m_avatarHeroList = new List<EntityHandle>(30);

	private GameObject m_entityRoot;

	public static SafeEventListHandler<EntityHandle> entityBirthHandler = new SafeEventListHandler<EntityHandle>();

	public static SafeEventListHandler<EntityHandle> entityOnBornHandler = new SafeEventListHandler<EntityHandle>();

	public static SafeEventListHandler<EntityHandle> entityDeadHandler = new SafeEventListHandler<EntityHandle>();

	public static SafeEventListHandler<EntityHandle> entityDyingHandler = new SafeEventListHandler<EntityHandle>();

	public static SafeEventListHandler<EntityHandle> entityOnRemoveHandler = new SafeEventListHandler<EntityHandle>();

	public static SafeEventListHandler<EntityHandle> entityLogicDisabledHandler = new SafeEventListHandler<EntityHandle>();

	public static bool s_GoActiveEnableUpdate;

	public const int InvalidEntityIndex = -1;

	private Dictionary<int, EntityHandle> m_entityIdDic = new Dictionary<int, EntityHandle>(100);

	private List<EntityHandle> m_entityList = new List<EntityHandle>(100);

	private List<EntityHandle> m_entityBeforeUpdateList = new List<EntityHandle>(10);

	private List<EntityHandle> m_deadedEntityList = new List<EntityHandle>(20);

	private List<int> m_deadingEntityList = new List<int>(100);

	private Dictionary<ulong, EntityHandle> m_EntityUUIDDic = new Dictionary<ulong, EntityHandle>();

	private Dictionary<int, PreloadComponent> m_preloadDic = new Dictionary<int, PreloadComponent>(100);

	private int m_randomEntityId = 90000;

	public static bool entityLog;

	private UpdateStateConditions findPathJob;

	private JobHandle sheduleJobDependency;

	private JobHandle sheduleParralelJobHandle;

	public Dictionary<int, WeakReference> _references;

	private readonly LiteTimer _updateTimer = new LiteTimer();

	private List<ModEntityWrapper> m_modEntityList = new List<ModEntityWrapper>(100);

	private FrameUpdateData[] m_frameUpdateData = new FrameUpdateData[3];

	private List<DelayFrameUpdateChangeList> m_delayFrameUpdateChangeList = new List<DelayFrameUpdateChangeList>();

	private List<EntityHandle> m_TempAliveEntities = new List<EntityHandle>();

	private List<int> removeEntityCache = new List<int>();

	private Dictionary<Type, IEntityTypeDegradeItem> m_entityTypeDegradeItems;

	private Dictionary<Type, IEntitySystemTypeDegradeItem> m_entitySystemTypeDegradeItems;

	private Dictionary<int, MonitorPreloadData> m_CreatePreloadTraceDict = new Dictionary<int, MonitorPreloadData>();

	private Dictionary<int, int> m_RemovePreloadList = new Dictionary<int, int>();

	private Dictionary<int, int> m_CreateEntityList = new Dictionary<int, int>();

	private Dictionary<int, int> m_RemoveEntityList = new Dictionary<int, int>();

	public static int AVATAR_OBJ_MODEL_INDEX = 9999999;

	private List<EntityHandle> m_players = new List<EntityHandle>(4);

	private Dictionary<int, EntityHandle> m_playerDic = new Dictionary<int, EntityHandle>(4);

	private List<EntityHandle> m_heros = new List<EntityHandle>(4);

	private Dictionary<int, EntityHandle> m_heroDic = new Dictionary<int, EntityHandle>(4);

	private Dictionary<ulong, EntityHandle> m_HeroUUIDDic = new Dictionary<ulong, EntityHandle>(10);

	private List<EntityHandle> m_TempAliveHeros = new List<EntityHandle>();

	private List<EntityHandle> m_HeroesOffField = new List<EntityHandle>();

	private Dictionary<int, EntityHandle> m_homePetIdDic = new Dictionary<int, EntityHandle>(50);

	private Dictionary<ulong, ulong> m_preIndependents = new Dictionary<ulong, ulong>(8);

	private Dictionary<int, EntityHandle> m_itemDic = new Dictionary<int, EntityHandle>(18);

	private List<EntityHandle> m_itemList = new List<EntityHandle>(18);

	private List<int> m_itemPreloadFinish = new List<int>();

	private Dictionary<int, AttrInfo> m_tempAttrs = new Dictionary<int, AttrInfo>();

	private List<EntityHandle> m_monsterList = new List<EntityHandle>(30);

	private Dictionary<int, EntityHandle> m_monsterIdDic = new Dictionary<int, EntityHandle>(30);

	private Dictionary<int, AttrInfo> m_tempAttrDic = new Dictionary<int, AttrInfo>(30);

	private static bool m_IsHeroIgnoreHurt = false;

	private Dictionary<ulong, EntityHandle> m_MonsterUUIDData = new Dictionary<ulong, EntityHandle>();

	private static bool s_monsterBattleTagAbilityPreloaded = false;

	private PetEntityCollecter m_petCollecter = new PetEntityCollecter();

	private List<EntityHandle> m_PhotoEntityList = new List<EntityHandle>(10);

	private Dictionary<int, EntityHandle> m_PhotoEntityIdDic = new Dictionary<int, EntityHandle>(10);

	private Dictionary<ulong, EntityHandle> m_preSummons = new Dictionary<ulong, EntityHandle>(8);

	private Dictionary<ulong, ulong> m_preBattleIndexToUUID = new Dictionary<ulong, ulong>(8);

	private HashSet<ulong> m_preFailedBattleIndex = new HashSet<ulong>(8);

	private Dictionary<ulong, ItemData> m_preItemData = new Dictionary<ulong, ItemData>(8);

	private static bool s_uiEntityLodLoaded;

	private static readonly List<UIEntityLodConfig.Entry> s_uiEntityLodEntries = new List<UIEntityLodConfig.Entry>();

	private static PartAsset.LodLv s_defaultPcLodLv = PartAsset.LodLv.extra;

	private static PartAsset.LodLv s_defaultMobileLodLv = PartAsset.LodLv.lod0;

	private List<EntityHandle> m_UIPetEntityList = new List<EntityHandle>(10);

	private Dictionary<int, EntityHandle> m_UIPetEntityIdDic = new Dictionary<int, EntityHandle>(10);

	private List<EntityHandle> m_WorldEntityList = new List<EntityHandle>(100);

	private Dictionary<int, EntityHandle> m_WorldEntityDict = new Dictionary<int, EntityHandle>();

	private Dictionary<int, WorldEntityCreationCache> m_CreationCache = new Dictionary<int, WorldEntityCreationCache>();

	private Dictionary<int, WorldEntityCreationData> m_oldCreationCache = new Dictionary<int, WorldEntityCreationData>();

	private Dictionary<Type, IEntityManagerComponent> m_ComponentDict;

	private EntityManagerData m_EntityManagerData;

	public static EntityHandle MainPlayer { get; private set; }

	public static EntityHandle ControllingEntity
	{
		get
		{
			if (MainPlayer?.GetEntity<PlayerEntity>() == null)
			{
				return null;
			}
			return MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity;
		}
	}

	public static EntityHandle ControllingHeroEntity
	{
		get
		{
			if (MainPlayer?.GetEntity<PlayerEntity>() == null)
			{
				return null;
			}
			if (MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity == null)
			{
				return null;
			}
			if (MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.entity.data.entityType == EEntityType.Mount)
			{
				return MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<MountEntity>()?.data.rider;
			}
			return MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity;
		}
	}

	public static bool IsHeroIgnoreHurt => m_IsHeroIgnoreHurt;

	public static EntityHandle ControllingPetEntity => (ControllingHeroEntity?.entity as HeroEntity)?.data.petEntity;

	public static int CreateKiBoBossEntity(CreateKiBoBossData data, Action<EntityHandle> callBack)
	{
		PreloadKiBoBossComponent preloadKiBoBossComponent = ClassManager.Get<PreloadKiBoBossComponent>();
		preloadKiBoBossComponent.Priority = LoadPriority.High;
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoBossComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateKiBoBossEntity(preloadKiBoBossComponent, data, num, callBack).Forget();
		return num;
	}

	public static EntityHandle GetKiBoBoss()
	{
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			if (kiBoEntity.IsValid() && kiBoEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.KiBoBoss)
			{
				return kiBoEntity;
			}
		}
		return null;
	}

	private static async UniTask CreateKiBoBossEntity(PreloadKiBoBossComponent preloadCom, CreateKiBoBossData data, int entityID, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		KiBoBossData bossDtada = ClassManager.Get<KiBoBossData>();
		bossDtada.Init(entityID);
		bossDtada.SetPlayerNetworkState(data.networkState);
		bossDtada.SetEnemyPackId(data.enemyPackId);
		bossDtada.SetControllerHash(preloadCom.GetAnimatorHash());
		bossDtada.SetEntityType(EEntityType.KiBoBoss);
		bossDtada.SetConfigId(data.configID);
		bossDtada.SetBornPos(data.position);
		bossDtada.UUID = data.uuid;
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		bossDtada.SetConfig(data2);
		bossDtada.SetCollisionType(data2.collisionType);
		bossDtada.SetUnitConfig(data3);
		bossDtada.SetUnitPropertyConfig(data4);
		bossDtada.SetConfigName(data2.name.value);
		bossDtada.SetCampType(data.campType);
		bossDtada.SetCorpseTime(data3.corpseTime);
		bossDtada.SetBehaviorTreeID(data4.behavior);
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboBehaviorTree[0];
		bossDtada.SetAiPath(aiPath);
		bossDtada.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		bossDtada.SetLevel(data.level);
		int attackSkillIdLevel = 1;
		bossDtada.skillProperty.skillInitData.attackSkillId = data2.attackSkill;
		bossDtada.skillProperty.skillInitData.attackSkillIdLevel = attackSkillIdLevel;
		DataPropertyUtility.InitBaseSkillData(data2.GetSkillList(), null, bossDtada.skillProperty);
		DataPropertyUtility.InitBasePassiveSkillData(data2.GetPassiveSkillList(), null, bossDtada.skillProperty);
		DataPropertyUtility.InitBaseBackupSkillData(data2.GetPBackupSkillList(), null, bossDtada.skillProperty);
		int level = data.level;
		level = MyMath.Max(1, level);
		TDEnemyPack data5 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.enemyPackId == 0) ? data.configID : data.enemyPackId);
		int num = ((data5 != null) ? data5.templateID : data2.enemyType);
		int key = (3000 + num) * 1000 + level;
		TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data4.baseAttributeId);
		TDTemplateValue data7 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> attribute = FormulaUtility.CalculateAttribute(data6, data7);
		if (data2.IsMultipleHp())
		{
			bossDtada.aliveProperty.SetHpCount(data2.GetHpIndex().Count);
			if (AzurWorld.service.entity.TryGetEntityFightInfo(bossDtada.UUID, out var entityFightInfo))
			{
				bossDtada.aliveProperty.SetHpIndex((int)entityFightInfo.phase);
				if (attribute.TryGetValue(5, out var value))
				{
					bossDtada.SetMultipleHpInfo(value, data2.GetHpIndex());
					attribute.set_Item(5, bossDtada.GetMultipleHpByHpIndex((int)entityFightInfo.phase));
				}
			}
			else
			{
				bossDtada.aliveProperty.SetHpIndex(0);
				if (attribute.TryGetValue(5, out var value2))
				{
					bossDtada.SetMultipleHpInfo(value2, data2.GetHpIndex());
					attribute.set_Item(5, bossDtada.GetMultipleHpByHpIndex(0));
				}
			}
		}
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(bossDtada, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		bossDtada.SetAllBasePropertyValue(attribute);
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		bossDtada.SetTransform(relativeTransform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoBossEntity>(bossDtada, handler, token);
		KiBoBossEntity bossEntity = entityHandle.GetEntity<KiBoBossEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		bossEntity.SetWorldPosition(data.position);
		bossDtada.SetRotation(data.rotation);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(bossEntity.data.entityId, entityHandle);
		int starTier = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(AzurWorld.NestCoopKiboDuelMgr.GetCurrentLevel()).starTier;
		string effectPath = OUTLINE_PATHS[starTier - 1];
		bossEntity.m_outLineEffect = EffectManager.GetEffectHandleRef(effectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(bossEntity.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, bossEntity.data.campType, bossEntity.data.entityType, effectRef);
			e.Play();
		});
		callBack?.Invoke(entityHandle);
		AzurWorld.NestCoopMgr.Dispatch(ENestCoopEvent.BossEntityCreated, VarList.Get() < entityID);
	}

	public static int CreateBaseTowerEntity(CreateBaseTowerData data, Action<EntityHandle> callBack)
	{
		PreloadBaseTowerComponent preloadBaseTowerComponent = ClassManager.Get<PreloadBaseTowerComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadBaseTowerComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			CreateBaseTowerEntityTask(preloadBaseTowerComponent, num, data, callBack).Forget();
		}
		else
		{
			CreateNestCoopBaseTowerEntityTask(preloadBaseTowerComponent, num, data, callBack).Forget();
		}
		return num;
	}

	private static async UniTask CreateBaseTowerEntityTask(PreloadBaseTowerComponent preloadCom, int entityId, CreateBaseTowerData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.configID);
		TowerData towerData = ClassManager.Get<TowerData>();
		towerData.Init(entityId);
		towerData.SetEntityType(EEntityType.BaseTower);
		towerData.SetControllerHash(preloadCom.GetAnimatorHash());
		towerData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		towerData.SetConfigId(data.configID);
		towerData.SetConfig(data2);
		if (data.campType == KiboDuelDefine.SelfCamp)
		{
			towerData.UUID = GetPlayerKiBoUid(data.towerGroupId, FightObjType.FOKiboDuelThisClam);
		}
		else
		{
			towerData.UUID = GetRobotKiBoUid(data.towerGroupId, FightObjType.FOKiboDuelThisClam);
		}
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		towerData.SetTransform(transform);
		DataPropertyUtility.TowerPropertyInitInfo info = new DataPropertyUtility.TowerPropertyInitInfo
		{
			position = data.position,
			rotation = data.rotation,
			configID = data.configID,
			campType = data.campType,
			level = data.level
		};
		DataPropertyUtility.InitTowerData(towerData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(towerData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		int angle = (int)Vector3.SignedAngle(data.rotation * Vector3.forward, Vector3.forward, Vector3.up);
		ServiceProxy.Instance.Get<KiBoVersusService>().SendKiBoSummonReq(new KiBoVersusService.SummonKiBoMessageInfo
		{
			pet_guid = towerData.UUID,
			pos = data.position,
			source_pet_guid = 0uL,
			angle = angle
		});
		TowerHandler handler = ClassManager.Get<TowerHandler>();
		EntityHandle entityHandle = await CreateEntity<BaseTowerEntity>(towerData, handler, token);
		BaseTowerEntity entity = entityHandle.GetEntity<BaseTowerEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		entity.SetWorldPosition(data.position);
		towerData.SetRotation(data.rotation);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(entity.data.entityId, entityHandle);
		WorldAdapter.SyncBaseTowerAttr(entity.data.entityId);
		callBack?.Invoke(entityHandle);
	}

	[BlackList]
	public static void ClearAllKiBo()
	{
		List<EntityHandle> list = AzurCollectionPool<List<EntityHandle>, EntityHandle>.Get();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			list.Add(kiBoEntity);
		}
		foreach (EntityHandle item in list)
		{
			RemoveEntityInternal(item.entity.data.entityId);
		}
		list.Clear();
		AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(list);
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, PreloadComponent> item2 in Singleton<EntityManager>.p_instance.m_preloadDic)
		{
			if (item2.Value is PreloadDefenseTowerComponent || item2.Value is PreloadBaseTowerComponent || item2.Value is PreloadKiBoEntityComponent)
			{
				list2.Add(item2.Key);
			}
		}
		foreach (int item3 in list2)
		{
			RemoveEntityInternal(item3);
		}
		list2.Clear();
		AzurCollectionPool<List<int>, int>.Release(list2);
	}

	public static int CreateDefenseTowerEntity(CreateDefenseTowerData data, Action<EntityHandle> callBack)
	{
		PreloadDefenseTowerComponent preloadDefenseTowerComponent = ClassManager.Get<PreloadDefenseTowerComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadDefenseTowerComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			CreateDefenseTowerEntityTask(preloadDefenseTowerComponent, num, data, callBack).Forget();
		}
		else
		{
			CreateNestCoopDefenseTowerEntityTask(preloadDefenseTowerComponent, num, data, callBack).Forget();
		}
		return num;
	}

	private static async UniTask CreateDefenseTowerEntityTask(PreloadDefenseTowerComponent preloadCom, int entityId, CreateDefenseTowerData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.configID);
		TowerData towerData = ClassManager.Get<TowerData>();
		towerData.Init(entityId);
		towerData.SetEntityType(EEntityType.DefenseTower);
		towerData.SetControllerHash(preloadCom.GetAnimatorHash());
		towerData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		towerData.SetConfigId(data.configID);
		towerData.SetConfig(data2);
		if (data.campType == KiboDuelDefine.SelfCamp)
		{
			towerData.UUID = GetPlayerKiBoUid(data.defenseGroupId, FightObjType.FOKiboDuelTower);
		}
		else
		{
			towerData.UUID = GetRobotKiBoUid(data.defenseGroupId, FightObjType.FOKiboDuelTower);
		}
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		towerData.SetTransform(transform);
		DataPropertyUtility.TowerPropertyInitInfo info = new DataPropertyUtility.TowerPropertyInitInfo
		{
			position = data.position,
			rotation = data.rotation,
			configID = data.configID,
			campType = data.campType,
			level = data.level
		};
		DataPropertyUtility.InitTowerData(towerData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(towerData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		int angle = (int)Vector3.SignedAngle(data.rotation * Vector3.forward, Vector3.forward, Vector3.up);
		ServiceProxy.Instance.Get<KiBoVersusService>().SendKiBoSummonReq(new KiBoVersusService.SummonKiBoMessageInfo
		{
			pet_guid = towerData.UUID,
			pos = data.position,
			source_pet_guid = 0uL,
			angle = angle
		});
		TowerHandler handler = ClassManager.Get<TowerHandler>();
		EntityHandle entityHandle = await CreateEntity<DefenseTowerEntity>(towerData, handler, token);
		DefenseTowerEntity entity = entityHandle.GetEntity<DefenseTowerEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		towerData.SetPosition(data.position);
		towerData.SetRotation(data.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(entity.data.entityId, entityHandle);
		WorldAdapter.SyncDefenseTowerAttr(entity.data.entityId);
		callBack?.Invoke(entityHandle);
	}

	public static void GetKiBoList(List<EntityHandle> kiBoEntities)
	{
		kiBoEntities?.Clear();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			kiBoEntities?.Add(kiBoEntity);
		}
	}

	public static void GetKiBoCardList(List<EntityHandle> kiBoEntities, ECampTypeFilter campTypeFilter)
	{
		kiBoEntities?.Clear();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			if (kiBoEntity.IsValid())
			{
				AliveEntity entity = kiBoEntity.GetEntity<AliveEntity>();
				if ((int)((uint)(1 << (int)entity.data.campType) & (uint)campTypeFilter) > 0 && entity.data.kiBoCardProperty.state == KiBoCardProperty.State.Card)
				{
					kiBoEntities?.Add(kiBoEntity);
				}
			}
		}
	}

	public static void GetKiBoList(List<EntityHandle> kiBoEntities, EEntityType entityType)
	{
		kiBoEntities?.Clear();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			if (kiBoEntity.IsValid())
			{
				AliveEntity entity = kiBoEntity.GetEntity<AliveEntity>();
				if (entity.data.entityType == entityType && entity.data.aliveState != EEntityAliveState.Dead && entity.data.aliveState != EEntityAliveState.Dying)
				{
					kiBoEntities?.Add(kiBoEntity);
				}
			}
		}
	}

	public static void GetKiBoList(List<EntityHandle> kiBoEntities, EEntityType[] entityType)
	{
		kiBoEntities?.Clear();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			AliveEntity entity = kiBoEntity.GetEntity<AliveEntity>();
			if (entity.data.aliveState == EEntityAliveState.Dead || entity.data.aliveState == EEntityAliveState.Dying)
			{
				continue;
			}
			for (int i = 0; i < entityType.Length; i++)
			{
				if (entity.data.entityType == entityType[i])
				{
					kiBoEntities?.Add(kiBoEntity);
				}
			}
		}
	}

	[Obsolete("请使用GetKiBoList(List<EntityHandle> kiBoEntities, EEntityType entityType)", false)]
	public static List<EntityHandle> GetKiBoList(EEntityType entityType)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			AliveEntity entity = kiBoEntity.GetEntity<AliveEntity>();
			if (entity.data.entityType == entityType && entity.data.aliveState != EEntityAliveState.Dead && entity.data.aliveState != EEntityAliveState.Dying)
			{
				list.Add(kiBoEntity);
			}
		}
		return list;
	}

	public static void GetKiBoList(ECampTypeFilter campTypeFilter, EEntityType[] entityType, List<EntityHandle> kiBoEntities)
	{
		kiBoEntities?.Clear();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			AliveEntity entity = kiBoEntity.GetEntity<AliveEntity>();
			if (entity.data.aliveState == EEntityAliveState.Dead || entity.data.aliveState == EEntityAliveState.Dying || (int)((uint)(1 << (int)entity.data.campType) & (uint)campTypeFilter) <= 0)
			{
				continue;
			}
			for (int i = 0; i < entityType.Length; i++)
			{
				if (entity.data.entityType == entityType[i])
				{
					kiBoEntities?.Add(kiBoEntity);
				}
			}
		}
	}

	[BlackList]
	public static void GetKiBoList(ECampTypeFilter campTypeFilter, List<EntityHandle> kiBoEntities, bool filterCard = false)
	{
		kiBoEntities?.Clear();
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			KiBoVersusBaseEntity entity = kiBoEntity.GetEntity<KiBoVersusBaseEntity>();
			if (entity != null && (!filterCard || entity.data.kiBoCardProperty.state != KiBoCardProperty.State.Card) && (int)((uint)(1 << (int)entity.data.campType) & (uint)campTypeFilter) > 0)
			{
				kiBoEntities?.Add(kiBoEntity);
			}
		}
	}

	public static EntityHandle GetKiBoBySourcePetUid(ulong source_pet_guid)
	{
		EntityManager entityManager = Singleton<EntityManager>.p_instance;
		if (entityManager == null || entityManager.m_kiBoEntityList == null)
		{
			return null;
		}
		foreach (EntityHandle kiBoEntity in entityManager.m_kiBoEntityList)
		{
			KiBoVersusBaseEntity entity = kiBoEntity.GetEntity<KiBoVersusBaseEntity>();
			if (entity != null && entity.data.source_pet_guid == source_pet_guid)
			{
				return kiBoEntity;
			}
		}
		return null;
	}

	public static List<EntityHandle> GetKiBoEntityList()
	{
		return Singleton<EntityManager>.p_instance.m_kiBoEntityList;
	}

	public static void RegisterKiBoSpHpChangeEvent(ulong source_pet_guid, Action<EAliveSpHpChangeType, int> action)
	{
		EntityHandle kiBoBySourcePetUid = GetKiBoBySourcePetUid(source_pet_guid);
		if (kiBoBySourcePetUid != null && kiBoBySourcePetUid.IsValid())
		{
			kiBoBySourcePetUid.GetData<AliveData>().aliveProperty.RegisterSpHpChangeEvent(action);
		}
	}

	public static void UnRegisterKiBoSpHpChangeEvent(ulong source_pet_guid, Action<EAliveSpHpChangeType, int> action)
	{
		EntityHandle kiBoBySourcePetUid = GetKiBoBySourcePetUid(source_pet_guid);
		if (kiBoBySourcePetUid != null && kiBoBySourcePetUid.IsValid())
		{
			kiBoBySourcePetUid.GetData<AliveData>().aliveProperty.RemoveSpHpChangeEvent(action);
		}
	}

	public static KiBoSpHpInfo GetKiBoSpHpInfo(ulong source_pet_guid)
	{
		EntityHandle kiBoBySourcePetUid = GetKiBoBySourcePetUid(source_pet_guid);
		if (kiBoBySourcePetUid == null || !kiBoBySourcePetUid.IsValid())
		{
			return default;
		}
		if (kiBoBySourcePetUid == null || !kiBoBySourcePetUid.IsValid())
		{
			return default;
		}
		AliveProperty aliveProperty = kiBoBySourcePetUid.GetData<AliveData>().aliveProperty;
		return new KiBoSpHpInfo
		{
			maxHp = aliveProperty.maxHp,
			maxSp = aliveProperty.maxSp,
			curHp = aliveProperty.hp,
			curSp = aliveProperty.sp
		};
	}

	public static List<EntityHandle> GetAllPlayerKibo(EntityHandle handle)
	{
		if (handle == null)
		{
			handle = MainPlayer;
		}
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle entity2 in Singleton<EntityManager>.p_instance.m_entityList)
		{
			KiBoEntity entity = entity2.GetEntity<KiBoEntity>();
			if (entity != null && entity.data.entityType == EEntityType.KiBo && entity.data.master == handle)
			{
				list.Add(entity2);
			}
		}
		return list;
	}

	public static int GetTowerNearestKiBoElementType(ECampType towerCampType)
	{
		int result = -1;
		Entity entity = GetBaseTower(towerCampType)?.entity;
		if (entity == null)
		{
			return result;
		}
		ECampType kiBoHostileCampType = GetKiBoHostileCampType(towerCampType);
		float num = float.MaxValue;
		for (int i = 0; i < Singleton<EntityManager>.p_instance.m_kiBoEntityList.Count; i++)
		{
			AliveEntity entity2 = Singleton<EntityManager>.p_instance.m_kiBoEntityList.get_Item(i).GetEntity<AliveEntity>();
			if (entity2.IsValid() && entity2.data.entityType != EEntityType.BaseTower && entity2.data.entityType != EEntityType.DefenseTower && entity2.data.entityId != entity.data.entityId && entity2.data.campType == kiBoHostileCampType)
			{
				float num2 = Vector3.Distance(entity.transform.position, entity2.transform.position);
				if (num2 < num)
				{
					num = num2;
					result = entity2.data.elementProperty.entityElementType;
				}
			}
		}
		return result;
	}

	public static int GetNumMaxElementKiBoElementType(ECampType selfCampType)
	{
		int num = -1;
		ECampType kiBoHostileCampType = GetKiBoHostileCampType(selfCampType);
		Dictionary<int, int> dictionary = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		for (int i = 0; i < Singleton<EntityManager>.p_instance.m_kiBoEntityList.Count; i++)
		{
			KiBoVersusBaseEntity entity = Singleton<EntityManager>.p_instance.m_kiBoEntityList.get_Item(i).GetEntity<KiBoVersusBaseEntity>();
			if (!entity.IsValid() || entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.DefenseTower || entity.data.campType != kiBoHostileCampType)
			{
				continue;
			}
			List<int> element = entity.config.element;
			for (int j = 0; j < element.Count; j++)
			{
				if (dictionary.ContainsKey(element.get_Item(j)))
				{
					dictionary.set_Item(element.get_Item(j), dictionary.get_Item(element.get_Item(j)) + 1);
				}
				else
				{
					dictionary.Add(element.get_Item(j), 1);
				}
			}
		}
		if (dictionary.Count == 0)
		{
			AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dictionary);
			return num;
		}
		int num2 = int.MinValue;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value > num2)
			{
				num2 = item.Value;
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			if (item2.Value == num2)
			{
				num = ((num != -1) ? (num | (1 << item2.Key)) : (1 << item2.Key));
			}
		}
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dictionary);
		return num;
	}

	private static ECampType GetKiBoHostileCampType(ECampType selfCampType)
	{
		if (selfCampType != ECampType.Blue)
		{
			return ECampType.Blue;
		}
		return ECampType.Red;
	}

	public static EntityHandle GetBaseTower(ECampType towerCampType)
	{
		for (int i = 0; i < Singleton<EntityManager>.p_instance.m_kiBoEntityList.Count; i++)
		{
			BaseTowerEntity entity = Singleton<EntityManager>.p_instance.m_kiBoEntityList.get_Item(i).GetEntity<BaseTowerEntity>();
			if (entity != null && entity.IsValid() && entity.data.campType == towerCampType)
			{
				return Singleton<EntityManager>.p_instance.m_kiBoEntityList.get_Item(i);
			}
		}
		return null;
	}

	[BlackList]
	public static int CreateRobotKiBoEntity(CreateRobotKiBoData data, Action<EntityHandle> callBack)
	{
		if (TDBaseTable<TDPetTable, TDPet, int>.GetData(data.petID) == null)
		{
			return -1;
		}
		int num = GenerateRandomEntityId();
		PreloadKiBoEntityComponent preloadKiBoEntityComponent = ClassManager.Get<PreloadKiBoEntityComponent>();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoEntityComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateRobotKiBoEntityTask(preloadKiBoEntityComponent, num, data, callBack).Forget();
		return num;
	}

	private static async UniTask CreateRobotKiBoEntityTask(PreloadKiBoEntityComponent preloadCom, int entityId, CreateRobotKiBoData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		KiBoData kiBoData = ClassManager.Get<KiBoData>();
		kiBoData.Init(entityId);
		kiBoData.SetEntityType(EEntityType.KiBo);
		kiBoData.SetConfigId(data.petID);
		kiBoData.SetControllerHash(preloadCom.GetAnimatorHash());
		kiBoData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		kiBoData.SetFlashParam(flashParam: false);
		kiBoData.SetSpecialParam(0);
		kiBoData.KiboBornPosition = data.position;
		kiBoData.KiboBornRotation = data.rotation;
		kiBoData.UUID = GetRobotKiBoUid(entityId, FightObjType.FOKiboDuelPet);
		kiBoData.source_pet_guid = data.source_pet_guid;
		kiBoData.kiBoCardProperty.SetState(data.state);
		if (data.state == KiBoCardProperty.State.Card)
		{
			kiBoData.banishProperty.SetCanBeCollided("KiBoRingReplace", MixBool.ETriState.False);
		}
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		kiBoData.SetTransform(relativeTransform);
		DataPropertyUtility.InitRobotKiBoData(kiBoData, data);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		int angle = (int)Vector3.SignedAngle(data.rotation * Vector3.forward, Vector3.forward, Vector3.up);
		ServiceProxy.Instance.Get<KiBoVersusService>().SendKiBoSummonReq(new KiBoVersusService.SummonKiBoMessageInfo
		{
			pet_guid = kiBoData.UUID,
			pos = data.position,
			source_pet_guid = 0uL,
			angle = angle,
			robot_data = new KiBoVersusService.RobotSummonMessageInfo
			{
				conf_id = (uint)data.petID,
				level = (uint)data.level
			}
		});
		EntityHandle entityHandle = await CreateEntity<KiBoEntity>(kiBoData, handler, token);
		KiBoEntity kibo = entityHandle.GetEntity<KiBoEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kibo.SetPosition(data.position);
		kibo.SetRotation(data.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Simulator.Instance.setAgentPosition(kiBoData.rvoId, new RVOFix.Vector2(kiBoData.transform.position.x, kiBoData.transform.position.z));
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kibo.data.entityId, entityHandle);
		string kiboCampOutlinePathWithFlash = GetKiboCampOutlinePathWithFlash(data.campType, kiBoData.flashParam);
		kibo.m_outLineEffect = EffectManager.GetEffectHandleRef(kiboCampOutlinePathWithFlash, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localPosition = Vector3.zero;
			e.transform.localRotation = Quaternion.identity;
			e.transform.localScale = Vector3.one;
			e.Bind(kibo.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kibo.data.campType, kibo.data.entityType, effectRef);
			e.Play();
		});
		RecordManager.RecordKiBoCreate(entityHandle);
		StoreManager.GetStore<KiBoDuelStore>().InitKiboRecordMap(entityHandle);
		WorldAdapter.SyncPetAttr(kibo.data.entityId);
		callBack?.Invoke(entityHandle);
	}

	private static string GetKiboCampOutlinePathWithFlash(ECampType campType, bool isFlash)
	{
		bool flag = campType == KiboDuelDefine.EnemyCamp;
		if (isFlash)
		{
			string text = (flag ? BattleConfigManager.Data.kiboRedCampOutlineEffectFlash : BattleConfigManager.Data.kiboBlueCampOutlineEffectFlash);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		if (!flag)
		{
			return BattleConfigManager.Data.kiboBlueCampOutlineEffect;
		}
		return BattleConfigManager.Data.kiboRedCampOutlineEffect;
	}

	private static string GetNestKiboCampOutlinePathByCamp(ECampType campType, bool isFlash)
	{
		bool flag = campType == ECampType.Red;
		if (isFlash)
		{
			string text = (flag ? BattleConfigManager.Data.kiboRedCampOutlineEffectFlash : BattleConfigManager.Data.kiboBlueCampOutlineEffectFlash);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		if (!flag)
		{
			return BattleConfigManager.Data.kiboBlueCampOutlineEffect;
		}
		return BattleConfigManager.Data.kiboRedCampOutlineEffect;
	}

	private static ulong GetPlayerKiBoUid(int customId, FightObjType fightObjType)
	{
		return GetUUID(customId, (int)AzurWorld.playerMgr.myPlayerId, 0, fightObjType);
	}

	private static ulong GetRobotKiBoUid(int customId, FightObjType fightObjType)
	{
		return GetUUID(customId, 0, 0, fightObjType);
	}

	public static int CreateKiBoEntity(CreateKiBoEntityData data, Action<EntityHandle> callBack)
	{
		PreloadKiBoEntityComponent preloadKiBoEntityComponent = ClassManager.Get<PreloadKiBoEntityComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoEntityComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVP)
		{
			CreateKiBoEntityTask(preloadKiBoEntityComponent, num, data, callBack).Forget();
		}
		else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVP)
		{
			CreateNestCoopKiBoEntityTask(preloadKiBoEntityComponent, num, data, callBack).Forget();
		}
		else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			CreateKiBoRingEntityTask(preloadKiBoEntityComponent, num, data, callBack).Forget();
		}
		return num;
	}

	private static async UniTask CreateKiBoEntityTask(PreloadKiBoEntityComponent preloadCom, int entityId, CreateKiBoEntityData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		KiBoData kiBoData = ClassManager.Get<KiBoData>();
		kiBoData.Init(entityId);
		kiBoData.SetEntityType(EEntityType.KiBo);
		kiBoData.SetControllerHash(preloadCom.GetAnimatorHash());
		kiBoData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		kiBoData.SetConfigId(data.configID);
		kiBoData.SetFlashParam(data.petData.flashParam);
		kiBoData.SetSpecialParam(data.petData.specialParam);
		kiBoData.SetSkinId(data.petData.wearSkinId);
		kiBoData.SetStarColorId(data.petData.starColorId);
		kiBoData.KiboBornPosition = data.position;
		kiBoData.KiboBornRotation = data.rotation;
		kiBoData.UUID = GetPlayerKiBoUid(entityId, FightObjType.FOKiboDuelPet);
		kiBoData.source_pet_guid = data.source_pet_guid;
		kiBoData.master = data.master;
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		kiBoData.SetTransform(relativeTransform);
		DataPropertyUtility.KiBoPropertyInitInfo info = new DataPropertyUtility.KiBoPropertyInitInfo
		{
			position = data.position,
			rotation = data.rotation,
			configID = data.configID,
			level = data.petData.level,
			campType = data.campType,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, int>(),
			skillsFromServer = new Dictionary<int, InjectData.SkillInfo>(),
			kiboSimulatorSolt = data.kiboSimulatorSolt
		};
		if (data.petData != null)
		{
			info.injectAttrs.AddRange(data.petData.attrs);
			foreach (InjectData.SkillInfo inherentSkill in data.petData.inherentSkills)
			{
				if (info.skillsFromServer.TryAdd(inherentSkill.skillId, inherentSkill))
				{
					info.skillLevels.Add(inherentSkill.skillId, inherentSkill.level);
				}
			}
			foreach (InjectData.SkillInfo geneSkill in data.petData.geneSkills)
			{
				if (info.skillsFromServer.TryAdd(geneSkill.skillId, geneSkill))
				{
					info.skillLevels.Add(geneSkill.skillId, geneSkill.level);
				}
			}
		}
		DataPropertyUtility.InitKiBoData(kiBoData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		int angle = (int)Vector3.SignedAngle(data.rotation * Vector3.forward, Vector3.forward, Vector3.up);
		ServiceProxy.Instance.Get<KiBoVersusService>().SendKiBoSummonReq(new KiBoVersusService.SummonKiBoMessageInfo
		{
			pet_guid = kiBoData.UUID,
			pos = data.position,
			source_pet_guid = data.source_pet_guid,
			angle = angle,
			del_guid = data.del_guid
		});
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoEntity>(kiBoData, handler, token);
		KiBoEntity kibo = entityHandle.GetEntity<KiBoEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kibo.SetPosition(info.position);
		kibo.SetRotation(info.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Simulator.Instance.setAgentPosition(kiBoData.rvoId, new RVOFix.Vector2(kiBoData.transform.position.x, kiBoData.transform.position.z));
		Singleton<EntityManager>.p_instance.m_kiBoEntityUUIDDic.set_Item(kiBoData.UUID, entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kibo.data.entityId, entityHandle);
		WorldAdapter.SyncPetAttr(kibo.data.entityId);
		RecordManager.RecordKiBoCreate(entityHandle);
		StoreManager.GetStore<KiBoDuelStore>().InitKiboRecordMap(entityHandle);
		string kiboCampOutlinePathWithFlash = GetKiboCampOutlinePathWithFlash(data.campType, kiBoData.flashParam);
		kibo.m_outLineEffect = EffectManager.GetEffectHandleRef(kiboCampOutlinePathWithFlash, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(kibo.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kibo.data.campType, kibo.data.entityType, effectRef);
			e.Play();
		});
		callBack?.Invoke(entityHandle);
	}

	public static void PreloadAllPlayerKibo(Action onCompleted)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		List<int> list = ((!Macro.IsKiboDuelSimulator) ? KiboDuelAPI.GetMapData().GetEnemy() : KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.GetKiboFakeTdList());
		int referenceID;
		if (Macro.IsKiboRingSimulator)
		{
			KiboRingSimulatorSceneManager.ReferenceID = GenerateRandomEntityId();
			referenceID = KiboRingSimulatorSceneManager.ReferenceID;
		}
		else
		{
			KiBoDuelSceneManager.ReferenceID = GenerateRandomEntityId();
			referenceID = KiBoDuelSceneManager.ReferenceID;
		}
		int preloadCount = store.petDict.Count + list.Count;
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in store.petDict)
		{
			Lens.Gameplay.UI.PetData petData = item.Value;
			PreloadKiBoEntityComponent preloadCom = ClassManager.Get<PreloadKiBoEntityComponent>();
			preloadCom.Preload(referenceID, petData.configId, () =>
			{
				if (preloadCom.cancelPreload)
				{
					preloadCom.DelayFree();
				}
				else
				{
					List<int> list2 = new List<int>();
					foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in petData.inherentSkills)
					{
						list2.Add(inherentSkill.Value.skillId);
					}
					foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in petData.geneSkills)
					{
						list2.Add(geneSkill.Value.skillId);
					}
					PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
					preloadSkillComponent.PreloadSkills(list2, referenceID, preloadSkillAnimation: true, preloadCom.GetAnimatorHash(), () =>
					{
						if (preloadCom.cancelPreload)
						{
							preloadCom.DelayFree();
						}
						else
						{
							ClassManager.Free(preloadSkillComponent);
							OnLoaded();
						}
					});
				}
			});
		}
		foreach (int enemyConfigID in list)
		{
			PreloadKiBoEntityComponent preloadCom2 = ClassManager.Get<PreloadKiBoEntityComponent>();
			preloadCom2.Preload(referenceID, enemyConfigID, () =>
			{
				if (preloadCom2.cancelPreload)
				{
					preloadCom2.DelayFree();
				}
				else
				{
					List<int> list2 = new List<int>();
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(enemyConfigID);
					List<List<int>> kiboSkillList = data.kiboSkillList;
					for (int i = 0; i < kiboSkillList.Count; i++)
					{
						list2.Add(kiboSkillList.get_Item(i).get_Item(1));
					}
					foreach (KeyValuePair<int, int> bPropertyskill in data.bPropertyskillList)
					{
						list2.Add(bPropertyskill.Value);
					}
					foreach (KeyValuePair<int, int> kiboBPropertyskill in data.kiboBPropertyskillList)
					{
						list2.Add(kiboBPropertyskill.Value);
					}
					PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
					preloadSkillComponent.InitPriority(EEntityType.KiBo, isMainControl: true);
					preloadSkillComponent.PreloadSkills(list2, referenceID, preloadSkillAnimation: true, preloadCom2.GetAnimatorHash(), () =>
					{
						if (preloadCom2.cancelPreload)
						{
							preloadCom2.DelayFree();
						}
						else
						{
							ClassManager.Free(preloadSkillComponent);
							OnLoaded();
						}
					});
				}
			});
		}
		void OnLoaded()
		{
			preloadCount--;
			if (preloadCount == 0)
			{
				onCompleted?.Invoke();
			}
		}
	}

	public static int CreateSummonKiBoMonsterEntity(CreateKiBoMonsterSummonData data, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<KiBoMonsterData> OnMonsterDataReady = null)
	{
		PreloadKiBoMonsterComponent preloadKiBoMonsterComponent = ClassManager.Get<PreloadKiBoMonsterComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoMonsterComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		if (!KiboDuelAPI.IsInKiBoDuel())
		{
			CreateNestCoopKiBoMonsterEntityTask(preloadKiBoMonsterComponent, num, data, callBack, OnMonsterDataReady).Forget();
		}
		return num;
	}

	public static int CreateKiBoAIFriendEntity(KiBoAIFriendInfo kiBoAIFriendInfo, Action<EntityHandle> callBack)
	{
		TDKiboDuelNpc data = TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetData(kiBoAIFriendInfo.configID);
		int num = 0;
		if (data != null)
		{
			PreloadKiBoAIFriendComponent preloadKiBoAIFriendComponent = ClassManager.Get<PreloadKiBoAIFriendComponent>();
			num = GenerateRandomEntityId();
			if (TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.heroId) == null)
			{
				return 0;
			}
			Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoAIFriendComponent);
			Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
			CreateKiBoAIFriendEntity(preloadKiBoAIFriendComponent, kiBoAIFriendInfo, data.heroId, num, callBack).Forget();
		}
		return num;
	}

	private static async UniTask CreateKiBoAIFriendEntity(PreloadKiBoAIFriendComponent preloadCom, KiBoAIFriendInfo data, int heroId, int entityID, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		TDKiboDuelNpc data2 = TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetData(data.configID);
		KiBoAIFriendData kiBoAIFriendData = ClassManager.Get<KiBoAIFriendData>();
		kiBoAIFriendData.Init(entityID);
		TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		TDUnit data4 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroId).unitId);
		kiBoAIFriendData.SetConfig(data3);
		kiBoAIFriendData.SetNestCoopNpcId(data.configID);
		kiBoAIFriendData.SetCampType(data.campType);
		kiBoAIFriendData.SetUnitConfig(data4);
		kiBoAIFriendData.SetConfigId(data3.id);
		kiBoAIFriendData.SetConfigName(data3.name.value);
		kiBoAIFriendData.SetControllerHash(preloadCom.GetAnimatorHash());
		kiBoAIFriendData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		kiBoAIFriendData.SetEntityType(EEntityType.KiBoAiFriend);
		kiBoAIFriendData.SetPlayerNetworkState(data.playerNetworkState);
		kiBoAIFriendData.UUID = data.uid;
		TDBattleBehaviortree data5 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data2.behaviortree);
		kiBoAIFriendData.SetBehaviorTreeID(data2.behaviortree);
		kiBoAIFriendData.SetAiPath(data5.kiboBehaviorTree[0]);
		List<int> skillList = data2.skillList;
		if (skillList != null && skillList.Count >= 2)
		{
			kiBoAIFriendData.skillProperty.skillInitData.skillList.Add(new SkillBaseData
			{
				skillId = skillList.get_Item(0),
				skillSlot = 701,
				skillLevel = 1
			});
			kiBoAIFriendData.skillProperty.skillInitData.skillList.Add(new SkillBaseData
			{
				skillId = skillList.get_Item(1),
				skillSlot = 702,
				skillLevel = 1
			});
		}
		TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data3.propertyId).baseAttributeId);
		TDTemplateValue data7 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetData(1).baseAttribute);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(data6, data7);
		kiBoAIFriendData.SetAllBasePropertyValue(dictionary);
		kiBoAIFriendData.aliveProperty.SetHp(dictionary.get_Item(5).baseValue, fromServer: true);
		kiBoAIFriendData.moveProperty.logicPosition = data.pos;
		kiBoAIFriendData.SetCorpseTime(data4.corpseTime);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		kiBoAIFriendData.SetTransform(transform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoAIFriendEntity>(kiBoAIFriendData, handler, token);
		KiBoAIFriendEntity entity = entityHandle.GetEntity<KiBoAIFriendEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		entity.SetWorldPosition(data.pos);
		kiBoAIFriendData.SetRotation(data.rot);
		callBack?.Invoke(entityHandle);
	}

	public static DataPropertyUtility.KiBoPropertyInitInfo BuildNestCoopKiBoPropertyInitInfoFormServer(ulong sourcePetGuid, Vector3 position, Quaternion rotation, int level, ECampType campType, int configID)
	{
		Lens.Gameplay.UI.PetData nestPet = StoreManager.GetStore<KiBoDuelStore>().GetNestPet(sourcePetGuid);
		DataPropertyUtility.KiBoPropertyInitInfo result = new DataPropertyUtility.KiBoPropertyInitInfo
		{
			position = position,
			rotation = rotation,
			configID = configID,
			level = level,
			campType = campType,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, int>(),
			skillsFromServer = new Dictionary<int, InjectData.SkillInfo>()
		};
		foreach (KeyValuePair<int, AttrInfo> item in nestPet.attrDict)
		{
			result.injectAttrs.Add(item.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in nestPet.inherentSkills)
		{
			InjectData.SkillInfo value = inherentSkill.Value;
			if (result.skillsFromServer.TryAdd(value.skillId, value))
			{
				result.skillLevels.Add(value.skillId, value.level);
			}
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in nestPet.geneSkills)
		{
			InjectData.SkillInfo value2 = geneSkill.Value;
			if (result.skillsFromServer.TryAdd(value2.skillId, value2))
			{
				result.skillLevels.Add(value2.skillId, value2.level);
			}
		}
		return result;
	}

	public static int CreateNestCoopKiBoEntityTaskByServer(ulong uid, ulong sourcePetGuid, Vector3 pos, Quaternion rot, int lv, Action<EntityHandle> callBack = null)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		Lens.Gameplay.UI.PetData nestPet = store.GetNestPet(sourcePetGuid);
		if (nestPet == null)
		{
			MJLog.LogError("要创建的pet不存在:{0}", sourcePetGuid);
			return 0;
		}
		CreateKiBoEntityData data = default;
		data.uid = uid;
		data.source_pet_guid = sourcePetGuid;
		data.configID = nestPet.configId;
		data.position = pos;
		data.rotation = rot;
		data.campType = ECampType.Blue;
		data.petData = new InjectData.PetData();
		data.petData.petId = nestPet.configId;
		data.petData.level = lv;
		data.petData.flashParam = nestPet.HasFlashGene();
		data.petData.specialParam = (int)nestPet.color;
		data.petData.starColorId = (int)nestPet.colorMatId;
		data.petData.wearSkinId = (int)nestPet.wearSkinId;
		data.kiboSimulatorSolt = nestPet.cardIndex;
		foreach (KeyValuePair<int, int> item in nestPet.skillDic)
		{
			data.petData.skillIdDict.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, AttrInfo> item2 in nestPet.attrDict)
		{
			data.petData.attrs.Add(item2.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in nestPet.inherentSkills)
		{
			data.petData.inherentSkills.Add(inherentSkill.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in nestPet.geneSkills)
		{
			data.petData.geneSkills.Add(geneSkill.Value);
		}
		if (store.IsNpcSummon(sourcePetGuid, out var npcGuid))
		{
			data.master = GetAliveEntityByUUID(npcGuid);
			data.masterGuid = npcGuid;
			data.playerNetworkState = EPlayerNetworkState.LocalControlled;
		}
		else
		{
			if (!store.IsPlayerSummon(sourcePetGuid, out var playerGuid))
			{
				return 0;
			}
			EntityHandle master = AzurWorld.playerMgr.GetPlayerData(playerGuid)?.playerEntity;
			if (playerGuid == AzurWorld.playerMgr.myPlayerId)
			{
				data.playerNetworkState = EPlayerNetworkState.LocalControlled;
			}
			else
			{
				data.playerNetworkState = EPlayerNetworkState.RemoteControlled;
			}
			data.masterGuid = playerGuid;
			data.master = master;
		}
		PreloadKiBoEntityComponent preloadKiBoEntityComponent = ClassManager.Get<PreloadKiBoEntityComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoEntityComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateNestCoopKiBoEntityTask(preloadKiBoEntityComponent, num, data, callBack).Forget();
		return num;
	}

	private static async UniTask CreateNestCoopBaseTowerEntityTask(PreloadBaseTowerComponent preloadCom, int entityId, CreateBaseTowerData towerCreateData, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, towerCreateData, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		if (StoreManager.GetStore<KiBoDuelStore>().GetNestPet(towerCreateData.sourcePetGuid) == null)
		{
			MJLog.LogError("要创建的水晶不存在:{0}", towerCreateData.sourcePetGuid);
			return;
		}
		DataPropertyUtility.KiBoPropertyInitInfo info = BuildNestCoopKiBoPropertyInitInfoFormServer(towerCreateData.sourcePetGuid, towerCreateData.position, towerCreateData.rotation, towerCreateData.level, towerCreateData.campType, towerCreateData.configID);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(towerCreateData.configID);
		TowerData towerData = ClassManager.Get<TowerData>();
		towerData.Init(entityId);
		towerData.SetEntityType(EEntityType.BaseTower);
		towerData.SetControllerHash(preloadCom.GetAnimatorHash());
		towerData.SetConfigId(towerCreateData.configID);
		towerData.SetConfig(data);
		towerData.UUID = towerCreateData.uid;
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		towerData.SetTransform(transform);
		DataPropertyUtility.InitTowerData(towerData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(towerData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		towerData.SetPlayerNetworkState(towerCreateData.playerNetworkState);
		TowerHandler handler = ClassManager.Get<TowerHandler>();
		EntityHandle entityHandle = await CreateEntity<BaseTowerEntity>(towerData, handler, token);
		BaseTowerEntity entity = entityHandle.GetEntity<BaseTowerEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		entity.SetWorldPosition(towerCreateData.position);
		towerData.SetRotation(towerCreateData.rotation);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(entity.data.entityId, entityHandle);
		WorldAdapter.SyncBaseTowerAttr(entity.data.entityId);
		callBack?.Invoke(entityHandle);
		AzurWorld.NestCoopMgr.Dispatch(ENestCoopEvent.TowerEntityCreated, VarList.Get() < entityId);
	}

	private static async UniTask CreateNestCoopDefenseTowerEntityTask(PreloadDefenseTowerComponent preloadCom, int entityId, CreateDefenseTowerData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		if (StoreManager.GetStore<KiBoDuelStore>().GetNestPet(data.sourcePetGuid) == null)
		{
			MJLog.LogError("要创建的防御塔不存在:{0}", data.sourcePetGuid);
			return;
		}
		DataPropertyUtility.KiBoPropertyInitInfo info = BuildNestCoopKiBoPropertyInitInfoFormServer(data.sourcePetGuid, data.position, data.rotation, data.level, data.campType, data.configID);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.configID);
		TowerData towerData = ClassManager.Get<TowerData>();
		towerData.Init(entityId);
		towerData.SetEntityType(EEntityType.DefenseTower);
		towerData.SetControllerHash(preloadCom.GetAnimatorHash());
		towerData.SetConfigId(data.configID);
		towerData.SetConfig(data2);
		towerData.UUID = data.uid;
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		towerData.SetTransform(transform);
		DataPropertyUtility.InitTowerData(towerData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(towerData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		TowerHandler handler = ClassManager.Get<TowerHandler>();
		EntityHandle entityHandle = await CreateEntity<DefenseTowerEntity>(towerData, handler, token);
		DefenseTowerEntity entity = entityHandle.GetEntity<DefenseTowerEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		towerData.SetPosition(data.position);
		towerData.SetRotation(data.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(entity.data.entityId, entityHandle);
		WorldAdapter.SyncDefenseTowerAttr(entity.data.entityId);
		callBack?.Invoke(entityHandle);
	}

	private static async UniTask CreateNestCoopKiBoEntityTask(PreloadKiBoEntityComponent preloadCom, int entityId, CreateKiBoEntityData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		if (preloadCom.cancelPreload)
		{
			return;
		}
		KiBoData kiBoData = ClassManager.Get<KiBoData>();
		kiBoData.Init(entityId);
		kiBoData.SetEntityType(EEntityType.KiBo);
		kiBoData.SetControllerHash(preloadCom.GetAnimatorHash());
		kiBoData.SetConfigId(data.configID);
		kiBoData.SetFlashParam(data.petData.flashParam);
		kiBoData.SetSpecialParam(data.petData.specialParam);
		kiBoData.SetSkinId(data.petData.wearSkinId);
		kiBoData.SetStarColorId(data.petData.starColorId);
		kiBoData.KiboBornPosition = data.position;
		kiBoData.KiboBornRotation = data.rotation;
		kiBoData.UUID = data.uid;
		kiBoData.source_pet_guid = data.source_pet_guid;
		kiBoData.master = data.master;
		kiBoData.SetPlayerNetworkState(data.playerNetworkState);
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		kiBoData.SetTransform(relativeTransform);
		DataPropertyUtility.KiBoPropertyInitInfo info = new DataPropertyUtility.KiBoPropertyInitInfo
		{
			position = data.position,
			rotation = data.rotation,
			configID = data.configID,
			level = data.petData.level,
			campType = data.campType,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, int>(),
			skillsFromServer = new Dictionary<int, InjectData.SkillInfo>(),
			kiboSimulatorSolt = data.kiboSimulatorSolt
		};
		if (data.petData != null)
		{
			info.injectAttrs.AddRange(data.petData.attrs);
			foreach (InjectData.SkillInfo inherentSkill in data.petData.inherentSkills)
			{
				if (info.skillsFromServer.TryAdd(inherentSkill.skillId, inherentSkill))
				{
					info.skillLevels.Add(inherentSkill.skillId, inherentSkill.level);
				}
			}
			foreach (InjectData.SkillInfo geneSkill in data.petData.geneSkills)
			{
				if (info.skillsFromServer.TryAdd(geneSkill.skillId, geneSkill))
				{
					info.skillLevels.Add(geneSkill.skillId, geneSkill.level);
				}
			}
		}
		DataPropertyUtility.InitKiBoData(kiBoData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoEntity>(kiBoData, handler, token);
		KiBoEntity kibo = entityHandle.GetEntity<KiBoEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kibo.SetPosition(info.position);
		kibo.SetRotation(info.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Simulator.Instance.setAgentPosition(kiBoData.rvoId, new RVOFix.Vector2(kiBoData.transform.position.x, kiBoData.transform.position.z));
		Singleton<EntityManager>.p_instance.m_kiBoEntityUUIDDic.set_Item(kiBoData.UUID, entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kibo.data.entityId, entityHandle);
		WorldAdapter.SyncPetAttr(kibo.data.entityId);
		RecordManager.RecordKiBoCreate(entityHandle);
		StoreManager.GetStore<KiBoDuelStore>().InitKiboRecordMap(entityHandle);
		string outlinePath = GetOutlinePath(data);
		kibo.m_outLineEffect = EffectManager.GetEffectHandleRef(outlinePath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(kibo.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kibo.data.campType, kibo.data.entityType, effectRef);
			e.Play();
		});
		AliveEntity aliveEntity = data.master?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity is KiBoAIFriendEntity kiBoAIFriendEntity)
		{
			kiBoAIFriendEntity.data.kiBoAICardProperty.OnSummonRsp(data.source_pet_guid, result: true, entityHandle);
		}
		callBack?.Invoke(entityHandle);
	}

	public static EntityHandle GetNestCoopTowerEntity()
	{
		foreach (EntityHandle kiBoEntity in Singleton<EntityManager>.p_instance.m_kiBoEntityList)
		{
			if (kiBoEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.BaseTower)
			{
				return kiBoEntity;
			}
		}
		return null;
	}

	private static async UniTask CreateNestCoopKiBoMonsterEntityTask(PreloadKiBoMonsterComponent preloadCom, int entityID, CreateKiBoMonsterSummonData data, Action<EntityHandle> callBack, Action<KiBoMonsterData> OnMonsterDataReady = null)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		KiBoMonsterData kiBoMonsterData = ClassManager.Get<KiBoMonsterData>();
		kiBoMonsterData.Init(entityID);
		kiBoMonsterData.SetPlayerNetworkState(data.networkState);
		kiBoMonsterData.SetControllerHash(preloadCom.GetAnimatorHash());
		kiBoMonsterData.SetEnemyPackId(data.enemyPackId);
		kiBoMonsterData.SetEntityType(EEntityType.KiBoMonster);
		kiBoMonsterData.SetConfigId(data.configID);
		kiBoMonsterData.SetBornPos(data.position);
		kiBoMonsterData.SetBornRot(data.rotation);
		kiBoMonsterData.UUID = data.uuid;
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		kiBoMonsterData.SetConfig(data2);
		kiBoMonsterData.SetCollisionType(data2.collisionType);
		kiBoMonsterData.SetUnitConfig(data3);
		kiBoMonsterData.SetUnitPropertyConfig(data4);
		kiBoMonsterData.SetConfigName(data2.name.value);
		kiBoMonsterData.SetCampType(data.campType);
		kiBoMonsterData.SetCorpseTime(data3.corpseTime);
		kiBoMonsterData.SetBehaviorTreeID(data4.behavior);
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboBehaviorTree[0];
		kiBoMonsterData.SetAiPath(aiPath);
		kiBoMonsterData.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		kiBoMonsterData.SetLevel(data.level);
		int attackSkillIdLevel = 1;
		kiBoMonsterData.skillProperty.skillInitData.attackSkillId = data2.attackSkill;
		kiBoMonsterData.skillProperty.skillInitData.attackSkillIdLevel = attackSkillIdLevel;
		DataPropertyUtility.InitBaseSkillData(data2.GetSkillList(), null, kiBoMonsterData.skillProperty);
		DataPropertyUtility.InitBasePassiveSkillData(data2.GetPassiveSkillList(), null, kiBoMonsterData.skillProperty);
		DataPropertyUtility.InitBaseBackupSkillData(data2.GetPBackupSkillList(), null, kiBoMonsterData.skillProperty);
		int level = data.level;
		level = MyMath.Max(1, level);
		TDEnemyPack data5 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.enemyPackId == 0) ? data.configID : data.enemyPackId);
		int num = ((data5 != null) ? data5.templateID : data2.enemyType);
		int key = (3000 + num) * 1000 + level;
		TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data4.baseAttributeId);
		TDTemplateValue data7 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> attribute = FormulaUtility.CalculateAttribute(data6, data7);
		if (data2.IsMultipleHp())
		{
			kiBoMonsterData.aliveProperty.SetHpCount(data2.GetHpIndex().Count);
			if (AzurWorld.service.entity.TryGetEntityFightInfo(kiBoMonsterData.UUID, out var entityFightInfo))
			{
				kiBoMonsterData.aliveProperty.SetHpIndex((int)entityFightInfo.phase);
				if (attribute.TryGetValue(5, out var value))
				{
					kiBoMonsterData.SetMultipleHpInfo(value, data2.GetHpIndex());
					attribute.set_Item(5, kiBoMonsterData.GetMultipleHpByHpIndex((int)entityFightInfo.phase));
				}
			}
			else
			{
				kiBoMonsterData.aliveProperty.SetHpIndex(0);
				if (attribute.TryGetValue(5, out var value2))
				{
					kiBoMonsterData.SetMultipleHpInfo(value2, data2.GetHpIndex());
					attribute.set_Item(5, kiBoMonsterData.GetMultipleHpByHpIndex(0));
				}
			}
		}
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoMonsterData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		kiBoMonsterData.SetAllBasePropertyValue(attribute);
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		kiBoMonsterData.SetTransform(relativeTransform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		OnMonsterDataReady?.Invoke(kiBoMonsterData);
		EntityHandle entityHandle = await CreateEntity<KiBoMonsterEntity>(kiBoMonsterData, handler, token);
		KiBoMonsterEntity kiBoMonsterEntity = entityHandle.GetEntity<KiBoMonsterEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kiBoMonsterEntity.SetWorldPosition(data.position);
		kiBoMonsterData.SetRotation(data.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kiBoMonsterEntity.data.entityId, entityHandle);
		string nestKiboCampOutlinePathByCamp = GetNestKiboCampOutlinePathByCamp(data.campType, data.flashParam);
		kiBoMonsterEntity.m_outLineEffect = EffectManager.GetEffectHandleRef(nestKiboCampOutlinePathByCamp, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(kiBoMonsterEntity.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kiBoMonsterEntity.data.campType, kiBoMonsterEntity.data.entityType, effectRef);
			e.Play();
		});
		callBack?.Invoke(entityHandle);
	}

	private static string GetOutlinePath(CreateKiBoEntityData data)
	{
		string result = BattleConfigManager.Data.nestcoopP3OutlineEffect;
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		ulong masterGuid = data.masterGuid;
		switch (store.GetNestOwnerPos(masterGuid))
		{
		case 1:
			result = BattleConfigManager.Data.nestcoopP1OutlineEffect;
			break;
		case 2:
			result = BattleConfigManager.Data.nestcoopP2OutlineEffect;
			break;
		case 3:
			result = BattleConfigManager.Data.nestcoopP3OutlineEffect;
			break;
		}
		return result;
	}

	public static void ClearNestCoopEntity()
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			AliveEntity entity = allEntity.GetEntity<AliveEntity>();
			if (entity.IsValid() && (entity.data.entityType == EEntityType.Bullet || entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.DefenseTower || entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.Item))
			{
				RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, PreloadComponent> item in Singleton<EntityManager>.p_instance.m_preloadDic)
		{
			if (item.Value is PreloadDefenseTowerComponent || item.Value is PreloadBaseTowerComponent || item.Value is PreloadKiBoEntityComponent || item.Value is PreloadBulletComponent)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			RemoveEntityWithEntityId(item2);
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
		BulletShootManager.Clear();
	}

	private static async UniTask CreateKiBoRingEntityTask(PreloadKiBoEntityComponent preloadCom, int entityId, CreateKiBoEntityData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		if (!Macro.IsKiboRingSimulator)
		{
			await AzurWorld.KiboDuelArenaMgr.WaitSceneRootReady(token);
		}
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		if (preloadCom.cancelPreload)
		{
			return;
		}
		KiBoData kiBoData = ClassManager.Get<KiBoData>();
		kiBoData.Init(entityId);
		kiBoData.SetEntityType(EEntityType.KiBo);
		kiBoData.kiBoCardProperty.SetState(data.state);
		kiBoData.SetControllerHash(preloadCom.GetAnimatorHash());
		kiBoData.SetConfigId(data.configID);
		kiBoData.SetFlashParam(data.petData.flashParam);
		kiBoData.SetSpecialParam(data.petData.specialParam);
		kiBoData.SetSkinId(data.petData.wearSkinId);
		kiBoData.SetStarColorId(data.petData.starColorId);
		kiBoData.KiboBornPosition = data.position;
		kiBoData.KiboBornRotation = data.rotation;
		kiBoData.UUID = data.uid;
		kiBoData.source_pet_guid = data.source_pet_guid;
		kiBoData.master = data.master;
		kiBoData.SetPlayerNetworkState(data.playerNetworkState);
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		kiBoData.SetTransform(relativeTransform);
		DataPropertyUtility.KiBoPropertyInitInfo info = new DataPropertyUtility.KiBoPropertyInitInfo
		{
			position = data.position,
			rotation = data.rotation,
			configID = data.configID,
			level = data.petData.level,
			campType = data.campType,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, int>(),
			skillsFromServer = new Dictionary<int, InjectData.SkillInfo>(),
			kiboSimulatorSolt = data.kiboSimulatorSolt
		};
		if (data.petData != null)
		{
			info.injectAttrs.AddRange(data.petData.attrs);
			foreach (InjectData.SkillInfo inherentSkill in data.petData.inherentSkills)
			{
				if (info.skillsFromServer.TryAdd(inherentSkill.skillId, inherentSkill))
				{
					info.skillLevels.Add(inherentSkill.skillId, inherentSkill.level);
				}
			}
			foreach (InjectData.SkillInfo geneSkill in data.petData.geneSkills)
			{
				if (info.skillsFromServer.TryAdd(geneSkill.skillId, geneSkill))
				{
					info.skillLevels.Add(geneSkill.skillId, geneSkill.level);
				}
			}
		}
		DataPropertyUtility.InitKiBoData(kiBoData, info);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoEntity>(kiBoData, handler, token);
		KiBoEntity kibo = entityHandle.GetEntity<KiBoEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kibo.SetPosition(info.position);
		kibo.SetRotation(info.rotation);
		Singleton<EntityManager>.p_instance.m_kiBoEntityUUIDDic.set_Item(kiBoData.UUID, entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kibo.data.entityId, entityHandle);
		WorldAdapter.SyncPetAttr(kibo.data.entityId);
		RecordManager.RecordKiBoCreate(entityHandle);
		StoreManager.GetStore<KiBoDuelStore>().InitKiboRecordMap(entityHandle);
		if (data.state == KiBoCardProperty.State.Card)
		{
			kibo.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
			kibo.SetPosition(Vector3.zero);
			kibo.SetRotation(Quaternion.identity);
			kibo.data.banishProperty.SetCanBeCollided("KiBoRingReplace", MixBool.ETriState.False);
		}
		string kiboCampOutlinePathWithFlash = GetKiboCampOutlinePathWithFlash(data.campType, kiBoData.flashParam);
		kibo.m_outLineEffect = EffectManager.GetEffectHandleRef(kiboCampOutlinePathWithFlash, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(kibo.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kibo.data.campType, kibo.data.entityType, effectRef);
			e.Play();
		});
		callBack?.Invoke(entityHandle);
	}

	public static void TriggerDead(int entityId)
	{
		using (new ProfilerScopeName("EntityDead"))
		{
			if (!Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out var value))
			{
				return;
			}
			if (value.entity is PetEntity petEntity)
			{
				petEntity.Transmit(ETransmitType.PetDie, null);
			}
			else if (value.entity is AliveEntity { aliveStateNetwork: var aliveStateNetwork })
			{
				if (aliveStateNetwork != null)
				{
					aliveStateNetwork.Dead();
				}
				else
				{
					OnEntityDead(entityId);
				}
			}
		}
	}

	public static void OnEntityDead(int entityId, bool triggerDyingHandler = true)
	{
		using (new ProfilerScopeName("OnEntityDead"))
		{
			if (Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out var value))
			{
				Singleton<EntityManager>.p_instance.m_deadingEntityList.Add(entityId);
				if (triggerDyingHandler)
				{
					entityDyingHandler?.Invoke(value);
				}
			}
		}
	}

	public static void TriggerOverHurt(int entityId)
	{
		using (new ProfilerScopeName("EntityOverHurt"))
		{
			if (Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out var value) && value.entity is AliveEntity { aliveStateNetwork: { } aliveStateNetwork })
			{
				aliveStateNetwork.EnterOverHurt();
			}
		}
	}

	public static void TriggerRevive(int entityId)
	{
		using (new ProfilerScopeName("EntityRevive"))
		{
			if (Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out var value) && value.entity is AliveEntity { aliveStateNetwork: { } aliveStateNetwork })
			{
				aliveStateNetwork.EnterRevive();
			}
		}
	}

	public void UpdateBattleFields()
	{
	}

	public void LateUpdateBattleFields()
	{
	}

	public void ResetBattleFields()
	{
		m_battleFields.Clear();
		m_battleFieldrDic.Clear();
	}

	public static int CreateBattleFieldEntity(CreateBattleFieldData fieldData, Action<EntityHandle> callBack = null)
	{
		PreloadBattleFieldComponent preloadCom = ClassManager.Get<PreloadBattleFieldComponent>();
		int entityId = GenerateRandomEntityId();
		string text = "";
		text = BattleConfigManager.Data.battleTypeEnumDic[(int)fieldData.battleType];
		if (string.IsNullOrEmpty(text))
		{
			MJLog.LogError("该战场没配置好状态机,id为{0}", (int)fieldData.battleType);
			ClassManager.Free(preloadCom);
			return 0;
		}
		fieldData.path = text;
		UniTask.Void(async () =>
		{
			try
			{
				BattleFieldData battleFieldData = ClassManager.Get<BattleFieldData>();
				battleFieldData.Init(entityId);
				battleFieldData.SetEntityType(EEntityType.BattleField);
				RelativeTransform transform = ClassManager.Get<RelativeTransform>();
				battleFieldData.SetTransform(transform);
				battleFieldData.CreateBattleFieldWithCreateData(fieldData);
				BattleFieldHandler handler = ClassManager.Get<BattleFieldHandler>();
				EntityHandle obj = await CreateEntity<BattleFieldEntity>(battleFieldData, handler, preloadCom.PrepareCreateEntityCTS().Token);
				battleFieldData.SetPosition(Vector3.zero);
				battleFieldData.SetRotation(Quaternion.identity);
				battleFieldData.SetCampType(ECampType.None);
				callBack?.Invoke(obj);
			}
			finally
			{
				ClassManager.Free(preloadCom);
			}
		});
		return entityId;
	}

	[Obsolete("没有战场数据的概念了")]
	public static void OnServerSyncMonster(EntityHandle monsterEntity, BattleFieldData data)
	{
	}

	public static EntityHandle GetBattleField(int battleFieldId)
	{
		if (Singleton<EntityManager>.p_instance.m_battleFieldrDic.TryGetValue(battleFieldId, out var value))
		{
			return value;
		}
		return null;
	}

	public static void RemoveBattleField(int battleFieldId)
	{
		if (Singleton<EntityManager>.p_instance.m_battleFieldrDic.TryGetValue(battleFieldId, out var value))
		{
			Singleton<EntityManager>.p_instance.m_battleFields.Remove(value);
			Singleton<EntityManager>.p_instance.m_battleFieldrDic.Remove(battleFieldId);
		}
	}

	[BlackList]
	public static void CreateBullet(BulletBornInfo bulletborninfo, IShootOwner _shootOwner, EntityHandle _detectTarget)
	{
		if (bulletborninfo.bulletId <= 0)
		{
			return;
		}
		ConfigBulletConfig bulletConfig = SkillConfigManager.GetBulletConfig((uint)bulletborninfo.bulletId);
		if (bulletConfig == null)
		{
			return;
		}
		BulletData bulletData = null;
		bulletData = ((bulletConfig.bulletType != EBulletType.NormalBullet) ? ClassManager.Get<LinkBulletData>() : ClassManager.Get<BulletData>());
		InitBulletData(bulletborninfo.bulletId, bulletData);
		bulletData.SetBornDir(bulletborninfo.bornDir);
		bulletData.SetCurDir(bulletborninfo.bornDir.normalized);
		bulletData.SetBornPosition(bulletborninfo.bornPosition);
		bulletData.SetBornRotation(bulletborninfo.bornRotation);
		bulletData.SetShootMatrix4x4(bulletborninfo.bornShootMatrix);
		bulletData.SetShootOwnerMatrix4x4(bulletborninfo.bornShootOwnerMatrix);
		bulletData.SetPlayerNetworkState(EPlayerNetworkState.LocalControlled);
		bulletData.SetLinkGroupId(bulletborninfo.linkGroupId);
		bulletData.SetShotIndex(bulletborninfo.shotIndex);
		bulletData.SetVerifyInfo(new CustomBattleVerifyInfo
		{
			battleIndex = BattleVerifyService.GetBattleIndex(),
			relatedIndex = bulletborninfo.sourceInfo.relatedIndex,
			skillVerifyType = bulletborninfo.sourceInfo.skillVerifyType,
			source_id = (uint)bulletborninfo.sourceInfo.sourceId,
			opTime = (ulong)TimeUtility.NowMillisecond
		});
		ServiceProxy.Instance.Get<BattleVerifyService>().LogBulletInfo(bulletborninfo.bulletId, bulletData.verifyInfo);
		int num = 0;
		BulletShootOwner bulletShootOwner = _shootOwner as BulletShootOwner;
		if (bulletShootOwner.SkillOwner != null)
		{
			if (bulletborninfo.shootTargetEntityId != 0 && GetEntity(bulletborninfo.shootTargetEntityId).IsValid())
			{
				bulletData.SetLockTarget(GetEntity(bulletborninfo.shootTargetEntityId));
			}
			else
			{
				EntityHandle player = GetPlayer(bulletShootOwner.SkillOwner.entity.data.playerId);
				if (player != null && player?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
				{
					bulletData.SetLockTarget(player?.GetEntity<AliveEntity>().data.lookAtLockTarget);
				}
				else
				{
					bulletData.SetLockTarget(bulletShootOwner.SkillOwner.GetEntity<AliveEntity>().data.lockTarget);
				}
			}
			bulletData.SetOwner(bulletShootOwner.SkillOwner);
			bulletData.SetCampType(bulletShootOwner.SkillOwner.GetEntity<AliveEntity>().data.campType);
			if (bulletConfig.replaceReboundEffect)
			{
				AliveEntity entity = bulletShootOwner.SkillOwner.GetEntity<AliveEntity>();
				num = entity.data.skillSyncInfo.reboundConfigId;
				ConfigBulletConfig bulletConfig2 = SkillConfigManager.GetBulletConfig((uint)num);
				if (bulletConfig2 != null)
				{
					bulletData.SetEffectMediaPackName(bulletConfig2.effectMediaPackName, bulletConfig2.effectAudioPackName);
					bulletData.SetDeathEffectMediaPackName(bulletConfig2.deathEffectMediaPackName, bulletConfig2.deathEffectAudioPackName);
					bulletData.SetBornPosition(entity.data.skillSyncInfo.reboundBulletPosition);
				}
			}
		}
		bulletData.SetShotOwner(bulletShootOwner.ShootOwner, _detectTarget);
		bulletData.SetOwnSkillId(_shootOwner.skillId);
		bulletData.SetOwnSkillIndex(_shootOwner.skillIndex);
		bulletData.SetSkillTargetPosition(bulletShootOwner.skillTargetPosition);
		bulletData.SetSkillTargetRotation(bulletShootOwner.skillTargetRotation);
		if (bulletShootOwner.damageEffectId > 0)
		{
			bulletData.SetDamageEffectId(bulletShootOwner.damageEffectId);
		}
		if (bulletShootOwner.ShootOwner != null && bulletShootOwner.ShootOwner.IsValid())
		{
			bulletData.CopyPositionRecord(bulletShootOwner.ShootOwner.GetEntity<AliveEntity>().data.positionRecord);
		}
		ulong bulletUid = (bulletData.UUID = GetUUID(bulletData.entityId, (int)AzurWorld.playerMgr.myPlayerId, 0, FightObjType.FOBullet));
		ulong ownerUid = 0uL;
		if (bulletData.owner.IsValid())
		{
			ownerUid = bulletData.owner.GetEntity<AliveEntity>().data.UUID;
		}
		ulong targetUid = 0uL;
		if (bulletData.lockTarget != null && bulletData.lockTarget.IsValid())
		{
			targetUid = bulletData.lockTarget.GetEntity<AliveEntity>().data.UUID;
		}
		ulong creator = 0uL;
		if (bulletShootOwner.ShootOwner != null && bulletShootOwner.ShootOwner.IsValid())
		{
			creator = bulletShootOwner.ShootOwner.GetEntity<AliveEntity>().data.UUID;
		}
		ServiceProxy.Instance.Get<BulletService>().AddCreateBullet(ownerUid, creator, bulletUid, targetUid, bulletData.ownSkillId, bulletborninfo.bulletId, bulletborninfo.bornPosition, bulletborninfo.bornDir, bulletborninfo.bornRotation.eulerAngles, bulletborninfo.bornShootMatrix.GetPosition(), bulletborninfo.bornShootMatrix.rotation.eulerAngles, bulletborninfo.bornShootOwnerMatrix.GetPosition(), bulletborninfo.bornShootOwnerMatrix.rotation.eulerAngles, bulletShootOwner.skillTargetPosition, bulletShootOwner.skillTargetRotation.eulerAngles, bulletData.verifyInfo, num, bulletborninfo.linkTargetCount, bulletShootOwner.damageEffectId);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(bulletData.entityId);
		Singleton<EntityManager>.p_instance.m_batchCreateBulletInfos.Add(bulletData);
	}

	[BlackList]
	public static void BatchCreateBullet()
	{
		for (int i = 0; i < Singleton<EntityManager>.p_instance.m_batchCreateBulletInfos.Count; i++)
		{
			BulletData bulletData = Singleton<EntityManager>.p_instance.m_batchCreateBulletInfos.get_Item(i);
			PreloadBulletComponent preloadBulletComponent = ClassManager.Get<PreloadBulletComponent>();
			preloadBulletComponent.PreLoad(bulletData.entityId, bulletData.bulletConfig, () =>
			{
				Singleton<EntityManager>.p_instance.RemovePreloadMonitor(bulletData.entityId);
				UniTask.Void(async () =>
				{
					if (preloadBulletComponent.cancelPreload)
					{
						preloadBulletComponent.DelayFree();
					}
					else
					{
						AliveHandler handler = ClassManager.Get<AliveHandler>();
						EntityHandle entityHandle = ((bulletData.bulletConfig.bulletType != EBulletType.NormalBullet) ? (await CreateEntity<LinkBulletEntity>(bulletData, handler)) : (await CreateEntity<BulletEntity>(bulletData, handler)));
						Singleton<EntityManager>.p_instance.CreateEntityMonitor(bulletData.entityId);
						Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
						ClassManager.Free(preloadBulletComponent);
						BulletShootManager.OnBulletCreateSuccess(entityHandle);
					}
				});
			});
		}
		Singleton<EntityManager>.p_instance.m_batchCreateBulletInfos.Clear();
		ServiceProxy.Instance.Get<BulletService>().TriggerSendCreate();
	}

	private static void InitBulletData(int bulletId, BulletData bulletData)
	{
		ConfigBulletConfig bulletConfig = SkillConfigManager.GetBulletConfig((uint)bulletId);
		if (bulletConfig == null)
		{
			return;
		}
		int entityId = GenerateRandomEntityId();
		bulletData.Init(entityId);
		bulletData.SetBulletFilterType(bulletConfig.bulletFilterType);
		bulletData.SetConfigId(bulletId);
		bulletData.SetBulletConfig(bulletConfig);
		bulletData.SetFreezeEffectRotX(bulletConfig.freezeEffectRotX);
		bulletData.SetFreezeEffectRotY(bulletConfig.freezeEffectRotY);
		bulletData.SetFreezeEffectRotZ(bulletConfig.freezeEffectRotZ);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		bulletData.SetTransform(transform);
		bulletData.SetEntityType(EEntityType.Bullet);
		bulletData.SetBulletMoveType(bulletConfig.bulletMoveType);
		bulletData.SetSpeed(bulletConfig.speed);
		bulletData.SetDamageEffectId(bulletConfig.damageEffectId);
		bulletData.SetCurSpeedCurve(bulletConfig.speedCurve.ToAnimationCurve());
		bulletData.SetCurSpeedType(bulletConfig.speedType);
		bulletData.SetStartRotateSpeed(bulletConfig.startRotateSpeed);
		bulletData.SetRotateAcceleratedSpeed(bulletConfig.rotateAcceleratedSpeed);
		bulletData.SetCaptureDistance(bulletConfig.captureDistance);
		if (bulletConfig.bulletMoveType == EBulletMoveType.Track)
		{
			bulletData.SetHorizontal(bulletConfig.horizontal);
		}
		else if (bulletConfig.bulletAdGroundParameter.adhereGroundType == BulletAdGroundParameter.EAdhereGroundType.ForwardHor)
		{
			bulletData.SetHorizontal(bulletConfig.horizontal);
		}
		else
		{
			bulletData.SetHorizontal(_horizontal: false);
		}
		bulletData.SetG(bulletConfig.g);
		bulletData.SetParabolaHeight(bulletConfig.parabolaHeight);
		bulletData.SetMinParabolaHeight(bulletConfig.minParabolaHeight);
		bulletData.SetBulletTargetType(bulletConfig.bulletTargetType);
		bulletData.SetBulletTargetCustom(bulletConfig.bulletTargetCustomInfo);
		bulletData.SetCurAngularSpeedType(bulletConfig.angularSpeedType);
		bulletData.SetCurAngularSpeedCurve(bulletConfig.angularSpeedCurve.ToAnimationCurve());
		bulletData.SetCurRotationAxis(bulletConfig.rotationAxis);
		bulletData.SetCurAngularSpeed(bulletConfig.angularSpeed);
		bulletData.SetDisableDeadEffect(_disableDeadEffect: false);
		bulletData.SetFollowMainControl(bulletConfig.followMainControl);
		bulletData.SetCanBeRebound(bulletConfig.canBeRebound);
		bulletData.SetReboundSkillId(bulletConfig.reboundSkillId);
		bulletData.SetReboundSubSkillId(bulletConfig.reboundSubSkillId);
		bulletData.SetReplaceReboundEffect(bulletConfig.replaceReboundEffect);
		bulletData.SetEffectMediaPackName(bulletConfig.effectMediaPackName, bulletConfig.effectAudioPackName);
		bulletData.SetDeathEffectMediaPackName(bulletConfig.deathEffectMediaPackName, bulletConfig.deathEffectAudioPackName);
		bulletData.SetSurroundCenterType(bulletConfig.surroundInfo.surroundCenterType);
		bulletData.SetSurroundEnterTrackSpeed(bulletConfig.surroundInfo.surroundEnterTrackSpeed);
		bulletData.SetSurroundRadius(bulletConfig.surroundInfo.surroundRadius);
		bulletData.SetSurroundOffset(bulletConfig.surroundInfo.surroundOffset);
		bulletData.SetSurroundBoneName(bulletConfig.surroundInfo.surroundBoneName);
		bulletData.SetSurroundRotationType(bulletConfig.surroundInfo.surroundRotationType);
		bulletData.SetSurroundTargetType(bulletConfig.surroundInfo.surroundTargetType);
		bulletData.SetSurroundRotationDir(bulletConfig.surroundInfo.surroundRotationDir);
		bulletData.SetBornToSurroundDir(bulletConfig.surroundInfo.bornToSurroundDir);
		bulletData.SetFollowOffset(bulletConfig.followInfo.followOffset);
		bulletData.SetFollowRotation(bulletConfig.followInfo.followRotation);
		if (bulletConfig.bulletAdGroundParameter != null)
		{
			if (bulletConfig.bulletMoveType == EBulletMoveType.Line || bulletConfig.bulletMoveType == EBulletMoveType.Track || bulletConfig.bulletMoveType == EBulletMoveType.TransferToTargetPos)
			{
				bulletData.SetAdhereGroundType(bulletConfig.bulletAdGroundParameter.adhereGroundType);
				bulletData.SetGroundHeightUpRange(bulletConfig.bulletAdGroundParameter.groundHeightUpRange);
				bulletData.SetGroundHeight(bulletConfig.bulletAdGroundParameter.groundHeight);
				bulletData.SetGroundHeightDownRange(bulletConfig.bulletAdGroundParameter.groundHeightDownRange);
				bulletData.SetAllowGroundHeightDifference(bulletConfig.bulletAdGroundParameter.allowGroundHeightDifference);
				bulletData.SetAdhereToTheGroundVecSpeed(bulletConfig.bulletAdGroundParameter.adhereToTheGroundVecSpeed);
				bulletData.SetForceAdGroundIgnoreRot(bulletConfig.bulletAdGroundParameter.forceAdGroundIgnoreRot);
			}
			else
			{
				bulletData.SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType.None);
			}
		}
		else
		{
			bulletData.SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType.None);
		}
		bulletData.SetTargetEur(bulletConfig.targetEur);
		bulletData.SetTargetOffset(bulletConfig.targetOffset);
		bulletData.SetShooterOffset(bulletConfig.shooterOffset);
		bulletData.SetBaseShooter(bulletConfig.baseShooter);
		bulletData.SetMaxTransferdistance(bulletConfig.maxTransformDistance);
		bulletData.SetDecoyTargetDistance(bulletConfig.decoyTargetDistance);
		bulletData.SetBulletTransformTargetType(bulletConfig.bulletTransformTargetType);
		bulletData.SetBulletRotateTargetType(bulletConfig.bulletRotateTargetType);
		bulletData.SetForceToDecoyTarget(bulletConfig.forceToDecoyTarget);
		bulletData.SetLogicVisualDivide(bulletConfig.isLogicVisualDivide, bulletConfig.visualLerpTime);
	}

	[BlackList]
	public static EntityHandle GetRemoteBulletEntity(ulong uid)
	{
		if (Singleton<EntityManager>.p_instance.m_remoteBullets.TryGetValue(uid, out var value))
		{
			return value;
		}
		return null;
	}

	[BlackList]
	public static void CreateRemoteBullet(SyncBulletCreate syncBulletCreate)
	{
		if (syncBulletCreate == null || syncBulletCreate.bulletInfoes == null)
		{
			return;
		}
		for (int i = 0; i < syncBulletCreate.bulletInfoes.Count; i++)
		{
			BulletInfo bulletInfo = syncBulletCreate.bulletInfoes.get_Item(i);
			double num = TimeUtility.NowMillisecond - (double)syncBulletCreate.opTime;
			ConfigBulletConfig bulletConfig = SkillConfigManager.GetBulletConfig(bulletInfo.configId);
			if (bulletConfig == null)
			{
				break;
			}
			BulletData bulletData = null;
			if (bulletConfig.bulletType == EBulletType.NormalBullet)
			{
				bulletData = ClassManager.Get<BulletData>();
			}
			else
			{
				bulletData = ClassManager.Get<LinkBulletData>();
			}
			if (num > 0.0)
			{
				bulletData.SetNetTimer((float)(num / 1000.0));
			}
			InitBulletData((int)bulletInfo.configId, bulletData);
			if (bulletInfo.damageEffectId > 0)
			{
				bulletData.SetDamageEffectId(bulletInfo.damageEffectId);
			}
			if (bulletData is LinkBulletData linkBulletData)
			{
				linkBulletData.SetTargetCount((int)bulletInfo.linkTargetCount);
			}
			if (bulletInfo.reboundBulletConfigId > 0)
			{
				ConfigBulletConfig bulletConfig2 = SkillConfigManager.GetBulletConfig((uint)bulletInfo.reboundBulletConfigId);
				if (bulletConfig2 != null && bulletConfig.replaceReboundEffect)
				{
					bulletData.SetEffectMediaPackName(bulletConfig2.effectMediaPackName, bulletConfig2.effectAudioPackName);
					bulletData.SetDeathEffectMediaPackName(bulletConfig2.deathEffectMediaPackName, bulletConfig2.deathEffectAudioPackName);
				}
			}
			bulletData.UUID = bulletInfo.bulletId;
			bulletData.SetPlayerNetworkState(EPlayerNetworkState.RemoteControlled);
			bulletData.SetOwnSkillId((int)bulletInfo.skillId);
			bulletData.SetBornDir(new Vector3((float)bulletInfo.dirX / 100f, (float)bulletInfo.dirY / 100f, (float)bulletInfo.dirZ / 100f));
			bulletData.SetCurDir(bulletData.bornDir.normalized);
			bulletData.SetBornPosition(new Vector3((float)bulletInfo.posX / 100f, (float)bulletInfo.posY / 100f, (float)bulletInfo.posZ / 100f));
			bulletData.SetBornRotation(Quaternion.Euler(bulletInfo.rotation.ToClientPos()));
			Matrix4x4 shootMatrix4x = Matrix4x4.TRS(bulletInfo.shootPos.ToClientPos(), Quaternion.Euler(bulletInfo.shootDir.ToClientPos()), Vector3.one);
			Matrix4x4 shootOwnerMatrix4x = Matrix4x4.TRS(bulletInfo.ownerPos.ToClientPos(), Quaternion.Euler(bulletInfo.ownerDir.ToClientPos()), Vector3.one);
			bulletData.SetShootMatrix4x4(shootMatrix4x);
			bulletData.SetShootOwnerMatrix4x4(shootOwnerMatrix4x);
			bulletData.SetSkillTargetPosition(bulletInfo.skillTargetPos.ToClientPos());
			bulletData.SetSkillTargetRotation(Quaternion.Euler(bulletInfo.skillTargetDir.ToClientPos()));
			AliveHandler handler = ClassManager.Get<AliveHandler>();
			PreloadBulletComponent preloadBulletComponent = ClassManager.Get<PreloadBulletComponent>();
			bulletData.SetPlayerNetworkState(EPlayerNetworkState.RemoteControlled);
			EntityHandle aliveEntityByUUIDFast = GetAliveEntityByUUIDFast(bulletInfo.targetId);
			if (aliveEntityByUUIDFast != null)
			{
				bulletData.SetLockTarget(aliveEntityByUUIDFast);
			}
			EntityHandle aliveEntityByUUIDFast2 = GetAliveEntityByUUIDFast(syncBulletCreate.unitId);
			if (aliveEntityByUUIDFast2 != null)
			{
				bulletData.SetOwner(aliveEntityByUUIDFast2);
			}
			EntityHandle aliveEntityByUUIDFast3 = GetAliveEntityByUUIDFast(bulletInfo.creatorId);
			if (aliveEntityByUUIDFast3 != null)
			{
				bulletData.SetShotOwner(aliveEntityByUUIDFast3, null);
			}
			Singleton<EntityManager>.p_instance.CreatePreloadMonitor(bulletData.entityId);
			preloadBulletComponent.PreLoad(bulletData.entityId, bulletConfig, () =>
			{
				Singleton<EntityManager>.p_instance.RemovePreloadMonitor(bulletData.entityId);
				UniTask.Void(async () =>
				{
					if (preloadBulletComponent.cancelPreload)
					{
						preloadBulletComponent.DelayFree();
					}
					else
					{
						EntityHandle entityHandle = ((bulletData.bulletConfig.bulletType != EBulletType.NormalBullet) ? (await CreateEntity<LinkBulletEntity>(bulletData, handler)) : (await CreateEntity<BulletEntity>(bulletData, handler)));
						Singleton<EntityManager>.p_instance.CreateEntityMonitor(bulletData.entityId);
						Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
						Singleton<EntityManager>.p_instance.m_remoteBullets.TryAdd(bulletInfo.bulletId, entityHandle);
						ClassManager.Free(preloadBulletComponent);
					}
				});
			});
		}
	}

	[BlackList]
	public static GameObject GetBulletParent()
	{
		if (s_bullet_root == null)
		{
			s_bullet_root = new GameObject("[World-BulletNode]").transform;
		}
		int count = Singleton<EntityManager>.p_instance.m_bulletParents.Count;
		GameObject gameObject = null;
		gameObject = ((count <= 0) ? new GameObject() : Singleton<EntityManager>.p_instance.m_bulletParents.Dequeue());
		gameObject.transform.SetParent(s_bullet_root);
		return gameObject;
	}

	[BlackList]
	public static void FreeBulletParent(GameObject gameObject)
	{
		if (s_bullet_parent_root == null)
		{
			s_bullet_parent_root = new GameObject("[World-BulletParentPool]").transform;
		}
		gameObject.transform.SetParent(s_bullet_parent_root);
		Singleton<EntityManager>.p_instance.m_bulletParents.Enqueue(gameObject);
	}

	public static void ClearBullets(ulong ownerId)
	{
		List<ulong> list = UnityEngine.Rendering.ListPool<ulong>.Get();
		list.Clear();
		foreach (ulong key in Singleton<EntityManager>.p_instance.m_EntityUUIDDic.Keys)
		{
			EntityHandle aliveEntityByUUID = GetAliveEntityByUUID(key);
			if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
			{
				continue;
			}
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			if (entity.data.entityType == EEntityType.Bullet)
			{
				EntityHandle owner = entity.data.owner;
				if (owner != null && owner.IsValid() && owner.GetData<AliveData>().UUID == ownerId)
				{
					list.Add(key);
				}
			}
		}
		foreach (ulong item in list)
		{
			EntityHandle aliveEntityByUUID2 = GetAliveEntityByUUID(item);
			if (aliveEntityByUUID2 != null && aliveEntityByUUID2.IsValid())
			{
				RemoveEntityWithEntityId(aliveEntityByUUID2.GetEntity<AliveEntity>().data.entityId);
			}
		}
		list.Clear();
		UnityEngine.Rendering.ListPool<ulong>.Release(list);
	}

	private static void ClearBullet()
	{
		while (Singleton<EntityManager>.p_instance.m_bulletParents.count > 0)
		{
			ExternalManager.Destroy(Singleton<EntityManager>.p_instance.m_bulletParents.Dequeue());
		}
	}

	[BlackList]
	public static List<EntityHandle> GetALLBullets()
	{
		s_CachedBullets.Clear();
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is BulletEntity bulletEntity && bulletEntity.IsValid())
			{
				s_CachedBullets.Add(allEntity);
			}
		}
		return s_CachedBullets;
	}

	[BlackList]
	public static void GetAllBullets(EntityHandle owner, List<EntityHandle> list)
	{
		if (owner == null || list == null)
		{
			return;
		}
		list.Clear();
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is BulletEntity bulletEntity && bulletEntity.IsValid() && bulletEntity.data.owner.entity == owner.entity)
			{
				list.Add(allEntity);
			}
		}
	}

	[BlackList]
	public static void RemoveAllBullets()
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is BulletEntity bulletEntity && bulletEntity.IsValid())
			{
				RemoveEntityWithEntityId(bulletEntity.data.entityId);
			}
		}
	}

	[BlackList]
	public static void HideAllBulletsEffect(bool isHide, EEffectHiddenType hideType)
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is BulletEntity bulletEntity && bulletEntity.IsValid())
			{
				EffectChangeActiveArgs effectChangeActiveArgs = ClassManager.Get<EffectChangeActiveArgs>().Init(isHide, hideType);
				bulletEntity.Transmit(ETransmitType.EffectChangeActive, effectChangeActiveArgs);
				effectChangeActiveArgs.Free();
			}
		}
	}

	[BlackList]
	public static void HideAllBulletsEffect(EntityHandle owner, bool isHide, EEffectHiddenType hideType)
	{
		GetAllBullets(owner, s_CachedBullets);
		foreach (EntityHandle s_CachedBullet in s_CachedBullets)
		{
			if (s_CachedBullet != null && s_CachedBullet.IsValid())
			{
				EffectChangeActiveArgs effectChangeActiveArgs = ClassManager.Get<EffectChangeActiveArgs>().Init(isHide, hideType);
				s_CachedBullet.entity.Transmit(ETransmitType.EffectChangeActive, effectChangeActiveArgs);
				effectChangeActiveArgs.Free();
			}
		}
		s_CachedBullets.Clear();
	}

	[BlackList]
	public static void CreateCatchBullet(int catchItemId, EntityHandle owner, Quaternion rotation, Vector3 position, Vector3 dir, Vector3 visualPos, EntityHandle target = null)
	{
		if (!Macro.IsBattleSimulator)
		{
			uint itemIdByBallType = AzurWorld.PetCatchManagerMgr.GetItemIdByBallType(catchItemId);
			if (itemIdByBallType == 0 || AzurWorld.BagMgr?.getItemNumByItemId((int)itemIdByBallType) <= 0)
			{
				return;
			}
		}
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(catchItemId);
		int catchBulletId = BattleConfigManager.Data.catchBulletId;
		BulletBornInfo bulletBornInfo = new BulletBornInfo
		{
			bulletId = catchBulletId,
			bornPosition = position,
			bornRotation = rotation,
			bornDir = dir,
			linkGroupId = 0,
			bornShootMatrix = Matrix4x4.identity,
			bornShootOwnerMatrix = Matrix4x4.identity
		};
		if (bulletBornInfo.bulletId <= 0)
		{
			return;
		}
		ConfigBulletConfig bulletConfig = SkillConfigManager.GetBulletConfig((uint)bulletBornInfo.bulletId);
		if (bulletConfig == null)
		{
			return;
		}
		BulletData bulletData = null;
		if (bulletConfig.bulletType == EBulletType.NormalBullet)
		{
			bulletData = ClassManager.Get<BulletData>();
		}
		else
		{
			bulletData = ClassManager.Get<LinkBulletData>();
		}
		InitBulletData(bulletBornInfo.bulletId, bulletData);
		bulletData.SetBornDir(bulletBornInfo.bornDir);
		bulletData.SetCurDir(bulletBornInfo.bornDir.normalized);
		bulletData.SetBornPosition(bulletBornInfo.bornPosition);
		bulletData.SetBornRotation(bulletBornInfo.bornRotation);
		bulletData.SetVisualPosition(visualPos);
		bulletData.SetShootMatrix4x4(bulletBornInfo.bornShootMatrix);
		bulletData.SetShootOwnerMatrix4x4(bulletBornInfo.bornShootOwnerMatrix);
		bulletData.SetPlayerNetworkState(EPlayerNetworkState.LocalControlled);
		bulletData.SetLinkGroupId(bulletBornInfo.linkGroupId);
		bulletData.SetCatchItemId(catchItemId);
		bulletData.SetEffectMediaPackName(petCatchitem.catchBulletEffectMediaPackName, petCatchitem.catchBulletEffectAudioPackName);
		bulletData.SetDeathEffectMediaPackName(petCatchitem.catchBulletHitEffectMediaPackName, petCatchitem.catchBulletHitEffectAudioPackName);
		bulletData.SetCampType(ECampType.Player);
		bulletData.SetVerifyInfo(new CustomBattleVerifyInfo
		{
			battleIndex = BattleVerifyService.GetBattleIndex(),
			relatedIndex = bulletBornInfo.sourceInfo.relatedIndex,
			skillVerifyType = bulletBornInfo.sourceInfo.skillVerifyType,
			source_id = (uint)bulletBornInfo.sourceInfo.sourceId,
			opTime = (ulong)TimeUtility.NowMillisecond
		});
		ServiceProxy.Instance.Get<BattleVerifyService>().LogBulletInfo(bulletBornInfo.bulletId, bulletData.verifyInfo);
		ulong uUID = GetUUID(bulletData.entityId, (int)AzurWorld.playerMgr.myPlayerId, 0, FightObjType.FOBullet);
		bulletData.UUID = uUID;
		if (owner != null)
		{
			bulletData.SetOwner(owner);
		}
		if (target != null)
		{
			bulletData.SetLockTarget(target);
		}
		Singleton<EntityManager>.p_instance.m_catchBullets.Add(bulletData);
		if (Macro.IsBattleSimulator)
		{
			Singleton<EntityManager>.p_instance.CreatePreloadMonitor(bulletData.entityId);
			PreloadBulletComponent preloadBulletComponent = ClassManager.Get<PreloadBulletComponent>();
			preloadBulletComponent.PreLoad(bulletData.entityId, bulletData.bulletConfig, () =>
			{
				Singleton<EntityManager>.p_instance.RemovePreloadMonitor(bulletData.entityId);
				UniTask.Void(async () =>
				{
					if (preloadBulletComponent.cancelPreload)
					{
						preloadBulletComponent.DelayFree();
					}
					else
					{
						AliveHandler handler = ClassManager.Get<AliveHandler>();
						EntityHandle handle = await CreateEntity<BulletEntity>(bulletData, handler);
						Singleton<EntityManager>.p_instance.CreateEntityMonitor(bulletData.entityId);
						Singleton<EntityManager>.p_instance.GenerateEntityGameObject(handle);
						ClassManager.Free(preloadBulletComponent);
					}
				});
			});
		}
		else
		{
			AzurWorld.PetCatchManagerMgr.SendCreateCatchBullet(catchItemId, bulletData.UUID);
		}
	}

	[BlackList]
	public static void OnServerCatchCreate(ulong bulletUid, uint catchKey, bool isSurcess)
	{
		for (int i = 0; i < Singleton<EntityManager>.p_instance.m_catchBullets.Count; i++)
		{
			BulletData bulletData = Singleton<EntityManager>.p_instance.m_catchBullets.get_Item(i);
			if (bulletData.UUID == bulletUid)
			{
				Singleton<EntityManager>.p_instance.m_catchBullets.RemoveAt(i);
				if (isSurcess)
				{
					bulletData.SetCatchKey(catchKey);
					Singleton<EntityManager>.p_instance.m_batchCreateBulletInfos.Add(bulletData);
					ServiceProxy.Instance.Get<BulletService>().AddCreateBullet(bulletData.ownerUid, 0uL, bulletData.UUID, 0uL, bulletData.ownSkillId, (int)bulletData.bulletConfig.bulletId, bulletData.bornPosition, bulletData.bornDir, bulletData.bornRotation.eulerAngles, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, bulletData.verifyInfo, 0, 0, 0);
					ServiceProxy.Instance.Get<BulletService>().TriggerSendCreate();
					Singleton<EntityManager>.p_instance.CreatePreloadMonitor(bulletData.entityId);
					BatchCreateBullet();
				}
				else
				{
					ClassManager.Free(bulletData);
				}
				break;
			}
		}
	}

	public static void OnServerDeleteCatchBullet(uint catchKey)
	{
		List<EntityHandle> aLLBullets = GetALLBullets();
		for (int i = 0; i < aLLBullets.Count; i++)
		{
			EntityHandle entityHandle = aLLBullets.get_Item(i);
			if (entityHandle.IsValid())
			{
				BulletData data = entityHandle.GetData<BulletData>();
				if (data.catchKey == catchKey && data.IsRunning())
				{
					data.StopRunning();
					uint itemIdByBallType = AzurWorld.PetCatchManagerMgr.GetItemIdByBallType(data.catchItemType);
					AzurWorld.BagMgr?.getItemNumByItemId((int)itemIdByBallType);
				}
			}
		}
		aLLBullets.Clear();
	}

	[BlackList]
	public static void CreateCatchBackBullet(int catchItemId, uint catchKey, Quaternion rotation, Vector3 position, Vector3 dir, EntityHandle target, bool hasSendCatch = false)
	{
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(catchItemId);
		int catchBackBulletId = BattleConfigManager.Data.catchBackBulletId;
		BulletBornInfo bulletBornInfo = new BulletBornInfo
		{
			bulletId = catchBackBulletId,
			bornPosition = position,
			bornRotation = rotation,
			bornDir = dir,
			linkGroupId = 0,
			bornShootMatrix = Matrix4x4.identity,
			bornShootOwnerMatrix = Matrix4x4.identity
		};
		if (bulletBornInfo.bulletId <= 0)
		{
			return;
		}
		ConfigBulletConfig bulletConfig = SkillConfigManager.GetBulletConfig((uint)bulletBornInfo.bulletId);
		if (bulletConfig == null)
		{
			return;
		}
		BulletData bulletData = null;
		if (bulletConfig.bulletType == EBulletType.NormalBullet)
		{
			bulletData = ClassManager.Get<BulletData>();
		}
		else
		{
			bulletData = ClassManager.Get<LinkBulletData>();
		}
		bulletData.SetCatchKey(catchKey);
		if (hasSendCatch)
		{
			bulletData.SetIsCatch(value: true);
		}
		InitBulletData(bulletBornInfo.bulletId, bulletData);
		bulletData.SetBornDir(bulletBornInfo.bornDir);
		bulletData.SetCurDir(bulletBornInfo.bornDir.normalized);
		bulletData.SetBornPosition(bulletBornInfo.bornPosition);
		bulletData.SetBornRotation(bulletBornInfo.bornRotation);
		bulletData.SetShootMatrix4x4(bulletBornInfo.bornShootMatrix);
		bulletData.SetShootOwnerMatrix4x4(bulletBornInfo.bornShootOwnerMatrix);
		bulletData.SetPlayerNetworkState(EPlayerNetworkState.LocalControlled);
		bulletData.SetLinkGroupId(bulletBornInfo.linkGroupId);
		bulletData.SetCatchItemId(catchItemId);
		bulletData.SetEffectMediaPackName(petCatchitem.catchBulletEffectMediaPackName, petCatchitem.catchBulletEffectMediaPackName);
		bulletData.SetCampType(ECampType.Player);
		bulletData.SetVerifyInfo(new CustomBattleVerifyInfo
		{
			battleIndex = BattleVerifyService.GetBattleIndex(),
			relatedIndex = bulletBornInfo.sourceInfo.relatedIndex,
			skillVerifyType = bulletBornInfo.sourceInfo.skillVerifyType,
			source_id = (uint)bulletBornInfo.sourceInfo.sourceId,
			opTime = (ulong)TimeUtility.NowMillisecond
		});
		ServiceProxy.Instance.Get<BattleVerifyService>().LogBulletInfo(bulletBornInfo.bulletId, bulletData.verifyInfo);
		int reboundBulletConfigId = 0;
		ulong uUID = GetUUID(bulletData.entityId, (int)AzurWorld.playerMgr.myPlayerId, 0, FightObjType.FOBullet);
		bulletData.UUID = uUID;
		if (target != null)
		{
			bulletData.SetOwner(target);
		}
		if (target != null)
		{
			bulletData.SetLockTarget(target);
		}
		ulong creator = 0uL;
		ulong targetUid = 0uL;
		ulong ownerUid = 0uL;
		if (target != null)
		{
			ownerUid = target.GetData<AliveData>().UUID;
		}
		if (target != null)
		{
			targetUid = target.GetData<AliveData>().UUID;
		}
		ServiceProxy.Instance.Get<BulletService>().AddCreateBullet(ownerUid, creator, uUID, targetUid, bulletData.ownSkillId, bulletBornInfo.bulletId, bulletBornInfo.bornPosition, bulletBornInfo.bornDir, bulletBornInfo.bornRotation.eulerAngles, bulletBornInfo.bornShootMatrix.GetPosition(), bulletBornInfo.bornShootMatrix.rotation.eulerAngles, bulletBornInfo.bornShootOwnerMatrix.GetPosition(), bulletBornInfo.bornShootOwnerMatrix.rotation.eulerAngles, Vector3.zero, Vector3.zero, bulletData.verifyInfo, reboundBulletConfigId, 0, 0);
		ServiceProxy.Instance.Get<BulletService>().TriggerSendCreate();
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(bulletData.entityId);
		PreloadBulletComponent preloadBulletComponent = ClassManager.Get<PreloadBulletComponent>();
		preloadBulletComponent.PreLoad(bulletData.entityId, bulletData.bulletConfig, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(bulletData.entityId);
			UniTask.Void(async () =>
			{
				if (preloadBulletComponent.cancelPreload)
				{
					preloadBulletComponent.DelayFree();
				}
				else
				{
					AliveHandler handler = ClassManager.Get<AliveHandler>();
					EntityHandle handle = await CreateEntity<BulletEntity>(bulletData, handler);
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(bulletData.entityId);
					Singleton<EntityManager>.p_instance.GenerateEntityGameObject(handle);
					ClassManager.Free(preloadBulletComponent);
				}
			});
		});
	}

	public void ResetControllables()
	{
		m_controllableList.Clear();
		m_controllableIdDic.Clear();
		m_controllableUUIDDic.Clear();
	}

	public static int CreateControllableEntity(CreateControllableData data, Action<EntityHandle> callBack)
	{
		PreloadMonsterComponent preloadMonsterComponent = ClassManager.Get<PreloadMonsterComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadMonsterComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateControllableEntityTask(preloadMonsterComponent, num, data, callBack).Forget();
		return num;
	}

	private static async UniTask CreateControllableEntityTask(PreloadMonsterComponent preloadCom, int entityID, CreateControllableData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, data, data.belongUnit, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		ControllableData enemyData = ClassManager.Get<ControllableData>();
		enemyData.Init(entityID);
		enemyData.SetIsLocalLogic(!data.useServerHpLogic);
		enemyData.SetEntityType(EEntityType.ControllableEntity);
		enemyData.SetControllerHash(preloadCom.GetAnimatorHash());
		enemyData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		enemyData.UUID = data.guid;
		enemyData.SetConfigId(data.configID);
		enemyData.SetBornPos(data.position);
		enemyData.SetSpecialParam(data.specialParam);
		enemyData.SetEnemyPackId(data.enemyPackId);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		enemyData.SetTransform(transform);
		Singleton<EntityManager>.p_instance.m_tempAttrDic.Clear();
		if (data.injectAttrs != null)
		{
			for (int i = 0; i < data.injectAttrs.Count; i++)
			{
				if (!Singleton<EntityManager>.p_instance.m_tempAttrDic.ContainsKey(data.injectAttrs.get_Item(i).id))
				{
					Singleton<EntityManager>.p_instance.m_tempAttrDic.Add(data.injectAttrs.get_Item(i).id, data.injectAttrs.get_Item(i));
				}
			}
		}
		DataPropertyUtility.InitControllableData(enemyData, new ControllablePropertyInitInfo
		{
			configID = data.configID,
			level = data.lv,
			injectAttrs = Singleton<EntityManager>.p_instance.m_tempAttrDic,
			difficulty = 0,
			campType = data.campType
		});
		bool preloadSkillCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(enemyData, () =>
		{
			preloadSkillCreated = true;
		});
		if (!preloadSkillCreated)
		{
			await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
		}
		ControllableHandler handler = ClassManager.Get<ControllableHandler>();
		EntityHandle entityHandle = await CreateEntity<ControllableEntity>(enemyData, handler, token);
		ControllableEntity entity = entityHandle.GetEntity<ControllableEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.m_controllableUUIDDic.set_Item(enemyData.UUID, entityHandle);
		enemyData.SetPosition(data.position);
		enemyData.SetRotation(data.rotation);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		Singleton<EntityManager>.p_instance.m_controllableList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_controllableIdDic.Add(entity.data.entityId, entityHandle);
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(entity.data.UUID, out var syncBlock))
		{
			entity.data.SyncServerBaseData(syncBlock);
		}
		Singleton<EntityManager>.p_instance.m_controllableUUIDDic.set_Item(enemyData.UUID, entityHandle);
		if (data.createWithEffect)
		{
			MediaPackUtility.MediaPackPlay("pre_common_monster_birth", entityHandle, 1f, EEffectBindType.Local);
			AudioManager.Play("Play_SFX_CREAT_Common_FX_ShowUp", entity.transform.gameObject);
		}
		else
		{
			entity.GraduallyFade(visible: true, 1f);
		}
		entity.SafeSetPosition(data.position);
		callBack?.Invoke(entityHandle);
	}

	public static ulong GetControllableUUID(int containerObjID, int index, FightObjType fightType = FightObjType.FOMonster)
	{
		return GetUUID(index, containerObjID, 0, fightType);
	}

	public static EntityHandle GetControllableEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance.m_controllableIdDic.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetControllableByUUID(ulong _UUId)
	{
		if (Singleton<EntityManager>.p_instance.m_controllableUUIDDic.TryGetValue(_UUId, out var value))
		{
			return value;
		}
		return null;
	}

	public static int CreateDefaultAvatarEntity(CreateDefaultAvatarData data, Action<EntityHandle> callBack)
	{
		PreloadDefaultAvatarComponent preloadDefaultAvatarComponent = ClassManager.Get<PreloadDefaultAvatarComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadDefaultAvatarComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateDefaultAvatarEntity(preloadDefaultAvatarComponent, num, data, callBack).Forget();
		return num;
	}

	private static async UniTask CreateDefaultAvatarEntity(PreloadDefaultAvatarComponent preloadCom, int entityId, CreateDefaultAvatarData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.PreLoad(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.heroConfigId);
		TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.heroConfigId);
		TDUnit data4 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		DefaultAvatarData heroData = ClassManager.Get<DefaultAvatarData>();
		heroData.Init(entityId);
		heroData.SetAvatarData(data.avatarData);
		heroData.SetHeroConfig(data3);
		heroData.SetUnitConfig(data4);
		heroData.SetConfigId(data2.unitId);
		heroData.SetConfigName(data3.name.value);
		heroData.SetEntityType(EEntityType.DefaultAvatarHero);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		heroData.SetTransform(transform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<DefaultAvatarEntity>(heroData, handler, token);
		DefaultAvatarEntity entity = entityHandle.GetEntity<DefaultAvatarEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		heroData.SetPosition(data.position);
		heroData.SetRotation(data.rotation);
		Singleton<EntityManager>.p_instance.m_avatarHeroList.Add(entityHandle);
		entity.SafeSetPosition(data.position);
		callBack?.Invoke(entityHandle);
	}

	private int FindModEntityIndex(EntityHandle target)
	{
		if (!Macro.USE_MOD_ENTITY_NO_CLOSURE)
		{
			return FindModEntityIndexWithClosure(target);
		}
		int result = -1;
		for (int i = 0; i < m_modEntityList.Count; i++)
		{
			if (m_modEntityList.get_Item(i).entityHandle == target)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private int FindModEntityIndexWithClosure(EntityHandle target)
	{
		return m_modEntityList.FindIndex((ModEntityWrapper _mod) => _mod.entityHandle == target);
	}

	private bool ContainsModEntityHandle(EntityHandle target)
	{
		if (!Macro.USE_MOD_ENTITY_NO_CLOSURE)
		{
			return ContainsModEntityHandleWithClosure(target);
		}
		for (int i = 0; i < m_modEntityList.Count; i++)
		{
			if (m_modEntityList.get_Item(i).entityHandle == target)
			{
				return true;
			}
		}
		return false;
	}

	private bool ContainsModEntityHandleWithClosure(EntityHandle target)
	{
		return m_modEntityList.Exists((ModEntityWrapper _mod) => _mod.entityHandle == target);
	}

	public override void Initialize(Options options = null)
	{
		_references = new Dictionary<int, WeakReference>();
		m_entityRoot = new GameObject("[EntitiesRoot]");
		m_entityRoot.transform.localPosition = Vector3.zero;
		m_entityRoot.transform.localRotation = Quaternion.identity;
		m_entityRoot.transform.localScale = Vector3.one;
		InitComponents();
		InitPetDecryptRelated();
		base.Initialize(options);
	}

	public override void Start()
	{
		base.Start();
	}

	public override void EnterGame()
	{
		base.EnterGame();
		RegisterEntityTypeDegradeItems();
		RegisterEntitySystemTypeDegradeItems();
		_updateTimer.OnReset();
	}

	private void RemoveDelayFrameUpdateChanges(int entityID)
	{
		if (!Macro.USE_MOD_ENTITY_NO_CLOSURE)
		{
			RemoveDelayFrameUpdateChangesWithClosure(entityID);
			return;
		}
		int count = m_delayFrameUpdateChangeList.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			DelayFrameUpdateChangeList delayFrameUpdateChangeList = m_delayFrameUpdateChangeList.get_Item(i);
			if (delayFrameUpdateChangeList.entity.entity.data.entityId != entityID)
			{
				m_delayFrameUpdateChangeList.set_Item(num, delayFrameUpdateChangeList);
				num++;
			}
		}
		if (num < count)
		{
			m_delayFrameUpdateChangeList.RemoveRange(num, count - num);
		}
	}

	private void RemoveDelayFrameUpdateChangesWithClosure(int entityID)
	{
		m_delayFrameUpdateChangeList.RemoveAll((DelayFrameUpdateChangeList _data) => _data.entity.entity.data.entityId == entityID);
	}

	public FrameUpdateData GetOrCreateFrameUpdateData(EFrameUpdatePriority priority)
	{
		if (priority < EFrameUpdatePriority.High || priority >= EFrameUpdatePriority.MAX)
		{
			UnityEngine.Debug.LogError($"GetOrCreateFrameUpdateData invalid priority:{priority}");
			return null;
		}
		FrameUpdateData frameUpdateData = null;
		frameUpdateData = m_frameUpdateData[(int)priority];
		if (frameUpdateData == null)
		{
			m_frameUpdateData[(int)priority] = new FrameUpdateData();
			frameUpdateData = m_frameUpdateData[(int)priority];
			frameUpdateData.priority = priority;
			switch (priority)
			{
			case EFrameUpdatePriority.High:
				frameUpdateData.m_baseBatchSize = 999;
				frameUpdateData.m_frameInterval = 1;
				break;
			case EFrameUpdatePriority.Low:
				if (Macro.OPEN_WORLDITEMSILENCE)
				{
					frameUpdateData.m_baseBatchSize = (Application.isMobilePlatform ? 4 : 8);
					frameUpdateData.m_frameInterval = 1;
				}
				else
				{
					frameUpdateData.m_baseBatchSize = (Application.isMobilePlatform ? 20 : 50);
					frameUpdateData.m_frameInterval = 1;
				}
				break;
			case EFrameUpdatePriority.None:
				frameUpdateData.m_baseBatchSize = 0;
				break;
			}
		}
		return frameUpdateData;
	}

	private void StartFrameUpdate()
	{
		for (int i = 0; i < 3; i++)
		{
			StartFrameUpdateOne((EFrameUpdatePriority)i);
		}
	}

	private void StopFrameUpdate()
	{
		for (int i = 0; i < 3; i++)
		{
			StopFrameUpdateOne((EFrameUpdatePriority)i);
		}
	}

	private void StartFrameUpdateOne(EFrameUpdatePriority priority, bool force = false)
	{
		FrameUpdateData orCreateFrameUpdateData = GetOrCreateFrameUpdateData(priority);
		if (orCreateFrameUpdateData == null || orCreateFrameUpdateData.m_baseBatchSize <= 0)
		{
			return;
		}
		if (!force && orCreateFrameUpdateData.cts_StartFrameUpdate != null)
		{
			if (!Macro.OPEN_LogicUpdateBreakByEntity || orCreateFrameUpdateData.frameCount == 0 || orCreateFrameUpdateData.frameCount >= Time.frameCount - 1)
			{
				return;
			}
			MJLog.LogError("FrameUpdateTask:{0} Exception exit! NOW restart FrameUpdateTask!", priority);
		}
		orCreateFrameUpdateData.cts_StartFrameUpdate?.Cancel();
		orCreateFrameUpdateData.cts_StartFrameUpdate?.Dispose();
		orCreateFrameUpdateData.cts_StartFrameUpdate = new CancellationTokenSource();
		FrameUpdateTask(orCreateFrameUpdateData, orCreateFrameUpdateData.cts_StartFrameUpdate.Token).Forget();
	}

	private async UniTaskVoid FrameUpdateTask(FrameUpdateData frameUpdateData, CancellationToken token)
	{
		int currentIndex = 0;
		float batchSize = 0f;
		PlayerLoopTiming loopTiming = PlayerLoopTiming.LastUpdate;
		while (!token.IsCancellationRequested)
		{
			frameUpdateData.StartFrame();
			if (frameUpdateData.m_frameUpdateList.Count == 0)
			{
				await UniTask.DelayFrame(1, loopTiming, frameUpdateData.cts_StartFrameUpdate.Token);
				frameUpdateData.StartFrame();
				batchSize = 0f;
				continue;
			}
			currentIndex %= frameUpdateData.m_frameUpdateList.Count;
			float num = Mathf.Min((float)frameUpdateData.m_frameUpdateList.Count / (float)frameUpdateData.m_frameInterval, frameUpdateData.m_baseBatchSize);
			if (Macro.OPEN_DYNAMICFRAMESUPDATEBATCH)
			{
				num = Mathf.Min((float)frameUpdateData.m_frameUpdateList.Count / (float)frameUpdateData.m_frameInterval, (float)frameUpdateData.m_baseBatchSize * Mathf.Clamp(EntityPreloadManager._GetTargetFrameCost() / Time.deltaTime, 0.5f, 1f));
			}
			batchSize += num;
			int num2 = currentIndex + (int)batchSize;
			int num3 = currentIndex;
			while (num3 < num2)
			{
				if (token.IsCancellationRequested)
				{
					return;
				}
				if (frameUpdateData.m_frameUpdateList.Count == 0)
				{
					break;
				}
				int index = num3 % frameUpdateData.m_frameUpdateList.Count;
				EntityHandle entityHandle = frameUpdateData.m_frameUpdateList.get_Item(index);
				if (entityHandle == null || !entityHandle.IsValid())
				{
					frameUpdateData.m_frameUpdateList.RemoveAt(index);
					continue;
				}
				Entity entity = entityHandle.entity;
				if (entity != null)
				{
					if (!s_GoActiveEnableUpdate || entity.transform.gameObject.activeInHierarchy)
					{
						try
						{
							if (entity.CheckFrameUpdateGate())
							{
								entity.OnUpdateFrame(frameUpdateData);
							}
						}
						catch (Exception ex)
						{
							MJLog.LogError(ex.ToString());
						}
						try
						{
							float num4;
							if (entityHandle != null && entityHandle.IsValid() && (!Macro.OPEN_WORLDITEMSILENCE || entity.frameUpdatePriorityModifyMode != EFrameUpdatePriorityModifyMode.Manual))
							{
								num4 = entity.AOIDist3D;
								if (!(num4 < 0f))
								{
									goto IL_0331;
								}
								if (MainPlayer != null)
								{
									PlayerEntity entity2 = MainPlayer.GetEntity<PlayerEntity>();
									if (entity2 != null && entity2.data != null && entity2.data.controllingEntity != null)
									{
										EntityHandle controllingEntity = entity2.data.controllingEntity;
										if (controllingEntity.entity.transform != null && entity.transform != null)
										{
											num4 = Vector3.Distance(controllingEntity.entity.transform.position, entity.transform.position);
											goto IL_0331;
										}
									}
								}
							}
							goto end_IL_0275;
							IL_0331:
							if (num4 < entity.frameUpdatePriorityDistance)
							{
								entity.FrameUpdatePriority = EFrameUpdatePriority.High;
							}
							if (num4 > entity.frameUpdatePriorityDistance + 2f)
							{
								entity.FrameUpdatePriority = EFrameUpdatePriority.Low;
							}
							end_IL_0275:;
						}
						catch (Exception ex2)
						{
							MJLog.LogError(ex2.ToString());
						}
					}
					else
					{
						entity.isEnableUpdateFrame = false;
					}
				}
				batchSize--;
				num3++;
			}
			currentIndex = num2;
			await UniTask.DelayFrame(1, loopTiming, frameUpdateData.cts_StartFrameUpdate.Token);
		}
	}

	public void StopFrameUpdateOne(EFrameUpdatePriority priority)
	{
		FrameUpdateData orCreateFrameUpdateData = GetOrCreateFrameUpdateData(priority);
		if (orCreateFrameUpdateData != null)
		{
			orCreateFrameUpdateData.cts_StartFrameUpdate?.Cancel();
			orCreateFrameUpdateData.cts_StartFrameUpdate?.Dispose();
			orCreateFrameUpdateData.cts_StartFrameUpdate = null;
		}
	}

	private void RemoveFromUpdateList(EntityHandle entity, EFrameUpdatePriority priority)
	{
		if (priority >= EFrameUpdatePriority.High && priority < EFrameUpdatePriority.MAX)
		{
			GetOrCreateFrameUpdateData(priority)?.m_frameUpdateList.Remove(entity);
		}
	}

	private void RemoveFromUpdateListAll(EntityHandle handle)
	{
		for (int i = 0; i < 3; i++)
		{
			EFrameUpdatePriority priority = (EFrameUpdatePriority)i;
			GetOrCreateFrameUpdateData(priority)?.m_frameUpdateList.Remove(handle);
		}
	}

	private void AddToUpdateList(EntityHandle entity, EFrameUpdatePriority priority)
	{
		if (priority < EFrameUpdatePriority.High || priority >= EFrameUpdatePriority.MAX)
		{
			UnityEngine.Debug.LogError($"AddToUpdateList invalid priority {priority}");
		}
		else
		{
			GetOrCreateFrameUpdateData(priority)?.m_frameUpdateList.Add(entity);
		}
	}

	private static void OnEntityFrameUpdatePriorityChange(EntityHandle handle, EFrameUpdatePriority oldPriority)
	{
		DelayFrameUpdateChangeList delayFrameUpdateChangeList = ClassManager.Get<DelayFrameUpdateChangeList>();
		delayFrameUpdateChangeList.entity = handle;
		delayFrameUpdateChangeList.oldPriority = oldPriority;
		delayFrameUpdateChangeList.newPriority = handle.entity.FrameUpdatePriority;
		Singleton<EntityManager>.p_instance.m_delayFrameUpdateChangeList.Add(delayFrameUpdateChangeList);
	}

	private void DoEntityFrameUpdatePriorityChange(EntityHandle entity, EFrameUpdatePriority oldPriority, EFrameUpdatePriority newPriority)
	{
		if (oldPriority != EFrameUpdatePriority.MAX)
		{
			Singleton<EntityManager>.p_instance.RemoveFromUpdateList(entity, oldPriority);
		}
		if (newPriority != EFrameUpdatePriority.MAX)
		{
			Singleton<EntityManager>.p_instance.AddToUpdateList(entity, newPriority);
		}
	}

	private static void OnEntityModUpdatePriorityChange(EntityHandle handle, EModUpdatePriority oldPriority)
	{
		RefreshModEntityState(handle, oldPriority);
	}

	private void RefreshEntityCameraFrustumLod(EntityHandle entityHandle, Camera _mainCamera)
	{
		if (entityHandle != null && entityHandle.IsValid() && !(_mainCamera == null))
		{
			bool flag = entityHandle.entity.data.controlMode == BaseData.ControlMode.NormalControl && !BattleManager.IsInBattle(entityHandle) && (entityHandle.entity is WorldItemEntity || entityHandle.entity is NpcEntity || entityHandle.entity is MonsterEntity);
			if (flag && entityHandle.entity is WorldItemEntity worldItemEntity && !worldItemEntity.data.EnableModLod)
			{
				flag = false;
			}
			if (flag && _mainCamera != null)
			{
				entityHandle.entity.UpdateCameraFrustum(_mainCamera);
			}
			else
			{
				entityHandle.entity.modUpdatePriority = EModUpdatePriority.High;
			}
		}
	}

	public override void Update()
	{
		if (entityLog)
		{
			foreach (KeyValuePair<int, EntityHandle> item in m_entityIdDic)
			{
				if (item.Value == null)
				{
					MJLog.LogError("有实体被卸载了,还存在在entityManager里 id = {0}", item.Key);
				}
			}
		}
		_updateTimer.Update(TimeManager.globalTimeAsDouble);
		float deltaTime = _updateTimer.deltaTime;
		using (new ProfilerScopeName("m_entityBeforeUpdateList.BeforeUpdate"))
		{
			int num = 0;
			while (num < m_entityBeforeUpdateList.Count)
			{
				Entity entity = m_entityBeforeUpdateList.get_Item(num).entity;
				if (entity == null || !entity.IsValid())
				{
					m_entityBeforeUpdateList.RemoveAt(num);
					continue;
				}
				if ((!Macro.OPEN_WORLDITEMSILENCE || entity.FrameUpdatePriority != EFrameUpdatePriority.None) && (!s_GoActiveEnableUpdate || entity.transform.gameObject.activeInHierarchy))
				{
					try
					{
						if (entity.data.controlMode == BaseData.ControlMode.NormalControl)
						{
							entity.BeforeUpdate();
						}
					}
					catch (Exception ex)
					{
						MJLog.LogError(ex.ToString());
					}
				}
				num++;
			}
		}
		StartFrameUpdate();
		if (Macro.OPEN_ModEntity > 0)
		{
			Camera mainCamera = CameraManager.mainCamera;
			int num2 = 0;
			while (num2 < m_modEntityList.Count)
			{
				ModEntityWrapper modEntityWrapper = m_modEntityList.get_Item(num2);
				Entity entity = modEntityWrapper.entityHandle?.entity;
				if (entity == null || !entity.IsValid())
				{
					ClassManager.Free(modEntityWrapper);
					m_modEntityList.RemoveAt(num2);
					continue;
				}
				if ((!Macro.OPEN_WORLDITEMSILENCE || entity.FrameUpdatePriority != EFrameUpdatePriority.None) && (!s_GoActiveEnableUpdate || entity.transform.gameObject.activeInHierarchy))
				{
					RefreshEntityCameraFrustumLod(modEntityWrapper.entityHandle, mainCamera);
					if (modEntityWrapper.Check() && entity.CheckUpdateGate())
					{
						try
						{
							if (entity.data.controlMode == BaseData.ControlMode.NormalControl)
							{
								modEntityWrapper.OnUpdate();
							}
						}
						catch (Exception ex2)
						{
							MJLog.LogError(ex2.ToString());
						}
					}
				}
				num2++;
			}
		}
		else
		{
			int num3 = 0;
			while (num3 < m_entityList.Count)
			{
				Entity entity = m_entityList.get_Item(num3).entity;
				if (entity == null || !entity.IsValid())
				{
					m_entityList.RemoveAt(num3);
					continue;
				}
				if ((!Macro.OPEN_WORLDITEMSILENCE || entity.FrameUpdatePriority != EFrameUpdatePriority.None) && entity.CheckUpdateGate() && (!s_GoActiveEnableUpdate || entity.transform.gameObject.activeInHierarchy))
				{
					try
					{
						if (entity.data.controlMode == BaseData.ControlMode.NormalControl)
						{
							entity.OnUpdate();
						}
					}
					catch (Exception ex3)
					{
						MJLog.LogError(ex3.ToString());
					}
				}
				num3++;
			}
		}
		using (new ProfilerScopeName("FSMScheduleParallel"))
		{
			if (Macro.BATTLE_FSM_MULTITHREAD_ENABLED)
			{
				sheduleParralelJobHandle = IJobParallelForExtensions.Schedule(findPathJob, m_entityList.Count, 2, sheduleJobDependency);
				sheduleParralelJobHandle.Complete();
			}
			else
			{
				for (int i = 0; i < m_entityList.Count; i++)
				{
					if (m_entityList.get_Item(i).entity.data.controlMode == BaseData.ControlMode.NormalControl)
					{
						m_entityList.get_Item(i).entity.OnUpdateStateConditionsParallel();
					}
				}
			}
		}
		using (new ProfilerScopeName("FSMForceChangeStateParallelWithCanTransition"))
		{
			for (int j = 0; j < m_entityList.Count; j++)
			{
				if (m_entityList.get_Item(j).entity.data.controlMode == BaseData.ControlMode.NormalControl)
				{
					m_entityList.get_Item(j).entity.ForceChangeStateParallelWithCanTransition();
				}
			}
		}
		using (new ProfilerScopeName("entity.dying"))
		{
			for (int num4 = m_deadingEntityList.Count - 1; num4 >= 0; num4--)
			{
				EntityHandle entity2 = GetEntity(m_deadingEntityList.get_Item(num4));
				Entity entity3 = entity2?.entity;
				if (entity3 == null || !entity3.IsValid())
				{
					m_deadingEntityList.RemoveAt(num4);
				}
				else
				{
					entity3.OnDying();
					if (entity3.data.corpseTime <= 0)
					{
						m_deadingEntityList.RemoveAt(num4);
						entityDeadHandler?.Invoke(entity2);
						if (entity3.IsValid())
						{
							m_deadedEntityList.Add(entity2);
						}
					}
				}
			}
		}
		using (new ProfilerScopeName("ComponentUpdate"))
		{
			ComponentUpdate(deltaTime);
		}
	}

	public override void LateUpdate()
	{
		int num = 0;
		while (num < m_entityList.Count)
		{
			Entity entity = m_entityList.get_Item(num).entity;
			if (entity == null || !entity.IsValid())
			{
				m_entityList.RemoveAt(num);
				continue;
			}
			if (entity.IsValid() && entity.data.lastUpdateFrameFrameCount_begin == Time.frameCount)
			{
				entity.data.lastLastUpdateFrameGlobalTimeAsDouble = entity.data.lastUpdateFrameGlobalTimeAsDouble;
				entity.data.lastUpdateFrameGlobalTimeAsDouble = entity.data.globalTimeAsDouble;
				float num2 = (float)(entity.data.lastUpdateFrameGlobalTimeAsDouble - entity.data.lastLastUpdateFrameGlobalTimeAsDouble);
				if (entity.data.aveUpdateFrameDeltaTime == 0f)
				{
					entity.data.aveUpdateFrameDeltaTime = ((entity.data.lastLastUpdateFrameGlobalTimeAsDouble != 0.0) ? num2 : TimeManager.globalDeltaTime);
				}
				else
				{
					entity.data.aveUpdateFrameDeltaTime = (entity.data.aveUpdateFrameDeltaTime + num2) / 2f;
				}
			}
			if (!Macro.OPEN_WORLDITEMSILENCE || entity.FrameUpdatePriority != EFrameUpdatePriority.None)
			{
				try
				{
					if (entity.data.controlMode == BaseData.ControlMode.NormalControl)
					{
						entity.OnLateUpdate();
					}
				}
				catch (Exception ex)
				{
					MJLog.LogError(ex.ToString());
				}
			}
			num++;
		}
		for (int i = 0; i < m_deadedEntityList.Count; i++)
		{
			m_deadedEntityList.get_Item(i).entity?.OnDead();
		}
		m_deadedEntityList.Clear();
		if (m_delayFrameUpdateChangeList.Count > 0)
		{
			for (int j = 0; j < m_delayFrameUpdateChangeList.Count; j++)
			{
				DelayFrameUpdateChangeList delayFrameUpdateChangeList = m_delayFrameUpdateChangeList.get_Item(j);
				DoEntityFrameUpdatePriorityChange(delayFrameUpdateChangeList.entity, delayFrameUpdateChangeList.oldPriority, delayFrameUpdateChangeList.newPriority);
				ClassManager.Free(delayFrameUpdateChangeList);
			}
			m_delayFrameUpdateChangeList.Clear();
		}
	}

	public override void FixedUpdate()
	{
		int num = 0;
		while (num < m_entityList.Count)
		{
			Entity entity = m_entityList.get_Item(num).entity;
			if (entity == null || !entity.IsValid())
			{
				MJLog.LogError("OnFixedUpdate error._entity is null or invalid.");
				m_entityList.RemoveAt(num);
				continue;
			}
			try
			{
				entity.OnFixedUpdate();
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
			}
			num++;
		}
	}

	public override void LateFixedUpdate()
	{
		for (int i = 0; i < m_entityList.Count; i++)
		{
			m_entityList.get_Item(i).entity.OnLateFixedUpdate();
		}
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (EntityHandle item in m_entityList.ToList())
		{
			if (item != null && item.entity.IsValid())
			{
				RemoveEntityInternal(item.entity.data.entityId);
			}
		}
		foreach (EntityHandle item2 in m_deadedEntityList.ToList())
		{
			if (item2 != null && item2.entity.IsValid())
			{
				RemoveEntityInternal(item2.entity.data.entityId);
			}
		}
		foreach (int item3 in m_deadingEntityList.ToList())
		{
			Entity entity = GetAliveEntity(item3)?.entity;
			if (entity != null && entity.IsValid())
			{
				RemoveEntityInternal(entity.data.entityId);
			}
		}
		entityDeadHandler.Clear();
		entityDyingHandler.Clear();
		entityBirthHandler.Clear();
		entityOnBornHandler.Clear();
		entityOnRemoveHandler.Clear();
		entityLogicDisabledHandler.Clear();
		removeEntityCache.Clear();
		m_entityIdDic.Clear();
		m_entityList.Clear();
		for (int i = 0; i < m_modEntityList.Count; i++)
		{
			ClassManager.Free(m_modEntityList.get_Item(i));
		}
		m_modEntityList.Clear();
		m_entityBeforeUpdateList.Clear();
		m_preloadDic.Clear();
		m_deadedEntityList.Clear();
		m_deadingEntityList.Clear();
		ResetMonsters();
		ResetPets();
		ResetBattleFields();
		ResetItems();
		ResetPlayers();
		ClearBullet();
		ResetWorldEntities();
		ClearComponent();
		ClearPetDecryptRelated();
		UnregisterEntitySystemTypeDegradeItems();
		UnregisterEntityTypeDegradeItems();
		StopFrameUpdate();
	}

	public override void Dispose()
	{
		StopFrameUpdate();
		UnregisterEntitySystemTypeDegradeItems();
		UnregisterEntityTypeDegradeItems();
		base.Dispose();
	}

	[AsyncStateMachine(typeof(_003CCreateEntity_003Ed__172<>))]
	public static UniTask<EntityHandle> CreateEntity<T>(BaseData data, BaseHandler handler, CancellationToken? _token = null) where T : Entity
	{
		_003CCreateEntity_003Ed__172<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityHandle>.Create();
		stateMachine.data = data;
		stateMachine.handler = handler;
		stateMachine._token = _token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static EntityHandle GetEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance == null)
		{
			return null;
		}
		if (Singleton<EntityManager>.p_instance.m_entityIdDic == null)
		{
			return null;
		}
		if (Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetKiboEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance == null)
		{
			return null;
		}
		if (Singleton<EntityManager>.p_instance.m_kiBoEntityDic == null)
		{
			return null;
		}
		if (Singleton<EntityManager>.p_instance.m_kiBoEntityDic.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetAliveEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out var value) && value != null && value.entity is AliveEntity)
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetAliveEntityToWorldMapId(int worldMapId)
	{
		foreach (KeyValuePair<int, EntityHandle> item in Singleton<EntityManager>.p_instance.m_entityIdDic)
		{
			if (item.Value.entity is WorldEntity worldEntity && !worldEntity.worldData.dynamic && worldEntity.worldData.worldMapId == worldMapId)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static bool Walk_Unsafe<T>(Predicate<T> callback) where T : Entity
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is T obj && callback(obj))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Walk_Unsafe(Predicate<EntityHandle> callback)
	{
		return GetAllEntities().Exists(callback);
	}

	public static List<EntityHandle> GetAllAliveEntity()
	{
		Singleton<EntityManager>.p_instance.m_TempAliveEntities.Clear();
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is AliveEntity)
			{
				Singleton<EntityManager>.p_instance.m_TempAliveEntities.Add(allEntity);
			}
		}
		return Singleton<EntityManager>.p_instance.m_TempAliveEntities;
	}

	public static List<EntityHandle> GetAllEntitiesByCampMask(ECampTypeFilter campMask)
	{
		Singleton<EntityManager>.p_instance.m_TempAliveEntities.Clear();
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && ((uint)campMask & (uint)(1 << (int)aliveEntity.data.campType)) != 0 && aliveEntity.data.transform.gameObject.activeInHierarchy)
			{
				Singleton<EntityManager>.p_instance.m_TempAliveEntities.Add(allEntity);
			}
		}
		return Singleton<EntityManager>.p_instance.m_TempAliveEntities;
	}

	public static List<EntityHandle> GetAllEntities()
	{
		if (Singleton<EntityManager>.p_instance == null)
		{
			return null;
		}
		return Singleton<EntityManager>.p_instance.m_entityList;
	}

	public void Pause()
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			allEntity.entity.OnEvent(EEventType.Pause, null);
		}
	}

	public void Resume()
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			allEntity.entity.OnEvent(EEventType.Resume, null);
		}
	}

	public static void RemoveEntityWithEntityId(int entityId)
	{
		LastPostRemoveEntityWithEntityId(entityId);
	}

	[Obsolete("【慎用!!!】若非必须，请使用RemoveEntityWithEntityId")]
	public static void RemoveImmediateEntityWithEntityId(int entityId)
	{
		RemoveEntityInternal(entityId);
	}

	private static void LastPostRemoveEntityWithEntityId(int entityId)
	{
		EntityHandle value;
		if (!Macro.LastPostRemoveEntityWithEntityId || AzurWorld.IsExiting)
		{
			RemoveEntityInternal(entityId);
		}
		else if (!Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityId, out value))
		{
			RemoveEntityInternal(entityId);
		}
		else if (!value.IsValid())
		{
			RemoveEntityInternal(entityId);
		}
		else if (!value.entity.IsWaitDelete())
		{
			if (value.IsValid())
			{
				_ = value.entity.data.entityType;
				_ = 2;
			}
			value.entity.WaitDelete();
			UniTask.Void(async () =>
			{
				await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
				RemoveEntityInternal(entityId);
			});
		}
	}

	public static void ResetEntityUUID(ulong uuid, EntityHandle handle)
	{
		if (handle.entity is HeroEntity heroEntity)
		{
			if (Singleton<EntityManager>.p_instance.m_HeroUUIDDic.ContainsKey(uuid))
			{
				Singleton<EntityManager>.p_instance.m_HeroUUIDDic.Remove(uuid);
			}
			Singleton<EntityManager>.p_instance.m_HeroUUIDDic.set_Item(heroEntity.data.UUID, handle);
		}
	}

	public static bool IsEntityDead(int entityId)
	{
		EntityHandle entity = GetEntity(entityId);
		if (entity == null)
		{
			return true;
		}
		if (entity.entity is AliveEntity aliveEntity)
		{
			if (!entity.entity.IsValid())
			{
				return true;
			}
			if (aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				return false;
			}
		}
		foreach (EntityHandle deadedEntity in Singleton<EntityManager>.p_instance.m_deadedEntityList)
		{
			if (deadedEntity != null && deadedEntity.entity.IsValid() && deadedEntity.entity.data.entityId == entityId)
			{
				return true;
			}
		}
		foreach (int deadingEntity in Singleton<EntityManager>.p_instance.m_deadingEntityList)
		{
			Entity entity2 = GetEntity(deadingEntity)?.entity;
			if (entity2 != null && entity2.IsValid() && entity2.data.entityId == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public static int GenerateRandomEntityId()
	{
		return ++Singleton<EntityManager>.p_instance.m_randomEntityId;
	}

	public static bool CheckIsInRemoveCache(int entityId)
	{
		return Singleton<EntityManager>.p_instance.removeEntityCache.Contains(entityId);
	}

	private static void RemoveEntityInternal(int entityID)
	{
		if (Singleton<EntityManager>.p_instance.m_entityIdDic.TryGetValue(entityID, out var value))
		{
			bool flag = value.IsValid();
			if (flag)
			{
				_ = value.entity.data.entityType;
				_ = 2;
			}
			if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
			{
				MJLog.LogError("[{0}]RemoveEntityInternal 01 entityID:{1}", Time.frameCount, entityID, ELogModule.Entity);
			}
			if (Singleton<EntityManager>.p_instance.m_preloadDic.TryGetValue(entityID, out var value2))
			{
				value2.cancelPreload = true;
				ClassManager.Free(value2);
				Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
			}
			EntityManager entityManager = Singleton<EntityManager>.p_instance;
			if (entityManager.removeEntityCache == null)
			{
				entityManager.removeEntityCache = new List<int>();
			}
			Singleton<EntityManager>.p_instance.removeEntityCache.Add(entityID);
			if (flag)
			{
				Singleton<SnapshotPropertyManager>.Instance.RemoveSnapShot(value.entity.data.entityId, (ulong)value.entity.data.entityId);
			}
			RemoveEntityByUUID(value);
			entityOnRemoveHandler?.Invoke(value);
			Singleton<EntityManager>.p_instance.RemoveDelayFrameUpdateChanges(entityID);
			if (flag)
			{
				Entity entity = value.entity;
				entity.onFrameUpdatePriorityChange = (Entity.DGEntityPriority)System.Delegate.Remove(entity.onFrameUpdatePriorityChange, new Entity.DGEntityPriority(OnEntityFrameUpdatePriorityChange));
				Entity entity2 = value.entity;
				entity2.onModUpdatePriorityChange = (Entity.DGModUpdatePriority)System.Delegate.Remove(entity2.onModUpdatePriorityChange, new Entity.DGModUpdatePriority(OnEntityModUpdatePriorityChange));
			}
			Singleton<EntityManager>.p_instance.RemoveFromUpdateListAll(value);
			Singleton<EntityManager>.p_instance.RemoveEntityTypeDegradeItem(value.entity);
			try
			{
				ClassManager.Free(value.entity);
			}
			catch (Exception ex)
			{
				MJLog.LogError("EntityFree报错 堆栈：EntityId:{0} \n{1}", entityID, ex.StackTrace, ELogModule.Entity);
			}
			SafeEventListHandler.OnEntityRemove(entityID);
			Singleton<EntityManager>.p_instance.m_entityList.Remove(value);
			if (Macro.OPEN_ModEntity > 0)
			{
				int num = Singleton<EntityManager>.p_instance.FindModEntityIndex(value);
				if (num >= 0)
				{
					ClassManager.Free(Singleton<EntityManager>.p_instance.m_modEntityList.get_Item(num));
					Singleton<EntityManager>.p_instance.m_modEntityList.RemoveAt(num);
				}
			}
			Singleton<EntityManager>.p_instance.m_entityBeforeUpdateList.Remove(value);
			Singleton<EntityManager>.p_instance.m_entityIdDic.Remove(entityID);
			if (Singleton<EntityManager>.p_instance.m_deadingEntityList.Contains(entityID))
			{
				Singleton<EntityManager>.p_instance.m_deadingEntityList.Remove(entityID);
			}
			RemoveEntityFromSubModule(entityID, value);
			value.Dispose();
			UnpreloadComponent.UnmarkReference(entityID);
			Singleton<EntityManager>.p_instance.removeEntityCache.Remove(entityID);
		}
		else
		{
			if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
			{
				MJLog.LogError("[{0}]RemoveEntityInternal 02 entityID:{1}", Time.frameCount, entityID, ELogModule.Entity);
			}
			if (Singleton<EntityManager>.p_instance.m_preloadDic.TryGetValue(entityID, out var value3))
			{
				value3.cancelPreload = true;
				value3.DelayFree();
				Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
				UnpreloadComponent.UnmarkReference(entityID);
			}
			if (Singleton<EntityManager>.p_instance.m_CreationCache.ContainsKey(entityID))
			{
				Singleton<EntityManager>.p_instance.m_CreationCache.Remove(entityID);
			}
		}
	}

	private static void RemoveEntityByUUID(EntityHandle handle)
	{
		Entity entity = handle.entity;
		if (entity is AliveEntity aliveEntity)
		{
			ulong uUID = aliveEntity.data.UUID;
			EntityHandle aliveEntityByUUID = GetAliveEntityByUUID(uUID);
			if (aliveEntityByUUID != null && aliveEntityByUUID.entity?.data.entityId == entity.data.entityId)
			{
				Singleton<EntityManager>.p_instance.m_EntityUUIDDic.Remove(uUID);
			}
			EntityHandle value = null;
			switch (entity.data.entityType)
			{
			case EEntityType.Hero:
				value = GetHeroByUUID(uUID);
				break;
			case EEntityType.Monster:
				value = GetMonsterByUUID(uUID);
				break;
			case EEntityType.Pet:
				value = GetPetByUUID(uUID);
				break;
			case EEntityType.ControllableEntity:
				value = GetControllableByUUID(uUID);
				break;
			case EEntityType.KiBoBoss:
			case EEntityType.KiBoMonster:
			case EEntityType.KiBo:
			case EEntityType.DefenseTower:
			case EEntityType.BaseTower:
				Singleton<EntityManager>.p_instance.m_kiBoEntityUUIDDic.TryGetValue(uUID, out value);
				break;
			}
			if (value == null || value.entity?.data.entityId != entity.data.entityId)
			{
				return;
			}
		}
		if (entity is HeroEntity heroEntity)
		{
			Singleton<EntityManager>.p_instance.m_HeroUUIDDic.Remove(heroEntity.data.UUID);
		}
		else if (entity is MonsterEntity monsterEntity)
		{
			EntityHandle monsterByUUID = GetMonsterByUUID(monsterEntity.data.UUID);
			if (monsterByUUID != null && monsterByUUID.entity.data.entityId == monsterEntity.data.entityId)
			{
				Singleton<EntityManager>.p_instance.m_MonsterUUIDData.Remove(monsterEntity.data.UUID);
			}
		}
		else if (entity is PetEntity petEntity)
		{
			if (petEntity.data != null && petEntity.data.PetType != 3)
			{
				Singleton<EntityManager>.p_instance.m_petCollecter.OnlyRemoveByUUID(petEntity.data.UUID);
			}
		}
		else if (entity is MountEntity mountEntity)
		{
			if (mountEntity.data != null)
			{
				Singleton<EntityManager>.p_instance.m_petCollecter.OnlyRemoveByUUID(mountEntity.data.UUID);
			}
		}
		else if (entity is KiBoVersusBaseEntity kiBoVersusBaseEntity)
		{
			if (Singleton<EntityManager>.p_instance.m_kiBoEntityUUIDDic.ContainsKey(kiBoVersusBaseEntity.data.UUID))
			{
				Singleton<EntityManager>.p_instance.m_kiBoEntityUUIDDic.Remove(kiBoVersusBaseEntity.data.UUID);
			}
		}
		else if (entity is ControllableEntity controllableEntity && Singleton<EntityManager>.p_instance.m_controllableUUIDDic.ContainsKey(controllableEntity.data.UUID))
		{
			Singleton<EntityManager>.p_instance.m_controllableUUIDDic.Remove(controllableEntity.data.UUID);
		}
	}

	private static void RemoveEntityFromSubModule(int entityID, EntityHandle handle)
	{
		Entity entity = handle.entity;
		if (entity is HeroEntity)
		{
			Singleton<EntityManager>.p_instance.m_heros.Remove(handle);
			Singleton<EntityManager>.p_instance.m_heroDic.Remove(entityID);
		}
		else if (entity is ItemEntity)
		{
			Singleton<EntityManager>.p_instance.m_itemDic.Remove(entityID);
			Singleton<EntityManager>.p_instance.m_itemList.Remove(handle);
		}
		else if (entity is PlayerEntity)
		{
			Singleton<EntityManager>.p_instance.m_players.Remove(handle);
			Singleton<EntityManager>.p_instance.m_playerDic.Remove(entityID);
		}
		else if (entity is MonsterEntity)
		{
			Singleton<EntityManager>.p_instance.m_monsterList.Remove(handle);
			Singleton<EntityManager>.p_instance.m_monsterIdDic.Remove(entityID);
		}
		else if (entity is PetEntity || entity is MountEntity)
		{
			Singleton<EntityManager>.p_instance.m_petCollecter.OnlyRemoveByEntity(handle);
			Singleton<EntityManager>.p_instance.m_petCollecter.OnlyRemoveByEntityId(entityID);
		}
		else if (entity is BattleFieldEntity)
		{
			Singleton<EntityManager>.p_instance.m_battleFields.Remove(handle);
			Singleton<EntityManager>.p_instance.m_battleFieldrDic.Remove(entityID);
		}
		else if (entity is KiBoVersusBaseEntity)
		{
			Singleton<EntityManager>.p_instance.m_kiBoEntityList.Remove(handle);
			Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Remove(entityID);
		}
		else if (entity is WorldEntity)
		{
			Singleton<EntityManager>.p_instance.m_WorldEntityList.Remove(handle);
			Singleton<EntityManager>.p_instance.m_WorldEntityDict.Remove(entityID);
		}
		else if (entity is ControllableEntity)
		{
			Singleton<EntityManager>.p_instance.m_controllableList.Remove(handle);
			Singleton<EntityManager>.p_instance.m_controllableIdDic.Remove(entityID);
		}
	}

	public static void RefreshEntityBeforeUpdateList(int entityId)
	{
		RefreshEntityBeforeUpdateList(GetEntity(entityId));
	}

	public static void RefreshEntityBeforeUpdateList(EntityHandle handle)
	{
		if (handle != null && handle.IsValid())
		{
			if (handle.entity.hasBeforeUpdates && !Singleton<EntityManager>.p_instance.m_entityBeforeUpdateList.Contains(handle))
			{
				Singleton<EntityManager>.p_instance.m_entityBeforeUpdateList.Add(handle);
			}
			else if (!handle.entity.hasBeforeUpdates)
			{
				Singleton<EntityManager>.p_instance.m_entityBeforeUpdateList.Remove(handle);
			}
		}
	}

	public static void AddOnEntityDeadHandler(Action<EntityHandle> handler)
	{
		entityDeadHandler.Add(handler);
	}

	public static void RemoveOnEntityDeadHandler(Action<EntityHandle> handler)
	{
		entityDeadHandler.Remove(handler);
	}

	public static void AddOnEntityDyingHandler(Action<EntityHandle> handler)
	{
		entityDyingHandler.Add(handler);
	}

	public static void RemoveOnEntityDyingHandler(Action<EntityHandle> handler)
	{
		entityDyingHandler.Remove(handler);
	}

	public static void AddOnEntityLogicDisabledHandler(Action<EntityHandle> handler)
	{
		entityLogicDisabledHandler.Add(handler);
	}

	public static void RemoveOnEntityLogicDisabledHandler(Action<EntityHandle> handler)
	{
		entityLogicDisabledHandler.Remove(handler);
	}

	public static void AddEntityOnRemoveHandler(Action<EntityHandle> handler, int entityId = -1)
	{
		entityOnRemoveHandler.Add(handler, entityId);
	}

	public static void RemoveEntityOnRemoveHandler(Action<EntityHandle> handler, int entityId = -1)
	{
		entityOnRemoveHandler.Remove(handler, entityId);
	}

	private void PreloadAndCreateEntity()
	{
	}

	public Transform GetRoot()
	{
		return m_entityRoot.transform;
	}

	private GameObject GenerateEntityGameObject(EntityHandle handle)
	{
		return handle.entity.transform.gameObject;
	}

	public static int GetHeroModelConstId(int sex)
	{
		if (sex != 1)
		{
			return 9999999;
		}
		return 9999998;
	}

	public static string GetMainHeroEmptyPath(int sex)
	{
		string empty = string.Empty;
		if (sex == 1)
		{
			return TDGameExtend.stringVal(TDGameTable.GetData("AVATAR_PREFAB_PATH_MALE"));
		}
		return TDGameExtend.stringVal(TDGameTable.GetData("AVATAR_PREFAB_PATH_FEMALE"));
	}

	private void OnLoadAssetSync(string path, Action<UnityEngine.Object, AssetOperation> handler)
	{
		_ = Macro.log;
		AssetOperation arg = AssetManager.Instance.LoadAssetSync<UnityEngine.Object>(path, EAssetOperationModule.Entity);
		if (!arg.IsValid && Macro.log)
		{
			UnityEngine.Debug.LogError("load object failed:" + path);
		}
		handler?.Invoke(arg.GetAsset<UnityEngine.Object>(), arg);
	}

	public static void SetAllHudVisible(bool show)
	{
		HUDDispatcher.Instance.SetVisible(show);
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			allEntity.entity.Transmit(show ? ETransmitType.ShowAllHud : ETransmitType.HideAllHud, null);
		}
	}

	public static PreloadComponent GetPreloadComponent(int entityId)
	{
		return Singleton<EntityManager>.p_instance.m_preloadDic.GetValueOrDefault(entityId);
	}

	public static void DebugAllEntity()
	{
		MJLog.LogError("-------------------- entity检查：未被移除的entity --------------------", ELogModule.Entity);
		foreach (EntityHandle value in Singleton<EntityManager>.p_instance.m_entityIdDic.Values)
		{
			MJLog.LogError("Entity未移除。entityId：{0} | 类型：{1}", value.entity.data.entityId, value.entity.data.entityType, ELogModule.Entity);
		}
		MJLog.LogError("-------------------- entity检查：还在加载且未被关闭的entity --------------------", ELogModule.Entity);
		foreach (KeyValuePair<int, PreloadComponent> item in Singleton<EntityManager>.p_instance.m_preloadDic)
		{
			if (!item.Value.cancelPreload)
			{
				MJLog.LogError("Entity未被停止加载。entityId：{0}", item.Key, ELogModule.Entity);
			}
		}
	}

	public static void CaptureSnapshotEntityPreloadCom(int entityId)
	{
	}

	public static void ChangeEntityFramesUpdateState()
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			allEntity.entity.ChangeToNormalUpdateFrames();
		}
		Singleton<EntityManager>.p_instance.GetOrCreateFrameUpdateData(EFrameUpdatePriority.High).m_frameInterval = 1;
	}

	public static void RefreshModEntityState(EntityHandle _entityHandle, EModUpdatePriority oldPriority = EModUpdatePriority.MAX)
	{
		int multi = Macro.OPEN_ModEntity;
		switch (_entityHandle.entity.modUpdatePriority)
		{
		case EModUpdatePriority.High:
			multi = Macro.OPEN_ModEntity;
			break;
		case EModUpdatePriority.Low:
			multi = Macro.OPEN_ModEntity * 4;
			break;
		}
		int index = Singleton<EntityManager>.p_instance.FindModEntityIndex(_entityHandle);
		Singleton<EntityManager>.p_instance.m_modEntityList.get_Item(index).RefreshInterval(multi);
		if (oldPriority == EModUpdatePriority.Low && _entityHandle.entity.modUpdatePriority == EModUpdatePriority.High)
		{
			WakeupEntityManualUpdateSystems(_entityHandle);
		}
	}

	private static void WakeupEntityManualUpdateSystems(EntityHandle handle)
	{
		if (handle != null && handle.IsValid())
		{
			handle.entity.MarkAllManualUpdateSystemsDirty();
		}
	}

	public static void RefreshModEntityStateAll()
	{
		if (Macro.OPEN_ModEntity > 0)
		{
			foreach (ModEntityWrapper modEntity in Singleton<EntityManager>.p_instance.m_modEntityList)
			{
				modEntity.RefreshInterval(Macro.OPEN_ModEntity);
			}
			{
				foreach (EntityHandle entity in Singleton<EntityManager>.p_instance.m_entityList)
				{
					EntityHandle target = entity;
					if (!Singleton<EntityManager>.p_instance.ContainsModEntityHandle(target))
					{
						ModEntityWrapper modEntityWrapper = ClassManager.Get<ModEntityWrapper>();
						modEntityWrapper.Constructor(entity);
						Singleton<EntityManager>.p_instance.m_modEntityList.Add(modEntityWrapper);
					}
				}
				return;
			}
		}
		foreach (ModEntityWrapper modEntity2 in Singleton<EntityManager>.p_instance.m_modEntityList)
		{
			ClassManager.Free(modEntity2);
		}
		Singleton<EntityManager>.p_instance.m_modEntityList.Clear();
	}

	private void RegisterEntityTypeDegradeItems()
	{
		if (m_entityTypeDegradeItems == null)
		{
			m_entityTypeDegradeItems = new Dictionary<Type, IEntityTypeDegradeItem>();
			RegisterEntityTypeDegradeItem(new EntityTypeDegradeItem<WorldItemEntity>("Entity.WorldItemEntity", Macro.EWorldDegradeSlot.WorldItemEntity));
			RegisterEntityTypeDegradeItem(new EntityTypeDegradeItem<MonsterEntity>("Entity.MonsterEntity", Macro.EWorldDegradeSlot.MonsterEntity, EWorldDegradeTiming.StartBattle, (MonsterEntity m) => m.IsInBattleRelatedScene));
			RegisterEntityTypeDegradeItem(new EntityTypeDegradeItem<NpcEntity>("Entity.NpcEntity", Macro.EWorldDegradeSlot.NpcEntity));
		}
	}

	private void RegisterEntityTypeDegradeItem(IEntityTypeDegradeItem item)
	{
		if (item != null && m_entityTypeDegradeItems != null && !m_entityTypeDegradeItems.ContainsKey(item.entityType))
		{
			m_entityTypeDegradeItems.Add(item.entityType, item);
			Singleton<WorldBattleDegradeManager>.GetInstance().RegisterItem(item);
		}
	}

	public static bool IsEntityDegradable(Type entityType)
	{
		if (entityType != null && Singleton<EntityManager>.isInstanced && Singleton<EntityManager>.p_instance.m_entityTypeDegradeItems != null)
		{
			return Singleton<EntityManager>.p_instance.m_entityTypeDegradeItems.ContainsKey(entityType);
		}
		return false;
	}

	public static void RefreshEntityTypeDegradeState(Entity entity)
	{
		if (entity != null && Singleton<EntityManager>.isInstanced && Singleton<EntityManager>.p_instance.m_entityTypeDegradeItems != null && Singleton<EntityManager>.p_instance.m_entityTypeDegradeItems.TryGetValue(entity.GetType(), out var value))
		{
			value.RefreshEntity(entity);
		}
	}

	private void UnregisterEntityTypeDegradeItems()
	{
		if (m_entityTypeDegradeItems == null)
		{
			return;
		}
		foreach (IEntityTypeDegradeItem value in m_entityTypeDegradeItems.Values)
		{
			if (Singleton<WorldBattleDegradeManager>.isInstanced)
			{
				Singleton<WorldBattleDegradeManager>.Instance.UnregisterItem(value);
			}
			else
			{
				value.ExitDegrade();
			}
			value.Clear();
		}
		m_entityTypeDegradeItems.Clear();
		m_entityTypeDegradeItems = null;
	}

	private void AddEntityTypeDegradeItem(Entity entity)
	{
		if (entity != null && m_entityTypeDegradeItems != null && m_entityTypeDegradeItems.TryGetValue(entity.GetType(), out var value))
		{
			value.Add(entity);
			AddEntitySystemTypeDegradeItems(entity);
		}
	}

	private void RemoveEntityTypeDegradeItem(Entity entity)
	{
		if (entity != null && m_entityTypeDegradeItems != null && m_entityTypeDegradeItems.TryGetValue(entity.GetType(), out var value))
		{
			RemoveEntitySystemTypeDegradeItems(entity);
			value.Remove(entity);
		}
	}

	private void RegisterEntitySystemTypeDegradeItems()
	{
		if (m_entitySystemTypeDegradeItems == null)
		{
			m_entitySystemTypeDegradeItems = new Dictionary<Type, IEntitySystemTypeDegradeItem>();
			RegisterEntitySystemTypeDegradeItem(new EntitySystemTypeDegradeItem<WorldAISystem>("Entity.System.WorldAISystem", Macro.EWorldDegradeSlot.WorldAISystem));
			RegisterEntitySystemTypeDegradeItem(new EntitySystemTypeDegradeItem<WorldFSMSystem>("Entity.System.WorldFSMSystem", Macro.EWorldDegradeSlot.WorldFSMSystem));
		}
	}

	private void RegisterEntitySystemTypeDegradeItem(IEntitySystemTypeDegradeItem item)
	{
		if (item != null && m_entitySystemTypeDegradeItems != null && !m_entitySystemTypeDegradeItems.ContainsKey(item.systemType))
		{
			m_entitySystemTypeDegradeItems.Add(item.systemType, item);
			Singleton<WorldBattleDegradeManager>.GetInstance().RegisterItem(item);
		}
	}

	private void UnregisterEntitySystemTypeDegradeItems()
	{
		if (m_entitySystemTypeDegradeItems == null)
		{
			return;
		}
		foreach (IEntitySystemTypeDegradeItem value in m_entitySystemTypeDegradeItems.Values)
		{
			if (Singleton<WorldBattleDegradeManager>.isInstanced)
			{
				Singleton<WorldBattleDegradeManager>.Instance.UnregisterItem(value);
			}
			else
			{
				value.ExitDegrade();
			}
			value.Clear();
		}
		m_entitySystemTypeDegradeItems.Clear();
		m_entitySystemTypeDegradeItems = null;
	}

	private void AddEntitySystemTypeDegradeItems(Entity entity)
	{
		if (entity == null || m_entitySystemTypeDegradeItems == null)
		{
			return;
		}
		foreach (IEntitySystemTypeDegradeItem value in m_entitySystemTypeDegradeItems.Values)
		{
			value.Add(entity);
		}
	}

	private void RemoveEntitySystemTypeDegradeItems(Entity entity)
	{
		if (entity == null || m_entitySystemTypeDegradeItems == null)
		{
			return;
		}
		foreach (IEntitySystemTypeDegradeItem value in m_entitySystemTypeDegradeItems.Values)
		{
			value.Remove(entity);
		}
	}

	private void CreatePreloadMonitor(int entityId)
	{
	}

	private void RemovePreloadMonitor(int entityId)
	{
	}

	private void CreateEntityMonitor(int entityId)
	{
	}

	private void RemoveEntityMonitor(int entityId)
	{
	}

	public static void GMOutput()
	{
		string path = string.Format(AzurLogManager.PersistentPath + "/Snapshot/MJSnapshot_Entity_" + DateTime.Now.ToString("yyyy_MMdd_HHmm_ss"));
		string contents = OutPutJson();
		File.WriteAllText(path, contents);
	}

	private static string OutPutJson()
	{
		MonitorOutputData monitorOutputData = new MonitorOutputData
		{
			entityCreateAndRemoveList = new List<EntityMonitorOutputData>(),
			entityPreloadAndCreateList = new List<EntityMonitorOutputData>(),
			entityPreloadAndNotCreateList = new List<EntityMonitorOutputData>(),
			entityPreloadAndRemoveList = new List<EntityMonitorOutputData>()
		};
		foreach (KeyValuePair<int, MonitorPreloadData> item in Singleton<EntityManager>.p_instance.m_CreatePreloadTraceDict)
		{
			if (Singleton<EntityManager>.p_instance.m_RemoveEntityList.ContainsKey(item.Key))
			{
				monitorOutputData.entityCreateAndRemoveList.Add(SetEntityMonitorOutputData(item.Key));
			}
			else if (Singleton<EntityManager>.p_instance.m_CreateEntityList.ContainsKey(item.Key))
			{
				monitorOutputData.entityPreloadAndCreateList.Add(SetEntityMonitorOutputData(item.Key));
			}
			else if (Singleton<EntityManager>.p_instance.m_RemovePreloadList.ContainsKey(item.Key))
			{
				monitorOutputData.entityPreloadAndRemoveList.Add(SetEntityMonitorOutputData(item.Key));
			}
			else
			{
				monitorOutputData.entityPreloadAndNotCreateList.Add(SetEntityMonitorOutputData(item.Key));
			}
		}
		return SerializationUtility.Serialize2Json(monitorOutputData, new StringBuilder(), 2).ToString();
	}

	private static EntityMonitorOutputData SetEntityMonitorOutputData(int entityId)
	{
		EntityMonitorOutputData result = new EntityMonitorOutputData
		{
			entityId = entityId
		};
		if (Singleton<EntityManager>.p_instance.m_CreateEntityList.TryGetValue(entityId, out var value))
		{
			result.createEntityFrameCount = value;
		}
		if (Singleton<EntityManager>.p_instance.m_RemoveEntityList.TryGetValue(entityId, out var value2))
		{
			result.removeEntityFrameCount = value2;
		}
		if (Singleton<EntityManager>.p_instance.m_CreatePreloadTraceDict.TryGetValue(entityId, out var value3))
		{
			result.stackStr = value3.stackStr;
			result.createPreloadFrameCount = value3.frameCount;
		}
		if (Singleton<EntityManager>.p_instance.m_RemovePreloadList.TryGetValue(entityId, out var value4))
		{
			result.removePreloadFrameCount = value4;
		}
		return result;
	}

	public static int CreateGmEntity(CreateGmData data, Action<EntityHandle> callBack)
	{
		PreloadGmComponent preloadCom = ClassManager.Get<PreloadGmComponent>();
		int entityID = GenerateRandomEntityId();
		preloadCom.Priority = LoadPriority.Extra;
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityID, preloadCom);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		preloadCom.Preload(entityID, data, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
			UniTask.Void(async () =>
			{
				if (preloadCom.cancelPreload)
				{
					preloadCom.DelayFree();
					UnpreloadComponent.UnmarkReference(entityID);
				}
				else
				{
					TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.configID);
					AliveData aliveData = ClassManager.Get<AliveData>();
					aliveData.Init(entityID);
					aliveData.SetEntityType(EEntityType.GM);
					aliveData.SetConfigId(data2.id);
					aliveData.SetUnitConfig(data2);
					RelativeTransform transform = ClassManager.Get<RelativeTransform>();
					aliveData.SetTransform(transform);
					AliveHandler handler = ClassManager.Get<AliveHandler>();
					EntityHandle entityHandle = await CreateEntity<GmEntity>(aliveData, handler, preloadCom.PrepareCreateEntityCTS().Token);
					GmEntity obj = entityHandle.entity as GmEntity;
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
					aliveData.SetPosition(data.position);
					aliveData.SetRotation(data.rotation);
					GameObject gameObject = Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
					if (obj == null)
					{
						MJLog.LogError("{0}创建失败！", gameObject.transform.name);
					}
					callBack?.Invoke(entityHandle);
				}
			});
		});
		return entityID;
	}

	public void UpdatePlayers()
	{
	}

	public void LateUpdatePlayers()
	{
	}

	public void ResetPlayers()
	{
		m_players.Clear();
		m_playerDic.Clear();
		m_heros.Clear();
		m_heroDic.Clear();
		m_HeroUUIDDic.Clear();
	}

	public static void CreatePlayer(PlayerData playerData, Action<EntityHandle> callback = null)
	{
		UniTask.Void(async () =>
		{
			playerData.Init(playerData.entityId);
			EntityHandle entityHandle = await CreateEntity<PlayerEntity>(playerData, new PlayerHandler());
			Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
			Singleton<EntityManager>.p_instance.m_players.Add(entityHandle);
			if (Singleton<EntityManager>.p_instance.m_players.Count == 1)
			{
				SetMainPlayer(entityHandle);
			}
			Singleton<EntityManager>.p_instance.m_playerDic.Add(entityHandle.entity.data.entityId, entityHandle);
			callback?.Invoke(entityHandle);
		});
	}

	public static void SetMainPlayer(EntityHandle playerEntity)
	{
		MainPlayer = playerEntity;
	}

	public static List<EntityHandle> GetPlayerList()
	{
		return Singleton<EntityManager>.p_instance.m_players;
	}

	public static EntityHandle GetPlayer(int playerId)
	{
		if (Singleton<EntityManager>.p_instance.m_playerDic.TryGetValue(playerId, out var value))
		{
			return value;
		}
		return null;
	}

	public static void RemovePlayer(int playerId)
	{
		if (Singleton<EntityManager>.p_instance.m_playerDic.TryGetValue(playerId, out var value))
		{
			Singleton<EntityManager>.p_instance.m_players.Remove(value);
			Singleton<EntityManager>.p_instance.m_playerDic.Remove(playerId);
		}
	}

	[Obsolete]
	public static EntityHandle CreateHero()
	{
		UnityEngine.Debug.LogError("CreateHero Obsolete");
		return null;
	}

	[BlackList]
	public static int CreateAvatarHero(int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack, Action cancelCallback = null)
	{
		return InCreateAvatarHero(0uL, configId, position, rotation, championData, avatarData, callBack, cancelCallback);
	}

	public static int CreateAvatarHero(ulong guId, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack, Action cancelCallback = null, bool isPhotoHero = false, int aiId = 0, LoadPriority loadPriority = LoadPriority.High, bool isAIControl = false, int objID = 0)
	{
		return InCreateAvatarHero(guId, configId, position, rotation, championData, avatarData, callBack, cancelCallback, isPhotoHero, aiId, loadPriority, isAIControl, objID);
	}

	private static int InCreateAvatarHero(ulong guId, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack, Action cancelCallback = null, bool isPhotoHero = false, int aiId = 0, LoadPriority loadPriority = LoadPriority.High, bool isAIControl = false, int objID = 0)
	{
		TDHero data;
		try
		{
			data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(configId);
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
		if (data == null)
		{
			UnityEngine.Debug.LogError($"heroConfig is null [{configId}]");
			callBack(null);
			return 0;
		}
		bool isAvatarEntity = avatarData != null;
		PreloadHeroComponent preloadHeroComponent = ClassManager.Get<PreloadHeroComponent>();
		preloadHeroComponent.Priority = loadPriority;
		int num = GenerateRandomEntityId();
		if (championData == null)
		{
			if (guId == 0L)
			{
				if (championData == null)
				{
					championData = HeroHelper.GetChampionData(configId);
				}
			}
			else if (championData == null)
			{
				championData = HeroHelper.GetChampionData(guId);
			}
			if (!isPhotoHero && !championData.isPhantomHero && championData.PlayerID == 0)
			{
				championData.PlayerID = AzurWorld.playerMgr.myPlayerId;
			}
		}
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadHeroComponent);
		InCreateAvatarHeroTask(preloadHeroComponent, num, isAvatarEntity, data, configId, position, rotation, championData, avatarData, callBack, cancelCallback, isPhotoHero, aiId, isAIControl, objID).Forget();
		return num;
	}

	private static async UniTask InCreateAvatarHeroTask(PreloadHeroComponent preloadCom, int entityID, bool isAvatarEntity, TDHero heroConfig, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack, Action cancelCallback = null, bool isPhotoHero = false, int aiId = 0, bool isAIControl = false, int objID = 0)
	{
		_ = Time.realtimeSinceStartup;
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		AvatarController avatarController = null;
		if (isAvatarEntity)
		{
			avatarController = new AvatarController(configId);
			avatarController.LoadModAnimatorController(avatarData);
		}
		try
		{
			await preloadCom.PreLoad(entityID, championData, avatarController, isAvatarEntity, null, token);
		}
		catch (OperationCanceledException)
		{
			cancelCallback?.Invoke();
			throw;
		}
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(championData.serviceID, heroConfig.id));
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		HeroData heroData = ClassManager.Get<HeroData>();
		heroData.Init(entityID);
		heroData.SetChampionData(championData);
		heroData.SetAvatarData(avatarData);
		heroData.SetControllerHash(preloadCom.GetAnimatorHash());
		heroData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		heroData.SetAvatarController(avatarController);
		heroData.SetHeroConfig(heroConfig);
		heroData.SetUnitConfig(data2);
		heroData.SetConfigId(data.unitId);
		heroData.SetConfigName(heroConfig.name.value);
		heroData.SetEntityType(EEntityType.Hero);
		heroData.SetIsAIControl(isAIControl);
		heroData.objID = objID;
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		heroData.SetTransform(transform);
		heroData.SetPlayerNetworkState(championData.playerNetworkState);
		heroData.isPhantomHero = championData.isPhantomHero;
		heroData.createModule = championData.createModule;
		heroData.SetLoadPriority(preloadCom.Priority);
		heroData.isPhotoHero = isPhotoHero;
		heroData.UUID = championData.serviceID;
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(heroData.UUID, out var syncBlock))
		{
			championData.hp = syncBlock.hp;
			championData.sp = syncBlock.sp;
			if (syncBlock.aliveState == AliveStateType.ASTOverHurt)
			{
				TriggerOverHurt(entityID);
				using (new ProfilerScopeName("EntityAliveStateChange"))
				{
					EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < heroData.UUID < (int)syncBlock.aliveState);
				}
			}
		}
		int playerEntityID = AzurWorld.playerMgr.playerDataCenter.GetPlayerData(championData.PlayerID)?.playerEntityId ?? 0;
		HeroPropertyInitInfo initInfo = new HeroPropertyInitInfo
		{
			pos = position.ToVector3(),
			rot = rotation.ToMyQuaternion(),
			configID = configId,
			level = championData.championLv,
			difficulty = 0,
			campType = ECampType.Player,
			guid = championData.guid,
			star = championData.championStar,
			weaponID = ((championData.weaponData != null) ? championData.weaponData.weaponId : 0),
			attrs = null,
			championRank = championData.championRank,
			hp = championData.hp,
			sp = championData.sp,
			accessorySetSkill = new List<int>(),
			weaponSkill = new Dictionary<int, int>(),
			skillLevels = new Dictionary<int, int>(),
			skillSlots = new Dictionary<int, int>(),
			kiBoSkillIds = new List<int>(),
			kiBoSkillLevels = new List<int>(),
			kiBoSkillSlots = new List<int>(),
			popperPartySkillIds = new Dictionary<int, int>(),
			animatorConfig = championData.championAnimatorConfig,
			playerEntityID = playerEntityID,
			isAiControl = championData.isAiControl,
			aiId = championData.aiId
		};
		if (!AzurWorld.popperPartyMgr.IsInPopperPary())
		{
			if (championData.skillLevel != null)
			{
				foreach (InjectData.SkillInfo item in championData.skillLevel)
				{
					if (item.type == 0)
					{
						if (initInfo.skillLevels.ContainsKey(item.skillId))
						{
							initInfo.skillLevels.set_Item(item.skillId, item.level);
							initInfo.skillSlots.set_Item(item.skillId, item.skillSlot);
						}
						else
						{
							initInfo.skillLevels.Add(item.skillId, item.level);
							initInfo.skillSlots.Add(item.skillId, item.skillSlot);
						}
					}
				}
			}
			if (championData.kiBoSkillLevel != null)
			{
				foreach (InjectData.SkillInfo item2 in championData.kiBoSkillLevel)
				{
					initInfo.kiBoSkillIds.Add(item2.skillId);
					initInfo.kiBoSkillLevels.Add(item2.level);
					initInfo.kiBoSkillSlots.Add(item2.skillSlot);
				}
			}
			if (championData.ornamentSkills != null)
			{
				foreach (int ornamentSkill in championData.ornamentSkills)
				{
					initInfo.accessorySetSkill.Add(ornamentSkill);
				}
			}
		}
		if (championData.weaponData != null)
		{
			foreach (KeyValuePair<int, int> weaponSkill in championData.weaponData.weaponSkills)
			{
				initInfo.weaponSkill.Add(weaponSkill.Key, weaponSkill.Value);
			}
		}
		if (championData.attrs != null && championData.attrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo attr in championData.attrs)
			{
				dictionary.Add(attr.id, attr);
			}
			initInfo.attrs = dictionary;
		}
		else
		{
			initInfo.attrs = new Dictionary<int, AttrInfo>();
		}
		DataPropertyUtility.InitHeroData(heroData, initInfo);
		try
		{
			bool preloadSkillCreated = false;
			preloadCom.childPreload = PreloadSkillComponent.Create(heroData, () =>
			{
				preloadSkillCreated = true;
			});
			if (!preloadSkillCreated)
			{
				await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
			}
		}
		catch (OperationCanceledException)
		{
			ClassManager.Free(heroData);
			cancelCallback?.Invoke();
			throw;
		}
		if (SkillUtility.GameModeSkillPreloader.HasGameModeSkillToPreload)
		{
			try
			{
				await SkillUtility.GameModeSkillPreloader.PreloadCurrentGameModeSkills(EEntityType.Hero, heroData.entityId, heroData.controllerHash, preloadSkillAnimation: true, preloadCom, token);
			}
			catch (OperationCanceledException)
			{
				ClassManager.Free(heroData);
				cancelCallback?.Invoke();
				throw;
			}
		}
		HeroHandler handler = ClassManager.Get<HeroHandler>();
		EntityHandle entityHandle;
		try
		{
			entityHandle = await CreateEntity<HeroEntity>(heroData, handler, token);
		}
		catch (OperationCanceledException)
		{
			cancelCallback?.Invoke();
			throw;
		}
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		heroData.SetPosition(initInfo.pos);
		heroData.SetRotation(initInfo.rot);
		heroData.PlayerUUID = championData.PlayerID;
		if (!heroData.isClientOnly)
		{
			Singleton<EntityManager>.p_instance.m_HeroUUIDDic.set_Item(heroData.UUID, entityHandle);
		}
		Singleton<EntityManager>.p_instance.m_heros.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_heroDic.Add(heroData.entityId, entityHandle);
		if (!initInfo.pos.IsZero())
		{
			entityHandle.GetEntity<AliveEntity>().SetPosition(initInfo.pos);
		}
		if (Macro.IsBattleSimulator)
		{
			entityHandle.entity.Transmit(ETransmitType.EntityInitDone, null);
		}
		callBack?.Invoke(entityHandle);
	}

	[Obsolete]
	private static int InCreateAvatarHero_Obsolete(ulong guId, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack)
	{
		TDHero heroConfig;
		try
		{
			heroConfig = TDBaseTable<TDHeroTable, TDHero, int>.GetData(configId);
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
		if (heroConfig == null)
		{
			UnityEngine.Debug.LogError("heroConfig is null");
			callBack(null);
			return 0;
		}
		bool flag = avatarData != null;
		PreloadHeroComponent preloadCom = ClassManager.Get<PreloadHeroComponent>();
		int entityID = GenerateRandomEntityId();
		_ = Time.realtimeSinceStartup;
		if (championData == null)
		{
			if (guId == 0L)
			{
				if (championData == null)
				{
					championData = HeroHelper.GetChampionData(configId);
				}
			}
			else if (championData == null)
			{
				championData = HeroHelper.GetChampionData(guId);
			}
			if (!championData.isPhantomHero && championData.PlayerID == 0)
			{
				championData.PlayerID = AzurWorld.playerMgr.myPlayerId;
			}
		}
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityID, preloadCom);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		AvatarController avatarController = null;
		if (flag)
		{
			avatarController = new AvatarController(configId);
			avatarController.LoadModAnimatorController(avatarData);
		}
		preloadCom.PreLoad(entityID, championData, avatarController, flag, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
			if (preloadCom.cancelPreload)
			{
				preloadCom.DelayFree();
				UnpreloadComponent.UnmarkReference(entityID);
			}
			else
			{
				TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(championData.serviceID, heroConfig.id));
				TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
				HeroData heroData = ClassManager.Get<HeroData>();
				heroData.Init(entityID);
				heroData.SetChampionData(championData);
				heroData.SetAvatarData(avatarData);
				heroData.SetControllerHash(preloadCom.GetAnimatorHash());
				heroData.SetHeroConfig(heroConfig);
				heroData.SetUnitConfig(data2);
				heroData.SetConfigId(data.unitId);
				heroData.SetConfigName(heroConfig.name.value);
				heroData.SetEntityType(EEntityType.Hero);
				RelativeTransform transform = ClassManager.Get<RelativeTransform>();
				heroData.SetTransform(transform);
				heroData.SetPlayerNetworkState(championData.playerNetworkState);
				heroData.UUID = championData.serviceID;
				if (AzurWorld.service.entity.TryGetEntitySyncBlock(heroData.UUID, out var syncBlock))
				{
					championData.hp = syncBlock.hp;
					championData.sp = syncBlock.sp;
				}
				int playerEntityID = AzurWorld.playerMgr.playerDataCenter.GetPlayerData(championData.PlayerID)?.playerEntityId ?? 0;
				HeroPropertyInitInfo initInfo = new HeroPropertyInitInfo
				{
					pos = position.ToVector3(),
					rot = rotation.ToMyQuaternion(),
					configID = configId,
					level = championData.championLv,
					difficulty = 0,
					campType = ECampType.Player,
					guid = championData.guid,
					star = championData.championStar,
					weaponID = ((championData.weaponData != null) ? championData.weaponData.weaponId : 0),
					attrs = null,
					championRank = championData.championRank,
					hp = championData.hp,
					sp = championData.sp,
					accessorySetSkill = new List<int>(),
					weaponSkill = new Dictionary<int, int>(),
					skillLevels = new Dictionary<int, int>(),
					skillSlots = new Dictionary<int, int>(),
					kiBoSkillIds = new List<int>(),
					kiBoSkillLevels = new List<int>(),
					kiBoSkillSlots = new List<int>(),
					animatorConfig = championData.championAnimatorConfig,
					playerEntityID = playerEntityID
				};
				if (championData.skillLevel != null)
				{
					foreach (InjectData.SkillInfo item in championData.skillLevel)
					{
						if (item.type == 0)
						{
							if (initInfo.skillLevels.ContainsKey(item.skillId))
							{
								initInfo.skillLevels.set_Item(item.skillId, item.level);
								initInfo.skillSlots.set_Item(item.skillId, item.skillSlot);
							}
							else
							{
								initInfo.skillLevels.Add(item.skillId, item.level);
								initInfo.skillSlots.Add(item.skillId, item.skillSlot);
							}
						}
					}
				}
				if (championData.kiBoSkillLevel != null)
				{
					foreach (InjectData.SkillInfo item2 in championData.kiBoSkillLevel)
					{
						initInfo.kiBoSkillIds.Add(item2.skillId);
						initInfo.kiBoSkillLevels.Add(item2.level);
						initInfo.kiBoSkillSlots.Add(item2.skillSlot);
					}
				}
				if (championData.ornamentSkills != null)
				{
					foreach (int ornamentSkill in championData.ornamentSkills)
					{
						initInfo.accessorySetSkill.Add(ornamentSkill);
					}
				}
				if (championData.weaponData != null)
				{
					foreach (KeyValuePair<int, int> weaponSkill in championData.weaponData.weaponSkills)
					{
						initInfo.weaponSkill.Add(weaponSkill.Key, weaponSkill.Value);
					}
				}
				if (championData.attrs != null && championData.attrs.Count > 0)
				{
					Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
					foreach (AttrInfo attr in championData.attrs)
					{
						dictionary.Add(attr.id, attr);
					}
					initInfo.attrs = dictionary;
				}
				DataPropertyUtility.InitHeroData(heroData, initInfo);
				preloadCom.childPreload = PreloadSkillComponent.Create(heroData, () =>
				{
					UniTask.Void(async () =>
					{
						if (preloadCom.cancelPreload)
						{
							preloadCom.DelayFree();
							UnpreloadComponent.UnmarkReference(entityID);
							ClassManager.Free(heroData);
						}
						else
						{
							HeroHandler handler = ClassManager.Get<HeroHandler>();
							EntityHandle entityHandle = await CreateEntity<HeroEntity>(heroData, handler, preloadCom.PrepareCreateEntityCTS().Token);
							Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
							Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
							heroData.SetPosition(initInfo.pos);
							heroData.SetRotation(initInfo.rot);
							heroData.PlayerUUID = championData.PlayerID;
							if (!heroData.isClientOnly)
							{
								Singleton<EntityManager>.p_instance.m_HeroUUIDDic.set_Item(heroData.UUID, entityHandle);
							}
							Singleton<EntityManager>.p_instance.m_heros.Add(entityHandle);
							Singleton<EntityManager>.p_instance.m_heroDic.Add(heroData.entityId, entityHandle);
							if (!initInfo.pos.IsZero())
							{
								entityHandle.GetEntity<AliveEntity>().SetSafePosition(initInfo.pos, EPlayerTeleportPolicy.LoginOrReconnect);
							}
							callBack?.Invoke(entityHandle);
						}
					});
				});
			}
		});
		return entityID;
	}

	public static EntityHandle GetHero(int heroEntityId)
	{
		if (Singleton<EntityManager>.p_instance.m_heroDic.TryGetValue(heroEntityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetHeroByConfigId(int configId)
	{
		foreach (EntityHandle hero in Singleton<EntityManager>.p_instance.m_heros)
		{
			if (hero.entity.data.configId == configId)
			{
				return hero;
			}
		}
		return null;
	}

	public static void HeroMoveCommand(float _x, float _y, float _z, float _angle, int _areaID, int _state)
	{
		EntityHandle controllingHeroEntity = ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
			if (entity != null && entity.data != null)
			{
				ServiceProxy.Instance.Get<MoveService>().EntityMove(new Vector3(_x, _y, _z), _areaID, _angle, entity.data.UUID, (uint)_state);
			}
		}
	}

	public static EntityHandle GetPlayerByUUID(ulong _uuid)
	{
		foreach (EntityHandle player in Singleton<EntityManager>.p_instance.m_players)
		{
			if (player.GetEntity<AliveEntity>().data.UUID == _uuid)
			{
				return player;
			}
		}
		return null;
	}

	public static EntityHandle GetAliveEntityByUUID(ulong _uuid)
	{
		EntityHandle value = null;
		if (_uuid == 0L)
		{
			return null;
		}
		if (Singleton<EntityManager>.p_instance.m_EntityUUIDDic.TryGetValue(_uuid, out value))
		{
			return value;
		}
		value = GetHeroByUUID(_uuid);
		if (value != null)
		{
			return value;
		}
		value = GetPlayerByUUID(_uuid);
		if (value != null)
		{
			return value;
		}
		value = GetMonsterByUUID(_uuid);
		if (value != null)
		{
			return value;
		}
		value = GetControllableByUUID(_uuid);
		if (value != null)
		{
			return value;
		}
		value = GetPetByUUID(_uuid);
		if (value != null)
		{
			return value;
		}
		return GetRemoteBulletEntity(_uuid);
	}

	public static EntityHandle GetAliveEntityByUUIDFast(ulong uuid)
	{
		if (uuid == 0L)
		{
			return null;
		}
		if (Singleton<EntityManager>.p_instance.m_EntityUUIDDic.TryGetValue(uuid, out var value))
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetHeroByUUID(ulong _uuid)
	{
		if (Singleton<EntityManager>.p_instance.m_HeroUUIDDic.TryGetValue(_uuid, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<EntityHandle> GetAllHeroes()
	{
		return Singleton<EntityManager>.p_instance.m_heros;
	}

	public static List<EntityHandle> GetAllLocalHeroes()
	{
		List<EntityHandle> list = new List<EntityHandle>();
		int count = Singleton<EntityManager>.p_instance.m_heros.Count;
		for (int i = 0; i < count; i++)
		{
			if (Singleton<EntityManager>.p_instance.m_heros.get_Item(i).GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
			{
				list.Add(Singleton<EntityManager>.p_instance.m_heros.get_Item(i));
			}
		}
		return list;
	}

	public static List<EntityHandle> GetAllLocalHeroesPooled()
	{
		List<EntityHandle> list = AzurCollectionPool<List<EntityHandle>, EntityHandle>.Get();
		int count = Singleton<EntityManager>.p_instance.m_heros.Count;
		for (int i = 0; i < count; i++)
		{
			if (Singleton<EntityManager>.p_instance.m_heros.get_Item(i).GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
			{
				list.Add(Singleton<EntityManager>.p_instance.m_heros.get_Item(i));
			}
		}
		return list;
	}

	public static List<EntityHandle> GetAllLocalPets()
	{
		List<EntityHandle> list = new List<EntityHandle>();
		List<EntityHandle> allPets = GetAllPets();
		int count = allPets.Count;
		for (int i = 0; i < count; i++)
		{
			if (allPets.get_Item(i).GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
			{
				list.Add(allPets.get_Item(i));
			}
		}
		return list;
	}

	public static List<EntityHandle> GetAllLocalPetsPooled()
	{
		List<EntityHandle> list = AzurCollectionPool<List<EntityHandle>, EntityHandle>.Get();
		List<EntityHandle> allPets = GetAllPets();
		int count = allPets.Count;
		for (int i = 0; i < count; i++)
		{
			if (allPets.get_Item(i).GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
			{
				list.Add(allPets.get_Item(i));
			}
		}
		return list;
	}

	public static List<EntityHandle> GetAliveHeros()
	{
		Singleton<EntityManager>.p_instance.m_TempAliveHeros.Clear();
		int count = Singleton<EntityManager>.p_instance.m_heros.Count;
		for (int i = 0; i < count; i++)
		{
			if (Singleton<EntityManager>.p_instance.m_heros.get_Item(i).GetEntity<AliveEntity>().data.aliveState == EEntityAliveState.Alive)
			{
				Singleton<EntityManager>.p_instance.m_TempAliveHeros.Add(Singleton<EntityManager>.p_instance.m_heros.get_Item(i));
			}
		}
		return Singleton<EntityManager>.p_instance.m_TempAliveHeros;
	}

	public static List<EntityHandle> GetAliveHeroesOffField()
	{
		Singleton<EntityManager>.p_instance.m_HeroesOffField.Clear();
		List<ulong> curTeamValidHeroes = AzurWorld.formationMgr.GetCurTeamValidHeroes(AzurWorld.formationMgr.GetCurFormationType());
		int count = Singleton<EntityManager>.p_instance.m_heros.Count;
		for (int i = 0; i < count; i++)
		{
			AliveEntity aliveEntity = Singleton<EntityManager>.p_instance.m_heros.get_Item(i)?.GetEntity<AliveEntity>();
			if (aliveEntity != null && ControllingHeroEntity != null && ControllingHeroEntity.GetEntity<AliveEntity>().data.entityId != aliveEntity.data.entityId && aliveEntity.data.aliveState == EEntityAliveState.Alive && aliveEntity.data.isMainControl && curTeamValidHeroes.Contains(aliveEntity.data.UUID))
			{
				Singleton<EntityManager>.p_instance.m_HeroesOffField.Add(Singleton<EntityManager>.p_instance.m_heros.get_Item(i));
			}
		}
		return Singleton<EntityManager>.p_instance.m_HeroesOffField;
	}

	public static bool IsControlEntity(int entityID)
	{
		if (ControllingEntity == null || !ControllingEntity.IsValid())
		{
			return false;
		}
		return ControllingEntity.entity.data.entityId == entityID;
	}

	public static bool IsAliveHero(int entityId)
	{
		EntityHandle hero = GetHero(entityId);
		if (hero == null || !hero.IsValid())
		{
			return false;
		}
		return hero.GetEntity<AliveEntity>().isAlive;
	}

	public static int CreateHomePetEntity(CreateHomePetData createData, Action<EntityHandle> callBack)
	{
		return CreateHomePetEntity(createData, callBack, Vector3.one, Vector3.one);
	}

	public static void CreateHomePetEntity(out int entityID, CreateHomePetData createData, Action<EntityHandle> callBack, Vector3 birthPos, Vector3 birthRot)
	{
		PreloadHomePetComponent preloadHomePetComponent = ClassManager.Get<PreloadHomePetComponent>();
		entityID = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityID, preloadHomePetComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		CreateHomePetEntityTask(preloadHomePetComponent, entityID, createData, callBack, birthPos, birthRot);
	}

	public static int CreateHomePetEntity(CreateHomePetData createData, Action<EntityHandle> callBack, Vector3 birthPos, Vector3 birthRot)
	{
		PreloadHomePetComponent preloadHomePetComponent = ClassManager.Get<PreloadHomePetComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadHomePetComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateHomePetEntityTask(preloadHomePetComponent, num, createData, callBack, birthPos, birthRot);
		return num;
	}

	private static async UniTask CreateHomePetEntityTask(PreloadHomePetComponent preloadCom, int entityID, CreateHomePetData createData, Action<EntityHandle> callBack, Vector3 birthPos, Vector3 birthRot)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, createData, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(createData.configID);
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		HomePetData homePetData = ClassManager.Get<HomePetData>();
		homePetData.birthPos = birthPos;
		homePetData.birthRot = birthRot;
		homePetData.Init(entityID);
		homePetData.SetEntityType(EEntityType.HomePet);
		homePetData.SetConfigId(createData.configID);
		homePetData.SetControllerHash(preloadCom.GetAnimatorHash());
		homePetData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		homePetData.SetPetConfig(data);
		homePetData.SetUnitConfig(data2);
		homePetData.SetCampType(ECampType.Player);
		homePetData.SetCollisionType(65536);
		homePetData.SetCreateHomePetData(createData);
		homePetData.banishProperty.SetCanBeSelected(b: false);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		homePetData.SetTransform(transform);
		int key = 5001001;
		TDTemplateValue data3 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId).baseAttributeId);
		TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(key).baseAttribute);
		Dictionary<int, AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(data3, data4);
		homePetData.SetAllBasePropertyValue(baseAttritube);
		TDPetHomeTalent data5 = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(createData.configID);
		if (data5 != null)
		{
			DataPropertyUtility.InitBaseBackupSkillData(data5.GetHomeSkillList().Values.ToList(), null, homePetData.skillProperty);
			DataPropertyUtility.InitBaseBackupSkillData(data5.GetHomeNormalSkillList().Values.ToList(), null, homePetData.skillProperty);
		}
		DataConst.tempListInt.Clear();
		DataConst.tempListInt.Add(TDGameTable.QueryInt(ConstType.HOME_PET_STRIKE_SKILL));
		DataPropertyUtility.InitBaseBackupSkillData(DataConst.tempListInt, null, homePetData.skillProperty);
		DataPropertyUtility.InitBaseBackupSkillData(TDGameTable.QueryList(ConstType.HOME_PET_REST_SKILL).ToList(), null, homePetData.skillProperty);
		bool preloadCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(homePetData, () =>
		{
			preloadCreated = true;
		});
		if (!preloadCreated)
		{
			await UniTask.WaitUntil(() => preloadCreated, PlayerLoopTiming.Update, token);
		}
		PetHandler handler = ClassManager.Get<PetHandler>();
		EntityHandle entityHandle = await CreateEntity<HomePetEntity>(homePetData, handler, token);
		HomePetEntity homePetEntity = entityHandle.entity as HomePetEntity;
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		Singleton<EntityManager>.p_instance.m_homePetIdDic.Add(homePetEntity.data.entityId, entityHandle);
		callBack?.Invoke(entityHandle);
	}

	public static EntityHandle GetHomePetEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance.m_homePetIdDic.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<EntityHandle> GetHomePetList()
	{
		return null;
	}

	public static void CreateHomeShowPetEntity(out int entityID, CreateHomePetData createData, Action<EntityHandle> callBack)
	{
		PreloadHomeShowPetComponent preloadHomeShowPetComponent = ClassManager.Get<PreloadHomeShowPetComponent>();
		entityID = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityID, preloadHomeShowPetComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		CreateHomeShowPetEntityTask(preloadHomeShowPetComponent, entityID, createData, callBack);
	}

	private static async UniTask CreateHomeShowPetEntityTask(PreloadHomeShowPetComponent preloadCom, int entityID, CreateHomePetData createData, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, createData, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(createData.configID);
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		HomeShowPetData homeShowPetData = ClassManager.Get<HomeShowPetData>();
		homeShowPetData.Init(entityID);
		homeShowPetData.SetEntityType(EEntityType.HomeShowPet);
		homeShowPetData.SetConfigId(createData.configID);
		homeShowPetData.SetControllerHash(preloadCom.GetAnimatorHash());
		homeShowPetData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		homeShowPetData.SetUnitConfig(data2);
		homeShowPetData.SetCampType(ECampType.Player);
		homeShowPetData.SetCollisionType(65536);
		homeShowPetData.SetCreateHomeShowPetData(createData);
		homeShowPetData.banishProperty.SetCanBeSelected(b: false);
		homeShowPetData.SetTransform(ClassManager.Get<RelativeTransform>());
		int key = 5001001;
		TDTemplateValue data3 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId).baseAttributeId);
		TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(key).baseAttribute);
		Dictionary<int, AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(data3, data4);
		homeShowPetData.SetAllBasePropertyValue(baseAttritube);
		bool preloadCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(homeShowPetData, () =>
		{
			preloadCreated = true;
		});
		if (!preloadCreated)
		{
			await UniTask.WaitUntil(() => preloadCreated, PlayerLoopTiming.Update, token);
		}
		PetHandler handler = ClassManager.Get<PetHandler>();
		EntityHandle entityHandle = await CreateEntity<HomeShowPetEntity>(homeShowPetData, handler, token);
		HomeShowPetEntity homeShowPetEntity = entityHandle.entity as HomeShowPetEntity;
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		Singleton<EntityManager>.p_instance.m_homePetIdDic.Add(homeShowPetEntity.data.entityId, entityHandle);
		callBack?.Invoke(entityHandle);
	}

	public static bool IsPreIndependent(ulong battleIndex)
	{
		return Singleton<EntityManager>.p_instance.m_preIndependents.ContainsKey(battleIndex);
	}

	public static void RemovePreIndependent(ulong battleIndex)
	{
		if (Singleton<EntityManager>.p_instance.m_preIndependents.ContainsKey(battleIndex))
		{
			Singleton<EntityManager>.p_instance.m_preIndependents.Remove(battleIndex);
		}
	}

	[BlackList]
	public static void CreateIndependentSkill(EntityHandle owner, int skillId, int independentSkillGroup, int startFrame, Action<EntityHandle> callBack, CustomBattleVerifyInfo verifyInfo, EntityHandle target = null)
	{
		try
		{
			ulong uUID = owner.GetEntity<AliveEntity>().data.UUID;
			ulong uuid = ServiceProxy.Instance.Get<SummonService>().GenClientSummonerUid();
			IndependentInfo summonInfo = new IndependentInfo
			{
				bornPos = owner.GetEntity<AliveEntity>().transform.position,
				skillId = skillId,
				configId = 0,
				rotation = owner.GetEntity<AliveEntity>().transform.rotation,
				skillTrackId = independentSkillGroup,
				startFrame = startFrame,
				verifyInfo = verifyInfo
			};
			ulong uUID2 = owner.GetEntity<AliveEntity>().data.UUID;
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSummonInfo(skillId, verifyInfo);
			ServiceProxy.Instance.Get<SummonService>().SendCreateIndependent(uUID2, uuid, uUID, summonInfo);
			UniTask.Void(async () =>
			{
				AliveData independentData = ClassManager.Get<AliveData>();
				independentData.Init(GenerateRandomEntityId());
				independentData.SetAliveState(EEntityAliveState.Alive);
				independentData.UUID = uuid;
				Singleton<EntityManager>.p_instance.m_preIndependents.Add(verifyInfo.battleIndex, independentData.UUID);
				DataPropertyUtility.InitIndependentData(independentData, owner.GetEntity<AliveEntity>().data, skillId);
				independentData.skillProperty.IndependentGroup = independentSkillGroup;
				RelativeTransform transform = ClassManager.Get<RelativeTransform>();
				independentData.SetTransform(transform);
				AliveHandler handler = ClassManager.Get<AliveHandler>();
				independentData.skillProperty.targetFrame = startFrame;
				EntityHandle entityHandle = await CreateEntity<IndependentEntity>(independentData, handler);
				IndependentEntity obj = entityHandle.entity as IndependentEntity;
				independentData.SetPosition(owner.entity.transform.position);
				independentData.SetRotation(owner.entity.transform.rotation);
				independentData.SetLockTarget(target);
				obj.data.SetOwner(owner);
				obj.data.SetOwnSkillId(skillId);
				obj.data.summonProperty.SetOwner(owner);
				obj.data.summonProperty.SetDieWithOwner(die: false);
				obj.data.SetLockTarget(owner.GetEntity<AliveEntity>().data.lockTarget);
				obj.SetCustomBattleVerifyInfo(summonInfo.verifyInfo);
				callBack?.Invoke(entityHandle);
			});
		}
		catch (Exception exception)
		{
			LogManager.LogError("Independent初始化失败，错误原因见下条");
			UnityEngine.Debug.LogException(exception);
		}
	}

	[BlackList]
	public static void CreateRemoteIndependentSkill(ulong ownerUid, Protocal.Cs.SummonInfo summonInfo)
	{
		try
		{
			summonInfo.Retain();
			UniTask.Void(async () =>
			{
				EntityHandle owner = GetAliveEntityByUUIDFast(ownerUid);
				if (owner == null)
				{
					summonInfo.Release();
				}
				else
				{
					AliveData independentData = ClassManager.Get<AliveData>();
					independentData.Init(GenerateRandomEntityId());
					independentData.SetAliveState(EEntityAliveState.Alive);
					independentData.UUID = summonInfo.unitId;
					DataPropertyUtility.InitIndependentData(independentData, owner.GetEntity<AliveEntity>().data, (int)summonInfo.skillId);
					independentData.skillProperty.IndependentGroup = (int)summonInfo.skillTrackId;
					RelativeTransform transform = ClassManager.Get<RelativeTransform>();
					independentData.SetTransform(transform);
					independentData.SetPlayerNetworkState(EPlayerNetworkState.RemoteControlled);
					AliveHandler handler = ClassManager.Get<AliveHandler>();
					independentData.skillProperty.targetFrame = (int)summonInfo.skillStartFrame;
					IndependentEntity obj = (await CreateEntity<IndependentEntity>(independentData, handler)).entity as IndependentEntity;
					independentData.SetPosition(owner.GetEntity<AliveEntity>().transform.position);
					independentData.SetRotation(owner.GetEntity<AliveEntity>().transform.rotation);
					obj.data.SetOwner(owner);
					obj.data.skillSyncInfo.SetSkillState(ESkillStateType.InSkill);
					obj.data.SetOwnSkillId((int)summonInfo.skillId);
					obj.data.summonProperty.SetOwner(owner);
					obj.data.summonProperty.SetDieWithOwner(die: false);
					obj.data.SetLockTarget(owner.GetEntity<AliveEntity>().data.lockTarget);
					summonInfo.Release();
				}
			});
		}
		catch (Exception exception)
		{
			LogManager.LogError("远程脱手技能初始化失败，错误原因见下条");
			UnityEngine.Debug.LogException(exception);
		}
	}

	[BlackList]
	public static EntityHandle GetOwnerIndependent(int ownerId)
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (entity is IndependentEntity independentEntity && entity.IsValid())
			{
				EntityHandle owner = independentEntity.data.owner;
				if (owner != null && owner.entity?.data?.entityId == ownerId)
				{
					return allEntity;
				}
			}
		}
		return null;
	}

	public void UpdateItems()
	{
	}

	public static List<EntityHandle> GetAllItems()
	{
		return Singleton<EntityManager>.p_instance.m_itemList;
	}

	public void LateUpdateItems()
	{
	}

	public void ResetItems()
	{
		m_itemList.Clear();
		m_itemDic.Clear();
		m_itemPreloadFinish.Clear();
	}

	[BlackList]
	public static int CreateGenericEntity(Action<EntityHandle> callBack = null)
	{
		int entityId = GenerateRandomEntityId();
		UniTask.Void(async () =>
		{
			AliveHandler handler = ClassManager.Get<AliveHandler>();
			GenericData baseData = ClassManager.Get<GenericData>();
			baseData.Init(entityId);
			baseData.SetEntityType(EEntityType.None);
			EntityHandle entityHandle = await CreateEntity<GenericEntity>(baseData, handler);
			_ = entityHandle.entity;
			baseData.SetPosition(Vector3.zero);
			baseData.SetRotation(quaternion.identity);
			callBack?.Invoke(entityHandle);
		});
		return entityId;
	}

	public static int CreateItem(CreateItemData createItemData, Action<EntityHandle> callBack = null, Action<ItemData> OnItemDataComplete = null)
	{
		PreloadItemComponent preloadItemComponent = ClassManager.Get<PreloadItemComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadItemComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateItem(preloadItemComponent, num, createItemData, callBack, OnItemDataComplete).Forget();
		return num;
	}

	private static async UniTask CreateItem(PreloadItemComponent preloadCom, int entityId, CreateItemData data, Action<EntityHandle> callBack = null, Action<ItemData> OnItemDataComplete = null)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.PreloadItem(entityId, data.configID, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityId);
		TDBattlefieldItem itemConfig = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(data.configID);
		ItemData itemData = ClassManager.Get<ItemData>();
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		itemData.SetTransform(transform);
		DataPropertyUtility.InitItemData(itemData, entityId, new ItemPropertyInitInfo
		{
			owner = data.owner,
			pos = data.position,
			rot = data.rotation,
			configID = data.configID,
			CampType = data.campType,
			configName = itemConfig.displayName.value,
			itemLevel = Mathf.Max(1, data.level),
			skillLevel = data.skillLevel
		});
		itemData.SetPlayerNetworkState(data.networkState);
		itemData.SetControllerHash(preloadCom.controllerHash);
		itemData.SetEntityType(EEntityType.Item);
		itemData.SetConfigName(itemConfig.displayName.value);
		itemData.SetConfigId(data.configID);
		itemData.itemConfig = itemConfig;
		itemData.elementProperty.SetElementType(itemConfig.element);
		itemData.SetCampType(data.campType);
		itemData.SetCollisionType(itemConfig.collisionType);
		itemData.graphPath = itemConfig.path.SafeGetDataSlient(0);
		itemData.SetCanBeCollisionChecked(itemConfig.lockCheck);
		itemData.banishProperty.SetCanBeSelected(itemConfig.aiLockCheck);
		itemData.damageRecordProperty.SetRisingDamageText(itemConfig.risingDamageText);
		itemData.damageRecordProperty.SetIndependenceRisingDamageText(itemConfig.independenceRisingDamageText);
		Singleton<EntityManager>.p_instance.m_tempAttrs.Clear();
		if (data.injectAttrs != null && data.injectAttrs.Count > 0)
		{
			for (int i = 0; i < data.injectAttrs.Count; i++)
			{
				if (Singleton<EntityManager>.p_instance.m_tempAttrs.ContainsKey(data.injectAttrs.get_Item(i).id))
				{
					Singleton<EntityManager>.p_instance.m_tempAttrs.set_Item(data.injectAttrs.get_Item(i).id, data.injectAttrs.get_Item(i));
				}
				else
				{
					Singleton<EntityManager>.p_instance.m_tempAttrs.Add(data.injectAttrs.get_Item(i).id, data.injectAttrs.get_Item(i));
				}
			}
			itemData.SetAllBasePropertyValue(Singleton<EntityManager>.p_instance.m_tempAttrs);
		}
		OnItemDataComplete?.Invoke(itemData);
		bool preloadSkillCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(itemData, () =>
		{
			preloadSkillCreated = true;
		});
		if (!preloadSkillCreated)
		{
			await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
		}
		ItemHandler handler = ClassManager.Get<ItemHandler>();
		EntityHandle entityHandle = await GenerateItemEntityHandle(itemData, handler);
		ItemEntity entity = entityHandle.GetEntity<ItemEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		itemData.SetPosition(data.position);
		itemData.SetRotation(data.rotation);
		Singleton<EntityManager>.p_instance.m_itemDic.Add(entity.data.entityId, entityHandle);
		Singleton<EntityManager>.p_instance.m_itemList.Add(entityHandle);
		Collider componentInChildren = itemData.transform.gameObject.GetComponentInChildren<Collider>();
		if (componentInChildren != null && (itemConfig.barrier || componentInChildren is MeshCollider))
		{
			componentInChildren.isTrigger = !itemConfig.barrier;
		}
		callBack?.Invoke(entityHandle);
	}

	[Obsolete]
	private static PreloadSkillComponent ReallyCreateItem(CreateItemData createItemData, int entityId, Action<EntityHandle> callBack = null, Action<ItemData> OnItemDataComplete = null)
	{
		TDBattlefieldItem itemConfig = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(createItemData.configID);
		PreloadSkillComponent result = null;
		try
		{
			ItemData itemData = ClassManager.Get<ItemData>();
			RelativeTransform transform = ClassManager.Get<RelativeTransform>();
			itemData.SetTransform(transform);
			DataPropertyUtility.InitItemData(itemData, entityId, new ItemPropertyInitInfo
			{
				owner = createItemData.owner,
				pos = createItemData.position,
				rot = createItemData.rotation,
				configID = createItemData.configID,
				CampType = createItemData.campType,
				configName = itemConfig.displayName.value,
				itemLevel = Mathf.Max(1, createItemData.level),
				skillLevel = createItemData.skillLevel
			});
			itemData.SetPlayerNetworkState(createItemData.networkState);
			itemData.SetEntityType(EEntityType.Item);
			itemData.SetConfigName(itemConfig.displayName.value);
			itemData.SetConfigId(createItemData.configID);
			itemData.itemConfig = itemConfig;
			itemData.elementProperty.SetElementType(itemConfig.element);
			itemData.SetCampType(createItemData.campType);
			itemData.SetCollisionType(itemConfig.collisionType);
			itemData.graphPath = itemConfig.path.SafeGetDataSlient(0);
			itemData.SetCanBeCollisionChecked(itemConfig.lockCheck);
			itemData.banishProperty.SetCanBeSelected(itemConfig.aiLockCheck);
			itemData.damageRecordProperty.SetRisingDamageText(itemConfig.risingDamageText);
			itemData.damageRecordProperty.SetIndependenceRisingDamageText(itemConfig.independenceRisingDamageText);
			Singleton<EntityManager>.p_instance.m_tempAttrs.Clear();
			if (createItemData.injectAttrs != null && createItemData.injectAttrs.Count > 0)
			{
				for (int i = 0; i < createItemData.injectAttrs.Count; i++)
				{
					if (Singleton<EntityManager>.p_instance.m_tempAttrs.ContainsKey(createItemData.injectAttrs.get_Item(i).id))
					{
						Singleton<EntityManager>.p_instance.m_tempAttrs.set_Item(createItemData.injectAttrs.get_Item(i).id, createItemData.injectAttrs.get_Item(i));
					}
					else
					{
						Singleton<EntityManager>.p_instance.m_tempAttrs.Add(createItemData.injectAttrs.get_Item(i).id, createItemData.injectAttrs.get_Item(i));
					}
				}
				itemData.SetAllBasePropertyValue(Singleton<EntityManager>.p_instance.m_tempAttrs);
			}
			OnItemDataComplete?.Invoke(itemData);
			result = PreloadSkillComponent.Create(itemData, () =>
			{
				UniTask.Void(async () =>
				{
					ItemHandler handler = ClassManager.Get<ItemHandler>();
					EntityHandle entityHandle = await CreateEntity<ItemEntity>(itemData, handler);
					ItemEntity itemEntity = entityHandle.entity as ItemEntity;
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
					Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
					itemData.SetPosition(createItemData.position);
					itemData.SetRotation(createItemData.rotation);
					Singleton<EntityManager>.p_instance.m_itemDic.Add(itemEntity.data.entityId, entityHandle);
					Singleton<EntityManager>.p_instance.m_itemList.Add(entityHandle);
					Collider componentInChildren = itemData.transform.gameObject.GetComponentInChildren<Collider>();
					if (componentInChildren != null && (itemConfig.barrier || !(componentInChildren is MeshCollider)))
					{
						componentInChildren.isTrigger = !itemConfig.barrier;
					}
					callBack?.Invoke(entityHandle);
				});
			});
		}
		catch (Exception ex)
		{
			LogManager.LogError($"Item [{itemConfig.id}]-[{itemConfig.displayName.value}] 初始化失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
		return result;
	}

	[Obsolete]
	public static EntityHandle CreateItemDirectly(ItemPropertyInitInfo info)
	{
		UnityEngine.Debug.LogError("CreateItemDirectly Obsolete");
		return null;
	}

	public static void HideOwnerItemEntity(int ownerId, bool hide)
	{
		foreach (EntityHandle allEntity in GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (entity is ItemEntity itemEntity && entity.IsValid())
			{
				EntityHandle owner = itemEntity.data.owner;
				if (owner != null && owner.entity.data?.entityId == ownerId)
				{
					EffectChangeActiveArgs effectChangeActiveArgs = ClassManager.Get<EffectChangeActiveArgs>().Init(hide, EEffectHiddenType.KiBoCatch);
					itemEntity.Transmit(ETransmitType.EffectChangeActive, effectChangeActiveArgs);
					effectChangeActiveArgs.Free();
				}
			}
		}
	}

	public static int CreateKiBoFieldEntity(CreateKiBoFieldData fieldData, Action<EntityHandle> callBack = null)
	{
		PreloadKiBoPVEFieldComponent preloadCom = ClassManager.Get<PreloadKiBoPVEFieldComponent>();
		int entityId = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadCom);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadCom.Preload(fieldData, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
			UniTask.Void(async () =>
			{
				if (preloadCom.cancelPreload)
				{
					preloadCom.DelayFree();
					UnpreloadComponent.UnmarkReference(entityId);
				}
				else
				{
					KiBoFieldData kiBoPveFieldData = ClassManager.Get<KiBoFieldData>();
					kiBoPveFieldData.Init(entityId);
					kiBoPveFieldData.SetEntityType(EEntityType.KiBoPVEField);
					kiBoPveFieldData.createKiBoFieldData = fieldData;
					RelativeTransform transform = ClassManager.Get<RelativeTransform>();
					kiBoPveFieldData.SetTransform(transform);
					KiBoPVEFieldHandler handler = ClassManager.Get<KiBoPVEFieldHandler>();
					EntityHandle entityHandle = await CreateEntity<KiBoFieldEntity>(kiBoPveFieldData, handler, preloadCom.PrepareCreateEntityCTS().Token);
					KiBoFieldEntity obj = entityHandle.entity as KiBoFieldEntity;
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
					Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
					kiBoPveFieldData.SetPosition(Vector3.zero);
					kiBoPveFieldData.SetRotation(Quaternion.identity);
					obj.Transmit(ETransmitType.SetAliveFsmInitActive, null);
					callBack?.Invoke(entityHandle);
				}
			});
		});
		return entityId;
	}

	public static int CreateKiBoRingNpcEntity(CreateKiBoRingNpcData npcData, Action<EntityHandle> callBack = null)
	{
		PreloadNPCComponent preloadNPCComponent = ClassManager.Get<PreloadNPCComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadNPCComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateKiBoRingNpcEntityTask(preloadNPCComponent, num, npcData, callBack).Forget();
		return num;
	}

	private static async UniTask CreateKiBoRingNpcEntityTask(PreloadNPCComponent preloadCom, int entityId, CreateKiBoRingNpcData data, Action<EntityHandle> callBack = null)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.PreloadSpawnKiBoRingNpc(data, entityId, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		NpcData aliveData = ClassManager.Get<NpcData>();
		aliveData.Init(entityId);
		aliveData.SetEntityType(EEntityType.KiBoRingNpcEntity);
		aliveData.UUID = data.uuid;
		ECampType campType = data.campType;
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnId);
		int resourceId = data2.resourceId;
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(resourceId);
		aliveData.SetConfigId(resourceId);
		aliveData.SetConfigName(data2.name.value);
		aliveData.SetUnitConfig(data3);
		aliveData.SetControllerHash(preloadCom.GetAnimatorHash());
		aliveData.SetCampType(campType);
		aliveData.SetSpawnerId(data.spawnId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.unitPropertyId);
		TDBattleBehaviortree data5 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior);
		int id = data5.id;
		aliveData.SetBehaviorTreeID(id);
		if (string.IsNullOrEmpty(data.customAIPath))
		{
			aliveData.SetAiPath(data5.kiboArenaBehaviorTree[0]);
		}
		else
		{
			aliveData.SetAiPath(data.customAIPath);
		}
		TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data4.baseAttributeId);
		aliveData.SetAllBasePropertyValue(FormulaUtility.GetDefaultAttribute(data6));
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		aliveData.SetTransform(transform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoRingNpcEntity>(aliveData, handler, token);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		aliveData.SetPosition(data.pos);
		aliveData.SetRotation(data.rot);
		aliveData.SetLocalScale(aliveData.GetModelScale());
		callBack?.Invoke(entityHandle);
	}

	public static int CreateKiBoNpcEntity(CreateKiBoNpcData npcData, Action<EntityHandle> callBack = null)
	{
		PreloadNPCComponent preloadNPCComponent = ClassManager.Get<PreloadNPCComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadNPCComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateKiBoNpcEntityTask(preloadNPCComponent, num, npcData, callBack).Forget();
		return num;
	}

	private static async UniTask CreateKiBoNpcEntityTask(PreloadNPCComponent preloadCom, int entityId, CreateKiBoNpcData data, Action<EntityHandle> callBack = null)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.PreloadSpawnNpc(data.spawnId, entityId, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		NpcData aliveData = ClassManager.Get<NpcData>();
		aliveData.Init(entityId);
		aliveData.SetEntityType(EEntityType.KiBoNpcEntity);
		ECampType campType = ECampType.None;
		if (Macro.IsKiboRingSimulator && KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			campType = ECampType.Red;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnId);
		int resourceId = data2.resourceId;
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(resourceId);
		aliveData.SetConfigId(resourceId);
		aliveData.SetConfigName(data2.name.value);
		aliveData.SetUnitConfig(data3);
		aliveData.SetControllerHash(preloadCom.GetAnimatorHash());
		aliveData.SetCampType(campType);
		aliveData.SetSpawnerId(data.spawnId);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		aliveData.SetTransform(transform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<KiBoNpcEntity>(aliveData, handler, token);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		aliveData.SetPosition(data.pos);
		aliveData.SetRotation(data.rot);
		aliveData.SetLocalScale(aliveData.GetModelScale());
		callBack?.Invoke(entityHandle);
	}

	public static int PreCreateMonsterEntity(CreateMonsterData data, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<MonsterData> OnMonsterDataReady = null, LoadPriority loadPriority = LoadPriority.High)
	{
		PreloadMonsterComponent preloadMonsterComponent = ClassManager.Get<PreloadMonsterComponent>();
		int entityID = GenerateRandomEntityId();
		DungeonDebugEntityLoadTracker.BeginMonster(entityID, data.belongUnit?.ObjID ?? data.guid, data.belongUnit?.ObjIndex ?? (-1), data.configID, data.enemyPackId, data.lv, data.isWorldMonster, data.aiId);
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityID, preloadMonsterComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		preloadMonsterComponent.Priority = loadPriority;
		PreCreateMonsterEntityTask(preloadMonsterComponent, entityID, data, callBack, OnMonsterDataReady).Forget((Exception e) =>
		{
			if (e is OperationCanceledException)
			{
				DungeonDebugEntityLoadTracker.CancelEntity(entityID, "create_task_cancelled");
			}
			else
			{
				DungeonDebugEntityLoadTracker.FailEntity(entityID, e.Message);
				MJLog.LogException(e);
			}
		});
		return entityID;
	}

	private static async UniTask PreCreateMonsterEntityTask(PreloadMonsterComponent preloadCom, int entityID, CreateMonsterData data, Action<EntityHandle> callBack, Action<MonsterData> OnMonsterDataReady = null)
	{
		CostProfiler.BeginModule("Monster", entityID, data.configID);
		PreloadMonsterBattleTagAbility();
		DungeonDebugEntityLoadTracker.SetStage(entityID, "prepare_preload");
		CostProfiler.BeginRecord(entityID, "PreloadMonsterComponent.Preload", CostType.None, null, "PreCreateMonsterEntityTask");
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		UniTask preloadTask = preloadCom.Preload(entityID, data, data.belongUnit, null, token);
		DungeonDebugEntityLoadTracker.SetStage(entityID, "monster_data");
		CostProfiler.BeginRecord(entityID, "MonsterData", CostType.None, null, "PreCreateMonsterEntityTask");
		MonsterData enemyData = ClassManager.Get<MonsterData>();
		enemyData.Init(entityID);
		enemyData.SetPlayerNetworkState(data.networkState);
		enemyData.SetEntityType(EEntityType.Monster);
		enemyData.SetConfigId(data.configID);
		enemyData.SetControllerHash(preloadCom.GetAnimatorHash());
		enemyData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		enemyData.SetInWorldMonster(data.isWorldMonster);
		enemyData.SetAOIManaged(data.isAOIManaged);
		enemyData.SetBornPos(data.position);
		enemyData.SetMonsterCreateState(EMonsterCreateState.PreLoadState);
		if (data.specialTypeParam == 0)
		{
			_ = data.colorfulId;
		}
		enemyData.SetSpecialParam(data.specialTypeParam, data.specialColorParam, data.colorfulId);
		enemyData.SetWorldProperty(data.configID, data.belongUnit);
		enemyData.SetWorldMapId(data.guid);
		enemyData.SetSpawnerId(data.spawnerId);
		enemyData.SetLoadPriority(preloadCom.Priority);
		if (data.hideViewWhenCreate)
		{
			enemyData.controlProperty.SetShow(b: false, data.hideViewSource);
			enemyData.controlProperty.SetBackground(data.hideViewSource, background: true);
		}
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		enemyData.SetConfig(data2);
		enemyData.SetCatchType(data.uncatchableType);
		if (data.belongUnit != null)
		{
			enemyData.UUID = GetUUID(data.belongUnit.ObjIndex, data.belongUnit.ObjID, data.configID, data.fightType);
		}
		else if (Macro.IsBattleSimulator)
		{
			enemyData.UUID = (uint)data.guid;
		}
		if (data.isWorldMonster)
		{
			enemyData.SetGroup(data.belongUnit);
			enemyData.SetAIId(data.aiId);
			enemyData.SetFSMId(data.worldFsmId);
			enemyData.SetBlueprintId(data.blueprintId);
		}
		enemyData.SetEnemyPackId(data.enemyPackId);
		try
		{
			if (Macro.isInitEntityAsync)
			{
				await UniTask.Yield(token);
			}
		}
		catch (OperationCanceledException)
		{
			DungeonDebugEntityLoadTracker.CancelEntity(entityID, "monster_data_cancelled");
			ClassManager.Free(enemyData);
			throw;
		}
		CostProfiler.EndRecord(entityID, "MonsterData", CostType.None, null, null, "PreCreateMonsterEntityTask");
		CostProfiler.BeginRecord(entityID, "OtherData1", CostType.None, null, "PreCreateMonsterEntityTask");
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		enemyData.SetTransform(transform);
		Singleton<EntityManager>.p_instance.m_tempAttrDic.Clear();
		if (data.injectAttrs != null)
		{
			for (int i = 0; i < data.injectAttrs.Count; i++)
			{
				if (!Singleton<EntityManager>.p_instance.m_tempAttrDic.ContainsKey(data.injectAttrs.get_Item(i).id))
				{
					Singleton<EntityManager>.p_instance.m_tempAttrDic.Add(data.injectAttrs.get_Item(i).id, data.injectAttrs.get_Item(i));
				}
			}
		}
		CostProfiler.EndRecord(entityID, "OtherData1", CostType.None, null, null, "PreCreateMonsterEntityTask");
		CostProfiler.BeginRecord(entityID, "OtherData2", CostType.None, null, "PreCreateMonsterEntityTask");
		Dictionary<int, int> dictionary = null;
		if (data.attScale != null)
		{
			dictionary = new Dictionary<int, int>();
			for (int j = 0; j < data.attScale.Count; j++)
			{
				AttScale attScale = data.attScale.get_Item(j);
				dictionary.set_Item(attScale.id, attScale.scale);
			}
		}
		DataPropertyUtility.InitMonsterData(enemyData, new MonsterPropertyInitInfo
		{
			configID = data.configID,
			level = data.lv,
			injectAttrs = Singleton<EntityManager>.p_instance.m_tempAttrDic,
			difficulty = 0,
			campType = data.campType,
			attScale = dictionary
		});
		if (data.corpseTime > 0f)
		{
			enemyData.SetCorpseTimeOverride(data.corpseTime);
		}
		CostProfiler.EndRecord(entityID, "OtherData2", CostType.None, null, null, "PreCreateMonsterEntityTask");
		DungeonDebugEntityLoadTracker.SetStage(entityID, "preload_skill");
		try
		{
			await PreloadMonsterSkill(enemyData, preloadCom, preloadTask, token);
		}
		catch (OperationCanceledException)
		{
			DungeonDebugEntityLoadTracker.CancelEntity(entityID, "skill_preload_cancelled");
			ClassManager.Free(enemyData);
			throw;
		}
		DungeonDebugEntityLoadTracker.SetStage(entityID, "create_entity");
		CostProfiler.BeginRecord(entityID, "CreateEntity", CostType.None, null, "PreCreateMonsterEntityTask");
		MonsterHandler handler = ClassManager.Get<MonsterHandler>();
		OnMonsterDataReady?.Invoke(enemyData);
		EntityHandle enemyHandle = await PreCreateMonsterEntity<MonsterEntity>(enemyData, handler, token);
		if (enemyHandle == null || !enemyHandle.IsValid())
		{
			DungeonDebugEntityLoadTracker.FailEntity(entityID, "create_entity_failed");
			Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
			CostProfiler.EndRecord(entityID, "CreateEntity", CostType.None, ",创建失败", null, "PreCreateMonsterEntityTask");
			CostProfiler.EndModule(entityID);
			return;
		}
		MonsterEntity enemy = enemyHandle.entity as MonsterEntity;
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		CostProfiler.EndRecord(entityID, "CreateEntity", CostType.None, ",创建Entity", null, "PreCreateMonsterEntityTask");
		if (Macro.AdjustMonsterToGround && enemy != null && enemy.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			Vector3 newPos = data.position;
			bool flag = enemy.characterMovement.GroundCheckImmdiately(data.position, out newPos);
			while (Macro.WaitTillGroundReady && !flag)
			{
				await UniTask.WaitForSeconds(0.1f);
				flag = enemy.characterMovement.GroundCheckImmdiately(data.position, out newPos);
			}
			if (data.position.y < newPos.y)
			{
				data.position.y = newPos.y;
			}
		}
		enemyData.SetPosition(data.position);
		enemyData.SetRotation(data.rotation);
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		DungeonDebugEntityLoadTracker.SetStage(entityID, "into_world");
		CostProfiler.BeginRecord(entityID, "IntoWorld", CostType.None, null, "PreCreateMonsterEntityTask");
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(enemyHandle).layer = LayerMask.NameToLayer("Character");
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(enemy.data.UUID, out var syncBlock))
		{
			enemy.data.SyncServerBaseData(syncBlock);
		}
		CostProfiler.EndRecord(entityID, "IntoWorld", CostType.None, ",Enemy刷新到地面", null, "PreCreateMonsterEntityTask");
		CostProfiler.BeginRecord(entityID, "IntoWorld2", CostType.None, null, "PreCreateMonsterEntityTask");
		switch (data.defaultScene)
		{
		case EEntityScene.Battle:
			if (Macro.isInitEntityAsync)
			{
				await enemy.CutToBattleAsync(token);
			}
			else
			{
				enemy.CutToBattle();
			}
			break;
		case EEntityScene.World:
			if (Macro.isInitEntityAsync)
			{
				await enemy.CutToWorldAsync(token);
			}
			else
			{
				enemy.CutToWorld();
			}
			if (data.createWithEffect)
			{
				MediaPackUtility.MediaPackPlay("pre_common_monster_birth", enemyHandle, 1f, EEffectBindType.Local);
				AudioManager.Play("Play_SFX_CREAT_Common_FX_ShowUp", enemy.transform.gameObject);
			}
			else
			{
				enemy.BornToWorld();
			}
			break;
		}
		CostProfiler.EndRecord(entityID, "IntoWorld2", CostType.None, ",初始化出生点", null, "PreCreateMonsterEntityTask");
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		CostProfiler.BeginRecord(entityID, "IntoWorld3", CostType.None, null, "PreCreateMonsterEntityTask");
		AudioManager.SetSwitchState("Switch_Battle_CREAT_Faction", "Enemy", enemy.data.transform.gameObject);
		enemy.SafeSetPosition(data.position);
		CostProfiler.EndRecord(entityID, "IntoWorld3", CostType.None, ",初始化声音", null, "PreCreateMonsterEntityTask");
		DungeonDebugEntityLoadTracker.SetStage(entityID, "activate_entity");
		CostProfiler.BeginRecord(entityID, "activeEnemy", CostType.None, null, "PreCreateMonsterEntityTask");
		enemy.model.gameObject.SetActive(value: true);
		enemy.data.gameplayTagContainer.AddTag("Monster.ForbidEcology");
		if (TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetData(data.worldFsmId).intParam.TryGetValue("WaitAppearTree", out var value) && value > 0)
		{
			TagAbilityManager.AddTagAbilityToEntity(enemyHandle, "monsterWaitAppear", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
		}
		Singleton<EntityManager>.p_instance.m_monsterList.Add(enemyHandle);
		Singleton<EntityManager>.p_instance.m_monsterIdDic.Add(enemy.data.entityId, enemyHandle);
		if (data.belongUnit != null)
		{
			enemyData.UUID = data.belongUnit.UUID;
			Singleton<EntityManager>.p_instance.m_MonsterUUIDData.set_Item(enemyData.UUID, enemyHandle);
		}
		enemy.Transmit(ETransmitType.EntityInitDone, null);
		if (data.hideViewWhenCreate)
		{
			enemyData.controlProperty.SetShow(b: true, data.hideViewSource);
			enemyData.controlProperty.SetBackground(data.hideViewSource, background: false);
			enemy.Transmit(ETransmitType.ChangeModelActiveState, null);
		}
		CostProfiler.EndRecord(entityID, "activeEnemy", CostType.None, ",激活Enemy", null, "PreCreateMonsterEntityTask");
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		DungeonDebugEntityLoadTracker.SetStage(entityID, "deferred_inject");
		TDEnemy config = enemyData.config;
		TDEnemyPack data3 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyData.EnemyPackId);
		CostProfiler.BeginRecord(entityID, "randPropertySkillID", CostType.None, null, "PreCreateMonsterEntityTask");
		foreach (int fixPropertySkill in data3.fixPropertySkillList)
		{
			TDEnemyPropertyskill data4 = TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetData(fixPropertySkill);
			if (data4.elementId != 0)
			{
				AliveElementSystem.InjectElement(data4.elementId, 0, enemyData.entityId, enemyData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSMonster,
					source_id = (uint)config.id,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, 0, null, 0, 0uL);
			}
		}
		if (data.randPropSkills != null)
		{
			foreach (int randPropSkill in data.randPropSkills)
			{
				TDEnemyPropertyskill data5 = TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetData(randPropSkill);
				if (data5.elementId != 0)
				{
					AliveElementSystem.InjectElement(data5.elementId, 0, enemyData.entityId, enemyData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeNone,
						source_id = (uint)config.id,
						opTime = (ulong)TimeUtility.NowMillisecond
					}, null, 0, null, 0, 0uL);
				}
			}
		}
		CostProfiler.EndRecord(entityID, "randPropertySkillID", CostType.None, ",随机词条", null, "PreCreateMonsterEntityTask");
		callBack?.Invoke(enemyHandle);
		DungeonDebugEntityLoadTracker.CompleteEntity(entityID);
		CostProfiler.EndModule(entityID);
	}

	[AsyncStateMachine(typeof(_003CPreCreateMonsterEntity_003Ed__339<>))]
	private static UniTask<EntityHandle> PreCreateMonsterEntity<T>(BaseData data, BaseHandler handler, CancellationToken? _token = null) where T : Entity
	{
		_003CPreCreateMonsterEntity_003Ed__339<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityHandle>.Create();
		stateMachine.data = data;
		stateMachine.handler = handler;
		stateMachine._token = _token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void ActivatePreMonsterEntity(int entityId)
	{
		EntityHandle entity = GetEntity(entityId);
		if (entity != null && entity.IsValid())
		{
			MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
			if (entity2 != null && entity2.IsValid() && entity2.data.createState == EMonsterCreateState.PreLoadState)
			{
				Singleton<EntityManager>.p_instance.m_EntityUUIDDic.set_Item(entity2.data.UUID, entity);
				entity2.OnBorn();
				entity2.data.SetMonsterCreateState(EMonsterCreateState.ActivateState);
			}
		}
	}

	public void ResetMonsters()
	{
		m_monsterList.Clear();
		m_monsterIdDic.Clear();
		m_MonsterUUIDData.Clear();
	}

	public static int CreateMonsterEntity(CreateMonsterData data, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<MonsterData> OnMonsterDataReady = null, LoadPriority loadPriority = LoadPriority.High)
	{
		if (data.isPreloadCreate)
		{
			return PreCreateMonsterEntity(data, callBack, loadMode, OnMonsterDataReady, loadPriority);
		}
		PreloadMonsterComponent preloadMonsterComponent = ClassManager.Get<PreloadMonsterComponent>();
		int entityID = GenerateRandomEntityId();
		DungeonDebugEntityLoadTracker.BeginMonster(entityID, data.belongUnit?.ObjID ?? data.guid, data.belongUnit?.ObjIndex ?? (-1), data.configID, data.enemyPackId, data.lv, data.isWorldMonster, data.aiId);
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityID, preloadMonsterComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityID);
		preloadMonsterComponent.Priority = loadPriority;
		CreateMonsterEntityTask(preloadMonsterComponent, entityID, data, callBack, OnMonsterDataReady).Forget((Exception e) =>
		{
			if (e is OperationCanceledException)
			{
				DungeonDebugEntityLoadTracker.CancelEntity(entityID, "create_task_cancelled");
			}
			else
			{
				DungeonDebugEntityLoadTracker.FailEntity(entityID, e.Message);
				MJLog.LogException(e);
			}
		});
		return entityID;
	}

	private static void PreloadMonsterBattleTagAbility()
	{
		if (!s_monsterBattleTagAbilityPreloaded)
		{
			s_monsterBattleTagAbilityPreloaded = true;
			AzurWorld.AbsMgr?.PreloadSetting("monsterBattle");
		}
	}

	private static async UniTask CreateMonsterEntityTask(PreloadMonsterComponent preloadCom, int entityID, CreateMonsterData data, Action<EntityHandle> callBack, Action<MonsterData> OnMonsterDataReady = null)
	{
		CostProfiler.BeginModule("Monster", entityID, data.configID);
		PreloadMonsterBattleTagAbility();
		DungeonDebugEntityLoadTracker.SetStage(entityID, "prepare_preload");
		CostProfiler.BeginRecord(entityID, "PreloadMonsterComponent.Preload", CostType.None, null, "CreateMonsterEntityTask");
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		UniTask preloadTask = preloadCom.Preload(entityID, data, data.belongUnit, null, token);
		DungeonDebugEntityLoadTracker.SetStage(entityID, "monster_data");
		CostProfiler.BeginRecord(entityID, "MonsterData", CostType.None, null, "CreateMonsterEntityTask");
		MonsterData enemyData = ClassManager.Get<MonsterData>();
		enemyData.Init(entityID);
		enemyData.SetPlayerNetworkState(data.networkState);
		enemyData.SetEntityType(EEntityType.Monster);
		enemyData.SetConfigId(data.configID);
		enemyData.SetControllerHash(preloadCom.GetAnimatorHash());
		enemyData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		enemyData.SetInWorldMonster(data.isWorldMonster);
		enemyData.SetAOIManaged(data.isAOIManaged);
		enemyData.SetBornPos(data.position);
		if (data.specialTypeParam == 0)
		{
			_ = data.colorfulId;
		}
		enemyData.SetSpecialParam(data.specialTypeParam, data.specialColorParam, data.colorfulId);
		enemyData.SetWorldProperty(data.configID, data.belongUnit);
		enemyData.SetWorldMapId(data.guid);
		enemyData.SetSpawnerId(data.spawnerId);
		enemyData.SetLoadPriority(preloadCom.Priority);
		if (data.hideViewWhenCreate)
		{
			enemyData.controlProperty.SetShow(b: false, data.hideViewSource);
			enemyData.controlProperty.SetBackground(data.hideViewSource, background: true);
		}
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		enemyData.SetConfig(data2);
		enemyData.SetCatchType(data.uncatchableType);
		if (data.belongUnit != null)
		{
			enemyData.UUID = GetUUID(data.belongUnit.ObjIndex, data.belongUnit.ObjID, data.configID, data.fightType);
		}
		else if (Macro.IsBattleSimulator)
		{
			enemyData.UUID = (uint)data.guid;
		}
		if (data.isWorldMonster)
		{
			enemyData.SetGroup(data.belongUnit);
			enemyData.SetAIId(data.aiId);
			enemyData.SetFSMId(data.worldFsmId);
			enemyData.SetBlueprintId(data.blueprintId);
		}
		enemyData.SetEnemyPackId(data.enemyPackId);
		try
		{
			if (Macro.isInitEntityAsync)
			{
				await UniTask.Yield(token);
			}
		}
		catch (OperationCanceledException)
		{
			DungeonDebugEntityLoadTracker.CancelEntity(entityID, "monster_data_cancelled");
			ClassManager.Free(enemyData);
			throw;
		}
		CostProfiler.EndRecord(entityID, "MonsterData", CostType.None, null, null, "CreateMonsterEntityTask");
		CostProfiler.BeginRecord(entityID, "OtherData1", CostType.None, null, "CreateMonsterEntityTask");
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		enemyData.SetTransform(transform);
		Singleton<EntityManager>.p_instance.m_tempAttrDic.Clear();
		if (data.injectAttrs != null)
		{
			for (int i = 0; i < data.injectAttrs.Count; i++)
			{
				if (!Singleton<EntityManager>.p_instance.m_tempAttrDic.ContainsKey(data.injectAttrs.get_Item(i).id))
				{
					Singleton<EntityManager>.p_instance.m_tempAttrDic.Add(data.injectAttrs.get_Item(i).id, data.injectAttrs.get_Item(i));
				}
			}
		}
		CostProfiler.EndRecord(entityID, "OtherData1", CostType.None, null, null, "CreateMonsterEntityTask");
		CostProfiler.BeginRecord(entityID, "OtherData2", CostType.None, null, "CreateMonsterEntityTask");
		Dictionary<int, int> dictionary = null;
		if (data.attScale != null)
		{
			dictionary = new Dictionary<int, int>();
			for (int j = 0; j < data.attScale.Count; j++)
			{
				AttScale attScale = data.attScale.get_Item(j);
				dictionary.set_Item(attScale.id, attScale.scale);
			}
		}
		DataPropertyUtility.InitMonsterData(enemyData, new MonsterPropertyInitInfo
		{
			configID = data.configID,
			level = data.lv,
			injectAttrs = Singleton<EntityManager>.p_instance.m_tempAttrDic,
			difficulty = 0,
			campType = data.campType,
			attScale = dictionary
		});
		if (data.corpseTime > 0f)
		{
			enemyData.SetCorpseTimeOverride(data.corpseTime);
		}
		CostProfiler.EndRecord(entityID, "OtherData2", CostType.None, null, null, "CreateMonsterEntityTask");
		DungeonDebugEntityLoadTracker.SetStage(entityID, "preload_skill");
		try
		{
			await PreloadMonsterSkill(enemyData, preloadCom, preloadTask, token);
		}
		catch (OperationCanceledException)
		{
			DungeonDebugEntityLoadTracker.CancelEntity(entityID, "skill_preload_cancelled");
			ClassManager.Free(enemyData);
			throw;
		}
		DungeonDebugEntityLoadTracker.SetStage(entityID, "create_entity");
		CostProfiler.BeginRecord(entityID, "CreateEntity", CostType.None, null, "CreateMonsterEntityTask");
		MonsterHandler handler = ClassManager.Get<MonsterHandler>();
		OnMonsterDataReady?.Invoke(enemyData);
		EntityHandle enemyHandle = await CreateEntity<MonsterEntity>(enemyData, handler, token);
		if (enemyHandle == null || !enemyHandle.IsValid())
		{
			DungeonDebugEntityLoadTracker.FailEntity(entityID, "create_entity_failed");
			Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
			CostProfiler.EndRecord(entityID, "CreateEntity", CostType.None, ",创建失败", null, "CreateMonsterEntityTask");
			CostProfiler.EndModule(entityID);
			return;
		}
		MonsterEntity enemy = enemyHandle.entity as MonsterEntity;
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		CostProfiler.EndRecord(entityID, "CreateEntity", CostType.None, ",创建Entity", null, "CreateMonsterEntityTask");
		if (Macro.AdjustMonsterToGround && enemy != null && enemy.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			Vector3 newPos = data.position;
			bool flag = enemy.characterMovement.GroundCheckImmdiately(data.position, out newPos);
			while (Macro.WaitTillGroundReady && !flag)
			{
				await UniTask.WaitForSeconds(0.1f);
				flag = enemy.characterMovement.GroundCheckImmdiately(data.position, out newPos);
			}
			if (data.position.y < newPos.y)
			{
				data.position.y = newPos.y;
			}
		}
		enemyData.SetPosition(data.position);
		enemyData.SetRotation(data.rotation);
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		DungeonDebugEntityLoadTracker.SetStage(entityID, "into_world");
		CostProfiler.BeginRecord(entityID, "IntoWorld", CostType.None, null, "CreateMonsterEntityTask");
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(enemyHandle).layer = LayerMask.NameToLayer("Character");
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(enemy.data.UUID, out var syncBlock))
		{
			enemy.data.SyncServerBaseData(syncBlock);
		}
		CostProfiler.EndRecord(entityID, "IntoWorld", CostType.None, ",Enemy刷新到地面", null, "CreateMonsterEntityTask");
		CostProfiler.BeginRecord(entityID, "IntoWorld2", CostType.None, null, "CreateMonsterEntityTask");
		switch (data.defaultScene)
		{
		case EEntityScene.Battle:
			if (Macro.isInitEntityAsync)
			{
				await enemy.CutToBattleAsync(token);
			}
			else
			{
				enemy.CutToBattle();
			}
			break;
		case EEntityScene.World:
			if (Macro.isInitEntityAsync)
			{
				await enemy.CutToWorldAsync(token);
			}
			else
			{
				enemy.CutToWorld();
			}
			if (data.createWithEffect)
			{
				MediaPackUtility.MediaPackPlay("pre_common_monster_birth", enemyHandle, 1f, EEffectBindType.Local);
				AudioManager.Play("Play_SFX_CREAT_Common_FX_ShowUp", enemy.transform.gameObject);
			}
			else
			{
				enemy.BornToWorld();
			}
			break;
		}
		CostProfiler.EndRecord(entityID, "IntoWorld2", CostType.None, ",初始化出生点", null, "CreateMonsterEntityTask");
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		CostProfiler.BeginRecord(entityID, "IntoWorld3", CostType.None, null, "CreateMonsterEntityTask");
		AudioManager.SetSwitchState("Switch_Battle_CREAT_Faction", "Enemy", enemy.data.transform.gameObject);
		enemy.SafeSetPosition(data.position);
		CostProfiler.EndRecord(entityID, "IntoWorld3", CostType.None, ",初始化声音", null, "CreateMonsterEntityTask");
		DungeonDebugEntityLoadTracker.SetStage(entityID, "activate_entity");
		CostProfiler.BeginRecord(entityID, "activeEnemy", CostType.None, null, "CreateMonsterEntityTask");
		enemy.model.gameObject.SetActive(value: true);
		enemy.data.gameplayTagContainer.AddTag("Monster.ForbidEcology");
		if (TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetData(data.worldFsmId).intParam.TryGetValue("WaitAppearTree", out var value) && value > 0)
		{
			TagAbilityManager.AddTagAbilityToEntity(enemyHandle, "monsterWaitAppear", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
		}
		Singleton<EntityManager>.p_instance.m_monsterList.Add(enemyHandle);
		Singleton<EntityManager>.p_instance.m_monsterIdDic.Add(enemy.data.entityId, enemyHandle);
		if (data.belongUnit != null)
		{
			enemyData.UUID = data.belongUnit.UUID;
			Singleton<EntityManager>.p_instance.m_MonsterUUIDData.set_Item(enemyData.UUID, enemyHandle);
		}
		enemy.Transmit(ETransmitType.EntityInitDone, null);
		if (data.hideViewWhenCreate)
		{
			enemyData.controlProperty.SetShow(b: true, data.hideViewSource);
			enemyData.controlProperty.SetBackground(data.hideViewSource, background: false);
			enemy.Transmit(ETransmitType.ChangeModelActiveState, null);
		}
		CostProfiler.EndRecord(entityID, "activeEnemy", CostType.None, ",激活Enemy", null, "CreateMonsterEntityTask");
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		DungeonDebugEntityLoadTracker.SetStage(entityID, "deferred_inject");
		TDEnemy config = enemyData.config;
		TDEnemyPack data3 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyData.EnemyPackId);
		CostProfiler.BeginRecord(entityID, "randPropertySkillID", CostType.None, null, "CreateMonsterEntityTask");
		foreach (int fixPropertySkill in data3.fixPropertySkillList)
		{
			TDEnemyPropertyskill data4 = TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetData(fixPropertySkill);
			if (data4.elementId != 0)
			{
				AliveElementSystem.InjectElement(data4.elementId, 0, enemyData.entityId, enemyData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSMonster,
					source_id = (uint)config.id,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, 0, null, 0, 0uL);
			}
		}
		if (data.randPropSkills != null)
		{
			foreach (int randPropSkill in data.randPropSkills)
			{
				TDEnemyPropertyskill data5 = TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetData(randPropSkill);
				if (data5.elementId != 0)
				{
					AliveElementSystem.InjectElement(data5.elementId, 0, enemyData.entityId, enemyData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeNone,
						source_id = (uint)config.id,
						opTime = (ulong)TimeUtility.NowMillisecond
					}, null, 0, null, 0, 0uL);
				}
			}
		}
		CostProfiler.EndRecord(entityID, "randPropertySkillID", CostType.None, ",随机词条", null, "CreateMonsterEntityTask");
		callBack?.Invoke(enemyHandle);
		DungeonDebugEntityLoadTracker.CompleteEntity(entityID);
		CostProfiler.EndModule(entityID);
	}

	private static async UniTask PreloadMonsterSkill(MonsterData enemyData, PreloadComponent preloadCom, UniTask preloadTask, CancellationToken token)
	{
		if (Macro.MONSTER_SKILL_DISTANCE_PRELOAD && enemyData.isAOIManaged && enemyData.monsterType != EMonsterType.BOSS)
		{
			await preloadTask;
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(enemyData.entityId);
			return;
		}
		int entityID = enemyData.entityId;
		CostProfiler.BeginRecord(entityID, "PreloadSkill", CostType.None, null, "PreloadMonsterSkill");
		if (Macro.MONSTER_SKILL_BATTLE_PRELOAD)
		{
			await preloadTask;
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
			return;
		}
		CostProfiler.BeginRecord(entityID, "PreloadSkill_1", CostType.None, null, "PreloadMonsterSkill");
		bool preloadSkillCreated = false;
		ESkillPreloadPhase phase = ((Macro.MONSTER_SKILL_DISTANCE_PRELOAD && enemyData.isAOIManaged && enemyData.monsterType != EMonsterType.BOSS) ? ESkillPreloadPhase.ConfigOnly : ESkillPreloadPhase.All);
		preloadCom.childPreload = PreloadSkillComponent.Create(enemyData, () =>
		{
			preloadSkillCreated = true;
		}, preloadCom.Priority, phase);
		UniTask uniTask = (preloadSkillCreated ? UniTask.CompletedTask : UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token));
		await UniTask.WhenAll(preloadTask, uniTask);
		CostProfiler.EndRecord(entityID, "PreloadMonsterComponent.Preload", CostType.None, "Preload,preload阶段已和preloadSkill阶段并行,结束时间为两阶段都完成的时间", null, "PreloadMonsterSkill");
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		CostProfiler.EndRecord(entityID, "PreloadSkill_1", CostType.None, "PreloadSkill,常规技能预加载.preload阶段已和preloadSkill阶段并行,结束时间为两阶段都完成的时间", null, "PreloadMonsterSkill");
		CostProfiler.BeginRecord(entityID, "PreloadSkill_2", CostType.None, null, "PreloadMonsterSkill");
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		CostProfiler.EndRecord(entityID, "PreloadSkill_2", CostType.None, "PreloadSkill,预加载技能中间的等待时间", null, "PreloadMonsterSkill");
		CostProfiler.BeginRecord(entityID, "PreloadSkill_3", CostType.None, null, "PreloadMonsterSkill");
		if (SkillUtility.GameModeSkillPreloader.HasGameModeSkillToPreload)
		{
			await SkillUtility.GameModeSkillPreloader.PreloadCurrentGameModeSkills(EEntityType.Monster, enemyData.entityId, enemyData.controllerHash, preloadSkillAnimation: false, preloadCom, token);
		}
		CostProfiler.EndRecord(entityID, "PreloadSkill_3", CostType.None, "PreloadSkill,预加载玩法技能", null, "PreloadMonsterSkill");
		CostProfiler.EndRecord(entityID, "PreloadSkill", CostType.None, null, null, "PreloadMonsterSkill");
	}

	public static void SetHeroIgnoreHurt(bool _ignore)
	{
		m_IsHeroIgnoreHurt = _ignore;
	}

	public static void ConvertUUID2WorldObjInfo(ulong uuid, ref FightObjType objType, ref int containerObjID, ref int index)
	{
		containerObjID = (int)(uuid & 0xFFFFFFFFu);
		index = (int)((uuid >> 32) & 0xFFFFFF);
		objType = ConvertHeightEightID2FightType((int)(uuid >> 56));
	}

	public static FightObjType GetFightObjType(ulong uuid)
	{
		return ConvertHeightEightID2FightType((int)(uuid >> 56));
	}

	public static FightObjType ConvertHeightEightID2FightType(int heightEightID)
	{
		return (FightObjType)heightEightID;
	}

	public static ulong GetMonsterUUID(int containerObjID, int index, FightObjType fightType = FightObjType.FOMonster)
	{
		return GetUUID(index, containerObjID, 0, fightType);
	}

	public static ulong GetUUID(int _index, int _containerObjID, int _configID = 0, FightObjType _type = FightObjType.FOMonster)
	{
		return (ulong)(((long)_index << 32) | _containerObjID) | (GetHeightEightID(_type) << 56);
	}

	private static ulong GetHeightEightID(FightObjType _type)
	{
		return (ulong)_type;
	}

	public static EntityHandle GetMonsterEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance.m_monsterIdDic.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static EntityHandle GetMonsterByUUID(ulong _UUId)
	{
		if (Singleton<EntityManager>.p_instance.m_MonsterUUIDData.TryGetValue(_UUId, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<EntityHandle> GetAllMonsters()
	{
		return Singleton<EntityManager>.p_instance.m_monsterList;
	}

	public static bool HasBoss()
	{
		foreach (EntityHandle allMonster in GetAllMonsters())
		{
			if (allMonster.GetEntity<MonsterEntity>().data.monsterType == EMonsterType.BOSS)
			{
				return true;
			}
		}
		return false;
	}

	public static void ShowOrHideAllMonsterHud(bool isShow)
	{
		foreach (EntityHandle allMonster in GetAllMonsters())
		{
			using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.MonsterManagerHide);
			allMonster.GetEntity<MonsterEntity>()?.Transmit(isShow ? ETransmitType.ShowAllHud : ETransmitType.HideAllHud, commonArgs);
		}
	}

	public static int CreateMountEntity(CreateMountData data, Action<EntityHandle> callBack)
	{
		if (Macro.IsBattleSimulator)
		{
			EntityHandle entity = GetEntity(data.riderEntityId);
			if (CheckCreatMountSpace(entity, data.configID, data.mountType))
			{
				data.position = entity.GetEntity<AliveEntity>().GetPlayer().GetEntity<PlayerEntity>()
					.data.GetRidePos();
			}
		}
		PreloadMountComponent preloadMountComponent = ((data.mountType != EMountType.Kibo) ? ((PreloadMountComponent)ClassManager.Get<PreloadVehicleMountComponent>()) : ((PreloadMountComponent)ClassManager.Get<PreloadPetMountComponent>()));
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadMountComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		ForceSyncLoadAssetMask(setForceSync: true, data.isForce);
		CreateMountEntityTask(preloadMountComponent, num, data, callBack).Forget();
		ForceSyncLoadAssetMask(setForceSync: false, data.isForce);
		return num;
	}

	private static void ForceSyncLoadAssetMask(bool setForceSync, bool isForce)
	{
		if (isForce)
		{
			if (setForceSync)
			{
				Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 2);
			}
			else
			{
				Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 2);
			}
		}
	}

	private static async UniTask CreateMountEntityTask(PreloadMountComponent preloadCom, int entityId, CreateMountData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		MountData mountData = ClassManager.Get<MountData>();
		mountData.Init(entityId);
		mountData.SetEntityType(EEntityType.Mount);
		mountData.SetCreatePetData(data);
		mountData.SetMountProperty();
		mountData.SetConfigId(data.configID);
		mountData.SetControllerHash(preloadCom.GetAnimatorHash());
		mountData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		mountData.controlProperty.SetMovementDirectionType((mountData.entityType == EEntityType.Mount) ? EMovementDirectionType.Rocker : EMovementDirectionType.AI);
		mountData.SetPlayerNetworkState(data.playerNetworkState);
		mountData.isPreloadMount = data.isPreload;
		mountData.UUID = data.uid;
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		mountData.SetTransform(transform);
		mountData.mountProperty.SetConfig(data.configID);
		AliveEntity obj = GetEntity(data.riderEntityId)?.entity as AliveEntity;
		mountData.SetHeroEntity(GetEntity(data.riderEntityId));
		EntityHandle entityHandle = obj?.GetPlayer();
		if (entityHandle != null)
		{
			mountData.SetPlayerId(entityHandle.entity.data.entityId);
		}
		MountPropertyInitInfo info = new MountPropertyInitInfo
		{
			pos = data.position,
			rot = data.rotation,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, Dictionary<int, int>>(),
			skillsFromServer = new Dictionary<int, int>(),
			noneSlotSkills = new Dictionary<int, List<int>>()
		};
		mountData.SetLevel(data.level);
		info.injectAttrs.AddRange(data.attrs);
		InitMountSkill(ref info, data);
		DataPropertyUtility.InitMountData(mountData, info);
		bool preloadSkillCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(mountData, () =>
		{
			preloadSkillCreated = true;
		});
		if (!preloadSkillCreated)
		{
			await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
		}
		if (SkillUtility.GameModeSkillPreloader.HasGameModeSkillToPreload)
		{
			await SkillUtility.GameModeSkillPreloader.PreloadCurrentGameModeSkills(EEntityType.Mount, mountData.entityId, mountData.controllerHash, preloadSkillAnimation: true, preloadCom, token);
		}
		MountHandler handler = ClassManager.Get<MountHandler>();
		EntityHandle entityHandle2 = await CreateEntity<MountEntity>(mountData, handler, token);
		MountEntity entity = entityHandle2.GetEntity<MountEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle2).layer = LayerMask.NameToLayer("Character");
		InitMountTransform(entityHandle2, info);
		AudioManager.SetSwitchState("Switch_Battle_CREAT_Faction", "Pet", entity.data.transform.gameObject);
		callBack?.Invoke(entityHandle2);
	}

	private static void InitMountTransform(EntityHandle mount, MountPropertyInitInfo info)
	{
		MountEntity entity = mount.GetEntity<MountEntity>();
		entity.SetSelfColliderActive(active: false);
		entity.data.SetPosition(info.pos);
		entity.data.SetRotation(info.rot);
	}

	private static void InitMountSkill(ref MountPropertyInitInfo info, CreateMountData data)
	{
		foreach (InjectData.SkillInfo mountSkill in data.mountSkills)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>(1);
			int value;
			if (data.petType == 4 || DataPropertyUtility.IsMountPassiveSkill(mountSkill.skillId))
			{
				info.skillsFromServer.TryAdd(mountSkill.skillSlot, mountSkill.skillId);
				dictionary.set_Item(mountSkill.skillId, mountSkill.level);
				info.skillLevels.TryAdd(mountSkill.skillSlot, dictionary);
			}
			else if (!info.skillsFromServer.TryGetValue(3, out value))
			{
				info.skillsFromServer.Add(3, mountSkill.skillId);
				dictionary.set_Item(mountSkill.skillId, mountSkill.level);
				info.skillLevels.Add(3, dictionary);
			}
			else
			{
				MJLog.LogError("PetManager.InitMountPetSkill main skillId already exists {0},{1}", value, mountSkill.skillId);
			}
		}
	}

	public static bool GetMountIgnoreHit(EntityHandle entityHandle)
	{
		Entity entity = entityHandle.entity;
		if (entity.data.entityType == EEntityType.Mount || entity is HeroEntity)
		{
			return InputManager.GetForbidInput(InputManager.EForbidInputReason.MountRequest);
		}
		return false;
	}

	public static bool CheckOutMount()
	{
		if (MainPlayer.GetEntity<PlayerEntity>().data.mountEntity == null || !MainPlayer.GetEntity<PlayerEntity>().data.mountEntity.IsValid() || MainPlayer.GetEntity<PlayerEntity>().data.mountEntity.GetEntity<AliveEntity>().state == null)
		{
			return false;
		}
		switch (MainPlayer.GetEntity<PlayerEntity>().data.mountEntity.GetEntity<AliveEntity>().state.GetCurrentStateType())
		{
		case EFsmStateType.JumpLoop:
		case EFsmStateType.Fall:
		case EFsmStateType.FlySprint:
		case EFsmStateType.GroundDismount:
		case EFsmStateType.MountSprint:
		case EFsmStateType.WaterSurfaceDismount:
		case EFsmStateType.SprintW:
		case EFsmStateType.CurveJumpW:
		case EFsmStateType.JumpLoopW:
		case EFsmStateType.FallW:
		case EFsmStateType.LandOnW:
		case EFsmStateType.CurveDoubleJumpW:
			return false;
		case EFsmStateType.IdleWater:
		case EFsmStateType.RunWater:
			return true;
		default:
			if (MainPlayer.GetEntity<PlayerEntity>().data.mountEntity.GetEntity<AliveEntity>().state.IsFlying())
			{
				return true;
			}
			if (!ControllingEntity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
			{
				return false;
			}
			return true;
		}
	}

	public static bool CheckCreateMount(ulong mountId)
	{
		if (ControllingEntity == null)
		{
			return false;
		}
		AliveEntity entity = ControllingEntity.GetEntity<AliveEntity>();
		if (entity.data.aliveState != EEntityAliveState.Alive || entity.state.GetCurrentStateType() == EFsmStateType.JointStrikeSkill)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.Mount)
		{
			if (entity.state.GetCurrentStateType() == EFsmStateType.MountSprint || entity.state.GetCurrentStateType() == EFsmStateType.FlySprint || entity.state.GetCurrentStateType() == EFsmStateType.SprintW || entity.state.GetCurrentStateType() == EFsmStateType.TakeOff || entity.state.GetCurrentStateType() == EFsmStateType.TakeOffW || entity.state.GetCurrentStateType() == EFsmStateType.LandOn || entity.state.GetCurrentStateType() == EFsmStateType.LandOnW)
			{
				return false;
			}
			if (entity.state.GetCurrentStateType() == EFsmStateType.Skill)
			{
				foreach (WorldMapPlayerMountStatusType item in (entity.data as MountData).skillMountStatus)
				{
					if (MountUtil.CheckCanMountSwitchToStatus(mountId, item))
					{
						return true;
					}
				}
			}
			return true;
		}
		if (entity.state.GetCurrentStateType() == EFsmStateType.Skill && entity.data.skillSyncInfo.curSkillSlot != 209)
		{
			return false;
		}
		return true;
	}

	public static bool CheckCanOperateFly()
	{
		MountEntity mountEntity = MainPlayer.GetEntity<PlayerEntity>().data.mountEntity?.GetEntity<MountEntity>();
		if (mountEntity == null || !mountEntity.IsValid() || mountEntity.state == null || mountEntity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstFly)
		{
			return false;
		}
		if (mountEntity.state.GetCurrentStateType() == EFsmStateType.Skill || mountEntity.state.GetCurrentStateType() == EFsmStateType.RideOn || mountEntity.state.GetCurrentStateType() == EFsmStateType.MountSprint)
		{
			return false;
		}
		return true;
	}

	public static Vector3 GetMountScale(List<List<float>> bodyScales)
	{
		int bodyType = ControllingHeroEntity.GetData<HeroData>().heroConfig.bodyType;
		List<float> list = null;
		list = ((bodyType != 15) ? bodyScales.get_Item(bodyType - 1) : bodyScales.get_Item(7));
		return new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2));
	}

	public static Vector3 GetMountOffset(List<List<float>> offsets)
	{
		int bodyType = ControllingHeroEntity.GetData<HeroData>().heroConfig.bodyType;
		List<float> list = null;
		list = ((bodyType != 15) ? offsets.get_Item(bodyType - 1) : offsets.get_Item(7));
		return new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2));
	}

	public static bool CheckCreatMountSpace(EntityHandle entity, int configId, EMountType mountType, bool inAir = false)
	{
		float y = 0f;
		string arg = string.Empty;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		float num4 = 0f;
		int key = 0;
		int colliderType = 0;
		List<int> list = null;
		float num5 = 1f;
		switch (mountType)
		{
		case EMountType.Kibo:
		{
			TDMount data2 = TDBaseTable<TDMountTable, TDMount, int>.GetData(configId);
			y = data2.rideonAirOffset;
			arg = data2.name.value;
			num = data2.defaultMoveType;
			num2 = data2.defaultMoveTypeWater;
			num3 = data2.defaultMoveTypeAir;
			num4 = data2.min_water_depth;
			TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
			key = data3.unitId;
			list = data2.GetMoveType();
			colliderType = data3.collisionType;
			break;
		}
		case EMountType.Vehicle:
		{
			TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(configId);
			y = data.rideonAirOffset;
			arg = data.name.value;
			num = data.defaultMoveType;
			num2 = data.defaultMoveTypeWater;
			num3 = data.defaultMoveTypeAir;
			num4 = data.min_water_depth;
			key = data.unitId;
			list = data.GetMoveType();
			colliderType = data.collisionType;
			num5 = GetMountScale(data.scalebyRiderE).z;
			break;
		}
		}
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		TDUnit data4 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(key);
		List<float> mountColliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(key).mountColliderList;
		if (mountColliderList.Count != 4)
		{
			return true;
		}
		Vector3 vector = (inAir ? new Vector3(0f, y, 0f) : Vector3.zero);
		Vector3 vector2 = entity.entity.transform.position + vector;
		if ((bool)entity2.characterMovement.movingPlatform.platform && entity2.characterMovement.movingPlatform.platformType == Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.EMovingPlatformType.Elevator)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_mount_unable_state", arg));
			return false;
		}
		float num6 = mountColliderList.get_Item(2);
		float num7 = Mathf.Max(mountColliderList.get_Item(3), num6 * 2f + 0.2f);
		float num8 = mountColliderList.get_Item(1);
		float num9 = data4.GetModelScale().get_Item(0) * num5;
		Vector3 colliderCenter = new Vector3(0f, num7 * 0.5f, num8);
		AliveEntity entity3 = ControllingEntity.GetEntity<AliveEntity>();
		bool flag = MountUtil.IsMoveTypeInAir(entity3.data.controlProperty.currentMoveType) || !entity3.data.characterControlProperty.IsOnGround();
		int num10;
		if (entity2.data.characterControlProperty.swim)
		{
			num10 = num2;
		}
		else
		{
			num10 = (flag ? num3 : num);
		}
		float limitWaterDepth = ((num4 > 0f) ? num4 : (num6 * num9 * 0.65f));
		FindPointCheckParam findPointCheckParam = FindPointUtility.CreateFindPointParam(vector2, vector2 + entity.entity.transform.forward * (num6 + Mathf.Abs(num8)), colliderCenter, num7, num6, limitWaterDepth, (EColliderDefinitionType)colliderType, 0.1f, 5, entity.entity.transform.rotation, num9);
		findPointCheckParam.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		findPointCheckParam.SetCheckHeightDifferenceInfo(vector2, 5f);
		findPointCheckParam.SetCheckConnectivityInfo(vector2, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall | EColliderDefinitionType.SoftAirWall);
		findPointCheckParam.SetConnectivityCenter(entity2.characterMovement.collider as CapsuleCollider);
		bool flag2 = false;
		foreach (int item in list)
		{
			if (item == 3)
			{
				flag2 = true;
				break;
			}
		}
		ControlProperty.EMoveType eMoveType = (ControlProperty.EMoveType)num10;
		if (!flag)
		{
			findPointCheckParam.SetCheckGroundInfo(10f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, 0.5f);
			if ((eMoveType == ControlProperty.EMoveType.WaterSurface) | flag2)
			{
				findPointCheckParam.SetCheckWaterSurfaceInfo(num7);
			}
		}
		if (MountUtil.IsMoveTypeInAir(eMoveType))
		{
			findPointCheckParam.SetCheckAirInfo();
		}
		findPointCheckParam.allowMTD = num10 != 3;
		if (inAir)
		{
			findPointCheckParam.allowMTD = false;
		}
		if (!findPointCheckParam.allowMTD)
		{
			findPointCheckParam.iterationMaxCount = 1;
		}
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(findPointCheckParam);
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed && FindPointManager.FinalCheckSpatial(findPointResult.findPoint, findPointResult.findPoint.param, findPointResult.point))
		{
			PlayerData data5 = entity2.GetPlayer().GetEntity<PlayerEntity>().data;
			if (!findPointCheckParam.allowMTD)
			{
				data5.SetRidePos(vector2);
			}
			else
			{
				data5.SetRidePos(findPointResult.point);
			}
			return true;
		}
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("mount_space_check_failed", arg));
		return false;
	}

	public void ResetPets()
	{
		m_petCollecter.Clear();
	}

	public static void RefreshPetEntity(int entityID, List<AttrInfo> attrInfos)
	{
		if (!KiboDuelAPI.IsInKiBoDuel() && GetEntity(entityID) != null)
		{
			EntityServerDataSyncUtility.SyncAttrDatas(entityID, attrInfos);
		}
	}

	public static void RefreshPetEntity(int entityID, int level)
	{
		Entity entity = GetEntity(entityID)?.entity;
		if (entity != null)
		{
			SyncLevelData syncLevelData = ClassManager.Get<SyncLevelData>();
			syncLevelData.level = level;
			entity.OnSyncServerData(ESyncServerDataType.EntityLevel, syncLevelData);
			ClassManager.Free(syncLevelData);
		}
	}

	public static void RefreshPetEntity(int entityID, bool flashParam)
	{
		Entity entity = GetEntity(entityID)?.entity;
		if (entity != null && entity is PetEntity petEntity)
		{
			petEntity.RefreshFlashParam(flashParam);
		}
	}

	public static void RefreshPetSkillInfo(int entityID, List<InjectData.SkillInfo> skillInfos)
	{
		if (!KiboDuelAPI.IsInKiBoDuel() && GetEntity(entityID) != null)
		{
			EntityServerDataSyncUtility.SyncServerSkillLevel(entityID, skillInfos);
		}
	}

	public static int CreatePetEntity(CreatePetData data, Action<EntityHandle> callBack)
	{
		PreloadPetComponent preloadPetComponent = ClassManager.Get<PreloadPetComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadPetComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreatePetEntityTask(preloadPetComponent, num, data, callBack).Forget();
		return num;
	}

	private static async UniTask CreatePetEntityTask(PreloadPetComponent preloadCom, int entityId, CreatePetData data, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityId, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		TDPet petConfig = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.configID);
		PetData petData = ClassManager.Get<PetData>();
		petData.Init(entityId);
		petData.SetEntityType(EEntityType.Pet);
		petData.SetConfigId(data.configID);
		petData.SetControllerHash(preloadCom.GetAnimatorHash());
		petData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		petData.SetCreatePetData(data);
		petData.SetWorldProperty(data.configID);
		petData.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		petData.SetPlayerNetworkState(data.playerNetworkState);
		petData.isPreloadMount = data.isPreload;
		petData.UUID = data.uid;
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		petData.SetTransform(transform);
		petData.SetIsStay(petConfig.petStayType == 1);
		petData.PetType = data.petType;
		petData.SetHeroEntity(GetEntity(data.heroEntityId));
		PetPropertyInitInfo info = new PetPropertyInitInfo
		{
			playerEntityID = 0,
			pos = data.position,
			rot = data.rotation,
			configID = data.configID,
			level = 0,
			difficulty = 0,
			campType = ECampType.Player,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, Dictionary<int, int>>(),
			skillsFromServer = new Dictionary<int, int>(),
			noneSlotSkills = new Dictionary<int, List<int>>(),
			heroId = data.heroId
		};
		if (data.petData != null)
		{
			petData.SetLevel(data.petData.level);
			petData.PetName = data.petData.name;
			petData.EnemyType = data.petData.enemyType;
			info.level = data.petData.level;
			info.injectAttrs.AddRange(data.petData.attrs);
			InitNormalPetSkill(ref info, data);
		}
		DataPropertyUtility.InitPetData(petData, info);
		bool preloadSkillCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(petData, () =>
		{
			preloadSkillCreated = true;
		});
		if (!preloadSkillCreated)
		{
			await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
		}
		if (SkillUtility.GameModeSkillPreloader.HasGameModeSkillToPreload)
		{
			await SkillUtility.GameModeSkillPreloader.PreloadCurrentGameModeSkills(EEntityType.Pet, petData.entityId, petData.controllerHash, preloadSkillAnimation: true, preloadCom, token);
		}
		if (data.petType == 3)
		{
			data.requirePuzzleGround |= AzurWorld.mountMgr.IsRidingAnyMount();
			data.position = ControllingHeroEntity?.entity.transform.position ?? data.position;
			if (!PuzzleManager.CanStartPetPuzzle(data.uid))
			{
				ClassManager.Free(petData);
				RemoveEntityWithEntityId(entityId);
				callBack?.Invoke(null);
				return;
			}
			data.startInBackground |= data.requirePuzzleGround;
			petData.SetCreatePetData(data);
		}
		PetHandler handler = ClassManager.Get<PetHandler>();
		EntityHandle entityHandle = await CreateEntity<PetEntity>(petData, handler, token);
		PetEntity entity = entityHandle.GetEntity<PetEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		if (data.petType == 3 && data.requirePuzzleGround)
		{
			if (!TryFindPetPuzzleGround(petData, entity.characterMovement.collider as CapsuleCollider, data.position, BattleConfigManager.Data.petEnterOffset, out var point))
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_puzzle_no_ground"));
				RemoveEntityWithEntityId(entityId);
				callBack?.Invoke(null);
				return;
			}
			info.pos = (data.position = point);
			petData.SetCreatePetData(data);
		}
		InitNormalPetTransform(entityHandle, petConfig, info, petData, data);
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(entity.data.UUID, out var syncBlock))
		{
			entity.data.SyncServerBaseData(syncBlock);
		}
		AudioManager.SetSwitchState("Switch_Battle_CREAT_Faction", "Pet", entity.data.transform.gameObject);
		entity.RefreshOutlineEffect();
		WorldAdapter.SyncPetAttr(entity.data.entityId);
		callBack?.Invoke(entityHandle);
	}

	private static void InitNormalPetTransform(EntityHandle pet, TDPet petConfig, PetPropertyInitInfo info, PetData petData, CreatePetData data)
	{
		if (data.requirePuzzleGround)
		{
			pet.GetEntity<AliveEntity>().SetPosition(data.position, forceMovement: true);
			pet.GetEntity<AliveEntity>().SetRotation(info.rot);
			return;
		}
		if (petConfig.petStayType == 1)
		{
			bool num = AzurWorld.MultiPlayerCityMgr != null && AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity();
			if (info.pos.Equals(Vector3.zero))
			{
				pet.GetEntity<AliveEntity>().SetPosition(info.pos);
			}
			else
			{
				pet.GetEntity<AliveEntity>().SetPosition(info.pos);
			}
			if (num)
			{
				pet.GetEntity<AliveEntity>().SetRotation(info.rot);
				return;
			}
			if (!data.isHenshin)
			{
				Vector3 enterPosOffest = BattleConfigManager.Data.petEnterOffset;
				Vector3 position = pet.GetEntity<PetEntity>().data.transform.position;
				if (pet.GetEntity<PetEntity>().data.PetType == 3)
				{
					position = ControllingHeroEntity.entity.data.transform.position;
					pet.GetEntity<AliveEntity>().SetPosition(position);
				}
				PetEntity entity = pet.GetEntity<PetEntity>();
				PetEntity.CalculateEnterPosAndMoveType(entity, position, enterPosOffest);
				_ = entity.data.PetType;
				_ = 3;
			}
		}
		pet.GetEntity<AliveEntity>().SetRotation(info.rot);
	}

	private static void InitNormalPetSkill(ref PetPropertyInitInfo info, CreatePetData data)
	{
		foreach (InjectData.SkillInfo inherentSkill in data.petData.inherentSkills)
		{
			if ((BattleManager.IsInKiBoBattle() || inherentSkill.type == 0) && (!BattleManager.IsInKiBoBattle() || !info.skillsFromServer.ContainsKey(inherentSkill.skillSlot)))
			{
				Dictionary<int, int> dictionary = null;
				if (data.petType != 3)
				{
					info.skillsFromServer.Add(inherentSkill.skillSlot, inherentSkill.skillId);
					dictionary = new Dictionary<int, int>(1);
					dictionary.set_Item(inherentSkill.skillId, inherentSkill.level);
					info.skillLevels.Add(inherentSkill.skillSlot, dictionary);
				}
				else if (501 <= inherentSkill.skillSlot && inherentSkill.skillSlot <= 508)
				{
					info.skillsFromServer.Add(inherentSkill.skillSlot, inherentSkill.skillId);
					dictionary = new Dictionary<int, int>(1);
					dictionary.set_Item(inherentSkill.skillId, inherentSkill.level);
					info.skillLevels.Add(inherentSkill.skillSlot, dictionary);
				}
			}
		}
		if (data.petType == 3)
		{
			return;
		}
		foreach (InjectData.SkillInfo geneSkill in data.petData.geneSkills)
		{
			if (geneSkill.skillSlot == 0)
			{
				List<int> list = new List<int>();
				list.Add(geneSkill.skillSlot);
				list.Add(geneSkill.level);
				info.noneSlotSkills.Add(geneSkill.skillId, list);
			}
			else
			{
				info.skillsFromServer.Add(geneSkill.skillSlot, geneSkill.skillId);
				Dictionary<int, int> dictionary2 = null;
				dictionary2 = new Dictionary<int, int>(1);
				dictionary2.set_Item(geneSkill.skillId, geneSkill.level);
				info.skillLevels.Add(geneSkill.skillSlot, dictionary2);
			}
		}
	}

	public static EntityHandle GetPetEntity(int entityId)
	{
		return Singleton<EntityManager>.p_instance.m_petCollecter.GetByEntityId(entityId);
	}

	public static EntityHandle GetPetByUUID(ulong _uuid)
	{
		return Singleton<EntityManager>.p_instance.m_petCollecter.GetByUUID(_uuid);
	}

	public static bool CheckCreatePetSpace(EntityHandle entity, int configId, Vector3 enterPos, Vector3 enterPosOffset)
	{
		if (!entity.entity.IsValid() || !(entity.entity.data is PetData petData))
		{
			return false;
		}
		PetEntity entity2 = entity.GetEntity<PetEntity>();
		Quaternion quaternion2 = Quaternion.identity;
		if (ControllingEntity?.entity is MountEntity mountEntity)
		{
			quaternion2 = mountEntity.data.transform.rotation;
		}
		else if (ControllingEntity?.entity is HeroEntity heroEntity)
		{
			quaternion2 = heroEntity.data.transform.rotation;
		}
		else if (entity2.data.heroEntity == null)
		{
			quaternion2 = petData.transform.rotation;
		}
		Vector3 vector = new Vector3(enterPos.x, enterPos.y, enterPos.z);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		HeroEntity heroEntity2 = entity2.data.heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2?.data.mountPetEntity != null)
		{
			MountEntity entity3 = heroEntity2.data.mountPetEntity.GetEntity<MountEntity>();
			if (entity3 != null && entity3.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				WorldSceneManager.GetPositionHeight(vector, out var height, out var waterDepth);
				if (height > float.MinValue)
				{
					float num = height;
					if (waterDepth > float.MinValue && waterDepth > 0f)
					{
						num += waterDepth;
					}
					vector.y = num;
				}
			}
		}
		Vector3 placePoint = vector + quaternion2 * enterPosOffset;
		float limitWaterDepth = petData.characterControlProperty.MinSwimmingDepth();
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(vector, placePoint, entity2.characterMovement.collider as CapsuleCollider, limitWaterDepth, (EColliderDefinitionType)data.collisionType);
		if (petData.controlProperty.CanAir)
		{
			param.SetCheckAirInfo();
		}
		else
		{
			float height2 = entity2.characterMovement.height;
			if (petData.controlProperty.CanWaterSurface)
			{
				param.SetCheckWaterSurfaceInfo(height2);
			}
			if (petData.controlProperty.CanGround)
			{
				param.SetCheckGroundInfo(15f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, heroEntity2?.characterMovement.height ?? 0f);
			}
		}
		param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		param.SetCheckConnectivityInfo(vector, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall | EColliderDefinitionType.SoftAirWall);
		switch (FindPointManager.StartFindPoint(param).status)
		{
		case FindPointManager.FindPointStatus.Succeed:
			return true;
		case FindPointManager.FindPointStatus.Failed:
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("pet_space_check_failed", data.name.value));
			return false;
		default:
			return false;
		}
	}

	private static Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		if (iterationCount == 0)
		{
			return param.startPoint + Vector3.up * 0.5f;
		}
		return Quaternion.Euler(0f, iterationCount * 90, 0f) * (param.startPoint - param.placePoint) + param.startPoint + Vector3.up * 0.5f;
	}

	private static bool TryFindPetPuzzleGround(PetData petData, CapsuleCollider collider, Vector3 enterPos, Vector3 enterPosOffset, out Vector3 point)
	{
		point = default;
		if (petData == null || collider == null)
		{
			return false;
		}
		Quaternion quaternion2 = Quaternion.identity;
		if (ControllingEntity?.entity is MountEntity mountEntity)
		{
			quaternion2 = mountEntity.data.transform.rotation;
		}
		else if (ControllingEntity?.entity is HeroEntity heroEntity)
		{
			quaternion2 = heroEntity.data.transform.rotation;
		}
		else if (petData.heroEntity == null)
		{
			quaternion2 = petData.transform.rotation;
		}
		Vector3 vector = new Vector3(enterPos.x, enterPos.y, enterPos.z);
		HeroEntity heroEntity2 = petData.heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2?.data.mountPetEntity?.GetEntity<MountEntity>() != null && MountUtil.IsMoveTypeInAir(heroEntity2.data.mountPetEntity.GetEntity<MountEntity>().data.controlProperty.currentMoveType))
		{
			WorldSceneManager.GetPositionHeight(vector, out var height, out var waterDepth);
			if (height > float.MinValue)
			{
				float num = height;
				if (waterDepth > float.MinValue && waterDepth > 0f)
				{
					num += waterDepth;
				}
				vector.y = num;
			}
		}
		Vector3 placePoint = vector + quaternion2 * enterPosOffset;
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(limitWaterDepth: (!(petData.characterControlProperty.characterMovement != null)) ? (CharacterControlConfigManager.Get(petData.unitConfig.characterControl[0]).swimmingDepthRatio * collider.height) : petData.characterControlProperty.MinSwimmingDepth(), startPoint: vector, placePoint: placePoint, collider: collider, colliderType: (EColliderDefinitionType)petData.config.collisionType);
		param.SetCheckGroundInfo(15f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, heroEntity2?.characterMovement.height ?? 0f);
		param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		param.SetCheckConnectivityInfo(vector, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall | EColliderDefinitionType.SoftAirWall);
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
		if (findPointResult.status != FindPointManager.FindPointStatus.Succeed)
		{
			return false;
		}
		point = findPointResult.point;
		return true;
	}

	public static EntityHandle GetMount(int entityId)
	{
		return Singleton<EntityManager>.p_instance.m_petCollecter.GetByEntityId(entityId);
	}

	public static List<EntityHandle> GetAllPets()
	{
		return Singleton<EntityManager>.p_instance.m_petCollecter.GetAllEntities();
	}

	private void InitPetDecryptRelated()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTransmitStart, OnPetDecryptNeedToBeStopped);
	}

	private void ClearPetDecryptRelated()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitStart, OnPetDecryptNeedToBeStopped);
	}

	private void OnPetDecryptNeedToBeStopped(EWorldEvent id, VarList args)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		list.AddRange(MainPlayer.GetEntity<PlayerEntity>().data.GetDecryptPetEntityIDList());
		foreach (int item in list)
		{
			PetDecryptFinish(item, isForced: true);
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	public static void PetDecryptRoulette(ulong uid, CreatePetData data, Action<EntityHandle, bool> callBack)
	{
		if (!PuzzleManager.CanStartPetPuzzle(uid))
		{
			return;
		}
		EntityHandle petEntity = GetPetEntity(AzurWorld.PuzzleMgr.ResolveEntityForPuzzle(uid));
		if (petEntity != null && petEntity.IsValid())
		{
			if (AzurWorld.mountMgr.IsRidingAnyMount())
			{
				PetEntity entity = petEntity.GetEntity<PetEntity>();
				if (!TryFindPetPuzzleGround(entity.data, entity.characterMovement.collider as CapsuleCollider, ControllingHeroEntity.entity.transform.position, BattleConfigManager.Data.petEnterOffset, out var point))
				{
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_puzzle_no_ground"));
					return;
				}
				entity.SetPosition(point, forceMovement: true);
			}
			MainPlayer.GetEntity<PlayerEntity>().data.AddDecryptPetEntityID(petEntity.entity.data.entityId);
			AzurWorld.UIBattleDataMgr.RecordPetPuzzleDoingEntityId(petEntity.entity.data.entityId);
			PetHandler handler = petEntity.GetEntity<PetEntity>().handler;
			if (handler.onFinishPuzzle == null)
			{
				handler.onFinishPuzzle = new EventListHandler<EntityHandle, bool>();
			}
			petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle.Remove(callBack);
			petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle.Add(callBack);
			petEntity.GetEntity<PetEntity>().data.petPuzzleStayState = petEntity.GetEntity<PetEntity>().data.IsPresent();
			if (BattleManager.IsInBattle(petEntity))
			{
				PetDecryptFinish(petEntity.entity.data.entityId);
				return;
			}
			petEntity.GetEntity<PetEntity>().DecryptRouletteEnd(isSuccess: false);
			petEntity.GetEntity<PetEntity>().data.puzzleVisibilityOwned = true;
			petEntity.GetEntity<PetEntity>().data.puzzleFinishPending = false;
			petEntity.GetEntity<PetEntity>().Transmit(ETransmitType.ClearFluentBehavior, null);
			petEntity.GetEntity<PetEntity>().data.SetIsManualStopBT(isStop: false);
			if (petEntity.GetEntity<PetEntity>().data.PetType == 3)
			{
				petEntity.GetEntity<PetEntity>().ai.StartGraph();
			}
			if (petEntity != ControllingPetEntity)
			{
				petEntity.GetEntity<PetEntity>().ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.GetEntity<PetEntity>().ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.GetEntity<PetEntity>().SetDisappear(dontSync: true);
			}
			petEntity.GetEntity<PetEntity>().DecryptRoulette();
			return;
		}
		data.requirePuzzleGround = AzurWorld.mountMgr.IsRidingAnyMount();
		CreatePetEntity(data, (EntityHandle entityHandle) =>
		{
			if (entityHandle != null)
			{
				if (!PuzzleManager.CanStartPetPuzzle(uid))
				{
					RemoveEntityWithEntityId(entityHandle.entity.data.entityId);
				}
				else
				{
					MainPlayer.GetEntity<PlayerEntity>().data.AddDecryptPetEntityID(entityHandle.entity.data.entityId);
					AzurWorld.UIBattleDataMgr.RecordPetPuzzleDoingEntityId(entityHandle.entity.data.entityId);
					AzurWorld.PuzzleMgr.AddUidEntityMapping(uid, entityHandle.entity.data.entityId);
					PetHandler handler2 = entityHandle.GetEntity<PetEntity>().handler;
					if (handler2.onFinishPuzzle == null)
					{
						handler2.onFinishPuzzle = new EventListHandler<EntityHandle, bool>();
					}
					entityHandle.GetEntity<PetEntity>().handler.onFinishPuzzle.Add(callBack);
					entityHandle.GetEntity<PetEntity>().data.petPuzzleStayState = false;
					if (BattleManager.IsInBattle(entityHandle))
					{
						PetDecryptFinish(entityHandle.entity.data.entityId);
					}
					else
					{
						entityHandle.GetEntity<PetEntity>().DecryptRouletteEnd(isSuccess: false);
						entityHandle.GetEntity<PetEntity>().data.puzzleVisibilityOwned = true;
						entityHandle.GetEntity<PetEntity>().data.puzzleFinishPending = false;
						entityHandle.GetEntity<PetEntity>().Transmit(ETransmitType.ClearFluentBehavior, null);
						entityHandle.GetEntity<PetEntity>().data.SetIsManualStopBT(isStop: false);
						entityHandle.GetEntity<PetEntity>().ai.StartGraph();
						entityHandle.GetEntity<PetEntity>().DecryptRoulette();
					}
				}
			}
		});
	}

	public static void PetDecryptRouletteByEntityId(int entityId, ulong uid, Action<EntityHandle, bool> callBack, Action<bool> onStarted = null)
	{
		if (!PuzzleManager.CanStartPetPuzzle(uid))
		{
			onStarted?.Invoke(obj: false);
			return;
		}
		if (entityId > 0)
		{
			EntityHandle petEntity = GetPetEntity(entityId);
			if (petEntity != null && petEntity.IsValid() && petEntity.entity is PetEntity && petEntity.GetEntity<PetEntity>().data.UUID == uid)
			{
				if (AzurWorld.mountMgr.IsRidingAnyMount())
				{
					PetEntity entity = petEntity.GetEntity<PetEntity>();
					if (!TryFindPetPuzzleGround(entity.data, entity.characterMovement.collider as CapsuleCollider, ControllingHeroEntity.entity.transform.position, BattleConfigManager.Data.petEnterOffset, out var point))
					{
						WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_puzzle_no_ground"));
						onStarted?.Invoke(obj: false);
						return;
					}
					entity.SetPosition(point, forceMovement: true);
				}
				MainPlayer.GetEntity<PlayerEntity>().data.AddDecryptPetEntityID(entityId);
				AzurWorld.UIBattleDataMgr.RecordPetPuzzleDoingEntityId(entityId);
				PetHandler handler = petEntity.GetEntity<PetEntity>().handler;
				if (handler.onFinishPuzzle == null)
				{
					handler.onFinishPuzzle = new EventListHandler<EntityHandle, bool>();
				}
				petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle.Remove(callBack);
				petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle.Add(callBack);
				petEntity.GetEntity<PetEntity>().data.petPuzzleStayState = petEntity.GetEntity<PetEntity>().data.IsPresent();
				if (BattleManager.IsInBattle(petEntity))
				{
					PetDecryptFinish(entityId);
					onStarted?.Invoke(obj: false);
					return;
				}
				petEntity.GetEntity<PetEntity>().DecryptRouletteEnd(isSuccess: false);
				petEntity.GetEntity<PetEntity>().data.puzzleVisibilityOwned = true;
				petEntity.GetEntity<PetEntity>().data.puzzleFinishPending = false;
				petEntity.GetEntity<PetEntity>().Transmit(ETransmitType.ClearFluentBehavior, null);
				petEntity.GetEntity<PetEntity>().data.SetIsManualStopBT(isStop: false);
				if (petEntity.GetEntity<PetEntity>().data.PetType == 3)
				{
					petEntity.GetEntity<PetEntity>().ai.StartGraph();
				}
				if (petEntity != ControllingPetEntity)
				{
					petEntity.GetEntity<PetEntity>().ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
					petEntity.GetEntity<PetEntity>().ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
					petEntity.GetEntity<PetEntity>().SetDisappear(dontSync: true);
				}
				petEntity.GetEntity<PetEntity>().DecryptRoulette();
				onStarted?.Invoke(obj: true);
				return;
			}
		}
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(uid);
		if (pet == null)
		{
			onStarted?.Invoke(obj: false);
			return;
		}
		CreatePetData data = new CreatePetData
		{
			uid = uid,
			configID = pet.configId,
			petData = new InjectData.PetData(),
			petType = 3,
			heroId = (int)pet.heroId
		};
		HeroEntity entity2 = ControllingHeroEntity.GetEntity<HeroEntity>();
		data.heroEntityId = entity2.data.entityId;
		data.position = entity2.transform.position;
		data.rotation = entity2.transform.rotation;
		data.requirePuzzleGround = AzurWorld.mountMgr.IsRidingAnyMount();
		MyPlayerHelper.GetInjectPetData(data.petData, pet);
		CreatePetEntity(data, (EntityHandle newPetEntity) =>
		{
			if (newPetEntity == null)
			{
				onStarted?.Invoke(obj: false);
			}
			else if (!PuzzleManager.CanStartPetPuzzle(uid))
			{
				RemoveEntityWithEntityId(newPetEntity.entity.data.entityId);
				onStarted?.Invoke(obj: false);
			}
			else
			{
				MainPlayer.GetEntity<PlayerEntity>().data.AddDecryptPetEntityID(newPetEntity.entity.data.entityId);
				AzurWorld.UIBattleDataMgr.RecordPetPuzzleDoingEntityId(newPetEntity.entity.data.entityId);
				AzurWorld.PuzzleMgr.AddUidEntityMapping(uid, newPetEntity.entity.data.entityId);
				PetHandler handler2 = newPetEntity.GetEntity<PetEntity>().handler;
				if (handler2.onFinishPuzzle == null)
				{
					handler2.onFinishPuzzle = new EventListHandler<EntityHandle, bool>();
				}
				newPetEntity.GetEntity<PetEntity>().handler.onFinishPuzzle.Add(callBack);
				newPetEntity.GetEntity<PetEntity>().data.petPuzzleStayState = false;
				if (BattleManager.IsInBattle(newPetEntity))
				{
					PetDecryptFinish(newPetEntity.entity.data.entityId);
					onStarted?.Invoke(obj: false);
				}
				else
				{
					newPetEntity.GetEntity<PetEntity>().DecryptRouletteEnd(isSuccess: false);
					AzurWorld.Instance.SetEntityAttachToNode(newPetEntity, "[World-PlayerPetNode]");
					newPetEntity.GetEntity<PetEntity>().data.puzzleVisibilityOwned = true;
					newPetEntity.GetEntity<PetEntity>().data.puzzleFinishPending = false;
					newPetEntity.GetEntity<PetEntity>().Transmit(ETransmitType.ClearFluentBehavior, null);
					newPetEntity.GetEntity<PetEntity>().data.SetIsManualStopBT(isStop: false);
					newPetEntity.GetEntity<PetEntity>().ai.StartGraph();
					newPetEntity.GetEntity<PetEntity>().DecryptRoulette();
					onStarted?.Invoke(obj: true);
				}
			}
		});
	}

	public static void PetDecryptFinish(int decryptingPetEntityID, bool isForced = false)
	{
		EntityHandle petEntity = GetPetEntity(decryptingPetEntityID);
		if (petEntity == null)
		{
			MJLog.LogError("获取解谜宠物为空 {0}", decryptingPetEntityID, ELogModule.EntityManager);
			return;
		}
		PetData data = petEntity.GetEntity<PetEntity>().data;
		if (data.puzzleFinishPending)
		{
			return;
		}
		data.puzzleFinishPending = true;
		bool isSuccess = petEntity.GetEntity<PetEntity>().isDecryptSuccess;
		data.SetIsTempStay(isTempStay: false);
		data.puzzleVisibilityOwned = false;
		if (!data.IsPresent() || petEntity.GetEntity<PetEntity>().data.PetType == 3 || !petEntity.GetEntity<PetEntity>().GetPetHideShowIcon() || MountUtil.IsRidingMountOfType(EMountType.Vehicle))
		{
			PetStayBehaviorArg petStayBehaviorArg = ClassManager.Get<PetStayBehaviorArg>();
			petStayBehaviorArg.isSucc = isSuccess;
			petEntity.GetEntity<PetEntity>().Transmit(ETransmitType.PetPuzzleFinish, petStayBehaviorArg);
			petStayBehaviorArg.Free();
			petEntity.GetEntity<PetEntity>().DecryptRouletteEnd(isSuccess: false);
			if (!isForced)
			{
				AzurWorld.Instance.worldTimer.Once((float d) =>
				{
					if (petEntity.IsValid())
					{
						petEntity.GetEntity<PetEntity>().data.isManualAi = false;
						MainPlayer.GetEntity<PlayerEntity>().data.RemoveDecryptPetEntityID(decryptingPetEntityID);
						if (data.PetType != 3)
						{
							bool flag2 = petEntity != ControllingPetEntity || !petEntity.GetEntity<PetEntity>().GetPetHideShowIcon() || data.controlProperty.background || data.config.petStayType != 1 || MountUtil.IsRidingMountOfType(EMountType.Vehicle) || (MountUtil.IsServerMountGuid(AzurWorld.mountMgr.GetRideMountId()) && AzurWorld.mountMgr.GetRideMountId() == data.UUID);
							data.SetIsStay(!flag2);
							data.SetIsManualStopBT(flag2);
							if (flag2)
							{
								petEntity.GetEntity<PetEntity>().ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
								petEntity.GetEntity<PetEntity>().ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
								petEntity.GetEntity<PetEntity>().SetDisappear(dontSync: true);
							}
							else
							{
								petEntity.GetEntity<PetEntity>().SetShow();
							}
						}
						petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle?.Invoke(petEntity, isSuccess);
					}
				}, 1f);
				return;
			}
		}
		petEntity.GetEntity<PetEntity>().data.isManualAi = false;
		MainPlayer.GetEntity<PlayerEntity>().data.RemoveDecryptPetEntityID(decryptingPetEntityID);
		if (data.PetType != 3)
		{
			bool flag = petEntity != ControllingPetEntity || !petEntity.GetEntity<PetEntity>().GetPetHideShowIcon() || data.controlProperty.background || data.config.petStayType != 1 || MountUtil.IsRidingMountOfType(EMountType.Vehicle) || (MountUtil.IsServerMountGuid(AzurWorld.mountMgr.GetRideMountId()) && AzurWorld.mountMgr.GetRideMountId() == data.UUID);
			data.SetIsStay(!flag);
			data.SetIsManualStopBT(flag);
			if (flag)
			{
				petEntity.GetEntity<PetEntity>().ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.GetEntity<PetEntity>().ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.GetEntity<PetEntity>().SetDisappear(dontSync: true);
			}
			else
			{
				petEntity.GetEntity<PetEntity>().SetShow();
			}
		}
		petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle?.Invoke(petEntity, isSuccess);
	}

	public static void RefreshPetPosition(int entityId, Vector3 position, Vector3 rotation)
	{
	}

	public static int CreatePhotoEntity(CreatePhotoEntityData createData, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<PhotoEntityData> OnPhotoEntityDataReady = null)
	{
		PreloadPhotoEntityComponent preloadPhotoEntityComponent = ClassManager.Get<PreloadPhotoEntityComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadPhotoEntityComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreatePhotoEntityTask(preloadPhotoEntityComponent, num, createData, callBack, OnPhotoEntityDataReady).Forget();
		return num;
	}

	private static async UniTask CreatePhotoEntityTask(PreloadPhotoEntityComponent preloadCom, int entityID, CreatePhotoEntityData data, Action<EntityHandle> callBack, Action<PhotoEntityData> OnPhotoEntityDataReady = null)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		PhotoEntityData photoEntityData = ClassManager.Get<PhotoEntityData>();
		photoEntityData.Init(entityID);
		photoEntityData.SetEntityType(EEntityType.PhotoEntity);
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		photoEntityData.SetUnitConfig(data2);
		photoEntityData.SetCampType(ECampType.Player);
		photoEntityData.SetConfigName(data.name);
		photoEntityData.SetControllerHash(preloadCom.GetAnimatorHash());
		photoEntityData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		photoEntityData.SetSpecialParam(data.specialParam);
		photoEntityData.SetFlashParam(data.flashParam);
		photoEntityData.SetSkinId(data.skinId);
		photoEntityData.SetStarColorId(data.starColorId);
		photoEntityData.banishProperty.SetCanBeSelected(b: true);
		photoEntityData.isSituation = data.isSituation;
		photoEntityData.entityEntranceType = data.entityEntranceType;
		TDPet tDPet = (photoEntityData.petConfig = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.petConfigId));
		if (!data.isSituation)
		{
			TDUnitProperty data3 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(tDPet.propertyId);
			photoEntityData.SetBehaviorTreeID(data3.behavior);
			string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data3.behavior).behaviorTree[0];
			photoEntityData.SetAiPath(aiPath);
			photoEntityData.SetUnitPropertyConfig(data3);
			TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data3.baseAttributeId);
			TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(5001001).baseAttribute);
			Dictionary<int, AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(data4, data5);
			photoEntityData.SetAllBasePropertyValue(baseAttritube);
		}
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		photoEntityData.SetTransform(transform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		OnPhotoEntityDataReady?.Invoke(photoEntityData);
		EntityHandle entityHandle = await CreateEntity<PhotoEntity>(photoEntityData, handler, token);
		PhotoEntity photoEntity = entityHandle?.entity as PhotoEntity;
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		Singleton<EntityManager>.p_instance.m_PhotoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_PhotoEntityIdDic.Add(photoEntity.data.entityId, entityHandle);
		_ = data.isSituation;
		callBack?.Invoke(entityHandle);
	}

	public static EntityHandle GetPhotoEntity(int entityId)
	{
		if (Singleton<EntityManager>.p_instance.m_PhotoEntityIdDic.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static int CreatePlaythroughEntity(CreatePlaythroughData fieldData, Action<EntityHandle> callBack = null)
	{
		PreloadPlaythroughComponent preloadCom = ClassManager.Get<PreloadPlaythroughComponent>();
		int entityId = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadCom);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadCom.Preload(fieldData.path, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
			UniTask.Void(async () =>
			{
				if (preloadCom.cancelPreload)
				{
					preloadCom.DelayFree();
					UnpreloadComponent.UnmarkReference(entityId);
				}
				else
				{
					PlaythroughData playthroughData = ClassManager.Get<PlaythroughData>();
					playthroughData.Init(entityId);
					playthroughData.SetEntityType(EEntityType.Playthrough);
					playthroughData.SetFsmPath(fieldData.path);
					RelativeTransform transform = ClassManager.Get<RelativeTransform>();
					playthroughData.SetTransform(transform);
					PlaythroughHandler handler = ClassManager.Get<PlaythroughHandler>();
					EntityHandle entityHandle = await CreateEntity<PlaythroughEntity>(playthroughData, handler, preloadCom.PrepareCreateEntityCTS().Token);
					_ = entityHandle.entity;
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
					playthroughData.SetPosition(Vector3.zero);
					playthroughData.SetRotation(Quaternion.identity);
					callBack?.Invoke(entityHandle);
				}
			});
		});
		return entityId;
	}

	public static int CreatePlaythroughEntity(string path, Action<EntityHandle> callBack = null)
	{
		PreloadPlaythroughComponent preloadCom = ClassManager.Get<PreloadPlaythroughComponent>();
		int entityId = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadCom);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadCom.Preload(path, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
			UniTask.Void(async () =>
			{
				if (preloadCom.cancelPreload)
				{
					preloadCom.DelayFree();
					UnpreloadComponent.UnmarkReference(entityId);
				}
				else
				{
					PlaythroughData playthroughData = ClassManager.Get<PlaythroughData>();
					playthroughData.Init(entityId);
					playthroughData.SetEntityType(EEntityType.Playthrough);
					playthroughData.SetFsmPath(path);
					RelativeTransform transform = ClassManager.Get<RelativeTransform>();
					playthroughData.SetTransform(transform);
					PlaythroughHandler handler = ClassManager.Get<PlaythroughHandler>();
					EntityHandle entityHandle = await CreateEntity<PlaythroughEntity>(playthroughData, handler, preloadCom.PrepareCreateEntityCTS().Token);
					_ = entityHandle.entity;
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
					playthroughData.SetPosition(Vector3.zero);
					playthroughData.SetRotation(Quaternion.identity);
					callBack?.Invoke(entityHandle);
				}
			});
		});
		return entityId;
	}

	public static int CreatePlaythroughEntity(List<string> paths, Action<EntityHandle> callBack = null)
	{
		PreloadPlaythroughComponent preloadCom = ClassManager.Get<PreloadPlaythroughComponent>();
		int entityId = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadCom);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadCom.Preload(paths, () =>
		{
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
			UniTask.Void(async () =>
			{
				if (preloadCom.cancelPreload)
				{
					preloadCom.DelayFree();
					UnpreloadComponent.UnmarkReference(entityId);
				}
				else
				{
					PlaythroughData playthroughData = ClassManager.Get<PlaythroughData>();
					playthroughData.Init(entityId);
					playthroughData.SetEntityType(EEntityType.Playthrough);
					playthroughData.SetFsmPath(paths);
					RelativeTransform transform = ClassManager.Get<RelativeTransform>();
					playthroughData.SetTransform(transform);
					PlaythroughHandler handler = ClassManager.Get<PlaythroughHandler>();
					EntityHandle entityHandle = await CreateEntity<PlaythroughEntity>(playthroughData, handler, preloadCom.PrepareCreateEntityCTS().Token);
					_ = entityHandle.entity;
					Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
					playthroughData.SetPosition(Vector3.zero);
					playthroughData.SetRotation(Quaternion.identity);
					callBack?.Invoke(entityHandle);
				}
			});
		});
		return entityId;
	}

	public static void CreateSummonItem(SummonInfo summonInfo, ulong sourceUid, EntityHandle owner, Dictionary<int, BattlePropertyData> attribute, EntityHandle target, ESummonGenerateType generateType)
	{
		int skillLevel = SummonPropertyCreateFactory.GetSkillLevel(summonInfo.skillId, owner);
		ItemData itemData = SummonDataCreateFactory.BuildSummonItemData(data: new CreateItemData
		{
			configID = summonInfo.summonUnitId,
			position = summonInfo.bornPos,
			level = summonInfo.level,
			skillLevel = skillLevel,
			rotation = summonInfo.rotation,
			skillid = summonInfo.skillId,
			skillTrackId = summonInfo.skillTrackId,
			elementId = summonInfo.elementId,
			campType = summonInfo.campType
		}, entityId: GenerateRandomEntityId(), targetProperty: attribute);
		itemData.SetAliveState(EEntityAliveState.Alive);
		itemData.SetOwner(owner);
		itemData.SetOwnSkillId(summonInfo.skillId);
		itemData.CopyPositionRecord(owner.GetEntity<AliveEntity>().data.positionRecord);
		itemData.summonProperty.SetOwner(owner);
		itemData.summonProperty.SetCounterId(summonInfo.counterId);
		itemData.summonProperty.SetSummonType(summonInfo.summonType);
		itemData.summonProperty.SetSummonInheritType(summonInfo.summonInheritType);
		itemData.summonProperty.SetSummonCountType(summonInfo.summonCountType);
		itemData.summonProperty.SetSummonSkillId(summonInfo.skillId);
		itemData.summonProperty.SetFollowOwnerControl(summonInfo.followOwnerControl);
		itemData.SetEntityCategoryType(EEntityCategoryType.Battle);
		itemData.SetLockTarget(target);
		itemData.summonProperty.SetVerifyInfo(summonInfo.verifyInfo);
		if (Macro.IsBattleSimulator)
		{
			itemData.SetIsLocalLogic(flag: true);
			itemData.UUID = GetUUID(itemData.entityId, 0, 0, FightObjType.FOSummoner);
			owner.GetEntity<AliveEntity>().data.summonProperty.AddSummonedEntity(summonInfo.counterId, itemData.UUID, summonInfo.summonCountType, 0uL);
		}
		CustomBattleVerifyInfo customBattleVerifyInfo = (summonInfo.verifyInfo = summonInfo.verifyInfo);
		ServiceProxy.Instance.Get<SummonService>().SendCreateSummon(owner.GetEntity<AliveEntity>().data.UUID, sourceUid, summonInfo, itemData.aliveProperty);
		if (summonInfo.summonCountType == ESummonCountType.SummonTempData)
		{
			if (Macro.IsBattleSimulator)
			{
				CreateSummonItem(itemData, generateType);
			}
			else
			{
				Singleton<EntityManager>.p_instance.m_preItemData.Add(customBattleVerifyInfo.battleIndex, itemData);
			}
		}
		else
		{
			CreateSummonItem(itemData, generateType);
		}
	}

	public static int CreateSummonItem(ItemData itemData, ESummonGenerateType generateType, Action<EntityHandle> callBack = null)
	{
		PreloadItemComponent preloadItemComponent = ClassManager.Get<PreloadItemComponent>();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(itemData.entityId, preloadItemComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(itemData.entityId);
		CreateSummonItem(preloadItemComponent, itemData, generateType, callBack).Forget();
		return itemData.entityId;
	}

	private static async UniTask CreateSummonItem(PreloadItemComponent preloadCom, ItemData itemData, ESummonGenerateType generateType, Action<EntityHandle> callBack = null)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.PreloadItem(itemData.entityId, itemData.configId, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(itemData.entityId);
		Singleton<EntityManager>.p_instance.m_preloadDic.Remove(itemData.entityId);
		itemData.SetControllerHash(preloadCom.controllerHash);
		bool preloadSkillCreated = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(itemData, () =>
		{
			preloadSkillCreated = true;
		});
		if (!preloadSkillCreated)
		{
			await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
		}
		ItemHandler handler = ClassManager.Get<ItemHandler>();
		EntityHandle entityHandle = ((generateType != ESummonGenerateType.DirectlyGenerate) ? (await PreGenerateItemEntityHandle(itemData, handler)) : (await GenerateItemEntityHandle(itemData, handler)));
		if (entityHandle == null)
		{
			return;
		}
		ItemEntity entity = entityHandle.GetEntity<ItemEntity>();
		itemData.SetPosition(itemData.bornPos);
		itemData.SetRotation(itemData.bornRot);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(itemData.entityId);
		Singleton<EntityManager>.p_instance.m_itemDic.Add(entity.data.entityId, entityHandle);
		Singleton<EntityManager>.p_instance.m_itemList.Add(entityHandle);
		Collider componentInChildren = itemData.transform.gameObject.GetComponentInChildren<Collider>();
		if (componentInChildren != null && (itemData.itemConfig.barrier || componentInChildren is MeshCollider))
		{
			componentInChildren.isTrigger = !itemData.itemConfig.barrier;
		}
		callBack?.Invoke(entityHandle);
		itemData.banishProperty.SetCanBeCollided("SummonConfig", (!itemData.itemConfig.canBeAttacked) ? MixBool.ETriState.False : MixBool.ETriState.True);
		itemData.banishProperty.SetCanBeSelected(itemData.itemConfig.aiLockCheck);
		ulong battleIndex = itemData.summonProperty.verifyInfo.battleIndex;
		if (Singleton<EntityManager>.p_instance.m_preFailedBattleIndex.Contains(battleIndex))
		{
			if (Singleton<EntityManager>.p_instance.m_preSummons.ContainsKey(battleIndex))
			{
				Singleton<EntityManager>.p_instance.m_preSummons.Remove(battleIndex);
			}
			RemoveEntityWithEntityId(itemData.entityId);
			Singleton<EntityManager>.p_instance.m_preFailedBattleIndex.Remove(battleIndex);
		}
	}

	[AsyncStateMachine(typeof(_003CPreGenerateItemEntityHandle_003Ed__423))]
	private static UniTask<EntityHandle> PreGenerateItemEntityHandle(ItemData itemData, ItemHandler handler)
	{
		_003CPreGenerateItemEntityHandle_003Ed__423 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityHandle>.Create();
		stateMachine.itemData = itemData;
		stateMachine.handler = handler;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGenerateItemEntityHandle_003Ed__424))]
	private static UniTask<EntityHandle> GenerateItemEntityHandle(ItemData itemData, ItemHandler handler)
	{
		_003CGenerateItemEntityHandle_003Ed__424 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityHandle>.Create();
		stateMachine.itemData = itemData;
		stateMachine.handler = handler;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void CreateSummonKiBoMonster(SummonInfo summonInfo, ulong sourceUid, EntityHandle owner, Dictionary<int, BattlePropertyData> attribute, EntityHandle target, ESummonGenerateType generateType)
	{
		CreateKiBoMonsterSummonData createKiBoMonsterSummonData = new CreateKiBoMonsterSummonData
		{
			configID = summonInfo.summonUnitId,
			position = summonInfo.bornPos,
			rotation = summonInfo.rotation,
			campType = summonInfo.campType,
			level = summonInfo.level,
			skillid = summonInfo.skillId,
			skillTrackId = summonInfo.skillTrackId,
			elementId = summonInfo.elementId
		};
		int entityId = GenerateRandomEntityId();
		KiBoMonsterData monsterData = SummonDataCreateFactory.BuildSummonKiBoMonsterData(entityId, createKiBoMonsterSummonData, attribute);
		CustomBattleVerifyInfo verifyInfo = summonInfo.verifyInfo;
		summonInfo.verifyInfo = verifyInfo;
		ServiceProxy.Instance.Get<SummonService>().SendCreateSummon(owner.GetEntity<AliveEntity>().data.UUID, sourceUid, summonInfo, monsterData.aliveProperty);
		monsterData.SetOwner(owner);
		monsterData.SetOwnSkillId(summonInfo.skillId);
		monsterData.CopyPositionRecord(owner.GetEntity<AliveEntity>().data.positionRecord);
		monsterData.summonProperty.SetOwner(owner);
		monsterData.summonProperty.SetCounterId(summonInfo.counterId);
		monsterData.summonProperty.SetFollowOwnerControl(summonInfo.followOwnerControl);
		monsterData.summonProperty.SetVerifyInfo(summonInfo.verifyInfo);
		monsterData.SetLockTarget(target);
		if (Macro.IsBattleSimulator)
		{
			monsterData.SetIsLocalLogic(flag: true);
			monsterData.UUID = GetUUID(monsterData.entityId, 0, 0, FightObjType.FOSummoner);
			owner.GetData<AliveData>().summonProperty.AddSummonedEntity(summonInfo.counterId, monsterData.UUID, summonInfo.summonCountType, 0uL);
		}
		CreateKiBoSummonMonsterEntity(monsterData, (EntityHandle entity) =>
		{
			if (summonInfo.isSkillBornShow && !monsterData.summonProperty.isSkillBornShowEnd)
			{
				if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
				{
					if (BattleRelationUtil.GetFightSetInfoByEntity(owner).UUID == BattleRelationUtil.GetFightSetInfoByEntity(ControllingEntity).UUID)
					{
						entity.GetEntity<AliveEntity>().SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SummonSkillShow);
					}
				}
				else
				{
					entity.GetEntity<AliveEntity>().SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SummonSkillShow);
				}
			}
		}, generateType, createKiBoMonsterSummonData, GetSummonLoadPriority(LoadPriority.High, owner, createKiBoMonsterSummonData.position));
	}

	private static int CreateKiBoSummonMonsterEntity(KiBoMonsterData monsterData, Action<EntityHandle> callBack, ESummonGenerateType generateType, CreateKiBoMonsterSummonData entityData, LoadPriority loadPriority = LoadPriority.High)
	{
		PreloadKiBoMonsterComponent preloadKiBoMonsterComponent = ClassManager.Get<PreloadKiBoMonsterComponent>();
		int entityId = monsterData.entityId;
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadKiBoMonsterComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadKiBoMonsterComponent.Priority = loadPriority;
		CreateKiBoSummonMonsterEntityTask(preloadKiBoMonsterComponent, monsterData, entityData, generateType, callBack).Forget();
		return entityId;
	}

	private static async UniTask CreateKiBoSummonMonsterEntityTask(PreloadKiBoMonsterComponent preloadCom, KiBoMonsterData kiBoMonsterData, CreateKiBoMonsterSummonData data, ESummonGenerateType generateType, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(kiBoMonsterData.entityId, data, null, token);
		kiBoMonsterData.SetControllerHash(preloadCom.GetAnimatorHash());
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(kiBoMonsterData.entityId);
		TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(kiBoMonsterData.configId);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoMonsterData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		RelativeTransform relativeTransform = ClassManager.Get<RelativeTransform>();
		kiBoMonsterData.SetTransform(relativeTransform);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = ((generateType != ESummonGenerateType.DirectlyGenerate) ? (await PreGenerateSummonEntity<KiBoMonsterEntity>(kiBoMonsterData, handler, token)) : (await CreateEntity<KiBoMonsterEntity>(kiBoMonsterData, handler, token)));
		KiBoMonsterEntity kiBoMonsterEntity = entityHandle.GetEntity<KiBoMonsterEntity>();
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(kiBoMonsterData.entityId);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kiBoMonsterEntity.SetWorldPosition(data.position);
		kiBoMonsterData.SetRotation(data.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kiBoMonsterEntity.data.entityId, entityHandle);
		string nestKiboCampOutlinePathByCamp = GetNestKiboCampOutlinePathByCamp(data.campType, data.flashParam);
		kiBoMonsterEntity.m_outLineEffect = EffectManager.GetEffectHandleRef(nestKiboCampOutlinePathByCamp, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(relativeTransform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(kiBoMonsterEntity.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kiBoMonsterEntity.data.campType, kiBoMonsterEntity.data.entityType, effectRef);
			e.Play();
		});
		callBack?.Invoke(entityHandle);
	}

	[BlackList]
	public static void CreateSummonKiBoPet(SummonInfo summonInfo, ulong sourceUid, EntityHandle owner, Dictionary<int, BattlePropertyData> attribute, EntityHandle target, ESummonGenerateType generateType)
	{
		CreateKiBoPetSummonData data = new CreateKiBoPetSummonData
		{
			uuid = 0uL,
			position = summonInfo.bornPos,
			petID = summonInfo.summonUnitId,
			rotation = summonInfo.rotation,
			campType = summonInfo.campType,
			level = summonInfo.level,
			playerNetworkState = EPlayerNetworkState.LocalControlled,
			skillid = summonInfo.skillId,
			skillTrackId = summonInfo.skillTrackId,
			elementId = summonInfo.elementId
		};
		KiBoData kiBoData = SummonDataCreateFactory.BuildSummonKiBoPetData(GenerateRandomEntityId(), data);
		kiBoData.SetIsLocalLogic(flag: true);
		kiBoData.SetOwner(owner);
		kiBoData.SetOwnSkillId(summonInfo.skillId);
		kiBoData.CopyPositionRecord(owner.GetEntity<AliveEntity>().data.positionRecord);
		kiBoData.summonProperty.SetOwner(owner);
		kiBoData.summonProperty.SetCounterId(summonInfo.counterId);
		kiBoData.summonProperty.SetFollowOwnerControl(summonInfo.followOwnerControl);
		kiBoData.SetLockTarget(target);
		kiBoData.summonProperty.SetSummonCountType(summonInfo.summonCountType);
		kiBoData.summonProperty.SetVerifyInfo(summonInfo.verifyInfo);
		CustomBattleVerifyInfo verifyInfo = summonInfo.verifyInfo;
		summonInfo.verifyInfo = verifyInfo;
		ServiceProxy.Instance.Get<SummonService>().SendCreateSummon(owner.GetEntity<AliveEntity>().data.UUID, sourceUid, summonInfo, kiBoData.aliveProperty);
		if (Macro.IsBattleSimulator)
		{
			kiBoData.SetIsLocalLogic(flag: true);
			kiBoData.UUID = GetUUID(kiBoData.entityId, 0, 0, FightObjType.FOSummoner);
			owner.GetEntity<AliveEntity>().data.summonProperty.AddSummonedEntity(summonInfo.counterId, kiBoData.UUID, summonInfo.summonCountType, 0uL);
		}
		owner.GetEntity<AliveEntity>().data.SetEntityCategoryType(EEntityCategoryType.Battle);
		CreateSummonKiBoPetEntity(data, kiBoData, generateType, null, GetSummonLoadPriority(LoadPriority.High, owner, data.position));
	}

	[BlackList]
	public static int CreateSummonKiBoPetEntity(CreateKiBoPetSummonData data, KiBoData kiBoData, ESummonGenerateType generateType, Action<EntityHandle> callBack, LoadPriority loadPriority = LoadPriority.High)
	{
		if (TDBaseTable<TDPetTable, TDPet, int>.GetData(data.petID) == null)
		{
			return -1;
		}
		int num = GenerateRandomEntityId();
		PreloadKiBoEntityComponent preloadKiBoEntityComponent = ClassManager.Get<PreloadKiBoEntityComponent>();
		preloadKiBoEntityComponent.Priority = loadPriority;
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadKiBoEntityComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateSummonKiBoPetEntityTask(preloadKiBoEntityComponent, kiBoData, data, generateType, callBack).Forget();
		return num;
	}

	private static async UniTask CreateSummonKiBoPetEntityTask(PreloadKiBoEntityComponent preloadCom, KiBoData kiBoData, CreateKiBoPetSummonData data, ESummonGenerateType generateType, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(kiBoData.entityId, data, null, token);
		kiBoData.SetControllerHash(preloadCom.GetAnimatorHash());
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(kiBoData.entityId);
		bool waitSkillLoaded = false;
		preloadCom.childPreload = PreloadSkillComponent.Create(kiBoData, () =>
		{
			waitSkillLoaded = true;
		});
		if (!waitSkillLoaded)
		{
			await UniTask.WaitUntil(() => waitSkillLoaded, PlayerLoopTiming.Update, token);
		}
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = ((generateType != ESummonGenerateType.DirectlyGenerate) ? (await PreGenerateSummonEntity<KiBoEntity>(kiBoData, handler, token)) : (await CreateEntity<KiBoEntity>(kiBoData, handler, token)));
		KiBoEntity kibo = entityHandle.GetEntity<KiBoEntity>();
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle).layer = LayerMask.NameToLayer("Character");
		kibo.SetPosition(data.position);
		kibo.SetRotation(data.rotation);
		ORCAMoveManager.AddAgent(entityHandle);
		Simulator.Instance.setAgentPosition(kiBoData.rvoId, new RVOFix.Vector2(kiBoData.transform.position.x, kiBoData.transform.position.z));
		Singleton<EntityManager>.p_instance.m_kiBoEntityList.Add(entityHandle);
		Singleton<EntityManager>.p_instance.m_kiBoEntityDic.Add(kibo.data.entityId, entityHandle);
		string nestKiboCampOutlinePathByCamp = GetNestKiboCampOutlinePathByCamp(data.campType, kiBoData.flashParam);
		kibo.m_outLineEffect = EffectManager.GetEffectHandleRef(nestKiboCampOutlinePathByCamp, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(kiBoData.transform.GetRawTransform());
			e.transform.localScale = Vector3.one;
			e.Bind(kibo.model, kiBoData.transform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, kibo.data.campType, kibo.data.entityType, effectRef);
			e.Play();
		});
		callBack?.Invoke(entityHandle);
	}

	private static LoadPriority GetSummonLoadPriority(LoadPriority basePriority, EntityHandle owner, Vector3 bornPos)
	{
		if (owner != null && owner.IsValid())
		{
			AliveEntity entity = owner.GetEntity<AliveEntity>();
			if (entity != null && entity.data.isMainControl)
			{
				return AssetLoadPriority.GetDynamicObjectLoadPriority(basePriority, 0f);
			}
			if (owner.entity != null && owner.entity.AOIDist2D >= 0f)
			{
				return AssetLoadPriority.GetDynamicObjectLoadPriority(basePriority, owner.entity.AOIDist2D);
			}
		}
		return AssetLoadPriority.GetDynamicObjectLoadPrioritySqr(basePriority, WorldHelper.GetSqrDistanceToMainPlayerXZ(bornPos));
	}

	[BlackList]
	public static void CreateSummonMonster(SummonInfo summonInfo, ulong sourceUid, EntityHandle owner, Dictionary<int, BattlePropertyData> attribute, EntityHandle target, ESummonGenerateType generateType)
	{
		CreateSummonMonsterData data = default;
		data.skillLevel = SummonPropertyCreateFactory.GetSkillLevel(summonInfo.skillId, owner);
		data.configID = summonInfo.summonUnitId;
		data.position = summonInfo.bornPos;
		data.rotation = summonInfo.rotation;
		data.campType = summonInfo.campType;
		data.lv = summonInfo.level;
		data.skillid = summonInfo.skillId;
		data.elementId = summonInfo.elementId;
		data.skillTrackId = summonInfo.skillTrackId;
		data.skillid = summonInfo.skillId;
		data.skillTrackId = summonInfo.skillTrackId;
		data.elementId = summonInfo.elementId;
		int entityId = GenerateRandomEntityId();
		MonsterData monsterData = SummonDataCreateFactory.BuildSummonMonsterData(entityId, data, attribute);
		CustomBattleVerifyInfo verifyInfo = summonInfo.verifyInfo;
		summonInfo.verifyInfo = verifyInfo;
		monsterData.SetOwner(owner);
		monsterData.SetOwnSkillId(summonInfo.skillId);
		monsterData.CopyPositionRecord(owner.GetEntity<AliveEntity>().data.positionRecord);
		monsterData.summonProperty.SetOwner(owner);
		monsterData.summonProperty.SetCounterId(summonInfo.counterId);
		monsterData.summonProperty.SetVerifyInfo(summonInfo.verifyInfo);
		monsterData.SetLockTarget(target);
		ServiceProxy.Instance.Get<SummonService>().SendCreateSummon(owner.GetEntity<AliveEntity>().data.UUID, sourceUid, summonInfo, monsterData.aliveProperty);
		if (Macro.IsBattleSimulator)
		{
			monsterData.SetIsLocalLogic(flag: true);
			monsterData.UUID = GetUUID(monsterData.entityId, 0, 0, FightObjType.FOSummoner);
			owner.GetData<AliveData>().summonProperty.AddSummonedEntity(summonInfo.counterId, monsterData.UUID, summonInfo.summonCountType, 0uL);
		}
		CreateSummonMonsterEntity(monsterData, (EntityHandle summonMonster) =>
		{
			if (summonInfo.isSkillBornShow && !monsterData.summonProperty.isSkillBornShowEnd)
			{
				summonMonster.GetEntity<AliveEntity>().SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SummonSkillShow);
			}
		}, generateType, GetSummonLoadPriority(LoadPriority.High, owner, summonInfo.bornPos));
	}

	private static int CreateSummonMonsterEntity(MonsterData monsterData, Action<EntityHandle> callBack, ESummonGenerateType generateType, LoadPriority loadPriority = LoadPriority.High)
	{
		PreloadMonsterComponent preloadMonsterComponent = ClassManager.Get<PreloadMonsterComponent>();
		int entityId = monsterData.entityId;
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadMonsterComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadMonsterComponent.Priority = loadPriority;
		CreateSummonMonsterEntityTask(preloadMonsterComponent, monsterData, generateType, callBack).Forget();
		return entityId;
	}

	private static async UniTask CreateSummonMonsterEntityTask(PreloadMonsterComponent preloadCom, MonsterData monsterData, ESummonGenerateType generateType, Action<EntityHandle> callBack)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		CreateMonsterData data = new CreateMonsterData
		{
			configID = monsterData.configId
		};
		try
		{
			await preloadCom.Preload(monsterData.entityId, data, null, null, token);
		}
		catch (OperationCanceledException)
		{
			ClassManager.Free(monsterData);
			throw;
		}
		monsterData.SetControllerHash(preloadCom.GetAnimatorHash());
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(monsterData.entityId);
		if (!Macro.MONSTER_SKILL_BATTLE_PRELOAD)
		{
			try
			{
				bool preloadSkillCreated = false;
				preloadCom.childPreload = PreloadSkillComponent.Create(monsterData, () =>
				{
					preloadSkillCreated = true;
				}, preloadCom.Priority);
				if (!preloadSkillCreated)
				{
					await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, token);
				}
				if (Macro.isInitEntityAsync)
				{
					await UniTask.Yield(token);
				}
			}
			catch (OperationCanceledException)
			{
				ClassManager.Free(monsterData);
				throw;
			}
		}
		monsterData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		monsterData.SetTransform(transform);
		MonsterHandler handler = ClassManager.Get<MonsterHandler>();
		EntityHandle enemyHandle = ((generateType != ESummonGenerateType.DirectlyGenerate) ? (await PreGenerateSummonEntity<MonsterEntity>(monsterData, handler, token)) : (await CreateEntity<MonsterEntity>(monsterData, handler, token)));
		MonsterEntity monster = enemyHandle.GetEntity<MonsterEntity>();
		enemyHandle.GetEntity<AliveEntity>().model.gameObject.SetActive(value: true);
		if (Macro.isInitEntityAsync)
		{
			await monster.CutToBattleAsync(token);
		}
		else
		{
			monster.CutToBattle();
		}
		monster.SetPosition(monsterData.bornPos);
		monster.SetRotation(monsterData.bornRot);
		monster.SafeSetPosition(monsterData.bornPos);
		callBack?.Invoke(enemyHandle);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(monsterData.entityId);
	}

	[BlackList]
	public static void SyncCreateSummonEntity(ulong ownerUid, Protocal.Cs.SummonInfo summonInfo)
	{
		if (summonInfo == null)
		{
			return;
		}
		EntityHandle aliveEntityByUUIDFast = GetAliveEntityByUUIDFast(ownerUid);
		if (aliveEntityByUUIDFast != null && aliveEntityByUUIDFast.IsValid())
		{
			switch (summonInfo.summonType)
			{
			case SummonType.Monster:
				SyncCreateSummonMonster(summonInfo, aliveEntityByUUIDFast);
				break;
			case SummonType.Item:
				SyncCreateSummonItem(summonInfo, aliveEntityByUUIDFast);
				break;
			case SummonType.Independent:
				CreateRemoteIndependentSkill(ownerUid, summonInfo);
				break;
			case SummonType.KiboMonster:
				SyncCreateSummonKiBoMonster(summonInfo, aliveEntityByUUIDFast);
				break;
			case SummonType.KiboPet:
				SyncCreateSummonKiBoPet(summonInfo, aliveEntityByUUIDFast);
				break;
			}
		}
	}

	[BlackList]
	public static int SyncCreateSummonKiBoPet(Protocal.Cs.SummonInfo summonInfo, EntityHandle owner)
	{
		CreateKiBoPetSummonData data = new CreateKiBoPetSummonData
		{
			petID = (int)summonInfo.configId,
			position = new Vector3((float)summonInfo.posX / 100f, (float)summonInfo.posY / 100f, (float)summonInfo.posZ / 100f),
			rotation = Quaternion.Euler((float)summonInfo.dirX / 100f, (float)summonInfo.dirY / 100f, (float)summonInfo.dirZ / 100f),
			uuid = summonInfo.unitId,
			campType = owner.GetEntity<AliveEntity>().data.campType,
			level = (int)summonInfo.lv,
			skillid = (int)summonInfo.skillId,
			skillTrackId = summonInfo.skillTrackId,
			elementId = (int)summonInfo.elementId,
			playerNetworkState = ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(summonInfo.unitId)
		};
		KiBoData kiBoData = SummonDataCreateFactory.BuildSummonKiBoPetData(GenerateRandomEntityId(), data);
		kiBoData.SetOwner(owner);
		kiBoData.summonProperty.SetOwner(owner);
		kiBoData.SetOwnSkillId((int)summonInfo.skillId);
		kiBoData.summonProperty.SetOwner(owner);
		kiBoData.UUID = summonInfo.unitId;
		kiBoData.summonProperty.SetSummonTime(kiBoData.summonProperty.totalTime - ServiceProxy.Instance.Get<SummonService>().GetLifeTime(summonInfo.unitId));
		owner.GetEntity<AliveEntity>().data.SetEntityCategoryType(EEntityCategoryType.Battle);
		summonInfo.Release();
		return CreateSummonKiBoPetEntity(data, kiBoData, ESummonGenerateType.DirectlyGenerate, null);
	}

	[BlackList]
	public static int SyncCreateSummonItem(Protocal.Cs.SummonInfo summonInfo, EntityHandle owner)
	{
		CreateItemData data = default;
		data.configID = (int)summonInfo.configId;
		data.position = new Vector3((float)summonInfo.posX / 100f, (float)summonInfo.posY / 100f, (float)summonInfo.posZ / 100f);
		data.level = (int)summonInfo.lv;
		data.skillLevel = SummonPropertyCreateFactory.GetSkillLevel((int)summonInfo.skillId, owner);
		data.rotation = Quaternion.Euler((float)summonInfo.dirX / 100f, (float)summonInfo.dirY / 100f, (float)summonInfo.dirZ / 100f);
		data.injectAttrs = new List<AttrInfo>();
		data.networkState = EPlayerNetworkState.RemoteControlled;
		data.owner = owner;
		data.skillid = (int)summonInfo.skillId;
		data.skillTrackId = summonInfo.skillTrackId;
		data.elementId = (int)summonInfo.elementId;
		data.networkState = ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(summonInfo.unitId);
		data.campType = owner.GetEntity<AliveEntity>().data.campType;
		ItemData itemData = SummonDataCreateFactory.BuildSummonItemData(GenerateRandomEntityId(), data, null);
		itemData.UUID = summonInfo.unitId;
		itemData.SetAliveState(EEntityAliveState.Alive);
		itemData.SetOwner(owner);
		itemData.summonProperty.SetOwner(owner);
		itemData.SetOwnSkillId((int)summonInfo.skillId);
		itemData.summonProperty.SetSummonTime(itemData.summonProperty.totalTime - ServiceProxy.Instance.Get<SummonService>().GetLifeTime(summonInfo.unitId));
		summonInfo.Release();
		return CreateSummonItem(itemData, ESummonGenerateType.DirectlyGenerate);
	}

	[BlackList]
	public static int SyncCreateSummonMonster(Protocal.Cs.SummonInfo summonInfo, EntityHandle owner)
	{
		MonsterData monsterData = SummonDataCreateFactory.BuildSummonMonsterData(data: new CreateSummonMonsterData
		{
			skillLevel = SummonPropertyCreateFactory.GetSkillLevel((int)summonInfo.skillId, owner),
			configID = (int)summonInfo.configId,
			position = new Vector3((float)summonInfo.posX / 100f, (float)summonInfo.posY / 100f, (float)summonInfo.posZ / 100f),
			rotation = Quaternion.Euler((float)summonInfo.dirX / 100f, (float)summonInfo.dirY / 100f, (float)summonInfo.dirZ / 100f),
			campType = owner.GetEntity<AliveEntity>().data.campType,
			lv = (int)summonInfo.lv,
			skillid = (int)summonInfo.skillId,
			skillTrackId = summonInfo.skillTrackId,
			elementId = (int)summonInfo.elementId,
			networkState = ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(summonInfo.unitId)
		}, entityId: GenerateRandomEntityId(), attrInfos: null);
		monsterData.UUID = summonInfo.unitId;
		monsterData.SetOwner(owner);
		monsterData.summonProperty.SetOwner(owner);
		monsterData.SetOwnSkillId((int)summonInfo.skillId);
		monsterData.summonProperty.SetSummonTime(monsterData.summonProperty.totalTime - ServiceProxy.Instance.Get<SummonService>().GetLifeTime(summonInfo.unitId));
		summonInfo.Release();
		return CreateSummonMonsterEntity(monsterData, null, ESummonGenerateType.DirectlyGenerate);
	}

	[BlackList]
	public static int SyncCreateSummonKiBoMonster(Protocal.Cs.SummonInfo summonInfo, EntityHandle owner)
	{
		CreateKiBoMonsterSummonData createKiBoMonsterSummonData = new CreateKiBoMonsterSummonData
		{
			configID = (int)summonInfo.configId,
			position = new Vector3((float)summonInfo.posX / 100f, (float)summonInfo.posY / 100f, (float)summonInfo.posZ / 100f),
			rotation = Quaternion.Euler((float)summonInfo.dirX / 100f, (float)summonInfo.dirY / 100f, (float)summonInfo.dirZ / 100f),
			campType = owner.GetEntity<AliveEntity>().data.campType,
			level = (int)summonInfo.lv,
			skillid = (int)summonInfo.skillId,
			skillTrackId = summonInfo.skillTrackId,
			elementId = (int)summonInfo.elementId,
			networkState = ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(summonInfo.unitId)
		};
		KiBoMonsterData kiBoMonsterData = SummonDataCreateFactory.BuildSummonKiBoMonsterData(GenerateRandomEntityId(), createKiBoMonsterSummonData, null);
		kiBoMonsterData.UUID = summonInfo.unitId;
		kiBoMonsterData.SetOwner(owner);
		kiBoMonsterData.summonProperty.SetOwner(owner);
		kiBoMonsterData.SetOwnSkillId((int)summonInfo.skillId);
		kiBoMonsterData.summonProperty.SetSummonTime(kiBoMonsterData.summonProperty.totalTime - ServiceProxy.Instance.Get<SummonService>().GetLifeTime(summonInfo.unitId));
		summonInfo.Release();
		return CreateKiBoSummonMonsterEntity(kiBoMonsterData, null, ESummonGenerateType.DirectlyGenerate, createKiBoMonsterSummonData);
	}

	public static void ClearSummonItems(ulong ownerId)
	{
		List<ulong> list = UnityEngine.Rendering.ListPool<ulong>.Get();
		list.Clear();
		foreach (ulong key in Singleton<EntityManager>.p_instance.m_EntityUUIDDic.Keys)
		{
			EntityHandle aliveEntityByUUID = GetAliveEntityByUUID(key);
			if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
			{
				continue;
			}
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			if (entity.data.summonProperty.IsSummon())
			{
				EntityHandle owner = entity.data.owner;
				if (owner != null && owner.IsValid() && owner.GetData<AliveData>().UUID == ownerId)
				{
					list.Add(key);
				}
			}
		}
		foreach (ulong item in list)
		{
			EntityHandle aliveEntityByUUID2 = GetAliveEntityByUUID(item);
			if (aliveEntityByUUID2 != null && aliveEntityByUUID2.IsValid())
			{
				RemoveEntityWithEntityId(aliveEntityByUUID2.GetEntity<AliveEntity>().data.entityId);
			}
		}
		list.Clear();
		UnityEngine.Rendering.ListPool<ulong>.Release(list);
	}

	public static void ClearSummons()
	{
		foreach (ItemData value in Singleton<EntityManager>.p_instance.m_preItemData.Values)
		{
			ClassManager.Free(value);
		}
		Singleton<EntityManager>.p_instance.m_preSummons.Clear();
		Singleton<EntityManager>.p_instance.m_preItemData.Clear();
		Singleton<EntityManager>.p_instance.m_preBattleIndexToUUID.Clear();
		Singleton<EntityManager>.p_instance.m_preFailedBattleIndex.Clear();
		List<int> list = UnityEngine.Rendering.ListPool<int>.Get();
		list.Clear();
		foreach (EntityHandle value2 in Singleton<EntityManager>.p_instance.m_entityIdDic.Values)
		{
			AliveEntity entity = value2.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && entity.data.summonProperty.IsSummon())
			{
				list.Add(entity.data.entityId);
			}
		}
		foreach (int item in list)
		{
			EntityHandle entity2 = GetEntity(item);
			if (entity2 != null && entity2.IsValid())
			{
				RemoveEntityWithEntityId(entity2.GetEntity<AliveEntity>().data.entityId);
			}
		}
		list.Clear();
		UnityEngine.Rendering.ListPool<int>.Release(list);
	}

	public static void OnCreateSummonSuccess(ulong battleIndex, ulong uuid)
	{
		if (Singleton<EntityManager>.p_instance.m_preSummons.TryGetValue(battleIndex, out var value))
		{
			Singleton<EntityManager>.p_instance.m_preSummons.Remove(battleIndex);
			try
			{
				AliveEntity entity = value.GetEntity<AliveEntity>();
				AliveData data = value.GetData<AliveData>();
				data.banishProperty.SetCanBeCollided("SummonCreate", MixBool.ETriState.None);
				data.banishProperty.SetCanBeSelected(b: true);
				bool flag = data.UUID == 0L && data.playerNetworkState == EPlayerNetworkState.RemoteControlled;
				value.GetData<AliveData>().UUID = uuid;
				data.SetPlayerNetworkState(ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(uuid));
				if (entity is MonsterEntity monsterEntity)
				{
					monsterEntity.RefreshEnemyGroupControlState();
					if (flag)
					{
						monsterEntity.RestoreSummonMovementAfterCreateAck();
					}
				}
				Singleton<EntityManager>.p_instance.m_EntityUUIDDic.Add(uuid, value);
				entity.OnBorn();
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (Singleton<EntityManager>.p_instance.m_preItemData.TryGetValue(battleIndex, out var value2))
		{
			value2.UUID = uuid;
			value2.SetPlayerNetworkState(ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(uuid));
			Singleton<EntityManager>.p_instance.m_preItemData.Remove(battleIndex);
			CreateSummonItem(value2, ESummonGenerateType.DirectlyGenerate);
		}
		else
		{
			Singleton<EntityManager>.p_instance.m_preBattleIndexToUUID.Add(battleIndex, uuid);
		}
	}

	public static void OnCreateSummonFailed(ulong battleIndex)
	{
		AbortPendingSummon(battleIndex);
	}

	private static void AbortPendingSummon(ulong battleIndex)
	{
		ItemData value2;
		if (Singleton<EntityManager>.p_instance.m_preSummons.TryGetValue(battleIndex, out var value))
		{
			RemoveEntityWithEntityId(value.GetEntity<AliveEntity>().data.entityId);
			Singleton<EntityManager>.p_instance.m_preSummons.Remove(battleIndex);
		}
		else if (Singleton<EntityManager>.p_instance.m_preItemData.TryGetValue(battleIndex, out value2))
		{
			ClassManager.Free(value2);
			Singleton<EntityManager>.p_instance.m_preItemData.Remove(battleIndex);
		}
	}

	[BlackList]
	public static bool HasPreSummon(ulong battleIndex)
	{
		if (!Singleton<EntityManager>.p_instance.m_preSummons.ContainsKey(battleIndex))
		{
			return Singleton<EntityManager>.p_instance.m_preItemData.ContainsKey(battleIndex);
		}
		return true;
	}

	public static bool IsSummonCreateFailed(ulong battleIndex)
	{
		return Singleton<EntityManager>.p_instance.m_preFailedBattleIndex.Contains(battleIndex);
	}

	[BlackList]
	public static void CreateSummonEntity(SummonInfo summonInfo, EntityHandle owner, Dictionary<int, BattlePropertyData> attribute, EntityHandle target = null)
	{
		ulong uUID = owner.GetEntity<AliveEntity>().data.UUID;
		switch (summonInfo.summonType)
		{
		case ESummonedEntityType.Enemy:
			CreateSummonMonster(summonInfo, uUID, owner, attribute, target, GetSummonGenerateType());
			break;
		case ESummonedEntityType.Item:
			CreateSummonItem(summonInfo, uUID, owner, attribute, target, GetSummonGenerateType());
			break;
		case ESummonedEntityType.KiBoMonster:
			CreateSummonKiBoMonster(summonInfo, uUID, owner, attribute, target, GetSummonGenerateType());
			break;
		case ESummonedEntityType.KiBoPet:
			CreateSummonKiBoPet(summonInfo, uUID, owner, attribute, target, GetSummonGenerateType());
			break;
		}
	}

	private static ESummonGenerateType GetSummonGenerateType()
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboRingSimulator || Macro.IsKiboDuelSimulator)
		{
			return ESummonGenerateType.DirectlyGenerate;
		}
		return ESummonGenerateType.PreGenerate;
	}

	[BlackList]
	public static void DelayCreateSummonEntity(SummonInfo summonInfo, EntityHandle owner, Dictionary<int, BattlePropertyData> attribute, EntityHandle target, int skillId, int delayTimeMs)
	{
		float interval = (float)delayTimeMs * 0.001f;
		TimerMgr.instance.Once((float dt) =>
		{
			if (owner.IsValid() && !owner.entity.IsWaitDelete())
			{
				AliveEntity entity = owner.GetEntity<AliveEntity>();
				if (entity != null && entity.isAlive)
				{
					ServiceProxy.Instance.Get<BattleVerifyService>().LogSummonInfo(skillId, summonInfo.verifyInfo);
					CreateSummonEntity(summonInfo, owner, attribute, target);
				}
			}
		}, interval, "DelaySummon");
	}

	[AsyncStateMachine(typeof(_003CPreGenerateSummonEntity_003Ed__456<>))]
	private static UniTask<EntityHandle> PreGenerateSummonEntity<T>(BaseData data, BaseHandler handler, CancellationToken? _token = null) where T : Entity
	{
		_003CPreGenerateSummonEntity_003Ed__456<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityHandle>.Create();
		stateMachine.data = data;
		stateMachine.handler = handler;
		stateMachine._token = _token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static int CreateUIHeroEntity(CreateUIHeroEntityData data, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<UIHeroEntityData> OnUIHeroEntityDataReady = null)
	{
		PreloadUIHeroEntityCompnent preloadUIHeroEntityCompnent = ClassManager.Get<PreloadUIHeroEntityCompnent>();
		preloadUIHeroEntityCompnent.animatorControllerType = data.animatorType;
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadUIHeroEntityCompnent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateUIHeroEntityTask(preloadUIHeroEntityCompnent, num, data, callBack, OnUIHeroEntityDataReady).Forget();
		return num;
	}

	private static async UniTask CreateUIHeroEntityTask(PreloadUIHeroEntityCompnent preloadCom, int entityID, CreateUIHeroEntityData data, Action<EntityHandle> callBack, Action<UIHeroEntityData> OnUIHeroEntityDataReady = null)
	{
		if (string.IsNullOrEmpty(data.modelPath))
		{
			MJLog.LogError("CreateUIHeroEntityTask modelPath为空，中断创建 heroConfigId:{0} unitId:{1}", data.heroConfigId, data.unitId, ELogModule.Entity);
			Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
			Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
			preloadCom.DelayFree();
			UnpreloadComponent.UnmarkReference(entityID);
			callBack?.Invoke(null);
			return;
		}
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityID, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		if (Singleton<EntityManager>.p_instance.m_preloadDic.ContainsKey(entityID))
		{
			Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
		}
		if (preloadCom.cancelPreload)
		{
			preloadCom.DelayFree();
			UnpreloadComponent.UnmarkReference(entityID);
			return;
		}
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		UIHeroEntityData uIHeroEntityData = ClassManager.Get<UIHeroEntityData>();
		uIHeroEntityData.heroConfigId = data.heroConfigId;
		uIHeroEntityData.playerId = data.playerId;
		uIHeroEntityData.avatarData = data.avatarData;
		uIHeroEntityData.unitId = data.unitId;
		uIHeroEntityData.modelPath = data.modelPath;
		uIHeroEntityData.animatorControllerType = data.animatorType;
		uIHeroEntityData.animatorTimelineType = (int)preloadCom.animatorTimelineType;
		uIHeroEntityData.entityEntranceType = data.entityEntranceType;
		uIHeroEntityData.Init(entityID);
		uIHeroEntityData.SetEntityType(EEntityType.UIHeroEntity);
		uIHeroEntityData.SetUnitConfig(data2);
		uIHeroEntityData.SetControllerHash(preloadCom.GetAnimatorHash());
		uIHeroEntityData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		uIHeroEntityData.SetCampType(ECampType.Player);
		uIHeroEntityData.SetConfigName(data.name);
		uIHeroEntityData.banishProperty.SetCanBeSelected(b: true);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		uIHeroEntityData.SetTransform(transform);
		uIHeroEntityData.IsIgnorePause = true;
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		OnUIHeroEntityDataReady?.Invoke(uIHeroEntityData);
		EntityHandle entityHandle = await CreateEntity<UIHeroEntity>(uIHeroEntityData, handler, token);
		_ = entityHandle?.entity;
		if (entityHandle == null)
		{
			MJLog.LogError("CreateUIHeroEntityTask CreateEntity失败，中断后续流程 heroConfigId:{0} unitId:{1}", data.heroConfigId, data.unitId, ELogModule.Entity);
			callBack?.Invoke(null);
		}
		else
		{
			Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
			Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
			callBack?.Invoke(entityHandle);
		}
	}

	public static void ClearUIHeroEntity()
	{
		List<EntityHandle> allEntities = GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			foreach (EntityHandle item in allEntities)
			{
				UIHeroEntity entity = item.GetEntity<UIHeroEntity>();
				if (entity != null && entity.data != null)
				{
					value.Add(entity.data.entityId);
				}
			}
			foreach (int item2 in value)
			{
				RemoveEntityWithEntityId(item2);
			}
		}
	}

	public static void ClearUIHeroEntityByConfigId(int configId, int entityId)
	{
		RemoveEntityWithEntityId(entityId);
	}

	public static void LoadUIEntityLodConfig()
	{
		TryLoadUIEntityLodConfig();
	}

	private static bool TryLoadUIEntityLodConfig()
	{
		if (s_uiEntityLodLoaded)
		{
			return true;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ScriptableObject>("Program/UIConfig/UIEntityLodConfig.asset", EAssetOperationModule.UI);
		if (!assetOperation.Success)
		{
			MJLog.LogError("UIEntityLodConfig.asset资源加载失败: {0}", "Program/UIConfig/UIEntityLodConfig.asset");
			return false;
		}
		UIEntityLodConfig uIEntityLodConfig = assetOperation.GetAsset<ScriptableObject>() as UIEntityLodConfig;
		if (uIEntityLodConfig != null)
		{
			s_uiEntityLodEntries.Clear();
			IReadOnlyList<UIEntityLodConfig.Entry> entries = uIEntityLodConfig.Entries;
			for (int i = 0; i < entries.Count; i++)
			{
				s_uiEntityLodEntries.Add(entries.get_Item(i));
			}
			s_defaultPcLodLv = uIEntityLodConfig.DefaultPcLodLv;
			s_defaultMobileLodLv = uIEntityLodConfig.DefaultMobileLodLv;
			s_uiEntityLodLoaded = true;
		}
		assetOperation.Dispose();
		return s_uiEntityLodLoaded;
	}

	public static PartAsset.LodLv GetUIEntityLodLevel(EUIEntityEntranceType entityEntranceType)
	{
		if (!s_uiEntityLodLoaded)
		{
			MJLog.LogError("UIEntityLodConfig.asset预加载过了!!!!");
			if (!TryLoadUIEntityLodConfig())
			{
				return PartAsset.LodLv.extra;
			}
		}
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		for (int i = 0; i < s_uiEntityLodEntries.Count; i++)
		{
			if (s_uiEntityLodEntries.get_Item(i).entranceType == entityEntranceType)
			{
				if (!isMobilePlatformForUI)
				{
					return s_uiEntityLodEntries.get_Item(i).pcLodLv;
				}
				return s_uiEntityLodEntries.get_Item(i).mobileLodLv;
			}
		}
		if (!isMobilePlatformForUI)
		{
			return s_defaultPcLodLv;
		}
		return s_defaultMobileLodLv;
	}

	public static int GetUIEntityLodLevelInt(EUIEntityEntranceType entityEntranceType)
	{
		return (int)GetUIEntityLodLevel(entityEntranceType);
	}

	public static int CreateUIPetEntity(CreateUIPetEntityData data, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<UIPetEntityData> onUIPetEntityDataReady = null)
	{
		PreloadUIPetEntityComponent preloadUIPetEntityComponent = ClassManager.Get<PreloadUIPetEntityComponent>();
		preloadUIPetEntityComponent.animatorControllerType = data.animatorType;
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadUIPetEntityComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateUIPetEntityTask(preloadUIPetEntityComponent, num, data, callBack, onUIPetEntityDataReady).Forget();
		return num;
	}

	private static async UniTask CreateUIPetEntityTask(PreloadUIPetEntityComponent preloadCom, int entityID, CreateUIPetEntityData data, Action<EntityHandle> callBack, Action<UIPetEntityData> onUIPetEntityDataReady = null)
	{
		CancellationToken token = preloadCom.PrepareCreateEntityCTS().Token;
		await preloadCom.Preload(entityID, data, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		if (Singleton<EntityManager>.p_instance.m_preloadDic.ContainsKey(entityID))
		{
			Singleton<EntityManager>.p_instance.m_preloadDic.Remove(entityID);
		}
		if (preloadCom.cancelPreload)
		{
			preloadCom.DelayFree();
			UnpreloadComponent.UnmarkReference(entityID);
			return;
		}
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
		UIPetEntityData uIPetEntityData = ClassManager.Get<UIPetEntityData>();
		uIPetEntityData.unitId = data.unitId;
		uIPetEntityData.petConfigId = data.petConfigId;
		uIPetEntityData.modelPath = data.modelPath;
		uIPetEntityData.specialParam = data.specialParam;
		uIPetEntityData.flashParam = data.flashParam;
		uIPetEntityData.skinId = data.skinId;
		uIPetEntityData.starColorId = data.starColorId;
		uIPetEntityData.animatorControllerType = data.animatorType;
		uIPetEntityData.animatorTimelineType = (int)preloadCom.animatorTimelineType;
		uIPetEntityData.entityEntranceType = data.entityEntranceType;
		uIPetEntityData.Init(entityID);
		uIPetEntityData.SetEntityType(EEntityType.UIPetEntity);
		uIPetEntityData.SetUnitConfig(data2);
		uIPetEntityData.SetControllerHash(preloadCom.GetAnimatorHash());
		uIPetEntityData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		uIPetEntityData.SetCampType(ECampType.Player);
		uIPetEntityData.SetConfigName(data.name);
		uIPetEntityData.banishProperty.SetCanBeSelected(b: true);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		uIPetEntityData.SetTransform(transform);
		uIPetEntityData.IsIgnorePause = true;
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		onUIPetEntityDataReady?.Invoke(uIPetEntityData);
		EntityHandle entityHandle = await CreateEntity<UIPetEntity>(uIPetEntityData, handler, token);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		Singleton<EntityManager>.p_instance.m_UIPetEntityList.Add(entityHandle);
		if (entityHandle?.entity is UIPetEntity uIPetEntity)
		{
			Singleton<EntityManager>.p_instance.m_UIPetEntityIdDic.set_Item(uIPetEntity.data.entityId, entityHandle);
		}
		callBack?.Invoke(entityHandle);
	}

	public static void ClearUIPetEntity()
	{
		for (int num = Singleton<EntityManager>.p_instance.m_UIPetEntityList.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = Singleton<EntityManager>.p_instance.m_UIPetEntityList.get_Item(num);
			if (entityHandle?.entity != null)
			{
				RemoveEntityWithEntityId(entityHandle.entity.data.entityId);
			}
		}
		Singleton<EntityManager>.p_instance.m_UIPetEntityList.Clear();
		Singleton<EntityManager>.p_instance.m_UIPetEntityIdDic.Clear();
	}

	public static void ClearUIPetEntityByConfigId(int petConfigId, int entityId)
	{
		RemoveEntityWithEntityId(entityId);
		Singleton<EntityManager>.p_instance.m_UIPetEntityIdDic.Remove(entityId);
		Singleton<EntityManager>.p_instance.m_UIPetEntityList.RemoveAll((EntityHandle h) => h != null && h.entity?.data?.entityId == entityId);
	}

	public static EntityHandle GetUIPetEntity(int entityId)
	{
		if (!Singleton<EntityManager>.p_instance.m_UIPetEntityIdDic.TryGetValue(entityId, out var value))
		{
			return null;
		}
		return value;
	}

	private void InitComponents()
	{
		m_ComponentDict = AzurCollectionPool<Dictionary<Type, IEntityManagerComponent>, KeyValuePair<Type, IEntityManagerComponent>>.Get();
		m_EntityManagerData = new EntityManagerData();
		m_EntityManagerData.Init();
	}

	private void ClearComponent()
	{
		foreach (KeyValuePair<Type, IEntityManagerComponent> item in m_ComponentDict)
		{
			item.Value.Stop();
		}
		m_ComponentDict.Clear();
		m_EntityManagerData.Clear();
	}

	public static bool IsEntityHide(EntityHandle entity)
	{
		return Singleton<EntityManager>.p_instance.GetManagerComponent<EntityHideComponent>()?.IsEntityHide(entity) ?? false;
	}

	public static void SetEntityHide(EntityHandle handle, EEntityHideSource source, bool hide, float duration = 0f)
	{
		AzurWorld.visbleMgr.SetEntityVisible(!hide, handle.entity.data.entityId, source);
	}

	public static void SetEntityHide(int entityId, EEntityHideSource source, bool hide, float duration = 0f)
	{
		EntityHandle aliveEntity = GetAliveEntity(entityId);
		if (aliveEntity != null)
		{
			AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				AzurWorld.visbleMgr.SetEntityVisible(!hide, entity.data.entityId, source);
			}
		}
	}

	public static void SetEntityHide(int entityId, int source, bool hide, float duration = 0f)
	{
		SetEntityHide(entityId, (EEntityHideSource)source, hide, duration);
	}

	public static void SetControllingHeroEntityHide(int source, bool hide, float duration = 0f)
	{
		SetEntityHide(ControllingHeroEntity, (EEntityHideSource)source, hide, duration);
	}

	public static void SetControllingPetEntityHide(int source, bool hide, float duration = 0f)
	{
		SetEntityHide(ControllingPetEntity, (EEntityHideSource)source, hide, duration);
	}

	private void ComponentUpdate(float deltaTime)
	{
		foreach (KeyValuePair<Type, IEntityManagerComponent> item in m_ComponentDict)
		{
			item.Value.Update(deltaTime);
		}
	}

	public static int GetResidentEntityId(int worldMapId)
	{
		if (!Singleton<EntityManager>.p_instance.m_oldCreationCache.TryGetValue(worldMapId, out var value))
		{
			return 0;
		}
		return value.entityId;
	}

	public void ResetWorldEntities()
	{
		m_WorldEntityList.Clear();
		m_WorldEntityDict.Clear();
	}

	[BlackList]
	public static int CreateWorldEntity(WorldInstanceCreationData creationData, LoadPriority loadPriority = LoadPriority.Low)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(creationData.spawnerId);
		if (null == data)
		{
			MJLog.LogError("单位没有配置spawner资源，spawner id: {0}", creationData.spawnerId);
			return 0;
		}
		int num = GenerateRandomEntityId();
		WorldEntityCreationCache creationCache = default;
		creationCache.entityId = num;
		creationCache.basicType = data.BasicType;
		creationCache.creationData = creationData;
		creationCache.creationData.objectType = data.GetObjectType();
		CreateWorldEntityTask(data, creationCache, loadPriority).Forget();
		return num;
	}

	private static async UniTask CreateWorldEntityTask(TDWorldSpawner spawnerData, WorldEntityCreationCache creationCache, LoadPriority loadPriority)
	{
		int entityId = creationCache.entityId;
		switch (spawnerData.BasicType)
		{
		case EWorldBasicType.NPC:
			await CreateNPCTask(entityId, spawnerData, creationCache, loadPriority);
			break;
		case EWorldBasicType.Item:
			await CreateItemTask(entityId, spawnerData, creationCache, loadPriority);
			break;
		}
	}

	private static async UniTask CreateItemTask(int entityId, TDWorldSpawner spawnerData, WorldEntityCreationCache creationCache, LoadPriority loadPriority)
	{
		if (null == spawnerData)
		{
			return;
		}
		TDWorldItem resourceData = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(spawnerData.resourceId, showErrorTips: true);
		PreloadWorldItemComponent preloadItem = ClassManager.Get<PreloadWorldItemComponent>();
		preloadItem.Priority = loadPriority;
		creationCache.preloadComponent = preloadItem;
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadItem);
		Singleton<EntityManager>.p_instance.m_CreationCache.Add(entityId, creationCache);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadItem.debugData = creationCache.creationData;
		CancellationToken token = preloadItem.PreparePreloadTaskCTS().Token;
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		await preloadItem.PreloadWorldItem(entityId, resourceData, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		if (!Singleton<EntityManager>.p_instance.m_CreationCache.ContainsKey(entityId))
		{
			return;
		}
		Singleton<EntityManager>.p_instance.m_CreationCache.Remove(entityId);
		WorldInstanceCreationData creationData = creationCache.creationData;
		WorldItemData itemData = GetWorldEntityData<WorldItemData>(creationCache);
		itemData.SetEntityType(WorldHelper.GetEntityTypeByWorldType(creationData.objectType));
		itemData.SetCollisionType(spawnerData.collisionType);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		itemData.SetTransform(transform);
		itemData.SetConfigId(creationData.guid);
		itemData.SetConfigName(spawnerData.name.value);
		itemData.SetLoadPriority(loadPriority);
		if (creationData.serverConfirmedEntity && creationData.entityUUID != 0L)
		{
			itemData.UUID = creationData.entityUUID;
		}
		else if (creationData.guid != 0 && !creationData.dynamic)
		{
			itemData.UUID = GetUUID(0, creationData.guid, 0, FightObjType.FOMapItem);
		}
		else if (creationData.entityUUID != 0L)
		{
			itemData.UUID = creationData.entityUUID;
		}
		if (null != resourceData)
		{
			itemData.modelPath = resourceData.GetResourcePath();
		}
		DataPropertyUtility.InitItemData(itemData, entityId, new WorldItemPropertyInitInfo
		{
			owner = null,
			blueprintId = creationData.blueprintId,
			CampType = ECampType.Neutrality,
			itemLevel = 1
		});
		ItemHandler handler = ClassManager.Get<ItemHandler>();
		EntityHandle entityHandle = await CreateEntity<WorldItemEntity>(itemData, handler, token);
		WorldItemEntity entity = entityHandle.GetEntity<WorldItemEntity>();
		entity.ConvertCollidersLayer();
		Collider componentInChildren = itemData.transform.gameObject.GetComponentInChildren<Collider>();
		if (componentInChildren != null && componentInChildren is MeshCollider)
		{
			componentInChildren.isTrigger = false;
		}
		entity.SetVisible(visible: false);
		itemData.SetWorldScale(creationData.scale);
		itemData.SetElementPropertyType(0);
		itemData.SetPosition(creationData.pos);
		itemData.SetLocalScale(itemData.GetModelScale());
		itemData.SetRotation(creationData.rot);
		if (Macro.isInitEntityAsync)
		{
			await UniTask.Yield(token);
		}
		if (entityHandle != null)
		{
			WorldEntity entity2 = entityHandle.GetEntity<WorldEntity>();
			if (entity2 != null)
			{
				Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
				entity2.Prepare2World(creationCache.creationData.onceGameObject, creationCache.creationData.aoiId);
				Singleton<EntityManager>.p_instance.m_WorldEntityList.Add(entityHandle);
				Singleton<EntityManager>.p_instance.m_WorldEntityDict.Add(entity2.data.entityId, entityHandle);
				creationCache.creationData.callback?.OnWorldInstanceCreated(entity2);
			}
		}
	}

	private static async UniTask CreateNPCTask(int entityId, TDWorldSpawner spawnerData, WorldEntityCreationCache creationCache, LoadPriority loadPriority)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		NPCAnimatorProfile animatorProfile = PreloadNPCComponent.ResolveAnimatorProfile(spawnerData, creationCache.creationData, curWorldId);
		PreloadNPCComponent preloadCom = ClassManager.Get<PreloadNPCComponent>();
		preloadCom.Priority = loadPriority;
		int unitId = spawnerData.resourceId;
		creationCache.preloadComponent = preloadCom;
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(entityId, preloadCom);
		Singleton<EntityManager>.p_instance.m_CreationCache.Add(entityId, creationCache);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(entityId);
		preloadCom.debugData = creationCache.creationData;
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityId, unitId, creationCache.creationData.objectType, null, token, animatorProfile);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityId);
		if (!Singleton<EntityManager>.p_instance.m_CreationCache.ContainsKey(entityId))
		{
			return;
		}
		Singleton<EntityManager>.p_instance.m_CreationCache.Remove(entityId);
		WorldInstanceCreationData creationData = creationCache.creationData;
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		NpcData npcData = GetWorldEntityData<NpcData>(creationCache);
		npcData.SetEntityType(EEntityType.NPC);
		npcData.SetSpecialIdleAnim(creationData.initAction);
		npcData.SetConfigId(unitId);
		npcData.SetConfigName(spawnerData.name.value);
		npcData.SetControllerHash(preloadCom.GetAnimatorHash());
		npcData.SetAnimatorTimelinePreloadPath(preloadCom.GetAnimatorTimelinePreloadPath());
		npcData.SetUnitConfig(data);
		npcData.SetCampType(ECampType.Nature);
		npcData.banishProperty.SetCanBeSelected(b: false);
		npcData.SetCollisionType((spawnerData.collisionType > 0) ? spawnerData.collisionType : 262144);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		npcData.SetTransform(transform);
		npcData.SetWorldScale(creationData.scale);
		npcData.SetLoadPriority(loadPriority);
		if (npcData.worldType == EWorldObjectType.NpcKiBo)
		{
			npcData.aliveProperty.SetBaseAttribute(37, -1f);
			npcData.aliveProperty.SetBaseAttribute(42, -1f);
		}
		NpcHandler handler = ClassManager.Get<NpcHandler>();
		EntityHandle entityHandle = await CreateEntity<NpcEntity>(npcData, handler, token);
		entityHandle.GetEntity<AliveEntity>().model.gameObject.SetActive(value: true);
		entityHandle.GetEntity<AliveEntity>().Transmit(ETransmitType.EntityInitDone, null);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		Collider componentInChildren = npcData.transform.gameObject.GetComponentInChildren<Collider>();
		if (componentInChildren != null && componentInChildren is MeshCollider)
		{
			componentInChildren.isTrigger = false;
		}
		npcData.SetPosition(creationData.pos);
		npcData.SetLocalScale(npcData.GetModelScale());
		npcData.SetRotation(creationData.rot);
		npcData.SetBornPos(creationData.pos);
		EntityHandle entityHandle2 = entityHandle;
		if (entityHandle2 != null)
		{
			WorldEntity entity = entityHandle2.GetEntity<WorldEntity>();
			if (entity != null)
			{
				Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityId);
				entity.Prepare2World(creationCache.creationData.onceGameObject, creationCache.creationData.aoiId);
				Singleton<EntityManager>.p_instance.m_WorldEntityList.Add(entityHandle2);
				Singleton<EntityManager>.p_instance.m_WorldEntityDict.Add(entity.data.entityId, entityHandle2);
				creationCache.creationData.callback?.OnWorldInstanceCreated(entity);
			}
		}
	}

	private static T GetWorldEntityData<T>(WorldEntityCreationCache creationCache) where T : WorldEntityData
	{
		T val = ClassManager.Get<T>();
		val.Init(creationCache.entityId);
		val.SetWorldMapId(creationCache.creationData.guid);
		val.SetWorldUnitId(creationCache.creationData.worldUnitId);
		val.SetDynamic(creationCache.creationData.dynamic);
		val.SetBornPos(creationCache.creationData.pos);
		val.SetWorldType(creationCache.creationData.objectType);
		val.SetWorldBasicType(creationCache.creationData.basicType);
		val.SetSpawnerId(creationCache.creationData.spawnerId);
		val.SetAIId(creationCache.creationData.aiId);
		val.SetBlueprintId(creationCache.creationData.blueprintId);
		val.SetFSMId(creationCache.creationData.fsmId);
		val.SetDisableGraphAutoStart(creationCache.creationData.disableGraphAutoStart);
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(creationCache.creationData.spawnerId);
		if (data != null)
		{
			if (val.AIId == 0 && data.aiTree != 0)
			{
				val.SetAIId(data.aiTree);
			}
			if (val.BlueprintId == 0 && data.blueprint != 0)
			{
				val.SetBlueprintId(data.blueprint);
			}
			if (val.fsmId == 0 && data.fsm != 0)
			{
				val.SetFSMId(data.fsm);
			}
		}
		return val;
	}

	public static List<EntityHandle> GetWorldEntitiesByType(EWorldObjectType type)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle worldEntity in Singleton<EntityManager>.p_instance.m_WorldEntityList)
		{
			if (worldEntity.GetEntity<WorldEntity>().worldData.worldType == type)
			{
				list.Add(worldEntity);
			}
		}
		return list;
	}

	public static void ChangeNpcAnimatorUseLod(bool useLod)
	{
		ChangeAnimatorUseLodArgs changeAnimatorUseLodArgs = ClassManager.Get<ChangeAnimatorUseLodArgs>();
		changeAnimatorUseLodArgs.useLod = useLod;
		foreach (EntityHandle worldEntity in Singleton<EntityManager>.p_instance.m_WorldEntityList)
		{
			worldEntity.entity.Transmit(ETransmitType.ChangeAnimatorUseLod, changeAnimatorUseLodArgs);
		}
		changeAnimatorUseLodArgs.Free();
	}

	public static T GetComponent<T>() where T : class, IEntityManagerComponent
	{
		if (Singleton<EntityManager>.p_instance == null)
		{
			return null;
		}
		return Singleton<EntityManager>.p_instance.GetManagerComponent<T>();
	}

	private T GetManagerComponent<T>() where T : class, IEntityManagerComponent
	{
		if (m_ComponentDict.TryGetValue(typeof(T), out var value))
		{
			return value as T;
		}
		if (!(Activator.CreateInstance(typeof(T)) is IEntityManagerComponent entityManagerComponent))
		{
			return null;
		}
		entityManagerComponent.Init(Singleton<EntityManager>.p_instance.m_EntityManagerData);
		Singleton<EntityManager>.p_instance.m_ComponentDict.Add(typeof(T), entityManagerComponent);
		return entityManagerComponent as T;
	}

	[BlackList]
	[Obsolete("请用新的创建大世界对象方式（由WorldUnitMgr发起）")]
	public static int CreateWorldEntity(WorldEntityCreationData creationData)
	{
		MJLog.LogError("[EntityManager -> CreateWorldEntity] 创建使用的是旧方法!!! 请使用最新的方法进行创建! 检查一下具体是哪一个错误了!!! WorldMapId:{0}", creationData.guid, ELogModule.Entity);
		return -1;
	}

	[BlackList]
	public static int CreateHomeObjectEntity(int objectId, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<HomeObjectEntityData> OnHomeObjectEntityDataReady = null)
	{
		PreloadHomeObjectComponent preloadHomeObjectComponent = ClassManager.Get<PreloadHomeObjectComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadHomeObjectComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateHomeObjectEntityTask(preloadHomeObjectComponent, num, objectId, callBack, OnHomeObjectEntityDataReady).Forget();
		return num;
	}

	[BlackList]
	public static int CreateHomeObjectEntity(int objectId, Action<int> idCallBack, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<HomeObjectEntityData> OnHomeObjectEntityDataReady = null)
	{
		PreloadHomeObjectComponent preloadHomeObjectComponent = ClassManager.Get<PreloadHomeObjectComponent>();
		int num = GenerateRandomEntityId();
		idCallBack?.Invoke(num);
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadHomeObjectComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateHomeObjectEntityTask(preloadHomeObjectComponent, num, objectId, callBack, OnHomeObjectEntityDataReady).Forget();
		return num;
	}

	private static async UniTask CreateHomeObjectEntityTask(PreloadHomeObjectComponent preloadCom, int entityID, int objectId, Action<EntityHandle> callBack, Action<HomeObjectEntityData> OnHomeObjectEntityDataReady = null)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, objectId, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		HomeObjectEntityData homeObjectEntityData = ClassManager.Get<HomeObjectEntityData>();
		homeObjectEntityData.Init(entityID);
		homeObjectEntityData.SetEntityType(EEntityType.HomeObject);
		homeObjectEntityData.SetConfigId(objectId);
		TDHomeObject data = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(objectId);
		homeObjectEntityData.SetHomeObjectConfig(data);
		homeObjectEntityData.SetCampType(ECampType.Player);
		homeObjectEntityData.banishProperty.SetCanBeSelected(b: false);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		homeObjectEntityData.SetTransform(transform);
		homeObjectEntityData.aliveProperty.SetBaseAttribute(37, 3f);
		OnHomeObjectEntityDataReady?.Invoke(homeObjectEntityData);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<HomeObjectEntity>(homeObjectEntityData, handler, token);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		callBack?.Invoke(entityHandle);
	}

	public static int CreateHomeDormFurnitureEntity(int furnitureId, int homeObjectId, Action<EntityHandle> callBack, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, Action<HomeDormFurnitureEntityData> OnHomeDormFurnitureEntityDataReady = null)
	{
		PreloadHomeDormObjectComponent preloadHomeDormObjectComponent = ClassManager.Get<PreloadHomeDormObjectComponent>();
		int num = GenerateRandomEntityId();
		Singleton<EntityManager>.p_instance.m_preloadDic.Add(num, preloadHomeDormObjectComponent);
		Singleton<EntityManager>.p_instance.CreatePreloadMonitor(num);
		CreateHomeDormFurnitureEntityTask(preloadHomeDormObjectComponent, num, furnitureId, homeObjectId, callBack, OnHomeDormFurnitureEntityDataReady).Forget();
		return num;
	}

	private static async UniTask CreateHomeDormFurnitureEntityTask(PreloadHomeDormObjectComponent preloadCom, int entityID, int furnitureId, int homeObjectId, Action<EntityHandle> callBack, Action<HomeDormFurnitureEntityData> OnHomeDormFurnitureEntityDataReady = null)
	{
		CancellationToken token = preloadCom.PreparePreloadTaskCTS().Token;
		await preloadCom.Preload(entityID, homeObjectId, null, token);
		Singleton<EntityManager>.p_instance.RemovePreloadMonitor(entityID);
		HomeDormFurnitureEntityData homeDormFurnitureEntityData = ClassManager.Get<HomeDormFurnitureEntityData>();
		homeDormFurnitureEntityData.Init(entityID);
		homeDormFurnitureEntityData.OnInitData(furnitureId);
		homeDormFurnitureEntityData.SetConfigId(furnitureId);
		homeDormFurnitureEntityData.SetEntityType(EEntityType.HomeDormFurniture);
		homeDormFurnitureEntityData.SetCampType(ECampType.Player);
		homeDormFurnitureEntityData.banishProperty.SetCanBeSelected(b: false);
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		homeDormFurnitureEntityData.SetTransform(transform);
		OnHomeDormFurnitureEntityDataReady?.Invoke(homeDormFurnitureEntityData);
		AliveHandler handler = ClassManager.Get<AliveHandler>();
		EntityHandle entityHandle = await CreateEntity<HomeDormFurnitureEntity>(homeDormFurnitureEntityData, handler, token);
		Singleton<EntityManager>.p_instance.CreateEntityMonitor(entityID);
		Singleton<EntityManager>.p_instance.GenerateEntityGameObject(entityHandle);
		callBack?.Invoke(entityHandle);
	}

	[CompilerGenerated]
	internal static void _003CPreCreateMonsterEntity_003Eg__RollbackRegistrations_007C339_0<T>(ref _003C_003Ec__DisplayClass339_0<T> P_0) where T : Entity
	{
		if (P_0.idRegistered && P_0.data != null)
		{
			Singleton<EntityManager>.p_instance.m_entityIdDic.Remove(P_0.data.entityId);
		}
		if (P_0.listRegistered && P_0.handle != null)
		{
			Singleton<EntityManager>.p_instance.m_entityList.Remove(P_0.handle);
		}
		if (P_0.collecterRegistered && P_0.handle != null)
		{
			Singleton<EntityManager>.p_instance.m_petCollecter.OnlyRemoveByEntity(P_0.handle);
		}
		if (P_0.modRegistered && P_0.handle != null)
		{
			int num = Singleton<EntityManager>.p_instance.FindModEntityIndex(P_0.handle);
			if (num >= 0)
			{
				ClassManager.Free(Singleton<EntityManager>.p_instance.m_modEntityList.get_Item(num));
				Singleton<EntityManager>.p_instance.m_modEntityList.RemoveAt(num);
			}
		}
	}
}
