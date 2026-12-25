using UnityEngine;

namespace BlackJack.ProjectU.Common;

[DisallowMultipleComponent]
public class FrameRateOverrideBehaviour : MonoBehaviour
{
	[SerializeField]
	private int m_targetFrameRate = 30;

	[SerializeField]
	[Range(0f, 4f)]
	private int m_vSyncCount;

	[SerializeField]
	private int m_priority;

	private int _0024pyA = -1;

	private void OnEnable()
	{
		if (_0024upb())
		{
			_0024pyA = FrameRateOverrideManager._0024wpb(m_targetFrameRate, m_vSyncCount, m_priority);
		}
	}

	private void OnDisable()
	{
		_0024Tpb();
	}

	private void OnDestroy()
	{
		_0024Tpb();
	}

	private void _0024Tpb()
	{
		FrameRateOverrideManager._0024Wpb(_0024pyA);
		_0024pyA = -1;
	}

	private bool _0024upb()
	{
		return Application.targetFrameRate > m_targetFrameRate;
	}
}
