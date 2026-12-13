using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenPVPLoadingUIController : LoadingUIController
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_uiStateController;

	[AutoBind("./PlayerGroup/Left/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActorWrap m_leftCharWrap;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftPlayerLevelText;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftPlayerNameText;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_leftPlayerNameTagDummy;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_leftPlayerMonsterRefinerIcon;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_leftPlayerMonsterRefinerSpellIcon;

	[AutoBind("./PlayerGroup/Right/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActorWrap m_rightCharWrap;

	[AutoBind("./PlayerInfoGroup/RightPlayer/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightPlayerLevelText;

	[AutoBind("./PlayerInfoGroup/RightPlayer/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightPlayerNameText;

	[AutoBind("./PlayerInfoGroup/RightPlayer/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_rightPlayerNameTagDummy;

	[AutoBind("./PlayerInfoGroup/RightPlayer/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rightPlayerMonsterRefinerIcon;

	[AutoBind("./PlayerInfoGroup/RightPlayer/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rightPlayerMonsterRefinerSpellIcon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftCharWrap.Init(null);
		m_rightCharWrap.Init(null);
	}

	public override void Clear()
	{
		base.Clear();
		m_leftCharWrap.ClearCachedRes();
		m_rightCharWrap.ClearCachedRes();
	}

	public override void ShowLoadingUI(Action<bool> _1, object _1 = null, object _1 = null)
	{
		SouShenPVPPlayerSimpleInfoClient souShenPVPPlayerSimpleInfoClient = _1 as SouShenPVPPlayerSimpleInfoClient;
		SouShenPVPPlayerSimpleInfoClient souShenPVPPlayerSimpleInfoClient2 = _1 as SouShenPVPPlayerSimpleInfoClient;
		if (souShenPVPPlayerSimpleInfoClient == null || souShenPVPPlayerSimpleInfoClient2 == null)
		{
			m_uiStateController.SetToUIStateExtra("Show", _1: false, _1: false, _1);
			return;
		}
		string text = GameStaticVar.gamePlayer._0024PeD();
		if (souShenPVPPlayerSimpleInfoClient2.UserId == text)
		{
			SouShenPVPPlayerSimpleInfoClient souShenPVPPlayerSimpleInfoClient3 = souShenPVPPlayerSimpleInfoClient;
			souShenPVPPlayerSimpleInfoClient = souShenPVPPlayerSimpleInfoClient2;
			souShenPVPPlayerSimpleInfoClient2 = souShenPVPPlayerSimpleInfoClient3;
		}
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(souShenPVPPlayerSimpleInfoClient.HeadIcon, souShenPVPPlayerSimpleInfoClient.BattleShowIcon);
		if (characterShowInfoByHeadIcon != null)
		{
			m_leftCharWrap.SetActor(characterShowInfoByHeadIcon.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		}
		m_leftPlayerLevelText.text = souShenPVPPlayerSimpleInfoClient.Level.ToString();
		m_leftPlayerNameText.text = souShenPVPPlayerSimpleInfoClient.Name;
		UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy, souShenPVPPlayerSimpleInfoClient.EquipTitle);
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon2 = UIUtility.GetCharacterShowInfoByHeadIcon(souShenPVPPlayerSimpleInfoClient2.HeadIcon, souShenPVPPlayerSimpleInfoClient2.BattleShowIcon);
		if (characterShowInfoByHeadIcon2 != null)
		{
			m_rightCharWrap.SetActor(characterShowInfoByHeadIcon2.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		}
		m_rightPlayerLevelText.text = souShenPVPPlayerSimpleInfoClient2.Level.ToString();
		m_rightPlayerNameText.text = souShenPVPPlayerSimpleInfoClient2.Name;
		UIUtility.SetPlayerNameplate(m_rightPlayerNameTagDummy, souShenPVPPlayerSimpleInfoClient2.EquipTitle);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(souShenPVPPlayerSimpleInfoClient.MonsterRefinerId);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			int num = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			m_leftPlayerMonsterRefinerIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(souShenPVPPlayerSimpleInfoClient.MonsterRefinerSkinId)));
			m_leftPlayerMonsterRefinerSpellIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon));
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(souShenPVPPlayerSimpleInfoClient2.MonsterRefinerId);
		if (configDataSouShenMonsterRefinerInfo2 != null)
		{
			int num2 = ((configDataSouShenMonsterRefinerInfo2.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo2.CharacterId : configDataSouShenMonsterRefinerInfo2.NPCCharId);
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
			m_rightPlayerMonsterRefinerIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterInfo2.GetCharacterCircleHeadIconPath(souShenPVPPlayerSimpleInfoClient2.MonsterRefinerSkinId)));
			m_rightPlayerMonsterRefinerSpellIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo2.SepllIcon));
		}
		m_uiStateController.SetToUIStateExtra("Show", _1: false, _1: false, _1);
	}

	public override void HideLoadingUI(Action<bool> _1)
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			_1(obj: true);
		}
		else
		{
			m_uiStateController.SetToUIStateExtra(BattleStaticVar.HostIsFirstHand ? "LeftClose" : "RightClose", _1: false, _1: false, _1);
		}
	}
}
