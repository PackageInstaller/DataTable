using System;
using System.Collections;
using UnityEngine;

namespace CSnap.UIFramework;

public interface IUIScreenController
{
	string ScreenId { get; set; }

	bool IsVisible { get; }

	bool IsShow { get; }

	bool IsFadeing { get; }

	bool IsFadeIn { get; }

	bool IsFadeOut { get; }

	bool IsDestroyed { get; }

	bool IsLanguageDirty { get; set; }

	UIFrame UiFrame { get; set; }

	bool IsInCache { get; set; }

	int SortingOrder { get; set; }

	int ChildPanelCount { get; }

	int ChildLayerOffset { get; set; }

	bool IsOpenInHistory { get; }

	bool IsCloseToHistory { get; }

	IUIScreenController ParentUI { get; set; }

	Action<IUIScreenController> InTransitionBegin { get; set; }

	Action<IUIScreenController> OutTransitionBegin { get; set; }

	Action<IUIScreenController> InTransitionFinished { get; set; }

	Action<IUIScreenController> OutTransitionFinished { get; set; }

	Action<IUIScreenController> CloseRequest { get; set; }

	Action<IUIScreenController> ScreenDestroyed { get; set; }

	Action<IHUDUpdateWithWorld> OnBattleScreenRegister { get; set; }

	Action<IHUDUpdateWithWorld> OnBattleScreenUnRegister { get; set; }

	Action<IHUDUpdateWithWorld, bool> ECSWorldCompleted { get; set; }

	event Action EventOnOpen;

	event Action EventDoClose;

	event Action EventOnClose;

	event Action<string> EventOnShow;

	event Action<string> EventOnHide;

	void OpenInHistory(bool playAnim = false, IScreenProperties props = null);

	void Open(bool playAnim = false, IScreenProperties props = null);

	void Show();

	void Reset();

	void UIUpdate();

	void UILateUpdate();

	void UIFixedUpdate();

	void Hide();

	void CloseUI();

	void CloseToHistory(bool animate = false);

	void Close(bool animate = false);

	void ForceClose();

	void Clear();

	IEnumerator WaitForFadeIn(float timeout = 5f);

	IEnumerator WaitForFadeOut(float timeout = 5f);

	void HierarchyFixOnShow()
	{
	}

	void SetChildPanelTrans(Transform trans)
	{
	}

	void AddChildPanel(IUIScreenController childCtl)
	{
	}

	void ClearChildPanel(IUIScreenController childCtl, bool toHistory)
	{
	}

	void ClearAllChildPanel()
	{
	}

	void OnClearChildPanel()
	{
	}

	void ClearChildDic()
	{
	}
}
