using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using AzurEngine.Streamix;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using RootMotion;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

[Lens.Gameplay.Modules.BigWorld.CanvasCore.Design.Color("007979")]
[Name("通用玩法 叠叠乐", 0)]
[Category("世界/玩法")]
[Description("通用玩法 叠叠乐")]
public class PuzzleJengaInitNode : WorldUpdatableFlowNode
{
	public enum JengaResult
	{
		Miss,
		Good,
		Perfect
	}

	public enum JengaRshortcutKey
	{
		LeftButton,
		Esc,
		Reset,
		EnterPuzzleJenga,
		CancelEnterPuzzle
	}

	public enum JengaHomePlaceState
	{
		Placing,
		Finish
	}

	private struct ScoreRuleEntry
	{
		public float threshold;

		public JengaResult result;

		public int score;
	}

	private struct RestoreSculptureContext
	{
		public int generation;

		public int dictKey;

		public int layerIndex;

		public Vector3 localPosition;

		public bool needLoopEffect;
	}

	private struct JengaStreamixInstance
	{
		public InstanceHandle handle;

		public int spawnerId;

		public Vector3 localPos;

		public Quaternion localRot;

		public Vector3 scale;

		public Vector3 scatterStartPos;

		public Quaternion scatterStartRot;

		public Vector3 scatterDir;

		public float scatterDist;

		public float scatterUp;

		public Quaternion scatterTargetRot;

		public float scatterDelay;

		public float scatterElapsed;
	}

	private struct StackedGoLayer
	{
		public int dictKey;

		public int spawnerId;

		public Vector3 localPos;

		public int layerIndex;
	}

	private struct PendingRecycle
	{
		public PuzzleSpawnerObject obj;

		public GameObject go;

		public float timer;
	}

	private FlowInput m_NodeCreateInitInput;

	private FlowInput m_PlayableStartInitInput;

	private FlowInput m_ScatterFlowInput;

	private FlowInput m_StartPlayableFailFlowInput;

	private FlowInput m_LoadSculptureInput;

	private FlowOutput m_CreateSculptureOnce;

	private FlowOutput m_PlayableReset;

	private FlowOutput m_PlayableOver;

	private FlowOutput m_ScatterOverFlow;

	private FlowOutput m_LoadSculptureOverFlow;

	private ValueInput<EntityHandle> m_BaseEntity;

	private ValueInput<EntityHandle> m_CameraTarget;

	private ValueInput<string> m_SculptureSpawnerParamsStr;

	[Name("摆放失败音效", 0)]
	public BBParameter<string> m_PlaceMissAudio;

	[Name("摆放成功音效", 0)]
	public BBParameter<string> m_PlaceGoodAudio;

	[Name("摆放完美音效", 0)]
	public BBParameter<string> m_PlacePerfectAudio;

	[Name("当前Spawner雕像对象", 0)]
	public BBParameter<PuzzleSpawnerObject> m_CurSculptureObject;

	[Name("当前雕像对象创建的位置", 0)]
	public BBParameter<Vector3> m_CurSculptureCreatePos;

	[Name("雕像SpawnerList", 0)]
	public BBParameter<List<int>> m_SculptureSpawnerList;

	[Name("Spawner雕像数量", 0)]
	public BBParameter<int> m_CurSculptureCount;

	[Name("当前生成Spawner雕像Index", 0)]
	public BBParameter<int> m_CurSculptureIndex;

	[Name("最多生成的雕像数量", 0)]
	public BBParameter<int> m_MaxSculptureCount;

	[Name("当前雕像掉落数量", 0)]
	public BBParameter<int> m_CurSculptureFallCount;

	[Name("相机每次抬高的高度", 0)]
	public BBParameter<float> m_CameraHeightOffset;

	[Name("雕像空中创建抬高的高度", 0)]
	public BBParameter<float> m_SculptureCreateHeightOffset;

	[Name("雕像空中移动速度", 0)]
	public BBParameter<float> m_SculptureMoveSpeed;

	[Name("雕像空中横向移动半径", 0)]
	public BBParameter<float> m_SculptureHorizontalRadius;

	[Name("雕像空中纵向移动半径", 0)]
	public BBParameter<float> m_SculptureVerticalRadius;

	[Name("雕像下落速度", 0)]
	public BBParameter<float> m_SculptureFallSpeed;

	[Name("雕像被弹开的力的大小", 0)]
	public BBParameter<float> m_SculptureBounceForce;

	[Name("雕像被弹开后消失时间", 0)]
	public BBParameter<float> m_SculptureHideTime;

	[Name("雕像成功超过N个产生晃动", 0)]
	public BBParameter<int> m_StartSculptureShakeCount;

	[Name("雕像晃动周期", 0)]
	public BBParameter<float> m_SculptureShakeSwingPeriod;

	[Name("雕像晃动角度基数", 0)]
	public BBParameter<float> m_SculptureShakeAngleBase;

	[Name("播放的音效Name", 0)]
	public BBParameter<string> m_MediaPackageName;

	[Name("本次游戏得分", 0)]
	public BBParameter<uint> m_CurPlayableScore;

	[Name("是否停止循环创建雕像调用", 0)]
	public BBParameter<bool> m_IsStopSculptureCall;

	[Name("是否创建下一个雕像", 0)]
	public BBParameter<bool> m_IsCreateSculpture;

	[Name("黑屏时间/s", 0)]
	public BBParameter<float> m_BlackMaskTime;

	[Name("黑屏渐隐时间/s", 0)]
	public BBParameter<float> m_BlackMaskHideTime;

	[Name("黑屏渐显时间/s", 0)]
	public BBParameter<float> m_BlackMaskShowTime;

	[Name("结算镜头停留时间/s", 0)]
	public BBParameter<float> m_CurCameraStayTime;

	[Name("结算镜头每秒上移距离", 0)]
	public BBParameter<float> m_CurCameraMoveDis;

	[Name("结算镜头上移距离最大值", 0)]
	public BBParameter<float> m_CurCameraMoveDisMax;

	[Name("结算镜头每秒后移距离", 0)]
	public BBParameter<float> m_CurCameraLeanBack;

	[Name("结算镜头后移距离最大值", 0)]
	public BBParameter<float> m_CurCameraLeanBackMax;

	[Name("结算镜头每秒后仰旋转角度", 0)]
	public BBParameter<float> m_CurCameraRotateAngle;

	[Name("结算镜头最大仰旋转角度", 0)]
	public BBParameter<float> m_CurCameraRotateAngleMax;

	[Name("结算镜头最大高度偏移增量", 0)]
	public BBParameter<float> m_CurCameraMaxHeightOffset;

	[Name("结算镜头顶端减速缩放比例", 0)]
	public BBParameter<float> m_CurCameraMoveTimeScale;

	[Name("雕像溶解销毁时间", 0)]
	public BBParameter<float> m_CurSculptureGoDissolveTime;

	[Name("专用小鸣鸟对象Object", 0)]
	public BBParameter<PuzzleSpawnerObject> m_BirdObject;

	[Name("小鸣鸟每秒向上飞行速度", 0)]
	public BBParameter<float> m_BirdUpFlyMoveDis;

	[Name("小鸣鸟每秒向前飞行速度", 0)]
	public BBParameter<float> m_BirdForwardFlyMoveDis;

	[Name("小鸣鸟飞行总距离", 0)]
	public BBParameter<float> m_BirdFlyMoveTotalDis;

	[Name("雕像散落多少秒触发渐隐", 0)]
	public BBParameter<float> m_SculptureScatterTime;

	[Name("雕像渐隐消失时间", 0)]
	public BBParameter<float> m_SculptureFadeTime;

	[Name("当前堆叠成功雕像数量", 0)]
	public BBParameter<int> m_PlaceSuccSculptureCount;

	[Name("叠叠乐存档名", 0)]
	public BBParameter<string> m_JengaArchiveName;

	[Name("积分规则", 0)]
	public BBParameter<string> m_JengaScoreRule;

	[Name("无限模式上限层数", 0)]
	public BBParameter<int> m_UnlimitedModeCap;

	[Name("Streamix启用层数阈值", 0)]
	public BBParameter<int> m_StreamixLayerThreshold;

	[Name("是否为活动叠叠乐", 0)]
	public BBParameter<int> m_IsActiveJenga;

	[Name("是否显示宝箱", 0)]
	public BBParameter<bool> m_ShowRewardBox = true;

	[Name("叠叠乐特效参数", 0)]
	public BBParameter<string> m_PuzzleEffectParamsStr;

	private bool m_IsShake;

	private Flow m_CurFlow;

	private bool m_IsPlayPlayable;

	private bool m_IsEntityHidden;

	private bool m_IsSettlementState;

	private bool m_IsPlayableOverDispatched;

	private bool m_IsStartDissolveSculpture;

	private bool m_IsStartFadeSculpture;

	private bool m_IsStartSettlementShot;

	private bool m_CurSculptureReplaceIsFinish = true;

	private bool m_IsResetting;

	private bool m_IsSculptureStackHidden;

	private int m_CreationGeneration;

	private PuzzleSpawnerObject m_PendingBirdObj;

	private PuzzleSpawnerObject m_PendingSculptureObj;

	private Transform m_SculptureRoot;

	private Quaternion m_DefaultRotation;

	private Vector3 m_CurSculptureBasePos;

	private float m_TotalSculptureCreateHeight;

	private float m_TotalCameraHeight;

	private Vector3 m_CamAnchorLocalPos;

	private Quaternion m_CamAnchorLocalRot = Quaternion.identity;

	private bool m_CamAnchorAuthoredCaptured;

	private int m_CurFallSculptureIndex = -1;

	private float m_OriginCameraPositionY;

	private Action<GameObject> m_DissolveCallback;

	private float m_DissolveTime;

	private float m_FadeTime;

	private float m_CameraMoveSlowDown = 1f;

	private GameObject m_TopSculptureGo;

	private List<int> m_CurTimerIds = new List<int>();

	private PlayableItemControllerComponet m_CurSculptureComponet;

	private List<uint> m_PlayScoreList = new List<uint>();

	private Dictionary<JengaResult, int> m_JengaResults = new Dictionary<JengaResult, int>();

	private Dictionary<int, float> m_SculptureHeightDict = new Dictionary<int, float>();

	private Dictionary<int, float> m_SculpturePivotOffsetDict = new Dictionary<int, float>();

	private Dictionary<int, PuzzleSpawnerObject> m_BirdObjectDict = new Dictionary<int, PuzzleSpawnerObject>();

	private Dictionary<int, PuzzleSpawnerObject> m_PuzzleSpawnerDict = new Dictionary<int, PuzzleSpawnerObject>();

	private List<Material> m_SculptureMatList = new List<Material>();

	private string[] m_CachedMediaNames;

	private bool m_HasPlayedPlacementAudio;

	private List<ScoreRuleEntry> m_ParsedScoreRules = new List<ScoreRuleEntry>();

	private int m_AccumulatedScore;

	private bool m_IsUnlimitedMode;

	private int m_UnlimitedMissLimit;

	private int m_UnlimitedHardCap;

	private List<int> m_PlacedSpawnerIds = new List<int>();

	private List<Vector3> m_PlacedLocalPositions = new List<Vector3>();

	private float m_BirdFlyMoveInterval = 0.02f;

	private Vector3 m_LeftUpDirection = new Vector3(-0.707f, 0.707f, 0f);

	private Vector3 m_RightUpDirection = new Vector3(0.707f, 0.707f, 0f);

	private float m_TargetMaxAngle;

	private float m_CurrentMaxAngle;

	private const float MAX_ANGLE_LERP_SPEED = 3f;

	private float m_AccumulatedTime;

	private bool m_IsSmoothCameraMove;

	private float m_TargetCameraY;

	private const float CAMERA_LERP_SPEED = 5f;

	private float m_CameraLeanBackDist;

	private bool m_IsShakeResetting;

	private const float SHAKE_RESET_SPEED = 8f;

	private List<Material> m_AllSculptureFadeMat = new List<Material>();

	private readonly List<IEnumerator> m_ActiveScatterCoroutines = new List<IEnumerator>();

	private float m_ScatterDistMin = 0.5f;

	private float m_ScatterDistMax = 1f;

	private float m_ScatterUpMin = 1f;

	private float m_ScatterUpMax = 2f;

	private float m_ScatterMaxDelay = 0.2f;

	private float m_ScatterDuration = 1.2f;

	private Dictionary<GameObject, List<(MeshRenderer renderer, Material[] originals)>> m_OriginalMaterialsCache = new Dictionary<GameObject, List<(MeshRenderer, Material[])>>();

	private List<MeshRenderer> m_TempRendererList = new List<MeshRenderer>(8);

	private readonly List<Material> m_TempPerRendererMatList = new List<Material>(8);

	private readonly List<Material> m_TempSharedMatList = new List<Material>(8);

	private Dictionary<GameObject, List<(MeshRenderer renderer, List<Material> fadeMats)>> m_FadeMatCache = new Dictionary<GameObject, List<(MeshRenderer, List<Material>)>>();

	private List<string> m_PuzzleEffectPath = new List<string>();

	private List<IEffect> m_PuzzleEffectGo = new List<IEffect>();

	private List<EffectPool.EffectHandleRef> m_PuzzleEffectHandleRefs = new List<EffectPool.EffectHandleRef>();

	private List<IEffect> m_PuzzleLoopEffectGo = new List<IEffect>();

	private List<EffectPool.EffectHandleRef> m_PuzzleLoopEffectHandleRefs = new List<EffectPool.EffectHandleRef>();

	private readonly Dictionary<PuzzleSpawnerObject, RestoreSculptureContext> m_RestoreSculptureContexts = new Dictionary<PuzzleSpawnerObject, RestoreSculptureContext>();

	private Action<PuzzleSpawnerObject> m_RestoreSculptureCreatedCallback;

	private Flow m_RestoreFlow;

	private int m_RestoreGeneration;

	private int m_RestorePendingCount;

	private int m_RestoreFailedCount;

	private int m_RestorePlacedCount;

	private int m_RestoreLoopEffectCount;

	private bool m_IsRestoreScheduling;

	private bool m_IsRestoreInProgress;

	private int[] m_RestoreArchiveIds;

	private Vector3[] m_RestoreArchivePositions;

	private readonly HashSet<int> m_RestoreFailedLayerIndexes = new HashSet<int>();

	private StreamixHandle m_StreamixHandle;

	private bool m_StreamixReady;

	private bool m_StreamixHandleInited;

	private readonly Dictionary<int, ArchetypeHandle> m_SpawnerArchetypes = new Dictionary<int, ArchetypeHandle>();

	private static readonly int m_FadeClipId = Shader.PropertyToID("_FadeClip");

