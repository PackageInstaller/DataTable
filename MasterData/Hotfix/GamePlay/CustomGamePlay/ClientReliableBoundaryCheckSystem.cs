using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientReliableBoundaryCheckSystem : ExecuteSystemBase<Game>
{
	private World mWorld;

	private HashSet<uint> mCheckSet;

	public ClientReliableBoundaryCheckSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1020);
		mCheckSet = new HashSet<uint>();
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
		ClientCheckBoundaryListenerComponent component = _entity.GetComponent<ClientCheckBoundaryListenerComponent, Game>();
		if (component == null)
		{
			return;
		}
		BoundaryListenerComponent component2 = _entity.GetComponent<BoundaryListenerComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		foreach (uint item in component.InnerSet)
		{
			Entity entity = mWorld.GetEntity(item);
			if (entity != null)
			{
				list.Add(entity);
			}
		}
		ApplyBoundaryCheckResult(component2, list.Count, list);
		foreach (uint frameExit in component2.FrameExitList)
		{
			component.Remove(frameExit);
		}
		CollectionPool<List<Entity>, Entity>.Release(list);
	}

	private void ApplyBoundaryCheckResult(BoundaryListenerComponent _boundaryListenerComponent, int _len, List<Entity> _innerList)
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
					if (entity != null && !PawnUtil.IsDead(entity))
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
				if (entity2 != null && !PawnUtil.IsDead(entity2))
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
		int num = 0;
		int num2 = 0;
		foreach (uint stayEntity in _boundaryListenerComponent.StayEntityList)
		{
			if (TeamUtils.CheckFactionCamp(mWorld, stayEntity, ECamp.Player))
			{
				num2++;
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
		if (frameExitList.Count > 0 || frameEnterList.Count > 0)
		{
			_boundaryListenerComponent.InBoundaryList.Clear();
			_boundaryListenerComponent.InBoundaryList.AddRange(_boundaryListenerComponent.StayEntityList);
		}
	}
}
