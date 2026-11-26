using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageDungeonMultiplayerVote")]
public class PageDungeonMultiplayerVote : Page, IUpdateSystem
{
	public const string Name = "pageDungeonMultiplayerVote";

	public const string PrefabPath = "UI/Pages/Dungeon/";

	private LButton m_SureButton;

	private LButton m_CancelButton;

	private LUIStateController m_MainStateCtrl;

	private LUIStateController m_VoteStateCtrl1;

	private LUIStateController m_VoteStateCtrl2;

	private LUIStateController m_VoteStateCtrl3;

	private LSlider m_ProgressBar;

	private GameObject m_goSureButton;

	private GameObject m_goCancelButton;

	private RectTransform rt_bg;

	private RectTransform rt_content;

	private LTextMeshProUGUI txt_title;

	private Animation anim_board;

	private bool m_hasReplied;

	private List<LUIStateController> m_VoteStateCtrlList = new List<LUIStateController>();

	private PageDungeonMultiplayerVoteData VoteData => options as PageDungeonMultiplayerVoteData;

	public override void Created()
	{
		if (options is PageDungeonMultiplayerVoteData)
		{
			m_SureButton = bind.GetComponent<LButton>("btn_confirm");
			m_CancelButton = bind.GetComponent<LButton>("btn_cancel");
			m_goSureButton = bind.GetComponent<RectTransform>("go_confirm")?.gameObject;
			m_goCancelButton = bind.GetComponent<RectTransform>("go_cancel")?.gameObject;
			rt_bg = bind.GetComponent<RectTransform>("rt_bg");
			rt_content = bind.GetComponent<RectTransform>("rt_content");
			m_ProgressBar = bind.GetComponent<LSlider>("progressBar");
			txt_title = bind.GetComponent<LTextMeshProUGUI>("txt_title");
			m_MainStateCtrl = bind.GetComponent<LUIStateController>("rootState");
			m_VoteStateCtrl1 = bind.GetComponent<LUIStateController>("voteImage1");
			m_VoteStateCtrl2 = bind.GetComponent<LUIStateController>("voteImage2");
			m_VoteStateCtrl3 = bind.GetComponent<LUIStateController>("voteImage3");
			anim_board = bind.GetComponent<Animation>("anim_board");
			m_VoteStateCtrlList.Clear();
			m_VoteStateCtrlList.Add(m_VoteStateCtrl1);
			m_VoteStateCtrlList.Add(m_VoteStateCtrl2);
			m_VoteStateCtrlList.Add(m_VoteStateCtrl3);
			RefreshVoteNum();
			m_SureButton.onClick.AddListener(OnClickSureBtn);
			m_CancelButton.onClick.AddListener(OnClickCancelBtn);
			adjustAnchoredPosition();
		}
	}

	public override void OnClose()
	{
		m_SureButton.onClick.RemoveListener(OnClickSureBtn);
		m_CancelButton.onClick.RemoveListener(OnClickCancelBtn);
		OnCloseCallback();
	}

	public override void OnOpen()
	{
	}

	public void OnUpdate(float time)
	{
		if (VoteData != null && VoteData.multipleVoteHandler != null)
		{
			RefreshVoteState();
			RefreshVoteCountDown();
		}
	}

	private void OnClickSureBtn()
	{
		if (VoteData != null && VoteData.multipleVoteHandler != null)
		{
			VoteData.multipleVoteHandler.OnClickSureBtn();
		}
		onReplied();
	}

	private void OnClickCancelBtn()
	{
		if (VoteData != null && VoteData.multipleVoteHandler != null)
		{
			VoteData.multipleVoteHandler.OnClickCancelBtn();
		}
		onReplied();
	}

	private void adjustAnchoredPosition()
	{
		switch (VoteData.multipleVoteHandler.GetVotingType())
		{
		case WorldVotingType.WorldVotingTypeTransfer:
			txt_title.text = TDWordsTable.GetValue("notice_dungeon_transmit");
			rt_content.anchoredPosition = new Vector2(-298f, -110f);
			break;
		case WorldVotingType.WorldVotingTypeTimeLine:
			rt_content.anchoredPosition = new Vector2(-298f, -180f);
			break;
		}
	}

	private void onReplied()
	{
		if (!m_hasReplied)
		{
			anim_board?.Play("anim_multi_skipplot_click");
			m_hasReplied = true;
		}
		if (m_goSureButton != null)
		{
			m_goSureButton.SetActive(value: false);
		}
		if (m_goCancelButton != null)
		{
			m_goCancelButton.SetActive(value: false);
		}
		rt_bg.sizeDelta = new Vector2(489f, 100f);
	}

	private void RefreshVoteState()
	{
		if (!m_MainStateCtrl || VoteData == null || VoteData.multipleVoteHandler == null)
		{
			return;
		}
		int num = 0;
		foreach (WorldVotingVal item in VoteData.multipleVoteHandler.GetCurrentVotingVal())
		{
			LUIStateController lUIStateController = m_VoteStateCtrlList.get_Item(num);
			switch (item)
			{
			case WorldVotingVal.WorldVotingValYes:
				lUIStateController.SetToUIState("Argree");
				break;
			case WorldVotingVal.WorldVotingValNo:
				lUIStateController.SetToUIState("Oppose");
				break;
			default:
				lUIStateController.SetToUIState("None");
				break;
			}
			num++;
		}
		switch (VoteData.multipleVoteHandler.GetSelfVotingVal())
		{
		case WorldVotingVal.WorldVotingValYes:
			m_MainStateCtrl.SetToUIState("Agree");
			onReplied();
			break;
		case WorldVotingVal.WorldVotingValNo:
			m_MainStateCtrl.SetToUIState("Disagree");
			onReplied();
			break;
		default:
			m_MainStateCtrl.SetToUIState("WaitVote");
			break;
		}
	}

	private void RefreshVoteCountDown()
	{
		if ((bool)m_ProgressBar && VoteData != null && VoteData.multipleVoteHandler != null)
		{
			if (VoteData.multipleVoteHandler.GetLeftTime() < 3f && !anim_board.IsPlaying("anim_multi_skipplot_point") && !m_hasReplied)
			{
				anim_board?.Play("anim_multi_skipplot_point");
			}
			float value = VoteData.multipleVoteHandler.GetLeftTime() / VoteData.multipleVoteHandler.GetDuration();
			m_ProgressBar.value = value;
		}
	}

	private void RefreshVoteNum()
	{
		for (int i = 0; i < m_VoteStateCtrlList.Count; i++)
		{
			LUIStateController lUIStateController = m_VoteStateCtrlList.get_Item(i);
			if ((bool)lUIStateController)
			{
				lUIStateController.gameObject.SetActive(i < VoteData.multipleVoteHandler.GetVoteNum());
			}
		}
	}
}
