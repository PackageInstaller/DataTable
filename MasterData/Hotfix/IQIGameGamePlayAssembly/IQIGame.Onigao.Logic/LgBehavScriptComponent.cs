using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class LgBehavScriptComponent : LogicBaseEntityComponent, IInterruptibleComponent
{
	private static int _checkFrameDuration = 3;

	private LevelEntity _entity;

	private List<LevelEntity> _notifyEntityList;

	private Vector3Logic _initEntityPos;

	private ConfigBehavScript _scriptCfg;

	private ConfigBehavScriptNode _curNode;

	private LgNpcNavAssistantComponent _navCom;

	private int _checkElapsedFrame;

	private int _stopAnimLeftFrame;

	private int _stopDelayLeftFrame = -1;

	private int _loopStartNodePlayedCount;

	private int _curActionIndex;

	private int _hideLeftFrame;

	public override uint MaxStore => 50u;

	public bool isActive { get; private set; }

	public bool isPausing { get; private set; }

	public event Action<string> onSwitchToNextScript;

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
		_notifyEntityList = new List<LevelEntity> { _entity };
		_initEntityPos = _entity.position;
	}

	public void Play(string behavScriptName)
	{
		StopComponentBehav();
		if (!string.IsNullOrEmpty(behavScriptName) && _entity.isAvailable)
		{
			isActive = true;
			_scriptCfg = LogicHelper.GetBehavScript(behavScriptName);
			ToNextNode(_scriptCfg.GetStartNode());
		}
	}

	private void ToNextNode(ConfigBehavScriptNode node)
	{
		_curNode = node;
		_curActionIndex = 0;
		if (node is ConfigBSNodeTemporaryHide configBSNodeTemporaryHide)
		{
			_hideLeftFrame = ((configBSNodeTemporaryHide.duration > 0) ? Math.Max(1, LgLevelConvertUtil.MillisecToFrame(configBSNodeTemporaryHide.duration)) : 0);
			_entity.SetTemporarilyHidden(_hideLeftFrame > 0 || configBSNodeTemporaryHide.targetPosition != Vector3Int.zero);
			if (_hideLeftFrame == 0)
			{
				CompleteTemporaryHide(configBSNodeTemporaryHide);
			}
		}
		else if (node is ConfigBSNodeAnimation cfgAnim)
		{
			_curActionIndex = CalcRandomActionIndex(cfgAnim);
			var (actionCid, milliSecDuration) = GetActionAndDuration(cfgAnim, _curActionIndex);
			PlayAnimation(actionCid, milliSecDuration);
		}
		else if (node is ConfigBSNodeTeleport configBSNodeTeleport)
		{
			if (!Teleport(configBSNodeTeleport.targetPosition))
			{
				LogicLog.LogError($"实体[{_entity.mcid}]行为脚本瞬移节点[{node.id}]失败，目标点：{configBSNodeTeleport.targetPosition}，脚本停止。");
				StopComponentBehav();
			}
		}
		else
		{
			if (!(node is ConfigBSNodeNavigation configBSNodeNavigation))
			{
				return;
			}
			SetAnimation(0);
			Vector3Logic vector3Logic = (configBSNodeNavigation.isRelativePos ? _initEntityPos : Vector3Logic.zero);
			LogicLevelMoveParam[] array = new LogicLevelMoveParam[configBSNodeNavigation.targetPosList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				LogicLevelMoveParam logicLevelMoveParam = default;
				Vector3Int vector3Int = configBSNodeNavigation.targetPosList.get_Item(i);
				logicLevelMoveParam.destination = vector3Logic + (Vector3Logic)vector3Int;
				float speedRatio;
				if (configBSNodeNavigation.speedRatios == null || configBSNodeNavigation.speedRatios.Count == 0)
				{
					speedRatio = 1f;
				}
				else
				{
					speedRatio = ((configBSNodeNavigation.speedRatios.Count == 1) ? configBSNodeNavigation.speedRatios.get_Item(0) : configBSNodeNavigation.speedRatios.get_Item(i));
				}
				logicLevelMoveParam.speedRatio = speedRatio;
				array[i] = logicLevelMoveParam;
			}
			if (_navCom == null)
			{
				_navCom = _entity.AddComponent<LgNpcNavAssistantComponent>();
			}
			_navCom.TryStartNav(array, needWaitHero: false);
		}
	}

	private bool Teleport(Vector3Logic targetPosition)
	{
		LevelRegionTerrain terrain = _entity.region.terrain;
		if (!terrain.FindNearestPoint(targetPosition, out var realEndPos))
		{
			return false;
		}
		if (_navCom != null)
		{
			LgNpcNavAssistantComponent navCom = _navCom;
			_navCom = null;
			navCom.StopAndDestroy();
		}
		if (_entity.navigator.isNavigating)
		{
			LogicLog.LogError($"实体[{_entity.mcid}]仍有其他导航持有位置，不能执行行为脚本瞬移。");
			return false;
		}
		if (_entity.isNavAgent && !terrain.TeleportAgentTo(_entity.ObstacleId, realEndPos))
		{
			return false;
		}
		_entity.UpdateMove(realEndPos, EntityMoveDirType.KeepRotation);
		SetAnimation(0);
		_entity.region.NotifySyncMove(null, LevelMoveReason.TeleportNoEffect, LevelEntityType.Normal, _entity, realEndPos, realEndPos, null, 0f, EntityMoveDirType.KeepRotation);
		return true;
	}

	private int CalcRandomActionIndex(ConfigBSNodeAnimation cfgAnim)
	{
		int bound = cfgAnim.extraActionCids.Count + 1;
		return _entity.region.level.random.randomInt(bound);
	}

	private (int actionCid, int duration) GetActionAndDuration(ConfigBSNodeAnimation cfgAnim, int index)
	{
		int item = cfgAnim.actionCid;
		int item2 = cfgAnim.duration;
		if (index > 0)
		{
			if (cfgAnim.extraActionCids == null || cfgAnim.extraDurations == null || cfgAnim.extraActionCids.Count != cfgAnim.extraDurations.Count)
			{
				LogicLog.LogError($"实体[{_entity.mcid}]（region：{(_entity.region?.CfgRegionInstance?.Id).GetValueOrDefault()}）的行为脚本动作节点的额外动作长度与额外动作时长长度不一致。actionCid: {cfgAnim.actionCid}, duration: {cfgAnim.duration}");
			}
			item = cfgAnim.extraActionCids.get_Item(index - 1);
			item2 = cfgAnim.extraDurations.get_Item(index - 1);
		}
		return (actionCid: item, duration: item2);
	}

	private void PlayAnimation(int actionCid, int milliSecDuration)
	{
		SetAnimation(actionCid);
		_stopAnimLeftFrame = LgLevelConvertUtil.MillisecToFrame(milliSecDuration);
	}

	private void SetAnimation(int actionCid)
	{
		int num = actionCid;
		if (num != 0)
		{
			num = TableCenter.entityAnimAction.Get(actionCid).GetActualSaveId();
		}
		_entity.curAnimationCid = num;
		_entity.region.NotifyPlayEntityAnimAction(null, _notifyEntityList, actionCid, isOneTime: false);
	}

	public override void LogicOnUpdate()
	{
		if (_curNode == null || isPausing || _entity.isFreeze || (_hideLeftFrame > 0 && --_hideLeftFrame == 0 && !CompleteTemporaryHide((ConfigBSNodeTemporaryHide)_curNode)))
		{
			return;
		}
		if (_stopAnimLeftFrame > 0)
		{
			_stopAnimLeftFrame--;
		}
		if (_stopDelayLeftFrame > 0)
		{
			_stopDelayLeftFrame--;
		}
		_checkElapsedFrame++;
		if (_checkElapsedFrame < _checkFrameDuration)
		{
			return;
		}
		_checkElapsedFrame = 0;
		if (_stopDelayLeftFrame != -1)
		{
			if (_stopDelayLeftFrame <= 0)
			{
				_stopDelayLeftFrame = -1;
				if (!_scriptCfg.nodes.TryGetValue(_curNode.nextId, out var value))
				{
					LogicLog.LogError($"找不到下一个节点id：{_curNode.nextId}");
					StopComponentBehav();
				}
				else
				{
					ToNextNode(value);
				}
			}
		}
		else if (IsCurActComplete())
		{
			int loopStartId = _scriptCfg.GetLoopStartId();
			if (_curNode.id == loopStartId)
			{
				_loopStartNodePlayedCount++;
			}
			if (_curNode.nextId > 0 && (_scriptCfg.loopCount <= 0 || _curNode.nextId != loopStartId || _loopStartNodePlayedCount < _scriptCfg.loopCount))
			{
				_stopDelayLeftFrame = LgLevelConvertUtil.MillisecToFrame(_curNode.switchDelay);
			}
			else
			{
				StopComponentBehavAndCheckNextScript();
			}
		}
	}

	private bool IsCurActComplete()
	{
		if (_curNode is ConfigBSNodeTeleport)
		{
			return true;
		}
		if (_curNode is ConfigBSNodeTemporaryHide)
		{
			return _hideLeftFrame <= 0;
		}
		if (_curNode is ConfigBSNodeAnimation)
		{
			return _stopAnimLeftFrame <= 0;
		}
		if (_curNode is ConfigBSNodeNavigation)
		{
			return _navCom.navIsComplete;
		}
		LogicLog.LogFatal("类型[" + _curNode.GetType().Name + "]未实现结束判断。");
		return false;
	}

	private bool CompleteTemporaryHide(ConfigBSNodeTemporaryHide cfg)
	{
		if (cfg.targetPosition != Vector3Int.zero)
		{
			if (!Teleport(cfg.targetPosition))
			{
				LogicLog.LogError($"实体[{_entity.mcid}]隐藏节点[{cfg.id}]结束传送失败，目标点：{cfg.targetPosition}，脚本停止。");
				StopComponentBehav();
				return false;
			}
			foreach (LevelPlayer player in _entity.region.players)
			{
				_entity.region.RefreshPlayerAOIEntities(player, refreshAreaEntity: false);
			}
		}
		_entity.SetTemporarilyHidden(hidden: false);
		return true;
	}

	public override void OnRelease()
	{
		ClearScriptData();
		_entity = null;
		_notifyEntityList = null;
		onSwitchToNextScript = null;
		_checkElapsedFrame = 0;
		_navCom = null;
		_initEntityPos = default;
	}

	private void StopComponentBehavAndCheckNextScript()
	{
		string nextScript = _scriptCfg.nextScript;
		StopComponentBehav();
		if (!string.IsNullOrEmpty(nextScript) && onSwitchToNextScript != null)
		{
			onSwitchToNextScript(nextScript);
		}
	}

	public override void StopComponentBehav()
	{
		if (_navCom != null)
		{
			_navCom.StopAndDestroy();
			_navCom = null;
		}
		ClearScriptData();
	}

	private void ClearScriptData()
	{
		_hideLeftFrame = 0;
		_entity?.SetTemporarilyHidden(hidden: false);
		isActive = false;
		_stopAnimLeftFrame = 0;
		_scriptCfg = null;
		_curNode = null;
		isPausing = false;
		_stopDelayLeftFrame = -1;
		_loopStartNodePlayedCount = 0;
		_curActionIndex = 0;
	}

	public void Pause()
	{
		if (!isPausing)
		{
			isPausing = true;
			if (_curNode is ConfigBSNodeNavigation)
			{
				_navCom.SetNavEnabled(isEnabled: false);
			}
		}
	}

	public void Resume()
	{
		if (isPausing)
		{
			isPausing = false;
			if (_curNode is ConfigBSNodeAnimation cfgAnim)
			{
				var (actionCid, milliSecDuration) = GetActionAndDuration(cfgAnim, _curActionIndex);
				PlayAnimation(actionCid, milliSecDuration);
			}
			else if (_curNode is ConfigBSNodeNavigation)
			{
				_navCom.SetNavEnabled(isEnabled: true);
			}
		}
	}
}
