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

	public override void Init(int _1, JianghuStoryMapPathPointParam _1, GameObject _1, Vector3 _1)
	{
		base.Init(_1, _1, _1, _1);
		if (_1 != null)
		{
			Transform transform = _1.transform.Find("BossImage");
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
