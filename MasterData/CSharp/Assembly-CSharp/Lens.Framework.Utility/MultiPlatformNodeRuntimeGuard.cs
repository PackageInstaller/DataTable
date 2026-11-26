using UnityEngine;

namespace Lens.Framework.Utility;

[DisallowMultipleComponent]
public class MultiPlatformNodeRuntimeGuard : MonoBehaviour
{
	[SerializeField]
	private MultiPlatformPrefabConfig m_ownerConfig;

	[SerializeField]
	private int m_activePlatformsMask = MultiPlatformNodeRuleUtility.DefaultMask;

	public MultiPlatformPrefabConfig OwnerConfig => m_ownerConfig;

	public int ActivePlatformsMask => m_activePlatformsMask;

	public bool EditorSync(MultiPlatformPrefabConfig ownerConfig, int activePlatformsMask)
	{
		activePlatformsMask = MultiPlatformNodeRuleUtility.SanitizeMask(activePlatformsMask);
		bool result = m_ownerConfig != ownerConfig || m_activePlatformsMask != activePlatformsMask;
		m_ownerConfig = ownerConfig;
		m_activePlatformsMask = activePlatformsMask;
		return result;
	}

	public bool IsViolationByActiveSelf(EPlatform platform)
	{
		if (!MultiPlatformNodeRuleUtility.ContainsPlatform(m_activePlatformsMask, platform))
		{
			return gameObject.activeSelf;
		}
		return false;
	}

	public string GetNodePath()
	{
		if (m_ownerConfig == null)
		{
			return transform.name;
		}
		return TransformUtility.GetPath(m_ownerConfig.transform, transform);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}
}
