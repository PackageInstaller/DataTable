using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteUICtrl : UIControllerBase
{
	private ILBOperationalActivityBase m_activityInfo;

	private VoteEntryInfo m_voteEntryInfo;

	private ConfigDataVoteEntryInfo m_voteEntryConfig;

	private ConfigDataItemInfo m_voteItemConfig;

	private ActivityVoteItemUICtrl[] m_voteCtrls;

	private int m_leftVoteNum;

	private int m_maxVoteNum;

	public static int VoteMax = 99;

	[AutoBind("./GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_voteResultButton;

	[AutoBind("./VoteButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_voteButton;

	[AutoBind("./VoteButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_voteBtnState;

	[AutoBind("./VoteButton/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_voteDescText;

	[AutoBind("./VoteButton/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_voteItemName;

	[AutoBind("./VoteButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_voteItemIcon;

	[AutoBind("./TextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_voteTimeText;

	[AutoBind("./TextGroup/TimeTextReward", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_voteResultTimeTxt;

	[AutoBind("./ZhaoHuanLiButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_getButton;

	[AutoBind("./ZhaoHuanLiButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_getBtnState;

	[AutoBind("./ZhaoHuanLiButton/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unlockDescText;

	[AutoBind("./ZhaoHuanLiButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyGetNumTxt;

	[AutoBind("./ZhaoHuanLiButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./PlayerCurrency/Item/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyText;

	[AutoBind("./PlayerCurrency/Item", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_currencyBtn;

	[AutoBind("./PlayerCurrency/Item/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_currencyIcon;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_explainButton;

	[AutoBind("./NameItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameItem1;

	[AutoBind("./NameItem2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameItem2;

	[AutoBind("./NameItem3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameItem3;

	[AutoBind("./NameItem4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameItem4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getButton.onClick.AddListener(OnGetItemClick);
		m_voteButton.onClick.AddListener(OnVoteClick);
		m_voteResultButton.onClick.AddListener(OnVoteResultClick);
		m_explainButton.onClick.AddListener(OnDescClick);
		m_currencyBtn.onClick.AddListener(OnCurrencyClick);
		m_voteCtrls = new ActivityVoteItemUICtrl[4];
		m_voteCtrls[0] = m_nameItem1.AddPrefabController<ActivityVoteItemUICtrl>();
		m_voteCtrls[1] = m_nameItem2.AddPrefabController<ActivityVoteItemUICtrl>();
		m_voteCtrls[2] = m_nameItem3.AddPrefabController<ActivityVoteItemUICtrl>();
		m_voteCtrls[3] = m_nameItem4.AddPrefabController<ActivityVoteItemUICtrl>();
		ActivityVoteItemUICtrl[] voteCtrls = m_voteCtrls;
		for (int i = 0; i < voteCtrls.Length; i++)
		{
			voteCtrls[i].ActionOnVotingSlipChange = VoteChangeBack;
		}
	}

	public void CloseInfo()
	{
		m_voteEntryConfig = null;
		m_voteItemConfig = null;
	}

	public void OpenInfo(ILBOperationalActivityBase _1)
	{
		m_activityInfo = _1;
		int p = m_activityInfo._0024ECe().OperationalActivityParms.get_Item(0).P1;
		m_voteEntryConfig = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(p);
		m_voteItemConfig = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_voteEntryConfig.VoteItemId);
		m_voteEntryInfo = GameStaticVar.gamePlayer._0024jZD(m_voteEntryConfig.ID);
		UpdateStaticInfo();
	}

	public void UpdateInfo(ILBOperationalActivityBase _1)
	{
		UpdateTicketGetBtn();
		UpdateVoteCurrency();
		int num = 0;
		foreach (int voteItemId in m_voteEntryConfig.VoteItemIds)
		{
			if (num < m_voteCtrls.Length)
			{
				m_voteCtrls[num].UpdateInfo(voteItemId, 0, m_leftVoteNum, VoteHasEnd());
				num++;
			}
		}
		m_voteDescText.SetTextSafely("x0");
		UpdateVoteBtnState();
	}

	private void UpdateStaticInfo()
	{
		m_unlockDescText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelReachTip), m_voteEntryConfig.VoteLevel));
		m_currencyGetNumTxt.SetTextSafely(m_voteEntryConfig.InitVoteNum);
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouTip8);
		text += " {3:D2}:{4:D2}";
		DateTime startTimeDT = m_voteEntryConfig.StartTimeDT;
		DateTime voteEndTimeDT = m_voteEntryConfig.VoteEndTimeDT;
		DateTime endTimeDT = m_voteEntryConfig.EndTimeDT;
		string arg = string.Format(text, startTimeDT.Year, startTimeDT.Month, startTimeDT.Day, startTimeDT.TimeOfDay.Hours, startTimeDT.TimeOfDay.Minutes);
		string arg2 = string.Format(text, voteEndTimeDT.Year, voteEndTimeDT.Month, voteEndTimeDT.Day, voteEndTimeDT.TimeOfDay.Hours, voteEndTimeDT.TimeOfDay.Minutes);
		m_voteTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VoteTimeTip), arg, arg2));
		arg2 = string.Format(text, endTimeDT.Year, endTimeDT.Month, endTimeDT.Day, endTimeDT.TimeOfDay.Hours, endTimeDT.TimeOfDay.Minutes);
		m_voteResultTimeTxt.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VoteCheckTimeTip), arg, arg2));
		m_voteItemName.SetTextSafely(m_voteItemConfig.ItemName);
		Sprite sprite = AssetUtility.GetSprite(m_voteItemConfig.ItemIcon);
		m_voteItemIcon.sprite = sprite;
		m_currencyIcon.sprite = sprite;
		m_iconImage.sprite = sprite;
	}

	private void VoteChangeBack(int _1, int _1, int _1)
	{
		if (VoteHasEnd() || (m_leftVoteNum <= 0 && _1 > 0) || (m_leftVoteNum >= m_maxVoteNum && _1 < 0))
		{
			return;
		}
		m_leftVoteNum -= _1;
		int num = 0;
		ActivityVoteItemUICtrl[] voteCtrls = m_voteCtrls;
		foreach (ActivityVoteItemUICtrl activityVoteItemUICtrl in voteCtrls)
		{
			int num2 = activityVoteItemUICtrl.VoteNum;
			if (_1 == activityVoteItemUICtrl.VoteItemId)
			{
				num2 = _1 + activityVoteItemUICtrl.VoteNum;
			}
			activityVoteItemUICtrl.UpdateInfo(activityVoteItemUICtrl.VoteItemId, num2, m_leftVoteNum, VoteHasEnd());
			num += activityVoteItemUICtrl.VoteNum;
		}
		m_currencyText.SetTextSafely(m_leftVoteNum);
		m_voteDescText.SetTextSafely($"x{num}");
		UpdateVoteBtnState();
	}

	private void UpdateTicketGetBtn()
	{
		string text = "Normal";
		if (m_voteEntryInfo.HasVotePoint)
		{
			text = "Got";
		}
		else if (GameStaticVar.gamePlayer._0024VdD() < m_voteEntryConfig.VoteLevel)
		{
			text = "Gray";
		}
		m_getBtnState.SetToUIStateExtra(text);
	}

	private void OnGetItemClick()
	{
		if (!m_voteEntryInfo.HasVotePoint)
		{
			new ActivityVoteGetChipNetTask(m_voteEntryConfig.ID).Send(End);
		}
		void End(ActivityVoteGetChipNetTask activityVoteGetChipNetTask)
		{
			if (activityVoteGetChipNetTask.Result == 0)
			{
				List<BagItem> list = new List<BagItem>();
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_voteEntryConfig.VoteItemId);
				BagItem item = new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, m_voteEntryConfig.InitVoteNum);
				list.Add(item);
				ShowRewardUITask.StartUITask(list);
				UpdateInfo(m_activityInfo);
			}
		}
	}

	private void OnVoteClick()
	{
		if (!GameStaticVar.gamePlayer._0024GZD(m_voteEntryConfig.ID))
		{
			TipWindowUITask.ShowTipWindow(15451, TipWindowUITask.TipType.Normal);
		}
		else if (m_maxVoteNum != m_leftVoteNum)
		{
			MessageBox.Show(StringTableId.StringTableId_VoteTimeTip3, OnVoteClickImp, null);
		}
	}

	private void OnVoteClickImp()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ActivityVoteItemUICtrl[] voteCtrls = m_voteCtrls;
		foreach (ActivityVoteItemUICtrl activityVoteItemUICtrl in voteCtrls)
		{
			if (activityVoteItemUICtrl.VoteNum != 0)
			{
				dictionary.set_Item(activityVoteItemUICtrl.VoteItemId, activityVoteItemUICtrl.VoteNum);
			}
		}
		new ActivityVoteNetTask(m_voteEntryConfig.ID, dictionary).Send(OnVoteEnd);
	}

	private void OnVoteEnd(ActivityVoteNetTask _1)
	{
		UpdateVoteCurrency();
		m_voteDescText.SetTextSafely("x0");
		ActivityVoteItemUICtrl[] voteCtrls = m_voteCtrls;
		foreach (ActivityVoteItemUICtrl obj in voteCtrls)
		{
			obj.UpdateInfo(obj.VoteItemId, 0, m_leftVoteNum, VoteHasEnd());
		}
		UpdateVoteBtnState();
	}

	private void UpdateVoteBtnState()
	{
		string text = "Normal";
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		if (m_voteEntryConfig.VoteEndTimeDT < dateTime)
		{
			text = "Got";
		}
		else if (m_maxVoteNum == m_leftVoteNum)
		{
			text = "Gray";
		}
		m_voteBtnState.SetToUIStateExtra(text);
		m_voteResultButton.SetActiveSafely(m_voteEntryInfo.VoteTime > 0 || VoteHasEnd());
	}

	private void UpdateVoteCurrency()
	{
		m_maxVoteNum = (m_leftVoteNum = GameStaticVar.gamePlayer._0024MOd(m_voteItemConfig.ID, m_voteItemConfig.ItemType));
		m_currencyText.SetTextSafely(m_leftVoteNum);
	}

	private void OnVoteResultClick()
	{
		ActivityVoteResultUITask.StartTask(m_voteEntryConfig.ID);
	}

	private void OnDescClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Vote);
	}

	private void OnCurrencyClick()
	{
		CommonUITask.Instance.ShowItemDescView(m_voteItemConfig.ItemType, m_voteItemConfig.ID, m_currencyBtn.gameObject);
	}

	private bool VoteHasEnd()
	{
		DateTime voteEndTimeDT = m_voteEntryConfig.VoteEndTimeDT;
		return GameStaticVar.gamePlayer._0024Jpd() > voteEndTimeDT;
	}
}
