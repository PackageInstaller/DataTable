using System.Collections.Generic;
using Azur.Gameplay.Core.Play;

namespace Azur.Gameplay.FeatureControl;

public class FeatureControlManager : BasePlay<EFeatureControlEvent>
{
	private Dictionary<int, FeatureGroup> m_DisableGroups = new Dictionary<int, FeatureGroup>();

	protected override void OnCreate()
	{
		base.OnCreate();
	}

	public void InsetDisableFeatureId(FeatureControlTarget target, IList<int> systemIds)
	{
		if (systemIds == null || systemIds.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < systemIds.Count; i++)
		{
			int key = systemIds.get_Item(i);
			FeatureGroup featureGroup = null;
			if (m_DisableGroups.ContainsKey(key))
			{
				featureGroup = m_DisableGroups.get_Item(key);
			}
			else
			{
				featureGroup = new FeatureGroup();
				m_DisableGroups.Add(key, featureGroup);
			}
			featureGroup.SetFeatureSystemTarget(target);
		}
	}

	public void RemoveDisableFeatureId(FeatureControlTarget target, IList<int> systemIds, bool isAll = false)
	{
		if (systemIds == null || systemIds.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < systemIds.Count; i++)
		{
			int key = systemIds.get_Item(i);
			FeatureGroup featureGroup = null;
			if (m_DisableGroups.ContainsKey(key))
			{
				featureGroup = m_DisableGroups.get_Item(key);
				featureGroup.RemoveFeatureSystemTarget(target, isAll);
			}
		}
	}

	public int GetDisableAllCount(int systemId, FeatureControlTarget target = FeatureControlTarget.None)
	{
		if (m_DisableGroups.ContainsKey(systemId))
		{
			FeatureGroup featureGroup = m_DisableGroups.get_Item(systemId);
			if (target == FeatureControlTarget.None)
			{
				return featureGroup.disableAllCount;
			}
			return featureGroup[target];
		}
		return 0;
	}

	public bool CheckFunctionDisable(int systemId)
	{
		if (m_DisableGroups.ContainsKey(systemId))
		{
			return m_DisableGroups.get_Item(systemId).disableAllCount > 0;
		}
		return false;
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		m_DisableGroups.Clear();
	}
}
