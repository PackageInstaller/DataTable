#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RecruitTeamRoomItem : AUILoopCell
{
	public bool isRecommend;

	public Image imgBg;

	public UITextMeshPro txtTitle;

	public GameObject grpDesc;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtRoleNum;

	public Transform grpTeam;

	public UIButton btnJoin;

	public UIButton btnCanNotJoin;

	public UIButton btnExpiredTime;

	private MonofriendListItem monoData;

	private ModelFriend _modelFriend;

	private ModelRecruitTeam _modelRecruitTeam;

	private RecruitTeamData? _teamData;

	private ulong teamId;

	private List<RecruitTeamHeadItem> _userHeadItemViewList = new List<RecruitTeamHeadItem>();

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonofriendListItem>();
		}
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		btnJoin.onClick.AddListener(OnBtnJoinTeam);
		btnCanNotJoin.onClick.AddListener(OnBtnCanNotJoin);
		btnExpiredTime.onClick.AddListener(OnBtnExpiredTime);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		foreach (RecruitTeamHeadItem userHeadItemView in _userHeadItemViewList)
		{
			userHeadItemView.Clear();
			Object.DestroyImmediate(userHeadItemView.gameObject);
		}
		_userHeadItemViewList.Clear();
		btnJoin.onClick.RemoveListener(OnBtnJoinTeam);
		btnCanNotJoin.onClick.RemoveListener(OnBtnCanNotJoin);
		btnExpiredTime.onClick.RemoveListener(OnBtnExpiredTime);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index && dataList.get_Item(index) != null)
		{
			teamId = (ulong)dataList.get_Item(index);
			RefreshUI();
		}
	}

	private void RefreshUI()
	{
		_teamData = (isRecommend ? _modelRecruitTeam.GetShowRecommendData(teamId) : _modelRecruitTeam.GetShowRecruitData(teamId));
		if (!_teamData.HasValue)
		{
			return;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_teamData.Value.RoomType);
		if (gameModeLobby == null)
		{
			CSnapLogInstance.Error($"[RecruitTeamRoomItem] roomType:{_teamData.Value.RoomType} no in tbGameModeLobby!");
			return;
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)gameModeLobby.GameModeName.Value, out var value);
		txtTitle.SetText(value);
		int count = _teamData.Value.PlayerList.Count;
		int num = 0;
		foreach (UserMatchBattleViewInfo player in _teamData.Value.PlayerList)
		{
			if (player.UserBaseSimpleShow != null)
			{
				num++;
			}
		}
		bool isMax = count == num;
		txtRoleNum.SetText($"{num}/{count}");
		RefreshPlayerHeadList(_teamData.Value.PlayerList, count);
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		ulong num2 = (model.IsInBattleTeam() ? model.GetBattleTeam().teamId : 0);
		RefreshButtonStatue(_teamData.Value.InvalidReason != 0, isMax, num2 == _teamData.Value.TeamId);
		LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(_teamData.Value.Dan);
		UIUtils.SetActive(grpDesc, ladderTier != null);
		txtDesc.SetTBText(ladderTier?.TierName);
	}

	private void RefreshPlayerHeadList(List<UserMatchBattleViewInfo> playerList, int maxCount)
	{
		for (int i = 0; i < maxCount; i++)
		{
			UserMatchBattleViewInfo userData = null;
			if (playerList.Count > i)
			{
				userData = playerList.get_Item(i);
			}
			RecruitTeamHeadItem recruitTeamHeadItem;
			if (_userHeadItemViewList.Count <= i)
			{
				recruitTeamHeadItem = AssetFacade4Lobby.InstantiateGameObject("RecruitTeamHeadItem", grpTeam).GetComponent<RecruitTeamHeadItem>();
				_userHeadItemViewList.Add(recruitTeamHeadItem);
			}
			else
			{
				recruitTeamHeadItem = _userHeadItemViewList.get_Item(i);
				UIUtils.SetActive(recruitTeamHeadItem.gameObject, flag: true);
			}
			recruitTeamHeadItem.RefreshUI(userData);
		}
		if (_userHeadItemViewList.Count > maxCount)
		{
			for (int j = playerList.Count; j < _userHeadItemViewList.Count; j++)
			{
				UIUtils.SetActive(_userHeadItemViewList.get_Item(j).gameObject, flag: false);
			}
		}
	}

	private void RefreshButtonStatue(bool invalid, bool isMax, bool isSelf)
	{
		UIUtils.SetActive(btnJoin.gameObject, !(invalid | isMax | isSelf));
		UIUtils.SetActive(btnCanNotJoin.gameObject, isMax | isSelf);
		UIUtils.SetActive(btnExpiredTime.gameObject, invalid);
	}

	private void OnBtnJoinTeam()
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model != null && model.IsTeamInMatching())
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110020uL);
		}
		else
		{
			_modelRecruitTeam.CS_EnterTeamRecruitment(teamId);
		}
	}

	private void OnBtnCanNotJoin()
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model != null && model.IsTeamInMatching())
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110020uL);
			return;
		}
		if (!_teamData.HasValue || _teamData.Value.InvalidReason != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110022uL);
			return;
		}
		int count = _teamData.Value.PlayerList.Count;
		int num = 0;
		foreach (UserMatchBattleViewInfo player in _teamData.Value.PlayerList)
		{
			if (player.UserBaseSimpleShow != null)
			{
				num++;
			}
		}
		if (count == num)
		{
			string language = LocalizationManager.Instance.GetLanguage(110023uL);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(language);
		}
	}

	private void OnBtnExpiredTime()
	{
		if (!_teamData.HasValue || _teamData.Value.InvalidReason != 0)
		{
			string language = LocalizationManager.Instance.GetLanguage(110025uL);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(language);
		}
	}
}
