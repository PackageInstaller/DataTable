using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class NewInteractOccupySystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem, IExecuteSystem
{
	private IMatcher mMatcher;

	private List<uint> mTmpUintList;

	private List<uint> mStateChangeList;

	public void EnterState()
	{
		mMatcher = Matcher<Game>.AllOf<InteractOccupyComponent>().NoneOfTags(17, 18);
		mTmpUintList = CollectionPool<List<uint>, uint>.Get();
		mStateChangeList = CollectionPool<List<uint>, uint>.Get();
	}

	public void LeaveState()
	{
		CollectionPool<List<uint>, uint>.Release(mStateChangeList);
		CollectionPool<List<uint>, uint>.Release(mTmpUintList);
	}

	public void Execute()
	{
		World world = GetWorld();
		mStateChangeList.Clear();
		Entity[] entities = GetContext<Game>().GetEntities(mMatcher);
		foreach (Entity interactEntity in entities)
		{
			ExecuteEntity(world, interactEntity);
		}
		DoStateChange(world);
	}

	private void ExecuteEntity(World _world, Entity _interactEntity)
	{
		InteractOccupyComponent component = _interactEntity.GetComponent<InteractOccupyComponent, Game>();
		int num = CalcCurTeamId(_world, _interactEntity);
		if (component.CurOccupyingTeam != num)
		{
			component.CurOccupyingTeam = num;
			component.LastChangeTime = -1f;
		}
		if (-2 == num)
		{
			component.FrameChangeFix = 0;
		}
		else if (-1 == num)
		{
			TryDoAutoBack(_world, _interactEntity, component);
		}
		else if (component.RemainTeamId <= 0)
		{
			component.RemainValue = component.GetConfigChangeSpd();
			component.RemainTeamId = num;
			component.LastChangeTime = _world.CommandFrameTime;
		}
		else if (component.RemainTeamId == num)
		{
			DoAddValue(_world, _interactEntity, component);
		}
		else
		{
			DoReduceValue(_world, _interactEntity, component);
		}
	}

	private void TryDoAutoBack(World _world, Entity _interactEntiy, InteractOccupyComponent _occupyCom)
	{
		if (!_occupyCom.CheckConfigCanAutoBack())
		{
			_occupyCom.FrameChangeFix = 0;
			return;
		}
		_occupyCom.FrameChangeFix = -1;
		if (_occupyCom.RemainValue > 0)
		{
			DoReduceValue(_world, _interactEntiy, _occupyCom);
		}
	}

	private void DoReduceValue(World _world, Entity _interactEntiy, InteractOccupyComponent _occupyCom)
	{
		_occupyCom.FrameChangeFix = -1;
		if (_occupyCom.LastChangeTime < 0f)
		{
			_occupyCom.LastChangeTime = _world.CommandFrameTime;
			return;
		}
		float num = _world.CommandFrameTime - _occupyCom.LastChangeTime;
		if (num < 1f)
		{
			return;
		}
		while (num > 1f)
		{
			num--;
			_occupyCom.RemainValue -= _occupyCom.GetConfigChangeSpd();
			if (_occupyCom.RemainValue <= 0)
			{
				_occupyCom.RemainValue = 0;
				_occupyCom.ClearRemainData();
				break;
			}
		}
		_occupyCom.LastChangeTime = _world.CommandFrameTime;
	}

	private void DoAddValue(World _world, Entity _interactEntiy, InteractOccupyComponent _occupyCom)
	{
		_occupyCom.FrameChangeFix = 1;
		if (_occupyCom.LastChangeTime < 0f)
		{
			_occupyCom.LastChangeTime = _world.CommandFrameTime;
			return;
		}
		float num = _world.CommandFrameTime - _occupyCom.LastChangeTime;
		if (num < 1f)
		{
			return;
		}
		while (num > 1f)
		{
			num--;
			_occupyCom.RemainValue += _occupyCom.GetConfigChangeSpd();
			if (_occupyCom.RemainValue >= _occupyCom.GetConfigMaxCount())
			{
				OnOccupied(_world, _interactEntiy, _occupyCom);
				break;
			}
		}
		_occupyCom.LastChangeTime = _world.CommandFrameTime;
	}

	private void OnOccupied(World _world, Entity _interactEntiy, InteractOccupyComponent _occupyCom)
	{
		_occupyCom.RemainValue = _occupyCom.GetConfigMaxCount();
		if (_occupyCom.OccupiedTeamId != _occupyCom.CurOccupyingTeam)
		{
			_occupyCom.OccupiedTeamId = _occupyCom.CurOccupyingTeam;
			_occupyCom.LastChangeTime = -1f;
			_world.GetService<IMessageSystem>("MessageService").DoBroadCast(30004u, _interactEntiy.ID, _occupyCom.OccupiedTeamId, false);
			mStateChangeList.Add(_interactEntiy.ID);
		}
	}

	private void DoStateChange(World _world)
	{
		foreach (uint mStateChange in mStateChangeList)
		{
			Entity entity = _world.GetEntity(mStateChange);
			InteractOccupyComponent component = entity.GetComponent<InteractOccupyComponent, Game>();
			if (component.GetConfigOccupiedStateId() > 0)
			{
				if (component.CheckOccupiedClear())
				{
					component.ClearRemainData();
					component.CurOccupyingTeam = -1;
					component.OccupiedTeamId = -1;
				}
				PawnUtil.GetCombatActor<CombatActorInteract>(entity).ChangeHandleState(component.GetConfigOccupiedStateId(), _world.CommandFrameTime);
			}
		}
	}

	private int CalcCurTeamId(World _world, Entity _interactEntity)
	{
		BoundaryListenerComponent component = _interactEntity.GetComponent<BoundaryListenerComponent>();
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(_interactEntity);
		InteractHandleState handleStateXls = combatActor.GetHandleStateXls();
		EInBoundaryListenerTeam curInBoudaryTeamType = component.CurInBoudaryTeamType;
		int num = 0;
		int num2 = 0;
		mTmpUintList.Clear();
		foreach (uint stayEntity in component.StayEntityList)
		{
			Entity entity = _world.GetEntity(stayEntity);
			if (entity == null || !combatActor.CheckHandleEntityTypeLegal(handleStateXls, entity) || !combatActor.CheckHandleTeamCountLegal(handleStateXls, entity))
			{
				continue;
			}
			if (TeamUtils.CheckFactionCamp(_world, entity, ECamp.Player))
			{
				if (GamePlayStaticUtils.CheckIsVisualPlayerRole(_world, entity))
				{
					num2++;
					mTmpUintList.Add(stayEntity);
				}
			}
			else if (TeamUtils.CheckFactionCamp(_world, entity, ECamp.Monster))
			{
				num++;
			}
		}
		bool flag = num == 0;
		bool flag2 = num2 == 0;
		curInBoudaryTeamType = ((!(flag & flag2)) ? (flag2 ? EInBoundaryListenerTeam.OnlyMonsterTeam : (flag ? EInBoundaryListenerTeam.OnlyPlayerTeam : EInBoundaryListenerTeam.BothPlayerAndMonster)) : EInBoundaryListenerTeam.NoPlayerOrMonster);
		int num3 = -1;
		switch (curInBoudaryTeamType)
		{
		case EInBoundaryListenerTeam.NoPlayerOrMonster:
			num3 = -1;
			break;
		case EInBoundaryListenerTeam.BothPlayerAndMonster:
			num3 = -2;
			break;
		case EInBoundaryListenerTeam.OnlyMonsterTeam:
			num3 = 253;
			break;
		case EInBoundaryListenerTeam.OnlyPlayerTeam:
			foreach (uint mTmpUint in mTmpUintList)
			{
				int teamGroupId = (int)TeamUtils.GetTeamGroupId(_world, mTmpUint);
				if (-1 == num3)
				{
					num3 = teamGroupId;
				}
				else if (num3 != teamGroupId)
				{
					num3 = -2;
					break;
				}
			}
			break;
		}
		return num3;
	}
}
