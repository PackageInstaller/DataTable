using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProRankListItemController : RankingListItemController
{
	private UserSummary m_userSummary;

	private Button m_charButton;

	[AutoBind("./Item/TextState/RankTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultlyText;

	[AutoBind("./Item/TextState/RoundTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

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

	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		m_userSummary = p1;
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		TextState.SetToUIStateExtra("RankSelf");
		int p5 = 0;
		int p6 = 0;
		JiuRuProEntryInfo._0024nJb(p3, ref p5, ref p6);
		m_difficultlyText.SetTextSafely(p5);
		m_roundText.SetTextSafely(p6);
	}

	public override void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
		base.ShowSelfInfo(p1, p2);
		TextState.SetToUIStateExtra("RankSelf");
		int p3 = 0;
		int p4 = 0;
		bool flag = RankingListUIUtil.IsMeInRank(p2);
		JiuRuProEntryInfo._0024nJb(flag ? p2.Score : 0, ref p3, ref p4);
		m_difficultlyText.SetTextSafely(flag ? p3.ToString() : "-");
		m_roundText.SetTextSafely(flag ? p4.ToString() : "-");
	}

	private void OnFormationButtonClick()
	{
		if (EventOnFormationButtonClick != null)
		{
			EventOnFormationButtonClick(m_userSummary, m_formationButton.gameObject);
		}
	}
}
