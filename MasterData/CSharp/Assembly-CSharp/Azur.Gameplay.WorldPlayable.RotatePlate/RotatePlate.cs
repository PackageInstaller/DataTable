using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotatePlate;

public class RotatePlate : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public const char TAG_SEPARATOR = '_';

	public const string TAG_MAIN_OBJ = "Main";

	public const string TAG_SELECT_EFFECT_SUFFIX = "CircleSE";

	public const string TAG_HOVER_EFFECT_SUFFIX = "CircleHE";

	public const float GAME_OBJECT_CHECK_RAYCAST_RANGE = 100f;

	public const float MAX_BLOCK_FLOW_DURATION = 2f;

	public const float MAX_CENTER_FLOW_DURATION = 5f;

	public const string CHANGE_CIRCLE_AUDIO_EVENT = "Play_SFX_World_GPO_Puzzle_XSZP_Switch";

	private const float FLOW_HORIZONTAL_TO_VERTICAL_RATIO = 1.5f;

	private const float MIN_BLOCK_FLOW_DURATION = 0.05f;

	private const float MAX_BLOCK_FLOW_DURATION_BY_SPEED = 1.9f;

	private string m_SfxFlowStart;

	private string m_SfxFlowStop;

	private string m_SfxFlowFinal;

	private string m_SfxRotate;

	public const string DEFAULT_MAIN_OBJ_DOOR_PATH = "[Assets]/[GPO]/[Puzzle]/pre_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03";

	public const string DEFAULT_MAIN_OBJ_RIGHT_DOOR_NAME_PREFIX = "fbx_dragonbornruin_under_gate_03_03";

	public const string DEFAULT_MAIN_OBJ_LEFT_DOOR_NAME_PREFIX = "fbx_dragonbornruin_under_gate_03_02";

	public const string DEFAULT_MAIN_OBJ_CENTER_PATH = "[Assets]/[GPO]/[Puzzle]/target";

	public const string PAUSE_SFX_WORLD_GPO_PUZZLE_XSZP = "Pause_SFX_World_GPO_Puzzle_XSZP";

	public const string RESUME_SFX_WORLD_GPO_PUZZLE_XSZP = "Resume_SFX_World_GPO_Puzzle_XSZP";

	public const string STOP_SFX_WORLD_GPO_PUZZLE_XSZP = "Stop_SFX_World_GPO_Puzzle_XSZP";

	public static readonly Dictionary<ERotatePlateCircle, string> CircleTagPrefixDic = new Dictionary<ERotatePlateCircle, string>
	{
		{
			ERotatePlateCircle.Out,
			"Out"
		},
		{
			ERotatePlateCircle.Mid,
			"Mid"
		},
		{
			ERotatePlateCircle.In,
			"In"
		}
	};

	private RotatePlateInitData m_InitData;

	private Dictionary<ERotatePlateCircle, float> m_CircleRadius = new Dictionary<ERotatePlateCircle, float>();

	private Dictionary<ERotatePlateCircle, List<BlockData>> m_CircleBlockDataDic = new Dictionary<ERotatePlateCircle, List<BlockData>>();

	private Dictionary<ERotatePlateCircle, Dictionary<int, BlockView>> m_CircleBlockViewDic = new Dictionary<ERotatePlateCircle, Dictionary<int, BlockView>>();

	private PlayableObjectSpawner m_MainObj;

	private Dictionary<ERotatePlateCircle, PlayableObjectSpawner> m_CircleSelectEffectObjDic = new Dictionary<ERotatePlateCircle, PlayableObjectSpawner>();

	private Dictionary<ERotatePlateCircle, PlayableObjectSpawner> m_CircleHoverEffectObj = new Dictionary<ERotatePlateCircle, PlayableObjectSpawner>();

	private Transform m_MainObjTransform;

	private Transform m_CenterTransform;

	private List<Transform> m_LeftDoorTransforms = new List<Transform>();

	private List<Transform> m_RightDoorTransforms = new List<Transform>();

	private RotatePlateFlowPerformControl m_CenterFlowPerformControl;

	private ERotatePlateCircle m_CurHoverCircle;

	private Vector2 m_DragStartPosition;

	private BlockView m_DragStartBlockView;

	private int m_DragTouchId = -1;

	private float m_HoverCircleCheckTimer;

	private const float HOVER_CHECK_INTERVAL = 0.1f;

	private const float DRAG_ROTATE_MIN_DISTANCE_SQUARE = 64f;

	private Dictionary<ERotatePlateCircle, GoingRotateInstance> m_GoingRotateInstances = new Dictionary<ERotatePlateCircle, GoingRotateInstance>();

	private bool m_IsInCenterFlowPerform;

	private BlockView m_CurFlowingView;

	private ERotatePlateDirection m_CurFlowInDirection;

	private ERotatePlateDirection m_CurFlowOutDirection;

	private float m_CurFlowPerformTimer;

	private Queue<(BlockView view, ERotatePlateDirection inDirection, ERotatePlateDirection outDirection)> m_ToFlowPerforms = new Queue<(BlockView, ERotatePlateDirection, ERotatePlateDirection)>();

	private bool m_IsFlowAudioPlaying;

	private bool m_IsFlowAudioPaused;

	private bool m_SuccessAfterFlow;

	private bool m_IsConnectivityFlowPerform;

	private HashSet<(ERotatePlateCircle circle, int originPos)> m_CurLitBlockOrigins = new HashSet<(ERotatePlateCircle, int)>();

	private bool m_IsCenterLit;

	private ERotatePlateCircle m_LastRotatedCircle;

	private HashSet<(ERotatePlateCircle, int)> m_TempNewLitSet = new HashSet<(ERotatePlateCircle, int)>();

	private List<(BlockView view, ERotatePlateDirection inDir, ERotatePlateDirection outDir)> m_TempPathBlocks = new List<(BlockView, ERotatePlateDirection, ERotatePlateDirection)>();

	private List<(ERotatePlateCircle, int)> m_TempDimList = new List<(ERotatePlateCircle, int)>();

	private List<TweenerCore<Vector3, Vector3, VectorOptions>> m_SuccessPerformTweens = new List<TweenerCore<Vector3, Vector3, VectorOptions>>();

	private float m_OpenDoorPerformTimer;

	private float m_CameraCutInTimer;

	private float m_CameraCutOutTimer;

	private bool m_IsInPlayCamera;

	private AudioSourceWrap m_curWorkAudio;

	public PlayableUnit playableUnit => ((IPlayableModule)this).playableUnit;

	PlayableUnit IPlayableModule.playableUnit { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	bool IPlayableModule.isUnique => true;

	public int circlePosCount => m_InitData.circlePosCount;

	public int posChangePerRotate => m_InitData.posChangePerRotate;

	public int startPos => m_InitData.startPos;

	public int finishPos => m_InitData.finishPos;

	public Vector3 axisPos => m_InitData.axisPos;

	public Quaternion axisRot => m_InitData.axisRot;

	public float rotateSpeedAngle => m_InitData.rotateSpeedAngle;

	private string m_MainObjDoorPath => m_InitData.mainObjDoorPath;

	private string m_MainObjLeftDoorNamePrefix => m_InitData.mainObjLeftDoorNamePrefix;

	private string m_MainObjRightDoorNamePrefix => m_InitData.mainObjRightDoorNamePrefix;

	private string m_MainObjCenterPath => m_InitData.mainObjCenterPath;

	private float m_OpenDoorDistance => m_InitData.openDoorDistance;

	private float m_OpenDoorTime => m_InitData.openDoorTime;

	private int m_CameraConfigId => m_InitData.cameraConfigId;

	private float m_flowSpeed => m_InitData.flowSpeed;

	public EState curState { get; private set; }

	public ERotatePlateCircle selectedCircle { get; private set; }

	public bool isFreePlaying
	{
		get
		{
			if (curState == EState.Playing && !isInFlowPerform)
			{
				return !isRotating;
			}
			return false;
		}
	}

	public bool isRotating => m_GoingRotateInstances.Count > 0;

	public bool isInFlowPerform
	{
		get
		{
			if (m_CurFlowingView == null)
			{
				return m_IsInCenterFlowPerform;
			}
			return true;
		}
	}

	public bool isDoorOpening => m_SuccessPerformTweens.Count > 0;

	public bool isInCameraBlend
	{
		get
		{
			if (!(m_CameraCutInTimer > 0f))
			{
				return m_CameraCutOutTimer > 0f;
			}
			return true;
		}
	}

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		if (curState == EState.Idle)
		{
			StartInternal();
		}
	}

	public void OnPlayableStop()
	{
		if (curState == EState.Playing)
		{
			StopInternal();
		}
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
		if (curState >= EState.StartPerform && curState <= EState.SuccessPerform)
		{
			UpdateHoverCircleEffectRefresh(deltaTime);
			UpdateGoingRotatePerform(deltaTime);
			UpdateGoingFlowPerform(deltaTime);
			UpdateCameraBlendTimer(deltaTime);
			UpdateOpenDoorPerformTimer(deltaTime);
		}
	}

	public void Init(RotatePlateInitData initData)
	{
		if (curState != EState.None)
		{
			return;
		}
		PlayableUnit playableUnit = ((IPlayableModule)this).playableUnit;
		if (playableUnit?.node == null)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			return;
		}
		if (initData.circlePosCount <= 0)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,圈砖块个数配置:{0} 不合法", initData.circlePosCount, ELogModule.Playable);
			return;
		}
		if (initData.finishPos <= 0 || initData.finishPos > initData.circlePosCount)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,圈中心结束点位置:{0} 不合法,圈砖块个数:{1}", initData.circlePosCount, circlePosCount, ELogModule.Playable);
			return;
		}
		if (initData.startPos <= 0 || initData.startPos > initData.circlePosCount)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,流动开始点位置:{0} 不合法,圈砖块个数:{1}", initData.circlePosCount, circlePosCount, ELogModule.Playable);
			return;
		}
		if (initData.posChangePerRotate <= 0)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,每次旋转的位置旋转量:{0} 不合法,圈砖块个数:{1}", initData.posChangePerRotate, circlePosCount, ELogModule.Playable);
			return;
		}
		if (initData.rotateSpeedAngle <= 0f)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,转动角速度:{0} 不合法", initData.rotateSpeedAngle, ELogModule.Playable);
			return;
		}
		if (initData.flowSpeed <= 0f)
		{
			MJLog.LogError("【星沙刻痕】初始化失败,星沙流动速度:{0} 不合法", initData.flowSpeed, ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		m_SfxFlowStart = initData.sfxFlowStart;
		m_SfxFlowStop = initData.sfxFlowStop;
		m_SfxFlowFinal = initData.sfxCenterSpecial;
		m_SfxRotate = initData.sfxRotate;
		m_CircleRadius.Clear();
		m_CircleRadius.set_Item(ERotatePlateCircle.In, initData.inCircleRadius);
		m_CircleRadius.set_Item(ERotatePlateCircle.Mid, initData.midCircleRadius);
		m_CircleRadius.set_Item(ERotatePlateCircle.Out, initData.outCircleRadius);
		bool flag = false;
		for (ERotatePlateCircle eRotatePlateCircle = ERotatePlateCircle.In; eRotatePlateCircle <= ERotatePlateCircle.Out; eRotatePlateCircle++)
		{
			string text = null;
			switch (eRotatePlateCircle)
			{
			case ERotatePlateCircle.In:
				text = initData.inCircleCfgStr;
				break;
			case ERotatePlateCircle.Mid:
				text = initData.midCircleCfgStr;
				break;
			case ERotatePlateCircle.Out:
				text = initData.outCircleCfgStr;
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				flag = true;
				MJLog.LogError("【星沙刻痕】初始化失败,圈 {0} 配置数据为空", eRotatePlateCircle, ELogModule.Playable);
				break;
			}
			List<string> list = AzurCollectionPool<List<string>, string>.Get();
			list.Clear();
			text.ToListString(list);
			if (list.Count < circlePosCount)
			{
				AzurCollectionPool<List<string>, string>.Release(list);
				flag = true;
				MJLog.LogError("【星沙刻痕】初始化失败,圈 {0} 配置数据不合法,砖块数小于每圈砖块个数:{1},配置数据:{2}", eRotatePlateCircle, circlePosCount, text, ELogModule.Playable);
				break;
			}
			List<BlockData> list2 = AzurCollectionPool<List<BlockData>, BlockData>.Get();
			list2.Clear();
			m_CircleBlockDataDic.Add(eRotatePlateCircle, list2);
			for (int i = 0; i < circlePosCount; i++)
			{
				BlockData blockData = ClassManager.Get<BlockData>();
				blockData.Init(eRotatePlateCircle, i + 1, list.get_Item(i));
				if (!blockData.isValid)
				{
					flag = true;
					break;
				}
				list2.Add(blockData);
			}
			if (flag)
			{
				break;
			}
		}
		if (flag)
		{
			ResetAll();
			return;
		}
		m_MainObj = null;
		m_MainObjTransform = null;
		foreach (KeyValuePair<int, PlayableObjectBase> item in playableUnit.playableObjectDic)
		{
			if (!(item.Value is PlayableObjectSpawner playableObjectSpawner))
			{
				continue;
			}
			if (playableObjectSpawner.tag == "Main")
			{
				m_MainObj = playableObjectSpawner;
				continue;
			}
			foreach (KeyValuePair<ERotatePlateCircle, string> item2 in CircleTagPrefixDic)
			{
				if (!playableObjectSpawner.tag.StartsWith(item2.Value))
				{
					continue;
				}
				int value;
				if (playableObjectSpawner.tag.EndsWith("CircleSE"))
				{
					if (!m_CircleSelectEffectObjDic.TryAdd(item2.Key, playableObjectSpawner))
					{
						MJLog.LogError("【星沙刻痕】初始化发现重复配置的悬停圈特效子对象,圈:{0},子对象id:{1}", item2.Key, m_CircleSelectEffectObjDic.get_Item(item2.Key).id, ELogModule.Playable);
					}
				}
				else if (playableObjectSpawner.tag.EndsWith("CircleHE"))
				{
					if (!m_CircleHoverEffectObj.TryAdd(item2.Key, playableObjectSpawner))
					{
						MJLog.LogError("【星沙刻痕】初始化发现重复配置的悬停圈特效子对象,圈:{0},子对象id:{1}", item2.Key, m_CircleHoverEffectObj.get_Item(item2.Key).id, ELogModule.Playable);
					}
				}
				else if (TryGetNumericSuffix(playableObjectSpawner.tag, out value) && value > 0 && value <= circlePosCount)
				{
					if (!m_CircleBlockViewDic.TryGetValue(item2.Key, out var value2))
					{
						value2 = AzurCollectionPool<Dictionary<int, BlockView>, KeyValuePair<int, BlockView>>.Get();
						value2.Clear();
						m_CircleBlockViewDic.Add(item2.Key, value2);
					}
					if (value2.ContainsKey(value))
					{
						MJLog.LogError("【星沙刻痕】初始化失败,玩法子对象未正确创建,playableId:{0}", playableUnit.id, ELogModule.Playable);
					}
					BlockView blockView = ClassManager.Get<BlockView>();
					blockView.Init(item2.Key, value, GetAngleWithCurPos(value), playableObjectSpawner);
					value2.set_Item(value, blockView);
					break;
				}
			}
		}
		if (m_MainObj == null)
		{
			MJLog.LogError("【星沙刻痕】初始化中发现,按照tag:{0}找不到 对应的玩法子对象,请检查配置", "Main", ELogModule.Playable);
		}
		else
		{
			InitMainObjectTrans();
		}
		_ = (bool)m_MainObjTransform;
		m_MainObj.RegisterInstanceCreateCallback(OnMainObjectInstanceCreated);
		SetState(EState.Idle);
		if (m_InitData.isFinishedBeforeStart)
		{
			SetDoorOpened();
			curState = EState.Finished;
		}
	}

	public void Start()
	{
		StartInternal();
	}

	public void Stop()
	{
		StopInternal();
	}

	private void ResetAll()
	{
		CutOutPlayCamera(immediately: true);
		SetEntityVisible(visible: true);
		DestroyCircleEffectInstances();
		ResetPlayingDataToIdle();
		ForceCompleteOpenDoorPerform();
		foreach (Dictionary<int, BlockView> value in m_CircleBlockViewDic.Values)
		{
			foreach (BlockView value2 in value.Values)
			{
				ClassManager.Free(value2);
			}
			value.Clear();
			AzurCollectionPool<Dictionary<int, BlockView>, KeyValuePair<int, BlockView>>.Release(value);
		}
		m_CircleBlockViewDic.Clear();
		foreach (List<BlockData> value3 in m_CircleBlockDataDic.Values)
		{
			foreach (BlockData item in value3)
			{
				ClassManager.Free(item);
			}
			value3.Clear();
			AzurCollectionPool<List<BlockData>, BlockData>.Release(value3);
		}
		m_CircleBlockDataDic.Clear();
		m_CircleRadius.Clear();
		m_InitData = default;
		curState = EState.None;
		m_MainObj = null;
		m_CircleSelectEffectObjDic.Clear();
		m_CircleHoverEffectObj.Clear();
		m_MainObjTransform = null;
		m_CenterTransform = null;
		m_RightDoorTransforms.Clear();
		m_LeftDoorTransforms.Clear();
		m_CenterFlowPerformControl = null;
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	private void ResetPlayingDataToIdle()
	{
		foreach (KeyValuePair<ERotatePlateCircle, List<BlockData>> item in m_CircleBlockDataDic)
		{
			foreach (BlockData item2 in item.Value)
			{
				item2.curPos = item2.originPos;
				item2.lastPos = item2.originPos;
			}
		}
		ResetFlowPerformData();
		ResetRotatePerformData();
		m_CurLitBlockOrigins.Clear();
		m_IsCenterLit = false;
		selectedCircle = ERotatePlateCircle.None;
		ResetDragData();
		curState = EState.Idle;
	}

	private void ResetToStart()
	{
		_ = isFreePlaying;
	}

	internal void StartInternal()
	{
		if (curState == EState.Idle)
		{
			ShowRotatePlateUI();
			SetState(EState.StartPerform);
		}
	}

	internal void StopInternal()
	{
		if (curState < EState.StartPerform || curState > EState.SuccessPerform)
		{
			return;
		}
		m_InitData.onStop?.Invoke();
		if (curState != EState.SuccessPerform)
		{
			UnregisterScreenClickCallback();
			if (m_CameraCutInTimer > 0f)
			{
				m_CameraCutInTimer = 0f;
				AzurWorld.WorldCameraMgr.ExitCamera(0f);
				InputManager.SetUIActionEnabled(v: true);
				InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.WorldCamera);
				m_IsInPlayCamera = false;
			}
			else
			{
				CutOutPlayCamera(immediately: false);
			}
			SetEntityVisible(visible: true);
			CloseRotatePlateUI();
			ResetFlowPerformData();
			ResetFlowPerformView();
			m_CenterFlowPerformControl?.SetFlowPerformShow(isShow: false);
			ResetRotatePerformData();
			ResetPlayingDataToIdle();
			ResetBlockViewsTransformToData();
			DestroyCircleEffectInstances();
			if (m_curWorkAudio.IsValid())
			{
				m_curWorkAudio.Stop();
			}
		}
		m_OnStopEvent?.Invoke(this, arg2: false);
	}

	private bool CheckCanReachDestination(Queue<(BlockView, ERotatePlateDirection inDirection, ERotatePlateDirection outDirection)> byPassBlocks)
	{
		byPassBlocks?.Clear();
		BlockData blockData = null;
		if (!m_CircleBlockDataDic.TryGetValue(ERotatePlateCircle.Out, out var value) || startPos > value.Count)
		{
			return false;
		}
		foreach (BlockData item in value)
		{
			if (item.curPos == startPos)
			{
				blockData = item;
			}
		}
		if (blockData == null || !blockData.routes.Contains(ERotatePlateDirection.Up))
		{
			return false;
		}
		int num = m_CircleBlockDataDic.Count * (circlePosCount + 1);
		ERotatePlateDirection eRotatePlateDirection = ERotatePlateDirection.Up;
		while (blockData != null && num >= 0)
		{
			num--;
			if (num < 0)
			{
				MJLog.LogError("【星沙刻痕】检测流动失败,砖块检测次数大于最大次数,可能配置有环形结构,检查配置!", ELogModule.Playable);
				break;
			}
			BlockData blockData2 = blockData;
			blockData = null;
			if (blockData2.circle == ERotatePlateCircle.In && blockData2.routes.Contains(ERotatePlateDirection.Down) && finishPos == blockData2.curPos)
			{
				if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view))
				{
					byPassBlocks.Enqueue((view, eRotatePlateDirection, ERotatePlateDirection.Down));
				}
				return true;
			}
			if (eRotatePlateDirection != ERotatePlateDirection.Left && blockData2.routes.Contains(ERotatePlateDirection.Left))
			{
				int num2 = blockData2.curPos - 1;
				if (num2 <= 0)
				{
					num2 = circlePosCount;
				}
				if (m_CircleBlockDataDic.TryGetValue(blockData2.circle, out var value2))
				{
					BlockData blockData3 = null;
					foreach (BlockData item2 in value2)
					{
						if (item2.curPos == num2)
						{
							blockData3 = item2;
							break;
						}
					}
					if (blockData3 != null && blockData3.routes.Contains(ERotatePlateDirection.Right))
					{
						blockData = blockData3;
						if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view2))
						{
							byPassBlocks.Enqueue((view2, eRotatePlateDirection, ERotatePlateDirection.Left));
						}
						eRotatePlateDirection = ERotatePlateDirection.Right;
						continue;
					}
				}
			}
			if (eRotatePlateDirection != ERotatePlateDirection.Right && blockData2.routes.Contains(ERotatePlateDirection.Right))
			{
				int num3 = blockData2.curPos + 1;
				if (num3 > circlePosCount)
				{
					num3 = 1;
				}
				if (m_CircleBlockDataDic.TryGetValue(blockData2.circle, out var value3))
				{
					BlockData blockData4 = null;
					foreach (BlockData item3 in value3)
					{
						if (item3.curPos == num3)
						{
							blockData4 = item3;
							break;
						}
					}
					if (blockData4 != null && blockData4.routes.Contains(ERotatePlateDirection.Left))
					{
						blockData = blockData4;
						if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view3))
						{
							byPassBlocks.Enqueue((view3, eRotatePlateDirection, ERotatePlateDirection.Right));
						}
						eRotatePlateDirection = ERotatePlateDirection.Left;
						continue;
					}
				}
			}
			if (eRotatePlateDirection != ERotatePlateDirection.Up && blockData2.routes.Contains(ERotatePlateDirection.Up))
			{
				ERotatePlateCircle key = ERotatePlateCircle.None;
				switch (blockData2.circle)
				{
				case ERotatePlateCircle.In:
					key = ERotatePlateCircle.Mid;
					break;
				case ERotatePlateCircle.Mid:
					key = ERotatePlateCircle.Out;
					break;
				case ERotatePlateCircle.None:
				case ERotatePlateCircle.Out:
				{
					if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view4))
					{
						byPassBlocks.Enqueue((view4, eRotatePlateDirection, ERotatePlateDirection.Up));
					}
					continue;
				}
				}
				if (m_CircleBlockDataDic.TryGetValue(key, out var value4) && blockData2.curPos <= value4.Count)
				{
					BlockData blockData5 = null;
					foreach (BlockData item4 in value4)
					{
						if (item4.curPos == blockData2.curPos)
						{
							blockData5 = item4;
							break;
						}
					}
					if (blockData5 != null && blockData5.routes.Contains(ERotatePlateDirection.Down))
					{
						if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view5))
						{
							byPassBlocks.Enqueue((view5, eRotatePlateDirection, ERotatePlateDirection.Up));
						}
						eRotatePlateDirection = ERotatePlateDirection.Down;
						blockData = blockData5;
						continue;
					}
				}
			}
			if (blockData2.routes.Contains(ERotatePlateDirection.Down))
			{
				ERotatePlateCircle key2 = ERotatePlateCircle.None;
				switch (blockData2.circle)
				{
				case ERotatePlateCircle.Out:
					key2 = ERotatePlateCircle.Mid;
					break;
				case ERotatePlateCircle.Mid:
					key2 = ERotatePlateCircle.In;
					break;
				case ERotatePlateCircle.None:
				case ERotatePlateCircle.In:
				{
					if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view6))
					{
						byPassBlocks.Enqueue((view6, eRotatePlateDirection, ERotatePlateDirection.Down));
					}
					continue;
				}
				}
				if (m_CircleBlockDataDic.TryGetValue(key2, out var value5) && blockData2.curPos <= value5.Count)
				{
					BlockData blockData6 = null;
					foreach (BlockData item5 in value5)
					{
						if (item5.curPos == blockData2.curPos)
						{
							blockData6 = item5;
							break;
						}
					}
					if (blockData6 != null && blockData6.routes.Contains(ERotatePlateDirection.Up))
					{
						if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view7))
						{
							byPassBlocks.Enqueue((view7, eRotatePlateDirection, ERotatePlateDirection.Down));
						}
						eRotatePlateDirection = ERotatePlateDirection.Up;
						blockData = blockData6;
						continue;
					}
				}
			}
			if (byPassBlocks != null && TryGetViewFromData(blockData2, out var view8))
			{
				byPassBlocks.Enqueue((view8, eRotatePlateDirection, ERotatePlateDirection.Down));
			}
		}
		return false;
	}

	private void SetState(EState nextState)
	{
		if (nextState == curState)
		{
			return;
		}
		EState eState = curState;
		switch (nextState)
		{
		case EState.Finished:
			curState = nextState;
			m_InitData.onFinish?.Invoke();
			UnregisterScreenClickCallback();
			m_OnStopEvent?.Invoke(this, arg2: true);
			break;
		case EState.SuccessPerform:
			curState = nextState;
			if (eState == EState.Playing)
			{
				PlayOpenDoorPerform();
			}
			CloseRotatePlateUI();
			CutOutPlayCamera(immediately: false);
			SetEntityVisible(visible: true);
			ResetFlowPerformData();
			ResetRotatePerformData();
			RefreshAllCircleEffects();
			DestroyCircleEffectInstances();
			m_InitData.onSuccess?.Invoke();
			break;
		case EState.StartPerform:
			curState = nextState;
			CutIntoPlayCamera();
			SetEntityVisible(visible: false);
			m_OnStartEvent?.Invoke(this);
			break;
		case EState.Playing:
			RegisterScreenClickCallback();
			curState = nextState;
			if (eState < EState.Playing)
			{
				ResetBlockViewsTransformToData();
				CreateCircleEffectInstances();
				SetSelectedCircle(ERotatePlateCircle.Out);
			}
			RefreshAllCircleEffects();
			break;
		case EState.Idle:
			curState = nextState;
			break;
		}
	}

	private void SetEntityVisible(bool visible)
	{
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.entity != null)
		{
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(visible, EntityManager.ControllingEntity.entity.data.entityId);
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableLogic(visible, EntityManager.ControllingEntity.entity.data.entityId);
		}
	}

	private void OnMainObjectInstanceCreated(AzurUnitInstanceComponentBase componentBase)
	{
		if (!m_MainObjTransform)
		{
			InitMainObjectTrans();
			if (curState == EState.Finished)
			{
				OpenDoorInstanceImmediately();
			}
		}
	}

	private void InitMainObjectTrans()
	{
		if (m_MainObj == null || !m_MainObj.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		m_MainObjTransform = entityHandle?.entity?.transform?.GetRawTransform();
		if (!m_MainObjTransform)
		{
			MJLog.LogError("【星沙刻痕】初始化中发现,找不到大门物件,请检查大门子对象配置,子对象id:{0}", m_MainObj.id, ELogModule.Playable);
			return;
		}
		if (!m_CenterTransform)
		{
			string text = "[Assets]/[GPO]/[Puzzle]/target";
			if (!string.IsNullOrEmpty(m_MainObjCenterPath))
			{
				text = m_MainObjCenterPath;
			}
			Transform transform = m_MainObjTransform.Find(text);
			if ((object)transform == null)
			{
				MJLog.LogError("【星沙刻痕】初始化中发现,按照给定的path:{0}找不到 大门物件的中心物体,请检查大门prefab", text, ELogModule.Playable);
			}
			else
			{
				m_CenterTransform = transform;
			}
		}
		if (!m_CenterFlowPerformControl)
		{
			if ((bool)m_MainObjTransform)
			{
				IModel component = m_MainObjTransform.GetComponent<IModel>();
				if (component is ItemModelControl itemModelControl)
				{
					foreach (Component otherComponent in itemModelControl.otherComponents)
					{
						if (otherComponent is RotatePlateFlowPerformControl centerFlowPerformControl)
						{
							m_CenterFlowPerformControl = centerFlowPerformControl;
							break;
						}
					}
				}
				else if (component is ModelControl modelControl)
				{
					foreach (Component component2 in modelControl.components)
					{
						if (component2 is RotatePlateFlowPerformControl centerFlowPerformControl2)
						{
							m_CenterFlowPerformControl = centerFlowPerformControl2;
							break;
						}
					}
				}
			}
			if (!m_CenterFlowPerformControl && (bool)m_CenterTransform)
			{
				m_CenterFlowPerformControl = m_CenterTransform.GetComponentInChildren<RotatePlateFlowPerformControl>();
			}
		}
		Transform transform2 = null;
		if (m_RightDoorTransforms.Count == 0)
		{
			string n = "[Assets]/[GPO]/[Puzzle]/pre_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03";
			if (!string.IsNullOrEmpty(m_MainObjDoorPath))
			{
				n = m_MainObjDoorPath;
			}
			transform2 = m_MainObjTransform.Find(n);
			if (!transform2 || transform2.childCount <= 0)
			{
				return;
			}
			string value = "fbx_dragonbornruin_under_gate_03_03";
			if (!string.IsNullOrEmpty(m_MainObjRightDoorNamePrefix))
			{
				value = m_MainObjRightDoorNamePrefix;
			}
			for (int i = 0; i < transform2.childCount; i++)
			{
				Transform child = transform2.GetChild(i);
				if (child.name.StartsWith(value))
				{
					m_RightDoorTransforms.Add(child);
				}
			}
		}
		if (m_LeftDoorTransforms.Count != 0)
		{
			return;
		}
		if (!transform2)
		{
			string n2 = "[Assets]/[GPO]/[Puzzle]/pre_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03";
			if (!string.IsNullOrEmpty(m_MainObjDoorPath))
			{
				n2 = m_MainObjDoorPath;
			}
			transform2 = m_MainObjTransform.Find(n2);
		}
		if (!transform2 || transform2.childCount <= 0)
		{
			return;
		}
		string value2 = "fbx_dragonbornruin_under_gate_03_02";
		if (!string.IsNullOrEmpty(m_MainObjLeftDoorNamePrefix))
		{
			value2 = m_MainObjLeftDoorNamePrefix;
		}
		for (int j = 0; j < transform2.childCount; j++)
		{
			Transform child2 = transform2.GetChild(j);
			if (child2.name.StartsWith(value2))
			{
				m_LeftDoorTransforms.Add(child2);
			}
		}
	}

	private void ResetBlockViewsTransformToData()
	{
		foreach (KeyValuePair<ERotatePlateCircle, Dictionary<int, BlockView>> item in m_CircleBlockViewDic)
		{
			ResetBlockViewsTransformToData(item.Key);
		}
	}

	private void ResetBlockViewsTransformToData(ERotatePlateCircle circle)
	{
		if (!m_CircleBlockViewDic.TryGetValue(circle, out var value) || !m_CircleBlockDataDic.TryGetValue(circle, out var value2))
		{
			return;
		}
		foreach (KeyValuePair<int, BlockView> item in value)
		{
			int key = item.Key;
			BlockView value3 = item.Value;
			if (key > 0 && key <= value2.Count)
			{
				BlockData blockData = value2.get_Item(key - 1);
				value3.curAngle = GetAngleWithCurPos(blockData.curPos);
			}
		}
		RefreshBlockViewTransform(circle);
	}

	private void RefreshBlockViewTransform(ERotatePlateCircle circle)
	{
		if (!m_CircleBlockViewDic.TryGetValue(circle, out var value))
		{
			return;
		}
		foreach (BlockView value2 in value.Values)
		{
			RefreshBlockViewTransform(value2);
		}
	}

	private void RefreshBlockViewTransform(BlockView blockView)
	{
		Transform transform = blockView?.transform;
		if ((bool)transform)
		{
			Vector3 eulerAngles = blockView.transform.localRotation.eulerAngles;
			eulerAngles.z = blockView.curAngle + 180f;
			transform.localRotation = Quaternion.Euler(eulerAngles);
		}
	}

	private void DoRotatePlate(ERotatePlateCircle circle, int posCount)
	{
		if (!isFreePlaying || posCount == 0 || circle == ERotatePlateCircle.None || m_GoingRotateInstances.ContainsKey(circle) || !m_CircleBlockDataDic.TryGetValue(circle, out var value))
		{
			return;
		}
		m_LastRotatedCircle = circle;
		foreach (BlockData item in value)
		{
			int num = (item.curPos + posCount) % circlePosCount;
			if (num <= 0)
			{
				num += circlePosCount;
			}
			item.lastPos = item.curPos;
			item.curPos = num;
		}
		GoingRotateInstance goingRotateInstance = ClassManager.Get<GoingRotateInstance>();
		goingRotateInstance.circle = circle;
		goingRotateInstance.rotatePosCount = posCount;
		goingRotateInstance.curRotatedAngle = 0f;
		goingRotateInstance.rotateAngle = (float)posCount * 360f / (float)circlePosCount;
		m_GoingRotateInstances.Add(circle, goingRotateInstance);
		AudioManager.Play(m_SfxRotate);
		if (m_GoingRotateInstances.Count == 1)
		{
			RefreshAllCircleEffects();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateRotateBegin);
		}
	}

	private void UpdateGoingRotatePerform(float deltaTime)
	{
		if (curState != EState.Playing || m_GoingRotateInstances.Count == 0)
		{
			return;
		}
		List<ERotatePlateCircle> list = AzurCollectionPool<List<ERotatePlateCircle>, ERotatePlateCircle>.Get();
		list.Clear();
		foreach (KeyValuePair<ERotatePlateCircle, GoingRotateInstance> goingRotateInstance in m_GoingRotateInstances)
		{
			if (!m_CircleBlockViewDic.TryGetValue(goingRotateInstance.Key, out var value))
			{
				list.Add(goingRotateInstance.Key);
				continue;
			}
			GoingRotateInstance value2 = goingRotateInstance.Value;
			float num = rotateSpeedAngle * deltaTime;
			if (value2.rotatePosCount < 0)
			{
				num *= -1f;
			}
			value2.curRotatedAngle += num;
			if (Mathf.Abs(value2.curRotatedAngle) > Mathf.Abs(value2.rotateAngle))
			{
				ResetBlockViewsTransformToData(goingRotateInstance.Key);
				list.Add(goingRotateInstance.Key);
				continue;
			}
			foreach (BlockView value3 in value.Values)
			{
				float num2 = value3.curAngle + num;
				if (num2 > 360f)
				{
					num2 -= 360f;
				}
				if (num2 < 0f)
				{
					num2 += 360f;
				}
				value3.curAngle = num2;
				RefreshBlockViewTransform(value3);
			}
		}
		foreach (ERotatePlateCircle item in list)
		{
			GoingRotateInstance obj = m_GoingRotateInstances.get_Item(item);
			m_GoingRotateInstances.Remove(item);
			ClassManager.Free(obj);
		}
		AzurCollectionPool<List<ERotatePlateCircle>, ERotatePlateCircle>.Release(list);
		if (m_GoingRotateInstances.Count == 0)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateRotateEnd);
			RefreshSelectedCircleEffect();
			RefreshConnectedBlocksAfterRotate(m_LastRotatedCircle);
		}
	}

	private void ResetRotatePerformData()
	{
		foreach (GoingRotateInstance value in m_GoingRotateInstances.Values)
		{
			ClassManager.Free(value);
		}
		m_GoingRotateInstances.Clear();
	}

	internal void CheckAndStartFlow()
	{
		if (isFreePlaying)
		{
			ForceStopFlowLoopAudio();
			ResetFlowPerformView();
			m_CenterFlowPerformControl?.SetFlowPerformShow(isShow: false);
			m_SuccessAfterFlow = CheckCanReachDestination(m_ToFlowPerforms);
			MoveToNextFlowPerform();
			RefreshAllCircleEffects();
		}
	}

	private void UpdateGoingFlowPerform(float deltaTime)
	{
		if (curState == EState.Playing && (m_CurFlowingView != null || m_IsInCenterFlowPerform))
		{
			m_CurFlowPerformTimer -= deltaTime;
			m_CurFlowingView?.flowControl?.UpdateFlow(deltaTime);
			if (m_IsInCenterFlowPerform)
			{
				m_CenterFlowPerformControl?.UpdateFlow(deltaTime);
			}
			if (!(m_CurFlowPerformTimer > 0f))
			{
				MoveToNextFlowPerform();
			}
		}
	}

	private void MoveToNextFlowPerform()
	{
		m_CurFlowPerformTimer = 0f;
		if (m_IsInCenterFlowPerform)
		{
			m_IsInCenterFlowPerform = false;
			m_CenterFlowPerformControl?.SetFlowPerformShow(isShow: true);
			if (m_SuccessAfterFlow)
			{
				if (m_IsConnectivityFlowPerform)
				{
					m_IsCenterLit = true;
					ResetFlowPerformData();
				}
				else
				{
					SetState(EState.SuccessPerform);
				}
			}
			return;
		}
		m_CurFlowingView?.flowControl?.SetFlowPerformShow(isShow: true);
		(BlockView, ERotatePlateDirection, ERotatePlateDirection) tuple = default;
		if (m_ToFlowPerforms.TryDequeue(ref tuple))
		{
			(m_CurFlowingView, m_CurFlowInDirection, m_CurFlowOutDirection) = tuple;
		}
		else
		{
			m_CurFlowingView = null;
		}
		if (m_CurFlowingView != null)
		{
			m_CurFlowPerformTimer = 2f;
			RotatePlateFlowPerformControl flowControl = m_CurFlowingView.flowControl;
			if (flowControl != null)
			{
				flowControl.flowDuration = CalcBlockFlowDurationBySpeed(m_CurFlowingView.circle, m_CurFlowInDirection, m_CurFlowOutDirection);
				m_CurFlowPerformTimer = Mathf.Min(m_CurFlowPerformTimer, flowControl.flowDuration + 0.1f);
				flowControl.onFlowFinish = MoveToNextFlowPerform;
				bool isReverse = false;
				if (m_CurFlowInDirection == ERotatePlateDirection.Right || (m_CurFlowInDirection == ERotatePlateDirection.Up && m_CurFlowOutDirection == ERotatePlateDirection.Left) || (m_CurFlowInDirection == ERotatePlateDirection.Down && m_CurFlowOutDirection != ERotatePlateDirection.Right))
				{
					isReverse = true;
				}
				PlayFlowLoopAudio();
				flowControl.StartFlow(isReverse);
			}
		}
		else if (m_SuccessAfterFlow)
		{
			StopFlowLoopAudio();
			m_curWorkAudio = AudioManager.Play(m_SfxFlowFinal);
			m_IsInCenterFlowPerform = true;
			m_CurFlowPerformTimer = 5f;
			if ((bool)m_CenterFlowPerformControl)
			{
				m_CurFlowPerformTimer = Mathf.Min(m_CurFlowPerformTimer, m_CenterFlowPerformControl.flowDuration + 0.1f);
				m_CenterFlowPerformControl.onFlowFinish = MoveToNextFlowPerform;
				m_CenterFlowPerformControl.StartFlow(isReverse: false);
			}
		}
		else
		{
			PauseFlowLoopAudio();
			m_CurFlowingView = null;
			m_CurFlowPerformTimer = 0f;
			m_IsInCenterFlowPerform = false;
			m_SuccessAfterFlow = false;
			m_IsConnectivityFlowPerform = false;
			m_ToFlowPerforms.Clear();
			RefreshAllCircleEffects();
		}
	}

	private void ResetFlowPerformData()
	{
		ForceStopFlowLoopAudio();
		m_CurFlowingView = null;
		m_CurFlowPerformTimer = 0f;
		m_IsInCenterFlowPerform = false;
		m_SuccessAfterFlow = false;
		m_IsConnectivityFlowPerform = false;
		m_ToFlowPerforms.Clear();
	}

	private void PlayFlowLoopAudio()
	{
		if (m_IsFlowAudioPlaying)
		{
			if (m_IsFlowAudioPaused)
			{
				AudioManager.Play("Resume_SFX_World_GPO_Puzzle_XSZP");
				m_IsFlowAudioPaused = false;
			}
		}
		else
		{
			AudioManager.Play(m_SfxFlowStart);
			m_IsFlowAudioPlaying = true;
			m_IsFlowAudioPaused = false;
		}
	}

	private void PauseFlowLoopAudio()
	{
		if (m_IsFlowAudioPlaying && !m_IsFlowAudioPaused)
		{
			AudioManager.Play("Pause_SFX_World_GPO_Puzzle_XSZP");
			m_IsFlowAudioPaused = true;
		}
	}

	private void StopFlowLoopAudio()
	{
		if (m_IsFlowAudioPlaying)
		{
			AudioManager.Play(m_SfxFlowStop);
			m_IsFlowAudioPlaying = false;
			m_IsFlowAudioPaused = false;
		}
	}

	private void ForceStopFlowLoopAudio()
	{
		if (m_IsFlowAudioPlaying || m_IsFlowAudioPaused)
		{
			AudioManager.Play("Stop_SFX_World_GPO_Puzzle_XSZP");
			m_IsFlowAudioPlaying = false;
			m_IsFlowAudioPaused = false;
		}
	}

	private void ResetFlowPerformView()
	{
		foreach (Dictionary<int, BlockView> value in m_CircleBlockViewDic.Values)
		{
			foreach (BlockView value2 in value.Values)
			{
				value2.flowControl?.SetFlowPerformShow(isShow: false);
			}
		}
		m_CurLitBlockOrigins.Clear();
		m_IsCenterLit = false;
	}

	private void LightUpConnectedBlocksInstantly()
	{
	}

	private void RefreshConnectedBlocksAfterRotate(ERotatePlateCircle rotatedCircle)
	{
		if (curState != EState.Playing || isInFlowPerform || isRotating)
		{
			return;
		}
		bool flag = CheckCanReachDestination(m_ToFlowPerforms);
		m_TempNewLitSet.Clear();
		m_TempPathBlocks.Clear();
		(BlockView, ERotatePlateDirection, ERotatePlateDirection) item = default;
		while (m_ToFlowPerforms.TryDequeue(ref item))
		{
			m_TempNewLitSet.Add((item.Item1.circle, item.Item1.originPos));
			m_TempPathBlocks.Add(item);
		}
		m_TempDimList.Clear();
		foreach (var curLitBlockOrigin in m_CurLitBlockOrigins)
		{
			if (!m_TempNewLitSet.Contains(curLitBlockOrigin))
			{
				m_TempDimList.Add(curLitBlockOrigin);
			}
		}
		foreach (var tempDim in m_TempDimList)
		{
			m_CurLitBlockOrigins.Remove(tempDim);
			if (m_CircleBlockViewDic.TryGetValue(tempDim.Item1, out var value) && value.TryGetValue(tempDim.Item2, out var value2))
			{
				value2.flowControl?.SetFlowPerformShow(isShow: false);
			}
		}
		if (!flag && m_IsCenterLit)
		{
			m_CenterFlowPerformControl?.SetFlowPerformShow(isShow: false);
			m_IsCenterLit = false;
		}
		foreach (var tempPathBlock in m_TempPathBlocks)
		{
			(ERotatePlateCircle, int) item2 = (tempPathBlock.view.circle, tempPathBlock.view.originPos);
			if ((tempPathBlock.view.circle > rotatedCircle && !m_CurLitBlockOrigins.Contains(item2)) || (tempPathBlock.view.circle <= rotatedCircle && !m_CurLitBlockOrigins.Contains(item2)))
			{
				m_CurLitBlockOrigins.Add(item2);
				m_ToFlowPerforms.Enqueue(tempPathBlock);
			}
		}
		if (m_ToFlowPerforms.Count > 0)
		{
			m_SuccessAfterFlow = flag;
			m_IsConnectivityFlowPerform = !flag;
			MoveToNextFlowPerform();
		}
		else if (flag && !m_IsCenterLit)
		{
			m_IsConnectivityFlowPerform = false;
			m_SuccessAfterFlow = true;
			m_IsInCenterFlowPerform = true;
			m_CurFlowPerformTimer = 5f;
			if ((bool)m_CenterFlowPerformControl)
			{
				m_CurFlowPerformTimer = Mathf.Min(m_CurFlowPerformTimer, m_CenterFlowPerformControl.flowDuration + 0.1f);
				m_CenterFlowPerformControl.onFlowFinish = MoveToNextFlowPerform;
				m_CenterFlowPerformControl.StartFlow(isReverse: false);
			}
		}
		else if (flag)
		{
			SetState(EState.SuccessPerform);
		}
	}

	private void RegisterScreenClickCallback()
	{
		ScreenTouch.On_Click -= OnClicked;
		ScreenTouch.On_Click += OnClicked;
		ScreenTouch.On_DragStart -= OnStartDrag;
		ScreenTouch.On_DragStart += OnStartDrag;
		ScreenTouch.On_DragEnd -= OnEndDrag;
		ScreenTouch.On_DragEnd += OnEndDrag;
	}

	private void UnregisterScreenClickCallback()
	{
		ScreenTouch.On_Click -= OnClicked;
		ScreenTouch.On_DragStart -= OnStartDrag;
		ScreenTouch.On_DragEnd -= OnEndDrag;
	}

	private void UpdateHoverCircleEffectRefresh(float deltaTime)
	{
		if (AppConfigManager.IsPcPlatformForUI && curState == EState.Playing && !isInFlowPerform)
		{
			if (m_HoverCircleCheckTimer <= 0f)
			{
				CheckCircle(new Vector2(Input.mousePosition.x, Input.mousePosition.y), out var circle, out var _);
				SetHoverCircle(circle);
				m_HoverCircleCheckTimer = 0.1f;
			}
			else
			{
				m_HoverCircleCheckTimer -= deltaTime;
			}
		}
	}

	private void SetHoverCircle(ERotatePlateCircle circle)
	{
		if (curState == EState.Playing && !isInFlowPerform && circle != m_CurHoverCircle)
		{
			m_CurHoverCircle = circle;
			RefreshHoverCircleEffect();
		}
	}

	private bool CheckCircle(Vector2 screenPos, out ERotatePlateCircle circle, out BlockView view)
	{
		circle = ERotatePlateCircle.None;
		view = null;
		GameObject gameObjectAt = GetGameObjectAt(screenPos);
		if (!gameObjectAt || !gameObjectAt.transform)
		{
			return false;
		}
		if (!TryGetIModelInParentRecursive(gameObjectAt.transform, out var iModel))
		{
			return false;
		}
		foreach (KeyValuePair<ERotatePlateCircle, Dictionary<int, BlockView>> item in m_CircleBlockViewDic)
		{
			if (item.Value == null || item.Value.Count <= 0)
			{
				continue;
			}
			foreach (BlockView value in item.Value.Values)
			{
				if ((bool)value.transform && iModel.transform == value.transform)
				{
					circle = item.Key;
					view = value;
					return true;
				}
			}
		}
		return false;
	}

	private void OnClicked(Gesture gesture)
	{
		if (CheckCircle(gesture.position, out var circle, out var _) && circle != selectedCircle)
		{
			SetSelectedCircle(circle);
		}
	}

	private void RefreshAllCircleEffects()
	{
		RefreshHoverCircleEffect();
		RefreshSelectedCircleEffect();
	}

	private void RefreshHoverCircleEffect()
	{
		foreach (PlayableObjectSpawner value2 in m_CircleHoverEffectObj.Values)
		{
			value2?.SetVisible(visible: false, EEntityHideSource.PlayableBusinessLogic);
		}
		if (m_CurHoverCircle == ERotatePlateCircle.None || m_CurHoverCircle == selectedCircle || curState != EState.Playing || isInFlowPerform || !m_CircleHoverEffectObj.TryGetValue(m_CurHoverCircle, out var value))
		{
			return;
		}
		value?.SetVisible(visible: true, EEntityHideSource.PlayableBusinessLogic);
		value.TryGetWorldEntity(out var entityHandle);
		ItemModelControl itemModelControl = entityHandle?.GetEntity<AliveEntity>().model as ItemModelControl;
		if (!(itemModelControl != null))
		{
			return;
		}
		foreach (ItemEffectControl itemEffectControl in itemModelControl.itemEffectControls)
		{
			foreach (ParticleSystem item in itemEffectControl.EffectControl.particleSystemArr)
			{
				item.Simulate(0f);
				item.Play(withChildren: true);
			}
		}
	}

	private void RefreshSelectedCircleEffect()
	{
		foreach (PlayableObjectSpawner value2 in m_CircleSelectEffectObjDic.Values)
		{
			value2?.SetVisible(visible: false, EEntityHideSource.PlayableBusinessLogic);
		}
		if (selectedCircle == ERotatePlateCircle.None || curState != EState.Playing || isInFlowPerform || !m_CircleSelectEffectObjDic.TryGetValue(selectedCircle, out var value))
		{
			return;
		}
		value?.SetVisible(visible: true, EEntityHideSource.PlayableBusinessLogic);
		value.TryGetWorldEntity(out var entityHandle);
		ItemModelControl itemModelControl = entityHandle?.GetEntity<AliveEntity>()?.model as ItemModelControl;
		if (!itemModelControl)
		{
			return;
		}
		foreach (ItemEffectControl itemEffectControl in itemModelControl.itemEffectControls)
		{
			if (itemEffectControl?.EffectControl?.particleSystemArr == null)
			{
				continue;
			}
			foreach (ParticleSystem item in itemEffectControl.EffectControl.particleSystemArr)
			{
				item.Simulate(0f);
				item.Play(withChildren: true);
			}
		}
	}

	private void CreateCircleEffectInstances()
	{
		foreach (PlayableObjectSpawner value in m_CircleSelectEffectObjDic.Values)
		{
			value.CreateInstance();
		}
		foreach (PlayableObjectSpawner value2 in m_CircleHoverEffectObj.Values)
		{
			value2.CreateInstance();
		}
	}

	private void DestroyCircleEffectInstances()
	{
		foreach (PlayableObjectSpawner value in m_CircleSelectEffectObjDic.Values)
		{
			value.DestroyInstance();
		}
		foreach (PlayableObjectSpawner value2 in m_CircleHoverEffectObj.Values)
		{
			value2.DestroyInstance();
		}
	}

	private void SetSelectedCircle(ERotatePlateCircle circle)
	{
		if (curState == EState.Playing && !isDoorOpening && !isInFlowPerform && circle != selectedCircle)
		{
			selectedCircle = circle;
			RefreshAllCircleEffects();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_XSZP_Switch");
		}
	}

	private void SetNextCircle()
	{
		if (curState == EState.Playing && !isDoorOpening && !isInFlowPerform)
		{
			ERotatePlateCircle eRotatePlateCircle = selectedCircle - 1;
			if (eRotatePlateCircle <= ERotatePlateCircle.None)
			{
				eRotatePlateCircle = ERotatePlateCircle.Out;
			}
			SetSelectedCircle(eRotatePlateCircle);
		}
	}

	private void OnStartDrag(Gesture gesture)
	{
		if (m_DragTouchId == -1 && CheckCircle(gesture.position, out var circle, out m_DragStartBlockView))
		{
			if (selectedCircle != circle)
			{
				SetSelectedCircle(circle);
			}
			m_DragTouchId = gesture.GetFingerId();
			m_DragStartPosition = gesture.position;
		}
	}

	private void OnEndDrag(Gesture gesture)
	{
		if (gesture.GetFingerId() != m_DragTouchId)
		{
			return;
		}
		if (isFreePlaying && m_DragStartBlockView != null && m_DragStartBlockView.circle == selectedCircle)
		{
			Vector2 lhs = gesture.position - m_DragStartPosition;
			if (lhs.sqrMagnitude >= 64f)
			{
				Vector2 rhs = new Vector2(Mathf.Cos(m_DragStartBlockView.curAngle * (MathF.PI / 180f)), 0f - Mathf.Sin(m_DragStartBlockView.curAngle * (MathF.PI / 180f)));
				DoRotatePlate(selectedCircle, (Vector2.Dot(lhs, rhs) > 0f) ? 1 : (-1));
			}
		}
		ResetDragData();
	}

	private void ResetDragData()
	{
		m_DragStartPosition = Vector2.zero;
		m_DragStartBlockView = null;
		m_DragTouchId = -1;
	}

	private void PlayOpenDoorPerform()
	{
		if (!m_MainObjTransform)
		{
			MJLog.LogError("星沙刻痕 大门对象不存在,播放开门动画失败", ELogModule.Playable);
			OnOpenDoorPerformFinished();
			return;
		}
		m_OpenDoorPerformTimer = m_OpenDoorTime + 1f;
		List<BlockView> list = AzurCollectionPool<List<BlockView>, BlockView>.Get();
		list.Clear();
		List<BlockView> list2 = AzurCollectionPool<List<BlockView>, BlockView>.Get();
		list2.Clear();
		Vector3 vector = m_MainObjTransform.right * m_OpenDoorDistance;
		Vector3 vector2 = -1f * vector;
		CollectOpenDoorParts(list, list2);
		foreach (BlockView item in list)
		{
			Transform transform = item.transform;
			item.SetDoorOpened(vector);
			if ((bool)transform)
			{
				CollectOpenDoorPerformTween(transform, transform.position + vector);
			}
		}
		foreach (Transform leftDoorTransform in m_LeftDoorTransforms)
		{
			if ((bool)leftDoorTransform)
			{
				CollectOpenDoorPerformTween(leftDoorTransform, leftDoorTransform.position + vector);
			}
		}
		foreach (BlockView item2 in list2)
		{
			Transform transform2 = item2.transform;
			item2.SetDoorOpened(vector2);
			if ((bool)transform2)
			{
				CollectOpenDoorPerformTween(transform2, transform2.position + vector2);
			}
		}
		foreach (Transform rightDoorTransform in m_RightDoorTransforms)
		{
			Transform transform3 = rightDoorTransform.transform;
			if ((bool)transform3)
			{
				CollectOpenDoorPerformTween(transform3, transform3.position + vector2);
			}
		}
		if ((bool)m_CenterTransform)
		{
			CollectOpenDoorPerformTween(m_CenterTransform, m_CenterTransform.position + vector2);
		}
		AzurCollectionPool<List<BlockView>, BlockView>.Release(list);
		AzurCollectionPool<List<BlockView>, BlockView>.Release(list2);
		void CollectOpenDoorPerformTween(Transform trans, Vector3 newPos)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tween = trans.DOMove(newPos, m_OpenDoorTime).SetEase(Ease.InOutQuad).SetAutoKill();
			m_SuccessPerformTweens.Add(tween);
			tween.OnComplete(() =>
			{
				CheckOpenDoorPerformFinished(tween);
			}).OnKill(() =>
			{
				m_SuccessPerformTweens.Remove(tween);
			});
		}
	}

	private void SetDoorOpened()
	{
		if (m_MainObj == null)
		{
			return;
		}
		List<BlockView> list = AzurCollectionPool<List<BlockView>, BlockView>.Get();
		list.Clear();
		List<BlockView> list2 = AzurCollectionPool<List<BlockView>, BlockView>.Get();
		list2.Clear();
		Vector3 vector = m_MainObj.GetWorldRotation() * Vector3.right * m_OpenDoorDistance;
		Vector3 openOffset = -1f * vector;
		CollectOpenDoorParts(list, list2);
		foreach (BlockView item in list)
		{
			item.SetDoorOpened(vector, applyImmediately: true);
		}
		foreach (BlockView item2 in list2)
		{
			item2.SetDoorOpened(openOffset, applyImmediately: true);
		}
		AzurCollectionPool<List<BlockView>, BlockView>.Release(list);
		AzurCollectionPool<List<BlockView>, BlockView>.Release(list2);
		OpenDoorInstanceImmediately();
	}

	private void OpenDoorInstanceImmediately()
	{
		if (!m_MainObjTransform)
		{
			return;
		}
		Vector3 vector = m_MainObjTransform.right * m_OpenDoorDistance;
		Vector3 vector2 = -1f * vector;
		foreach (Transform leftDoorTransform in m_LeftDoorTransforms)
		{
			if ((bool)leftDoorTransform)
			{
				leftDoorTransform.position += vector;
			}
		}
		foreach (Transform rightDoorTransform in m_RightDoorTransforms)
		{
			if ((bool)rightDoorTransform)
			{
				rightDoorTransform.position += vector2;
			}
		}
		if ((bool)m_CenterTransform)
		{
			m_CenterTransform.position += vector2;
		}
	}

	private void CollectOpenDoorParts(List<BlockView> leftParts, List<BlockView> rightParts)
	{
		foreach (KeyValuePair<ERotatePlateCircle, Dictionary<int, BlockView>> item in m_CircleBlockViewDic)
		{
			if (!m_CircleBlockDataDic.TryGetValue(item.Key, out var value))
			{
				continue;
			}
			foreach (KeyValuePair<int, BlockView> item2 in item.Value)
			{
				if (item2.Key >= 1 && item2.Key <= value.Count)
				{
					if ((float)value.get_Item(item2.Key - 1).curPos <= Mathf.Ceil((float)circlePosCount / 2f))
					{
						rightParts.Add(item2.Value);
					}
					else
					{
						leftParts.Add(item2.Value);
					}
				}
			}
		}
	}

	private void ForceCompleteOpenDoorPerform()
	{
		if (m_SuccessPerformTweens.Count == 0)
		{
			return;
		}
		List<TweenerCore<Vector3, Vector3, VectorOptions>> list = AzurCollectionPool<List<TweenerCore<Vector3, Vector3, VectorOptions>>, TweenerCore<Vector3, Vector3, VectorOptions>>.Get();
		list.Clear();
		list.AddRange(m_SuccessPerformTweens);
		foreach (TweenerCore<Vector3, Vector3, VectorOptions> item in list)
		{
			item.Complete();
		}
		AzurCollectionPool<List<TweenerCore<Vector3, Vector3, VectorOptions>>, TweenerCore<Vector3, Vector3, VectorOptions>>.Release(list);
		m_SuccessPerformTweens.Clear();
	}

	private void RewindOpenDoorPerform()
	{
		if (m_SuccessPerformTweens.Count == 0)
		{
			return;
		}
		List<TweenerCore<Vector3, Vector3, VectorOptions>> list = AzurCollectionPool<List<TweenerCore<Vector3, Vector3, VectorOptions>>, TweenerCore<Vector3, Vector3, VectorOptions>>.Get();
		list.Clear();
		list.AddRange(m_SuccessPerformTweens);
		foreach (TweenerCore<Vector3, Vector3, VectorOptions> item in list)
		{
			item.Rewind();
			item.Kill();
		}
		AzurCollectionPool<List<TweenerCore<Vector3, Vector3, VectorOptions>>, TweenerCore<Vector3, Vector3, VectorOptions>>.Release(list);
		m_SuccessPerformTweens.Clear();
	}

	private void CheckOpenDoorPerformFinished(TweenerCore<Vector3, Vector3, VectorOptions> tween)
	{
		if (m_SuccessPerformTweens.Count != 0 && tween != null && m_SuccessPerformTweens.Remove(tween) && m_SuccessPerformTweens.Count == 0)
		{
			OnOpenDoorPerformFinished();
		}
	}

	private void OnOpenDoorPerformFinished(bool isTimerEnd = false)
	{
		m_OpenDoorPerformTimer = 0f;
		SetState(EState.Finished);
	}

	private void UpdateOpenDoorPerformTimer(float deltaTime)
	{
		if (m_OpenDoorPerformTimer > 0f)
		{
			m_OpenDoorPerformTimer -= deltaTime;
			if (m_OpenDoorPerformTimer <= 0f)
			{
				m_OpenDoorPerformTimer = 0f;
				OnOpenDoorPerformFinished(isTimerEnd: true);
			}
		}
	}

	private void CutIntoPlayCamera()
	{
		if (!m_MainObjTransform)
		{
			MJLog.LogError("【星沙刻痕】找不到星沙刻痕大门物件,切关卡相机失败", ELogModule.Playable);
			OnPlayCameraCutInBlendFinish();
			return;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("LookAt", m_MainObjTransform);
		commonArgs.SetValue("BlendStyle", m_InitData.cameraBlendStyle);
		if (m_InitData.cutInBlendTime > 0f)
		{
			InputManager.SetUIActionEnabled(v: false);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.WorldCamera);
			AzurWorld.WorldCameraMgr.ChangeToCamera(m_MainObjTransform, m_CameraConfigId, m_InitData.cutInBlendTime, () =>
			{
				OnPlayCameraCutInBlendFinish();
			}, commonArgs);
			m_CameraCutInTimer = m_InitData.cutInBlendTime + 1f;
		}
		else
		{
			InputManager.SetUIActionEnabled(v: false);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.WorldCamera);
			AzurWorld.WorldCameraMgr.ChangeToCamera(m_MainObjTransform, m_CameraConfigId, m_InitData.cutInBlendTime, null, commonArgs);
			OnPlayCameraCutInBlendFinish();
		}
		commonArgs.Free();
	}

	private void OnPlayCameraCutInBlendFinish(bool isTimerEnd = false)
	{
		m_CameraCutInTimer = 0f;
		if (curState == EState.StartPerform)
		{
			if (isTimerEnd && (bool)m_MainObjTransform)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("LookAt", m_MainObjTransform);
				commonArgs.SetValue("BlendStyle", m_InitData.cameraBlendStyle);
				AzurWorld.WorldCameraMgr.ChangeToCamera(m_MainObjTransform, m_CameraConfigId, m_InitData.cutInBlendTime, null, commonArgs);
				commonArgs.Free();
			}
			InputManager.SetUIActionEnabled(v: true);
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.WorldCamera);
			m_IsInPlayCamera = true;
			SetState(EState.Playing);
		}
	}

	private void CutOutPlayCamera(bool immediately)
	{
		if (!m_IsInPlayCamera || m_CameraCutOutTimer > 0f)
		{
			return;
		}
		float num = (immediately ? 0f : m_InitData.cutOutBlendTime);
		if (num > 0f)
		{
			InputManager.SetUIActionEnabled(v: false);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.WorldCamera);
			AzurWorld.WorldCameraMgr.ExitCamera(num, () =>
			{
				OnPlayCameraCutOutBlendFinish();
			});
			m_CameraCutOutTimer = num + 1f;
		}
		else
		{
			InputManager.SetUIActionEnabled(v: false);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.WorldCamera);
			AzurWorld.WorldCameraMgr.ExitCamera(0f);
			OnPlayCameraCutOutBlendFinish();
		}
	}

	private void OnPlayCameraCutOutBlendFinish(bool isTimerEnd = false)
	{
		if (m_IsInPlayCamera)
		{
			m_CameraCutOutTimer = 0f;
			if (isTimerEnd)
			{
				AzurWorld.WorldCameraMgr.ExitCamera(0f);
			}
			InputManager.SetUIActionEnabled(v: true);
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.WorldCamera);
			m_IsInPlayCamera = false;
		}
	}

	private void UpdateCameraBlendTimer(float deltaTime)
	{
		if (m_CameraCutInTimer > 0f)
		{
			m_CameraCutInTimer -= deltaTime;
			if (m_CameraCutInTimer <= 0f)
			{
				m_CameraCutInTimer = 0f;
				OnPlayCameraCutInBlendFinish(isTimerEnd: true);
			}
		}
		if (m_CameraCutOutTimer > 0f)
		{
			m_CameraCutOutTimer -= deltaTime;
			if (m_CameraCutOutTimer <= 0f)
			{
				m_CameraCutOutTimer = 0f;
				OnPlayCameraCutOutBlendFinish(isTimerEnd: true);
			}
		}
	}

	private void ShowRotatePlateUI()
	{
		RegisterGameUiEvent();
		SetPetActive(active: false);
		UIManager.Open<PageRotatePlate>();
	}

	private void CloseRotatePlateUI()
	{
		UnregisterGameUiEvent();
		SetPetActive(active: true);
		UIManager.Close<PageRotatePlate>();
	}

	private void SetPetActive(bool active)
	{
		if (active)
		{
			GetCurrentPetEntity()?.SetShow();
		}
		else
		{
			GetCurrentPetEntity()?.SetDisappear();
		}
	}

	private PetEntity GetCurrentPetEntity()
	{
		return (GetCurrentHeroEntity()?.data?.petEntity)?.GetEntity<PetEntity>();
	}

	private HeroEntity GetCurrentHeroEntity()
	{
		EntityHandle entityHandle = EntityManager.ControllingHeroEntity;
		if (entityHandle?.entity == null)
		{
			entityHandle = AzurWorld.playerMgr?.myPlayerData?.GetHeroEntity();
		}
		return entityHandle?.GetEntity<HeroEntity>();
	}

	private void RegisterGameUiEvent()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateRotate, OnUiRotateClick);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateReset, OnUiResetClick);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateFlow, OnUiFlowClick);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateQuit, OnUiQuitClick);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateChangeCircle, OnUiChangeCircleClick);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotateHelpGameEnd, OnForceComplete);
	}

	private void UnregisterGameUiEvent()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateRotate, OnUiRotateClick);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateReset, OnUiResetClick);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateFlow, OnUiFlowClick);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateQuit, OnUiQuitClick);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateChangeCircle, OnUiChangeCircleClick);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotateHelpGameEnd, OnForceComplete);
	}

	private void OnUiRotateClick(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (num != 0)
		{
			DoRotatePlate(selectedCircle, (num > 0) ? posChangePerRotate : (-posChangePerRotate));
		}
	}

	private void OnUiResetClick(EWorldEvent id, VarList args)
	{
		if (curState == EState.Playing && !isDoorOpening && !m_SuccessAfterFlow)
		{
			ForceStopFlowLoopAudio();
			ResetPlayingDataToIdle();
			ResetFlowPerformView();
			m_CenterFlowPerformControl?.SetFlowPerformShow(isShow: false);
			ResetBlockViewsTransformToData();
			curState = EState.Playing;
			selectedCircle = ERotatePlateCircle.Out;
			RefreshAllCircleEffects();
		}
	}

	private void OnUiFlowClick(EWorldEvent id, VarList args)
	{
		CheckAndStartFlow();
	}

	private void OnUiQuitClick(EWorldEvent id, VarList args)
	{
		StopInternal();
	}

	private void OnUiChangeCircleClick(EWorldEvent id, VarList args)
	{
		SetNextCircle();
	}

	private void OnForceComplete(EWorldEvent id, VarList args)
	{
		if (curState == EState.Playing || curState == EState.StartPerform)
		{
			ResetFlowPerformData();
			ResetRotatePerformData();
			SetState(EState.SuccessPerform);
		}
	}

	public static bool TryGetIModelInParentRecursive(Transform transform, out IModel iModel)
	{
		iModel = null;
		if (!transform)
		{
			return false;
		}
		if (transform.TryGetComponent<IModel>(out iModel))
		{
			return true;
		}
		if (!transform.parent)
		{
			return false;
		}
		return TryGetIModelInParentRecursive(transform.parent, out iModel);
	}

	private bool TryGetNumericSuffix(string s, out int value)
	{
		value = 0;
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		int num = 1;
		int num2 = s.Length - 1;
		bool result = false;
		while (num2 >= 0 && char.IsDigit(s.get_Chars(num2)))
		{
			result = true;
			int num3 = s.get_Chars(num2) - 48;
			value += num3 * num;
			num *= 10;
			num2--;
		}
		return result;
	}

	private float CalcBlockFlowDurationBySpeed(ERotatePlateCircle circle, ERotatePlateDirection inDirection, ERotatePlateDirection outDirection)
	{
		if (m_flowSpeed <= 0f)
		{
			return 1.9f;
		}
		float directionApproxLength = GetDirectionApproxLength(circle, inDirection);
		float directionApproxLength2 = GetDirectionApproxLength(circle, outDirection);
		float num = (directionApproxLength + directionApproxLength2) * 0.5f;
		if (num <= 0f)
		{
			return 1.9f;
		}
		return Mathf.Clamp(num / m_flowSpeed, 0.05f, 1.9f);
	}

	private float GetDirectionApproxLength(ERotatePlateCircle circle, ERotatePlateDirection direction)
	{
		float verticalApproxLength = GetVerticalApproxLength(circle, direction);
		if (direction == ERotatePlateDirection.Left || direction == ERotatePlateDirection.Right)
		{
			return verticalApproxLength * 1.5f;
		}
		return verticalApproxLength;
	}

	private float GetVerticalApproxLength(ERotatePlateCircle circle, ERotatePlateDirection direction)
	{
		float circleRadius = GetCircleRadius(ERotatePlateCircle.In);
		float circleRadius2 = GetCircleRadius(ERotatePlateCircle.Mid);
		float circleRadius3 = GetCircleRadius(ERotatePlateCircle.Out);
		float a = Mathf.Abs(circleRadius2 - circleRadius);
		float num = Mathf.Abs(circleRadius3 - circleRadius2);
		float num2 = Mathf.Max(a, num);
		if (num2 <= 0f)
		{
			num2 = 1f;
		}
		switch (circle)
		{
		case ERotatePlateCircle.In:
			return Mathf.Max(a, num2);
		case ERotatePlateCircle.Mid:
			if (direction != ERotatePlateDirection.Up)
			{
				return Mathf.Max(a, num2);
			}
			return Mathf.Max(num, num2);
		case ERotatePlateCircle.Out:
			return Mathf.Max(num, num2);
		default:
			return num2;
		}
	}

	private float GetCircleRadius(ERotatePlateCircle circle)
	{
		if (m_CircleRadius.TryGetValue(circle, out var value))
		{
			return value;
		}
		return 0f;
	}

	private bool TryGetViewFromData(BlockData data, out BlockView view)
	{
		view = null;
		if (data == null)
		{
			return false;
		}
		if (!m_CircleBlockViewDic.TryGetValue(data.circle, out var value) || value == null || !value.TryGetValue(data.originPos, out view))
		{
			return false;
		}
		return true;
	}

	private bool TryGetViewFromData(BlockView view, out BlockData data)
	{
		data = null;
		if (view == null)
		{
			return false;
		}
		if (!m_CircleBlockDataDic.TryGetValue(view.circle, out var value) || value == null || view.originPos <= 0 || view.originPos >= value.Count)
		{
			return false;
		}
		data = value.get_Item(view.originPos - 1);
		return true;
	}

	private GameObject GetGameObjectAt(Vector2 position)
	{
		if (Camera.main == null)
		{
			return null;
		}
		Ray ray = Camera.main.ScreenPointToRay(position);
		LayerMask layerMask = 512;
		if (Physics.Raycast(ray, out var hitInfo, 100f, layerMask))
		{
			return hitInfo.collider.gameObject;
		}
		return null;
	}

	private float GetAngleWithCurPos(int curPos)
	{
		return 360f * ((float)curPos - 0.5f) / (float)circlePosCount;
	}

	private BlockView GetBlockView(BlockData blockData)
	{
		return GetBlockView(blockData.circle, blockData.originPos);
	}

	private BlockView GetBlockView(ERotatePlateCircle circle, int originPos)
	{
		if (m_CircleBlockViewDic.TryGetValue(circle, out var value) && value.TryGetValue(originPos, out var value2))
		{
			return value2;
		}
		return null;
	}

	private BlockView GetBlockViewAtPos(ERotatePlateCircle circle, int curPos)
	{
		if (!m_CircleBlockDataDic.TryGetValue(circle, out var value))
		{
			return null;
		}
		foreach (BlockData item in value)
		{
			if (item.curPos == curPos)
			{
				return GetBlockView(item);
			}
		}
		return null;
	}
}
