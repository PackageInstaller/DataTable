using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderHideController : BattleRenderBaseController
{
	private Dictionary<UnitView, int> _hideDict = new Dictionary<UnitView, int>();

	private Dictionary<UnitView, int> _hideWidgetDict = new Dictionary<UnitView, int>();

	private int _sceneHide;

	private int _uiHide;

	private Dictionary<UnitView, int> _tempDict = new Dictionary<UnitView, int>();

	private bool dirty;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!dirty)
		{
			return;
		}
		_tempDict.Clear();
		_tempDict.AddRange(_hideDict);
		foreach (KeyValuePair<UnitView, int> item in _tempDict)
		{
			UnitViewComponent component = item.Key.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			if (component == null)
			{
				TotemViewComponent component2 = item.Key.GetComponent<TotemViewComponent>(ETComponentType.TotemViewComponent);
				if (component2 != null)
				{
					component2.active = item.Value <= 0;
				}
				continue;
			}
			if (item.Value > 0)
			{
				component.active = false;
				continue;
			}
			_hideDict.Remove(item.Key);
			DeadViewComponent deadViewComponent = component.unit?.GetComponent<DeadViewComponent>(ETComponentType.DeadViewComponent);
			if (deadViewComponent == null || !deadViewComponent.realDead)
			{
				component.active = true;
			}
		}
		_tempDict.Clear();
		_tempDict.AddRange(_hideWidgetDict);
		foreach (KeyValuePair<UnitView, int> item2 in _tempDict)
		{
			UnitViewComponent component3 = item2.Key.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			if (component3 != null)
			{
				if (item2.Value > 0)
				{
					component3.widgetActive = false;
					continue;
				}
				_hideWidgetDict.Remove(item2.Key);
				component3.widgetActive = true;
			}
		}
		_tempDict.Clear();
		bool flag = _sceneHide <= 0;
		Singleton<BattleManager>.Instance.ctrl.sceneCtrl.scene.SetActive(flag);
		Singleton<BattleManager>.Instance.ctrl.sceneCtrl.timelineLight.gameObject.SetActive(!flag);
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.ShowUI(_uiHide <= 0);
		dirty = false;
	}

	public void AddUnit(List<UnitView> units, bool onlyWidget)
	{
		Dictionary<UnitView, int> dictionary = (onlyWidget ? _hideWidgetDict : _hideDict);
		for (int i = 0; i < units.Count; i++)
		{
			UnitView key = units.get_Item(i);
			dictionary.TryGetValue(key, out var value);
			dictionary.set_Item(key, value + 1);
		}
		dirty = true;
	}

	public void RemoveUnit(List<UnitView> units, bool onlyWidget)
	{
		Dictionary<UnitView, int> dictionary = (onlyWidget ? _hideWidgetDict : _hideDict);
		for (int i = 0; i < units.Count; i++)
		{
			UnitView key = units.get_Item(i);
			if (dictionary.TryGetValue(key, out var value))
			{
				dictionary.set_Item(key, value - 1);
			}
		}
		dirty = true;
	}

	public void Add(int nHideType)
	{
		switch (nHideType)
		{
		case 0:
			_sceneHide++;
			break;
		case 1:
			_uiHide++;
			break;
		}
		dirty = true;
	}

	public void Remove(int nHideType)
	{
		switch (nHideType)
		{
		case 0:
			_sceneHide = Math.Max(0, _sceneHide - 1);
			break;
		case 1:
			_uiHide = Math.Max(0, _uiHide - 1);
			break;
		}
		dirty = true;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		_hideDict.Clear();
		_hideWidgetDict.Clear();
		_tempDict.Clear();
		_sceneHide = 0;
		_uiHide = 0;
		dirty = false;
	}

	protected override UniTask OnAfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
		ctrl.sceneCtrl.scene.SetActive(value: true);
		return UniTask.CompletedTask;
	}

	protected override void OnDispose()
	{
		_hideDict.Clear();
	}
}
