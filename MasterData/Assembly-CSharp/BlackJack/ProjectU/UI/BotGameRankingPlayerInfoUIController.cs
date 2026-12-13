using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameRankingPlayerInfoUIController : UIControllerBase
{
	protected RankingListPlayerInfo m_playerInfo;

	private BotGameDisplayInfo m_displayInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playerButton;

	[AutoBind("./CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDunmmy;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankNumText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxDmgText;

	[AutoBind("./Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceNum;

	[AutoBind("./Force", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_force;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_missionImage;

	public int ItemIndex => m_scrollCtrl.m_itemIndex;

	public event Action<UserSummary> EventOnPlayerCharBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(RankingListPlayerInfo _1, int _1, BotGameDisplayInfo _1)
	{
		m_playerInfo = _1;
		m_nameText.SetTextSafely(_1.UserSummary.Name);
		UIUtility.SetPlayerHead(_1.UserSummary, m_charImage, m_rarityImage, m_headFrameDummy, _1: false);
		UIUtility.SetPlayerNameplate(m_nameTagDunmmy, _1.UserSummary.EquipTitleId);
		m_levelText.SetTextSafely(_1.UserSummary.Level);
		m_maxDmgText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.Score));
		UpdateRank(ItemIndex);
		if (_1 > 0)
		{
			m_force.SetActiveSafely(_1: true);
			m_forceNum.SetTextSafely(_1);
		}
		else
		{
			m_force.SetActiveSafely(_1: false);
		}
		List<int> list = new List<int>();
		list.AddRange(_1.MissionTitles);
		if (list.Count > 0)
		{
			list.Sort((int num, int num2) =>
			{
				ConfigDataBotGameMissionInfo configDataBotGameMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(num);
				return ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(num2).TitleWeight - configDataBotGameMissionInfo2.TitleWeight;
			});
			ConfigDataBotGameMissionInfo configDataBotGameMissionInfo = ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(list.GetValueSafely(0, 0));
			m_missionImage.SetActiveSafely(configDataBotGameMissionInfo != null);
			if (configDataBotGameMissionInfo != null)
			{
				m_missionImage.sprite = AssetUtility.GetSprite(configDataBotGameMissionInfo.Icon);
			}
		}
		else
		{
			m_missionImage.SetActiveSafely(_1: false);
		}
	}

	public virtual void Init()
	{
		m_scrollCtrl.Init(this, _1: false);
		m_playerButton.onClick.RemoveListener(OnPlayerCharClickCb);
		m_playerButton.onClick.AddListener(OnPlayerCharClickCb);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, _1);
	}

	protected void OnPlayerCharClickCb()
	{
		if (m_playerInfo != null && EventOnPlayerCharBtnClick != null)
		{
			EventOnPlayerCharBtnClick(m_playerInfo.UserSummary);
		}
	}

	private void UpdateRank(int _1)
	{
		switch (_1)
		{
		case 0:
			m_rankState.SetToUIStateExtra("one");
			return;
		case 1:
			m_rankState.SetToUIStateExtra("two");
			return;
		case 2:
			m_rankState.SetToUIStateExtra("three");
			return;
		}
		if (_1 < 0 || _1 == int.MaxValue)
		{
			m_rankState.SetToUIStateExtra("selfnothing");
			return;
		}
		m_rankState.SetToUIStateExtra("Num");
		if (_1 + 1 <= 10)
		{
			m_rankNumText.SetTextSafely(UIUtility.GetOneToTenNumText(_1 + 1));
		}
		else
		{
			m_rankNumText.SetTextSafely(_1 + 1);
		}
	}
}
