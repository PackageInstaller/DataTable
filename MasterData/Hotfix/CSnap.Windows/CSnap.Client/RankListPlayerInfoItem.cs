using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RankListPlayerInfoItem : AUILoopCell
{
	private enum RankCellType
	{
		First,
		Second,
		Third,
		Other,
		Self
	}

	private enum RankScoreDisplayType
	{
		Normal,
		Duration
	}

	private int[] RankCellBg = new int[4] { 523, 524, 525, 526 };

	private int[] RankIndexImg = new int[3] { 527, 529, 531 };

	private int[] RankIndexBg = new int[3] { 528, 530, 532 };

	private string[] IndexDecColor = new string[5] { "ffe169", "c9dbea", "efab8a", "01090a", "01090a" };

	private MonoRankListPlayerInfoItem _monoData;

	private RankData _curRankData;

	private UIButton _btn;

	private Animator _animator;

	private ComUserTitleItemView _userTitleItemView;

	private List<LobbyUserDecorationInfo> userDecorationInfos = new List<LobbyUserDecorationInfo>();

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoRankListPlayerInfoItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		if (_userTitleItemView == null)
		{
			_userTitleItemView = _monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>();
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		ClearCard();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		if (dataList != null && index >= 0 && index <= dataList.Count - 1)
		{
			_monoData.Root.GetComponent<Animation>().Play("Ani_StoreSkinProductCell_In");
			StartCoroutine(RefreshCoroutine(dataList, index));
			Signals.Get<RankScrollViewCellChanged>().Dispatch(index);
		}
	}

	private IEnumerator RefreshCoroutine(IList dataList, int index)
	{
		yield return null;
		ClearCard();
		RefreshCell((RankData)dataList.get_Item(index));
		_btn.onClick.RemoveAllListeners();
		_btn.onClick.AddListener(OnClickHeadBtn);
	}

	public void RefreshCell(RankData rankData)
	{
		_curRankData = rankData;
		RefreshRankIndex(_curRankData);
		RefreshUserHead(_curRankData);
		RefreshScore(_curRankData);
		RefreshIndexAnim();
		_monoData.txtIndex.SetText(IntToStringCache.ToStringCached(rankData.RankIndex));
	}

	private void RefreshRankIndex(RankData rankData)
	{
		bool flag = rankData.RankIndex <= 3;
		int num = (flag ? (rankData.RankIndex - 1) : 3);
		UIUtils.SetImageAsync(RankCellBg[num], _monoData.imgBg);
		UIUtils.SetActive(_monoData.imgImgDec1.gameObject, flag);
		UIUtils.SetImageColor(_monoData.imgImgDec2, IndexDecColor[num]);
		UIUtils.SetActive(_monoData.imgIndexTopBg.gameObject, flag);
		UIUtils.SetActive(_monoData.goIndexBg, !flag);
		if (flag)
		{
			UIUtils.SetImageColor(_monoData.imgImgDec1, IndexDecColor[num]);
			UIUtils.SetImageAsync(RankIndexBg[num], _monoData.imgIndexTopBg);
			UIUtils.SetImageAsync(RankIndexImg[num], _monoData.imgIndex);
		}
		else
		{
			UIUtils.SetActive(_monoData.txtIndex.gameObject, flag: true);
			UIUtils.SetActive(_monoData.txtIndexEmpty.gameObject, flag: false);
			_monoData.txtIndex.SetText(IntToStringCache.ToStringCached(rankData.RankIndex));
		}
	}

	public void RefreshIndexAnim()
	{
		if (_animator == null)
		{
			_animator = GetComponent<Animator>();
		}
		int layerIndex = _animator.GetLayerIndex("RankNumLayer");
		string stateName = ((_curRankData.RankIndex <= 3) ? ("RankListNum" + IntToStringCache.ToStringCached(_curRankData.RankIndex)) : "RankListNumOther");
		_animator.Play(stateName, layerIndex);
	}

	public void RefreshUserCard(UserBaseSimpleShow info)
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(info.Head.ProfileCardId);
		if (decorationConfig != null)
		{
			LobbyUserDecorationInfo item = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, _monoData.transFriendListCard, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
			if (item.gObj != null)
			{
				RectTransform rectTransform = item.gObj.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
				}
				userDecorationInfos.Add(item);
			}
			UIUtils.SetActive(_monoData.transFriendListCard.gameObject, info.Head.ProfileCardId != 30001);
		}
		else
		{
			UIUtils.SetActive(_monoData.transFriendListCard.gameObject, flag: false);
		}
	}

	private void ClearCard()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		if (!(_monoData == null))
		{
			UIUtils.SetActive(_monoData.transFriendListCard.gameObject, flag: false);
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		if (_animator == null)
		{
			_animator = GetComponent<Animator>();
		}
		_animator.Rebind();
		if (_btn != null)
		{
			_btn.onClick.RemoveAllListeners();
		}
	}

	private void RefreshUserHead(RankData rankData)
	{
		if (rankData.DataEntity != null && rankData.DataEntity.UserData != null && rankData.DataEntity.UserData.BaseInfo != null)
		{
			_monoData.ComUserNameItem.GetComponent<ComUserNameItem>()?.RefreshData(rankData.DataEntity.UserData.BaseInfo, showRank: true);
			_userTitleItemView.Refresh(rankData.DataEntity.UserData.BaseInfo.Head.HonorificId);
			_userTitleItemView.ResetRectTransLeftMid();
		}
		UserHeadItemView component = _monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		UIUtils.SetActive(_monoData.UserHeadItemView.gameObject, component != null);
		if (!(component == null) && rankData.DataEntity != null && rankData.DataEntity.UserData != null && rankData.DataEntity.UserData.BaseInfo != null)
		{
			UserBaseSimpleShow baseInfo = rankData.DataEntity.UserData.BaseInfo;
			component.Refresh(baseInfo.Head.HeadId, baseInfo.Head.FrameId, baseInfo.Level);
			RefreshUserCard(rankData.DataEntity.UserData.BaseInfo);
		}
	}

	private void RefreshScore(RankData rankData)
	{
		UIUtils.SetActive(_monoData.txtScoreNum.gameObject, flag: true);
		UIUtils.SetActive(_monoData.txtScrollEmpty.gameObject, flag: false);
		RankRule rankRule = PbConfigManager.GetTables().TbRankRule.Get(rankData.RankType);
		if (rankRule == null || rankRule.DisplayType == 0)
		{
			_monoData.txtScoreNum.SetText(LongToStringCache.ToStringCached(rankData.Score));
		}
		else if (rankRule.DisplayType == 1)
		{
			_monoData.txtScoreNum.SetText(UIUtils.TimeSpan2String(TimeSpan.FromSeconds(rankData.Score)));
		}
	}

	private void OnClickHeadBtn()
	{
		if (_curRankData != null && ModelFacade4All.GetModel<ModelPlayer>().RoleId != _curRankData.DataEntity.UserData.UserId)
		{
			ModelFacade4All.GetModel<ModelFriend>().OpenFriendInfoWindow(_curRankData.DataEntity.UserData.BaseInfo, transform);
		}
	}

	public void RefreshSelfData(RankData selfData, int curRankType)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoRankListPlayerInfoItem>();
		}
		_curRankData = selfData;
		RankRule rankRule = PbConfigManager.GetTables().TbRankRule.Get(curRankType);
		bool flag = selfData != null && selfData.Score > 0;
		bool flag2 = selfData != null && selfData.RankIndex > 0 && selfData.RankIndex <= rankRule.MyRank;
		_monoData.txtIndexEmpty.gameObject.SetActive(!flag || !flag2);
		_monoData.txtIndex.gameObject.SetActive(flag & flag2);
		_monoData.txtScoreNum.gameObject.SetActive(flag);
		_monoData.txtScrollEmpty.gameObject.SetActive(!flag);
		if (!flag)
		{
			LocalizationManager.Instance.TryGetLanguage(11008uL, out var value);
			_monoData.txtScrollEmpty.SetText(value);
			_monoData.txtIndexEmpty.SetTBText(11009);
		}
		else if (flag2)
		{
			RefreshScore(selfData);
			_monoData.txtIndex.SetText(IntToStringCache.ToStringCached(selfData.RankIndex));
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage(11009uL, out var value2);
			_monoData.txtScoreNum.SetText(selfData.Score.ToString());
			_monoData.txtIndexEmpty.SetText(value2);
		}
		_monoData.ComUserNameItem.GetComponent<ComUserNameItem>()?.RefreshSelfData();
		UserHeadItemView component = _monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		UIUtils.SetActive(_monoData.UserHeadItemView.gameObject, component != null);
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		component.Refresh(model.UserData.head.headId, model.UserData.head.frameId, model.UserData.Level);
	}
}
