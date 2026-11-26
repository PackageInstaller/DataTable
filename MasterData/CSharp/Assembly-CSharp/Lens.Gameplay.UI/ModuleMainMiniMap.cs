using System.Collections.Generic;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMainMiniMap : UIModule, IUpdateSystem
{
	internal class MapMarkAndTaskData
	{
		public RectTransform Trans;

		public bool IsShow;

		public bool IsNeedShowRange;

		public LImage ImgNode;

		public LImage ImgBgNode;

		public UIEffectControl EffectControlNode;

		public GameObject Location;

		public RectTransform LocationTrans;

		public GameObject AreaGuideGo;

		public RectTransform AreaGuideTrans;

		public float OutDistanceSqr;

		public float HalfIconSize;

		public bool CurShowRange;

		public bool ActiveNode = true;

		public TraceInfoBase info;

		public double TriggerRangeSqr;

		public double ShowRange;

		public bool InRangeShowGuide;

		public string EffectTimer;

		public bool Resume;

		public bool OutMap;

		public bool ShowLocation;

		public float PosX;

		public float PosY;

		public float PosZ;

		public Vector3 l2wPos;

		public int Guid;

		public int MarkId;

		public int LocationIndex = -1;

		public int TaskId;

		public int NodeId;

		public int Index;

		public int mapDataIndex;

		public uint TraceSceneId;

		public MapNodeBase TraceMapNodeRef;

		public bool IsBattleExploreSnapshot;

		public bool UseRealNodeEdgeTrace;

		public GameObject Obj { get; set; }

		public void Dispose()
		{
			Object.Destroy(Obj);
		}
	}

	internal class Const
	{
		public const int TimeOfDay = 2400;
	}

	internal const string IMG_BGWORLDLV = "IMG_BGWORLDLV";

	internal TimerComponent m_Timer;

	internal bool m_Inited;

	internal MapBuilderData m_MapData;

	internal MapBuilder m_MapBuilder;

	internal List<MapNodeBase> _mapNodeList = new List<MapNodeBase>();

	internal Dictionary<int, MapNodeBase> _mapNodeShow = new Dictionary<int, MapNodeBase>();

	internal HashSet<int> _mapNodeShowSet = new HashSet<int>();

	internal List<MapNodeBase> _mapSpecialPetList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapManyKiboAppearList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapMythicalPetList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapTrackPetList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapHomeTraceList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapJourneyTraceList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapCollectionTraceList = new List<MapNodeBase>();

	internal List<MapNodeBase> _mapTaskNpcList = new List<MapNodeBase>();

	internal Dictionary<int, MapMarkAndTaskData> _mapMarkNode = new Dictionary<int, MapMarkAndTaskData>();

	internal Dictionary<MiniMapTaskTraceKey, MapMarkAndTaskData> _taskLimitNode = new Dictionary<MiniMapTaskTraceKey, MapMarkAndTaskData>();

	internal Dictionary<int, MapMarkAndTaskData> _taskNpcNode = new Dictionary<int, MapMarkAndTaskData>();

	internal Dictionary<string, List<MapNodeBase>> _areaBlockDic = new Dictionary<string, List<MapNodeBase>>();

	internal Dictionary<int, MapNodeBase> _collectionIdNodeMap = new Dictionary<int, MapNodeBase>();

	internal Dictionary<int, List<RectTransform>> _systemToTrans = new Dictionary<int, List<RectTransform>>();

	internal Dictionary<int, SystemLocker> _systemLockers = new Dictionary<int, SystemLocker>();

	internal HashSet<int> m_dynamicType = new HashSet<int>();

	internal int _currentCullingIndex;

	internal const float MAX_CULL_FRAME_TIME_MS = 0.02f;

	internal const int MAX_CULL_NODES_PER_FRAME = 20;

	internal Vector3 _nodeRotVector = new Vector3(0f, 0f, 0f);

	internal float _halfMapMaskSize;

	internal Transform _mainCameraTrans;

	internal float _curTime;

	internal Vector3 _lastPos = Vector3.negativeInfinity;

	internal bool _mapLock;

	internal bool _mapLockInit;

	internal int _curAreaId;

	internal float m_offsetRot;

	internal Vector3 _playerUIPos = Vector3.negativeInfinity;

	internal bool _isNotNight;

	internal bool _inited;

	internal float HEIGHT_RANGE;

	internal float HalfDayHour1;

	internal float HalfDayHour2;

	internal LuaTable _systemConstEnum;

	internal SystemUnlockStore _systemUnlockStore;

	internal LuaTable _homeStore = LuaShitManager.GetTable("L_HomeStore");

	internal LuaTable _sceneStore = LuaShitManager.GetTable("L_SceneStore");

	internal LuaTable _petDuelStore = LuaShitManager.GetTable("L_PetDuelStore");

	internal List<MapNodeBase> miniMapNodeList = new List<MapNodeBase>();

	internal RectTransform _rectCamera;

	internal RectTransform _rectPlayer;

	internal RectTransform _rectMap;

	internal RectTransform _rectNoMaskNode;

	internal RectTransform _rectEntityNode;

	internal RectTransform _rectMapMaskNode;

	internal MapAirWallNode m_airWallNode;

	internal LRendererGroupSoftMask _groupSoftMask;

	internal Dictionary<Transform, int> _transToDisplayOrder = new Dictionary<Transform, int>();

	internal const int DynamicTaskNodeDisplayOrder = int.MaxValue;

	internal MiniMapSelfMarkFeature _selfMarkFeature;

	internal MiniMapTaskFeature _taskFeature;

	internal MiniMapSpecialTraceFeature _specialTraceFeature;

	internal MiniMapJourneyTraceFeature _journeyTraceFeature;

	internal MiniMapTraceNodeOverlayFeature _traceNodeOverlayFeature;

	internal MiniMapMapNodeFeature _mapNodeFeature;

	internal MiniMapRuntimeFeature _runtimeFeature;

	public Dictionary<mapSievingType, int> FilterNode = new Dictionary<mapSievingType, int>
	{
		{
			mapSievingType.task,
			1
		},
		{
			mapSievingType.taskNpc,
			1
		},
		{
			mapSievingType.specialPet,
			1
		},
		{
			mapSievingType.homeTrace,
			1
		},
		{
			mapSievingType.mythicalPet,
			1
		},
		{
			mapSievingType.manyKiboAppear,
			1
		},
		{
			mapSievingType.kiboGroup,
			1
		},
		{
			mapSievingType.boss,
			1
		},
		{
			mapSievingType.dungeonBoss,
			1
		},
		{
			mapSievingType.monsterBoss,
			1
		},
		{
			mapSievingType.kiboduelGroup,
			1
		}
	};

	internal GameObject OwnerGameObject => gameObject;

	public override void Created()
	{
		_runtimeFeature = new MiniMapRuntimeFeature(this);
		_runtimeFeature.Created();
	}

	internal MiniMapFeatureContext CreateMiniMapFeatureContext()
	{
		return new MiniMapFeatureContext(m_Timer, () => m_MapData, () => _curAreaId, () => _halfMapMaskSize, _rectNoMaskNode, _rectEntityNode, _groupSoftMask, _mapNodeShow, _mapMarkNode, _taskLimitNode, _mapTaskNpcList, _mapSpecialPetList, _mapManyKiboAppearList, _mapMythicalPetList, _mapTrackPetList, _mapHomeTraceList, _mapJourneyTraceList, _mapCollectionTraceList, _collectionIdNodeMap, _mapNodeShowSet, _mapNodeFeature.InsertMapNodeAtDisplayOrder, (RectTransform trans) =>
		{
			_transToDisplayOrder.Remove(trans);
		}, _mapNodeFeature.RequestCullingSweep, _mapNodeFeature.InvalidateNodeRotation, _runtimeFeature.JudgeNodeShowStateOutMask, _mapNodeFeature.RefreshDynamicNodeState, _mapNodeFeature.SetAllImageMat, () =>
		{
			_traceNodeOverlayFeature?.Init();
		}, _mapNodeFeature.FindTraceMapNode, _mapNodeFeature.EnsureTraceMapNodeGenerated, _mapNodeFeature.RecycleTraceMapNode, _mapNodeFeature.UnregisterTraceMapNodeFromShow, _mapNodeFeature.DetachAsyncNode, DetachTraceMapNodeOverlay);
	}

	private void DetachTraceMapNodeOverlay(MapNodeBase node)
	{
		_traceNodeOverlayFeature?.DetachTraceMapNodeOverlay(node);
	}

	public override void OnOpen()
	{
		if (!_inited)
		{
			RectTransform rectTransform = gameObject.transform.parent as RectTransform;
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
			_runtimeFeature.OnOpen();
			_inited = true;
		}
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			Transform transform = gameObject.transform.Find("imgBg");
			if (transform != null && GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EMainOpenMap, out var value))
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, LuaShitManager.LuaConst.Get<LuaTable>("AnchorType").Get<int>("Bottom"), transform as RectTransform, new Vector2(0f, 26f), LuaCallMode.Self);
			}
		}
	}

	public override void OnShow()
	{
		_runtimeFeature.OnShow();
	}

	public override void OnHide()
	{
		_runtimeFeature.OnHide();
	}

	public override void OnClose()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	public override void Destroy()
	{
		_runtimeFeature?.OnClose();
		_runtimeFeature = null;
		_inited = false;
		base.Destroy();
	}

	public void OnUpdate(float nowTime)
	{
		_runtimeFeature.OnUpdate(nowTime);
	}

	public void RefreshMapEffectNode(int effectId, bool visible)
	{
		_mapNodeFeature.RefreshMapEffectNode(effectId, visible);
	}

	internal T GetBindComponent<T>(string path) where T : Component
	{
		return bind.GetComponent<T>(path);
	}

	internal T GetBind<T>(string path) where T : Object
	{
		return bind.Get<T>(path);
	}

	internal TimerComponent AddMiniMapTimerComponent()
	{
		return AddComponent<TimerComponent>();
	}
}
