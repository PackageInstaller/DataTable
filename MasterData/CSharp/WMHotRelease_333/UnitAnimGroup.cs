using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UnitAnimGroup : ITrigger, IUndo
{
	protected List<BaseUnitView> _unitViews = new List<BaseUnitView>();

	private bool _isPlayAnim;

	private BaseUnitView _curView;

	protected Dictionary<AnimState, AnimState> _animStateMap = new Dictionary<AnimState, AnimState>();

	private Dictionary<string, GameObject> _effectMap = new Dictionary<string, GameObject>();

	private List<GameObject> _effects = new List<GameObject>();

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public static UnitAnimGroup inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.unitAnimGroup;
		}
	}

	public UnitAnimGroup()
	{
		Init();
	}

	protected virtual void Init()
	{
		UndoCtrl.inst.Add(this);
		BattleEventSystem.Inst.AddEventListener(128, OnTimelineAnimEvent, this);
	}

	public bool CheckEnable(BaseUnitView view)
	{
		if (_isPlayAnim)
		{
			return false;
		}
		if (IsInGroup(view))
		{
			_curView = view;
			return true;
		}
		return false;
	}

	public bool IsInGroup(BaseUnitView view)
	{
		return _unitViews.Contains(view);
	}

	public AnimState PlayAnim(AnimState state, BaseUnitView unitView)
	{
		state = GetAnimMap(state, unitView);
		_isPlayAnim = true;
		for (int i = 0; i < _unitViews.Count; i++)
		{
			if (!(_curView == _unitViews.get_Item(i)))
			{
				_unitViews.get_Item(i).PlayAnim(state, forcePlay: false, checkAnimGroup: false);
			}
		}
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			_isPlayAnim = false;
		});
		return state;
	}

	public virtual void AddUnit(BaseUnitView view)
	{
		_unitViews.Add(view);
		view.model.dontClear = true;
	}

	public virtual void Clear()
	{
		_unitViews.Clear();
		BattleEventSystem.Inst.RemoveEventListener(128, OnTimelineAnimEvent, this);
	}

	public virtual AnimState GetAnimMap(AnimState state, BaseUnitView unitView)
	{
		if (!_unitViews.Contains(unitView))
		{
			return state;
		}
		if (_animStateMap.ContainsKey(state))
		{
			return _animStateMap.get_Item(state);
		}
		return state;
	}

	public void SetAnimStateMap(AnimState key, AnimState val)
	{
		_animStateMap.set_Item(key, val);
	}

	public void ReplaceAnim(AnimState newAnim, AnimState oldAnim)
	{
		for (int i = 0; i < _unitViews.Count; i++)
		{
			_unitViews.get_Item(i).ReplaceAnim(newAnim, oldAnim);
		}
	}

	public void RevertAnim(AnimState oldAnim)
	{
		for (int i = 0; i < _unitViews.Count; i++)
		{
			_unitViews.get_Item(i).RevertAnim(oldAnim);
		}
	}

	private void OnTimelineAnimEvent(int id, IParam param)
	{
		OnTimelineAnimEventParam onTimelineAnimEventParam = param as OnTimelineAnimEventParam;
		string animState = onTimelineAnimEventParam.animState;
		AnimState state = (AnimState)Enum.Parse(typeof(AnimState), animState);
		PlayAnim(state, onTimelineAnimEventParam.unitView);
	}

	protected GameObject CreateEffOnAnchor(string effectName, string anchorName, BaseUnitView view)
	{
		GameObject gameObject = Common.AddChild(EffectAnchorUtils.GetAnchorByName(anchorName, view.spine.transform), "Effect/RoleEffects/" + effectName).gameObject;
		_effects.Add(gameObject);
		_effectMap.set_Item(view.model.dynamicId.ToString(), gameObject);
		return gameObject;
	}

	protected void HideEffects(float delay)
	{
		if (delay == 0f)
		{
			for (int i = 0; i < _effects.Count; i++)
			{
				RoleEffectPool.Recycle(_effects.get_Item(i));
			}
			return;
		}
		WMTimer.Delay(delay, () =>
		{
			for (int j = 0; j < _effects.Count; j++)
			{
				RoleEffectPool.Recycle(_effects.get_Item(j));
			}
		});
	}

	public virtual void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public virtual void RevertTrigger(int index, TriggerParam param)
	{
	}

	public virtual void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, GameObject> item in _effectMap)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			string key = list.get_Item(i);
			UnityEngine.Object.Destroy(_effectMap.get_Item(key));
			_effectMap.Remove(key);
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, GameObject> item in _effectMap)
		{
			dictionary.set_Item(item.Key.ToString(), (object)true);
		}
		_record.Record(dictionary);
	}
}
