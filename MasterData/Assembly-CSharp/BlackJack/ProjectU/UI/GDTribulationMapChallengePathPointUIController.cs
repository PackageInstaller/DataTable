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

	public override void Init(int _1, JianghuStoryMapPathPointParam _1, GameObject _1, Vector3 _1)
	{
		base.Init(_1, _1, _1, _1);
		Transform transform = _1.transform.Find("BossImage");
		if (transform != null)
		{
			transform.transform.Find("RedMark").SetActiveSafely(_1: false);
		}
	}

	public void InitChallengeDescPanel(GameObject _1)
	{
		m_panelCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationChallengeDescPanelUIController>(_1);
		m_panelCtrl.EventOnButtonClick -= OnDescPanelButtonClick;
		m_panelCtrl.EventOnButtonClick += OnDescPanelButtonClick;
	}

	protected override void UpdatePathPointState()
	{
		base.UpdatePathPointState();
		if (!IsUnlock)
		{
			m_signStateCtrl.SetToUIStateExtra("None");
			m_panelCtrl.ShowOrHidePanel(false, true);
			return;
		}
		bool isDescPanelShow = IsDescPanelShow;
		m_panelCtrl.ShowOrHidePanel(isDescPanelShow, _1: false);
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
