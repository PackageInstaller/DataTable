using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class StrongHoldStateSwitchSystem : ExecuteSystemBase<Game>
{
	private World mWord;

	private Entity mEntity;

	private StrongHoldStateComponent mStateCom;

	private BoundaryListenerComponent mBoundaryListenerCom;

	private InteractModelDataComponent mModelDataCom;

	public StrongHoldStateSwitchSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1014);
	}

	protected override void Execute(Entity _entity)
	{
		mWord = GetWorld();
		if (mWord == null)
		{
			return;
		}
		mEntity = _entity;
		if (mEntity == null)
		{
			return;
		}
		mStateCom = _entity.GetComponent<StrongHoldStateComponent, Game>();
		if (mStateCom == null)
		{
			return;
		}
		mBoundaryListenerCom = _entity.GetComponent<BoundaryListenerComponent, Game>();
		if (mBoundaryListenerCom == null)
		{
			return;
		}
		mModelDataCom = _entity.GetComponent<InteractModelDataComponent, Game>();
		if (mModelDataCom != null)
		{
			switch (mStateCom.CurState)
			{
			case EStrongHoldStateEnum.DeActive:
				CheckStateSwitchInDeActive();
				break;
			case EStrongHoldStateEnum.Active:
				CheckStateSwitchInActive();
				break;
			case EStrongHoldStateEnum.Clear:
				break;
			}
		}
	}

	private void CheckStateSwitchInDeActive()
	{
		if (mBoundaryListenerCom.CurPlayerTeamNum != 0 && mEntity.GetEntityActor<IEntityActor>() is IStrongHold strongHold)
		{
			strongHold.OnStrongHoldStateChange(EStrongHoldStateEnum.Active);
		}
	}

	private void CheckStateSwitchInActive()
	{
		if (!(mEntity.GetEntityActor<IEntityActor>() is IStrongHold strongHold))
		{
			return;
		}
		bool flag = false;
		LevelMissionGroupComponent singletonComponent = mWord.GetSingletonComponent<LevelMissionGroupComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		foreach (int levelMissionGroup in mModelDataCom.StrongHoldInstanceXls.LevelMissionGroups)
		{
			if (singletonComponent.CheckLevelMissionGroupState(levelMissionGroup, ELevelMissionGroupState.Finished))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			strongHold.OnStrongHoldStateChange(EStrongHoldStateEnum.Clear);
			GameStrongPointEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameStrongPointEvent>();
			oneObject.count = 1;
			GameStatisEventUtil.AddEvent(mWord, oneObject);
		}
		else if (mBoundaryListenerCom.CurPlayerTeamNum > 0)
		{
			if (mStateCom.ShutDownTime > 0f)
			{
				strongHold.CloseShutDown();
			}
		}
		else if (mStateCom.ShutDownTime > 0f)
		{
			if (mStateCom.CheckShutDownEnd(mWord))
			{
				strongHold.OnStrongHoldStateChange(EStrongHoldStateEnum.DeActive);
			}
		}
		else
		{
			strongHold.OpenShutDown();
		}
	}
}
