using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeTeamEditUIController : UIControllerBase
{
	public Action<int> EventOnHeroClick;

	public Action<int> EventOnHeroDetailClick;

	public Action<int> EventonLevelItemClick;

	public Action<int, int> EventOnGodDemonSlotClick;

	private BossChallengeExEntryInfo m_challengeEntryInfo;

	private ConfigDataBossChallengeExEntryInfo m_cfg;

	private BattleAssistDetailInfoUIController m_assistDetailUICtrl;

	private PeakArenaHeroDetailsUIController m_peakDetailUICtrl;

	private GameObjectPool<GuildBuildTeamBattleAssistItemUIController> m_battleAssistPool = new GameObjectPool<GuildBuildTeamBattleAssistItemUIController>();

	private List<NewBossChallengeTeamMemeberItemUIController> m_teamMemberCtrlLst = new List<NewBossChallengeTeamMemeberItemUIController>();

	private List<int> m_assistActiveIdList = new List<int>();

	private List<int> m_assistInActiveIdList = new List<int>();

	private List<CharAssistUint> m_temAssistUints;

	private List<CharAssistUint> m_temAssistUints2;

	private int m_selectLevelId;

	private int m_selectCharId;

	private List<StaticActor> m_heroList = new List<StaticActor>();

	private CharFiltrateInfo m_heroFiltrateInfo = new CharFiltrateInfo();

	private CharacterSortType m_currentSortType = CharacterSortType.Power;

	private int m_currentSortDirType;

	private List<Type> m_filtrateTypeList = new List<Type>
	{
		typeof(Rarity),
		typeof(ActorSign),
		typeof(CareerType),
		typeof(BasicCultivateCharFiltrateType),
		typeof(DivineWeaponCharFiltrateType),
		typeof(InnerForceCharFiltrateType),
		typeof(ArcaneSkillCharFiltrateType),
		typeof(OtherCharFiltrateType)
	};

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/BGImage/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clearAllButton;

	[AutoBind("./Detail/TeamEditPanel/BGImages/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curDifficultyTxt;

	[AutoBind("./Detail/TeamEditPanel/BattleAsssitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleAssistStateCtrl;

	[AutoBind("./Detail/TeamEditPanel/BattleAsssitGroup/BattleAsssit", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battleAssistParent;

	[AutoBind("./Detail/TeamEditPanel/BattleAsssitGroup/BattleAsssit/BattleAsssitItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_battleAssistItem;

	[AutoBind("./Detail/TeamEditPanel/HeroListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_teamHeroParent;

	[AutoBind("./Detail/HeroListPanel/LevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortTypeBtn;

	[AutoBind("./Detail/HeroListPanel/LevelButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelButtonText;

	[AutoBind("./Detail/HeroListPanel/SortlButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortBtn;

	[AutoBind("./Detail/HeroListPanel/SortlButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortStateCtrl;

	[AutoBind("./Detail/HeroListPanel/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearBtn;

	[AutoBind("./Detail/HeroListPanel/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_autoBtn;

	[AutoBind("./Detail/HeroListPanel/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterBtn;

	[AutoBind("./Detail/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearAllBtn;

	[AutoBind("./Detail/HeroListPanel/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_heroScroll;

	[AutoBind("./Detail/HeroListPanel/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_heroPool;

	[AutoBind("./Detail/HeroListPanel/HeroGroupScrollView/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_heroItem;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_teamScroll;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_teamPool;

	[AutoBind("./Detail/ScrollView/HeroChooseItem1", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_teamItem;

	[AutoBind("./BattleAssistDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_battleAssistDummy;

	private PeakArenaHeroDetailsUIController HeroDetailCtrl
	{
		get
		{
			if (null == m_peakDetailUICtrl)
			{
				GameObject p = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_peakArenaHeroDetailsResPath), transform);
				m_peakDetailUICtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsUIController>(p);
				m_peakDetailUICtrl.SetButtonClickListener("m_closeBtn", OnHeroDetailsCloseBtnClick);
				m_peakDetailUICtrl.EventOnHunLianSlotClick = OnGodDemonSlotClick;
			}
			return m_peakDetailUICtrl;
		}
	}

	private CharacterDetailDataType CharDetailType
	{
		get
		{
			if (m_cfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				return CharacterDetailDataType.EquipSeparator;
			}
			return CharacterDetailDataType.Normal;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_battleAssistPool.Setup(m_battleAssistItem, m_battleAssistParent);
		for (int i = 0; i < m_teamHeroParent.childCount; i++)
		{
			NewBossChallengeTeamMemeberItemUIController newBossChallengeTeamMemeberItemUIController = GameObjectUtility.AddControllerToGameObject<NewBossChallengeTeamMemeberItemUIController>(m_teamHeroParent.GetChild(i).gameObject);
			newBossChallengeTeamMemeberItemUIController.EventOnHeroDetailClick = OnLevelTeamHeroDetailClick;
			newBossChallengeTeamMemeberItemUIController.EventOnHeroClick = OnLevelTeamHeroClick;
			m_teamMemberCtrlLst.Add(newBossChallengeTeamMemeberItemUIController);
		}
		GameObjectUtility.AddControllerToGameObject<NewBossChallengeTeamLevelItemUIController>(m_teamItem.gameObject);
		m_teamPool.CreatePools();
		m_teamPool.EventOnPoolObjectCreated += OnTeamItemPoolObjectCreated;
		GameObjectUtility.AddControllerToGameObject<NewBossChallengeTeamHeroItemUIController>(m_heroItem.gameObject);
		m_heroPool.CreatePools();
		m_heroPool.EventOnPoolObjectCreated += OnHeroItemPoolObjectCreated;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BossChallengeExtFormationMax);
		m_temAssistUints = new List<CharAssistUint>(configDataConfigableConstInt);
		m_temAssistUints2 = new List<CharAssistUint>(configDataConfigableConstInt);
		for (int j = 0; j < configDataConfigableConstInt; j++)
		{
			m_temAssistUints.Add(new CharAssistUint());
		}
		SetButtonClickListener("m_filterBtn", OnFilterBtnClick);
		SetButtonClickListener("m_sortTypeBtn", OnSortTypeButtonClick);
		SetButtonClickListener("m_sortBtn", OnSortDireButtonClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close"));
	}

	public void UpdateView(bool p1, BossChallengeExEntryInfo p2, int p3)
	{
		if (p1)
		{
			m_selectLevelId = p3;
			m_selectCharId = 0;
		}
		m_challengeEntryInfo = p2;
		m_cfg = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(m_challengeEntryInfo.Id);
		UpdateLevelTeamList(p1, p3);
		UpdateLevelHeroList(p1);
		UpdateLevelTeamMember(p3);
	}

	public void TryUpdateHeroDetail(int p1, bool p2 = false)
	{
		if (p2 && !(null == m_peakDetailUICtrl) && m_peakDetailUICtrl.gameObject.activeInHierarchy)
		{
			UpdateHeroDetailPanel(p1);
			HeroDetailCtrl.m_rootStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		}
	}

	private void UpdateLevelTeamList(bool p1, int p2)
	{
		int count = m_cfg.LevelList.Count;
		if (count >= 1)
		{
			int num = 0;
			if (p1)
			{
				num = (m_cfg.LevelList.Contains(p2) ? m_cfg.LevelList.IndexOf(p2) : 0);
				m_teamScroll.ClearCells();
			}
			else
			{
				num = m_teamScroll.totalCount - m_teamScroll.StartItemIndex;
			}
			float verticalNormalizedPosition = (p1 ? 0f : m_teamScroll.verticalNormalizedPosition);
			m_teamScroll.totalCount = m_challengeEntryInfo.LevelInfos.Count;
			num = Mathf.Clamp(num, 0, count - 1);
			m_teamScroll.RefillCells(num, p1);
			for (int i = 0; i < 3; i++)
			{
				m_teamScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
	}

	private void UpdateLevelHeroList(bool p1)
	{
		if (p1)
		{
			m_heroList.Clear();
			foreach (IStaticActor item in CustomizedCharacterUIUtility.GetStaticActorsPreview(CharDetailType))
			{
				StaticActor staticActor = item as StaticActor;
				if (m_heroFiltrateInfo.FiltrateChar(staticActor._0024IJC()))
				{
					m_heroList.Add(staticActor);
				}
			}
			CharacterUtil.HeroSort(m_heroList, m_currentSortType);
			if (m_currentSortDirType == 1)
			{
				m_heroList.Reverse();
			}
		}
		m_levelButtonText.text = CharacterUtil.GetSortTypeName(m_currentSortType);
		m_sortStateCtrl.SetToUIStateExtra((m_currentSortDirType == 0) ? "Down" : "Up");
		int p2 = ((!p1) ? m_heroScroll.StartItemIndex : 0);
		float verticalNormalizedPosition = m_heroScroll.verticalNormalizedPosition;
		m_heroScroll.totalCount = m_heroList.Count;
		m_heroScroll.RefillCells(p2, p1);
		if (!p1)
		{
			m_heroScroll.verticalNormalizedPosition = verticalNormalizedPosition;
		}
	}

	private void UpdateLevelTeamMember(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		m_curDifficultyTxt.SetTextSafely(configDataBossChallengeExLevelInfo.LevelDifficulty.ToString());
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024jlD(p1);
		int num = enumerable?.Count() ?? 0;
		foreach (CharAssistUint temAssistUint in m_temAssistUints)
		{
			temAssistUint.m_charId = 0;
		}
		m_assistActiveIdList.Clear();
		m_assistInActiveIdList.Clear();
		for (int i = 0; i < num; i++)
		{
			StaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(CharDetailType, enumerable.ElementAt(i)) as StaticActor;
			m_temAssistUints.get_Item(i).m_charId = staticActor._0024IJC();
		}
		for (int j = 0; j < m_teamMemberCtrlLst.Count; j++)
		{
			NewBossChallengeTeamMemeberItemUIController newBossChallengeTeamMemeberItemUIController = m_teamMemberCtrlLst.get_Item(j);
			StaticActor staticActor2 = ((j >= num) ? null : (CustomizedCharacterUIUtility.GetStaticActor(CharDetailType, enumerable.ElementAt(j)) as StaticActor));
			newBossChallengeTeamMemeberItemUIController.UpdateView(staticActor2);
			if (staticActor2 != null && staticActor2._0024uKC())
			{
				m_temAssistUints2.Clear();
				m_temAssistUints2.AddRange(m_temAssistUints);
				int battleAssistId = FormationHelper.GetBattleAssistId(staticActor2);
				if (BattleAssistHelper._0024dEb(battleAssistId, m_temAssistUints2, out var _))
				{
					m_assistActiveIdList.Add(battleAssistId);
				}
				else
				{
					m_assistInActiveIdList.Add(battleAssistId);
				}
			}
		}
		bool p4;
		for (int k = 0; k < m_assistActiveIdList.Count; k++)
		{
			int p3 = m_assistActiveIdList.get_Item(k);
			GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController = m_battleAssistPool.Refresh(k, out p4);
			if (p4)
			{
				guildBuildTeamBattleAssistItemUIController.EventOnButtonClick = OnBattleAssistItemClick;
			}
			guildBuildTeamBattleAssistItemUIController.UpdateInfo(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p3));
		}
		for (int l = 0; l < m_assistInActiveIdList.Count; l++)
		{
			int p5 = m_assistInActiveIdList.get_Item(l);
			GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController2 = m_battleAssistPool.Refresh(l + m_assistActiveIdList.Count, out p4);
			if (p4)
			{
				guildBuildTeamBattleAssistItemUIController2.EventOnButtonClick = OnBattleAssistItemClick;
			}
			guildBuildTeamBattleAssistItemUIController2.UpdateGrayInfo(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p5));
		}
		m_battleAssistPool.DeactiveFrom(m_assistActiveIdList.Count + m_assistInActiveIdList.Count);
	}

	private void OnLevelTeamHeroClick(StaticActor p1)
	{
		if (p1 != null && EventOnHeroClick != null)
		{
			EventOnHeroClick(p1._0024IJC());
		}
	}

	private void OnLevelTeamHeroDetailClick(StaticActor p1)
	{
		if (p1 != null && EventOnHeroDetailClick != null)
		{
			EventOnHeroDetailClick(p1._0024IJC());
		}
	}

	private void UpdateHeroDetailPanel(int p1)
	{
		List<int> p2 = null;
		if (GodDemonUIUtil.IsGodDemon(p1))
		{
			p2 = GameStaticVar.gamePlayer._0024jlD(m_selectLevelId).ToList();
		}
		HeroDetailCtrl.RefreshView(p1, p2: false, CharDetailType, p2, p5: true);
	}

	private void OnHeroDetailsCloseBtnClick(UIControllerBase p1)
	{
		HeroDetailCtrl.m_rootStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnTeamItemPoolObjectCreated(string p1, GameObject p2)
	{
		NewBossChallengeTeamLevelItemUIController component = p2.GetComponent<NewBossChallengeTeamLevelItemUIController>();
		component.Init(component);
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnTeamItemClick));
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnTeamItemFill));
	}

	private void OnTeamItemClick(UIControllerBase p1)
	{
		NewBossChallengeTeamLevelItemUIController newBossChallengeTeamLevelItemUIController = p1 as NewBossChallengeTeamLevelItemUIController;
		if (m_selectLevelId != newBossChallengeTeamLevelItemUIController.LevelId)
		{
			m_selectLevelId = newBossChallengeTeamLevelItemUIController.LevelId;
			if (EventonLevelItemClick != null)
			{
				EventonLevelItemClick(m_selectLevelId);
			}
			for (int i = 0; i < m_teamScroll.content.childCount; i++)
			{
				m_teamScroll.content.GetChild(i).GetComponent<NewBossChallengeTeamLevelItemUIController>().UpdateSelect(m_selectLevelId);
			}
			UpdateLevelTeamMember(m_selectLevelId);
		}
	}

	private void OnTeamItemFill(UIControllerBase p1)
	{
		NewBossChallengeTeamLevelItemUIController newBossChallengeTeamLevelItemUIController = p1 as NewBossChallengeTeamLevelItemUIController;
		int count = m_cfg.LevelList.Count;
		if (newBossChallengeTeamLevelItemUIController.ItemIndex < count)
		{
			int num = m_cfg.LevelList.get_Item(count - 1 - newBossChallengeTeamLevelItemUIController.ItemIndex);
			IEnumerable<int> source = GameStaticVar.gamePlayer._0024jlD(num);
			BossChallengeExLevelInfo p2 = (m_challengeEntryInfo.LevelInfos.ContainsKey(num) ? m_challengeEntryInfo.LevelInfos.get_Item(num) : null);
			IStaticActor staticActor = ((source.Count() <= 0) ? null : CustomizedCharacterUIUtility.GetStaticActorPreview(CharDetailType, source.ElementAt(0)));
			newBossChallengeTeamLevelItemUIController.UpdateView(num, p2, staticActor as StaticActor);
			newBossChallengeTeamLevelItemUIController.UpdateSelect(m_selectLevelId);
		}
	}

	private void OnHeroItemPoolObjectCreated(string p1, GameObject p2)
	{
		NewBossChallengeTeamHeroItemUIController component = p2.GetComponent<NewBossChallengeTeamHeroItemUIController>();
		component.Init(component);
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnHeroClick));
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnHeroFill));
	}

	private void OnHeroClick(UIControllerBase p1)
	{
		NewBossChallengeTeamHeroItemUIController newBossChallengeTeamHeroItemUIController = p1 as NewBossChallengeTeamHeroItemUIController;
		if (EventOnHeroClick != null)
		{
			EventOnHeroClick(newBossChallengeTeamHeroItemUIController.Actor._0024IJC());
		}
	}

	private void OnHeroFill(UIControllerBase p1)
	{
		NewBossChallengeTeamHeroItemUIController newBossChallengeTeamHeroItemUIController = p1 as NewBossChallengeTeamHeroItemUIController;
		if (newBossChallengeTeamHeroItemUIController.ItemIndex < m_heroList.Count)
		{
			StaticActor staticActor = m_heroList.get_Item(newBossChallengeTeamHeroItemUIController.ItemIndex);
			newBossChallengeTeamHeroItemUIController.UpdateView(staticActor, GetHeroBelongLevelInfo(staticActor._0024IJC()));
			newBossChallengeTeamHeroItemUIController.UpdateSelect(m_selectCharId);
		}
	}

	private void OnBattleAssistItemClick(GuildBuildTeamBattleAssistItemUIController p1)
	{
		if (null == m_assistDetailUICtrl)
		{
			GameObject p2 = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleAssistDetailUIPrefab.prefab"), m_battleAssistDummy);
			m_assistDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(p2);
			m_assistDetailUICtrl.AddPointDescComponent();
		}
		IEnumerable<int> source = GameStaticVar.gamePlayer._0024jlD(m_selectLevelId);
		m_assistDetailUICtrl.UpdateInfo(p1.m_assistInfo.ID, p2: false, source.ToList());
	}

	private void OnGodDemonSlotClick(int p1, int p2)
	{
		if (EventOnGodDemonSlotClick != null)
		{
			EventOnGodDemonSlotClick(p1, p2);
		}
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
		CharFiltrateInfo filtrateInfo = new CharFiltrateInfo();
		filtrateInfo.Copy(m_heroFiltrateInfo);
		CharacterFiltrateUITask.StartUITask(null, filtrateInfo, m_filtrateTypeList, () =>
		{
			IEnumerable<IStaticActor> staticActorsPreview = CustomizedCharacterUIUtility.GetStaticActorsPreview(CharDetailType);
			bool flag = false;
			foreach (IStaticActor item in staticActorsPreview)
			{
				StaticActor staticActor = item as StaticActor;
				if (filtrateInfo.FiltrateChar(staticActor._0024IJC()))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterFiltrateFailTip);
			}
			else
			{
				m_heroFiltrateInfo.Copy(filtrateInfo);
				UpdateLevelHeroList(p1: true);
			}
		});
	}

	private void OnSortTypeButtonClick(UIControllerBase p1)
	{
		m_currentSortType = (CharacterSortType)((int)(m_currentSortType + 1) % 6);
		UpdateLevelHeroList(p1: true);
	}

	private void OnSortDireButtonClick(UIControllerBase p1)
	{
		m_currentSortDirType = ((m_currentSortDirType == 0) ? 1 : 0);
		UpdateLevelHeroList(p1: true);
	}

	private BossChallengeExLevelInfo GetHeroBelongLevelInfo(int p1)
	{
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in m_challengeEntryInfo.LevelInfos)
		{
			IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024jlD(levelInfo.Key);
			if (enumerable != null && enumerable.Contains(p1))
			{
				return levelInfo.Value;
			}
		}
		return null;
	}
}
