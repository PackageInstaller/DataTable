using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CameraIgnoreMoudle : MonoBehaviour
{
	public LToggle enableAllIgnore;

	public LToggle enableReturnFinalIgnore;

	public LToggle enableSkillTimeline;

	public LToggle enableSwitchFov;

	public LToggle enableBreak;

	public LToggle enablePetTogether;

	public LToggle enableBossParameters;

	private CaptureCameraTacticsManager m_cameraTacticsManager;

	private void Start()
	{
		enableAllIgnore.isOn = CameraManager.lookAtCameraIgnore;
		enableAllIgnore.onValueChanged.AddListener(OnLookAtCameraIgnoreChanged);
		enableReturnFinalIgnore.isOn = CameraManager.resetIgnore;
		enableReturnFinalIgnore.onValueChanged.AddListener(OnReturnFinalIgnoreChanged);
		enableSkillTimeline.isOn = CameraManager.timelineIgnore;
		enableSkillTimeline.onValueChanged.AddListener(OnSkillTimelineToggleChanged);
		enableSwitchFov.isOn = CameraManager.switchFovTimelineIgnore;
		enableSwitchFov.onValueChanged.AddListener(OnSwitchFovToggleChanged);
		enableBreak.isOn = CameraManager.breakIgnore;
		enableBreak.onValueChanged.AddListener(OnBreakToggleChanged);
		enablePetTogether.isOn = CameraManager.petTogetherSkillIgnore;
		enablePetTogether.onValueChanged.AddListener(OnPetTogetherToggleChanged);
		enableBossParameters.isOn = CameraManager.bossParametersFinalIgnore;
		enableBossParameters.onValueChanged.AddListener(OnBossParametersToggleChanged);
	}

	private void OnLookAtCameraIgnoreChanged(bool isOn)
	{
		CameraSetUtility.AllCameraIgnore(isOn);
	}

	private void OnReturnFinalIgnoreChanged(bool isOn)
	{
		CameraSetUtility.ReturnFinalIgnore(isOn);
	}

	private void OnSkillTimelineToggleChanged(bool isOn)
	{
		CameraSetUtility.SkillTimelineIgnore(isOn);
	}

	private void OnSwitchFovToggleChanged(bool isOn)
	{
		CameraSetUtility.SwitchFovTimelineIgnore(isOn);
	}

	private void OnBreakToggleChanged(bool isOn)
	{
		CameraSetUtility.BreakIgnore(isOn);
	}

	private void OnPetTogetherToggleChanged(bool isOn)
	{
		CameraSetUtility.PetTogetherSkillIgnore(isOn);
	}

	private void OnBossParametersToggleChanged(bool isOn)
	{
		CameraSetUtility.BossParametersIgnore(isOn);
	}
}
