using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionTeamUIController : UIControllerBase
{
	private ConfigDataOldRegionCopyInfo m_singleCopyInfo;

	private ConfigDataOldRegionLevelInfo m_curOldLevelInfo;

	private GameObjectPool<CommonItemIconUIController> m_itemListPool = new GameObjectPool<CommonItemIconUIController>();

	private GameObjectPoolIns m_itemdotIns = new GameObjectPoolIns();

	private List<OldRegionTeamRecCharUIController> m_listRecommandCharLst = new List<OldRegionTeamRecCharUIController>();

	private int m_curMonsterIndex;

	private CommonSkillDescUIControllder m_skillDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./DownButtonGroup/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_groupButton;

	[AutoBind("./DownButtonGroup/EnergyCostGroup/CostValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costValueText;

	[AutoBind("./SecretStoryButton ", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_secretStoryButton;

	[AutoBind("./LeftRoot/BossInfoGroup/TitleGroup/BossNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNameText;

	[AutoBind("./LeftRoot/BossInfoGroup/TitleGroup/LevelInfo/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/SkillIconButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconButtonGroup;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/ArrowButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_arrowButtonGroup;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/ArrowButtonGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftButton;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/ArrowButtonGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightButton;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/PartText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_partText;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/SkillIconButtonGroup/Button1/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentSkillIconImage;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/SkillIconButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button1;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/SkillIconButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button2;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/SkillIconButtonGroup/Button3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button3;

	[AutoBind("./LeftRoot/BossInfoGroup/SkillGroup/SkillIconButtonGroup/Button4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button4;

	[AutoBind("./LeftRoot/BossInfoGroup/FeaturesGroup/Scroll View/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_featureText;

	[AutoBind("./LeftRoot/BossInfoGroup/RecommendHeroGroup/HeroIconGroup/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hero1;

	[AutoBind("./LeftRoot/BossInfoGroup/RecommendHeroGroup/HeroIconGroup/Hero2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hero2;

	[AutoBind("./LeftRoot/BossInfoGroup/RecommendHeroGroup/HeroIconGroup/Hero3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hero3;

	[AutoBind("./LeftRoot/BossInfoGroup/ItemGroup/GetItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getItemScrollView;

	[AutoBind("./LeftRoot/BossInfoGroup/ItemGroup/GetItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./LeftRoot/BossInfoGroup/ItemGroup/GetItemScrollView/Viewport/Content/Dot1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dot1;

	[AutoBind("./SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescDummy;

	[AutoBind("./TeamingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_teamingButton;

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sweepButtonStateCtrl;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private ConfigDataCharacterInfo CurMonsterInfo
	{
		get
		{
			if (m_curOldLevelInfo == null || m_curOldLevelInfo.m_showMonsterfos.Count == 0)
			{
				return null;
			}
			if (m_curMonsterIndex > m_curOldLevelInfo.m_showMonsterfos.Count)
			{
				return null;
			}
			return m_curOldLevelInfo.m_showMonsterfos.get_Item(m_curMonsterIndex);
		}
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataOldRegionCopyInfo p1, ConfigDataOldRegionLevelInfo p2, bool p3)
	{
		m_singleCopyInfo = p1;
		m_curOldLevelInfo = p2;
		if (m_curOldLevelInfo.m_showMonsterfos.Count != 0)
		{
			m_curMonsterIndex = 0;
		}
		RefreshView(p3);
	}

	public void RefreshView(bool p1)
	{
		if (CurMonsterInfo == null)
		{
			Debug.LogError("in OldRegionTeamUIController, CurMonsterInfo is null !");
			return;
		}
		UpdateLeft();
		UpdateTeamGroup();
		ShowDropReward();
		UpdateRecommanChar();
		UpdateSweep(p1);
	}

	public void SetSweepBtnActive(bool p1, bool p2)
	{
		if (p2)
		{
			m_sweepButtonStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, (bool flag) =>
			{
				m_sweepButton.SetActiveSafely(p1);
			});
		}
		else
		{
			m_sweepButton.SetActiveSafely(p1);
		}
	}

	public bool UpdateSweep(bool p1)
	{
		bool flag = CanShowSweep();
		if (flag)
		{
			SetSweepBtnActive(p1: true, p1);
			return flag;
		}
		SetSweepBtnActive(p1: false, p2: false);
		return flag;
	}

	public bool CanShowSweep()
	{
		if (m_curOldLevelInfo == null)
		{
			return false;
		}
		int iD = m_curOldLevelInfo.ID;
		bool flag = m_playerContext.GamePlayer._0024Szd(iD, out var _, out var p2);
		Debug.Log($"[OldRegionTeamUICtrl] CanShowSweep {flag}, {p2}");
		return flag;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemListPool.Setup(asset, m_content);
		m_itemdotIns.Setup(m_dot1, m_content);
		m_dot1.SetActiveSafely(p2: false);
		m_leftButton.onClick.AddListener(OnLeftBtnCb);
		m_rightButton.onClick.AddListener(OnRightBtnCb);
		m_secretStoryButton.SetActiveSafely(p2: false);
		GameObject[] array = new GameObject[3] { m_hero1, m_hero2, m_hero3 };
		for (int i = 0; i < array.Length; i++)
		{
			OldRegionTeamRecCharUIController item = GameObjectUtility.AddControllerToGameObject<OldRegionTeamRecCharUIController>(array[i]);
			m_listRecommandCharLst.Add(item);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
		gameObject.transform.SetParent(m_skillDescDummy.transform, worldPositionStays: false);
		m_skillDescCtrl.SetNeedExcuteEvent(p1: false);
		m_skillDescCtrl.SetActiveSafely(p2: false);
	}

	private void UpdateLeft()
	{
		m_bossNameText.text = ConfigDataUtils._0024Shb(m_curOldLevelInfo.NameStrKey);
		m_levelText.text = m_curOldLevelInfo.MonsterLevel.ToString();
		m_partText.text = ConfigDataUtils._0024Shb(CurMonsterInfo.NameStrKey);
		int num = ((CurMonsterInfo.StarSkillIdList.Count > 0) ? CurMonsterInfo.StarSkillIdList.get_Item(0) : 0);
		m_featureText.text = ConfigDataUtils._0024Shb(m_curOldLevelInfo.AttributeDescStrKey);
		if (num != 0)
		{
			UpdateSkillIcon(m_button1, num, SkillTypeEnum.PassiveSkill);
		}
		Button[] array = new Button[3] { m_button2, m_button3, m_button4 };
		int num2 = 3;
		int num3 = 0;
		foreach (int initSkillId in CurMonsterInfo.InitSkillIdList)
		{
			if (num3 >= num2)
			{
				break;
			}
			UpdateSkillIcon(array[num3], initSkillId, SkillTypeEnum.PositiveSkill);
			num3++;
		}
		foreach (int initPassiveSkillId in CurMonsterInfo.InitPassiveSkillIdList)
		{
			if (num3 >= num2)
			{
				break;
			}
			UpdateSkillIcon(array[num3], initPassiveSkillId, SkillTypeEnum.PassiveSkill);
			num3++;
		}
		if (num3 < 3)
		{
			for (int i = num3; i < 3; i++)
			{
				UpdateSkillIcon(array[i], 0, SkillTypeEnum.PassiveSkill);
			}
		}
		if (m_curOldLevelInfo.m_showMonsterfos.Count == 1)
		{
			m_arrowButtonGroup.SetActiveSafely(p2: false);
			m_partText.SetActiveSafely(p2: false);
		}
		else
		{
			m_arrowButtonGroup.SetActiveSafely(p2: true);
			m_partText.SetActiveSafely(p2: true);
		}
	}

	private void UpdateSkillIcon(Button p1, int p2, SkillTypeEnum p3)
	{
		if (p2 != 0)
		{
			p1.SetActiveSafely(p2: true);
			Transform transform = p1.transform.Find("SkillIconImage");
			if (transform != null && (bool)transform.GetComponent<Image>())
			{
				SkillUIInfo skillUIInfo = new SkillUIInfo(p2, p3);
				transform.GetComponent<Image>().sprite = AssetUtility.GetSprite(skillUIInfo.m_icon);
			}
			p1.onClick.RemoveAllListeners();
			p1.onClick.AddListener(() =>
			{
				OnSkillItemClick(p2, p3);
			});
		}
		else
		{
			p1.SetActiveSafely(p2: false);
		}
	}

	private void UpdateTeamGroup()
	{
		bool flag = m_playerContext.GamePlayer._0024Pbe(m_curOldLevelInfo.ID);
		m_costValueText.text = (flag ? m_curOldLevelInfo.EnergySuccess.ToString() : m_curOldLevelInfo.FirstEnergySuccess.ToString());
	}

	private void ShowDropReward()
	{
		m_itemListPool.Deactive();
		m_itemdotIns.Deactive();
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024Pbe(m_curOldLevelInfo.ID) ? m_curOldLevelInfo.DropId : m_curOldLevelInfo.FirstRewardDropId, out var p);
		for (int i = 0; i < p.Count; i++)
		{
			bool p2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemListPool.Allocate(out p2);
			commonItemIconUIController.SetItemInfo(p.get_Item(i), p.get_Item(i).m_count > 0);
			commonItemIconUIController.RegisterDefaultItemClick();
			m_itemdotIns.Allocate(out p2);
		}
	}

	private void UpdateRecommanChar()
	{
		List<ConfigDataCharacterInfo> recommandCharInfos = m_curOldLevelInfo.m_recommandCharInfos;
		for (int i = 0; i < m_listRecommandCharLst.Count; i++)
		{
			OldRegionTeamRecCharUIController oldRegionTeamRecCharUIController = m_listRecommandCharLst.get_Item(i);
			if (i < recommandCharInfos.Count)
			{
				oldRegionTeamRecCharUIController.SetActiveSafely(p2: true);
				oldRegionTeamRecCharUIController.UpdateCharInfo(recommandCharInfos.get_Item(i));
			}
			else
			{
				oldRegionTeamRecCharUIController.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnSkillItemClick(int p1, SkillTypeEnum p2)
	{
		if (p1 > 0)
		{
			m_skillDescCtrl.ShowSkillDesc(p1, p2);
		}
	}

	private void OnLeftBtnCb()
	{
		if (m_curMonsterIndex > 0)
		{
			m_curMonsterIndex--;
			RefreshView(p1: false);
		}
	}

	private void OnRightBtnCb()
	{
		if (m_curMonsterIndex < m_curOldLevelInfo.m_showMonsterfos.Count - 1)
		{
			m_curMonsterIndex++;
			RefreshView(p1: false);
		}
	}
}
