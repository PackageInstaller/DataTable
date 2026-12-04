using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class BoundaryCheckSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private World mWorld;

	private HashSet<uint> mCheckSet;

	private IMatcher mPlayerMatcher;

	private IMatcher mMonsMatcher;

	private int mFrameCheckNum = 10;

	private BoundaryListenerComponent mBoundaryListenerCom;

	private Entity[] mMonsterEntities;

	private Dictionary<Entity, List<Entity>> mPlayerRoleGraph = new Dictionary<Entity, List<Entity>>();

	private bool _LogTime = true;

	private int _skipFrame = 10;

	private uint _countFrame;

	private float _countTime;

	private bool isDebugDraw;

	private bool isIgnoreDetailCheck = true;

	public BoundaryCheckSystem()
		: base((IMatcher)null)
	{
	}

	public void Initialize()
	{
		m_Matcher = Matcher.AllOfTags(41).NoneOfTags(18, 1014, 1020);
		mMonsMatcher = Matcher.AnyOfTags(1003);
		mPlayerMatcher = CommonMatcher.AnyPawnNotOBMatcher;
		mCheckSet = new HashSet<uint>();
	}

	public override void Execute()
	{
		mWorld = GetWorld();
		if (mWorld == null)
		{
			return;
		}
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		int num = entities.Length;
		if (num == 0)
		{
			return;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		FormatPlayerRoleGraph();
		int num2 = mFrameCheckNum;
		int lastCheckFrame = num / num2 + 1;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			mBoundaryListenerCom = entity.GetComponent<BoundaryListenerComponent, Game>();
			if (mBoundaryListenerCom == null || mBoundaryListenerCom.BindCombatActor == null || mBoundaryListenerCom.ListenerShape == EBoundaryListenerShape.None)
			{
				continue;
			}
			if (entity.HasTag(17))
			{
				ApplyBoundaryCheckResult(mBoundaryListenerCom, 0, null, list);
				entity.RemoveTag(41);
				continue;
			}
			if (entity.HasTag(42))
			{
				ApplyBoundaryCheckResult(mBoundaryListenerCom, 0, null, list);
				entity.RemoveTag(41);
				continue;
			}
			if (num2 > 0 && mBoundaryListenerCom.LastCheckFrame == 0)
			{
				mBoundaryListenerCom.LastCheckFrame = (uint)lastCheckFrame;
				ExecuteEntity(entity, list);
				num2--;
			}
			else
			{
				if (mBoundaryListenerCom.LastCheckFrame != 0)
				{
					mBoundaryListenerCom.LastCheckFrame--;
				}
				mBoundaryListenerCom.FrameEnterList.Clear();
				mBoundaryListenerCom.FrameExitList.Clear();
			}
			mBoundaryListenerCom = null;
		}
		mMonsterEntities = null;
		ResetPlayerRoleGraph();
		if (list.Count > 0)
		{
			BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable = ReliableMsgManager.Alloc(ReliableEventIndex<BoundaryListenerChangeS2CReliable>.Index) as BoundaryListenerChangeS2CReliable;
			boundaryListenerChangeS2CReliable.InBoundaryChangeList.AddRange(list);
			ReliableEventUtil.ServerSendReliableEvent(mWorld, boundaryListenerChangeS2CReliable);
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	protected void ExecuteEntity(Entity _entity, List<uint> _collectorList)
	{
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		CheckMonsterRole(mBoundaryListenerCom, list);
		CheckPlayerRole(mBoundaryListenerCom, list);
		CheckDriftPlatform(mBoundaryListenerCom, list);
		ApplyBoundaryCheckResult(mBoundaryListenerCom, list.Count, list, _collectorList);
		CollectionPool<List<Entity>, Entity>.Release(list);
	}

	private void CheckMonsterRole(BoundaryListenerComponent _boundaryListenerCom, List<Entity> _entityList)
	{
		if (!_boundaryListenerCom.CheckTraceLayer(1003))
		{
			return;
		}
		GetMonsterEntities();
		for (int i = 0; i < mMonsterEntities.Length; i++)
		{
			Entity entity = mMonsterEntities[i];
			bool flag = entity.HasTag(49);
			if (_boundaryListenerCom.CalcInBoundaryMathematically(mWorld, entity, !flag))
			{
				_entityList.Add(entity);
			}
		}
	}

	private void CheckPlayerRole(BoundaryListenerComponent _boundaryListenerCom, List<Entity> _entityList)
	{
		if (!_boundaryListenerCom.CheckTraceLayer(1001))
		{
			return;
		}
		foreach (KeyValuePair<Entity, List<Entity>> item in mPlayerRoleGraph)
		{
			if (_boundaryListenerCom.CalcInBoundaryMathematically(mWorld, item.Key, _ignoreHeight: false))
			{
				_entityList.AddRange(item.Value);
			}
		}
	}

	private void CheckDriftPlatform(BoundaryListenerComponent _boundaryListenerCom, List<Entity> _entityList)
	{
		if (!_boundaryListenerCom.CheckTraceLayer(1013))
		{
			return;
		}
		IPhysicsService service = mWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (service == null)
		{
			return;
		}
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int traceFlag = 256;
		int maxCount = 5;
		int num = 0;
		switch (_boundaryListenerCom.ListenerShape)
		{
		case EBoundaryListenerShape.Sphere:
			num = service.OverlapSphereNonAlloc(mWorld, _boundaryListenerCom.GetBoundaryCenter(mWorld), _boundaryListenerCom.Radius, traceFlag, ref impactList, maxCount);
			break;
		case EBoundaryListenerShape.OBB:
			num = service.OverlapSphereNonAlloc(mWorld, _boundaryListenerCom.GetBoundaryCenter(mWorld), _boundaryListenerCom.Radius, traceFlag, ref impactList, maxCount);
			if (num > 0)
			{
				num = service.BoxCastNonAlloc(mWorld, _boundaryListenerCom.GetBoundaryCenter(mWorld), _boundaryListenerCom.HalfExtents, float3.forward, _boundaryListenerCom.GetBoundaryRotation(mWorld), 0.001f, traceFlag, ref impactList, maxCount, bIsIgnoreDetailCheck: true);
			}
			break;
		}
		for (int i = 0; i < num; i++)
		{
			Entity entity = mWorld.GetEntity(impactList[i].HitEntityId);
			if (entity != null)
			{
				_entityList.Add(entity);
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
	}

	private void GetMonsterEntities()
	{
		if (mMonsterEntities == null)
		{
			IGroup obj = m_Context.GetGroup(mMonsMatcher);
			if (obj != null)
			{
				mMonsterEntities = obj.GetEntities();
			}
		}
	}

	private void FormatPlayerRoleGraph()
	{
		Entity[] entities = m_Context.GetGroup(mPlayerMatcher).GetEntities();
		if (entities.Length == 0)
		{
			return;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (entity == null)
			{
				continue;
			}
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(mWorld, entity);
			if (playerControlRole == null)
			{
				continue;
			}
			if (!mPlayerRoleGraph.TryGetValue(playerControlRole, out List<Entity> value))
			{
				value = CollectionPool<List<Entity>, Entity>.Get();
				mPlayerRoleGraph.Add(playerControlRole, value);
			}
			GamePlayStaticUtils.GetPlayerControlRoleList(mWorld, entity.ID, list);
			foreach (uint item in list)
			{
				Entity entity2 = mWorld.GetEntity(item);
				if (entity2 != null)
				{
					value.Add(entity2);
				}
			}
			list.Clear();
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private void ResetPlayerRoleGraph()
	{
		foreach (KeyValuePair<Entity, List<Entity>> item in mPlayerRoleGraph)
		{
			CollectionPool<List<Entity>, Entity>.Release(item.Value);
		}
		mPlayerRoleGraph.Clear();
	}

	private void ApplyBoundaryCheckResult(BoundaryListenerComponent _boundaryListenerComponent, int _len, List<Entity> _innerList, List<uint> _collectorList)
	{
		bool flag = !PawnUtil.IsDriftPlatform(_boundaryListenerComponent.BindCombatActor.AttachedEntity);
		List<uint> frameEnterList = _boundaryListenerComponent.FrameEnterList;
		List<uint> frameExitList = _boundaryListenerComponent.FrameExitList;
		List<uint> stayEntityList = _boundaryListenerComponent.StayEntityList;
		HashSet<uint> stayEntitySet = _boundaryListenerComponent.StayEntitySet;
		frameEnterList.Clear();
		frameExitList.Clear();
		if (_len == 0)
		{
			for (int i = 0; i < stayEntityList.Count; i++)
			{
				frameExitList.Add(stayEntityList[i]);
			}
			stayEntityList.Clear();
			stayEntitySet.Clear();
		}
		else if (stayEntityList.Count == 0)
		{
			mCheckSet.Clear();
			for (int j = 0; j < _len; j++)
			{
				uint iD = _innerList[j].ID;
				if (!mCheckSet.Contains(iD))
				{
					mCheckSet.Add(iD);
					Entity entity = _innerList[j];
					if (entity != null && (!flag || !PawnUtil.IsDead(entity)))
					{
						frameEnterList.Add(iD);
						stayEntityList.Add(iD);
						stayEntitySet.Add(iD);
					}
				}
			}
		}
		else
		{
			List<uint> cachedStayEntityList = _boundaryListenerComponent.CachedStayEntityList;
			HashSet<uint> cachedStayEntitySet = _boundaryListenerComponent.CachedStayEntitySet;
			cachedStayEntityList.Clear();
			cachedStayEntitySet.Clear();
			mCheckSet.Clear();
			for (int k = 0; k < _len; k++)
			{
				uint iD2 = _innerList[k].ID;
				if (mCheckSet.Contains(iD2))
				{
					continue;
				}
				mCheckSet.Add(iD2);
				Entity entity2 = _innerList[k];
				if (entity2 != null && (!flag || !PawnUtil.IsDead(entity2)))
				{
					cachedStayEntityList.Add(iD2);
					cachedStayEntitySet.Add(iD2);
					if (!stayEntitySet.Remove(iD2))
					{
						frameEnterList.Add(iD2);
					}
				}
			}
			foreach (uint item in stayEntitySet)
			{
				frameExitList.Add(item);
			}
			_boundaryListenerComponent.StayEntityList = cachedStayEntityList;
			_boundaryListenerComponent.CachedStayEntityList = stayEntityList;
			_boundaryListenerComponent.StayEntitySet = cachedStayEntitySet;
			_boundaryListenerComponent.CachedStayEntitySet = stayEntitySet;
		}
		_boundaryListenerComponent.LastInBoudaryTeamType = _boundaryListenerComponent.CurInBoudaryTeamType;
		if (frameExitList.Count <= 0 && frameEnterList.Count <= 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (uint stayEntity in _boundaryListenerComponent.StayEntityList)
		{
			if (TeamUtils.CheckFactionCamp(mWorld, stayEntity, ECamp.Player))
			{
				if (GamePlayStaticUtils.CheckIsVisualPlayerRole(mWorld, stayEntity))
				{
					num2++;
				}
			}
			else if (TeamUtils.CheckFactionCamp(mWorld, stayEntity, ECamp.Monster))
			{
				num++;
			}
		}
		_boundaryListenerComponent.CurMonsterTeamNum = num;
		_boundaryListenerComponent.CurPlayerTeamNum = num2;
		bool flag2 = num == 0;
		bool flag3 = num2 == 0;
		if (flag2 & flag3)
		{
			_boundaryListenerComponent.CurInBoudaryTeamType = EInBoundaryListenerTeam.NoPlayerOrMonster;
		}
		else if (flag3)
		{
			_boundaryListenerComponent.CurInBoudaryTeamType = EInBoundaryListenerTeam.OnlyMonsterTeam;
		}
		else if (flag2)
		{
			_boundaryListenerComponent.CurInBoudaryTeamType = EInBoundaryListenerTeam.OnlyPlayerTeam;
		}
		else
		{
			_boundaryListenerComponent.CurInBoudaryTeamType = EInBoundaryListenerTeam.BothPlayerAndMonster;
		}
		_boundaryListenerComponent.InBoundaryList.Clear();
		_boundaryListenerComponent.InBoundaryList.AddRange(_boundaryListenerComponent.StayEntityList);
		_collectorList.Add(_boundaryListenerComponent.BindCombatActor.AttachedEntity.ID);
		_collectorList.Add((uint)_boundaryListenerComponent.CurInBoudaryTeamType);
		_collectorList.Add((uint)frameEnterList.Count);
		_collectorList.AddRange(frameEnterList);
		_collectorList.Add((uint)frameExitList.Count);
		_collectorList.AddRange(frameExitList);
	}
}
