using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.BRG;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemController : MonoBehaviour, IItemCtrl, IItemVisible, IWorldInstance
{
	public List<MonoBehaviour> m_BehaviourList = new List<MonoBehaviour>();

	private List<IItemCtrl> m_CtrlList = new List<IItemCtrl>();

	private List<IItemUpdate> m_UpdateList = new List<IItemUpdate>();

	private List<IItemBeforeUpdate> m_BeforeUpdateList = new List<IItemBeforeUpdate>();

	private List<IItemPlayer> m_PlayerList = new List<IItemPlayer>();

	private bool m_IsNeedFrameUpdate;

	private Dictionary<EAOILevel, int> m_AOILevel2UpdateFrameCountDict = new Dictionary<EAOILevel, int>();

	private int m_UpdateFrameCount;

	private int m_PassFrameCount;

	private float m_PassFrameTime;

	private Dictionary<string, IItemPlayer> m_ItemPlayerDict = new Dictionary<string, IItemPlayer>();

	public List<GameObject> m_InitShowGameObjectList = new List<GameObject>();

	public List<GameObject> m_InitHideGameObjectList = new List<GameObject>();

	public List<WorldItemBindPoint> m_BindPointList = new List<WorldItemBindPoint>();

	public List<GameObject> m_InitActiveGameObjectList = new List<GameObject>();

	public Dictionary<int, List<WorldItemStepStateInfo>> m_WorldItemStepStateControllerDict = new Dictionary<int, List<WorldItemStepStateInfo>>();

	public List<WorldItemStepStateInfo> m_WorldItemStepStateControllerList = new List<WorldItemStepStateInfo>();

	public List<WorldItemAssetLoad> m_WorldItemAssetLoadList = new List<WorldItemAssetLoad>();

	public List<BreakItemRenderer> m_BreakItemRendererList = new List<BreakItemRenderer>();

	public IModel m_ModelCtrl;

	public List<Animator> m_AnimatorList = new List<Animator>();

	private List<float> m_AnimatorSpeedList = new List<float>();

	private List<Renderer> m_RendererList = new List<Renderer>();

	private Dictionary<GameObject, int> m_RendererLayerDict = new Dictionary<GameObject, int>();

	private int m_DefaultLayer;

	public List<WorldItemStateInfo> m_WorldItemStateInfoList = new List<WorldItemStateInfo>();

	private Dictionary<ECommonUnitStateType, WorldItemStateInfo> m_StateInfoDict = new Dictionary<ECommonUnitStateType, WorldItemStateInfo>();

	private Dictionary<string, Transform> m_OffsetTargetDict = new Dictionary<string, Transform>();

	public List<Transform> m_OffsetTargetList = new List<Transform>();

	private List<uint> m_DynamicLoadModelIdList = new List<uint>();

	private List<EffectPool.EffectHandleRef> m_DynamicLoadEffectList = new List<EffectPool.EffectHandleRef>();

	private bool m_IsSwitchingState;

	private WorldItemStateInfo m_CurrentStateInfo;

	public bool HasWorldItemStepStateController => m_WorldItemStepStateControllerList.Count > 0;

	public bool HasWorldItemServerStepStateController => m_WorldItemStepStateControllerDict.Count > 0;

	public void RefreshAOILevel(EAOILevel aoiLevel)
	{
		for (int i = 0; i < m_AnimatorList.Count; i++)
		{
			Animator animator = m_AnimatorList.get_Item(i);
			if ((bool)animator)
			{
				animator.cullingMode = ((!AOIHelper.IsNearByPlayer(aoiLevel)) ? AnimatorCullingMode.CullCompletely : AnimatorCullingMode.AlwaysAnimate);
			}
		}
		if (m_AOILevel2UpdateFrameCountDict.TryGetValue(aoiLevel, out var value))
		{
			m_UpdateFrameCount = value;
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_CtrlList.Count; i++)
		{
			m_CtrlList.get_Item(i).Reset();
		}
		for (int j = 0; j < m_InitShowGameObjectList.Count; j++)
		{
			if (!(m_InitShowGameObjectList.get_Item(j) == null))
			{
				m_InitShowGameObjectList.get_Item(j).SetActive(value: true);
			}
		}
		for (int k = 0; k < m_InitHideGameObjectList.Count; k++)
		{
			if (!(m_InitHideGameObjectList.get_Item(k) == null))
			{
				m_InitHideGameObjectList.get_Item(k).SetActive(value: false);
			}
		}
		for (int l = 0; l < m_InitActiveGameObjectList.Count; l++)
		{
			if (!(m_InitActiveGameObjectList.get_Item(l) == null))
			{
				m_InitActiveGameObjectList.get_Item(l).SetActive(value: false);
			}
		}
		for (int m = 0; m < m_BindPointList.Count; m++)
		{
			if ((bool)m_BindPointList.get_Item(m))
			{
				m_BindPointList.get_Item(m).DetachAll();
			}
		}
		for (int n = 0; n < m_DynamicLoadEffectList.Count; n++)
		{
			EffectManager.FreeEffectHandleRef(m_DynamicLoadEffectList.get_Item(n), -1);
		}
		for (int num = 0; num < m_DynamicLoadModelIdList.Count; num++)
		{
			if (m_DynamicLoadModelIdList.get_Item(num) != 0)
			{
				PrefabManager.Instance.Destroy(m_DynamicLoadModelIdList.get_Item(num));
			}
		}
		for (int num2 = 0; num2 < m_WorldItemAssetLoadList.Count; num2++)
		{
			if (!(m_WorldItemAssetLoadList.get_Item(num2) == null))
			{
				m_WorldItemAssetLoadList.get_Item(num2).Reset();
			}
		}
		RestoreRendererLayers();
		m_WorldItemAssetLoadList.Clear();
		m_DynamicLoadModelIdList.Clear();
		m_DynamicLoadEffectList.Clear();
		m_RendererList.Clear();
		m_StateInfoDict.Clear();
		m_CurrentStateInfo = null;
		m_IsSwitchingState = false;
		m_OffsetTargetDict.Clear();
	}

	public void Init()
	{
		if (m_ModelCtrl == null)
		{
			m_ModelCtrl = gameObject.GetComponent<IModel>();
		}
		m_RendererList.Clear();
		m_ModelCtrl?.Gets(ref m_RendererList);
		RecordRendererLayers();
		m_CtrlList.Clear();
		m_PlayerList.Clear();
		m_UpdateList.Clear();
		m_BeforeUpdateList.Clear();
		m_ItemPlayerDict.Clear();
		m_AOILevel2UpdateFrameCountDict.Clear();
		m_IsNeedFrameUpdate = false;
		m_PassFrameCount = 0;
		m_PassFrameTime = 0f;
		m_UpdateFrameCount = 0;
		for (int i = 0; i < m_BehaviourList.Count; i++)
		{
			MonoBehaviour monoBehaviour = m_BehaviourList.get_Item(i);
			if (monoBehaviour is IItemUpdate item)
			{
				m_UpdateList.Add(item);
			}
			if (monoBehaviour is IItemBeforeUpdate item2)
			{
				m_BeforeUpdateList.Add(item2);
			}
			if (monoBehaviour is IItemCtrl itemCtrl)
			{
				m_CtrlList.Add(itemCtrl);
				itemCtrl.Init();
			}
			if (!(monoBehaviour is IItemPlayer itemPlayer))
			{
				continue;
			}
			m_PlayerList.Add(itemPlayer);
			if (m_ItemPlayerDict.ContainsKey(itemPlayer.GetPlayerName()))
			{
				MJLog.LogError("物件{0}有重复的PlayName {1}", gameObject.name, itemPlayer.GetPlayerName(), ELogModule.WorldItem);
				continue;
			}
			m_ItemPlayerDict.set_Item(itemPlayer.GetPlayerName(), itemPlayer);
			if (itemPlayer is WorldItemRotateBehavior || itemPlayer is WorldItemDisplaceBehavior)
			{
				m_IsNeedFrameUpdate = true;
			}
		}
		m_AOILevel2UpdateFrameCountDict.set_Item(EAOILevel.Level_0, 0);
		m_AOILevel2UpdateFrameCountDict.set_Item(EAOILevel.Level_0_1, Random.Range(1, 4));
		m_AOILevel2UpdateFrameCountDict.set_Item(EAOILevel.Level_0_2, Random.Range(5, 10));
		m_AOILevel2UpdateFrameCountDict.set_Item(EAOILevel.Level_1, Random.Range(11, 15));
		m_AOILevel2UpdateFrameCountDict.set_Item(EAOILevel.Level_2, Random.Range(16, 20));
		foreach (WorldItemStateInfo worldItemStateInfo in m_WorldItemStateInfoList)
		{
			m_StateInfoDict.Add(worldItemStateInfo.StateType, worldItemStateInfo);
		}
		foreach (WorldItemStepStateInfo worldItemStepStateController in m_WorldItemStepStateControllerList)
		{
			if (worldItemStepStateController.stepStateType != WorldItemStepStateType.ClientState)
			{
				if (!m_WorldItemStepStateControllerDict.TryGetValue(worldItemStepStateController.step, out var value))
				{
					value = new List<WorldItemStepStateInfo>();
					m_WorldItemStepStateControllerDict.set_Item(worldItemStepStateController.step, value);
				}
				value.Add(worldItemStepStateController);
			}
		}
		m_CurrentStateInfo = null;
		m_IsSwitchingState = false;
		m_OffsetTargetDict.Clear();
	}

	public void Show()
	{
		HandleWorldItemAssetVisible(active: true);
		RestoreRendererLayers();
	}

	public void Hide()
	{
		HandleWorldItemAssetVisible(active: false);
		HideRendererLayers();
	}

	private void RecordRendererLayers()
	{
		m_DefaultLayer = base.gameObject.layer;
		m_RendererLayerDict.Clear();
		for (int i = 0; i < m_RendererList.Count; i++)
		{
			GameObject gameObject = m_RendererList.get_Item(i).gameObject;
			m_RendererLayerDict.set_Item(gameObject, gameObject.layer);
		}
	}

	private void HideRendererLayers()
	{
		for (int i = 0; i < m_RendererList.Count; i++)
		{
			m_RendererList.get_Item(i).gameObject.layer = 13;
		}
	}

	private void RestoreRendererLayers()
	{
		for (int i = 0; i < m_RendererList.Count; i++)
		{
			if (!(m_RendererList.get_Item(i) == null))
			{
				GameObject gameObject = m_RendererList.get_Item(i).gameObject;
				gameObject.layer = m_RendererLayerDict.GetValueOrDefault(gameObject, m_DefaultLayer);
			}
		}
	}

	private void HandleWorldItemAssetVisible(bool active)
	{
		if (m_WorldItemAssetLoadList.Count == 0)
		{
			return;
		}
		foreach (WorldItemAssetLoad worldItemAssetLoad in m_WorldItemAssetLoadList)
		{
			if (active)
			{
				worldItemAssetLoad.DynamicCreate();
			}
			else
			{
				worldItemAssetLoad.Reset();
			}
		}
	}

	public void Pause()
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			m_PlayerList.get_Item(i).Pause();
		}
	}

	public void Resume()
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			m_PlayerList.get_Item(i).Resume();
		}
	}

	public void Play(string stateName)
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			m_PlayerList.get_Item(i).Play(stateName);
		}
	}

	public void Stop(string stateName)
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			m_PlayerList.get_Item(i).Stop(stateName);
		}
	}

	public void StopAll()
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			m_PlayerList.get_Item(i).StopAll();
		}
	}

	public void Play(string playerName, string stateName)
	{
		GetItemPlayer(playerName)?.Play(stateName);
	}

	public void Stop(string playerName, string stateName)
	{
		GetItemPlayer(playerName)?.Stop(stateName);
	}

	public void StopAll(string playerName)
	{
		GetItemPlayer(playerName)?.StopAll();
	}

	public IItemPlayer GetItemPlayer(string playerName)
	{
		if (string.IsNullOrEmpty(playerName) && m_PlayerList.Count > 0)
		{
			return m_PlayerList.get_Item(0);
		}
		if (m_ItemPlayerDict.TryGetValue(playerName, out var value))
		{
			return value;
		}
		return null;
	}

	public void Tick(float deltaTime)
	{
		m_PassFrameCount++;
		m_PassFrameTime += deltaTime;
		if (m_IsNeedFrameUpdate || m_PassFrameCount > m_UpdateFrameCount)
		{
			for (int i = 0; i < m_UpdateList.Count; i++)
			{
				m_UpdateList.get_Item(i).Tick(m_PassFrameTime);
			}
			m_PassFrameTime = 0f;
			m_PassFrameCount = 0;
		}
	}

	public void PreTick(float deltaTime)
	{
		for (int i = 0; i < m_BeforeUpdateList.Count; i++)
		{
			m_BeforeUpdateList.get_Item(i).PreTick(deltaTime);
		}
	}

	public bool NeedBeforeUpdate()
	{
		return m_BeforeUpdateList.Count > 0;
	}

	public bool NeedUpdate()
	{
		return m_UpdateList.Count > 0;
	}

	public bool CheckUpdateDirty()
	{
		if (!NeedUpdate())
		{
			return false;
		}
		for (int i = 0; i < m_UpdateList.Count; i++)
		{
			if (m_UpdateList.get_Item(i).CheckDirty())
			{
				return true;
			}
		}
		return false;
	}

	public WorldItemBindPoint GetBindPoint(string bindPointName)
	{
		for (int i = 0; i < m_BindPointList.Count; i++)
		{
			if (m_BindPointList.get_Item(i).m_BindPointName == bindPointName)
			{
				return m_BindPointList.get_Item(i);
			}
		}
		return null;
	}

	public Transform GetOffsetTarget(int index)
	{
		if (index < 0 || index >= m_OffsetTargetList.Count)
		{
			return null;
		}
		return m_OffsetTargetList.get_Item(index);
	}

	public void ApplyInitOffsetFromExpandParams(int worldMapId, int worldId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, worldId);
		if (data.expandParams == null)
		{
			return;
		}
		for (int i = 0; i < m_OffsetTargetList.Count; i++)
		{
			Transform transform = m_OffsetTargetList.get_Item(i);
			if (!(transform == null))
			{
				string key = "init_offset_" + i;
				if (data.expandParams.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value) && TryParseVector3(value, out var result))
				{
					transform.localPosition = result;
				}
			}
		}
	}

	private static bool TryParseVector3(string value, out Vector3 result)
	{
		result = Vector3.zero;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		string[] array = value.Split(',');
		if (array.Length != 3)
		{
			return false;
		}
		if (!float.TryParse(array[0].Trim(), out result.x))
		{
			return false;
		}
		if (!float.TryParse(array[1].Trim(), out result.y))
		{
			return false;
		}
		if (!float.TryParse(array[2].Trim(), out result.z))
		{
			return false;
		}
		return true;
	}

	public void SwitchState(ECommonUnitStateType stateType, bool immediately)
	{
		if (!m_StateInfoDict.TryGetValue(stateType, out var value))
		{
			return;
		}
		WorldItemStateInfo currentStateInfo = m_CurrentStateInfo;
		m_CurrentStateInfo = value;
		m_IsSwitchingState = false;
		if (currentStateInfo != null && !immediately)
		{
			for (int i = 0; i < value.TransitionPerformInfoList.Count; i++)
			{
				WorldItemTransitionPerformInfo worldItemTransitionPerformInfo = value.TransitionPerformInfoList.get_Item(i);
				if (worldItemTransitionPerformInfo.StateType == currentStateInfo.StateType)
				{
					m_IsSwitchingState = true;
					IItemPlayer itemPlayer = worldItemTransitionPerformInfo.GetItemPlayer();
					itemPlayer?.StopAll();
					itemPlayer?.RegisterItemPlayerEvent(worldItemTransitionPerformInfo.StateName, EWorldItemPlayerEventType.PlayEnd, OnTransitionPlayerEnd);
					itemPlayer?.Play(worldItemTransitionPerformInfo.StateName);
					return;
				}
			}
		}
		if (!m_IsSwitchingState)
		{
			PlayStateInfo(m_CurrentStateInfo);
		}
	}

	public void InitStepState(WorldEntity worldEntity)
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit != null)
		{
			int step = worldUnit.GetComponent<WorldUnitStateComponent>()?.StateStep ?? 0;
			SwitchStepState(step);
		}
	}

	public void SwitchStepState(int step)
	{
		DynamicLoadSetpAsset(step);
	}

	private void DynamicLoadSetpAsset(int step)
	{
		if (!m_WorldItemStepStateControllerDict.TryGetValue(step, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			WorldItemStepStateInfo item = value.get_Item(i);
			if (item.isLoad)
			{
				continue;
			}
			switch (item.type)
			{
			case WorldItemLoadAssetType.EffectPrefab:
			{
				EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(item.assetPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effectGo, EffectPool.EffectHandleRef effectRef) =>
				{
					effectGo.transform.SetParent(item.contactPointTrans);
					effectGo.transform.position = Vector3.zero;
					effectGo.transform.rotation = Quaternion.identity;
				}, Macro.EffectIgnoreFlag.IgnoreEffectBlockWorldItem);
				m_DynamicLoadEffectList.Add(effectHandleRef);
				break;
			}
			case WorldItemLoadAssetType.ModelPrefab:
			{
				uint item2 = PrefabManager.Instance.InstantiateAsync(item.assetPath, EAssetOperationModule.Battle, OnInstantiateComplete, item.contactPointTrans);
				m_DynamicLoadModelIdList.Add(item2);
				break;
			}
			}
			item.isLoad = true;
		}
	}

	private void OnInstantiateComplete(uint instanceId, GameObject obj)
	{
	}

	private void OnTransitionPlayerEnd(EWorldItemPlayerEventType eventType, VarList varList)
	{
		if (m_IsSwitchingState)
		{
			m_IsSwitchingState = false;
			PlayStateInfo(m_CurrentStateInfo);
		}
	}

	private void PlayStateInfo(WorldItemStateInfo stateInfo)
	{
		if (stateInfo != null)
		{
			for (int i = 0; i < stateInfo.PerformInfoList.Count; i++)
			{
				WorldItemPerformInfo worldItemPerformInfo = stateInfo.PerformInfoList.get_Item(i);
				IItemPlayer itemPlayer = worldItemPerformInfo.GetItemPlayer();
				itemPlayer?.StopAll();
				itemPlayer?.Play(worldItemPerformInfo.StateName);
			}
		}
	}
}
