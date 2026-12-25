using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftMapItemController : RiftMapItemBaseController
{
	[AutoBind("./InfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./InfoGroup/ChestValutText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chestValutText;

	[AutoBind("./InfoGroup/ChestIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chestValueIcon;

	[AutoBind("./InfoGroup/AchValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achValueText;

	[AutoBind("./InfoGroup/AchIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_achValueIcon;

	[AutoBind("./InfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_infoGroup;

	[AutoBind("./InfoGroup/StageLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stageLevelText;

	public override void Initialize(ConfigDataRiftSectionInfo p1, int p2, RiftSectionBehavieInfo p3 = null)
	{
		base.Initialize(p1, p2, p3);
		m_type = 0;
		UpdateInfo();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void UpdateInfo()
	{
		gameObject.SetActiveSafely(p2: true);
		UpdateLevelTag();
		UpdatePanelState();
		ShowStarGroup(p1: false, 0);
		m_nameText.text = ConfigDataUtils._0024Shb(m_info.NameStrKey);
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		obj.GamePlayer._0024rXD(m_info.ID, out p);
		m_lockText.text = m_nameText.text;
		if (m_info.RiftLevelInfo != null)
		{
			m_stageLevelText.text = ConfigDataUtils._0024Shb(m_info.NameNumStrKey);
			RiftSectionBehavieType sectionBehavieType = m_info.SectionBehavieType;
			m_stageLevelText.SetActiveSafely(IsMainBattle(m_info));
			m_infoGroup.SetActiveSafely(IsMainBattle(m_info) || m_sectionBehavieInfo.m_isUnlock);
			m_nameText.SetActiveSafely(m_sectionBehavieInfo.m_isUnlock);
			if (sectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario)
			{
				if (m_sectionBehavieInfo.m_levelInfo != null)
				{
					ShowStarGroup(m_sectionBehavieInfo.m_isUnlock || m_sectionBehavieInfo.m_isCompleted, (int)m_sectionBehavieInfo.m_levelInfo.m_grade);
				}
				else
				{
					ShowStarGroup(m_sectionBehavieInfo.m_isUnlock, 0);
				}
			}
		}
		else
		{
			UIUtility.SetGameObjectChildrenActive(m_infoGroup, 0);
			m_nameText.SetActiveSafely(p2: true);
		}
	}

	private void ShowAchBg(bool p1)
	{
		m_achValueIcon.SetActiveSafely(p1);
		m_achValueText.SetActiveSafely(p1);
	}

	private void ShowBoxBg(bool p1)
	{
		m_chestValueIcon.SetActiveSafely(p1);
		m_chestValutText.SetActiveSafely(p1);
	}
}
