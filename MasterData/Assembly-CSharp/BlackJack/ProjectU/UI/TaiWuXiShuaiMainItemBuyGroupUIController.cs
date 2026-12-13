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

	public void Refresh(int _1)
	{
		List<ConfigDataTaiWuXiShuaiToolInfo> list = TaiWuXiShuaiViewDataUtility.GetToolConfigs().Take(2).ToList();
		RefreshSlot(_1, list, 0, m_leftIconImage, m_leftCountText, m_leftToolButton);
		RefreshSlot(_1, list, 1, m_rightIconImage, m_rightCountText, m_rightToolButton);
	}

	private static void RefreshSlot(int _1, IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> _1, int _1, Image _1, Text _1, ButtonEx _1)
	{
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((_1 >= 0 && _1 < _1.Count) ? _1.get_Item(_1) : null);
		if (_1 != null)
		{
			_1.sprite = ((configDataTaiWuXiShuaiToolInfo == null || string.IsNullOrEmpty(configDataTaiWuXiShuaiToolInfo.ToolIcon)) ? null : AssetUtility.GetSprite(configDataTaiWuXiShuaiToolInfo.ToolIcon));
		}
		if (_1 != null)
		{
			_1.text = ((configDataTaiWuXiShuaiToolInfo == null) ? "0" : TaiWuXiShuaiViewDataUtility.GetToolCount(_1, configDataTaiWuXiShuaiToolInfo.ID).ToString());
		}
		if (_1 != null)
		{
			_1.interactable = configDataTaiWuXiShuaiToolInfo != null;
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

	private void OnToolClick(int _1)
	{
		ActionOnToolSlotClick?.Invoke(_1);
	}
}
