using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardReportItemUIController : UIControllerBase
{
	public PeakArenaInfo m_arenaInfo;

	public bool m_isMyself;

	public int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./GradeIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeIconDummy;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./SessionIcon/SessionNumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sessionNumberText;

	[AutoBind("./RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankGroup;

	[AutoBind("./RankGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rankImage;

	[AutoBind("./RankGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./RankGroup/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneGroup;

	public void ShowView(PeakArenaInfo _1, bool _1, int _1)
	{
		m_arenaInfo = _1;
		m_isMyself = _1;
		m_index = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected virtual void ShowInternal()
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(m_arenaInfo.SeasonId);
		m_sessionNumberText.text = ((configDataPeakArenaSeasonInfo != null) ? configDataPeakArenaSeasonInfo.PlayOffSeasonNum.ToString() : m_arenaInfo.SeasonId.ToString());
		m_textNum.text = m_arenaInfo.Score.ToString();
		m_textNum.SetActiveSafely(m_arenaInfo.Grade >= 16);
		PeakArenaUtils.AttachGradeIcon(m_arenaInfo.Grade, m_gradeIconDummy.transform, _1: true);
		int playOffRank = m_arenaInfo.PlayOffRank;
		if (playOffRank == 0)
		{
			m_rankGroup.SetToUIStateExtra("None");
		}
		else if (playOffRank <= 3)
		{
			m_rankGroup.SetToUIStateExtra("Champion");
			UIUtility.SetRankImage(playOffRank, m_rankImage, m_rankText);
		}
		else
		{
			m_rankGroup.SetToUIStateExtra("RegularRank");
			m_rankText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaKOGrade), m_arenaInfo.PlayOffRank);
		}
		int num = m_index % 2;
		m_panelState.SetToUIStateExtra((num == 0) ? "WithWhiteBG" : "WithOrangeBG");
	}
}
