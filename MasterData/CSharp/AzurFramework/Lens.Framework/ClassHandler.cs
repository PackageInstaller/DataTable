namespace Lens.Framework;

public struct ClassHandler<T> where T : class, IClass
{
	private T m_classObj;

	private int m_version;

	public T classObj
	{
		get
		{
			if (!IsValid())
			{
				return null;
			}
			return m_classObj;
		}
	}

	public ClassHandler(T obj)
	{
		m_classObj = obj;
		if (m_classObj == null)
		{
			m_version = -1;
		}
		else
		{
			m_version = obj.version;
		}
	}

	public bool IsValid()
	{
		if (m_classObj == null)
		{
			return false;
		}
		if (m_classObj.version != m_version)
		{
			return false;
		}
		return true;
	}

	public void Reset()
	{
		m_version = -1;
		m_classObj = null;
	}
}
