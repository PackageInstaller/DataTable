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

	private int _0024AwA = -1;

	private void OnEnable()
	{
		if (_0024jOb())
		{
			_0024AwA = FrameRateOverrideManager._0024lOb(m_targetFrameRate, m_vSyncCount, m_priority);
		}
	}

	private void OnDisable()
	{
		_0024IOb();
	}

	private void OnDestroy()
	{
		_0024IOb();
	}

	private void _0024IOb()
	{
		FrameRateOverrideManager._0024LOb(_0024AwA);
		_0024AwA = -1;
	}

	private bool _0024jOb()
	{
		return Application.targetFrameRate > m_targetFrameRate;
	}
}
