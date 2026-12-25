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

	public override void Init(UIControllerBase p1, bool p2 = true)
	{
		base.Init(p1, p2);
		StrongCharBtn.onClick.RemoveAllListeners();
		m_formationButton.onClick.AddListener(OnFormationButtonClick);
		m_charRoot.gameObject.GetOrAddComponent<EmptyImage>();
		m_charButton = m_charRoot.gameObject.GetOrAddComponent<Button>();
		m_charButton.onClick.AddListener(OnStrongCharBtnClick);
	}

	public void SetSelfDefaultScore(string p1)
	{
		Text resultTextSelf = ResultTextSelf;
		string text = (ReputationTextSelf.text = p1);
		resultTextSelf.text = text;
	}

	public override void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
		base.ShowSelfInfo(p1, p2);
		m_userSummary = GameStaticVar.gamePlayer._0024izD();
		if (p2 != null)
		{
			Text resultTextSelf = ResultTextSelf;
			string text = (ReputationTextSelf.text = p2.Score.ToString());
			resultTextSelf.text = text;
		}
	}

	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		m_userSummary = p1;
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		StrongCharBtn.SetActiveSafely(p2: true);
		Text magnifierText = MagnifierText;
		Text resultText = ResultText;
		string text = (ReputationText.text = p3.ToString());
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
