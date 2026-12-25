using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenReviewLevelItemUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewButton;

	[AutoBind("./ChapterNumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleNameText;

	[AutoBind("./ChapterNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<int> EventOnReviewButtonClick;

	public void Init()
	{
		m_reviewButton.OnClick.RemoveListener(OnReviewButtonClick);
		m_reviewButton.OnClick.AddListener(OnReviewButtonClick);
	}

	public void UpdateItem(int p1, int p2, List<int> p3)
	{
		m_levelId = p2;
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p2);
		int num = p3.IndexOf(p2);
		m_titleNameText.text = $"{p1 + 1}-{num + 1}";
		m_nameText.text = ConfigDataUtils._0024Shb(configDataSouShenExploreEventInfo.NameStrKey);
	}

	private void OnReviewButtonClick()
	{
		if (EventOnReviewButtonClick != null)
		{
			EventOnReviewButtonClick(m_levelId);
		}
	}
}