	private const string m_FadeKeyword = "_FADE_ON";

	private const float m_ScatterGravity = 12f;

	private readonly List<JengaStreamixInstance> m_StreamixInstances = new List<JengaStreamixInstance>();

	private readonly List<StackedGoLayer> m_StackedGoLayers = new List<StackedGoLayer>();

	private bool m_IsStreamixScattering;

	private float m_StreamixScatterElapsed;

	private float m_StreamixScatterTotalTime;

	private const float k_StreamixWarmupDelay = 0.3f;

	private readonly List<PendingRecycle> m_PendingRecycleGos = new List<PendingRecycle>();

	private static readonly HashSet<EAOICheckType> m_DisableCheckTypes = new HashSet<EAOICheckType>
	{
		EAOICheckType.ImportantNpc,
		EAOICheckType.OtherNpc,
		EAOICheckType.ImportantMonster,
		EAOICheckType.RandomEvt,
		EAOICheckType.FlyMonster,
		EAOICheckType.PlayableMonster,
		EAOICheckType.OtherMonster
	};

	private ulong m_PerfectFlags;

	private List<int> m_HiddenPlayerEntityIds = new List<int>();

	private bool m_IsListeningEntityBirth;

	private const int BIRD_SPAWNER_ID = 40392;

	private Transform CurBaseEntityTransform => m_BaseEntity.value.entity.data.transform.GetRawTransform();

	private Transform CurCameraTransform => m_CameraTarget.value.entity.data.transform.GetRawTransform();

	private void PlayPlacementAudio(JengaResult result, GameObject sculptureGo)
	{
		string text = result switch
		{
			JengaResult.Miss => m_PlaceMissAudio?.value, 
			JengaResult.Good => m_PlaceGoodAudio?.value, 
			JengaResult.Perfect => m_PlacePerfectAudio?.value, 
			_ => null, 
		};
		if (!string.IsNullOrEmpty(text))
		{
			AudioManager.Play(text, sculptureGo);
		}
	}

	protected override void RegisterPorts()
	{
		m_NodeCreateInitInput = AddFlowInput("玩法蓝图创建后初始化", NodeCreateInit);
		m_PlayableStartInitInput = AddFlowInput("玩法正式开始前初始化", PlayableStartInit);
		m_LoadSculptureInput = AddFlowInput("加载上次叠好的雕像", TryRestoreJengaArchive);
		m_ScatterFlowInput = AddFlowInput("触发一次雕像散落效果", TriggerSculptureScatter);
		m_StartPlayableFailFlowInput = AddFlowInput("开启玩法失败", StartPlayableFail);
		m_CreateSculptureOnce = AddFlowOutput("单次雕像创建成功");
		m_PlayableReset = AddFlowOutput("ESC玩法重置");
		m_PlayableOver = AddFlowOutput("玩法结束");
		m_ScatterOverFlow = AddFlowOutput("散落效果结束");
		m_LoadSculptureOverFlow = AddFlowOutput("加载历史数据成功");
		m_BaseEntity = AddValueInput<EntityHandle>("底座雕像");
		m_CameraTarget = AddValueInput<EntityHandle>("相机挂接点对象");
		m_SculptureSpawnerParamsStr = AddValueInput<string>("当前雕像的Spawner参数");
	}

