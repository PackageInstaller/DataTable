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

	public override void Init(int p1, JianghuStoryMapPathPointParam p2, GameObject p3, Vector3 p4)
	{
		base.Init(p1, p2, p3, p4);
		Transform transform = p3.transform.Find("BossImage");
		if (transform != null)
		{
			Button orAddComponent = transform.gameObject.GetOrAddComponent<Button>();
			if (orAddComponent != null)
			{
				orAddComponent.onClick.RemoveListener(OnButtonClick);
				orAddComponent.onClick.AddListener(OnButtonClick);
			}
			transform.transform.Find("RedMark").SetActiveSafely(p2: false);
		}
		Transform transform2 = p3.transform.Find("BossFinish");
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
