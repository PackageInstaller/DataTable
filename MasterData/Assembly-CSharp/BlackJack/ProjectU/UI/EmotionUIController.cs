using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EmotionUIController : UIControllerBase
{
	private readonly List<EmotionItemUIController> m_emotionItems = new List<EmotionItemUIController>();

	private PointGroupUIController m_pointGroupUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_rectTransform;

	[AutoBind("./Root/Detail/EmotionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected HorizontalScrollRectPage m_horizontalScrollRectPage;

	[AutoBind("./Root/Detail/EmotionScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_content;

	[AutoBind("./Root/Detail/EmotionItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_emotionItem;

	[AutoBind("./Root/Detail/PointGroup", AutoBindAttribute.InitState.Active, false)]
	protected GameObject m_pointGroup;

	public event Action<int> EventOnTrySendEmotion;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pointGroupUIController = GameObjectUtility.AddControllerToGameObject<PointGroupUIController>(m_pointGroup);
		m_horizontalScrollRectPage.EventOnPageChanged += m_pointGroupUIController.UpdatePointGroup;
	}

	public override void Clear()
	{
		base.Clear();
		foreach (EmotionItemUIController emotionItem in m_emotionItems)
		{
			emotionItem.Clear();
		}
		m_emotionItems.Clear();
		EventOnTrySendEmotion = null;
		m_horizontalScrollRectPage.EventOnPageChanged -= m_pointGroupUIController.UpdatePointGroup;
		m_pointGroupUIController.Clear();
	}

	public void ShowOrHideUI(bool p1, Action<bool> p2 = null)
	{
		m_commonUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, p2);
	}

	public void SetEmotionPanelPosition(Vector2 p1)
	{
		m_rectTransform.anchoredPosition = p1;
	}

	public void Init(Dictionary<string, UnityEngine.Object> p1)
	{
		foreach (EmotionItemUIController emotionItem in m_emotionItems)
		{
			emotionItem.Hide();
		}
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataBigExpressionInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataBigExpressionInfo())
		{
			if (m_emotionItems.Count <= num)
			{
				EmotionItemUIController item = GameObjectUtility.AddControllerToGameObject<EmotionItemUIController>(GameObjectInstanteUtil.Instantiate(m_emotionItem, m_content));
				m_emotionItems.Add(item);
			}
			if (p1.ContainsKey(item2.Value.IconPath))
			{
				m_emotionItems.get_Item(num).UpdateInfo(item2.Value, p1.get_Item(item2.Value.IconPath));
			}
			else
			{
				m_emotionItems.get_Item(num).UpdateInfo(item2.Value, AssetUtility.GetSprite(item2.Value.IconPath));
			}
			m_emotionItems.get_Item(num).EventOnClickEmotionItem += OnEmotionItemClick;
			num++;
		}
		m_horizontalScrollRectPage.Initialize(m_emotionItems.Count);
		m_pointGroupUIController.Initialize(m_horizontalScrollRectPage.PageCount, m_horizontalScrollRectPage.CurrentPageIndex);
	}

	private void OnEmotionItemClick(int p1)
	{
		if (EventOnTrySendEmotion != null)
		{
			EventOnTrySendEmotion(p1);
		}
	}
}
