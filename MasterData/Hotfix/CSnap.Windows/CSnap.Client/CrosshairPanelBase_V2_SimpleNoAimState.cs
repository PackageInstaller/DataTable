using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class CrosshairPanelBase_V2_SimpleNoAimState : CrosshairPanelBase_V2
{
	protected UTCAController _NormalUtcaController = new UTCAController();

	protected override void InitController()
	{
		Initialize();
		NormalUTCAInitialize();
		ToggleControllersEnable();
	}

	protected void NormalUTCAInitialize()
	{
		_NormalUtcaController.Bind(this);
		RegisterNormalProgress(_NormalUtcaController);
		_NormalUtcaController.OnInit();
	}

	protected virtual void RegisterNormalProgress(UTCAController normal)
	{
	}

	protected override void UpdateControllers()
	{
		ToggleControllersEnable();
		_NormalUtcaController.OnUpdate();
	}

	protected void ToggleControllersEnable()
	{
		if (PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld()) != null)
		{
			SetControllerEnable(_NormalUtcaController, enable: true);
		}
	}

	protected void SetControllerEnable(UTCAController controller, bool enable)
	{
		if (controller.GetIsEnabled() != enable)
		{
			if (enable)
			{
				controller.OnEnable();
			}
			else
			{
				controller.OnDisable();
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		_NormalUtcaController.OnUTCADispose();
	}
}