	private void NodeCreateInit(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			InitBaseData();
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaHomePlace, OnPuzzleJengaHomePlace);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPuzzleJengaHomePlace, OnPuzzleJengaHomePlace);
			SetSculptureStackVisiable(playableUnit.Visible.visible);
			m_SculptureSpawnerList.value = new List<int>();
			m_SculptureHeightDict.Clear();
			string[] array = m_SculptureSpawnerParamsStr.value.Split(",");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(":");
				int num = int.Parse(array2[0]);
				float value = float.Parse(array2[1]);
				m_SculptureSpawnerList.value.Add(num);
				m_SculptureHeightDict.set_Item(num, value);
			}
			ParsePuzzleEffectPaths();
			m_JengaResults.set_Item(JengaResult.Miss, 0);
			m_JengaResults.set_Item(JengaResult.Good, 0);
			m_JengaResults.set_Item(JengaResult.Perfect, 0);
			m_PerfectFlags = 0uL;
			m_PlacedSpawnerIds.Clear();
			m_PlacedLocalPositions.Clear();
			m_CurFallSculptureIndex = -1;
			m_CurSculptureFallCount.value = 0;
			m_PlaceSuccSculptureCount.value = 0;
			m_CurSculptureCount.value = m_SculptureSpawnerList.value.Count;
			ParseScoreRules();
			m_AccumulatedScore = 0;
			m_CachedMediaNames = new string[3]
			{
				m_MediaPackageName.value + "_Miss",
				m_MediaPackageName.value + "_Normal",
				m_MediaPackageName.value + "_Perfect"
			};
			InitUnlimitedMode();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaHomePlaceReady, VarList.Get());
		}
	}

	private void InitUnlimitedMode()
	{
		m_IsUnlimitedMode = m_MaxSculptureCount.value < 0;
		if (m_IsUnlimitedMode)
		{
			m_UnlimitedMissLimit = Mathf.Max(1, -m_MaxSculptureCount.value);
			int num = Mathf.Max(1, m_UnlimitedModeCap.value);
			int num2 = UnityEngine.Random.Range(-10, 11);
			m_UnlimitedHardCap = Mathf.Max(num + num2, num + 1);
		}
		else
		{
			m_UnlimitedMissLimit = 0;
			m_UnlimitedHardCap = 0;
		}
	}

	private void PlayableStartInit(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		m_CurSculptureBasePos = CurBaseEntityTransform.position;
		m_DefaultRotation = CurBaseEntityTransform.rotation;
		ResolveCameraAnchorFollowBase();
		m_TotalCameraHeight = CurCameraTransform.position.y;
		m_OriginCameraPositionY = CurCameraTransform.position.y;
		ClearPreviousGameData();
		m_CurFlow = f;
		Vector3 value = m_CurSculptureCreatePos.value;
		value.x = m_CurSculptureBasePos.x;
		value.z = m_CurSculptureBasePos.z;
		value.y = m_TotalSculptureCreateHeight + m_SculptureCreateHeightOffset.value;
		m_CurSculptureCreatePos.value = value;
		Vector3 vector = CurCameraTransform.position;
		vector.y = m_TotalCameraHeight + m_CameraHeightOffset.value;
		CurCameraTransform.position = vector;
		AlignCameraToBaseBack();
		ChangeToCamera(CurBaseEntityTransform, 1f);
		m_PlayScoreList.Clear();
		foreach (int item in playableUnit.Config.playScore)
		{
			m_PlayScoreList.Add((uint)item);
		}
		for (int i = 0; i < m_PuzzleEffectPath.Count - 1; i++)
		{
			EffectManager.GetEffectHandleRef(m_PuzzleEffectPath.get_Item(i), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
			{
				effect.transform.SetParent(CurBaseEntityTransform.parent);
				effect.transform.localPosition = Vector3.zero;
				effect.gameObject.SetActive(value: false);
				m_PuzzleEffectGo.Add(effect);
				m_PuzzleEffectHandleRefs.Add(effectRef);
			});
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaTriggerButton, OnPuzzleJengaTriggerButton);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPuzzleJengaTriggerButton, OnPuzzleJengaTriggerButton);
		if (UIManager.GetPage(UIPageName.pageDieDieLe) == null)
		{
			PageDieDieLeOptions pageDieDieLeOptions = ClassManager.Get<PageDieDieLeOptions>();
			BBParameter<int> isActiveJenga = m_IsActiveJenga;
			pageDieDieLeOptions.isActiveJenga = isActiveJenga != null && isActiveJenga.value == 1;
			pageDieDieLeOptions.showRewardBox = m_ShowRewardBox.value;
			pageDieDieLeOptions.previousHighestScore = (int)playableUnit.GetFinishScore();
			if (m_PlayScoreList.Count >= 3)
			{
				pageDieDieLeOptions.copperScore = (int)m_PlayScoreList.get_Item(0);
				pageDieDieLeOptions.silverScore = (int)m_PlayScoreList.get_Item(1);
				pageDieDieLeOptions.goldScore = (int)m_PlayScoreList.get_Item(2);
			}
			UIManager.Open(UIPageName.pageDieDieLe, pageDieDieLeOptions, (bool flag) =>
			{
				if (flag)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaUpdateData, VarList.Get() < 0 < m_MaxSculptureCount.value < -1 < 0 < 0 < 0);
				}
			});
		}
		StartUpdateRunning();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, CutWorldStart);
		m_IsCreateSculpture.value = true;
		SetVolumeEnable(active: true);
		SetEntityVisiable(visiable: false);
	}

	private void ClearPreviousGameData()
	{
		_ = m_PuzzleSpawnerDict.Count;
		_ = m_PlaceSuccSculptureCount.value;
		CancelJengaArchiveRestore();
		CancelPendingCreation();
		DestroyAllPuzzleSpawner();
		ClearAllStreamix();
		UnregisterAllArchetypes();
		ClearLoopEffect(isDestroy: false);
		m_JengaResults.set_Item(JengaResult.Miss, 0);
		m_JengaResults.set_Item(JengaResult.Good, 0);
		m_JengaResults.set_Item(JengaResult.Perfect, 0);
		m_PerfectFlags = 0uL;
		m_PlacedSpawnerIds.Clear();
		m_PlacedLocalPositions.Clear();
		m_CurFallSculptureIndex = -1;
		m_CurSculptureFallCount.value = 0;
		m_PlaceSuccSculptureCount.value = 0;
		m_AccumulatedScore = 0;
		m_CurPlayableScore.value = 0u;
		m_CurSculptureObject.value = null;
		m_BirdObject.value = null;
		m_TopSculptureGo = CurBaseEntityTransform.gameObject;
		m_TotalSculptureCreateHeight = m_CurSculptureBasePos.y + 0.75f;
	}

	private void InitBaseData()
	{
		m_BirdObjectDict.Clear();
		m_PuzzleSpawnerDict.Clear();
		m_CurSculptureBasePos = CurBaseEntityTransform.position;
		m_TopSculptureGo = CurBaseEntityTransform.gameObject;
		m_DefaultRotation = CurBaseEntityTransform.rotation;
		m_TotalSculptureCreateHeight = m_CurSculptureBasePos.y + 0.75f;
		m_CurSculptureCreatePos.value = m_CurSculptureBasePos + new Vector3(0f, 0.75f + m_SculptureCreateHeightOffset.value, 0f);
		if (m_SculptureRoot == null)
		{
			m_SculptureRoot = new GameObject("SculptureRoot").transform;
			m_SculptureRoot.position = m_CurSculptureBasePos;
			m_SculptureRoot.SetParent(CurBaseEntityTransform.parent);
		}
		m_SculptureRoot.rotation = m_DefaultRotation;
	}

	private void OnPuzzleJengaTriggerButton(EWorldEvent id, VarList args)
	{
		if (m_IsSettlementState)
		{
			return;
		}
		switch ((JengaRshortcutKey)args.GetInt(0))
		{
		case JengaRshortcutKey.LeftButton:
			if (m_CurSculptureComponet != null && m_CurSculptureReplaceIsFinish)
			{
				SetBirdTrans(m_CurFallSculptureIndex, isAttach: false, null);
				TriggerBridFly(m_CurFallSculptureIndex);
				m_CurSculptureComponet.StopMovement();
				m_BirdObject.value = null;
				m_CurSculptureReplaceIsFinish = false;
			}
			break;
		case JengaRshortcutKey.Esc:
			TriggerResetPlayable();
			break;
		case JengaRshortcutKey.Reset:
			ResetGameplay();
			break;
		}
	}

	private void CutWorldStart(EGameFlowEvent id, VarList args)
	{
		InputManager.SetForceDisable(disable: false);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, CutWorldStart);
	}

	private bool TotalSculptureCount(GameObject sculptureGo, JengaResult result, int dropScore, int sculptureIndex = -1, bool isDestroy = false)
	{
		m_JengaResults.get_Item(result)++;
		m_CurSculptureFallCount.value++;
		int curPlaceSuccessCount = GetCurPlaceSuccessCount();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaUpdateData, VarList.Get() < m_CurSculptureFallCount.value < m_MaxSculptureCount.value < (int)result < dropScore < curPlaceSuccessCount < m_AccumulatedScore);
		if (m_IsUnlimitedMode ? (m_JengaResults.get_Item(JengaResult.Miss) >= m_UnlimitedMissLimit) : (m_CurSculptureFallCount.value >= m_MaxSculptureCount.value))
		{
			if (isDestroy)
			{
				DestroySinglePuzzleSpawner(sculptureGo, sculptureIndex, HandlePlayableOver);
			}
			else
			{
				HandlePlayableOver();
			}
			return true;
		}
		return false;
	}

	private void HandlePlayableOver()
	{
		if (m_ParsedScoreRules.Count > 0)
		{
			m_CurPlayableScore.value = (uint)m_AccumulatedScore;
		}
		else
		{
			m_CurPlayableScore.value = m_PlayScoreList.get_Item(0);
			if (m_JengaResults.get_Item(JengaResult.Perfect) >= m_MaxSculptureCount.value)
			{
				m_CurPlayableScore.value = m_PlayScoreList.get_Item(2);
			}
			else if (m_JengaResults.get_Item(JengaResult.Perfect) + m_JengaResults.get_Item(JengaResult.Good) >= m_MaxSculptureCount.value)
			{
				m_CurPlayableScore.value = m_PlayScoreList.get_Item(1);
			}
		}
		TrySaveJengaArchive(m_PlacedSpawnerIds.Count, m_PerfectFlags, m_PuzzleLoopEffectGo.Count, m_PlacedSpawnerIds.ToArray(), m_PlacedLocalPositions.ToArray());
		m_IsStopSculptureCall.value = true;
		ClearAllTimer();
		DestroyAllBirdObject();
		if (m_IsUnlimitedMode)
		{
			ConvertAllRemainingGoToStreamix();
		}
		HandleSettlementShot();
		if (m_IsUnlimitedMode)
		{
			AzurWorld.AnniversaryManager.Req_AnnivReportStackPlay(m_CurPlayableScore.value);
		}
		else
		{
			AzurWorld.AnniversaryManager.Req_AnnivReportStackPlay();
		}
	}

	private void HandleSculptureSuccess(bool isFinish, GameObject sculptureGo)
	{
		m_PlaceSuccSculptureCount.value++;
		sculptureGo.transform.SetParent(m_SculptureRoot);
		m_TopSculptureGo = sculptureGo;
		if (m_IsUnlimitedMode)
		{
			m_StackedGoLayers.Add(new StackedGoLayer
			{
				dictKey = m_CurFallSculptureIndex,
				spawnerId = m_SculptureSpawnerList.value.get_Item(m_CurSculptureIndex.value),
				localPos = m_SculptureRoot.InverseTransformPoint(sculptureGo.transform.position),
				layerIndex = m_PlaceSuccSculptureCount.value
			});
		}
		int num = GetCurPlaceSuccessCount() - m_StartSculptureShakeCount.value;
		if (num > 0)
		{
			m_IsShakeResetting = false;
			m_IsShake = true;
			m_TargetMaxAngle = (float)num * m_SculptureShakeAngleBase.value;
			if (m_CurrentMaxAngle < 0.01f)
			{
				m_AccumulatedTime = 0f;
			}
		}
		if (!isFinish)
		{
			SetCreatePostion();
			SetCameraPostion();
			ChangeToCameraSmooth(CurBaseEntityTransform, 1f);
			m_IsCreateSculpture.value = true;
		}
		else
		{
			m_IsShake = false;
			m_IsShakeResetting = true;
		}
		m_CurSculptureComponet.SetTriggerUpdate(value: false);
		sculptureGo.RemoveComponentIfExists<PlayableItemControllerComponet>();
		m_CurSculptureComponet = null;
		m_CurSculptureObject.value = null;
	}

	private void HandleSculptureMiss(GameObject sculptureGo, int sculptureIndex, JengaResult result)
	{
		if (sculptureGo != null)
		{
			sculptureGo.RemoveComponentIfExists<PlayableItemControllerComponet>();
		}
		m_CurSculptureComponet.SetTriggerUpdate(value: false);
		m_CurSculptureComponet = null;
		GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Miss_VFX");
		if (!TotalSculptureCount(sculptureGo, result, 0, sculptureIndex, isDestroy: true))
		{
			DestroySinglePuzzleSpawner(sculptureGo, sculptureIndex);
		}
		else
		{
			m_IsShake = false;
			m_IsShakeResetting = true;
		}
		m_CurSculptureObject.value = null;
	}

	private void TriggerOnceControllerComponet(int index)
	{
		m_IsPlayPlayable = true;
		m_HasPlayedPlacementAudio = false;
		GameObject sculptureGoByIndex = GetSculptureGoByIndex(index);
		if (sculptureGoByIndex == null)
		{
			m_CurSculptureReplaceIsFinish = true;
			return;
		}
		sculptureGoByIndex.transform.rotation = m_DefaultRotation;
		m_CurSculptureComponet = sculptureGoByIndex.AddComponent<PlayableItemControllerComponet>();
		SetBirdTrans(index, isAttach: true, sculptureGoByIndex);
		m_CurSculptureComponet.SetControllerParams(m_SculptureMoveSpeed.value, m_SculptureHorizontalRadius.value, m_SculptureVerticalRadius.value, m_SculptureFallSpeed.value, m_SculptureBounceForce.value, CalcFinalHideTime(), sculptureGoByIndex);
		if (m_ParsedScoreRules.Count > 0)
		{
			m_CurSculptureComponet.SetMissThreshold(GetMissThresholdFromRules());
		}
		m_CurSculptureComponet.BeginMovement(m_PlaceSuccSculptureCount.value, m_TopSculptureGo);
		m_CurSculptureComponet.OnPlacementEvaluated = (int ret, bool isDestroy, GameObject sculptureGo, float overlapRatio) =>
		{
			int num = 0;
			JengaResult jengaResult;
			if (m_ParsedScoreRules.Count > 0 && !isDestroy)
			{
				(jengaResult, num) = EvaluateByScoreRule(overlapRatio);
			}
			else
			{
				jengaResult = (JengaResult)ret;
			}
			if (!isDestroy && jengaResult != JengaResult.Miss && TryForceUnlimitedMiss())
			{
				jengaResult = JengaResult.Miss;
				num = 0;
				m_CurSculptureComponet?.ForceMissAfterSuccess();
			}
			if (!m_HasPlayedPlacementAudio)
			{
				m_HasPlayedPlacementAudio = true;
				PlayPlacementAudio(jengaResult, sculptureGo);
			}
			if (isDestroy)
			{
				HandleSculptureMiss(sculptureGo, index, jengaResult);
			}
			else
			{
				PlayMedia((int)jengaResult, sculptureGo);
				if (jengaResult != JengaResult.Miss)
				{
					m_AccumulatedScore += num;
					if (jengaResult == JengaResult.Perfect)
					{
						m_PerfectFlags |= (ulong)(1L << m_PlaceSuccSculptureCount.value);
						AudioManager.Play("Play_Motion_Battle_Punch");
					}
					PuzzleSpawnerObject sculptureObjByIndex = GetSculptureObjByIndex(index);
					if (sculptureObjByIndex != null)
					{
						Vector3 item = m_SculptureRoot.InverseTransformPoint(sculptureGo.transform.position);
						m_PlacedSpawnerIds.Add(sculptureObjByIndex.id);
						m_PlacedLocalPositions.Add(item);
					}
					bool isFinish = TotalSculptureCount(sculptureGo, jengaResult, num);
					HandleSculptureSuccess(isFinish, sculptureGo);
				}
			}
			m_CurSculptureReplaceIsFinish = true;
			return (int)jengaResult;
		};
	}

	private void HandleUIAndInput()
	{
		UIManager.Close(UIPageName.pageDieDieLe);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, CutWorldStart);
	}

	private void ResolveCameraAnchorFollowBase()
	{
		EntityHandle value = m_BaseEntity.value;
		if (value?.entity == null)
		{
			return;
		}
		Transform rawTransform = value.entity.data.transform.GetRawTransform();
		if (!(rawTransform == null))
		{
			if (!m_CamAnchorAuthoredCaptured)
			{
				m_CamAnchorLocalPos = rawTransform.InverseTransformPoint(CurCameraTransform.position);
				m_CamAnchorLocalRot = Quaternion.Inverse(rawTransform.rotation) * CurCameraTransform.rotation;
				m_CamAnchorAuthoredCaptured = true;
			}
			CurCameraTransform.SetPositionAndRotation(rawTransform.TransformPoint(m_CamAnchorLocalPos), rawTransform.rotation * m_CamAnchorLocalRot);
		}
	}

	private void AlignCameraToBaseBack()
	{
		Vector3 vector = CurBaseEntityTransform.position;
		Vector3 vector2 = CurCameraTransform.position;
		Vector3 vector3 = vector2 - vector;
		vector3.y = 0f;
		Vector3 to = m_DefaultRotation * Vector3.forward;
		to.y = 0f;
		if (!(vector3.sqrMagnitude < 0.0001f) && !(to.sqrMagnitude < 0.0001f))
		{
			float num = Vector3.SignedAngle(vector3, to, Vector3.up);
			if (!(Mathf.Abs(num) < 0.01f))
			{
				Quaternion quaternion = Quaternion.AngleAxis(num, Vector3.up);
				CurCameraTransform.position = vector + quaternion * (vector2 - vector);
				CurCameraTransform.rotation = quaternion * CurCameraTransform.rotation;
			}
		}
	}

	private void ChangeToCameraSmooth(Transform sculptureGoTrans, float blendTime)
	{
		Vector3 dstPos = CurCameraTransform.position;
		dstPos.y = m_TargetCameraY;
		Quaternion rotation = CurCameraTransform.rotation;
		AzurWorld.WorldCameraMgr.ChangeToCamera(sculptureGoTrans, dstPos, rotation, blendTime);
	}

	private void HandleSettlementShot()
	{
		InputManager.SetForceDisable(disable: false);
		InputManager.SetInputmap(EInputMapType.MainPlayableInputMap, enableUI: true);
		InputManager.SetForceDisable(disable: true);
		m_IsSettlementState = true;
		m_IsPlayableOverDispatched = false;
		m_CameraLeanBackDist = 0f;
		float value = m_CurCameraStayTime.value;
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			BlackMaskManager.Instance.Play(BlackMaskHelper.CreateWorldAdapterPro(m_BlackMaskHideTime.value, m_BlackMaskTime.value, m_BlackMaskShowTime.value, forbidInput: true, pauseTime: false, completeClose: true, ELuaBlackMaskType.FadeInOut));
			Transform curCameraTransform = CurCameraTransform;
			Vector3 vector = curCameraTransform.position;
			vector.y = m_OriginCameraPositionY;
			curCameraTransform.position = vector;
			ChangeToCamera(CurBaseEntityTransform, 0.1f);
		}, value);
		m_CurTimerIds.Add(item);
		value += m_BlackMaskTime.value;
		int item2 = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_IsStartSettlementShot = true;
		}, value);
		m_CurTimerIds.Add(item2);
	}

	private void UpdateCameraMove(float dt)
	{
		float num = m_CurCameraMaxHeightOffset.value + m_TotalSculptureCreateHeight;
		Vector3 vector = CurCameraTransform.position;
		float num2 = Mathf.Clamp01(vector.y / num);
		m_CameraMoveSlowDown = (1f - num2) * m_CurCameraMoveTimeScale.value + (1f - m_CurCameraMoveTimeScale.value);
		m_CameraMoveSlowDown = Mathf.Max(m_CameraMoveSlowDown, 0.1f);
		float num3 = dt * m_CameraMoveSlowDown;
		float a = vector.y + m_CurCameraMoveDis.value * num3;
		vector.y = Mathf.Min(a, num);
		if (vector.y >= num - 0.01f)
		{
			vector.y = num;
			CurCameraTransform.position = vector;
			m_IsStartSettlementShot = false;
			if (UIManager.GetPage(UIPageName.pageDieDieLeFinish) != null)
			{
				return;
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaFinish);
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit == null)
			{
				return;
			}
			uint finishScore = playableUnit.GetFinishScore();
			int value = (int)m_CurPlayableScore.value;
			PageDieDieLeData options = new PageDieDieLeData
			{
				IsUnlimitedMode = m_IsUnlimitedMode,
				CurrentScore = value,
				HighestScore = Mathf.Max(value, (int)finishScore),
				SuccessfulCount = m_PlaceSuccSculptureCount.value,
				TargetCount = ((!m_IsUnlimitedMode) ? m_MaxSculptureCount.value : 0),
				ShowRewardBox = m_ShowRewardBox.value,
				TotalScore = value,
				ScoreResultData = finishScore,
				ScoreRuleList = m_PlayScoreList.ToArray(),
				OnRestart = ResetGameplay,
				OnClose = () =>
				{
					if (!m_IsResetting)
					{
						SetVolumeEnable(active: false);
						m_IsSettlementState = false;
						InputManager.SetForceDisable(disable: false);
						InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
						if (!m_IsPlayableOverDispatched)
						{
							m_IsPlayableOverDispatched = true;
							m_PlayableOver.Call(m_CurFlow);
						}
						ClearAllTimer();
						HandleUIAndInput();
						SetEntityVisiable(visiable: true);
						AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "PuzzleJenga");
					}
				}
			};
			UIManager.Open(UIPageName.pageDieDieLeFinish, options);
		}
		else
		{
			float num4 = m_CameraLeanBackDist + m_CurCameraLeanBack.value * num3;
			num4 = ((MathF.Abs(num4) > MathF.Abs(m_CurCameraLeanBackMax.value) && m_CurCameraLeanBackMax.value != 0f) ? m_CurCameraLeanBackMax.value : num4);
			Vector3 vector2 = m_DefaultRotation * Vector3.forward;
			vector2.y = 0f;
			vector2 = ((vector2.sqrMagnitude > 0.0001f) ? vector2.normalized : Vector3.forward);
			vector += vector2 * (num4 - m_CameraLeanBackDist);
			m_CameraLeanBackDist = num4;
			CurCameraTransform.position = vector;
			Vector3 localEulerAngles = CurCameraTransform.localEulerAngles;
			float num5 = QuaTools.ToBiPolar(localEulerAngles.x) + m_CurCameraRotateAngle.value * num3;
			localEulerAngles.x = ((MathF.Abs(num5) > MathF.Abs(m_CurCameraRotateAngleMax.value) && m_CurCameraRotateAngleMax.value != 0f) ? m_CurCameraRotateAngleMax.value : num5);
			CurCameraTransform.localEulerAngles = localEulerAngles;
			ChangeToCamera(CurCameraTransform, num3);
		}
	}

	private void ParsePuzzleEffectPaths()
	{
		m_PuzzleEffectPath.Clear();
		string value = m_PuzzleEffectParamsStr.value;
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		string[] array = value.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (!string.IsNullOrEmpty(text))
			{
				m_PuzzleEffectPath.Add($"Effect/World/Puzzle/{text}.prefab");
			}
		}
	}

	private void SetBirdTrans(int bridIndex, bool isAttach, GameObject sculptureGo)
	{
		PuzzleSpawnerObject birdObjByIndex = GetBirdObjByIndex(bridIndex);
		Transform birdTransform = GetBirdTransform(birdObjByIndex);
		if (!(birdTransform == null))
		{
			if (isAttach)
			{
				birdTransform.SetParent(sculptureGo.transform);
				birdTransform.localPosition = new Vector3(0f, GetSculptureHeight() - 0.2f, 0f);
				birdTransform.localRotation = Quaternion.identity;
			}
			else
			{
				birdTransform.SetParent(CurBaseEntityTransform.parent);
			}
		}
	}

	private void TriggerBridFly(int bridIndex)
	{
		Vector3 direction = ((UnityEngine.Random.Range(0, 2) == 0) ? m_LeftUpDirection : m_RightUpDirection);
		float speedPerSec = m_BirdUpFlyMoveDis.value;
		float movedDistance = 0f;
		int timerId = 0;
		timerId = AzurWorld.Instance.worldTimer.Repeat((float dt) =>
		{
			PuzzleSpawnerObject birdObjByIndex = GetBirdObjByIndex(bridIndex);
			Transform birdTransform = GetBirdTransform(birdObjByIndex);
			if (!(birdTransform == null))
			{
				float b = m_BirdFlyMoveTotalDis.value - movedDistance;
				float num = Mathf.Min(speedPerSec * dt, b);
				if (num > 0f)
				{
					birdTransform.Translate(direction * num);
					movedDistance += num;
				}
				if (movedDistance >= m_BirdFlyMoveTotalDis.value)
				{
					birdTransform.SetParent(null);
					birdObjByIndex.TryRecycleInstanceToPool();
					ClassManager.Free(birdObjByIndex);
					m_BirdObjectDict.Remove(bridIndex);
					AzurWorld.Instance.worldTimer.Stop(timerId);
					m_CurTimerIds.Remove(timerId);
				}
			}
		}, m_BirdFlyMoveInterval);
		m_CurTimerIds.Add(timerId);
	}

	private Transform GetBirdTransform(PuzzleSpawnerObject bridObj)
	{
		if (bridObj == null || !bridObj.IsValid())
		{
			return null;
		}
		WorldInstance worldInstance = bridObj.GetWorldInstance();
		if (worldInstance != null && worldInstance.gameObject != null)
		{
			return worldInstance.gameObject.transform;
		}
		return null;
	}

	private void SaveOriginalMaterials(GameObject go, List<MeshRenderer> renderers)
	{
		if (go == null || m_OriginalMaterialsCache.ContainsKey(go))
		{
			return;
		}
		List<(MeshRenderer, Material[])> list = new List<(MeshRenderer, Material[])>();
		foreach (MeshRenderer renderer in renderers)
		{
			if (renderer != null)
			{
				list.Add((renderer, renderer.sharedMaterials));
			}
		}
		m_OriginalMaterialsCache.set_Item(go, list);
	}

	private void PreCreateFadeMaterials(GameObject go, List<MeshRenderer> renderers)
	{
		if (go == null || m_FadeMatCache.ContainsKey(go))
		{
			return;
		}
		List<(MeshRenderer, List<Material>)> list = new List<(MeshRenderer, List<Material>)>(renderers.Count);
		foreach (MeshRenderer renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}
			m_TempSharedMatList.Clear();
			renderer.GetSharedMaterials(m_TempSharedMatList);
			List<Material> list2 = new List<Material>(m_TempSharedMatList.Count);
			foreach (Material tempSharedMat in m_TempSharedMatList)
			{
				if (!(tempSharedMat == null))
				{
					Material material = new Material(tempSharedMat);
					EffectUtility.SetFade(material, 1f);
					EffectUtility.EnableFadeOnKeyword(material, enable: true);
					list2.Add(material);
				}
			}
			list.Add((renderer, list2));
		}
		m_FadeMatCache.set_Item(go, list);
	}

	public void PreWarmSculptureMaterials(GameObject sculptureGo)
	{
		if (!(sculptureGo == null))
		{
			IModel component = sculptureGo.transform.GetComponent<IModel>();
			if (component != null)
			{
				m_TempRendererList.Clear();
				component.Gets(ref m_TempRendererList);
				SaveOriginalMaterials(sculptureGo, m_TempRendererList);
				PreCreateFadeMaterials(sculptureGo, m_TempRendererList);
			}
		}
	}

	private void SetSculptureGoDissolve(GameObject sculptureGo)
	{
		DestroySculptureGoDissolveData();
		IModel component = sculptureGo.transform.GetComponent<IModel>();
		DissolveConfig dissolveConfig = BattleConfigManager.GetDissolveConfig();
		m_TempRendererList.Clear();
		component.Gets(ref m_TempRendererList);
		SaveOriginalMaterials(sculptureGo, m_TempRendererList);
		foreach (MeshRenderer tempRenderer in m_TempRendererList)
		{
			m_TempSharedMatList.Clear();
			tempRenderer.GetSharedMaterials(m_TempSharedMatList);
			m_TempPerRendererMatList.Clear();
			foreach (Material tempSharedMat in m_TempSharedMatList)
			{
				if (!(tempSharedMat == null))
				{
					Material material = new Material(tempSharedMat);
					m_SculptureMatList.Add(material);
					m_TempPerRendererMatList.Add(material);
					material.EnableKeyword("_DISSOLVE_ON");
					material.SetTexture("_DissolveTex", dissolveConfig.dissolveTex);
				}
			}
			tempRenderer.SetMaterials(m_TempPerRendererMatList);
		}
	}

	private void UpdateSculptureGoDissolve(float dissolveValue)
	{
		if (m_SculptureMatList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_SculptureMatList.Count; i++)
		{
			Material material = m_SculptureMatList.get_Item(i);
			if (material != null)
			{
				EffectUtility.SetDissolveValue(material, dissolveValue, EffectUtility.DissolveValueMode.ValueAndAlpha);
			}
		}
	}

	private void DestroySinglePuzzleSpawner(GameObject sculptureGo, int sculptureIndex, Action cb = null)
	{
		SetSculptureGoDissolve(sculptureGo);
		m_IsStartDissolveSculpture = true;
		int item = AzurWorld.Instance.worldTimer.Once((float dt) =>
		{
			m_IsCreateSculpture.value = true;
			m_IsStartDissolveSculpture = false;
			m_DissolveTime = 0f;
			PuzzleSpawnerObject sculptureObjByIndex = GetSculptureObjByIndex(sculptureIndex);
			if (sculptureObjByIndex != null && sculptureObjByIndex.IsValid())
			{
				GameObject gameObject = sculptureObjByIndex.GetWorldInstance()?.gameObject;
				if (gameObject != null)
				{
					RestoreOriginalMaterials(gameObject);
				}
				sculptureObjByIndex.TryRecycleInstanceToPool();
				ClassManager.Free(sculptureObjByIndex);
			}
			m_PuzzleSpawnerDict.Remove(sculptureIndex);
			DestroySculptureGoDissolveData();
			if (cb != null)
			{
				cb();
			}
		}, m_CurSculptureGoDissolveTime.value);
		m_CurTimerIds.Add(item);
	}

	private void TriggerSculptureShake(float deltaTime)
	{
		float num = Mathf.Min(deltaTime, 0.03f);
		m_CurrentMaxAngle = Mathf.Lerp(m_CurrentMaxAngle, m_TargetMaxAngle, num * 3f);
		m_AccumulatedTime += num;
		float num2 = m_AccumulatedTime % m_SculptureShakeSwingPeriod.value;
		float f = MathF.PI * 2f / m_SculptureShakeSwingPeriod.value * num2;
		float z = m_CurrentMaxAngle * Mathf.Sin(f);
		m_SculptureRoot.rotation = m_DefaultRotation * Quaternion.Euler(0f, 0f, z);
	}

	private void TriggerScatterByTransform(List<GameObject> objects)
	{
		if (objects == null || objects.Count == 0)
		{
			return;
		}
		Vector3 center = CalculateCenter(objects);
		foreach (GameObject @object in objects)
		{
			if (!(@object == null))
			{
				float delay = UnityEngine.Random.Range(0f, m_ScatterMaxDelay);
				IEnumerator enumerator2 = ScatterObjectCoroutine(@object, center, delay);
				m_ActiveScatterCoroutines.Add(enumerator2);
				StartCoroutine(enumerator2);
			}
		}
	}

	private void StopAllScatterCoroutines()
	{
		foreach (IEnumerator activeScatterCoroutine in m_ActiveScatterCoroutines)
		{
			StopCoroutine(activeScatterCoroutine);
		}
		m_ActiveScatterCoroutines.Clear();
	}

	private Vector3 CalculateCenter(List<GameObject> objects)
	{
		Vector3 zero = Vector3.zero;
		foreach (GameObject @object in objects)
		{
			zero += @object.transform.position;
		}
		return zero / objects.Count;
	}

	private IEnumerator ScatterObjectCoroutine(GameObject obj, Vector3 center, float delay)
	{
		if (delay > 0f)
		{
			yield return Yielder.GetWaitSeconds(delay);
		}
		if (obj == null)
		{
			yield break;
		}
		Transform tr = obj.transform;
		Vector3 startPos = tr.position;
		Quaternion startRot = tr.rotation;
		Vector3 dir = startPos - center;
		dir.y = 0f;
		if (dir.sqrMagnitude < 0.001f)
		{
			dir = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
		}
		dir = dir.normalized;
		float scatterDist = UnityEngine.Random.Range(m_ScatterDistMin, m_ScatterDistMax);
		float upHeight = UnityEngine.Random.Range(m_ScatterUpMin, m_ScatterUpMax);
		Quaternion targetRot = UnityEngine.Random.rotation;
		float duration = m_ScatterDuration;
		if (duration <= 0f)
		{
			duration = 0.5f;
		}
		float elapsed = 0f;
		while (elapsed < duration)
		{
			if (obj == null)
			{
				yield break;
			}
			elapsed += Time.deltaTime;
			float num = Mathf.Clamp01(elapsed / duration);
			float num2 = upHeight * 4f * num * (1f - num);
			Vector3 vector = startPos + dir * (scatterDist * num) + Vector3.up * num2;
			tr.position = vector;
			tr.rotation = Quaternion.Slerp(startRot, targetRot, num);
			yield return null;
		}
		if (obj != null)
		{
			Rigidbody rigidbody = obj.GetComponent<Rigidbody>();
			if (rigidbody == null)
			{
				rigidbody = obj.AddComponent<Rigidbody>();
			}
			rigidbody.isKinematic = false;
			rigidbody.useGravity = true;
			rigidbody.constraints = RigidbodyConstraints.None;
			Vector3 velocity = (dir * scatterDist - Vector3.up * 4f * upHeight) / duration;
			rigidbody.velocity = velocity;
		}
	}

	private void ReparentLoopEffectsToRoot()
	{
		if (m_SculptureRoot == null)
		{
			return;
		}
		for (int i = 0; i < m_PuzzleLoopEffectGo.Count; i++)
		{
			IEffect effect = m_PuzzleLoopEffectGo.get_Item(i);
			if (effect != null)
			{
				Transform transform = effect.transform;
				if (transform != null && transform.parent != m_SculptureRoot)
				{
					transform.SetParent(m_SculptureRoot, worldPositionStays: true);
				}
			}
		}
	}

	private void TriggerSculptureScatter(Flow f)
	{
		GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Break");
		ClearLoopEffect(isDestroy: true);
		if (m_IsUnlimitedMode)
		{
			TriggerUnlimitedScatter();
		}
		else
		{
			TriggerNormalScatter();
		}
		TryDeleteJengaArchive();
	}

	private void StartPlayableFail(Flow f)
	{
		m_CurFlow = f;
		TriggerResetPlayable();
	}

	private void TriggerResetPlayable()
	{
		UIManager.Close(UIPageName.pageDieDieLe);
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "PuzzleJenga");
		SetPlayerEntityVisiable(visiable: true);
		InputManager.SetForceDisable(disable: false);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		m_PlayableReset.Call(m_CurFlow);
	}

	private void TriggerNormalScatter()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<int, PuzzleSpawnerObject> item2 in m_PuzzleSpawnerDict)
		{
			PuzzleSpawnerObject value = item2.Value;
			if (value != null && value.IsValid())
			{
				GameObject gameObject = value.GetWorldInstance()?.gameObject;
				if (!(gameObject == null))
				{
					list.Add(gameObject);
				}
			}
		}
		TriggerScatterByTransform(list);
		list.Add(CurBaseEntityTransform.gameObject);
		foreach (GameObject item3 in list)
		{
			SetSculptureGoFade(item3);
		}
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			TriggerSculptureFade();
		}, m_SculptureScatterTime.value);
		m_CurTimerIds.Add(item);
	}

	private void SetSculptureGoFade(GameObject sculptureGo)
	{
		if (m_FadeMatCache.TryGetValue(sculptureGo, out List<(MeshRenderer, List<Material>)> value))
		{
			foreach (var (meshRenderer, list) in value)
			{
				meshRenderer.SetMaterials(list);
				m_AllSculptureFadeMat.AddRange(list);
			}
			m_FadeMatCache.Remove(sculptureGo);
			return;
		}
		IModel component = sculptureGo.transform.GetComponent<IModel>();
		m_TempRendererList.Clear();
		component.Gets(ref m_TempRendererList);
		SaveOriginalMaterials(sculptureGo, m_TempRendererList);
		foreach (MeshRenderer tempRenderer in m_TempRendererList)
		{
			m_TempSharedMatList.Clear();
			tempRenderer.GetSharedMaterials(m_TempSharedMatList);
			m_TempPerRendererMatList.Clear();
			foreach (Material tempSharedMat in m_TempSharedMatList)
			{
				Material material = new Material(tempSharedMat);
				m_TempPerRendererMatList.Add(material);
				m_AllSculptureFadeMat.Add(material);
				EffectUtility.SetFade(material, 1f);
				EffectUtility.EnableFadeOnKeyword(material, enable: true);
			}
			tempRenderer.SetMaterials(m_TempPerRendererMatList);
		}
	}

	private void TriggerSculptureFade()
	{
		m_IsStartFadeSculpture = true;
		StartUpdateRunning();
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_IsStartFadeSculpture = false;
			StopUpdateRunning();
			m_ScatterOverFlow.Call(m_CurFlow);
		}, m_SculptureFadeTime.value + 0.1f);
		m_CurTimerIds.Add(item);
	}

	private void UpdateSculptureGoFade(float fadeValue)
	{
		if (m_AllSculptureFadeMat.Count == 0)
		{
			return;
		}
		float value = Mathf.Pow(1f - fadeValue, 5f);
		for (int i = 0; i < m_AllSculptureFadeMat.Count; i++)
		{
			Material material = m_AllSculptureFadeMat.get_Item(i);
			if (material != null)
			{
				EffectUtility.SetFadeClip(material, value, withFadeOn: false);
			}
		}
	}

	private void TryRestoreJengaArchive(Flow f)
	{
		if (m_IsRestoreInProgress || string.IsNullOrEmpty(m_JengaArchiveName?.value))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		SetSculptureStackVisiable(playableUnit.Visible.visible);
		PlayableArchiveController component = playableUnit.GetComponent<PlayableArchiveController>();
		if (component == null || !(component.GetArchiveInfo(m_JengaArchiveName.value) is JengaArchiveInfo { placedCount: >0, sculptureSpawnerIds: not null, sculptureLocalPositions: not null } jengaArchiveInfo) || jengaArchiveInfo.sculptureSpawnerIds.Length < jengaArchiveInfo.placedCount || jengaArchiveInfo.sculptureLocalPositions.Length < jengaArchiveInfo.placedCount)
		{
			return;
		}
		int placedCount = jengaArchiveInfo.placedCount;
		int loopEffectCount = jengaArchiveInfo.loopEffectCount;
		List<int> list = new List<int>(placedCount);
		List<Vector3> list2 = new List<Vector3>(placedCount);
		for (int i = 0; i < jengaArchiveInfo.sculptureSpawnerIds.Length; i++)
		{
			if (list.Count >= placedCount)
			{
				break;
			}
			int num = jengaArchiveInfo.sculptureSpawnerIds[i];
			if (num > 0)
			{
				list.Add(num);
				list2.Add((i < jengaArchiveInfo.sculptureLocalPositions.Length) ? jengaArchiveInfo.sculptureLocalPositions[i] : Vector3.zero);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		placedCount = list.Count;
		int num2 = 0;
		for (int j = 0; j < placedCount; j++)
		{
			if (!m_IsUnlimitedMode || j < m_StreamixLayerThreshold.value)
			{
				num2++;
			}
		}
		m_RestoreGeneration++;
		int restoreGeneration = m_RestoreGeneration;
		m_RestoreFlow = f;
		m_RestorePendingCount = num2;
		m_RestoreFailedCount = 0;
		m_RestorePlacedCount = placedCount;
		m_RestoreLoopEffectCount = loopEffectCount;
		m_IsRestoreScheduling = true;
		m_IsRestoreInProgress = true;
		m_RestoreSculptureContexts.Clear();
		m_RestoreArchiveIds = list.ToArray();
		m_RestoreArchivePositions = list2.ToArray();
		m_RestoreFailedLayerIndexes.Clear();
		if (m_RestoreSculptureCreatedCallback == null)
		{
			m_RestoreSculptureCreatedCallback = OnRestoredSculptureCreated;
		}
		m_PerfectFlags = jengaArchiveInfo.perfectFlags;
		m_PlaceSuccSculptureCount.value = placedCount;
		m_CurSculptureFallCount.value = placedCount;
		for (int k = 0; k < placedCount; k++)
		{
			int num3 = list.get_Item(k);
			Vector3 vector = list2.get_Item(k);
			m_PlacedSpawnerIds.Add(num3);
			m_PlacedLocalPositions.Add(vector);
			if (m_SculptureHeightDict.TryGetValue(num3, out var value))
			{
				m_TotalSculptureCreateHeight += value;
				m_TotalCameraHeight += value;
			}
			bool needLoopEffect = loopEffectCount > 0 && k >= placedCount - loopEffectCount;
			if (m_IsUnlimitedMode && k >= m_StreamixLayerThreshold.value)
			{
				CreateStreamixSculpture(num3, vector, m_DefaultRotation, Vector3.one);
				m_CurFallSculptureIndex++;
				continue;
			}
			WorldInstanceCreationData creationData = new WorldInstanceCreationData
			{
				spawnerId = num3,
				pos = m_SculptureRoot.TransformPoint(vector),
				rot = m_DefaultRotation,
				scale = Vector3.one,
				dynamic = true
			};
			PuzzleSpawnerObject puzzleSpawnerObject = ClassManager.Get<PuzzleSpawnerObject>();
			puzzleSpawnerObject.isWorldGoItem = true;
			m_CurFallSculptureIndex++;
			int curFallSculptureIndex = m_CurFallSculptureIndex;
			m_PuzzleSpawnerDict.Add(curFallSculptureIndex, puzzleSpawnerObject);
			m_RestoreSculptureContexts.Add(puzzleSpawnerObject, new RestoreSculptureContext
			{
				generation = restoreGeneration,
				dictKey = curFallSculptureIndex,
				layerIndex = k,
				localPosition = vector,
				needLoopEffect = needLoopEffect
			});
			puzzleSpawnerObject.Create(num3, 0, creationData, m_SculptureRoot, m_RestoreSculptureCreatedCallback);
			if (puzzleSpawnerObject.instanceId <= 0)
			{
				m_RestoreFailedLayerIndexes.Add(k);
				m_RestoreSculptureContexts.Remove(puzzleSpawnerObject);
				RemoveFailedRestoredSculpture(curFallSculptureIndex, puzzleSpawnerObject);
				OnRestoredSculptureFinished(restoreGeneration, success: false);
			}
		}
		m_IsRestoreScheduling = false;
		TryFinishJengaArchiveRestore(restoreGeneration);
	}

	private void OnRestoredSculptureCreated(PuzzleSpawnerObject spawner)
	{
		if (spawner == null || !m_RestoreSculptureContexts.Remove(spawner, out var value) || !m_IsRestoreInProgress || value.generation != m_RestoreGeneration)
		{
			return;
		}
		WorldInstance worldInstance = spawner.GetWorldInstance();
		if (worldInstance == null || worldInstance.transform == null)
		{
			m_RestoreFailedLayerIndexes.Add(value.layerIndex);
			RemoveFailedRestoredSculpture(value.dictKey, spawner);
			OnRestoredSculptureFinished(value.generation, success: false);
			return;
		}
		worldInstance.transform.localPosition = value.localPosition;
		worldInstance.transform.rotation = m_DefaultRotation;
		AzurWorld.Instance.SetWorldInstanceAttachToNode(worldInstance, "[Node-Playable]", setParent: false);
		ResetRestoredSculptureCollision(worldInstance.gameObject);
		if (value.needLoopEffect && m_PuzzleEffectPath.Count > 3)
		{
			int effectGeneration = value.generation;
			Transform effectParent = worldInstance.transform;
			EffectManager.GetEffectHandleRef(m_PuzzleEffectPath.get_Item(3), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
			{
				if (effectGeneration != m_RestoreGeneration || effect == null || effectParent == null)
				{
					EffectManager.FreeEffectHandleRefImmediately(effectRef);
				}
				else
				{
					effect.Play();
					effect.transform.SetParent(effectParent);
					effect.transform.localPosition = Vector3.zero;
					effect.transform.localRotation = Quaternion.identity;
					m_PuzzleLoopEffectGo.Add(effect);
					m_PuzzleLoopEffectHandleRefs.Add(effectRef);
				}
			});
		}
		OnRestoredSculptureFinished(value.generation, success: true);
	}

	private void OnRestoredSculptureFinished(int generation, bool success)
	{
		if (m_IsRestoreInProgress && generation == m_RestoreGeneration)
		{
			if (!success)
			{
				m_RestoreFailedCount++;
			}
			if (m_RestorePendingCount > 0)
			{
				m_RestorePendingCount--;
			}
			TryFinishJengaArchiveRestore(generation);
		}
	}

	private void TryFinishJengaArchiveRestore(int generation)
	{
		if (!m_IsRestoreInProgress || generation != m_RestoreGeneration || m_IsRestoreScheduling || m_RestorePendingCount > 0)
		{
			return;
		}
		Flow restoreFlow = m_RestoreFlow;
		int restorePlacedCount = m_RestorePlacedCount;
		_ = m_RestoreLoopEffectCount;
		int restoreFailedCount = m_RestoreFailedCount;
		m_IsRestoreInProgress = false;
		m_RestoreFlow = default;
		m_RestoreSculptureContexts.Clear();
		if (m_RestoreFailedLayerIndexes.Count > 0 && m_RestoreArchiveIds != null)
		{
			m_PlacedSpawnerIds.Clear();
			m_PlacedLocalPositions.Clear();
			for (int i = 0; i < restorePlacedCount && i < m_RestoreArchiveIds.Length; i++)
			{
				if (!m_RestoreFailedLayerIndexes.Contains(i))
				{
					m_PlacedSpawnerIds.Add(m_RestoreArchiveIds[i]);
					m_PlacedLocalPositions.Add((m_RestoreArchivePositions != null && i < m_RestoreArchivePositions.Length) ? m_RestoreArchivePositions[i] : Vector3.zero);
				}
			}
			m_PlaceSuccSculptureCount.value = m_PlacedSpawnerIds.Count;
			m_CurSculptureFallCount.value = m_PlacedSpawnerIds.Count;
		}
		m_RestoreArchiveIds = null;
		m_RestoreArchivePositions = null;
		m_RestoreFailedLayerIndexes.Clear();
		_ = 0;
		m_LoadSculptureOverFlow.Call(restoreFlow);
	}

	private void RemoveFailedRestoredSculpture(int dictKey, PuzzleSpawnerObject spawner)
	{
		if (m_PuzzleSpawnerDict.TryGetValue(dictKey, out var value) && value == spawner)
		{
			m_PuzzleSpawnerDict.Remove(dictKey);
		}
		if (spawner != null)
		{
			if (spawner.instanceId > 0)
			{
				spawner.TryRecycleInstanceToPool();
			}
			ClassManager.Free(spawner);
		}
	}

	private void CancelJengaArchiveRestore()
	{
		_ = m_IsRestoreInProgress;
		m_RestoreGeneration++;
		m_RestorePendingCount = 0;
		m_RestoreFailedCount = 0;
		m_RestorePlacedCount = 0;
		m_RestoreLoopEffectCount = 0;
		m_IsRestoreScheduling = false;
		m_IsRestoreInProgress = false;
		m_RestoreFlow = default;
		m_RestoreSculptureContexts.Clear();
		m_RestoreArchiveIds = null;
		m_RestoreArchivePositions = null;
		m_RestoreFailedLayerIndexes.Clear();
	}

	private void TryDeleteJengaArchive()
	{
		if (!string.IsNullOrEmpty(m_JengaArchiveName?.value))
		{
			PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.GetComponent<PlayableArchiveController>()?.TryDelectArchive(m_JengaArchiveName.value);
		}
	}

	private void TrySaveJengaArchive(int placedCount, ulong perfectFlags, int loopEffectCount, int[] spawnerIds, Vector3[] localPositions)
	{
		if (string.IsNullOrEmpty(m_JengaArchiveName?.value))
		{
			return;
		}
		if (placedCount < 0 || loopEffectCount < 0 || loopEffectCount > placedCount || spawnerIds == null || spawnerIds.Length != placedCount || localPositions == null || localPositions.Length != placedCount)
		{
			MJLog.LogError("[叠叠乐] 存档数据不一致，取消保存,层数:{0},常驻特效数:{1},雕像数据数:{2},位置数据数:{3}", placedCount, loopEffectCount, spawnerIds?.Length ?? (-1), localPositions?.Length ?? (-1), ELogModule.Playable);
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			PlayableArchiveController component = playableUnit.GetComponent<PlayableArchiveController>();
			if (component != null && component.GetArchiveContributor(m_JengaArchiveName.value) is JengaArchiveContributor jengaArchiveContributor)
			{
				jengaArchiveContributor.pendingPlacedCount = placedCount;
				jengaArchiveContributor.pendingPerfectFlags = perfectFlags;
				jengaArchiveContributor.pendingLoopEffectCount = loopEffectCount;
				jengaArchiveContributor.pendingSculptureSpawnerIds = spawnerIds;
				jengaArchiveContributor.pendingSculptureLocalPositions = localPositions;
				component.TryRecordArchive(m_JengaArchiveName.value);
			}
		}
	}

	private void EnsureStreamixHandle()
	{
		if (!m_StreamixHandleInited)
		{
			m_StreamixHandleInited = true;
			if (Lens.Framework.Core.Singleton<WorldSceneManager>.Instance != null)
			{
				Lens.Framework.Core.Singleton<WorldSceneManager>.Instance.GetStreamixHandle(out m_StreamixHandle);
				m_StreamixReady = m_StreamixHandle.IsValid();
			}
			_ = m_StreamixReady;
		}
	}

	private ArchetypeHandle EnsureArchetype(int spawnerId)
	{
		if (m_SpawnerArchetypes.TryGetValue(spawnerId, out var value))
		{
			return value;
		}
		EnsureStreamixHandle();
		if (!m_StreamixReady)
		{
			return ArchetypeHandle.Invalid;
		}
		string streamixPrefabHash = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId).resourceId).streamixPrefabHash;
		ArchetypeHandle archetypeHandle = m_StreamixHandle.RegisterArchetype(streamixPrefabHash);
		m_SpawnerArchetypes.set_Item(spawnerId, archetypeHandle);
		return archetypeHandle;
	}

	public bool CreateStreamixSculpture(int spawnerId, Vector3 localPos, Quaternion localRot, Vector3 scale)
	{
		EnsureStreamixHandle();
		if (!m_StreamixReady)
		{
			return false;
		}
		return RegisterStreamixInstance(spawnerId, localPos, localRot, scale);
	}

	private bool RegisterStreamixInstance(int spawnerId, Vector3 localPos, Quaternion localRot, Vector3 scale)
	{
		if (m_SculptureRoot == null)
		{
			return false;
		}
		ArchetypeHandle archetypeHandle = EnsureArchetype(spawnerId);
		if (!archetypeHandle.IsValid)
		{
			return false;
		}
		if (m_SculpturePivotOffsetDict.TryGetValue(spawnerId, out var value) && value != 0f)
		{
			localPos.y += value;
		}
		Vector3 vector = m_SculptureRoot.TransformPoint(localPos);
		Quaternion quaternion = m_SculptureRoot.rotation * localRot;
		InstanceHandle handle = m_StreamixHandle.RegisterInstance(in archetypeHandle, new TransformData(in vector, in quaternion, in scale));
		if (!handle.IsValid)
		{
			return false;
		}
		m_StreamixInstances.Add(new JengaStreamixInstance
		{
			handle = handle,
			spawnerId = spawnerId,
			localPos = localPos,
			localRot = localRot,
			scale = scale
		});
		return true;
	}

	private bool ConvertGoToStreamix(PuzzleSpawnerObject obj, int spawnerId, Vector3 fallbackLocalPos)
	{
		if (obj == null)
		{
			return false;
		}
		GameObject gameObject = obj.GetWorldInstance()?.gameObject;
		Vector3 localPos;
		Quaternion localRot;
		if (gameObject != null && gameObject.transform.parent == m_SculptureRoot)
		{
			localPos = gameObject.transform.localPosition;
			localRot = gameObject.transform.localRotation;
		}
		else if (gameObject != null)
		{
			localPos = m_SculptureRoot.InverseTransformPoint(gameObject.transform.position);
			localRot = Quaternion.Inverse(m_SculptureRoot.rotation) * gameObject.transform.rotation;
		}
		else
		{
			localPos = fallbackLocalPos;
			localRot = Quaternion.Inverse(m_SculptureRoot.rotation) * m_DefaultRotation;
		}
		Vector3 scale = ((gameObject != null) ? gameObject.transform.lossyScale : Vector3.one);
		if (!RegisterStreamixInstance(spawnerId, localPos, localRot, scale))
		{
			return false;
		}
		if (gameObject != null)
		{
			RestoreOriginalMaterials(gameObject);
			gameObject.RemoveComponentIfExists<PlayableItemControllerComponet>();
			BoxCollider component = gameObject.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = false;
			}
			Rigidbody component2 = gameObject.GetComponent<Rigidbody>();
			if (component2 != null)
			{
				component2.detectCollisions = false;
			}
		}
		ScheduleRecycleConvertedGo(obj, gameObject);
		return true;
	}

	private void ScheduleRecycleConvertedGo(PuzzleSpawnerObject obj, GameObject go)
	{
		m_PendingRecycleGos.Add(new PendingRecycle
		{
			obj = obj,
			go = go,
			timer = 0.3f
		});
	}

	private void RecycleConvertedGo(PuzzleSpawnerObject obj, GameObject go)
	{
		if (obj != null)
		{
			if (!obj.TryRecycleInstanceToPool() && go != null)
			{
				UnityEngine.Object.Destroy(go);
			}
			ClassManager.Free(obj);
		}
	}

	private void UpdatePendingRecycle(float dt)
	{
		for (int num = m_PendingRecycleGos.Count - 1; num >= 0; num--)
		{
			PendingRecycle value = m_PendingRecycleGos.get_Item(num);
			value.timer -= dt;
			if (value.timer <= 0f)
			{
				RecycleConvertedGo(value.obj, value.go);
				m_PendingRecycleGos.RemoveAt(num);
			}
			else
			{
				m_PendingRecycleGos.set_Item(num, value);
			}
		}
	}

	private void ConvertOldGoLayersToStreamix()
	{
		EnsureStreamixHandle();
		if (!m_StreamixReady)
		{
			return;
		}
		ReparentLoopEffectsToRoot();
		while (m_StackedGoLayers.Count > 2)
		{
			StackedGoLayer stackedGoLayer = m_StackedGoLayers.get_Item(0);
			m_StackedGoLayers.RemoveAt(0);
			if (stackedGoLayer.layerIndex >= m_StreamixLayerThreshold.value && m_PuzzleSpawnerDict.TryGetValue(stackedGoLayer.dictKey, out var value) && ConvertGoToStreamix(value, stackedGoLayer.spawnerId, stackedGoLayer.localPos))
			{
				m_PuzzleSpawnerDict.Remove(stackedGoLayer.dictKey);
			}
		}
	}

	private void ConvertAllRemainingGoToStreamix()
	{
		EnsureStreamixHandle();
		if (!m_StreamixReady)
		{
			return;
		}
		ReparentLoopEffectsToRoot();
		for (int i = 0; i < m_StackedGoLayers.Count; i++)
		{
			StackedGoLayer stackedGoLayer = m_StackedGoLayers.get_Item(i);
			if (m_PuzzleSpawnerDict.TryGetValue(stackedGoLayer.dictKey, out var value) && ConvertGoToStreamix(value, stackedGoLayer.spawnerId, stackedGoLayer.localPos))
			{
				m_PuzzleSpawnerDict.Remove(stackedGoLayer.dictKey);
			}
		}
		m_StackedGoLayers.Clear();
	}

	private void UpdateStreamix(float dt)
	{
		UpdatePendingRecycle(dt);
		if (!m_StreamixReady || m_StreamixInstances.Count == 0 || m_IsSculptureStackHidden)
		{
			return;
		}
		if (m_IsStreamixScattering)
		{
			if (UpdateStreamixScatter(dt))
			{
				ClearAllStreamix();
			}
		}
		else
		{
			SyncStreamixTransforms();
		}
	}

	private void SetStreamixHidden(bool hidden)
	{
		if (!m_StreamixReady || m_StreamixInstances.Count == 0 || m_SculptureRoot == null)
		{
			return;
		}
		if (hidden)
		{
			for (int i = 0; i < m_StreamixInstances.Count; i++)
			{
				JengaStreamixInstance jengaStreamixInstance = m_StreamixInstances.get_Item(i);
				Vector3 vector = m_SculptureRoot.TransformPoint(jengaStreamixInstance.localPos);
				Quaternion quaternion = m_SculptureRoot.rotation * jengaStreamixInstance.localRot;
				m_StreamixHandle.SetTransform(in jengaStreamixInstance.handle, new TransformData(in vector, in quaternion, Vector3.zero));
			}
		}
		else
		{
			SyncStreamixTransforms();
		}
	}

	private void SyncStreamixTransforms()
	{
		if (!(m_SculptureRoot == null))
		{
			for (int i = 0; i < m_StreamixInstances.Count; i++)
			{
				JengaStreamixInstance jengaStreamixInstance = m_StreamixInstances.get_Item(i);
				Vector3 vector = m_SculptureRoot.TransformPoint(jengaStreamixInstance.localPos);
				Quaternion quaternion = m_SculptureRoot.rotation * jengaStreamixInstance.localRot;
				m_StreamixHandle.SetTransform(in jengaStreamixInstance.handle, new TransformData(in vector, in quaternion, in jengaStreamixInstance.scale));
			}
		}
	}

	private void TriggerUnlimitedScatter()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<int, PuzzleSpawnerObject> item2 in m_PuzzleSpawnerDict)
		{
			PuzzleSpawnerObject value = item2.Value;
			if (value != null && value.IsValid())
			{
				GameObject gameObject = value.GetWorldInstance()?.gameObject;
				if (!(gameObject == null))
				{
					list.Add(gameObject);
				}
			}
		}
		TriggerScatterByTransform(list);
		InitStreamixScatter();
		list.Add(CurBaseEntityTransform.gameObject);
		foreach (GameObject item3 in list)
		{
			SetSculptureGoFade(item3);
		}
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			TriggerSculptureFade();
		}, m_SculptureScatterTime.value);
		m_CurTimerIds.Add(item);
	}

	private void InitStreamixScatter()
	{
		if (m_StreamixInstances.Count == 0 || m_SculptureRoot == null)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_StreamixInstances.Count; i++)
		{
			zero += m_SculptureRoot.TransformPoint(m_StreamixInstances.get_Item(i).localPos);
		}
		zero /= (float)m_StreamixInstances.Count;
		for (int j = 0; j < m_StreamixInstances.Count; j++)
		{
			JengaStreamixInstance value = m_StreamixInstances.get_Item(j);
			Vector3 vector = m_SculptureRoot.TransformPoint(value.localPos);
			Quaternion scatterStartRot = m_SculptureRoot.rotation * value.localRot;
			Vector3 vector2 = vector - zero;
			vector2.y = 0f;
			if (vector2.sqrMagnitude < 0.001f)
			{
				vector2 = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
			}
			vector2 = vector2.normalized;
			value.scatterStartPos = vector;
			value.scatterStartRot = scatterStartRot;
			value.scatterDir = vector2;
			value.scatterDist = UnityEngine.Random.Range(m_ScatterDistMin, m_ScatterDistMax);
			value.scatterUp = UnityEngine.Random.Range(m_ScatterUpMin, m_ScatterUpMax);
			value.scatterTargetRot = UnityEngine.Random.rotation;
			value.scatterDelay = UnityEngine.Random.Range(0f, m_ScatterMaxDelay);
			value.scatterElapsed = 0f;
			m_StreamixInstances.set_Item(j, value);
			m_StreamixHandle.SetKeyword(in value.handle, "_FADE_ON", value: true);
		}
		m_IsStreamixScattering = true;
		m_StreamixScatterElapsed = 0f;
		m_StreamixScatterTotalTime = Mathf.Max(0.1f, m_SculptureScatterTime.value + m_SculptureFadeTime.value);
	}

	private bool UpdateStreamixScatter(float dt)
	{
		if (!m_IsStreamixScattering)
		{
			return true;
		}
		m_StreamixScatterElapsed += dt;
		float num = ((m_ScatterDuration > 0f) ? m_ScatterDuration : 0.5f);
		float num2 = m_StreamixScatterElapsed - m_SculptureScatterTime.value;
		float value;
		if (num2 <= 0f)
		{
			value = 1f;
		}
		else
		{
			float num3 = Mathf.Clamp01(num2 / Mathf.Max(0.01f, m_SculptureFadeTime.value));
			value = Mathf.Pow(1f - num3, 5f);
		}
		for (int i = 0; i < m_StreamixInstances.Count; i++)
		{
			JengaStreamixInstance value2 = m_StreamixInstances.get_Item(i);
			value2.scatterElapsed += dt;
			float num4 = value2.scatterElapsed - value2.scatterDelay;
			Vector3 vector;
			Quaternion quaternion;
			if (num4 <= 0f)
			{
				vector = value2.scatterStartPos;
				quaternion = value2.scatterStartRot;
			}
			else if (num4 < num)
			{
				float num5 = num4 / num;
				float num6 = value2.scatterUp * 4f * num5 * (1f - num5);
				vector = value2.scatterStartPos + value2.scatterDir * (value2.scatterDist * num5) + Vector3.up * num6;
				quaternion = Quaternion.Slerp(value2.scatterStartRot, value2.scatterTargetRot, num5);
			}
			else
			{
				float num7 = num4 - num;
				Vector3 vector2 = value2.scatterStartPos + value2.scatterDir * value2.scatterDist;
				Vector3 vector3 = value2.scatterDir * value2.scatterDist / num + Vector3.up * (-4f * value2.scatterUp / num);
				vector = vector2 + vector3 * num7 + 0.5f * Vector3.up * -12f * num7 * num7;
				if (vector.y < m_CurSculptureBasePos.y)
				{
					vector.y = m_CurSculptureBasePos.y;
				}
				quaternion = value2.scatterTargetRot;
			}
			m_StreamixHandle.SetTransform(in value2.handle, new TransformData(in vector, in quaternion, in value2.scale));
			m_StreamixHandle.SetFloat(in value2.handle, m_FadeClipId, value);
			m_StreamixInstances.set_Item(i, value2);
		}
		if (m_StreamixScatterElapsed >= m_StreamixScatterTotalTime)
		{
			m_IsStreamixScattering = false;
			return true;
		}
		return false;
	}

	private void ClearAllStreamix()
	{
		if (m_StreamixReady)
		{
			for (int i = 0; i < m_StreamixInstances.Count; i++)
			{
				ref StreamixHandle streamixHandle = ref m_StreamixHandle;
				JengaStreamixInstance jengaStreamixInstance = m_StreamixInstances.get_Item(i);
				streamixHandle.UnregisterInstance(in jengaStreamixInstance.handle);
			}
		}
		m_StreamixInstances.Clear();
		m_StackedGoLayers.Clear();
		m_IsStreamixScattering = false;
		m_StreamixScatterElapsed = 0f;
		for (int j = 0; j < m_PendingRecycleGos.Count; j++)
		{
			RecycleConvertedGo(m_PendingRecycleGos.get_Item(j).obj, m_PendingRecycleGos.get_Item(j).go);
		}
		m_PendingRecycleGos.Clear();
	}

	private void UnregisterAllArchetypes()
	{
		if (m_StreamixReady)
		{
			foreach (KeyValuePair<int, ArchetypeHandle> spawnerArchetype in m_SpawnerArchetypes)
			{
				if (spawnerArchetype.Value.IsValid)
				{
					m_StreamixHandle.UnregisterArchetype(spawnerArchetype.Value);
				}
			}
		}
		m_SpawnerArchetypes.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsStopSculptureCall.value && m_IsCreateSculpture.value)
		{
			m_IsCreateSculpture.value = false;
			CalculateSculptureIndex();
			CreateBirdAndSculpture();
		}
		if (m_CurSculptureComponet != null && !m_CurSculptureComponet.TriggerUpdate)
		{
			m_CurSculptureComponet.SetTriggerUpdate(value: true);
		}
		if (m_IsStartDissolveSculpture)
		{
			m_DissolveTime += deltaTime;
			if (m_DissolveTime >= m_CurSculptureGoDissolveTime.value)
			{
				UpdateSculptureGoDissolve(1f);
			}
			else
			{
				float dissolveValue = Mathf.Lerp(0f, 1f, m_DissolveTime / m_CurSculptureGoDissolveTime.value);
				UpdateSculptureGoDissolve(dissolveValue);
			}
		}
		if (m_IsStartFadeSculpture)
		{
			m_FadeTime += deltaTime;
			if (m_FadeTime >= m_SculptureFadeTime.value)
			{
				UpdateSculptureGoFade(1f);
			}
			else
			{
				float fadeValue = Mathf.Lerp(0f, 1f, m_FadeTime / m_SculptureFadeTime.value);
				UpdateSculptureGoFade(fadeValue);
			}
		}
		if (m_IsShake)
		{
			TriggerSculptureShake(deltaTime);
		}
		if (m_IsSmoothCameraMove)
		{
			Vector3 vector = CurCameraTransform.position;
			float num = Mathf.Lerp(vector.y, m_TargetCameraY, deltaTime * 5f);
			if (Mathf.Abs(num - m_TargetCameraY) < 0.001f)
			{
				num = m_TargetCameraY;
				m_IsSmoothCameraMove = false;
				if (m_IsUnlimitedMode)
				{
					ConvertOldGoLayersToStreamix();
				}
			}
			vector.y = num;
			CurCameraTransform.position = vector;
		}
		if (m_IsShakeResetting && m_SculptureRoot != null)
		{
			m_SculptureRoot.rotation = Quaternion.Slerp(m_SculptureRoot.rotation, m_DefaultRotation, deltaTime * 8f);
			if (Quaternion.Angle(m_SculptureRoot.rotation, m_DefaultRotation) < 0.1f)
			{
				m_SculptureRoot.rotation = m_DefaultRotation;
				m_IsShakeResetting = false;
			}
		}
		if (m_IsStartSettlementShot)
		{
			UpdateCameraMove(deltaTime);
		}
		if (m_IsUnlimitedMode)
		{
			UpdateStreamix(deltaTime);
		}
	}

	private float GetSculptureHeight()
	{
		int key = m_SculptureSpawnerList.value.get_Item(m_CurSculptureIndex.value);
		return m_SculptureHeightDict.get_Item(key);
	}

	private float CalcFinalHideTime()
	{
		float num = (m_IsUnlimitedMode ? m_UnlimitedHardCap : m_MaxSculptureCount.value);
		if (num <= 0f)
		{
			return m_SculptureHideTime.value;
		}
		int curPlaceSuccessCount = GetCurPlaceSuccessCount();
		return m_SculptureHideTime.value * (1f - (num - (float)curPlaceSuccessCount) / num * 0.5f);
	}

	private int GetCurPlaceSuccessCount()
	{
		return m_JengaResults.get_Item(JengaResult.Perfect) + m_JengaResults.get_Item(JengaResult.Good);
	}

	private void SetCreatePostion()
	{
		m_TotalSculptureCreateHeight += GetSculptureHeight();
		Vector3 value = m_CurSculptureCreatePos.value;
		value.y = m_TotalSculptureCreateHeight + m_SculptureCreateHeightOffset.value;
		m_CurSculptureCreatePos.value = value;
	}

	private void SetCameraPostion()
	{
		float sculptureHeight = GetSculptureHeight();
		m_TotalCameraHeight += sculptureHeight;
		m_TargetCameraY = m_TotalCameraHeight + m_CameraHeightOffset.value;
		m_IsSmoothCameraMove = true;
	}

	private void PlayMedia(int result, GameObject sculptureGo)
	{
		string mediaPackName = ((m_CachedMediaNames != null) ? m_CachedMediaNames[result] : (result switch
		{
			1 => "Normal", 
			0 => "Miss", 
			_ => "Perfect", 
		}));
		MediaPackUtility.MediaPackPlayAudioByMediaPack(sculptureGo, mediaPackName, sculptureGo.transform);
		SetEnableEffect();
		IEffect effect = ((result < m_PuzzleEffectGo.Count) ? m_PuzzleEffectGo.get_Item(result) : null);
		if (effect == null)
		{
			return;
		}
		effect.transform.position = GetSculptureBottomPos(sculptureGo);
		effect.transform.rotation = m_DefaultRotation;
		effect.gameObject.SetActive(value: true);
		if (result == 2 && result + 1 < m_PuzzleEffectPath.Count)
		{
			EffectManager.GetEffectHandleRef(m_PuzzleEffectPath.get_Item(result + 1), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect2, EffectPool.EffectHandleRef effectRef) =>
			{
				effect2.Play();
				effect2.transform.SetParent(sculptureGo.transform);
				effect2.transform.localPosition = Vector3.zero;
				effect2.transform.localRotation = Quaternion.identity;
				m_PuzzleLoopEffectGo.Add(effect2);
				m_PuzzleLoopEffectHandleRefs.Add(effectRef);
			});
		}
		if (result < 2 && (!m_IsUnlimitedMode || result == 1))
		{
			ClearLoopEffect(isDestroy: false);
		}
	}

	private void ChangeToCamera(Transform sculptureGoTrans, float blendTime)
	{
		Vector3 dstPos = CurCameraTransform.position;
		Quaternion rotation = CurCameraTransform.rotation;
		AzurWorld.WorldCameraMgr.ChangeToCamera(sculptureGoTrans, dstPos, rotation, blendTime);
	}

	private Vector3 GetSculptureBottomPos(GameObject sculptureGo)
	{
		if (sculptureGo == null)
		{
			return Vector3.zero;
		}
		BoxCollider component = sculptureGo.GetComponent<BoxCollider>();
		if (component == null)
		{
			return sculptureGo.transform.position;
		}
		Vector3 vector = component.center - new Vector3(0f, component.size.y * 0.5f, 0f);
		return sculptureGo.transform.TransformPoint(vector);
	}

	private void ResetRestoredSculptureCollision(GameObject sculptureGo)
	{
		if (!(sculptureGo == null))
		{
			PlayableItemControllerComponet component = sculptureGo.GetComponent<PlayableItemControllerComponet>();
			if (component != null)
			{
				component.ForceStop();
				sculptureGo.RemoveComponentIfExists<PlayableItemControllerComponet>();
			}
			Rigidbody component2 = sculptureGo.GetComponent<Rigidbody>();
			if (component2 != null)
			{
				component2.velocity = Vector3.zero;
				component2.angularVelocity = Vector3.zero;
				component2.isKinematic = true;
				component2.detectCollisions = true;
				sculptureGo.RemoveComponentIfExists<Rigidbody>();
			}
			BoxCollider component3 = sculptureGo.GetComponent<BoxCollider>();
			if (component3 != null)
			{
				component3.enabled = true;
			}
		}
	}

	private void SetEnableEffect()
	{
		foreach (IEffect item in m_PuzzleEffectGo)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	private PuzzleSpawnerObject GetSculptureObjByIndex(int index)
	{
		m_PuzzleSpawnerDict.TryGetValue(index, out var value);
		return value;
	}

	private PuzzleSpawnerObject GetBirdObjByIndex(int index)
	{
		m_BirdObjectDict.TryGetValue(index, out var value);
		return value;
	}

	private GameObject GetSculptureGoByIndex(int index)
	{
		m_PuzzleSpawnerDict.TryGetValue(index, out var value);
		return value?.GetWorldInstance()?.gameObject;
	}

	private void SetVolumeEnable(bool active)
	{
		Entity entity = m_CameraTarget.value?.entity;
		if (entity?.transform != null)
		{
			Volume componentInChildren = entity.transform.GetRawTransform().GetComponentInChildren<Volume>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.SetActive(active);
			}
		}
	}

	private void SetEntityVisiable(bool visiable)
	{
		if (!visiable || m_IsEntityHidden)
		{
			AzurWorld.HUDMgr.SetAllVisible(visiable, "PuzzleJenga");
			m_IsEntityHidden = !visiable;
			SetAoiCheckDisable(m_IsEntityHidden);
			SetPlayerEntityVisiable(visiable);
			if (AzurWorld.HomeMgr.isInHome)
			{
				AzurWorld.visbleMgr.SetEntityTypeVisibleForPlayableView(visiable, EWorldObjectType.HomePet, EEntityHideSource.PlayableBusinessLogic);
				AzurWorld.visbleMgr.SetWorldTypeVisible(visiable, EWorldObjectType.HomeBarrier, EEntityHideSource.PlayableBusinessLogic);
				AzurWorld.HomeMgr.SetHomeNpcAndKiboVisiable(visiable);
			}
		}
	}

	private void SetPlayerEntityVisiable(bool visiable)
	{
		if (!visiable)
		{
			RestoreHiddenPlayerEntities();
			EntityManager.entityBirthHandler.Remove(OnEntityBirthHideOtherPlayer);
			EntityManager.entityBirthHandler.Add(OnEntityBirthHideOtherPlayer);
			m_IsListeningEntityBirth = true;
			List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
			for (int i = 0; i < allAliveEntity.Count; i++)
			{
				TryHideOtherPlayerEntity(allAliveEntity.get_Item(i));
			}
			Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr?.myPlayerData?.formationHeroes;
			if (dictionary == null)
			{
				return;
			}
			{
				foreach (KeyValuePair<int, FormationHero> item in dictionary)
				{
					TryHideFormationHeroEntity(item.Value);
				}
				return;
			}
		}
		if (m_IsListeningEntityBirth)
		{
			EntityManager.entityBirthHandler.Remove(OnEntityBirthHideOtherPlayer);
			m_IsListeningEntityBirth = false;
		}
		RestoreHiddenPlayerEntities();
	}

	private void RestoreHiddenPlayerEntities()
	{
		for (int i = 0; i < m_HiddenPlayerEntityIds.Count; i++)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, m_HiddenPlayerEntityIds.get_Item(i), EEntityHideSource.PlayableBusinessLogic);
		}
		m_HiddenPlayerEntityIds.Clear();
	}

	private void HidePlayerEntity(int entityId, string desc)
	{
		if (entityId != 0 && !m_HiddenPlayerEntityIds.Contains(entityId))
		{
			m_HiddenPlayerEntityIds.Add(entityId);
			AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, EEntityHideSource.PlayableBusinessLogic);
		}
	}

	private void OnEntityBirthHideOtherPlayer(EntityHandle handle)
	{
		if (m_IsListeningEntityBirth)
		{
			TryHideOtherPlayerEntity(handle);
		}
	}

	private void TryHideOtherPlayerEntity(EntityHandle handle)
	{
		if (handle?.entity is AliveEntity aliveEntity && (handle.GetEntity<HeroEntity>() != null || handle.GetEntity<PetEntity>() != null) && !aliveEntity.data.isMainControl)
		{
			HidePlayerEntity(aliveEntity.data.entityId, $"其他玩家实体 type: {aliveEntity.data.entityType}");
		}
	}

	private void TryHideFormationHeroEntity(FormationHero formationHero)
	{
		if (formationHero != null)
		{
			EntityHandle entityHandle = ((formationHero.heroEntityId > 0) ? EntityManager.GetHero(formationHero.heroEntityId) : null);
			if (entityHandle != null && entityHandle.IsValid())
			{
				HidePlayerEntity(entityHandle.entity.data.entityId, "编队英雄");
			}
			HidePlayerEntity(formationHero.petEntityId, "编队宠物");
		}
	}

	private void SetAoiCheckDisable(bool isDisable)
	{
		foreach (EAOICheckType disableCheckType in m_DisableCheckTypes)
		{
			AzurWorld.AOI.SetCheckTypeDisable(isDisable, disableCheckType, EAOIDisableType.ExceptIgnore, EAOIDisableReason.WorldPlayable);
		}
	}

	private void CalculateSculptureIndex()
	{
		if (!m_IsUnlimitedMode && m_CurSculptureFallCount.value >= m_MaxSculptureCount.value - 1)
		{
			m_CurSculptureIndex.value = m_CurSculptureCount.value - 1;
		}
		else
		{
			m_CurSculptureIndex.value = UnityEngine.Random.Range(0, m_CurSculptureCount.value - 1);
		}
	}

	private bool TryForceUnlimitedMiss()
	{
		if (!m_IsUnlimitedMode)
		{
			return false;
		}
		int value = m_UnlimitedModeCap.value;
		int unlimitedHardCap = m_UnlimitedHardCap;
		if (unlimitedHardCap <= value)
		{
			return false;
		}
		int num = GetCurPlaceSuccessCount() + 1;
		if (num <= value)
		{
			return false;
		}
		if (num >= unlimitedHardCap)
		{
			return true;
		}
		float num2 = (float)(num - value) / (float)(unlimitedHardCap - value);
		return UnityEngine.Random.value < num2;
	}

	private void CreateBirdAndSculpture()
	{
		GetScatterContainerInfo(out var objId, out var parent);
		PuzzleSpawnerObject birdObj = ClassManager.Get<PuzzleSpawnerObject>();
		birdObj.isWorldGoItem = true;
		WorldInstanceCreationData creationData = new WorldInstanceCreationData
		{
			spawnerId = 40392,
			scale = Vector3.one,
			dynamic = true
		};
		int capturedObjId = objId;
		Transform capturedParent = parent;
		int capturedGen = m_CreationGeneration;
		m_PendingBirdObj = birdObj;
		birdObj.Create(40392, capturedObjId, creationData, capturedParent, (PuzzleSpawnerObject _) =>
		{
			if (capturedGen != m_CreationGeneration)
			{
				birdObj.TryRecycleInstanceToPool();
				ClassManager.Free(birdObj);
			}
			else
			{
				m_PendingBirdObj = null;
				m_BirdObject.value = birdObj;
				CreateSculptureObj(capturedObjId, capturedParent, capturedGen);
			}
		});
	}

	private void CreateSculptureObj(int objId, Transform parent, int generation)
	{
		int spawnerId = m_SculptureSpawnerList.value.get_Item(m_CurSculptureIndex.value);
		PuzzleSpawnerObject sculptureObj = ClassManager.Get<PuzzleSpawnerObject>();
		sculptureObj.isWorldGoItem = true;
		WorldInstanceCreationData creationData = new WorldInstanceCreationData
		{
			spawnerId = spawnerId,
			pos = m_CurSculptureCreatePos.value,
			rot = m_DefaultRotation,
			scale = Vector3.one,
			dynamic = true
		};
		m_PendingSculptureObj = sculptureObj;
		sculptureObj.Create(spawnerId, objId, creationData, parent, (PuzzleSpawnerObject _) =>
		{
			if (generation != m_CreationGeneration)
			{
				sculptureObj.TryRecycleInstanceToPool();
				ClassManager.Free(sculptureObj);
			}
			else
			{
				m_PendingSculptureObj = null;
				m_CurSculptureObject.value = sculptureObj;
				WorldInstance worldInstance = sculptureObj.GetWorldInstance();
				if (worldInstance != null && worldInstance.transform != null)
				{
					worldInstance.transform.position = m_CurSculptureCreatePos.value;
					AzurWorld.Instance.SetWorldInstanceAttachToNode(worldInstance, "[Node-Playable]", setParent: false);
				}
				OnSculptureCreated();
			}
		});
	}

	private void GetScatterContainerInfo(out int objId, out Transform parent)
	{
		objId = 0;
		if (graphTarget != null && graphTarget is IDynamicContent dynamicContent)
		{
			objId = dynamicContent.ContainerObjId;
		}
		else if (entity != null && aliveEntity is WorldEntity worldEntity)
		{
			objId = worldEntity.worldData.worldMapId;
		}
		parent = ((entity != null) ? aliveEntity.transform.parent : graphAgent.transform);
	}

	private void OnSculptureCreated()
	{
		if (m_CurSculptureObject.value != null)
		{
			m_CurFallSculptureIndex++;
			m_PuzzleSpawnerDict.Add(m_CurFallSculptureIndex, m_CurSculptureObject.value);
			m_BirdObjectDict.Add(m_CurFallSculptureIndex, m_BirdObject.value);
			TriggerOnceControllerComponet(m_CurFallSculptureIndex);
			WorldInstance worldInstance = m_CurSculptureObject.value.GetWorldInstance();
			if (worldInstance?.gameObject != null)
			{
				PreWarmSculptureMaterials(worldInstance.gameObject);
			}
		}
		m_CreateSculptureOnce?.Call(m_CurFlow);
	}

	private void RestoreOriginalMaterials(GameObject go)
	{
		if (go == null || !m_OriginalMaterialsCache.TryGetValue(go, out List<(MeshRenderer, Material[])> value))
		{
			return;
		}
		foreach (var (meshRenderer, sharedMaterials) in value)
		{
			if (meshRenderer != null)
			{
				meshRenderer.sharedMaterials = sharedMaterials;
			}
		}
		m_OriginalMaterialsCache.Remove(go);
	}

	private void DestroySculptureGoDissolveData()
	{
		for (int i = 0; i < m_SculptureMatList.Count; i++)
		{
			UnityEngine.Object.Destroy(m_SculptureMatList.get_Item(i));
		}
		m_SculptureMatList.Clear();
	}

	private void DestroyAllSculptureGoFadeData()
	{
		for (int i = 0; i < m_AllSculptureFadeMat.Count; i++)
		{
			UnityEngine.Object.Destroy(m_AllSculptureFadeMat.get_Item(i));
		}
		m_AllSculptureFadeMat.Clear();
	}

	private void ClearLoopEffect(bool isDestroy)
	{
		for (int i = 0; i < m_PuzzleLoopEffectHandleRefs.Count; i++)
		{
			EffectManager.FreeEffectHandleRefImmediately(m_PuzzleLoopEffectHandleRefs.get_Item(i));
		}
		m_PuzzleLoopEffectGo.Clear();
		m_PuzzleLoopEffectHandleRefs.Clear();
	}

	private void DestroyAllPuzzleSpawner()
	{
		DestroyAllBirdObject();
		foreach (PuzzleSpawnerObject value in m_PuzzleSpawnerDict.Values)
		{
			if (value == null || !value.IsValid())
			{
				continue;
			}
			GameObject gameObject = value.GetWorldInstance()?.gameObject;
			if (gameObject != null)
			{
				PlayableItemControllerComponet component = gameObject.GetComponent<PlayableItemControllerComponet>();
				if (component != null)
				{
					component.ForceStop();
				}
				else
				{
					Rigidbody component2 = gameObject.GetComponent<Rigidbody>();
					if (component2 != null)
					{
						component2.detectCollisions = false;
					}
					BoxCollider component3 = gameObject.GetComponent<BoxCollider>();
					if (component3 != null)
					{
						component3.enabled = false;
					}
				}
				gameObject.RemoveComponentIfExists<PlayableItemControllerComponet>();
				gameObject.RemoveComponentIfExists<Rigidbody>();
				RestoreOriginalMaterials(gameObject);
			}
			value.TryRecycleInstanceToPool();
			ClassManager.Free(value);
		}
		m_PuzzleSpawnerDict.Clear();
	}

	private void DestroyAllBirdObject()
	{
		foreach (PuzzleSpawnerObject value in m_BirdObjectDict.Values)
		{
			if (value != null && value.IsValid())
			{
				Transform birdTransform = GetBirdTransform(value);
				if (birdTransform != null)
				{
					birdTransform.SetParent(null);
				}
				value.TryRecycleInstanceToPool();
				ClassManager.Free(value);
			}
		}
		m_BirdObjectDict.Clear();
	}

	private void DestroyEffectGo()
	{
		for (int i = 0; i < m_PuzzleEffectHandleRefs.Count; i++)
		{
			if (i >= m_PuzzleEffectGo.Count || m_PuzzleEffectGo.get_Item(i) != null)
			{
				EffectManager.FreeEffectHandleRefImmediately(m_PuzzleEffectHandleRefs.get_Item(i));
			}
		}
		m_PuzzleEffectGo.Clear();
		m_PuzzleEffectHandleRefs.Clear();
	}

	private void ClearAllTimer()
	{
		foreach (int curTimerId in m_CurTimerIds)
		{
			AzurWorld.Instance.worldTimer.Stop(curTimerId);
		}
		m_CurTimerIds.Clear();
	}

	private void CancelPendingCreation()
	{
		if (m_PendingBirdObj != null)
		{
			m_PendingBirdObj.TryRecycleInstanceToPool();
			ClassManager.Free(m_PendingBirdObj);
			m_PendingBirdObj = null;
		}
		if (m_PendingSculptureObj != null)
		{
			m_PendingSculptureObj.TryRecycleInstanceToPool();
			ClassManager.Free(m_PendingSculptureObj);
			m_PendingSculptureObj = null;
		}
	}

	private void ResetGameplay()
	{
		if (m_IsResetting)
		{
			return;
		}
		m_IsResetting = true;
		if (UIManager.GetPage(UIPageName.pageDieDieLeFinish) != null)
		{
			UIManager.Close(UIPageName.pageDieDieLeFinish);
		}
		m_CreationGeneration++;
		CancelPendingCreation();
		CancelJengaArchiveRestore();
		if (m_CurSculptureComponet != null)
		{
			m_CurSculptureComponet.ForceStop();
			m_CurSculptureComponet = null;
		}
		ClearAllTimer();
		StopAllScatterCoroutines();
		if (m_IsSettlementState)
		{
			InputManager.SetForceDisable(disable: false);
		}
		DestroyAllPuzzleSpawner();
		ClearAllStreamix();
		UnregisterAllArchetypes();
		ClearLoopEffect(isDestroy: false);
		DestroySculptureGoDissolveData();
		DestroyAllSculptureGoFadeData();
		GameObject key;
		foreach (KeyValuePair<GameObject, List<(MeshRenderer, Material[])>> item2 in m_OriginalMaterialsCache)
		{
			item2.Deconstruct(out key, out var value);
			GameObject gameObject = key;
			List<(MeshRenderer, Material[])> list = value;
			if (gameObject == null)
			{
				continue;
			}
			foreach (var (meshRenderer, sharedMaterials) in list)
			{
				if (meshRenderer != null)
				{
					meshRenderer.sharedMaterials = sharedMaterials;
				}
			}
		}
		m_OriginalMaterialsCache.Clear();
		foreach (KeyValuePair<GameObject, List<(MeshRenderer, List<Material>)>> item3 in m_FadeMatCache)
		{
			item3.Deconstruct(out key, out var value2);
			foreach (var item4 in value2)
			{
				foreach (Material item5 in item4.Item2)
				{
					if (item5 != null)
					{
						UnityEngine.Object.Destroy(item5);
					}
				}
			}
		}
		m_FadeMatCache.Clear();
		m_IsShake = false;
		m_IsShakeResetting = false;
		m_IsSmoothCameraMove = false;
		m_IsSettlementState = false;
		m_IsStartDissolveSculpture = false;
		m_IsStartFadeSculpture = false;
		m_IsStartSettlementShot = false;
		m_CurSculptureReplaceIsFinish = true;
		m_IsStopSculptureCall.value = false;
		m_IsCreateSculpture.value = false;
		m_DissolveTime = 0f;
		m_FadeTime = 0f;
		m_AccumulatedTime = 0f;
		m_TargetMaxAngle = 0f;
		m_CurrentMaxAngle = 0f;
		m_CameraMoveSlowDown = 1f;
		m_CameraLeanBackDist = 0f;
		m_JengaResults.set_Item(JengaResult.Miss, 0);
		m_JengaResults.set_Item(JengaResult.Good, 0);
		m_JengaResults.set_Item(JengaResult.Perfect, 0);
		m_PerfectFlags = 0uL;
		m_PlacedSpawnerIds.Clear();
		m_PlacedLocalPositions.Clear();
		m_CurFallSculptureIndex = -1;
		m_CurSculptureFallCount.value = 0;
		m_PlaceSuccSculptureCount.value = 0;
		m_AccumulatedScore = 0;
		m_CurPlayableScore.value = 0u;
		m_CurSculptureObject.value = null;
		m_BirdObject.value = null;
		m_TopSculptureGo = CurBaseEntityTransform.gameObject;
		if (m_SculptureRoot != null)
		{
			m_SculptureRoot.rotation = m_DefaultRotation;
			if (!m_SculptureRoot.gameObject.activeSelf)
			{
				m_SculptureRoot.gameObject.SetActive(value: true);
			}
		}
		m_IsSculptureStackHidden = false;
		m_TotalSculptureCreateHeight = m_CurSculptureBasePos.y + 0.75f;
		Vector3 value3 = m_CurSculptureCreatePos.value;
		value3.x = m_CurSculptureBasePos.x;
		value3.z = m_CurSculptureBasePos.z;
		value3.y = m_TotalSculptureCreateHeight + m_SculptureCreateHeightOffset.value;
		m_CurSculptureCreatePos.value = value3;
		ResolveCameraAnchorFollowBase();
		m_TotalCameraHeight = m_OriginCameraPositionY;
		Vector3 vector = CurCameraTransform.position;
		vector.y = m_OriginCameraPositionY + m_CameraHeightOffset.value;
		CurCameraTransform.position = vector;
		AlignCameraToBaseBack();
		ChangeToCamera(CurBaseEntityTransform, 0.5f);
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		PageDieDieLe pageDieDieLe = UIManager.GetPage(UIPageName.pageDieDieLe) as PageDieDieLe;
		if (playableUnit != null)
		{
			pageDieDieLe?.RefreshHighestScore((int)playableUnit.GetFinishScore());
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaUpdateData, VarList.Get() < 0 < m_MaxSculptureCount.value < -1 < 0 < 0 < 0);
		m_IsCreateSculpture.value = true;
		InitUnlimitedMode();
		StartUpdateRunning();
		float num = m_BlackMaskHideTime.value + m_BlackMaskTime.value + m_BlackMaskShowTime.value;
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			InputManager.SetForceDisable(disable: false);
			m_IsResetting = false;
		}, num + 0.5f);
		m_CurTimerIds.Add(item);
		AzurWorld.AnniversaryManager.Req_AnnivReportStackEscRestart();
	}

	protected override void OnStart()
	{
		RegisterUnitVisibleListener();
	}

	private void TryDispatchPlayableOverOnStop()
	{
		if (m_IsSettlementState && !m_IsPlayableOverDispatched)
		{
			m_IsSettlementState = false;
			m_IsPlayableOverDispatched = true;
			m_PlayableOver.Call(m_CurFlow);
		}
	}

	protected override void OnStop()
	{
		TryDispatchPlayableOverOnStop();
		m_CreationGeneration++;
		CancelPendingCreation();
		CancelJengaArchiveRestore();
		StopUpdateRunning();
		StopAllScatterCoroutines();
		ClearAllTimer();
		DestroyAllPuzzleSpawner();
		ClearAllStreamix();
		UnregisterAllArchetypes();
		DestroyEffectGo();
		ClearLoopEffect(isDestroy: true);
		if (m_IsPlayPlayable)
		{
			InputManager.SetForceDisable(disable: false);
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		}
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, CutWorldStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaTriggerButton, OnPuzzleJengaTriggerButton);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaHomePlace, OnPuzzleJengaHomePlace);
		UnregisterUnitVisibleListener();
		m_IsShake = false;
		m_IsShakeResetting = false;
		m_IsSmoothCameraMove = false;
		m_IsPlayPlayable = false;
		m_IsStartDissolveSculpture = false;
		m_IsStartFadeSculpture = false;
		m_CurSculptureReplaceIsFinish = true;
		m_IsSettlementState = false;
		m_IsSculptureStackHidden = false;
		m_CurFallSculptureIndex = -1;
		m_DissolveTime = 0f;
		m_FadeTime = 0f;
		m_PerfectFlags = 0uL;
		m_PlacedSpawnerIds.Clear();
		m_PlacedLocalPositions.Clear();
		GameObject key;
		foreach (KeyValuePair<GameObject, List<(MeshRenderer, Material[])>> item in m_OriginalMaterialsCache)
		{
			item.Deconstruct(out key, out var value);
			GameObject gameObject = key;
			List<(MeshRenderer, Material[])> list = value;
			if (gameObject == null)
			{
				continue;
			}
			foreach (var (meshRenderer, sharedMaterials) in list)
			{
				if (meshRenderer != null)
				{
					meshRenderer.sharedMaterials = sharedMaterials;
				}
			}
		}
		m_OriginalMaterialsCache.Clear();
		foreach (KeyValuePair<GameObject, List<(MeshRenderer, List<Material>)>> item2 in m_FadeMatCache)
		{
			item2.Deconstruct(out key, out var value2);
			foreach (var item3 in value2)
			{
				foreach (Material item4 in item3.Item2)
				{
					if (item4 != null)
					{
						UnityEngine.Object.Destroy(item4);
					}
				}
			}
		}
		m_FadeMatCache.Clear();
		DestroySculptureGoDissolveData();
		DestroyAllSculptureGoFadeData();
		SetEntityVisiable(visiable: true);
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "PuzzleJenga");
	}

	private void ParseScoreRules()
	{
		m_ParsedScoreRules.Clear();
		if (string.IsNullOrEmpty(m_JengaScoreRule?.value))
		{
			return;
		}
		string[] array = m_JengaScoreRule.value.Split(",");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim().Split(":");
			if (array2.Length == 3 && float.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2) && int.TryParse(array2[2], out var result3))
			{
				m_ParsedScoreRules.Add(new ScoreRuleEntry
				{
					threshold = result / 100f,
					result = (JengaResult)Mathf.Clamp(result2, 0, 2),
					score = result3
				});
			}
		}
		m_ParsedScoreRules.Sort((ScoreRuleEntry a, ScoreRuleEntry b) => b.threshold.CompareTo(a.threshold));
	}

	private (JengaResult result, int score) EvaluateByScoreRule(float overlapRatio)
	{
		foreach (ScoreRuleEntry parsedScoreRule in m_ParsedScoreRules)
		{
			if (overlapRatio >= parsedScoreRule.threshold)
			{
				return (result: parsedScoreRule.result, score: parsedScoreRule.score);
			}
		}
		return (result: JengaResult.Miss, score: 0);
	}

	private float GetMissThresholdFromRules()
	{
		float num = 0.5f;
		bool flag = false;
		foreach (ScoreRuleEntry parsedScoreRule in m_ParsedScoreRules)
		{
			if (parsedScoreRule.result != JengaResult.Miss && (!flag || parsedScoreRule.threshold < num))
			{
				num = parsedScoreRule.threshold;
				flag = true;
			}
		}
		return num;
	}

	private void OnUnitSetVisible(PlayableUnit playableUnit, bool show, EEntityHideSource reason)
	{
		SetSculptureStackVisiable(show);
	}

	private void RegisterUnitVisibleListener()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit?.node != null)
		{
			playableUnit.node.OnUnitSetVisibleEvent -= OnUnitSetVisible;
			playableUnit.node.OnUnitSetVisibleEvent += OnUnitSetVisible;
			SetSculptureStackVisiable(playableUnit.Visible.visible);
		}
	}

	private void UnregisterUnitVisibleListener()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit?.node != null)
		{
			playableUnit.node.OnUnitSetVisibleEvent -= OnUnitSetVisible;
		}
	}

	private void SetSculptureStackVisiable(bool visible)
	{
		if (!(m_SculptureRoot == null) && m_SculptureRoot.gameObject.activeSelf != visible)
		{
			m_SculptureRoot.gameObject.SetActive(visible);
		}
	}

	private void OnPuzzleJengaHomePlace(EWorldEvent id, VarList args)
	{
		if (!(m_SculptureRoot == null))
		{
			JengaHomePlaceState jengaHomePlaceState = (JengaHomePlaceState)args.GetInt(0);
			if (args.count >= 3)
			{
				Vector3 v = args.GetV3(1);
				Quaternion quaternion = args.GetQuaternion(2);
				ApplyHomePlaceTransform(v, quaternion);
			}
			SetSculptureStackHidden(jengaHomePlaceState == JengaHomePlaceState.Placing);
		}
	}

	private void ApplyHomePlaceTransform(Vector3 pos, Quaternion rotation)
	{
		Transform transform = ((CurBaseEntityTransform != null) ? CurBaseEntityTransform.parent : null);
		if (!(transform == null))
		{
			transform.SetPositionAndRotation(pos - rotation * m_SculptureRoot.localPosition, rotation);
			m_CurSculptureBasePos = CurBaseEntityTransform.position;
			m_DefaultRotation = CurBaseEntityTransform.rotation;
			m_TotalSculptureCreateHeight = m_CurSculptureBasePos.y + 0.75f;
			m_CurSculptureCreatePos.value = m_CurSculptureBasePos + new Vector3(0f, 0.75f + m_SculptureCreateHeightOffset.value, 0f);
		}
	}

	private void SetSculptureStackHidden(bool hidden)
	{
		m_IsSculptureStackHidden = hidden;
		if (m_SculptureRoot.gameObject.activeSelf == hidden)
		{
			m_SculptureRoot.gameObject.SetActive(!hidden);
		}
		SetStreamixHidden(hidden);
	}
}
