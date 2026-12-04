using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class InteractBoundaryStaySystem : ExecuteSystemBase<Game>
{
	private World mWorld;

	private Entity mInteractEntity;

	private uint mInteractTeamId;

	private InteractHandleStateComponent mHandleStateCom;

	private BoundaryListenerComponent mBoundaryListenerCom;

	public InteractBoundaryStaySystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, InteractHandleStateComponent>.value, ComponentIndex<Game, BoundaryListenerComponent>.value);
	}

	protected override void Execute(Entity _interacteEntity)
	{
		mWorld = GetWorld();
		if (mWorld != null)
		{
			mInteractEntity = _interacteEntity;
			if (mInteractEntity != null)
			{
				mInteractTeamId = TeamUtils.GetTeamGroupId(mWorld, mInteractEntity);
				mHandleStateCom = _interacteEntity.GetComponent<InteractHandleStateComponent, Game>();
				mBoundaryListenerCom = _interacteEntity.GetComponent<BoundaryListenerComponent, Game>();
				TickCommon();
				TickTeam();
				TickEnemy();
			}
		}
	}

	private void TickCommon()
	{
		if (mHandleStateCom.EnterAddPassiveSkillGroupList != mHandleStateCom.NextEnterAddPassiveSkillGroupList || mHandleStateCom.MaskBuffTagContainer != mHandleStateCom.NextMaskBuffTagContainer)
		{
			ProcessExitRemovePassive(mBoundaryListenerCom.StayEntityList, mHandleStateCom.EnterAddPassiveSkillGroupList);
			mHandleStateCom.EnterAddPassiveSkillGroupList = mHandleStateCom.NextEnterAddPassiveSkillGroupList;
			ProcessEnterAddPassive(mBoundaryListenerCom.StayEntityList, mHandleStateCom.EnterAddPassiveSkillGroupList);
			mHandleStateCom.MaskBuffTagContainer = mHandleStateCom.NextMaskBuffTagContainer;
			ProcessEnterRemoveTagBuff(mBoundaryListenerCom.StayEntityList);
		}
		else
		{
			ProcessEnterAddPassive(mBoundaryListenerCom.FrameEnterList, mHandleStateCom.EnterAddPassiveSkillGroupList);
			ProcessEnterRemoveTagBuff(mBoundaryListenerCom.FrameEnterList);
			ProcessExitRemovePassive(mBoundaryListenerCom.FrameExitList, mHandleStateCom.ExitRemovePassiveSkillGroupList);
		}
	}

	private void TickTeam()
	{
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		if (mHandleStateCom.EnterAddPassiveSkillGroupList_Team != mHandleStateCom.NextEnterAddPassiveSkillGroupList_Team)
		{
			CollectEntityIdList(mBoundaryListenerCom.StayEntityList, list, _isMyTeam: true);
			ProcessExitRemovePassive(list, mHandleStateCom.EnterAddPassiveSkillGroupList_Team);
			mHandleStateCom.EnterAddPassiveSkillGroupList_Team = mHandleStateCom.NextEnterAddPassiveSkillGroupList_Team;
			ProcessEnterAddPassive(list, mHandleStateCom.EnterAddPassiveSkillGroupList_Team);
			CollectionPool<List<uint>, uint>.Release(list);
		}
		else
		{
			CollectEntityIdList(mBoundaryListenerCom.FrameEnterList, list, _isMyTeam: true);
			ProcessEnterAddPassive(list, mHandleStateCom.EnterAddPassiveSkillGroupList_Team);
			CollectEntityIdList(mBoundaryListenerCom.FrameExitList, list, _isMyTeam: true);
			ProcessExitRemovePassive(list, mHandleStateCom.ExitRemovePassiveSkillGroupList_Team);
			CollectionPool<List<uint>, uint>.Release(list);
		}
	}

	private void TickEnemy()
	{
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		if (mHandleStateCom.EnterAddPassiveSkillGroupList_Enemy != mHandleStateCom.NextEnterAddPassiveSkillGroupList_Enemy)
		{
			CollectEntityIdList(mBoundaryListenerCom.StayEntityList, list, _isMyTeam: false);
			ProcessExitRemovePassive(list, mHandleStateCom.EnterAddPassiveSkillGroupList_Enemy);
			mHandleStateCom.EnterAddPassiveSkillGroupList_Enemy = mHandleStateCom.NextEnterAddPassiveSkillGroupList_Enemy;
			ProcessEnterAddPassive(list, mHandleStateCom.EnterAddPassiveSkillGroupList_Enemy);
			CollectionPool<List<uint>, uint>.Release(list);
		}
		else
		{
			CollectEntityIdList(mBoundaryListenerCom.FrameEnterList, list, _isMyTeam: false);
			ProcessEnterAddPassive(list, mHandleStateCom.EnterAddPassiveSkillGroupList_Enemy);
			CollectEntityIdList(mBoundaryListenerCom.FrameExitList, list, _isMyTeam: false);
			ProcessExitRemovePassive(list, mHandleStateCom.ExitRemovePassiveSkillGroupList_Enemy);
			CollectionPool<List<uint>, uint>.Release(list);
		}
	}

	private void CollectEntityIdList(List<uint> _originalList, List<uint> _recvList, bool _isMyTeam)
	{
		_recvList.Clear();
		foreach (uint _original in _originalList)
		{
			if (TeamUtils.GetTeamGroupId(mWorld, _original) == mInteractTeamId == _isMyTeam)
			{
				_recvList.Add(_original);
			}
		}
	}

	private void ProcessEnterAddPassive(List<uint> _entityIdList, List<int> _passiveSkillGroupList)
	{
		if (_passiveSkillGroupList == null || _passiveSkillGroupList.Count == 0)
		{
			return;
		}
		foreach (uint _entityId in _entityIdList)
		{
			foreach (int _passiveSkillGroup in _passiveSkillGroupList)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = mInteractEntity.ID;
				passiveGroupFromParams.TargetEntityID = _entityId;
				passiveGroupFromParams.PassiveGroupID = _passiveSkillGroup;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(mWorld, pParams, null, isServerPawnSetup: false, EPassiveGroupSource.Interact);
			}
		}
	}

	private void ProcessEnterRemoveTagBuff(List<uint> _entityIdList)
	{
		GamePlayTagContainerCfg maskBuffTagContainer = mHandleStateCom.MaskBuffTagContainer;
		foreach (uint _entityId in _entityIdList)
		{
			if (maskBuffTagContainer != null)
			{
				BuffUtils.RemoveBuffFromEntityByTag(mWorld, _entityId, maskBuffTagContainer, EGamePlayTagMatchType.HasAny);
			}
		}
	}

	private void ProcessExitRemovePassive(List<uint> _entityIdList, List<int> _passiveSkillGroupList)
	{
		if (_passiveSkillGroupList == null || _passiveSkillGroupList.Count == 0)
		{
			return;
		}
		foreach (uint _entityId in _entityIdList)
		{
			foreach (int _passiveSkillGroup in _passiveSkillGroupList)
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(mWorld, _entityId, mInteractEntity.ID, _passiveSkillGroup);
			}
		}
	}
}
