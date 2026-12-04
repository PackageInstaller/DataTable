using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class LevelKickPlayerOutComponent : BaseComponent
{
	public List<LevelKickPlayerOutData> DataList = new List<LevelKickPlayerOutData>();

	public override void OnReset()
	{
		DataList.Clear();
	}

	public void AddKickPlayerOutData(World _world, uint _playerEntityId, float _curTime)
	{
		foreach (LevelKickPlayerOutData data in DataList)
		{
			if (data.PlayerEntityId == _playerEntityId)
			{
				return;
			}
		}
		LevelKickPlayerOutData item = new LevelKickPlayerOutData
		{
			PlayerEntityId = _playerEntityId,
			StepEndTime = _curTime,
			CurrentStep = ELevelKickPlayerOutStep.SendMsgToClient
		};
		DataList.Add(item);
	}
}
