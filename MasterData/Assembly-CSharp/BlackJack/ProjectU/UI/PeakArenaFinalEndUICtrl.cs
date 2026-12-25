using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaFinalEndUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnButton;

	[AutoBind("./Detail/RankText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rankText;

	[AutoBind("./Detail/DetailGroup/PrestigeLevelDesc/HeroLevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	public Action actionOnClose;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnButton.onClick.AddListener(OnReturnBtnClicked);
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_canClick = true;
		});
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		int curPeakArenaRank = p1.peakArenaResultFeatureData.curPeakArenaRank;
		if (curPeakArenaRank == 2)
		{
			m_rankText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOSecond);
			m_descText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaRankLoseCongrate_2);
		}
		else
		{
			m_rankText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOGrade), curPeakArenaRank);
			m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaRankLoseCongrateFormat), curPeakArenaRank);
		}
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				actionOnClose?.Invoke();
			});
		}
	}
}
