using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelGDChallengeRankItem : UIControllerBase
{
	public Action<string> ActionOnRankItemClick;

	private UserSummary m_userInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_itemBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemState;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rankNumState;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rankNumText;

	[AutoBind("./NumState/NumSelf", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_selfNumText;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_headDummy;

	[AutoBind("./HeadDummy/HeasdImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImg;

	[AutoBind("./HeadDummy/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImg;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_namePlateDummy;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Image01/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_serverNameText;

	[AutoBind("./Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_turnCountText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnRankItemBtnClick);
	}

	public void UpdateInfo(UserSummary _1, int _1, string _1, int _1, bool _1)
	{
		m_userInfo = _1;
		if (_1)
		{
			m_selfNumText.SetTextSafely((_1 <= 3) ? UIUtility.GetComplexChineseNumber(_1) : UIUtility.GetChineseNumbers(_1));
			m_rankNumState.SetToUIStateExtra("NumSelf");
		}
		else
		{
			m_rankNumText.SetTextSafely(UIUtility.GetChineseNumbers(_1));
			m_rankNumState.SetToUIStateExtra(_1 switch
			{
				3 => "three", 
				2 => "two", 
				1 => "one", 
				_ => "Num", 
			});
		}
		UIUtility.SetPlayerHead(_1, m_charImg, m_rarityImg, m_headDummy.transform, _1: false);
		UIUtility.SetPlayerNameplate(m_namePlateDummy.transform, _1.EquipTitleId);
		m_playerNameText.SetTextSafely(_1.Name);
		m_levelText.SetTextSafely(_1.Level);
		m_serverNameText.SetTextSafely(_1);
		m_turnCountText.SetTextSafely(string.Format(StringTableId.StringTableId_GDTurnCont.GetString(), _1));
		m_itemState.SetToUIStateExtra("Normal");
	}

	public void ShowEmptyState(int _1)
	{
		m_rankNumText.SetTextSafely(UIUtility.GetChineseNumbers(_1));
		m_rankNumState.SetToUIStateExtra(_1 switch
		{
			3 => "three", 
			2 => "two", 
			1 => "one", 
			_ => "Num", 
		});
		m_itemState.SetToUIStateExtra("Empty");
	}

	private void OnRankItemBtnClick()
	{
		if (m_userInfo != null)
		{
			ActionOnRankItemClick?.Invoke(m_userInfo.UserId);
		}
	}
}
