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

	public override void Init(UIControllerBase _1, bool _1 = true)
	{
		base.Init(_1, _1);
		StrongCharBtn.onClick.RemoveAllListeners();
		m_formationButton.onClick.AddListener(OnFormationButtonClick);
		m_charRoot.gameObject.GetOrAddComponent<EmptyImage>();
		m_charButton = m_charRoot.gameObject.GetOrAddComponent<Button>();
		m_charButton.onClick.AddListener(OnStrongCharBtnClick);
	}

	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		m_userSummary = _1;
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		TextState.SetToUIStateExtra("RankSelf");
		int _2 = 0;
		int _3 = 0;
		JiuRuProEntryInfo._0024Ejb(_1, ref _2, ref _3);
		m_difficultlyText.SetTextSafely(_2);
		m_roundText.SetTextSafely(_3);
	}

	public override void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
		base.ShowSelfInfo(_1, _1);
		TextState.SetToUIStateExtra("RankSelf");
		int _2 = 0;
		int _3 = 0;
		bool flag = RankingListUIUtil.IsMeInRank(_1);
		JiuRuProEntryInfo._0024Ejb(flag ? _1.Score : 0, ref _2, ref _3);
		m_difficultlyText.SetTextSafely(flag ? _2.ToString() : "-");
		m_roundText.SetTextSafely(flag ? _3.ToString() : "-");
	}

	private void OnFormationButtonClick()
	{
		if (EventOnFormationButtonClick != null)
		{
			EventOnFormationButtonClick(m_userSummary, m_formationButton.gameObject);
		}
	}
}
