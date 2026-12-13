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

	private int _0024RXA = -1;

	private void OnEnable()
	{
		if (_0024MOb())
		{
			_0024RXA = FrameRateOverrideManager._0024OOb(m_targetFrameRate, m_vSyncCount, m_priority);
		}
	}

	private void OnDisable()
	{
		_0024mOb();
	}

	private void OnDestroy()
	{
		_0024mOb();
	}

	private void _0024mOb()
	{
		FrameRateOverrideManager._0024pOb(_0024RXA);
		_0024RXA = -1;
	}

	private bool _0024MOb()
	{
		return Application.targetFrameRate > m_targetFrameRate;
	}
}
