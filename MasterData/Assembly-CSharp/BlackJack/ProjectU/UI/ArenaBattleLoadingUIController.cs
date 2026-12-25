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

public class ArenaBattleLoadingUIController : LoadingUIController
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

	[AutoBind("./PlayerGroup/Right/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActorWrap m_rightCharWrap;

	[AutoBind("./PlayerInfoGroup/RightPlayer/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightPlayerLevelText;

	[AutoBind("./PlayerInfoGroup/RightPlayer/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightPlayerNameText;

	[AutoBind("./PlayerInfoGroup/RightPlayer/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_rightPlayerNameTagDummy;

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

	public override void ShowLoadingUI(Action<bool> p1, object p2 = null, object p3 = null)
	{
		PlayerSimpleInfo playerSimpleInfo = p2 as PlayerSimpleInfo;
		PlayerSimpleInfo playerSimpleInfo2 = p3 as PlayerSimpleInfo;
		if (playerSimpleInfo == null || playerSimpleInfo2 == null)
		{
			m_uiStateController.SetToUIStateExtra("Show", p2: false, p3: false, p1);
			return;
		}
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(playerSimpleInfo.HeadIcon, playerSimpleInfo.BattleShowIcon);
		if (characterShowInfoByHeadIcon != null)
		{
			m_leftCharWrap.SetActor(characterShowInfoByHeadIcon.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		}
		m_leftPlayerLevelText.text = playerSimpleInfo.Level.ToString();
		m_leftPlayerNameText.text = playerSimpleInfo.Name;
		UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy, playerSimpleInfo.EquipTitle);
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon2 = UIUtility.GetCharacterShowInfoByHeadIcon(playerSimpleInfo2.HeadIcon, playerSimpleInfo2.BattleShowIcon);
		if (characterShowInfoByHeadIcon2 != null)
		{
			m_rightCharWrap.SetActor(characterShowInfoByHeadIcon2.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		}
		m_rightPlayerLevelText.text = playerSimpleInfo2.Level.ToString();
		m_rightPlayerNameText.text = playerSimpleInfo2.Name;
		UIUtility.SetPlayerNameplate(m_rightPlayerNameTagDummy, playerSimpleInfo2.EquipTitle);
		m_uiStateController.SetToUIStateExtra("Show", p2: false, p3: false, p1);
	}

	public override void HideLoadingUI(Action<bool> p1)
	{
		bool flag = GameStaticVar.gamePlayer._0024mKd() % 2 == 0;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay && Singleton<BattleManager>.Instance.replayContext != null && Singleton<BattleManager>.Instance.replayContext.battleRecord != null)
		{
			flag = Singleton<BattleManager>.Instance.replayContext.battleRecord.m_randomSeed % 2 == 0;
		}
		m_uiStateController.SetToUIStateExtra(flag ? "LeftClose" : "RightClose", p2: false, p3: false, p1);
	}
}
