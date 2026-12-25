using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameMissionRankItemUICtrl : UIControllerBase
{
	public Action<UserSummary> ActionOnPreviewBtnClick;

	private UserSummary m_userSummary;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImg;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	[AutoBind("./CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headerFrameDummy;

	[AutoBind("./CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_namePlate;

	[AutoBind("./NameTextState/NameTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfNameText;

	[AutoBind("./NameTextState/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameTextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nameState;

	[AutoBind("./DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_previewBtn.AddClickListener(() =>
		{
			ActionOnPreviewBtnClick?.Invoke(m_userSummary);
		});
	}

	public void FillInfo(UserSummary p1)
	{
		m_userSummary = p1;
		UIUtility.SetPlayerHead(p1, m_charImg, m_rarityImg, m_headerFrameDummy, p5: false);
		UIUtility.SetPlayerNameplate(m_namePlate, p1.EquipTitleId);
		m_level.SetTextSafely(p1.Level.ToString());
		m_nameText.SetTextSafely(p1.Name);
		m_selfNameText.SetTextSafely(p1.Name);
		bool flag = p1.UserId == GameStaticVar.gamePlayer._0024qkD();
		m_nameState.SetToUIStateExtra(flag ? "Self" : "Normal");
	}
}
