using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainItemBuyGroupUIController : UIControllerBase
{
	public Action<int> ActionOnToolSlotClick;

	private const int ToolSlotCount = 2;

	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_leftToolButton;

	[AutoBind("./Item1/Image", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_leftIconImage;

	[AutoBind("./Item1/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_leftCountText;

	[AutoBind("./Item2", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_rightToolButton;

	[AutoBind("./Item2/Image", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rightIconImage;

	[AutoBind("./Item2/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_rightCountText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_leftToolButton != null)
		{
			m_leftToolButton.onClick.AddListener(OnLeftToolClick);
		}
		if (m_rightToolButton != null)
		{
			m_rightToolButton.onClick.AddListener(OnRightToolClick);
		}
	}

	public override void Clear()
	{
		if (m_leftToolButton != null)
		{
			m_leftToolButton.onClick.RemoveListener(OnLeftToolClick);
		}
		if (m_rightToolButton != null)
		{
			m_rightToolButton.onClick.RemoveListener(OnRightToolClick);
		}
		ActionOnToolSlotClick = null;
		base.Clear();
	}

	public void Refresh(int p1)
	{
		List<ConfigDataTaiWuXiShuaiToolInfo> p2 = TaiWuXiShuaiViewDataUtility.GetToolConfigs().Take(2).ToList();
		RefreshSlot(p1, p2, 0, m_leftIconImage, m_leftCountText, m_leftToolButton);
		RefreshSlot(p1, p2, 1, m_rightIconImage, m_rightCountText, m_rightToolButton);
	}

	private static void RefreshSlot(int p1, IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> p2, int p3, Image p4, Text p5, ButtonEx p6)
	{
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((p3 >= 0 && p3 < p2.Count) ? p2.get_Item(p3) : null);
		if (p4 != null)
		{
			p4.sprite = ((configDataTaiWuXiShuaiToolInfo == null || string.IsNullOrEmpty(configDataTaiWuXiShuaiToolInfo.ToolIcon)) ? null : AssetUtility.GetSprite(configDataTaiWuXiShuaiToolInfo.ToolIcon));
		}
		if (p5 != null)
		{
			p5.text = ((configDataTaiWuXiShuaiToolInfo == null) ? "0" : TaiWuXiShuaiViewDataUtility.GetToolCount(p1, configDataTaiWuXiShuaiToolInfo.ID).ToString());
		}
		if (p6 != null)
		{
			p6.interactable = configDataTaiWuXiShuaiToolInfo != null;
		}
	}

	private void OnLeftToolClick()
	{
		OnToolClick(0);
	}

	private void OnRightToolClick()
	{
		OnToolClick(1);
	}

	private void OnToolClick(int p1)
	{
		ActionOnToolSlotClick?.Invoke(p1);
	}
}
