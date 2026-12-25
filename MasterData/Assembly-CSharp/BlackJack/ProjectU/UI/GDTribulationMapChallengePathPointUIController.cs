using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapChallengePathPointUIController : GDTribulationMapPathPointUIController
{
	private GDTribulationChallengeDescPanelUIController m_panelCtrl;

	private bool IsDescPanelShow
	{
		get
		{
			if (GDTribulationMainUtil.IsLevelPass(m_entryId, ConfigId))
			{
				return false;
			}
			foreach (int leveld in ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId).Levelds)
			{
				if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld).LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle && !GDTribulationMainUtil.IsLevelPass(m_entryId, leveld) && leveld < ConfigId)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected override bool IsBigPoint => true;

	public override void Init(int p1, JianghuStoryMapPathPointParam p2, GameObject p3, Vector3 p4)
	{
		base.Init(p1, p2, p3, p4);
		Transform transform = p3.transform.Find("BossImage");
		if (transform != null)
		{
			transform.transform.Find("RedMark").SetActiveSafely(p2: false);
		}
	}

	public void InitChallengeDescPanel(GameObject p1)
	{
		m_panelCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationChallengeDescPanelUIController>(p1);
		m_panelCtrl.EventOnButtonClick -= OnDescPanelButtonClick;
		m_panelCtrl.EventOnButtonClick += OnDescPanelButtonClick;
	}

	protected override void UpdatePathPointState()
	{
		base.UpdatePathPointState();
		if (!IsUnlock)
		{
			m_signStateCtrl.SetToUIStateExtra("None");
			m_panelCtrl.ShowOrHidePanel(p1: false, p2: true);
			return;
		}
		bool isDescPanelShow = IsDescPanelShow;
		m_panelCtrl.ShowOrHidePanel(isDescPanelShow, p2: false);
		if (isDescPanelShow)
		{
			m_panelCtrl.gameObject.transform.localPosition = gameObject.transform.localPosition;
			m_panelCtrl.UpdatePanel(m_entryId, ConfigId);
			m_panelCtrl.gameObject.transform.SetAsLastSibling();
			m_signStateCtrl.SetToUIStateExtra(IsPathPointPass() ? "BossFinish" : "Boss");
		}
		else
		{
			m_signStateCtrl.SetToUIStateExtra(IsPathPointPass() ? "BossFinish" : "Boss");
		}
	}

	private void OnDescPanelButtonClick()
	{
		OnButtonClick();
	}
}
