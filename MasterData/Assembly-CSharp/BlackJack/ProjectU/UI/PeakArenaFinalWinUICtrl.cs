using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaFinalWinUICtrl : UIControllerBase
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
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_canClick = true;
		});
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		int num = _1.peakArenaResultFeatureData.curPeakArenaRank / 2;
		if (num == 1)
		{
			m_rankText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaKOChampion);
			m_descText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaRankWinCongrate_1);
		}
		else
		{
			m_rankText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaKOGrade), num);
			m_descText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaRankWinCongrate);
		}
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				actionOnClose?.Invoke();
			});
		}
	}
}
