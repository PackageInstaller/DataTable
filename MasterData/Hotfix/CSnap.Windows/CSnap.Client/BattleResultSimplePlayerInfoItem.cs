using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BattleResultSimplePlayerInfoItem : AUIItemView
{
	private MonoBattleResultSimplePlayerInfoItem monoData;

	private ComUserTitleItemView _userTitleItemView;

	private BattleUserData m_userData;

	private bool isOwner;

	private bool isLike;

	private bool _isAi;

	private bool isActive;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultSimplePlayerInfoItem>();
		}
	}

	protected override void OnOpen()
	{
		if (!isActive)
		{
			isActive = true;
			monoData.btnThumbsUp.onClick.AddListener(OnClickLike);
			Signals.Get<BattleSettleLikesNotifySignal>().AddListener(OnLikesChange);
		}
	}

	protected override void OnClose()
	{
		isActive = false;
		monoData.btnThumbsUp.onClick.RemoveListener(OnClickLike);
		Signals.Get<BattleSettleLikesNotifySignal>().RemoveListener(OnLikesChange);
	}

	public void SetData(BattleUserData data, bool isPve)
	{
		UIUtils.SetActive(gameObject, flag: true);
		m_userData = data;
		isOwner = data.isOwner;
		isLike = data.isLike;
		_isAi = data.isAi;
		if (isPve)
		{
			TowerRewardRes towerRewardRes = PbConfigManager.GetTables().TbTowerRewardRes.Get(data.grade);
			if (towerRewardRes != null)
			{
				monoData.txtGrade.SetText((ulong)towerRewardRes.GName);
			}
		}
		else
		{
			float num = (float)data.score / 1000f;
			monoData.txtGrade.SetText(num.ToString("0.0"));
		}
		UserBaseSimpleShow userData = data.userData;
		if (data.isOwner)
		{
			monoData.txtName.SetText("<color=#FFF97F>" + UIUtils.ClientDisplayUserName(userData.UserName));
		}
		else
		{
			monoData.txtName.SetText(UIUtils.ClientDisplayUserName(userData.UserName));
		}
		RefreshLike(data.likes);
		if (_userTitleItemView != null)
		{
			_userTitleItemView.Refresh(userData.Head.HonorificId);
			_userTitleItemView.ResetRectTransMidCenter();
		}
		UIUtils.SetActive(monoData.imgMvp.gameObject, m_userData.isMvp);
		if (!m_userData.isMvp)
		{
			return;
		}
		ModelBattleSettle model = ModelFacade4All.GetModel<ModelBattleSettle>();
		switch (model.CurBattleData.battleResult)
		{
		case eBattleResult.Victory:
			UIUtils.SetColor(monoData.imgMvp, "#FFF97F");
			monoData.txtMvp.SetText("MVP");
			break;
		case eBattleResult.Draw:
			if (model.CurMvpUserId == m_userData.userData.UserId)
			{
				UIUtils.SetColor(monoData.imgMvp, "#FFF97F");
				monoData.txtMvp.SetText("MVP");
			}
			else
			{
				UIUtils.SetColor(monoData.imgMvp, "#FFFFFF");
				monoData.txtMvp.SetText("SVP");
			}
			break;
		default:
			UIUtils.SetColor(monoData.imgMvp, "#FFFFFF");
			monoData.txtMvp.SetText("SVP");
			break;
		}
	}

	public void ClearData()
	{
		m_userData = null;
		UIUtils.SetActive(gameObject, flag: false);
	}

	private void RefreshLike(int num)
	{
		bool flag = false;
		if (isOwner)
		{
			flag = true;
		}
		else if (isLike)
		{
			flag = true;
		}
		monoData.btnThumbsUp.interactable = !flag;
		UIUtils.SetActive(monoData.txtThumbsUp.gameObject, flag);
		UIUtils.SetActive(monoData.imgThumbsUp.gameObject, !flag);
		if (flag)
		{
			monoData.txtThumbsUp.text = IntToStringCache.ToStringCached(num);
		}
	}

	private void OnClickLike()
	{
		if (!isLike)
		{
			isLike = true;
			ModelFacade4All.GetModel<ModelBattleSettle>().Req_SettlementLike(m_userData.userData.UserId, m_userData.isAi);
		}
	}

	private void OnLikesChange(ulong targetUserId, string userName, int count)
	{
		if (m_userData != null && m_userData.userData.UserId == targetUserId)
		{
			RefreshLike(count);
			if (isOwner && userName != null)
			{
				LocalizationManager.Instance.TryGetLanguage(151uL, out var value);
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(string.Format(value, userName));
			}
		}
	}
}
