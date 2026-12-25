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

	public override void UpdateInfo(GuildMomentInfo p1, bool p2)
	{
		base.UpdateInfo(p1, p2);
		if (!(p1 is MomentOfAssistDelegateMission momentOfAssistDelegateMission))
		{
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(momentOfAssistDelegateMission.DelegateMissionId);
		if (configDataDelegateMissionInfo == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return;
		}
		m_missionNameTxt.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
		int num = projectUPlayerContext.GamePlayer._0024oyd()._0024wCC();
		int num2 = ((momentOfAssistDelegateMission.AssistMembers != null) ? momentOfAssistDelegateMission.AssistMembers.Count : 0);
		bool flag = momentOfAssistDelegateMission.AssistMembers != null && momentOfAssistDelegateMission.AssistMembers.Contains(projectUPlayerContext.GamePlayer._0024qkD());
		bool flag2 = num2 >= num;
		bool flag3 = projectUPlayerContext.GamePlayer._0024qkD() == p1.UserId;
		bool flag4 = p2 | flag | flag3 | flag2;
		for (int i = 0; i < m_progressList.Length; i++)
		{
			string p3;
			if (i >= num)
			{
				p3 = "None";
			}
			else
			{
				p3 = ((i < num2) ? "Complete" : "CanGet");
			}
			m_progressList[i].SetToUIStateExtra(p3);
		}
		DateTime dateTime = momentOfAssistDelegateMission.SendTime.AddSeconds(DelegateUIUtility.GetCompleteTimeInSecond(configDataDelegateMissionInfo));
		m_missionTimeTxt.text = ((dateTime > projectUPlayerContext.GetCurrServerTime()) ? UIUtility.TimeSpanToString3(dateTime - projectUPlayerContext.GetCurrServerTime()) : "00:00:00");
		m_countTimeTxt.text = num2 + "/" + num;
		m_greyComponent.SetGrayState(flag4);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p4;
		if (flag4)
		{
			p4 = (flag ? "Grey" : "Invalid");
		}
		else
		{
			p4 = "Normal";
		}
		stateCtrl.SetToUIStateExtra(p4);
		Text hintTxt = m_hintTxt;
		string text;
		if (flag4)
		{
			if (flag)
			{
				text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicSpeed_2);
			}
			else
			{
				text = (flag3 ? ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicSpeed_3) : ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicSpeed_4));
			}
		}
		else
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicSpeed_1);
		}
		hintTxt.text = text;
		ButtonEx clickBtn = GetClickBtn();
		if (clickBtn != null)
		{
			clickBtn.interactable = !flag4;
		}
	}
}
