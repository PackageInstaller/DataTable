using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EmotionItemUIController : UIControllerBase
{
	public ConfigDataBigExpressionInfo m_emotionInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emotionIcon;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_emotionItem;

	public event Action<int> EventOnClickEmotionItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_emotionItem", OnEmotionItemClick);
	}

	public override void Clear()
	{
		base.Clear();
		Hide();
	}

	public void Hide()
	{
		m_emotionInfo = null;
		EventOnClickEmotionItem = null;
		m_emotionIcon.SetActiveSafely(_1: false);
	}

	public void UpdateInfo(ConfigDataBigExpressionInfo _1, UnityEngine.Object _1)
	{
		m_emotionIcon.SetActiveSafely(_1: true);
		m_emotionInfo = _1;
		m_emotionIcon.sprite = _1 as Sprite;
	}

	private void OnEmotionItemClick(UIControllerBase _1)
	{
		if (EventOnClickEmotionItem != null)
		{
			EventOnClickEmotionItem(m_emotionInfo.ID);
		}
	}
}
