using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPBattleReportItemUIController : UIControllerBase
{
	public Action EventOnShareBtnClick;

	public Action EventOnReplayBtnClick;

	public Action EventOnCopyBtnClick;

	public Action EventOnTeamInfoBtnClick;

	[AutoBind("./ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./ReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replayBtn;

	[AutoBind("./CopyButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_copyBtn;

	[AutoBind("./ViewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_infoBtn;

	[AutoBind("./TextGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dateTxt;

	[AutoBind("./TextGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./TextGroup/ModeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_modeTxt;

	[AutoBind("./TextGroup/IDText", AutoBindAttribute.InitState.Active, true)]
	public Text m_IDTxt;

	[AutoBind("./PlayerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerImg;

	[AutoBind("./TextGroup/NameText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerNameTxt;

	[AutoBind("./SelfState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftStateCtrl;

	[AutoBind("./PlayerImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerImg;

	[AutoBind("./TextGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerNameTxt;

	[AutoBind("./EnemyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightStateCtrl;

	[AutoBind("./NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftNameTagDummy;

	[AutoBind("./NameTagDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightNameTagDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_shareBtn", OnShareBtnClick);
		SetButtonClickListener("m_replayBtn", OnReplayBtnClick);
		SetButtonClickListener("m_copyBtn", OnCopyBtnClick);
		SetButtonClickListener("m_infoBtn", OnTeamInfoBtnClick);
	}

	public void RefreshUI(ulong p1, PlayerSimpleInfo p2, PlayerSimpleInfo p3, long p4, string p5)
	{
		DateTime dateTime = new DateTime(p4);
		m_dateTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), dateTime.Month, dateTime.Day);
		m_timeTxt.text = $"{dateTime.Hour:D2}:{dateTime.Minute:D2}";
		m_IDTxt.SetTextSafely(p1.ToString());
		if (p3.UserId == GameStaticVar.gamePlayer._0024qkD())
		{
			PlayerSimpleInfo playerSimpleInfo = p2;
			p2 = p3;
			p3 = playerSimpleInfo;
		}
		bool flag = p2.UserId == p5;
		bool flag2 = p3.UserId == p5;
		m_leftPlayerNameTxt.text = p2.Name;
		UIUtility.SetPlayerNameplate(m_leftNameTagDummy, p2.EquipTitle);
		m_leftPlayerImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(p2.HeadIcon));
		m_leftStateCtrl.SetToUIStateExtra(flag ? "Win" : "Lose");
		m_rightPlayerNameTxt.text = p3.Name;
		UIUtility.SetPlayerNameplate(m_rightNameTagDummy, p3.EquipTitle);
		m_rightPlayerImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(p3.HeadIcon));
		m_rightStateCtrl.SetToUIStateExtra(flag2 ? "Win" : "Lose");
	}

	public void SetModeText(string p1)
	{
		m_modeTxt.text = p1;
	}

	public void SetIDActive(bool p1)
	{
		m_copyBtn.SetActiveSafely(p1);
		m_IDTxt.SetActiveSafely(p1);
	}

	private void OnShareBtnClick(UIControllerBase p1)
	{
		if (EventOnShareBtnClick != null)
		{
			EventOnShareBtnClick();
		}
	}

	private void OnReplayBtnClick(UIControllerBase p1)
	{
		if (EventOnReplayBtnClick != null)
		{
			EventOnReplayBtnClick();
		}
	}

	private void OnCopyBtnClick(UIControllerBase p1)
	{
		if (EventOnCopyBtnClick != null)
		{
			EventOnCopyBtnClick();
		}
	}

	private void OnTeamInfoBtnClick(UIControllerBase p1)
	{
		if (EventOnTeamInfoBtnClick != null)
		{
			EventOnTeamInfoBtnClick();
		}
	}
}
