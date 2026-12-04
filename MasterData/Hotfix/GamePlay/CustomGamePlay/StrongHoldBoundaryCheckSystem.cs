using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class StrongHoldBoundaryCheckSystem : ExecuteSystemBase<Game>
{
	private World mWorld;

	private IMatcher mPlayerMatcher;

	private HashSet<uint> mCheckSet;

	private uint mLogEntityId;

	public StrongHoldBoundaryCheckSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1014);
		mPlayerMatcher = CommonMatcher.AllPawnNotOBMatcher;
		mCheckSet = new HashSet<uint>();
	}

	private void Print(string _str)
	{
		_ = 17170441;
		_ = mLogEntityId;
	}

	protected override void Execute(Entity _entity)
	{
		if (_entity == null)
		{
			return;
		}
		mWorld = GetWorld();
		if (mWorld == null)
		{
			return;
		}
		BoundaryListenerComponent component = _entity.GetComponent<BoundaryListenerComponent, Game>();
		if (component != null && component.ListenerShape == EBoundaryListenerShape.None)
		{
			return;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		Entity[] entities = m_Context.GetGroup(mPlayerMatcher).GetEntities();
		if (entities.Length == 0)
		{
			ApplyBoundaryCheckResult(component, 0, null, list);
		}
		else
		{
			int num = 0;
			List<Entity> list2 = CollectionPool<List<Entity>, Entity>.Get();
			List<uint> list3 = CollectionPool<List<uint>, uint>.Get();
			Entity[] array = entities;
			foreach (Entity entity in array)
			{
				Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(mWorld, entity.ID);
				if (!component.CalcInBoundaryMathematically(mWorld, playerControlRole, _ignoreHeight: true))
				{
					continue;
				}
				GamePlayStaticUtils.GetPlayerControlRoleList(mWorld, entity.ID, list3);
				foreach (uint item in list3)
				{
					Entity entity2 = mWorld.GetEntity(item);
					if (entity2 != null)
					{
						list2.Add(entity2);
						num++;
					}
				}
			}
			ApplyBoundaryCheckResult(component, num, list2, list);
			CollectionPool<List<uint>, uint>.Release(list3);
			CollectionPool<List<Entity>, Entity>.Release(list2);
		}
		if (list.Count > 0)
		{
			BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable = ReliableMsgManager.Alloc(ReliableEventIndex<BoundaryListenerChangeS2CReliable>.Index) as BoundaryListenerChangeS2CReliable;
			boundaryListenerChangeS2CReliable.InBoundaryChangeList.AddRange(list);
			ReliableEventUtil.ServerSendReliableEvent(mWorld, boundaryListenerChangeS2CReliable);
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private void ApplyBoundaryCheckResult(BoundaryListenerComponent _boundaryListenerComponent, int _len, List<Entity> _innerList, List<uint> _collectorList)
	{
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
					if (entity != null)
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
				if (entity2 != null)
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
		bool flag = num == 0;
		bool flag2 = num2 == 0;
		if (flag & flag2)
		{
			_boundaryListenerComponent.CurInBoudaryTeamType = EInBoundaryListenerTeam.NoPlayerOrMonster;
		}
		else if (flag2)
		{
			_boundaryListenerComponent.CurInBoudaryTeamType = EInBoundaryListenerTeam.OnlyMonsterTeam;
		}
		else if (flag)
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
