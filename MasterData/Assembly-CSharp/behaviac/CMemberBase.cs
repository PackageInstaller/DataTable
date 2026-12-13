using System;

namespace behaviac;

public class CMemberBase
{
	protected string m_name;

	private float _0024qe = 1f;

	private CStringID _0024Qe;

	private string _0024re;

	public virtual Type MemberType => null;

	public string Name => m_name;

	public string InstanceName
	{
		get
		{
			return _0024re;
		}
		set
		{
			_0024re = value;
		}
	}

	public CMemberBase(string _1, MemberMetaInfoAttribute _1)
	{
		m_name = _1;
		_0024Qe._0024wc(_1);
		if (_1 != null)
		{
			_0024qe = _1.Range;
		}
		else
		{
			_0024qe = 1f;
		}
	}

	public virtual bool _0024Luc()
	{
		return false;
	}

	public float _0024zc()
	{
		return _0024qe;
	}

	public CStringID _0024Zc()
	{
		return _0024Qe;
	}

	public virtual string _0024muc()
	{
		return null;
	}

	public virtual int _0024Muc()
	{
		return 0;
	}

	public virtual void _0024nuc(Agent _1, ISerializableNode _1)
	{
	}

	public virtual void _0024Nuc(Agent _1, ISerializableNode _1)
	{
	}

	public virtual object _0024ouc(object _1)
	{
		return null;
	}

	public virtual void _0024Ouc(object _1, object _1)
	{
	}
}
