namespace Azur.Gameplay.Core.Assembler;

public abstract class AssembledComponent
{
	internal virtual void Create(VarList varList = null)
	{
		OnCreate();
	}

	internal virtual void Dispose(VarList args = null)
	{
		OnDispose();
	}

	internal virtual void WorldDispose()
	{
		OnWorldDispose();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	public void WorldUpdate(float deltaTime)
	{
		OnWorldUpdate(deltaTime);
	}

	protected abstract void OnCreate();

	protected abstract void OnDispose();

	protected virtual void OnWorldDispose()
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnWorldUpdate(float deltaTime)
	{
	}
}
