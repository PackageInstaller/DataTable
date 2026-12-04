using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientDirectionGuideSystem : MonoUpdateSystemBase<Game>, IEnterStateSystem, ISystem, ILeaveStateSystem
{
	private IDirectionGuideService mGuideService;

	private HashSet<uint> mSignalSet;

	private bool isOver;

	public ClientDirectionGuideSystem()
		: base((IMatcher)null)
	{
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		isOver = false;
	}

	private bool EnsureSignalSet()
	{
		if (mSignalSet == null)
		{
			mSignalSet = GetWorld()?.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.DirectionGuideSet;
		}
		if (mSignalSet == null)
		{
			return false;
		}
		mSignalSet.Clear();
		return true;
	}

	public void EnterState()
	{
		isOver = false;
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (isOver)
		{
			return;
		}
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		mGuideService = world.GetService<IDirectionGuideService>("DirectionGuideService");
		if (mGuideService == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(entity);
		if (combatActor == null)
		{
			return;
		}
		Vector3 cameraPos = combatActor.GetLogicPos().ToVector3();
		if (EnsureSignalSet())
		{
			TickTurretIndicator(cameraPos);
			TickEntityIndicator(cameraPos, EDirectionGuideLevelType.EnemyIndicator);
			TickEntityIndicatorNonFinish(cameraPos, EDirectionGuideLevelType.Interact);
			if (TickLevelTypeDirectionGuide(EDirectionGuideLevelType.StrongHoldOut, cameraPos) || TickLevelTypeDirectionGuide(EDirectionGuideLevelType.StrongHoldInner, cameraPos))
			{
				_ = 1;
			}
			else
				TickLevelTypeDirectionGuide(EDirectionGuideLevelType.LevelMission, cameraPos);
			if (mSignalSet.Count > 0)
			{
				NotifyDirectionGuideUI();
			}
			else if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DirectionGuideMultiPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("DirectionGuideMultiPanelController");
			}
		}
	}

	private bool TickLevelTypeDirectionGuide(EDirectionGuideLevelType _levelLevelType, Vector3 _cameraPos)
	{
		List<DirectionGuideDataBase> levelTypeGuideDataList = mGuideService.GetLevelTypeGuideDataList(_levelLevelType);
		if (levelTypeGuideDataList.Count == 0)
		{
			return false;
		}
		bool flag = TickDirectionGuideDataList(levelTypeGuideDataList, _cameraPos);
		if (EDirectionGuideLevelType.StrongHoldOut == _levelLevelType || EDirectionGuideLevelType.StrongHoldInner == _levelLevelType)
		{
			if (mSignalSet.Count == 0)
			{
				return false;
			}
			if (flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool TickDirectionGuideDataList(List<DirectionGuideDataBase> _navigationDataList, Vector3 _cameraPos)
	{
		bool flag = false;
		foreach (DirectionGuideDataBase _navigationData in _navigationDataList)
		{
			if (!_navigationData.LifeEnd)
			{
				flag |= TickSingleDirectionGuideData(_navigationData, _cameraPos);
			}
		}
		return flag;
	}

	private bool TickSingleDirectionGuideData(DirectionGuideDataBase _navigationData, Vector3 _cameraPos)
	{
		_navigationData.CheckFinished(_cameraPos);
		if (_navigationData.Finished || _navigationData.HangingUp)
		{
			return _navigationData.Finished;
		}
		mSignalSet.Add(_navigationData.Index);
		return false;
	}

	private bool TickEntityIndicator(Vector3 _cameraPos, EDirectionGuideLevelType targetGuideLevelType)
	{
		List<DirectionGuideDataBase> levelTypeGuideDataList = mGuideService.GetLevelTypeGuideDataList(targetGuideLevelType);
		if (levelTypeGuideDataList.Count == 0)
		{
			return false;
		}
		foreach (DirectionGuideDataBase item in levelTypeGuideDataList)
		{
			if (!item.LifeEnd)
			{
				item.CheckFinished(_cameraPos);
				if (!item.Finished && !item.HangingUp)
				{
					mSignalSet.Add(item.Index);
				}
			}
		}
		return true;
	}

	private bool TickTurretIndicator(Vector3 _cameraPos)
	{
		List<DirectionGuideDataBase> levelTypeGuideDataList = mGuideService.GetLevelTypeGuideDataList(EDirectionGuideLevelType.TurretIndicator);
		if (levelTypeGuideDataList.Count == 0)
		{
			return false;
		}
		foreach (DirectionGuideData_Turret item in levelTypeGuideDataList)
		{
			if (item == null)
			{
				continue;
			}
			if (item.IsTeamate)
			{
				if (!item.LifeEnd)
				{
					item.CheckFinished(_cameraPos);
					if (!item.Finished && !item.HangingUp)
					{
						mSignalSet.Add(item.Index);
					}
				}
			}
			else
			{
				item.CheckFinished(_cameraPos);
				if (!item.Finished && !item.HangingUp)
				{
					mSignalSet.Add(item.Index);
				}
			}
		}
		return true;
	}

	private bool TickEntityIndicatorNonFinish(Vector3 _cameraPos, EDirectionGuideLevelType targetGuideLevelType)
	{
		List<DirectionGuideDataBase> levelTypeGuideDataList = mGuideService.GetLevelTypeGuideDataList(targetGuideLevelType);
		if (levelTypeGuideDataList.Count == 0)
		{
			return false;
		}
		foreach (DirectionGuideDataBase item in levelTypeGuideDataList)
		{
			if (!item.LifeEnd)
			{
				item.CheckFinished(_cameraPos);
				if (!item.Finished && !item.HangingUp && item.CheckGuideActive(_cameraPos))
				{
					mSignalSet.Add(item.Index);
				}
			}
		}
		return true;
	}

	private void NotifyDirectionGuideUI()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DirectionGuideMultiPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("DirectionGuideMultiPanelController");
		}
	}

	public void LeaveState()
	{
		MatchPhaseBaseComponent singletonComponent = GetWorld().GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.LastMatchPhase == EGameMatchPhase.kMatchPhase3)
		{
			EnsureSignalSet();
			isOver = true;
		}
	}
}
