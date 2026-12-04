using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleActionOrder : UIBaseNode
{
	protected class UIB_UIN_BattleActionOrder
	{
		public GameObject orderItem { get; protected set; }

		public ExImage activing_Icon_Head { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject effect { get; protected set; }

		public CanvasGroup alpha { get; protected set; }

		public GameObject now_Monster { get; protected set; }

		public GameObject now_Self { get; protected set; }

		public ExImage unitIconMask { get; protected set; }

		public RectTransform activng { get; protected set; }

		public RectTransform content { get; protected set; }

		public GameObject fX_UI_xingdongtiao_01 { get; protected set; }

		public GameObject fX_UI_xingdongtiao_02 { get; protected set; }

		public ExCanvas canvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("orderItem", out var value);
			orderItem = value;
			__binding.TryGetVariableValue<ExImage>("activing_Icon_Head", out var value2);
			activing_Icon_Head = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<GameObject>("effect", out var value4);
			effect = value4;
			__binding.TryGetVariableValue<CanvasGroup>("alpha", out var value5);
			alpha = value5;
			__binding.TryGetVariableValue<GameObject>("now_Monster", out var value6);
			now_Monster = value6;
			__binding.TryGetVariableValue<GameObject>("now_Self", out var value7);
			now_Self = value7;
			__binding.TryGetVariableValue<ExImage>("unitIconMask", out var value8);
			unitIconMask = value8;
			__binding.TryGetVariableValue<RectTransform>("activng", out var value9);
			activng = value9;
			__binding.TryGetVariableValue<RectTransform>("content", out var value10);
			content = value10;
			__binding.TryGetVariableValue<GameObject>("fX_UI_xingdongtiao_01", out var value11);
			fX_UI_xingdongtiao_01 = value11;
			__binding.TryGetVariableValue<GameObject>("fX_UI_xingdongtiao_02", out var value12);
			fX_UI_xingdongtiao_02 = value12;
			__binding.TryGetVariableValue<ExCanvas>("canvas", out var value13);
			canvas = value13;
		}
	}

	public enum ECurUnitAnimState
	{
		None,
		Hide,
		Show
	}

	private UIItemPool<UIN_BattleOrderItem> _orderPool;

	private UIEntityViewHelper _entityHelper;

	private Dictionary<int, UIN_BattleOrderItem> _orderMap = new Dictionary<int, UIN_BattleOrderItem>();

	private UnitView _curUnit;

	private ECurUnitAnimState _curShowState;

	private UnitView _selectUnit;

	protected UIB_UIN_BattleActionOrder ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleActionOrder();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_orderPool = InitPool<UIN_BattleOrderItem>(ui.orderItem);
		isUpdate = true;
	}

	protected override void OnShow()
	{
		Renderer[] componentsInChildren = ui.fX_UI_xingdongtiao_01.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingLayerName = ui.canvas.sortingLayerName;
			componentsInChildren[i].sortingOrder = ui.canvas.sortingOrder + 1;
		}
		componentsInChildren = ui.fX_UI_xingdongtiao_02.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].sortingLayerName = ui.canvas.sortingLayerName;
			componentsInChildren[j].sortingOrder = ui.canvas.sortingOrder + 1;
		}
	}

	protected override void OnHide()
	{
		ClearSelectUnit();
		_orderMap.Clear();
		_orderPool.HideAll();
		_curUnit = null;
		_curShowState = ECurUnitAnimState.None;
		ui.alpha.alpha = 1f;
		ui.unitIconMask.fillAmount = 1f;
		_entityHelper?.Put2Pool();
		_entityHelper = null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		foreach (UIN_BattleOrderItem value in _orderMap.Values)
		{
			value.Update(dt, unscaledDt);
		}
		switch (_curShowState)
		{
		case ECurUnitAnimState.Hide:
			if (ui.alpha.alpha < 0.05f)
			{
				SetCurShowUnit();
			}
			else
			{
				ui.alpha.alpha = Mathf.Lerp(ui.alpha.alpha, 0f, 0.1f);
			}
			break;
		case ECurUnitAnimState.Show:
			if (ui.alpha.alpha > 0.95f)
			{
				_curShowState = ECurUnitAnimState.None;
				ui.unitIconMask.fillAmount = 1f;
			}
			else
			{
				ui.alpha.alpha = Mathf.Lerp(ui.alpha.alpha, 1f, 0.1f);
				ui.unitIconMask.fillAmount = Mathf.Lerp(ui.unitIconMask.fillAmount, 1f, 0.1f);
			}
			break;
		}
	}

	public void OnQueueChange(List<UnitView> orders, bool bRoundStart)
	{
		ClearSelectUnit();
		if (bRoundStart)
		{
			_orderMap.Clear();
			_orderPool.HideAll();
		}
		foreach (UIN_BattleOrderItem value2 in _orderMap.Values)
		{
			value2.SetOrderIndex(-1);
		}
		orders.Reverse();
		int count = orders.Count;
		int num = count - 1;
		for (int i = 0; i < num; i++)
		{
			UnitView unitView = orders.get_Item(i);
			if (!_orderMap.TryGetValue(unitView.guid, out var value))
			{
				value = _orderPool.GetOne();
				_orderMap.set_Item(unitView.guid, value);
				value.SetItem(unitView, ui.activng.sizeDelta.y, OnSelectUnitByOrder);
			}
			value.SetOrderIndex(num - i - 1);
		}
		if (count > 0)
		{
			UnitView unit = orders.get_Item(count - 1);
			ShowMainActionUnit(unit);
		}
		ui.content.sizeDelta = new Vector2(ui.content.sizeDelta.x, ui.activng.sizeDelta.y + (float)num * ((RectTransform)ui.orderItem.transform).sizeDelta.y);
	}

	private void OnSelectUnitByOrder(UnitView unit)
	{
		if (_selectUnit == unit)
		{
			ClearSelectUnit();
			return;
		}
		ClearSelectUnit();
		_selectUnit = unit;
		if (unit != null)
		{
			_selectUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).ShowOrderSelected();
			SetOrderItemSelected(unit.guid, selected: true);
		}
	}

	private void ClearSelectUnit()
	{
		if (_selectUnit != null)
		{
			_selectUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).HideOrderSelected();
		}
		for (int i = 0; i < _orderPool.listItems.Count; i++)
		{
			_orderPool.listItems.get_Item(i).Selected(bSelected: false);
		}
		_selectUnit = null;
	}

	private void ShowMainActionUnit(UnitView unit)
	{
		if (_curUnit != unit)
		{
			_curUnit = unit;
			ui.unitIconMask.fillAmount = 1f;
			_curShowState = ECurUnitAnimState.Hide;
		}
	}

	private void SetCurShowUnit()
	{
		if (_curUnit != null)
		{
			ShowModel(_curUnit.inActiveIconPath, ui.activing_Icon_Head.gameObject);
			ui.textName.text = _curUnit.name;
			ui.activing_Icon_Head.SetActive(isActive: true);
			ui.now_Self.SetActive(_curUnit.teamIndex == 0);
			ui.now_Monster.SetActive(_curUnit.teamIndex == 1);
			ui.effect.SetActive(value: false);
			ui.effect.SetActive(value: true);
			ui.unitIconMask.fillAmount = 0f;
			_curShowState = ECurUnitAnimState.Show;
		}
		else
		{
			_curShowState = ECurUnitAnimState.None;
		}
	}

	public void OnUnitSelected(int unit, bool selected)
	{
		SetOrderItemSelected(unit, selected);
	}

	private void SetOrderItemSelected(int unit, bool selected)
	{
		if (_orderMap.TryGetValue(unit, out var value))
		{
			value.Selected(selected);
		}
	}

	private void ShowModel(string assetPath, GameObject parent)
	{
		if (_entityHelper == null)
		{
			_entityHelper = UIEntityViewHelper.NewFromPool();
		}
		_entityHelper.ShowModel(assetPath, parent);
	}
}
