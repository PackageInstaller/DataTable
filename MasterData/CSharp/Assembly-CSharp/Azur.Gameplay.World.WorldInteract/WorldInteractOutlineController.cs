using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.World.WorldInteract;

internal sealed class WorldInteractOutlineController : ISurfaceEffect
{
	private Func<int, WorldInteractObject> m_GetWorldInteract;

	private readonly Dictionary<int, IInteractModel> m_InteractModels = new Dictionary<int, IInteractModel>();

	private readonly HashSet<int> m_OutlineFieldActiveSids = new HashSet<int>();

	private const string OUTLINE_ALPHA_INTENSITY = "_OnlyControlOutline";

	private int m_CurrentSelectInteractSid;

	private int m_AlphaIntensityID = Shader.PropertyToID("_OnlyControlOutline");

	private const string SELECTION_RING_MEDIA_PACK_NAME = "pre_warning_startskill_range";

	private EffectPool.EffectHandleRef m_SelectionRingEffect;

	private bool m_IsOutlineDisabled;

	private static readonly string kInteractSurfaceEffectAnimation = "Interact";

	public Dictionary<int, IInteractModel> InteractModels => m_InteractModels;

	private int CurrentSelectInteractSid => m_CurrentSelectInteractSid;

	public Queue<string> m_Request { get; set; } = new Queue<string>();

	public List<SurfaceEffectAnimation> m_Playing { get; set; } = new List<SurfaceEffectAnimation>();

	public void Bind(Func<int, WorldInteractObject> getWorldInteract)
	{
		m_GetWorldInteract = getWorldInteract;
	}

