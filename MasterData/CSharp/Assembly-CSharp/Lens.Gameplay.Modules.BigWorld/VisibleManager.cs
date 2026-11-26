using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using CriWare;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class VisibleManager : BasePlay
{
	public enum EVisibleSetterChannel
	{
		Logic = 1,
		View
	}

	private class WorldUnitMapIdSetterData : IWorldUnitSetterData, IClass
	{
		public int MapId;

		public int WorldMapId;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			MapId = 0;
			WorldMapId = 0;
		}

		public ulong GetHash()
		{
			return (ulong)(((long)MapId << 32) | (uint)WorldMapId);
		}

		public string GetName()
		{
			return "WorldUnitMapId";
		}

		public bool GetRelatedWorldUnit(ref List<WorldUnit> result)
		{
			if (MapId == 0 || WorldMapId == 0)
			{
				return false;
			}
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(WorldMapId);
			result.Add(worldMapUnit);
			return worldMapUnit != null;
		}
	}

	private interface IWorldUnitSetterData : IClass
	{
		ulong GetHash();

		string GetName();

		bool GetRelatedWorldUnit(ref List<WorldUnit> result);
	}

	private class WorldUnitSetter<T> where T : IWorldUnitSetterData
	{
		private Dictionary<ulong, HashSet<EEntityHideSource>> m_HideSources;

		private Dictionary<ulong, HashSet<EEntityHideSource>> m_ShowSources;

		public void Init()
		{
			m_HideSources = new Dictionary<ulong, HashSet<EEntityHideSource>>();
			m_ShowSources = new Dictionary<ulong, HashSet<EEntityHideSource>>();
		}

		public void Dispose()
		{
			ClearSources();
			m_HideSources = null;
			m_ShowSources = null;
		}

		public void Add(EEntityHideSource source, T data, bool isShowSource = false)
		{
			ulong hash = data.GetHash();
			Dictionary<ulong, HashSet<EEntityHideSource>> dictionary = (isShowSource ? m_ShowSources : m_HideSources);
			if (!dictionary.TryGetValue(hash, out var value))
			{
				value = AzurCollectionPool<HashSet<EEntityHideSource>, EEntityHideSource>.Get();
				value.Clear();
				dictionary.set_Item(hash, value);
			}
			value.Add(source);
		}

		public void Remove(EEntityHideSource source, T data, bool isShowSource = false)
		{
			Dictionary<ulong, HashSet<EEntityHideSource>> dictionary = (isShowSource ? m_ShowSources : m_HideSources);
			ulong hash = data.GetHash();
			if (dictionary.TryGetValue(hash, out var value))
			{
				value.Remove(source);
				if (value.Count == 0)
				{
					AzurCollectionPool<HashSet<EEntityHideSource>, EEntityHideSource>.Release(value);
					dictionary.Remove(hash);
				}
			}
		}

		public bool IsForceShow(T data)
		{
			ulong hash = data.GetHash();
			return HasSource(m_ShowSources, hash);
		}

		public bool CanShow(T data)
		{
			ulong hash = data.GetHash();
			return !HasSource(m_HideSources, hash);
		}

		public IReadOnlyCollection<EEntityHideSource> GetHideSources(T data)
		{
			ulong hash = data.GetHash();
			if (HasSource(m_ShowSources, hash))
			{
				return null;
			}
			return GetSources(m_HideSources, hash);
		}

		public IReadOnlyCollection<EEntityHideSource> GetShowSources(T data)
		{
			return GetSources(m_ShowSources, data.GetHash());
		}

		public bool GetRelatedWorldUnit(T data, ref List<WorldUnit> result)
		{
			return data.GetRelatedWorldUnit(ref result);
		}

		public void ClearSources()
		{
			ClearSources(m_HideSources);
			ClearSources(m_ShowSources);
		}

		private static IReadOnlyCollection<EEntityHideSource> GetSources(Dictionary<ulong, HashSet<EEntityHideSource>> sourceMap, ulong hash)
		{
			if (!sourceMap.TryGetValue(hash, out var value))
			{
				return null;
			}
			return value;
		}

		private static bool HasSource(Dictionary<ulong, HashSet<EEntityHideSource>> sourceMap, ulong hash)
		{
			if (sourceMap.TryGetValue(hash, out var value))
			{
				return value.Count > 0;
			}
			return false;
		}

		private static void ClearSources(Dictionary<ulong, HashSet<EEntityHideSource>> sourceMap)
		{
			foreach (HashSet<EEntityHideSource> value in sourceMap.Values)
			{
				AzurCollectionPool<HashSet<EEntityHideSource>, EEntityHideSource>.Release(value);
			}
			sourceMap.Clear();
		}
	}

	private class WorldUnitTypeSetter
	{
		private Dictionary<EWorldObjectType, HashSet<EEntityHideSource>> m_HideSources;

		public void Init()
		{
			m_HideSources = new Dictionary<EWorldObjectType, HashSet<EEntityHideSource>>();
		}

		public void Dispose()
		{
			ClearSources(m_HideSources);
			m_HideSources = null;
		}

		public void Add(EEntityHideSource source, EWorldObjectType objectType)
		{
			if (!m_HideSources.TryGetValue(objectType, out var value))
			{
				value = AzurCollectionPool<HashSet<EEntityHideSource>, EEntityHideSource>.Get();
				value.Clear();
				m_HideSources.set_Item(objectType, value);
			}
			value.Add(source);
		}

		public void Remove(EEntityHideSource source, EWorldObjectType objectType)
		{
			if (m_HideSources.TryGetValue(objectType, out var value))
			{
				value.Remove(source);
				if (value.Count == 0)
				{
					AzurCollectionPool<HashSet<EEntityHideSource>, EEntityHideSource>.Release(value);
					m_HideSources.Remove(objectType);
				}
			}
		}

		public bool CanShow(EWorldObjectType objectType)
		{
			return !HasSource(m_HideSources, objectType);
		}

		public void GetRelatedUnits(EWorldObjectType objectType, ref List<WorldUnit> worldUnits, ref List<PlayableUnit> playableUnits)
		{
			if (objectType == EWorldObjectType.Playable)
			{
				PlayableUnitManager playableUnitMgr = AzurWorld.PlayableUnitMgr;
				if (playableUnitMgr == null)
				{
					return;
				}
				{
					foreach (PlayableUnit value in playableUnitMgr.PlayableUnits.Values)
					{
						if (value != null)
						{
							playableUnits.Add(value);
						}
					}
					return;
				}
			}
			WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
			if (worldUnitMgr == null)
			{
				return;
			}
			IReadOnlyList<ulong> validUnitIds = worldUnitMgr.ValidUnitIds;
			for (int i = 0; i < validUnitIds.Count; i++)
			{
				WorldUnit worldUnit = worldUnitMgr.GetWorldUnit(validUnitIds.get_Item(i));
				if (worldUnit != null && worldUnit.ObjectType == objectType)
				{
					worldUnits.Add(worldUnit);
				}
			}
		}

		private static bool HasSource(Dictionary<EWorldObjectType, HashSet<EEntityHideSource>> sourceMap, EWorldObjectType objectType)
		{
			if (sourceMap.TryGetValue(objectType, out var value))
			{
				return value.Count > 0;
			}
			return false;
		}

		private static void ClearSources(Dictionary<EWorldObjectType, HashSet<EEntityHideSource>> sourceMap)
		{
			foreach (HashSet<EEntityHideSource> value in sourceMap.Values)
			{
				AzurCollectionPool<HashSet<EEntityHideSource>, EEntityHideSource>.Release(value);
			}
			sourceMap.Clear();
		}
	}

	private class WorldUnitUIdSetterData : IWorldUnitSetterData, IClass
	{
		public ulong WorldUnitUId;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			WorldUnitUId = 0uL;
		}

		public ulong GetHash()
		{
			return WorldUnitUId;
		}

		public string GetName()
		{
			return "WorldUnitUId";
		}

		public bool GetRelatedWorldUnit(ref List<WorldUnit> result)
		{
			if (WorldUnitUId == 0L)
			{
				return false;
			}
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(WorldUnitUId);
			result.Add(worldUnit);
			return worldUnit != null;
		}
	}

	private HashSet<VisibleConst.EArtSceneHideReason> m_ArtSceneHideReasons = new HashSet<VisibleConst.EArtSceneHideReason>();

	private readonly HashSet<VisibleConst.EArtSceneHideReason> m_ArtSceneFullHideReasons = new HashSet<VisibleConst.EArtSceneHideReason>();

	private bool m_ArtSceneVisibilityPending;

	private bool m_ArtSceneOpenPlantStreaming;

	private HashSet<VisibleConst.EWeatherHideReason> m_WeatherHideReasons = new HashSet<VisibleConst.EWeatherHideReason>();

	private HashSet<CriManaMovieMaterialBase> m_PlayingMovies = new HashSet<CriManaMovieMaterialBase>();

	private Dictionary<EVisibleSetterChannel, Dictionary<EVisibleSetter, VisibleSetter>> m_Setters = new Dictionary<EVisibleSetterChannel, Dictionary<EVisibleSetter, VisibleSetter>>();

	private List<EntityHandle> m_RelatedEntitys = new List<EntityHandle>();

	private Dictionary<EVisibleSetterChannel, Dictionary<int, bool>> m_RelatedEntityLocalState = new Dictionary<EVisibleSetterChannel, Dictionary<int, bool>>(2);

	private readonly HashSet<EEntityHideSource> m_GlobalForceVisibleSources = new HashSet<EEntityHideSource>();

	private Dictionary<EVisibleSetterChannel, WorldInstanceIdVisibleSetter> m_WorldInstanceIdSetters;

	private Dictionary<EVisibleSetterChannel, WorldUnitSetter<WorldUnitMapIdSetterData>> m_WorldMapIdSetterChannels;

	private Dictionary<EVisibleSetterChannel, WorldUnitSetter<WorldUnitUIdSetterData>> m_WorldUnitIdSetterChannels;

	private Dictionary<EVisibleSetterChannel, WorldUnitTypeSetter> m_WorldUnitTypeSetterChannels;

	private bool IsGlobalForceVisible => m_GlobalForceVisibleSources.Count > 0;

	private void CreateArtSceneService()
	{
		CriwareManager.AddMovieStatusListener(OnMovieStateChange);
	}

	private void DisposeArtSceneService()
	{
		CriwareManager.RemoveMovieStatusListener();
		m_ArtSceneHideReasons.Clear();
		m_ArtSceneFullHideReasons.Clear();
		m_WeatherHideReasons.Clear();
		m_PlayingMovies.Clear();
		m_ArtSceneVisibilityPending = false;
		m_ArtSceneOpenPlantStreaming = false;
	}

	public bool SetArtSceneVisible(bool visible, VisibleConst.EArtSceneHideReason reason, bool bOpenPlantStreaming = false)
	{
		bool flag = (visible ? m_ArtSceneHideReasons.Remove(reason) : m_ArtSceneHideReasons.Add(reason));
		if (visible | bOpenPlantStreaming)
		{
			m_ArtSceneFullHideReasons.Remove(reason);
		}
		else
		{
			m_ArtSceneFullHideReasons.Add(reason);
		}
		bool flag2 = m_ArtSceneHideReasons.Count > 0 && m_ArtSceneFullHideReasons.Count == 0;
		if (flag || m_ArtSceneOpenPlantStreaming != flag2)
		{
			MJLog.LogImportant("[SceneVisibility] ArtRequest visible={0}, reason={1}, hideCount={2}, keepPlant={3}, frame={4}", visible, reason, m_ArtSceneHideReasons.Count, flag2, Time.frameCount, ELogModule.World);
		}
		m_ArtSceneOpenPlantStreaming = flag2;
		InternalSetArtSceneVisible(m_ArtSceneHideReasons.Count == 0, flag2);
		return visible == WorldSceneManager.IsVisible();
	}

	public void UISetArtSceneVisible(bool visible, bool bOpenPlantStreaming = false)
	{
		SetArtSceneVisible(visible, VisibleConst.EArtSceneHideReason.UIHide, bOpenPlantStreaming);
	}

	public void RefreshArtSceneVisibleAfterLoading()
	{
		MJLog.LogImportant("[SceneVisibility] ArtReplay scene={0}, hideCount={1}, pending={2}, keepPlant={3}, frame={4}", WorldSceneManager.currrentSceneName, m_ArtSceneHideReasons.Count, m_ArtSceneVisibilityPending, m_ArtSceneOpenPlantStreaming, Time.frameCount, ELogModule.World);
		InternalSetArtSceneVisible(m_ArtSceneHideReasons.Count == 0, m_ArtSceneOpenPlantStreaming);
	}

	public bool SetWeatherActive(bool active, VisibleConst.EWeatherHideReason reason)
	{
		if (active)
		{
			m_WeatherHideReasons.Remove(reason);
		}
		else
		{
			m_WeatherHideReasons.Add(reason);
		}
		WorldSceneManager.SetSettingsActive(m_WeatherHideReasons.Count == 0);
		return active;
	}

	public void UISetWeatherActive(bool active)
	{
		SetWeatherActive(active, VisibleConst.EWeatherHideReason.UIHide);
	}

	private void OnMovieStateChange(CriManaMovieMaterialBase movie, bool play)
	{
		if (play)
		{
			m_PlayingMovies.Add(movie);
		}
		else
		{
			m_PlayingMovies.Remove(movie);
		}
		if (m_PlayingMovies.Count == 0)
		{
			SetArtSceneVisible(visible: true, VisibleConst.EArtSceneHideReason.MoviePlaying);
		}
		else
		{
			SetArtSceneVisible(visible: false, VisibleConst.EArtSceneHideReason.MoviePlaying);
		}
	}

	private void InternalSetArtSceneVisible(bool visible, bool bOpenPlantStreaming = false)
	{
		if (!visible && !WorldSceneManager.IsLoadingComplete(null))
		{
			if (!m_ArtSceneVisibilityPending)
			{
				MJLog.LogImportant("[SceneVisibility] ArtDeferred scene={0}, target={1}, current={2}, hideCount={3}, frame={4}", WorldSceneManager.currrentSceneName, visible, WorldSceneManager.IsVisible(), m_ArtSceneHideReasons.Count, Time.frameCount, ELogModule.World);
			}
			m_ArtSceneVisibilityPending = true;
			return;
		}
		bool flag = WorldSceneManager.IsVisible();
		if (m_ArtSceneVisibilityPending || visible != flag)
		{
			MJLog.LogImportant("[SceneVisibility] ArtApply scene={0}, target={1}, current={2}, pending={3}, frame={4}", WorldSceneManager.currrentSceneName, visible, flag, m_ArtSceneVisibilityPending, Time.frameCount, ELogModule.World);
		}
		m_ArtSceneVisibilityPending = false;
		if (visible != flag)
		{
			if (visible)
			{
				WorldSceneManager.Show();
			}
			else
			{
				WorldSceneManager.Hide(bOpenPlantStreaming);
			}
		}
	}

	private void CreateCustomService()
	{
	}

	private void DisposeCustomService()
	{
	}

	public VisibleHandler CreateVisibleHandler(VisibleConst.EVisibleHandlerType handlerType, Action<bool> visibleSetter, bool _default = true)
	{
		VisibleHandler visibleHandler = null;
		visibleHandler = handlerType switch
		{
			VisibleConst.EVisibleHandlerType.HideAdvance => (VisibleHandler)new HideAdvanceHandler(), 
			VisibleConst.EVisibleHandlerType.ShowAdvance => new ShowAdvanceHandler(), 
			VisibleConst.EVisibleHandlerType.Priority => new PriorityVisibleHandler(), 
			VisibleConst.EVisibleHandlerType.Stack => new StackVisibleHandler(), 
			_ => new HideAdvanceHandler(), 
		};
		visibleHandler.Init(visibleSetter, _default);
		return visibleHandler;
	}

	protected override void OnCreate()
	{
		m_GlobalForceVisibleSources.Clear();
		InitWorldUnitRelated();
		InitWorldInstanceRelated();
		EntityManager.entityBirthHandler.Add(OnEntityCreate);
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemove);
		CreateArtSceneService();
		m_Setters.set_Item(EVisibleSetterChannel.Logic, new Dictionary<EVisibleSetter, VisibleSetter>());
		m_Setters.set_Item(EVisibleSetterChannel.View, new Dictionary<EVisibleSetter, VisibleSetter>());
		m_RelatedEntityLocalState.set_Item(EVisibleSetterChannel.Logic, new Dictionary<int, bool>());
		m_RelatedEntityLocalState.set_Item(EVisibleSetterChannel.View, new Dictionary<int, bool>());
	}

	protected override void OnDispose()
	{
		m_GlobalForceVisibleSources.Clear();
		EntityManager.entityBirthHandler.Remove(OnEntityCreate);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemove);
		m_Setters.Clear();
		m_RelatedEntityLocalState.Clear();
		m_RelatedEntitys.Clear();
		DisposeArtSceneService();
		DisposeWorldInstanceRelated();
		DisposeWorldUnitRelated();
	}

	public void SetEntityVisible(bool show, int entityId, EEntityHideSource reason)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, reason, entityIdVisibleSetterData, EVisibleSetterChannel.Logic);
		SetVisible(show, EVisibleSetter.EntityId, reason, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityForceShow(bool show, int entityId, EEntityHideSource reason)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId, isShow: true);
		SetReason(show, EVisibleSetter.EntityId, reason, entityIdVisibleSetterData, EVisibleSetterChannel.Logic);
		SetReason(show, EVisibleSetter.EntityId, reason, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	[Obsolete("请使用SetWorldUnitVisibleByWorldMapId")]
	public void SetWorldObjectVisible(bool show, int worldMapId, EEntityHideSource reason)
	{
		if (reason == EEntityHideSource.DungeonPreloadHide || reason == EEntityHideSource.Dungon || reason == EEntityHideSource.EnemyGroupMaxShow)
		{
			if (show)
			{
				DungeonDebugLogMarker.LogIfDungeon("Appear", "obj:{0} reason:unhide source:{1}", worldMapId, reason);
			}
			else
			{
				DungeonDebugLogMarker.LogIfDungeon("Disappear", "obj:{0} reason:hide source:{1}", worldMapId, reason);
			}
		}
		MapIdVisibleSetterData mapIdVisibleSetterData = ClassManager.Get<MapIdVisibleSetterData>();
		mapIdVisibleSetterData.id = worldMapId;
		SetVisible(show, EVisibleSetter.WorldId, reason, mapIdVisibleSetterData, EVisibleSetterChannel.Logic);
		SetVisible(show, EVisibleSetter.WorldId, reason, mapIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(mapIdVisibleSetterData);
		if (show && reason == EEntityHideSource.DungeonPreloadHide)
		{
			VarList varList = VarList.Get();
			varList.AddInt(worldMapId);
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldObjectPreloadUnhide, varList);
		}
	}

	public void SetEnemyGroupVisible(bool show, ulong uuid, EEntityHideSource reason)
	{
		EnemyGroupVisibleSetterData enemyGroupVisibleSetterData = ClassManager.Get<EnemyGroupVisibleSetterData>();
		enemyGroupVisibleSetterData.id = uuid;
		SetVisible(show, EVisibleSetter.EnemyGroup, reason, enemyGroupVisibleSetterData, EVisibleSetterChannel.Logic);
		SetVisible(show, EVisibleSetter.EnemyGroup, reason, enemyGroupVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(enemyGroupVisibleSetterData);
	}

	public void SetWorldTypeVisible(bool show, EWorldObjectType worldType, EEntityHideSource reason)
	{
		WorldObjTypeVisibleSetterData worldObjTypeVisibleSetterData = ClassManager.Get<WorldObjTypeVisibleSetterData>();
		worldObjTypeVisibleSetterData.type = worldType;
		SetVisible(show, EVisibleSetter.WorldType, reason, worldObjTypeVisibleSetterData, EVisibleSetterChannel.Logic);
		SetVisible(show, EVisibleSetter.WorldType, reason, worldObjTypeVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(worldObjTypeVisibleSetterData);
	}

	public void SetWorldTypeIgnorePlayableVisible(bool show, EWorldObjectType worldType, EEntityHideSource reason, int keepVisiblePlayableId = 0)
	{
		WorldObjTypeVisibleIgnorePlayableSetterData worldObjTypeVisibleIgnorePlayableSetterData = ClassManager.Get<WorldObjTypeVisibleIgnorePlayableSetterData>();
		worldObjTypeVisibleIgnorePlayableSetterData.type = worldType;
		worldObjTypeVisibleIgnorePlayableSetterData.keepVisiblePlayableId = keepVisiblePlayableId;
		SetVisible(show, EVisibleSetter.WorldTypeIgnorePlayable, reason, worldObjTypeVisibleIgnorePlayableSetterData, EVisibleSetterChannel.Logic);
		SetVisible(show, EVisibleSetter.WorldTypeIgnorePlayable, reason, worldObjTypeVisibleIgnorePlayableSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(worldObjTypeVisibleIgnorePlayableSetterData);
	}

	public void SetHomeEntityVisible(bool show, int entityId, EEntityHideSource reason, bool needLogic = true)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		if (needLogic)
		{
			SetVisible(show, EVisibleSetter.EntityId, reason, entityIdVisibleSetterData, EVisibleSetterChannel.Logic);
		}
		SetVisible(show, EVisibleSetter.EntityId, reason, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityViewVisibleForAzurNode(bool show, int entityId)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.AzurWorldNodeViewOnly, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetWorldTypeViewVisibleForAzurNode(bool show, EWorldObjectType worldType)
	{
		WorldObjTypeVisibleSetterData worldObjTypeVisibleSetterData = ClassManager.Get<WorldObjTypeVisibleSetterData>();
		worldObjTypeVisibleSetterData.type = worldType;
		SetVisible(show, EVisibleSetter.WorldType, EEntityHideSource.AzurWorldNodeViewOnly, worldObjTypeVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(worldObjTypeVisibleSetterData);
	}

	public void SetEntityVisibleForLuaPhotograph(bool show, int entityId)
	{
		switch (EntityManager.GetEntity(entityId)?.entity.data.entityType)
		{
		case EEntityType.Hero:
		case EEntityType.Mount:
		{
			bool flag = true;
			break;
		}
		default:
		{
			bool flag = false;
			break;
		}
		}
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.LuaUI, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityVisibleForFormationRender(bool show, int entityId)
	{
		switch (EntityManager.GetEntity(entityId)?.entity.data.entityType)
		{
		case EEntityType.Hero:
		case EEntityType.Mount:
		{
			bool flag = true;
			break;
		}
		default:
		{
			bool flag = false;
			break;
		}
		}
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PlayerUnit, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityVisibleForStoryRender(bool show, int entityId)
	{
		switch (EntityManager.GetEntity(entityId)?.entity.data.entityType)
		{
		case EEntityType.Hero:
		case EEntityType.Mount:
		{
			bool flag = true;
			break;
		}
		default:
		{
			bool flag = false;
			break;
		}
		}
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PlayStory, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityVisibleForStoryLogic(bool show, int entityId)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PlayStory, entityIdVisibleSetterData, EVisibleSetterChannel.Logic);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityVisibleForPlayableRender(bool show, int entityId)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PlayableBusinessLogic, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void OnlySetEntityVisibleForPlayableRender(bool show, int entityId)
	{
		AliveEntity aliveEntity = EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			aliveEntity.SetObjActive(show, EntityVisibleData.EEntityVisibleSourceType.WorldControl, EEffectHiddenType.None);
			aliveEntity.SetColliderActive(show, EntityVisibleData.EEntityVisibleSourceType.WorldControl);
		}
	}

	public void SetEntityVisibleForPlayableLogic(bool show, int entityId)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PlayableBusinessLogic, entityIdVisibleSetterData, EVisibleSetterChannel.Logic);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEntityTypeVisibleForPlayableView(bool show, EWorldObjectType worldType, EEntityHideSource reason)
	{
		WorldObjTypeVisibleSetterData worldObjTypeVisibleSetterData = ClassManager.Get<WorldObjTypeVisibleSetterData>();
		worldObjTypeVisibleSetterData.type = worldType;
		SetVisible(show, EVisibleSetter.WorldType, reason, worldObjTypeVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(worldObjTypeVisibleSetterData);
	}

	public void SetEntityVisibleForPlayableRuntimeEdit(bool show, int entityId)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PlayableRuntimeEdit, entityIdVisibleSetterData, EVisibleSetterChannel.Logic);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetEnemyGroupVisibleForPlayableRuntimeEdit(bool show, ulong uuid)
	{
		EnemyGroupVisibleSetterData enemyGroupVisibleSetterData = ClassManager.Get<EnemyGroupVisibleSetterData>();
		enemyGroupVisibleSetterData.id = uuid;
		SetVisible(show, EVisibleSetter.EnemyGroup, EEntityHideSource.PlayableRuntimeEdit, enemyGroupVisibleSetterData, EVisibleSetterChannel.Logic);
		ClassManager.Free(enemyGroupVisibleSetterData);
	}

	public void SetEntityVisibleForPetCatchRender(bool show, int entityId)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId);
		SetVisible(show, EVisibleSetter.EntityId, EEntityHideSource.PetCatchHide, entityIdVisibleSetterData, EVisibleSetterChannel.View);
		ClassManager.Free(entityIdVisibleSetterData);
	}

	public void SetWorldObjectVisibleForDungeonStory(bool show, int worldMapId, EEntityHideSource reason)
	{
		MapIdVisibleSetterData mapIdVisibleSetterData = ClassManager.Get<MapIdVisibleSetterData>();
		mapIdVisibleSetterData.id = worldMapId;
		SetVisible(show, EVisibleSetter.WorldId, reason, mapIdVisibleSetterData, EVisibleSetterChannel.Logic);
		ClassManager.Free(mapIdVisibleSetterData);
	}

	public bool IsEntityVisible(EntityHandle entity)
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		if (!IsGlobalForceVisible)
		{
			return CheckEntityShow(entity, EVisibleSetterChannel.View);
		}
		return true;
	}

	public bool IsEntityVisible(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		return IsEntityVisible(entity);
	}

	[BlackList]
	public void GetEntityHideReasons(EntityHandle entity, List<EEntityHideSource> results, EVisibleSetterChannel channel = EVisibleSetterChannel.View)
	{
		if (results != null)
		{
			results.Clear();
			if (entity != null && entity.IsValid() && !IsGlobalForceVisible)
			{
				GetEntityHideReason(entity, ref results, channel);
			}
		}
	}

	public bool IsEMPVisible(int worldMapId)
	{
		if (GetChannelContainer(EVisibleSetterChannel.Logic, out var container) && container != null && container.TryGetValue(EVisibleSetter.WorldId, out var value) && value != null && value is WorldMapIdVisibleSetter worldMapIdVisibleSetter)
		{
			return worldMapIdVisibleSetter.CanEMPShow(worldMapId);
		}
		return true;
	}

	public void GetEntitySingleHideReasonForAOI(EntityHandle entity, ref List<EEntityHideSource> activeReasons, ref List<EEntityHideSource> visibleReasons)
	{
		if (entity.entity is AliveEntity)
		{
			if (GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.Logic, out var setter) && setter is EntityIdVisibleSetter entityIdVisibleSetter)
			{
				entityIdVisibleSetter.GetRawHideReasons(entity, ref activeReasons);
			}
			if (GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.View, out setter) && setter is EntityIdVisibleSetter entityIdVisibleSetter2)
			{
				entityIdVisibleSetter2.GetRawHideReasons(entity, ref visibleReasons);
			}
		}
	}

	public void GetEntitySingleShowReasonForAOI(EntityHandle entity, ref List<EEntityHideSource> activeReasons, ref List<EEntityHideSource> visibleReasons)
	{
		if (entity.entity is AliveEntity)
		{
			if (GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.Logic, out var setter) && setter is EntityIdVisibleSetter entityIdVisibleSetter)
			{
				entityIdVisibleSetter.GetShowReasons(entity, ref activeReasons);
			}
			if (GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.View, out setter) && setter is EntityIdVisibleSetter entityIdVisibleSetter2)
			{
				entityIdVisibleSetter2.GetShowReasons(entity, ref visibleReasons);
			}
		}
	}

	public void ResumeEntityHideReasonForAOI(int entityId, List<EEntityHideSource> logicReasons, List<EEntityHideSource> visibleReasons)
	{
		ResumeEntityReasonForAOI(entityId, logicReasons, visibleReasons, isShowReason: false);
	}

	public void ResumeEntityShowReasonForAOI(int entityId, List<EEntityHideSource> logicReasons, List<EEntityHideSource> visibleReasons)
	{
		ResumeEntityReasonForAOI(entityId, logicReasons, visibleReasons, isShowReason: true);
	}

	private void ResumeEntityReasonForAOI(int entityId, List<EEntityHideSource> logicReasons, List<EEntityHideSource> visibleReasons, bool isShowReason)
	{
		if (logicReasons.Count == 0 && visibleReasons.Count == 0)
		{
			return;
		}
		EntityIdVisibleSetterData entityIdVisibleSetterData = GetEntityIdVisibleSetterData(entityId, isShowReason);
		if (logicReasons.Count > 0 && GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.Logic, out var setter))
		{
			foreach (EEntityHideSource logicReason in logicReasons)
			{
				ModifyReasonOfSetter(addReason: true, setter, logicReason, entityIdVisibleSetterData);
			}
			m_RelatedEntitys.Clear();
			setter.GetRelatedEntity(entityIdVisibleSetterData, ref m_RelatedEntitys);
			foreach (EntityHandle relatedEntity in m_RelatedEntitys)
			{
				RefreshActiveInternal(EVisibleSetterChannel.Logic, relatedEntity);
			}
		}
		if (visibleReasons.Count > 0 && GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.View, out var setter2))
		{
			foreach (EEntityHideSource visibleReason in visibleReasons)
			{
				ModifyReasonOfSetter(addReason: true, setter2, visibleReason, entityIdVisibleSetterData);
			}
			m_RelatedEntitys.Clear();
			setter2.GetRelatedEntity(entityIdVisibleSetterData, ref m_RelatedEntitys);
			foreach (EntityHandle relatedEntity2 in m_RelatedEntitys)
			{
				RefreshActiveInternal(EVisibleSetterChannel.View, relatedEntity2);
			}
		}
		ClassManager.Free(entityIdVisibleSetterData);
	}

	[BlackList]
	public void GetEntityHideReasonForDebug(EntityHandle entity, ref List<EEntityHideSource> reasons, EVisibleSetterChannel channel)
	{
		GetEntityHideReason(entity, ref reasons, channel);
	}

	private void GetEntityHideReason(EntityHandle entity, ref List<EEntityHideSource> reasons, EVisibleSetterChannel channel = EVisibleSetterChannel.View)
	{
		if (!(entity.entity is AliveEntity))
		{
			return;
		}
		if ((channel & EVisibleSetterChannel.Logic) != 0 && GetChannelContainer(EVisibleSetterChannel.Logic, out var container))
		{
			foreach (VisibleSetter value in container.Values)
			{
				value.GetHideReasons(entity, ref reasons);
			}
		}
		if ((channel & EVisibleSetterChannel.View) == 0 || !GetChannelContainer(EVisibleSetterChannel.View, out var container2))
		{
			return;
		}
		foreach (VisibleSetter value2 in container2.Values)
		{
			value2.GetHideReasons(entity, ref reasons);
		}
	}

	private void RefreshEntityShow(EntityHandle entity)
	{
		RefreshActiveInternal(EVisibleSetterChannel.Logic, entity);
		RefreshActiveInternal(EVisibleSetterChannel.View, entity);
	}

	private EntityIdVisibleSetterData GetEntityIdVisibleSetterData(int entityId, bool isShow = false)
	{
		EntityIdVisibleSetterData entityIdVisibleSetterData = ClassManager.Get<EntityIdVisibleSetterData>();
		entityIdVisibleSetterData.id = entityId;
		entityIdVisibleSetterData.isShow = isShow;
		return entityIdVisibleSetterData;
	}

	private void SetVisible(bool show, EVisibleSetter setterType, EEntityHideSource reason, IVisibleSetterData data, EVisibleSetterChannel channel)
	{
		SetReason(!show, setterType, reason, data, channel);
	}

	private void SetReason(bool addReason, EVisibleSetter setterType, EEntityHideSource reason, IVisibleSetterData data, EVisibleSetterChannel channel)
	{
		if (!GetCreateSetter(setterType, channel, out var setter))
		{
			_ = data is EntityIdVisibleSetterData;
			return;
		}
		ModifyReasonOfSetter(addReason, setter, reason, data);
		m_RelatedEntitys.Clear();
		setter.GetRelatedEntity(data, ref m_RelatedEntitys);
		foreach (EntityHandle relatedEntity in m_RelatedEntitys)
		{
			RefreshActiveInternal(channel, relatedEntity);
		}
	}

	private void RefreshActiveInternal(EVisibleSetterChannel channel, EntityHandle entity)
	{
		if (!(entity.entity is AliveEntity aliveEntity))
		{
			return;
		}
		bool flag = IsGlobalForceVisible || CheckEntityShow(entity, channel);
		if (ShouldSetEntityState(channel, entity.entity.data.entityId, flag))
		{
			SetEntityLocalState(channel, entity.entity.data.entityId, flag);
			switch (channel)
			{
			case EVisibleSetterChannel.Logic:
				aliveEntity.SetLogicActive(flag, EntityVisibleData.EEntityVisibleSourceType.WorldControl);
				aliveEntity.SetColliderActive(flag, EntityVisibleData.EEntityVisibleSourceType.WorldControl);
				break;
			case EVisibleSetterChannel.View:
				aliveEntity.SetObjActive(flag, EntityVisibleData.EEntityVisibleSourceType.WorldControl, EEffectHiddenType.AllHidden);
				break;
			}
		}
	}

	private bool CheckEntityShow(EntityHandle entity, EVisibleSetterChannel channel)
	{
		if (!GetChannelContainer(channel, out var container))
		{
			return false;
		}
		foreach (VisibleSetter value in container.Values)
		{
			if (value.IsForceShow(entity))
			{
				return true;
			}
		}
		foreach (VisibleSetter value2 in container.Values)
		{
			if (!value2.CanShow(entity))
			{
				return false;
			}
		}
		return true;
	}

	public void SetMainControlEntityVisible(bool visible)
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		EffectChangeActiveArgs effectChangeActiveArgs = ClassManager.Get<EffectChangeActiveArgs>().Init(!visible, EEffectHiddenType.EffectFxVisibleHidden);
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			EntityHandle entityHandle = allAliveEntity.get_Item(i);
			if (entityHandle != null && entityHandle.IsValid())
			{
				entityHandle.entity.Transmit(ETransmitType.EffectChangeActive, effectChangeActiveArgs);
			}
		}
		effectChangeActiveArgs.Free();
	}

	private bool GetChannelContainer(EVisibleSetterChannel channel, out Dictionary<EVisibleSetter, VisibleSetter> container)
	{
		return m_Setters.TryGetValue(channel, out container);
	}

	private bool GetCreateSetter(EVisibleSetter setterType, EVisibleSetterChannel channel, out VisibleSetter setter)
	{
		setter = null;
		if (!GetChannelContainer(channel, out var container))
		{
			return false;
		}
		if (!container.TryGetValue(setterType, out setter))
		{
			switch (setterType)
			{
			case EVisibleSetter.EntityId:
				setter = new EntityIdVisibleSetter();
				break;
			case EVisibleSetter.WorldId:
				setter = new WorldMapIdVisibleSetter();
				break;
			case EVisibleSetter.WorldType:
				setter = new WorldObjTypeVisibleSetter();
				break;
			case EVisibleSetter.WorldTypeIgnorePlayable:
				setter = new WorldObjTypeVisibleIgnorePlayableSetter();
				break;
			case EVisibleSetter.EnemyGroup:
				setter = new EnemyGroupVisibleSetter();
				break;
			default:
				MJLog.LogError("VisibleManager", "尚未实现的VisibleSetter, 类型: {0}", setterType, ELogModule.VisibleManager);
				break;
			}
			if (setter != null)
			{
				setter.Init();
				container.set_Item(setterType, setter);
			}
		}
		return setter != null;
	}

	private void ModifyReasonOfSetter(bool addReason, VisibleSetter setter, EEntityHideSource reason, IVisibleSetterData data)
	{
		if (addReason)
		{
			setter.OnAdd(reason, data);
		}
		else
		{
			setter.OnRemove(reason, data);
		}
	}

	private void OnEntityCreate(EntityHandle entity)
	{
		SetEntityLocalState(EVisibleSetterChannel.Logic, entity.entity.data.entityId, showState: true);
		SetEntityLocalState(EVisibleSetterChannel.View, entity.entity.data.entityId, showState: true);
		RefreshEntityShow(entity);
	}

	private void OnEntityRemove(EntityHandle entity)
	{
		RemoveEntityShowState(EVisibleSetterChannel.Logic, entity.entity.data.entityId);
		RemoveEntityShowState(EVisibleSetterChannel.View, entity.entity.data.entityId);
		if (GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.Logic, out var setter))
		{
			(setter as EntityIdVisibleSetter)?.OnEntityRemove(entity.entity.data.entityId);
		}
		if (GetCreateSetter(EVisibleSetter.EntityId, EVisibleSetterChannel.View, out setter))
		{
			(setter as EntityIdVisibleSetter)?.OnEntityRemove(entity.entity.data.entityId);
		}
	}

	private void SetEntityLocalState(EVisibleSetterChannel channel, int entityId, bool showState)
	{
		if (m_RelatedEntityLocalState.TryGetValue(channel, out var value))
		{
			value.set_Item(entityId, showState);
		}
	}

	private void RemoveEntityShowState(EVisibleSetterChannel channel, int entityId)
	{
		if (m_RelatedEntityLocalState.TryGetValue(channel, out var value))
		{
			value.Remove(entityId);
		}
	}

	private bool ShouldSetEntityState(EVisibleSetterChannel channel, int entityId, bool newShowState)
	{
		if (!m_RelatedEntityLocalState.TryGetValue(channel, out var value))
		{
			return false;
		}
		if (value.TryGetValue(entityId, out var value2))
		{
			return value2 != newShowState;
		}
		return false;
	}

	public void SetGlobalForceVisible(bool enable, EEntityHideSource source)
	{
		bool isGlobalForceVisible = IsGlobalForceVisible;
		if ((enable ? m_GlobalForceVisibleSources.Add(source) : m_GlobalForceVisibleSources.Remove(source)) && isGlobalForceVisible != IsGlobalForceVisible)
		{
			RefreshGlobalVisibleState();
		}
	}

	private void RefreshGlobalVisibleState()
	{
		RefreshAllWorldUnitVisibleState();
		RefreshAllEntityVisibleState();
		RefreshAllWorldInstanceVisibleState();
	}

	private void RefreshAllWorldUnitVisibleState()
	{
		if (AzurWorld.worldUnitMgr == null)
		{
			return;
		}
		List<AzurUnit> allUnits = AzurWorld.worldUnitMgr.GetAllUnits();
		for (int i = 0; i < allUnits.Count; i++)
		{
			if (allUnits.get_Item(i) is WorldUnit worldUnit)
			{
				RefreshWorldUnitVisible(worldUnit, EVisibleSetterChannel.Logic);
				RefreshWorldUnitVisible(worldUnit, EVisibleSetterChannel.View);
			}
		}
	}

	private void RefreshAllEntityVisibleState()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle?.entity is AliveEntity && entityHandle.IsValid())
			{
				RefreshEntityShow(entityHandle);
			}
		}
	}

	private void RefreshAllWorldInstanceVisibleState()
	{
		if (AzurWorld.WorldInstanceMgr == null)
		{
			return;
		}
		List<int> allInstanceIds = AzurWorld.WorldInstanceMgr.GetAllInstanceIds();
		for (int i = 0; i < allInstanceIds.Count; i++)
		{
			int num = allInstanceIds.get_Item(i);
			if (AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(num, out var _))
			{
				RefreshWorldInstanceVisible(num, EVisibleSetterChannel.Logic);
				RefreshWorldInstanceVisible(num, EVisibleSetterChannel.View);
			}
		}
	}

	private void InitWorldInstanceRelated()
	{
		WorldInstanceIdVisibleSetter worldInstanceIdVisibleSetter = new WorldInstanceIdVisibleSetter();
		worldInstanceIdVisibleSetter.Init();
		WorldInstanceIdVisibleSetter worldInstanceIdVisibleSetter2 = new WorldInstanceIdVisibleSetter();
		worldInstanceIdVisibleSetter2.Init();
		m_WorldInstanceIdSetters = new Dictionary<EVisibleSetterChannel, WorldInstanceIdVisibleSetter>(2)
		{
			{
				EVisibleSetterChannel.Logic,
				worldInstanceIdVisibleSetter
			},
			{
				EVisibleSetterChannel.View,
				worldInstanceIdVisibleSetter2
			}
		};
	}

	private void DisposeWorldInstanceRelated()
	{
		foreach (WorldInstanceIdVisibleSetter value in m_WorldInstanceIdSetters.Values)
		{
			value.Dispose();
		}
		m_WorldInstanceIdSetters.Clear();
	}

	public void SetWorldInstanceVisible(bool isVisible, int worldInstanceId, EEntityHideSource source)
	{
		SetWorldInstanceVisibleInternal(isVisible, worldInstanceId, source, EVisibleSetterChannel.Logic);
		SetWorldInstanceVisibleInternal(isVisible, worldInstanceId, source, EVisibleSetterChannel.View);
	}

	public void SetWorldInstanceViewVisibleForAzurNode(bool isVisible, int worldInstanceId)
	{
		SetWorldInstanceVisibleInternal(isVisible, worldInstanceId, EEntityHideSource.AzurWorldNodeViewOnly, EVisibleSetterChannel.View);
	}

	public void SetWorldInstanceViewVisibleForUnit(bool isVisible, int worldInstanceId, EEntityHideSource source)
	{
		SetWorldInstanceVisibleInternal(isVisible, worldInstanceId, source, EVisibleSetterChannel.View);
	}

	public void SetWorldInstanceLogicActiveForUnit(bool isVisible, int worldInstanceId, EEntityHideSource source)
	{
		SetWorldInstanceVisibleInternal(isVisible, worldInstanceId, source, EVisibleSetterChannel.Logic);
	}

	private void SetWorldInstanceVisibleInternal(bool isVisible, int worldInstanceId, EEntityHideSource source, EVisibleSetterChannel channel)
	{
		if (m_WorldInstanceIdSetters.TryGetValue(channel, out var value))
		{
			if (isVisible)
			{
				value.Remove(worldInstanceId, source);
			}
			else
			{
				value.Add(worldInstanceId, source);
			}
			RefreshWorldInstanceVisible(worldInstanceId, channel);
		}
	}

	private void RefreshWorldInstanceVisible(int worldInstanceId, EVisibleSetterChannel channel)
	{
		if (!m_WorldInstanceIdSetters.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldInstanceId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return;
		}
		bool isActive = IsGlobalForceVisible || value.CanShow(worldInstanceId);
		SetWorldInstanceActive(worldInstanceId, isActive, channel);
	}

	private void SetWorldInstanceActive(int worldInstanceId, bool isActive, EVisibleSetterChannel channel)
	{
		if (!AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(worldInstanceId, out var instanceComp))
		{
			return;
		}
		switch (channel)
		{
		case EVisibleSetterChannel.Logic:
			if (instanceComp.LogicActive != isActive || instanceComp.gameObject.activeSelf != isActive)
			{
				instanceComp.SetLogicActive(isActive);
			}
			break;
		case EVisibleSetterChannel.View:
			if (instanceComp.ViewActive != isActive)
			{
				instanceComp.SetViewActive(isActive);
			}
			break;
		}
	}

	private void InitWorldUnitRelated()
	{
		InitWorldUnitSetterLogic();
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitCreate, OnWorldUnitCreateForVisibleManager);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldPlayableCreate, OnWorldPlayableCreateForVisibleManager);
	}

	private void DisposeWorldUnitRelated()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitCreate, OnWorldUnitCreateForVisibleManager);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldPlayableCreate, OnWorldPlayableCreateForVisibleManager);
		DisposeWorldUnitSetterLogic();
	}

	public void ClearMapDisposalData()
	{
		foreach (KeyValuePair<EVisibleSetterChannel, WorldUnitSetter<WorldUnitUIdSetterData>> worldUnitIdSetterChannel in m_WorldUnitIdSetterChannels)
		{
			worldUnitIdSetterChannel.Value.ClearSources();
		}
	}

	private void InitWorldUnitSetterLogic()
	{
		WorldUnitSetter<WorldUnitMapIdSetterData> worldUnitSetter = new WorldUnitSetter<WorldUnitMapIdSetterData>();
		worldUnitSetter.Init();
		WorldUnitSetter<WorldUnitMapIdSetterData> worldUnitSetter2 = new WorldUnitSetter<WorldUnitMapIdSetterData>();
		worldUnitSetter2.Init();
		m_WorldMapIdSetterChannels = new Dictionary<EVisibleSetterChannel, WorldUnitSetter<WorldUnitMapIdSetterData>>(2)
		{
			{
				EVisibleSetterChannel.Logic,
				worldUnitSetter
			},
			{
				EVisibleSetterChannel.View,
				worldUnitSetter2
			}
		};
		WorldUnitSetter<WorldUnitUIdSetterData> worldUnitSetter3 = new WorldUnitSetter<WorldUnitUIdSetterData>();
		worldUnitSetter3.Init();
		WorldUnitSetter<WorldUnitUIdSetterData> worldUnitSetter4 = new WorldUnitSetter<WorldUnitUIdSetterData>();
		worldUnitSetter4.Init();
		m_WorldUnitIdSetterChannels = new Dictionary<EVisibleSetterChannel, WorldUnitSetter<WorldUnitUIdSetterData>>(2)
		{
			{
				EVisibleSetterChannel.Logic,
				worldUnitSetter3
			},
			{
				EVisibleSetterChannel.View,
				worldUnitSetter4
			}
		};
		WorldUnitTypeSetter worldUnitTypeSetter = new WorldUnitTypeSetter();
		worldUnitTypeSetter.Init();
		WorldUnitTypeSetter worldUnitTypeSetter2 = new WorldUnitTypeSetter();
		worldUnitTypeSetter2.Init();
		m_WorldUnitTypeSetterChannels = new Dictionary<EVisibleSetterChannel, WorldUnitTypeSetter>(2)
		{
			{
				EVisibleSetterChannel.Logic,
				worldUnitTypeSetter
			},
			{
				EVisibleSetterChannel.View,
				worldUnitTypeSetter2
			}
		};
	}

	private void DisposeWorldUnitSetterLogic()
	{
		foreach (KeyValuePair<EVisibleSetterChannel, WorldUnitSetter<WorldUnitMapIdSetterData>> worldMapIdSetterChannel in m_WorldMapIdSetterChannels)
		{
			worldMapIdSetterChannel.Value.Dispose();
		}
		m_WorldMapIdSetterChannels.Clear();
		m_WorldMapIdSetterChannels = null;
		foreach (KeyValuePair<EVisibleSetterChannel, WorldUnitSetter<WorldUnitUIdSetterData>> worldUnitIdSetterChannel in m_WorldUnitIdSetterChannels)
		{
			worldUnitIdSetterChannel.Value.Dispose();
		}
		m_WorldUnitIdSetterChannels.Clear();
		m_WorldUnitIdSetterChannels = null;
		foreach (KeyValuePair<EVisibleSetterChannel, WorldUnitTypeSetter> worldUnitTypeSetterChannel in m_WorldUnitTypeSetterChannels)
		{
			worldUnitTypeSetterChannel.Value.Dispose();
		}
		m_WorldUnitTypeSetterChannels.Clear();
		m_WorldUnitTypeSetterChannels = null;
	}

	public void SetWorldUnitVisibleByWorldMapId(bool isVisible, int mapId, int worldMapId, EEntityHideSource source)
	{
		SetWorldUnitVisibleByWorldMapIdInternal(isVisible, mapId, worldMapId, source, EVisibleSetterChannel.Logic);
		SetWorldUnitVisibleByWorldMapIdInternal(isVisible, mapId, worldMapId, source, EVisibleSetterChannel.View);
	}

	public void SetWorldUnitForceShowByWorldMapId(bool forceShow, int mapId, int worldMapId, EEntityHideSource source)
	{
		SetWorldUnitReasonByWorldMapIdInternal(forceShow, mapId, worldMapId, source, EVisibleSetterChannel.Logic, isShowSource: true);
		SetWorldUnitReasonByWorldMapIdInternal(forceShow, mapId, worldMapId, source, EVisibleSetterChannel.View, isShowSource: true);
	}

	public void SetWorldUnitVisibleByWorldUnitUId(bool isVisible, ulong worldUnitUId, EEntityHideSource source)
	{
		SetWorldUnitVisibleByWorldUnitUIdInternal(isVisible, worldUnitUId, source, EVisibleSetterChannel.Logic);
		SetWorldUnitVisibleByWorldUnitUIdInternal(isVisible, worldUnitUId, source, EVisibleSetterChannel.View);
	}

	public void SetWorldUnitForceShowByWorldUnitUId(bool forceShow, ulong worldUnitUId, EEntityHideSource source)
	{
		SetWorldUnitReasonByWorldUnitUIdInternal(forceShow, worldUnitUId, source, EVisibleSetterChannel.Logic, isShowSource: true);
		SetWorldUnitReasonByWorldUnitUIdInternal(forceShow, worldUnitUId, source, EVisibleSetterChannel.View, isShowSource: true);
	}

	public void SetWorldUnitVisibleByWorldUnitType(bool isVisible, EWorldObjectType objectType, EEntityHideSource source)
	{
		SetWorldUnitReasonByWorldUnitTypeInternal(!isVisible, objectType, source, EVisibleSetterChannel.Logic);
		SetWorldUnitReasonByWorldUnitTypeInternal(!isVisible, objectType, source, EVisibleSetterChannel.View);
	}

	public void SetWorldUnitVisibleForHomeAoiByWorldUnitUid(bool isVisible, ulong worldUnitUId, EEntityHideSource source, EVisibleSetterChannel channel)
	{
		SetWorldUnitVisibleByWorldUnitUIdInternal(isVisible, worldUnitUId, source, channel);
	}

	[BlackList]
	public void SetWorldNpcVisibleForNpcFollow(bool isVisible, ulong worldUnitId)
	{
		SetWorldUnitVisibleByWorldUnitUIdInternal(isVisible, worldUnitId, EEntityHideSource.PlayableBusinessLogic, EVisibleSetterChannel.View);
	}

	public bool IsWorldUnitVisible(ulong worldUnitUId)
	{
		return AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitUId)?.ViewActive ?? false;
	}

	public bool IsWorldMapIdVisible(int worldMapId)
	{
		GetChannelContainer(EVisibleSetterChannel.Logic, out var container);
		if (container == null)
		{
			return true;
		}
		if (!container.TryGetValue(EVisibleSetter.WorldId, out var value))
		{
			return true;
		}
		if (!(value is WorldMapIdVisibleSetter worldMapIdVisibleSetter))
		{
			return true;
		}
		return worldMapIdVisibleSetter.WorldMapIdCanShow(worldMapId);
	}

	private WorldUnitMapIdSetterData GetMapIdSetterData(int mapId, int worldMapId)
	{
		WorldUnitMapIdSetterData worldUnitMapIdSetterData = ClassManager.Get<WorldUnitMapIdSetterData>();
		worldUnitMapIdSetterData.MapId = mapId;
		worldUnitMapIdSetterData.WorldMapId = worldMapId;
		return worldUnitMapIdSetterData;
	}

	private void SetWorldUnitVisibleByWorldMapIdInternal(bool isVisible, int mapId, int worldMapId, EEntityHideSource source, EVisibleSetterChannel channel)
	{
		SetWorldUnitReasonByWorldMapIdInternal(!isVisible, mapId, worldMapId, source, channel, isShowSource: false);
	}

	private void SetWorldUnitReasonByWorldMapIdInternal(bool addReason, int mapId, int worldMapId, EEntityHideSource source, EVisibleSetterChannel channel, bool isShowSource)
	{
		if (!m_WorldMapIdSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldMapId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return;
		}
		WorldUnitMapIdSetterData mapIdSetterData = GetMapIdSetterData(mapId, worldMapId);
		if (addReason)
		{
			value.Add(source, mapIdSetterData, isShowSource);
		}
		else
		{
			value.Remove(source, mapIdSetterData, isShowSource);
		}
		List<WorldUnit> result = AzurCollectionPool<List<WorldUnit>, WorldUnit>.Get();
		result.Clear();
		if (mapIdSetterData.GetRelatedWorldUnit(ref result))
		{
			foreach (WorldUnit item in result)
			{
				if (item != null)
				{
					RefreshWorldUnitVisible(item, channel);
				}
			}
		}
		AzurCollectionPool<List<WorldUnit>, WorldUnit>.Release(result);
		ClassManager.Free(mapIdSetterData);
	}

	private bool CanShowByWorldMapId(int mapId, int worldMapId, EVisibleSetterChannel channel)
	{
		if (!m_WorldMapIdSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldMapId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return true;
		}
		WorldUnitMapIdSetterData mapIdSetterData = GetMapIdSetterData(mapId, worldMapId);
		bool result = value.CanShow(mapIdSetterData);
		ClassManager.Free(mapIdSetterData);
		return result;
	}

	private bool ForceShowByWorldMapId(int mapId, int worldMapId, EVisibleSetterChannel channel)
	{
		if (!m_WorldMapIdSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldMapId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return false;
		}
		WorldUnitMapIdSetterData mapIdSetterData = GetMapIdSetterData(mapId, worldMapId);
		bool result = value.IsForceShow(mapIdSetterData);
		ClassManager.Free(mapIdSetterData);
		return result;
	}

	private WorldUnitUIdSetterData GetWorldUnitUIdSetterData(ulong worldUnitUId)
	{
		WorldUnitUIdSetterData worldUnitUIdSetterData = ClassManager.Get<WorldUnitUIdSetterData>();
		worldUnitUIdSetterData.WorldUnitUId = worldUnitUId;
		return worldUnitUIdSetterData;
	}

	private void SetWorldUnitVisibleByWorldUnitUIdInternal(bool isVisible, ulong worldUnitUId, EEntityHideSource source, EVisibleSetterChannel channel)
	{
		SetWorldUnitReasonByWorldUnitUIdInternal(!isVisible, worldUnitUId, source, channel, isShowSource: false);
	}

	private void SetWorldUnitReasonByWorldUnitUIdInternal(bool addReason, ulong worldUnitUId, EEntityHideSource source, EVisibleSetterChannel channel, bool isShowSource)
	{
		if (!m_WorldUnitIdSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldUnitUId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return;
		}
		WorldUnitUIdSetterData worldUnitUIdSetterData = GetWorldUnitUIdSetterData(worldUnitUId);
		if (addReason)
		{
			value.Add(source, worldUnitUIdSetterData, isShowSource);
		}
		else
		{
			value.Remove(source, worldUnitUIdSetterData, isShowSource);
		}
		List<WorldUnit> result = AzurCollectionPool<List<WorldUnit>, WorldUnit>.Get();
		result.Clear();
		if (worldUnitUIdSetterData.GetRelatedWorldUnit(ref result))
		{
			foreach (WorldUnit item in result)
			{
				if (item != null)
				{
					RefreshWorldUnitVisible(item, channel);
				}
			}
		}
		AzurCollectionPool<List<WorldUnit>, WorldUnit>.Release(result);
		ClassManager.Free(worldUnitUIdSetterData);
	}

	private bool CanShowByWorldUnitUId(ulong worldUnitUId, EVisibleSetterChannel channel)
	{
		if (!m_WorldUnitIdSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldUnitUId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return true;
		}
		WorldUnitUIdSetterData worldUnitUIdSetterData = GetWorldUnitUIdSetterData(worldUnitUId);
		bool result = value.CanShow(worldUnitUIdSetterData);
		ClassManager.Free(worldUnitUIdSetterData);
		return result;
	}

	private bool ForceShowByWorldUnitUId(ulong worldUnitUId, EVisibleSetterChannel channel)
	{
		if (!m_WorldUnitIdSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldUnitUId: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return false;
		}
		WorldUnitUIdSetterData worldUnitUIdSetterData = GetWorldUnitUIdSetterData(worldUnitUId);
		bool result = value.IsForceShow(worldUnitUIdSetterData);
		ClassManager.Free(worldUnitUIdSetterData);
		return result;
	}

	private void SetWorldUnitReasonByWorldUnitTypeInternal(bool addReason, EWorldObjectType objectType, EEntityHideSource source, EVisibleSetterChannel channel)
	{
		if (!m_WorldUnitTypeSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldUnitType: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return;
		}
		if (addReason)
		{
			value.Add(source, objectType);
		}
		else
		{
			value.Remove(source, objectType);
		}
		List<WorldUnit> worldUnits = AzurCollectionPool<List<WorldUnit>, WorldUnit>.Get();
		worldUnits.Clear();
		List<PlayableUnit> playableUnits = AzurCollectionPool<List<PlayableUnit>, PlayableUnit>.Get();
		playableUnits.Clear();
		value.GetRelatedUnits(objectType, ref worldUnits, ref playableUnits);
		foreach (WorldUnit item in worldUnits)
		{
			RefreshWorldUnitVisible(item, channel);
		}
		foreach (PlayableUnit item2 in playableUnits)
		{
			RefreshPlayableUnitVisible(item2, channel);
		}
		AzurCollectionPool<List<WorldUnit>, WorldUnit>.Release(worldUnits);
		AzurCollectionPool<List<PlayableUnit>, PlayableUnit>.Release(playableUnits);
	}

	private bool CanShowByWorldUnitType(EWorldObjectType objectType, EVisibleSetterChannel channel)
	{
		if (!m_WorldUnitTypeSetterChannels.TryGetValue(channel, out var value))
		{
			MJLog.LogError("VisibleManager: WorldUnit: WorldUnitType: 找不到对应的Setter: channel: {0}", channel, ELogModule.VisibleManager);
			return true;
		}
		return value.CanShow(objectType);
	}

	private void OnWorldUnitCreateForVisibleManager(EWorldObjectEvent _, VarList args)
	{
		if (args.GetBool(2))
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(args.GetUlong(0));
			if (worldUnit != null)
			{
				RefreshWorldUnitVisible(worldUnit, EVisibleSetterChannel.Logic);
				RefreshWorldUnitVisible(worldUnit, EVisibleSetterChannel.View);
			}
		}
	}

	private void OnWorldPlayableCreateForVisibleManager(EWorldObjectEvent _, VarList args)
	{
		PlayableUnitManager playableUnitMgr = AzurWorld.PlayableUnitMgr;
		if (playableUnitMgr != null && playableUnitMgr.PlayableUnits.TryGetValue(args.GetInt(0), out var value))
		{
			RefreshPlayableUnitVisible(value, EVisibleSetterChannel.Logic);
			RefreshPlayableUnitVisible(value, EVisibleSetterChannel.View);
		}
	}

	private void RefreshWorldUnitVisible(WorldUnit worldUnit, EVisibleSetterChannel channel)
	{
		bool active = IsGlobalForceVisible || ForceShowByWorldMapId(AzurWorld.Instance.CurWorldId, worldUnit.WorldMapId, channel) || ForceShowByWorldUnitUId(worldUnit.id, channel) || (CanShowByWorldMapId(AzurWorld.Instance.CurWorldId, worldUnit.WorldMapId, channel) && CanShowByWorldUnitUId(worldUnit.id, channel) && CanShowByWorldUnitType(worldUnit.ObjectType, channel));
		SetWorldUnitVisible(active, worldUnit, channel);
	}

	private void RefreshPlayableUnitVisible(PlayableUnit playableUnit, EVisibleSetterChannel channel)
	{
		bool active = IsGlobalForceVisible || CanShowByWorldUnitType(EWorldObjectType.Playable, channel);
		SetPlayableUnitVisible(active, playableUnit, channel);
	}

	private void SetPlayableUnitVisible(bool active, PlayableUnit playableUnit, EVisibleSetterChannel channel)
	{
		playableUnit.SetVisible(active, EEntityHideSource.PlayableFromVisibleManager);
	}

	private void SetWorldUnitVisible(bool active, WorldUnit worldUnit, EVisibleSetterChannel channel)
	{
		switch (channel)
		{
		case EVisibleSetterChannel.Logic:
			worldUnit.SetLogicActive(active);
			break;
		case EVisibleSetterChannel.View:
			worldUnit.SetViewActive(active);
			break;
		default:
			MJLog.LogError("VisibleManager: WorldUnit: 找不到对应的Setter: channel: {0}");
			break;
		}
	}

	public bool GetWorldUnitHideResourcesForDebug(ulong worldUnitId, ref List<EEntityHideSource> uidHideSources, ref List<EEntityHideSource> worldMapIdHideSources, EVisibleSetterChannel channel)
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		if (m_WorldUnitIdSetterChannels.TryGetValue(channel, out var value))
		{
			WorldUnitUIdSetterData worldUnitUIdSetterData = GetWorldUnitUIdSetterData(worldUnitId);
			IReadOnlyCollection<EEntityHideSource> hideSources = value.GetHideSources(worldUnitUIdSetterData);
			ClassManager.Free(worldUnitUIdSetterData);
			if (hideSources != null)
			{
				uidHideSources.AddRange(hideSources);
			}
		}
		if (m_WorldMapIdSetterChannels.TryGetValue(channel, out var value2))
		{
			WorldUnitMapIdSetterData mapIdSetterData = GetMapIdSetterData(AzurWorld.Instance.CurWorldId, worldUnit.WorldMapId);
			IReadOnlyCollection<EEntityHideSource> hideSources2 = value2.GetHideSources(mapIdSetterData);
			ClassManager.Free(mapIdSetterData);
			if (hideSources2 != null)
			{
				worldMapIdHideSources.AddRange(hideSources2);
			}
		}
		return true;
	}

	public bool IsWorldUnitHideInScene(EVisibleSetterChannel eVisibleSetterChannel, EEntityHideSource hideSource, int worldMapId, int sceneId)
	{
		if (m_WorldMapIdSetterChannels.TryGetValue(eVisibleSetterChannel, out var value))
		{
			WorldUnitMapIdSetterData mapIdSetterData = GetMapIdSetterData(sceneId, worldMapId);
			IReadOnlyCollection<EEntityHideSource> hideSources = value.GetHideSources(mapIdSetterData);
			if (hideSources != null)
			{
				foreach (EEntityHideSource item in hideSources)
				{
					if (item == hideSource)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
