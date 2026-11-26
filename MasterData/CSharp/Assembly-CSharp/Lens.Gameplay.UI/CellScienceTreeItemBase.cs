using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellScienceTreeItemBase : UIModule
{
	public static readonly string[] TypeColors = new string[3] { "#bf8d83", "#9ca56d", "#839cab" };

	public static readonly string[] LockedTypeColors = new string[3] { "#937a74", "#7e816b", "#80929b" };

	public const string DisableColor = "#9d9d9d";

	public const string CanLevelupColor = "#8d8f93";

	public static readonly string[] TypeSelectedColors = new string[3] { "#bb8075", "#8b985f", "#73869B" };

	public static readonly string[] TypeDecTxtColors = new string[3] { "#ef8d76", "#79ca4f", "#72b3da" };

	public static readonly string[] TypeBgColors = new string[3] { "#e9bea8", "#b7c481", "#bed7df" };

	public static readonly Color DisableColorValue = LuaUtility.ParseHtmlStringColor("#9d9d9d");

	public static readonly Color CanLevelupColorValue = LuaUtility.ParseHtmlStringColor("#8d8f93");

	public static readonly Color[] TypeColorValues = ParseHtmlColors(TypeColors);

	public static readonly Color[] LockedTypeColorValues = ParseHtmlColors(LockedTypeColors);

	public static readonly Color[] TypeSelectedColorValues = ParseHtmlColors(TypeSelectedColors);

	public static readonly Color[] TypeDecTxtColorValues = ParseHtmlColors(TypeDecTxtColors);

	public static readonly Color[] TypeBgColorValues = ParseHtmlColors(TypeBgColors);

	protected CellScienceTreeItemData m_data;

	protected CellScienceTreeItemData m_topData;

	public int techTreeId;

	protected int needLevel;

	protected bool _lastRecommandValue;

	protected int _lastAnimatorState = -2;

	protected const string AnimatorStateParam = "States";

	private LButton m_navigationButton;

	private LScrollFold m_navigationScroll;

	private LSelectable.HorizontalNavigationHandler m_horizontalNavigationHandler;

	private static readonly Color LockedSelectColorValue = LuaUtility.ParseHtmlStringColor("#8B8B8B");

	private static readonly Color ActivatableSelectColorValue = LuaUtility.ParseHtmlStringColor("#424349");

	public CellScienceTreeItemData data => m_data;

	private static Color[] ParseHtmlColors(string[] htmlColors)
	{
		Color[] array = new Color[htmlColors.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = LuaUtility.ParseHtmlStringColor(htmlColors[i]);
		}
		return array;
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_navigationButton = bind.Get<LButton>("btnClick");
		m_horizontalNavigationHandler = HandleHorizontalNavigation;
	}

	private bool HandleHorizontalNavigation(LSelectable source, MoveDirection direction, out Selectable target)
	{
		target = source;
		if (!InputManager.IsEnableGamePad || direction != MoveDirection.Right)
		{
			return false;
		}
		if (m_navigationScroll.isAnimating)
		{
			return true;
		}
		Selectable selectable = source.FindSelectable(source.transform.rotation * Vector3.right);
		if ((bool)selectable && selectable.transform.IsChildOf(m_navigationScroll.transform) && ((selectable.transform as RectTransform).GetVisibleInViewport(m_navigationScroll.viewport) & RectVisibleEdges.Right) == RectVisibleEdges.Right)
		{
			return false;
		}
		return m_navigationScroll.FoldLeftOnce();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_navigationButton.horizontalNavigationOverride = m_horizontalNavigationHandler;
	}

	public virtual void SetTopData(CellScienceTreeItemData topData)
	{
		m_topData = topData;
	}

	public virtual void Refresh(CellScienceTreeItemData data)
	{
		SetData(data);
		Refresh();
	}

	public virtual void Refresh()
	{
	}

	public void Clear()
	{
		m_data = null;
		_lastRecommandValue = false;
		_lastAnimatorState = -2;
	}

	protected void SetAnimatorState(Animator animator, int newState, string sfx0To1 = null, string sfx1To2 = null)
	{
		if (animator == null || _lastAnimatorState == newState)
		{
			return;
		}
		if (_lastAnimatorState >= -1 && _lastAnimatorState != newState)
		{
			if (_lastAnimatorState <= 0 && newState == 1 && !string.IsNullOrEmpty(sfx0To1))
			{
				GameAudioManager.PlaySound(sfx0To1);
			}
			else if (_lastAnimatorState == 1 && newState == 2 && !string.IsNullOrEmpty(sfx1To2))
			{
				GameAudioManager.PlaySound(sfx1To2);
			}
			else if (_lastAnimatorState == -1 && newState == 0 && !string.IsNullOrEmpty(sfx0To1))
			{
				GameAudioManager.PlaySound(sfx0To1);
			}
		}
		_lastAnimatorState = newState;
		animator.SetInteger("States", newState);
		animator.Update(0f);
	}

	protected void SetData(CellScienceTreeItemData data)
	{
		if ((object)m_navigationScroll == null)
		{
			m_navigationScroll = gameObject.GetComponentInParent<LScrollFold>();
		}
		m_data = data;
		techTreeId = data.techTreeId;
		TDHomeTechnology tDHomeTechnology = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(TechnologyStore.GetStore().GetTechnologyTplId(techTreeId, 1));
		for (int i = 0; i < tDHomeTechnology.unlockCondi1.Count; i++)
		{
			List<int> list = tDHomeTechnology.unlockCondi1.get_Item(i);
			if (list.get_Item(0) == 2004)
			{
				needLevel = list.get_Item(1);
				break;
			}
		}
	}

	protected virtual void OnClick()
	{
		Emit(PageHomeScienceMain.E_Event.SelectItem, techTreeId);
	}

	public virtual void OnSelect(int techTreeId)
	{
	}

	public string GetSelectImgColor(TechnologyNodeStatus status, int techType)
	{
		switch (status)
		{
		case TechnologyNodeStatus.Closed:
		case TechnologyNodeStatus.Locked:
			return "#8B8B8B";
		case TechnologyNodeStatus.Activatable:
			return "#424349";
		default:
			return TypeSelectedColors[techType - 1];
		}
	}

	public Color GetSelectImgColorValue(TechnologyNodeStatus status, int techType)
	{
		switch (status)
		{
		case TechnologyNodeStatus.Closed:
		case TechnologyNodeStatus.Locked:
			return LockedSelectColorValue;
		case TechnologyNodeStatus.Activatable:
			return ActivatableSelectColorValue;
		default:
			return TypeSelectedColorValues[techType - 1];
		}
	}

	public override void OnClose()
	{
		m_navigationButton.horizontalNavigationOverride = null;
		m_navigationScroll = null;
		base.OnClose();
		Clear();
	}
}
