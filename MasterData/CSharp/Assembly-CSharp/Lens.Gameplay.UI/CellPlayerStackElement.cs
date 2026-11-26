using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellPlayerStackElement : UIModule
{
	private const string TAB_ELEMENT_BALL_ID = "tab_elementBallId";

	private const string LIST_ELEMENT_BALL_FIRE = "listElementBall_fire";

	private const string LIST_ELEMENT_BALL_WIND = "listElementBall_wind";

	private const string LIST_ELEMENT_BALL_ICE = "listElementBall_ice";

	private const string LIST_ELEMENT_BALL_WATER = "listElementBall_water";

	private const string LIST_ELEMENT_BALL_LIGHT = "listElementBall_light";

	private const string LIST_ELEMENT_BALL_DARK = "listElementBall_dark";

	private const string LIST_ELEMENT_BALL_FLASH = "listElementBall_flash";

	private const string LIST_ELEMENT_BALL_LEAF = "listElementBall_leaf";

	private const string LIST_ELEMENT_BALL_ROCK = "listElementBall_rock";

	private LTabGroupBinderWrapInt m_tabElementBallId;

	private const string ROOT = "Root";

	private const string LAYOUT_ELENEMT = "layoutElement";

	private RectTransform m_root;

	private LayoutElement m_layoutElenemt;

	private const string LIST_ELEMENTNAME = "listElementBall_{0}";

	private int m_elementId;

	private LList m_stackList;

	private TableComponent<ModulePlayerBattleElementBall> _stackList;

	private int m_animCount;

	private int m_realCount;

	private Action m_animEndAction;

	private bool m_ballIsBurst;

	private bool m_consumeAnimPlaying;

	private bool m_mergeAnimPlaying;

	private string[] moduleElementCfgs = new string[9] { "fire", "wind", "rock", "leaf", "ice", "water", "flash", "light", "dark" };

	public int realCount => m_realCount;

	public int displayCount
	{
		get
		{
			if (!(m_stackList != null))
			{
				return 0;
			}
			return m_stackList.totalCount;
		}
	}

	public bool isConsumeAnimPlaying => m_consumeAnimPlaying;

	public bool isMergeAnimPlaying => m_mergeAnimPlaying;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("Root");
		m_layoutElenemt = bind.GetComponent<LayoutElement>("layoutElement");
		m_tabElementBallId = new LTabGroupBinderWrapInt("tab_elementBallId", bind);
	}

	public override void Created()
	{
		m_ballIsBurst = false;
	}

	public override void OnClose()
	{
		ResetStackElement();
	}

	public override void OnHide()
	{
		m_mergeAnimPlaying = false;
		m_consumeAnimPlaying = false;
	}

	public void SetStackElement(int elementId)
	{
		ResetStackElement();
		m_elementId = elementId;
		_stackList = AddComponent<TableComponent<ModulePlayerBattleElementBall>>();
		string arg = moduleElementCfgs[m_elementId - 1];
		string key = $"listElementBall_{arg}";
		m_stackList = bind.Get<LList>(key);
		LList stackList = m_stackList;
		stackList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(stackList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCellStack));
		LList stackList2 = m_stackList;
		stackList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(stackList2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteCellStack));
		m_tabElementBallId.Value = elementId - 1;
		m_layoutElenemt.minWidth = 0f;
		m_ballIsBurst = false;
	}

	public int GetElement()
	{
		return m_elementId;
	}

	public void ResetStackElement()
	{
		if (m_stackList != null)
		{
			if (m_stackList.totalCount != 0)
			{
				m_stackList.totalCount = 0;
				m_stackList.ReloadData();
			}
			LList stackList = m_stackList;
			stackList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(stackList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCellStack));
			LList stackList2 = m_stackList;
			stackList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(stackList2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteCellStack));
			m_stackList = null;
			m_elementId = 0;
		}
		m_animEndAction = null;
		m_animCount = 0;
		m_realCount = 0;
		m_consumeAnimPlaying = false;
		m_mergeAnimPlaying = false;
	}

	public void PrepareForEntryAnim()
	{
		if (!(m_stackList == null) && m_realCount == 0 && m_stackList.totalCount > 0)
		{
			m_stackList.totalCount = 0;
			m_stackList.ReloadData();
		}
	}

	private void OnList_AddCellStack(GameObject go, int index, bool isAnim)
	{
		ModulePlayerBattleElementBall modulePlayerBattleElementBall = _stackList.Spawn(go, index);
		modulePlayerBattleElementBall.IgnoreLayout(ignore: false);
		Action action = ((index >= m_stackList.totalCount - 1) ? new Action(PlayBallAnimEnd) : null);
		if (m_animCount >= 5)
		{
			modulePlayerBattleElementBall.PlayBallBintoAnim(action);
			return;
		}
		int num = m_stackList.totalCount - Math.Abs(m_animCount);
		if (index >= num)
		{
			if (m_animCount > 0)
			{
				modulePlayerBattleElementBall.PlayBallInAnim(action);
			}
			else
			{
				modulePlayerBattleElementBall.PlayBallSoutAnim(action, m_ballIsBurst);
			}
		}
		else
		{
			modulePlayerBattleElementBall.ShowBall();
			action?.Invoke();
		}
	}

	private void OnList_DeleteCellStack(GameObject go, int index, bool isAnim)
	{
		_stackList.Despawn(index);
	}

	private void ShowStackBallInternal(int count, int animCount = 0, Action callback = null, bool isBurst = false)
	{
		m_ballIsBurst = isBurst;
		m_animCount = animCount;
		m_animEndAction = callback;
		m_stackList.totalCount = count;
		m_stackList.ReloadData();
	}

	public void ShowStackBall(int count, int animCount = 0, Action callback = null, bool isBurst = false)
	{
		m_mergeAnimPlaying = false;
		m_realCount = count;
		if (count >= 5)
		{
			count = 1;
		}
		ShowStackBallInternal(count, animCount, callback, isBurst);
	}

	private void PlayBallAnimEnd()
	{
		Action animEndAction = m_animEndAction;
		m_animEndAction = null;
		animEndAction?.Invoke();
	}

	public void PlayBallUp(int count, int diffCount)
	{
		m_consumeAnimPlaying = false;
		m_realCount = count;
		if (count < 5)
		{
			m_mergeAnimPlaying = false;
			ShowStackBallInternal(count, diffCount, RefreshParent);
			return;
		}
		if (m_stackList == null || m_stackList.totalCount != 4)
		{
			ShowStackBallInternal(4);
		}
		m_mergeAnimPlaying = true;
		ShowUpAnim();
	}

	public void PlayBallDown(int count, int diffCount, bool isBurst = false)
	{
		m_mergeAnimPlaying = false;
		m_realCount = count;
		m_consumeAnimPlaying = true;
		int num = count - diffCount;
		ModulePlayerBattleElementBall cell;
		if (num < 5)
		{
			ShowStackBallInternal(num, diffCount, RefreshParent, isBurst);
		}
		else if (!_stackList.TryGetCell(m_stackList.totalCount - 1, out cell))
		{
			ShowBallOrRefreshParent();
			MJLog.LogError("PlayBallDown Error!!");
		}
		else
		{
			cell.PlayBallBoutAnim(ShowBallOrRefreshParent, isBurst);
		}
	}

	private void RefreshParent()
	{
		m_consumeAnimPlaying = false;
		(parent as ModuleBattleStack)?.RefreshStackAfterCellAnim();
	}

	private void ShowMergedBall()
	{
		m_mergeAnimPlaying = false;
		ShowStackBall(m_realCount, m_realCount, RefreshParent);
	}

	private void ShowUpAnim()
	{
		if (m_realCount < 5)
		{
			return;
		}
		if (m_stackList == null || m_stackList.totalCount <= 0)
		{
			ShowMergedBall();
			return;
		}
		for (int i = 0; i < m_stackList.totalCount; i++)
		{
			if (!_stackList.TryGetCell(i, out var cell))
			{
				ShowMergedBall();
				MJLog.LogError("PlayBallUp Error!!");
				break;
			}
			if (i >= m_stackList.totalCount - 1)
			{
				cell.PlayBallUpAnim(ShowMergedBall);
			}
			else
			{
				cell.PlayBallUpGotoAnim(null);
			}
		}
	}

	private void ShowBallOrRefreshParent()
	{
		m_consumeAnimPlaying = false;
		ModuleBattleStack p = parent as ModuleBattleStack;
		if (p == null)
		{
			return;
		}
		int num = ((m_realCount >= 5) ? 1 : m_realCount);
		if (m_realCount > 0)
		{
			if (displayCount == num)
			{
				p.RefreshStackAfterCellAnim();
				return;
			}
			ShowStackBall(m_realCount, m_realCount, () =>
			{
				p.RefreshStackAfterCellAnim();
			});
		}
		else
		{
			p.RefreshStackAfterCellAnim();
		}
	}
}
