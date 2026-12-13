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
				GameObject gameObject = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_peakArenaHeroDetailsResPath), transform);
				m_peakDetailUICtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsUIController>(gameObject);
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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close"));
	}

	public void UpdateView(bool _1, BossChallengeExEntryInfo _1, int _1)
	{
		if (_1)
		{
			m_selectLevelId = _1;
			m_selectCharId = 0;
		}
		m_challengeEntryInfo = _1;
		m_cfg = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(m_challengeEntryInfo.Id);
		UpdateLevelTeamList(_1, _1);
		UpdateLevelHeroList(_1);
		UpdateLevelTeamMember(_1);
	}

	public void TryUpdateHeroDetail(int _1, bool _1 = false)
	{
		if (_1 && !(null == m_peakDetailUICtrl) && m_peakDetailUICtrl.gameObject.activeInHierarchy)
		{
			UpdateHeroDetailPanel(_1);
			HeroDetailCtrl.m_rootStateCtrl.SetToUIStateExtra("Show", false, false);
		}
	}

	private void UpdateLevelTeamList(bool _1, int _1)
	{
		int count = m_cfg.LevelList.Count;
		if (count >= 1)
		{
			int num = 0;
			if (_1)
			{
				num = (m_cfg.LevelList.Contains(_1) ? m_cfg.LevelList.IndexOf(_1) : 0);
				m_teamScroll.ClearCells();
			}
			else
			{
				num = m_teamScroll.totalCount - m_teamScroll.StartItemIndex;
			}
			float verticalNormalizedPosition = (_1 ? 0f : m_teamScroll.verticalNormalizedPosition);
			m_teamScroll.totalCount = m_challengeEntryInfo.LevelInfos.Count;
			num = Mathf.Clamp(num, 0, count - 1);
			m_teamScroll.RefillCells(num, _1);
			for (int i = 0; i < 3; i++)
			{
				m_teamScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
	}

	private void UpdateLevelHeroList(bool _1)
	{
		if (_1)
		{
			m_heroList.Clear();
			foreach (IStaticActor item in CustomizedCharacterUIUtility.GetStaticActorsPreview(CharDetailType))
			{
				StaticActor staticActor = item as StaticActor;
				if (m_heroFiltrateInfo.FiltrateChar(staticActor._0024MIC()))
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
		int num = ((!_1) ? m_heroScroll.StartItemIndex : 0);
		float verticalNormalizedPosition = m_heroScroll.verticalNormalizedPosition;
		m_heroScroll.totalCount = m_heroList.Count;
		m_heroScroll.RefillCells(num, _1);
		if (!_1)
		{
			m_heroScroll.verticalNormalizedPosition = verticalNormalizedPosition;
		}
	}

	private void UpdateLevelTeamMember(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		m_curDifficultyTxt.SetTextSafely(configDataBossChallengeExLevelInfo.LevelDifficulty.ToString());
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024hkD(_1);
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
			m_temAssistUints.get_Item(i).m_charId = staticActor._0024MIC();
		}
		for (int j = 0; j < m_teamMemberCtrlLst.Count; j++)
		{
			NewBossChallengeTeamMemeberItemUIController newBossChallengeTeamMemeberItemUIController = m_teamMemberCtrlLst.get_Item(j);
			StaticActor staticActor2 = ((j >= num) ? null : (CustomizedCharacterUIUtility.GetStaticActor(CharDetailType, enumerable.ElementAt(j)) as StaticActor));
			newBossChallengeTeamMemeberItemUIController.UpdateView(staticActor2);
			if (staticActor2 != null && staticActor2._0024WJC())
			{
				m_temAssistUints2.Clear();
				m_temAssistUints2.AddRange(m_temAssistUints);
				int battleAssistId = FormationHelper.GetBattleAssistId(staticActor2);
				if (BattleAssistHelper._0024XDb(battleAssistId, m_temAssistUints2, out var _))
				{
					m_assistActiveIdList.Add(battleAssistId);
				}
				else
				{
					m_assistInActiveIdList.Add(battleAssistId);
				}
			}
		}
		bool _3;
		for (int k = 0; k < m_assistActiveIdList.Count; k++)
		{
			int num2 = m_assistActiveIdList.get_Item(k);
			GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController = m_battleAssistPool.Refresh(k, out _3);
			if (_3)
			{
				guildBuildTeamBattleAssistItemUIController.EventOnButtonClick = OnBattleAssistItemClick;
			}
			guildBuildTeamBattleAssistItemUIController.UpdateInfo(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num2));
		}
		for (int l = 0; l < m_assistInActiveIdList.Count; l++)
		{
			int num3 = m_assistInActiveIdList.get_Item(l);
			GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController2 = m_battleAssistPool.Refresh(l + m_assistActiveIdList.Count, out _3);
			if (_3)
			{
				guildBuildTeamBattleAssistItemUIController2.EventOnButtonClick = OnBattleAssistItemClick;
			}
			guildBuildTeamBattleAssistItemUIController2.UpdateGrayInfo(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num3));
		}
		m_battleAssistPool.DeactiveFrom(m_assistActiveIdList.Count + m_assistInActiveIdList.Count);
	}

	private void OnLevelTeamHeroClick(StaticActor _1)
	{
		if (_1 != null && EventOnHeroClick != null)
		{
			EventOnHeroClick(_1._0024MIC());
		}
	}

	private void OnLevelTeamHeroDetailClick(StaticActor _1)
	{
		if (_1 != null && EventOnHeroDetailClick != null)
		{
			EventOnHeroDetailClick(_1._0024MIC());
		}
	}

	private void UpdateHeroDetailPanel(int _1)
	{
		List<int> list = null;
		if (GodDemonUIUtil.IsGodDemon(_1))
		{
			list = GameStaticVar.gamePlayer._0024hkD(m_selectLevelId).ToList();
		}
		HeroDetailCtrl.RefreshView(_1, _1: false, CharDetailType, list, _1: true);
	}

	private void OnHeroDetailsCloseBtnClick(UIControllerBase _1)
	{
		HeroDetailCtrl.m_rootStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnTeamItemPoolObjectCreated(string _1, GameObject _1)
	{
		NewBossChallengeTeamLevelItemUIController component = _1.GetComponent<NewBossChallengeTeamLevelItemUIController>();
		component.Init(component);
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnTeamItemClick));
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnTeamItemFill));
	}

	private void OnTeamItemClick(UIControllerBase _1)
	{
		NewBossChallengeTeamLevelItemUIController newBossChallengeTeamLevelItemUIController = _1 as NewBossChallengeTeamLevelItemUIController;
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

	private void OnTeamItemFill(UIControllerBase _1)
	{
		NewBossChallengeTeamLevelItemUIController newBossChallengeTeamLevelItemUIController = _1 as NewBossChallengeTeamLevelItemUIController;
		int count = m_cfg.LevelList.Count;
		if (newBossChallengeTeamLevelItemUIController.ItemIndex < count)
		{
			int num = m_cfg.LevelList.get_Item(count - 1 - newBossChallengeTeamLevelItemUIController.ItemIndex);
			IEnumerable<int> source = GameStaticVar.gamePlayer._0024hkD(num);
			BossChallengeExLevelInfo bossChallengeExLevelInfo = (m_challengeEntryInfo.LevelInfos.ContainsKey(num) ? m_challengeEntryInfo.LevelInfos.get_Item(num) : null);
			IStaticActor staticActor = ((source.Count() <= 0) ? null : CustomizedCharacterUIUtility.GetStaticActorPreview(CharDetailType, source.ElementAt(0)));
			newBossChallengeTeamLevelItemUIController.UpdateView(num, bossChallengeExLevelInfo, staticActor as StaticActor);
			newBossChallengeTeamLevelItemUIController.UpdateSelect(m_selectLevelId);
		}
	}

	private void OnHeroItemPoolObjectCreated(string _1, GameObject _1)
	{
		NewBossChallengeTeamHeroItemUIController component = _1.GetComponent<NewBossChallengeTeamHeroItemUIController>();
		component.Init(component);
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnHeroClick));
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnHeroFill));
	}

	private void OnHeroClick(UIControllerBase _1)
	{
		NewBossChallengeTeamHeroItemUIController newBossChallengeTeamHeroItemUIController = _1 as NewBossChallengeTeamHeroItemUIController;
		if (EventOnHeroClick != null)
		{
			EventOnHeroClick(newBossChallengeTeamHeroItemUIController.Actor._0024MIC());
		}
	}

	private void OnHeroFill(UIControllerBase _1)
	{
		NewBossChallengeTeamHeroItemUIController newBossChallengeTeamHeroItemUIController = _1 as NewBossChallengeTeamHeroItemUIController;
		if (newBossChallengeTeamHeroItemUIController.ItemIndex < m_heroList.Count)
		{
			StaticActor staticActor = m_heroList.get_Item(newBossChallengeTeamHeroItemUIController.ItemIndex);
			newBossChallengeTeamHeroItemUIController.UpdateView(staticActor, GetHeroBelongLevelInfo(staticActor._0024MIC()));
			newBossChallengeTeamHeroItemUIController.UpdateSelect(m_selectCharId);
		}
	}

	private void OnBattleAssistItemClick(GuildBuildTeamBattleAssistItemUIController _1)
	{
		if (null == m_assistDetailUICtrl)
		{
			GameObject gameObject = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleAssistDetailUIPrefab.prefab"), m_battleAssistDummy);
			m_assistDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(gameObject);
			m_assistDetailUICtrl.AddPointDescComponent();
		}
		IEnumerable<int> source = GameStaticVar.gamePlayer._0024hkD(m_selectLevelId);
		m_assistDetailUICtrl.UpdateInfo(_1.m_assistInfo.ID, _1: false, source.ToList());
	}

	private void OnGodDemonSlotClick(int _1, int _1)
	{
		if (EventOnGodDemonSlotClick != null)
		{
			EventOnGodDemonSlotClick(_1, _1);
		}
	}

	private void OnFilterBtnClick(UIControllerBase _1)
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
				if (filtrateInfo.FiltrateChar(staticActor._0024MIC()))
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
				UpdateLevelHeroList(_1: true);
			}
		});
	}

	private void OnSortTypeButtonClick(UIControllerBase _1)
	{
		m_currentSortType = (CharacterSortType)((int)(m_currentSortType + 1) % 6);
		UpdateLevelHeroList(_1: true);
	}

	private void OnSortDireButtonClick(UIControllerBase _1)
	{
		m_currentSortDirType = ((m_currentSortDirType == 0) ? 1 : 0);
		UpdateLevelHeroList(_1: true);
	}

	private BossChallengeExLevelInfo GetHeroBelongLevelInfo(int _1)
	{
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in m_challengeEntryInfo.LevelInfos)
		{
			IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024hkD(levelInfo.Key);
			if (enumerable != null && enumerable.Contains(_1))
			{
				return levelInfo.Value;
			}
		}
		return null;
	}
}
