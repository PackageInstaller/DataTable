namespace Azur.Gameplay.CommonAction;

public class EEPWaitTimeAction : EEPCommonActionBase
{
	private float m_PassTime;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (GetConfigEEPData<EEPWaitTimeActionData>() == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		m_PassTime = 0f;
		CheckEnd();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_PassTime += deltaTime;
		CheckEnd();
	}

	private void CheckEnd()
	{
		EEPWaitTimeActionData configEEPData = GetConfigEEPData<EEPWaitTimeActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (m_PassTime >= configEEPData.waitTime)
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}
}
