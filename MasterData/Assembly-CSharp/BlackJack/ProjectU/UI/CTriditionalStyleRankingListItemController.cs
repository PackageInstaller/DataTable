using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankingListItemController : RankingListItemController
{
	private UserSummary m_userSummary;

	private Button m_charButton;

	[AutoBind("./Item/TextState/MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_formationButton;

	[AutoBind("./Item/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charRoot;

	public event Action<UserSummary, GameObject> EventOnFormationButtonClick;

	private void Start()
	{
	}

	public override void Init(UIControllerBase _1, bool _1 = true)
	{
		base.Init(_1, _1);
		StrongCharBtn.onClick.RemoveAllListeners();
		m_formationButton.onClick.AddListener(OnFormationButtonClick);
		m_charRoot.gameObject.GetOrAddComponent<EmptyImage>();
		m_charButton = m_charRoot.gameObject.GetOrAddComponent<Button>();
		m_charButton.onClick.AddListener(OnStrongCharBtnClick);
	}

	public void SetSelfDefaultScore(string _1)
	{
		Text resultTextSelf = ResultTextSelf;
		string text = (ReputationTextSelf.text = _1);
		resultTextSelf.text = text;
	}

	public override void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
		base.ShowSelfInfo(_1, _1);
		m_userSummary = GameStaticVar.gamePlayer._0024OSD();
		if (_1 != null)
		{
			Text resultTextSelf = ResultTextSelf;
			string text = (ReputationTextSelf.text = _1.Score.ToString());
			resultTextSelf.text = text;
		}
	}

	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		m_userSummary = _1;
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		StrongCharBtn.SetActiveSafely(_1: true);
		Text magnifierText = MagnifierText;
		Text resultText = ResultText;
		string text = (ReputationText.text = _1.ToString());
		string text3 = (resultText.text = text);
		magnifierText.text = text3;
	}

	private void OnFormationButtonClick()
	{
		if (EventOnFormationButtonClick != null)
		{
			EventOnFormationButtonClick(m_userSummary, m_formationButton.gameObject);
		}
	}
}
