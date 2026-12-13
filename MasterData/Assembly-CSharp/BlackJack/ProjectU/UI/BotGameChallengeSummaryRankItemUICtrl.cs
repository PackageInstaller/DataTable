using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameChallengeSummaryRankItemUICtrl : UIControllerBase
{
	private UserSummary m_userSummary;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	[AutoBind("./CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameDummy;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./NameTagDunmmy", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_nameTag;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_score;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./GuanKanButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_recorderBtn;

	public Action<UserSummary> ActionOnItemClick { get; set; }

	public Action<string> ActionOnRecorderClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(() =>
		{
			ActionOnItemClick?.Invoke(m_userSummary);
		});
		m_recorderBtn.AddClickListener(() =>
		{
			ActionOnRecorderClick?.Invoke(m_userSummary?.UserId);
		});
	}

	public void FillInfo(int _1, int _1, UserSummary _1)
	{
		m_userSummary = _1;
		UIUtility.SetPlayerHead(_1, m_headImg, m_rarityImg, m_frameDummy, _1: false);
		m_name.SetTextSafely(_1.Name);
		m_level.SetTextSafely(_1.Level);
		m_score.SetTextSafely(SoulAbyssUtility.FormatDamage(_1));
		m_rank.SetTextSafely(_1);
		m_rankState.SetToUIStateExtra(_1 switch
		{
			3 => "three", 
			2 => "two", 
			1 => "one", 
			_ => "Num", 
		});
		if (m_nameTag != null)
		{
			UIUtility.SetPlayerNameplate(m_nameTag.transform, _1.EquipTitleId);
		}
	}
}
