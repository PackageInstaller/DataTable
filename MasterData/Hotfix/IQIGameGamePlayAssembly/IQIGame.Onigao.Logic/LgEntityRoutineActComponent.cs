using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

[Obsolete]
public class LgEntityRoutineActComponent : LogicBaseEntityComponent, IInterruptibleComponent
{
	private static int _checkFrameDuration = 3;

	private LevelEntity _entity;

	private List<LevelEntity> _notifyEntityList;

	private LgNpcNavAssistantComponent _navCom;

	private object _curActCfg;

	private int _actStartFrame;

	private int _checkElapsedFrame;

	public override uint MaxStore => 50u;

	public bool isPausing { get; private set; }

	public bool isActive { get; private set; }

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
		_notifyEntityList = new List<LevelEntity> { _entity };
	}

	private bool CalcIsInHouse()
	{
		bool result = false;
		Vector3Logic position = _entity.position;
		LevelRegion region = _entity.region;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		region.terrain.BvhSearchEntity(list, position, _entity.triggerRectBoxSize, 0);
		foreach (LevelEntity item in list)
		{
			if (item != _entity && item.HasDynamicParam(EntityDynamicParamType.House) && item.IsContains(position) && item.IsInTriggerRectHeightRange(position))
			{
				result = true;
				break;
			}
		}
		ListPool<LevelEntity>.Put(list);
		return result;
	}

	public void Play(int actId)
	{
		StopComponentBehav();
		if (actId > 0)
		{
			_navCom = _entity.AddComponent<LgNpcNavAssistantComponent>();
			if (_curActCfg == null)
			{
				LogicLog.LogError($"找不到循环表演(RoutineAct)配置，id：{actId}");
			}
			else if (_entity.isAvailable)
			{
				Active();
			}
		}
	}

	public void Active()
	{
		if (!isActive && _curActCfg != null)
		{
			DoAction();
			isActive = true;
		}
	}

	private void DoAction()
	{
	}

	private bool IsCurActComplete()
	{
		return false;
	}

	public void Pause()
	{
		if (!isPausing)
		{
			isPausing = true;
		}
	}

	public void Resume()
	{
		if (isPausing)
		{
			isPausing = false;
		}
	}

	private void PlayEntityAnimation(int id)
	{
		_actStartFrame = _entity.region.level.levelFrame;
		_entity.region.NotifyPlayEntityAnimAction(null, _notifyEntityList, id, isOneTime: true);
	}

	private void NextMove()
	{
	}

	public override void LogicOnUpdate()
	{
		if (_curActCfg == null || isPausing || _entity.isFreeze)
		{
			return;
		}
		_checkElapsedFrame++;
		if (_checkElapsedFrame >= _checkFrameDuration)
		{
			_checkElapsedFrame = 0;
			if (IsCurActComplete())
			{
				NextMove();
			}
		}
	}

	public override void StopComponentBehav()
	{
		if (_navCom != null)
		{
			_navCom.StopAndDestroy();
			_navCom = null;
		}
		_checkElapsedFrame = 0;
		_actStartFrame = 0;
		_curActCfg = null;
		isActive = false;
		isPausing = false;
	}

	public override void OnRelease()
	{
		_entity = null;
		_notifyEntityList = null;
	}
}
