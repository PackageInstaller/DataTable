using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractMonoComponent : MonoBehaviour
{
	private WorldInteractComponentLogic m_Logic;

	private Transform m_Transform;

	public WorldInteractComponentLogic Logic
	{
		get
		{
			TryInitComponent();
			return m_Logic;
		}
	}

	private void Awake()
	{
		TryInitComponent();
	}

	private void TryInitComponent()
	{
		if ((object)m_Transform == null)
		{
			m_Transform = transform;
		}
		if (m_Logic == null)
		{
			m_Logic = ClassManager.Get<WorldInteractComponentLogic>();
			m_Logic.SetSID(WorldInteractFactory.GetComponentID());
		}
	}

	private void OnDestroy()
	{
		UnregisterWorldInteracts();
		ClassManager.Free(m_Logic);
	}

	public void SetWorldInteractsActive(bool active)
	{
		m_Logic?.SetWorldInteractsActive(active);
	}

	public void SetWorldInteractsVisible(bool visible)
	{
		m_Logic?.SetWorldInteractsVisible(visible);
	}

	public void RemoveInteractByConfigId(int configId)
	{
		m_Logic?.RemoveInteractByConfigId(configId);
	}

	public void RemoveAllInteractByConfigId(int configId)
	{
		m_Logic?.RemoveAllInteractByConfigId(configId);
	}

	public void RemoveInteractBySId(int sId)
	{
		m_Logic?.RemoveInteractBySId(sId);
	}

	public WorldInteractObject RegisterWorldInteract(TDWorldInteract td, IClass host, string param, bool checkConflict = false)
	{
		TryInitComponent();
		return m_Logic.RegisterMonoWorldInteract(m_Transform, td, host, param, checkConflict);
	}

	public WorldInteractObject RegisterWorldInteract(TDWorldInteract td, EntityHandle handle, string param, bool checkConflict = false)
	{
		TryInitComponent();
		return m_Logic.RegisterMonoWorldInteract(m_Transform, td, handle, param, checkConflict);
	}

	public void UnregisterWorldInteract(int sId)
	{
		m_Logic?.UnregisterWorldInteract(sId);
	}

	public void UnregisterWorldInteracts()
	{
		m_Logic?.UnregisterWorldInteracts();
	}
}
