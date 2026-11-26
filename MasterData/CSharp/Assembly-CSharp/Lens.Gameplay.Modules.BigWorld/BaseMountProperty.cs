using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseMountProperty : IClass
{
	protected int entityId;

	private MountData m_mountData;

	protected MountData data => m_mountData;

	public List<int> moveType { get; protected set; }

	public int defaultMoveType { get; protected set; }

	public List<float> sprintCd { get; protected set; }

	public float changeFlyOffset { get; protected set; }

	public float landing_distance { get; protected set; }

	public float paragliderMaxStamina { get; protected set; }

	public float paragliderStaminaCost { get; protected set; }

	public float paragliderStaminaRecover { get; protected set; }

	public float paragliderStaminaGiveOut { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Initialize(MountData data)
	{
		m_mountData = data;
	}

	public virtual void SetConfig(int configId)
	{
	}

	public virtual void OnReset()
	{
		entityId = -1;
		moveType = null;
		sprintCd = null;
	}

	public virtual void SaveParagliderStamina(double dismountTime, float stamina)
	{
	}

	public virtual (double dismountTime, float stamina) LoadParagliderStamina()
	{
		return (dismountTime: 0.0, stamina: 0f);
	}

	public virtual void ClearParagliderStaminaRecord()
	{
	}
}
