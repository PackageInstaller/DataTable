using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class RebornDoor : WorldItem
{
	public const string C_STATE_ACTIVE = "Active";

	public const string C_STATE_INACTIVE = "Inactive";

	private WorldUnitStateComponent m_StateComponent;

	private WorldUnitVirtualStateComponent m_VirtualStateComponent;

	public override string ClassName => "RebornDoor";

	protected override void OnWorldInstanceCreated(IWorldInstance iWorldInstance)
	{
		m_StateComponent = GetComponent<WorldUnitStateComponent>();
		m_VirtualStateComponent = GetComponent<WorldUnitVirtualStateComponent>() ?? AddComponent<WorldUnitVirtualStateComponent>();
		m_VirtualStateComponent.SetInitStateOverride(GetDoorInitState);
		base.OnWorldInstanceCreated(iWorldInstance);
		if (iWorldInstance is WorldEntity worldEntity)
		{
			FadeClipComponent component = worldEntity.transform.gameObject.GetComponent<FadeClipComponent>();
			if (component != null)
			{
				component.EnableParticleFadeSync = true;
			}
		}
		if (m_StateComponent != null)
		{
			m_StateComponent.EventOnStateCompleteChange -= OnStateCompleteChange;
			m_StateComponent.EventOnStateCompleteChange += OnStateCompleteChange;
		}
		ApplyDoorState();
	}

	private string GetDoorInitState()
	{
		if (m_StateComponent == null || !m_StateComponent.StateComplete)
		{
			return "Inactive";
		}
		return "Active";
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if (m_StateComponent != null)
		{
			m_StateComponent.EventOnStateCompleteChange -= OnStateCompleteChange;
			m_StateComponent = null;
		}
		m_VirtualStateComponent?.SetInitStateOverride(null);
		m_VirtualStateComponent = null;
		base.OnDispose(varlist);
	}

	private void OnStateCompleteChange(bool complete, int blood, int step)
	{
		ApplyDoorState();
	}

	private void ApplyDoorState()
	{
		if (m_VirtualStateComponent != null && m_StateComponent != null)
		{
			string virtualState = (m_StateComponent.StateComplete ? "Active" : "Inactive");
			m_VirtualStateComponent.SetVirtualState(virtualState);
		}
	}

	public void SetStateComplete(bool complete)
	{
		m_StateComponent?.SetStateComplete(complete);
	}
}
