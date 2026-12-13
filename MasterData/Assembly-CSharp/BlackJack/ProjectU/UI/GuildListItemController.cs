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

	public void ShowInfo(GuildSummaryInfo _1)
	{
		guildSummaryInfo = _1;
		if (guildSummaryInfo != null)
		{
			GuildName.text = _1.GuildName;
			ChairManName.text = ((_1.Chairman.Summary != null) ? _1.Chairman.Summary.Name : "");
			NumberText.text = GuildUIUtil.GetGuildMemberStr(_1.MemberCount);
			PowerText.text = _1.Fight.ToString();
			ActivityText.text = _1.LastWeekMemberActivity.ToString();
			ExpeditText.text = _1.CompleteExpeditionCount + "/7";
			CommonUIStateController approvalState = m_approvalState;
			string text;
			if (guildSummaryInfo.HaveSendJoinReq)
			{
				text = "Requested";
			}
			else
			{
				text = (guildSummaryInfo.AutoJoin ? "Without" : "Approval");
			}
			approvalState.SetToUIStateExtra(text);
			GuildBattleMainUIUtil.ShowGuildBattleGrade(m_guildBattleStarParent, m_guildBattleGradeIcon, null, guildSummaryInfo.GuildBattleGradeScore);
		}
	}

	public void UpdateSelect(GuildSummaryInfo _1)
	{
		m_stateCtrl.SetToUIStateExtra((_1 == guildSummaryInfo) ? "Select" : "UnSelect");
	}
}
