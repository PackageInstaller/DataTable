using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.World.WorldInteract;

public sealed class WorldInteractManager : BasePlay
{
	private Dictionary<int, WorldInteractObject> m_AllWorldInteracts;

	private HashSet<int> m_ToActiveList;

	private HashSet<int> m_ToDeactiveList;

	private List<WorldInteractObject> m_PendingReleaseInteracts;

	private List<int> m_StateChangeBuffer;

	private bool m_IsClearing;

	private int m_InteractionDispatchDepth;

	private HashSet<int> m_ActiveWorldInteracts;

	private readonly WorldInteractUIController m_UIController = new WorldInteractUIController();

	private readonly WorldInteractEntityController m_EntityController = new WorldInteractEntityController();

	private readonly WorldInteractVirtualPointController m_VirtualPointController = new WorldInteractVirtualPointController();

	private readonly WorldInteractOutlineController m_OutlineController = new WorldInteractOutlineController();

	private readonly WorldInteractTrackerController m_TrackerController = new WorldInteractTrackerController();

	private HashSet<int> forceWhiteList = new HashSet<int>();

	private PlayerInteractStatus m_lastPlayerStatus;

	public HashSet<EFsmStateType> simpleCollectActionValidState = new HashSet<EFsmStateType>();

	public HashSet<EFsmStateType> collectActionValidState = new HashSet<EFsmStateType>();

	private AzurPlayCommonDegradeItem m_degradeItem;

	public HashSet<int> ForceWhiteList => forceWhiteList;

	internal event Action<WorldInteractPresentationSnapshot> PresentationAdded;

	internal event Action<WorldInteractPresentationSnapshot> PresentationChanged;

	internal event Action<int> PresentationRemoved;

	public static IInteractModel CollectInteractModel(WorldEntity entity)
	{
		return WorldInteractOutlineController.CollectInteractModel(entity);
	}

	public void TryTrackInteraction(int sid)
	{
		m_TrackerController.TryTrackInteraction(GetWorldInteract(sid));
	}

	public bool TryTriggerButtonClick(int sid)
	{
		WorldInteractObject worldInteract = GetWorldInteract(sid);
		if (worldInteract == null || !IsInteractActive(sid) || !worldInteract.IsEnabled)
		{
			return false;
		}
		PlayerInteractStatus playerStatus = WorldInteractActionInvoker.GetPlayerStatus();
		bool isInBattle = BattleManager.IsInBattle(EntityManager.MainPlayer);
		if (worldInteract.UpdateInteract(playerStatus, isInBattle))
		{
			worldInteract.TriggerInteract(playerStatus);
		}
		if (!worldInteract.CanTrigger)
		{
			return false;
		}
		worldInteract.TriggerInteractEvt(WorldInteractActionInvoker.InteractReason.BtnClick);
		return true;
	}

	public bool TryNotifyButtonSelected(int sid)
	{
		WorldInteractObject worldInteract = GetWorldInteract(sid);
		if (worldInteract != null && IsInteractActive(sid))
		{
			return worldInteract.NotifyButtonSelected();
		}
		return false;
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_lastPlayerStatus = PlayerInteractStatus.None;
		if (m_AllWorldInteracts == null)
		{
			m_AllWorldInteracts = new Dictionary<int, WorldInteractObject>();
		}
		if (m_ActiveWorldInteracts == null)
		{
			m_ActiveWorldInteracts = new HashSet<int>();
		}
		if (m_ToActiveList == null)
		{
			m_ToActiveList = new HashSet<int>();
		}
		if (m_ToDeactiveList == null)
		{
			m_ToDeactiveList = new HashSet<int>();
		}
		if (m_PendingReleaseInteracts == null)
		{
			m_PendingReleaseInteracts = new List<WorldInteractObject>();
		}
		if (m_StateChangeBuffer == null)
		{
			m_StateChangeBuffer = new List<int>();
		}
		m_UIController.Bind(GetWorldInteract, FillAllActiveWorldInteracts);
		m_VirtualPointController.Bind(AddWorldInteract, GetWorldInteract);
		m_OutlineController.Bind(GetWorldInteract);
		m_UIController.ClearAll();
		m_UIController.RegisterEvents();
		m_OutlineController.Clear();
		m_OutlineController.RegisterEvents();
		ListenNetMsg(CSProtoIDType.CSProtoDayChanged, OnServerDayChange);
		InitCollectActionValidState();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		ClearAllInteracts();
		m_UIController.ClearAll();
		m_UIController.UnregisterEvents();
		m_OutlineController.Clear();
		m_OutlineController.UnregisterEvents();
		CancelNetMsg(CSProtoIDType.CSProtoDayChanged, OnServerDayChange);
		collectActionValidState.Clear();
		simpleCollectActionValidState.Clear();
	}

