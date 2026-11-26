using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class LCinemachineBlender : MonoBehaviour
{
	public CinemachineBlenderSettings blenderSettings;

	private CinemachineBlenderSettings m_OriginalBlenderSettings;

	private bool m_SettingChanged;

	private void OnEnable()
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if ((bool)mainCameraBrain)
		{
			m_OriginalBlenderSettings = mainCameraBrain.m_CustomBlends;
			mainCameraBrain.m_CustomBlends = blenderSettings;
			m_SettingChanged = true;
		}
	}

	private void OnDisable()
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if ((bool)mainCameraBrain && m_SettingChanged)
		{
			mainCameraBrain.m_CustomBlends = m_OriginalBlenderSettings;
			m_SettingChanged = false;
		}
	}
}
