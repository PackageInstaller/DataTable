using Lens.Framework.Managers;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageForbidInputClip : MontageClip
{
	private bool m_HaveForbidInput;

	public override void OnEnter()
	{
		base.OnEnter();
		ForbidInput();
	}

	public override void OnLeave()
	{
		base.OnLeave();
		RecoverInput();
	}

	public override void OnReset()
	{
		RecoverInput();
		base.OnReset();
	}

	private void ForbidInput()
	{
		if (!m_HaveForbidInput)
		{
			m_HaveForbidInput = true;
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayTimeline);
			InputManager.SetUIActionEnabled(v: false);
		}
	}

	private void RecoverInput()
	{
		if (m_HaveForbidInput)
		{
			m_HaveForbidInput = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayTimeline);
			InputManager.SetUIActionEnabled(v: true);
		}
	}
}
