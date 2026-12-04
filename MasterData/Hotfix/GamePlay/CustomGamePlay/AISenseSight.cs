using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public sealed class AISenseSight : AISense
{
	public List<AISightQuery> SightQueriesOutOfRange;

	public List<AISightQuery> SightQueriesInRange;

	private List<AISightQuery> cachedQueries;

	private Dictionary<uint, AISenseSightSource> SourceContainer = new Dictionary<uint, AISenseSightSource>();

	private Dictionary<GenericTeamId, HashSet<uint>> teamSourceContainer = new Dictionary<GenericTeamId, HashSet<uint>>();

	private Dictionary<uint, AISightDigestedProperties> DigestedPropertyContainer = new Dictionary<uint, AISightDigestedProperties>();

	private HashSet<uint> InvalidSources = new HashSet<uint>();

	private HashSet<uint> lastVisibleSource = new HashSet<uint>();

	private HashSet<uint> lastVisible = new HashSet<uint>();

	public override PerceptionSourceType SourceType { get; protected set; } = PerceptionSourceType.kSenseSight;

	public override AISenseNotifyType NotifyType => AISenseNotifyType.OnEveryPerception;

	public int MaxTimeSlicePerTick { get; set; } = 5;

	public int MaxTracesPerTick { get; set; } = 6;

	public int MinQueriesPerTimeSliceCheck { get; set; } = 40;

	public bool IsSightQueriesOutOfRangeDirty { get; set; } = true;

	public int NextOutOfRangeIndex { get; set; }

	public AISenseSight()
	{
		if (SightQueriesOutOfRange == null)
		{
			SightQueriesOutOfRange = CollectionPool<List<AISightQuery>, AISightQuery>.Get();
		}
		if (SightQueriesInRange == null)
		{
			SightQueriesInRange = CollectionPool<List<AISightQuery>, AISightQuery>.Get();
		}
		if (cachedQueries == null)
		{
			cachedQueries = CollectionPool<List<AISightQuery>, AISightQuery>.Get();
			cachedQueries.Capacity = 1024;
		}
	}

	public override void DrawDebugForPerceptionListener(uint listerEntityId)
	{
		if (AIPerceptionUtility.GetData(AttachedWorld).ListenerContainer.TryGetValue(listerEntityId, out var _))
		{
			Entity entity = AttachedWorld.GetEntity(listerEntityId);
			AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
			AISenseSightConfig aISenseSightConfig = (AISenseSightConfig)GetSenseConfig(component, SourceType);
			float innerRadius = math.max(AIViewUtility.GetRadius(entity), aISenseSightConfig.NearClippingRadius);
			AIPerceptionUtility.GetLocationAndRotation(AttachedWorld, entity, out var _, out var location, out var direction);
			AIDebugger.DrawCircleSegment(location - direction * aISenseSightConfig.PointOfViewBackwardOffset, direction, -1f * aISenseSightConfig.PeripheralVisionAngleDegrees, aISenseSightConfig.PeripheralVisionAngleDegrees, aISenseSightConfig.SightRadius, innerRadius, DebugColor.kColorBlue);
			AIDebugger.DrawCircleSegment(location - direction * aISenseSightConfig.PointOfViewBackwardOffset, direction, -1f * aISenseSightConfig.PeripheralVisionAngleDegrees, aISenseSightConfig.PeripheralVisionAngleDegrees, aISenseSightConfig.CloseSightRadius, innerRadius, DebugColor.kColorRed);
			AIDebugger.DrawCircleSegment(location - direction * aISenseSightConfig.PointOfViewBackwardOffset, direction, -1f * aISenseSightConfig.PeripheralVisionAngleDegrees, aISenseSightConfig.PeripheralVisionAngleDegrees, aISenseSightConfig.LoseSightRadius, innerRadius, DebugColor.kColorGray);
		}
	}

	public override void Clear()
	{
		CollectionPool<List<AISightQuery>, AISightQuery>.Release(SightQueriesOutOfRange);
		CollectionPool<List<AISightQuery>, AISightQuery>.Release(SightQueriesInRange);
		CollectionPool<List<AISightQuery>, AISightQuery>.Release(cachedQueries);
		SourceContainer.Clear();
		teamSourceContainer.Clear();
		DigestedPropertyContainer.Clear();
	}

	public override void RegisterSource(uint inEntityId = 0u)
	{
		RegisterSourceInternal(inEntityId, checkValid: false);
	}

	protected void RegisterSourceInternal(uint inEntityId, bool checkValid, Action<AISightQuery> onNewQueryAddCallback = null)
	{
		if (AttachedWorld.GetEntity(inEntityId) != null && !SourceContainer.TryGetValue(inEntityId, out var value))
		{
			GenericTeamId genericTeamId = TeamUtils.GetGenericTeamId(AttachedWorld, inEntityId);
			value = new AISenseSightSource(inEntityId, genericTeamId);
			SourceContainer[inEntityId] = value;
			if (!teamSourceContainer.TryGetValue(genericTeamId, out HashSet<uint> value2))
			{
				value2 = new HashSet<uint>();
				teamSourceContainer.Add(genericTeamId, value2);
			}
			value2.Add(inEntityId);
		}
	}

	public float CalculateQueryImportance(float3 perceptionLocation, float3 inSourceLocation, float sightRadiusSq)
	{
		float num = math.sqrMagnitude(inSourceLocation - perceptionLocation);
		return sightRadiusSq - num;
	}

	private bool removeQueryLambda_UnregisterSource(List<AISightQuery> queries, int index, uint inEntityId, Dictionary<uint, PerceptionSourceType> listenerContainer)
	{
		bool result = false;
		if (index < 0 || index > queries.Count)
		{
			return false;
		}
		AISightQuery aISightQuery = queries[index];
		if (aISightQuery != null && aISightQuery.LastCheckValid && listenerContainer.TryGetValue(aISightQuery.ListenerID, out var _))
		{
			Entity entity = AttachedWorld.GetEntity(aISightQuery.ListenerID);
			if (entity != null)
			{
				TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
				AIStimulus stimulus = new AIStimulus(this, 0f, aISightQuery.LastSenseLocation, component.LogicPosition, AIStimulusResult.Fail);
				AIPerceptionUtility.RegisterStimulusToListener(new FAISenseSourceId(inEntityId), entity.GetComponent<AIPerceptionComponent, Game>(), ref stimulus);
				result = true;
			}
			else
			{
				listenerContainer.Remove(aISightQuery.ListenerID);
			}
		}
		if (aISightQuery != null)
		{
			GenericPool<AISightQuery>.Release(aISightQuery);
		}
		queries.RemoveAt(index);
		return result;
	}

	public override void UnregisterSource(uint inEntityId = 0u)
	{
		if (!SourceContainer.ContainsKey(inEntityId))
		{
			return;
		}
		RemoveSource(inEntityId);
		Dictionary<uint, PerceptionSourceType> listenerContainer = AIPerceptionUtility.GetData(AttachedWorld).ListenerContainer;
		if (SightQueriesInRange.Count + SightQueriesOutOfRange.Count <= 0)
		{
			return;
		}
		for (int num = SightQueriesInRange.Count - 1; num >= 0; num--)
		{
			removeQueryLambda_UnregisterSource(SightQueriesInRange, num, inEntityId, listenerContainer);
		}
		for (int num2 = SightQueriesOutOfRange.Count - 1; num2 >= 0; num2--)
		{
			if (removeQueryLambda_UnregisterSource(SightQueriesOutOfRange, num2, inEntityId, listenerContainer))
			{
				IsSightQueriesOutOfRangeDirty = true;
			}
		}
	}

	private void RemoveSource(uint inEntityId = 0u)
	{
		if (SourceContainer.TryGetValue(inEntityId, out var value))
		{
			if (teamSourceContainer.TryGetValue(value.TeamId, out HashSet<uint> value2))
			{
				value2.Remove(inEntityId);
			}
			SourceContainer.Remove(inEntityId);
		}
	}

	private void RemoveAllQueriesBySourceCallback(AISightQuery query)
	{
		if (query.LastCheckValid)
		{
			lastVisible.Add(query.ListenerID);
		}
	}

	private void RegisterSourceInternalCallback(AISightQuery query)
	{
		query.LastCheckValid = lastVisible.Contains(query.ListenerID);
	}

	private void GenerateQueriesForListenerCallback(AISightQuery query)
	{
		if (query != null)
		{
			query.LastCheckValid = lastVisibleSource != null && lastVisibleSource.Contains(query.EntityID);
		}
	}

	private void RemoveAllQueriesByListenerCallback(AISightQuery query)
	{
		if (query.LastCheckValid)
		{
			lastVisibleSource.Add(query.EntityID);
		}
	}

	public override void PreExecute()
	{
		base.PreExecute();
		cachedQueries.AddRange(SightQueriesInRange);
		cachedQueries.AddRange(SightQueriesOutOfRange);
		SightQueriesInRange.Clear();
		SightQueriesOutOfRange.Clear();
	}

	public override void OnListenerUpdate(uint listenerEntityId)
	{
		Entity entity = AttachedWorld.GetEntity(listenerEntityId);
		if (entity == null)
		{
			return;
		}
		AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
		if (SourceContainer.ContainsKey(listenerEntityId))
		{
			lastVisible.Clear();
		}
		AIPerceptionListenerComponent component2 = entity.GetComponent<AIPerceptionListenerComponent, Game>();
		if (HasSense(component2, SourceType))
		{
			lastVisibleSource.Clear();
			if (!(GetSenseConfig(component, SourceType) is AISenseSightConfig aISenseSightConfig))
			{
				return;
			}
			AISightDigestedProperties aISightDigestedProperties;
			if (DigestedPropertyContainer.TryGetValue(listenerEntityId, out var value))
			{
				if (aISenseSightConfig.DigestPropertyDirty)
				{
					aISightDigestedProperties = new AISightDigestedProperties(aISenseSightConfig);
					DigestedPropertyContainer[listenerEntityId] = aISightDigestedProperties;
					aISenseSightConfig.DigestPropertyDirty = false;
				}
				else
				{
					aISightDigestedProperties = value;
				}
			}
			else
			{
				aISightDigestedProperties = new AISightDigestedProperties(aISenseSightConfig);
				DigestedPropertyContainer[listenerEntityId] = aISightDigestedProperties;
				aISenseSightConfig.DigestPropertyDirty = false;
			}
			GenerateQueriesForListener(listenerEntityId, aISightDigestedProperties, checkValid: true);
		}
		else
		{
			OnListenerRemoved(listenerEntityId);
		}
	}

	public override void OnListenerRemoved(uint listeneEntityId)
	{
		if (DigestedPropertyContainer.ContainsKey(listeneEntityId))
		{
			RemoveAllQueriesByListener(listeneEntityId, useCallback: false);
			DigestedPropertyContainer.Remove(listeneEntityId);
		}
	}

	public override void OnListenerAdded(uint listenerEntityId)
	{
		Entity entity = AttachedWorld.GetEntity(listenerEntityId);
		if (GetSenseConfig(entity.GetComponent<AIPerceptionComponent, Game>(), SourceType) is AISenseSightConfig sightSenseConfig)
		{
			DigestedPropertyContainer[listenerEntityId] = new AISightDigestedProperties(sightSenseConfig);
			GenerateQueriesForListener(listenerEntityId, DigestedPropertyContainer[listenerEntityId], checkValid: false);
		}
	}

	public void GenerateQueriesForListener(uint listeneEntityId, AISightDigestedProperties digest, bool checkValid, Action<AISightQuery> onNewQueryAddCallback = null)
	{
		Entity entity = AttachedWorld.GetEntity(listeneEntityId);
		if (entity == null || !PawnUtil.IsAlive(entity))
		{
			return;
		}
		AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
		TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
		bool flag = false;
		foreach (KeyValuePair<GenericTeamId, HashSet<uint>> item in teamSourceContainer)
		{
			GenericTeamId key = item.Key;
			int teamAttitude = (int)TeamUtils.GetTeamAttitude(AttachedWorld, component.TeamId, key);
			if (!AISenseAffiliationFilter.ShouldSenseTeam(AttachedWorld, teamAttitude, digest.AffiliationFlags))
			{
				continue;
			}
			foreach (uint item2 in item.Value)
			{
				Entity entity2 = AttachedWorld.GetEntity(item2);
				if (entity2 != null)
				{
					float3 logicPosition = entity2.GetComponent<TransformPositionComponent, Game>().LogicPosition;
					float num = CalculateQueryImportance(component2.LogicPosition, logicPosition, digest.SightRadiusSq);
					bool flag2 = num > 0f;
					if (!flag2)
					{
						IsSightQueriesOutOfRangeDirty = true;
					}
					AISightQuery query = GetQuery();
					query.ListenerID = listeneEntityId;
					query.EntityID = item2;
					query.Importance = num;
					if (flag2)
					{
						SightQueriesInRange.Add(query);
					}
					else
					{
						SightQueriesOutOfRange.Add(query);
					}
					if (checkValid)
					{
						GenerateQueriesForListenerCallback(query);
					}
				}
			}
		}
		if (flag)
		{
			RequestImmediateUpdate();
		}
	}

	private AISightQuery GetQuery()
	{
		if (cachedQueries.Count > 0)
		{
			AISightQuery result = cachedQueries[cachedQueries.Count - 1];
			cachedQueries.RemoveAt(cachedQueries.Count - 1);
			return result;
		}
		return GenericPool<AISightQuery>.Get();
	}

	private bool removeQueryLambda_RemoveAllQueriesByListener(List<AISightQuery> queries, int index, uint listenerID, bool addValidResource, Action<AISightQuery> onRemoveCallback)
	{
		AISightQuery aISightQuery = queries[index];
		if (aISightQuery.ListenerID == listenerID)
		{
			if (addValidResource)
			{
				RemoveAllQueriesByListenerCallback(aISightQuery);
			}
			queries[index] = queries[queries.Count - 1];
			queries.RemoveAt(queries.Count - 1);
			GenericPool<AISightQuery>.Release(aISightQuery);
			return true;
		}
		return false;
	}

	public void RemoveAllQueriesByListener(uint listenerEntityId, bool useCallback, Action<AISightQuery> onRemoveCallback = null)
	{
		if (SightQueriesInRange.Count + SightQueriesOutOfRange.Count == 0)
		{
			return;
		}
		for (int num = SightQueriesInRange.Count - 1; num >= 0; num--)
		{
			removeQueryLambda_RemoveAllQueriesByListener(SightQueriesInRange, num, listenerEntityId, useCallback, onRemoveCallback);
		}
		for (int num2 = SightQueriesOutOfRange.Count - 1; num2 >= 0; num2--)
		{
			if (removeQueryLambda_RemoveAllQueriesByListener(SightQueriesOutOfRange, num2, listenerEntityId, useCallback, onRemoveCallback))
			{
				IsSightQueriesOutOfRangeDirty = true;
			}
		}
	}

	private bool removeQueryLambda_RemoveAllQueriesBySource(List<AISightQuery> queries, int index, uint sourceEntityID, bool useCallback)
	{
		AISightQuery aISightQuery = queries[index];
		if (aISightQuery.EntityID == sourceEntityID)
		{
			if (useCallback)
			{
				RemoveAllQueriesBySourceCallback(aISightQuery);
			}
			queries[index] = queries[queries.Count - 1];
			queries.RemoveAt(queries.Count - 1);
			GenericPool<AISightQuery>.Release(aISightQuery);
			return true;
		}
		return false;
	}

	public void RemoveAllQueriesBySource(uint sourceEntityID, bool useCallback)
	{
		for (int num = SightQueriesInRange.Count - 1; num >= 0; num--)
		{
			removeQueryLambda_RemoveAllQueriesBySource(SightQueriesInRange, num, sourceEntityID, useCallback);
		}
		for (int num2 = SightQueriesOutOfRange.Count - 1; num2 >= 0; num2--)
		{
			if (removeQueryLambda_RemoveAllQueriesBySource(SightQueriesOutOfRange, num2, sourceEntityID, useCallback))
			{
				IsSightQueriesOutOfRangeDirty = true;
			}
		}
	}

	private void SortSightQueries()
	{
		if (IsSightQueriesOutOfRangeDirty)
		{
			NextOutOfRangeIndex = 0;
			IsSightQueriesOutOfRangeDirty = false;
		}
		SightQueriesInRange.ForEach((AISightQuery query) =>
		{
			query.RecalculateScore(AttachedWorld.CommandFrame);
		});
		SightQueriesInRange.Sort();
	}

	public AISightQuery TryGetQuerySource(int cacheInRangeItr, int cacheOutOfRangeItr, out bool isInRangeQuery, out AISightQuery inRangeQuery, out AISightQuery outOfRangeQuery)
	{
		inRangeQuery = null;
		outOfRangeQuery = null;
		if (cacheOutOfRangeItr != -1 && SightQueriesOutOfRange.Count > cacheOutOfRangeItr)
		{
			outOfRangeQuery = SightQueriesOutOfRange[cacheOutOfRangeItr];
			outOfRangeQuery.RecalculateScore(AttachedWorld.CommandFrame);
		}
		if (cacheInRangeItr != -1 && SightQueriesInRange.Count > cacheInRangeItr)
		{
			inRangeQuery = SightQueriesInRange[cacheInRangeItr];
		}
		isInRangeQuery = ((inRangeQuery != null && outOfRangeQuery != null) ? (inRangeQuery > outOfRangeQuery) : (outOfRangeQuery == null));
		if (!isInRangeQuery)
		{
			return outOfRangeQuery;
		}
		return inRangeQuery;
	}

	public void CreateAISightQueryOperation(bool isInRangeQuery, int index, uint entityID, AISightOperationType operationType)
	{
		if (entityID != 0)
		{
			InvalidSources.Add(entityID);
		}
	}

	private bool ShouldBreakLoop(int numQueriesProcessed, int traceCount, double timeSliceEnd, ref bool hitTimeSliceLimit)
	{
		if (numQueriesProcessed % MinQueriesPerTimeSliceCheck == 0 && (double)DateTime.Now.Millisecond > timeSliceEnd)
		{
			hitTimeSliceLimit = true;
		}
		return (traceCount >= MaxTracesPerTick) | hitTimeSliceLimit;
	}

	private AISightQuery GetNextQuery(ref int inRangeItr, ref int outOfRangeItr, out bool isInRangeQuery)
	{
		int cacheInRangeItr = ((SightQueriesInRange.Count > inRangeItr && inRangeItr >= 0) ? inRangeItr : (-1));
		int cacheOutOfRangeItr = ((SightQueriesOutOfRange.Count > outOfRangeItr && outOfRangeItr >= 0) ? ((NextOutOfRangeIndex + outOfRangeItr) % SightQueriesOutOfRange.Count) : (-1));
		AISightQuery result = TryGetQuerySource(cacheInRangeItr, cacheOutOfRangeItr, out isInRangeQuery, out AISightQuery _, out AISightQuery _);
		if (isInRangeQuery)
		{
			inRangeItr++;
			return result;
		}
		outOfRangeItr++;
		return result;
	}

	private bool ValidateEntities(AISightQuery realQuery, uint listenerEntityId, AISenseSightSource querySource, bool isInRangeQuery, int queryOperationIndex)
	{
		uint entityId = querySource.EntityId;
		if (AttachedWorld.GetEntity(entityId) == null)
		{
			CreateAISightQueryOperation(isInRangeQuery, queryOperationIndex, entityId, AISightOperationType.Remove);
			return false;
		}
		if (AttachedWorld.GetEntity(listenerEntityId) == null)
		{
			CreateAISightQueryOperation(isInRangeQuery, queryOperationIndex, entityId, AISightOperationType.Remove);
			return false;
		}
		return true;
	}

	public override float OnUpdate(float deltaTime)
	{
		SortSightQueries();
		int inRangeItr = 0;
		int outOfRangeItr = 0;
		int traceCount = 0;
		int num = 0;
		bool hitTimeSliceLimit = false;
		int num2 = DateTime.Now.Millisecond + MaxTimeSlicePerTick;
		if (SightQueriesInRange == null)
		{
			return 0f;
		}
		int num3 = (MaxTracesPerTick = SightQueriesInRange.Count);
		for (int i = 0; i < num3; i++)
		{
			num++;
			if (ShouldBreakLoop(num, traceCount, num2, ref hitTimeSliceLimit))
			{
				break;
			}
			AISightQuery nextQuery = GetNextQuery(ref inRangeItr, ref outOfRangeItr, out var isInRangeQuery);
			if (nextQuery == null)
			{
				continue;
			}
			int queryOperationIndex = (isInRangeQuery ? (inRangeItr - 1) : (outOfRangeItr - 1));
			AISenseSightSource querySource = SourceContainer[nextQuery.EntityID];
			uint listenerID = nextQuery.ListenerID;
			if (ValidateEntities(nextQuery, nextQuery.ListenerID, querySource, isInRangeQuery, queryOperationIndex))
			{
				Entity entity = AttachedWorld.GetEntity(nextQuery.ListenerID);
				AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
				AISightDigestedProperties digest = DigestedPropertyContainer[nextQuery.ListenerID];
				float OutStimulusStrength = 1f;
				float3 OutSeenLocation = float3.zero;
				EVisibilityResult eVisibilityResult = ComputeVisibility(nextQuery, querySource, entity, component, digest, ref traceCount, ref OutStimulusStrength, ref OutSeenLocation);
				if (eVisibilityResult != EVisibilityResult.Pending)
				{
					bool bIsVisible = eVisibilityResult == EVisibilityResult.Visible;
					UpdateQueryVisibilityStatus(nextQuery, digest, entity, component, OutStimulusStrength, bIsVisible, OutSeenLocation);
					float sightRadiusSq = (nextQuery.LastCheckValid ? digest.LoseSightRadiusSq : digest.SightRadiusSq);
					UpdateQueryImportance(nextQuery, listenerID, sightRadiusSq, isInRangeQuery, queryOperationIndex);
				}
			}
		}
		NextOutOfRangeIndex = ((SightQueriesOutOfRange.Count > 0) ? ((NextOutOfRangeIndex + outOfRangeItr) % SightQueriesOutOfRange.Count) : 0);
		int count2 = SightQueriesInRange.Count;
		int count3 = SightQueriesOutOfRange.Count;
		ProcessAISightListCheck(SightQueriesInRange, inRange: true, count2);
		ProcessAISightListCheck(SightQueriesOutOfRange, inRange: false, count3);
		ProcessInvalidSource();
		return 0f;
	}

	private void UpdateQueryVisibilityStatus(AISightQuery sightQuery, AISightDigestedProperties digest, Entity listenerEntity, AIPerceptionComponent perceptionComp, float stimulusStrength, bool bIsVisible, float3 SeenLocation)
	{
		float3 eyeHeightPoint = AIViewUtility.GetEyeHeightPoint(AttachedWorld.GetEntity(sightQuery.EntityID));
		AIPerceptionUtility.GetLocationAndRotation(AttachedWorld, listenerEntity, out var _, out var location, out var _);
		bool closeSightTag = math.distance(location, eyeHeightPoint) <= digest.CloseSightRadius;
		if (bIsVisible)
		{
			sightQuery.LastCheckValid = true;
			bool flag = AIUtility.IsValidLocation(SeenLocation);
			AIStimulus stimulus = new AIStimulus(this, stimulusStrength, flag ? SeenLocation : sightQuery.LastSenseLocation, location, AIStimulusResult.Success, 0f, closeSightTag);
			SetStimulusThreatValue(ref stimulus);
			AIPerceptionUtility.RegisterStimulusToListener(new FAISenseSourceId(sightQuery.EntityID), perceptionComp, ref stimulus);
			sightQuery.LastSenseLocation = SeenLocation;
		}
		else if (sightQuery.LastCheckValid)
		{
			sightQuery.LastCheckValid = false;
			AIStimulus stimulus2 = new AIStimulus(this, 0f, eyeHeightPoint, location, AIStimulusResult.Fail, 0f, closeSightTag);
			SetStimulusThreatValue(ref stimulus2);
			AIPerceptionUtility.RegisterStimulusToListener(new FAISenseSourceId(sightQuery.EntityID), perceptionComp, ref stimulus2);
			sightQuery.LastSenseLocation = AIUtility.InvalidLocation;
		}
	}

	private EVisibilityResult ComputeVisibility(AISightQuery sightQuery, AISenseSightSource querySource, Entity listenerEntity, AIPerceptionComponent perceptionComp, AISightDigestedProperties digest, ref int traceCount, ref float OutStimulusStrength, ref float3 OutSeenLocation)
	{
		float3 eyeHeightPoint = AIViewUtility.GetEyeHeightPoint(AttachedWorld.GetEntity(querySource.EntityId));
		AIPerceptionUtility.GetLocationAndRotation(AttachedWorld, listenerEntity, out var _, out var location, out var direction);
		AISenseSightConfig aISenseSightConfig = AIPerceptionUtility.GetSenseConfig(AttachedWorld, perceptionComp, PerceptionSourceType.kSenseSight) as AISenseSightConfig;
		bool flag = false;
		if (aISenseSightConfig != null)
		{
			flag = aISenseSightConfig.IgnoreTerrain;
		}
		float farClippingRadiusSq = (sightQuery.LastCheckValid ? digest.LoseSightRadiusSq : digest.SightRadiusSq);
		int result = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
		PhysicsLayerDefine.AddObstacleItemTraceFlagByTeam(ref result, (ETeam)perceptionComp.TeamId.TeamId);
		if (!AIPerceptionUtility.CheckIsTargetInSightCone(AttachedWorld, location, direction, digest.PeripheralVisionAngleCos, digest.PointOfViewBackwardOffset, digest.NearClippingRadiusSq, farClippingRadiusSq, eyeHeightPoint, result, !flag))
		{
			return EVisibilityResult.NotVisible;
		}
		traceCount++;
		OutSeenLocation = eyeHeightPoint;
		return EVisibilityResult.Visible;
	}

	private void UpdateQueryImportance(AISightQuery realQuery, uint perceptionListener, float sightRadiusSq, bool isInRangeQuery, int queryOperationIndex)
	{
		float3 eyeHeightPoint = AIViewUtility.GetEyeHeightPoint(AttachedWorld.GetEntity(realQuery.EntityID));
		realQuery.Importance = CalculateQueryImportance(perceptionListener, eyeHeightPoint, sightRadiusSq);
		bool inRange = realQuery.Importance > 0f;
		realQuery.InRange = inRange;
		realQuery.OnProcessed(AttachedWorld.CommandFrame);
	}

	private void ProcessAISightListCheck(List<AISightQuery> list, bool inRange, int count)
	{
		if (list == null)
		{
			return;
		}
		AISightQuery aISightQuery = null;
		for (int num = count - 1; num >= 0; num--)
		{
			aISightQuery = list[num];
			if (list[num].InRange != inRange)
			{
				list.RemoveAt(num);
				if (!inRange)
				{
					SightQueriesOutOfRange.Add(aISightQuery);
				}
				else
				{
					SightQueriesInRange.Add(aISightQuery);
				}
			}
		}
	}

	private void ProcessInvalidSource()
	{
		if (InvalidSources.Count <= 0)
		{
			return;
		}
		foreach (uint invalidSource in InvalidSources)
		{
			RemoveAllQueriesBySource(invalidSource, useCallback: false);
			RemoveSource(invalidSource);
		}
		InvalidSources.Clear();
	}

	protected override void SetStimulusThreatValue(ref AIStimulus stimulus)
	{
		float threatValue = stimulus.ThreatValue;
		stimulus.SetThreatValue(threatValue);
	}
}
