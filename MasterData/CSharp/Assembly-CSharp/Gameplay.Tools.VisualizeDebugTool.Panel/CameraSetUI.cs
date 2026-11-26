using System;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CameraSetUI : BaseCaptureUI
{
	private CaptureCameraTacticsManager m_cameraTacticsManager;

	public override void Open()
	{
		if (m_cameraTacticsManager == null)
		{
			m_cameraTacticsManager = CameraManager.CreateTactics<CaptureCameraTacticsManager>(ECameraType.Capture);
		}
		gameObject.SetActive(value: true);
		CameraSetUtility.SetEnable(enable: true);
	}

	private void Start()
	{
	}

	private void ResetToDefault()
	{
		throw new NotImplementedException();
	}

	private void OnApplyClicked(bool arg0)
	{
		throw new NotImplementedException();
	}

	private void OnFOVChanged(float value)
	{
	}

	public override void Close()
	{
		gameObject.SetActive(value: false);
	}
}
