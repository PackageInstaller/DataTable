using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EmotionGroupUIController : UIControllerBase
{
	private readonly List<ConfigDataSmallExpressionInfo> m_smallExpressionInfos = new List<ConfigDataSmallExpressionInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_bgButton;

	[AutoBind("./Detail/EmotionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopHorizontalScrollRect m_emotionScrollView;

	[AutoBind("./Detail/EmotionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_emotionEasyPool;

	[AutoBind("./Detail/EmotionScrollView/EmojiItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_emojiItem;

	public event Action<int> EventOnExpressionButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_emojiItem);
		SetButtonClickListener("m_bgButton", OnCloseButtonClick);
		ShowOrHideExpressionPanel(_1: false);
		m_emotionEasyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_emotionEasyPool.CreatePools();
		m_smallExpressionInfos.Clear();
		Dictionary<int, ConfigDataSmallExpressionInfo> allConfigDataSmallExpressionInfo = ConfigDataLoader.Instance.GetAllConfigDataSmallExpressionInfo();
		foreach (KeyValuePair<int, ConfigDataSmallExpressionInfo> item in allConfigDataSmallExpressionInfo)
		{
			m_smallExpressionInfos.Add(item.Value);
		}
		m_emotionScrollView.totalCount = allConfigDataSmallExpressionInfo.Count;
		m_emotionScrollView.RefillCells();
	}

	public void ShowOrHideExpressionPanel(bool _1)
	{
		if (_1)
		{
			UIUtility.SetUIStateOpen(m_commonUIState, "Show", null, false, true);
		}
		else
		{
			UIUtility.SetUIStateClose(m_commonUIState, "Close", null, false, true);
		}
	}

	public void SwitchExpressionPanel()
	{
		UIStateDesc currentUIState = m_commonUIState.GetCurrentUIState();
		if (currentUIState == null || currentUIState.StateName == "Close")
		{
			UIUtility.SetUIStateOpen(m_commonUIState, "Show", null, false, true);
		}
		else
		{
			UIUtility.SetUIStateClose(m_commonUIState, "Close", null, false, true);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		SmallExpressionItemContrller component = _1.gameObject.GetComponent<SmallExpressionItemContrller>();
		component.Init();
		component.RegisterItemClickEvent(OnExpressionButtonClick);
		component.RegisterItemNeedFillEvent(OnItemNeedFill);
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		ShowOrHideExpressionPanel(_1: false);
	}

	private void OnExpressionButtonClick(SmallExpressionItemContrller _1)
	{
		if (EventOnExpressionButtonClick != null)
		{
			EventOnExpressionButtonClick(_1.m_smallExpressionId);
		}
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		SmallExpressionItemContrller smallExpressionItemContrller = _1 as SmallExpressionItemContrller;
		if (!(smallExpressionItemContrller == null))
		{
			int itemIndex = smallExpressionItemContrller.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_smallExpressionInfos.Count)
			{
				smallExpressionItemContrller.UpdateInfo(m_smallExpressionInfos.get_Item(itemIndex).ID, m_smallExpressionInfos.get_Item(itemIndex).IconPath);
			}
		}
	}
}
