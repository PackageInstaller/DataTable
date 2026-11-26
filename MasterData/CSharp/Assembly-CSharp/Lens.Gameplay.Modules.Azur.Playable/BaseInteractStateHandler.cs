using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.Playable;

public abstract class BaseInteractStateHandler : IClass
{
	private InteractStateComponent m_Owner;

	private int m_InteractConfigID;

	private string m_InteractParam;

	private int m_InteractSID;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public InteractStateComponent Owner => m_Owner;

	public EntityHandle Entity => m_Owner.BelongObject.entityHandle;

	public int ConfigID => m_InteractConfigID;

	public virtual void OnReset()
	{
		RemoveInteract();
		m_Owner = null;
	}

	public void Bind(InteractStateComponent owner, int configID, string param)
	{
		m_Owner = owner;
		m_InteractConfigID = configID;
		m_InteractParam = param;
	}

	public void AddInteract()
	{
		if (m_InteractSID <= 0)
		{
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(Entity, m_InteractConfigID, GetOverrideParam());
			m_InteractSID = worldInteractObject.GetSID();
			OnInteractAdd(worldInteractObject);
		}
	}

	public void RemoveInteract()
	{
		if (m_InteractSID != 0)
		{
			OnInteractRemove();
			AzurWorld.InteractMgr.RemoveInteractBySId(Entity, m_InteractSID);
			m_InteractSID = 0;
		}
	}

	protected virtual string GetOverrideParam()
	{
		return m_InteractParam;
	}

	protected virtual void OnInteractAdd(WorldInteractObject interact)
	{
	}

	protected virtual void OnInteractRemove()
	{
	}
}
