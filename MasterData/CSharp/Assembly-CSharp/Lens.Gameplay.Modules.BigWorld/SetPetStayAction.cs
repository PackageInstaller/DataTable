namespace Lens.Gameplay.Modules.BigWorld;

public class SetPetStayAction : EntityAction
{
	public bool isStay { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		if (m_entity.entity is PetEntity petEntity)
		{
			petEntity.data.SetIsStay(isStay);
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
