using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteItemUICtrl : UIControllerBase
{
	public Action<int, int, int> ActionOnVotingSlipChange;

	private int m_leftVoteNum;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_reduceButton;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_addButton;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_maxButton;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_reduceBtnState;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_addBtnState;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_maxBtnState;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	public int VoteItemId { get; private set; }

	public int VoteNum { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addButton.onClick.AddListener(OnAddClick);
		m_reduceButton.onClick.AddListener(OnMinusClick);
		m_maxButton.onClick.AddListener(OnMaxClick);
	}

	public void UpdateInfo(int _1, int _1, int _1, bool _1)
	{
		m_leftVoteNum = _1;
		VoteItemId = _1;
		VoteNum = _1;
		m_valueText.SetTextSafely(_1);
		string text = ((_1 > 0 && _1 < ActivityVoteUICtrl.VoteMax && !_1) ? "Normal" : "Grey");
		m_maxBtnState.SetToUIStateExtra(text);
		m_addBtnState.SetToUIStateExtra(text);
		m_reduceBtnState.SetToUIStateExtra((_1 > 0 && !_1) ? "Normal" : "Grey");
	}

	private void OnAddClick()
	{
		if (VoteNum < ActivityVoteUICtrl.VoteMax && m_leftVoteNum > 0 && ActionOnVotingSlipChange != null)
		{
			ActionOnVotingSlipChange(VoteItemId, 1, VoteNum);
		}
	}

	private void OnMinusClick()
	{
		if (VoteNum > 0 && ActionOnVotingSlipChange != null)
		{
			ActionOnVotingSlipChange(VoteItemId, -1, VoteNum);
		}
	}

	private void OnMaxClick()
	{
		if (VoteNum < ActivityVoteUICtrl.VoteMax && m_leftVoteNum > 0 && ActionOnVotingSlipChange != null)
		{
			int num = ActivityVoteUICtrl.VoteMax - VoteNum;
			num = ((num > m_leftVoteNum) ? m_leftVoteNum : num);
			ActionOnVotingSlipChange(VoteItemId, num, VoteNum);
		}
	}
}
