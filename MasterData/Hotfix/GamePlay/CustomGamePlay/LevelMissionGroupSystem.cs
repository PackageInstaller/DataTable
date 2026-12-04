using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class LevelMissionGroupSystem : ExecuteSystemBase<Game>
{
	private bool mFrameDirty;

	public LevelMissionGroupSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		LevelMissionGroupComponent singletonComponent = world.GetSingletonComponent<LevelMissionGroupComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		LevelMissionComponent singletonComponent2 = world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent2 == null)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		singletonComponent.RealDoGroupStateChange(list);
		mFrameDirty = false;
		foreach (int item in list)
		{
			switch (singletonComponent.GetLevelMissionGroupCurState(item))
			{
			case ELevelMissionGroupState.Open:
				DoGroupOpen(singletonComponent2, singletonComponent.GetGroupMissionIndexSet(item));
				break;
			case ELevelMissionGroupState.CloseNotClear:
				DoGroupCloseNotClear(singletonComponent2, singletonComponent.GetGroupMissionIndexSet(item));
				break;
			case ELevelMissionGroupState.CloseAndClear:
				DoGroupCloseAndClear(singletonComponent2, singletonComponent.GetGroupMissionIndexSet(item));
				break;
			case ELevelMissionGroupState.Finished:
				DoGroupFinish(singletonComponent2, singletonComponent.GetGroupMissionIndexSet(item));
				break;
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		if (mFrameDirty)
		{
			world.GetSingletonEntity().ModifyComponent<LevelMissionComponent>(1);
		}
	}

	private void DoGroupOpen(LevelMissionComponent _missionCom, HashSet<uint> _indexSet)
	{
		if (_indexSet == null)
		{
			return;
		}
		foreach (uint item in _indexSet)
		{
			LevelMissionData levelMissionData = _missionCom.GetLevelMissionData(item);
			if (levelMissionData != null && ELevelMissionState.Active != levelMissionData.State)
			{
				levelMissionData.DoActive();
				_missionCom.ModifyLevelMission(levelMissionData);
				mFrameDirty = true;
			}
		}
	}

	private void DoGroupCloseNotClear(LevelMissionComponent _missionCom, HashSet<uint> _indexSet)
	{
		if (_indexSet == null)
		{
			return;
		}
		foreach (uint item in _indexSet)
		{
			LevelMissionData levelMissionData = _missionCom.GetLevelMissionData(item);
			if (levelMissionData != null && ELevelMissionState.HangingUp != levelMissionData.State)
			{
				levelMissionData.DoHangingUp(_clearData: false);
				_missionCom.ModifyLevelMission(levelMissionData);
				mFrameDirty = true;
			}
		}
	}

	private void DoGroupCloseAndClear(LevelMissionComponent _missionCom, HashSet<uint> _indexSet)
	{
		if (_indexSet == null)
		{
			return;
		}
		foreach (uint item in _indexSet)
		{
			LevelMissionData levelMissionData = _missionCom.GetLevelMissionData(item);
			if (levelMissionData != null && ELevelMissionState.HangingUp != levelMissionData.State)
			{
				levelMissionData.DoHangingUp(_clearData: true);
				_missionCom.ModifyLevelMission(levelMissionData);
				mFrameDirty = true;
			}
		}
	}

	private void DoGroupFinish(LevelMissionComponent _missionCom, HashSet<uint> _indexSet)
	{
		if (_indexSet == null)
		{
			return;
		}
		foreach (uint item in _indexSet)
		{
			LevelMissionData levelMissionData = _missionCom.GetLevelMissionData(item);
			if (levelMissionData != null && ELevelMissionState.Clear != levelMissionData.State)
			{
				levelMissionData.DoClear();
				_missionCom.ModifyLevelMission(levelMissionData);
				mFrameDirty = true;
			}
		}
	}
}
