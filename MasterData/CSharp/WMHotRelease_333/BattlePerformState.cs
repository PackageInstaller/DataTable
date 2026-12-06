using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattlePerformState : BattleBaseState
{
	private Queue<BattlePerformData> _performData = new Queue<BattlePerformData>();

	private Dictionary<int, bool> _performFinishWait = new Dictionary<int, bool>();

	private List<int> _deadUnits = new List<int>();

	private int _waitPerformCount;

	private Queue<string> _timelineEventType = new Queue<string>();

	private Queue<int> _timelineEventUnitId = new Queue<int>();

	private Queue<string> _timelineEventParam = new Queue<string>();

	private Queue<GameObject> _timelineEventAnchor = new Queue<GameObject>();

	private List<BaseUnitCtrl> _targets;

	private List<MapGridItemCtrl> _grids;

	private BaseUnitCtrl _attacker;

	private BattlePerformData _bombOnGrids;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		PerformData performData = param as PerformData;
		_targets = performData.Targets;
		_grids = performData.Grids;
		_attacker = performData.Attacker;
		IReadOnlyList<BattlePerformData> performList = performData.GetPerformList();
		WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
		battleData.wait = 0.1f;
		_performData.Enqueue(battleData);
		for (int i = 0; i < performList.Count; i++)
		{
			BattlePerformData battlePerformData = performList.get_Item(i);
			if (battlePerformData.DataType != PerformDataType.CheckPoint)
			{
				if (battlePerformData.DataType == PerformDataType.Damage)
				{
					DamagePerformData damagePerformData = battlePerformData as DamagePerformData;
					damagePerformData.HideBloodBarAnimation();
				}
				else if (battlePerformData.DataType == PerformDataType.Repair)
				{
					RepairPerformData repairPerformData = battlePerformData as RepairPerformData;
					repairPerformData.HideBloodBarAnimation();
				}
				_performData.Enqueue(battlePerformData);
			}
		}
		_deadUnits = performData.DeadTargets;
		BaseBattleScene.inst.StartCoroutine(StartPerform());
	}

	private IEnumerator StartPerform()
	{
		_waitPerformCount = 0;
		if (_performData.Count == 0)
		{
			End();
			yield break;
		}
		int count = _performData.Count;
		for (int i = 0; i < count; i++)
		{
			BattlePerformData data = _performData.Peek();
			if (data.PerformNeedWaitFinish)
			{
				_waitPerformCount++;
				data.SetWaitFinshCallBack(WaitPerformEnd);
			}
			if (data.DataType == PerformDataType.Timeline)
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>播放timeline：</color>" + (data as PlayTimeLineData).TimelineName);
				}
				PlayTimeLineData playTimeLineData = data as PlayTimeLineData;
				if (playTimeLineData.Attacker != null)
				{
					_attacker = playTimeLineData.Attacker;
				}
				playTimeLineData.PlayTimeline(TimeLineEventCallBack);
				if (!playTimeLineData.NeedWaitFinish)
				{
					_performFinishWait.Add(playTimeLineData.Attacker.model.dynamicId, value: false);
				}
			}
			else if (data.DataType == PerformDataType.TimelineFinish)
			{
				TimeLineFinishData finishData = data as TimeLineFinishData;
				if (finishData.NeedWaitFinish)
				{
					if (EditorDebug.NeedShowLog())
					{
						Debug.Log("<color=#FFFFFF>开始执行timeline finish事件：</color>" + finishData.UnitDynamicId);
					}
					while (true)
					{
						if (_timelineEventType.Count > 0)
						{
							string text = _timelineEventType.Peek();
							if (!(text != "allFinish"))
							{
								break;
							}
							if (EditorDebug.NeedShowLog())
							{
								Debug.Log("<color=#FFFFFF>当前需要的是ALL_FINISH事件，实际是" + text + ",直接跳过</color>");
							}
							RemoveTimelineEvent();
						}
						yield return new WaitForEndOfFrame();
					}
					ExcuteTimeLineEvent(_timelineEventUnitId.Dequeue(), _timelineEventType.Dequeue(), _timelineEventParam.Dequeue(), _timelineEventAnchor.Dequeue());
					if (EditorDebug.NeedShowLog())
					{
						Debug.Log("<color=#FFFFFF>timeline事件执行完成：</color>allFinish");
					}
				}
				else
				{
					_performFinishWait.Add(finishData.UnitDynamicId, finishData.NeedWaitFinish);
				}
			}
			else if (!string.IsNullOrEmpty(data.TimelineEvent))
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>开始执行timeline事件：</color>" + data.TimelineEvent);
				}
				if (_timelineEventType.Count == 0 && EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>timeline事件还未到达，等待中</color>");
				}
				while (_timelineEventType.Count == 0)
				{
					yield return new WaitForEndOfFrame();
				}
				string currentType = _timelineEventType.Peek();
				if (currentType != data.TimelineEvent)
				{
					if (HotApp.inst.IsEditor)
					{
						Debug.LogError("<color=#FFFFFF>当前事件：" + currentType + ",不是需要的的事件" + data.TimelineEvent);
					}
					data.OnPerform();
					if (EditorDebug.NeedShowLog())
					{
						Debug.Log("<color=#FFFFFF>timeline事件强制执行完成：</color>" + data.TimelineEvent);
					}
				}
				else
				{
					if (EditorDebug.NeedShowLog())
					{
						Debug.Log("<color=#FFFFFF>执行timeline事件：</color>" + data.TimelineEvent);
					}
					ExcuteTimeLineEvent(_timelineEventUnitId.Dequeue(), _timelineEventType.Dequeue(), _timelineEventParam.Dequeue(), _timelineEventAnchor.Dequeue());
					if (EditorDebug.NeedShowLog())
					{
						Debug.Log("<color=#FFFFFF>timeline事件执行完成：</color>" + data.TimelineEvent);
					}
				}
			}
			else
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>执行perform：</color>" + data.GetType().Name);
				}
				data.OnPerform();
				while (data.HadDuration)
				{
					yield return new WaitForEndOfFrame();
				}
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>执行perform</color>【" + data.GetType().Name + "】完成");
				}
			}
			if (RunType == StateRunType.End)
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>表演过程中其他逻辑触发了表演结束</color>");
				}
				yield break;
			}
			_performData.Dequeue();
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>剩余performData数量：</color>" + _performData.Count);
			}
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>所有perform执行完成</color>");
		}
		if ((_performFinishWait.Count > 0 || _deadUnits.Count > 0 || _waitPerformCount > 0) && EditorDebug.NeedShowLog())
		{
			if (_performFinishWait.Count > 0)
			{
				Debug.Log("<color=#FFFFFF>所有perform执行完成，还有timeline未结束</color>");
			}
			if (_deadUnits.Count > 0)
			{
				Debug.Log("<color=#FFFFFF>所有perform执行完成，还有死亡角色死亡动画未播放完毕</color>");
			}
			if (_waitPerformCount > 0)
			{
				Debug.Log("<color=#FFFFFF>所有perform执行完成，需要等待的事件</color>");
			}
		}
		while (_performFinishWait.Count > 0 || _deadUnits.Count > 0 || _waitPerformCount > 0)
		{
			yield return new WaitForEndOfFrame();
		}
		End();
	}

	private void WaitPerformEnd()
	{
		_waitPerformCount--;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType == BattleStateEventType.UnitDeadFinish)
		{
			UnitDeadEventParam unitDeadEventParam = param as UnitDeadEventParam;
			_deadUnits.Remove(unitDeadEventParam.ActorId);
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>收到角色死亡动画结束事件，dynamicId:" + unitDeadEventParam.ActorId + "  剩余死亡人数：" + _deadUnits.Count + " </color>");
			}
		}
	}

	public override void End()
	{
		if (RunType == StateRunType.End)
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>表演过程中其他逻辑触发了表演结束</color>");
			}
			return;
		}
		_performData.Clear();
		_bombOnGrids = null;
		RunType = StateRunType.End;
		_timelineEventType.Clear();
		_timelineEventUnitId.Clear();
		_timelineEventParam.Clear();
		_timelineEventAnchor.Clear();
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>表演结束</color>");
		}
	}

	private void TimelineFinish(int unitId)
	{
		BattlePerformData battlePerformData = _performData.Peek();
		TimeLineFinishData timeLineFinishData = battlePerformData as TimeLineFinishData;
		timeLineFinishData.OnFinishEvent();
	}

	private void RemoveTimelineEvent()
	{
		_timelineEventUnitId.Dequeue();
		_timelineEventType.Dequeue();
		_timelineEventParam.Dequeue();
		_timelineEventAnchor.Dequeue();
	}

	private void TimeLineEventCallBack(int unitId, string type, string param, GameObject anchor)
	{
		if (type == "allFinish" && _performFinishWait.ContainsKey(unitId))
		{
			bool flag = _performFinishWait.get_Item(unitId);
			_performFinishWait.Remove(unitId);
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>timeline finish：</color>" + unitId + ";剩余：" + _performFinishWait.Count);
			}
			return;
		}
		if (type == "hit")
		{
			if (_performData.Count == 0)
			{
				return;
			}
			BattlePerformData battlePerformData = _performData.Peek();
			if (battlePerformData.TimelineEvent == "damage")
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>特殊处理hit事件</color>");
				}
				ExcuteTimeLineEvent(unitId, type, param, anchor);
				return;
			}
		}
		switch (type)
		{
		case "shadow":
		case "camera":
		case "animSync":
			ExcuteTimeLineEvent(unitId, type, param, anchor);
			return;
		}
		_timelineEventType.Enqueue(type);
		_timelineEventUnitId.Enqueue(unitId);
		_timelineEventParam.Enqueue(param);
		_timelineEventAnchor.Enqueue(anchor);
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>timeline事件到达：</color>" + type);
		}
	}

	private void ExcuteTimeLineEvent(int unitId, string type, string param, GameObject anchor)
	{
		switch (type)
		{
		case "damage":
			ShowDamage();
			break;
		case "damageSplash":
			ShowSplashDamage();
			break;
		case "setMove":
			OnMove(param);
			break;
		case "hit":
			OnHit(param, anchor);
			break;
		case "hitSplash":
			ShowSplashEffect(param);
			break;
		case "allFinish":
			TimelineFinish(unitId);
			break;
		case "bombOnGrids":
			BombOnGrids(param);
			break;
		case "bombInGridsCenter":
			BombInGridsCenter(param);
			break;
		case "ballisticCurve":
			ShowBallisticCurve();
			break;
		case "cameraFocus":
			CameraFocus();
			break;
		case "camera":
			CameraEvents(param);
			break;
		case "animSync":
			OnAnimSyncEvent(param);
			break;
		case "shadow":
			OnShadowEvent(param);
			break;
		}
	}

	private void OnHit(string param, GameObject anchor)
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent == "hit")
		{
			battlePerformData.OnPerformByEvent(param);
			HitEffectData hitEffectData = battlePerformData as HitEffectData;
			List<BaseUnitCtrl> targets = hitEffectData.GetTargets();
			IntListEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<IntListEvtParam>();
			for (int i = 0; i < targets.Count; i++)
			{
				eventParamData.param.Add(targets.get_Item(i).model.dynamicId);
			}
			BattleEventSystem.Inst.DispatchEvent(126, eventParamData);
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
		else if (battlePerformData.TimelineEvent == "damage")
		{
			if (battlePerformData.DataType == PerformDataType.Damage)
			{
				DamagePerformData damagePerformData = battlePerformData as DamagePerformData;
				OnTargetHit(damagePerformData.Target, damagePerformData.AttackerId, isRepair: false, param, anchor);
				IntListEvtParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<IntListEvtParam>();
				eventParamData2.param.Add(damagePerformData.Target.model.dynamicId);
				BattleEventSystem.Inst.DispatchEvent(126, eventParamData2);
				BattleDataPool.Inst.ClearEventParamData(eventParamData2);
			}
			else if (battlePerformData.DataType == PerformDataType.Repair)
			{
				RepairPerformData repairPerformData = battlePerformData as RepairPerformData;
				OnTargetHit(repairPerformData.Target, repairPerformData.Attacker.model.dynamicId, isRepair: true, param, anchor);
			}
		}
		else if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>有Hit事件到达但是没有对应的Hit数据,当前数据:</color>" + battlePerformData.GetType().Name);
		}
	}

	private void OnTargetHit(BaseUnitCtrl target, int attackerId, bool isRepair, string param, GameObject anchor)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		if (attackerId != -1)
		{
			baseUnitCtrl = UnitManager.Inst.GetUnitCtrl(attackerId);
			baseUnitCtrl?.view.RevertColor();
		}
		if (string.IsNullOrEmpty(param))
		{
			return;
		}
		string[] array = param.Split(';');
		string text = array[0];
		if (!string.IsNullOrEmpty(text))
		{
			target.view.ShowHitEffect(text, baseUnitCtrl, anchor);
		}
		if (isRepair)
		{
			return;
		}
		if (array.Length >= 2)
		{
			float num = float.Parse(array[1]);
			if (num > 0f)
			{
				WMTimer.Delay(num, target.view.PlayHit);
			}
			else
			{
				target.view.PlayHit();
			}
		}
		else
		{
			target.view.PlayHit();
		}
	}

	private void ShowDamage()
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "damage")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有Damage事件到达但是没有对应的数据,当前数据:</color>" + battlePerformData.GetType().Name);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行DAMAGE事件</color>");
		}
		battlePerformData.OnPerform();
	}

	private void ShowSplashEffect(string strParam)
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "hitSplash")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有HIT_SPLASH事件到达但是没有对应的Hit数据,当前数据:</color>" + battlePerformData.DataType);
			}
		}
		else
		{
			battlePerformData.OnPerformByEvent(strParam);
		}
	}

	private void ShowSplashDamage()
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "damageSplash")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有DAMAGE_SPLASH事件到达但是没有对应的数据,当前数据:</color>" + battlePerformData.GetType().Name + ";" + battlePerformData.TimelineEvent);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行DAMAGE_SPLASH事件</color>");
		}
		battlePerformData.OnPerform();
	}

	private void OnMove(string param)
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "setMove")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有SET_MOVE事件到达但是没有对应的数据,当前数据:</color>" + battlePerformData.GetType().Name);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行SET_MOVE事件</color>");
		}
		PerformMoveData performMoveData = battlePerformData as PerformMoveData;
		if (performMoveData.IsTimelineMove)
		{
			performMoveData.OnPerformByEvent(param);
		}
		else
		{
			performMoveData.OnPerform();
		}
	}

	private void BombOnGrids(string param)
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData is GridBombPerformData)
		{
			_bombOnGrids = battlePerformData;
		}
		BattlePerformData bombOnGrids = _bombOnGrids;
		if (bombOnGrids.TimelineEvent != "bombOnGrids")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有BOMB_ON_GRIDS事件到达但是没有对应的数据,当前数据:</color>" + bombOnGrids.GetType().Name);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行BOMB_ON_GRIDS事件</color>");
		}
		bombOnGrids.OnPerformByEvent(param);
	}

	private void BombInGridsCenter(string param)
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "bombInGridsCenter")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有BOMB_IN_GRIDS_CENTER事件到达但是没有对应的数据,当前数据:</color>" + battlePerformData.GetType().Name);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行BOMB_IN_GRIDS_CENTER事件</color>");
		}
		battlePerformData.OnPerformByEvent(param);
	}

	private void CameraEvents(string param)
	{
		string[] array = param.Split('_');
		string text = array[0];
		if (text == "0" && _attacker != null)
		{
			GameCamera.inst.LookAtUnitSmooth(_attacker.model.pos);
			return;
		}
		switch (text)
		{
		case "1":
		{
			int num2 = int.Parse(array[1]);
			if (_targets.Count > num2)
			{
				GameCamera.inst.LookAtUnitSmooth(_targets.get_Item(num2).model.pos);
			}
			break;
		}
		case "2":
		{
			int num = int.Parse(array[1]);
			if (_grids.Count > num)
			{
				GameCamera.inst.LookAtSmooth(_grids.get_Item(num).gridPos);
			}
			break;
		}
		case "3":
		{
			float delay = float.Parse(array[1]);
			GameCamera.inst.Shake();
			WMTimer.Delay(delay, GameCamera.inst.StopShake);
			break;
		}
		}
	}

	private void CameraFocus()
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "cameraFocus")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有CameraFocus事件到达但是没有对应的数据,当前数据:</color>" + battlePerformData.GetType().Name);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行CameraFocus事件</color>");
		}
		battlePerformData.OnPerformByEvent(null);
	}

	private void OnAnimSyncEvent(string param)
	{
		OnTimelineAnimEventParam onTimelineAnimEventParam = new OnTimelineAnimEventParam();
		onTimelineAnimEventParam.animState = param;
		onTimelineAnimEventParam.unitView = _attacker.view;
		BattleEventSystem.Inst.DispatchEvent(128, onTimelineAnimEventParam);
	}

	private void OnShadowEvent(string param)
	{
		if (!(_attacker == null))
		{
			_attacker.view.SetShadowState(param == "1");
		}
	}

	private void ShowBallisticCurve()
	{
		BattlePerformData battlePerformData = _performData.Peek();
		if (battlePerformData.TimelineEvent != "ballisticCurve")
		{
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>有BALLISTICCURVE事件到达但是没有对应的数据,当前数据:</color>" + battlePerformData.GetType().Name);
			}
			return;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>执行BALLISTICCURVE事件</color>");
		}
		battlePerformData.OnPerform();
	}

	public static IEnumerator SpecialPerform(IReadOnlyList<BattlePerformData> performList, CallBackVoid finishCallBack)
	{
		for (int i = 0; i < performList.Count; i++)
		{
			BattlePerformData data = performList.get_Item(i);
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>执行perform：</color>" + data.GetType().Name);
			}
			data.OnPerform();
			while (data.HadDuration)
			{
				yield return new WaitForEndOfFrame();
			}
			if (EditorDebug.NeedShowLog())
			{
				Debug.Log("<color=#FFFFFF>执行perform</color>【" + data.GetType().Name + "】完成");
			}
		}
		finishCallBack?.Invoke();
	}
}
