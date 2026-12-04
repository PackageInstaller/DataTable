using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class RecruitTeamRecommendPanelItem : AUIItemView
{
	public UIScrollView scrollList;

	public GameObject goEmpty;

	public UIButton btnUpdate;

	public Image imgUpdateBg;

	public UITextMeshPro txtUpdateNum;

	public GameObject goUpdateBtnDown;

	public UIButton btnPublish;

	public UIButton btnStopPublish;

	public UIButton btnCanNoPublish;

	public UITextMeshPro txtPublish;

	public UITextMeshPro txtStopPublish;

	public UITextMeshPro txtCanNoPublish;

	private const float UpdateIntervalTime = 1f;

	private const float GetPublishIntervalTime = 4f;

	private float deltaTime;

	private ModelRecruitTeam _modelRecruitTeam;

	private float pullDeltaTime;

	private bool animShow;

	protected override void OnOpen()
	{
		Signals.Get<RecruitTeamStatusChangeSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<MatchEnterTeamSignal>().AddListener(CloseChatPanel);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<MatchRoomWindowSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<UpdateRecruitTeamListSignal>().AddListener(RefreshUI);
		Signals.Get<UpdateMatchTeamSignal>().AddListener(SetButtonStatus);
		Signals.Get<AddMatchTeamUserSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(RefreshRecruitBtn);
		btnUpdate.onClick.AddListener(OnBtnUpdateClick);
		btnPublish.onClick.AddListener(OnBtnPublishClick);
		btnStopPublish.onClick.AddListener(OnBtnPublishClick);
		btnCanNoPublish.onClick.AddListener(OnBtnPublishClick);
		deltaTime = 0f;
		pullDeltaTime = 0f;
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		_modelRecruitTeam.DefaultFilter();
		_modelRecruitTeam.CS_GetPublishTeam();
		SetButtonStatus();
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		Signals.Get<RecruitTeamStatusChangeSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<MatchEnterTeamSignal>().RemoveListener(CloseChatPanel);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<UpdateRecruitTeamListSignal>().RemoveListener(RefreshUI);
		Signals.Get<UpdateMatchTeamSignal>().RemoveListener(SetButtonStatus);
		Signals.Get<AddMatchTeamUserSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(RefreshRecruitBtn);
		btnUpdate.onClick.RemoveListener(OnBtnUpdateClick);
		btnPublish.onClick.RemoveListener(OnBtnPublishClick);
		btnStopPublish.onClick.RemoveListener(OnBtnPublishClick);
		btnCanNoPublish.onClick.RemoveListener(OnBtnPublishClick);
		_modelRecruitTeam = null;
		deltaTime = 0f;
		pullDeltaTime = 0f;
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		deltaTime += Time.deltaTime;
		if (deltaTime >= 1f)
		{
			RefreshUpdateTeamBtn();
			pullDeltaTime += deltaTime;
			if (pullDeltaTime >= 4f)
			{
				pullDeltaTime = 0f;
				AutoRefreshRecruitTeam();
			}
			deltaTime = 0f;
		}
	}

	private void AutoRefreshRecruitTeam()
	{
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		_modelRecruitTeam.CS_GetPublishTeam();
	}

	private void RefreshUI()
	{
		List<ulong> showRecruitTeamIdList = _modelRecruitTeam.GetShowRecruitTeamIdList();
		goEmpty.SetActive(showRecruitTeamIdList.Count == 0);
		scrollList.InitScrollView();
		if (showRecruitTeamIdList.Count > 0)
		{
			System.Random random = new System.Random();
			List<ulong> dataList = showRecruitTeamIdList.OrderBy((ulong x) => random.Next()).Take(Mathf.Min(showRecruitTeamIdList.Count, 2)).ToList();
			scrollList.UpdateScrollView(dataList);
		}
		else
		{
			scrollList.UpdateScrollView(showRecruitTeamIdList);
		}
	}

	public void PlayShowAni()
	{
		if (!animShow)
		{
			animShow = true;
			GetComponent<Animation>()?.Play("Ani_RecruitTeamRecommendPanelItem_In");
		}
	}

	public void PlayHideAni()
	{
		if (animShow)
		{
			animShow = false;
			GetComponent<Animation>()?.Play("Ani_RecruitTeamRecommendPanelItem_Out");
		}
	}

	public void PlayStopAni()
	{
		GetComponent<Animation>()?.Stop();
	}

	private void SetButtonStatus()
	{
		RefreshRecruitBtn();
		RefreshUpdateTeamBtn();
	}

	private void RefreshRecruitBtn(uint playerId)
	{
		RefreshRecruitBtn();
	}

	private void RefreshRecruitBtn()
	{
		_modelRecruitTeam.RefreshRecruitBtnImpl(btnPublish, btnStopPublish, btnCanNoPublish, txtStopPublish, txtCanNoPublish);
	}

	private void RefreshUpdateTeamBtn()
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		long num = _modelRecruitTeam.GetNextRefreshColdDate() - serverTimeStamp;
		UIUtils.SetActive(imgUpdateBg.gameObject, num <= 0);
		UIUtils.SetActive(goUpdateBtnDown, num > 0);
		UIUtils.SetActive(txtUpdateNum.gameObject, num > 0);
		if (num > 0)
		{
			LocalizationManager.Instance.TryGetLanguage(8190uL, out var value);
			txtUpdateNum.SetText(string.Format(value, num));
			btnUpdate.interactable = false;
		}
		else
		{
			btnUpdate.interactable = true;
		}
	}

	private void OnBtnUpdateClick()
	{
		_modelRecruitTeam.RefreshRecruitTeam();
		RefreshUpdateTeamBtn();
	}

	private void OnBtnPublishClick()
	{
		if (_modelRecruitTeam.CheckIsOpenRecruit())
		{
			_modelRecruitTeam.CS_PullOffTeam();
		}
		else
		{
			_modelRecruitTeam.CS_PublishTeam();
		}
	}

	private void CloseChatPanel()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("ChatPanelController");
	}
}
