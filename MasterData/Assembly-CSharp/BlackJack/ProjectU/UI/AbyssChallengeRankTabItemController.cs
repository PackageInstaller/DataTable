using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeRankTabItemController : UIControllerBase
{
	private RankingListType m_rankType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private event Action<RankingListType> EventOnButtonClick;

	public void Init(Action<RankingListType> _1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = _1;
	}

	public void UpdateItem(RankingListType _1, bool _1, bool _1)
	{
		m_rankType = _1;
		m_stateCtrl.SetToUIStateExtra(_1 ? "Common" : "NotSelected");
		if (_1)
		{
			ConfigDataAbysslChallengeRankInfo configDataAbysslChallengeRankInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRankInfo(SoulAbyssNewHardUtil.GetRankIndex(_1));
			if (configDataAbysslChallengeRankInfo != null)
			{
				DateTime result = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime.TryParse(configDataAbysslChallengeRankInfo.RankResetTime, out result);
				m_timeText.SetTextSafely(result.ToString("yyyy/MM/dd"));
			}
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_rankType);
		}
	}
}
