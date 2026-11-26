using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.UI.ShatteredPlatform;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatform : IUpdatablePlayableModule, IPlayableModule, IClass, ISpTargetSelectable
{
	private Dictionary<int, PlayableObjectSpawner> m_PlayableObjPieceDic = new Dictionary<int, PlayableObjectSpawner>();

	private List<PlayableObjectBase> m_PlayableObjPieces = new List<PlayableObjectBase>();

	private Dictionary<int, int> m_PlayableObjIndices = new Dictionary<int, int>();

	private List<Transform> m_PlayableObjPiecesTrans = new List<Transform>();

	private readonly TargetStateTracker m_TargetStateTracker = new TargetStateTracker();

	private readonly ShatteredPlatformAnimControl m_SpAnimControl = new ShatteredPlatformAnimControl();

	private ShatteredPlatformCameraControl m_CameraControl;

	private ShatteredPlatformCfgData m_InitData;

	private PlayableUnitAdapter m_UnitAdapter;

	private Transform m_MainObjTransform;

	private PlayableObjectBase m_MainObj;

	private WorldInteractObject m_Interact;

	private bool m_InteractEnable;

	private PageShatteredPlatformOptions m_Options;

	private PlayableUnit m_PlayableUnit;

	public ESpState CurState { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool isUnique => false;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void Init(ShatteredPlatformCfgData initData)
	{
		m_InitData = initData;
		m_InteractEnable = true;
		SetState(ESpState.Init);
		InitObj();
	}

	public void Start()
	{
		OnStart();
	}

	private void OnStart()
	{
		if (CurState == ESpState.Idle && CheckObjTransValid())
		{
			CheckCurHero(m_InitData.midiHeroId, OnHeroReady);
		}
	}

	private void DisposeUnitAdapter()
	{
		if (m_UnitAdapter != null)
		{
			m_UnitAdapter.Dispose();
			m_UnitAdapter = null;
		}
		PlayerUnitAdapter playerUnitAdapter = AzurWorld.playerMgr?.myPlayerUnitAdapter;
		if (playerUnitAdapter != null)
		{
			playerUnitAdapter.pause = false;
			playerUnitAdapter.ResumePlayerUnit(null, isForce: false);
		}
	}

	private void OnStop()
	{
		ResetHeroCamera();
		DisposeUnitAdapter();
		CloseUI();
		UnregisterSkillEventHandle();
		ExecChangeTriggerState(active: false);
		SetState(ESpState.None);
		m_InitData?.onStop?.Invoke();
		m_OnStopEvent?.Invoke(this, arg2: false);
	}

	private void OnSuccess()
	{
		if (m_Interact != null)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(m_MainObjTransform.gameObject, m_InitData.interactId);
			m_Interact = null;
		}
		ResetHeroCamera();
		DisposeUnitAdapter();
		CloseUI();
		UnregisterSkillEventHandle();
		m_SpAnimControl.SetFissureAnimState(m_InitData.fissureAnimExtinct);
		SetState(ESpState.Finished);
		m_InitData.onFinish?.Invoke();
	}

	private void ResetToIdle()
	{
		ExecChangeTriggerState(active: false);
		ResetHeroCamera();
		DisposeUnitAdapter();
		UnregisterSkillEventHandle();
		ResetAnim();
		CloseUI();
		SetState(ESpState.Idle);
	}

	public void SetDisabled()
	{
		if (CurState == ESpState.Disabled || CurState == ESpState.None || CurState == ESpState.Init)
		{
			return;
		}
		if (CurState == ESpState.Start)
		{
			ResetHeroCamera();
			DisposeUnitAdapter();
			CloseUI();
			UnregisterSkillEventHandle();
		}
		if (m_Interact != null)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(m_MainObjTransform.gameObject, m_InitData.interactId);
			m_Interact = null;
		}
		m_InteractEnable = false;
		foreach (int key in m_PlayableObjPieceDic.Keys)
		{
			m_SpAnimControl.SetSpAnimState(key, m_TargetStateTracker.IsTargetSelectable(key) ? m_InitData.spAnimTriggerInactiveFromShatter : m_InitData.spAnimTriggerInactiveFromMerge);
		}
		m_SpAnimControl.SetFissureAnimState(m_InitData.fissureAnimExtinct);
		SetState(ESpState.Disabled);
	}

	public void ExitDisabled()
	{
		if (CurState == ESpState.Disabled)
		{
			m_InteractEnable = true;
			ResetAnim();
			m_SpAnimControl.SetAllSpAnimState(m_InitData.spAnimRise);
			m_TargetStateTracker.Reset();
			SetState(ESpState.Idle);
		}
	}

	private void ResetAll()
	{
		SetState(ESpState.None);
		m_InitData = null;
		m_MainObj = null;
		m_MainObjTransform = null;
		m_TargetStateTracker.Reset();
		m_PlayableObjPieceDic.Clear();
		m_PlayableObjPieces.Clear();
		m_PlayableObjIndices.Clear();
		m_PlayableObjPiecesTrans.Clear();
	}

	private void SetState(ESpState nextState)
	{
		if (nextState != CurState)
		{
			CurState = nextState;
		}
	}

	private void OnHeroReady()
	{
		m_TargetStateTracker.Reset();
		InitHeroCamera();
		ShowUI();
		m_InteractEnable = true;
		m_SpAnimControl.SetFissureAnimState(m_InitData.fissureAnimConvergeEnergy);
		m_SpAnimControl.SetAllSpAnimState(m_InitData.spAnimIdle);
		SetState(ESpState.Start);
		RegisterSkillEventHandle();
		m_OnStartEvent?.Invoke(this);
	}

	private void CheckCurHero(int heroId, Action onReady)
	{
		int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
		int num = -1;
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (formationHero.Value?.createData != null && formationHero.Value.createData.heroConfigId != 0 && heroId == formationHero.Value.createData.heroConfigId)
			{
				num = formationHero.Key;
			}
		}
		if (num != -1)
		{
			if (num != formationMainControlIndex)
			{
				AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(num, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Playable);
			}
			onReady?.Invoke();
		}
	}

	private void UnregisterSkillEventHandle()
	{
		ExternalManager.RemoveEvent(EExternalEventType.BoardCastElement, OnBoardCastElement);
	}

	private void RegisterSkillEventHandle()
	{
		ExternalManager.AddEvent(EExternalEventType.BoardCastElement, OnBoardCastElement);
	}

	private void OnBoardCastElement(BaseEventArgs obj)
	{
		if (!(obj is CommonIntEventArgs e) || e.intArg != m_InitData.shootSkill)
		{
			return;
		}
		int entityId = e.entityId;
		foreach (PlayableObjectSpawner value in m_PlayableObjPieceDic.Values)
		{
			if (value.TryGetWorldEntity(out var entityHandle) && entityId == entityHandle.entity.data.entityId)
			{
				OnTargetShoot(value.id);
				break;
			}
		}
	}

	private void OnTargetShoot(int pobjId)
	{
		TargetStateTracker.ShotResult shotResult = m_TargetStateTracker.OnTargetShot(pobjId, m_InitData.targetSequence, m_InitData.maxTargetCount);
		if (shotResult.restoredFail >= 0 && m_PlayableObjIndices.TryGetValue(shotResult.restoredFail, out var value))
		{
			m_SpAnimControl.SetSpAnimState(shotResult.restoredFail, m_InitData.spAnimShatter);
			m_CameraControl.OnTargetRestore(value);
		}
		if (shotResult.isSuccess && m_TargetStateTracker.SuccessCount >= m_InitData.targetSequence.Count)
		{
			m_SpAnimControl.SetSpAnimState(pobjId, m_InitData.spAnimMerge);
			OnSuccess();
			return;
		}
		m_SpAnimControl.SetSpAnimState(pobjId, m_InitData.spAnimMerge);
		if (m_PlayableObjIndices.TryGetValue(pobjId, out var value2))
		{
			m_CameraControl.OnTargetShoot(value2);
		}
	}

	public bool IsTargetSelectable(int targetIndex)
	{
		int id = m_PlayableObjPieceDic.get_Item(targetIndex).id;
		return m_TargetStateTracker.IsTargetSelectable(id);
	}

	private void InitObj()
	{
		if (CurState == ESpState.Init)
		{
			if (m_PlayableUnit?.node == null)
			{
				MJLog.LogError("【碎石平台】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			}
			else if (InitMainObj(m_PlayableUnit) && InitPieceObjs(m_PlayableUnit))
			{
				InitAnimControl();
				SetState(ESpState.Idle);
			}
		}
	}

	private bool CheckObjTransValid()
	{
		m_PlayableObjPiecesTrans.Clear();
		foreach (PlayableObjectBase playableObjPiece in m_PlayableObjPieces)
		{
			if (!(playableObjPiece is PlayableObjectSpawner playableObject))
			{
				return false;
			}
			if (!playableObject.TryGetWorldEntity(out var entityHandle))
			{
				return false;
			}
			Transform transform = entityHandle.GetEntity<WorldEntity>()?.GetTransform();
			if (!transform)
			{
				return false;
			}
			m_PlayableObjPiecesTrans.Add(transform);
		}
		return true;
	}

	private bool InitPieceObjs(PlayableUnit unit)
	{
		m_PlayableObjPieceDic.Clear();
		m_PlayableObjPiecesTrans.Clear();
		m_PlayableObjIndices.Clear();
		string spTag = m_InitData.spTag;
		unit.TryGetPlayableObjects(spTag, ref m_PlayableObjPieces);
		if (m_PlayableObjPieces.Count == 0 || m_PlayableObjPieces.Count < m_InitData.targetSequence.Count)
		{
			MJLog.LogError("【碎石平台】初始化失败,平台子对象未配置或配置数量不足 检查tag为target的物体", ELogModule.Playable);
			return false;
		}
		for (int i = 0; i < m_PlayableObjPieces.Count; i++)
		{
			if (!(m_PlayableObjPieces.get_Item(i) is PlayableObjectSpawner playableObjectSpawner))
			{
				return false;
			}
			m_PlayableObjPieceDic.Add(playableObjectSpawner.id, playableObjectSpawner);
			m_PlayableObjIndices.Add(playableObjectSpawner.id, i);
			playableObjectSpawner.RegisterInstanceCreateCallback(OnPieceInstanceCreated);
		}
		return true;
	}

	private void OnPieceInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (!(comp is WorldUnitInstanceComponent { belongObject: var belongObject }))
		{
			return;
		}
		int num = belongObject?.id ?? 0;
		if (m_PlayableObjPieceDic.ContainsKey(num))
		{
			string stateName = m_InitData.spAnimIdle;
			if (CurState == ESpState.Disabled)
			{
				stateName = m_InitData.spAnimTriggerInactiveFromMerge;
			}
			else if (!m_TargetStateTracker.IsTargetSelectable(num))
			{
				stateName = m_InitData.spAnimMerge;
			}
			SetSpAnimState(stateName, num);
		}
	}

	private bool InitMainObj(PlayableUnit unit)
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in unit.playableObjectDic)
		{
			PlayableObjectBase value = item.Value;
			string fissureTag = m_InitData.fissureTag;
			if (value.tag == fissureTag)
			{
				m_MainObj = value;
				m_MainObj.RegisterInstanceCreateCallback(OnMainObjInstanceCreated, invokeCallbackIfCreated: true);
				break;
			}
		}
		return true;
	}

	private void OnMainObjInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (!(comp is WorldUnitInstanceComponent worldUnitInstanceComponent))
		{
			return;
		}
		m_MainObjTransform = worldUnitInstanceComponent.entity?.GetTransform();
		if (!m_MainObjTransform)
		{
			MJLog.LogError("【碎石平台】初始化中发现,找不到目标平台,请检查配置,子对象id:{0}", comp.belongObject.id, ELogModule.Playable);
		}
		else
		{
			ShatteredPlatformTrigger component = m_MainObjTransform.GetComponent<ShatteredPlatformTrigger>();
			if (!component)
			{
				MJLog.LogError("【碎石平台】初始化中发现,目标平台找不到触发器配置: ShatteredPlatformTrigger,请检查配置,子对象id:{0}", comp.belongObject.id, ELogModule.Playable);
			}
			else
			{
				component.onActive = OnTriggerStateChange;
			}
		}
		InitFissureController();
	}

	private void InitAnimControl()
	{
		m_SpAnimControl.Init(m_PlayableObjPieceDic);
	}

	private void SetSpAnimState(string stateName, int objId)
	{
		if (m_PlayableObjPieceDic.ContainsKey(objId))
		{
			m_SpAnimControl.SetSpAnimState(objId, stateName);
		}
	}

	private void InitFissureController()
	{
		if (!m_MainObjTransform)
		{
			return;
		}
		ShatteredPlatformTrigger component = m_MainObjTransform.GetComponent<ShatteredPlatformTrigger>();
		if ((bool)component && (bool)component.controller)
		{
			m_SpAnimControl.InitFissureController(component.controller);
			string fissureAnimState = m_InitData.fissureAnimLowEnergy;
			if (CurState == ESpState.Finished || CurState == ESpState.Disabled)
			{
				fissureAnimState = m_InitData.fissureAnimExtinct;
			}
			m_SpAnimControl.SetFissureAnimState(fissureAnimState);
		}
	}

	private void ResetAnim()
	{
		if (m_InitData != null)
		{
			m_SpAnimControl.SetFissureAnimState((m_Interact != null) ? m_InitData.fissureAnimHighEnergy : m_InitData.fissureAnimLowEnergy);
			m_SpAnimControl.SetAllSpAnimState(m_InitData.spAnimIdle);
		}
	}

	private void OnTriggerStateChange(bool active)
	{
		if (CurState == ESpState.Idle)
		{
			ExecChangeTriggerState(active);
		}
	}

	private void ExecChangeTriggerState(bool active)
	{
		if (m_MainObj == null || !m_InteractEnable)
		{
			return;
		}
		ESpState curState = CurState;
		if (curState == ESpState.Finished || curState == ESpState.None || curState == ESpState.Disabled)
		{
			return;
		}
		m_InitData.onTriggerStateChange?.Invoke(active);
		if (!m_MainObj.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		if (active)
		{
			if (m_Interact == null)
			{
				m_Interact = AzurWorld.InteractMgr.AddMonoInteractByConfigId(m_MainObjTransform.gameObject, m_InitData.interactId, entityHandle);
				m_Interact.SetInteractionAction(Start);
				m_SpAnimControl.SetFissureAnimState(m_InitData.fissureAnimHighEnergy);
			}
		}
		else if (m_Interact != null)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(m_MainObjTransform.gameObject, m_InitData.interactId);
			m_Interact = null;
			m_SpAnimControl.SetFissureAnimState(m_InitData.fissureAnimLowEnergy);
		}
	}

	private void InitHeroCamera()
	{
		if (m_CameraControl == null)
		{
			m_CameraControl = new ShatteredPlatformCameraControl();
		}
		m_CameraControl.Init(m_PlayableObjPiecesTrans, m_PlayableObjPieces, m_InitData.aimSkill, m_InitData.shootSkill, m_InitData.shootCameraOffset);
		m_CameraControl.RegisterEvent(OnTargetChange);
	}

	private void OnTargetChange(int index)
	{
		m_Options.onTargetChange?.Invoke(index);
	}

	private void ResetHeroCamera()
	{
		m_CameraControl?.Reset();
	}

	private void CloseUI()
	{
		UIManager.Close<PageShatteredPlatform>();
	}

	private void ShowUI()
	{
		m_Options = new PageShatteredPlatformOptions
		{
			targetSelectable = this,
			shootTargets = m_PlayableObjPiecesTrans,
			onAttackClick = OnAttackClick,
			onShortcutTargetChange = OnShortcutTargetChange,
			onQuit = OnQuitGame
		};
		UIManager.Open<PageShatteredPlatform>(m_Options);
	}

	private void OnQuitGame()
	{
		ResetToIdle();
	}

	private void OnShortcutTargetChange(int index)
	{
		m_CameraControl.SetTargetDirectly(index);
	}

	private void OnAttackClick()
	{
		m_CameraControl.ExecuteShoot();
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
		OnStop();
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
		if (CurState == ESpState.Start)
		{
			m_CameraControl?.HeroCameraUpdate(deltaTime);
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}
}
