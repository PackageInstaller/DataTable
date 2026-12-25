using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamInviteDialogUIController : UIControllerBase
{
	[AutoBind("./Detail/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevelText;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Detail/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelBtn;

	[AutoBind("./Detail/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	[AutoBind("./Detail/Textfuwuqi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./Detail/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelLevelText;

	public Action<TeamInviteInfo> actionOnConfirmBtnClicked;

	public Action<TeamInviteInfo> actionOnCancelBtnClicked;

	private TeamInviteInfo m_inviteInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
	}

	public void UpdateView(TeamInviteInfo p1)
	{
		m_inviteInfo = p1;
		m_playerLevelText.text = p1.Inviter.Summary.Sumamry.Level.ToString();
		m_playerNameText.text = p1.Inviter.Summary.Sumamry.Name;
		UnchartedGroupItemInfo groupItem = Singleton<UnchartedManager>.Instance.GetGroupItem(p1.GameFunctionType, p1.SectionId);
		m_levelNameText.text = groupItem.groupInfo.name;
		m_levelLevelText.text = groupItem.level.ToString();
	}

	private void OnConfirmBtnClicked()
	{
		if (actionOnConfirmBtnClicked != null)
		{
			actionOnConfirmBtnClicked(m_inviteInfo);
		}
	}

	private void OnCancelBtnClicked()
	{
		if (actionOnCancelBtnClicked != null)
		{
			actionOnCancelBtnClicked(m_inviteInfo);
		}
	}
}
