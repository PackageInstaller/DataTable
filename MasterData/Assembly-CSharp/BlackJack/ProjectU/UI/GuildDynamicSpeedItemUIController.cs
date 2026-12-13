using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicSpeedItemUIController : GuildDynamicItemBaseUIController
{
	public Text m_missionTimeTxt;

	public Text m_missionNameTxt;

	public Text m_countTimeTxt;

	public Text m_hintTxt;

	public CommonUIStateController[] m_progressList;

	public UIGraphicGrayComponent m_greyComponent;

	public CommonUIStateController m_stateCtrl;

	protected override void Init()
	{
		base.Init();
		m_missionTimeTxt = base.transform.Find("Info/DetailGroup/ImageGroup1/TextTime").GetComponent<Text>();
		m_missionNameTxt = base.transform.Find("Info/DetailGroup/NameGroup/Text").GetComponent<Text>();
		m_countTimeTxt = base.transform.Find("Info/DetailGroup/NameGroup/TextNum").GetComponent<Text>();
		m_greyComponent = base.transform.GetComponent<UIGraphicGrayComponent>();
		m_stateCtrl = base.transform.GetComponent<CommonUIStateController>();
		m_hintTxt = base.transform.Find("Info/DetailGroup/ImageGroup1/TextSpeed").GetComponent<Text>();
		Transform transform = base.transform.Find("Info/DetailGroup/ProgressGroup/Ach");
		int num = ((null != transform) ? transform.childCount : 0);
		m_progressList = new CommonUIStateController[num];
		for (int i = 0; i < num; i++)
		{
			m_progressList[i] = transform.GetChild(i).GetComponent<CommonUIStateController>();
		}
	}

	public override void UpdateInfo(GuildMomentInfo _1, bool _1)
	{
		base.UpdateInfo(_1, _1);
		if (!(_1 is MomentOfAssistDelegateMission momentOfAssistDelegateMission))
		{
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(momentOfAssistDelegateMission.DelegateMissionId);
		if (configDataDelegateMissionInfo == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024mxd() == null)
		{
			return;
		}
		m_missionNameTxt.text = ConfigDataUtils._0024MGb(configDataDelegateMissionInfo.NameStrKey);
		int num = projectUPlayerContext.GamePlayer._0024mxd()._0024bcC();
		int num2 = ((momentOfAssistDelegateMission.AssistMembers != null) ? momentOfAssistDelegateMission.AssistMembers.Count : 0);
		bool flag = momentOfAssistDelegateMission.AssistMembers != null && momentOfAssistDelegateMission.AssistMembers.Contains(projectUPlayerContext.GamePlayer._0024ojD());
		bool flag2 = num2 >= num;
		bool flag3 = projectUPlayerContext.GamePlayer._0024ojD() == _1.UserId;
		bool flag4 = _1 | flag | flag3 | flag2;
		for (int i = 0; i < m_progressList.Length; i++)
		{
			string text;
			if (i >= num)
			{
				text = "None";
			}
			else
			{
				text = ((i < num2) ? "Complete" : "CanGet");
			}
			m_progressList[i].SetToUIStateExtra(text);
		}
		DateTime dateTime = momentOfAssistDelegateMission.SendTime.AddSeconds(DelegateUIUtility.GetCompleteTimeInSecond(configDataDelegateMissionInfo));
		m_missionTimeTxt.text = ((dateTime > projectUPlayerContext.GetCurrServerTime()) ? UIUtility.TimeSpanToString3(dateTime - projectUPlayerContext.GetCurrServerTime()) : "00:00:00");
		m_countTimeTxt.text = num2 + "/" + num;
		m_greyComponent.SetGrayState(flag4);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text2;
		if (flag4)
		{
			text2 = (flag ? "Grey" : "Invalid");
		}
		else
		{
			text2 = "Normal";
		}
		stateCtrl.SetToUIStateExtra(text2);
		Text hintTxt = m_hintTxt;
		string text3;
		if (flag4)
		{
			if (flag)
			{
				text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicSpeed_2);
			}
			else
			{
				text3 = (flag3 ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicSpeed_3) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicSpeed_4));
			}
		}
		else
		{
			text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicSpeed_1);
		}
		hintTxt.text = text3;
		ButtonEx clickBtn = GetClickBtn();
		if (clickBtn != null)
		{
			clickBtn.interactable = !flag4;
		}
	}
}
