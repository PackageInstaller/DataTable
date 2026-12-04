using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class RecruitTeamHeadItem : AUIItemView
{
	public GameObject goEmpty;

	public Transform transPlayer;

	public GameObject imgLeaderIcon;

	private UserMatchBattleViewInfo userMatchBattleViewInfo;

	private UserHeadItemView userItemView;

	public void RefreshUI(UserMatchBattleViewInfo userData)
	{
		this.userMatchBattleViewInfo = userData;
		UIUtils.SetActive(imgLeaderIcon, this.userMatchBattleViewInfo?.Owner ?? false);
		UIUtils.SetActive(transPlayer.gameObject, this.userMatchBattleViewInfo != null);
		UIUtils.SetActive(goEmpty, this.userMatchBattleViewInfo == null);
		if (userItemView != null)
		{
			userItemView.RemoveButtonAction();
			GameObject go = userItemView.gameObject;
			UserMatchBattleViewInfo userMatchBattleViewInfo = this.userMatchBattleViewInfo;
			UIUtils.SetActive(go, userMatchBattleViewInfo != null && userMatchBattleViewInfo.UserBaseSimpleShow != null);
		}
		if (this.userMatchBattleViewInfo?.UserBaseSimpleShow != null)
		{
			if (userItemView == null)
			{
				GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("UserHeadItemView", transPlayer);
				userItemView = gameObject.GetComponent<UserHeadItemView>();
			}
			userItemView.RemoveButtonAction();
			userItemView.SetButtonAction(OnClickHeadBtn);
			userItemView.Refresh(this.userMatchBattleViewInfo.UserBaseSimpleShow.Head.HeadId, this.userMatchBattleViewInfo.UserBaseSimpleShow.Head.FrameId, this.userMatchBattleViewInfo.UserBaseSimpleShow.Level);
		}
	}

	protected override void OnClear()
	{
		if (userItemView != null)
		{
			userItemView.RemoveButtonAction();
			userItemView.Clear();
			Object.DestroyImmediate(userItemView.gameObject);
		}
		userItemView = null;
		userMatchBattleViewInfo = null;
	}

	private void OnClickHeadBtn()
	{
		if (userMatchBattleViewInfo != null)
		{
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			if (userMatchBattleViewInfo.UserBaseSimpleShow.UserId != model.RoleId)
			{
				ModelFacade4All.GetModel<ModelFriend>().OpenFriendInfoWindow(userMatchBattleViewInfo.UserBaseSimpleShow, transform);
			}
		}
	}
}
