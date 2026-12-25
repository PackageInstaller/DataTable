using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftMapItemBaseController : RollScrollItem
{
	private bool m_isCenter;

	protected RiftSectionBehavieInfo m_msectionBehavieInfo;

	protected ConfigDataRiftSectionInfo m_info;

	protected int m_index;

	protected int m_type;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemUIState;

	[AutoBind("./TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelTagUIState;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./LockText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	[AutoBind("./ChapterFontGroup/Clear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearObj;

	public int MyType => m_type;

	public int Index => m_index;

	public ConfigDataRiftSectionInfo ConfSectionInfo => m_info;

	public RiftSectionBehavieInfo SectionBehavieInfo => m_sectionBehavieInfo;

	public bool SectionUnLock
	{
		get
		{
			if (m_sectionBehavieInfo == null)
			{
				return false;
			}
			return m_sectionBehavieInfo.m_isUnlock;
		}
	}

	protected RiftSectionBehavieInfo m_sectionBehavieInfo
	{
		get
		{
			if (m_msectionBehavieInfo == null)
			{
				return null;
			}
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_msectionBehavieInfo.m_sectionId);
			RiftChapterBehavieInfo p = projectUPlayerContext.GamePlayer._0024TAD(configDataRiftSectionInfo.ChapterInfo.ID);
			return RiftUtils.GetRiftSectionInfo(m_msectionBehavieInfo.m_sectionId, p);
		}
		set
		{
			m_msectionBehavieInfo = value;
		}
	}

	public event Action<RiftMapItemBaseController> EventOnItemClick;

	public event Action<RiftMapItemBaseController> EventOnItemSelect;

	public virtual void Initialize(ConfigDataRiftSectionInfo p1, int p2, RiftSectionBehavieInfo p3 = null)
	{
		m_info = p1;
		m_index = p2;
		m_sectionBehavieInfo = p3;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButton.onClick.AddListener(OnItemClick);
		gameObject.GetOrAddComponent<DragRollScrollView>();
	}

	protected void ShowDropItems(int p1)
	{
	}

	private void OnItemClick()
	{
		if (!IsInDrag() && EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	public void SetSelectActive(bool p1)
	{
	}

	public override void SetSelectState(bool p1)
	{
		if (m_isCenter != p1)
		{
			m_isCenter = p1;
			SetSelectActive(p1);
			if (p1 && EventOnItemSelect != null)
			{
				EventOnItemSelect(this);
			}
		}
	}

	protected void UpdateLevelTag()
	{
		RiftSectionBehavieType sectionBehavieType = m_info.SectionBehavieType;
		RiftSectionContentType sectionContentType = m_info.SectionContentType;
		if (!m_sectionBehavieInfo.m_isUnlock)
		{
			string p = (IsMainBattle(m_info) ? "None" : "EncounterGrey");
			m_levelTagUIState.SetToUIStateExtra(p, p2: true);
			return;
		}
		if (sectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Hide)
		{
			m_levelTagUIState.SetToUIStateExtra("Mystery", p2: true);
			return;
		}
		if (sectionContentType != RiftSectionContentType.RiftSectionContentType_Dialog)
		{
			switch (sectionBehavieType)
			{
			case RiftSectionBehavieType.RiftSectionBehavieType_Show:
				break;
			case RiftSectionBehavieType.RiftSectionBehavieType_Scenario:
				m_levelTagUIState.SetToUIStateExtra("None", p2: true);
				return;
			case RiftSectionBehavieType.RiftSectionBehavieType_Event:
				m_levelTagUIState.SetToUIStateExtra("Encounter", p2: true);
				return;
			default:
				return;
			}
		}
		m_levelTagUIState.SetToUIStateExtra("Story", p2: true);
	}

	protected void UpdatePanelState()
	{
		if (!m_sectionBehavieInfo.m_isUnlock)
		{
			m_itemUIState.SetToUIStateExtra("Lock", p2: true);
			if (m_sectionBehavieInfo.m_isCompleted)
			{
				m_clearObj.SetActiveSafely(p2: true);
			}
		}
		else if (!m_sectionBehavieInfo.m_isCompleted)
		{
			m_itemUIState.SetToUIStateExtra("New", p2: true);
		}
		else if (IsPrefectComplete())
		{
			m_itemUIState.SetToUIStateExtra("Good", p2: true);
		}
		else
		{
			m_itemUIState.SetToUIStateExtra("Clear", p2: true);
		}
	}

	protected void ShowStarGroup(bool p1, int p2)
	{
		if (!p1)
		{
			UIUtility.SetGameObjectChildrenActive(m_starGroup, 0);
			return;
		}
		int childCount = m_starGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = m_starGroup.transform.GetChild(i).gameObject;
			gameObject.SetActiveSafely(p2: true);
			CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
			if (i < p2)
			{
				component.SetToUIStateExtra("Normal");
			}
			else
			{
				component.SetToUIStateExtra("Grey");
			}
		}
	}

	private bool IsPrefectComplete()
	{
		if (m_info == null || m_info.RiftLevelInfo == null || m_info.RiftLevelInfo.BattleSceneInfo == null)
		{
			return false;
		}
		if (m_sectionBehavieInfo == null || m_sectionBehavieInfo.m_levelInfo == null || !m_sectionBehavieInfo.m_isCompleted)
		{
			return false;
		}
		RiftSectionBehavieType sectionBehavieType = m_info.SectionBehavieType;
		ConfigDataBattleSceneInfo battleSceneInfo = m_info.RiftLevelInfo.BattleSceneInfo;
		bool flag = RiftUtils.GetBattleShowAchNum(m_sectionBehavieInfo.m_achievements) == RiftUtils.GetBattleShowAchNum(battleSceneInfo.BattleAchievementIds);
		bool flag2 = m_sectionBehavieInfo.m_treasureBoxIds.Count == battleSceneInfo.BattleTreasureBoxIds.Count;
		bool flag3 = m_sectionBehavieInfo.m_levelInfo.m_grade == RiftSectionGradeType.RiftSectionGradeType_S;
		if (sectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario)
		{
			return flag & flag2 & flag3;
		}
		return false;
	}

	public bool IsMainBattle(ConfigDataRiftSectionInfo p1)
	{
		if (p1 != null && p1.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario)
		{
			return p1.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle;
		}
		return false;
	}
}
