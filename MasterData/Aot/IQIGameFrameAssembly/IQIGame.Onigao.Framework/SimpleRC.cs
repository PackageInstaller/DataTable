namespace IQIGame.Onigao.Framework;

public class SimpleRC : IRefCounter
{
	public int RefCount { get; private set; }

	public SimpleRC()
	{
		RefCount = 0;
	}

	public virtual void Retain(object refOwner = null)
	{
		int refCount = RefCount + 1;
		RefCount = refCount;
	}

	public virtual void Release(object refOwner = null)
	{
		if (RefCount <= 0)
		{
			LogGame.LogError("SimpleRC: Release called when RefCount is already 0.");
		}
		int refCount = RefCount - 1;
		RefCount = refCount;
		if (RefCount == 0)
		{
			OnZeroRef();
		}
	}

	protected virtual void OnZeroRef()
	{
	}
}
