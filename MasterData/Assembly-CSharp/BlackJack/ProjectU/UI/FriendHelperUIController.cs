using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendHelperUIController : UIControllerBase
{
	public Action<List<int>> EventOnAidSetCharacters;

	private FriendHelperItemUIController m_helperChar1Ctrl;

	private CharacterShowInfo m_char1Info;

	private FriendHelperItemUIController m_helperChar2Ctrl;

	private CharacterShowInfo m_char2Info;

	private List<int> m_charIds = new List<int>(2);

	private FriendHelperSettingUIController m_friendHelperSettingCtrl;

	private FriendHelperItemUIController m_selectedHelperChar;

	[AutoBind("./AssistGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_helperChar1;

	[AutoBind("./AssistGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_helperChar2;

	[AutoBind("./AssistCount/AssistHero/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_helperCountText;

	[AutoBind("./AssistCount/Reputation/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_fameGainedTodayText;

	[AutoBind("./AssistCount/Acquire/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_helperFame;

	[AutoBind("./ChooseFriendsCharacterPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_friendHelperSetting;

	public void UpdateFriendHelperInfo()
	{
		m_charIds = GameStaticVar.gamePlayer._0024yvD().ToList();
		StaticActor staticActor = ((m_charIds.Count > 0) ? (GameStaticVar.gamePlayer._0024snD(m_charIds.get_Item(0)) as StaticActor) : null);
		m_char1Info = ((staticActor != null) ? new CharacterShowInfo(staticActor) : null);
		StaticActor staticActor2 = ((m_charIds.Count > 1) ? (GameStaticVar.gamePlayer._0024snD(m_charIds.get_Item(1)) as StaticActor) : null);
		m_char2Info = ((staticActor2 != null) ? new CharacterShowInfo(staticActor2) : null);
		m_helperChar1Ctrl.UpdateFriendHelperItem(m_char1Info);
		m_helperChar2Ctrl.UpdateFriendHelperItem(m_char2Info);
		m_helperCountText.text = m_charIds.Count + "/2";
		long num = GameStaticVar.gamePlayer._0024hJD(CurrencyType.CurrencyType_OldWorldCoin2) + GameStaticVar.gamePlayer._0024IKD(CurrencyType.CurrencyType_OldWorldCoin2);
		m_fameGainedTodayText.text = GameStaticVar.gamePlayer._0024IKD(CurrencyType.CurrencyType_OldWorldCoin2) + "/" + num;
		m_helperFame.text = GameStaticVar.gamePlayer._0024AVD().ToString();
	}

	public UIProcess GetFriendHelperCloseProcess(bool p1)
	{
		return m_friendHelperSettingCtrl.GetClosePanelProcess(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_friendHelperSettingCtrl = GameObjectUtility.AddControllerToGameObject<FriendHelperSettingUIController>(m_friendHelperSetting);
		m_friendHelperSettingCtrl.SetActiveSafely(p2: false);
		m_friendHelperSettingCtrl.EventOnCharClick += OnSettingCharSelected;
		m_helperChar1Ctrl = GameObjectUtility.AddControllerToGameObject<FriendHelperItemUIController>(m_helperChar1);
		m_helperChar1Ctrl.EventOnHelperCharClick += OnFriendHelperSlotClick;
		m_helperChar2Ctrl = GameObjectUtility.AddControllerToGameObject<FriendHelperItemUIController>(m_helperChar2);
		m_helperChar2Ctrl.EventOnHelperCharClick += OnFriendHelperSlotClick;
	}

	private void OnFriendHelperSlotClick(FriendHelperItemUIController p1)
	{
		m_selectedHelperChar = p1;
		m_friendHelperSettingCtrl.ShowView();
	}

	private void OnSettingCharSelected(int p1)
	{
		int num = m_selectedHelperChar.m_showInfo?.m_info._0024IJC() ?? 0;
		List<int> list = new List<int>();
		list.AddRange(m_charIds);
		if (num != 0)
		{
			int index = list.IndexOf(num);
			list.set_Item(index, p1);
		}
		else
		{
			list.Add(p1);
		}
		if (EventOnAidSetCharacters != null)
		{
			EventOnAidSetCharacters(list);
		}
	}
}
