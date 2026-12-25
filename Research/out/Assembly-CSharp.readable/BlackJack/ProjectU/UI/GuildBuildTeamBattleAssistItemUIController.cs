using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildTeamBattleAssistItemUIController : UIControllerBase
{
	public Action<GuildBuildTeamBattleAssistItemUIController> EventOnButtonClick;

	public ConfigDataBattleAssistInfo m_assistInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonEx;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_buttonEx", OnButtonClick);
	}

	public void UpdateInfo(ConfigDataBattleAssistInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("GuildBuildTeamBattleAssistItemUIController wrong assistInfo");
			return;
		}
		m_uiStateController.SetToUIStateExtra("Normal");
		m_assistInfo = p1;
		m_image.sprite = AssetUtility.GetSprite(p1.Icon);
	}

	public void UpdateGrayInfo(ConfigDataBattleAssistInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("GuildBuildTeamBattleAssistItemUIController wrong assistInfo");
			return;
		}
		m_uiStateController.SetToUIStateExtra("Gray");
		m_assistInfo = p1;
		m_image.sprite = AssetUtility.GetSprite(p1.Icon);
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if ((bool)(p1 as GuildBuildTeamBattleAssistItemUIController) && EventOnButtonClick != null)
		{
			EventOnButtonClick(this);
		}
	}
}
