using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldConst
{
	public class Node
	{
		public const string UNDEFINED = "[Node-Undefined]";

		public const string NPC = "[Node-NPC]";

		public const string ITEM = "[Node-Item]";

		public const string ENEMY = "[Node-Enemy]";

		public const string BREAKABLE_ITEM = "[Node-BreakableItem]";

		public const string ENVIRONMENT = "[Node-Enviroment]";

		public const string BATTLEMONSTER = "[Node-BattleMonster]";

		public const string TASKTRAGET = "[Node-TaskTarget]";

		public const string ENEMYGROUP = "[Node-EnemyGroup]";

		public const string PLAYER = "[Node-Player]";

		public const string OTHERPLATER = "[Node-OtherPlayer]";

		public const string PLAYERPETNODE = "[World-PlayerPetNode]";

		public const string OTHERPLATERPETNODE = "[World-OtherPlayerPetNode]";

		public const string AIRWALL = "[Node-AirWall]";

		public const string REPAIRITEM = "[Node-RepairItem]";

		public const string PLAYERBETA = "[Node-PlayerBeta]";

		public const string PLAYABLE = "[Node-Playable]";

		public const string RANDOMEVT = "[Node-RandomEvt]";

		public const string BATTLEFIELD = "[Node-BattleField]";

		public const string HUDNODE = "[Node-HudNode]";

		public const string STP = "[Node-STPNode]";

		public const string EMP = "[Node-EMPNode]";

		public const string EEP = "[Node-EEPNode]";

		public const string PREPARING = "[Node-Preparing]";

		public const string STORY = "[Node-Story]";

		public const string CACHE = "[Node-Cache]";

		public const string HOMEDORM = "[Node-HomeDorm]";

		public const string PHOTO = "[Node-Photo]";

		public const string WORLDAREA = "[Node-WorldArea]";
	}

	public enum EAzurWorldNodeHideType
	{
		LuaHideScene,
		LuaUIControlHide,
		World,
		ActionTask,
		PlayStory,
		FlightChase,
		UIPageControlHide
	}

	public enum EEEPBlackboardKey
	{
		CreatedWorldUnitId,
		CreatedWorldEntityId,
		CreatedEntityId,
		CustomData1,
		CustomData2,
		CustomData3
	}

	public static class PlayableConfigProperty
	{
		public const string EnemyGroupId = "enemyGroupId";

		public const string EnemyGroupSlotCustomName = "enemyGroupSlotCustomName";

		public const string PlayableUnitId = "PlayableUnitId";

		public const string PlayableObjectId = "PlayableObjectId";

		public const string PlayableCreateWorldMapId = "PlayableCreateWorldMapId";

		public const string ColliderType = "ColliderType";

		public const string ColliderCenterX = "ColliderCenterX";

		public const string ColliderCenterY = "ColliderCenterY";

		public const string ColliderCenterZ = "ColliderCenterZ";

		public const string ColliderRadius = "ColliderRadius";

		public const string ColliderHeight = "ColliderHeight";

		public const string ColliderSizeX = "ColliderSizeX";

		public const string ColliderSizeY = "ColliderSizeY";

		public const string ColliderSizeZ = "ColliderSizeZ";
	}

	public class DynamicsPropertyPath
	{
		public const string RootPath = "Assets/ResourcesAssets/Config/World/DynamicsDesignConfig/";

		public const string LoadRootPath = "Config/World/DynamicsDesignConfig/";

		public const string TemplatePath = "Template/";

		public const string WorldMapPath = "WorldMap/";

		public const string WorldGroupPath = "_Group/";

		public const string DynamicsPropertyPrefix = "Dynamics_{0}.asset";
	}

	public class OverrideGraphParam
	{
		public const string Interact = "Interact";
	}

	public enum BreakItemType
	{
		Default,
		ElementRelated
	}

	public enum BreakItemToolType
	{
		[InspectorName("普通")]
		None,
		[InspectorName("木材")]
		Wood,
		[InspectorName("矿石")]
		Stone
	}

	public enum EPagBigMapOpenMode
	{
		Default = 1,
		UnlockHomeArea,
		UnlockAreaMask
	}

	public enum bigMapModule
	{
		navigation = 1,
		freedom
	}

	public enum EPlayableState
	{
		Stop,
		Running,
		Complete,
		Finish
	}

	public class AnimationStateName
	{
		public const string IDLE = "Idle";

		public const string IDLE_WATER = "Idle_Water";

		public const string IDLE_AIR = "Idle_Air";

		public const string CAN_GROUND = "CanGround";

		public const string CAN_WATER_SURFACE = "CanWaterSurface";

		public const string CAN_AIR = "CanAir";

		public const string MOVE_STATE_ENUM = "MoveStateEnum";

		public const string STORY_TURN = "story_turn";

		public const string MOVE_DIRECTION = "MoveDirection";

		public const string LOCOMOTION = "Locomotion";

		public const string LOCOMOTION_X = "LocomotionX";

		public const string LOCOMOTION_Z = "LocomotionZ";

		public static string GetIdleStateName(ControlProperty.EMoveType moveType)
		{
			return moveType switch
			{
				ControlProperty.EMoveType.Ground => "Idle", 
				ControlProperty.EMoveType.WaterSurface => "Idle_Water", 
				ControlProperty.EMoveType.Air => "Idle_Air", 
				_ => "Idle", 
			};
		}

		public static bool IsIdleAnim(string animName)
		{
			if (!(animName == "Idle") && !(animName == "Idle_Water"))
			{
				return animName == "Idle_Air";
			}
			return true;
		}
	}

	public class FSMStateParamName
	{
		public const string IDLE = "Idle";

		public const string PERFORM = "Perform";

		public const string CAN_GROUND = "CanGround";

		public const string CAN_WATER_SURFACE = "CanWaterSurface";

		public const string CAN_AIR = "CanAir";

		public const string CURRENT_MOVE_TYPE = "CurrentMoveType";

		public const string TURN = "Turn";

		public const string MOVE_DIRECTION = "MoveDirection";

		public const string TAKE_OFF = "TakeOff";
	}

	public enum BattleStoryPlayCenterType
	{
		Default,
		WorldMap,
		FixPoint
	}

	public class WorldInteractID
	{
		public const int PetPuzzle = 11;

		public const int PetCaress = 114;
	}

	public class CommonArgsParamName
	{
		public const string TurnTargetDirection = "TargetDirection";

		public const string ContinuousFindPointFailCount = "ContinuousFindPointFailCount";
	}

	public class LoadPriority
	{
		public const uint HighPriority = 1u;
	}

	public enum EWorldSyncCommonInfoKey
	{
		EnemyGroupState = 1,
		EnemyBattleCenterX = 2,
		EnemyBattleCenterY = 3,
		EnemyBattleCenterZ = 4,
		EnemyGroupRecreate = 5,
		EasyRpcFunc = 100,
		EasyRpcParamStart = 101,
		EasyRpcParamEnd = 120,
		PropertyAnimatorState = 200
	}

	[Flags]
	public enum EWorldEntityMovementHighLODSourceType
	{
		Perform = 1,
		Battle = 2,
		MovePipeline = 4
	}

	public enum EEEPEntityGroup
	{
		Group1,
		Group2,
		Group3,
		Group4,
		Group5,
		Group6
	}

	public enum EEEPPoint
	{
		Point1,
		Point2,
		Point3,
		Point4,
		Point5,
		Point6,
		Point7,
		Point8,
		Point9
	}

	public enum EEEPRuntimeEntity
	{
		Entity1,
		Entity2,
		Entity3,
		Entity4,
		Entity5,
		Entity6,
		Entity7,
		Entity8,
		Entity9
	}

	public enum EEEPNumbering
	{
		Number1,
		Number2,
		Number3,
		Number4,
		Number5,
		Number6,
		Number7,
		Number8,
		Number9
	}

	public enum EEEPSubGroup
	{
		SubGroup1,
		SubGroup2,
		SubGroup3,
		SubGroup4,
		SubGroup5,
		SubGroup6,
		SubGroup7,
		SubGroup8,
		SubGroup9
	}

	public class WorldSubTreeNodeId
	{
		public const int DAILY = 101;

		public const int REACTION = 102;

		public const int RANDOM_EVENT = 103;

		public const int SIGNAL = 104;

		public const int WEAK_REACTION = 105;
	}

	public const string RVO_SIMULATOR = "[RVOSimulator]";

	public const string AI_BEV_TREE_PATH = "Config/World/Graph/BehaviorTree/bevtree_{0}.asset";

	public const string BLUEPRINT_PATH = "Config/World/Graph/Blueprint/{0}.asset";

	public const string PLAYABLE_ASSET_PATH = "Config/World/Playable/Item/playable_{0}.asset";

	public const string PLAYABLE_PREFAB_PATH = "Config/World/Playable/Prefab/playable_prefab_{0}_{1}.prefab";

	public const int MAX_PLAYABLE_STEP = 60;

	public const string RANDOM_EVT_ASSET_PATH = "Config/World/RandomEvt/{0}.asset";

	public const string FSM_DEFAULT_AI_PARAM_NAME = "DefaultBevTree";

	public const string FSM_SPECIAL_REACTION_AI_PARAM_NAME = "SpecialReactionTree";

	public const string FSM_WAIT_APPEAR_AI_PARAM_NAME = "WaitAppearTree";

	public const string ENEMY_GROUP_ASSET_PATH = "Config/World/EnemiesConfig/Groups/enemy_group_{0}.asset";

	public const string ENEMY_DISPLAY_SLOTS_ASSET_PATH_V2 = "Config/World/EnemiesConfig/DisplaySlots/{0}/{1}";

	public const string ENEMY_DISPLAY_SLOTS_PLAYABLE_ASSET_PATH_V2 = "Config/World/EnemiesConfig/DisplaySlotsPlayable/{0}";

	public const string ENEMY_DISPLAY_SLOTS_MANIFEST_NAME = "ast_display_slots_manifest.asset";

	public const string ENEMY_DISPLAY_SLOTS_FILE_NAME = "display_slots_{0}.asset";

	public const string STP_ASSET_PATH = "Config/World/STP/{0}/stp_{1}.asset";

	public const string STP_ANIMATOR_ASSET_PATH = "Config/World/STP/{0}.asset";

	public const int STP_BORN_TAG = 9999;

	public const string STP_SPECIAL_SIT_ATTRIBUTE_CODE = "_sit_";

	public const string STP_SPECIAL_SP_SIT_ANIM_STATE_NAME = "sp_idle_sit";

	public const int mapNavPointId = 99999;

	public const int SPAWNER_AREA_TRIGGER = 40117;

	public const string MONSTER_RANDOM_BORN_TAG = "specialRandomBornPos";

	public const byte REFRESH_FRAME_INTERVAL = 5;

	public const float ENEMYGROUP_ENTERING_BATTLE_ESCAPE_TIME = 10f;

	public const float ENEMYGROUP_FINDPOINT_ESCAPE_TIME = 6f;

	public const string EMP_ASSET_PATH = "Config/World/EMP/{0}/emp_{1}.asset";

	public const string EMP_TEMPLATE_ASSET_PATH = "Config/World/EMP/Template/{0}.asset";

	public const string EEP_TEMPLATE_ASSET_PATH = "Config/World/EEPTemplate/EEP_{0}.asset";

	public const string EntityParentID = "EntityParentID";

	public const string EntityParentWorldUnitID = "EntityParentWorldUnitID";

	public const string EntityChildWorldUnitIDS = "EntityChildWorldUnitIDS";

	public const string EEP_FIND_ENTITY_KEY = "EEP_FindEntity";

	public const string EEP_FIND_POINT_KEY = "EEP_FindPoint";

	public const string EEP_ENTITY_HANDLER_KEY = "EEP_EntityHandler";

	public const string EEP_CREATED_UNIT_KEY = "EEP_CreatedUnit";

	public const string EEP_UNIT_ID_KEY = "EEP_UnitId";

	public const string CRIWARE_SEEK = "CriWare_Seek";

	public const string RAILGROUP_ASSET_PATH = "Config/World/RailConfig/railgroup_{0}.asset";
}
