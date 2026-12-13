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

	public void UpdateInfo(ConfigDataBattleAssistInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("GuildBuildTeamBattleAssistItemUIController wrong assistInfo");
			return;
		}
		m_uiStateController.SetToUIStateExtra("Normal");
		m_assistInfo = _1;
		m_image.sprite = AssetUtility.GetSprite(_1.Icon);
	}

	public void UpdateGrayInfo(ConfigDataBattleAssistInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("GuildBuildTeamBattleAssistItemUIController wrong assistInfo");
			return;
		}
		m_uiStateController.SetToUIStateExtra("Gray");
		m_assistInfo = _1;
		m_image.sprite = AssetUtility.GetSprite(_1.Icon);
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if ((bool)(_1 as GuildBuildTeamBattleAssistItemUIController) && EventOnButtonClick != null)
		{
			EventOnButtonClick(this);
		}
	}
}
