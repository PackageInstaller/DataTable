using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelBookAchievementCard : UIControllerBase
{
	private List<GameObject> m_lines;

	private float m_singleLineHeight = 38.6f;

	public ConfigDataHomeTravelAchievementInfo m_achievementVO;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./Title/TextGray", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitleGray;

	[AutoBind("./Treasure", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardStateCtrl;

	[AutoBind("./Treasure", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnReward;

	[AutoBind("./Treasure/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgRewardIcon;

	[AutoBind("./Treasure/TextCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRewardAmount;

	[AutoBind("./Treasure/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redMark;

	[AutoBind("./ContentLine", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_lineLayout;

	[AutoBind("./ContentLine/ImageLine", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabLine;

	[AutoBind("./Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtContent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_singleLineHeight = (m_prefabLine.transform as RectTransform).rect.height;
		m_txtContent.text = string.Empty;
		m_lines = new List<GameObject> { m_prefabLine };
		RefreshLines();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetStyle(bool p1, bool p2)
	{
		if (p1)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
			m_rewardStateCtrl.SetToUIStateExtra(p2 ? "Received" : "Normal");
			m_redMark.SetActiveSafely(!p2);
		}
		else
		{
			m_rewardStateCtrl.SetToUIStateExtra("Normal");
			m_stateCtrl.SetToUIStateExtra("Gray");
			m_redMark.SetActiveSafely(p2: false);
		}
	}

	public void SetTitle(string p1)
	{
		m_txtTitle.text = p1;
		m_txtTitleGray.text = p1;
	}

	public void SetContent(string p1, int p2, DateTime p3)
	{
		if (string.IsNullOrEmpty(p1))
		{
			m_txtContent.text = string.Empty;
		}
		else
		{
			string text = p1;
			if (text.Contains("{NAME}"))
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
				string newValue = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey) : string.Empty);
				text = text.Replace("{NAME}", newValue);
			}
			if (text.Contains("{DATE}"))
			{
				string newValue2 = $"{p3.Year:D4}/{p3.Month:D2}/{p3.Day:D2}";
				text = text.Replace("{DATE}", newValue2);
			}
			m_txtContent.text = text;
		}
		Invoke("RefreshLines", 0.05f);
	}

	public void SetRewardInfo(List<BagItem> p1)
	{
		BagItem bagItem = (p1.IsNullOrEmpty() ? null : p1.get_Item(0));
		if (bagItem == null)
		{
			m_rewardStateCtrl.gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_rewardStateCtrl.gameObject.SetActiveSafely(p2: true);
		m_txtRewardAmount.SetTextSafely(bagItem.m_count);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(bagItem.m_itemId);
		if (configDataItemInfo != null)
		{
			m_imgRewardIcon.SetActiveSafely(p2: true);
			m_imgRewardIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		else
		{
			m_imgRewardIcon.SetActiveSafely(p2: false);
		}
	}

	public void RefreshLines()
	{
		int num = Mathf.CeilToInt((string.IsNullOrEmpty(m_txtContent.text) ? 0f : m_txtContent.rectTransform.rect.height) / m_singleLineHeight);
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject;
			if (i <= m_lines.Count - 1)
			{
				gameObject = m_lines.get_Item(i);
			}
			else
			{
				gameObject = GameObjectInstanteUtil.Instantiate(m_prefabLine, m_lineLayout.transform);
				m_lines.Add(gameObject);
			}
			gameObject.SetActiveSafely(p2: true);
		}
		for (int j = num; j < m_lines.Count; j++)
		{
			m_lines.get_Item(j).SetActiveSafely(p2: false);
		}
	}
}
