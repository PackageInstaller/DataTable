using System.Collections.Generic;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public sealed class WorldInteractHUDManager : BasePlay
{
	private sealed class LegacyInteractHUDState
	{
		public EntityHandle EntityHandle;

		public readonly List<LegacyHUDRegistration> Registrations = new List<LegacyHUDRegistration>();
	}

	private readonly struct LegacyHUDRegistration(int hudConfigId, int uuid)
	{
		public readonly int HudConfigId = hudConfigId;

		public readonly int Uuid = uuid;
	}

	private readonly Dictionary<int, WorldInteractPresentationSnapshot> m_Interacts = new Dictionary<int, WorldInteractPresentationSnapshot>();

	private readonly HashSet<int> m_SuppressedInteracts = new HashSet<int>();

	private readonly Dictionary<int, LegacyInteractHUDState> m_LegacyInteracts = new Dictionary<int, LegacyInteractHUDState>();

	private readonly Dictionary<int, WorldInteractPresentationSnapshot> m_PendingLegacyInteracts = new Dictionary<int, WorldInteractPresentationSnapshot>();

	private readonly List<int> m_PendingLegacyInteractSids = new List<int>();

	private WorldInteractManager m_InteractManager;

	public static WorldInteractHUDManager Instance { get; private set; }

	protected override void OnCreate()
	{
		Instance = this;
		m_InteractManager = AzurWorld.InteractMgr;
		if (m_InteractManager != null)
		{
			m_InteractManager.PresentationAdded += OnPresentationAdded;
			m_InteractManager.PresentationChanged += OnPresentationChanged;
			m_InteractManager.PresentationRemoved += OnPresentationRemoved;
		}
	}

	protected override void OnDispose()
	{
		if (m_InteractManager != null)
		{
			m_InteractManager.PresentationAdded -= OnPresentationAdded;
			m_InteractManager.PresentationChanged -= OnPresentationChanged;
			m_InteractManager.PresentationRemoved -= OnPresentationRemoved;
			m_InteractManager = null;
		}
		Clear();
		if (Instance == this)
		{
			Instance = null;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		RetryPendingLegacyHUDs();
	}

	public void RemoveRelatedHUD(int interactSid)
	{
		if (interactSid > 0)
		{
			m_SuppressedInteracts.Add(interactSid);
			RemoveHUDAttachments(interactSid);
		}
	}

	private void OnPresentationAdded(WorldInteractPresentationSnapshot snapshot)
	{
		if (HasRelatedHUDConfig(snapshot.InteractConfigId))
		{
			m_Interacts.set_Item(snapshot.InteractSid, snapshot);
			m_SuppressedInteracts.Remove(snapshot.InteractSid);
			ShowHUDAttachments(snapshot);
		}
	}

	private void OnPresentationChanged(WorldInteractPresentationSnapshot snapshot)
	{
		if (!m_Interacts.ContainsKey(snapshot.InteractSid))
		{
			return;
		}
		m_Interacts.set_Item(snapshot.InteractSid, snapshot);
		if (m_SuppressedInteracts.Contains(snapshot.InteractSid))
		{
			return;
		}
		if (snapshot.WorldUnitId == 0L)
		{
			if (!m_LegacyInteracts.ContainsKey(snapshot.InteractSid))
			{
				RegisterLegacyHUDAttachments(snapshot);
			}
			else
			{
				UpdateLegacyHUDVisibility(snapshot);
			}
		}
		else
		{
			ResolveWorldUnit(snapshot.WorldUnitId)?.HUDComponent.UpdateInteractHUDAttachment(snapshot);
		}
	}

	private void OnPresentationRemoved(int interactSid)
	{
		RemoveHUDAttachments(interactSid);
		m_Interacts.Remove(interactSid);
		m_SuppressedInteracts.Remove(interactSid);
	}

	public bool TryGetPlayableHUDVisible(int playableId, int hudConfigId, out bool visible, out ulong ownerWorldUnitId, out int ownerPlayableObjectId)
	{
		visible = false;
		ownerWorldUnitId = 0uL;
		ownerPlayableObjectId = 0;
		bool result = false;
		foreach (WorldInteractPresentationSnapshot value in m_Interacts.Values)
		{
			if (!ContainsRelatedHUD(value.InteractConfigId, hudConfigId) || !TryResolvePlayableOwner(m_InteractManager?.GetWorldInteract(value.InteractSid), out var playableId2, out var hasPlayableObjectId, out var playableObjectId) || playableId2 != playableId)
			{
				continue;
			}
			result = true;
			if (ownerWorldUnitId == 0L)
			{
				ownerWorldUnitId = value.WorldUnitId;
				ownerPlayableObjectId = (hasPlayableObjectId ? playableObjectId : 0);
			}
			if (m_SuppressedInteracts.Contains(value.InteractSid))
			{
				continue;
			}
			if (value.WorldUnitId == 0L)
			{
				if (TryGetLegacyHUDVisible(value.InteractSid, hudConfigId, out var visible2) && visible2)
				{
					visible = true;
					ownerPlayableObjectId = (hasPlayableObjectId ? playableObjectId : 0);
					break;
				}
				continue;
			}
			AzurUnitHUDComponent azurUnitHUDComponent = ResolveWorldUnit(value.WorldUnitId)?.GetComponent<AzurUnitHUDComponent>();
			bool visible3 = false;
			if (azurUnitHUDComponent != null && azurUnitHUDComponent.TryGetInteractHUDVisible(value.InteractSid, hudConfigId, out visible3) && visible3)
			{
				visible = true;
				ownerWorldUnitId = value.WorldUnitId;
				ownerPlayableObjectId = (hasPlayableObjectId ? playableObjectId : 0);
				break;
			}
		}
		return result;
	}

	private void ShowHUDAttachments(WorldInteractPresentationSnapshot snapshot)
	{
		if (snapshot.WorldUnitId == 0L)
		{
			RegisterLegacyHUDAttachments(snapshot);
			return;
		}
		WorldUnit worldUnit = ResolveWorldUnit(snapshot.WorldUnitId);
		if (worldUnit == null)
		{
			Debug.LogError(string.Format("[{0}] Interact related HUD requires WorldUnit HUD2. Interact:{1}", "WorldInteractHUDManager", snapshot.InteractConfigId));
		}
		else
		{
			worldUnit.HUDComponent.ShowInteractHUDConfigs(snapshot);
		}
	}

	private void RemoveHUDAttachments(int interactSid)
	{
		m_PendingLegacyInteracts.Remove(interactSid);
		RemoveLegacyHUDAttachments(interactSid);
		if (m_Interacts.TryGetValue(interactSid, out var value))
		{
			ResolveWorldUnit(value.WorldUnitId)?.HUDComponent.RemoveInteractHUDAttachments(interactSid);
		}
	}

	private void Clear()
	{
		foreach (int key in m_Interacts.Keys)
		{
			RemoveHUDAttachments(key);
		}
		m_Interacts.Clear();
		m_SuppressedInteracts.Clear();
		m_LegacyInteracts.Clear();
		m_PendingLegacyInteracts.Clear();
		m_PendingLegacyInteractSids.Clear();
	}

	private bool RegisterLegacyHUDAttachments(WorldInteractPresentationSnapshot snapshot)
	{
		if (m_SuppressedInteracts.Contains(snapshot.InteractSid))
		{
			return false;
		}
		WorldInteractObject worldInteractObject = m_InteractManager?.GetWorldInteract(snapshot.InteractSid);
		EntityHandle entityHandle = worldInteractObject?.Host?.GetEntityHandle();
		WorldEntity worldEntity = entityHandle?.GetEntity<WorldEntity>();
		bool flag = false;
		if (worldEntity == null || !worldEntity.IsValid())
		{
			flag = TryResolveHudOwnerFromOverride(snapshot.OverrideParam, out entityHandle);
			worldEntity = entityHandle?.GetEntity<WorldEntity>();
		}
		if (worldEntity == null || !worldEntity.IsValid())
		{
			QueueLegacyHUDRegistration(snapshot);
			return false;
		}
		if (!flag && (!TryResolvePlayableOwner(worldInteractObject, out var playableId, out var _, out var _) || playableId <= 0))
		{
			m_PendingLegacyInteracts.Remove(snapshot.InteractSid);
			return false;
		}
		HudSystem system = worldEntity.GetSystem<HudSystem>();
		if (system == null)
		{
			QueueLegacyHUDRegistration(snapshot);
			return false;
		}
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(snapshot.InteractConfigId, showErrorTips: false);
		if (data.relatedHuds == null || data.relatedHuds.Count == 0)
		{
			m_PendingLegacyInteracts.Remove(snapshot.InteractSid);
			return false;
		}
		if (!m_LegacyInteracts.TryGetValue(snapshot.InteractSid, out var value))
		{
			value = new LegacyInteractHUDState
			{
				EntityHandle = entityHandle
			};
			m_LegacyInteracts.Add(snapshot.InteractSid, value);
		}
		else
		{
			value.EntityHandle = entityHandle;
		}
		for (int i = 0; i < data.relatedHuds.Count; i++)
		{
			int num = data.relatedHuds.get_Item(i);
			if (!HasLegacyHUDRegistration(value, num))
			{
				int num2 = system.RegisterHudTemplate(num, null, repeat: true);
				if (num2 != -1)
				{
					value.Registrations.Add(new LegacyHUDRegistration(num, num2));
				}
			}
		}
		m_PendingLegacyInteracts.Remove(snapshot.InteractSid);
		if (value.Registrations.Count == 0)
		{
			m_LegacyInteracts.Remove(snapshot.InteractSid);
			return false;
		}
		UpdateLegacyHUDVisibility(snapshot);
		return true;
	}

	private void QueueLegacyHUDRegistration(WorldInteractPresentationSnapshot snapshot)
	{
		m_PendingLegacyInteracts.set_Item(snapshot.InteractSid, snapshot);
	}

	private void RetryPendingLegacyHUDs()
	{
		if (m_PendingLegacyInteracts.Count == 0)
		{
			return;
		}
		m_PendingLegacyInteractSids.Clear();
		m_PendingLegacyInteractSids.AddRange(m_PendingLegacyInteracts.Keys);
		for (int i = 0; i < m_PendingLegacyInteractSids.Count; i++)
		{
			int num = m_PendingLegacyInteractSids.get_Item(i);
			if (m_PendingLegacyInteracts.TryGetValue(num, out var value))
			{
				if (!m_Interacts.ContainsKey(num) || m_SuppressedInteracts.Contains(num))
				{
					m_PendingLegacyInteracts.Remove(num);
				}
				else
				{
					RegisterLegacyHUDAttachments(value);
				}
			}
		}
		m_PendingLegacyInteractSids.Clear();
	}

	private void UpdateLegacyHUDVisibility(WorldInteractPresentationSnapshot snapshot)
	{
		if (m_LegacyInteracts.TryGetValue(snapshot.InteractSid, out var value))
		{
			bool isShow = snapshot.IsVisible && snapshot.IsAvailable && WorldAdapter.CheckCanInteract(snapshot.InteractConfigId);
			for (int i = 0; i < value.Registrations.Count; i++)
			{
				LegacyHUDRegistration legacyHUDRegistration = value.Registrations.get_Item(i);
				AzurWorld.HUDMgr.SetVisible(legacyHUDRegistration.Uuid, isShow, WorldHudDefine.EHudHideReason.InteractSystem);
			}
		}
	}

	private bool TryGetLegacyHUDVisible(int interactSid, int hudConfigId, out bool visible)
	{
		visible = false;
		if (!m_LegacyInteracts.TryGetValue(interactSid, out var value))
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < value.Registrations.Count; i++)
		{
			LegacyHUDRegistration legacyHUDRegistration = value.Registrations.get_Item(i);
			if (legacyHUDRegistration.HudConfigId == hudConfigId)
			{
				result = true;
				if (AzurWorld.HUDMgr.IsVisible(legacyHUDRegistration.Uuid))
				{
					visible = true;
					return true;
				}
			}
		}
		return result;
	}

	private void RemoveLegacyHUDAttachments(int interactSid)
	{
		if (!m_LegacyInteracts.Remove(interactSid, out var value))
		{
			return;
		}
		HudSystem hudSystem = ((value.EntityHandle != null && value.EntityHandle.IsValid()) ? value.EntityHandle.GetEntity<WorldEntity>() : null)?.GetSystem<HudSystem>();
		for (int i = 0; i < value.Registrations.Count; i++)
		{
			LegacyHUDRegistration legacyHUDRegistration = value.Registrations.get_Item(i);
			if (hudSystem != null)
			{
				hudSystem.UnRegisterHud(legacyHUDRegistration.Uuid);
			}
			else
			{
				AzurWorld.HUDMgr?.UnregisterHud(legacyHUDRegistration.Uuid);
			}
		}
		value.Registrations.Clear();
	}

	private static bool HasLegacyHUDRegistration(LegacyInteractHUDState state, int hudConfigId)
	{
		for (int i = 0; i < state.Registrations.Count; i++)
		{
			if (state.Registrations.get_Item(i).HudConfigId == hudConfigId)
			{
				return true;
			}
		}
		return false;
	}

	private static WorldUnit ResolveWorldUnit(ulong worldUnitId)
	{
		if (worldUnitId != 0L)
		{
			return AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		}
		return null;
	}

	private static bool TryResolveHudOwnerFromOverride(string overrideParam, out EntityHandle entityHandle)
	{
		entityHandle = null;
		if (string.IsNullOrEmpty(overrideParam))
		{
			return false;
		}
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			overrideParam.ToListInt(value);
			if (value.Count < 3)
			{
				return false;
			}
			entityHandle = EntityManager.GetEntity(value.get_Item(2));
			return entityHandle != null && entityHandle.IsValid();
		}
	}

	private static bool HasRelatedHUDConfig(int interactConfigId)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactConfigId, showErrorTips: false);
		if (data != null)
		{
			List<int> relatedHuds = data.relatedHuds;
			if (relatedHuds != null)
			{
				return relatedHuds.Count > 0;
			}
			return false;
		}
		return false;
	}

	private static bool ContainsRelatedHUD(int interactConfigId, int hudConfigId)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactConfigId, showErrorTips: false);
		if (data.relatedHuds == null)
		{
			return false;
		}
		for (int i = 0; i < data.relatedHuds.Count; i++)
		{
			if (data.relatedHuds.get_Item(i) == hudConfigId)
			{
				return true;
			}
		}
		return false;
	}

	private static bool TryResolvePlayableOwner(WorldInteractObject interact, out int playableId, out bool hasPlayableObjectId, out int playableObjectId)
	{
		playableId = 0;
		playableObjectId = 0;
		hasPlayableObjectId = false;
		WorldEntity worldEntity = interact?.Host?.GetWorldEntity();
		if (worldEntity?.worldData == null)
		{
			return false;
		}
		IPropertyVariable propertyVariable = worldEntity.worldData.PropertyVariable;
		hasPlayableObjectId = propertyVariable.GetRuntimeValue<int>("PlayableObjectId", out playableObjectId);
		return propertyVariable.GetRuntimeValue<int>("PlayableUnitId", out playableId);
	}
}
