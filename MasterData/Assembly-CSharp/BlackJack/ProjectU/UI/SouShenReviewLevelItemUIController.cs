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

	public void UpdateItem(int _1, int _1, List<int> _1)
	{
		m_levelId = _1;
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		int num = _1.IndexOf(_1);
		m_titleNameText.text = $"{_1 + 1}-{num + 1}";
		m_nameText.text = ConfigDataUtils._0024kGb(configDataSouShenExploreEventInfo.NameStrKey);
	}

	private void OnReviewButtonClick()
	{
		if (EventOnReviewButtonClick != null)
		{
			EventOnReviewButtonClick(m_levelId);
		}
	}
}