	private void InitCollectActionValidState()
	{
		string text = TDGameTable.QueryString(ConstType.COLLECT_ACTION_VALID_STATE);
		ParamReader paramReader = new ParamReader();
		paramReader.SetStr(text);
		int num = paramReader.Count();
		collectActionValidState.Clear();
		for (int i = 0; i < num; i++)
		{
			string value = paramReader.ReadString();
			if (!string.IsNullOrEmpty(value) && Enum.TryParse<EFsmStateType>(value, out var result))
			{
				collectActionValidState.Add(result);
			}
		}
		text = TDGameTable.QueryString(ConstType.SIMPLE_COLLECT_ACTION_VALID_STATE);
		paramReader.SetStr(text);
		num = paramReader.Count();
		simpleCollectActionValidState.Clear();
		for (int j = 0; j < num; j++)
		{
			string value2 = paramReader.ReadString();
			if (!string.IsNullOrEmpty(value2) && Enum.TryParse<EFsmStateType>(value2, out var result2))
			{
				simpleCollectActionValidState.Add(result2);
			}
		}
	}

	private void OnServerDayChange(int protoId, object data)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnServerDayChange);
	}

	protected override void OnUpdate(float dt)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(dt, out dt))
		{
			return;
		}
		if (m_ToDeactiveList.Count > 0)
		{
			m_StateChangeBuffer.Clear();
			m_StateChangeBuffer.AddRange(m_ToDeactiveList);
			m_ToDeactiveList.Clear();
			foreach (int item in m_StateChangeBuffer)
			{
				if (m_ActiveWorldInteracts.Remove(item) && m_AllWorldInteracts.TryGetValue(item, out var value))
				{
					value.OnDeactive();
					value.RefreshInteract();
				}
			}
		}
		PlayerInteractStatus playerStatus = WorldInteractActionInvoker.GetPlayerStatus();
		bool flag = m_lastPlayerStatus != playerStatus;
		if (m_ToActiveList.Count > 0)
		{
			m_StateChangeBuffer.Clear();
			m_StateChangeBuffer.AddRange(m_ToActiveList);
			m_ToActiveList.Clear();
			foreach (int item2 in m_StateChangeBuffer)
			{
				if (m_ActiveWorldInteracts.Add(item2) && m_AllWorldInteracts.TryGetValue(item2, out var value2))
				{
					value2.OnActive();
					value2.OnStatusChanged(playerStatus, PlayerInteractStatus.None);
				}
			}
		}
		if (m_ActiveWorldInteracts.Count > 0)
		{
			bool isInBattle = BattleManager.IsInBattle(EntityManager.MainPlayer);
			foreach (int activeWorldInteract in m_ActiveWorldInteracts)
			{
				if (m_AllWorldInteracts.TryGetValue(activeWorldInteract, out var value3))
				{
					if (value3.UpdatePresentationVisibility())
					{
						value3.RefreshInteract();
						NotifyPresentationChanged(value3);
					}
					if (flag)
					{
						value3.OnStatusChanged(playerStatus, m_lastPlayerStatus);
					}
					m_OutlineController.UpdateOutlineFieldState(activeWorldInteract, value3);
					if (value3.IsEnabled && value3.UpdateInteract(playerStatus, isInBattle))
					{
						value3.TriggerInteract(playerStatus);
					}
				}
			}
		}
		m_lastPlayerStatus = playerStatus;
		FlushPendingReleases();
		m_UIController.FlushPendingChanges();
	}

	public void OnEnterScene()
	{
	}

	public void SetWorldInteractUI(WorldInteractData data, bool bForceRefreshUI)
	{
		if (data != null)
		{
			m_UIController.NotifyInteractChanged(bForceRefreshUI);
		}
	}

	public void OnLeaveScene()
	{
		ClearAllInteracts();
		WorldInteractFactory.ResetSID();
	}

	private void ClearAllInteracts()
	{
		if (m_IsClearing)
		{
			return;
		}
		m_IsClearing = true;
		try
		{
			m_OutlineController.Clear();
			List<WorldInteractObject> list = new List<WorldInteractObject>(m_AllWorldInteracts.Values);
			m_AllWorldInteracts.Clear();
			m_PendingReleaseInteracts.AddRange(list);
			for (int i = 0; i < list.Count; i++)
			{
				WorldInteractObject worldInteractObject = list.get_Item(i);
				worldInteractObject.AbortInteract();
				worldInteractObject.DetachFromOwner();
				PresentationRemoved?.Invoke(worldInteractObject.GetSID());
			}
			m_VirtualPointController.Clear();
			m_ActiveWorldInteracts.Clear();
			m_ToActiveList.Clear();
			m_ToDeactiveList.Clear();
			m_StateChangeBuffer.Clear();
			m_UIController.ClearAll();
		}
		finally
		{
			m_IsClearing = false;
			if (m_InteractionDispatchDepth == 0)
			{
				FlushPendingReleases();
			}
		}
	}

	internal void BeginInteractionDispatch()
	{
		m_InteractionDispatchDepth++;
	}

	internal void EndInteractionDispatch()
	{
		if (m_InteractionDispatchDepth > 0)
		{
			m_InteractionDispatchDepth--;
			if (m_InteractionDispatchDepth == 0 && !m_IsClearing)
			{
				FlushPendingReleases();
			}
		}
	}

	private static void ReleaseWorldInteract(WorldInteractObject interact)
	{
		interact?.DetachFromOwner();
		WorldInteractFactory.ReleaseWorldInteract(interact);
	}

	private void FlushPendingReleases()
	{
		for (int i = 0; i < m_PendingReleaseInteracts.Count; i++)
		{
			ReleaseWorldInteract(m_PendingReleaseInteracts.get_Item(i));
		}
		m_PendingReleaseInteracts.Clear();
	}

	public WorldInteractObject AddVirtualPointWorldInteract(Vector3 worldPosition, int configId, string param = null, CommonArgs customData = null)
	{
		return m_VirtualPointController.AddVirtualPointWorldInteract(worldPosition, configId, param, customData);
	}

	public WorldInteractObject AddVirtualPointWorldInteract(WorldInteractVirtualPoint vp, int configId, string param = null, bool checkConflict = true)
	{
		return m_VirtualPointController.AddVirtualPointWorldInteract(vp, configId, param, checkConflict);
	}

	public void RemoveVirtualPointWorldInteract(int sId)
	{
		m_VirtualPointController.RemoveVirtualPointWorldInteract(sId);
	}

	public void ModifyVirtualPointPosition(int sId, Vector3 worldPosition)
	{
		m_VirtualPointController.ModifyVirtualPointPosition(sId, worldPosition);
	}

	public WorldInteractObject AddInteractByConfigId(EntityHandle handle, int configId, string param = null, bool checkConflict = true)
	{
		return m_EntityController.AddInteractByConfigId(handle, configId, param, checkConflict);
	}

	[BlackList]
	public WorldInteractObject AddMonoInteractByConfigId(GameObject go, int configId, EntityHandle handle = null, string param = null, bool checkConflict = true)
	{
		return m_EntityController.AddMonoInteractByConfigId(go, configId, handle, param, checkConflict);
	}

	public void RemoveInteractBySId(EntityHandle handle, int sId)
	{
		m_EntityController.RemoveInteractBySId(handle, sId);
	}

	public void RemoveInteractByConfigId(EntityHandle handle, int configId)
	{
		m_EntityController.RemoveInteractByConfigId(handle, configId);
	}

	public int GetInteractSidWithConfigId(EntityHandle handle, int configId)
	{
		return m_EntityController.GetInteractSidWithConfigId(handle, configId);
	}

	public void TryRemoveWorldInteractComponent(EntityHandle handle)
	{
		m_EntityController.TryRemoveWorldInteractComponent(handle);
	}

	public void TryAddWorldInteractComponent(EntityHandle handle)
	{
		m_EntityController.TryAddWorldInteractComponent(handle);
	}

	public void TryAddModelTipsAction(EntityHandle handle)
	{
		m_EntityController.TryAddModelTipsAction(handle);
	}

	public void TrySetWorldInteractComponentActive(EntityHandle handle, bool active)
	{
		m_EntityController.TrySetWorldInteractComponentActive(handle, active);
	}

	public void TrySetWorldInteractComponentVisible(EntityHandle handle, bool visible, bool createIfNull = false)
	{
		m_EntityController.TrySetWorldInteractComponentVisible(handle, visible, createIfNull);
	}

	[BlackList]
	public WorldInteractObject AddMonoInteractByConfigId(GameObject go, int configId, IClass host = null, string param = null, bool checkConflict = true)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(configId);
		if (null == data)
		{
			return null;
		}
		if (param == null)
		{
			param = string.Empty;
		}
		return go.GetOrAddComponent<WorldInteractMonoComponent>().RegisterWorldInteract(data, host, param, checkConflict);
	}

	public void RemoveInteractBySId(IClass host, int sId)
	{
		m_VirtualPointController.RemoveInteractBySId(host, sId);
	}

	public void RemoveMonoInteractBySId(GameObject go, int sId)
	{
		WorldInteractMonoComponent component = go.GetComponent<WorldInteractMonoComponent>();
		if (component != null)
		{
			component.RemoveInteractBySId(sId);
		}
	}

	public void RemoveInteractByConfigId(IClass host, int configId)
	{
		m_VirtualPointController.RemoveInteractByConfigId(host, configId);
	}

	public void RemoveMonoInteractByConfigId(GameObject go, int configId)
	{
		WorldInteractMonoComponent component = go.GetComponent<WorldInteractMonoComponent>();
		if (component != null)
		{
			component.RemoveInteractByConfigId(configId);
		}
	}

	public void RemoveMonoInteractComponent(GameObject go)
	{
		if (go != null)
		{
			WorldInteractMonoComponent component = go.GetComponent<WorldInteractMonoComponent>();
			if (component != null)
			{
				component.UnregisterWorldInteracts();
			}
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	public int GetInteractSidWithConfigId(IClass host, int configId)
	{
		if (host is WorldInteractVirtualPoint worldInteractVirtualPoint)
		{
			WorldInteractObject worldInteract = GetWorldInteract(worldInteractVirtualPoint.WorldInteractId);
			if (worldInteract != null && worldInteract.GetConfigId() == configId)
			{
				return worldInteractVirtualPoint.WorldInteractId;
			}
		}
		return 0;
	}

	public void TryRemoveWorldInteractComponent(IClass host)
	{
		m_VirtualPointController.TryRemoveWorldInteractComponent(host);
	}

	public void GetAllActiveWorldInteracts(ref List<WorldInteractObject> ret)
	{
		ret.Clear();
		if (m_ActiveWorldInteracts == null || m_ActiveWorldInteracts.Count <= 0)
		{
			return;
		}
		foreach (int activeWorldInteract in m_ActiveWorldInteracts)
		{
			if (m_AllWorldInteracts.TryGetValue(activeWorldInteract, out var value))
			{
				ret.Add(value);
			}
		}
	}

	private void FillAllActiveWorldInteracts(List<WorldInteractObject> ret)
	{
		GetAllActiveWorldInteracts(ref ret);
	}

	public void GetAllWorldInteracts(ref List<WorldInteractObject> ret)
	{
		ret.Clear();
		foreach (KeyValuePair<int, WorldInteractObject> allWorldInteract in m_AllWorldInteracts)
		{
			ret.Add(allWorldInteract.Value);
		}
	}

	public WorldInteractObject GetWorldInteract(int sId)
	{
		if (m_AllWorldInteracts.TryGetValue(sId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsInteractActive(int sId)
	{
		if (m_AllWorldInteracts.ContainsKey(sId))
		{
			return m_ActiveWorldInteracts.Contains(sId);
		}
		return false;
	}

	public int GetShownInteractiveCount()
	{
		return m_UIController.GetShownInteractiveCount();
	}

	public void AddWorldInteract(WorldInteractObject interact)
	{
		if (m_IsClearing)
		{
			ReleaseWorldInteract(interact);
			return;
		}
		int sID = interact.GetSID();
		if (m_AllWorldInteracts.ContainsKey(sID))
		{
			ReleaseWorldInteract(interact);
			return;
		}
		m_AllWorldInteracts.set_Item(sID, interact);
		PresentationAdded?.Invoke(interact.CreatePresentationSnapshot());
		m_ToDeactiveList.Remove(sID);
		m_ToActiveList.Add(sID);
	}

	public void RemoveWorldInteract(int sid)
	{
		if (m_AllWorldInteracts.Remove(sid, out var value))
		{
			m_OutlineController.RemoveInteract(sid, value);
			value.AbortInteract();
			value.DetachFromOwner();
			PresentationRemoved?.Invoke(sid);
			m_PendingReleaseInteracts.Add(value);
			m_ToActiveList.Remove(sid);
			m_ToDeactiveList.Add(sid);
			m_UIController.RemoveInteract(sid);
		}
	}

	public void SetWorldInteractActive(int sid, bool active)
	{
		if (m_AllWorldInteracts.ContainsKey(sid))
		{
			if (active)
			{
				m_ToDeactiveList.Remove(sid);
				m_ToActiveList.Add(sid);
			}
			else
			{
				m_ToActiveList.Remove(sid);
				m_ToDeactiveList.Add(sid);
			}
		}
	}

	public void SetWorldInteractEnabled(int sid, bool enabled)
	{
		if (m_AllWorldInteracts.TryGetValue(sid, out var value) && value.SetEnabled(enabled))
		{
			value.NotifyInteractEnabledChanged(enabled);
			value.UpdatePresentationVisibility();
			value.RefreshInteract();
			NotifyPresentationChanged(value);
		}
	}

	internal void NotifyPresentationChanged(WorldInteractObject interact)
	{
		if (interact != null && m_AllWorldInteracts.ContainsKey(interact.GetSID()))
		{
			PresentationChanged?.Invoke(interact.CreatePresentationSnapshot());
		}
	}

	public void SetWorldInteractVisible(int sid, bool visible)
	{
		SetWorldInteractEnabled(sid, visible);
	}

	public void SetAllWorldInteractUIVisible(bool visible, string sourceKey)
	{
		m_UIController.SetWorldInteractForbidModule(sourceKey, !visible);
	}

	public void AddWhiteListConfigId(int configId)
	{
		forceWhiteList.Add(configId);
	}

	public void RemoveWhiteListConfigId(int configId)
	{
		forceWhiteList.Remove(configId);
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("WorldInteractManager.OnUpdate", Macro.EWorldDegradeSlot.WorldInteractManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
