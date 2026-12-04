using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[ResetSingleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class GameSurrenderComponent : BaseComponent
{
	public VersionList<EGameSurrenderState> TeamSurrenderStateList = new VersionList<EGameSurrenderState>();

	public VersionList<float> TeamSurrenderTimeList = new VersionList<float>();

	public VersionList<uint> TeamSurrenderRecord = new VersionList<uint>();

	[DontSerialize]
	public Dictionary<uint, EGameSurrenderValueEnum> FrameVoteDic = new Dictionary<uint, EGameSurrenderValueEnum>();

	[DontSerialize]
	public float SurrenderOpenTime = -1f;

	public EGameSurrenderState GetTeamSurrenderStateByTeam(uint _teamGroupId)
	{
		int index = (int)(_teamGroupId - 1);
		return TeamSurrenderStateList.get_Item(index);
	}

	public EGameSurrenderState GetTeamSurrenderStateByPlayer(World _world, uint _playerEntityId)
	{
		if (!LevelUtils.ChecKWorldValid(_world))
		{
			return EGameSurrenderState.CannotSurrender;
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(_world, _playerEntityId);
		return GetTeamSurrenderStateByTeam(teamGroupId);
	}

	public bool CheckTeamSurrenderStateByTeam(World _world, uint _teamGroupId, EGameSurrenderState _checkState)
	{
		return _checkState == GetTeamSurrenderStateByTeam(_teamGroupId);
	}

	public bool CheckTeamSurrenderStateByPlayer(World _world, uint _playerEntityId, EGameSurrenderState _checkState)
	{
		return _checkState == GetTeamSurrenderStateByPlayer(_world, _playerEntityId);
	}

	public override void OnReset()
	{
		TeamSurrenderStateList.Clear();
		TeamSurrenderTimeList.Clear();
		TeamSurrenderRecord.Clear();
		FrameVoteDic.Clear();
		SurrenderOpenTime = -1f;
	}
}
