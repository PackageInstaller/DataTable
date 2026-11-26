namespace Lens.Gameplay.Modules.BigWorld;

public class SetIsManualStopBT : EntityAction
{
	public bool isStop { get; set; }

	public override void OnEnter()
	{
		if (!(m_entity.entity is PetEntity petEntity) || petEntity.data.IsFloatGun() || isStop || !petEntity.data.controlProperty.background)
		{
			base.OnEnter();
			if (m_entity.IsValid() && m_entity.entity.data is PetData petData)
			{
				petData.SetIsManualStopBT(isStop);
			}
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
