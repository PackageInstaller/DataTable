using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapBossPathPointType2UIController : GDTribulationMapPathPointUIController
{
	private GameObject m_bossImageRedPoint;

	protected new virtual bool IsUnlock
	{
		get
		{
			if (GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, ConfigId))
			{
				return GDTribulationMainUtil.IsLevelUnlock(m_entryId, ConfigId);
			}
			return false;
		}
	}

	public override void Init(int p1, JianghuStoryMapPathPointParam p2, GameObject p3, Vector3 p4)
	{
		base.Init(p1, p2, p3, p4);
		if (p3 != null)
		{
			Transform transform = p3.transform.Find("BossImage");
			if (transform != null)
			{
				Button orAddComponent = transform.gameObject.GetOrAddComponent<Button>();
				orAddComponent.onClick.RemoveListener(OnButtonClick);
				orAddComponent.onClick.AddListener(OnButtonClick);
				m_bossImageRedPoint = transform.transform.Find("RedMark").gameObject;
			}
		}
	}

	protected override void UpdatePathPointState()
	{
		base.UpdatePathPointState();
		if (IsUnlock)
		{
			m_signStateCtrl.SetToUIStateExtra("Boss");
			m_bossImageRedPoint.SetActiveSafely(GDTribulationMainUtil.UpdateBossChallengeRedPoint(m_entryId));
		}
	}
}
