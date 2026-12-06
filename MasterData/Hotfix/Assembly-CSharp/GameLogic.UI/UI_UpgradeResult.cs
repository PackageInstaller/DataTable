using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using Unity.Mathematics;
using UnityEngine;

namespace GameLogic.UI;

public class UI_UpgradeResult : UIBase
{
	private static readonly int ANCHOR_TOP_POSY = 115;

	private static readonly int ANCHOR_BOT_POSY = -115;

	public UILabel uilable_title;

	public UILabel uilable_desc;

	public UILabel uilable_levelBefore;

	public UILabel uilabel_levelAfter;

	public UIComponent_AttrChange[] attrChanges = new UIComponent_AttrChange[5];

	public UILayoutTable uiLayout_attr;

	public Transform uiTrans_anchorTop;

	public Transform uiTrans_anchorBot;

	public Transform uiTrans_topBgLeft;

	private Action _closeAction;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_UpgradeResult_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_UpgradeResult_RefreshSuitPanel>(RefreshSuitPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_UpgradeResult_SetCloseAction>(SetCloseAction);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_UpgradeResult_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_UpgradeResult_RefreshSuitPanel>(RefreshSuitPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_UpgradeResult_SetCloseAction>(SetCloseAction);
	}

	private void SetCloseAction(Action closeAction)
	{
		_closeAction = closeAction;
	}

	public void RefreshPanel(string title, string desc, int levelBefore, int levelAfter, List<VecInt2> attrBefore, List<VecInt2> attrAfter)
	{
		GLMisc.SetText(uilable_title, title);
		GLMisc.SetText(uilable_desc, desc);
		GLMisc.SetText(uilable_levelBefore, levelBefore.ToString());
		GLMisc.SetText(uilabel_levelAfter, levelAfter.ToString());
		RemoveSameData(ref attrBefore, ref attrAfter);
		for (int i = 0; i < attrChanges.Length; i++)
		{
			if (attrAfter.Count > i)
			{
				GLMisc.SetActive(attrChanges[i], in_enable: true);
				int num = 0;
				int before = 0;
				int after = 0;
				if (i < attrBefore.Count)
				{
					num = attrBefore.get_Item(i).x;
					before = attrBefore.get_Item(i).y;
				}
				if (i < attrAfter.Count)
				{
					num = attrAfter.get_Item(i).x;
					after = attrAfter.get_Item(i).y;
				}
				attrChanges[i].RefreshData(isBig: false, GLMisc.GetAttributeKeyText(num), num, before, after);
			}
			else
			{
				GLMisc.SetActive(attrChanges[i], in_enable: false);
			}
		}
		Resize(attrAfter.Count);
	}

	public void RefreshSuitPanel(int levelBefore, int levelAfter, List<VecInt2> attrBefore, List<VecInt2> attrAfter)
	{
		GLMisc.SetText(uilable_title, Localization.Get("CS_AutoExportText137"));
		GLMisc.SetText(uilable_desc, Localization.Get("Prefab_AutoExportText424"));
		GLMisc.SetText(uilable_levelBefore, "+" + Mathf.Max(levelBefore - 1, 0));
		GLMisc.SetText(uilabel_levelAfter, "+" + Mathf.Max(levelAfter - 1, levelBefore - 1, 0));
		RemoveSameData(ref attrBefore, ref attrAfter);
		for (int i = 0; i < attrChanges.Length; i++)
		{
			if (attrAfter.Count > i)
			{
				GLMisc.SetActive(attrChanges[i], in_enable: true);
				if (i < attrBefore.Count)
				{
					attrChanges[i].RefreshData(i == 0, GLMisc.GetAttributeKeyText(attrAfter.get_Item(i).x), attrAfter.get_Item(i).x, attrBefore.get_Item(i).y, attrAfter.get_Item(i).y);
				}
				else
				{
					attrChanges[i].RefreshData(i == 0, GLMisc.GetAttributeKeyText(attrAfter.get_Item(i).x), attrAfter.get_Item(i).x, 0, attrAfter.get_Item(i).y);
				}
			}
			else
			{
				GLMisc.SetActive(attrChanges[i], in_enable: false);
			}
		}
		Resize(attrAfter.Count);
	}

	private void RemoveSameData(ref List<VecInt2> attrBefore, ref List<VecInt2> attrAfter)
	{
		if (attrBefore == null || attrBefore.Count == 0 || attrAfter == null || attrAfter.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < attrAfter.Count; i++)
		{
			if (i < attrBefore.Count && attrBefore.get_Item(i).y == attrAfter.get_Item(i).y)
			{
				list.Add(i);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			attrBefore.RemoveAt(list.get_Item(num));
			attrAfter.RemoveAt(list.get_Item(num));
		}
	}

	private void Resize(int count)
	{
		uiLayout_attr.Reposition();
		uiLayout_attr.enabled = false;
		Vector3 localPosition = uiTrans_anchorTop.localPosition;
		localPosition.y = Mathf.Max(ANCHOR_TOP_POSY, localPosition.y);
		uiTrans_anchorTop.localPosition = localPosition;
		uiTrans_topBgLeft.localPosition = new Vector3(0f, -38 * math.min(1, 5 - count), 0f);
		Vector3 localPosition2 = uiTrans_anchorBot.localPosition;
		localPosition2.y = Mathf.Min(ANCHOR_BOT_POSY, localPosition2.y);
		uiTrans_anchorBot.localPosition = localPosition2;
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		_closeAction?.Invoke();
		_closeAction = null;
	}
}
