using System;
using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MailListUnitTemplateItem : AUISelectLoopCell
{
	private MonoMailListUnitTemplateItem _monoData;

	[SerializeField]
	private MessageMarqueeItemView _marqueeItem;

	private MailData m_mailData;

	private string[] MailIconPath = new string[2] { "mail_icon_2.png", "mail_icon_1.png" };

	private uint m_timerId;

	private uint m_titleTimerId;

	private string tips;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoMailListUnitTemplateItem>();
		}
	}

	public override void OnReleaseCell()
	{
		DestoryTimer();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestoryTimer();
		Signals.Get<MailDataRefreshSignal>().RemoveListener(OnMailDataRefresh);
	}

	private void DestoryTimer()
	{
		if (m_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerId);
			m_timerId = 0u;
		}
		_marqueeItem.ClearData();
		if (m_titleTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_titleTimerId);
			m_titleTimerId = 0u;
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		m_mailData = (MailData)dataList.get_Item(index);
		Signals.Get<MailDataRefreshSignal>().AddListener(OnMailDataRefresh);
		RefreshCell();
	}

	private void OnMailDataRefresh(bool forceRe, int category, MailTreasureShowInfo showInfo)
	{
		RefreshCell();
	}

	private void RefreshCell()
	{
		DestoryTimer();
		if (!(_monoData == null))
		{
			SetTitle();
			RefreshTime();
			if (m_timerId == 0 && m_mailData.expiredTime > 0)
			{
				m_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTime, 1f, -1, 1f);
			}
			RefreshSelect(IsSelect);
			bool flag = !m_mailData.isRead || m_mailData.attachStatus == E_Mail_Attach_Stat.NotGet;
			UIUtils.SetActive(_monoData.transComFrmRedDotItem.gameObject, flag);
		}
	}

	private void SetTitle()
	{
		tips = m_mailData.GetMailTitle();
		_monoData.txtLabelSelect.SetText(tips);
		LayoutRebuilder.ForceRebuildLayoutImmediate(_monoData.txtLabelSelect.rectTransform);
		if (TitleNeedScroll())
		{
			ShowMessageTips_Marquee();
		}
		else
		{
			_monoData.txtLabelSelect.rectTransform.anchoredPosition = Vector3.zero;
		}
	}

	private bool TitleNeedScroll()
	{
		float width = _monoData.txtLabelSelect.rectTransform.rect.width;
		float width2 = _monoData.scrollTitle.viewport.rect.width;
		return width > width2;
	}

	private void RefreshTitleColor(bool selected)
	{
		UIUtils.SetTextColor(_monoData.txtLabelSelect, selected ? "FFFFFF" : "000000");
	}

	public override void OnSelected(bool selected)
	{
		if (!(_monoData == null))
		{
			RefreshSelect(selected);
		}
	}

	private void RefreshSelect(bool isSelect)
	{
		_monoData.rootNormal.gameObject.SetActive(!isSelect);
		_monoData.rootOn.gameObject.SetActive(isSelect);
		RefreshRead(isSelect);
		RefreshRewardStatus(isSelect);
		RefreshTitleColor(isSelect);
	}

	private void RefreshTime()
	{
		if (m_mailData.expiredTime == 0)
		{
			_monoData.txtDesSelect.SetText("");
			_monoData.txtDesUnselected.SetText("");
			return;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = m_mailData.expiredTime - serverTimeStampMs;
		string value = "";
		if (m_mailData.expiredTime > 0)
		{
			if (num > 0)
			{
				string arg = UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(m_mailData.expiredTime - serverTimeStampMs));
				LocalizationManager.Instance.TryGetLanguage(239uL, out var value2);
				value = string.Format(value2, arg);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage(9061uL, out value);
			}
		}
		_monoData.txtDesSelect.SetText(value);
		_monoData.txtDesUnselected.SetText(value);
	}

	private void RefreshRead(bool isSelect)
	{
		Image image = (isSelect ? _monoData.imgIconSelect : _monoData.imgIconUnselected);
		string[] mailIconPath = MailIconPath;
		image.sprite = AssetFacade4Lobby.LoadSprite("Assets/GameRes/UI/Lobby/Atlas/Mail/" + (m_mailData.isRead ? mailIconPath[1] : mailIconPath[0]));
	}

	private void RefreshRewardStatus(bool isSelect)
	{
		switch (m_mailData.attachStatus)
		{
		case E_Mail_Attach_Stat.None:
			UIUtils.SetActive(_monoData.goReward, flag: false);
			UIUtils.SetActive(_monoData.goRewardGot, flag: false);
			break;
		case E_Mail_Attach_Stat.NotGet:
			UIUtils.SetActive(_monoData.goReward, flag: true);
			UIUtils.SetActive(_monoData.goRewardGot, flag: false);
			break;
		case E_Mail_Attach_Stat.Completed:
			UIUtils.SetActive(_monoData.goReward, flag: false);
			UIUtils.SetActive(_monoData.goRewardGot, flag: true);
			break;
		case E_Mail_Attach_Stat.ShowOnly:
			UIUtils.SetActive(_monoData.goReward, flag: true);
			UIUtils.SetActive(_monoData.goRewardGot, flag: false);
			break;
		}
	}

	private void ShowMessageTips_Marquee()
	{
		_marqueeItem.ClearData();
		_marqueeItem.TipsIn(tips, OnMarqueeEnd);
	}

	private void OnMarqueeEnd()
	{
		_marqueeItem.TipsIn(tips, OnMarqueeEnd);
	}
}
