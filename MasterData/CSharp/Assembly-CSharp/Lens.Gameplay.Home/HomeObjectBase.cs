using Lens.Framework;

namespace Lens.Gameplay.Home;

public abstract class HomeObjectBase : IHomeObject, IClass
{
	private bool m_IsInit;

	public abstract EHomeObjectType HomeObjectType { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Dispose();
	}

	public void Init()
	{
		if (!m_IsInit)
		{
			m_IsInit = true;
			OnInit();
		}
	}

	private void Dispose()
	{
		OnDispose();
		m_IsInit = false;
	}

	public virtual void OnSetData(IHomeObjectData data)
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnDispose()
	{
	}
}
