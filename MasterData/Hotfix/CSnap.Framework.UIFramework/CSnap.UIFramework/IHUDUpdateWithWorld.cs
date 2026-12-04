namespace CSnap.UIFramework;

public interface IHUDUpdateWithWorld
{
	string GetScreenID { get; }

	bool isOpenAndWaitECSInited { get; set; }

	bool isCanUpdateAfterECSInited { get; set; }

	bool IsCanUpdateWithWorld => true;

	protected bool ExecuteInOBMode => true;

	protected bool ExecuteInDisconnect => false;

	bool IsECSWorldInited { get; set; }

	void Add2ECSInited();

	void Remove2ECSInited();

	void OnBattleUIShutDown();

	void OnBattleUIDisconnect();

	void OnBattleUIReconnectSuccess();

	void OnBattleUIConnected();

	void ECSWorldCompleted(bool isInited)
	{
		if (IsECSWorldInited != isInited)
		{
			IsECSWorldInited = isInited;
			OnECSWorldCompletedChanged(isInited);
		}
	}

	void OnECSWorldCompletedChanged(bool isInited);

	bool CheckIsCanUpdate()
	{
		if (IsCanUpdateWithWorld && ExecuteInOBMode)
		{
			return true;
		}
		return false;
	}
}
