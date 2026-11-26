using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractComponent : AzurUnitComponent
{
	private WorldInteractComponentLogic m_Logic;

	public WorldInteractComponentLogic Logic => m_Logic;

	protected override void OnCreate()
	{
		if (m_Logic == null)
		{
			m_Logic = ClassManager.Get<WorldInteractComponentLogic>();
		}
		m_Logic.SetSID(WorldInteractFactory.GetComponentID());
	}

	protected override void OnDispose()
	{
		UnregisterWorldInteracts();
		ClassManager.Free(m_Logic);
	}

	public void ClearInteract()
	{
		m_Logic.ClearInteract();
	}

	public void SetWorldInteractsActive(bool active)
	{
		m_Logic.SetWorldInteractsActive(active);
	}

	public void SetWorldInteractsVisible(bool visible)
	{
		m_Logic.SetWorldInteractsVisible(visible);
	}

	public int GetInteractSidWithConfigId(int configId)
	{
		return m_Logic.GetInteractSidWithConfigId(configId);
	}

	public void RemoveInteractByConfigId(int configId)
	{
		m_Logic.RemoveInteractByConfigId(configId);
	}

	public void RemoveAllInteractByConfigId(int configId)
	{
		m_Logic.RemoveAllInteractByConfigId(configId);
	}

	public void RemoveInteractBySId(int sId)
	{
		m_Logic.RemoveInteractBySId(sId);
	}

	public WorldInteractObject RegisterWorldInteract(TDWorldInteract td, EntityHandle handle, string param, bool checkConflict = false)
	{
		return m_Logic.RegisterWorldInteract(td, handle, param, checkConflict);
	}

	public void UnregisterWorldInteract(int sId)
	{
		m_Logic.UnregisterWorldInteract(sId);
	}

	private void UnregisterWorldInteracts()
	{
		m_Logic.UnregisterWorldInteracts();
	}
}