	public void RegisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSelectInteractBtn, OnSelectInteractBtn);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.PetCatchStart, OnDisableOutline);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.PetCatchEnd, OnEnableOutline);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryStart, OnDisableOutline);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryEnd, OnEnableOutline);
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		this.Register();
	}

	public void UnregisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSelectInteractBtn, OnSelectInteractBtn);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.PetCatchStart, OnDisableOutline);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.PetCatchEnd, OnEnableOutline);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryStart, OnDisableOutline);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryEnd, OnEnableOutline);
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		this.UnRegister();
	}

	public void Clear()
	{
		foreach (IInteractModel value in m_InteractModels.Values)
		{
			value?.Dispose();
		}
		m_InteractModels.Clear();
		m_OutlineFieldActiveSids.Clear();
		m_CurrentSelectInteractSid = -1;
		m_IsOutlineDisabled = false;
		if (m_SelectionRingEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SelectionRingEffect);
			m_SelectionRingEffect = default;
		}
		this.StopAll();
	}

	public void RemoveInteract(int sid, WorldInteractObject interact)
	{
		if (m_CurrentSelectInteractSid == sid)
		{
			if (interact != null && interact.GetInteractType() == InteractType.MultiPlayer)
			{
				SetMultiPlayerOutlineEnabled(interact, enable: false);
			}
			m_CurrentSelectInteractSid = -1;
		}
		RemoveOutlineModel(sid);
		m_OutlineFieldActiveSids.Remove(sid);
	}

	private void OnLanguageChanged(EI18NEvent evt, object param)
	{
	}

	private bool ShouldOutline(int sId)
	{
		if (sId < 0)
		{
			return false;
		}
		if (m_IsOutlineDisabled)
		{
			return false;
		}
		if (m_CurrentSelectInteractSid != sId)
		{
			return m_OutlineFieldActiveSids.Contains(sId);
		}
		return true;
	}

	private void RefreshOutline(int sId)
	{
		if (sId >= 0)
		{
			if (ShouldOutline(sId))
			{
				EnableOutline(sId);
			}
			else
			{
				DisableOutline(sId);
			}
		}
	}

	private void OnEnableOutline(EWorldEvent id, VarList args)
	{
		m_IsOutlineDisabled = false;
		int currentSelectInteractSid = CurrentSelectInteractSid;
		if (currentSelectInteractSid != -1)
		{
			RefreshOutline(currentSelectInteractSid);
		}
	}

	private void OnDisableOutline(EWorldEvent id, VarList args)
	{
		m_IsOutlineDisabled = true;
		int currentSelectInteractSid = CurrentSelectInteractSid;
		if (currentSelectInteractSid != -1)
		{
			DisableOutline(currentSelectInteractSid);
		}
	}

	private void OnSelectInteractBtn(EWorldEvent id, VarList args)
	{
		int currentSelectInteractSid = CurrentSelectInteractSid;
		int num = args.GetInt(0);
		if (num == -1)
		{
			if (currentSelectInteractSid != -1)
			{
				m_CurrentSelectInteractSid = -1;
				RefreshOutline(currentSelectInteractSid);
			}
		}
		else if (currentSelectInteractSid != num)
		{
			m_CurrentSelectInteractSid = num;
			WorldInteractObject worldInteractObject = m_GetWorldInteract?.Invoke(currentSelectInteractSid);
			bool flag = worldInteractObject != null && worldInteractObject.GetInteractType() == InteractType.MultiPlayer;
			if (flag)
			{
				DisableOutline(currentSelectInteractSid);
			}
			if (!m_IsOutlineDisabled)
			{
				EnableOutline(num);
			}
			if (currentSelectInteractSid != -1 && !flag)
			{
				RefreshOutline(currentSelectInteractSid);
			}
		}
	}

	private bool NeedOutline(WorldInteractObject interact)
	{
		return interact.GetData().Config.stroke;
	}

	public static IInteractModel CollectInteractModel(WorldEntity _entity)
	{
		if (_entity == null)
		{
			return null;
		}
		ulong worldUnitId = _entity.worldData.worldUnitId;
		if (AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId) is BreakableItem result)
		{
			return result;
		}
		return OpaqueModelCollector.Spawn().Fill(_entity);
	}

	private void EnableOutline(int sid)
	{
		WorldInteractObject worldInteractObject = m_GetWorldInteract?.Invoke(sid);
		if (worldInteractObject == null || !NeedOutline(worldInteractObject))
		{
			return;
		}
		InteractType interactType = worldInteractObject.GetInteractType();
		if (interactType == InteractType.MultiPlayer)
		{
			SetMultiPlayerOutlineEnabled(worldInteractObject, enable: true);
		}
		else
		{
			if (m_InteractModels.ContainsKey(sid))
			{
				return;
			}
			bool flag = !IsInteractAnimationActive();
			if ((uint)(interactType - 102) <= 1u)
			{
				OpaqueModelCollector opaqueModelCollector = OpaqueModelCollector.Spawn();
				if (interactType != InteractType.Elevator || !SetElevatorScanLightEnabled(worldInteractObject, opaqueModelCollector))
				{
					CollectRepairModel(worldInteractObject, opaqueModelCollector);
				}
				m_InteractModels.Add(sid, opaqueModelCollector);
			}
			else
			{
				WorldEntity worldEntity = worldInteractObject.Host.GetWorldEntity();
				m_InteractModels.Add(sid, CollectInteractModel(worldEntity));
			}
			if (flag)
			{
				this.Play(kInteractSurfaceEffectAnimation);
			}
		}
	}

	private bool IsInteractAnimationActive()
	{
		foreach (SurfaceEffectAnimation item in m_Playing)
		{
			if (item.clip != null && item.clip.name == kInteractSurfaceEffectAnimation)
			{
				return true;
			}
		}
		return m_Request.Contains(kInteractSurfaceEffectAnimation);
	}

	private void DisableOutline(int sid)
	{
		WorldInteractObject worldInteractObject = m_GetWorldInteract?.Invoke(sid);
		if (worldInteractObject == null || !NeedOutline(worldInteractObject))
		{
			return;
		}
		IInteractModel value;
		if (worldInteractObject.GetInteractType() == InteractType.MultiPlayer)
		{
			SetMultiPlayerOutlineEnabled(worldInteractObject, enable: false);
		}
		else if (m_InteractModels.TryGetValue(sid, out value))
		{
			m_InteractModels.Remove(sid);
			value?.Dispose();
			if (m_InteractModels.Count == 0)
			{
				this.Stop(kInteractSurfaceEffectAnimation);
			}
		}
	}

	private void RemoveOutlineModel(int sid)
	{
		if (m_InteractModels.TryGetValue(sid, out var value))
		{
			m_InteractModels.Remove(sid);
			value?.Dispose();
			if (m_InteractModels.Count == 0)
			{
				this.Stop(kInteractSurfaceEffectAnimation);
			}
		}
	}

	public void UpdateOutlineFieldState(int sId, WorldInteractObject interact)
	{
		bool flag = m_OutlineFieldActiveSids.Contains(sId);
		bool flag2 = interact.IsInOutlineFieldRange();
		if (flag2 != flag)
		{
			if (flag2)
			{
				m_OutlineFieldActiveSids.Add(sId);
			}
			else
			{
				m_OutlineFieldActiveSids.Remove(sId);
			}
			if (NeedOutline(interact))
			{
				RefreshOutline(sId);
			}
		}
	}

	private bool CollectRepairModel(WorldInteractObject interact, OpaqueModelCollector _collector)
	{
		WorldEntity worldEntity = interact.Host.GetWorldEntity();
		if (worldEntity == null && interact.GetInteractType() == InteractType.RepairWorldItem && interact.Host.GetVirtualPoint() != null)
		{
			List<int> value;
			using (AzurCollectionPool<List<int>, int>.Get(out value))
			{
				string overrideParam = interact.GetData().overrideParam;
				if (string.IsNullOrEmpty(overrideParam))
				{
					return false;
				}
				overrideParam.ToListInt(value);
				if (value.Count == 0 || value.get_Item(0) == 0)
				{
					return false;
				}
				worldEntity = AzurWorld.WorldMapMgr.GetWorldMapUnit(value.get_Item(0))?.GetInstance<WorldEntity>();
			}
		}
		if (worldEntity == null)
		{
			return false;
		}
		_collector.Fill(worldEntity);
		GetEntityAndChildOutline(worldEntity, _collector);
		return true;
	}

	private bool SetElevatorScanLightEnabled(WorldInteractObject interact, OpaqueModelCollector _collector)
	{
		string overrideParam = interact.GetData().overrideParam;
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			overrideParam.ToListInt(value);
			if (value.Count < 4)
			{
				return false;
			}
			int num = value.get_Item(1);
			int floorIndex = value.get_Item(2);
			EntityHandle entity = EntityManager.GetEntity(value.get_Item(3));
			if (entity == null || !entity.IsValid())
			{
				return false;
			}
			WorldEntity entity2 = entity.GetEntity<WorldEntity>();
			if (entity2 == null)
			{
				return false;
			}
			WorldItemElevatorBehavior worldItemElevatorBehavior = entity2.model.Get<WorldItemElevatorBehavior>();
			if (!worldItemElevatorBehavior)
			{
				return false;
			}
			switch (num)
			{
			case 1:
				worldItemElevatorBehavior.SetCertainFloorCallScanLightEnabled(floorIndex, _collector);
				break;
			case 2:
				worldItemElevatorBehavior.SetMoveInteractScanLightEnabled(_collector);
				break;
			}
			return true;
		}
	}

	private bool GetEntityAndChildOutline(WorldEntity entity, OpaqueModelCollector _model)
	{
		ulong worldUnitId = entity.worldData.worldUnitId;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		if (!worldUnit.PropertyVariable.GetRuntimeValue<ulong>("EntityParentWorldUnitID", out var value))
		{
			return false;
		}
		WorldUnit worldUnit2 = AzurWorld.worldUnitMgr.GetWorldUnit(value);
		if (worldUnit2 == null)
		{
			return false;
		}
		if (!worldUnit2.PropertyVariable.GetRuntimeValue<List<ulong>>("EntityChildWorldUnitIDS", out var value2))
		{
			return false;
		}
		for (int i = 0; i < value2.Count; i++)
		{
			if (value2.get_Item(i) == worldUnitId)
			{
				continue;
			}
			WorldUnit worldUnit3 = AzurWorld.worldUnitMgr.GetWorldUnit(value2.get_Item(i));
			if (worldUnit3 != null)
			{
				WorldEntity instance = worldUnit3.GetInstance<WorldEntity>();
				if (instance != null)
				{
					_model.Fill(instance);
				}
			}
		}
		return true;
	}

	private bool SetMultiPlayerOutlineEnabled(WorldInteractObject interact, bool enable)
	{
		if (enable)
		{
			if (!uint.TryParse(interact.GetData().overrideParam, out var result))
			{
				return false;
			}
			GameObject playerGO = AzurWorld.playerMgr.GetOtherPlayerData(result)?.mainControlFormationHero?.GetHeroEntity()?.GetEntity<HeroEntity>()?.model?.gameObject;
			if (playerGO == null)
			{
				return false;
			}
			if (!m_SelectionRingEffect.IsValid())
			{
				if (!TDMediaPackTable.TryGetVfxPrefab("pre_warning_startskill_range", out var vfxPrefab))
				{
					return false;
				}
				m_SelectionRingEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
				{
					e.transform.SetParent(playerGO.transform, worldPositionStays: false);
					e.transform.SetScale(0.5f, 1f, 0.5f);
					e.transform.localPosition = Vector3.zero;
					e.transform.localRotation = Quaternion.identity;
					e.gameObject.SetActive(value: true);
					e.Play();
				});
			}
		}
		else if (m_SelectionRingEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SelectionRingEffect);
			m_SelectionRingEffect = default;
		}
		return true;
	}

	public void GetRenderers(Camera _camera, List<Renderer> _renderers)
	{
		ScanManager scanMgr = AzurWorld.ScanMgr;
		if ((scanMgr != null && scanMgr.ScanEffectPlaying) || m_InteractModels.Count == 0)
		{
			return;
		}
		foreach (IInteractModel value in m_InteractModels.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (Renderer interactRenderer in value.GetInteractRenderers())
			{
				if (interactRenderer != null)
				{
					_renderers.Add(interactRenderer);
				}
			}
		}
	}
}
