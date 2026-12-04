using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class FriendMainCellItemView : AUIItemView
{
	private MonofriendListItem monoData;

	private UserBaseSimpleShow _userBaseSimple;

	private int _headId;

	private int _frameId;

	private int _cardId;

	private int _level;

	private int _titleId;

	private LobbyUserDecorationInfo _cardInfo;

	private UserHeadItemView _userHeadItemView;

	private ComUserTitleItemView _userTitleItemView;

	private ComUserNameItem _comUserName;

	protected override void OnOpen()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonofriendListItem>();
		}
		_userHeadItemView = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		_comUserName = monoData.ComUserNameItem.GetComponent<ComUserNameItem>();
		_userTitleItemView = monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>();
		RefreshBseInfo();
		RefreshDecoration();
		_comUserName.RefreshSelfData();
		_comUserName.Resize();
		monoData.txtState.SetText(368uL);
	}

	protected override void OnClose()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_cardInfo);
	}

	private void RefreshBseInfo()
	{
		TierRes tierRes = null;
		if (_userBaseSimple == null)
		{
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			_level = model.UserData.Level;
			tierRes = ModelFacade4All.GetModel<ModelBattleSeason>().GetCurDanTb()?.GetTbTierRes();
		}
		else
		{
			_level = _userBaseSimple.Level;
			tierRes = PbConfigManager.GetTables().TbLadderTier.Get(_userBaseSimple.Dan)?.GetTbTierRes();
		}
		if (tierRes != null)
		{
			monoData.goRank.SetActive(value: true);
			UIUtils.SetImageAsync(tierRes.TierIcon, monoData.imgRankIcon);
			monoData.txtRankName.SetTBText(tierRes.TierName);
		}
		else
		{
			monoData.goRank.SetActive(value: false);
		}
		monoData.goGrade.SetActive(value: false);
	}

	private void RefreshDecoration()
	{
		monoData.goMaskIon.SetActive(value: true);
		_userHeadItemView.Refresh(_headId, _frameId, _level);
		_userTitleItemView.Refresh(_titleId);
		_userTitleItemView.ResetRectTransLeftMid();
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_cardInfo);
		_cardInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(_cardId, monoData.transFriendListCardMask, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
		if (_cardInfo.gObj != null)
		{
			RectTransform rectTransform = _cardInfo.gObj.transform as RectTransform;
			if (rectTransform != null)
			{
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.offsetMin = Vector2.zero;
				rectTransform.offsetMax = Vector2.zero;
			}
		}
	}

	public void RefreshUser(UserBaseSimpleShow userBaseSimple)
	{
		_userBaseSimple = userBaseSimple;
		if (userBaseSimple == null)
		{
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			_headId = model.UserData.head.headId;
			_frameId = model.UserData.head.frameId;
			_cardId = model.UserData.head.cardId;
			_titleId = model.UserData.head.honorificId;
			_level = model.UserData.Level;
		}
		else
		{
			_headId = _userBaseSimple.Head.HeadId;
			_frameId = _userBaseSimple.Head.FrameId;
			_cardId = _userBaseSimple.Head.ProfileCardId;
			_titleId = _userBaseSimple.Head.HonorificId;
			_level = _userBaseSimple.Level;
		}
		if (monoData != null)
		{
			RefreshBseInfo();
			RefreshDecoration();
		}
	}

	public void RefreshDecoration(int headId, int frameId, int cardId, int titleId)
	{
		_headId = headId;
		_frameId = frameId;
		_cardId = cardId;
		_titleId = titleId;
		if (monoData != null)
		{
			RefreshDecoration();
		}
	}

	public void Resize()
	{
		if (_comUserName != null)
		{
			_comUserName.Resize();
		}
	}

	public void PlayDecoration()
	{
		_cardInfo.Play();
	}
}
