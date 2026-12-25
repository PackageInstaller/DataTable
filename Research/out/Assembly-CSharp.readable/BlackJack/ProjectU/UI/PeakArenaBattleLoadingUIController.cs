using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleLoadingUIController : LoadingUIController
{
	protected bool m_isLeftFirst;

	private List<SeasonDataAchievementTag4LoadingUIController> m_leftTagList = new List<SeasonDataAchievementTag4LoadingUIController>();

	private List<SeasonDataAchievementTag4LoadingUIController> m_rightTagList = new List<SeasonDataAchievementTag4LoadingUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./LoadingTipsGroup/ProcessBar/ProgressValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValueText;

	[AutoBind("./PlayerGroup/Left/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_leftCharWrap;

	[AutoBind("./PlayerInfoGroup/LeftPlayer", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerInfoStateCtrl;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerLevelText;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerNameText;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerNameTagDummy;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/LevelIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerRankRoot;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerStarGroup;

	[AutoBind("./PlayerInfoGroup/LeftPlayer/ScoreText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerScoreTxt;

	[AutoBind("./PlayerInfoGroup/LeftPlayer1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerInfoRoot2;

	[AutoBind("./PlayerInfoGroup/LeftPlayer1/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerLevelText2;

	[AutoBind("./PlayerInfoGroup/LeftPlayer1/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerNameText2;

	[AutoBind("./PlayerInfoGroup/LeftPlayer1/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerNameTagDummy2;

	[AutoBind("./BattleInfoGroup/Left", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerWinRoot;

	[AutoBind("./BattleInfoGroup/Left/FireGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerWin1StateCtrl;

	[AutoBind("./BattleInfoGroup/Left/FireGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerWin2StateCtrl;

	[AutoBind("./PlayerInfoGroup/LeftPlaque", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerPlaqueRoot;

	[AutoBind("./PlayerGroup/Right/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_rightCharWrap;

	[AutoBind("./PlayerInfoGroup/RightPlayer", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerInfoStateCtrl;

	[AutoBind("./PlayerInfoGroup/RightPlayer/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerLevelText;

	[AutoBind("./PlayerInfoGroup/RightPlayer/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerNameText;

	[AutoBind("./PlayerInfoGroup/RightPlayer/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightNameTagDummy;

	[AutoBind("./PlayerInfoGroup/RightPlayer/LevelIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerRankRoot;

	[AutoBind("./PlayerInfoGroup/RightPlayer/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerStarGroup;

	[AutoBind("./PlayerInfoGroup/RightPlayer/ScoreText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerScoreTxt;

	[AutoBind("./PlayerInfoGroup/RightPlayer1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerInfoRoot2;

	[AutoBind("./PlayerInfoGroup/RightPlayer1/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerLevelText2;

	[AutoBind("./PlayerInfoGroup/RightPlayer1/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerNameText2;

	[AutoBind("./PlayerInfoGroup/RightPlayer1/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerNameTagDummy2;

	[AutoBind("./BattleInfoGroup/Right", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerWinRoot;

	[AutoBind("./BattleInfoGroup/Right/FireGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerWin1StateCtrl;

	[AutoBind("./BattleInfoGroup/Right/FireGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerWin2StateCtrl;

	[AutoBind("./PlayerInfoGroup/RightPlaque", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerPlaqueRoot;

	[AutoBind("./MapRoot", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_midMapUIState;

	[AutoBind("./MapRoot/BGImage", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_midMapBGBtn;

	[AutoBind("./MapRoot/MainRoot/TopInfo/Image", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_mapImg;

	[AutoBind("./MapRoot/MainRoot/TopInfo/NameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_mapName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftCharWrap.Init(null);
		m_rightCharWrap.Init(null);
		m_midMapBGBtn.AddClickListener(OnMidMapBGBtnClick);
		m_leftTagList.Clear();
		for (int i = 0; i < m_leftPlayerPlaqueRoot.childCount; i++)
		{
			Transform child = m_leftPlayerPlaqueRoot.GetChild(i);
			child.SetActiveSafely(p2: false);
			SeasonDataAchievementTag4LoadingUIController item = child.gameObject.AddPrefabController<SeasonDataAchievementTag4LoadingUIController>();
			m_leftTagList.Add(item);
		}
		m_leftTagList.Reverse();
		m_rightTagList.Clear();
		for (int j = 0; j < m_rightPlayerPlaqueRoot.childCount; j++)
		{
			Transform child2 = m_rightPlayerPlaqueRoot.GetChild(j);
			child2.SetActiveSafely(p2: false);
			SeasonDataAchievementTag4LoadingUIController item2 = child2.gameObject.AddPrefabController<SeasonDataAchievementTag4LoadingUIController>();
			m_rightTagList.Add(item2);
		}
		m_rightTagList.Reverse();
	}

	public override void Clear()
	{
		base.Clear();
		m_leftCharWrap.ClearCachedRes();
		m_rightCharWrap.ClearCachedRes();
	}

	public override void ShowLoadingUI(Action<bool> p1, object p2 = null, object p3 = null)
	{
		string text = GameStaticVar.gamePlayer._0024qkD();
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = p2 as PeakArenaPlayerSimpleInfo;
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo2 = p3 as PeakArenaPlayerSimpleInfo;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay && Singleton<BattleManager>.Instance.replayContext != null && Singleton<BattleManager>.Instance.replayContext.battleRecord != null)
		{
			m_isLeftFirst = Singleton<BattleManager>.Instance.replayContext.battleRecord.m_randomSeed % 2 == 0;
		}
		else
		{
			m_isLeftFirst = GameStaticVar.gamePlayer._0024mKd() % 2 == 0;
		}
		bool flag = text == peakArenaPlayerSimpleInfo.UserId || text == peakArenaPlayerSimpleInfo2.UserId;
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		bool flag2 = mainBattle._0024myA();
		bool flag3 = mainBattle._0024Ufd()._0024PEb();
		bool flag4 = (((BattleStaticVar.battleType == BattleType.BattleType_PeakArena || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaPlus || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld) && BattleStaticVar.isOnlineBattle) & flag) && !flag2 && !flag3;
		bool flag5 = (BattleStaticVar.battleType == BattleType.BattleType_PeakArena || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaPlus || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld) & flag2;
		if (peakArenaPlayerSimpleInfo2 != null && peakArenaPlayerSimpleInfo2.UserId == text)
		{
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo3 = peakArenaPlayerSimpleInfo;
			peakArenaPlayerSimpleInfo = peakArenaPlayerSimpleInfo2;
			peakArenaPlayerSimpleInfo2 = peakArenaPlayerSimpleInfo3;
			m_isLeftFirst = !m_isLeftFirst;
		}
		if (mainBattle._0024HEC() == BattleType.BattleType_PeakArenaPlus)
		{
			m_isLeftFirst = mainBattle._0024PyA() == text;
		}
		if (peakArenaPlayerSimpleInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(peakArenaPlayerSimpleInfo.HeadIcon, peakArenaPlayerSimpleInfo.BattleShowIcon);
			if (characterShowInfoByHeadIcon != null)
			{
				m_leftCharWrap.SetActor(characterShowInfoByHeadIcon.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			}
			if (flag3)
			{
				m_leftPlayerInfoRoot2.SetActiveSafely(p2: true);
				m_leftPlayerInfoStateCtrl.SetActiveSafely(p2: false);
				m_leftPlayerLevelText2.text = peakArenaPlayerSimpleInfo.Level.ToString();
				m_leftPlayerNameText2.text = peakArenaPlayerSimpleInfo.Name;
				UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy2, peakArenaPlayerSimpleInfo.EquipTitle);
			}
			else
			{
				m_leftPlayerInfoRoot2.SetActiveSafely(p2: false);
				m_leftPlayerInfoStateCtrl.SetActiveSafely(p2: true);
				m_leftPlayerLevelText.text = peakArenaPlayerSimpleInfo.Level.ToString();
				m_leftPlayerNameText.text = peakArenaPlayerSimpleInfo.Name;
				UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy, peakArenaPlayerSimpleInfo.EquipTitle);
				SetStarScore(m_leftPlayerStarGroup, peakArenaPlayerSimpleInfo.Grade, peakArenaPlayerSimpleInfo.Star, m_leftPlayerScoreTxt, peakArenaPlayerSimpleInfo.Score);
				PeakArenaUtils.AttachGradeIcon(peakArenaPlayerSimpleInfo.Grade, m_leftPlayerRankRoot, p3: true);
			}
			if (flag5)
			{
				int num = 0;
				if (mainBattle is Battle4PeakArena battle4PeakArena)
				{
					num = GameStaticVar.gamePlayer._0024pZd(battle4PeakArena._0024fZA(), peakArenaPlayerSimpleInfo.UserId);
				}
				else if (mainBattle is Battle4PeakArenaReplay battle4PeakArenaReplay)
				{
					num = battle4PeakArenaReplay._0024hZA(peakArenaPlayerSimpleInfo.UserId);
				}
				m_leftPlayerWinRoot.SetActiveSafely(p2: true);
				m_leftPlayerWin1StateCtrl.SetToUIStateExtra((num >= 1) ? "Active" : "Inactive", p2: true, p3: false);
				m_leftPlayerWin2StateCtrl.SetToUIStateExtra((num >= 2) ? "Active" : "Inactive", p2: true, p3: false);
			}
			else
			{
				m_leftPlayerWinRoot.SetActiveSafely(p2: false);
			}
			if (peakArenaPlayerSimpleInfo.AchieveTagIds != null && peakArenaPlayerSimpleInfo.AchieveTagIds.Count > 0)
			{
				m_leftPlayerPlaqueRoot.SetActiveSafely(p2: true);
				m_leftTagList.ForEach((SeasonDataAchievementTag4LoadingUIController seasonDataAchievementTag4LoadingUIController) =>
				{
					seasonDataAchievementTag4LoadingUIController.gameObject.SetActiveSafely(p2: false);
				});
				for (int num2 = 0; num2 < peakArenaPlayerSimpleInfo.AchieveTagIds.Count && num2 < m_leftTagList.Count; num2++)
				{
					m_leftTagList.get_Item(num2).UpdateInfo(peakArenaPlayerSimpleInfo.AchieveTagIds.get_Item(num2));
				}
			}
		}
		if (flag4 && peakArenaPlayerSimpleInfo != null && peakArenaPlayerSimpleInfo.UserId == text)
		{
			m_rightPlayerInfoRoot2.SetActiveSafely(p2: false);
			m_rightPlayerInfoStateCtrl.SetActiveSafely(p2: true);
			m_rightPlayerInfoStateCtrl.SetToUIStateExtra("Unknow", p2: true, p3: false);
			m_rightCharWrap.SetActor(9999970, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			m_rightPlayerWinRoot.SetActiveSafely(p2: false);
		}
		else
		{
			if (flag3)
			{
				m_rightPlayerInfoRoot2.SetActiveSafely(p2: true);
				m_rightPlayerInfoStateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_rightPlayerInfoRoot2.SetActiveSafely(p2: false);
				m_rightPlayerInfoStateCtrl.SetActiveSafely(p2: true);
				m_rightPlayerInfoStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			}
			if (peakArenaPlayerSimpleInfo2 != null)
			{
				ConfigDataCharacterShowInfo characterShowInfoByHeadIcon2 = UIUtility.GetCharacterShowInfoByHeadIcon(peakArenaPlayerSimpleInfo2.HeadIcon, peakArenaPlayerSimpleInfo2.BattleShowIcon);
				if (characterShowInfoByHeadIcon2 != null)
				{
					m_rightCharWrap.SetActor(characterShowInfoByHeadIcon2.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
				}
				if (flag3)
				{
					m_rightPlayerLevelText2.text = peakArenaPlayerSimpleInfo2.Level.ToString();
					m_rightPlayerNameText2.text = peakArenaPlayerSimpleInfo2.Name;
					UIUtility.SetPlayerNameplate(m_rightPlayerNameTagDummy2, peakArenaPlayerSimpleInfo2.EquipTitle);
				}
				else
				{
					m_rightPlayerLevelText.text = peakArenaPlayerSimpleInfo2.Level.ToString();
					m_rightPlayerNameText.text = peakArenaPlayerSimpleInfo2.Name;
					UIUtility.SetPlayerNameplate(m_rightNameTagDummy, peakArenaPlayerSimpleInfo2.EquipTitle);
					SetStarScore(m_rightPlayerStarGroup, peakArenaPlayerSimpleInfo2.Grade, peakArenaPlayerSimpleInfo2.Star, m_rightPlayerScoreTxt, peakArenaPlayerSimpleInfo2.Score);
					PeakArenaUtils.AttachGradeIcon(peakArenaPlayerSimpleInfo2.Grade, m_rightPlayerRankRoot, p3: true);
				}
				if (flag5)
				{
					int num3 = 0;
					if (mainBattle is Battle4PeakArena battle4PeakArena2)
					{
						num3 = GameStaticVar.gamePlayer._0024pZd(battle4PeakArena2._0024fZA(), peakArenaPlayerSimpleInfo2.UserId);
					}
					else if (mainBattle is Battle4PeakArenaReplay battle4PeakArenaReplay2)
					{
						num3 = battle4PeakArenaReplay2._0024hZA(peakArenaPlayerSimpleInfo2.UserId);
					}
					m_rightPlayerWinRoot.SetActiveSafely(p2: true);
					m_rightPlayerWin1StateCtrl.SetToUIStateExtra((num3 >= 1) ? "Active" : "Inactive", p2: true, p3: false);
					m_rightPlayerWin2StateCtrl.SetToUIStateExtra((num3 >= 2) ? "Active" : "Inactive", p2: true, p3: false);
				}
				else
				{
					m_rightPlayerWinRoot.SetActiveSafely(p2: false);
				}
				if (peakArenaPlayerSimpleInfo2.AchieveTagIds != null && peakArenaPlayerSimpleInfo2.AchieveTagIds.Count > 0)
				{
					m_rightPlayerPlaqueRoot.SetActiveSafely(p2: true);
					m_rightTagList.ForEach((SeasonDataAchievementTag4LoadingUIController seasonDataAchievementTag4LoadingUIController) =>
					{
						seasonDataAchievementTag4LoadingUIController.gameObject.SetActiveSafely(p2: false);
					});
					for (int num4 = 0; num4 < peakArenaPlayerSimpleInfo2.AchieveTagIds.Count && num4 < m_rightTagList.Count; num4++)
					{
						m_rightTagList.get_Item(num4).UpdateInfo(peakArenaPlayerSimpleInfo2.AchieveTagIds.get_Item(num4));
					}
				}
			}
		}
		m_uiStateController.SetToUIStateExtra("Show", p2: false, p3: false, (bool obj) =>
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaPlus)
			{
				ConfigDataPeakArenaBattleInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo().FirstOrDefault((KeyValuePair<int, ConfigDataPeakArenaBattleInfo> keyValuePair) => keyValuePair.Value.BattleScene_ID == BattleStaticVar.battleSceneId).Value;
				if (value != null)
				{
					m_mapImg.SetSpriteSafely(AssetUtility.GetSprite(value.MapImage));
					m_mapName.SetTextSafely(value.Name);
				}
				m_midMapUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag6) =>
				{
					if (flag6 && p1 != null)
					{
						Singleton<TimerManager>.Instance.Start(2f, () =>
						{
							p1(obj);
						});
					}
				});
			}
			else if (p1 != null)
			{
				p1(obj);
			}
		});
	}

	protected void SetStarScore(Transform p1, int p2, int p3, Text p4, int p5)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p2);
		int num = configDataPeakArenaDanInfo?.BaselineStar ?? p3;
		if (configDataPeakArenaDanInfo != null && configDataPeakArenaDanInfo.DanGroup >= PeakArenaUITask.TopDanRank)
		{
			num = 0;
			p4.SetActiveSafely(p2: true);
			p4.text = p5.ToString();
		}
		else
		{
			p4.SetActiveSafely(p2: false);
		}
		int num2 = num - p1.childCount;
		Transform child = p1.GetChild(0);
		if (child != null)
		{
			for (int i = 0; i < num2; i++)
			{
				GameObjectInstanteUtil.Instantiate(child.gameObject, p1);
			}
		}
		for (int j = 0; j < p1.childCount; j++)
		{
			Transform child2 = p1.GetChild(j);
			child2.SetActiveSafely(j < num);
			if (j < num)
			{
				CommonUIStateController component = child2.GetComponent<CommonUIStateController>();
				if (component != null)
				{
					component.SetToUIStateExtra((j < p3) ? "Normal" : "Grey", p2: true);
				}
			}
		}
	}

	public override void HideLoadingUI(Action<bool> p1)
	{
		string p2 = (m_isLeftFirst ? "LeftClose" : "RightClose");
		if (!m_uiStateController.CheckCurrentUIStatePlaying(p2))
		{
			m_uiStateController.SetToUIStateExtra(p2, p2: false, p3: false, p1);
		}
	}

	private void OnMidMapBGBtnClick()
	{
		m_midMapUIState.SetToUIStateExtra("Close");
	}
}
