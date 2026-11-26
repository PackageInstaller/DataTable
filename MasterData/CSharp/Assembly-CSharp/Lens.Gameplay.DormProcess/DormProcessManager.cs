using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.DormProcess;

public class DormProcessManager : BasePlay<EDormProcessEvents>
{
	[BlackList]
	public const string kStoryRootName = "[DormProcessRoot]";

	[BlackList]
	public const string kStoryAudioTriggerName = "[AudioTrigger]";

	[BlackList]
	public const string kStoryCameraActorPrefix = "cam_";

	[BlackList]
	public const string kStoryCharacterActorPrefix = "chara_";

	[BlackList]
	public const string kStoryDynaItemActorPrefix = "dynaItem_";

	[BlackList]
	public const string kStoryDynaPropActorPrefix = "dynaProp_";

	[BlackList]
	public const string kStoryEffectActorPrefix = "effect_";

	[BlackList]
	public const string kStoryDormFurnitureActorPrefix = "dormf_";

	[BlackList]
	public const string kStoryDormCameraActorPrefix = "dormCam_";

	[BlackList]
	public const string kStoryUINodeName = "[DormProcessUIRoot]";

	[BlackList]
	public const string kStoryCameraNodeName = "[DormProcessCameraRoot]";

	public static bool IsEditingMode;

	private GameObject m_DormProcessRoot;

	private GameObject m_DormProcessCameraRoot;

	public Camera DormProcessCamera;

	private DormProcessController m_LastController;

	private Action<EDormProcessState> m_StateChangedCb;

	protected List<DormProcessBaseHandler> m_Handlers = new List<DormProcessBaseHandler>();

	private Queue<DormProcessDynaParam> m_CachedPlayList = new Queue<DormProcessDynaParam>();

	private AzurPlayCommonDegradeItem m_degradeItem;

	public GameObject DormProcessRoot
	{
		get
		{
			InitNode();
			return m_DormProcessRoot;
		}
	}

	public DormProcessController controller { get; private set; }

	public bool IsNpcDialog
	{
		get
		{
			if (controller != null)
			{
				return controller.storyType == EDormProcessType.NpcDialog;
			}
			return false;
		}
	}

	public DormProcessSection Section
	{
		get
		{
			if (controller == null || !(controller.section != null))
			{
				return null;
			}
			return controller.section;
		}
	}

	public string PlayerName => AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;

	public bool IsMale => AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male;

	public int StoryId
	{
		get
		{
			if (controller == null)
			{
				return 0;
			}
			return controller.storyId;
		}
	}

	public bool IsPlaying => StoryId > 0;

	public void SwitchCamera()
	{
		DormProcessCameraTacticsManager dormProcessCameraTacticsManager = CameraManager.GetTactics() as DormProcessCameraTacticsManager;
		if (CameraManager.GetLastTactics() == null)
		{
			return;
		}
		NewCameraTacticsBase lastTactics = CameraManager.GetLastTactics();
		if (lastTactics == null)
		{
			return;
		}
		dormProcessCameraTacticsManager.SetFreeRotationCamera(1f, 3f, 90f, -50f);
		Vector3? vector = null;
		if (lastTactics.cineMachineCamera != null)
		{
			if (lastTactics.cineMachineCamera.LookAt != null)
			{
				vector = lastTactics.cineMachineCamera.LookAt.position;
			}
			dormProcessCameraTacticsManager.cineMachineCamera.m_Lens = lastTactics.cineMachineCamera.m_Lens;
			dormProcessCameraTacticsManager.SetCameraFov(Mathf.Max(dormProcessCameraTacticsManager.cineMachineCamera.m_Lens.FieldOfView - 15f, 45f));
		}
		if (vector.HasValue)
		{
			dormProcessCameraTacticsManager.SetLookAtPosition(vector.Value);
		}
		if (lastTactics.transposer != null)
		{
			dormProcessCameraTacticsManager.SetCameraTrackedObjectOffset(lastTactics.transposer.m_TrackedObjectOffset);
			dormProcessCameraTacticsManager.SetCameraDis(lastTactics.transposer.m_CameraDistance);
		}
		dormProcessCameraTacticsManager.SetCameraDragActive(isActive: true);
		float cameraPovH = lastTactics.GetCameraPovH();
		float cameraPovV = lastTactics.GetCameraPovV();
		dormProcessCameraTacticsManager.SetCameraPOVHV(cameraPovH, cameraPovV);
		dormProcessCameraTacticsManager.SetCameraActive(isActive: true);
	}

