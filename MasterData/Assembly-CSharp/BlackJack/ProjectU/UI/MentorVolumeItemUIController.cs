using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MentorVolumeItemUIController : ScrollItemBaseUIController
{
	private const string StateNormal = "Normal";

	private const string StateGrey = "Grey";

	[AutoBind("./Head", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headImgState;

	[AutoBind("./Head/Image01", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Head/DarkImage01", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroMaskImg;

	[AutoBind("./Head/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardIcon;

	[AutoBind("./Head/Icon/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardCount;

	[AutoBind("./Overall/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroNameState;

	[AutoBind("./Overall/NameGroup/Name/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroPropertyIcon;

	[AutoBind("./Overall/NameGroup/Name/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./Overall/NameGroup/Place", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_appearPlaceState;

	[AutoBind("./Overall/NameGroup/Place/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_appearPlace;

	[AutoBind("./Overall/NameGroup/Time", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_appearTimeState;

	[AutoBind("./Overall/NameGroup/Time/ICON/IconImage/Image01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_appearTimeMorning;

	[AutoBind("./Overall/NameGroup/Time/ICON/IconImage01/Image01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_appearTimeNoon;

	[AutoBind("./Overall/NameGroup/Time/ICON/IconImage02/Image01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_appearTimeEvening;

	[AutoBind("./Overall/NameGroup/Time/ICON/IconImage03/Image01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_appearTimeMidNight;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_rdComp;

	[AutoBind("./Overall", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockDescState;

	[AutoBind("./Overall/IntroduceText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockDesc;

	public SouShenFengYaoLuInfo MentorInfo { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetItemInfo(SouShenFengYaoLuInfo _1)
	{
		m_rdComp._0024dpb(0, _1.ID.ToString());
		m_rdComp._0024cpb();
		MentorInfo = _1;
		m_cardIcon.SetActiveSafely(_1: false);
		ConfigDataCharacterInfo configDataCharacterInfo;
		if (_1.FengYaoLuConf.GuildHallMonsterRefinerId <= 0)
		{
			if (_1.FengYaoLuConf.CharacterId <= 0)
			{
				Debug.LogError("mentorInfo.FengYaoLuConf.GuildHallMonsterRefinerId <= 0 && mentorInfo.FengYaoLuConf.CharacterId > 0");
				return;
			}
			configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.FengYaoLuConf.CharacterId);
		}
		else
		{
			ConfigDataSouShenGuildHallMonsterRefinerInfo configDataSouShenGuildHallMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenGuildHallMonsterRefinerInfo(_1.FengYaoLuConf.GuildHallMonsterRefinerId);
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(_1.FengYaoLuConf.GuildHallMonsterRefinerId);
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner);
			int num = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			if (configDataCharacterInfo == null || configDataSouShenGuildHallMonsterRefinerInfo == null)
			{
				Debug.LogError("characterCfg == null || hallMonsterRefinerCfg == null, monsterRefinerCfg.CharacterId:" + configDataSouShenMonsterRefinerInfo.CharacterId);
				return;
			}
			SouShenGuildHallInfo souShenGuildHallInfo = GameStaticVar.gamePlayer._0024xYD();
			if (_1.UnlockAll && souShenGuildHallInfo != null)
			{
				SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = souShenGuildHallInfo._0024rLb(_1.FengYaoLuConf.GuildHallMonsterRefinerId);
				if (souShenGuildHallMonsterRefinerInfo != null)
				{
					int num2 = Math.Max(0, configDataSouShenGuildHallMonsterRefinerInfo.RewardCardsInfo.Count - souShenGuildHallMonsterRefinerInfo.RolledCardIds.Count);
					m_cardIcon.SetActiveSafely(num2 > 0);
					m_cardCount.SetTextSafely(num2);
				}
			}
		}
		UIUtility.SetItemIcon(m_heroImg, configDataCharacterInfo.ID, ItemType.ItemType_Character);
		UIUtility.SetItemIcon(m_heroMaskImg, configDataCharacterInfo.ID, ItemType.ItemType_Character);
		m_headImgState.SetToUIStateExtra(_1.UnlockHeadImg ? "Normal" : "Grey");
		m_unlockDescState.SetToUIStateExtra(_1.UnlockNone ? "Describe" : "Name");
		if (_1.UnlockNone)
		{
			m_unlockDesc.SetTextSafely(_1.FengYaoLuConf.UnlockTip);
			return;
		}
		m_heroName.SetTextSafely(configDataCharacterInfo.Name);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataActorSignInfo != null)
		{
			m_heroPropertyIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath));
		}
		m_heroNameState.SetToUIStateExtra(_1.UnlockName ? "Skill" : "Not");
		m_appearPlace.SetTextSafely(_1.FengYaoLuConf.AppearPlace);
		m_appearPlaceState.SetToUIStateExtra(_1.UnlockAppearPlace ? "Normal" : "UnShow");
		m_appearTimeMorning.transform.parent.SetSiblingIndex(0);
		m_appearTimeNoon.transform.parent.SetSiblingIndex(1);
		m_appearTimeEvening.transform.parent.SetSiblingIndex(2);
		m_appearTimeMidNight.transform.parent.SetSiblingIndex(3);
		bool flag = _1.FengYaoLuConf.AppearTime.Contains(SouShenDayPeriod.SouShenDayPeriod_Morning);
		m_appearTimeMorning.SetActiveSafely(flag);
		if (!flag)
		{
			m_appearTimeMorning.transform.parent.SetAsLastSibling();
		}
		flag = _1.FengYaoLuConf.AppearTime.Contains(SouShenDayPeriod.SouShenDayPeriod_Noon);
		m_appearTimeNoon.SetActiveSafely(flag);
		if (!flag)
		{
			m_appearTimeNoon.transform.parent.SetAsLastSibling();
		}
		flag = _1.FengYaoLuConf.AppearTime.Contains(SouShenDayPeriod.SouShenDayPeriod_Evening);
		m_appearTimeEvening.SetActiveSafely(flag);
		if (!flag)
		{
			m_appearTimeEvening.transform.parent.SetAsLastSibling();
		}
		flag = _1.FengYaoLuConf.AppearTime.Contains(SouShenDayPeriod.SouShenDayPeriod_MidNight);
		m_appearTimeMidNight.SetActiveSafely(flag);
		if (!flag)
		{
			m_appearTimeMidNight.transform.parent.SetAsLastSibling();
		}
		m_appearTimeState.SetToUIStateExtra(_1.UnlockAppearTime ? "Normal" : "UnShow");
	}
}
