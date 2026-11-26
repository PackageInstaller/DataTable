using System;

namespace Gameplay.World.Units.World.RenderersEffect;

public abstract class WorldRendererExecuteBase : IWorldRendererExecute
{
	private Action<int, bool> m_FinishCallback;

	private int uid;

	public bool Play(ExecuteData data)
	{
		m_FinishCallback = data.finishCallback;
		uid = data.uid;
		return OnPlay(data);
	}

	protected abstract bool OnPlay(ExecuteData data);

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected abstract void OnUpdate(float deltaTime);

	protected void ExecuteEnd(bool isForce)
	{
		Stop(isForce);
	}

	public bool Stop(bool isForce)
	{
		bool result = OnStop(isForce);
		Action<int, bool> finishCallback = m_FinishCallback;
		if (finishCallback != null)
		{
			finishCallback(uid, isForce);
			return result;
		}
		return result;
	}

	protected abstract bool OnStop(bool isForce);

	public EffectExecuteType GetExecuteType()
	{
		return OnGetExecuteType();
	}

	protected abstract EffectExecuteType OnGetExecuteType();
}