	public bool IsAutoPlay()
	{
		return true;
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		for (int num = m_Handlers.Count - 1; num >= 0; num--)
		{
			m_Handlers.get_Item(num).Dispose();
			m_Handlers.RemoveAt(num);
		}
		m_Handlers.Clear();
		if (m_LastController != null)
		{
			m_LastController = null;
		}
		if (controller != null)
		{
			controller.ForceDispose();
			controller = null;
		}
		if (m_DormProcessRoot != null)
		{
			UnityEngine.Object.Destroy(m_DormProcessRoot);
			m_DormProcessRoot = null;
		}
		m_StateChangedCb = null;
		DisposePlayerUnitAdapter();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		if (m_LastController != null)
		{
			m_LastController.OnUpdate(deltaTime);
			if (m_LastController.IsAllProcessComplete())
			{
				FreeStoryController(ref m_LastController);
			}
		}
		if (controller != null)
		{
			controller.OnUpdate(deltaTime);
		}
	}

	private void InitNode()
	{
		if (!m_DormProcessRoot)
		{
			m_DormProcessRoot = GameObject.Find("[DormProcessRoot]");
			if (!m_DormProcessRoot)
			{
				m_DormProcessRoot = new GameObject("[DormProcessRoot]");
			}
			m_DormProcessCameraRoot = GameObject.Find("[DormProcessCameraRoot]");
			if (!m_DormProcessCameraRoot)
			{
				m_DormProcessCameraRoot = new GameObject("[DormProcessCameraRoot]");
				m_DormProcessCameraRoot.transform.SetParent(m_DormProcessRoot.transform);
				DormProcessCamera = Camera.main;
			}
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(m_DormProcessRoot);
			}
		}
	}

	private void FreeStoryController(ref DormProcessController controller)
	{
		if (controller != null)
		{
			ClassManager.Free(controller);
			controller = null;
		}
	}

	public void OnStoryRealEnd(DormProcessController controller)
	{
		if (controller == null)
		{
			return;
		}
		FreeStoryController(ref m_LastController);
		if (this.controller != controller)
		{
			FreeStoryController(ref controller);
			return;
		}
		m_LastController = controller;
		this.controller = null;
		DormProcessDynaParam nextCachedPlayParam = GetNextCachedPlayParam();
		if (nextCachedPlayParam != null)
		{
			PlayStory(nextCachedPlayParam.StoryId, nextCachedPlayParam);
		}
		else if (m_LastController.IsAllProcessComplete())
		{
			FreeStoryController(ref m_LastController);
		}
	}

	private DormProcessDynaParam GetNextCachedPlayParam()
	{
		if (m_CachedPlayList.Count > 0)
		{
			return m_CachedPlayList.Dequeue();
		}
		return null;
	}

	public void DisposePlayerUnitAdapter()
	{
	}

	[BlackList]
	public static void StoryOnPlayFragment()
	{
	}

	[BlackList]
	public static void StoryOnSkipChanged(bool canSkip)
	{
	}

	[BlackList]
	public static void StoryCheckAuto()
	{
	}

	[BlackList]
	public static void StorySetMovieObjParent(Transform movie)
	{
	}

	public void PlayStory(int storyId, DormProcessDynaParam dynaParam)
	{
		if (IsPlaying)
		{
			m_CachedPlayList.Enqueue(dynaParam);
		}
		if (CheckCanPlayStory(dynaParam) && controller == null)
		{
			FreeStoryController(ref m_LastController);
			controller = ClassManager.Get<DormProcessController>();
			controller.SetDynaParam(dynaParam);
			controller.Play();
		}
	}

	private bool CheckCanPlayStory(DormProcessDynaParam dynaParam)
	{
		if (controller == null)
		{
			return true;
		}
		if (controller.storyId == dynaParam.StoryId)
		{
			ClassManager.Free(dynaParam);
			return false;
		}
		return false;
	}

	public int OnGetCurFragIndex()
	{
		if (controller == null)
		{
			return 0;
		}
		return controller.OnGetCurFragId();
	}

	public void StoryOpenFragId(int storyId, int fragId)
	{
		if (fragId <= 0 || StoryId != storyId)
		{
			DormProcessLog.LogError($"change dorm process is had error: fragIndex = {fragId}, StoryId = {StoryId}, storyId = {storyId}");
		}
		else
		{
			AzurWorld.DormProcessMgr.Section?.PlayWithFragmentID(fragId);
		}
	}

	public bool Stop()
	{
		if (controller != null)
		{
			controller.Stop();
			return true;
		}
		return false;
	}

	public void AddStoryStateChangedCb(Action<EDormProcessState> callback)
	{
		m_StateChangedCb = (Action<EDormProcessState>)Delegate.Remove(m_StateChangedCb, callback);
		m_StateChangedCb = (Action<EDormProcessState>)Delegate.Combine(m_StateChangedCb, callback);
	}

	public void RemoveStoryStateChangedCb(Action<EDormProcessState> callback)
	{
		m_StateChangedCb = (Action<EDormProcessState>)Delegate.Remove(m_StateChangedCb, callback);
	}

	public void DoStoryStateChanged(EDormProcessState state)
	{
		m_StateChangedCb?.Invoke(state);
	}

	[BlackList]
	public void ClearPlayedFrag()
	{
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("DormProcessManager.OnUpdate", Macro.EWorldDegradeSlot.DormProcessManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
