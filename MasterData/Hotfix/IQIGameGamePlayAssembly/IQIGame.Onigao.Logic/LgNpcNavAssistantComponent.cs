using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class LgNpcNavAssistantComponent : LogicBaseEntityComponent
{
	private LevelEntity _entity;

	private int _restartNavFrame = -1;

	private bool _isEnabled;

	private Queue<LogicLevelMoveParam> _navPosQueue = new Queue<LogicLevelMoveParam>();

	private bool _manageSelf;

	private bool _triggerNavEndService;

	private bool _isWaitingHero;

	public bool needWaitHero { get; private set; }

	public bool isNavigating
	{
		get
		{
			if (_entity != null)
			{
				return _entity.navigator.isNavigating;
			}
			return false;
		}
	}

	public bool navIsComplete
	{
		get
		{
			if (_navPosQueue.Count == 0)
			{
				return !isNavigating;
			}
			return false;
		}
	}

	public Vector3Int finalDestination { get; private set; }

	public override uint MaxStore => 2u;

	public bool combinedWithOtherComponent => !_manageSelf;

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
		_isEnabled = true;
	}

	public void TryStartNav(LogicLevelMoveParam[] posList, bool needWaitHero, bool manageSelf = false)
	{
		if (!navIsComplete)
		{
			EndNav();
		}
		finalDestination = posList[posList.Length - 1].destination;
		_navPosQueue.Clear();
		for (int i = 0; i < posList.Length; i++)
		{
			_navPosQueue.Enqueue(posList[i]);
		}
		this.needWaitHero = needWaitHero;
		NavToNextPos();
		_manageSelf = manageSelf;
		if (manageSelf)
		{
			_triggerNavEndService = true;
			_entity.region.RecordNavEntity(_entity);
			_entity.SetInteractType(0, syncToClientIfChanged: true);
		}
	}

	public void EndNav()
	{
		EndNav(_entity.position);
	}

	public void EndNav(Vector3Logic stopPos)
	{
		_navPosQueue?.Clear();
		_restartNavFrame = -1;
		StopNavigation(stopPos);
	}

	private void NavToNextPos()
	{
		if (_navPosQueue.Count > 0)
		{
			LogicLevelMoveParam moveParam = _navPosQueue.Dequeue();
			StartNavigation(moveParam);
		}
	}

	public override void LogicOnUpdate()
	{
		if (!_isEnabled && _isWaitingHero && !IsHeroTooFar())
		{
			_isWaitingHero = false;
			SetNavEnabled(isEnabled: true, 2);
		}
		if (_isEnabled)
		{
			if (_restartNavFrame > 0)
			{
				_restartNavFrame--;
			}
			if (_restartNavFrame != -1 && _restartNavFrame <= 0)
			{
				SetNavActive(value: true);
				_restartNavFrame = -1;
			}
			else if (!isNavigating && _navPosQueue.Count > 0)
			{
				NavToNextPos();
			}
			if (needWaitHero && IsHeroTooFar())
			{
				SetNavEnabled(isEnabled: false);
				_isWaitingHero = true;
			}
			if (_manageSelf && navIsComplete)
			{
				StopAndDestroy(triggerService: true, _entity.position);
			}
		}
	}

	public void StopAndDestroy()
	{
		StopAndDestroy(triggerService: false, _entity.position);
	}

	public void StopAndDestroy(bool triggerService, Vector3Logic stopPos)
	{
		_triggerNavEndService = triggerService;
		if (!navIsComplete)
		{
			EndNav(stopPos);
		}
		_entity.RemoveComponent<LgNpcNavAssistantComponent>();
	}

	public bool IsHeroTooFar()
	{
		LevelHeroEntity closestHero = LgLevelEntityUtil.GetClosestHero(_entity);
		if (closestHero == null)
		{
			return true;
		}
		return (closestHero.player.entity.position - _entity.position).sqrMagnitude > 250000f;
	}

	public override void StopComponentBehav()
	{
		if (_manageSelf)
		{
			_entity.region.RemoveNavEntityRecord(_entity);
			_entity.RecoverInteractType(syncToClientIfChanged: true);
		}
		if (_triggerNavEndService)
		{
			_triggerNavEndService = false;
			_entity.TryTriggerService(null, ServiceTriggerType.EntityStopNavigation);
		}
	}

	public override void OnRelease()
	{
		_isEnabled = false;
		finalDestination = default;
		_manageSelf = false;
		_entity = null;
		_restartNavFrame = -1;
		_triggerNavEndService = false;
		needWaitHero = false;
		_isWaitingHero = false;
	}

	public void SetNavEnabled(bool isEnabled, int enableSecDelay = 0)
	{
		if (_isEnabled != isEnabled)
		{
			_isEnabled = isEnabled;
			_restartNavFrame = -1;
			if (!isEnabled)
			{
				SetNavActive(value: false);
			}
			else if (enableSecDelay > 0)
			{
				_restartNavFrame = enableSecDelay * 30;
			}
			else
			{
				SetNavActive(value: true);
			}
		}
	}

	private void StartNavigation(LogicLevelMoveParam moveParam)
	{
		_entity.StartNavigation(moveParam.destination, (int)Math.Round((float)_entity.moveSpeed * moveParam.speedRatio));
	}

	private void SetNavActive(bool value)
	{
		_entity.navigator.SetActive(value);
	}

	private void StopNavigation(Vector3Logic stopPos)
	{
		if (isNavigating)
		{
			_entity.StopNavigation(resetSpeed: true, stopPos);
		}
	}
}
