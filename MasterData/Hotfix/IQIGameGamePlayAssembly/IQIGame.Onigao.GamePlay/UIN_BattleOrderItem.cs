using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleOrderItem : UIBaseNode
{
	protected class UIB_UIBattleOrderItem
	{
		public GameObject player { get; protected set; }

		public GameObject enemy { get; protected set; }

		public ExImage icon_Self { get; protected set; }

		public ExImage icon_Enemy { get; protected set; }

		public GameObject selected { get; protected set; }

		public CanvasGroup uIBattleOrderItem { get; protected set; }

		public ExButton button { get; protected set; }

		public GameObject prefab_Self { get; protected set; }

		public GameObject prefab_Enemy { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("player", out var value);
			player = value;
			__binding.TryGetVariableValue<GameObject>("enemy", out var value2);
			enemy = value2;
			__binding.TryGetVariableValue<ExImage>("icon_Self", out var value3);
			icon_Self = value3;
			__binding.TryGetVariableValue<ExImage>("icon_Enemy", out var value4);
			icon_Enemy = value4;
			__binding.TryGetVariableValue<GameObject>("selected", out var value5);
			selected = value5;
			__binding.TryGetVariableValue<CanvasGroup>("uIBattleOrderItem", out var value6);
			uIBattleOrderItem = value6;
			__binding.TryGetVariableValue<ExButton>("button", out var value7);
			button = value7;
			__binding.TryGetVariableValue<GameObject>("prefab_Self", out var value8);
			prefab_Self = value8;
			__binding.TryGetVariableValue<GameObject>("prefab_Enemy", out var value9);
			prefab_Enemy = value9;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private int _index;

	private UnitView _unit;

	private float _topPadding;

	private bool _clickable;

	private Action<UnitView> _onSelectUnitByOrder;

	private UIEntityViewHelper _entityHelper;

	protected UIB_UIBattleOrderItem ui { get; set; }

	public int guid { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleOrderItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnDispose()
	{
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.button.onClick.AddListener(OnClick);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_entityHelper?.Put2Pool();
		_entityHelper = null;
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		float num = (float)_index * transform.sizeDelta.y + _topPadding;
		Vector2 b = new Vector2(29f, 0f - num);
		transform.anchoredPosition = Vector2.Lerp(transform.anchoredPosition, b, 0.1f);
		if (_index < 0)
		{
			if (ui.uIBattleOrderItem.alpha > 0.01f)
			{
				ui.uIBattleOrderItem.alpha = Mathf.Lerp(ui.uIBattleOrderItem.alpha, 0f, 0.1f);
			}
			else
			{
				ui.uIBattleOrderItem.alpha = 0f;
			}
		}
	}

	public void SetItem(UnitView unit, float topPadding, Action<UnitView> onClick)
	{
		_unit = unit;
		_topPadding = topPadding;
		_onSelectUnitByOrder = onClick;
		bool flag = unit.teamIndex == 1;
		guid = _unit.guid;
		ui.player.SetActive(!flag);
		ui.enemy.SetActive(flag);
		if (!flag)
		{
			_ = ui.icon_Self;
		}
		else
		{
			_ = ui.icon_Enemy;
		}
		GameObject parent = (flag ? ui.prefab_Enemy : ui.prefab_Self);
		if (!string.IsNullOrEmpty(unit.actionBarHead))
		{
			ShowModel(unit.actionBarHead, parent);
		}
		Selected(bSelected: false);
	}

	public void SetOrderIndex(int index)
	{
		_index = index;
		if (_index >= 0)
		{
			ui.uIBattleOrderItem.alpha = 1f;
			_clickable = true;
		}
		else
		{
			_clickable = false;
		}
	}

	public void Selected(bool bSelected)
	{
		ui.selected.SetActive(bSelected);
	}

	public void OnClick()
	{
		if (_clickable && _unit != null)
		{
			_onSelectUnitByOrder?.Invoke(_unit);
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
