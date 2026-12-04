using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelElevatorComponent : LevelEntityBaseComponent
{
	private int _targetFloor;

	private GameObject[] _fenceObjs;

	private LevelEntityAudioComponent _audioComponent;

	private uint _delayTimer;

	public new LevelPlayRealityEntity entity { get; protected set; }

	public EntityParamElevator elevator { get; protected set; }

	public int floor { get; private set; }

	public override uint MaxStore => 10u;

	public override void OnCreate(TEntity entity)
	{
		this.entity = entity as LevelPlayRealityEntity;
		_audioComponent = entity.GetComponent<LevelEntityAudioComponent>(ETComponentType.EntityAudio);
	}

	public void InitElevatorEntity(EntityParamElevator entityParamElevator)
	{
		elevator = entityParamElevator;
		LevelPlayRegionController regionCtrl = Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl;
		floor = CalcCurFloor();
		_fenceObjs = regionCtrl.elevatorFenceCtrl.InitFence(entity, elevator.floors);
		GameObject[] fenceObjs = _fenceObjs;
		if (fenceObjs != null)
		{
			fenceObjs[floor]?.SetActive(value: false);
		}
	}

	private int CalcCurFloor()
	{
		DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
		int num = int.MaxValue;
		int result = -1;
		for (int i = 0; i < elevator.floors.Count; i++)
		{
			ElevatorFloorData elevatorFloorData = elevator.floors.get_Item(i);
			IQIGame.Onigao.Framework.Vector3Int vector3Int = new IQIGame.Onigao.Framework.Vector3Int((int)dynLevelEntity.x, (int)dynLevelEntity.y, (int)dynLevelEntity.z);
			int sqrMagnitude = (elevatorFloorData.position - vector3Int).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = i;
			}
		}
		return result;
	}

	public void SetTargetFloor(int floor)
	{
		_targetFloor = floor;
	}

	public void OnMoveStateChange(bool isStopped, bool playAudio = true)
	{
		if (!isStopped)
		{
			GameObject[] fenceObjs = _fenceObjs;
			if (fenceObjs != null)
			{
				fenceObjs[floor]?.SetActive(value: true);
			}
			if (playAudio)
			{
				PlayAudioOnStart().Forget();
			}
			return;
		}
		floor = _targetFloor;
		_targetFloor = 0;
		GameObject[] fenceObjs2 = _fenceObjs;
		if (fenceObjs2 != null)
		{
			fenceObjs2[floor]?.SetActive(value: false);
		}
		if (playAudio)
		{
			PlayAudioOnArrive();
		}
	}

	private async UniTaskVoid PlayAudioOnStart()
	{
		if (_audioComponent != null)
		{
			if (_delayTimer != 0)
			{
				_delayTimer.StopTimer();
				_delayTimer = 0u;
			}
			CfgPhysicalEntity cfgEntity = entity.cfgEntity;
			_audioComponent.PlaySoundEffect(cfgEntity.ElevatorStartAudio);
			try
			{
				_delayTimer = ManagerCenter.Timer.StartOneTimer(0.5f);
				await _delayTimer.AwaitTimer();
				_audioComponent.PlayLoopAudio(cfgEntity.ElevatorRunAudio);
			}
			catch (OperationCanceledException)
			{
			}
			_delayTimer = 0u;
		}
	}

	private void PlayAudioOnArrive()
	{
		if (_audioComponent != null)
		{
			if (_delayTimer != 0)
			{
				_delayTimer.StopTimer();
				_delayTimer = 0u;
			}
			_audioComponent.RecoverBuildInLoopAudio(entity.cfgEntity.ElevatorRunAudio);
			_audioComponent.PlaySoundEffect(entity.cfgEntity.ElevatorArriveAudio);
		}
	}

	public void OnServiceRefreshY()
	{
		floor = CalcCurFloor();
		OnMoveStateChange(isStopped: true, playAudio: false);
	}

	public override void OnPoolReset()
	{
		entity = null;
		elevator = null;
		floor = 0;
		_fenceObjs = null;
		_audioComponent = null;
		if (_delayTimer != 0)
		{
			_delayTimer.StopTimer();
			_delayTimer = 0u;
		}
		_targetFloor = 0;
	}
}
