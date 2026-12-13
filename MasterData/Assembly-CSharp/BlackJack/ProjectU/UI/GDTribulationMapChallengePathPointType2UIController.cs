using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapChallengePathPointType2UIController : GDTribulationMapPathPointUIController
{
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

	protected override bool IsBigPoint => true;

	public override void Init(int _1, JianghuStoryMapPathPointParam _1, GameObject _1, Vector3 _1)
	{
		base.Init(_1, _1, _1, _1);
		Transform transform = _1.transform.Find("BossImage");
		if (transform != null)
		{
			Button orAddComponent = transform.gameObject.GetOrAddComponent<Button>();
			if (orAddComponent != null)
			{
				orAddComponent.onClick.RemoveListener(OnButtonClick);
				orAddComponent.onClick.AddListener(OnButtonClick);
			}
			transform.transform.Find("RedMark").SetActiveSafely(_1: false);
		}
		Transform transform2 = _1.transform.Find("BossFinish");
		if (transform2 != null)
		{
			Button orAddComponent2 = transform2.gameObject.GetOrAddComponent<Button>();
			if (orAddComponent2 != null)
			{
				orAddComponent2.onClick.RemoveListener(OnButtonClick);
				orAddComponent2.onClick.AddListener(OnButtonClick);
			}
		}
	}

	protected override void UpdatePathPointState()
	{
		base.UpdatePathPointState();
		if (!IsUnlock)
		{
			m_signStateCtrl.SetToUIStateExtra("None");
		}
		else
		{
			m_signStateCtrl.SetToUIStateExtra(IsPathPointPass() ? "BossFinish" : "Boss");
		}
	}
}
