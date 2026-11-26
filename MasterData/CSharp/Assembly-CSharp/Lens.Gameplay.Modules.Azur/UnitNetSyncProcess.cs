namespace Lens.Gameplay.Modules.Azur;

public abstract class UnitNetSyncProcess : BaseProcess
{
	public ulong UnitUUID { get; private set; }

	protected virtual bool IsMainControl()
	{
		return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(UnitUUID)?.IsObjectControled ?? false;
	}

	protected abstract void OnStartMain();

	protected abstract void OnStartRemote();

	protected abstract void OnEndMain();

	protected abstract void OnEndRemote();

	protected virtual void OnUpdateMain(float deltaTime)
	{
	}

	protected virtual void OnUpdateRemote(float deltaTime)
	{
	}

	public abstract void SyncQuickShot(NetProcessQuickShot shot);

	public abstract void GetQuickShot(ref NetProcessQuickShot shot);

	public virtual void QuickPlay(bool toEnd = true, float runningTime = -1f)
	{
		if (m_state < EProcessState.Init)
		{
			Init();
		}
		if (m_state < EProcessState.Running)
		{
			Start();
		}
		if (m_state < EProcessState.End)
		{
			if (runningTime <= 0f)
			{
				Update(float.MaxValue);
			}
			else
			{
				Update(runningTime);
			}
			if (toEnd)
			{
				End();
			}
		}
	}

	public void SetUUID(ulong unitUUID)
	{
		UnitUUID = unitUUID;
	}

	protected sealed override void OnStart()
	{
		if (IsMainControl())
		{
			OnStartMain();
		}
		OnStartRemote();
	}

	protected sealed override void OnEnd()
	{
		if (IsMainControl())
		{
			OnEndMain();
		}
		OnEndRemote();
	}

	protected sealed override void OnUpdate(float deltaTime)
	{
		if (IsMainControl())
		{
			OnUpdateMain(deltaTime);
		}
		OnUpdateRemote(deltaTime);
	}
}
