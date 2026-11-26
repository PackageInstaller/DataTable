using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.CrashedAirship;

public class CrashedAirship : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private PlayableUnit m_PlayableUnit;

	private CrashedAirshipCfgData m_InitData;

	private PlayableObjectBase m_StartObj;

	private List<PlayableObjectBase> m_ClueObjs = new List<PlayableObjectBase>();

	private int m_ClueFlags;

	private readonly HashSet<int> m_ClueInteractCache = new HashSet<int>();

	private float m_InteractTimer;

	private bool m_InteractTimerActive;

	public ECrashedAirshipState CurState { get; private set; }

	public int StartClueCount { get; private set; }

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

	public void Init(CrashedAirshipCfgData initData)
	{
		if (m_PlayableUnit?.node == null)
		{
			MJLog.LogError("【坠毁飞空艇】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		InitStartObj(m_PlayableUnit);
		InitClueObjs(m_PlayableUnit);
		SetState(ECrashedAirshipState.Idle);
		m_InitData.onInit?.Invoke();
	}

	public void Start()
	{
		if (CurState == ECrashedAirshipState.Idle)
		{
			MoveToStart();
			RegisterScanEvent();
			SetState(ECrashedAirshipState.Playing);
			LoadClueArchive();
			m_InitData.onStart?.Invoke();
		}
	}

	public void OnInvestigateClue()
	{
		if (CurState == ECrashedAirshipState.Playing)
		{
			RecordClueArchive();
			if (CountBits(m_ClueFlags) >= m_InitData.clueCount)
			{
				Finish();
			}
		}
	}

	private void InvestigateClue(int entityId)
	{
		if (CurState == ECrashedAirshipState.Playing && GetClueIndex(entityId, out var index))
		{
			int num = 1 << index;
			if ((m_ClueFlags & num) == 0)
			{
				m_ClueFlags |= num;
				CountBits(m_ClueFlags);
				m_InitData.onInvestigate?.Invoke(m_ClueObjs.get_Item(index).id);
			}
		}
	}

	private bool GetClueIndex(int entityId, out int index)
	{
		for (int i = 0; i < m_ClueObjs.Count; i++)
		{
			if (m_ClueObjs.get_Item(i).TryGetWorldEntity(out var entityHandle) && entityHandle != null && entityHandle.entity?.data?.entityId == entityId)
			{
				index = i;
				return true;
			}
		}
		index = -1;
		return false;
	}

	private void Finish()
	{
		if (CurState == ECrashedAirshipState.Playing)
		{
			SetState(ECrashedAirshipState.Finished);
			m_InitData.onFinish?.Invoke();
		}
	}

	public void Reset()
	{
		UnregisterScanEvent();
		ClearClueInteracts();
		m_ClueFlags = 0;
		m_InitData.onStop?.Invoke();
		SetState(ECrashedAirshipState.None);
	}

	private void SetState(ECrashedAirshipState nextState)
	{
		if (nextState != CurState)
		{
			CurState = nextState;
		}
	}

	private void InitStartObj(PlayableUnit unit)
	{
		string tagStart = m_InitData.tagStart;
		unit.TryGetFirstPlayableObject(tagStart, out m_StartObj);
		if (m_StartObj == null)
		{
			MJLog.LogError("【坠毁飞空艇】初始化找不到起点,请检查配置,tag:{0}", tagStart, ELogModule.Playable);
		}
	}

	private void MoveToStart()
	{
		if (m_StartObj != null)
		{
			StoreManager.GetStore<PlayableStore>().SendPlayableResetPosition(m_PlayableUnit.id, m_StartObj.id);
		}
		else
		{
			MJLog.LogError("【坠毁飞空艇】移动到起始点 找不到起点对象", ELogModule.Playable);
		}
	}

	private void InitClueObjs(PlayableUnit unit)
	{
		m_ClueObjs.Clear();
		m_ClueFlags = 0;
		StartClueCount = 0;
		string tagClue = m_InitData.tagClue;
		if (string.IsNullOrEmpty(tagClue))
		{
			return;
		}
		unit.TryGetPlayableObjects(tagClue, ref m_ClueObjs);
		if (m_ClueObjs.Count != 0)
		{
			m_ClueObjs.Sort((PlayableObjectBase a, PlayableObjectBase b) => a.id.CompareTo(b.id));
			_ = m_ClueObjs.Count;
			_ = 32;
		}
	}

	private void LoadClueArchive()
	{
		string archiveName = m_InitData.archiveName;
		if (!string.IsNullOrEmpty(archiveName) && m_PlayableUnit.GetComponent<PlayableArchiveController>()?.GetArchiveInfo(archiveName) is CrashedAirshipArchiveInfo { clueFlags: not 0 } crashedAirshipArchiveInfo)
		{
			m_ClueFlags = crashedAirshipArchiveInfo.clueFlags;
			int num = (StartClueCount = CountBits(m_ClueFlags));
			if (num >= m_InitData.clueCount)
			{
				Finish();
			}
		}
	}

	private void RecordClueArchive()
	{
		string archiveName = m_InitData.archiveName;
		if (!string.IsNullOrEmpty(archiveName) && m_PlayableUnit.GetComponent<PlayableArchiveController>()?.GetArchiveContributor(archiveName) is CrashedAirshipArchiveContributor crashedAirshipArchiveContributor)
		{
			crashedAirshipArchiveContributor.pendingClueFlags = m_ClueFlags;
			crashedAirshipArchiveContributor.RecordArchive();
		}
	}

	private static int CountBits(int value)
	{
		int num = 0;
		while (value != 0)
		{
			num += value & 1;
			value >>= 1;
		}
		return num;
	}

	private void RegisterScanEvent()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnPuzzleScanFiltered, OnScanComplete);
	}

	private void UnregisterScanEvent()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnPuzzleScanFiltered, OnScanComplete);
	}

	private void OnScanComplete(EWorldEvent id, VarList args)
	{
		if (CurState != ECrashedAirshipState.Playing || !(args.GetObject(0) is List<ScanManager.FScanElement> { Count: not 0 } list))
		{
			return;
		}
		ClearClueInteracts();
		foreach (ScanManager.FScanElement item in list)
		{
			int entityId = item.entityId;
			if (GetClueIndex(entityId, out var index) && (m_ClueFlags & (1 << index)) == 0 && m_ClueObjs.get_Item(index).TryGetWorldEntity(out var entityHandle) && entityHandle.IsValid())
			{
				AddClueInteract(entityHandle, entityId);
				AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, m_InitData.interactDuration, m_InitData.screenUiTipId);
			}
		}
		if (m_ClueInteractCache.Count > 0)
		{
			m_InteractTimer = m_InitData.interactDuration;
			m_InteractTimerActive = true;
		}
	}

	private void AddClueInteract(EntityHandle entityHandle, int entityId)
	{
		if (m_ClueInteractCache.Contains(entityId))
		{
			return;
		}
		Transform transform = entityHandle.entity?.transform?.GetRawTransform();
		if (!transform)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(gameObject, m_InitData.interactId, entityHandle);
		if (worldInteractObject == null)
		{
			return;
		}
		WorldInteractData data = worldInteractObject.GetData();
		if (data != null)
		{
			if (!string.IsNullOrEmpty(m_InitData.btnName))
			{
				data.SetCustomBtnName(m_InitData.btnName);
			}
			worldInteractObject.SetInteractionAction(() =>
			{
				OnClueInteract(entityId);
			});
		}
		m_ClueInteractCache.Add(entityId);
	}

	private void OnClueInteract(int entityId)
	{
		RemoveClueInteract(entityId);
		AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityId);
		InvestigateClue(entityId);
	}

	private void RemoveClueInteract(int entityId)
	{
		if (m_ClueInteractCache.Remove(entityId))
		{
			GameObject clueGameObject = GetClueGameObject(entityId);
			if ((bool)clueGameObject)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(clueGameObject, m_InitData.interactId);
			}
			if (m_ClueInteractCache.Count == 0)
			{
				m_InteractTimerActive = false;
			}
		}
	}

	private void ClearClueInteracts()
	{
		foreach (int item in m_ClueInteractCache)
		{
			GameObject clueGameObject = GetClueGameObject(item);
			if ((bool)clueGameObject)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(clueGameObject, m_InitData.interactId);
			}
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(item);
		}
		m_ClueInteractCache.Clear();
		m_InteractTimerActive = false;
	}

	private GameObject GetClueGameObject(int entityId)
	{
		if (!GetClueIndex(entityId, out var index))
		{
			return null;
		}
		if (index < 0 || index >= m_ClueObjs.Count)
		{
			return null;
		}
		if (!m_ClueObjs.get_Item(index).TryGetWorldEntity(out var entityHandle) || !entityHandle.IsValid())
		{
			return null;
		}
		return entityHandle.entity?.transform?.GetRawTransform()?.gameObject;
	}

	public void OnReset()
	{
		Reset();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		Start();
	}

	public void OnPlayableStop()
	{
		Reset();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_InteractTimerActive)
		{
			m_InteractTimer -= deltaTime;
			if (m_InteractTimer <= 0f)
			{
				ClearClueInteracts();
			}
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}
}
