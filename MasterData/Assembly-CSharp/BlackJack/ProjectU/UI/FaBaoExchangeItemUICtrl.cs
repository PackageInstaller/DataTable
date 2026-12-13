using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoExchangeItemUICtrl : UIControllerBase
{
	public Action EventOnItemChg;

	public ConfigDataItemInfo m_itemConf;

	public ConfigDataFaBaoLinbaoFragmentExchangeInfo m_exchangeConf;

	public int m_maxCount;

	public int m_count;

	[AutoBind("./IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconBtn;

	[AutoBind("./IconGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_useButton;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reduceButton;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maxButton;

	[AutoBind("./UseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void ShowItem(ConfigDataItemInfo _1, ConfigDataFaBaoLinbaoFragmentExchangeInfo _1)
	{
		m_itemConf = _1;
		m_exchangeConf = _1;
		m_count = 0;
		m_maxCount = GameStaticVar.gamePlayer._0024MOd(_1.ID, _1.ItemType);
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addButton.onClick.AddListener(OnAdd);
		m_reduceButton.onClick.AddListener(OnMinus);
		m_maxButton.onClick.AddListener(OnMaxCb);
		if (m_iconBtn != null)
		{
			m_iconBtn.onClick.AddListener(() =>
			{
				CommonUITask.Instance.ShowItemDescView(m_itemConf.ItemType, m_itemConf.ID, gameObject);
			});
		}
	}

	private void ShowInternal()
	{
		m_iconImage.sprite = AssetUtility.GetSprite(m_itemConf.ItemIcon);
		m_text.text = m_count.ToString();
		m_titleText.text = m_maxCount.ToString();
	}

	private void OnAdd()
	{
		m_count++;
		m_count = ((m_count >= m_maxCount) ? m_maxCount : m_count);
		ShowInternal();
		if (EventOnItemChg != null)
		{
			EventOnItemChg();
		}
	}

	private void OnMinus()
	{
		m_count--;
		m_count = ((m_count > 0) ? m_count : 0);
		ShowInternal();
		if (EventOnItemChg != null)
		{
			EventOnItemChg();
		}
	}

	private void OnMaxCb()
	{
		m_count = m_maxCount;
		ShowInternal();
		if (EventOnItemChg != null)
		{
			EventOnItemChg();
		}
	}
}
