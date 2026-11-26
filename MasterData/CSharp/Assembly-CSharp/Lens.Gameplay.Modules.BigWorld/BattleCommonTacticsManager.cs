using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleCommonTacticsManager : NewCameraTacticsBase
{
	public EBattleCommonCameraType type;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		if (this.type == EBattleCommonCameraType.SwitchHero)
		{
			DefaultCameraPriorityType = ECameraPriorityType.SwitchPlayerCamera;
		}
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		if (pov != null)
		{
			pov.m_HorizontalAxis.m_InputAxisValue = 0f;
			pov.m_VerticalAxis.m_InputAxisValue = 0f;
		}
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
	}
}
