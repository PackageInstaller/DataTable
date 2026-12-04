using System;
using System.Collections.Generic;
using System.Globalization;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileCardInfo : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileCardInfo
	{
		public GameObject commonPlayerHead { get; protected set; }

		public GameObject state_NotFriend { get; protected set; }

		public GameObject state_Friend { get; protected set; }

		public GameObject state_BlackList { get; protected set; }

		public GameObject state_Preview { get; protected set; }

		public ExButton button_AddFriend { get; protected set; }

		public ExButton button_AddBlackList { get; protected set; }

		public ExText text_Remark { get; protected set; }

		public ExButton button_PrivateChat { get; protected set; }

		public ExButton button_Skin { get; protected set; }

		public ExText text_PlayerName { get; protected set; }

		public ExText text_Level { get; protected set; }

		public ExText text_Exp { get; protected set; }

		public ExImage image_Bar { get; protected set; }

		public ExButton button_Report { get; protected set; }

		public ExText text_UID { get; protected set; }

		public ExText text_PlayerBirth { get; protected set; }

		public ExText text_StartDate { get; protected set; }

		public ExText text_Collect { get; protected set; }

		public ExText text_BossRank { get; protected set; }

		public GameObject playerProfileHeroPos { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value);
			commonPlayerHead = value;
			__binding.TryGetVariableValue<GameObject>("state_NotFriend", out var value2);
			state_NotFriend = value2;
			__binding.TryGetVariableValue<GameObject>("state_Friend", out var value3);
			state_Friend = value3;
			__binding.TryGetVariableValue<GameObject>("state_BlackList", out var value4);
			state_BlackList = value4;
			__binding.TryGetVariableValue<GameObject>("state_Preview", out var value5);
			state_Preview = value5;
			__binding.TryGetVariableValue<ExButton>("button_AddFriend", out var value6);
			button_AddFriend = value6;
			__binding.TryGetVariableValue<ExButton>("button_AddBlackList", out var value7);
			button_AddBlackList = value7;
			__binding.TryGetVariableValue<ExText>("text_Remark", out var value8);
			text_Remark = value8;
			__binding.TryGetVariableValue<ExButton>("button_PrivateChat", out var value9);
			button_PrivateChat = value9;
			__binding.TryGetVariableValue<ExButton>("button_Skin", out var value10);
			button_Skin = value10;
			__binding.TryGetVariableValue<ExText>("text_PlayerName", out var value11);
			text_PlayerName = value11;
			__binding.TryGetVariableValue<ExText>("text_Level", out var value12);
			text_Level = value12;
			__binding.TryGetVariableValue<ExText>("text_Exp", out var value13);
			text_Exp = value13;
			__binding.TryGetVariableValue<ExImage>("image_Bar", out var value14);
			image_Bar = value14;
			__binding.TryGetVariableValue<ExButton>("button_Report", out var value15);
			button_Report = value15;
			__binding.TryGetVariableValue<ExText>("text_UID", out var value16);
			text_UID = value16;
			__binding.TryGetVariableValue<ExText>("text_PlayerBirth", out var value17);
			text_PlayerBirth = value17;
			__binding.TryGetVariableValue<ExText>("text_StartDate", out var value18);
			text_StartDate = value18;
			__binding.TryGetVariableValue<ExText>("text_Collect", out var value19);
			text_Collect = value19;
			__binding.TryGetVariableValue<ExText>("text_BossRank", out var value20);
			text_BossRank = value20;
			__binding.TryGetVariableValue<GameObject>("playerProfileHeroPos", out var value21);
			playerProfileHeroPos = value21;
		}
	}

	private readonly struct PlayerProfileInfo
	{
		public readonly int avatar;

		public readonly int avatarFrame;

		public readonly int level;

		public readonly int exp;

		public readonly string playerName;

		public readonly int guid;

		public readonly int birthday;

		public readonly long createTime;

		public readonly int heroCount;

		public readonly int worldBossHighRankType;

		public readonly int worldBossHighRank;

		public readonly long pid;

		public readonly PlayerSimplePOD simplePOD;

		public readonly Dictionary<int, HeroData> profileShowHeroes;

		public readonly Dictionary<int, FormationHeroInfoPOD> otherProfileShowHeroes;

		public PlayerProfileInfo(PlayerData player)
		{
			avatar = player.avatar;
			avatarFrame = player.avatarFrame;
			level = player.level;
			exp = player.exp;
			playerName = player.playerName;
			guid = player.guid;
			birthday = player.birthday;
			createTime = player.createTime;
			heroCount = Singleton<HeroModule>.Instance.ownHeroCount;
			worldBossHighRankType = player.worldBossHighRankType;
			worldBossHighRank = player.worldBossHighRank;
			pid = player.pid;
			simplePOD = null;
			profileShowHeroes = new Dictionary<int, HeroData>();
			foreach (KeyValuePair<int, int> profileShowHero in player.profileShowHeroes)
			{
				if (profileShowHero.Value > 0 && GameDataCenter.PlayerData.hero.FindHeroDataByCid(profileShowHero.Value, out var heroData))
				{
					profileShowHeroes.set_Item(profileShowHero.Key, heroData);
				}
			}
			otherProfileShowHeroes = new Dictionary<int, FormationHeroInfoPOD>();
		}

		public PlayerProfileInfo(PlayerProfilePOD profile)
		{
			simplePOD = profile.simplePOD;
			avatar = simplePOD.avatar;
			avatarFrame = simplePOD.avatarFrame;
			level = simplePOD.level;
			exp = simplePOD.exp;
			playerName = simplePOD.playerName;
			guid = simplePOD.guid;
			birthday = profile.birthday;
			createTime = profile.createTime;
			heroCount = profile.heroCount;
			worldBossHighRankType = profile.worldBossHighRankType;
			worldBossHighRank = profile.worldBossHighRank;
			pid = simplePOD.pid;
			profileShowHeroes = new Dictionary<int, HeroData>();
			otherProfileShowHeroes = new Dictionary<int, FormationHeroInfoPOD>();
			foreach (KeyValuePair<int, FormationHeroInfoPOD> showHero in profile.showHeroes)
			{
				otherProfileShowHeroes.set_Item(showHero.Key, showHero.Value);
			}
		}
	}

	private UIN_CommonPlayerHead _playerHead;

	private Action _btnSkinAction;

	private ListScrollAdapter<UIN_PlayerProfileHeroPos> _heroPositionAdapter;

	private bool _showPlayer = true;

	private PlayerProfileInfo _currentShowInfo;

	private SChatPOD _chatPOD;

	protected UIB_UIN_PlayerProfileCardInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileCardInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_playerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead, showFollowParent: true);
		_heroPositionAdapter = InitListScroll<UIN_PlayerProfileHeroPos>(ui.playerProfileHeroPos, OnProfileHeroPosChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_AddBlackList.AddClickEvent(OnBtnAddBlackList);
		ui.button_AddFriend.AddClickEvent(OnBtnAddFriend);
		ui.button_PrivateChat.AddClickEvent(OnBtnPrivateChat);
		ui.button_Skin.AddClickEvent(OnBtnSkin);
		ui.button_Report.AddClickEvent(OnBtnReport);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_playerHead = null;
		_btnSkinAction = null;
	}

	public void Show(PlayerData player, Action btnSkinAction = null)
	{
		Show();
		_showPlayer = true;
		_btnSkinAction = btnSkinAction;
		_currentShowInfo = new PlayerProfileInfo(player);
		RefreshPlayerInfo();
		RefreshHeroPosition();
		RefreshState();
	}

	public void Show(PlayerProfilePOD otherPlayer, SChatPOD chatPOD = null)
	{
		Show();
		_showPlayer = false;
		_chatPOD = chatPOD;
		_currentShowInfo = new PlayerProfileInfo(otherPlayer);
		RefreshPlayerInfo();
		RefreshHeroPosition();
		RefreshState();
	}

	private void RefreshHeroPosition()
	{
		_heroPositionAdapter.RefillCells(3);
	}

	private void RefreshPlayerInfo()
	{
		PlayerProfileInfo currentShowInfo = _currentShowInfo;
		_playerHead?.SetData(currentShowInfo.avatar, currentShowInfo.avatarFrame, currentShowInfo.level);
		ui.text_Remark.text = "";
		ui.text_BossRank.text = APIUIPlayerProfileCardEdit.ShowWorldBossHighRank(currentShowInfo.worldBossHighRankType, currentShowInfo.worldBossHighRank);
		ui.text_Collect.text = APIUIPlayerProfileCardEdit.GetCollectHeros(currentShowInfo.heroCount, Singleton<HeroModule>.Instance.openHeroCount);
		ui.text_Level.text = APIUIPlayerProfileCardEdit.GetPlayerLvText(currentShowInfo.level);
		ui.text_PlayerBirth.text = FormatBirthday(currentShowInfo.birthday);
		DateTime dateTime = Singleton<GameServerModule>.Instance.GetDateTime(currentShowInfo.createTime);
		ui.text_StartDate.text = APIUIPlayerProfileCardEdit.ShowCreateTime(dateTime);
		ui.text_PlayerName.text = currentShowInfo.playerName;
		ExText text_UID = ui.text_UID;
		int guid = currentShowInfo.guid;
		text_UID.text = guid.ToString();
		int playerMaxExp = GetPlayerMaxExp(currentShowInfo.level);
		ui.text_Exp.text = APIUIPlayerProfileCardEdit.GetPlayerExpText(currentShowInfo.exp, playerMaxExp);
		ui.image_Bar.fillAmount = ((playerMaxExp > 0) ? ((float)currentShowInfo.exp / (float)playerMaxExp) : 0f);
		ui.text_Remark.text = "";
		if (Singleton<FriendModule>.Instance.IsFriend(_currentShowInfo.pid))
		{
			FriendPOD friendData = Singleton<FriendModule>.Instance.GetFriendData(_currentShowInfo.pid);
			if (friendData != null && !string.IsNullOrEmpty(friendData.remark))
			{
				ui.text_Remark.text = friendData.remark;
			}
		}
	}

	private int GetPlayerMaxExp(int level)
	{
		if (!TableCenter.playerLevel.levelMap.TryGetValue(level, out var value))
		{
			LogGame.LogWarning($"玩家等级{level}在PlayerLevel表里找不到");
			return 0;
		}
		return TableCenter.playerLevel.Get(value).Experience;
	}

	private string FormatBirthday(int birthday)
	{
		if (birthday == 0)
		{
			return APIUIPlayerProfileSetting.NoSetBirthTime();
		}
		if (!DateTime.TryParseExact(birthday.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			LogGame.LogWarning($"玩家生日数据无效，birthday:{birthday}");
			return "";
		}
		return APIUIPlayerProfileCardEdit.ShowBirthTime(result);
	}

	private void RefreshState()
	{
		bool flag = Singleton<FriendModule>.Instance.IsFriend(_currentShowInfo.pid);
		bool flag2 = Singleton<FriendModule>.Instance.IsBlocked(_currentShowInfo.pid);
		bool flag3 = !_showPlayer;
		ui.state_Preview.SetActive(!flag3);
		ui.state_BlackList.SetActive(flag3 & flag2);
		ui.state_Friend.SetActive((flag3 && !flag2) & flag);
		ui.state_NotFriend.SetActive(flag3 && !flag2 && !flag);
		ui.button_PrivateChat.SetActive((!_showPlayer & flag) && !flag2);
		ui.button_Report.SetActive(_chatPOD != null);
	}

	private void OnProfileHeroPosChanged(UIN_PlayerProfileHeroPos cell, int index)
	{
		int key = index + 1;
		if (_showPlayer)
		{
			HeroData value = null;
			_currentShowInfo.profileShowHeroes.TryGetValue(key, out value);
			cell.Show(value);
		}
		else
		{
			FormationHeroInfoPOD value2 = null;
			_currentShowInfo.otherProfileShowHeroes.TryGetValue(key, out value2);
			cell.Show(value2);
		}
	}

	private void OnBtnReport()
	{
		if (_currentShowInfo.simplePOD != null || _chatPOD == null)
		{
			CloseParentWindow();
			OpenUI<UIPlayerAccusation>(UD_PlayerAccusation.Create(_chatPOD));
		}
	}

	private void OnBtnSkin()
	{
		_btnSkinAction?.Invoke();
	}

	private void OnBtnPrivateChat()
	{
		if (_currentShowInfo.simplePOD != null)
		{
			PlayerSimplePOD playerSimplePOD = _currentShowInfo.simplePOD.Clone();
			Singleton<ChatModule>.Instance.NewPrivateChat(playerSimplePOD);
			OpenUI<UIChat>(UD_UIChat.Create(playerSimplePOD.pid));
		}
	}

	private void OnBtnAddFriend()
	{
		if (Singleton<FriendModule>.Instance.IsBlocked(_currentShowInfo.pid))
		{
			NoticeModule.ShowNotice(APIUIFriend.Notice_Add_Block_Player);
		}
		else
		{
			AddFriend().Forget();
		}
	}

	private void OnBtnAddBlackList()
	{
		NoticeModule.ShowNotice(APIUIFriend.Notice_Block_Player, () =>
		{
			BlockPlayer().Forget();
		});
	}

	private async UniTaskVoid AddFriend()
	{
		List<long> pids = new List<long>(1) { _currentShowInfo.pid };
		if (await Singleton<FriendModule>.Instance.AddFriend(pids))
		{
			RefreshState();
		}
	}

	private async UniTaskVoid BlockPlayer()
	{
		if (await Singleton<FriendModule>.Instance.BlockPlayer(_currentShowInfo.pid))
		{
			RefreshState();
		}
	}
}
