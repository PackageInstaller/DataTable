using Lens.Gameplay.Modules.BigWorld.CharacterMovement;

namespace Azur.Gameplay.WorldElapse;

public class ElapseNavMeshController : ElapseControllerBase
{
	public override void OnCreate()
	{
	}

	public override void OnTranslate(EElapseTranslateEvent translate)
	{
		if (EElapseTranslateEvent.ChangeTargetState == translate)
		{
			TranslateNavMesh();
		}
	}

	public override void OnUpdate()
	{
	}

	public override void OnDestroy()
	{
	}

	private void TranslateNavMesh()
	{
		NewNavMeshAgent.isUpdate = !m_ElapseMgr.IsPaused(ETimePauseFlag.AzurWorld);
	}
}
