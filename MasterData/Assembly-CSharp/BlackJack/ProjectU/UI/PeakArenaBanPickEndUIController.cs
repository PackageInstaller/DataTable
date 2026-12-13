using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBanPickEndUIController : UIControllerBase
{
	protected bool m_isLeftFirst;

	private readonly GameObjectPool<PeakArenaBanPickEndCharItemUIController> m_charItemPool = new GameObjectPool<PeakArenaBanPickEndCharItemUIController>();

	private List<SeasonDataAchievementTag4LoadingUIController> m_leftTagList = new List<SeasonDataAchievementTag4LoadingUIController>();

	private List<SeasonDataAchievementTag4LoadingUIController> m_rightTagList = new List<SeasonDataAchievementTag4LoadingUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./StepOneGroup/Top5Group/HeroSkinItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charItemTemplate;

	[AutoBind("./StepOneGroup/Top5Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftCharItemContainer;

	[AutoBind("./StepOneGroup/Bottom5Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightCharItemContainer;

	[AutoBind("./PlayerGroup/Left/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_leftCharWrap;

	[AutoBind("./LeftTopGroup/HeroHead/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerHeadIcon;

	[AutoBind("./LeftTopGroup/HeroHead/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerHeadRarity;

	[AutoBind("./LeftTopGroup/HeroHead/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerHeadFrame;

	[AutoBind("./LeftTopGroup/HeroHead/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerLevelText;

	[AutoBind("./LeftTopGroup/TopGroup/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerNameText;

	[AutoBind("./LeftTopGroup/TopGroup/CourseCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerNameTagDummy;

	[AutoBind("./LeftTopGroup/LeftPlaque", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerPlaqueRoot;

	[AutoBind("./PlayerGroup/Right/Mask/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_rightCharWrap;

	[AutoBind("./RightBottomGroup/HeroHead/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerHeadIcon;

	[AutoBind("./RightBottomGroup/HeroHead/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerHeadRarity;

	[AutoBind("./RightBottomGroup/HeroHead/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerHeadFrame;

	[AutoBind("./RightBottomGroup/HeroHead/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerLevelText;

	[AutoBind("./RightBottomGroup/TopGroup/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerNameText;

	[AutoBind("./RightBottomGroup/TopGroup/CourseCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightNameTagDummy;

	[AutoBind("./RightBottomGroup/RightPlaque", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerPlaqueRoot;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftCharWrap.Init(null);
		m_rightCharWrap.Init(null);
		m_charItemPool.Setup(m_charItemTemplate, null);
		m_leftTagList.Clear();
		for (int i = 0; i < m_leftPlayerPlaqueRoot.childCount; i++)
		{
			Transform child = m_leftPlayerPlaqueRoot.GetChild(i);
			child.SetActiveSafely(_1: false);
			SeasonDataAchievementTag4LoadingUIController item = child.gameObject.AddPrefabController<SeasonDataAchievementTag4LoadingUIController>();
			m_leftTagList.Add(item);
		}
		m_rightTagList.Clear();
		for (int j = 0; j < m_rightPlayerPlaqueRoot.childCount; j++)
		{
			Transform child2 = m_rightPlayerPlaqueRoot.GetChild(j);
			child2.SetActiveSafely(_1: false);
			SeasonDataAchievementTag4LoadingUIController item2 = child2.gameObject.AddPrefabController<SeasonDataAchievementTag4LoadingUIController>();
			m_rightTagList.Add(item2);
		}
	}

	public override void Clear()
	{
		base.Clear();
		m_leftCharWrap.ClearCachedRes();
		m_rightCharWrap.ClearCachedRes();
	}

	public void UpdateView()
	{
		string text = GameStaticVar.gamePlayer._0024ojD();
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		bool flag = currentProcess.m_redPlayer.playerId != text;
		bool flag2 = currentProcess.firstHandPlayer == PeakArenaPlayerType.Blue;
		PeakArenaPlayerData peakArenaPlayerData = (flag ? currentProcess.m_bluePlayer : currentProcess.m_redPlayer);
		PeakArenaPlayerData peakArenaPlayerData2 = (flag ? currentProcess.m_redPlayer : currentProcess.m_bluePlayer);
		m_isLeftFirst = flag == flag2;
		m_charItemPool.Deactive();
		if (peakArenaPlayerData != null && peakArenaPlayerData.playerInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(peakArenaPlayerData.playerInfo.HeadIcon, peakArenaPlayerData.playerInfo.BattleShowIcon);
			if (characterShowInfoByHeadIcon != null)
			{
				m_leftCharWrap.SetActor(characterShowInfoByHeadIcon.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			}
			m_leftPlayerLevelText.text = peakArenaPlayerData.playerInfo.Level.ToString();
			m_leftPlayerNameText.text = peakArenaPlayerData.playerInfo.Name;
			UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy, peakArenaPlayerData.playerInfo.EquipTitleId);
			UIUtility.SetPlayerHeadIcon(peakArenaPlayerData.playerInfo.HeadIcon, m_leftPlayerHeadIcon, m_leftPlayerHeadRarity, m_leftPlayerHeadFrame);
			foreach (int chooseHero in peakArenaPlayerData.chooseHeros)
			{
				foreach (PeakArenaHeroData presentHero in peakArenaPlayerData.presentHeros)
				{
					if (presentHero.heroId == chooseHero)
					{
						CreateCharacterItem(presentHero.charInfo.m_currentSkin, m_leftCharItemContainer);
						break;
					}
				}
			}
			if (peakArenaPlayerData.playerInfo.AchieveTagIds != null && peakArenaPlayerData.playerInfo.AchieveTagIds.Count > 0)
			{
				m_leftPlayerPlaqueRoot.SetActiveSafely(_1: true);
				m_leftTagList.ForEach((SeasonDataAchievementTag4LoadingUIController seasonDataAchievementTag4LoadingUIController) =>
				{
					seasonDataAchievementTag4LoadingUIController.gameObject.SetActiveSafely(_1: false);
				});
				for (int num = 0; num < peakArenaPlayerData.playerInfo.AchieveTagIds.Count && num < m_leftTagList.Count; num++)
				{
					m_leftTagList.get_Item(num).UpdateInfo(peakArenaPlayerData.playerInfo.AchieveTagIds.get_Item(num));
				}
			}
		}
		if (peakArenaPlayerData2 == null || peakArenaPlayerData2.playerInfo == null)
		{
			return;
		}
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon2 = UIUtility.GetCharacterShowInfoByHeadIcon(peakArenaPlayerData2.playerInfo.HeadIcon, peakArenaPlayerData2.playerInfo.BattleShowIcon);
		if (characterShowInfoByHeadIcon2 != null)
		{
			m_rightCharWrap.SetActor(characterShowInfoByHeadIcon2.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		}
		m_rightPlayerLevelText.text = peakArenaPlayerData2.playerInfo.Level.ToString();
		m_rightPlayerNameText.text = peakArenaPlayerData2.playerInfo.Name;
		UIUtility.SetPlayerNameplate(m_rightNameTagDummy, peakArenaPlayerData2.playerInfo.EquipTitleId);
		UIUtility.SetPlayerHeadIcon(peakArenaPlayerData2.playerInfo.HeadIcon, m_rightPlayerHeadIcon, m_rightPlayerHeadRarity, m_rightPlayerHeadFrame);
		foreach (int chooseHero2 in peakArenaPlayerData2.chooseHeros)
		{
			foreach (PeakArenaHeroData presentHero2 in peakArenaPlayerData2.presentHeros)
			{
				if (presentHero2.heroId == chooseHero2)
				{
					CreateCharacterItem(presentHero2.charInfo.m_currentSkin, m_rightCharItemContainer);
					break;
				}
			}
		}
		if (peakArenaPlayerData2.playerInfo.AchieveTagIds != null && peakArenaPlayerData2.playerInfo.AchieveTagIds.Count > 0)
		{
			m_rightPlayerPlaqueRoot.SetActiveSafely(_1: true);
			m_rightTagList.ForEach((SeasonDataAchievementTag4LoadingUIController seasonDataAchievementTag4LoadingUIController) =>
			{
				seasonDataAchievementTag4LoadingUIController.gameObject.SetActiveSafely(_1: false);
			});
			for (int num2 = 0; num2 < peakArenaPlayerData2.playerInfo.AchieveTagIds.Count && num2 < m_rightTagList.Count; num2++)
			{
				m_rightTagList.get_Item(num2).UpdateInfo(peakArenaPlayerData2.playerInfo.AchieveTagIds.get_Item(num2));
			}
		}
	}

	private void SetStarScore(Transform _1, int _1, int _1, Text _1, int _1)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1);
		int num = configDataPeakArenaDanInfo?.BaselineStar ?? _1;
		if (configDataPeakArenaDanInfo != null && configDataPeakArenaDanInfo.DanGroup >= PeakArenaUITask.TopDanRank)
		{
			num = 0;
			_1.SetActiveSafely(_1: true);
			_1.text = _1.ToString();
		}
		else
		{
			_1.SetActiveSafely(_1: false);
		}
		int num2 = num - _1.childCount;
		Transform child = _1.GetChild(0);
		if (child != null)
		{
			for (int i = 0; i < num2; i++)
			{
				GameObjectInstanteUtil.Instantiate(child.gameObject, _1);
			}
		}
		for (int j = 0; j < _1.childCount; j++)
		{
			Transform child2 = _1.GetChild(j);
			child2.SetActiveSafely(j < num);
			if (j < num)
			{
				CommonUIStateController component = child2.GetComponent<CommonUIStateController>();
				if (component != null)
				{
					component.SetToUIStateExtra((j < _1) ? "Normal" : "Grey", true);
				}
			}
		}
	}

	private void CreateCharacterItem(int _1, Transform _1)
	{
		m_charItemPool.Allocate(out var _, _1.gameObject).UpdateView(_1);
	}
}
