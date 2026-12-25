using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildListItemController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BJGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text GuildName;

	[AutoBind("./BJGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text NumberText;

	[AutoBind("./ContentGroup/Item/NameText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text ChairManName;

	[AutoBind("./ContentGroup/Item (1)/NameText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text PowerText;

	[AutoBind("./ContentGroup/Item (2)/NameText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text ActivityText;

	[AutoBind("./ContentGroup/Item (3)/NameText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text ExpeditText;

	[AutoBind("./IconGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_approvalState;

	[AutoBind("./IconGroup/UnionBattleSymbolGroup/StarParent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guildBattleStarParent;

	[AutoBind("./IconGroup/UnionBattleSymbolGroup/SymbolImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_guildBattleGradeIcon;

	public GuildSummaryInfo guildSummaryInfo { get; private set; }

	public void ShowInfo(GuildSummaryInfo p1)
	{
		guildSummaryInfo = p1;
		if (guildSummaryInfo != null)
		{
			GuildName.text = p1.GuildName;
			ChairManName.text = ((p1.Chairman.Summary != null) ? p1.Chairman.Summary.Name : "");
			NumberText.text = GuildUIUtil.GetGuildMemberStr(p1.MemberCount);
			PowerText.text = p1.Fight.ToString();
			ActivityText.text = p1.LastWeekMemberActivity.ToString();
			ExpeditText.text = p1.CompleteExpeditionCount + "/7";
			CommonUIStateController approvalState = m_approvalState;
			string p2;
			if (guildSummaryInfo.HaveSendJoinReq)
			{
				p2 = "Requested";
			}
			else
			{
				p2 = (guildSummaryInfo.AutoJoin ? "Without" : "Approval");
			}
			approvalState.SetToUIStateExtra(p2);
			GuildBattleMainUIUtil.ShowGuildBattleGrade(m_guildBattleStarParent, m_guildBattleGradeIcon, null, guildSummaryInfo.GuildBattleGradeScore);
		}
	}

	public void UpdateSelect(GuildSummaryInfo p1)
	{
		m_stateCtrl.SetToUIStateExtra((p1 == guildSummaryInfo) ? "Select" : "UnSelect");
	}
}
