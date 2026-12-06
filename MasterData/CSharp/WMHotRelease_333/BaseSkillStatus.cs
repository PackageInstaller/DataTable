using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BaseSkillStatus : IUndo
{
	protected BaseUnitCtrl _attacker;

	public BaseUnitCtrl Target;

	public MapGridItemCtrl GridTarget;

	protected string _buffEffectName = string.Empty;

	protected string _buffDurationEffectName = string.Empty;

	protected string _buffTriggerEffectName = string.Empty;

	protected BuffTipType _buffTipType;

	protected GameObject _buffEffect;

	protected GameObject _durationBuffEffect;

	protected string _skinName = string.Empty;

	private int _pauseCount;

	protected SkillStatusInfo _statusInfo;

	protected StatusData _statusData;

	protected BuffRoundDuration _roundDurationCtrl;

	protected Dictionary<ExtraRemoveCondition, string> _extraRemoveConditions = new Dictionary<ExtraRemoveCondition, string>();

	protected int _layer;

	protected int _duration = -1;

	protected int _buffUniqueId = -1;

	private SkillEventListener _skillEventListener;

	private static int _dynamicIdSeed;

	protected List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	private List<int> _idForListener = new List<int>();

	private List<Action<int, IParam>> _funcForListener = new List<Action<int, IParam>>();

	private List<object> _objForListener = new List<object>();

	private List<int> _eventId = new List<int>();

	public BuffState State { get; protected set; }

	public List<BuffTag> Tags { get; protected set; } = new List<BuffTag>();

	public int CasterId { get; protected set; } = -1;

	public int StatusId { get; protected set; } = -1;

	public bool RemoveTag { get; set; }

	public SkillStatusInfo statusInfo
	{
		[CompilerGenerated]
		get
		{
			return _statusInfo;
		}
	}

	public StatusData statusData
	{
		[CompilerGenerated]
		get
		{
			return _statusData;
		}
	}

	private static int CreateDynamicId()
	{
		_dynamicIdSeed++;
		return _dynamicIdSeed;
	}

	public virtual void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		UndoCtrl.inst.Add(this);
		_attacker = attacker;
		Target = target;
		GridTarget = gridTarget;
		if (attacker == null)
		{
			CasterId = -1;
		}
		else
		{
			CasterId = attacker.model.dynamicId;
		}
		_statusData = statusData;
		StatusId = statusData.Id;
		_statusInfo = statusInfo;
		_buffUniqueId = CreateDynamicId();
		_layer = 0;
		_duration = statusData.Duration;
		if (statusData.MaxLayer == -1)
		{
			statusData.MaxLayer = ((_statusInfo.MaxLayer > 0) ? _statusInfo.MaxLayer : int.MaxValue);
		}
		if (_statusInfo.Tags != null)
		{
			Tags.AddRange(_statusInfo.Tags);
		}
		_skinName = _statusInfo.SkinName;
		_buffEffectName = _statusInfo.Effect;
		_buffDurationEffectName = _statusInfo.DurationEffect;
		_buffTriggerEffectName = _statusInfo.TriggerEffect;
		_buffTipType = _statusInfo.buffTipType;
		if (statusData.ExtraRemoveConditions != null)
		{
			foreach (KeyValuePair<ExtraRemoveCondition, string> extraRemoveCondition in statusData.ExtraRemoveConditions)
			{
				_extraRemoveConditions.Add(extraRemoveCondition.Key, extraRemoveCondition.Value);
			}
		}
		if (_statusInfo.ExtraRemoveConditions != null)
		{
			foreach (KeyValuePair<ExtraRemoveCondition, string> extraRemoveCondition2 in _statusInfo.ExtraRemoveConditions)
			{
				if (!_extraRemoveConditions.ContainsKey(extraRemoveCondition2.Key))
				{
					_extraRemoveConditions.Add(extraRemoveCondition2.Key, extraRemoveCondition2.Value);
				}
			}
		}
		_layer = Mathf.Min(_statusData.Layer, _statusData.MaxLayer);
		_roundDurationCtrl = new BuffRoundDuration();
		_roundDurationCtrl.Start(target, gridTarget, StatusId, _duration, OnUnitActEnd, _extraRemoveConditions, CasterId);
	}

	public virtual void Execute(PerformData performData)
	{
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.Excute(performData);
		}
	}

	public virtual void OnPause()
	{
		_pauseCount++;
	}

	public virtual bool OnPauseFinish()
	{
		if (_pauseCount > 0)
		{
			_pauseCount--;
		}
		return _pauseCount == 0;
	}

	public virtual void ShowUnitAddBuffEffect()
	{
		if (!string.IsNullOrEmpty(_buffEffectName) && !Target.model.isBlock)
		{
			_buffEffect = Target.view.ShowBuffEffect(_buffEffectName, 5f);
		}
		ShowUnitDurationBuffEffect();
		if (_buffTipType == BuffTipType.OnlyAdd || _buffTipType == BuffTipType.AddAndTrigger)
		{
			Target.tipCtrl.ShowTip(_statusInfo.Name, _statusInfo.tipColor);
		}
	}

	public virtual void ShowUnitDurationBuffEffect()
	{
		if (!string.IsNullOrEmpty(_buffDurationEffectName) && !Target.model.isBlock)
		{
			_durationBuffEffect = Target.view.ShowBuffEffect(_buffDurationEffectName);
		}
	}

	public virtual void ShowUnitTriggerBuffEffect()
	{
		if (!string.IsNullOrEmpty(_buffTriggerEffectName) && !Target.model.isBlock)
		{
			GameObject eff = Target.view.ShowBuffEffect(_buffTriggerEffectName);
			WMTimer.Delay(2f, () =>
			{
				RoleEffectPool.Recycle(eff);
			});
		}
		if (NeedShowTriggerTip())
		{
			Target.tipCtrl.ShowTip(_statusInfo.Name, _statusInfo.tipColor);
		}
	}

	public virtual void ShowSkin()
	{
		if (!string.IsNullOrEmpty(_skinName))
		{
			Target.view.ChangeSkin(_skinName);
		}
	}

	public virtual void RevertSkin()
	{
		if (!string.IsNullOrEmpty(_skinName))
		{
			Target.view.SetDefaultSkin();
		}
	}

	public virtual void ShowTriggerTipCommand()
	{
	}

	protected bool NeedShowTriggerTip()
	{
		return _buffTipType == BuffTipType.OnlyTrigger || _buffTipType == BuffTipType.AddAndTrigger;
	}

	public virtual void ShowGridBuffEffect()
	{
		if (!string.IsNullOrEmpty(_buffEffectName))
		{
			_buffEffect = GridTarget.CreateGridEffect(_buffEffectName);
		}
	}

	public virtual void HideBuffEffect()
	{
		if (MapCtrl.inst == null)
		{
			return;
		}
		if (_buffEffect != null)
		{
			if (Target != null)
			{
				Target.view.RecycleBuffEffect(_buffEffect);
			}
			else
			{
				RoleEffectPool.Recycle(_buffEffect);
			}
			_buffEffect = null;
		}
		if (_durationBuffEffect != null)
		{
			if (Target != null)
			{
				Target.view.RecycleBuffEffect(_durationBuffEffect);
			}
			else
			{
				RoleEffectPool.Recycle(_durationBuffEffect);
			}
			_durationBuffEffect = null;
		}
	}

	public virtual void SetBuffState(BuffState targetState)
	{
		if (State == BuffState.Pause && targetState == BuffState.Pause)
		{
			OnPause();
		}
		else if (State != targetState && (State != BuffState.Pause || OnPauseFinish()))
		{
			State = targetState;
			if (State == BuffState.Pause)
			{
				OnPause();
			}
		}
	}

	public virtual void OnDisable(PerformData performData)
	{
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.OnDisable(performData);
		}
		RevertSkin();
	}

	public virtual void Destroy()
	{
		_layer = 0;
		if (_buffEffect != null && MapCtrl.inst != null && (object)Target != null)
		{
			Target.view.RecycleBuffEffect(_buffEffect);
		}
		if (_skillEventListener != null)
		{
			SkillComponentManager.Inst.ClearComponent(_skillEventListener);
			_skillEventListener = null;
		}
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.OnClear();
		}
	}

	protected virtual void OnUnitActEnd()
	{
	}

	protected virtual void OnDurationFinish(PerformData performData)
	{
		RawRemoveBuffCommand.CreateAndExcute(performData, Target, GridTarget, StatusId);
	}

	public virtual bool BeforeAddLayer(PerformData performData, int add)
	{
		return true;
	}

	public virtual void RevertLayer(int layer)
	{
		if (layer != _layer)
		{
			int layer2 = _layer;
			_layer = layer;
			UpdateLayer(layer2, _layer);
		}
		else
		{
			_layer = layer;
		}
	}

	public virtual void ReduceLayer(int number)
	{
		int layer = _layer;
		_layer -= number;
		UpdateLayer(layer, _layer);
	}

	public virtual void AddLayer(int number)
	{
		if (_layer < _statusData.MaxLayer)
		{
			int num = number;
			int num2 = _layer + number;
			if (num2 > _statusData.MaxLayer)
			{
				num = _statusData.MaxLayer - _layer;
				num2 = _statusData.MaxLayer;
			}
			int layer = _layer;
			_layer = num2;
			UpdateLayer(layer, _layer);
		}
	}

	protected virtual void UpdateLayer(int oldLayer, int newLayer)
	{
	}

	protected virtual void UpdateLayer(PerformData performData, int change)
	{
	}

	public string GetStatusName()
	{
		return _statusInfo.Name;
	}

	public string GetStatusDesc()
	{
		return _statusInfo.Desc;
	}

	public bool GetIsPositive()
	{
		return _statusInfo.IsPositive;
	}

	public bool GetCanDisperse()
	{
		return _statusInfo.CanDisperse;
	}

	public SkillStatusInfo GetStatusInfo()
	{
		return _statusInfo;
	}

	public string GetIconName()
	{
		string text = _statusInfo.Icon;
		if (string.IsNullOrEmpty(text))
		{
			text = "ui-zd-buff-default";
		}
		return text;
	}

	public void AddDuration(int add)
	{
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.AddDuration(add);
		}
	}

	public void SetDuration(int duration)
	{
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.SetDuration(duration);
		}
	}

	public string GetCurrentDuration()
	{
		if (_roundDurationCtrl != null)
		{
			int currentDuration = _roundDurationCtrl.GetCurrentDuration();
			if (currentDuration > 0)
			{
				return currentDuration.ToString();
			}
		}
		return "∞";
	}

	public int GetCurrentDurationNum()
	{
		int result = 0;
		if (_roundDurationCtrl != null)
		{
			return _roundDurationCtrl.GetCurrentDuration();
		}
		return result;
	}

	public BuffRoundDuration GetDurationCtrl()
	{
		return _roundDurationCtrl;
	}

	public int GetLayer()
	{
		return _layer;
	}

	public int GetShowLayer()
	{
		if (!_statusInfo.ShowLayer)
		{
			return 0;
		}
		return _layer;
	}

	public int GetRemainLayer()
	{
		if (_statusData.MaxLayer <= 1)
		{
			return 0;
		}
		return _statusData.MaxLayer - _layer;
	}

	public int GetMaxLayer()
	{
		return _statusData.MaxLayer;
	}

	public void SetMaxLayer(int newMaxLayer)
	{
		_statusData.MaxLayer = newMaxLayer;
	}

	public int GetBuffUniqueId()
	{
		return _buffUniqueId;
	}

	public void InitEventListenerInfo(int id, Action<int, IParam> func, object obj)
	{
		if (_skillEventListener == null)
		{
			_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		}
		_skillEventListener.AddEventInfo(id, func, obj);
		RecordListener(id, func, obj);
	}

	public void AddEventListener(PerformData data, int eventId)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(_skillEventListener.Id, eventId, add: true);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		RecordListenerEventId(eventId);
	}

	public void RemoveEventListener(PerformData data, int eventId)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(_skillEventListener.Id, eventId, add: false);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	public virtual void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			int statusID = ((_statusData != null) ? _statusData.Id : StatusId);
			RawRemoveBuffCommand.CreateAndExcute(performData, Target, GridTarget, statusID, isUndo: true);
			this.RemoveUndo();
			return;
		}
		RevertLayer(int.Parse(dictionary.get_Item("layer").ToString()));
		SetBuffState((BuffState)int.Parse(dictionary.get_Item("state").ToString()));
		if (!(dictionary.get_Item("removeTag").ToString() == "1") && RemoveTag)
		{
			OnUndoDestroy(performData);
		}
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.Undo(performData);
		}
	}

	public virtual void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("layer", _layer);
		dictionary.Add("state", (int)State);
		dictionary.Add("removeTag", (!RemoveTag) ? "0" : "1");
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.Record();
		}
	}

	public virtual void OnUndoDestroy(PerformData performData)
	{
		if (Target != null)
		{
			Target.BuffContainer?.OnlyAddBuff(this);
			Target.view.bottomBar?.AddOrDelStatusCount(GetStatusInfo().IsPositive, 1, UnitBottomBarCtrl.StatusCountType.Add);
			ShowUnitAddBuffEffect();
			ShowSkin();
		}
		else if (GridTarget != null)
		{
			GridTarget.BuffContainer?.OnlyAddBuff(this);
			ShowGridBuffEffect();
		}
		else
		{
			BaseBuffContainer baseBuffContainer = null;
			Debug.LogError("未找到buff容器");
		}
		OnUndoSkillEventListener(performData);
		if (_roundDurationCtrl != null)
		{
			_roundDurationCtrl.OnUndoDestroy(performData);
		}
	}

	private void RecordListener(int id, Action<int, IParam> func, object obj)
	{
		_idForListener.Add(id);
		_funcForListener.Add(func);
		_objForListener.Add(obj);
	}

	private void RecordListenerEventId(int id)
	{
		if (!_eventId.Contains(id))
		{
			_eventId.Add(id);
		}
	}

	private void OnUndoSkillEventListener(PerformData performData)
	{
		if (_idForListener.Count != 0)
		{
			if (_skillEventListener == null)
			{
				_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
			}
			for (int i = 0; i < _idForListener.Count; i++)
			{
				_skillEventListener.AddEventInfo(_idForListener.get_Item(i), _funcForListener.get_Item(i), _objForListener.get_Item(i));
			}
			for (int j = 0; j < _eventId.Count; j++)
			{
				AddEventListener(performData, _eventId.get_Item(j));
			}
		}
	}
}
