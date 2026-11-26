namespace Lens.Framework.Managers;

public abstract class BaseFrameRateController
{
	public EFrameRateControlMode Mode { get; protected set; }

	public bool Enabled { get; private set; }

	public int TargetFrameRate { get; private set; }

	public double TargetFrameTime { get; private set; }

	public void SetEnable(bool enable)
	{
		if (enable && !Enabled)
		{
			Enabled = true;
			OnEnable();
			OnTargetFrameRateChange();
		}
		else if (!enable && Enabled)
		{
			Enabled = false;
			OnDisable();
		}
	}

	public void SetTargetFrameRate(int targetFrameRate, double targetFrameTime)
	{
		TargetFrameRate = targetFrameRate;
		TargetFrameTime = targetFrameTime;
		if (Enabled)
		{
			OnTargetFrameRateChange();
		}
	}

	protected abstract void OnEnable();

	protected abstract void OnDisable();

	protected abstract void OnTargetFrameRateChange();
}
